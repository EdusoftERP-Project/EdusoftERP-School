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

public partial class Reports_Datewisedailycollection : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        //if (Session["UserName"] == null)
        //{
        //    Response.Redirect("~/frmlogin.aspx", false);
        //    return;
        //}
        //if (Session["Acadmicyear"] == null)
        //{
        //    Response.Redirect("~/Master/CompanyMaster.aspx", false);
        //    return;
        //}
        //if (Session["Sname"] == null)
        //{
        //    Response.Redirect("~/Master/OrganisationMaster.aspx", false);
        //    return;
        //}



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

        if (Request.QueryString["Name"] == "Datewise Dailycollection")
        {
            NormalExcelFiledateCollection("0");
        }

        if (Request.QueryString["Name"] == "Datewise Dailycollection1")
        {
            NormalExcelFiledateCollection1("0");
        }
    }

    [WebMethod]
    public static List<BusinessEntities> GetDatewisedailycollection(string startdate, string enddate, string batchcode, string ClassID, string Division, string userid, string modeofpay)
    {
        OperationClass operation = new OperationClass();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        try
        {
            string condition = "", condition1 = "", usercondition = "", selectstatement = "", datecondition="";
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
                datecondition = datecondition + " and  DATEDIFF(d,convert(varchar,a.created_on,101),'" + startdate + "')=0";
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
            }

//            string selectstatement = string.Format(@"select distinct receipt_no 'Receipt No',gr_number 'GR No',applicant_type
//'Student Code',a.roll_number 'Roll No',surname+' '+name+' '+father_name as 'Name',(isnull(fee_paid,0)+ISNULL(charityfee,0)) 'Amount',acadmicyear 'Year',convert(varchar,a.Created_On,101) 'Date',
//'ADMISSION' 'Fee Type',a.Batch_Code,Roman_Keyword+'/'+a.Division 'Std',a.isrenewed,a.Acadmic_Year,'SCHOOL' INSTITUTE,case when Cheque_DD_No!=0 then 'Cheque / '+Cheque_DD_No when Cheque_DD_No=0 then 'Cash' end 'payment',a.No_Month_Fees  'No of month',a.id,isnull(a.Term_Fee_I,0) 'Term Fee I', ISNULL(a.Term_Fee_II,0) 'Term Fee II'  
//from tbladmissionfeemaster a,tblbatchmaster b, tblcompanymaster c ,tblclassmaster d 
//where a.Acadmic_Year = c.CompanyCode and a.acadmic_year=b.acadmic_year and a.acadmic_year=d.acadmic_year and a.batch_code=b.batchcode and b.BatchCode=d.BatchCode and
//fee_paid != '0.00' and a.class_name=d.class_name and batch_for=a.class_name and  a.Division=d.division {2} 
//union all
//select distinct receipt_no 'Receipt No',a.gr_number 'GR No',convert(varchar,applicant_no) 'Student Code',a.roll_number 'Roll No',
//surname+' '+name+' '+father_name as 'Name',receipt_amount 'Amount' ,acadmicyear 'Year',convert(varchar,a.Created_On,101) 'Date',
//case when Fee_Type=5 then 'UNIFORM'  when Fee_Type=3 then 'COMPUTER' when Fee_Type=6 then 'BOOK' when Fee_Type=7 then 'ADDITIONAL' when Fee_Type=8 then 'Transfer' 
//when Fee_Type=9 then 'FEE'  when Fee_Type=10 then 'DANCE' when Fee_Type=11 then 'BUS' when Fee_Type=14 then 'OTHER' when Fee_Type=16 then 'LIBRARY FINE' 
//END	 'Fee Type',a.Batch_Code,Roman_Keyword+'/'+a.Division 'Std',a.gr_number 'GR No',a.Acadmic_Year,'SCHOOL' INSTITUTE,case when Cheque_DD_No!=0 then 'Cheque / '+Cheque_DD_No when Cheque_DD_No=0 then 'Cash' end 'payment',a.No_Month_Fees  'No of month',a.id,isnull(a.Term_Fee_I,0) 'Term Fee I', ISNULL(a.Term_Fee_II,0) 'Term Fee II'  
//from tblfeemaster a,tblstudentmaster b, tblbatchmaster c,tblcompanymaster d,tblclassmaster e
//where a.applicant_no = b.Student_Code and isnull(Receipt_Amount,0)!=0 and isnull(isbounced,0)!=1 and convert(varchar,a.batch_code)=convert(varchar,c.batchcode) 
//and batch_for=a.class_id and e.class_name=a.class_Id and a.division=e.division and a.acadmic_year=e.acadmic_year and a.Acadmic_Year=d.CompanyCode and a.acadmic_year=c.acadmic_year
//and a.class_id=e.class_name 
//{0} order by date", condition, Convert.ToInt32(HttpContext.Current.Session["Year"]), condition1);





            if (modeofpay == "1") //cash
            {
                 selectstatement = string.Format(@"select distinct receipt_no 'Receipt No',gr_number 'GR No',applicant_type
'Student Code',a.roll_number 'Roll No',surname+' '+name+' '+father_name as 'Name',(isnull(fee_paid,0)+ISNULL(charityfee,0)) 'Amount',acadmicyear 'Year',convert(varchar,a.Created_On,101) 'Date',
'ADMISSION' 'Fee Type',a.Batch_Code,Roman_Keyword+'/'+a.Division 'Std',a.isrenewed,a.Acadmic_Year,'SCHOOL' INSTITUTE, case when Cheque_DD_No!=0 then 'Cheque / '+Cheque_DD_No when Cheque_DD_No=0 then 'Cash' end 'payment',
a.No_Month_Fees  'No of month',a.id,isnull(a.Term_Fee_I,0)+ISNULL(a.Term_Fee_II,0) 'Term',
a.Addmission_Fee, b.month_fee*(a.No_Month_Fees) 'month_fee',isnull(a.uniform_fee,0) uniform_fee,0.00 'other_fee',isnull(a.book_fee,0) book_fee,isnull(a.computer_fee,0) computer_fee,isnull(a.latefees,0) 'latefee'  
from tbladmissionfeemaster a,tblbatchmaster b, tblcompanymaster c ,tblclassmaster d 
where a.Acadmic_Year = c.CompanyCode and a.acadmic_year=b.acadmic_year and a.acadmic_year=d.acadmic_year and a.batch_code=b.batchcode and b.BatchCode=d.BatchCode and
fee_paid != '0.00' and a.class_name=d.class_name and batch_for=a.class_name  and  a.Division=d.division and ISNULL(a.Cheque_DD_No, 0) = 0 and ISNULL(a.Bank_Name,'')='' and ISNULL(a.Branch,'')=''  {0} {2}  {3}
 
union all
select distinct receipt_no 'Receipt No',a.gr_number 'GR No',convert(varchar,applicant_no) 'Student Code',a.roll_number 'Roll No',
surname+' '+name+' '+father_name as 'Name',receipt_amount 'Amount' ,acadmicyear 'Year',convert(varchar,a.Created_On,101) 'Date',
case when Fee_Type=5 then 'UNIFORM' when Fee_Type=3 then 'COMPUTER' when Fee_Type=6 then 'BOOK' when Fee_Type=7 then 'ADDITIONAL' when Fee_Type=8 then 'Transfer' 
when Fee_Type=9 then 'FEE'  when Fee_Type=10 then 'DANCE' when Fee_Type=11 then 'BUS' when Fee_Type=14 then 'OTHER' when Fee_Type=16 then 'LIBRARY FINE' 
END	 'Fee Type',a.Batch_Code,Roman_Keyword+'/'+a.Division 'Std',a.gr_number 'GR No',a.Acadmic_Year,'SCHOOL' INSTITUTE,case when Cheque_DD_No!=0 then 'Cheque / '+Cheque_DD_No when Cheque_DD_No=0 then 'Cash' end 'payment',a.No_Month_Fees  'No of month',a.id,isnull(a.Term_Fee_I,0)+ISNULL(a.Term_Fee_II,0) 'Term' ,
0.00 'Addmission_Fee',c.month_fee*(isnull(a.No_Month_fees,0)) 'month_fee',isnull(a.uniform_fee,0) uniform_fee ,isnull(a.other_fee,0) other_fee,isnull(a.book_fee,0) book_fee,isnull(a.computer_fee,0) computer_fee ,isnull(a.latefee,0) 'latefee' 

from tblfeemaster a,tblstudentmaster b, tblbatchmaster c,tblcompanymaster d,tblclassmaster e
where a.applicant_no = b.Student_Code and isnull(Receipt_Amount,0)!=0 and isnull(isbounced,0)!=1 and convert(varchar,a.batch_code)=convert(varchar,c.batchcode) and ISNULL(a.Cheque_DD_No, 0) = 0 and ISNULL(a.Bank_Name,'')='' and ISNULL(a.Branch,'')=''
and batch_for=a.class_id and e.class_name=a.class_Id and a.division=e.division and a.acadmic_year=e.acadmic_year and a.Acadmic_Year=d.CompanyCode and a.acadmic_year=c.acadmic_year
and a.class_id=e.class_name 
{0} {3} order by date", condition, Convert.ToInt32(HttpContext.Current.Session["Year"]), condition1, usercondition); 
            }
            else if (modeofpay == "2") //cheque
            {
                selectstatement = string.Format(@"select distinct receipt_no 'Receipt No',gr_number 'GR No',applicant_type
'Student Code',a.roll_number 'Roll No',surname+' '+name+' '+father_name as 'Name',(isnull(fee_paid,0)+ISNULL(charityfee,0)) 'Amount',acadmicyear 'Year',convert(varchar,a.Created_On,101) 'Date',
'ADMISSION' 'Fee Type',a.Batch_Code,Roman_Keyword+'/'+a.Division 'Std',a.isrenewed,a.Acadmic_Year,'SCHOOL' INSTITUTE, case when Cheque_DD_No!=0 then 'Cheque / '+Cheque_DD_No when Cheque_DD_No=0 then 'Cash' end 'payment',
a.No_Month_Fees  'No of month',a.id,isnull(a.Term_Fee_I,0)+ISNULL(a.Term_Fee_II,0) 'Term',
a.Addmission_Fee, b.month_fee*(a.No_Month_Fees) 'month_fee',isnull(a.uniform_fee,0) uniform_fee,0.00 'other_fee',isnull(a.book_fee,0) book_fee,isnull(a.computer_fee,0) computer_fee,isnull(a.latefees,0) 'latefee'  
from tbladmissionfeemaster a,tblbatchmaster b, tblcompanymaster c ,tblclassmaster d 
where a.Acadmic_Year = c.CompanyCode and a.acadmic_year=b.acadmic_year and a.acadmic_year=d.acadmic_year and a.batch_code=b.batchcode and b.BatchCode=d.BatchCode and
fee_paid != '0.00' and a.class_name=d.class_name and batch_for=a.class_name  and  a.Division=d.division and ISNULL(a.Cheque_DD_No, 0) != 0   {0} {2}  {3}
 
union all
select distinct receipt_no 'Receipt No',a.gr_number 'GR No',convert(varchar,applicant_no) 'Student Code',a.roll_number 'Roll No',
surname+' '+name+' '+father_name as 'Name',receipt_amount 'Amount' ,acadmicyear 'Year',convert(varchar,a.Created_On,101) 'Date',
case when Fee_Type=5 then 'UNIFORM' when Fee_Type=3 then 'COMPUTER' when Fee_Type=6 then 'BOOK' when Fee_Type=7 then 'ADDITIONAL' when Fee_Type=8 then 'Transfer' 
when Fee_Type=9 then 'FEE'  when Fee_Type=10 then 'DANCE' when Fee_Type=11 then 'BUS' when Fee_Type=14 then 'OTHER' when Fee_Type=16 then 'LIBRARY FINE' 
END	 'Fee Type',a.Batch_Code,Roman_Keyword+'/'+a.Division 'Std',a.gr_number 'GR No',a.Acadmic_Year,'SCHOOL' INSTITUTE,case when Cheque_DD_No!=0 then 'Cheque / '+Cheque_DD_No when Cheque_DD_No=0 then 'Cash' end 'payment',a.No_Month_Fees  'No of month',a.id,isnull(a.Term_Fee_I,0)+ISNULL(a.Term_Fee_II,0) 'Term' ,
0.00 'Addmission_Fee',c.month_fee*(isnull(a.No_Month_fees,0)) 'month_fee',isnull(a.uniform_fee,0) uniform_fee ,isnull(a.other_fee,0) other_fee,isnull(a.book_fee,0) book_fee,isnull(a.computer_fee,0) computer_fee ,isnull(a.latefee,0) 'latefee' 

from tblfeemaster a,tblstudentmaster b, tblbatchmaster c,tblcompanymaster d,tblclassmaster e
where a.applicant_no = b.Student_Code and isnull(Receipt_Amount,0)!=0 and isnull(isbounced,0)!=1 and convert(varchar,a.batch_code)=convert(varchar,c.batchcode) and ISNULL(a.Cheque_DD_No, 0) != 0
and batch_for=a.class_id and e.class_name=a.class_Id and a.division=e.division and a.acadmic_year=e.acadmic_year and a.Acadmic_Year=d.CompanyCode and a.acadmic_year=c.acadmic_year
and a.class_id=e.class_name 
{0} {3} order by date", condition, Convert.ToInt32(HttpContext.Current.Session["Year"]), condition1, usercondition); 
            }
            else   //both
            {
                 selectstatement = string.Format(@"select distinct receipt_no 'Receipt No',gr_number 'GR No',applicant_type
'Student Code',a.roll_number 'Roll No',surname+' '+name+' '+father_name as 'Name',(isnull(fee_paid,0)+ISNULL(charityfee,0)) 'Amount',acadmicyear 'Year',convert(varchar,a.Created_On,101) 'Date',
'ADMISSION' 'Fee Type',a.Batch_Code,Roman_Keyword+'/'+a.Division 'Std',a.isrenewed,a.Acadmic_Year,'SCHOOL' INSTITUTE, case when Cheque_DD_No!=0 then 'Cheque / '+Cheque_DD_No when Cheque_DD_No=0 then 'Cash' end 'payment',
a.No_Month_Fees  'No of month',a.id,isnull(a.Term_Fee_I,0)+ISNULL(a.Term_Fee_II,0) 'Term',
a.Addmission_Fee, b.month_fee*(a.No_Month_Fees) 'month_fee',isnull(a.uniform_fee,0) uniform_fee,0.00 'other_fee',isnull(a.book_fee,0) book_fee,isnull(a.computer_fee,0) computer_fee,isnull(a.latefees,0) 'latefee'  
from tbladmissionfeemaster a,tblbatchmaster b, tblcompanymaster c ,tblclassmaster d 
where a.Acadmic_Year = c.CompanyCode and a.acadmic_year=b.acadmic_year and a.acadmic_year=d.acadmic_year and a.batch_code=b.batchcode and b.BatchCode=d.BatchCode and
fee_paid != '0.00' and a.class_name=d.class_name and batch_for=a.class_name  and  a.Division=d.division   {2} {3}  {4}
 
union all
select distinct receipt_no 'Receipt No',a.gr_number 'GR No',convert(varchar,applicant_no) 'Student Code',a.roll_number 'Roll No',
surname+' '+name+' '+father_name as 'Name',receipt_amount 'Amount' ,acadmicyear 'Year',convert(varchar,a.Created_On,101) 'Date',
case when Fee_Type=5 then 'UNIFORM' when Fee_Type=3 then 'COMPUTER' when Fee_Type=6 then 'BOOK' when Fee_Type=7 then 'ADDITIONAL' when Fee_Type=8 then 'Transfer' 
when Fee_Type=9 then 'FEE'  when Fee_Type=10 then 'DANCE' when Fee_Type=11 then 'BUS' when Fee_Type=14 then 'OTHER' when Fee_Type=16 then 'LIBRARY FINE' 
END	 'Fee Type',a.Batch_Code,Roman_Keyword+'/'+a.Division 'Std',a.gr_number 'GR No',a.Acadmic_Year,'SCHOOL' INSTITUTE,case when Cheque_DD_No!=0 then 'Cheque / '+Cheque_DD_No when Cheque_DD_No=0 then 'Cash' end 'payment',a.No_Month_Fees  'No of month',a.id,isnull(a.Term_Fee_I,0)+ISNULL(a.Term_Fee_II,0) 'Term' ,
0.00 'Addmission_Fee',c.month_fee*(isnull(a.No_Month_fees,0)) 'month_fee',isnull(a.uniform_fee,0) uniform_fee ,isnull(a.other_fee,0) other_fee,isnull(a.book_fee,0) book_fee,isnull(a.computer_fee,0) computer_fee ,isnull(a.latefee,0) 'latefee' 

from tblfeemaster a,tblstudentmaster b, tblbatchmaster c,tblcompanymaster d,tblclassmaster e
where a.applicant_no = b.Student_Code and isnull(Receipt_Amount,0)!=0 and isnull(isbounced,0)!=1 and convert(varchar,a.batch_code)=convert(varchar,c.batchcode) 
and batch_for=a.class_id and e.class_name=a.class_Id and a.division=e.division and a.acadmic_year=e.acadmic_year and a.Acadmic_Year=d.CompanyCode and a.acadmic_year=c.acadmic_year
and a.class_id=e.class_name 
{0} {3} {4}order by date", condition, Convert.ToInt32(HttpContext.Current.Session["Year"]), condition1, usercondition, datecondition); 

            }

            
            decimal Cash = 0, Cheque = 0;
            DataTable dtadmission = operation.GetTable4Command(selectstatement);
            if (dtadmission.Rows.Count > 0)
            {

                dtadmission.Columns.AddRange(new DataColumn[]{
                    new DataColumn("Month"),
                    });
                DataRow row1 = dtadmission.NewRow();
        
            }
                //data = dtadmission.DefaultView.ToTable(true, "Sr", "Receipt No", "Date", "Student Code", "Name", "Std", "Roll No", "Fee Type", "Amount");
                data = dtadmission.DefaultView.ToTable(true, "Date", "receipt no", "Name", "Std", "payment", "Addmission_Fee", "Term", "month_fee", "uniform_fee", "book_fee", "other_fee","latefee", "Batch_Code");
                HttpContext.Current.Session["dt"] = data;

                decimal totalAmount = 0, totalAdmission = 0, totaluniform = 0, totalbook = 0, totalotherfee = 0, totalGrandTuition = 0, totalGrandTermI = 0, totalGrandlatefee=0;
                BusinessEntities bussiness = null;

                foreach (DataRow row in dtadmission.Rows)
                {
                    bussiness = new BusinessEntities();
                    //string terms = "";
                    DateTime dt = DateTime.ParseExact(Convert.ToString(row["date"]).ToString(), "MM/dd/yyyy", CultureInfo.InvariantCulture);

                    string s = dt.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
                    //bussiness.Date = Convert.ToString(row["date"]);
                 
                        bussiness.Date = s;
                      //  bussiness.Acadmicyear = Convert.ToString(row["year"]).ToUpper();
                    //    bussiness.RollNumber = Convert.ToInt32(row["Roll No"]);
                        bussiness.ReceiptNo = Convert.ToInt16(row["receipt no"]);
                        bussiness.strClass = Convert.ToString(row["Std"]);
                       bussiness.BatchCode = Convert.ToString(row["Batch_Code"]);
                        bussiness.GRNumber = Convert.ToString(row["Gr No"]).ToUpper();
                       // bussiness.PaidFee = Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);
                        //totalAmount += Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);
                        bussiness.Name = Convert.ToString(row["Name"]).ToUpper();
                       // bussiness.strClass = Convert.ToString(row["student code"]).ToUpper();
                       // bussiness.Remarks = Convert.ToString(row["fee type"]);
                       // bussiness.institute = Convert.ToString(row["INSTITUTE"]);
                        bussiness.AdmissionFee = Convert.ToDecimal(row["Addmission_Fee"]);
                        bussiness.GrandIDCard = Convert.ToDecimal(row["book_fee"]);
                        bussiness.calenderfee = Convert.ToDecimal(row["uniform_fee"]);
                        bussiness.OtherFee = Convert.ToDecimal(row["other_fee"]);
                        bussiness.TermFee1 = Convert.ToDecimal(row["Term"]);
                        bussiness.monthfee = Convert.ToDecimal(row["month_fee"] == "" ? "0" : row["month_fee"]);

                        bussiness.lateFee = Convert.ToDecimal(Convert.ToString(row["latefee"]) == "" ? "0.00" : row["latefee"]);
                        
                       if (Convert.ToString(row["payment"]).ToLower() == "cash")
                            Cash += Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);
                        else 
                            Cheque += Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);
                       // bussiness.ChequeNo = Convert.ToInt32(row["Cheque_DD_No"]);
                         bussiness.NewAmount = Cash;
                        bussiness.NEWAmount = Cheque;
                       // bussiness.Address = terms;
                       // bussiness.Destination = admin_type;
                        bussiness.TotalFee = totalAmount;
                        bussiness.Source = Convert.ToString(row["payment"]);
                   // bussiness.Mother_Office_Address = Convert.ToString(row["Month"] == DBNull.Value ? "" : row["Month"]);
                        ilist.Add(bussiness);
                        totalAdmission += Convert.ToDecimal(row["Addmission_Fee"] == "" ? 0 : row["Addmission_Fee"]);
                        bussiness.ExamFee = totalAdmission;
                        totaluniform += Convert.ToDecimal(row["uniform_fee"] == "" ? 0 : row["uniform_fee"]);
                        bussiness.UniformFee = totaluniform;
                        totalbook += Convert.ToDecimal(row["book_fee"] == "" ? 0 : row["book_fee"]);
                        bussiness.bookfees = totalbook;
                        totalotherfee += Convert.ToDecimal(row["other_fee"] == "" ? 0 : row["other_fee"]);
                        bussiness.GrandOther = totalotherfee;

                        totalGrandlatefee += Convert.ToDecimal(row["latefee"] == DBNull.Value ? 0 : row["latefee"]);
                        bussiness.latefee1 = totalGrandlatefee;

                        totalGrandTuition += Convert.ToDecimal(row["month_fee"] == "" ? 0 : row["month_fee"]);
                        bussiness.TutionFee = totalGrandTuition;
                        totalGrandTermI += Convert.ToDecimal(row["Term"] == "" ? 0 : row["Term"]);
                        bussiness.TermFee = totalGrandTermI;


                }
            }

    
        catch (Exception)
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

            //GET TRANSFER & CANCELLATION REFUND AMOUNT DETAILS
            DataTable dtTFCF = operation.GetTable4Command(
            string.Format(@"SELECT ROW_NUMBER() over(order by a.created_on) as Sr, b.receipt_no 'Receipt No',gr_number 'GR No',b.Applicant_type 'Student Code',b.roll_number 'Roll No',
surname+' '+name+' '+father_name as 'Name',fee_refund 'Amount',acadmicyear 'Year',convert(varchar,a.Created_On,103) 'Date','Cash' 'payment',
'CF' 'Fee Type',c.BatchCode,a.created_on,isnull(istransfer,0) istransfer,a.Acadmic_Year,Roman_Keyword+'/'+b.Division 'Std'
FROM tbladmissioncancellationdetails a,tbladmissionfeemaster b,tblbatchmaster c,tblcompanymaster d,tblclassmaster e
WHERE  b.Acadmic_Year = d.CompanyCode and c.batchcode=b.batch_code and b.division=e.division and b.class_name=e.class_name and  b.Acadmic_Year=c.Acadmic_Year  and  
b.class_name=c.batch_for and a.Acadmic_Year=c.Acadmic_Year  and isnull(fee_refund,0) !='0.00'  {0} {1}", condition, orderClause));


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
            Reports_Datewisedailycollection dr = new Reports_Datewisedailycollection();

            DataTable dtadmission1 = (DataTable)HttpContext.Current.Session["dt1"];
            DataTable dtadmission2 = (DataTable)HttpContext.Current.Session["dt2"];
            DataTable dtadmission3 = (DataTable)HttpContext.Current.Session["dt3"];
            DataTable dtadmission4 = (DataTable)HttpContext.Current.Session["dt4"];

            dr.createhtmlDatewisedailycollection(dtadmission,dtadmission1, dtadmission2, dtadmission3, dtadmission4, "DatewisedailycollectionRegister", "Daily Collection Register", 0);

            //  operation.createhtmlDailyCollection(dtadmission, dtnew, "DailyCollectionRegister", "Daily Collection Register", 0);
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
        DateTime datestart = new DateTime();
          DataTable dtadmission1 =new DataTable ();
          string Month = "";
          string Month1 = "";
        DataTable data1 = new DataTable();
        DateTime dateend = new DateTime();
        string condition = "", condition1 = "", usercondition = "", selectstatement="";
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

            if (modeofpay == "1") //cash
            {
                selectstatement = string.Format(@"select distinct receipt_no 'Receipt No',gr_number 'GR No',applicant_type
'Student Code',a.roll_number 'Roll No',surname+' '+name+' '+father_name as 'Name',(isnull(fee_paid,0)+ISNULL(charityfee,0)) 'Amount',acadmicyear 'Year',convert(varchar,a.Created_On,101) 'Date',
'ADMISSION' 'Fee Type',a.Batch_Code,Roman_Keyword+'/'+a.Division 'Std',a.isrenewed,a.Acadmic_Year,'SCHOOL' INSTITUTE, case when Cheque_DD_No!=0 then 'Cheque / '+Cheque_DD_No when Cheque_DD_No=0 then 'Cash' end 'payment',a.No_Month_Fees  'No of month',a.id,isnull(a.Term_Fee_I,0)+ISNULL(a.Term_Fee_II,0) 'Term',
a.Addmission_Fee, b.month_fee*(a.No_Month_Fees) 'month_fee',isnull(a.uniform_fee,0) uniform_fee,0.00 'other_fee',isnull(a.book_fee,0) book_fee,isnull(a.latefees,0) 'latefee'  
from tbladmissionfeemaster a,tblbatchmaster b, tblcompanymaster c ,tblclassmaster d 
where a.Acadmic_Year = c.CompanyCode and a.acadmic_year=b.acadmic_year and a.acadmic_year=d.acadmic_year and a.batch_code=b.batchcode and b.BatchCode=d.BatchCode and
fee_paid != '0.00' and a.class_name=d.class_name and batch_for=a.class_name and  a.Division=d.division and ISNULL(a.Cheque_DD_No, 0) = 0 and ISNULL(a.Bank_Name,'')='' and ISNULL(a.Branch,'')='' {0} {2} {3}
union all                                                                                               
select distinct receipt_no 'Receipt No',a.gr_number 'GR No',convert(varchar,applicant_no) 'Student Code',a.roll_number 'Roll No',
surname+' '+name+' '+father_name as 'Name',receipt_amount 'Amount' ,acadmicyear 'Year',convert(varchar,a.Created_On,101) 'Date',
case when Fee_Type=5 then 'UNIFORM' when Fee_Type=3 then 'COMPUTER' when Fee_Type=6 then 'BOOK' when Fee_Type=7 then 'ADDITIONAL' when Fee_Type=8 then 'Transfer' 
when Fee_Type=9 then 'FEE'  when Fee_Type=10 then 'DANCE' when Fee_Type=11 then 'BUS' when Fee_Type=14 then 'OTHER' when Fee_Type=16 then 'LIBRARY FINE' 
END	 'Fee Type',a.Batch_Code,Roman_Keyword+'/'+a.Division 'Std',a.gr_number 'GR No',a.Acadmic_Year,'SCHOOL' INSTITUTE,case when Cheque_DD_No!=0 then 'Cheque / '+Cheque_DD_No when Cheque_DD_No=0 then 'Cash' end 'payment',a.No_Month_Fees  'No of month',a.id,isnull(a.Term_Fee_I,0)+ISNULL(a.Term_Fee_II,0) 'Term' ,
0.00 'Addmission_Fee',c.month_fee*(isnull(a.No_Month_fees,0)) 'month_fee',isnull(a.uniform_fee,0) uniform_fee ,isnull(a.other_fee,0) other_fee,isnull(a.book_fee,0) book_fee,isnull(a.latefee,0) 'latefee'  
from tblfeemaster a,tblstudentmaster b, tblbatchmaster c,tblcompanymaster d,tblclassmaster e
where a.applicant_no = b.Student_Code and isnull(Receipt_Amount,0)!=0 and isnull(isbounced,0)!=1 and convert(varchar,a.batch_code)=convert(varchar,c.batchcode) and ISNULL(a.Cheque_DD_No, 0) = 0 and ISNULL(a.Bank_Name,'')='' and ISNULL(a.Branch,'')='' 
and batch_for=a.class_id and e.class_name=a.class_Id and a.division=e.division and a.acadmic_year=e.acadmic_year and a.Acadmic_Year=d.CompanyCode and a.acadmic_year=c.acadmic_year
and a.class_id=e.class_name 
{0} {3} order by date", condition, Convert.ToInt32(HttpContext.Current.Session["Year"]), condition1, usercondition);
            }
            else if (modeofpay == "2") //cheque
            {
                selectstatement = string.Format(@"select distinct receipt_no 'Receipt No',gr_number 'GR No',applicant_type
'Student Code',a.roll_number 'Roll No',surname+' '+name+' '+father_name as 'Name',(isnull(fee_paid,0)+ISNULL(charityfee,0)) 'Amount',acadmicyear 'Year',convert(varchar,a.Created_On,101) 'Date',
'ADMISSION' 'Fee Type',a.Batch_Code,Roman_Keyword+'/'+a.Division 'Std',a.isrenewed,a.Acadmic_Year,'SCHOOL' INSTITUTE, case when Cheque_DD_No!=0 then 'Cheque / '+Cheque_DD_No when Cheque_DD_No=0 then 'Cash' end 'payment',a.No_Month_Fees  'No of month',a.id,isnull(a.Term_Fee_I,0)+ISNULL(a.Term_Fee_II,0) 'Term',
a.Addmission_Fee, b.month_fee*(a.No_Month_Fees) 'month_fee',isnull(a.uniform_fee,0) uniform_fee,0.00 'other_fee',isnull(a.book_fee,0) book_fee,isnull(a.latefees,0) 'latefee'  
from tbladmissionfeemaster a,tblbatchmaster b, tblcompanymaster c ,tblclassmaster d 
where a.Acadmic_Year = c.CompanyCode and a.acadmic_year=b.acadmic_year and a.acadmic_year=d.acadmic_year and a.batch_code=b.batchcode and b.BatchCode=d.BatchCode and
fee_paid != '0.00' and a.class_name=d.class_name and batch_for=a.class_name and  a.Division=d.division and ISNULL(a.Cheque_DD_No, 0) != 0  {0} {2} {3}
union all                                                                                               
select distinct receipt_no 'Receipt No',a.gr_number 'GR No',convert(varchar,applicant_no) 'Student Code',a.roll_number 'Roll No',
surname+' '+name+' '+father_name as 'Name',receipt_amount 'Amount' ,acadmicyear 'Year',convert(varchar,a.Created_On,101) 'Date',
case when Fee_Type=5 then 'UNIFORM' when Fee_Type=3 then 'COMPUTER' when Fee_Type=6 then 'BOOK' when Fee_Type=7 then 'ADDITIONAL' when Fee_Type=8 then 'Transfer' 
when Fee_Type=9 then 'FEE'  when Fee_Type=10 then 'DANCE' when Fee_Type=11 then 'BUS' when Fee_Type=14 then 'OTHER' when Fee_Type=16 then 'LIBRARY FINE' 
END	 'Fee Type',a.Batch_Code,Roman_Keyword+'/'+a.Division 'Std',a.gr_number 'GR No',a.Acadmic_Year,'SCHOOL' INSTITUTE,case when Cheque_DD_No!=0 then 'Cheque / '+Cheque_DD_No when Cheque_DD_No=0 then 'Cash' end 'payment',a.No_Month_Fees  'No of month',a.id,isnull(a.Term_Fee_I,0)+ISNULL(a.Term_Fee_II,0) 'Term' ,
0.00 'Addmission_Fee',c.month_fee*(isnull(a.No_Month_fees,0)) 'month_fee',isnull(a.uniform_fee,0) uniform_fee ,isnull(a.other_fee,0) other_fee,isnull(a.book_fee,0) book_fee,isnull(a.latefee,0) 'latefee'  
from tblfeemaster a,tblstudentmaster b, tblbatchmaster c,tblcompanymaster d,tblclassmaster e
where a.applicant_no = b.Student_Code and isnull(Receipt_Amount,0)!=0 and isnull(isbounced,0)!=1 and convert(varchar,a.batch_code)=convert(varchar,c.batchcode) and ISNULL(a.Cheque_DD_No, 0) !=0
and batch_for=a.class_id and e.class_name=a.class_Id and a.division=e.division and a.acadmic_year=e.acadmic_year and a.Acadmic_Year=d.CompanyCode and a.acadmic_year=c.acadmic_year
and a.class_id=e.class_name 
{0} {3} order by date", condition, Convert.ToInt32(HttpContext.Current.Session["Year"]), condition1, usercondition);
            }
            else   //both
            {
                selectstatement = string.Format(@"select distinct receipt_no 'Receipt No',gr_number 'GR No',applicant_type
'Student Code',a.roll_number 'Roll No',surname+' '+name+' '+father_name as 'Name',(isnull(fee_paid,0)+ISNULL(charityfee,0)) 'Amount',acadmicyear 'Year',convert(varchar,a.Created_On,101) 'Date',
'ADMISSION' 'Fee Type',a.Batch_Code,Roman_Keyword+'/'+a.Division 'Std',a.isrenewed,a.Acadmic_Year,'SCHOOL' INSTITUTE, case when Cheque_DD_No!=0 then 'Cheque / '+Cheque_DD_No when Cheque_DD_No=0 then 'Cash' end 'payment',a.No_Month_Fees  'No of month',a.id,isnull(a.Term_Fee_I,0)+ISNULL(a.Term_Fee_II,0) 'Term',
a.Addmission_Fee, b.month_fee*(a.No_Month_Fees) 'month_fee',isnull(a.uniform_fee,0) uniform_fee,0.00 'other_fee',isnull(a.book_fee,0) book_fee,isnull(a.latefees,0) 'latefee'  
from tbladmissionfeemaster a,tblbatchmaster b, tblcompanymaster c ,tblclassmaster d 
where a.Acadmic_Year = c.CompanyCode and a.acadmic_year=b.acadmic_year and a.acadmic_year=d.acadmic_year and a.batch_code=b.batchcode and b.BatchCode=d.BatchCode and
fee_paid != '0.00' and a.class_name=d.class_name and batch_for=a.class_name and  a.Division=d.division {0} {2} {3}
union all                                                                                               
select distinct receipt_no 'Receipt No',a.gr_number 'GR No',convert(varchar,applicant_no) 'Student Code',a.roll_number 'Roll No',
surname+' '+name+' '+father_name as 'Name',receipt_amount 'Amount' ,acadmicyear 'Year',convert(varchar,a.Created_On,101) 'Date',
case when Fee_Type=5 then 'UNIFORM' when Fee_Type=3 then 'COMPUTER' when Fee_Type=6 then 'BOOK' when Fee_Type=7 then 'ADDITIONAL' when Fee_Type=8 then 'Transfer' 
when Fee_Type=9 then 'FEE'  when Fee_Type=10 then 'DANCE' when Fee_Type=11 then 'BUS' when Fee_Type=14 then 'OTHER' when Fee_Type=16 then 'LIBRARY FINE' 
END	 'Fee Type',a.Batch_Code,Roman_Keyword+'/'+a.Division 'Std',a.gr_number 'GR No',a.Acadmic_Year,'SCHOOL' INSTITUTE,case when Cheque_DD_No!=0 then 'Cheque / '+Cheque_DD_No when Cheque_DD_No=0 then 'Cash' end 'payment',a.No_Month_Fees  'No of month',a.id,isnull(a.Term_Fee_I,0)+ISNULL(a.Term_Fee_II,0) 'Term' ,
0.00 'Addmission_Fee',c.month_fee*(isnull(a.No_Month_fees,0)) 'month_fee',isnull(a.uniform_fee,0) uniform_fee ,isnull(a.other_fee,0) other_fee,isnull(a.book_fee,0) book_fee,isnull(a.latefee,0) 'latefee'  
from tblfeemaster a,tblstudentmaster b, tblbatchmaster c,tblcompanymaster d,tblclassmaster e
where a.applicant_no = b.Student_Code and isnull(Receipt_Amount,0)!=0 and isnull(isbounced,0)!=1 and convert(varchar,a.batch_code)=convert(varchar,c.batchcode) 
and batch_for=a.class_id and e.class_name=a.class_Id and a.division=e.division and a.acadmic_year=e.acadmic_year and a.Acadmic_Year=d.CompanyCode and a.acadmic_year=c.acadmic_year
and a.class_id=e.class_name 
{0} {3} order by date", condition, Convert.ToInt32(HttpContext.Current.Session["Year"]), condition1, usercondition);
            }

          
            decimal Cash = 0, Cheque = 0;
        

             dtadmission1 = op.GetTable4Command(selectstatement);

            if (dtadmission1.Rows.Count > 0)
            //{


            //    dtadmission1.Columns.AddRange(new DataColumn[]{
            //        new DataColumn("Month"),
            //        });
            //    DataRow row1 = dtadmission1.NewRow();
            //    foreach (DataRow dr in dtadmission1.Rows)
            //    {

            //        if (Convert.ToString(dr["Fee Type"]).ToUpper() == "ADMISSION")
            //        {
            //            Int32 intMonth = Convert.ToInt32(Convert.ToString(dr["No of month"]) == "" ? "0" : Convert.ToString(dr["No of month"]));
            //            if (intMonth != 0)
            //                Month = op.GetMonth(6);
            //            for (int i = 0; i < intMonth; i++)
            //            {
            //                if (i == intMonth - 1)
            //                    if (intMonth <= 6)
            //                    {
            //                        if ((i + 6) != 6)
            //                            Month = Month + "-" + op.GetMonth(i + 6) + "|" + intMonth;
            //                    }
            //                    else
            //                        Month = Month + "-" + op.GetMonth(i - 6) + "|" + intMonth;
            //            }
            //        }
            //        else if (Convert.ToString(dr["Fee Type"]) == "TU/CM/T-II/EX/IN")
            //        {
            //            string previousmonth = op.ExecuteScalar4Command(string.Format(@"select isnull(No_Month_Fees,0) from tbladmissionfeemaster where applicant_type='{0}' and acadmic_year={1} and isnull(iscancelled,0)=0", Convert.ToInt32(dr["student code"]), Convert.ToInt32(HttpContext.Current.Session["Year"])));
            //            string NoofMonth_fee = op.ExecuteScalar4Command(string.Format(@"select sum(No_Month_Fees) from  tblfeemaster where applicant_no={0} and fee_type=9 and acadmic_year={1} and id<{2}", Convert.ToInt32(dr["student code"]), Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dr["id"])));
            //            Int32 NMonth = Convert.ToInt32(NoofMonth_fee == "" ? "0" : NoofMonth_fee);
            //            Int32 PMonth = Convert.ToInt32(previousmonth == "" ? "0" : previousmonth) + NMonth;
            //            Int32 intMonth = PMonth + Convert.ToInt32(Convert.ToString(dr["No of month"]) == "" ? "0" : Convert.ToString(dr["No of month"]));

            //            if (intMonth <= 6)
            //            {
            //                Month = op.GetMonth(PMonth + 6);
            //                if (((PMonth + 6) + (Convert.ToInt32(Convert.ToString(Convert.ToString(dr["No of month"])) == "" ? "0" : Convert.ToString(Convert.ToString(dr["No of month"]))) - 1)) != PMonth + 6)
            //                    Month = Month + "-" + op.GetMonth(PMonth + 6 + Convert.ToInt32(Convert.ToString(Convert.ToString(dr["No of month"])) == "" ? "0" : Convert.ToString(Convert.ToString(dr["No of month"]))) - 1);
            //            }
            //            else
            //            {
            //                intMonth = PMonth + 6;

            //                     if (intMonth <= 6)
            //                {
            //                    Month = op.GetMonth(PMonth + 6);
            //                    if (((PMonth + 6) + (Convert.ToInt32(Convert.ToString(Convert.ToString(dr["No of month"])) == "" ? "0" : Convert.ToString(Convert.ToString(dr["No of month"]))) - 1)) != PMonth + 6)
            //                        Month = Month + "-" + op.GetMonth(PMonth + 6 + Convert.ToInt32(Convert.ToString(Convert.ToString(dr["No of month"])) == "" ? "0" : Convert.ToString(Convert.ToString(dr["No of month"]))) - 1);
            //                }
            //                else
            //                {
            //                    if (intMonth > 12)
            //                        Month = op.GetMonth(intMonth - 12);
            //                    else
            //                        Month = op.GetMonth(intMonth);
            //                    int MonthNew = Convert.ToInt32(Convert.ToString(Convert.ToString(dr["No of month"])) == "" ? "0" : Convert.ToString(Convert.ToString(dr["No of month"])));
            //                    for (int i = intMonth + 1; i < MonthNew + intMonth; i++)
            //                    {
            //                        if (i == (MonthNew + intMonth) - 1)
            //                        {
            //                            if (i > 12)
            //                                Month = Month + "-" + op.GetMonth(i - 12);
            //                            else
            //                                Month = Month + "-" + op.GetMonth(i);

            //                        }
            //                    }
            //                }
                        //}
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
                //    }
                //    if (Month.Length == 6)
                //        Month = Month.Remove(0, 1);

                //    dr["Month"] = Month;
                //    Month = "";
                //}
        

                //data = dtadmission.DefaultView.ToTable(true, "Sr", "Receipt No", "Date", "Student Code", "Name", "Std", "Roll No", "Fee Type", "Amount");
                data1 = dtadmission1.DefaultView.ToTable(true, "Name", "Std","GR No", "Receipt No", "Date", "Term", "month_fee", "Addmission_Fee", "book_Fee", "uniform_Fee", "other_Fee","latefee", "payment");
                HttpContext.Current.Session["dt1"] = data1;

                decimal totalAmount = 0, totalAdmission = 0, totaluniform = 0, totalbook = 0, totalotherfee = 0, totalGrandTuition = 0, totalGrandTermI = 0, totalGrandlatefee=0;
                BusinessEntities bussiness = null;

                foreach (DataRow row in dtadmission1.Rows)
                {
                    bussiness = new BusinessEntities();
                    //string terms = "";
                    DateTime dt = DateTime.ParseExact(Convert.ToString(row["date"]).ToString(), "MM/dd/yyyy", CultureInfo.InvariantCulture);

                    string s = dt.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
                    //bussiness.Date = Convert.ToString(row["date"]);

                    bussiness.Date = s;
                    //  bussiness.Acadmicyear = Convert.ToString(row["year"]).ToUpper();
                    //    bussiness.RollNumber = Convert.ToInt32(row["Roll No"]);
                    bussiness.ReceiptNo = Convert.ToInt16(row["receipt no"]);
                    bussiness.strClass = Convert.ToString(row["Std"]);
                    //  bussiness.BatchCode = Convert.ToString(row["Batch_Code"]);
                    bussiness.GRNumber = Convert.ToString(row["Gr No"]).ToUpper();
                    // bussiness.PaidFee = Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);
                    //totalAmount += Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);
                    bussiness.Name = Convert.ToString(row["Name"]).ToUpper();
                    // bussiness.strClass = Convert.ToString(row["student code"]).ToUpper();
                    // bussiness.Remarks = Convert.ToString(row["fee type"]);
                    // bussiness.institute = Convert.ToString(row["INSTITUTE"]);
                    bussiness.AdmissionFee = Convert.ToDecimal(row["Addmission_Fee"]);
                    bussiness.GrandIDCard = Convert.ToDecimal(row["book_fee"]);
                    bussiness.calenderfee = Convert.ToDecimal(row["uniform_fee"]);
                    bussiness.OtherFee = Convert.ToDecimal(row["other_fee"]);
                    bussiness.TermFee1 = Convert.ToDecimal(row["Term"]);
                    bussiness.monthfee = Convert.ToDecimal(row["month_fee"] == "" ? "0" : row["month_fee"]);

                    bussiness.lateFee = Convert.ToDecimal(Convert.ToString(row["latefee"]) == "" ? "0.00" : row["latefee"]);

                    if (Convert.ToString(row["payment"]).ToLower() == "cash")
                        Cash += Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);
                    else
                        Cheque += Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);
                    // bussiness.ChequeNo = Convert.ToInt32(row["Cheque_DD_No"]);
                    bussiness.NewAmount = Cash;
                    bussiness.NEWAmount = Cheque;
                    // bussiness.Address = terms;
                    // bussiness.Destination = admin_type;
                    bussiness.TotalFee = totalAmount;
                    bussiness.Source = Convert.ToString(row["payment"]);
                    // bussiness.Mother_Office_Address = Convert.ToString(row["Month"] == DBNull.Value ? "" : row["Month"]);
                    ilist.Add(bussiness);
                    totalAdmission += Convert.ToDecimal(row["Addmission_Fee"] == "" ? 0 : row["Addmission_Fee"]);
                    bussiness.ExamFee = totalAdmission;
                    totaluniform += Convert.ToDecimal(row["uniform_fee"] == "" ? 0 : row["uniform_fee"]);
                    bussiness.UniformFee = totaluniform;
                    totalbook += Convert.ToDecimal(row["book_fee"] == "" ? 0 : row["book_fee"]);
                    bussiness.bookfees = totalbook;
                    totalotherfee += Convert.ToDecimal(row["other_fee"] == "" ? 0 : row["other_fee"]);
                    bussiness.GrandOther = totalotherfee;

                    totalGrandTuition += Convert.ToDecimal(row["month_fee"] == "" ? 0 : row["month_fee"]);
                    bussiness.TutionFee = totalGrandTuition;
                    totalGrandTermI += Convert.ToDecimal(row["Term"] == "" ? 0 : row["Term"]);
                    bussiness.TermFee = totalGrandTermI;

                    totalGrandlatefee += Convert.ToDecimal(row["latefee"] == "" ? 0 : row["latefee"]);
                    bussiness.latefee1 = totalGrandlatefee;
                }
        }
    
        catch (Exception ex)
        {

        }
        return ilist;
    }
    public void createhtmlDatewisedailycollection(DataTable  dtadmission, DataTable dt1, DataTable dt2, DataTable dt3, DataTable dt4, string FileName, string HearderName, Int32 MinusColumn)
    {
        try
        {
            StringBuilder sb = new StringBuilder();
            string date = (string)HttpContext.Current.Session["date"];
            decimal Cash3 = 0, Cheque3 = 0;
            decimal Cash4 = 0, Cheque4 = 0;
            decimal Cash = 0, Cheque = 0;
            decimal Cash1 = 0, Cheque1 = 0;
            decimal Cash2 = 0, Cheque2 = 0;
            decimal total1 = 0, total2 = 0, total3 = 0,total4=0;
            string strg = "";
            sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            sb.Append("<font style='font-size:11.0pt; font-family:Calibri;'>");
            sb.Append("<BR><BR><BR>");
            //decimal Total = 0, CancelTotal = 0, Total2 = 0, Total3 = 0, Total4 = 0;
           // int count = 1;
            decimal total = 0, admission = 0, term = 0, month = 0, uniform = 0, book = 0, other = 0,latefee=0;

            decimal termc = 0, monthc = 0, admissionc = 0, bookc = 0, uniformc = 0, otherc = 0, latefeec = 0;

            decimal termch = 0, monthch = 0, admissionch = 0, bookch = 0, uniformch = 0, otherch = 0, latefeech = 0;
            sb.Append("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:11.0pt; font-family:Calibri; background:white; margin:0px auto;'> <TR>");
            OperationClass operation = new OperationClass();
            string Address = operation.ExecuteScalar4Command("select upper(Address) from tblcompanymaster where Isselected=1");
            string SchoolName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");
            string Acadmicyear = operation.ExecuteScalar4Command("select (acadmicyear) from tblcompanymaster where Isselected=1");
            var str = Address.Split(','); string a = "", b = "";
            for (int ie = 0; ie < str.Length; ie++)
            {
                if (ie > 2)
                    b = b + " " + str[ie];
                else if (ie < 3)
                    a = a + " " + str[ie];
            }
            if (Convert.ToString(dtadmission.Rows[0]["Batch_Code"]) == "PRE-PRIMARY")
            {
                sb.Append("<Table border='0' cellspacing='0' cellpadding='0' style='font-size:10.5pt; font-family:calibri; width:100%;background:white;'>");
                sb.Append("<Tr><Td align='right' rowspan='3' style='margin:0px;'></td>");
                //sb.Append(@"<Td style='text-align:left;margin:0px; '><font style='font-size:algerian; marin:0px;'>&emsp;" + HttpContext.Current.Session["trust"].ToString() + @"</font><br/>
                sb.Append(@"<Td style='text-align:center;margin:0px; '><font style='font-size:algerian; marin:0px;'>&emsp;&emsp;&emsp;</font><br/>
                  <font style='font-size:14.0pt;text-align:center; font-family:cooper black; marin:0px;color:blue'>&emsp;OUR LADY OF HEALTH CHURCH,VERSOVA</font></Td>");
               // sb.Append("<tr><Td style='word-wrap: break-word; font-size:15.0pt; margin-top:0px; text-align:center;'>&emsp;&emsp;" + System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(Convert.ToString(a)) + "</Td></Tr>");
             //   sb.Append("<tr><Td style='word-wrap: break-word; margin-top:0px;'>&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;" + System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(Convert.ToString(b)) + "</Td></Tr>");
                sb.Append("</td></tr></Table>");
            }
            else
            {
                sb.Append("<Table border='0' cellspacing='0' cellpadding='0' style='font-size:10.5pt; font-family:calibri; width:100%;background:white;'>");
                sb.Append("<Tr><Td align='right' rowspan='3' style='margin:0px;'>");
               // sb.Append("<img style='width:85px; margin:0px; height:80px;' src=\"" + operation.MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/Picture3.png")) + "\"/></td>");
                //sb.Append(@"<Td style='text-align:left;margin:0px; '><font style='font-size:algerian; marin:0px;'>&emsp;" + HttpContext.Current.Session["trust"].ToString() + @"</font><br/>
                sb.Append("<div align='center' style='width:1132px; font-size:21px; color:blue; font-weight:bold; font-family:algerian;'>" + SchoolName + "</div>");
                sb.Append("<div align='center' style='width:1140px; font-size:15px; font-weight:bold; font-family:calibri;'>" + Address + "</div>");
                sb.Append("<tr><Td style='word-wrap: break-word; margin-top:0px;'>&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;" + System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(Convert.ToString(b)) + "</Td></Tr>");
                sb.Append("</td></tr></Table>");
            }
           
            sb.Append("<td>");
          
           // sb.Append("<div align='center' style='width:900px;font-weight:bold; font-family:calibri;'><font size='3px'>" + HearderName + "-" + date + "</font></div></td></tr>");
          
          


            if (dt1 == null  || dt2 == null || dt3 == null || dt4 == null)
            {

                if (dtadmission != null)
                {
                    Int32 columncount = dtadmission.Columns.Count - MinusColumn;
                    sb.Append("<Table border='1'  borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:11.0pt; font-family:Calibri; background:white; margin:0px auto;width:900px;'> <TR>");
                    if (dtadmission.Rows.Count <= 65536)
                    {
                        int count = 1;
                        // sb.Append("<TD colspan='" + (dt.Columns.Count + 1) + "'>");



                        sb.Append("</td></TR><tr><td colspan='14'  align='center'>" + dtadmission.Rows[0]["Batch_code"] + "</td></tr><TR>");
                        sb.Append("<td>Sr.No.</td>");
                        for (Int32 z = 0; z < columncount - 1; z++)
                        {
                            sb.Append("<Td align='center' style='font-weight:bold;'>");
                            sb.Append("<B>");
                            sb.Append(dtadmission.Columns[z].ColumnName);
                            sb.Append("</B>");
                            sb.Append("</Td>");
                        }
                        sb.Append("</TR>");

                        // Get DataTable Column's Row 
                        foreach (DataRow row in dtadmission.Rows)
                        {
                            //Write in new row 
                            sb.Append("<TR>");
                            sb.Append("<td>" + count + "</td>");
                            for (int i = 0; i <= columncount - 2; i++)
                            {
                                if (i == 6)
                                {
                                    sb.Append("<Td align='right'>");
                                    //Total2 += Convert.ToDecimal(row[i]);
                                }
                                else
                                    sb.Append("<Td align='left'>");
                                //if (i == 6)
                                //{
                                //    DateTime dtime = DateTime.ParseExact(Convert.ToString(row["date"]).ToString(), "MM/dd/yyyy", CultureInfo.InvariantCulture);

                                //    strg = dtime.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
                                //}
                                //if (Convert.ToString(row[7]).ToLower() == "cash" && i == 7)
                                //    Cash1 += Convert.ToDecimal(Convert.ToString(row[11]) == "" ? "0.00" : row[11]);
                                //else if (i == 7)
                                //    Cheque1 += Convert.ToDecimal(Convert.ToString(row[11]) == "" ? "0.00" : row[11]);


                                if (Convert.ToString(row[5]).ToLower() == "cash" && i == 6)
                                {
                                    admissionc += Convert.ToDecimal(row[i]);
                                }
                                else if (i == 6) { admissionch += Convert.ToDecimal(row[i]); }

                                if (Convert.ToString(row[5]).ToLower() == "cash" && i == 7)
                                {
                                    termc += Convert.ToDecimal(row[i]);
                                }
                                else if (i == 7) { termch += Convert.ToDecimal(row[i]); }

                                if (Convert.ToString(row[5]).ToLower() == "cash" && i == 8)
                                {
                                    monthc += Convert.ToDecimal(row[i]);
                                }
                                else if (i == 8) { monthch += Convert.ToDecimal(row[i]); }

                                if (Convert.ToString(row[5]).ToLower() == "cash" && i == 9)
                                {
                                    uniformc += Convert.ToDecimal(row[i]);
                                }
                                else if (i == 9) { uniformch += Convert.ToDecimal(row[i]); }

                                if (Convert.ToString(row[5]).ToLower() == "cash" && i == 10)
                                {
                                    bookc += Convert.ToDecimal(row[i]);
                                }
                                else if (i == 10) { bookch += Convert.ToDecimal(row[i]); }

                                if (Convert.ToString(row[5]).ToLower() == "cash" && i == 11)
                                {
                                    otherc += Convert.ToDecimal(row[i]);
                                }
                                else if (i == 11) { otherch += Convert.ToDecimal(row[i]); }

                                if (Convert.ToString(row[5]).ToLower() == "cash" && i == 12)
                                {
                                    latefeec += Convert.ToDecimal(row[i]);
                                }
                                else if (i == 12) { latefeech += Convert.ToDecimal(row[i]); }

                            


                                //if (i == 6)
                                //{
                                //    admission += Convert.ToDecimal(row[i]);
                                //}
                                //if (i == 7)
                                //{
                                //    term += Convert.ToDecimal(row[i]);
                                //}
                                //if (i == 8)
                                //{
                                //    month += Convert.ToDecimal(row[i]);
                                //}
                                //if (i == 9)
                                //{
                                //    uniform += Convert.ToDecimal(row[i]);
                                //}
                                //if (i == 10)
                                //{
                                //    book += Convert.ToDecimal(row[i]);
                                //}
                                //if (i == 11)
                                //{
                                //    other += Convert.ToDecimal(row[i]);
                                //}
                                //if (i == 12)
                                //{
                                //    latefee += Convert.ToDecimal(row[i]);
                                //}
                                //  total = admission + term + month + uniform + book + other;

                                sb.Append(row[i].ToString() == "" ? "-" : row[i].ToString());
                                sb.Append("</Td>");

                            }
                            sb.Append("</TR>");
                            count++;
                        }
                       // total = admission + term + month + uniform + book + other + latefee;
                        Cash = termc + monthc + admissionc + bookc + uniformc + otherc + latefeec;
                        Cheque = termch + monthch + admissionch + bookch + uniformch + otherch + latefeech;
                        total = Cash + Cheque;
                        //sb.Append("<TR>");
                        //sb.Append("<td colspan='7' align='center'><b>Total</b></TD><TD align='right'><b>" + admission + "</b></TD><TD align='right'><b>" + term + "</b></TD><TD align='right'><b>" + month + "</b></TD><TD align='right'><b>" + uniform + "</b></TD><TD align='right'><b>" + book + "</b></TD><TD align='right'><b>" + other + "</b></TD><TD align='right'><b>" + latefee + "</b></TD>");
                        //sb.Append("</TR>");
                         sb.Append("<TR>");
                         sb.Append("<Td style='text-align:center;font-weight:bold;' colspan='3'>Cash&emsp;&emsp;" + Cash + "</Td>");
                        sb.Append("<Td style='text-align:center;font-weight:bold;' colspan='5'>Cheque&emsp;&emsp;" + Cheque + "</Td>");
                         sb.Append("<Td style='text-align:center;font-weight:bold;' colspan='6'>Total&emsp;&emsp;" + total + "</Td>");
                        sb.Append("</TR>");
                        //sb.Append("<Td style='text-align:center;font-weight:bold;' colspan='3'>Cash&emsp;&emsp;" + Cash + "</Td>");
                       // sb.Append("<Td style='text-align:center;font-weight:bold;' colspan='5'>Cheque&emsp;&emsp;" + Cheque + "</Td>");
                        //sb.Append("<Td style='text-align:center;font-weight:bold;' colspan='5'>Total&emsp;&emsp;" + total + "</Td>");
                        sb.Append("</TR>");
                    }
                    sb.Append("</Table>");
                    sb.Append("</font>");
                }
            }

         else if (dt1.Rows.Count > 0 || dt2.Rows.Count > 0 || dt3.Rows.Count > 0 || dt4.Rows.Count>0)
            {
                if (dt1 == null && dt2 == null && dt3 == null && dt4 == null)
                {
                    if (dtadmission != null)
                    {
                        Int32 columncount = dtadmission.Columns.Count - MinusColumn;
                        sb.Append("<Table border='1'  borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:11.0pt; font-family:Calibri; background:white; margin:0px auto;width:900px;'> <TR>");
                        if (dtadmission.Rows.Count <= 65536)
                        {
                            int count = 1;
                            // sb.Append("<TD colspan='" + (dt.Columns.Count + 1) + "'>");



                            sb.Append("</td></TR><tr><td colspan='14'  align='center'>" + dtadmission.Rows[0]["Batch_code"] + "</td></tr><TR>");
                            sb.Append("<td>Sr.No.</td>");
                            for (Int32 z = 0; z < columncount - 1; z++)
                            {
                                sb.Append("<Td align='center' style='font-weight:bold;'>");
                                sb.Append("<B>");
                                sb.Append(dtadmission.Columns[z].ColumnName);
                                sb.Append("</B>");
                                sb.Append("</Td>");
                            }
                            sb.Append("</TR>");

                            // Get DataTable Column's Row 
                            foreach (DataRow row in dtadmission.Rows)
                            {
                                //Write in new row 
                                sb.Append("<TR>");
                                sb.Append("<td>" + count + "</td>");
                                for (int i = 0; i <= columncount - 2; i++)
                                {
                                    if (i == 6)
                                    {
                                        sb.Append("<Td align='right'>");
                                        //Total2 += Convert.ToDecimal(row[i]);
                                    }
                                    else
                                        sb.Append("<Td align='left'>");
                                    //if (i == 6)
                                    //{
                                    //    DateTime dtime = DateTime.ParseExact(Convert.ToString(row["date"]).ToString(), "MM/dd/yyyy", CultureInfo.InvariantCulture);

                                    //    strg = dtime.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
                                    //}
                                    //if (Convert.ToString(row[7]).ToLower() == "cash" && i == 7)
                                    //    Cash1 += Convert.ToDecimal(Convert.ToString(row[11]) == "" ? "0.00" : row[11]);
                                    //else if (i == 7)
                                    //    Cheque1 += Convert.ToDecimal(Convert.ToString(row[11]) == "" ? "0.00" : row[11]);
                                    if (i == 6)
                                    {
                                        admission += Convert.ToDecimal(row[i]);
                                    }
                                    if (i == 7)
                                    {
                                        term += Convert.ToDecimal(row[i]);
                                    }
                                    if (i == 8)
                                    {
                                        month += Convert.ToDecimal(row[i]);
                                    }
                                    if (i == 9)
                                    {
                                        uniform += Convert.ToDecimal(row[i]);
                                    }
                                    if (i == 10)
                                    {
                                        book += Convert.ToDecimal(row[i]);
                                    }
                                    if (i == 11)
                                    {
                                        other += Convert.ToDecimal(row[i]);
                                    }
                                    if (i == 12)
                                    {
                                        latefee += Convert.ToDecimal(row[i]);
                                    }
                                    //  total = admission + term + month + uniform + book + other;

                                    sb.Append(row[i].ToString() == "" ? "-" : row[i].ToString());
                                    sb.Append("</Td>");

                                }
                                sb.Append("</TR>");
                                count++;
                            }
                            sb.Append("<TR>");
                            sb.Append("<td colspan='7' align='center'><b>Total</b></TD><TD align='right'><b>" + admission + "</b></TD><TD align='right'><b>" + term + "</b></TD><TD align='right'><b>" + month + "</b></TD><TD align='right'><b>" + uniform + "</b></TD><TD align='right'><b>" + book + "</b></TD><TD align='right'><b>" + other + "</b></TD><TD align='right'><b>" + latefee + "</b></TD>");

                            //sb.Append("<Td style='text-align:center;font-weight:bold;' colspan='3'>Cash&emsp;&emsp;" + Cash1 + "</Td>");
                            //sb.Append("<Td style='text-align:center;font-weight:bold;' colspan='5'>Cheque&emsp;&emsp;" + Cheque1 + "</Td>");
                            //sb.Append("<Td style='text-align:center;font-weight:bold;' colspan='5'>Total&emsp;&emsp;" + Total2 + "</Td>");
                            sb.Append("</TR>");
                        }
                        sb.Append("</Table>");
                        sb.Append("</font>");
                    }
                }


                if (dt1.Rows.Count > 0)
                {
                    decimal termc1 = 0, monthc1 = 0, admissionc1 = 0, bookc1 = 0, uniformc1 = 0, otherc1 = 0, latefeec1 = 0;
                                                               
                    decimal termch1 = 0, monthch1 = 0, admissionch1 = 0, bookch1 = 0, uniformch1 = 0, otherch1 = 0, latefeech1 = 0;
                    if (dt1 != null)
                    {
                        Int32 columncount = dt1.Columns.Count - MinusColumn;
                        sb.Append("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:11.0pt; font-family:Calibri; background:white; margin:0px auto;width:900px;'> <TR>");
                        if (dt1.Rows.Count <= 65536)
                        {
                            int count = 1;
                            // sb.Append("<TD colspan='" + (dt2.Columns.Count + 1) + "'>");


                            //sb.Append("</td></TR><tr><td colspan='13'  align='center'>" + dt1.Rows[0]["Batch_code"] + "</td></tr><TR>");
                            sb.Append("</td></TR><tr><td colspan='14'  align='center'>PRE-PRIMARY</td></tr><TR>");
                            sb.Append("<td>Sr.No.</td>");
                            for (Int32 z = 0; z <= columncount - 1; z++)
                            {
                                sb.Append("<Td align='center' style='font-weight:bold;'>");
                                sb.Append("<B>");
                                sb.Append(dt1.Columns[z].ColumnName);
                                sb.Append("</B>");
                                sb.Append("</Td>");
                            }
                            sb.Append("</TR>");

                            // Get DataTable Column's Row 
                            foreach (DataRow row in dt1.Rows)
                            {
                                //Write in new row 
                                sb.Append("<TR>");
                                sb.Append("<td>" + count + "</td>");
                                for (int i = 0; i <= columncount - 1; i++)
                                {
                                    if (i == 11)
                                    {
                                        sb.Append("<Td align='right'>");
                                        // Total3 += Convert.ToDecimal(row[i]);
                                    }
                                    else
                                        sb.Append("<Td align='left'>");


                               
                                    if (Convert.ToString(row[12]).ToLower() == "cash" && i == 5)
                                    {
                                        termc1 += Convert.ToDecimal(row[i]);
                                    }
                                    else if (i == 5) { termch1 += Convert.ToDecimal(row[i]); }

                                    if ( Convert.ToString(row[12]).ToLower() == "cash" && i == 6)
                                    {
                                        monthc1 += Convert.ToDecimal(row[i]);
                                    }
                                    else if (i == 6) { monthch1 += Convert.ToDecimal(row[i]); }

                                    if ( Convert.ToString(row[12]).ToLower() == "cash" && i == 7)
                                    {
                                        admissionc1 += Convert.ToDecimal(row[i]);
                                    }
                                    else if (i == 7) { admissionch1 += Convert.ToDecimal(row[i]); }

                                    if (Convert.ToString(row[12]).ToLower() == "cash" && i == 8)
                                    {
                                        bookc1 += Convert.ToDecimal(row[i]); 
                                    }
                                    else if (i == 8) { bookch1 += Convert.ToDecimal(row[i]); }

                                    if (Convert.ToString(row[12]).ToLower() == "cash" && i == 9)
                                    {
                                        uniformc1 += Convert.ToDecimal(row[i]);
                                    }
                                    else if (i == 9) { uniformch1 += Convert.ToDecimal(row[i]); }

                                    if ( Convert.ToString(row[12]).ToLower() == "cash" && i == 10)
                                    {
                                        otherc1 += Convert.ToDecimal(row[i]); 
                                    }
                                    else if (i == 10) { otherch1 += Convert.ToDecimal(row[i]); }

                                    if (Convert.ToString(row[12]).ToLower() == "cash" && i == 11)
                                    {
                                        latefeec1 += Convert.ToDecimal(row[i]); 
                                    }
                                    else if (i == 11) { latefeech1 += Convert.ToDecimal(row[i]); }

                                    if (i == 12)
                                    {
                                      
                                    sb.Append(row[i].ToString() == "" ? "-" : row[i].ToString());
                                    
                                    
                                    }
                                    else
                                    sb.Append(row[i].ToString() == "" ? "-" : row[i].ToString());
                                    sb.Append("</Td>"); 
                                 

                                }
                                sb.Append("</TR>");
                                count++;
                            }
                            Cash1 = termc1 + monthc1 + admissionc1 + bookc1 + uniformc1 + otherc1 + latefeec1;
                            Cheque1 = termch1 + monthch1 + admissionch1 + bookch1 + uniformch1 + otherch1 + latefeech1;
                            total1 = Cash1 + Cheque1;
                            sb.Append("<TR>");
                            sb.Append("<Td style='text-align:center;font-weight:bold;' colspan='3'>Cash&emsp;&emsp;" + Cash1 + "</Td>");
                            sb.Append("<Td style='text-align:center;font-weight:bold;' colspan='5'>Cheque&emsp;&emsp;" + Cheque1 + "</Td>");
                            sb.Append("<Td style='text-align:center;font-weight:bold;' colspan='6'>Total&emsp;&emsp;" + total1 + "</Td>");
                            sb.Append("</TR>");
                        }
                        sb.Append("</Table>");
                        sb.Append("</font>");
                    }
                }
                sb.Append("<br/><br/>");

                if (dt2.Rows.Count > 0)
                {
                    decimal termc2 = 0, monthc2 = 0, admissionc2 = 0, bookc2 = 0, uniformc2 = 0, otherc2 = 0, latefeec2 = 0;

                    decimal termch2 = 0, monthch2 = 0, admissionch2 = 0, bookch2 = 0, uniformch2 = 0, otherch2 = 0, latefeech2 = 0;
                    if (dt2 != null)
                    {
                        Int32 columncount = dt2.Columns.Count - MinusColumn;
                        sb.Append("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:11.0pt; font-family:Calibri; background:white; margin:0px auto;width:900px;'> <TR>");
                        if (dt2.Rows.Count <= 65536)
                        {
                            int count = 1;
                            // sb.Append("<TD colspan='" + (dt2.Columns.Count + 1) + "'>");


                            //sb.Append("</td></TR><tr><td colspan='13'  align='center'>" + dt2.Rows[0]["Batch_code"] + "</td></tr><TR>");
                            sb.Append("</td></TR><tr><td colspan='14'  align='center'>PRIMARY</td></tr><TR>");
                            sb.Append("<td>Sr.No.</td>");
                            for (Int32 z = 0; z <= columncount - 1; z++)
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
                                for (int i = 0; i <= columncount - 1; i++)
                                {
                                    if (i == 11)
                                    {
                                        sb.Append("<Td align='right'>");
                                        // Total3 += Convert.ToDecimal(row[i]);
                                    }
                                    else
                                        sb.Append("<Td align='left'>");



                                    if (Convert.ToString(row[12]).ToLower() == "cash" && i == 5)
                                    {
                                        termc2 += Convert.ToDecimal(row[i]);
                                    }
                                    else if (i == 5) { termch2 += Convert.ToDecimal(row[i]); }

                                    if (Convert.ToString(row[12]).ToLower() == "cash" && i == 6)
                                    {
                                        monthc2 += Convert.ToDecimal(row[i]);
                                    }
                                    else if (i == 6) { monthch2 += Convert.ToDecimal(row[i]); }

                                    if (Convert.ToString(row[12]).ToLower() == "cash" && i == 7)
                                    {
                                        admissionc2 += Convert.ToDecimal(row[i]);
                                    }
                                    else if (i == 7) { admissionch2 += Convert.ToDecimal(row[i]); }

                                    if (Convert.ToString(row[12]).ToLower() == "cash" && i == 8)
                                    {
                                        bookc2 += Convert.ToDecimal(row[i]);
                                    }
                                    else if (i == 8) { bookch2 += Convert.ToDecimal(row[i]); }

                                    if (Convert.ToString(row[12]).ToLower() == "cash" && i == 9)
                                    {
                                        uniformc2 += Convert.ToDecimal(row[i]);
                                    }
                                    else if (i == 9) { uniformch2 += Convert.ToDecimal(row[i]); }

                                    if (Convert.ToString(row[12]).ToLower() == "cash" && i == 10)
                                    {
                                        otherc2 += Convert.ToDecimal(row[i]);
                                    }
                                    else if (i == 10) { otherch2 += Convert.ToDecimal(row[i]); }

                                    if (Convert.ToString(row[12]).ToLower() == "cash" && i == 11)
                                    {
                                        latefeec2 += Convert.ToDecimal(row[i]);
                                    }
                                    else if (i == 11) { latefeech2 += Convert.ToDecimal(row[i]); }

                                    if (i == 12)
                                    {

                                        sb.Append(row[i].ToString() == "" ? "-" : row[i].ToString());


                                    }
                                    else
                                        sb.Append(row[i].ToString() == "" ? "-" : row[i].ToString());
                                    sb.Append("</Td>");

                                }
                                sb.Append("</TR>");
                                count++;
                            }
                            Cash2 = termc2 + monthc2 + admissionc2 + bookc2 + uniformc2 + otherc2 + latefeec2;
                            Cheque2 = termch2 + monthch2 + admissionch2 + bookch2 + uniformch2 + otherch2 + latefeech2;
                            total2 = Cash2 + Cheque2;
                            sb.Append("<TR>");
                            sb.Append("<Td style='text-align:center;font-weight:bold;' colspan='3'>Cash&emsp;&emsp;" + Cash2 + "</Td>");
                            sb.Append("<Td style='text-align:center;font-weight:bold;' colspan='5'>Cheque&emsp;&emsp;" + Cheque2 + "</Td>");
                            sb.Append("<Td style='text-align:center;font-weight:bold;' colspan='6'>Total&emsp;&emsp;" + total2 + "</Td>");
                            sb.Append("</TR>");
                        }
                        sb.Append("</Table>");
                        sb.Append("</font>");
                    }
                }
                sb.Append("<br/><br/>");
                if (dt3.Rows.Count > 0)
                {
                    decimal termc3 = 0, monthc3 = 0, admissionc3 = 0, bookc3 = 0, uniformc3 = 0, otherc3 = 0, latefeec3 = 0;

                    decimal termch3 = 0, monthch3 = 0, admissionch3 = 0, bookch3 = 0, uniformch3 = 0, otherch3 = 0, latefeech3 = 0;
                    if (dt3 != null)
                    {
                        Int32 columncount = dt3.Columns.Count - MinusColumn;
                        sb.Append("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:11.0pt; font-family:Calibri; background:white; margin:0px auto;width:900px;'> <TR>");
                        if (dt3.Rows.Count <= 65536)
                        {
                            int count = 1;
                            //   sb.Append("<TD colspan='" + (dt3.Columns.Count + 1) + "'>");


                            //sb.Append("</td></TR><tr><td colspan='13'  align='center'>" + dt3.Rows[0]["Batch_code"] + "</td></tr><TR>");
                            sb.Append("</td></TR><tr><td colspan='14'  align='center'>SECONDARY</td></tr><TR>");
                            sb.Append("<td>Sr.No.</td>");
                            for (Int32 z = 0; z <= columncount - 1; z++)
                            {
                                sb.Append("<Td align='center' style='font-weight:bold;'>");
                                sb.Append("<B>");
                                sb.Append(dt3.Columns[z].ColumnName);
                                sb.Append("</B>");
                                sb.Append("</Td>");
                            }
                            sb.Append("</TR>");

                            // Get DataTable Column's Row 
                            foreach (DataRow row in dt3.Rows)
                            {
                                //Write in new row 
                                sb.Append("<TR>");
                                sb.Append("<td>" + count + "</td>");
                                for (int i = 0; i <= columncount - 1; i++)
                                {
                                    if (i == 11)
                                    {
                                        sb.Append("<Td align='right'>");
                                        // Total3 += Convert.ToDecimal(row[i]);
                                    }
                                    else
                                        sb.Append("<Td align='left'>");



                                    if (Convert.ToString(row[12]).ToLower() == "cash" && i == 5)
                                    {
                                        termc3 += Convert.ToDecimal(row[i]);
                                    }
                                    else if (i == 5) { termch3 += Convert.ToDecimal(row[i]); }

                                    if (Convert.ToString(row[12]).ToLower() == "cash" && i == 6)
                                    {
                                        monthc3 += Convert.ToDecimal(row[i]);
                                    }
                                    else if (i == 6) { monthch3 += Convert.ToDecimal(row[i]); }

                                    if (Convert.ToString(row[12]).ToLower() == "cash" && i == 7)
                                    {
                                        admissionc3 += Convert.ToDecimal(row[i]);
                                    }
                                    else if (i == 7) { admissionch3 += Convert.ToDecimal(row[i]); }

                                    if (Convert.ToString(row[12]).ToLower() == "cash" && i == 8)
                                    {
                                        bookc3 += Convert.ToDecimal(row[i]);
                                    }
                                    else if (i == 8) { bookch3 += Convert.ToDecimal(row[i]); }

                                    if (Convert.ToString(row[12]).ToLower() == "cash" && i == 9)
                                    {
                                        uniformc3 += Convert.ToDecimal(row[i]);
                                    }
                                    else if (i == 9) { uniformch3 += Convert.ToDecimal(row[i]); }

                                    if (Convert.ToString(row[12]).ToLower() == "cash" && i == 10)
                                    {
                                        otherc3 += Convert.ToDecimal(row[i]);
                                    }
                                    else if (i == 10) { otherch3 += Convert.ToDecimal(row[i]); }

                                    if (Convert.ToString(row[12]).ToLower() == "cash" && i == 11)
                                    {
                                        latefeec3 += Convert.ToDecimal(row[i]);
                                    }
                                    else if (i == 11) { latefeech3 += Convert.ToDecimal(row[i]); }

                                    if (i == 12)
                                    {

                                        sb.Append(row[i].ToString() == "" ? "-" : row[i].ToString());


                                    }
                                    else
                                        sb.Append(row[i].ToString() == "" ? "-" : row[i].ToString());
                                    sb.Append("</Td>");

                                }
                                sb.Append("</TR>");
                                count++;
                            }
                            Cash3 = termc3 + monthc3 + admissionc3 + bookc3 + uniformc3 + otherc3 + latefeec3;
                            Cheque3 = termch3 + monthch3 + admissionch3 + bookch3 + uniformch3 + otherch3 + latefeech3;
                            total3 = Cash3 + Cheque3;
                            sb.Append("<TR>");
                            sb.Append("<Td style='text-align:center;font-weight:bold;' colspan='3'>Cash&emsp;&emsp;" + Cash3 + "</Td>");
                            sb.Append("<Td style='text-align:center;font-weight:bold;' colspan='5'>Cheque&emsp;&emsp;" + Cheque3 + "</Td>");
                            sb.Append("<Td style='text-align:center;font-weight:bold;' colspan='6'>Total&emsp;&emsp;" + total3 + "</Td>");
                            sb.Append("</TR>");
                        }
                        sb.Append("</Table>");
                        sb.Append("</font>");
                    }
                }

                sb.Append("<br/><br/>");

                if (dt4.Rows.Count > 0)
                {
                    decimal termc4 = 0, monthc4 = 0, admissionc4 = 0, bookc4 = 0, uniformc4 = 0, otherc4 = 0, latefeec4 = 0;

                    decimal termch4 = 0, monthch4 = 0, admissionch4 = 0, bookch4 = 0, uniformch4 = 0, otherch4 = 0, latefeech4 = 0;
                    if (dt4 != null)
                    {
                        Int32 columncount = dt4.Columns.Count - MinusColumn;
                        sb.Append("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:11.0pt; font-family:Calibri; background:white; margin:0px auto;width:900px;'> <TR>");
                        if (dt4.Rows.Count <= 65536)
                        {
                            int count = 1;
                            //   sb.Append("<TD colspan='" + (dt3.Columns.Count + 1) + "'>");


                            //sb.Append("</td></TR><tr><td colspan='13'  align='center'>" + dt3.Rows[0]["Batch_code"] + "</td></tr><TR>");
                            sb.Append("</td></TR><tr><td colspan='14'  align='center'>JR.COLLEGE</td></tr><TR>");
                            sb.Append("<td>Sr.No.</td>");
                            for (Int32 z = 0; z <= columncount - 1; z++)
                            {
                                sb.Append("<Td align='center' style='font-weight:bold;'>");
                                sb.Append("<B>");
                                sb.Append(dt4.Columns[z].ColumnName);
                                sb.Append("</B>");
                                sb.Append("</Td>");
                            }
                            sb.Append("</TR>");

                            // Get DataTable Column's Row 
                            foreach (DataRow row in dt4.Rows)
                            {
                                //Write in new row 
                                sb.Append("<TR>");
                                sb.Append("<td>" + count + "</td>");
                                for (int i = 0; i <= columncount - 1; i++)
                                {
                                    if (i == 11)
                                    {
                                        sb.Append("<Td align='right'>");
                                        // Total3 += Convert.ToDecimal(row[i]);
                                    }
                                    else
                                        sb.Append("<Td align='left'>");



                                    if (Convert.ToString(row[12]).ToLower() == "cash" && i == 5)
                                    {
                                        termc4 += Convert.ToDecimal(row[i]);
                                    }
                                    else if (i == 5) { termch4 += Convert.ToDecimal(row[i]); }

                                    if (Convert.ToString(row[12]).ToLower() == "cash" && i == 6)
                                    {
                                        monthc4 += Convert.ToDecimal(row[i]);
                                    }
                                    else if (i == 6) { monthch4 += Convert.ToDecimal(row[i]); }

                                    if (Convert.ToString(row[12]).ToLower() == "cash" && i == 7)
                                    {
                                        admissionc4 += Convert.ToDecimal(row[i]);
                                    }
                                    else if (i == 7) { admissionch4 += Convert.ToDecimal(row[i]); }

                                    if (Convert.ToString(row[12]).ToLower() == "cash" && i == 8)
                                    {
                                        bookc4 += Convert.ToDecimal(row[i]);
                                    }
                                    else if (i == 8) { bookch4 += Convert.ToDecimal(row[i]); }

                                    if (Convert.ToString(row[12]).ToLower() == "cash" && i == 9)
                                    {
                                        uniformc4 += Convert.ToDecimal(row[i]);
                                    }
                                    else if (i == 9) { uniformch4 += Convert.ToDecimal(row[i]); }

                                    if (Convert.ToString(row[12]).ToLower() == "cash" && i == 10)
                                    {
                                        otherc4 += Convert.ToDecimal(row[i]);
                                    }
                                    else if (i == 10) { otherch4 += Convert.ToDecimal(row[i]); }

                                    if (Convert.ToString(row[12]).ToLower() == "cash" && i == 11)
                                    {
                                        latefeec4 += Convert.ToDecimal(row[i]);
                                    }
                                    else if (i == 11) { latefeech4 += Convert.ToDecimal(row[i]); }

                                    if (i == 12)
                                    {

                                        sb.Append(row[i].ToString() == "" ? "-" : row[i].ToString());


                                    }
                                    else
                                        sb.Append(row[i].ToString() == "" ? "-" : row[i].ToString());
                                    sb.Append("</Td>");

                                }
                                sb.Append("</TR>");
                                count++;
                            }
                            Cash4 = termc4 + monthc4 + admissionc4 + bookc4 + uniformc4 + otherc4 + latefeec4;
                            Cheque4 = termch4 + monthch4 + admissionch4 + bookch4 + uniformch4 + otherch4 + latefeech4;
                            total4 = Cash4 + Cheque4;
                            sb.Append("<TR>");
                            sb.Append("<Td style='text-align:center;font-weight:bold;' colspan='3'>Cash&emsp;&emsp;" + Cash4 + "</Td>");
                            sb.Append("<Td style='text-align:center;font-weight:bold;' colspan='5'>Cheque&emsp;&emsp;" + Cheque4 + "</Td>");
                            sb.Append("<Td style='text-align:center;font-weight:bold;' colspan='6'>Total&emsp;&emsp;" + total4 + "</Td>");
                            sb.Append("</TR>");
                        }
                        sb.Append("</Table>");
                        sb.Append("</font>");
                    }
                }

                sb.Append("<br/><br/>");

                decimal alltotal = total1 + total2 + total3 + total4;
                decimal Cashall = 0, Chequeall = 0;
                Cashall = Cash1 + Cash2 + Cash3 + Cash4;
                Chequeall = Cheque1 + Cheque2 + Cheque3 + Cheque4;
                sb.Append("<br/><br/>");
                sb.Append("<table  border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:11.0pt; font-family:Calibri; background:white; margin:0px auto;width:900px;'>");
                //sb.Append("<td colspan='7' align='center'><b>Total</b></TD><TD align='right'><b>" + admission + "</b></TD><TD align='right'><b>" + term + "</b></TD><TD align='right'><b>" + month + "</b></TD><TD align='right'><b>" + uniform + "</b></TD><TD align='right'><b>" + book + "</b></TD><TD align='right'><b>" + other + "</b></TD>");
                // sb.Append("<tr><td colspan='10' align='center'><b>TOTAL</b></td></tr>");
                sb.Append("<TR>");
                sb.Append("<Td style='text-align:center;font-weight:bold;' colspan='3'>Cash&emsp;&emsp;" + Cashall + "</Td>");
                sb.Append("<Td style='text-align:center;font-weight:bold;' colspan='5'>Cheque&emsp;&emsp;" + Chequeall + "</Td>");
                sb.Append("<Td style='text-align:center;font-weight:bold;' colspan='5'>Total&emsp;&emsp;" + alltotal + "</Td>");
                sb.Append("</TR>");
                sb.Append("</Table>");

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
    public static void ViewFile1(string startdate, string enddate)
    {
        DateTime datestart = new DateTime();
        DateTime dateend = new DateTime();
        Reports_Datewisedailycollection dr = new Reports_Datewisedailycollection();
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
             DataTable dtadmission = (DataTable)HttpContext.Current.Session["dt"];
             DataTable dtnew = (DataTable)HttpContext.Current.Session["Cancel"];
            // Reports_Datewisedailycollection dr = new Reports_Datewisedailycollection();

             DataTable dtadmission1 = (DataTable)HttpContext.Current.Session["dt1"];
             DataTable dtadmission2 = (DataTable)HttpContext.Current.Session["dt2"];
             DataTable dtadmission3 = (DataTable)HttpContext.Current.Session["dt3"];
             DataTable dtadmission4 = (DataTable)HttpContext.Current.Session["dt4"];

             dr.createhtmlDatewisedailycollection(dtadmission, dtadmission1, dtadmission2, dtadmission3, dtadmission4, "DatewisedailycollectionRegister", "Daily Collection Register", 0);

            
        }
        catch (Exception)
        {
            throw;
        }

    }

//    [WebMethod]
//    private void NormalExcelFiledateCollection(string MinusColumn)
//    {
//       //Request.QueryString["Name"] = "0";
//        try
//        {
//            DataTable dtadmission = (DataTable)HttpContext.Current.Session["dt"];
//            DataTable dtadmission1 = (DataTable)HttpContext.Current.Session["dt1"];
//            DataTable dtadmission2 = (DataTable)HttpContext.Current.Session["dt2"];
//            DataTable dtadmission3 = (DataTable)HttpContext.Current.Session["dt3"];
//            DataTable dtadmission4 = (DataTable)HttpContext.Current.Session["dt4"];
//            //decimal Cash1 = 0, Cheque1 = 0;
//            string date = (string)HttpContext.Current.Session["date"];

//            //decimal Total3 = 0, Cash3 = 0, Cheque3 = 0;
//            //decimal Total = 0, CancelTotal = 0, Cash = 0, Cheque = 0;
//            decimal total = 0, admission = 0, term = 0, month = 0, uniform = 0, book = 0, other = 0;
//            //decimal Total1 = 0, Cash1 = 0, Cheque1 = 0;
//            //decimal Total2 = 0, Cash2 = 0, Cheque2 = 0;
//            HttpContext context = HttpContext.Current;
//            context.Response.Clear();
//            context.Response.ClearContent();
//            context.Response.ClearHeaders();
//            context.Response.Buffer = true;
//            context.Response.ContentType = "application/vnd.ms-excel";
//            context.Response.Write("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
//            context.Response.AddHeader("content-disposition", "attachment;filename=Report_" + DateTime.Now + ".xls");
//            context.Response.ContentEncoding = Encoding.UTF8;
//            context.Response.Charset = "";
//            context.Response.Write("<font style='font-size:10.0pt; font-family:Calibri;'>");
//            context.Response.Write("<BR><BR><BR>");
//            OperationClass operation = new OperationClass();
//            string Address = operation.ExecuteScalar4Command("select upper(Address) from tblcompanymaster where Isselected=1");
//            string SchoolName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");
//            string Acadmicyear = operation.ExecuteScalar4Command("select (acadmicyear) from tblcompanymaster where Isselected=1");
//            var str = Address.Split(','); string a = "", b = "";
//            for (int ie = 0; ie < str.Length; ie++)
//            {
//                if (ie > 2)
//                    b = b + " " + str[ie];
//                else if (ie < 3)
//                    a = a + " " + str[ie];
//            }
//            if (Convert.ToString(dtadmission.Rows[0]["Batch_Code"]) == "PRE-PRIMARY")
//            {
//                context.Response.Write("<Table border='0' cellspacing='0' cellpadding='0' style='font-size:10.5pt; font-family:calibri; width:100%;background:white;'>");
//                context.Response.Write("<Tr><Td align='right' rowspan='3' style='margin:0px;'></td>");
//                //sb.Append(@"<Td style='text-align:left;margin:0px; '><font style='font-size:algerian; marin:0px;'>&emsp;" + HttpContext.Current.Session["trust"].ToString() + @"</font><br/>
//                context.Response.Write(@"<Td style='text-align:center;margin:0px; '><font style='font-size:algerian; marin:0px;'>&emsp;&emsp;&emsp;</font><br/>
//                  <font style='font-size:14.0pt;text-align:center; font-family:cooper black; marin:0px;color:blue'>&emsp;OUR LADY OF HEALTH CHURCH,VERSOVA</font></Td>");
//                // sb.Append("<tr><Td style='word-wrap: break-word; font-size:15.0pt; margin-top:0px; text-align:center;'>&emsp;&emsp;" + System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(Convert.ToString(a)) + "</Td></Tr>");
//                //   sb.Append("<tr><Td style='word-wrap: break-word; margin-top:0px;'>&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;" + System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(Convert.ToString(b)) + "</Td></Tr>");
//                context.Response.Write("</td></tr></Table>");
//            }
//            else
//            {
//                context.Response.Write("<Table border='0' cellspacing='0' cellpadding='0' style='font-size:10.5pt; font-family:calibri; width:100%;background:white;'>");
//                context.Response.Write("<Tr><Td align='center' rowspan='3' style='margin:0px;'>");
//                // sb.Append("<img style='width:85px; margin:0px; height:80px;' src=\"" + operation.MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/Picture3.png")) + "\"/></td>");
//                //sb.Append(@"<Td style='text-align:left;margin:0px; '><font style='font-size:algerian; marin:0px;'>&emsp;" + HttpContext.Current.Session["trust"].ToString() + @"</font><br/>
//                context.Response.Write("<div align='center'  style='width:100%; font-family:algerian;font-size:17px;font-weight:bold;'>" + SchoolName.ToUpper() + "</div>");
//                context.Response.Write("<div align='center'  style='width:100%;font-family:Calibri;font-size:13px;font-weight:bold;'>" + Address.ToUpper() + "</div>");
//                // context.Response.Write("<div align='center'  style='width:100%;font-family:Arial;font-size:14px;font-weight:bold;'>" + Convert.ToString(Request.QueryString["Heading"]) + " :- " + date + "</div>");
//                context.Response.Write("<div align='center'  style='width:100%;font-family:Calibri;font-size:15px;font-weight:bold;'> Academic Year:-" + Acadmicyear + "</div>");
//                 context.Response.Write("</td></tr></Table>");
//            }
//            //OperationClass operation = new OperationClass();
//            //string Address = operation.ExecuteScalar4Command("select upper(Address) from tblcompanymaster where Isselected=1");
//            //string Acadmicyear = operation.ExecuteScalar4Command("select (acadmicyear) from tblcompanymaster where Isselected=1");
//            //string SchoolName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");
//            //context.Response.Write("<div align='center'  style='width:100%; font-family:algerian;font-size:20px;font-weight:bold;'>" + SchoolName.ToUpper() + "</div>");
//            //context.Response.Write("<div align='center'  style='width:100%;font-family:Calibri;font-size:13px;font-weight:bold;'>" + Address.ToUpper() + "</div>");
//            //context.Response.Write("<div align='center'  style='width:100%;font-family:Arial;font-size:14px;font-weight:bold;'>" + Convert.ToString(Request.QueryString["Heading"]) + " :- " + date + "</div>");
//            //context.Response.Write("<div align='center'  style='width:100%;font-family:Calibri;font-size:15px;font-weight:bold;'>Academic Year:-" + Acadmicyear + "</div>");
//            context.Response.Write("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; background:white;'> ");
//            context.Response.Write("<tr><td align='center' colspan='12'><b>Collection Details</b></td></tr>");

//            if (dtadmission4 != null)
//            {
//                context.Response.Write("<TR><TD align='center' colspan='10'>" + dtadmission4.Rows[0]["Batch_Code"] + "</TD></TR>");


//                if (dtadmission4.Rows.Count <= 65536)
//                {
//                    int ColumnNo = dtadmission4.Columns.Count;
//                    if (MinusColumn != "" && MinusColumn != null && MinusColumn.ToLower() != "null")
//                        ColumnNo = ColumnNo - Convert.ToInt32(MinusColumn);
//                    for (int i = 0; i < ColumnNo - 1; i++)
//                    {
//                        context.Response.Write("<Td>");
//                        context.Response.Write("<B>");
//                        context.Response.Write(dtadmission4.Columns[i].ColumnName.ToUpper());
//                        context.Response.Write("</B>");
//                        context.Response.Write("</Td>");
//                    }
//                    context.Response.Write("</TR>");
//                    foreach (DataRow row in dtadmission4.Rows)
//                    {
//                        context.Response.Write("<TR>");
//                        for (int i = 0; i < ColumnNo - 1; i++)
//                        {
//                            if (i == 11)
//                            {
//                                context.Response.Write("<Td>");
//                                //Total += Convert.ToDecimal(row[i]);
//                            }
//                            else
//                                context.Response.Write("<Td style='text-align:left;'>");
//                            //if (Convert.ToString(row[7]).ToLower() == "cash" && i == 7)
//                              //  Cash += Convert.ToDecimal(Convert.ToString(row[11]) == "" ? "0.00" : row[11]);
//                            //else if (i == 7)
//                              //  Cheque += Convert.ToDecimal(Convert.ToString(row[11]) == "" ? "0.00" : row[11]);
//                            //if (Convert.ToString(row[7]).ToLower() == "cash" && i == 7)
//                            //    Cash += Convert.ToDecimal(Convert.ToString(row[9]) == "" ? "0.00" : row[9]);
//                            //else if (i == 7)
//                            //    Cheque += Convert.ToDecimal(Convert.ToString(row[9]) == "" ? "0.00" : row[9]);

//                            context.Response.Write(row[i].ToString());
//                            context.Response.Write("</Td>");
//                        }
//                        context.Response.Write("</TR>");
//                    }
//                    //context.Response.Write("<TR>");
//                    //context.Response.Write("<Td style='text-align:center;font-weight:bold;' colspan='3'>Cash&emsp;&emsp;" + Cash + "</Td>");
//                    //context.Response.Write("<Td style='text-align:center;font-weight:bold;' colspan='3'>Cheque&emsp;&emsp;" + Cheque + "</Td>");
//                    //context.Response.Write("<Td style='text-align:center;font-weight:bold;' colspan='4'>Total&emsp;&emsp;" + Total + "</Td>");
//                    //context.Response.Write("</TR>");
//                }
//                context.Response.Write("</Table>");
//            }
//            context.Response.Write("<BR><BR><BR>");

//            if (dtadmission != null)
//            {
//                context.Response.Write("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; background:white;'> ");


//                context.Response.Write("<TR><TD align='center' colspan='5'>" + dtadmission.Rows[0]["Batch_Code"] + "</TD></TR>");

//                if (dtadmission.Rows.Count <= 65536)
//                {
//                    int ColumnNo = dtadmission.Columns.Count;
//                    if (MinusColumn != "" && MinusColumn != null && MinusColumn.ToLower() != "null")
//                        ColumnNo = ColumnNo - Convert.ToInt32(MinusColumn);
//                    for (int i = 0; i < ColumnNo - 1; i++)
//                    {
//                        context.Response.Write("<Td>");
//                        context.Response.Write("<B>");
//                        context.Response.Write(dtadmission.Columns[i].ColumnName.ToUpper());
//                        context.Response.Write("</B>");
//                        context.Response.Write("</Td>");
//                    }
//                    context.Response.Write("</TR>");
//                    foreach (DataRow row in dtadmission.Rows)
//                    {
//                        context.Response.Write("<TR>");
//                        for (int i = 0; i < ColumnNo - 1; i++)
//                        {
//                            if (i == 6)
//                            {
//                                context.Response.Write("<Td>");
//                               // Total1 += Convert.ToDecimal(row[i]);
//                            }
//                            else
//                                context.Response.Write("<Td style='text-align:left;'>");

//                            //if (Convert.ToString(row[7]).ToLower() == "cash" && i == 7)
//                            //    Cash1 += Convert.ToDecimal(Convert.ToString(row[9]) == "" ? "0.00" : row[9]);
//                            //else if (i == 7)
//                            //    Cheque1 += Convert.ToDecimal(Convert.ToString(row[9]) == "" ? "0.00" : row[9]);
//                            //if (Convert.ToString(row[7]).ToLower() == "cash" && i == 7)
//                            //    Cash1 += Convert.ToDecimal(Convert.ToString(row[11]) == "" ? "0.00" : row[11]);
//                            //else if (i == 7)
//                            //    Cheque1 += Convert.ToDecimal(Convert.ToString(row[11]) == "" ? "0.00" : row[11]);
//                            if (i == 6)
//                            {
//                                admission += Convert.ToDecimal(row[i]);
//                            }
//                            if (i == 7)
//                            {
//                                term += Convert.ToDecimal(row[i]);
//                            }
//                            if (i == 8)
//                            {
//                                month += Convert.ToDecimal(row[i]);
//                            }
//                            if (i == 9)
//                            {
//                                uniform += Convert.ToDecimal(row[i]);
//                            }
//                            if (i == 10)
//                            {
//                                book += Convert.ToDecimal(row[i]);
//                            }
//                            if (i == 11)
//                            {
//                                other += Convert.ToDecimal(row[i]);
//                            }
//                            context.Response.Write(row[i].ToString());
//                            context.Response.Write("</Td>");
//                        }
//                        context.Response.Write("</TR>");
//                    }
//                    context.Response.Write("<TR>");
//                    //context.Response.Write("<Td style='text-align:center;font-weight:bold;' colspan='3'>Cash&emsp;&emsp;" + Cash1 + "</Td>");
//                    //context.Response.Write("<Td style='text-align:center;font-weight:bold;' colspan='3'>Cheque&emsp;&emsp;" + Cheque1 + "</Td>");
//                    //context.Response.Write("<Td style='text-align:center;font-weight:bold;' colspan='4'>Total&emsp;&emsp;" + Total1 + "</Td>");
//                    context.Response.Write("<td colspan='6' align='center'><b>Total</b></TD><TD align='right'><b>" + admission + "</b></TD><TD align='right'><b>" + term + "</b></TD><TD align='right'><b>" + month + "</b></TD><TD align='right'><b>" + uniform + "</b></TD><TD align='right'><b>" + book + "</b></TD><TD align='right'><b>" + other + "</b></TD>");
//                    context.Response.Write("</TR>");
//                }
//                context.Response.Write("</Table>");
//            }
//            context.Response.Write("<BR><BR><BR>");
//            if (dtadmission2 != null)
//            {
//                context.Response.Write("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; background:white;'> ");


//                context.Response.Write("<TR><TD align='center' colspan='10'>" + dtadmission2.Rows[0]["Batch_Code"] + "</TD></TR>");

//                if (dtadmission2.Rows.Count <= 65536)
//                {
//                    int ColumnNo = dtadmission2.Columns.Count;
//                    if (MinusColumn != "" && MinusColumn != null && MinusColumn.ToLower() != "null")
//                        ColumnNo = ColumnNo - Convert.ToInt32(MinusColumn);
//                    for (int i = 0; i < ColumnNo - 1; i++)
//                    {
//                        context.Response.Write("<Td>");
//                        context.Response.Write("<B>");
//                        context.Response.Write(dtadmission2.Columns[i].ColumnName.ToUpper());
//                        context.Response.Write("</B>");
//                        context.Response.Write("</Td>");
//                    }
//                    context.Response.Write("</TR>");
//                    foreach (DataRow row in dtadmission2.Rows)
//                    {
//                        context.Response.Write("<TR>");
//                        for (int i = 0; i < ColumnNo - 1; i++)
//                        {
//                            if (i == 11)
//                            {
//                                context.Response.Write("<Td>");
//                                //Total2 += Convert.ToDecimal(row[i]);
//                            }
//                            else
//                                context.Response.Write("<Td style='text-align:left;'>");

//                            //if (Convert.ToString(row[7]).ToLower() == "cash" && i == 7)
//                            //    Cash2 += Convert.ToDecimal(Convert.ToString(row[11]) == "" ? "0.00" : row[11]);
//                            //else if (i == 7)
//                            //    Cheque2 += Convert.ToDecimal(Convert.ToString(row[11]) == "" ? "0.00" : row[11]);
//                            context.Response.Write(row[i].ToString());
//                            context.Response.Write("</Td>");
//                        }
//                        context.Response.Write("</TR>");
//                    }
//                    //context.Response.Write("<TR>");
//                    //context.Response.Write("<Td style='text-align:center;font-weight:bold;' colspan='3'>Cash&emsp;&emsp;" + Cash2 + "</Td>");
//                    //context.Response.Write("<Td style='text-align:center;font-weight:bold;' colspan='3'>Cheque&emsp;&emsp;" + Cheque2 + "</Td>");
//                    //context.Response.Write("<Td style='text-align:center;font-weight:bold;' colspan='4'>Total&emsp;&emsp;" + Total2 + "</Td>");
//                    //context.Response.Write("</TR>");
//                }
//                context.Response.Write("</Table>");
//            }
//            context.Response.Write("<BR><BR><BR>");
//            if (dtadmission3 != null)
//            {
//                context.Response.Write("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; background:white;'> ");

//                context.Response.Write("<TR><TD align='center' colspan='10'>" + dtadmission3.Rows[0]["Batch_Code"] + "</TD></TR>");

//                if (dtadmission3.Rows.Count <= 65536)
//                {
//                    int ColumnNo = dtadmission3.Columns.Count;
//                    if (MinusColumn != "" && MinusColumn != null && MinusColumn.ToLower() != "null")
//                        ColumnNo = ColumnNo - Convert.ToInt32(MinusColumn);
//                    for (int i = 0; i < ColumnNo - 1; i++)
//                    {
//                        context.Response.Write("<Td>");
//                        context.Response.Write("<B>");
//                        context.Response.Write(dtadmission3.Columns[i].ColumnName.ToUpper());
//                        context.Response.Write("</B>");
//                        context.Response.Write("</Td>");
//                    }
//                    context.Response.Write("</TR>");
//                    foreach (DataRow row in dtadmission3.Rows)
//                    {
//                        context.Response.Write("<TR>");
//                        for (int i = 0; i < ColumnNo - 1; i++)
//                        {
//                            if (i == 11)
//                            {
//                                context.Response.Write("<Td>");
//                                //Total3 += Convert.ToDecimal(row[i]);
//                            }
//                            else
//                                context.Response.Write("<Td style='text-align:left;'>");

//                            //if (Convert.ToString(row[7]).ToLower() == "cash" && i == 7)
//                            //    Cash3 += Convert.ToDecimal(Convert.ToString(row[11]) == "" ? "0.00" : row[11]);
//                            //else if (i == 7)
//                            //    Cheque3 += Convert.ToDecimal(Convert.ToString(row[11]) == "" ? "0.00" : row[11]);
//                            context.Response.Write(row[i].ToString());
//                            context.Response.Write("</Td>");
//                        }
//                        context.Response.Write("</TR>");
//                    }
//                    //context.Response.Write("<TR>");
//                    //context.Response.Write("<Td style='text-align:center;font-weight:bold;' colspan='3'>Cash&emsp;&emsp;" + Cash3 + "</Td>");
//                    //context.Response.Write("<Td style='text-align:center;font-weight:bold;' colspan='3'>Cheque&emsp;&emsp;" + Cheque3 + "</Td>");
//                    //context.Response.Write("<Td style='text-align:center;font-weight:bold;' colspan='4'>Total&emsp;&emsp;" + Total3 + "</Td>");
//                    //context.Response.Write("</TR>");
//                }
//                context.Response.Write("</Table>");

//            }
//            //if (dta != null)
//            //{
//            //    if (dta.Rows.Count > 0)
//            //    {
//            //        context.Response.Write("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; background:white;'> <TR>");
//            //        if (dta.Rows.Count <= 65536)
//            //        {
//            //            int ColumnNo = dta.Columns.Count;
//            //            if (MinusColumn != "" && MinusColumn != null && MinusColumn.ToLower() != "null")
//            //                ColumnNo = ColumnNo - Convert.ToInt32(MinusColumn);
//            //            for (int i = 0; i < ColumnNo; i++)
//            //            {
//            //                context.Response.Write("<Td>");
//            //                context.Response.Write("<B>");
//            //                context.Response.Write(dta.Columns[i].ColumnName.ToUpper());
//            //                context.Response.Write("</B>");
//            //                context.Response.Write("</Td>");
//            //            }
//            //            context.Response.Write("</TR>");
//            //            foreach (DataRow row in dta.Rows)
//            //            {
//            //                context.Response.Write("<TR>");
//            //                for (int i = 0; i < ColumnNo; i++)
//            //                {
//            //                    if (i == 9)
//            //                    {
//            //                        context.Response.Write("<Td>");
//            //                        CancelTotal += Convert.ToDecimal(row[i]);
//            //                    }
//            //                    else
//            //                        context.Response.Write("<Td style='text-align:left;'>");

//            //                    if (Convert.ToString(row[8]).ToLower() == "cash" && i == 8)
//            //                        Cash1 += Convert.ToDecimal(Convert.ToString(row[9]) == "" ? "0.00" : row[9]);
//            //                    else if (Convert.ToString(row[8]).ToLower() == "cheque" && i == 8)
//            //                        Cheque1 += Convert.ToDecimal(Convert.ToString(row[9]) == "" ? "0.00" : row[9]);

//            //                    context.Response.Write(row[i].ToString());
//            //                    context.Response.Write("</Td>");
//            //                }
//            //                context.Response.Write("</TR>");
//            //            }
//            //            context.Response.Write("<TR>");
//            //            context.Response.Write("<Td style='text-align:center;font-weight:bold;' colspan='3'>Cash&emsp;&emsp;" + Cash1 + "</Td>");
//            //            context.Response.Write("<Td style='text-align:center;font-weight:bold;' colspan='3'>Cheque&emsp;&emsp;" + Cheque1 + "</Td>");
//            //            context.Response.Write("<Td style='text-align:center;font-weight:bold;' colspan='4'>Total&emsp;&emsp;" + CancelTotal + "</Td>");
//            //            context.Response.Write("</TR>");
//            //        }
//            //        context.Response.Write("</Table>");
//            //    }
//            //}
//            //decimal alltotal = Total + Total1 + Total2 + Total3;
//            //decimal cashall = Cash + Cash1 + Cash2 + Cash3;
//            //decimal chequeall = Cheque + Cheque1 + Cheque2 + Cheque3;
//            context.Response.Write("</font>");
//            context.Response.Write("<BR><BR>");
//            //context.Response.Write("<table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; background:white;'>");
//            //context.Response.Write("<TR><td colspan='12' align='center'>TOTAL</td></tr>");
//            //context.Response.Write("<TR>");
//            //context.Response.Write("<Td style='text-align:center;font-weight:bold;' colspan='3'>Cash&emsp;&emsp;" + cashall + "</Td>");
//            //context.Response.Write("<Td style='text-align:center;font-weight:bold;' colspan='3'>Cheque&emsp;&emsp;" + chequeall + "</Td>");
//            //context.Response.Write("<Td style='text-align:center;font-weight:bold;' colspan='4'>Total&emsp;&emsp;" + alltotal + "</Td>");
//            //context.Response.Write("</TR></table>");
//            context.Response.Flush();
//            context.Response.End();


//        }
//        catch (Exception ex)
//        {

//        }
//    }

     

    [WebMethod]
    private void NormalExcelFiledateCollection(string MinusColumn)
    {
        //Request.QueryString["Name"] = "0";
        try
        {
            DataTable dtadmission = (DataTable)HttpContext.Current.Session["dt"];
            //DataTable dtadmission1 = (DataTable)HttpContext.Current.Session["dt1"];
            //DataTable dtadmission2 = (DataTable)HttpContext.Current.Session["dt2"];
            //DataTable dtadmission3 = (DataTable)HttpContext.Current.Session["dt3"];
            //DataTable dtadmission4 = (DataTable)HttpContext.Current.Session["dt4"];
            //decimal Cash1 = 0, Cheque1 = 0;
            string date = (string)HttpContext.Current.Session["date"];

            //decimal Total3 = 0, Cash3 = 0, Cheque3 = 0;
            //decimal Total = 0, CancelTotal = 0, Cash = 0, Cheque = 0;
            decimal  admission = 0, term = 0, month = 0, uniform = 0, book = 0, other = 0;

            decimal termc = 0, monthc = 0, admissionc = 0, bookc = 0, uniformc = 0, otherc = 0, latefeec = 0;

            decimal termch = 0, monthch = 0, admissionch = 0, bookch = 0, uniformch = 0, otherch = 0, latefeech = 0;
            //decimal Total1 = 0, Cash1 = 0, Cheque1 = 0;
            //decimal Total2 = 0, Cash2 = 0, Cheque2 = 0;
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
            string SchoolName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");
            string Acadmicyear = operation.ExecuteScalar4Command("select (acadmicyear) from tblcompanymaster where Isselected=1");
            var str = Address.Split(','); string a = "", b = "";
            for (int ie = 0; ie < str.Length; ie++)
            {
                if (ie > 2)
                    b = b + " " + str[ie];
                else if (ie < 3)
                    a = a + " " + str[ie];
            }
            if (Convert.ToString(dtadmission.Rows[0]["Batch_Code"]) == "PRE-PRIMARY")
            {
                context.Response.Write("<Table border='0' cellspacing='0' cellpadding='0' style='font-size:10.5pt; font-family:calibri; width:100%;background:white;'>");
                context.Response.Write("<Tr><Td align='right' rowspan='3' style='margin:0px;'></td>");
                //sb.Append(@"<Td style='text-align:left;margin:0px; '><font style='font-size:algerian; marin:0px;'>&emsp;" + HttpContext.Current.Session["trust"].ToString() + @"</font><br/>
                context.Response.Write(@"<Td style='text-align:center;margin:0px; '><font style='font-size:algerian; marin:0px;'>&emsp;&emsp;&emsp;</font><br/>
                  <font style='font-size:14.0pt;text-align:center; font-family:cooper black; marin:0px;color:blue'>&emsp;OUR LADY OF HEALTH CHURCH,VERSOVA</font></Td>");
                // sb.Append("<tr><Td style='word-wrap: break-word; font-size:15.0pt; margin-top:0px; text-align:center;'>&emsp;&emsp;" + System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(Convert.ToString(a)) + "</Td></Tr>");
                //   sb.Append("<tr><Td style='word-wrap: break-word; margin-top:0px;'>&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;" + System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(Convert.ToString(b)) + "</Td></Tr>");
                context.Response.Write("</td></tr></Table>");
            }
            else
            {
                context.Response.Write("<Table border='0' cellspacing='0' cellpadding='0' style='font-size:10.5pt; font-family:calibri; width:100%;background:white;'>");
                context.Response.Write("<Tr><Td align='center' rowspan='3' style='margin:0px;'>");
                // sb.Append("<img style='width:85px; margin:0px; height:80px;' src=\"" + operation.MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/Picture3.png")) + "\"/></td>");
                //sb.Append(@"<Td style='text-align:left;margin:0px; '><font style='font-size:algerian; marin:0px;'>&emsp;" + HttpContext.Current.Session["trust"].ToString() + @"</font><br/>
                context.Response.Write("<div align='center'  style='width:100%; font-family:algerian;font-size:17px;font-weight:bold;'>" + SchoolName.ToUpper() + "</div>");
                context.Response.Write("<div align='center'  style='width:100%;font-family:Calibri;font-size:13px;font-weight:bold;'>" + Address.ToUpper() + "</div>");
                // context.Response.Write("<div align='center'  style='width:100%;font-family:Arial;font-size:14px;font-weight:bold;'>" + Convert.ToString(Request.QueryString["Heading"]) + " :- " + date + "</div>");
                context.Response.Write("<div align='center'  style='width:100%;font-family:Calibri;font-size:15px;font-weight:bold;'> Academic Year:-" + Acadmicyear + "</div>");
                context.Response.Write("</td></tr></Table>");
            }
            //OperationClass operation = new OperationClass();
            //string Address = operation.ExecuteScalar4Command("select upper(Address) from tblcompanymaster where Isselected=1");
            //string Acadmicyear = operation.ExecuteScalar4Command("select (acadmicyear) from tblcompanymaster where Isselected=1");
            //string SchoolName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");
            //context.Response.Write("<div align='center'  style='width:100%; font-family:algerian;font-size:20px;font-weight:bold;'>" + SchoolName.ToUpper() + "</div>");
            //context.Response.Write("<div align='center'  style='width:100%;font-family:Calibri;font-size:13px;font-weight:bold;'>" + Address.ToUpper() + "</div>");
            //context.Response.Write("<div align='center'  style='width:100%;font-family:Arial;font-size:14px;font-weight:bold;'>" + Convert.ToString(Request.QueryString["Heading"]) + " :- " + date + "</div>");
            //context.Response.Write("<div align='center'  style='width:100%;font-family:Calibri;font-size:15px;font-weight:bold;'>Academic Year:-" + Acadmicyear + "</div>");
            context.Response.Write("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; background:white;'> ");
            context.Response.Write("<tr><td align='center' colspan='14'><b>Collection Details</b></td></tr>");


            if (dtadmission != null)
            {
                Int32 columncount = dtadmission.Columns.Count - 0;
                 context.Response.Write("<Table border='1'  borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:11.0pt; font-family:Calibri; background:white; margin:0px auto;width:900px;'> <TR>");
                if (dtadmission.Rows.Count <= 65536)
                {
                    int count = 1;
                    //  context.Response.Write("<TD colspan='" + (dt.Columns.Count + 1) + "'>");



                     context.Response.Write("</td></TR><tr><td colspan='14'  align='center'>" + dtadmission.Rows[0]["Batch_code"] + "</td></tr><TR>");
                     context.Response.Write("<td align='center' style='font-weight:bold;>Sr.No.</td>");
                    for (Int32 z = 0; z < columncount - 1; z++)
                    {
                         context.Response.Write("<Td align='center' style='font-weight:bold;'>");
                         context.Response.Write("<B>");
                         context.Response.Write(dtadmission.Columns[z].ColumnName);
                         context.Response.Write("</B>");
                         context.Response.Write("</Td>");
                    }
                     context.Response.Write("</TR>");

                    // Get DataTable Column's Row 
                    foreach (DataRow row in dtadmission.Rows)
                    {
                        //Write in new row 
                         context.Response.Write("<TR>");
                        // context.Response.Write("<td>" + count + "</td>");
                        for (int i = 0; i <= columncount - 2; i++)
                        {
                            if (i == 6)
                            {
                                 context.Response.Write("<Td align='right'>");
                                //Total2 += Convert.ToDecimal(row[i]);
                            }
                            else
                                 context.Response.Write("<Td align='left'>");
                           


                            if (Convert.ToString(row[4]).ToLower() == "cash" && i == 5)
                            {
                                admissionc += Convert.ToDecimal(row[i]);
                            }
                            else if (i == 5) { admissionch += Convert.ToDecimal(row[i]); }

                            if (Convert.ToString(row[4]).ToLower() == "cash" && i == 6)
                            {
                                termc += Convert.ToDecimal(row[i]);
                            }
                            else if (i == 6) { termch += Convert.ToDecimal(row[i]); }

                            if (Convert.ToString(row[4]).ToLower() == "cash" && i == 7)
                            {
                                monthc += Convert.ToDecimal(row[i]);
                            }
                            else if (i == 7) { monthch += Convert.ToDecimal(row[i]); }

                            if (Convert.ToString(row[4]).ToLower() == "cash" && i == 8)
                            {
                                uniformc += Convert.ToDecimal(row[i]);
                            }
                            else if (i == 8) { uniformch += Convert.ToDecimal(row[i]); }

                            if (Convert.ToString(row[4]).ToLower() == "cash" && i == 9)
                            {
                                bookc += Convert.ToDecimal(row[i]);
                            }
                            else if (i == 9) { bookch += Convert.ToDecimal(row[i]); }

                            if (Convert.ToString(row[4]).ToLower() == "cash" && i == 10)
                            {
                                otherc += Convert.ToDecimal(row[i]);
                            }
                            else if (i == 10) { otherch += Convert.ToDecimal(row[i]); }

                            if (Convert.ToString(row[4]).ToLower() == "cash" && i == 11)
                            {
                                latefeec += Convert.ToDecimal(row[i]);
                            }
                            else if (i == 11) { latefeech += Convert.ToDecimal(row[i]); }




                            //if (i == 6)
                            //{
                            //    admission += Convert.ToDecimal(row[i]);
                            //}
                            //if (i == 7)
                            //{
                            //    term += Convert.ToDecimal(row[i]);
                            //}
                            //if (i == 8)
                            //{
                            //    month += Convert.ToDecimal(row[i]);
                            //}
                            //if (i == 9)
                            //{
                            //    uniform += Convert.ToDecimal(row[i]);
                            //}
                            //if (i == 10)
                            //{
                            //    book += Convert.ToDecimal(row[i]);
                            //}
                            //if (i == 11)
                            //{
                            //    other += Convert.ToDecimal(row[i]);
                            //}
                            //if (i == 12)
                            //{
                            //    latefee += Convert.ToDecimal(row[i]);
                            //}
                            //  total = admission + term + month + uniform + book + other;

                             context.Response.Write(row[i].ToString() == "" ? "-" : row[i].ToString());
                             context.Response.Write("</Td>");

                        }
                         context.Response.Write("</TR>");
                        count++;
                    }
                    // total = admission + term + month + uniform + book + other + latefee;
                    decimal Cash = termc + monthc + admissionc + bookc + uniformc + otherc + latefeec;
                    decimal Cheque = termch + monthch + admissionch + bookch + uniformch + otherch + latefeech;
                    decimal total = Cash + Cheque;
                    // context.Response.Write("<TR>");
                    // context.Response.Write("<td colspan='7' align='center'><b>Total</b></TD><TD align='right'><b>" + admission + "</b></TD><TD align='right'><b>" + term + "</b></TD><TD align='right'><b>" + month + "</b></TD><TD align='right'><b>" + uniform + "</b></TD><TD align='right'><b>" + book + "</b></TD><TD align='right'><b>" + other + "</b></TD><TD align='right'><b>" + latefee + "</b></TD>");
                    // context.Response.Write("</TR>");
                     context.Response.Write("<TR>");
                     context.Response.Write("<Td style='text-align:center;font-weight:bold;' colspan='3'>Cash&emsp;&emsp;" + Cash + "</Td>");
                     context.Response.Write("<Td style='text-align:center;font-weight:bold;' colspan='5'>Cheque&emsp;&emsp;" + Cheque + "</Td>");
                     context.Response.Write("<Td style='text-align:center;font-weight:bold;' colspan='6'>Total&emsp;&emsp;" + total + "</Td>");
                     context.Response.Write("</TR>");
                    // context.Response.Write("<Td style='text-align:center;font-weight:bold;' colspan='3'>Cash&emsp;&emsp;" + Cash + "</Td>");
                    //  context.Response.Write("<Td style='text-align:center;font-weight:bold;' colspan='5'>Cheque&emsp;&emsp;" + Cheque + "</Td>");
                    // context.Response.Write("<Td style='text-align:center;font-weight:bold;' colspan='5'>Total&emsp;&emsp;" + total + "</Td>");
                     context.Response.Write("</TR>");
                }
                 context.Response.Write("</Table>");
                 context.Response.Write("</font>");
            }

            context.Response.Flush();
            context.Response.End();


        }
        catch (Exception ex)
        {

        }
    }

    [WebMethod]
    private void NormalExcelFiledateCollection1(string MinusColumn)
    {
        //Request.QueryString["Name"] = "0";
        try
        {
           // DataTable dtadmission = (DataTable)HttpContext.Current.Session["dt"];
            DataTable dt1 = (DataTable)HttpContext.Current.Session["dt1"];
            DataTable dt2 = (DataTable)HttpContext.Current.Session["dt2"];
            DataTable dt3 = (DataTable)HttpContext.Current.Session["dt3"];
            DataTable dt4 = (DataTable)HttpContext.Current.Session["dt4"];
            //decimal Cash1 = 0, Cheque1 = 0;
            string date = (string)HttpContext.Current.Session["date"];

            //decimal Total3 = 0, Cash3 = 0, Cheque3 = 0;
            //decimal Total = 0, CancelTotal = 0, Cash = 0, Cheque = 0;
            decimal  admission = 0, term = 0, month = 0, uniform = 0, book = 0, other = 0;

            decimal termc = 0, monthc = 0, admissionc = 0, bookc = 0, uniformc = 0, otherc = 0, latefeec = 0;

            decimal termch = 0, monthch = 0, admissionch = 0, bookch = 0, uniformch = 0, otherch = 0, latefeech = 0;


            decimal Cash3 = 0, Cheque3 = 0;
            decimal Cash4 = 0, Cheque4 = 0;
           // decimal Cash = 0, Cheque = 0;
            decimal Cash1 = 0, Cheque1 = 0;
            decimal Cash2 = 0, Cheque2 = 0;
            decimal total1 = 0, total2 = 0, total3 = 0, total4=0;
            //decimal Total1 = 0, Cash1 = 0, Cheque1 = 0;
            //decimal Total2 = 0, Cash2 = 0, Cheque2 = 0;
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
            string SchoolName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");
            string Acadmicyear = operation.ExecuteScalar4Command("select (acadmicyear) from tblcompanymaster where Isselected=1");
            var str = Address.Split(','); string a = "", b = "";
            for (int ie = 0; ie < str.Length; ie++)
            {
                if (ie > 2)
                    b = b + " " + str[ie];
                else if (ie < 3)
                    a = a + " " + str[ie];
            }
//            if (Convert.ToString(dtadmission.Rows[0]["Batch_Code"]) == "PRE-PRIMARY")
//            {
//                context.Response.Write("<Table border='0' cellspacing='0' cellpadding='0' style='font-size:10.5pt; font-family:calibri; width:100%;background:white;'>");
//                context.Response.Write("<Tr><Td align='right' rowspan='3' style='margin:0px;'></td>");
//                //sb.Append(@"<Td style='text-align:left;margin:0px; '><font style='font-size:algerian; marin:0px;'>&emsp;" + HttpContext.Current.Session["trust"].ToString() + @"</font><br/>
//                context.Response.Write(@"<Td style='text-align:center;margin:0px; '><font style='font-size:algerian; marin:0px;'>&emsp;&emsp;&emsp;</font><br/>
//                  <font style='font-size:14.0pt;text-align:center; font-family:cooper black; marin:0px;color:blue'>&emsp;OUR LADY OF HEALTH CHURCH,VERSOVA</font></Td>");
//                // sb.Append("<tr><Td style='word-wrap: break-word; font-size:15.0pt; margin-top:0px; text-align:center;'>&emsp;&emsp;" + System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(Convert.ToString(a)) + "</Td></Tr>");
//                //   sb.Append("<tr><Td style='word-wrap: break-word; margin-top:0px;'>&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;" + System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(Convert.ToString(b)) + "</Td></Tr>");
//                context.Response.Write("</td></tr></Table>");
//            }
           // else
            //{
                context.Response.Write("<Table border='0' cellspacing='0' cellpadding='0' style='font-size:10.5pt; font-family:calibri; width:100%;background:white;'>");
                context.Response.Write("<Tr><Td align='center' rowspan='3' style='margin:0px;'>");
                // sb.Append("<img style='width:85px; margin:0px; height:80px;' src=\"" + operation.MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/Picture3.png")) + "\"/></td>");
                //sb.Append(@"<Td style='text-align:left;margin:0px; '><font style='font-size:algerian; marin:0px;'>&emsp;" + HttpContext.Current.Session["trust"].ToString() + @"</font><br/>
                context.Response.Write("<div align='center'  style='width:100%; font-family:algerian;font-size:17px;font-weight:bold;'>" + SchoolName.ToUpper() + "</div>");
                context.Response.Write("<div align='center'  style='width:100%;font-family:Calibri;font-size:13px;font-weight:bold;'>" + Address.ToUpper() + "</div>");
                // context.Response.Write("<div align='center'  style='width:100%;font-family:Arial;font-size:14px;font-weight:bold;'>" + Convert.ToString(Request.QueryString["Heading"]) + " :- " + date + "</div>");
                context.Response.Write("<div align='center'  style='width:100%;font-family:Calibri;font-size:15px;font-weight:bold;'> Academic Year:-" + Acadmicyear + "</div>");
                context.Response.Write("</td></tr></Table>");
           // }
            //OperationClass operation = new OperationClass();
            //string Address = operation.ExecuteScalar4Command("select upper(Address) from tblcompanymaster where Isselected=1");
            //string Acadmicyear = operation.ExecuteScalar4Command("select (acadmicyear) from tblcompanymaster where Isselected=1");
            //string SchoolName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");
            //context.Response.Write("<div align='center'  style='width:100%; font-family:algerian;font-size:20px;font-weight:bold;'>" + SchoolName.ToUpper() + "</div>");
            //context.Response.Write("<div align='center'  style='width:100%;font-family:Calibri;font-size:13px;font-weight:bold;'>" + Address.ToUpper() + "</div>");
            //context.Response.Write("<div align='center'  style='width:100%;font-family:Arial;font-size:14px;font-weight:bold;'>" + Convert.ToString(Request.QueryString["Heading"]) + " :- " + date + "</div>");
            //context.Response.Write("<div align='center'  style='width:100%;font-family:Calibri;font-size:15px;font-weight:bold;'>Academic Year:-" + Acadmicyear + "</div>");
            context.Response.Write("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; background:white;'> ");
            context.Response.Write("<tr><td align='center' colspan='14'><b>Collection Details</b></td></tr>");

            if (dt1.Rows.Count > 0)
            {
                decimal termc1 = 0, monthc1 = 0, admissionc1 = 0, bookc1 = 0, uniformc1 = 0, otherc1 = 0, latefeec1 = 0;

                decimal termch1 = 0, monthch1 = 0, admissionch1 = 0, bookch1 = 0, uniformch1 = 0, otherch1 = 0, latefeech1 = 0;
                if (dt1 != null)
                {
                    Int32 columncount = dt1.Columns.Count - 0;
                     context.Response.Write("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:11.0pt; font-family:Calibri; background:white; margin:0px auto;width:900px;'> <TR>");
                    if (dt1.Rows.Count <= 65536)
                    {
                        int count = 1;
                        //  context.Response.Write("<TD colspan='" + (dt2.Columns.Count + 1) + "'>");


                        // context.Response.Write("</td></TR><tr><td colspan='13'  align='center'>" + dt1.Rows[0]["Batch_code"] + "</td></tr><TR>");
                         context.Response.Write("</td></TR><tr><td colspan='14'  align='center'>PRE-PRIMARY</td></tr><TR>");
                         context.Response.Write("<td>Sr.No.</td>");
                        for (Int32 z = 0; z <= columncount - 1; z++)
                        {
                             context.Response.Write("<Td align='center' style='font-weight:bold;'>");
                             context.Response.Write("<B>");
                             context.Response.Write(dt1.Columns[z].ColumnName);
                             context.Response.Write("</B>");
                             context.Response.Write("</Td>");
                        }
                         context.Response.Write("</TR>");

                        // Get DataTable Column's Row 
                        foreach (DataRow row in dt1.Rows)
                        {
                            //Write in new row 
                             context.Response.Write("<TR>");
                             context.Response.Write("<td>" + count + "</td>");
                            for (int i = 0; i <= columncount - 1; i++)
                            {
                                if (i == 11)
                                {
                                     context.Response.Write("<Td align='right'>");
                                    // Total3 += Convert.ToDecimal(row[i]);
                                }
                                else
                                     context.Response.Write("<Td align='left'>");



                                if (Convert.ToString(row[12]).ToLower() == "cash" && i == 5)
                                {
                                    termc1 += Convert.ToDecimal(row[i]);
                                }
                                else if (i == 5) { termch1 += Convert.ToDecimal(row[i]); }

                                if (Convert.ToString(row[12]).ToLower() == "cash" && i == 6)
                                {
                                    monthc1 += Convert.ToDecimal(row[i]);
                                }
                                else if (i == 6) { monthch1 += Convert.ToDecimal(row[i]); }

                                if (Convert.ToString(row[12]).ToLower() == "cash" && i == 7)
                                {
                                    admissionc1 += Convert.ToDecimal(row[i]);
                                }
                                else if (i == 7) { admissionch1 += Convert.ToDecimal(row[i]); }

                                if (Convert.ToString(row[12]).ToLower() == "cash" && i == 8)
                                {
                                    bookc1 += Convert.ToDecimal(row[i]);
                                }
                                else if (i == 8) { bookch1 += Convert.ToDecimal(row[i]); }

                                if (Convert.ToString(row[12]).ToLower() == "cash" && i == 9)
                                {
                                    uniformc1 += Convert.ToDecimal(row[i]);
                                }
                                else if (i == 9) { uniformch1 += Convert.ToDecimal(row[i]); }

                                if (Convert.ToString(row[12]).ToLower() == "cash" && i == 10)
                                {
                                    otherc1 += Convert.ToDecimal(row[i]);
                                }
                                else if (i == 10) { otherch1 += Convert.ToDecimal(row[i]); }

                                if (Convert.ToString(row[12]).ToLower() == "cash" && i == 11)
                                {
                                    latefeec1 += Convert.ToDecimal(row[i]);
                                }
                                else if (i == 11) { latefeech1 += Convert.ToDecimal(row[i]); }

                                if (i == 12)
                                {

                                     context.Response.Write(row[i].ToString() == "" ? "-" : row[i].ToString());


                                }
                                else
                                     context.Response.Write(row[i].ToString() == "" ? "-" : row[i].ToString());
                                 context.Response.Write("</Td>");


                            }
                             context.Response.Write("</TR>");
                            count++;
                        }
                        Cash1 = termc1 + monthc1 + admissionc1 + bookc1 + uniformc1 + otherc1 + latefeec1;
                        Cheque1 = termch1 + monthch1 + admissionch1 + bookch1 + uniformch1 + otherch1 + latefeech1;
                        total1 = Cash1 + Cheque1;
                         context.Response.Write("<TR>");
                         context.Response.Write("<Td style='text-align:center;font-weight:bold;' colspan='3'>Cash&emsp;&emsp;" + Cash1 + "</Td>");
                         context.Response.Write("<Td style='text-align:center;font-weight:bold;' colspan='5'>Cheque&emsp;&emsp;" + Cheque1 + "</Td>");
                         context.Response.Write("<Td style='text-align:center;font-weight:bold;' colspan='6'>Total&emsp;&emsp;" + total1 + "</Td>");
                         context.Response.Write("</TR>");
                    }
                     context.Response.Write("</Table>");
                     context.Response.Write("</font>");
                }
            }
             context.Response.Write("<br/><br/>");

            if (dt2.Rows.Count > 0)
            {
                decimal termc2 = 0, monthc2 = 0, admissionc2 = 0, bookc2 = 0, uniformc2 = 0, otherc2 = 0, latefeec2 = 0;

                decimal termch2 = 0, monthch2 = 0, admissionch2 = 0, bookch2 = 0, uniformch2 = 0, otherch2 = 0, latefeech2 = 0;
                if (dt2 != null)
                {
                    Int32 columncount = dt2.Columns.Count - 0;
                     context.Response.Write("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:11.0pt; font-family:Calibri; background:white; margin:0px auto;width:900px;'> <TR>");
                    if (dt2.Rows.Count <= 65536)
                    {
                        int count = 1;
                        //  context.Response.Write("<TD colspan='" + (dt2.Columns.Count + 1) + "'>");


                        // context.Response.Write("</td></TR><tr><td colspan='13'  align='center'>" + dt2.Rows[0]["Batch_code"] + "</td></tr><TR>");
                         context.Response.Write("</td></TR><tr><td colspan='14'  align='center'>PRIMARY</td></tr><TR>");
                         context.Response.Write("<td>Sr.No.</td>");
                        for (Int32 z = 0; z <= columncount - 1; z++)
                        {
                             context.Response.Write("<Td align='center' style='font-weight:bold;'>");
                             context.Response.Write("<B>");
                             context.Response.Write(dt2.Columns[z].ColumnName);
                             context.Response.Write("</B>");
                             context.Response.Write("</Td>");
                        }
                         context.Response.Write("</TR>");

                        // Get DataTable Column's Row 
                        foreach (DataRow row in dt2.Rows)
                        {
                            //Write in new row 
                             context.Response.Write("<TR>");
                             context.Response.Write("<td>" + count + "</td>");
                            for (int i = 0; i <= columncount - 1; i++)
                            {
                                if (i == 11)
                                {
                                     context.Response.Write("<Td align='right'>");
                                    // Total3 += Convert.ToDecimal(row[i]);
                                }
                                else
                                     context.Response.Write("<Td align='left'>");



                                if (Convert.ToString(row[12]).ToLower() == "cash" && i == 5)
                                {
                                    termc2 += Convert.ToDecimal(row[i]);
                                }
                                else if (i == 5) { termch2 += Convert.ToDecimal(row[i]); }

                                if (Convert.ToString(row[12]).ToLower() == "cash" && i == 6)
                                {
                                    monthc2 += Convert.ToDecimal(row[i]);
                                }
                                else if (i == 6) { monthch2 += Convert.ToDecimal(row[i]); }

                                if (Convert.ToString(row[12]).ToLower() == "cash" && i == 7)
                                {
                                    admissionc2 += Convert.ToDecimal(row[i]);
                                }
                                else if (i == 7) { admissionch2 += Convert.ToDecimal(row[i]); }

                                if (Convert.ToString(row[12]).ToLower() == "cash" && i == 8)
                                {
                                    bookc2 += Convert.ToDecimal(row[i]);
                                }
                                else if (i == 8) { bookch2 += Convert.ToDecimal(row[i]); }

                                if (Convert.ToString(row[12]).ToLower() == "cash" && i == 9)
                                {
                                    uniformc2 += Convert.ToDecimal(row[i]);
                                }
                                else if (i == 9) { uniformch2 += Convert.ToDecimal(row[i]); }

                                if (Convert.ToString(row[12]).ToLower() == "cash" && i == 10)
                                {
                                    otherc2 += Convert.ToDecimal(row[i]);
                                }
                                else if (i == 10) { otherch2 += Convert.ToDecimal(row[i]); }

                                if (Convert.ToString(row[12]).ToLower() == "cash" && i == 11)
                                {
                                    latefeec2 += Convert.ToDecimal(row[i]);
                                }
                                else if (i == 11) { latefeech2 += Convert.ToDecimal(row[i]); }

                                if (i == 12)
                                {

                                     context.Response.Write(row[i].ToString() == "" ? "-" : row[i].ToString());


                                }
                                else
                                     context.Response.Write(row[i].ToString() == "" ? "-" : row[i].ToString());
                                 context.Response.Write("</Td>");

                            }
                             context.Response.Write("</TR>");
                            count++;
                        }
                        Cash2 = termc2 + monthc2 + admissionc2 + bookc2 + uniformc2 + otherc2 + latefeec2;
                        Cheque2 = termch2 + monthch2 + admissionch2 + bookch2 + uniformch2 + otherch2 + latefeech2;
                        total2 = Cash2 + Cheque2;
                         context.Response.Write("<TR>");
                         context.Response.Write("<Td style='text-align:center;font-weight:bold;' colspan='3'>Cash&emsp;&emsp;" + Cash2 + "</Td>");
                         context.Response.Write("<Td style='text-align:center;font-weight:bold;' colspan='5'>Cheque&emsp;&emsp;" + Cheque2 + "</Td>");
                         context.Response.Write("<Td style='text-align:center;font-weight:bold;' colspan='6'>Total&emsp;&emsp;" + total2 + "</Td>");
                         context.Response.Write("</TR>");
                    }
                     context.Response.Write("</Table>");
                     context.Response.Write("</font>");
                }
            }
             context.Response.Write("<br/><br/>");
            if (dt3.Rows.Count > 0)
            {
                decimal termc3 = 0, monthc3 = 0, admissionc3 = 0, bookc3 = 0, uniformc3 = 0, otherc3 = 0, latefeec3 = 0;

                decimal termch3 = 0, monthch3 = 0, admissionch3 = 0, bookch3 = 0, uniformch3 = 0, otherch3 = 0, latefeech3 = 0;
                if (dt3 != null)
                {
                    Int32 columncount = dt3.Columns.Count - 0;
                     context.Response.Write("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:11.0pt; font-family:Calibri; background:white; margin:0px auto;width:900px;'> <TR>");
                    if (dt3.Rows.Count <= 65536)
                    {
                        int count = 1;
                        //    context.Response.Write("<TD colspan='" + (dt3.Columns.Count + 1) + "'>");


                        // context.Response.Write("</td></TR><tr><td colspan='13'  align='center'>" + dt3.Rows[0]["Batch_code"] + "</td></tr><TR>");
                         context.Response.Write("</td></TR><tr><td colspan='14'  align='center'>SECONDARY</td></tr><TR>");
                         context.Response.Write("<td>Sr.No.</td>");
                        for (Int32 z = 0; z <= columncount - 1; z++)
                        {
                             context.Response.Write("<Td align='center' style='font-weight:bold;'>");
                             context.Response.Write("<B>");
                             context.Response.Write(dt3.Columns[z].ColumnName);
                             context.Response.Write("</B>");
                             context.Response.Write("</Td>");
                        }
                         context.Response.Write("</TR>");

                        // Get DataTable Column's Row 
                        foreach (DataRow row in dt3.Rows)
                        {
                            //Write in new row 
                             context.Response.Write("<TR>");
                             context.Response.Write("<td>" + count + "</td>");
                            for (int i = 0; i <= columncount - 1; i++)
                            {
                                if (i == 11)
                                {
                                     context.Response.Write("<Td align='right'>");
                                    // Total3 += Convert.ToDecimal(row[i]);
                                }
                                else
                                     context.Response.Write("<Td align='left'>");



                                if (Convert.ToString(row[12]).ToLower() == "cash" && i == 5)
                                {
                                    termc3 += Convert.ToDecimal(row[i]);
                                }
                                else if (i == 5) { termch3 += Convert.ToDecimal(row[i]); }

                                if (Convert.ToString(row[12]).ToLower() == "cash" && i == 6)
                                {
                                    monthc3 += Convert.ToDecimal(row[i]);
                                }
                                else if (i == 6) { monthch3 += Convert.ToDecimal(row[i]); }

                                if (Convert.ToString(row[12]).ToLower() == "cash" && i == 7)
                                {
                                    admissionc3 += Convert.ToDecimal(row[i]);
                                }
                                else if (i == 7) { admissionch3 += Convert.ToDecimal(row[i]); }

                                if (Convert.ToString(row[12]).ToLower() == "cash" && i == 8)
                                {
                                    bookc3 += Convert.ToDecimal(row[i]);
                                }
                                else if (i == 8) { bookch3 += Convert.ToDecimal(row[i]); }

                                if (Convert.ToString(row[12]).ToLower() == "cash" && i == 9)
                                {
                                    uniformc3 += Convert.ToDecimal(row[i]);
                                }
                                else if (i == 9) { uniformch3 += Convert.ToDecimal(row[i]); }

                                if (Convert.ToString(row[12]).ToLower() == "cash" && i == 10)
                                {
                                    otherc3 += Convert.ToDecimal(row[i]);
                                }
                                else if (i == 10) { otherch3 += Convert.ToDecimal(row[i]); }

                                if (Convert.ToString(row[12]).ToLower() == "cash" && i == 11)
                                {
                                    latefeec3 += Convert.ToDecimal(row[i]);
                                }
                                else if (i == 11) { latefeech3 += Convert.ToDecimal(row[i]); }

                                if (i == 12)
                                {

                                     context.Response.Write(row[i].ToString() == "" ? "-" : row[i].ToString());


                                }
                                else
                                     context.Response.Write(row[i].ToString() == "" ? "-" : row[i].ToString());
                                 context.Response.Write("</Td>");

                            }
                             context.Response.Write("</TR>");
                            count++;
                        }
                        Cash3 = termc3 + monthc3 + admissionc3 + bookc3 + uniformc3 + otherc3 + latefeec3;
                        Cheque3 = termch3 + monthch3 + admissionch3 + bookch3 + uniformch3 + otherch3 + latefeech3;
                        total3 = Cash3 + Cheque3;
                         context.Response.Write("<TR>");
                         context.Response.Write("<Td style='text-align:center;font-weight:bold;' colspan='3'>Cash&emsp;&emsp;" + Cash3 + "</Td>");
                         context.Response.Write("<Td style='text-align:center;font-weight:bold;' colspan='5'>Cheque&emsp;&emsp;" + Cheque3 + "</Td>");
                         context.Response.Write("<Td style='text-align:center;font-weight:bold;' colspan='6'>Total&emsp;&emsp;" + total3 + "</Td>");
                         context.Response.Write("</TR>");
                    }
                     context.Response.Write("</Table>");
                     context.Response.Write("</font>");
                }
            }

             context.Response.Write("<br/><br/>");

             if (dt4.Rows.Count > 0)
             {
                 decimal termc4 = 0, monthc4 = 0, admissionc4 = 0, bookc4 = 0, uniformc4 = 0, otherc4 = 0, latefeec4 = 0;

                 decimal termch4 = 0, monthch4 = 0, admissionch4 = 0, bookch4 = 0, uniformch4 = 0, otherch4 = 0, latefeech4 = 0;
                 if (dt4 != null)
                 {
                     Int32 columncount = dt4.Columns.Count - 0;
                     context.Response.Write("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:11.0pt; font-family:Calibri; background:white; margin:0px auto;width:900px;'> <TR>");
                     if (dt4.Rows.Count <= 65536)
                     {
                         int count = 1;
                         //    context.Response.Write("<TD colspan='" + (dt4.Columns.Count + 1) + "'>");


                         // context.Response.Write("</td></TR><tr><td colspan='13'  align='center'>" + dt4.Rows[0]["Batch_code"] + "</td></tr><TR>");
                         context.Response.Write("</td></TR><tr><td colspan='14'  align='center'>JR.COLLEGE</td></tr><TR>");
                         context.Response.Write("<td>Sr.No.</td>");
                         for (Int32 z = 0; z <= columncount - 1; z++)
                         {
                             context.Response.Write("<Td align='center' style='font-weight:bold;'>");
                             context.Response.Write("<B>");
                             context.Response.Write(dt4.Columns[z].ColumnName);
                             context.Response.Write("</B>");
                             context.Response.Write("</Td>");
                         }
                         context.Response.Write("</TR>");

                         // Get DataTable Column's Row 
                         foreach (DataRow row in dt4.Rows)
                         {
                             //Write in new row 
                             context.Response.Write("<TR>");
                             context.Response.Write("<td>" + count + "</td>");
                             for (int i = 0; i <= columncount - 1; i++)
                             {
                                 if (i == 11)
                                 {
                                     context.Response.Write("<Td align='right'>");
                                     // Total3 += Convert.ToDecimal(row[i]);
                                 }
                                 else
                                     context.Response.Write("<Td align='left'>");



                                 if (Convert.ToString(row[12]).ToLower() == "cash" && i == 5)
                                 {
                                     termc4 += Convert.ToDecimal(row[i]);
                                 }
                                 else if (i == 5) { termch4 += Convert.ToDecimal(row[i]); }

                                 if (Convert.ToString(row[12]).ToLower() == "cash" && i == 6)
                                 {
                                     monthc4 += Convert.ToDecimal(row[i]);
                                 }
                                 else if (i == 6) { monthch4 += Convert.ToDecimal(row[i]); }

                                 if (Convert.ToString(row[12]).ToLower() == "cash" && i == 7)
                                 {
                                     admissionc4 += Convert.ToDecimal(row[i]);
                                 }
                                 else if (i == 7) { admissionch4 += Convert.ToDecimal(row[i]); }

                                 if (Convert.ToString(row[12]).ToLower() == "cash" && i == 8)
                                 {
                                     bookc4 += Convert.ToDecimal(row[i]);
                                 }
                                 else if (i == 8) { bookch4 += Convert.ToDecimal(row[i]); }

                                 if (Convert.ToString(row[12]).ToLower() == "cash" && i == 9)
                                 {
                                     uniformc4 += Convert.ToDecimal(row[i]);
                                 }
                                 else if (i == 9) { uniformch4 += Convert.ToDecimal(row[i]); }

                                 if (Convert.ToString(row[12]).ToLower() == "cash" && i == 10)
                                 {
                                     otherc4 += Convert.ToDecimal(row[i]);
                                 }
                                 else if (i == 10) { otherch4 += Convert.ToDecimal(row[i]); }

                                 if (Convert.ToString(row[12]).ToLower() == "cash" && i == 11)
                                 {
                                     latefeec4 += Convert.ToDecimal(row[i]);
                                 }
                                 else if (i == 11) { latefeech4 += Convert.ToDecimal(row[i]); }

                                 if (i == 12)
                                 {

                                     context.Response.Write(row[i].ToString() == "" ? "-" : row[i].ToString());


                                 }
                                 else
                                     context.Response.Write(row[i].ToString() == "" ? "-" : row[i].ToString());
                                 context.Response.Write("</Td>");

                             }
                             context.Response.Write("</TR>");
                             count++;
                         }
                         Cash4 = termc4 + monthc4 + admissionc4 + bookc4 + uniformc4 + otherc4 + latefeec4;
                         Cheque4 = termch4 + monthch4 + admissionch4 + bookch4 + uniformch4 + otherch4 + latefeech4;
                         total4 = Cash4 + Cheque4;
                         context.Response.Write("<TR>");
                         context.Response.Write("<Td style='text-align:center;font-weight:bold;' colspan='3'>Cash&emsp;&emsp;" + Cash4 + "</Td>");
                         context.Response.Write("<Td style='text-align:center;font-weight:bold;' colspan='5'>Cheque&emsp;&emsp;" + Cheque4 + "</Td>");
                         context.Response.Write("<Td style='text-align:center;font-weight:bold;' colspan='6'>Total&emsp;&emsp;" + total4 + "</Td>");
                         context.Response.Write("</TR>");
                     }
                     context.Response.Write("</Table>");
                     context.Response.Write("</font>");
                 }
             }

             decimal alltotal = total1 + total2 + total3 + total4;
            decimal Cashall = 0, Chequeall = 0;
            Cashall = Cash1 + Cash2 + Cash3 + Cash4;
            Chequeall = Cheque1 + Cheque2 + Cheque3 + Cheque4;
             context.Response.Write("<br/><br/>");
             context.Response.Write("<table  border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:11.0pt; font-family:Calibri; background:white; margin:0px auto;width:900px;'>");
            // context.Response.Write("<td colspan='7' align='center'><b>Total</b></TD><TD align='right'><b>" + admission + "</b></TD><TD align='right'><b>" + term + "</b></TD><TD align='right'><b>" + month + "</b></TD><TD align='right'><b>" + uniform + "</b></TD><TD align='right'><b>" + book + "</b></TD><TD align='right'><b>" + other + "</b></TD>");
            //  context.Response.Write("<tr><td colspan='10' align='center'><b>TOTAL</b></td></tr>");
             context.Response.Write("<TR>");
             context.Response.Write("<Td style='text-align:center;font-weight:bold;' colspan='3'>Cash&emsp;&emsp;" + Cashall + "</Td>");
             context.Response.Write("<Td style='text-align:center;font-weight:bold;' colspan='5'>Cheque&emsp;&emsp;" + Chequeall + "</Td>");
             context.Response.Write("<Td style='text-align:center;font-weight:bold;' colspan='5'>Total&emsp;&emsp;" + alltotal + "</Td>");
             context.Response.Write("</TR>");
             context.Response.Write("</Table>");
           

            context.Response.Flush();
            context.Response.End();


        }
        catch (Exception ex)
        {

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
        DateTime datestart = new DateTime();
        DataTable dtadmission2 = new DataTable();

        DataTable data1 = new DataTable();
        DateTime dateend = new DateTime();
        string condition = "", condition1 = "", usercondition = "", selectstatement="";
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


            if (modeofpay == "1") //cash
            {
                selectstatement = string.Format(@"select distinct receipt_no 'Receipt No',gr_number 'GR No',applicant_type
'Student Code',a.roll_number 'Roll No',surname+' '+name+' '+father_name as 'Name',(isnull(fee_paid,0)+ISNULL(charityfee,0)) 'Amount',acadmicyear 'Year',convert(varchar,a.Created_On,101) 'Date',
'ADMISSION' 'Fee Type',a.Batch_Code,Roman_Keyword+'/'+a.Division 'Std',a.isrenewed,a.Acadmic_Year,'SCHOOL' INSTITUTE,case when Cheque_DD_No!=0 then 'Cheque/'+cheque_dd_no  when Cheque_DD_No=0 then 'Cash' end 'payment',a.No_Month_Fees  'No of month',a.id,isnull(a.Term_Fee_I,0)+ISNULL(a.Term_Fee_II,0) 'Term',
a.Addmission_Fee, b.month_fee*(a.No_Month_Fees) 'month_fee',isnull(a.uniform_fee,0) uniform_fee,0.00 'other_fee',isnull(a.book_fee,0) book_fee,isnull(a.latefees,0) 'latefee'  
from tbladmissionfeemaster a,tblbatchmaster b, tblcompanymaster c ,tblclassmaster d 
where a.Acadmic_Year = c.CompanyCode and a.acadmic_year=b.acadmic_year and a.acadmic_year=d.acadmic_year and a.batch_code=b.batchcode and b.BatchCode=d.BatchCode and
fee_paid != '0.00' and a.class_name=d.class_name and batch_for=a.class_name and  a.Division=d.division and ISNULL(a.Cheque_DD_No, 0) = 0 and ISNULL(a.Bank_Name,'')='' and ISNULL(a.Branch,'')='' {0} {2} {3}
union all
select distinct receipt_no 'Receipt No',a.gr_number 'GR No',convert(varchar,applicant_no) 'Student Code',a.roll_number 'Roll No',
surname+' '+name+' '+father_name as 'Name',receipt_amount 'Amount' ,acadmicyear 'Year',convert(varchar,a.Created_On,101) 'Date',
case when Fee_Type=5 then 'UNIFORM' when Fee_Type=3 then 'COMPUTER' when Fee_Type=6 then 'BOOK' when Fee_Type=7 then 'ADDITIONAL' when Fee_Type=8 then 'Transfer' 
when Fee_Type=9 then 'FEE'  when Fee_Type=10 then 'DANCE' when Fee_Type=11 then 'BUS' when Fee_Type=14 then 'OTHER' when Fee_Type=16 then 'LIBRARY FINE' 
END	 'Fee Type',a.Batch_Code,Roman_Keyword+'/'+a.Division 'Std',a.gr_number 'GR No',a.Acadmic_Year,'SCHOOL' INSTITUTE,case when Cheque_DD_No!=0 then 'Cheque/'+cheque_dd_no when Cheque_DD_No=0 then 'Cash' end 'payment',a.No_Month_Fees 'No of month',a.id,isnull(a.Term_Fee_I,0)+ISNULL(a.Term_Fee_II,0) 'Term',
0.00 'Addmission_Fee',c.month_fee*(isnull(a.No_Month_fees,0)) 'month_fee',isnull(a.uniform_fee,0) uniform_fee ,isnull(a.other_fee,0) other_fee,isnull(a.book_fee,0) book_fee,isnull(a.latefee,0) 'latefee'  
from tblfeemaster a,tblstudentmaster b, tblbatchmaster c,tblcompanymaster d,tblclassmaster e
where a.applicant_no = b.Student_Code and isnull(Receipt_Amount,0)!=0 and isnull(isbounced,0)!=1 and convert(varchar,a.batch_code)=convert(varchar,c.batchcode) and ISNULL(a.Cheque_DD_No, 0) = 0 and ISNULL(a.Bank_Name,'')='' and ISNULL(a.Branch,'')='' 
and batch_for=a.class_id and e.class_name=a.class_Id and a.division=e.division and a.acadmic_year=e.acadmic_year and a.Acadmic_Year=d.CompanyCode and a.acadmic_year=c.acadmic_year
and a.class_id=e.class_name 
{0} {3} order by date", condition, Convert.ToInt32(HttpContext.Current.Session["Year"]), condition1, usercondition);
            }
            else if (modeofpay == "2") //cheque
            {
                selectstatement = string.Format(@"select distinct receipt_no 'Receipt No',gr_number 'GR No',applicant_type
'Student Code',a.roll_number 'Roll No',surname+' '+name+' '+father_name as 'Name',(isnull(fee_paid,0)+ISNULL(charityfee,0)) 'Amount',acadmicyear 'Year',convert(varchar,a.Created_On,101) 'Date',
'ADMISSION' 'Fee Type',a.Batch_Code,Roman_Keyword+'/'+a.Division 'Std',a.isrenewed,a.Acadmic_Year,'SCHOOL' INSTITUTE,case when Cheque_DD_No!=0 then 'Cheque/'+cheque_dd_no  when Cheque_DD_No=0 then 'Cash' end 'payment',a.No_Month_Fees  'No of month',a.id,isnull(a.Term_Fee_I,0)+ISNULL(a.Term_Fee_II,0) 'Term',
a.Addmission_Fee, b.month_fee*(a.No_Month_Fees) 'month_fee',isnull(a.uniform_fee,0) uniform_fee,0.00 'other_fee',isnull(a.book_fee,0) book_fee,isnull(a.latefees,0) 'latefee'  
from tbladmissionfeemaster a,tblbatchmaster b, tblcompanymaster c ,tblclassmaster d 
where a.Acadmic_Year = c.CompanyCode and a.acadmic_year=b.acadmic_year and a.acadmic_year=d.acadmic_year and a.batch_code=b.batchcode and b.BatchCode=d.BatchCode and
fee_paid != '0.00' and a.class_name=d.class_name and batch_for=a.class_name and  a.Division=d.division and ISNULL(a.Cheque_DD_No, 0) != 0 {0} {2} {3}
union all
select distinct receipt_no 'Receipt No',a.gr_number 'GR No',convert(varchar,applicant_no) 'Student Code',a.roll_number 'Roll No',
surname+' '+name+' '+father_name as 'Name',receipt_amount 'Amount' ,acadmicyear 'Year',convert(varchar,a.Created_On,101) 'Date',
case when Fee_Type=5 then 'UNIFORM' when Fee_Type=3 then 'COMPUTER' when Fee_Type=6 then 'BOOK' when Fee_Type=7 then 'ADDITIONAL' when Fee_Type=8 then 'Transfer' 
when Fee_Type=9 then 'FEE'  when Fee_Type=10 then 'DANCE' when Fee_Type=11 then 'BUS' when Fee_Type=14 then 'OTHER' when Fee_Type=16 then 'LIBRARY FINE' 
END	 'Fee Type',a.Batch_Code,Roman_Keyword+'/'+a.Division 'Std',a.gr_number 'GR No',a.Acadmic_Year,'SCHOOL' INSTITUTE,case when Cheque_DD_No!=0 then 'Cheque/'+cheque_dd_no when Cheque_DD_No=0 then 'Cash' end 'payment',a.No_Month_Fees 'No of month',a.id,isnull(a.Term_Fee_I,0)+ISNULL(a.Term_Fee_II,0) 'Term',
0.00 'Addmission_Fee',c.month_fee*(isnull(a.No_Month_fees,0)) 'month_fee',isnull(a.uniform_fee,0) uniform_fee ,isnull(a.other_fee,0) other_fee,isnull(a.book_fee,0) book_fee,isnull(a.latefee,0) 'latefee'  
from tblfeemaster a,tblstudentmaster b, tblbatchmaster c,tblcompanymaster d,tblclassmaster e
where a.applicant_no = b.Student_Code and isnull(Receipt_Amount,0)!=0 and isnull(isbounced,0)!=1 and convert(varchar,a.batch_code)=convert(varchar,c.batchcode) and ISNULL(a.Cheque_DD_No, 0) != 0
and batch_for=a.class_id and e.class_name=a.class_Id and a.division=e.division and a.acadmic_year=e.acadmic_year and a.Acadmic_Year=d.CompanyCode and a.acadmic_year=c.acadmic_year
and a.class_id=e.class_name 
{0} {3} order by date", condition, Convert.ToInt32(HttpContext.Current.Session["Year"]), condition1, usercondition);
            }
            else   //both
            {
                selectstatement = string.Format(@"select distinct receipt_no 'Receipt No',gr_number 'GR No',applicant_type
'Student Code',a.roll_number 'Roll No',surname+' '+name+' '+father_name as 'Name',(isnull(fee_paid,0)+ISNULL(charityfee,0)) 'Amount',acadmicyear 'Year',convert(varchar,a.Created_On,101) 'Date',
'ADMISSION' 'Fee Type',a.Batch_Code,Roman_Keyword+'/'+a.Division 'Std',a.isrenewed,a.Acadmic_Year,'SCHOOL' INSTITUTE,case when Cheque_DD_No!=0 then 'Cheque/'+cheque_dd_no  when Cheque_DD_No=0 then 'Cash' end 'payment',a.No_Month_Fees  'No of month',a.id,isnull(a.Term_Fee_I,0)+ISNULL(a.Term_Fee_II,0) 'Term',
a.Addmission_Fee, b.month_fee*(a.No_Month_Fees) 'month_fee',isnull(a.uniform_fee,0) uniform_fee,0.00 'other_fee',isnull(a.book_fee,0) book_fee,isnull(a.latefees,0) 'latefee'  
from tbladmissionfeemaster a,tblbatchmaster b, tblcompanymaster c ,tblclassmaster d 
where a.Acadmic_Year = c.CompanyCode and a.acadmic_year=b.acadmic_year and a.acadmic_year=d.acadmic_year and a.batch_code=b.batchcode and b.BatchCode=d.BatchCode and
fee_paid != '0.00' and a.class_name=d.class_name and batch_for=a.class_name and  a.Division=d.division {0} {2} {3}
union all
select distinct receipt_no 'Receipt No',a.gr_number 'GR No',convert(varchar,applicant_no) 'Student Code',a.roll_number 'Roll No',
surname+' '+name+' '+father_name as 'Name',receipt_amount 'Amount' ,acadmicyear 'Year',convert(varchar,a.Created_On,101) 'Date',
case when Fee_Type=5 then 'UNIFORM' when Fee_Type=3 then 'COMPUTER' when Fee_Type=6 then 'BOOK' when Fee_Type=7 then 'ADDITIONAL' when Fee_Type=8 then 'Transfer' 
when Fee_Type=9 then 'FEE'  when Fee_Type=10 then 'DANCE' when Fee_Type=11 then 'BUS' when Fee_Type=14 then 'OTHER' when Fee_Type=16 then 'LIBRARY FINE' 
END	 'Fee Type',a.Batch_Code,Roman_Keyword+'/'+a.Division 'Std',a.gr_number 'GR No',a.Acadmic_Year,'SCHOOL' INSTITUTE,case when Cheque_DD_No!=0 then 'Cheque/'+cheque_dd_no when Cheque_DD_No=0 then 'Cash' end 'payment',a.No_Month_Fees 'No of month',a.id,isnull(a.Term_Fee_I,0)+ISNULL(a.Term_Fee_II,0) 'Term',
0.00 'Addmission_Fee',c.month_fee*(isnull(a.No_Month_fees,0)) 'month_fee',isnull(a.uniform_fee,0) uniform_fee ,isnull(a.other_fee,0) other_fee,isnull(a.book_fee,0) book_fee,isnull(a.latefee,0) 'latefee'  
from tblfeemaster a,tblstudentmaster b, tblbatchmaster c,tblcompanymaster d,tblclassmaster e
where a.applicant_no = b.Student_Code and isnull(Receipt_Amount,0)!=0 and isnull(isbounced,0)!=1 and convert(varchar,a.batch_code)=convert(varchar,c.batchcode) 
and batch_for=a.class_id and e.class_name=a.class_Id and a.division=e.division and a.acadmic_year=e.acadmic_year and a.Acadmic_Year=d.CompanyCode and a.acadmic_year=c.acadmic_year
and a.class_id=e.class_name 
{0} {3} order by date", condition, Convert.ToInt32(HttpContext.Current.Session["Year"]), condition1, usercondition);
            }
         
            decimal Cash = 0, Cheque = 0;


            dtadmission2 = op.GetTable4Command(selectstatement);

            if (dtadmission2.Rows.Count > 0)
            //{
            //    dtadmission2.Columns.AddRange(new DataColumn[]{
            //        new DataColumn("Month"),
            //        });//
                //DataRow row1 = dtadmission2.NewRow();
                //foreach (DataRow dr in dtadmission2.Rows)
                //{

            //        if (Convert.ToString(dr["Fee Type"]).ToUpper() == "ADMISSION")
            //        {
            //            Int32 intMonth = Convert.ToInt32(Convert.ToString(dr["No of month"]) == "" ? "0" : Convert.ToString(dr["No of month"]));
            //            if (intMonth != 0)
            //                Month = op.GetMonth(6);
            //            for (int i = 0; i < intMonth; i++)
            //            {
            //                if (i == intMonth - 1)
            //                    if (intMonth <= 6)
            //                    {
            //                        if ((i + 6) != 6)
            //                            Month = Month + "-" + op.GetMonth(i + 6) + "|" + intMonth;
            //                    }
            //                    else
            //                        Month = Month + "-" + op.GetMonth(i - 6) + "|" + intMonth;
            //            }
            //        }
            //      else  if (Convert.ToString(dr["Fee Type"]) == "TU/CM/T-II/EX/IN")
            //            {
            //        string previousmonth = op.ExecuteScalar4Command(string.Format(@"select isnull(No_Month_Fees,0) from tbladmissionfeemaster where applicant_type='{0}' and acadmic_year={1} and isnull(iscancelled,0)=0", Convert.ToInt32(dr["student code"]), Convert.ToInt32(HttpContext.Current.Session["Year"])));
            //        string NoofMonth_fee = op.ExecuteScalar4Command(string.Format(@"select sum(No_Month_Fees) from  tblfeemaster where applicant_no={0} and fee_type=9 and acadmic_year={1} and id<{2}", Convert.ToInt32(dr["student code"]), Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dr["id"])));
            //        Int32 NMonth = Convert.ToInt32(NoofMonth_fee == "" ? "0" : NoofMonth_fee);
            //        Int32 PMonth = Convert.ToInt32(previousmonth == "" ? "0" : previousmonth) + NMonth;
            //        Int32 intMonth = PMonth + Convert.ToInt32(Convert.ToString(dr["No of month"]) == "" ? "0" : Convert.ToString(dr["No of month"]));

            //        if (intMonth <= 6)
            //        {
            //            Month = op.GetMonth(PMonth + 6);
            //            if (((PMonth + 6) + (Convert.ToInt32(Convert.ToString(Convert.ToString(dr["No of month"])) == "" ? "0" : Convert.ToString(Convert.ToString(dr["No of month"]))) - 1)) != PMonth + 6)
            //                Month = Month + "-" + op.GetMonth(PMonth + 6 + Convert.ToInt32(Convert.ToString(Convert.ToString(dr["No of month"])) == "" ? "0" : Convert.ToString(Convert.ToString(dr["No of month"]))) - 1);
            //        }
            //        else
            //        {
            //            intMonth = PMonth + 6;
            //            if (intMonth <= 6)
            //            {
            //                Month = op.GetMonth(PMonth + 6);
            //                if (((PMonth + 6) + (Convert.ToInt32(Convert.ToString(Convert.ToString(dr["No of month"])) == "" ? "0" : Convert.ToString(Convert.ToString(dr["No of month"]))) - 1)) != PMonth + 6)
            //                    Month = Month + "-" + op.GetMonth(PMonth + 6 + Convert.ToInt32(Convert.ToString(Convert.ToString(dr["No of month"])) == "" ? "0" : Convert.ToString(Convert.ToString(dr["No of month"]))) - 1);
            //            }
            //            else
            //            {
            //                if (intMonth > 12)
            //                    Month = op.GetMonth(intMonth - 12);
            //                else
            //                    Month = op.GetMonth(intMonth);
            //                int MonthNew = Convert.ToInt32(Convert.ToString(Convert.ToString(dr["No of month"])) == "" ? "0" : Convert.ToString(Convert.ToString(dr["No of month"])));
            //                for (int i = intMonth + 1; i < MonthNew + intMonth; i++)
            //                {
            //                    if (i == (MonthNew + intMonth) - 1)
            //                    {
            //                        if (i > 12)
            //                            Month = Month + "-" + op.GetMonth(i - 12);
            //                        else
            //                            Month = Month + "-" + op.GetMonth(i);

            //                    }
            //                }
            //            }
            //        }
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
                //        }
                //    if (Month.Length == 6)
                //        Month = Month.Remove(0, 1);

                //    dr["Month"] = Month;
                //    Month = "";
                //}
        

                //data = dtadmission.DefaultView.ToTable(true, "Sr", "Receipt No", "Date", "Student Code", "Name", "Std", "Roll No", "Fee Type", "Amount");
                data1 = dtadmission2.DefaultView.ToTable(true, "Name", "Std", "GR No", "Receipt No", "Date", "Term", "month_fee", "Addmission_Fee", "book_Fee", "uniform_Fee", "other_Fee", "latefee" ,"payment");
                HttpContext.Current.Session["dt2"] = data1;

                decimal totalAmount = 0, totalAdmission = 0, totaluniform = 0, totalbook = 0, totalotherfee = 0, totalGrandTuition = 0, totalGrandTermI = 0, totalGrandlatefee=0;
                BusinessEntities bussiness = null;

                foreach (DataRow row in dtadmission2.Rows)
                {
                    bussiness = new BusinessEntities();
                    //string terms = "";
                    DateTime dt = DateTime.ParseExact(Convert.ToString(row["date"]).ToString(), "MM/dd/yyyy", CultureInfo.InvariantCulture);

                    string s = dt.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
                    //bussiness.Date = Convert.ToString(row["date"]);

                    bussiness.Date = s;
                    //  bussiness.Acadmicyear = Convert.ToString(row["year"]).ToUpper();
                    //    bussiness.RollNumber = Convert.ToInt32(row["Roll No"]);
                    bussiness.ReceiptNo = Convert.ToInt16(row["receipt no"]);
                    bussiness.strClass = Convert.ToString(row["Std"]);
                    //  bussiness.BatchCode = Convert.ToString(row["Batch_Code"]);
                    bussiness.GRNumber = Convert.ToString(row["Gr No"]).ToUpper();
                    // bussiness.PaidFee = Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);
                    //totalAmount += Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);
                    bussiness.Name = Convert.ToString(row["Name"]).ToUpper();
                    // bussiness.strClass = Convert.ToString(row["student code"]).ToUpper();
                    // bussiness.Remarks = Convert.ToString(row["fee type"]);
                    // bussiness.institute = Convert.ToString(row["INSTITUTE"]);
                    bussiness.AdmissionFee = Convert.ToDecimal(row["Addmission_Fee"]);
                    bussiness.GrandIDCard = Convert.ToDecimal(row["book_fee"]);
                    bussiness.calenderfee = Convert.ToDecimal(row["uniform_fee"]);
                    bussiness.OtherFee = Convert.ToDecimal(row["other_fee"]);
                    bussiness.TermFee1 = Convert.ToDecimal(row["Term"]);
                    bussiness.monthfee = Convert.ToDecimal(row["month_fee"] == "" ? "0" : row["month_fee"]);
                    bussiness.lateFee = Convert.ToDecimal(Convert.ToString(row["latefee"]) == "" ? "0.00" : row["latefee"]);

                    if (Convert.ToString(row["payment"]).ToLower() == "cash")
                        Cash += Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);
                    else
                        Cheque += Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);
                    // bussiness.ChequeNo = Convert.ToInt32(row["Cheque_DD_No"]);
                    bussiness.NewAmount = Cash;
                    bussiness.NEWAmount = Cheque;
                    // bussiness.Address = terms;
                    // bussiness.Destination = admin_type;
                    bussiness.TotalFee = totalAmount;
                    bussiness.Source = Convert.ToString(row["payment"]);
                    // bussiness.Mother_Office_Address = Convert.ToString(row["Month"] == DBNull.Value ? "" : row["Month"]);
                    ilist.Add(bussiness);
                    totalAdmission += Convert.ToDecimal(row["Addmission_Fee"] == "" ? 0 : row["Addmission_Fee"]);
                    bussiness.ExamFee = totalAdmission;
                    totaluniform += Convert.ToDecimal(row["uniform_fee"] == "" ? 0 : row["uniform_fee"]);
                    bussiness.UniformFee = totaluniform;
                    totalbook += Convert.ToDecimal(row["book_fee"] == "" ? 0 : row["book_fee"]);
                    bussiness.bookfees = totalbook;
                    totalotherfee += Convert.ToDecimal(row["other_fee"] == "" ? 0 : row["other_fee"]);
                    bussiness.GrandOther = totalotherfee;

                    totalGrandTuition += Convert.ToDecimal(row["month_fee"] == "" ? 0 : row["month_fee"]);
                    bussiness.TutionFee = totalGrandTuition;
                    totalGrandTermI += Convert.ToDecimal(row["Term"] == "" ? 0 : row["Term"]);
                    bussiness.TermFee = totalGrandTermI;

                    totalGrandlatefee += Convert.ToDecimal(row["latefee"] == DBNull.Value ? 0 : row["latefee"]);
                    bussiness.latefee1 = totalGrandlatefee;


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
        DateTime datestart = new DateTime();
        DataTable dtadmission3 = new DataTable();
        string Month = "";
        string Month1 = "";
        DataTable data1 = new DataTable();
        DateTime dateend = new DateTime();
        string condition = "", condition1 = "", usercondition = "", selectstatement="";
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

            if (modeofpay == "1") //cash
            {
                selectstatement = string.Format(@"select distinct receipt_no 'Receipt No',gr_number 'GR No',applicant_type
'Student Code',a.roll_number 'Roll No',surname+' '+name+' '+father_name as 'Name',(isnull(fee_paid,0)+ISNULL(charityfee,0)) 'Amount',acadmicyear 'Year',convert(varchar,a.Created_On,101) 'Date',
'ADMISSION' 'Fee Type',a.Batch_Code,Roman_Keyword+'/'+a.Division 'Std',a.isrenewed,a.Acadmic_Year,'SCHOOL' INSTITUTE, case when Cheque_DD_No!=0 then 'Cheque/'+cheque_dd_no when Cheque_DD_No=0 then 'Cash' end 'payment',a.No_Month_Fees  'No of month',a.id,isnull(a.Term_Fee_I,0)+ISNULL(a.Term_Fee_II,0) 'Term' ,
a.Addmission_Fee, b.month_fee*(a.No_Month_Fees) 'month_fee',isnull(a.uniform_fee,0) uniform_fee,0.00 'other_fee',isnull(a.book_fee,0) book_fee,isnull(a.latefees,0) 'latefee' 
from tbladmissionfeemaster a,tblbatchmaster b, tblcompanymaster c ,tblclassmaster d 
where a.Acadmic_Year = c.CompanyCode and a.acadmic_year=b.acadmic_year and a.acadmic_year=d.acadmic_year and a.batch_code=b.batchcode and b.BatchCode=d.BatchCode and
fee_paid != '0.00' and a.class_name=d.class_name and batch_for=a.class_name and  a.Division=d.division and ISNULL(a.Cheque_DD_No, 0) = 0 and ISNULL(a.Bank_Name,'')='' and ISNULL(a.Branch,'')='' {0} {2}  {3}
union all
select distinct receipt_no 'Receipt No',a.gr_number 'GR No',convert(varchar,applicant_no) 'Student Code',a.roll_number 'Roll No',
surname+' '+name+' '+father_name as 'Name',receipt_amount 'Amount' ,acadmicyear 'Year',convert(varchar,a.Created_On,101) 'Date',
case when Fee_Type=5 then 'UNIFORM' when Fee_Type=3 then 'COMPUTER' when Fee_Type=6 then 'BOOK' when Fee_Type=7 then 'ADDITIONAL' when Fee_Type=8 then 'Transfer' 
when Fee_Type=9 then 'FEE'  when Fee_Type=10 then 'DANCE' when Fee_Type=11 then 'BUS' when Fee_Type=14 then 'OTHER' when Fee_Type=16 then 'LIBRARY FINE' 
END	 'Fee Type',a.Batch_Code,Roman_Keyword+'/'+a.Division 'Std',a.gr_number 'GR No',a.Acadmic_Year,'SCHOOL' INSTITUTE,case when Cheque_DD_No!=0 then 'Cheque / '+Cheque_DD_No when Cheque_DD_No=0 then 'Cash' end 'payment' ,a.No_Month_Fees  'No of month',a.id,isnull(a.Term_Fee_I,0)+ISNULL(a.Term_Fee_II,0) 'Term',
0.00 'Addmission_Fee',c.month_fee*(isnull(a.No_Month_fees,0)) 'month_fee',isnull(a.uniform_fee,0) uniform_fee ,isnull(a.other_fee,0) other_fee,isnull(a.book_fee,0) book_fee ,isnull(a.latefee,0) 'latefee' 
from tblfeemaster a,tblstudentmaster b, tblbatchmaster c,tblcompanymaster d,tblclassmaster e
where a.applicant_no = b.Student_Code and isnull(Receipt_Amount,0)!=0 and isnull(isbounced,0)!=1 and convert(varchar,a.batch_code)=convert(varchar,c.batchcode) and ISNULL(a.Cheque_DD_No, 0) = 0 and ISNULL(a.Bank_Name,'')='' and ISNULL(a.Branch,'')='' 
and batch_for=a.class_id and e.class_name=a.class_Id and a.division=e.division and a.acadmic_year=e.acadmic_year and a.Acadmic_Year=d.CompanyCode and a.acadmic_year=c.acadmic_year
and a.class_id=e.class_name 
{0} {3} order by date", condition, Convert.ToInt32(HttpContext.Current.Session["Year"]), condition1, usercondition);
            }
            else if (modeofpay == "2") //cheque
            {
                selectstatement = string.Format(@"select distinct receipt_no 'Receipt No',gr_number 'GR No',applicant_type
'Student Code',a.roll_number 'Roll No',surname+' '+name+' '+father_name as 'Name',(isnull(fee_paid,0)+ISNULL(charityfee,0)) 'Amount',acadmicyear 'Year',convert(varchar,a.Created_On,101) 'Date',
'ADMISSION' 'Fee Type',a.Batch_Code,Roman_Keyword+'/'+a.Division 'Std',a.isrenewed,a.Acadmic_Year,'SCHOOL' INSTITUTE, case when Cheque_DD_No!=0 then 'Cheque/'+cheque_dd_no when Cheque_DD_No=0 then 'Cash' end 'payment',a.No_Month_Fees  'No of month',a.id,isnull(a.Term_Fee_I,0)+ISNULL(a.Term_Fee_II,0) 'Term' ,
a.Addmission_Fee, b.month_fee*(a.No_Month_Fees) 'month_fee',isnull(a.uniform_fee,0) uniform_fee,0.00 'other_fee',isnull(a.book_fee,0) book_fee,isnull(a.latefees,0) 'latefee' 
from tbladmissionfeemaster a,tblbatchmaster b, tblcompanymaster c ,tblclassmaster d 
where a.Acadmic_Year = c.CompanyCode and a.acadmic_year=b.acadmic_year and a.acadmic_year=d.acadmic_year and a.batch_code=b.batchcode and b.BatchCode=d.BatchCode and
fee_paid != '0.00' and a.class_name=d.class_name and batch_for=a.class_name and  a.Division=d.division and ISNULL(a.Cheque_DD_No, 0) != 0 {0} {2}  {3}
union all
select distinct receipt_no 'Receipt No',a.gr_number 'GR No',convert(varchar,applicant_no) 'Student Code',a.roll_number 'Roll No',
surname+' '+name+' '+father_name as 'Name',receipt_amount 'Amount' ,acadmicyear 'Year',convert(varchar,a.Created_On,101) 'Date',
case when Fee_Type=5 then 'UNIFORM' when Fee_Type=3 then 'COMPUTER' when Fee_Type=6 then 'BOOK' when Fee_Type=7 then 'ADDITIONAL' when Fee_Type=8 then 'Transfer' 
when Fee_Type=9 then 'FEE'  when Fee_Type=10 then 'DANCE' when Fee_Type=11 then 'BUS' when Fee_Type=14 then 'OTHER' when Fee_Type=16 then 'LIBRARY FINE' 
END	 'Fee Type',a.Batch_Code,Roman_Keyword+'/'+a.Division 'Std',a.gr_number 'GR No',a.Acadmic_Year,'SCHOOL' INSTITUTE,case when Cheque_DD_No!=0 then 'Cheque / '+Cheque_DD_No when Cheque_DD_No=0 then 'Cash' end 'payment' ,a.No_Month_Fees  'No of month',a.id,isnull(a.Term_Fee_I,0)+ISNULL(a.Term_Fee_II,0) 'Term',
0.00 'Addmission_Fee',c.month_fee*(isnull(a.No_Month_fees,0)) 'month_fee',isnull(a.uniform_fee,0) uniform_fee ,isnull(a.other_fee,0) other_fee,isnull(a.book_fee,0) book_fee ,isnull(a.latefee,0) 'latefee' 
from tblfeemaster a,tblstudentmaster b, tblbatchmaster c,tblcompanymaster d,tblclassmaster e
where a.applicant_no = b.Student_Code and isnull(Receipt_Amount,0)!=0 and isnull(isbounced,0)!=1 and convert(varchar,a.batch_code)=convert(varchar,c.batchcode) and ISNULL(a.Cheque_DD_No, 0) != 0
and batch_for=a.class_id and e.class_name=a.class_Id and a.division=e.division and a.acadmic_year=e.acadmic_year and a.Acadmic_Year=d.CompanyCode and a.acadmic_year=c.acadmic_year
and a.class_id=e.class_name 
{0} {3} order by date", condition, Convert.ToInt32(HttpContext.Current.Session["Year"]), condition1, usercondition);
            }
            else   //both
            {
                selectstatement = string.Format(@"select distinct receipt_no 'Receipt No',gr_number 'GR No',applicant_type
'Student Code',a.roll_number 'Roll No',surname+' '+name+' '+father_name as 'Name',(isnull(fee_paid,0)+ISNULL(charityfee,0)) 'Amount',acadmicyear 'Year',convert(varchar,a.Created_On,101) 'Date',
'ADMISSION' 'Fee Type',a.Batch_Code,Roman_Keyword+'/'+a.Division 'Std',a.isrenewed,a.Acadmic_Year,'SCHOOL' INSTITUTE, case when Cheque_DD_No!=0 then 'Cheque/'+cheque_dd_no when Cheque_DD_No=0 then 'Cash' end 'payment',a.No_Month_Fees  'No of month',a.id,isnull(a.Term_Fee_I,0)+ISNULL(a.Term_Fee_II,0) 'Term' ,
a.Addmission_Fee, b.month_fee*(a.No_Month_Fees) 'month_fee',isnull(a.uniform_fee,0) uniform_fee,0.00 'other_fee',isnull(a.book_fee,0) book_fee,isnull(a.latefees,0) 'latefee' 
from tbladmissionfeemaster a,tblbatchmaster b, tblcompanymaster c ,tblclassmaster d 
where a.Acadmic_Year = c.CompanyCode and a.acadmic_year=b.acadmic_year and a.acadmic_year=d.acadmic_year and a.batch_code=b.batchcode and b.BatchCode=d.BatchCode and
fee_paid != '0.00' and a.class_name=d.class_name and batch_for=a.class_name and  a.Division=d.division {0} {2}  {3}
union all
select distinct receipt_no 'Receipt No',a.gr_number 'GR No',convert(varchar,applicant_no) 'Student Code',a.roll_number 'Roll No',
surname+' '+name+' '+father_name as 'Name',receipt_amount 'Amount' ,acadmicyear 'Year',convert(varchar,a.Created_On,101) 'Date',
case when Fee_Type=5 then 'UNIFORM' when Fee_Type=3 then 'COMPUTER' when Fee_Type=6 then 'BOOK' when Fee_Type=7 then 'ADDITIONAL' when Fee_Type=8 then 'Transfer' 
when Fee_Type=9 then 'FEE'  when Fee_Type=10 then 'DANCE' when Fee_Type=11 then 'BUS' when Fee_Type=14 then 'OTHER' when Fee_Type=16 then 'LIBRARY FINE' 
END	 'Fee Type',a.Batch_Code,Roman_Keyword+'/'+a.Division 'Std',a.gr_number 'GR No',a.Acadmic_Year,'SCHOOL' INSTITUTE,case when Cheque_DD_No!=0 then 'Cheque / '+Cheque_DD_No when Cheque_DD_No=0 then 'Cash' end 'payment' ,a.No_Month_Fees  'No of month',a.id,isnull(a.Term_Fee_I,0)+ISNULL(a.Term_Fee_II,0) 'Term',
0.00 'Addmission_Fee',c.month_fee*(isnull(a.No_Month_fees,0)) 'month_fee',isnull(a.uniform_fee,0) uniform_fee ,isnull(a.other_fee,0) other_fee,isnull(a.book_fee,0) book_fee ,isnull(a.latefee,0) 'latefee' 
from tblfeemaster a,tblstudentmaster b, tblbatchmaster c,tblcompanymaster d,tblclassmaster e
where a.applicant_no = b.Student_Code and isnull(Receipt_Amount,0)!=0 and isnull(isbounced,0)!=1 and convert(varchar,a.batch_code)=convert(varchar,c.batchcode) 
and batch_for=a.class_id and e.class_name=a.class_Id and a.division=e.division and a.acadmic_year=e.acadmic_year and a.Acadmic_Year=d.CompanyCode and a.acadmic_year=c.acadmic_year
and a.class_id=e.class_name 
{0} {3} order by date", condition, Convert.ToInt32(HttpContext.Current.Session["Year"]), condition1, usercondition);
            }

          
            decimal Cash = 0, Cheque = 0;


            dtadmission3 = op.GetTable4Command(selectstatement);

            if (dtadmission3.Rows.Count > 0)
                //{
                //    dtadmission3.Columns.AddRange(new DataColumn[]{
                //        new DataColumn("Month"),
                //        });
                //    DataRow row1 = dtadmission3.NewRow();

                //    foreach (DataRow dr in dtadmission3.Rows)
                //    {

                //        if (Convert.ToString(dr["Fee Type"]).ToUpper() == "ADMISSION")
                //        {
                //            Int32 intMonth = Convert.ToInt32(Convert.ToString(dr["No of month"]) == "" ? "0" : Convert.ToString(dr["No of month"]));
                //            if (intMonth != 0)
                //                Month = op.GetMonth(6);
                //            for (int i = 0; i < intMonth; i++)
                //            {
                //                if (i == intMonth - 1)
                //                    if (intMonth <= 6)
                //                    {
                //                        if ((i + 6) != 6)
                //                            Month = Month + "-" + op.GetMonth(i + 6) + "|" + intMonth;
                //                    }
                //                    else
                //                        Month = Month + "-" + op.GetMonth(i - 6) + "|" + intMonth;
                //            }
                //        }
                //        else if (Convert.ToString(dr["Fee Type"]) == "TU/CM/T-II/EX/IN")
                //        {
                //            string previousmonth = op.ExecuteScalar4Command(string.Format(@"select isnull(No_Month_Fees,0) from tbladmissionfeemaster where applicant_type='{0}' and acadmic_year={1} and isnull(iscancelled,0)=0", Convert.ToInt32(dr["student code"]), Convert.ToInt32(HttpContext.Current.Session["Year"])));
                //            string NoofMonth_fee = op.ExecuteScalar4Command(string.Format(@"select sum(No_Month_Fees) from  tblfeemaster where applicant_no={0} and fee_type=9 and acadmic_year={1} and id<{2}", Convert.ToInt32(dr["student code"]), Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dr["id"])));
                //            Int32 NMonth = Convert.ToInt32(NoofMonth_fee == "" ? "0" : NoofMonth_fee);
                //            Int32 PMonth = Convert.ToInt32(previousmonth == "" ? "0" : previousmonth) + NMonth;
                //            Int32 intMonth = PMonth + Convert.ToInt32(Convert.ToString(dr["No of month"]) == "" ? "0" : Convert.ToString(dr["No of month"]));

                //            if (intMonth <= 6)
                //            {
                //                Month = op.GetMonth(PMonth + 6);
                //                if (((PMonth + 6) + (Convert.ToInt32(Convert.ToString(Convert.ToString(dr["No of month"])) == "" ? "0" : Convert.ToString(Convert.ToString(dr["No of month"]))) - 1)) != PMonth + 6)
                //                    Month = Month + "-" + op.GetMonth(PMonth + 6 + Convert.ToInt32(Convert.ToString(Convert.ToString(dr["No of month"])) == "" ? "0" : Convert.ToString(Convert.ToString(dr["No of month"]))) - 1);
                //            }
                //            else
                //            {
                //                intMonth = PMonth + 6;
                //                if (intMonth <= 6)
                //                {
                //                    Month = op.GetMonth(PMonth + 6);
                //                    if (((PMonth + 6) + (Convert.ToInt32(Convert.ToString(Convert.ToString(dr["No of month"])) == "" ? "0" : Convert.ToString(Convert.ToString(dr["No of month"]))) - 1)) != PMonth + 6)
                //                        Month = Month + "-" + op.GetMonth(PMonth + 6 + Convert.ToInt32(Convert.ToString(Convert.ToString(dr["No of month"])) == "" ? "0" : Convert.ToString(Convert.ToString(dr["No of month"]))) - 1);
                //                }
                //                else
                //                {
                //                    if (intMonth > 12)
                //                        Month = op.GetMonth(intMonth - 12);
                //                    else
                //                        Month = op.GetMonth(intMonth);
                //                    int MonthNew = Convert.ToInt32(Convert.ToString(Convert.ToString(dr["No of month"])) == "" ? "0" : Convert.ToString(Convert.ToString(dr["No of month"])));
                //                    for (int i = intMonth + 1; i < MonthNew + intMonth; i++)
                //                    {
                //                        if (i == (MonthNew + intMonth) - 1)
                //                        {
                //                            if (i > 12)
                //                                Month = Month + "-" + op.GetMonth(i - 12);
                //                            else
                //                                Month = Month + "-" + op.GetMonth(i);

                //                        }
                //                    }
                //                }
                //            }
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
                //    }
                //    if (Month.Length == 6)
                //        Month = Month.Remove(0, 1);

                //    dr["Month"] = Month;
                //    Month = "";
                //}

                //data = dtadmission.DefaultView.ToTable(true, "Sr", "Receipt No", "Date", "Student Code", "Name", "Std", "Roll No", "Fee Type", "Amount");
                data1 = dtadmission3.DefaultView.ToTable(true, "Name", "Std", "GR No", "Receipt No", "Date", "Term", "month_fee", "Addmission_Fee", "book_Fee", "uniform_Fee", "other_Fee", "latefee","payment");
                HttpContext.Current.Session["dt3"] = data1;

                decimal totalAmount = 0, totalAdmission = 0, totaluniform = 0, totalbook = 0, totalotherfee = 0, totalGrandTuition = 0, totalGrandTermI = 0, totalGrandlatefee=0;
                BusinessEntities bussiness = null;

                foreach (DataRow row in dtadmission3.Rows)
                {
                    bussiness = new BusinessEntities();
                    //string terms = "";
                    DateTime dt = DateTime.ParseExact(Convert.ToString(row["date"]).ToString(), "MM/dd/yyyy", CultureInfo.InvariantCulture);

                    string s = dt.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
                    //bussiness.Date = Convert.ToString(row["date"]);

                    bussiness.Date = s;
                    //  bussiness.Acadmicyear = Convert.ToString(row["year"]).ToUpper();
                    //    bussiness.RollNumber = Convert.ToInt32(row["Roll No"]);
                    bussiness.ReceiptNo = Convert.ToInt16(row["receipt no"]);
                    bussiness.strClass = Convert.ToString(row["Std"]);
                    //  bussiness.BatchCode = Convert.ToString(row["Batch_Code"]);
                    bussiness.GRNumber = Convert.ToString(row["Gr No"]).ToUpper();
                    // bussiness.PaidFee = Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);
                    //totalAmount += Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);
                    bussiness.Name = Convert.ToString(row["Name"]).ToUpper();
                    // bussiness.strClass = Convert.ToString(row["student code"]).ToUpper();
                    // bussiness.Remarks = Convert.ToString(row["fee type"]);
                    // bussiness.institute = Convert.ToString(row["INSTITUTE"]);
                    bussiness.AdmissionFee = Convert.ToDecimal(row["Addmission_Fee"]);
                    bussiness.GrandIDCard = Convert.ToDecimal(row["book_fee"]);
                    bussiness.calenderfee = Convert.ToDecimal(row["uniform_fee"]);
                    bussiness.OtherFee = Convert.ToDecimal(row["other_fee"]);
                    bussiness.TermFee1 = Convert.ToDecimal(row["Term"]);
                    bussiness.monthfee = Convert.ToDecimal(row["month_fee"] == "" ? "0" : row["month_fee"]);

                    bussiness.lateFee = Convert.ToDecimal(Convert.ToString(row["latefee"]) == "" ? "0.00" : row["latefee"]);

                    if (Convert.ToString(row["payment"]).ToLower() == "cash")
                        Cash += Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);
                    else
                        Cheque += Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);
                    // bussiness.ChequeNo = Convert.ToInt32(row["Cheque_DD_No"]);
                    bussiness.NewAmount = Cash;
                    bussiness.NEWAmount = Cheque;
                    // bussiness.Address = terms;
                    // bussiness.Destination = admin_type;
                    bussiness.TotalFee = totalAmount;
                    bussiness.Source = Convert.ToString(row["payment"]);
                    // bussiness.Mother_Office_Address = Convert.ToString(row["Month"] == DBNull.Value ? "" : row["Month"]);
                    ilist.Add(bussiness);
                    totalAdmission += Convert.ToDecimal(row["Addmission_Fee"] == "" ? 0 : row["Addmission_Fee"]);
                    bussiness.ExamFee = totalAdmission;
                    totaluniform += Convert.ToDecimal(row["uniform_fee"] == "" ? 0 : row["uniform_fee"]);
                    bussiness.UniformFee = totaluniform;
                    totalbook += Convert.ToDecimal(row["book_fee"] == "" ? 0 : row["book_fee"]);
                    bussiness.bookfees = totalbook;
                    totalotherfee += Convert.ToDecimal(row["other_fee"] == "" ? 0 : row["other_fee"]);
                    bussiness.GrandOther = totalotherfee;

                    totalGrandTuition += Convert.ToDecimal(row["month_fee"] == "" ? 0 : row["month_fee"]);
                    bussiness.TutionFee = totalGrandTuition;
                    totalGrandTermI += Convert.ToDecimal(row["Term"] == "" ? 0 : row["Term"]);
                    bussiness.TermFee = totalGrandTermI;

                    totalGrandlatefee += Convert.ToDecimal(row["latefee"] == "" ? 0 : row["latefee"]);
                    bussiness.latefee1 = totalGrandlatefee;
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
        string Month = "";
        string Month1 = "";
        DateTime datestart = new DateTime();
        DataTable dtadmission2 = new DataTable();

        DataTable data1 = new DataTable();
        DateTime dateend = new DateTime();
        string condition = "", condition1 = "", usercondition = "", selectstatement = "";
        try
        {
            if (batchcode == "4")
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

            }


            if (modeofpay == "1") //cash
            {
                selectstatement = string.Format(@"select distinct receipt_no 'Receipt No',gr_number 'GR No',applicant_type
'Student Code',a.roll_number 'Roll No',surname+' '+name+' '+father_name as 'Name',(isnull(fee_paid,0)+ISNULL(charityfee,0)) 'Amount',acadmicyear 'Year',convert(varchar,a.Created_On,101) 'Date',
'ADMISSION' 'Fee Type',a.Batch_Code,Roman_Keyword+'/'+a.Division 'Std',a.isrenewed,a.Acadmic_Year,'SCHOOL' INSTITUTE,case when Cheque_DD_No!=0 then 'Cheque/'+cheque_dd_no  when Cheque_DD_No=0 then 'Cash' end 'payment',a.No_Month_Fees  'No of month',a.id,isnull(a.Term_Fee_I,0)+ISNULL(a.Term_Fee_II,0) 'Term',
a.Addmission_Fee, b.month_fee*(a.No_Month_Fees) 'month_fee',isnull(a.uniform_fee,0) uniform_fee,0.00 'other_fee',isnull(a.book_fee,0) book_fee,isnull(a.latefees,0) 'latefee'  
from tbladmissionfeemaster a,tblbatchmaster b, tblcompanymaster c ,tblclassmaster d 
where a.Acadmic_Year = c.CompanyCode and a.acadmic_year=b.acadmic_year and a.acadmic_year=d.acadmic_year and a.batch_code=b.batchcode and b.BatchCode=d.BatchCode and
fee_paid != '0.00' and a.class_name=d.class_name and batch_for=a.class_name and  a.Division=d.division and ISNULL(a.Cheque_DD_No, 0) = 0 and ISNULL(a.Bank_Name,'')='' and ISNULL(a.Branch,'')='' {0} {2} {3}
union all
select distinct receipt_no 'Receipt No',a.gr_number 'GR No',convert(varchar,applicant_no) 'Student Code',a.roll_number 'Roll No',
surname+' '+name+' '+father_name as 'Name',receipt_amount 'Amount' ,acadmicyear 'Year',convert(varchar,a.Created_On,101) 'Date',
case when Fee_Type=5 then 'UNIFORM' when Fee_Type=3 then 'COMPUTER' when Fee_Type=6 then 'BOOK' when Fee_Type=7 then 'ADDITIONAL' when Fee_Type=8 then 'Transfer' 
when Fee_Type=9 then 'FEE'  when Fee_Type=10 then 'DANCE' when Fee_Type=11 then 'BUS' when Fee_Type=14 then 'OTHER' when Fee_Type=16 then 'LIBRARY FINE' 
END	 'Fee Type',a.Batch_Code,Roman_Keyword+'/'+a.Division 'Std',a.gr_number 'GR No',a.Acadmic_Year,'SCHOOL' INSTITUTE,case when Cheque_DD_No!=0 then 'Cheque/'+cheque_dd_no when Cheque_DD_No=0 then 'Cash' end 'payment',a.No_Month_Fees 'No of month',a.id,isnull(a.Term_Fee_I,0)+ISNULL(a.Term_Fee_II,0) 'Term',
0.00 'Addmission_Fee',c.month_fee*(isnull(a.No_Month_fees,0)) 'month_fee',isnull(a.uniform_fee,0) uniform_fee ,isnull(a.other_fee,0) other_fee,isnull(a.book_fee,0) book_fee,isnull(a.latefee,0) 'latefee'  
from tblfeemaster a,tblstudentmaster b, tblbatchmaster c,tblcompanymaster d,tblclassmaster e
where a.applicant_no = b.Student_Code and isnull(Receipt_Amount,0)!=0 and isnull(isbounced,0)!=1 and convert(varchar,a.batch_code)=convert(varchar,c.batchcode) and ISNULL(a.Cheque_DD_No, 0) = 0 and ISNULL(a.Bank_Name,'')='' and ISNULL(a.Branch,'')='' 
and batch_for=a.class_id and e.class_name=a.class_Id and a.division=e.division and a.acadmic_year=e.acadmic_year and a.Acadmic_Year=d.CompanyCode and a.acadmic_year=c.acadmic_year
and a.class_id=e.class_name 
{0} {3} order by date", condition, Convert.ToInt32(HttpContext.Current.Session["Year"]), condition1, usercondition);
            }
            else if (modeofpay == "2") //cheque
            {
                selectstatement = string.Format(@"select distinct receipt_no 'Receipt No',gr_number 'GR No',applicant_type
'Student Code',a.roll_number 'Roll No',surname+' '+name+' '+father_name as 'Name',(isnull(fee_paid,0)+ISNULL(charityfee,0)) 'Amount',acadmicyear 'Year',convert(varchar,a.Created_On,101) 'Date',
'ADMISSION' 'Fee Type',a.Batch_Code,Roman_Keyword+'/'+a.Division 'Std',a.isrenewed,a.Acadmic_Year,'SCHOOL' INSTITUTE,case when Cheque_DD_No!=0 then 'Cheque/'+cheque_dd_no  when Cheque_DD_No=0 then 'Cash' end 'payment',a.No_Month_Fees  'No of month',a.id,isnull(a.Term_Fee_I,0)+ISNULL(a.Term_Fee_II,0) 'Term',
a.Addmission_Fee, b.month_fee*(a.No_Month_Fees) 'month_fee',isnull(a.uniform_fee,0) uniform_fee,0.00 'other_fee',isnull(a.book_fee,0) book_fee,isnull(a.latefees,0) 'latefee'  
from tbladmissionfeemaster a,tblbatchmaster b, tblcompanymaster c ,tblclassmaster d 
where a.Acadmic_Year = c.CompanyCode and a.acadmic_year=b.acadmic_year and a.acadmic_year=d.acadmic_year and a.batch_code=b.batchcode and b.BatchCode=d.BatchCode and
fee_paid != '0.00' and a.class_name=d.class_name and batch_for=a.class_name and  a.Division=d.division and ISNULL(a.Cheque_DD_No, 0) != 0 {0} {2} {3}
union all
select distinct receipt_no 'Receipt No',a.gr_number 'GR No',convert(varchar,applicant_no) 'Student Code',a.roll_number 'Roll No',
surname+' '+name+' '+father_name as 'Name',receipt_amount 'Amount' ,acadmicyear 'Year',convert(varchar,a.Created_On,101) 'Date',
case when Fee_Type=5 then 'UNIFORM' when Fee_Type=3 then 'COMPUTER' when Fee_Type=6 then 'BOOK' when Fee_Type=7 then 'ADDITIONAL' when Fee_Type=8 then 'Transfer' 
when Fee_Type=9 then 'FEE'  when Fee_Type=10 then 'DANCE' when Fee_Type=11 then 'BUS' when Fee_Type=14 then 'OTHER' when Fee_Type=16 then 'LIBRARY FINE' 
END	 'Fee Type',a.Batch_Code,Roman_Keyword+'/'+a.Division 'Std',a.gr_number 'GR No',a.Acadmic_Year,'SCHOOL' INSTITUTE,case when Cheque_DD_No!=0 then 'Cheque/'+cheque_dd_no when Cheque_DD_No=0 then 'Cash' end 'payment',a.No_Month_Fees 'No of month',a.id,isnull(a.Term_Fee_I,0)+ISNULL(a.Term_Fee_II,0) 'Term',
0.00 'Addmission_Fee',c.month_fee*(isnull(a.No_Month_fees,0)) 'month_fee',isnull(a.uniform_fee,0) uniform_fee ,isnull(a.other_fee,0) other_fee,isnull(a.book_fee,0) book_fee,isnull(a.latefee,0) 'latefee'  
from tblfeemaster a,tblstudentmaster b, tblbatchmaster c,tblcompanymaster d,tblclassmaster e
where a.applicant_no = b.Student_Code and isnull(Receipt_Amount,0)!=0 and isnull(isbounced,0)!=1 and convert(varchar,a.batch_code)=convert(varchar,c.batchcode) and ISNULL(a.Cheque_DD_No, 0) != 0
and batch_for=a.class_id and e.class_name=a.class_Id and a.division=e.division and a.acadmic_year=e.acadmic_year and a.Acadmic_Year=d.CompanyCode and a.acadmic_year=c.acadmic_year
and a.class_id=e.class_name 
{0} {3} order by date", condition, Convert.ToInt32(HttpContext.Current.Session["Year"]), condition1, usercondition);
            }
            else   //both
            {
                selectstatement = string.Format(@"select distinct receipt_no 'Receipt No',gr_number 'GR No',applicant_type
'Student Code',a.roll_number 'Roll No',surname+' '+name+' '+father_name as 'Name',(isnull(fee_paid,0)+ISNULL(charityfee,0)) 'Amount',acadmicyear 'Year',convert(varchar,a.Created_On,101) 'Date',
'ADMISSION' 'Fee Type',a.Batch_Code,Roman_Keyword+'/'+a.Division 'Std',a.isrenewed,a.Acadmic_Year,'SCHOOL' INSTITUTE,case when Cheque_DD_No!=0 then 'Cheque/'+cheque_dd_no  when Cheque_DD_No=0 then 'Cash' end 'payment',a.No_Month_Fees  'No of month',a.id,isnull(a.Term_Fee_I,0)+ISNULL(a.Term_Fee_II,0) 'Term',
a.Addmission_Fee, b.month_fee*(a.No_Month_Fees) 'month_fee',isnull(a.uniform_fee,0) uniform_fee,0.00 'other_fee',isnull(a.book_fee,0) book_fee,isnull(a.latefees,0) 'latefee'  
from tbladmissionfeemaster a,tblbatchmaster b, tblcompanymaster c ,tblclassmaster d 
where a.Acadmic_Year = c.CompanyCode and a.acadmic_year=b.acadmic_year and a.acadmic_year=d.acadmic_year and a.batch_code=b.batchcode and b.BatchCode=d.BatchCode and
fee_paid != '0.00' and a.class_name=d.class_name and batch_for=a.class_name and  a.Division=d.division {0} {2} {3}
union all
select distinct receipt_no 'Receipt No',a.gr_number 'GR No',convert(varchar,applicant_no) 'Student Code',a.roll_number 'Roll No',
surname+' '+name+' '+father_name as 'Name',receipt_amount 'Amount' ,acadmicyear 'Year',convert(varchar,a.Created_On,101) 'Date',
case when Fee_Type=5 then 'UNIFORM' when Fee_Type=3 then 'COMPUTER' when Fee_Type=6 then 'BOOK' when Fee_Type=7 then 'ADDITIONAL' when Fee_Type=8 then 'Transfer' 
when Fee_Type=9 then 'FEE'  when Fee_Type=10 then 'DANCE' when Fee_Type=11 then 'BUS' when Fee_Type=14 then 'OTHER' when Fee_Type=16 then 'LIBRARY FINE' 
END	 'Fee Type',a.Batch_Code,Roman_Keyword+'/'+a.Division 'Std',a.gr_number 'GR No',a.Acadmic_Year,'SCHOOL' INSTITUTE,case when Cheque_DD_No!=0 then 'Cheque/'+cheque_dd_no when Cheque_DD_No=0 then 'Cash' end 'payment',a.No_Month_Fees 'No of month',a.id,isnull(a.Term_Fee_I,0)+ISNULL(a.Term_Fee_II,0) 'Term',
0.00 'Addmission_Fee',c.month_fee*(isnull(a.No_Month_fees,0)) 'month_fee',isnull(a.uniform_fee,0) uniform_fee ,isnull(a.other_fee,0) other_fee,isnull(a.book_fee,0) book_fee,isnull(a.latefee,0) 'latefee'  
from tblfeemaster a,tblstudentmaster b, tblbatchmaster c,tblcompanymaster d,tblclassmaster e
where a.applicant_no = b.Student_Code and isnull(Receipt_Amount,0)!=0 and isnull(isbounced,0)!=1 and convert(varchar,a.batch_code)=convert(varchar,c.batchcode) 
and batch_for=a.class_id and e.class_name=a.class_Id and a.division=e.division and a.acadmic_year=e.acadmic_year and a.Acadmic_Year=d.CompanyCode and a.acadmic_year=c.acadmic_year
and a.class_id=e.class_name 
{0} {3} order by date", condition, Convert.ToInt32(HttpContext.Current.Session["Year"]), condition1, usercondition);
            }

            decimal Cash = 0, Cheque = 0;


            dtadmission2 = op.GetTable4Command(selectstatement);

            if (dtadmission2.Rows.Count > 0)
                //{
                //    dtadmission2.Columns.AddRange(new DataColumn[]{
                //        new DataColumn("Month"),
                //        });//
                //DataRow row1 = dtadmission2.NewRow();
                //foreach (DataRow dr in dtadmission2.Rows)
                //{

                //        if (Convert.ToString(dr["Fee Type"]).ToUpper() == "ADMISSION")
                //        {
                //            Int32 intMonth = Convert.ToInt32(Convert.ToString(dr["No of month"]) == "" ? "0" : Convert.ToString(dr["No of month"]));
                //            if (intMonth != 0)
                //                Month = op.GetMonth(6);
                //            for (int i = 0; i < intMonth; i++)
                //            {
                //                if (i == intMonth - 1)
                //                    if (intMonth <= 6)
                //                    {
                //                        if ((i + 6) != 6)
                //                            Month = Month + "-" + op.GetMonth(i + 6) + "|" + intMonth;
                //                    }
                //                    else
                //                        Month = Month + "-" + op.GetMonth(i - 6) + "|" + intMonth;
                //            }
                //        }
                //      else  if (Convert.ToString(dr["Fee Type"]) == "TU/CM/T-II/EX/IN")
                //            {
                //        string previousmonth = op.ExecuteScalar4Command(string.Format(@"select isnull(No_Month_Fees,0) from tbladmissionfeemaster where applicant_type='{0}' and acadmic_year={1} and isnull(iscancelled,0)=0", Convert.ToInt32(dr["student code"]), Convert.ToInt32(HttpContext.Current.Session["Year"])));
                //        string NoofMonth_fee = op.ExecuteScalar4Command(string.Format(@"select sum(No_Month_Fees) from  tblfeemaster where applicant_no={0} and fee_type=9 and acadmic_year={1} and id<{2}", Convert.ToInt32(dr["student code"]), Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dr["id"])));
                //        Int32 NMonth = Convert.ToInt32(NoofMonth_fee == "" ? "0" : NoofMonth_fee);
                //        Int32 PMonth = Convert.ToInt32(previousmonth == "" ? "0" : previousmonth) + NMonth;
                //        Int32 intMonth = PMonth + Convert.ToInt32(Convert.ToString(dr["No of month"]) == "" ? "0" : Convert.ToString(dr["No of month"]));

                //        if (intMonth <= 6)
                //        {
                //            Month = op.GetMonth(PMonth + 6);
                //            if (((PMonth + 6) + (Convert.ToInt32(Convert.ToString(Convert.ToString(dr["No of month"])) == "" ? "0" : Convert.ToString(Convert.ToString(dr["No of month"]))) - 1)) != PMonth + 6)
                //                Month = Month + "-" + op.GetMonth(PMonth + 6 + Convert.ToInt32(Convert.ToString(Convert.ToString(dr["No of month"])) == "" ? "0" : Convert.ToString(Convert.ToString(dr["No of month"]))) - 1);
                //        }
                //        else
                //        {
                //            intMonth = PMonth + 6;
                //            if (intMonth <= 6)
                //            {
                //                Month = op.GetMonth(PMonth + 6);
                //                if (((PMonth + 6) + (Convert.ToInt32(Convert.ToString(Convert.ToString(dr["No of month"])) == "" ? "0" : Convert.ToString(Convert.ToString(dr["No of month"]))) - 1)) != PMonth + 6)
                //                    Month = Month + "-" + op.GetMonth(PMonth + 6 + Convert.ToInt32(Convert.ToString(Convert.ToString(dr["No of month"])) == "" ? "0" : Convert.ToString(Convert.ToString(dr["No of month"]))) - 1);
                //            }
                //            else
                //            {
                //                if (intMonth > 12)
                //                    Month = op.GetMonth(intMonth - 12);
                //                else
                //                    Month = op.GetMonth(intMonth);
                //                int MonthNew = Convert.ToInt32(Convert.ToString(Convert.ToString(dr["No of month"])) == "" ? "0" : Convert.ToString(Convert.ToString(dr["No of month"])));
                //                for (int i = intMonth + 1; i < MonthNew + intMonth; i++)
                //                {
                //                    if (i == (MonthNew + intMonth) - 1)
                //                    {
                //                        if (i > 12)
                //                            Month = Month + "-" + op.GetMonth(i - 12);
                //                        else
                //                            Month = Month + "-" + op.GetMonth(i);

                //                    }
                //                }
                //            }
                //        }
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
                //        }
                //    if (Month.Length == 6)
                //        Month = Month.Remove(0, 1);

                //    dr["Month"] = Month;
                //    Month = "";
                //}


                //data = dtadmission.DefaultView.ToTable(true, "Sr", "Receipt No", "Date", "Student Code", "Name", "Std", "Roll No", "Fee Type", "Amount");
                data1 = dtadmission2.DefaultView.ToTable(true, "Name", "Std", "GR No", "Receipt No", "Date", "Term", "month_fee", "Addmission_Fee", "book_Fee", "uniform_Fee", "other_Fee", "latefee", "payment");
            HttpContext.Current.Session["dt4"] = data1;

            decimal totalAmount = 0, totalAdmission = 0, totaluniform = 0, totalbook = 0, totalotherfee = 0, totalGrandTuition = 0, totalGrandTermI = 0, totalGrandlatefee = 0;
            BusinessEntities bussiness = null;

            foreach (DataRow row in dtadmission2.Rows)
            {
                bussiness = new BusinessEntities();
                //string terms = "";
                DateTime dt = DateTime.ParseExact(Convert.ToString(row["date"]).ToString(), "MM/dd/yyyy", CultureInfo.InvariantCulture);

                string s = dt.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
                //bussiness.Date = Convert.ToString(row["date"]);

                bussiness.Date = s;
                //  bussiness.Acadmicyear = Convert.ToString(row["year"]).ToUpper();
                //    bussiness.RollNumber = Convert.ToInt32(row["Roll No"]);
                bussiness.ReceiptNo = Convert.ToInt16(row["receipt no"]);
                bussiness.strClass = Convert.ToString(row["Std"]);
                //  bussiness.BatchCode = Convert.ToString(row["Batch_Code"]);
                bussiness.GRNumber = Convert.ToString(row["Gr No"]).ToUpper();
                // bussiness.PaidFee = Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);
                //totalAmount += Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);
                bussiness.Name = Convert.ToString(row["Name"]).ToUpper();
                // bussiness.strClass = Convert.ToString(row["student code"]).ToUpper();
                // bussiness.Remarks = Convert.ToString(row["fee type"]);
                // bussiness.institute = Convert.ToString(row["INSTITUTE"]);
                bussiness.AdmissionFee = Convert.ToDecimal(row["Addmission_Fee"]);
                bussiness.GrandIDCard = Convert.ToDecimal(row["book_fee"]);
                bussiness.calenderfee = Convert.ToDecimal(row["uniform_fee"]);
                bussiness.OtherFee = Convert.ToDecimal(row["other_fee"]);
                bussiness.TermFee1 = Convert.ToDecimal(row["Term"]);
                bussiness.monthfee = Convert.ToDecimal(row["month_fee"] == "" ? "0" : row["month_fee"]);
                bussiness.lateFee = Convert.ToDecimal(Convert.ToString(row["latefee"]) == "" ? "0.00" : row["latefee"]);

                if (Convert.ToString(row["payment"]).ToLower() == "cash")
                    Cash += Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);
                else
                    Cheque += Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);
                // bussiness.ChequeNo = Convert.ToInt32(row["Cheque_DD_No"]);
                bussiness.NewAmount = Cash;
                bussiness.NEWAmount = Cheque;
                // bussiness.Address = terms;
                // bussiness.Destination = admin_type;
                bussiness.TotalFee = totalAmount;
                bussiness.Source = Convert.ToString(row["payment"]);
                // bussiness.Mother_Office_Address = Convert.ToString(row["Month"] == DBNull.Value ? "" : row["Month"]);
                ilist.Add(bussiness);
                totalAdmission += Convert.ToDecimal(row["Addmission_Fee"] == "" ? 0 : row["Addmission_Fee"]);
                bussiness.ExamFee = totalAdmission;
                totaluniform += Convert.ToDecimal(row["uniform_fee"] == "" ? 0 : row["uniform_fee"]);
                bussiness.UniformFee = totaluniform;
                totalbook += Convert.ToDecimal(row["book_fee"] == "" ? 0 : row["book_fee"]);
                bussiness.bookfees = totalbook;
                totalotherfee += Convert.ToDecimal(row["other_fee"] == "" ? 0 : row["other_fee"]);
                bussiness.GrandOther = totalotherfee;

                totalGrandTuition += Convert.ToDecimal(row["month_fee"] == "" ? 0 : row["month_fee"]);
                bussiness.TutionFee = totalGrandTuition;
                totalGrandTermI += Convert.ToDecimal(row["Term"] == "" ? 0 : row["Term"]);
                bussiness.TermFee = totalGrandTermI;

                totalGrandlatefee += Convert.ToDecimal(row["latefee"] == DBNull.Value ? 0 : row["latefee"]);
                bussiness.latefee1 = totalGrandlatefee;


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
                //                selectstatement = string.Format(@"select distinct a.created_by,a.modified_by
                //from tbladmissionfeemaster a,tblbatchmaster b, tblcompanymaster c 
                //where a.batch_id=b.batch_id and a.Acadmic_Year = c.CompanyCode and fee_paid != '0.00' {0}
                //union all
                //select a.created_by,a.modified_by
                //from tblbatchmaster c,tblcompanymaster d,tblfeemaster a left outer join tblstudentmaster b on a.applicant_no = convert(varchar(12),b.Student_Code)
                //where a.batch_id = c.batch_id and a.Acadmic_Year=d.CompanyCode {0}", condition, orderClause);

                selectstatement = string.Format(@"select distinct a.created_by,a.modified_by
from tbladmissionfeemaster a,tblbatchmaster b, tblcompanymaster c 
where a.batch_code=b.batchcode and a.class_name=b.batch_for and a.Acadmic_Year = c.CompanyCode and  b.Acadmic_Year = c.CompanyCode and
 a.Acadmic_Year =  b.Acadmic_Year and  fee_paid != '0.00'  {0}
union all
select a.created_by,a.modified_by
from tblbatchmaster c,tblcompanymaster d,tblfeemaster a left outer join tblstudentmaster b on a.applicant_no = convert(varchar(12),b.Student_Code)
where a.batch_code = c.batchcode and a.Acadmic_Year=d.CompanyCode and a.Acadmic_Year=b.Acadmic_Year 
and b.Acadmic_Year = d.CompanyCode and a.class_id=c.batch_for {0}", condition, orderClause);
            }
            else if (userType == "0")
            {
                selectstatement = string.Format(@"select distinct a.created_by,a.modified_by
from tbladmissionfeemaster a,tblbatchmaster b, tblcompanymaster c 
where a.batch_code=b.batchcode and a.class_name=b.batch_for and a.Acadmic_Year = c.CompanyCode and  b.Acadmic_Year = c.CompanyCode and
 a.Acadmic_Year =  b.Acadmic_Year and  fee_paid != '0.00'  {0}  and a.Created_By = {2}
union all
select a.created_by,a.modified_by
from tblbatchmaster c,tblcompanymaster d,tblfeemaster a left outer join tblstudentmaster b on a.applicant_no = convert(varchar(12),b.Student_Code)
where a.batch_code = c.batchcode and a.Acadmic_Year=d.CompanyCode and a.Acadmic_Year=b.Acadmic_Year 
and b.Acadmic_Year = d.CompanyCode and a.class_id=c.batch_for {0} and a.Created_By = {2};", condition, orderClause, Convert.ToInt32(HttpContext.Current.Session["UserId"].ToString()));
            }

            /*
            string selectstatement = string.Format(@"select distinct a.created_by,a.modified_by
from tbladmissionfeemaster a,tblbatchmaster b, tblcompanymaster c 
where a.batch_id=b.batch_id and a.Acadmic_Year = c.CompanyCode and fee_paid != '0.00' {0}
union all
select a.created_by,a.modified_by
from tblbatchmaster c,tblcompanymaster d,tblfeemaster a left outer join tblstudentmaster b on a.applicant_no = convert(varchar(12),b.Student_Code)
where a.batch_id = c.batch_id and a.Acadmic_Year=d.CompanyCode {0}", condition, orderClause);
            */

            /*
            string selectstatement = string.Format(@"select a.created_by,a.modified_by
from tbladmissionfeemaster a,tblbatchmaster b, tblcompanymaster c 
where a.batch_id=b.batch_id and a.Acadmic_Year = c.CompanyCode and fee_paid != '0.00' {0}", condition, orderClause);
             */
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
                    string sql1 = string.Format("select UserName from tblUserMaster where UserId={0}", distinctValues.Rows[i][0]);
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
                    string sql1 = string.Format("select UserName from tblUserMaster where UserId={0}", distinctValues1.Rows[i][0]);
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

}


