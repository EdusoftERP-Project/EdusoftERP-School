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
 using System.Net;
using System.Net.Mail;

public partial class Reports_Dailycollection : System.Web.UI.Page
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


        if (Request.QueryString["Name"] == "Daily Collection Register")
        {
            NormalExcelFileCollection1("0");
        }
    }

    [WebMethod]
    public static List<BusinessEntities> GetDailyCollection(string startdate, string enddate, string batchcode, string ClassID, string Division)
    {
        OperationClass operation = new OperationClass();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        try
        {
            string condition = "", condition1 = "";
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

            string selectstatement = string.Format(@"select distinct receipt_no 'Receipt No',gr_number 'GR No',applicant_type
'Student Code',a.roll_number 'Roll No',surname+' '+name+' '+father_name as 'Name',(isnull(fee_paid,0)+ISNULL(charityfee,0)) 'Amount',acadmicyear 'Year',convert(varchar,a.admission_date,101) 'Date',
'ADMISSION' 'Fee Type',a.Batch_Code,d.class_Name+'/'+a.Division 'Std',a.isrenewed,a.Acadmic_Year,'SCHOOL' INSTITUTE,case when Cheque_DD_No!=0 then 'Cheque / '+Cheque_DD_No when Cheque_DD_No=0 then 'Cash' end 'payment',a.No_Month_Fees  'No of month',a.id,isnull(a.Term_Fee_I,0) 'Term Fee I', ISNULL(a.Term_Fee_II,0) 'Term Fee II'  
from tbladmissionfeemaster a,tblbatchmaster b, tblcompanymaster c ,tblclassmaster d 
where a.Acadmic_Year = c.CompanyCode and a.acadmic_year=b.acadmic_year and a.acadmic_year=d.acadmic_year and a.batch_code=b.batchcode and b.BatchCode=d.BatchCode and
fee_paid != '0.00' and a.class_name=d.class_name and batch_for=a.class_name and  a.Division=d.division {2} 
union all
select distinct receipt_no 'Receipt No',a.gr_number 'GR No',convert(varchar,applicant_no) 'Student Code',a.roll_number 'Roll No',
surname+' '+name+' '+father_name as 'Name',receipt_amount 'Amount' ,acadmicyear 'Year',convert(varchar,a.Created_On,101) 'Date',
case when Fee_Type=5 then 'UNIFORM'  when Fee_Type=3 then 'COMPUTER' when Fee_Type=6 then 'BOOK' when Fee_Type=7 then 'ADDITIONAL' when Fee_Type=8 then 'Transfer' 
when Fee_Type=9 then 'FEE'  when Fee_Type=10 then 'DANCE' when Fee_Type=11 then 'BUS' when Fee_Type=14 then 'OTHER' when Fee_Type=16 then 'LIBRARY FINE' when Fee_Type=88 then 'BATCH TRANSFER FEE'
END	 'Fee Type',a.Batch_Code,e.class_Name+'/'+a.Division 'Std',a.gr_number 'GR No',a.Acadmic_Year,'SCHOOL' INSTITUTE,case when Cheque_DD_No!=0 then 'Cheque / '+Cheque_DD_No when Cheque_DD_No=0 then 'Cash' end 'payment',a.No_Month_Fees  'No of month',a.id,isnull(a.Term_Fee_I,0) 'Term Fee I', ISNULL(a.Term_Fee_II,0) 'Term Fee II'  
from tblfeemaster a,tblstudentmaster b, tblbatchmaster c,tblcompanymaster d,tblclassmaster e
where a.applicant_no = b.Student_Code and isnull(Receipt_Amount,0)!=0 and isnull(isbounced,0)!=1 and convert(varchar,a.batch_code)=convert(varchar,c.batchcode) 
and batch_for=a.class_id and e.class_name=a.class_Id and a.division=e.division and a.acadmic_year=e.acadmic_year and a.Acadmic_Year=d.CompanyCode and a.acadmic_year=c.acadmic_year
and a.class_id=e.class_name 
{0} order by date", condition, Convert.ToInt32(HttpContext.Current.Session["Year"]), condition1);
            decimal Cash = 0, Cheque = 0;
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
                                    if( intMonth>12)
                                        Month = operation.GetMonth(intMonth-12);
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
                    }
                    if (Month.Length == 6)
                        Month = Month.Remove(0, 1);

                    dr["Month"] = Month;
                    Month = "";
                }
        

                data = dtadmission.DefaultView.ToTable(true, "Student Code", "Name", "Roll No", "Std", "Receipt No", "Fee Type", "Date", "payment", "Term Fee I", "Term Fee II", "Month", "Amount");
                HttpContext.Current.Session["dt"] = data;

                decimal totalAmount = 0;
                BusinessEntities bussiness = null;

                foreach (DataRow row in dtadmission.Rows)
                {
                    bussiness = new BusinessEntities();
                    string terms = "";
                    DateTime dt = DateTime.ParseExact(Convert.ToString(row["date"]).ToString(), "MM/dd/yyyy", CultureInfo.InvariantCulture);

                    string s = dt.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
                    //bussiness.Date = Convert.ToString(row["date"]);
                 
                        bussiness.Date = s;
                        bussiness.Acadmicyear = Convert.ToString(row["year"]).ToUpper();
                        bussiness.RollNumber = Convert.ToInt32(row["Roll No"]);
                        bussiness.ReceiptNo = Convert.ToInt16(row["receipt no"]);
                        bussiness.strClass = Convert.ToString(row["Std"]);
                        bussiness.BatchCode = Convert.ToString(row["Batch_Code"]);
                        bussiness.GRNumber = Convert.ToString(row["Gr No"]).ToUpper();
                        bussiness.PaidFee = Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);
                        totalAmount += Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);
                        bussiness.Name = Convert.ToString(row["Name"]).ToUpper();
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
                        if (Convert.ToString(row["payment"]).ToLower() == "cash")
                            Cash += Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);
                        else 
                            Cheque += Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);
                       
                        bussiness.NewAmount = Cash;
                        bussiness.NEWAmount = Cheque;
                        bussiness.Address = terms;
                        bussiness.Destination = admin_type;
                        bussiness.TotalFee = totalAmount;
                        bussiness.Source = Convert.ToString(row["payment"]);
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

        //  operation.createhtmlDailyCollection(dtadmission, dtnew, "DailyCollectionRegister", "Daily Collection Register", 0);
        }
        catch (Exception)
        {
            throw;
        }

    }
    [WebMethod]
    public static List<BusinessEntities> getpreprimary(string batchcode, string startdate, string enddate)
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
        string condition = "", condition1 = "";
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

            }
           
            string selectstatement = string.Format(@"select distinct receipt_no 'Receipt No',gr_number 'GR No',applicant_type
'Student Code',a.roll_number 'Roll No',surname+' '+name+' '+father_name as 'Name',(isnull(fee_paid,0)+ISNULL(charityfee,0)) 'Amount',acadmicyear 'Year',convert(varchar,a.Created_On,101) 'Date',
'ADMISSION' 'Fee Type',a.Batch_Code,Roman_Keyword+'/'+a.Division 'Std',a.isrenewed,a.Acadmic_Year,'SCHOOL' INSTITUTE, case when Cheque_DD_No!=0 then 'Cheque / '+Cheque_DD_No when Cheque_DD_No=0 then 'Cash' end 'payment',a.No_Month_Fees  'No of month',a.id,isnull(a.Term_Fee_I,0) 'Term Fee I', ISNULL(a.Term_Fee_II,0) 'Term Fee II' 
from tbladmissionfeemaster a,tblbatchmaster b, tblcompanymaster c ,tblclassmaster d 
where a.Acadmic_Year = c.CompanyCode and a.acadmic_year=b.acadmic_year and a.acadmic_year=d.acadmic_year and a.batch_code=b.batchcode and b.BatchCode=d.BatchCode and
fee_paid != '0.00' and a.class_name=d.class_name and batch_for=a.class_name and  a.Division=d.division {2} 
union all
select distinct receipt_no 'Receipt No',a.gr_number 'GR No',convert(varchar,applicant_no) 'Student Code',a.roll_number 'Roll No',
surname+' '+name+' '+father_name as 'Name',receipt_amount 'Amount' ,acadmicyear 'Year',convert(varchar,a.Created_On,101) 'Date',
case when Fee_Type=5 then 'UNIFORM' when Fee_Type=3 then 'COMPUTER' when Fee_Type=6 then 'BOOK' when Fee_Type=7 then 'ADDITIONAL' when Fee_Type=8 then 'Transfer' 
when Fee_Type=9 then 'FEE'  when Fee_Type=10 then 'DANCE' when Fee_Type=11 then 'BUS' when Fee_Type=14 then 'OTHER' when Fee_Type=16 then 'LIBRARY FINE' when Fee_Type=88 then 'BATCH TRANSFER FEE'
END	 'Fee Type',a.Batch_Code,Roman_Keyword+'/'+a.Division 'Std',a.gr_number 'GR No',a.Acadmic_Year,'SCHOOL' INSTITUTE,case when Cheque_DD_No!=0 then 'Cheque / '+Cheque_DD_No when Cheque_DD_No=0 then 'Cash' end 'payment',a.No_Month_Fees  'No of month',a.id,isnull(a.Term_Fee_I,0) 'Term Fee I', ISNULL(a.Term_Fee_II,0) 'Term Fee II' 
from tblfeemaster a,tblstudentmaster b, tblbatchmaster c,tblcompanymaster d,tblclassmaster e
where a.applicant_no = b.Student_Code and isnull(Receipt_Amount,0)!=0 and isnull(isbounced,0)!=1 and convert(varchar,a.batch_code)=convert(varchar,c.batchcode) 
and batch_for=a.class_id and e.class_name=a.class_Id and a.division=e.division and a.acadmic_year=e.acadmic_year and a.Acadmic_Year=d.CompanyCode and a.acadmic_year=c.acadmic_year
and a.class_id=e.class_name 
{0} order by date", condition, Convert.ToInt32(HttpContext.Current.Session["Year"]), condition1);
            decimal Cash = 0, Cheque = 0;
        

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
        

                
                data1 = dtadmission1.DefaultView.ToTable(true, "Student Code", "Name", "Roll No", "Std", "Receipt No", "Fee Type", "Date", "payment", "Month", "Term Fee I", "Term Fee II", "Amount", "Batch_Code");
                HttpContext.Current.Session["dt1"] = data1;

                decimal totalAmount = 0;
                BusinessEntities bussiness = null;

                foreach (DataRow row in dtadmission1.Rows)
                {
                    bussiness = new BusinessEntities();
                    string terms = "";
                    DateTime dt = DateTime.ParseExact(Convert.ToString(row["date"]).ToString(), "MM/dd/yyyy", CultureInfo.InvariantCulture);

                    string s = dt.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
                    //bussiness.Date = Convert.ToString(row["date"]);
                    bussiness.Date = s;
                    bussiness.Acadmicyear = Convert.ToString(row["year"]).ToUpper();
                    bussiness.RollNumber = Convert.ToInt32(row["Roll No"]);
                    bussiness.ReceiptNo = Convert.ToInt16(row["receipt no"]);
                    bussiness.strClass = Convert.ToString(row["Std"]);
                    bussiness.BatchCode = Convert.ToString(row["Batch_Code"]);
                    bussiness.GRNumber = Convert.ToString(row["Gr No"]).ToUpper();
                    bussiness.PaidFee = Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);
                    totalAmount += Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);
                    bussiness.Name = Convert.ToString(row["Name"]).ToUpper();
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
                    if (Convert.ToString(row["payment"]).ToLower() == "cash")
                        Cash += Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);
                    else 
                        Cheque += Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);

                    bussiness.NewAmount = Cash;
                    bussiness.NEWAmount = Cheque;
                  //  bussiness.ChequeNo = Convert.ToInt32(row["Cheque_DD_No"]);
                    bussiness.Address = terms;
                    bussiness.Destination = admin_type;
                    bussiness.TotalFee = totalAmount;
                    bussiness.Mother_Office_Address = Convert.ToString(row["Month"] == DBNull.Value ? "" : row["Month"]);
                    bussiness.Source = Convert.ToString(row["payment"]);
                     
                       
                    ilist.Add(bussiness);

                }
            }
        }
        catch (Exception ex)
        {

        }
        return ilist;
    }
    public void createhtmlDailyCollection1(DataTable dt, string FileName1, string HearderName, Int32 MinusColumn)
    {
        try
        {
            StringBuilder sb = new StringBuilder();
            string date = (string)HttpContext.Current.Session["date"];
            decimal Cash3 = 0, Cheque3 = 0;
            decimal Cash = 0, Cheque = 0;
            decimal Cash1 = 0, Cheque1 = 0;
            decimal Cash2 = 0, Cheque2 = 0;
            string strg = "";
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

            if (dt != null)
            {
                Int32 columncount = dt.Columns.Count - MinusColumn;
                sb.Append("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:11.0pt; font-family:Calibri; background:white; margin:0px auto;width:900px;'> <TR>");
                if (dt.Rows.Count <= 65536)
                {
                    int count = 1;
                    // sb.Append("<TD colspan='" + (dt4.Columns.Count + 1) + "'>");


                    sb.Append("</td></TR><tr><td colspan='13' align='center'>Total Daily Collection</td></tr><TR>");
                    sb.Append("<td>Sr.No.</td>");
                    for (Int32 z = 0; z < columncount - 1; z++)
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
                        for (int i = 0; i <= columncount - 2; i++)
                        {
                            if (i == 11)
                            {
                                sb.Append("<Td align='right'>");
                                Total += Convert.ToDecimal(row[i]);
                            }
                            else
                                sb.Append("<Td align='left'>");
                            if (i == 6)
                            {
                                DateTime dtime = DateTime.ParseExact(Convert.ToString(row["date"]).ToString(), "MM/dd/yyyy", CultureInfo.InvariantCulture);

                                strg = dtime.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
                            }
                            if (Convert.ToString(row[7]).ToLower() == "cash" && i == 7)
                                Cash += Convert.ToDecimal(Convert.ToString(row[11]) == "" ? "0.00" : row[11]);
                            else if (i == 7)
                                Cheque += Convert.ToDecimal(Convert.ToString(row[11]) == "" ? "0.00" : row[11]);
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
                    Total = Cash + Cheque;
                    sb.Append("<TR>");
                    sb.Append("<Td style='text-align:center;font-weight:bold;' colspan='3'>Cash&emsp;&emsp;" + Cash + "</Td>");
                    sb.Append("<Td style='text-align:center;font-weight:bold;' colspan='5'>Cheque&emsp;&emsp;" + Cheque + "</Td>");
                    sb.Append("<Td style='text-align:center;font-weight:bold;' colspan='5'>Total&emsp;&emsp;" + Total + "</Td>");
                    sb.Append("</TR>");
                }
                sb.Append("</Table>");
                sb.Append("</font>");
            }
            sb.Append("<br/><br/>");
            decimal alltotal = Cash + Cheque + Total3 + Total4;
            decimal Cashall = 0, Chequeall = 0;
            Cashall = Cash + Cash1 + Cash2 + Cash3;
            Chequeall = Cheque1 + Cheque2 + Cheque3 + Cheque;
            //sb.Append("<br/><br/>");
            sb.Append("<table  border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:11.0pt; font-family:Calibri; background:white; margin:0px auto;width:900px;'>");
            sb.Append("<tr><td colspan='10' align='center'><b>TOTAL</b></td></tr>");
            sb.Append("<TR>");
            sb.Append("<Td style='text-align:center;font-weight:bold;' colspan='3'>Cash&emsp;&emsp;" + Cashall + "</Td>");
            sb.Append("<Td style='text-align:center;font-weight:bold;' colspan='5'>Cheque&emsp;&emsp;" + Chequeall + "</Td>");
            sb.Append("<Td style='text-align:center;font-weight:bold;' colspan='5'>Total&emsp;&emsp;" + alltotal + "</Td>");
            sb.Append("</TR>");
            sb.Append("</Table>");

            if (!Directory.Exists(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"])))
                Directory.CreateDirectory(HttpContext.Current.Server.MapPath("../reportfiles/") );

            FileInfo ff = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/") + FileName1 + ".html");
            //FileInfo ff1 = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/") + FileName1 + ".html");
            if (ff.Exists)
                ff.Delete();
            //if (ff1.Exists)
            //    ff1.Delete();

            //StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]) + "/" + FileName + ".xls", false);
            // StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + FileName1 + ".html", false);
            StreamWriter sw1 = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/")  + FileName1 + ".html", false);
            {
                sw1.WriteLine(sb);
                sw1.Close();
                 HttpContext.Current.Session["file"] = FileName1;

                //sw1.WriteLine(sb);
                //sw1.Close();
                sb = null;
            }
        }
        catch (Exception m)
        {

        }
    }
    [WebMethod]
    public static void ViewFile1()
    {
       
        Reports_Dailycollection dr = new Reports_Dailycollection();
        try
        {
            
            OperationClass operation = new OperationClass();
            DataTable dtadmission1 = (DataTable)HttpContext.Current.Session["dt"];
            //DataTable dtadmission2 = (DataTable)HttpContext.Current.Session["dt23"];
            //DataTable dtadmission3 = (DataTable)HttpContext.Current.Session["dt3"];
            //DataTable dtadmission4 = (DataTable)HttpContext.Current.Session["dt22"];


           dr.createhtmlDailyCollection1(dtadmission1, "DailyCollectionRegister8", "Daily Collection Register ", 0);

           var file1 = HttpContext.Current.Session["file"];
           string f11 = file1.ToString();
           Reports_Dailycollection de = new Reports_Dailycollection();
           de.email_send(f11);
        }
        catch (Exception)
        {
            throw;
        }

    }

    public void email_send(string f1)
    {
        string today = DateTime.Now.ToString("d/MM/yyyy");
        MailMessage mail = new MailMessage();
        SmtpClient SmtpServer = new SmtpClient("smtp.gmail.com");
        mail.From = new MailAddress("signumtechnology@gmail.com");
        mail.To.Add("arun@signumitechnology.com");
        mail.Subject = "Daily collection of " + today + "";
        mail.Body = "This is Today's Total Collection ";

        //  StreamWriter sw1 = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]) + "/" + FileName + ".html", false);

        System.Net.Mail.Attachment attachment;
        //attachment = new System.Net.Mail.Attachment("D:/vishnu project Iris22/irisnew05052018/reportfiles/" + f1 + ".html");
        attachment = new System.Net.Mail.Attachment("C:/Users/Signum_Durgesh/Desktop/vishnu project Iris1111111111/irisnew05052018/reportfiles/" + f1 + ".html");
        
        mail.Attachments.Add(attachment);

        SmtpServer.Port = 587;
        SmtpServer.Credentials = new System.Net.NetworkCredential("signumtechnology@gmail.com", "signum123456");
        SmtpServer.EnableSsl = true;

        SmtpServer.Send(mail);

        //MailMessage mail = new MailMessage();

        //SmtpClient SmtpServer = new SmtpClient("smtp.gmail.com");



        //mail.From = new MailAddress("signumtechnology@gmail.com");

        //mail.To.Add("einstitutepro@gmail.com.com");


        //mail.Body = "Client name: ";
        //// Specify the email Subject
        //mail.Subject = "Client Query";
        //mail.IsBodyHtml = true;

        //SmtpServer.Port = 587;

        //SmtpServer.Credentials = new System.Net.NetworkCredential("signumtechnology@gmail.com", "signum123456");

        //SmtpServer.EnableSsl = true;



        //SmtpServer.Send(mail);

    }

    [WebMethod]
    private void NormalExcelFileCollection1(string MinusColumn)
    {
       //Request.QueryString["Name"] = "0";
        try
        {
            DataTable dtadmission1 = (DataTable)HttpContext.Current.Session["dt1"];
            DataTable dtadmission2 = (DataTable)HttpContext.Current.Session["dt2"];
            DataTable dtadmission3 = (DataTable)HttpContext.Current.Session["dt3"];
            DataTable dtadmission4 = (DataTable)HttpContext.Current.Session["dt4"];
            //decimal Cash1 = 0, Cheque1 = 0;
            string date = (string)HttpContext.Current.Session["date"];

            decimal Total3 = 0, Cash3 = 0, Cheque3 = 0;
            decimal Total = 0, CancelTotal = 0, Cash = 0, Cheque = 0;
            decimal Total1 = 0, Cash1 = 0, Cheque1 = 0;
            decimal Total2 = 0, Cash2 = 0, Cheque2 = 0;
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
            context.Response.Write("<div align='center'  style='width:100%;font-family:Calibri;font-size:13px;font-weight:bold;'>" + Address.ToUpper() + "</div>");
            context.Response.Write("<div align='center'  style='width:100%;font-family:Arial;font-size:14px;font-weight:bold;'>" + Convert.ToString(Request.QueryString["Heading"]) + " :- " + date + "</div>");
            //context.Response.Write("<div align='center'  style='width:100%;font-family:Calibri;font-size:15px;font-weight:bold;'>Academic Year:-" + Acadmicyear + "</div>");
            context.Response.Write("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; background:white;'> ");
            context.Response.Write("<tr><td align='center' colspan='12'><b>Collection Details</b></td></tr>");

            if (dtadmission4 != null)
            {
                context.Response.Write("<TR><TD align='center' colspan='10'>" + dtadmission4.Rows[0]["Batch_Code"] + "</TD></TR>");


                if (dtadmission4.Rows.Count <= 65536)
                {
                    int ColumnNo = dtadmission4.Columns.Count;
                    if (MinusColumn != "" && MinusColumn != null && MinusColumn.ToLower() != "null")
                        ColumnNo = ColumnNo - Convert.ToInt32(MinusColumn);
                    for (int i = 0; i < ColumnNo - 1; i++)
                    {
                        context.Response.Write("<Td>");
                        context.Response.Write("<B>");
                        context.Response.Write(dtadmission4.Columns[i].ColumnName.ToUpper());
                        context.Response.Write("</B>");
                        context.Response.Write("</Td>");
                    }
                    context.Response.Write("</TR>");
                    foreach (DataRow row in dtadmission4.Rows)
                    {
                        context.Response.Write("<TR>");
                        for (int i = 0; i < ColumnNo - 1; i++)
                        {
                            if (i == 11)
                            {
                                context.Response.Write("<Td>");
                                Total += Convert.ToDecimal(row[i]);
                            }
                            else
                                context.Response.Write("<Td style='text-align:left;'>");
                            if (Convert.ToString(row[7]).ToLower() == "cash" && i == 7)
                                Cash += Convert.ToDecimal(Convert.ToString(row[11]) == "" ? "0.00" : row[11]);
                            else if (i == 7)
                                Cheque += Convert.ToDecimal(Convert.ToString(row[11]) == "" ? "0.00" : row[11]);
                            //if (Convert.ToString(row[7]).ToLower() == "cash" && i == 7)
                            //    Cash += Convert.ToDecimal(Convert.ToString(row[9]) == "" ? "0.00" : row[9]);
                            //else if (i == 7)
                            //    Cheque += Convert.ToDecimal(Convert.ToString(row[9]) == "" ? "0.00" : row[9]);

                            context.Response.Write(row[i].ToString());
                            context.Response.Write("</Td>");
                        }
                        context.Response.Write("</TR>");
                    }
                    context.Response.Write("<TR>");
                    context.Response.Write("<Td style='text-align:center;font-weight:bold;' colspan='3'>Cash&emsp;&emsp;" + Cash + "</Td>");
                    context.Response.Write("<Td style='text-align:center;font-weight:bold;' colspan='3'>Cheque&emsp;&emsp;" + Cheque + "</Td>");
                    context.Response.Write("<Td style='text-align:center;font-weight:bold;' colspan='4'>Total&emsp;&emsp;" + Total + "</Td>");
                    context.Response.Write("</TR>");
                }
                context.Response.Write("</Table>");
            }
            context.Response.Write("<BR><BR><BR>");

            if (dtadmission1 != null)
            {
                context.Response.Write("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; background:white;'> ");


                context.Response.Write("<TR><TD align='center' colspan='10'>" + dtadmission1.Rows[0]["Batch_Code"] + "</TD></TR>");

                if (dtadmission1.Rows.Count <= 65536)
                {
                    int ColumnNo = dtadmission1.Columns.Count;
                    if (MinusColumn != "" && MinusColumn != null && MinusColumn.ToLower() != "null")
                        ColumnNo = ColumnNo - Convert.ToInt32(MinusColumn);
                    for (int i = 0; i < ColumnNo - 1; i++)
                    {
                        context.Response.Write("<Td>");
                        context.Response.Write("<B>");
                        context.Response.Write(dtadmission1.Columns[i].ColumnName.ToUpper());
                        context.Response.Write("</B>");
                        context.Response.Write("</Td>");
                    }
                    context.Response.Write("</TR>");
                    foreach (DataRow row in dtadmission1.Rows)
                    {
                        context.Response.Write("<TR>");
                        for (int i = 0; i < ColumnNo - 1; i++)
                        {
                            if (i == 11)
                            {
                                context.Response.Write("<Td>");
                                Total1 += Convert.ToDecimal(row[i]);
                            }
                            else
                                context.Response.Write("<Td style='text-align:left;'>");

                            //if (Convert.ToString(row[7]).ToLower() == "cash" && i == 7)
                            //    Cash1 += Convert.ToDecimal(Convert.ToString(row[9]) == "" ? "0.00" : row[9]);
                            //else if (i == 7)
                            //    Cheque1 += Convert.ToDecimal(Convert.ToString(row[9]) == "" ? "0.00" : row[9]);
                            if (Convert.ToString(row[7]).ToLower() == "cash" && i == 7)
                                Cash1 += Convert.ToDecimal(Convert.ToString(row[11]) == "" ? "0.00" : row[11]);
                            else if (i == 7)
                                Cheque1 += Convert.ToDecimal(Convert.ToString(row[11]) == "" ? "0.00" : row[11]);
                            context.Response.Write(row[i].ToString());
                            context.Response.Write("</Td>");
                        }
                        context.Response.Write("</TR>");
                    }
                    context.Response.Write("<TR>");
                    context.Response.Write("<Td style='text-align:center;font-weight:bold;' colspan='3'>Cash&emsp;&emsp;" + Cash1 + "</Td>");
                    context.Response.Write("<Td style='text-align:center;font-weight:bold;' colspan='3'>Cheque&emsp;&emsp;" + Cheque1 + "</Td>");
                    context.Response.Write("<Td style='text-align:center;font-weight:bold;' colspan='4'>Total&emsp;&emsp;" + Total1 + "</Td>");
                    context.Response.Write("</TR>");
                }
                context.Response.Write("</Table>");
            }
            context.Response.Write("<BR><BR><BR>");
            if (dtadmission2 != null)
            {
                context.Response.Write("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; background:white;'> ");


                context.Response.Write("<TR><TD align='center' colspan='10'>" + dtadmission2.Rows[0]["Batch_Code"] + "</TD></TR>");

                if (dtadmission2.Rows.Count <= 65536)
                {
                    int ColumnNo = dtadmission2.Columns.Count;
                    if (MinusColumn != "" && MinusColumn != null && MinusColumn.ToLower() != "null")
                        ColumnNo = ColumnNo - Convert.ToInt32(MinusColumn);
                    for (int i = 0; i < ColumnNo - 1; i++)
                    {
                        context.Response.Write("<Td>");
                        context.Response.Write("<B>");
                        context.Response.Write(dtadmission2.Columns[i].ColumnName.ToUpper());
                        context.Response.Write("</B>");
                        context.Response.Write("</Td>");
                    }
                    context.Response.Write("</TR>");
                    foreach (DataRow row in dtadmission2.Rows)
                    {
                        context.Response.Write("<TR>");
                        for (int i = 0; i < ColumnNo - 1; i++)
                        {
                            if (i == 11)
                            {
                                context.Response.Write("<Td>");
                                Total2 += Convert.ToDecimal(row[i]);
                            }
                            else
                                context.Response.Write("<Td style='text-align:left;'>");

                            if (Convert.ToString(row[7]).ToLower() == "cash" && i == 7)
                                Cash2 += Convert.ToDecimal(Convert.ToString(row[11]) == "" ? "0.00" : row[11]);
                            else if (i == 7)
                                Cheque2 += Convert.ToDecimal(Convert.ToString(row[11]) == "" ? "0.00" : row[11]);
                            context.Response.Write(row[i].ToString());
                            context.Response.Write("</Td>");
                        }
                        context.Response.Write("</TR>");
                    }
                    context.Response.Write("<TR>");
                    context.Response.Write("<Td style='text-align:center;font-weight:bold;' colspan='3'>Cash&emsp;&emsp;" + Cash2 + "</Td>");
                    context.Response.Write("<Td style='text-align:center;font-weight:bold;' colspan='3'>Cheque&emsp;&emsp;" + Cheque2 + "</Td>");
                    context.Response.Write("<Td style='text-align:center;font-weight:bold;' colspan='4'>Total&emsp;&emsp;" + Total2 + "</Td>");
                    context.Response.Write("</TR>");
                }
                context.Response.Write("</Table>");
            }
            context.Response.Write("<BR><BR><BR>");
            if (dtadmission3 != null)
            {
                context.Response.Write("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; background:white;'> ");

                context.Response.Write("<TR><TD align='center' colspan='10'>" + dtadmission3.Rows[0]["Batch_Code"] + "</TD></TR>");

                if (dtadmission3.Rows.Count <= 65536)
                {
                    int ColumnNo = dtadmission3.Columns.Count;
                    if (MinusColumn != "" && MinusColumn != null && MinusColumn.ToLower() != "null")
                        ColumnNo = ColumnNo - Convert.ToInt32(MinusColumn);
                    for (int i = 0; i < ColumnNo - 1; i++)
                    {
                        context.Response.Write("<Td>");
                        context.Response.Write("<B>");
                        context.Response.Write(dtadmission3.Columns[i].ColumnName.ToUpper());
                        context.Response.Write("</B>");
                        context.Response.Write("</Td>");
                    }
                    context.Response.Write("</TR>");
                    foreach (DataRow row in dtadmission3.Rows)
                    {
                        context.Response.Write("<TR>");
                        for (int i = 0; i < ColumnNo - 1; i++)
                        {
                            if (i == 11)
                            {
                                context.Response.Write("<Td>");
                                Total3 += Convert.ToDecimal(row[i]);
                            }
                            else
                                context.Response.Write("<Td style='text-align:left;'>");

                            if (Convert.ToString(row[7]).ToLower() == "cash" && i == 7)
                                Cash3 += Convert.ToDecimal(Convert.ToString(row[11]) == "" ? "0.00" : row[11]);
                            else if (i == 7)
                                Cheque3 += Convert.ToDecimal(Convert.ToString(row[11]) == "" ? "0.00" : row[11]);
                            context.Response.Write(row[i].ToString());
                            context.Response.Write("</Td>");
                        }
                        context.Response.Write("</TR>");
                    }
                    context.Response.Write("<TR>");
                    context.Response.Write("<Td style='text-align:center;font-weight:bold;' colspan='3'>Cash&emsp;&emsp;" + Cash3 + "</Td>");
                    context.Response.Write("<Td style='text-align:center;font-weight:bold;' colspan='3'>Cheque&emsp;&emsp;" + Cheque3 + "</Td>");
                    context.Response.Write("<Td style='text-align:center;font-weight:bold;' colspan='4'>Total&emsp;&emsp;" + Total3 + "</Td>");
                    context.Response.Write("</TR>");
                }
                context.Response.Write("</Table>");

            }
            
            decimal alltotal = Total + Total1 + Total2 + Total3;
            decimal cashall = Cash + Cash1 + Cash2 + Cash3;
            decimal chequeall = Cheque + Cheque1 + Cheque2 + Cheque3;
            context.Response.Write("</font>");
            context.Response.Write("<BR><BR>");
            context.Response.Write("<table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; background:white;'>");
            context.Response.Write("<TR><td colspan='12' align='center'>TOTAL</td></tr>");
            context.Response.Write("<TR>");
            context.Response.Write("<Td style='text-align:center;font-weight:bold;' colspan='3'>Cash&emsp;&emsp;" + cashall + "</Td>");
            context.Response.Write("<Td style='text-align:center;font-weight:bold;' colspan='3'>Cheque&emsp;&emsp;" + chequeall + "</Td>");
            context.Response.Write("<Td style='text-align:center;font-weight:bold;' colspan='4'>Total&emsp;&emsp;" + alltotal + "</Td>");
            context.Response.Write("</TR></table>");
            context.Response.Flush();
            context.Response.End();


        }
        catch (Exception ex)
        {

        }
    }

    [WebMethod]
    public static List<BusinessEntities> getprimary(string batchcode, string startdate, string enddate)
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
        string condition = "", condition1 = "";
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

            }

            string selectstatement = string.Format(@"select distinct receipt_no 'Receipt No',gr_number 'GR No',applicant_type
'Student Code',a.roll_number 'Roll No',surname+' '+name+' '+father_name as 'Name',(isnull(fee_paid,0)+ISNULL(charityfee,0)) 'Amount',acadmicyear 'Year',convert(varchar,a.Created_On,101) 'Date',
'ADMISSION' 'Fee Type',a.Batch_Code,Roman_Keyword+'/'+a.Division 'Std',a.isrenewed,a.Acadmic_Year,'SCHOOL' INSTITUTE,case when Cheque_DD_No!=0 then 'Cheque/'+cheque_dd_no  when Cheque_DD_No=0 then 'Cash' end 'payment',a.No_Month_Fees  'No of month',a.id,isnull(a.Term_Fee_I,0) 'Term Fee I', ISNULL(a.Term_Fee_II,0) 'Term Fee II'
from tbladmissionfeemaster a,tblbatchmaster b, tblcompanymaster c ,tblclassmaster d 
where a.Acadmic_Year = c.CompanyCode and a.acadmic_year=b.acadmic_year and a.acadmic_year=d.acadmic_year and a.batch_code=b.batchcode and b.BatchCode=d.BatchCode and
fee_paid != '0.00' and a.class_name=d.class_name and batch_for=a.class_name and  a.Division=d.division {2} 
union all
select distinct receipt_no 'Receipt No',a.gr_number 'GR No',convert(varchar,applicant_no) 'Student Code',a.roll_number 'Roll No',
surname+' '+name+' '+father_name as 'Name',receipt_amount 'Amount' ,acadmicyear 'Year',convert(varchar,a.Created_On,101) 'Date',
case when Fee_Type=5 then 'UNIFORM' when Fee_Type=3 then 'COMPUTER' when Fee_Type=6 then 'BOOK' when Fee_Type=7 then 'ADDITIONAL' when Fee_Type=8 then 'Transfer' 
when Fee_Type=9 then 'FEE'  when Fee_Type=10 then 'DANCE' when Fee_Type=11 then 'BUS' when Fee_Type=14 then 'OTHER' when Fee_Type=16 then 'LIBRARY FINE' when Fee_Type=88 then 'BATCH TRANSFER FEE'
END	 'Fee Type',a.Batch_Code,Roman_Keyword+'/'+a.Division 'Std',a.gr_number 'GR No',a.Acadmic_Year,'SCHOOL' INSTITUTE,case when Cheque_DD_No!=0 then 'Cheque/'+cheque_dd_no when Cheque_DD_No=0 then 'Cash' end 'payment',a.No_Month_Fees 'No of month',a.id,isnull(a.Term_Fee_I,0) 'Term Fee I', ISNULL(a.Term_Fee_II,0) 'Term Fee II'
from tblfeemaster a,tblstudentmaster b, tblbatchmaster c,tblcompanymaster d,tblclassmaster e
where a.applicant_no = b.Student_Code and isnull(Receipt_Amount,0)!=0 and isnull(isbounced,0)!=1 and convert(varchar,a.batch_code)=convert(varchar,c.batchcode) 
and batch_for=a.class_id and e.class_name=a.class_Id and a.division=e.division and a.acadmic_year=e.acadmic_year and a.Acadmic_Year=d.CompanyCode and a.acadmic_year=c.acadmic_year
and a.class_id=e.class_name 
{0} order by date", condition, Convert.ToInt32(HttpContext.Current.Session["Year"]), condition1);
            decimal Cash = 0, Cheque = 0;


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
                  else  if (Convert.ToString(dr["Fee Type"]) == "TU/CM/T-II/EX/IN")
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
                data1 = dtadmission2.DefaultView.ToTable(true, "Student Code", "Name", "Roll No", "Std", "Receipt No", "Fee Type", "Date", "payment", "Month", "Term Fee I", "Term Fee II", "Amount", "Batch_Code");
                HttpContext.Current.Session["dt23"] = data1;

                decimal totalAmount = 0;
                BusinessEntities bussiness = null;

                foreach (DataRow row in dtadmission2.Rows)
                {
                    bussiness = new BusinessEntities();
                    string terms = "";
                    DateTime dt = DateTime.ParseExact(Convert.ToString(row["date"]).ToString(), "MM/dd/yyyy", CultureInfo.InvariantCulture);

                    string s = dt.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
                    //bussiness.Date = Convert.ToString(row["date"]);
                    bussiness.Date = s;
                    bussiness.Acadmicyear = Convert.ToString(row["year"]).ToUpper();
                    bussiness.RollNumber = Convert.ToInt32(row["Roll No"]);
                    bussiness.ReceiptNo = Convert.ToInt16(row["receipt no"]);
                    bussiness.strClass = Convert.ToString(row["Std"]);
                    bussiness.BatchCode = Convert.ToString(row["Batch_Code"]);
                    bussiness.GRNumber = Convert.ToString(row["Gr No"]).ToUpper();
                    bussiness.PaidFee = Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);
                    totalAmount += Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);
                    bussiness.Name = Convert.ToString(row["Name"]).ToUpper();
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
                    if (Convert.ToString(row["payment"]).ToLower() == "cash")
                        Cash += Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);
                    else
                        Cheque += Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);

                    bussiness.NewAmount = Cash;
                    bussiness.NEWAmount = Cheque;
                    bussiness.Address = terms;
                    bussiness.Mother_Office_Address = Convert.ToString(row["Month"]==DBNull.Value?"":row["Month"]);
                    bussiness.Destination = admin_type;
                    bussiness.TotalFee = totalAmount;
                    bussiness.Source = Convert.ToString(row["payment"]);

                  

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
    public static List<BusinessEntities> getjrcollge(string batchcode, string startdate, string enddate)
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
        string condition = "", condition1 = "";
        try
        {
            //if (batchcode == "2")
            //{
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

                condition1 += "and  ltrim(rtrim(a.Batch_Code)) like 'jr.%' ";

                condition += "and  ltrim(rtrim(a.Batch_Code)) like 'jr.%' ";

          //  }

            string selectstatement = string.Format(@"select distinct receipt_no 'Receipt No',gr_number 'GR No',applicant_type
'Student Code',a.roll_number 'Roll No',surname+' '+name+' '+father_name as 'Name',(isnull(fee_paid,0)+ISNULL(charityfee,0)) 'Amount',acadmicyear 'Year',convert(varchar,a.Created_On,101) 'Date',
'ADMISSION' 'Fee Type',a.Batch_Code,Roman_Keyword+'/'+a.Division 'Std',a.isrenewed,a.Acadmic_Year,'SCHOOL' INSTITUTE,case when Cheque_DD_No!=0 then 'Cheque/'+cheque_dd_no  when Cheque_DD_No=0 then 'Cash' end 'payment',a.No_Month_Fees  'No of month',a.id,isnull(a.Term_Fee_I,0) 'Term Fee I', ISNULL(a.Term_Fee_II,0) 'Term Fee II'
from tbladmissionfeemaster a,tblbatchmaster b, tblcompanymaster c ,tblclassmaster d 
where a.Acadmic_Year = c.CompanyCode and a.acadmic_year=b.acadmic_year and a.acadmic_year=d.acadmic_year and a.batch_code=b.batchcode and b.BatchCode=d.BatchCode and
fee_paid != '0.00' and a.class_name=d.class_name and batch_for=a.class_name and  a.Division=d.division {2} 
union all
select distinct receipt_no 'Receipt No',a.gr_number 'GR No',convert(varchar,applicant_no) 'Student Code',a.roll_number 'Roll No',
surname+' '+name+' '+father_name as 'Name',receipt_amount 'Amount' ,acadmicyear 'Year',convert(varchar,a.Created_On,101) 'Date',
case when Fee_Type=5 then 'UNIFORM' when Fee_Type=3 then 'COMPUTER' when Fee_Type=6 then 'BOOK' when Fee_Type=7 then 'ADDITIONAL' when Fee_Type=8 then 'Transfer' 
when Fee_Type=9 then 'FEE'  when Fee_Type=10 then 'DANCE' when Fee_Type=11 then 'BUS' when Fee_Type=14 then 'OTHER' when Fee_Type=16 then 'LIBRARY FINE' when Fee_Type=88 then 'BATCH TRANSFER FEE'
END	 'Fee Type',a.Batch_Code,Roman_Keyword+'/'+a.Division 'Std',a.gr_number 'GR No',a.Acadmic_Year,'SCHOOL' INSTITUTE,case when Cheque_DD_No!=0 then 'Cheque/'+cheque_dd_no when Cheque_DD_No=0 then 'Cash' end 'payment',a.No_Month_Fees 'No of month',a.id,isnull(a.Term_Fee_I,0) 'Term Fee I', ISNULL(a.Term_Fee_II,0) 'Term Fee II'
from tblfeemaster a,tblstudentmaster b, tblbatchmaster c,tblcompanymaster d,tblclassmaster e
where a.applicant_no = b.Student_Code and isnull(Receipt_Amount,0)!=0 and isnull(isbounced,0)!=1 and convert(varchar,a.batch_code)=convert(varchar,c.batchcode) 
and batch_for=a.class_id and e.class_name=a.class_Id and a.division=e.division and a.acadmic_year=e.acadmic_year and a.Acadmic_Year=d.CompanyCode and a.acadmic_year=c.acadmic_year
and a.class_id=e.class_name 
{0} order by date", condition, Convert.ToInt32(HttpContext.Current.Session["Year"]), condition1);
            decimal Cash = 0, Cheque = 0;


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
                data1 = dtadmission2.DefaultView.ToTable(true, "Student Code", "Name", "Roll No", "Std", "Receipt No", "Fee Type", "Date", "payment", "Month", "Term Fee I", "Term Fee II", "Amount", "Batch_Code");
                HttpContext.Current.Session["dt22"] = data1;

                decimal totalAmount = 0;
                BusinessEntities bussiness = null;

                foreach (DataRow row in dtadmission2.Rows)
                {
                    bussiness = new BusinessEntities();
                    string terms = "";
                    DateTime dt = DateTime.ParseExact(Convert.ToString(row["date"]).ToString(), "MM/dd/yyyy", CultureInfo.InvariantCulture);

                    string s = dt.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
                    //bussiness.Date = Convert.ToString(row["date"]);
                    bussiness.Date = s;
                    bussiness.Acadmicyear = Convert.ToString(row["year"]).ToUpper();
                    bussiness.RollNumber = Convert.ToInt32(row["Roll No"]);
                    bussiness.ReceiptNo = Convert.ToInt16(row["receipt no"]);
                    bussiness.strClass = Convert.ToString(row["Std"]);
                    bussiness.BatchCode = Convert.ToString(row["Batch_Code"]);
                    bussiness.GRNumber = Convert.ToString(row["Gr No"]).ToUpper();
                    bussiness.PaidFee = Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);
                    totalAmount += Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);
                    bussiness.Name = Convert.ToString(row["Name"]).ToUpper();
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
                    if (Convert.ToString(row["payment"]).ToLower() == "cash")
                        Cash += Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);
                    else
                        Cheque += Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);

                    bussiness.NewAmount = Cash;
                    bussiness.NEWAmount = Cheque;
                    bussiness.Address = terms;
                    bussiness.Mother_Office_Address = Convert.ToString(row["Month"] == DBNull.Value ? "" : row["Month"]);
                    bussiness.Destination = admin_type;
                    bussiness.TotalFee = totalAmount;
                    bussiness.Source = Convert.ToString(row["payment"]);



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
    public static List<BusinessEntities> getsecondary(string batchcode, string startdate, string enddate)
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
        string condition = "", condition1 = "";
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

            }

            string selectstatement = string.Format(@"select distinct receipt_no 'Receipt No',gr_number 'GR No',applicant_type
'Student Code',a.roll_number 'Roll No',surname+' '+name+' '+father_name as 'Name',(isnull(fee_paid,0)+ISNULL(charityfee,0)) 'Amount',acadmicyear 'Year',convert(varchar,a.Created_On,101) 'Date',
'ADMISSION' 'Fee Type',a.Batch_Code,Roman_Keyword+'/'+a.Division 'Std',a.isrenewed,a.Acadmic_Year,'SCHOOL' INSTITUTE, case when Cheque_DD_No!=0 then 'Cheque/'+cheque_dd_no when Cheque_DD_No=0 then 'Cash' end 'payment',a.No_Month_Fees  'No of month',a.id,isnull(a.Term_Fee_I,0) 'Term Fee I', ISNULL(a.Term_Fee_II,0) 'Term Fee II' 
from tbladmissionfeemaster a,tblbatchmaster b, tblcompanymaster c ,tblclassmaster d 
where a.Acadmic_Year = c.CompanyCode and a.acadmic_year=b.acadmic_year and a.acadmic_year=d.acadmic_year and a.batch_code=b.batchcode and b.BatchCode=d.BatchCode and
fee_paid != '0.00' and a.class_name=d.class_name and batch_for=a.class_name and  a.Division=d.division {2} 
union all
select distinct receipt_no 'Receipt No',a.gr_number 'GR No',convert(varchar,applicant_no) 'Student Code',a.roll_number 'Roll No',
surname+' '+name+' '+father_name as 'Name',receipt_amount 'Amount' ,acadmicyear 'Year',convert(varchar,a.Created_On,101) 'Date',
case when Fee_Type=5 then 'UNIFORM' when Fee_Type=3 then 'COMPUTER' when Fee_Type=6 then 'BOOK' when Fee_Type=7 then 'ADDITIONAL' when Fee_Type=8 then 'Transfer' 
when Fee_Type=9 then 'FEE'  when Fee_Type=10 then 'DANCE' when Fee_Type=11 then 'BUS' when Fee_Type=14 then 'OTHER' when Fee_Type=16 then 'LIBRARY FINE' when Fee_Type=88 then 'BATCH TRANSFER FEE'
END	 'Fee Type',a.Batch_Code,Roman_Keyword+'/'+a.Division 'Std',a.gr_number 'GR No',a.Acadmic_Year,'SCHOOL' INSTITUTE,case when Cheque_DD_No!=0 then 'Cheque / '+Cheque_DD_No when Cheque_DD_No=0 then 'Cash' end 'payment' ,a.No_Month_Fees  'No of month',a.id,isnull(a.Term_Fee_I,0) 'Term Fee I', ISNULL(a.Term_Fee_II,0) 'Term Fee II'
from tblfeemaster a,tblstudentmaster b, tblbatchmaster c,tblcompanymaster d,tblclassmaster e
where a.applicant_no = b.Student_Code and isnull(Receipt_Amount,0)!=0 and isnull(isbounced,0)!=1 and convert(varchar,a.batch_code)=convert(varchar,c.batchcode) 
and batch_for=a.class_id and e.class_name=a.class_Id and a.division=e.division and a.acadmic_year=e.acadmic_year and a.Acadmic_Year=d.CompanyCode and a.acadmic_year=c.acadmic_year
and a.class_id=e.class_name 
{0} order by date", condition, Convert.ToInt32(HttpContext.Current.Session["Year"]), condition1);
            decimal Cash = 0, Cheque = 0;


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
                data1 = dtadmission3.DefaultView.ToTable(true, "Student Code", "Name", "Roll No", "Std", "Receipt No", "Fee Type", "Date", "payment", "Month", "Term Fee I", "Term Fee II", "Amount", "Batch_Code");
                HttpContext.Current.Session["dt3"] = data1;

                decimal totalAmount = 0;
                BusinessEntities bussiness = null;

                foreach (DataRow row in dtadmission3.Rows)
                {
                    bussiness = new BusinessEntities();
                    string terms = "";
                    DateTime dt = DateTime.ParseExact(Convert.ToString(row["date"]).ToString(), "MM/dd/yyyy", CultureInfo.InvariantCulture);

                    string s = dt.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
                    //bussiness.Date = Convert.ToString(row["date"]);
                    bussiness.Date = s;
                    bussiness.Acadmicyear = Convert.ToString(row["year"]).ToUpper();
                    bussiness.RollNumber = Convert.ToInt32(row["Roll No"]);
                    bussiness.ReceiptNo = Convert.ToInt16(row["receipt no"]);
                    bussiness.strClass = Convert.ToString(row["Std"]);
                    bussiness.BatchCode = Convert.ToString(row["Batch_Code"]);
                    bussiness.GRNumber = Convert.ToString(row["Gr No"]).ToUpper();
                    bussiness.PaidFee = Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);
                    totalAmount += Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);
                    bussiness.Name = Convert.ToString(row["Name"]).ToUpper();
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
                    if (Convert.ToString(row["payment"]).ToLower() == "cash")
                        Cash += Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);
                    else 
                        Cheque += Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);

                    bussiness.NewAmount = Cash;
                    bussiness.NEWAmount = Cheque;
                    bussiness.Address = terms;
                   // bussiness.ChequeNo = Convert.ToInt32(row["Cheque_DD_No"]);
                    bussiness.Destination = admin_type;
                    bussiness.TotalFee = totalAmount;
                    bussiness.Source = Convert.ToString(row["payment"]);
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
    public static List<BusinessEntities> getkinder(string batchcode, string startdate, string enddate)
    {
        OperationClass op = new OperationClass();
        // DataTable dt = new DataTable();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        string sql = "";
        DateTime datestart = new DateTime();
        DataTable dtadmission4 = new DataTable();
        string Month = "";
        string Month1 = "";
        DataTable data1 = new DataTable();
        DateTime dateend = new DateTime();
        string condition = "", condition1 = "";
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

                condition1 += "and  ltrim(rtrim(a.Batch_Code)) like 'kin%' ";

                condition += "and  ltrim(rtrim(a.Batch_Code)) like 'kin%' ";

            

            string selectstatement = string.Format(@"select distinct receipt_no 'Receipt No',gr_number 'GR No',applicant_type
'Student Code',a.roll_number 'Roll No',surname+' '+name+' '+father_name as 'Name',(isnull(fee_paid,0)+ISNULL(charityfee,0)) 'Amount',acadmicyear 'Year',convert(varchar,a.Created_On,101) 'Date',
'ADMISSION' 'Fee Type',a.Batch_Code,Roman_Keyword+'/'+a.Division 'Std',a.isrenewed,a.Acadmic_Year,'SCHOOL' INSTITUTE,case when Cheque_DD_No!=0 then 'Cheque / '+Cheque_DD_No when Cheque_DD_No=0 then 'Cash' end 'payment',a.No_Month_Fees  'No of month',a.id,isnull(a.Term_Fee_I,0) 'Term Fee I', ISNULL(a.Term_Fee_II,0) 'Term Fee II'    
from tbladmissionfeemaster a,tblbatchmaster b, tblcompanymaster c ,tblclassmaster d 
where a.Acadmic_Year = c.CompanyCode and a.acadmic_year=b.acadmic_year and a.acadmic_year=d.acadmic_year and a.batch_code=b.batchcode and b.BatchCode=d.BatchCode and
fee_paid != '0.00' and a.class_name=d.class_name and batch_for=a.class_name and  a.Division=d.division {2} 
union all
select distinct receipt_no 'Receipt No',a.gr_number 'GR No',convert(varchar,applicant_no) 'Student Code',a.roll_number 'Roll No',
surname+' '+name+' '+father_name as 'Name',receipt_amount 'Amount' ,acadmicyear 'Year',convert(varchar,a.Created_On,101) 'Date',
case when Fee_Type=5 then 'UNIFORM' when Fee_Type=3 then 'COMPUTER' when Fee_Type=6 then 'BOOK' when Fee_Type=7 then 'ADDITIONAL' when Fee_Type=8 then 'Transfer' 
when Fee_Type=9 then 'FEE'  when Fee_Type=10 then 'DANCE' when Fee_Type=11 then 'BUS' when Fee_Type=14 then 'OTHER' when Fee_Type=16 then 'LIBRARY FINE' when Fee_Type=88 then 'BATCH TRANSFER FEE'
END	 'Fee Type',a.Batch_Code,Roman_Keyword+'/'+a.Division 'Std',a.gr_number 'GR No',a.Acadmic_Year,'SCHOOL' INSTITUTE,case when Cheque_DD_No!=0 then 'Cheque / '+Cheque_DD_No  when Cheque_DD_No=0 then 'Cash' end 'payment',a.No_Month_Fees  'No of month',a.id,isnull(a.Term_Fee_I,0) 'Term Fee I', ISNULL(a.Term_Fee_II,0) 'Term Fee II'  
from tblfeemaster a,tblstudentmaster b, tblbatchmaster c,tblcompanymaster d,tblclassmaster e
where a.applicant_no = b.Student_Code and isnull(Receipt_Amount,0)!=0 and isnull(isbounced,0)!=1 and convert(varchar,a.batch_code)=convert(varchar,c.batchcode) 
and batch_for=a.class_id and e.class_name=a.class_Id and a.division=e.division and a.acadmic_year=e.acadmic_year and a.Acadmic_Year=d.CompanyCode and a.acadmic_year=c.acadmic_year
and a.class_id=e.class_name
{0} order by date", condition, Convert.ToInt32(HttpContext.Current.Session["Year"]), condition1);
            decimal Cash = 0, Cheque = 0;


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
                       
                    }
                    if (Month.Length == 6)
                        Month = Month.Remove(0, 1);

                    dr["Month"] = Month;
                    Month = "";
                }

                //data = dtadmission.DefaultView.ToTable(true, "Sr", "Receipt No", "Date", "Student Code", "Name", "Std", "Roll No", "Fee Type", "Amount");
                data1 = dtadmission4.DefaultView.ToTable(true, "Student Code", "Name", "Roll No", "Std", "Receipt No", "Fee Type", "Date", "payment", "Month", "Term Fee I", "Term Fee II", "Amount", "Batch_Code");
                HttpContext.Current.Session["dt4"] = data1;

                decimal totalAmount = 0;
                BusinessEntities bussiness = null;

                foreach (DataRow row in dtadmission4.Rows)
                {
                    bussiness = new BusinessEntities();
                    string terms = "";
                    DateTime dt = DateTime.ParseExact(Convert.ToString(row["date"]).ToString(), "MM/dd/yyyy", CultureInfo.InvariantCulture);

                    string s = dt.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
                    //bussiness.Date = Convert.ToString(row["date"]);
                    bussiness.Date = s;
                    bussiness.Acadmicyear = Convert.ToString(row["year"]).ToUpper();
                    bussiness.RollNumber = Convert.ToInt32(row["Roll No"]);
                    bussiness.ReceiptNo = Convert.ToInt16(row["receipt no"]);
                    bussiness.strClass = Convert.ToString(row["Std"]);
                    bussiness.BatchCode = Convert.ToString(row["Batch_Code"]);
                    bussiness.GRNumber = Convert.ToString(row["Gr No"]).ToUpper();
                    bussiness.PaidFee = Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);
                    totalAmount += Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);
                    bussiness.Name = Convert.ToString(row["Name"]).ToUpper();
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
                    if (Convert.ToString(row["payment"]).ToLower() == "cash")
                        Cash += Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);
                    else
                        Cheque += Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);

                    bussiness.NewAmount = Cash;
                   // bussiness.ChequeNo = Convert.ToInt32(row["Cheque_DD_No"]);
                    bussiness.NEWAmount = Cheque;
                    bussiness.Address = terms;
                    bussiness.Destination = admin_type;
                    bussiness.TotalFee = totalAmount;
                    bussiness.Mother_Office_Address = Convert.ToString(row["Month"] == DBNull.Value ? "" : row["Month"]);
                    bussiness.Source = Convert.ToString(row["payment"]);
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
    public static List<BusinessEntities> GetDailyCollectionT()
    {
        OperationClass operation = new OperationClass();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        try
        {
            string condition = "", condition1 = "";
            DataTable data = new DataTable();
            string Month = "";

            string today = DateTime.Today.ToString("MM/dd/yyyy");


            condition1 = condition1 + " and   convert(varchar,a.admission_date,101)='" + today + "'";
            condition = condition + " and   convert(varchar,a.created_on,101)='" + today + "'";

            //condition1 = condition1 + " and   convert(varchar,a.admission_date,101)='06/21/2018'";
            // condition = condition + " and   convert(varchar,a.created_on,101)='06/21/2018'";
          
         

            string selectstatement = string.Format(@"select distinct receipt_no 'Receipt No',gr_number 'GR No',applicant_type
'Student Code',a.roll_number 'Roll No',surname+' '+name+' '+father_name as 'Name',(isnull(fee_paid,0)+ISNULL(charityfee,0)) 'Amount',acadmicyear 'Year',convert(varchar,a.admission_date,101) 'Date',
'ADMISSION' 'Fee Type',a.Batch_Code,d.class_Name+'/'+a.Division 'Std',a.isrenewed,a.Acadmic_Year,'SCHOOL' INSTITUTE,case when Cheque_DD_No!=0 then 'Cheque / '+Cheque_DD_No when Cheque_DD_No=0 then 'Cash' end 'payment',a.No_Month_Fees  'No of month',a.id,isnull(a.Term_Fee_I,0) 'Term Fee I', ISNULL(a.Term_Fee_II,0) 'Term Fee II'  
from tbladmissionfeemaster a,tblbatchmaster b, tblcompanymaster c ,tblclassmaster d 
where a.Acadmic_Year = c.CompanyCode and a.acadmic_year=b.acadmic_year and a.acadmic_year=d.acadmic_year and a.batch_code=b.batchcode and b.BatchCode=d.BatchCode and
fee_paid != '0.00' and a.class_name=d.class_name and batch_for=a.class_name and  a.Division=d.division {2} 
union all
select distinct receipt_no 'Receipt No',a.gr_number 'GR No',convert(varchar,applicant_no) 'Student Code',a.roll_number 'Roll No',
surname+' '+name+' '+father_name as 'Name',receipt_amount 'Amount' ,acadmicyear 'Year',convert(varchar,a.Created_On,101) 'Date',
case when Fee_Type=5 then 'UNIFORM'  when Fee_Type=3 then 'COMPUTER' when Fee_Type=6 then 'BOOK' when Fee_Type=7 then 'ADDITIONAL' when Fee_Type=8 then 'Transfer' 
when Fee_Type=9 then 'FEE'  when Fee_Type=10 then 'DANCE' when Fee_Type=11 then 'BUS' when Fee_Type=14 then 'OTHER' when Fee_Type=16 then 'LIBRARY FINE' when Fee_Type=88 then 'BATCH TRANSFER FEE'
END	 'Fee Type',a.Batch_Code,e.class_Name+'/'+a.Division 'Std',a.gr_number 'GR No',a.Acadmic_Year,'SCHOOL' INSTITUTE,case when Cheque_DD_No!=0 then 'Cheque / '+Cheque_DD_No when Cheque_DD_No=0 then 'Cash' end 'payment',a.No_Month_Fees  'No of month',a.id,isnull(a.Term_Fee_I,0) 'Term Fee I', ISNULL(a.Term_Fee_II,0) 'Term Fee II'  
from tblfeemaster a,tblstudentmaster b, tblbatchmaster c,tblcompanymaster d,tblclassmaster e
where a.applicant_no = b.Student_Code and isnull(Receipt_Amount,0)!=0 and isnull(isbounced,0)!=1 and convert(varchar,a.batch_code)=convert(varchar,c.batchcode) 
and batch_for=a.class_id and e.class_name=a.class_Id and a.division=e.division and a.acadmic_year=e.acadmic_year and a.Acadmic_Year=d.CompanyCode and a.acadmic_year=c.acadmic_year
and a.class_id=e.class_name 
{0} order by date", condition, Convert.ToInt32(HttpContext.Current.Session["Year"]), condition1);



            decimal Cash = 0, Cheque = 0;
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
                    //else if (Convert.ToString(dr["Fee Type"]) == "TU/CM/T-II/EX/IN")
                    else if (Convert.ToString(dr["Fee Type"]) == "FEE")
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
                                    if( intMonth>12)
                                        Month = operation.GetMonth(intMonth-12);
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
                   
                    }
                    if (Month.Length == 6)
                        Month = Month.Remove(0, 1);

                    dr["Month"] = Month;
                    Month = "";
                }
        


                //data = dtadmission.DefaultView.ToTable(true, "Sr", "Receipt No", "Date", "Student Code", "Name", "Std", "Roll No", "Fee Type", "Amount");
                data = dtadmission.DefaultView.ToTable(true, "Student Code", "Name", "Roll No", "Std", "Receipt No", "Fee Type", "Date", "payment", "Term Fee I", "Term Fee II", "Month", "Amount");
                HttpContext.Current.Session["dt"] = data;

                decimal totalAmount = 0;
                BusinessEntities bussiness = null;

                foreach (DataRow row in dtadmission.Rows)
                {
                    bussiness = new BusinessEntities();
                    string terms = "";
                    DateTime dt = DateTime.ParseExact(Convert.ToString(row["date"]).ToString(), "MM/dd/yyyy", CultureInfo.InvariantCulture);

                    string s = dt.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
                    //bussiness.Date = Convert.ToString(row["date"]);
                 
                        bussiness.Date = s;
                        bussiness.Acadmicyear = Convert.ToString(row["year"]).ToUpper();
                        bussiness.RollNumber = Convert.ToInt32(row["Roll No"]);
                        bussiness.ReceiptNo = Convert.ToInt16(row["receipt no"]);
                        bussiness.strClass = Convert.ToString(row["Std"]);
                        bussiness.BatchCode = Convert.ToString(row["Batch_Code"]);
                        bussiness.GRNumber = Convert.ToString(row["Gr No"]).ToUpper();
                        bussiness.PaidFee = Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);
                        totalAmount += Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);
                        bussiness.Name = Convert.ToString(row["Name"]).ToUpper();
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
                        if (Convert.ToString(row["payment"]).ToLower() == "cash")
                            Cash += Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);
                        else 
                            Cheque += Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);
                       // bussiness.ChequeNo = Convert.ToInt32(row["Cheque_DD_No"]);
                        bussiness.NewAmount = Cash;
                        bussiness.NEWAmount = Cheque;
                        bussiness.Address = terms;
                        bussiness.Destination = admin_type;
                        bussiness.TotalFee = totalAmount;
                        bussiness.Source = Convert.ToString(row["payment"]);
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



    
}


