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

public partial class Reports_KGENGLISHREPORT : System.Web.UI.Page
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
                condition = condition + " and  DATEDIFF(d,convert(varchar,a.created_on,101),'" + startdate + "')<=0 and DATEDIFF(d,convert(varchar,a.created_on,101), '" + enddate + "')>=0";
            }
            if (batchcode != "" && batchcode.ToLower() != "yyy" && batchcode.ToLower() != "select")
            {
                condition1 += "and a.Batch_Code='" + batchcode + "'";
                condition += "and a.Batch_Code='" + batchcode + "'";
            }
            if (ClassID != "" && ClassID != "0" && ClassID.ToLower() != "select" && ClassID.ToLower() != "yyy" && ClassID.ToLower() != "undefined")
            {
                condition1 += "and a.class_name='" + ClassID + "'";
                condition += "and a.class_id='" + ClassID + "'";
            }
            if (Division != "" && Division != "0" && Division != "null" && Division.ToLower() != "select" && Division.ToLower() != "yyy")
            {
                condition1 += "and lower(a.division)='" + Division + "'";
                condition += "and lower(a.division)='" + Division + "'";
            }

            string selectstatement = string.Format(@"select max(ReceiptNo) as 'Receipt No',max(convert(varchar,applicant_type))applicant_type, max(RollNo)'Roll No',max(Name)'Name', 
max(Year)'Year', max(Date)'Date',max(Batch_Code)Batch_Code, max(Std)'Std',max(class_Name)'class_Name', max(Division)'Division',max(Acadmic_Year)Acadmic_Year,
 max(FeeType)'Fee Type', sum(Noofmonth)'No of month',sum(TermFeeI)'Term Fee I', sum(TermFeeII)'Term Fee II',
sum(AddmissionFee)'Addmission Fee', sum(TuitionFees)'Tuition Fees',sum(Total)  'Total', cast(min(cast(iscancelled as int))as bit) iscancelled from
(
select max(receipt_no) 'ReceiptNo',max(convert(varchar,a.applicant_type))applicant_type,max(a.roll_number) 'RollNo',(max(surname) +' '+max(name)+ '' +max(father_name)) as 'Name',
max(acadmicyear) 'Year',max(convert(varchar,a.admission_date,101)) 'Date',max(a.Batch_Code)Batch_Code,max(d.class_Name)+'/'+max(a.Division) 'Std',
max(a.class_Name)class_Name, max(a.Division)Division,
max(a.Acadmic_Year)Acadmic_Year, 'ADMISSION' 'FeeType',sum(a.No_Month_Fees)'Noofmonth',
sum(isnull(a.Term_Fee_I,0)) 'TermFeeI', sum(ISNULL(a.Term_Fee_II,0)) 'TermFeeII',
sum(Addmission_Fee) as 'AddmissionFee',sum(a.NO_Month_Fees* b.month_fee) as 'TuitionFees',
sum((a.Term_Fee_I +a.Term_Fee_II+Addmission_Fee+a.NO_Month_Fees* b.month_fee))  'Total',cast(min(cast(a.iscancelled as int))as bit) iscancelled 
from tbladmissionfeemaster a,tblbatchmaster b, tblcompanymaster c ,tblclassmaster d 
where a.Acadmic_Year = c.CompanyCode and a.acadmic_year=b.acadmic_year and a.acadmic_year=d.acadmic_year and a.batch_code=b.batchcode and b.BatchCode=d.BatchCode and
  a.class_name=d.class_name and batch_for=a.class_name and  a.Division=d.division   and a.acadmic_year={1}  and fee_paid!=0.00
 {2} group by applicant_type
union all
select min(a.receipt_no) 'Receipt No',max(convert(varchar,a.applicant_no))applicant_no,max(a.roll_number) 'Roll No',
max(f.surname)+' '+max(f.name)+' '+max(f.father_name) as 'Name' ,max(acadmicyear) 'Year',max(convert(varchar,a.Created_On,101)) 'Date',
max(a.Batch_Code)Batch_Code,max(e.class_Name)+'/'+max(a.Division) 'Std',max(a.class_id) class_Name,max(a.Division)Division,max(a.Acadmic_Year)Acadmic_Year,
case when max(Fee_Type)=5 then 'UNIFORM'  when max(Fee_Type)=3 then 'COMPUTER'when max(Fee_Type)=6 then 'BOOK' when max(Fee_Type)=7 then 'ADDITIONAL' 
when max(Fee_Type)=8 then 'Transfer' when max(Fee_Type)=9 then 'FEE'  when max(Fee_Type)=10 then 'DANCE' when max(Fee_Type)=11 then 'BUS' 
when max(Fee_Type)=14 then 'OTHER' when max(Fee_Type)=16 then 'LIBRARY FINE' when max(Fee_Type)=88 then 'BATCH TRANSFER FEE' END 'Fee Type',sum(a.No_Month_Fees)  'No of month',
'0' 'Term Fee I', '0' 'Term Fee II', max(f.Addmission_Fee) 'Addmission Fee',
'0' 'Tuition Fees',max(f.Addmission_Fee) 'Total'   , cast(min(cast(f.iscancelled as int))as bit) iscancelled
from tblfeemaster a,tblstudentmaster b, tblbatchmaster c,tblcompanymaster d,tblclassmaster e, tbladmissionfeemaster f
where a.applicant_no = b.Student_Code  and isnull(a.isbounced,0)!=1 and convert(varchar,a.batch_code)=convert(varchar,c.batchcode) 
and a.acadmic_year=f.acadmic_year  and convert(varchar,a.applicant_no) = f.applicant_type
and batch_for=a.class_id and e.class_name=a.class_Id and a.division=e.division and a.acadmic_year=e.acadmic_year and a.Acadmic_Year=d.CompanyCode and a.acadmic_year=c.acadmic_year
and a.class_id=e.class_name  and a.acadmic_year={1} and isnull(Receipt_Amount,0)!=0 and a.installmentfee!=0 
{0}  group by applicant_no 
union all
select max(a.receipt_no) 'Receipt No',max(convert(varchar,a.applicant_no))applicant_no,max(a.roll_number) 'Roll No',
max(f.surname)+' '+max(f.name)+' '+max(f.father_name) as 'Name' ,max(acadmicyear) 'Year',max(convert(varchar,a.Created_On,101)) 'Date',
max(a.Batch_Code)Batch_Code,max(e.class_Name)+'/'+max(a.Division) 'Std',max(a.class_id) class_Name,max(a.Division)Division,max(a.Acadmic_Year)Acadmic_Year,
case when max(Fee_Type)=5 then 'UNIFORM'  when max(Fee_Type)=3 then 'COMPUTER'when max(Fee_Type)=6 then 'BOOK' when max(Fee_Type)=7 then 'ADDITIONAL' 
when max(Fee_Type)=8 then 'Transfer' when max(Fee_Type)=9 then 'FEE'  when max(Fee_Type)=10 then 'DANCE' when max(Fee_Type)=11 then 'BUS' 
when max(Fee_Type)=14 then 'OTHER' when max(Fee_Type)=16 then 'LIBRARY FINE' when max(Fee_Type)=88 then 'BATCH TRANSFER FEE' END 'Fee Type',sum(a.No_Month_Fees)  'No of month',
sum(isnull(a.Term_Fee_I,0)) 'Term Fee I', sum(ISNULL(a.Term_Fee_II,0)) 'Term Fee II', '0' 'Addmission Fee',
sum((a.No_month_fees*a.month_fee))'Tuition Fees',sum((a.Term_Fee_II+a.Term_Fee_I+a.No_month_fees*a.month_fee))'Total' , cast(min(cast(f.iscancelled as int))as bit) iscancelled
from tblfeemaster a,tblstudentmaster b, tblbatchmaster c,tblcompanymaster d,tblclassmaster e, tbladmissionfeemaster f
where a.applicant_no = b.Student_Code  and isnull(a.isbounced,0)!=1 and convert(varchar,a.batch_code)=convert(varchar,c.batchcode)
 and a.acadmic_year=f.acadmic_year and convert(varchar,applicant_no)=applicant_type
and batch_for=a.class_id and e.class_name=a.class_Id and a.division=e.division and a.acadmic_year=e.acadmic_year and a.Acadmic_Year=d.CompanyCode and a.acadmic_year=c.acadmic_year
and a.class_id=e.class_name and (a.Term_Fee_II+a.Term_Fee_I+a.No_month_fees*a.month_fee)!=0   and a.acadmic_year={1} and isnull(Receipt_Amount,0)!=0 
{0}  group by applicant_no )  a  group by applicant_type  order by class_Name,Division ", condition, Convert.ToInt32(HttpContext.Current.Session["Year"]), condition1);
            decimal a = 0, b = 0, c = 0,d = 0,e = 0;
            DataTable dtKGReport = operation.GetTable4Command(selectstatement);
            if (dtKGReport.Rows.Count > 0)
            {

                dtKGReport.Columns.AddRange(new DataColumn[]{
                    new DataColumn("Month"),
                    });
                DataRow row1 = dtKGReport.NewRow();
                foreach (DataRow dr in dtKGReport.Rows)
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
                        string previousmonth = operation.ExecuteScalar4Command(string.Format(@"select isnull(No_Month_Fees,0) from tbladmissionfeemaster where applicant_type='{0}' and acadmic_year={1}", Convert.ToInt32(dr["student code"]), Convert.ToInt32(HttpContext.Current.Session["Year"])));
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

                    }
                    if (Month.Length == 6)
                        Month = Month.Remove(0, 1);

                    dr["Month"] = Month;
                    Month = "";
                }



                data = dtKGReport.DefaultView.ToTable(true, "Name", "Std", "Date", "Roll No", "Receipt No", "Addmission Fee", "Term Fee I", "Term Fee II", "Tuition Fees", "Total", "iscancelled");
                HttpContext.Current.Session["dtKGReport"] = null;
                HttpContext.Current.Session["dtKGReport"] = data;

                decimal totalAmount = 0;
                BusinessEntities bussiness = null;

                foreach (DataRow row in dtKGReport.Rows)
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
                    //bussiness.PaidFee = Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);
                    //totalAmount += Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);
                    bussiness.Name = Convert.ToString(row["Name"]).ToUpper();

                    bussiness.BranchName = Convert.ToString(row["IsCancelled"]);

                    bussiness.StudentCode = Convert.ToString(row["Addmission Fee"]).ToUpper();
                    bussiness.Remarks = Convert.ToString(row["Term Fee I"]);
                    bussiness.institute = Convert.ToString(row["Term Fee II"]);
                    bussiness.TutionFee = Convert.ToInt32(row["Tuition Fees"]);
                    bussiness.Address = Convert.ToString(row["Total"]);
                    a += Convert.ToDecimal(Convert.ToString(row["Addmission Fee"]) == "" ? "0.00" : row["Addmission Fee"]);
                    b += Convert.ToDecimal(Convert.ToString(row["Term Fee I"]) == "" ? "0.00" : row["Term Fee I"]);
                    e += Convert.ToDecimal(Convert.ToString(row["Term Fee II"]) == "" ? "0.00" : row["Term Fee II"]);
                    c += Convert.ToDecimal(Convert.ToString(row["Tuition Fees"]) == "" ? "0.00" : row["Tuition Fees"]);
                    d += Convert.ToDecimal(Convert.ToString(row["Total"]) == "" ? "0.00" : row["Total"]);
                    bussiness.Amount = a;
                    bussiness.NewAmount = b;
                    bussiness.PaidFee = e;
                    bussiness.NetFee = c;
                    bussiness.TotalFee = d;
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
                    //if (Convert.ToString(row["paymentmode"]).ToLower() == "1")
                    //    Cash += Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);

                    //else if (Convert.ToString(row["paymentmode"]).ToLower() == "3")
                    //    Online += Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);
                    //else
                    //    Cheque += Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);

                    //// bussiness.ChequeNo = Convert.ToInt32(row["Cheque_DD_No"]);
                    //bussiness.NewAmount = Cash;
                    //bussiness.NEWAmount = Cheque;
                    //bussiness.GrandBus = Online;

                    //bussiness.Address = terms;
                   // bussiness.Destination = admin_type;
                    //bussiness.TotalFee = totalAmount;
                    //  bussiness.Source = Convert.ToString(row["payment"]);
                    //   bussiness.Mother_Office_Address = Convert.ToString(row["Month"] == DBNull.Value ? "" : row["Month"]);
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


            DataTable data = dtTFCF.DefaultView.ToTable(true, "Date", "Name", "Std", "Roll No", "Receipt No", "idcard", "SchoolActivities", "Schoolfund");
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
            DataTable dtKGReport = (DataTable)HttpContext.Current.Session["dtKGReport"];
            DataTable dtnew = (DataTable)HttpContext.Current.Session["Cancel"];
            Reports_KGENGLISHREPORT dsdsf = new Reports_KGENGLISHREPORT();
            if (HttpContext.Current.Session["UserName"] == null)
            {

                HttpContext.Current.Response.Redirect("~/frmlogin.aspx", false);

                return;
            }
            else
            {
                dsdsf.createpayfeereport(dtKGReport, "KGReport", "KG Report");
            }
        }
        catch (Exception)
        {
            throw;
        }

    }


    public void createpayfeereport(DataTable dtKGReport, string FileName, string HeaderName)
    {

        try
        {

            decimal a1 = 0, b1 = 0,e1 = 0, c1 = 0, d1 = 0, Total=0;
            StringBuilder sb = new StringBuilder();
            // string date1 = (string)HttpContext.Current.Session["date"];
            sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            sb.Append("<font style='font-size:10.0pt; font-family:Calibri;'>");
            sb.Append("<BR><BR><BR>");
            Int32 columncount = dtKGReport.Columns.Count;
            sb.Append("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:12.0pt; font-family:Calibri; background:white;'> <TR>");
            if (dtKGReport.Rows.Count <= 65536)
            {
                sb.Append("<TD colspan='6" + dtKGReport.Columns.Count + "'>");
                OperationClass operation = new OperationClass();
                string SchoolName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");
                sb.Append("<div align='center' style='width:1000px;'><font size='4px'>" + SchoolName + "</font></div>");
                sb.Append("<div align='center' style='width:1000px;'><font size='3px'>" + HeaderName + "</font></div>");

                sb.Append("</td></TR>");

                sb.Append("<TR>");

                sb.Append("<Td style='border:1px solid black;text-align:left; '><b>Sr No</b></td>");
                sb.Append("<Td style='border:1px solid black;text-align:left; '><b>Name</b></td>");
                sb.Append("<Td style='border:1px solid black;text-align:left; '><b>Standard</b></td>");
                //sb.Append("<Td style='border:1px solid black;text-align:left; '><b>Receipt No</b></td>");
                sb.Append("<Td style='border:1px solid black;text-align:right; '><b>Admission Fee</b></td>");
                sb.Append("<Td style='border:1px solid black;text-align:right; '><b>Term-I</b></td>");
                sb.Append("<Td style='border:1px solid black;text-align:right; '><b>Term-II</b></td>");
                sb.Append("<Td style='border:1px solid black;text-align:right; '><b>Tuition Fee</b></td>");
                sb.Append("<Td style='border:1px solid black;text-align:right; '><b>Total</b></td>");

                sb.Append("</TR>");
                int sr = 1;

                for (int i = 0; i < dtKGReport.Rows.Count; i++)
                {
                    if (Convert.ToString(dtKGReport.Rows[i]["iscancelled"]).ToLower() == "true")
                    {
                        sb.Append("<TR style='color:red;'>");
                    }
                    else
                    {
                        sb.Append("<TR>");
                    }
                    //sb.Append("<TR>");
                    sb.Append("<Td align='left'>" + sr + "</Td>");
                    if (Convert.ToString(dtKGReport.Rows[i]["iscancelled"]).ToLower() == "true")
                    {
                        sb.Append("<Td align='left' style='color:red;'>" + dtKGReport.Rows[i]["Name"] + " (Cancelled)</Td>");
                    }
                    else
                    {
                        sb.Append("<Td align='left'>" + dtKGReport.Rows[i]["Name"] + "</Td>");
                    }
                    
                    sb.Append("<Td align='left'>" + dtKGReport.Rows[i]["std"] + "</Td>");
                    sb.Append("<Td align='right'>" + dtKGReport.Rows[i]["Addmission Fee"] + "</Td>");
                    sb.Append("<Td align='right'>" + dtKGReport.Rows[i]["Term Fee I"] + "</Td>");
                    sb.Append("<Td align='right'>" + dtKGReport.Rows[i]["Term Fee II"] + "</Td>");
                    sb.Append("<Td align='right'>" + dtKGReport.Rows[i]["Tuition Fees"] + "</Td>");
                    sb.Append("<Td align='right'>" + dtKGReport.Rows[i]["Total"] + "</Td>");
                   // sb.Append("</TR>");
                    sr++;

                    a1 += Convert.ToDecimal(Convert.ToString(dtKGReport.Rows[i]["Addmission Fee"]) == "" ? "0.00" : dtKGReport.Rows[i]["Addmission Fee"]);
                    b1 += Convert.ToDecimal(Convert.ToString(dtKGReport.Rows[i]["Term Fee I"]) == "" ? "0.00" : dtKGReport.Rows[i]["Term Fee I"]);
                    c1 += Convert.ToDecimal(Convert.ToString(dtKGReport.Rows[i]["Term Fee II"]) == "" ? "0.00" : dtKGReport.Rows[i]["Term Fee II"]);
                    d1 += Convert.ToDecimal(Convert.ToString(dtKGReport.Rows[i]["Tuition Fees"]) == "" ? "0.00" : dtKGReport.Rows[i]["Tuition Fees"]);
                    e1 += Convert.ToDecimal(Convert.ToString(dtKGReport.Rows[i]["Total"]) == "" ? "0.00" : dtKGReport.Rows[i]["Total"]);

                    sb.Append("</TR>");
                }

                sb.Append("<TR>");
                sb.Append("<Td style='text-align:center;font-weight:bold;' colspan='3'>Total&emsp;&emsp;</Td>");
                sb.Append("<Td style='text-align:right;font-weight:bold;' colspan='1'>&emsp;&emsp;" + a1 + "</Td>");
                sb.Append("<Td style='text-align:right;font-weight:bold;' colspan='1'>&emsp;&emsp;" + b1 + "</Td>");
                sb.Append("<Td style='text-align:right;font-weight:bold;' colspan='1'>&emsp;&emsp;" + c1 + "</Td>");
                sb.Append("<Td style='text-align:right;font-weight:bold;' colspan='1'>&emsp;&emsp;" + d1 + "</Td>");
                sb.Append("<Td style='text-align:right;font-weight:bold;' colspan='1'>&emsp;&emsp;" + e1 + "</Td>");
                sb.Append("</TR>");


            }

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
        // return FileName + ".html";
    }

    [WebMethod]
    public static List<BusinessEntities> getpreprimary(string batchcode, string startdate, string enddate)
    {
        OperationClass op = new OperationClass();
        // DataTable dt = new DataTable();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        string sql = "";
        DateTime datestart = new DateTime();
        DataTable dtKGReport001 = new DataTable();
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

            string selectstatement = string.Format(@"select max(ReceiptNo) as 'Receipt No',max(convert(varchar,applicant_type))applicant_type, max(RollNo)'Roll No',max(Name)'Name', 
max(Year)'Year', max(Date)'Date',max(Batch_Code)Batch_Code, max(Std)'Std',max(class_Name)'class_Name', max(Division)'Division',max(Acadmic_Year)Acadmic_Year,
 max(FeeType)'Fee Type', sum(Noofmonth)'No of month',sum(TermFeeI)'Term Fee I', sum(TermFeeII)'Term Fee II',
sum(AddmissionFee)'Addmission Fee', sum(TuitionFees)'Tuition Fees',sum(Total)  'Total', cast(min(cast(iscancelled as int))as bit) iscancelled from
(
select max(receipt_no) 'ReceiptNo',max(convert(varchar,a.applicant_type))applicant_type,max(a.roll_number) 'RollNo',(max(surname) +' '+max(name)+ '' +max(father_name)) as 'Name',
max(acadmicyear) 'Year',max(convert(varchar,a.admission_date,101)) 'Date',max(a.Batch_Code)Batch_Code,max(d.class_Name)+'/'+max(a.Division) 'Std',
max(a.class_Name)class_Name, max(a.Division)Division,
max(a.Acadmic_Year)Acadmic_Year, 'ADMISSION' 'FeeType',sum(a.No_Month_Fees)'Noofmonth',
sum(isnull(a.Term_Fee_I,0)) 'TermFeeI', sum(ISNULL(a.Term_Fee_II,0)) 'TermFeeII',
sum(Addmission_Fee) as 'AddmissionFee',sum(a.NO_Month_Fees* b.month_fee) as 'TuitionFees',
sum((a.Term_Fee_I +a.Term_Fee_II+Addmission_Fee+a.NO_Month_Fees* b.month_fee))  'Total',cast(min(cast(a.iscancelled as int))as bit) iscancelled 
from tbladmissionfeemaster a,tblbatchmaster b, tblcompanymaster c ,tblclassmaster d 
where a.Acadmic_Year = c.CompanyCode and a.acadmic_year=b.acadmic_year and a.acadmic_year=d.acadmic_year and a.batch_code=b.batchcode and b.BatchCode=d.BatchCode and
  a.class_name=d.class_name and batch_for=a.class_name and  a.Division=d.division   and a.acadmic_year={1}  and fee_paid!=0.00
 {2} group by applicant_type
union all
select min(a.receipt_no) 'Receipt No',max(convert(varchar,a.applicant_no))applicant_no,max(a.roll_number) 'Roll No',
max(f.surname)+' '+max(f.name)+' '+max(f.father_name) as 'Name' ,max(acadmicyear) 'Year',max(convert(varchar,a.Created_On,101)) 'Date',
max(a.Batch_Code)Batch_Code,max(e.class_Name)+'/'+max(a.Division) 'Std',max(a.class_id) class_Name,max(a.Division)Division,max(a.Acadmic_Year)Acadmic_Year,
case when max(Fee_Type)=5 then 'UNIFORM'  when max(Fee_Type)=3 then 'COMPUTER'when max(Fee_Type)=6 then 'BOOK' when max(Fee_Type)=7 then 'ADDITIONAL' 
when max(Fee_Type)=8 then 'Transfer' when max(Fee_Type)=9 then 'FEE'  when max(Fee_Type)=10 then 'DANCE' when max(Fee_Type)=11 then 'BUS' 
when max(Fee_Type)=14 then 'OTHER' when max(Fee_Type)=16 then 'LIBRARY FINE' when max(Fee_Type)=88 then 'BATCH TRANSFER FEE' END 'Fee Type',sum(a.No_Month_Fees)  'No of month',
'0' 'Term Fee I', '0' 'Term Fee II', max(f.Addmission_Fee) 'Addmission Fee',
'0' 'Tuition Fees',max(f.Addmission_Fee) 'Total'   , cast(min(cast(f.iscancelled as int))as bit) iscancelled
from tblfeemaster a,tblstudentmaster b, tblbatchmaster c,tblcompanymaster d,tblclassmaster e, tbladmissionfeemaster f
where a.applicant_no = b.Student_Code  and isnull(a.isbounced,0)!=1 and convert(varchar,a.batch_code)=convert(varchar,c.batchcode) 
and a.acadmic_year=f.acadmic_year  and convert(varchar,a.applicant_no) = f.applicant_type
and batch_for=a.class_id and e.class_name=a.class_Id and a.division=e.division and a.acadmic_year=e.acadmic_year and a.Acadmic_Year=d.CompanyCode and a.acadmic_year=c.acadmic_year
and a.class_id=e.class_name  and a.acadmic_year={1} and isnull(Receipt_Amount,0)!=0 and a.installmentfee!=0 
{0}  group by applicant_no 
union all
select max(a.receipt_no) 'Receipt No',max(convert(varchar,a.applicant_no))applicant_no,max(a.roll_number) 'Roll No',
max(f.surname)+' '+max(f.name)+' '+max(f.father_name) as 'Name' ,max(acadmicyear) 'Year',max(convert(varchar,a.Created_On,101)) 'Date',
max(a.Batch_Code)Batch_Code,max(e.class_Name)+'/'+max(a.Division) 'Std',max(a.class_id) class_Name,max(a.Division)Division,max(a.Acadmic_Year)Acadmic_Year,
case when max(Fee_Type)=5 then 'UNIFORM'  when max(Fee_Type)=3 then 'COMPUTER'when max(Fee_Type)=6 then 'BOOK' when max(Fee_Type)=7 then 'ADDITIONAL' 
when max(Fee_Type)=8 then 'Transfer' when max(Fee_Type)=9 then 'FEE'  when max(Fee_Type)=10 then 'DANCE' when max(Fee_Type)=11 then 'BUS' 
when max(Fee_Type)=14 then 'OTHER' when max(Fee_Type)=16 then 'LIBRARY FINE' when max(Fee_Type)=88 then 'BATCH TRANSFER FEE' END 'Fee Type',sum(a.No_Month_Fees)  'No of month',
sum(isnull(a.Term_Fee_I,0)) 'Term Fee I', sum(ISNULL(a.Term_Fee_II,0)) 'Term Fee II', '0' 'Addmission Fee',
sum((a.No_month_fees*a.month_fee))'Tuition Fees',sum((a.Term_Fee_II+a.Term_Fee_I+a.No_month_fees*a.month_fee))'Total' , cast(min(cast(f.iscancelled as int))as bit) iscancelled
from tblfeemaster a,tblstudentmaster b, tblbatchmaster c,tblcompanymaster d,tblclassmaster e, tbladmissionfeemaster f
where a.applicant_no = b.Student_Code  and isnull(a.isbounced,0)!=1 and convert(varchar,a.batch_code)=convert(varchar,c.batchcode)
 and a.acadmic_year=f.acadmic_year and convert(varchar,applicant_no)=applicant_type
and batch_for=a.class_id and e.class_name=a.class_Id and a.division=e.division and a.acadmic_year=e.acadmic_year and a.Acadmic_Year=d.CompanyCode and a.acadmic_year=c.acadmic_year
and a.class_id=e.class_name and (a.Term_Fee_II+a.Term_Fee_I+a.No_month_fees*a.month_fee)!=0   and a.acadmic_year={1} and isnull(Receipt_Amount,0)!=0 
{0}  group by applicant_no )  a  group by applicant_type  order by class_Name,Division ", condition, Convert.ToInt32(HttpContext.Current.Session["Year"]), condition1);
            decimal a = 0, b = 0,c = 0,d = 0,e = 0;


            dtKGReport001 = op.GetTable4Command(selectstatement);

            if (dtKGReport001.Rows.Count > 0)
            {


                dtKGReport001.Columns.AddRange(new DataColumn[]{
                    new DataColumn("Month"),
                    });
                DataRow row1 = dtKGReport001.NewRow();
                foreach (DataRow dr in dtKGReport001.Rows)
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
                        string previousmonth = op.ExecuteScalar4Command(string.Format(@"select isnull(No_Month_Fees,0) from tbladmissionfeemaster where applicant_type='{0}' and acadmic_year={1}", Convert.ToInt32(dr["student code"]), Convert.ToInt32(HttpContext.Current.Session["Year"])));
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


                data1 = dtKGReport001.DefaultView.ToTable(true, "Name", "Std", "Date", "Roll No", "Receipt No", "Addmission Fee", "Term Fee I", "Term Fee II", "Tuition Fees", "Total", "Batch_Code", "iscancelled");
                HttpContext.Current.Session["dtKG01"] = null;
                HttpContext.Current.Session["dtKG01"] = data1;

                decimal totalAmount = 0;
                BusinessEntities bussiness = null;

                foreach (DataRow row in dtKGReport001.Rows)
                {
                    bussiness = new BusinessEntities();
                    string terms = "";
                    DateTime dt = DateTime.ParseExact(Convert.ToString(row["date"]).ToString(), "MM/dd/yyyy", CultureInfo.InvariantCulture);

                    string s = dt.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
                    //bussiness.Date = Convert.ToString(row["date"]);
                    bussiness.Date = s;
                    bussiness.Date = s;
                    bussiness.Acadmicyear = Convert.ToString(row["year"]).ToUpper();
                    bussiness.RollNumber = Convert.ToInt32(row["Roll No"]);
                    bussiness.ReceiptNo = Convert.ToInt16(row["receipt no"]);
                    bussiness.strClass = Convert.ToString(row["Std"]);
                    //bussiness.PaidFee = Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);
                    //totalAmount += Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);
                    bussiness.Name = Convert.ToString(row["Name"]).ToUpper();
                    bussiness.StudentCode = Convert.ToString(row["Addmission Fee"]).ToUpper();
                    bussiness.Remarks = Convert.ToString(row["Term Fee I"]);
                    bussiness.institute = Convert.ToString(row["Term Fee II"]);
                    bussiness.TutionFee = Convert.ToInt32(row["Tuition Fees"]);
                    bussiness.Address = Convert.ToString(row["Total"]);
                    bussiness.BranchName = Convert.ToString(row["IsCancelled"]);

                    //bussiness.Address = Convert.ToString(row["Total"]);
                    a += Convert.ToDecimal(Convert.ToString(row["Addmission Fee"]) == "" ? "0.00" : row["Addmission Fee"]);
                    b += Convert.ToDecimal(Convert.ToString(row["Term Fee I"]) == "" ? "0.00" : row["Term Fee I"]);
                    e += Convert.ToDecimal(Convert.ToString(row["Term Fee II"]) == "" ? "0.00" : row["Term Fee II"]);
                    c += Convert.ToDecimal(Convert.ToString(row["Tuition Fees"]) == "" ? "0.00" : row["Tuition Fees"]);
                    d += Convert.ToDecimal(Convert.ToString(row["Total"]) == "" ? "0.00" : row["Total"]);
                    bussiness.Amount = a;
                    bussiness.NewAmount = b;
                    bussiness.PaidFee = e;
                    bussiness.NetFee = c;
                    bussiness.TotalFee = d;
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
                    //if (Convert.ToString(row["Term Fee I"]) != "0.00")
                    //{
                    //    terms += " Term-I";
                    //}
                    //if (Convert.ToString(row["Term Fee II"]) != "0.00")
                    //{
                    //    terms += " Term-II";
                    //}
                    //if (Convert.ToString(row["payment"]).ToLower() == "cash")
                    //    Cash += Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);
                    //else
                    //    Cheque += Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);

                    //bussiness.NewAmount = Cash;
                    //bussiness.NEWAmount = Cheque;
                    ////  bussiness.ChequeNo = Convert.ToInt32(row["Cheque_DD_No"]);
                    //bussiness.Address = terms;
                    //bussiness.Destination = admin_type;
                    //bussiness.TotalFee = totalAmount;
                    //bussiness.Mother_Office_Address = Convert.ToString(row["Month"] == DBNull.Value ? "" : row["Month"]);
                    //bussiness.Source = Convert.ToString(row["payment"]);


                    ilist.Add(bussiness);

                }
            }
        }
        catch (Exception ex)
        {

        }
        return ilist;
    }
    public void createhtmlDailyCollection1(DataTable dtKG01, DataTable dtKG02, DataTable dtKG03, DataTable dtKG04, string FileName, string HearderName, Int32 MinusColumn)
    {
        try
        {
            StringBuilder sb = new StringBuilder();
            string date = (string)HttpContext.Current.Session["date"];
            decimal a3 = 0, b3 = 0, c3 = 0, d3=0;
            decimal a = 0, b = 0, c = 0, d = 0;
            decimal a1 = 0, b1 = 0, c1 = 0, d1 = 0;
            decimal a2 = 0, b2 = 0, c2 = 0, d2 = 0;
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

            if (dtKG01 != null)
            {
                Int32 columncount = dtKG01.Columns.Count - MinusColumn;
                sb.Append("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:11.0pt; font-family:Calibri; background:white; margin:0px auto;width:900px;'> <TR>");
                if (dtKG01.Rows.Count <= 65536)
                {
                    int count = 1;
                    // sb.Append("<TD colspan='" + (dt4.Columns.Count + 1) + "'>");


                    sb.Append("</td></TR><tr><td colspan='9' align='center'><b>" + dtKG01.Rows[0]["Batch_code"] + "</b></td></tr><TR>");
                    
                    sb.Append("<Td style='border:1px solid black;text-align:left; '><b>Sr No</b></td>");
                    sb.Append("<Td style='border:1px solid black;text-align:left; '><b>Name</b></td>");
                    sb.Append("<Td style='border:1px solid black;text-align:left; '><b>Standard</b></td>");
                    sb.Append("<Td style='border:1px solid black;text-align:left; '><b>Receipt No</b></td>");
                    sb.Append("<Td style='border:1px solid black;text-align:right; '><b>Admission Fee</b></td>");
                    sb.Append("<Td style='border:1px solid black;text-align:right; '><b>Term-I</b></td>");
                    sb.Append("<Td style='border:1px solid black;text-align:right; '><b>Term-II</b></td>");
                    sb.Append("<Td style='border:1px solid black;text-align:right; '><b>Tuition Fee</b></td>");
                    sb.Append("<Td style='border:1px solid black;text-align:right; '><b>Total</b></td>");
                    
                    sb.Append("</TR>");

                    for (int i = 0; i < dtKG01.Rows.Count; i++)
                    {
                        if (Convert.ToString(dtKG01.Rows[i]["iscancelled"]).ToLower() == "true")
                        {
                            sb.Append("<TR style='color:red;'>");
                        }
                        else
                        {
                            sb.Append("<TR>");
                        }
                      //  sb.Append("<TR>");
                        sb.Append("<Td align='left'>" + count + "</Td>");
                        if (Convert.ToString(dtKG01.Rows[i]["iscancelled"]).ToLower() == "true")
                        {
                            sb.Append("<Td align='left' style='color:red;'>" + dtKG01.Rows[i]["Name"] + " (Cancelled)</Td>");
                        }
                        else
                        {
                            sb.Append("<Td align='left'>" + dtKG01.Rows[i]["Name"] + "</Td>");
                        }

                        sb.Append("<Td align='left'>" + dtKG01.Rows[i]["std"] + "</Td>");
                        sb.Append("<Td align='right'>" + dtKG01.Rows[i]["Addmission Fee"] + "</Td>");
                        sb.Append("<Td align='right'>" + dtKG01.Rows[i]["Term Fee I"] + "</Td>");
                        sb.Append("<Td align='right'>" + dtKG01.Rows[i]["Term Fee II"] + "</Td>");
                        sb.Append("<Td align='right'>" + dtKG01.Rows[i]["Tuition Fees"] + "</Td>");
                        sb.Append("<Td align='right'>" + dtKG01.Rows[i]["Total"] + "</Td>");
                        // sb.Append("</TR>");
                        count++;

                        a += Convert.ToDecimal(Convert.ToString(dtKG01.Rows[i]["Addmission Fee"]) == "" ? "0.00" : dtKG01.Rows[i]["Addmission Fee"]);
                        b += Convert.ToDecimal(Convert.ToString(dtKG01.Rows[i]["Term Fee I"]) == "" ? "0.00" : dtKG01.Rows[i]["Term Fee I"]);
                        c += Convert.ToDecimal(Convert.ToString(dtKG01.Rows[i]["Term Fee II"]) == "" ? "0.00" : dtKG01.Rows[i]["Term Fee II"]);
                        d += Convert.ToDecimal(Convert.ToString(dtKG01.Rows[i]["Tuition Fees"]) == "" ? "0.00" : dtKG01.Rows[i]["Tuition Fees"]);
                        Total += Convert.ToDecimal(Convert.ToString(dtKG01.Rows[i]["Total"]) == "" ? "0.00" : dtKG01.Rows[i]["Total"]);

                        sb.Append("</TR>");
                    }

                    sb.Append("<TR>");
                    sb.Append("<Td style='text-align:center;font-weight:bold;' colspan='4'>Total&emsp;&emsp;</Td>");
                    sb.Append("<Td style='text-align:right;font-weight:bold;' colspan='1'>&emsp;&emsp;" + a + "</Td>");
                    sb.Append("<Td style='text-align:right;font-weight:bold;' colspan='1'>&emsp;&emsp;" + b + "</Td>");
                    sb.Append("<Td style='text-align:right;font-weight:bold;' colspan='1'>&emsp;&emsp;" + c + "</Td>");
                    sb.Append("<Td style='text-align:right;font-weight:bold;' colspan='1'>&emsp;&emsp;" + d + "</Td>");
                    sb.Append("<Td style='text-align:right;font-weight:bold;' colspan='1'>&emsp;&emsp;" + Total + "</Td>");
                    sb.Append("</TR>");
                }
                sb.Append("</Table>");
                sb.Append("</font>");
            }
            sb.Append("<br/><br/>");
            if (dtKG02 != null)
            {
                Int32 columncount = dtKG02.Columns.Count - MinusColumn;
                sb.Append("<Table border='1'  borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:11.0pt; font-family:Calibri; background:white; margin:0px auto;width:900px;'> <TR>");
                if (dtKG02.Rows.Count <= 65536)
                {
                    int count = 1;
                    // sb.Append("<TD colspan='" + (dt.Columns.Count + 1) + "'>");

                    sb.Append("</td></TR><tr><td colspan='9'  align='center'><b>" + dtKG02.Rows[0]["Batch_code"] + "<b/></td></tr><TR>");
                    
                    sb.Append("<Td style='border:1px solid black;text-align:left; '><b>Sr No</b></td>");
                    sb.Append("<Td style='border:1px solid black;text-align:left; '><b>Name</b></td>");
                    sb.Append("<Td style='border:1px solid black;text-align:left; '><b>Standard</b></td>");
                    sb.Append("<Td style='border:1px solid black;text-align:left; '><b>Receipt No</b></td>");
                    sb.Append("<Td style='border:1px solid black;text-align:right; '><b>Admission Fee</b></td>");
                    sb.Append("<Td style='border:1px solid black;text-align:right; '><b>Term-I</b></td>");
                    sb.Append("<Td style='border:1px solid black;text-align:right; '><b>Term-II</b></td>");
                    sb.Append("<Td style='border:1px solid black;text-align:right; '><b>Tuition Fee</b></td>");
                    sb.Append("<Td style='border:1px solid black;text-align:right; '><b>Total</b></td>");

                    //for (Int32 z = 0; z < columncount-1; z++)
                    //{

                    //    if (z == 0 || z == 1 || z == 2 || z == 4 || z == 5 || z == 6 || z == 7 || z == 8 || z == 9 )
                    //    {
                    //        sb.Append("<Td align='center' style='font-weight:bold;'>");
                    //        sb.Append("<B>");
                    //        sb.Append(dtKG02.Columns[z].ColumnName);
                    //        sb.Append("</B>");
                    //        sb.Append("</Td>");
                    //    }
                    //}
                    sb.Append("</TR>");

                    for (int i = 0; i < dtKG02.Rows.Count; i++)
                    {
                        if (Convert.ToString(dtKG02.Rows[i]["iscancelled"]).ToLower() == "true")
                        {
                            sb.Append("<TR style='color:red;'>");
                        }
                        else
                        {
                            sb.Append("<TR>");
                        }
                        sb.Append("<TR>");
                        sb.Append("<Td align='left'>" + count + "</Td>");
                        if (Convert.ToString(dtKG02.Rows[i]["iscancelled"]).ToLower() == "true")
                        {
                            sb.Append("<Td align='left' style='color:red;'>" + dtKG02.Rows[i]["Name"] + " (Cancelled)</Td>");
                        }
                        else
                        {
                            sb.Append("<Td align='left'>" + dtKG02.Rows[i]["Name"] + "</Td>");
                        }

                        sb.Append("<Td align='left'>" + dtKG02.Rows[i]["std"] + "</Td>");
                        sb.Append("<Td align='right'>" + dtKG02.Rows[i]["Addmission Fee"] + "</Td>");
                        sb.Append("<Td align='right'>" + dtKG02.Rows[i]["Term Fee I"] + "</Td>");
                        sb.Append("<Td align='right'>" + dtKG02.Rows[i]["Term Fee II"] + "</Td>");
                        sb.Append("<Td align='right'>" + dtKG02.Rows[i]["Tuition Fees"] + "</Td>");
                        sb.Append("<Td align='right'>" + dtKG02.Rows[i]["Total"] + "</Td>");
                        // sb.Append("</TR>");
                        count++;

                        a1 += Convert.ToDecimal(Convert.ToString(dtKG02.Rows[i]["Addmission Fee"]) == "" ? "0.00" : dtKG02.Rows[i]["Addmission Fee"]);
                        b1 += Convert.ToDecimal(Convert.ToString(dtKG02.Rows[i]["Term Fee I"]) == "" ? "0.00" : dtKG02.Rows[i]["Term Fee I"]);
                        c1 += Convert.ToDecimal(Convert.ToString(dtKG02.Rows[i]["Term Fee II"]) == "" ? "0.00" : dtKG02.Rows[i]["Term Fee II"]);
                        d1 += Convert.ToDecimal(Convert.ToString(dtKG02.Rows[i]["Tuition Fees"]) == "" ? "0.00" : dtKG02.Rows[i]["Tuition Fees"]);
                        Total2 += Convert.ToDecimal(Convert.ToString(dtKG02.Rows[i]["Total"]) == "" ? "0.00" : dtKG02.Rows[i]["Total"]);

                        sb.Append("</TR>");
                    }
                    sb.Append("<TR>");
                    sb.Append("<Td style='text-align:center;font-weight:bold;' colspan='4'>Total&emsp;&emsp;</Td>");
                    sb.Append("<Td style='text-align:right;font-weight:bold;' colspan='1'>&emsp;&emsp;" + a1 + "</Td>");
                    sb.Append("<Td style='text-align:right;font-weight:bold;' colspan='1'>&emsp;&emsp;" + b1 + "</Td>");
                    sb.Append("<Td style='text-align:right;font-weight:bold;' colspan='1'>&emsp;&emsp;" + c1 + "</Td>");
                    sb.Append("<Td style='text-align:right;font-weight:bold;' colspan='1'>&emsp;&emsp;" + d1 + "</Td>");
                    sb.Append("<Td style='text-align:right;font-weight:bold;' colspan='1'>&emsp;&emsp;" + Total2 + "</Td>");
                    sb.Append("</TR>");
                }
                sb.Append("</Table>");
                sb.Append("</font>");
            }
            sb.Append("<br/><br/>");
            if (dtKG03 != null)
            {
                Int32 columncount = dtKG03.Columns.Count - MinusColumn;
                sb.Append("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:11.0pt; font-family:Calibri; background:white; margin:0px auto;width:900px;'> <TR>");
                if (dtKG03.Rows.Count <= 65536)
                {
                    int count = 1;
                    // sb.Append("<TD colspan='" + (dt2.Columns.Count + 1) + "'>");


                    sb.Append("</td></TR><tr><td colspan='9'  align='center'><b>" + dtKG03.Rows[0]["Batch_code"] + "</b></td></tr><TR>");

                    sb.Append("<Td style='border:1px solid black;text-align:left; '><b>Sr No</b></td>");
                    sb.Append("<Td style='border:1px solid black;text-align:left; '><b>Name</b></td>");
                    sb.Append("<Td style='border:1px solid black;text-align:left; '><b>Standard</b></td>");
                    sb.Append("<Td style='border:1px solid black;text-align:left; '><b>Receipt No</b></td>");
                    sb.Append("<Td style='border:1px solid black;text-align:right; '><b>Admission Fee</b></td>");
                    sb.Append("<Td style='border:1px solid black;text-align:right; '><b>Term-I</b></td>");
                    sb.Append("<Td style='border:1px solid black;text-align:right; '><b>Term-II</b></td>");
                    sb.Append("<Td style='border:1px solid black;text-align:right; '><b>Tuition Fee</b></td>");
                    sb.Append("<Td style='border:1px solid black;text-align:right; '><b>Total</b></td>");
                    
                    sb.Append("</TR>");


                    for (int i = 0; i < dtKG03.Rows.Count; i++)
                    {
                        if (Convert.ToString(dtKG03.Rows[i]["iscancelled"]).ToLower() == "true")
                        {
                            sb.Append("<TR style='color:red;'>");
                        }
                        else
                        {
                            sb.Append("<TR>");
                        }
                        sb.Append("<TR>");
                        sb.Append("<Td align='left'>" + count + "</Td>");
                        if (Convert.ToString(dtKG03.Rows[i]["iscancelled"]).ToLower() == "true")
                        {
                            sb.Append("<Td align='left' style='color:red;'>" + dtKG03.Rows[i]["Name"] + " (Cancelled)</Td>");
                        }
                        else
                        {
                            sb.Append("<Td align='left'>" + dtKG03.Rows[i]["Name"] + "</Td>");
                        }

                        sb.Append("<Td align='left'>" + dtKG03.Rows[i]["std"] + "</Td>");
                        sb.Append("<Td align='right'>" + dtKG03.Rows[i]["Addmission Fee"] + "</Td>");
                        sb.Append("<Td align='right'>" + dtKG03.Rows[i]["Term Fee I"] + "</Td>");
                        sb.Append("<Td align='right'>" + dtKG03.Rows[i]["Term Fee II"] + "</Td>");
                        sb.Append("<Td align='right'>" + dtKG03.Rows[i]["Tuition Fees"] + "</Td>");
                        sb.Append("<Td align='right'>" + dtKG03.Rows[i]["Total"] + "</Td>");
                        // sb.Append("</TR>");
                        count++;

                        a3 += Convert.ToDecimal(Convert.ToString(dtKG03.Rows[i]["Addmission Fee"]) == "" ? "0.00" : dtKG03.Rows[i]["Addmission Fee"]);
                        b3 += Convert.ToDecimal(Convert.ToString(dtKG03.Rows[i]["Term Fee I"]) == "" ? "0.00" : dtKG03.Rows[i]["Term Fee I"]);
                        c3 += Convert.ToDecimal(Convert.ToString(dtKG03.Rows[i]["Term Fee II"]) == "" ? "0.00" : dtKG03.Rows[i]["Term Fee II"]);
                        d3 += Convert.ToDecimal(Convert.ToString(dtKG03.Rows[i]["Tuition Fees"]) == "" ? "0.00" : dtKG03.Rows[i]["Tuition Fees"]);
                        Total4 += Convert.ToDecimal(Convert.ToString(dtKG03.Rows[i]["Total"]) == "" ? "0.00" : dtKG03.Rows[i]["Total"]);

                        sb.Append("</TR>");
                    }
                    sb.Append("<TR>");
                    sb.Append("<Td style='text-align:center;font-weight:bold;' colspan='4'>Total&emsp;&emsp;</Td>");
                    sb.Append("<Td style='text-align:right;font-weight:bold;' colspan='1'>&emsp;&emsp;" + a3 + "</Td>");
                    sb.Append("<Td style='text-align:right;font-weight:bold;' colspan='1'>&emsp;&emsp;" + b3 + "</Td>");
                    sb.Append("<Td style='text-align:right;font-weight:bold;' colspan='1'>&emsp;&emsp;" + c3 + "</Td>");
                    sb.Append("<Td style='text-align:right;font-weight:bold;' colspan='1'>&emsp;&emsp;" + d3 + "</Td>");
                    sb.Append("<Td style='text-align:right;font-weight:bold;' colspan='1'>&emsp;&emsp;" + Total4 + "</Td>");
                    sb.Append("</TR>");
                }
                sb.Append("</Table>");
                sb.Append("</font>");
            }
            decimal alltotal = Total + Total2 + Total3 + Total4;
            decimal aAll = 0, bAll = 0, cAll = 0, dAll;
            aAll = a + a1 + a2 + a3;
            bAll = b + b1 + b2 + b3;
            cAll = c + c1 + c2 + c3;
            dAll = d + d1 + d2 + d3;
            sb.Append("<br/><br/>");
            sb.Append("<table  border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:11.0pt; font-family:Calibri; background:white; margin:0px auto;width:900px;'>");
            sb.Append("<tr><td colspan='10' align='center'><b>TOTAL</b></td></tr>");
            sb.Append("<TR>");
            sb.Append("<Td style='text-align:center;font-weight:bold;' colspan='2'>Admission Fee&emsp;&emsp;" + aAll + "</Td>");
            sb.Append("<Td style='text-align:center;font-weight:bold;' colspan='2'>Term-I&emsp;&emsp;" + bAll + "</Td>");
            sb.Append("<Td style='text-align:center;font-weight:bold;' colspan='2'>Term-II&emsp;&emsp;" + cAll + "</Td>");
            sb.Append("<Td style='text-align:center;font-weight:bold;' colspan='2'>Tuition Fee&emsp;&emsp;" + dAll + "</Td>");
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
        Reports_KGENGLISHREPORT dr = new Reports_KGENGLISHREPORT();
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
            DataTable dtKGReport001 = (DataTable)HttpContext.Current.Session["dtKG01"];
            DataTable dtKGREPORT002 = (DataTable)HttpContext.Current.Session["dtKG02"];
            DataTable dtKGreport03 = (DataTable)HttpContext.Current.Session["dtKG03"];
            DataTable dtKGReport04 = (DataTable)HttpContext.Current.Session["dtKG04"];

            if (HttpContext.Current.Session["UserName"] == null)
            {

                HttpContext.Current.Response.Redirect("~/frmlogin.aspx", false);

                return;
            }
            else
            {
                dr.createhtmlDailyCollection1(dtKGReport001, dtKGREPORT002, dtKGreport03, dtKGReport04, "KGReport", "KG Report", 0);
            }
        }
        catch (Exception)
        {
            throw;
        }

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
        DataTable dtKGREPORT002 = new DataTable();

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

            string selectstatement = string.Format(@"select max(ReceiptNo) as 'Receipt No',max(convert(varchar,applicant_type))applicant_type, max(RollNo)'Roll No',max(Name)'Name', 
max(Year)'Year', max(Date)'Date',max(Batch_Code)Batch_Code, max(Std)'Std',max(class_Name)'class_Name', max(Division)'Division',max(Acadmic_Year)Acadmic_Year,
 max(FeeType)'Fee Type', sum(Noofmonth)'No of month',sum(TermFeeI)'Term Fee I', sum(TermFeeII)'Term Fee II',
sum(AddmissionFee)'Addmission Fee', sum(TuitionFees)'Tuition Fees',sum(Total)  'Total', cast(min(cast(iscancelled as int))as bit) iscancelled from
(
select max(receipt_no) 'ReceiptNo',max(convert(varchar,a.applicant_type))applicant_type,max(a.roll_number) 'RollNo',(max(surname) +' '+max(name)+ '' +max(father_name)) as 'Name',
max(acadmicyear) 'Year',max(convert(varchar,a.admission_date,101)) 'Date',max(a.Batch_Code)Batch_Code,max(d.class_Name)+'/'+max(a.Division) 'Std',
max(a.class_Name)class_Name, max(a.Division)Division,
max(a.Acadmic_Year)Acadmic_Year, 'ADMISSION' 'FeeType',sum(a.No_Month_Fees)'Noofmonth',
sum(isnull(a.Term_Fee_I,0)) 'TermFeeI', sum(ISNULL(a.Term_Fee_II,0)) 'TermFeeII',
sum(Addmission_Fee) as 'AddmissionFee',sum(a.NO_Month_Fees* b.month_fee) as 'TuitionFees',
sum((a.Term_Fee_I +a.Term_Fee_II+Addmission_Fee+a.NO_Month_Fees* b.month_fee))  'Total',cast(min(cast(a.iscancelled as int))as bit) iscancelled 
from tbladmissionfeemaster a,tblbatchmaster b, tblcompanymaster c ,tblclassmaster d 
where a.Acadmic_Year = c.CompanyCode and a.acadmic_year=b.acadmic_year and a.acadmic_year=d.acadmic_year and a.batch_code=b.batchcode and b.BatchCode=d.BatchCode and
  a.class_name=d.class_name and batch_for=a.class_name and  a.Division=d.division   and a.acadmic_year={1}  and fee_paid!=0.00
 {2} group by applicant_type
union all
select min(a.receipt_no) 'Receipt No',max(convert(varchar,a.applicant_no))applicant_no,max(a.roll_number) 'Roll No',
max(f.surname)+' '+max(f.name)+' '+max(f.father_name) as 'Name' ,max(acadmicyear) 'Year',max(convert(varchar,a.Created_On,101)) 'Date',
max(a.Batch_Code)Batch_Code,max(e.class_Name)+'/'+max(a.Division) 'Std',max(a.class_id) class_Name,max(a.Division)Division,max(a.Acadmic_Year)Acadmic_Year,
case when max(Fee_Type)=5 then 'UNIFORM'  when max(Fee_Type)=3 then 'COMPUTER'when max(Fee_Type)=6 then 'BOOK' when max(Fee_Type)=7 then 'ADDITIONAL' 
when max(Fee_Type)=8 then 'Transfer' when max(Fee_Type)=9 then 'FEE'  when max(Fee_Type)=10 then 'DANCE' when max(Fee_Type)=11 then 'BUS' 
when max(Fee_Type)=14 then 'OTHER' when max(Fee_Type)=16 then 'LIBRARY FINE' when max(Fee_Type)=88 then 'BATCH TRANSFER FEE' END 'Fee Type',sum(a.No_Month_Fees)  'No of month',
'0' 'Term Fee I', '0' 'Term Fee II', max(f.Addmission_Fee) 'Addmission Fee',
'0' 'Tuition Fees',max(f.Addmission_Fee) 'Total'   , cast(min(cast(f.iscancelled as int))as bit) iscancelled
from tblfeemaster a,tblstudentmaster b, tblbatchmaster c,tblcompanymaster d,tblclassmaster e, tbladmissionfeemaster f
where a.applicant_no = b.Student_Code  and isnull(a.isbounced,0)!=1 and convert(varchar,a.batch_code)=convert(varchar,c.batchcode) 
and a.acadmic_year=f.acadmic_year  and convert(varchar,a.applicant_no) = f.applicant_type
and batch_for=a.class_id and e.class_name=a.class_Id and a.division=e.division and a.acadmic_year=e.acadmic_year and a.Acadmic_Year=d.CompanyCode and a.acadmic_year=c.acadmic_year
and a.class_id=e.class_name  and a.acadmic_year={1} and isnull(Receipt_Amount,0)!=0 and a.installmentfee!=0 
{0}  group by applicant_no 
union all
select max(a.receipt_no) 'Receipt No',max(convert(varchar,a.applicant_no))applicant_no,max(a.roll_number) 'Roll No',
max(f.surname)+' '+max(f.name)+' '+max(f.father_name) as 'Name' ,max(acadmicyear) 'Year',max(convert(varchar,a.Created_On,101)) 'Date',
max(a.Batch_Code)Batch_Code,max(e.class_Name)+'/'+max(a.Division) 'Std',max(a.class_id) class_Name,max(a.Division)Division,max(a.Acadmic_Year)Acadmic_Year,
case when max(Fee_Type)=5 then 'UNIFORM'  when max(Fee_Type)=3 then 'COMPUTER'when max(Fee_Type)=6 then 'BOOK' when max(Fee_Type)=7 then 'ADDITIONAL' 
when max(Fee_Type)=8 then 'Transfer' when max(Fee_Type)=9 then 'FEE'  when max(Fee_Type)=10 then 'DANCE' when max(Fee_Type)=11 then 'BUS' 
when max(Fee_Type)=14 then 'OTHER' when max(Fee_Type)=16 then 'LIBRARY FINE' when max(Fee_Type)=88 then 'BATCH TRANSFER FEE' END 'Fee Type',sum(a.No_Month_Fees)  'No of month',
sum(isnull(a.Term_Fee_I,0)) 'Term Fee I', sum(ISNULL(a.Term_Fee_II,0)) 'Term Fee II', '0' 'Addmission Fee',
sum((a.No_month_fees*a.month_fee))'Tuition Fees',sum((a.Term_Fee_II+a.Term_Fee_I+a.No_month_fees*a.month_fee))'Total' , cast(min(cast(f.iscancelled as int))as bit) iscancelled
from tblfeemaster a,tblstudentmaster b, tblbatchmaster c,tblcompanymaster d,tblclassmaster e, tbladmissionfeemaster f
where a.applicant_no = b.Student_Code  and isnull(a.isbounced,0)!=1 and convert(varchar,a.batch_code)=convert(varchar,c.batchcode)
 and a.acadmic_year=f.acadmic_year and convert(varchar,applicant_no)=applicant_type
and batch_for=a.class_id and e.class_name=a.class_Id and a.division=e.division and a.acadmic_year=e.acadmic_year and a.Acadmic_Year=d.CompanyCode and a.acadmic_year=c.acadmic_year
and a.class_id=e.class_name and (a.Term_Fee_II+a.Term_Fee_I+a.No_month_fees*a.month_fee)!=0   and a.acadmic_year={1} and isnull(Receipt_Amount,0)!=0 
{0}  group by applicant_no )  a  group by applicant_type  order by class_Name,Division ", condition, Convert.ToInt32(HttpContext.Current.Session["Year"]), condition1);
            decimal a = 0, b = 0, c = 0,d = 0,e = 0;


            dtKGREPORT002 = op.GetTable4Command(selectstatement);

            if (dtKGREPORT002.Rows.Count > 0)
            {
                dtKGREPORT002.Columns.AddRange(new DataColumn[]{
                    new DataColumn("Month"),
                    });
                DataRow row1 = dtKGREPORT002.NewRow();
                foreach (DataRow dr in dtKGREPORT002.Rows)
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
                        string previousmonth = op.ExecuteScalar4Command(string.Format(@"select isnull(No_Month_Fees,0) from tbladmissionfeemaster where applicant_type='{0}' and acadmic_year={1}", Convert.ToInt32(dr["student code"]), Convert.ToInt32(HttpContext.Current.Session["Year"])));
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

                data1 = dtKGREPORT002.DefaultView.ToTable(true, "Name", "Std", "Date", "Roll No", "Receipt No", "Addmission Fee", "Term Fee I", "Term Fee II", "Tuition Fees", "Total", "Batch_Code", "iscancelled");
                HttpContext.Current.Session["dtKG02"] = null;
                HttpContext.Current.Session["dtKG02"] = data1;

                decimal totalAmount = 0;
                BusinessEntities bussiness = null;

                foreach (DataRow row in dtKGREPORT002.Rows)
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
                    //bussiness.PaidFee = Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);
                    //totalAmount += Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);
                    bussiness.Name = Convert.ToString(row["Name"]).ToUpper();
                    bussiness.StudentCode = Convert.ToString(row["Addmission Fee"]).ToUpper();
                    bussiness.Remarks = Convert.ToString(row["Term Fee I"]);
                    bussiness.institute = Convert.ToString(row["Term Fee II"]);
                    bussiness.TutionFee = Convert.ToInt32(row["Tuition Fees"]);
                    bussiness.Address = Convert.ToString(row["Total"]);
                    bussiness.BranchName = Convert.ToString(row["IsCancelled"]);

                    a += Convert.ToDecimal(Convert.ToString(row["Addmission Fee"]) == "" ? "0.00" : row["Addmission Fee"]);
                    b += Convert.ToDecimal(Convert.ToString(row["Term Fee I"]) == "" ? "0.00" : row["Term Fee I"]);
                    e += Convert.ToDecimal(Convert.ToString(row["Term Fee II"]) == "" ? "0.00" : row["Term Fee II"]);
                    c += Convert.ToDecimal(Convert.ToString(row["Tuition Fees"]) == "" ? "0.00" : row["Tuition Fees"]);
                    d += Convert.ToDecimal(Convert.ToString(row["Total"]) == "" ? "0.00" : row["Total"]);
                    bussiness.Amount = a;
                    bussiness.NewAmount = b;
                    bussiness.PaidFee = e;
                    bussiness.NetFee = c;
                    bussiness.TotalFee = d;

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

                    //if (Convert.ToString(row["paymentmode"]).ToLower() == "1")
                    //    Cash += Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);

                    //else if (Convert.ToString(row["paymentmode"]).ToLower() == "3")
                    //    Online += Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);
                    //else if (Convert.ToString(row["paymentmode"]).ToLower() == "2")
                    //    Cheque += Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);

                    //// bussiness.ChequeNo = Convert.ToInt32(row["Cheque_DD_No"]);
                    //bussiness.NewAmount = Cash;
                    //bussiness.NEWAmount = Cheque;
                    //bussiness.GrandBus = Online;
                    //bussiness.Address = terms;
                    //bussiness.Mother_Office_Address = Convert.ToString(row["Month"] == DBNull.Value ? "" : row["Month"]);
                    //bussiness.Destination = admin_type;
                    //bussiness.TotalFee = totalAmount;
                    //bussiness.Source = Convert.ToString(row["payment"]);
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
        DataTable dtKGReport04 = new DataTable();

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

            string selectstatement = string.Format(@"select max(ReceiptNo) as 'Receipt No',max(convert(varchar,applicant_type))applicant_type, max(RollNo)'Roll No',max(Name)'Name', 
max(Year)'Year', max(Date)'Date',max(Batch_Code)Batch_Code, max(Std)'Std',max(class_Name)'class_Name', max(Division)'Division',max(Acadmic_Year)Acadmic_Year,
 max(FeeType)'Fee Type', sum(Noofmonth)'No of month',sum(TermFeeI)'Term Fee I', sum(TermFeeII)'Term Fee II',
sum(AddmissionFee)'Addmission Fee', sum(TuitionFees)'Tuition Fees',sum(Total)  'Total', cast(min(cast(iscancelled as int))as bit) iscancelled from
(
select max(receipt_no) 'ReceiptNo',max(convert(varchar,a.applicant_type))applicant_type,max(a.roll_number) 'RollNo',(max(surname) +' '+max(name)+ '' +max(father_name)) as 'Name',
max(acadmicyear) 'Year',max(convert(varchar,a.admission_date,101)) 'Date',max(a.Batch_Code)Batch_Code,max(d.class_Name)+'/'+max(a.Division) 'Std',
max(a.class_Name)class_Name, max(a.Division)Division,
max(a.Acadmic_Year)Acadmic_Year, 'ADMISSION' 'FeeType',sum(a.No_Month_Fees)'Noofmonth',
sum(isnull(a.Term_Fee_I,0)) 'TermFeeI', sum(ISNULL(a.Term_Fee_II,0)) 'TermFeeII',
sum(Addmission_Fee) as 'AddmissionFee',sum(a.NO_Month_Fees* b.month_fee) as 'TuitionFees',
sum((a.Term_Fee_I +a.Term_Fee_II+Addmission_Fee+a.NO_Month_Fees* b.month_fee))  'Total',cast(min(cast(a.iscancelled as int))as bit) iscancelled 
from tbladmissionfeemaster a,tblbatchmaster b, tblcompanymaster c ,tblclassmaster d 
where a.Acadmic_Year = c.CompanyCode and a.acadmic_year=b.acadmic_year and a.acadmic_year=d.acadmic_year and a.batch_code=b.batchcode and b.BatchCode=d.BatchCode and
  a.class_name=d.class_name and batch_for=a.class_name and  a.Division=d.division   and a.acadmic_year={1}  and fee_paid!=0.00
 {2} group by applicant_type
union all
select min(a.receipt_no) 'Receipt No',max(convert(varchar,a.applicant_no))applicant_no,max(a.roll_number) 'Roll No',
max(f.surname)+' '+max(f.name)+' '+max(f.father_name) as 'Name' ,max(acadmicyear) 'Year',max(convert(varchar,a.Created_On,101)) 'Date',
max(a.Batch_Code)Batch_Code,max(e.class_Name)+'/'+max(a.Division) 'Std',max(a.class_id) class_Name,max(a.Division)Division,max(a.Acadmic_Year)Acadmic_Year,
case when max(Fee_Type)=5 then 'UNIFORM'  when max(Fee_Type)=3 then 'COMPUTER'when max(Fee_Type)=6 then 'BOOK' when max(Fee_Type)=7 then 'ADDITIONAL' 
when max(Fee_Type)=8 then 'Transfer' when max(Fee_Type)=9 then 'FEE'  when max(Fee_Type)=10 then 'DANCE' when max(Fee_Type)=11 then 'BUS' 
when max(Fee_Type)=14 then 'OTHER' when max(Fee_Type)=16 then 'LIBRARY FINE' when max(Fee_Type)=88 then 'BATCH TRANSFER FEE' END 'Fee Type',sum(a.No_Month_Fees)  'No of month',
'0' 'Term Fee I', '0' 'Term Fee II', max(f.Addmission_Fee) 'Addmission Fee',
'0' 'Tuition Fees',max(f.Addmission_Fee) 'Total'   , cast(min(cast(f.iscancelled as int))as bit) iscancelled
from tblfeemaster a,tblstudentmaster b, tblbatchmaster c,tblcompanymaster d,tblclassmaster e, tbladmissionfeemaster f
where a.applicant_no = b.Student_Code  and isnull(a.isbounced,0)!=1 and convert(varchar,a.batch_code)=convert(varchar,c.batchcode) 
and a.acadmic_year=f.acadmic_year  and convert(varchar,a.applicant_no) = f.applicant_type
and batch_for=a.class_id and e.class_name=a.class_Id and a.division=e.division and a.acadmic_year=e.acadmic_year and a.Acadmic_Year=d.CompanyCode and a.acadmic_year=c.acadmic_year
and a.class_id=e.class_name  and a.acadmic_year={1} and isnull(Receipt_Amount,0)!=0 and a.installmentfee!=0 
{0}  group by applicant_no 
union all
select max(a.receipt_no) 'Receipt No',max(convert(varchar,a.applicant_no))applicant_no,max(a.roll_number) 'Roll No',
max(f.surname)+' '+max(f.name)+' '+max(f.father_name) as 'Name' ,max(acadmicyear) 'Year',max(convert(varchar,a.Created_On,101)) 'Date',
max(a.Batch_Code)Batch_Code,max(e.class_Name)+'/'+max(a.Division) 'Std',max(a.class_id) class_Name,max(a.Division)Division,max(a.Acadmic_Year)Acadmic_Year,
case when max(Fee_Type)=5 then 'UNIFORM'  when max(Fee_Type)=3 then 'COMPUTER'when max(Fee_Type)=6 then 'BOOK' when max(Fee_Type)=7 then 'ADDITIONAL' 
when max(Fee_Type)=8 then 'Transfer' when max(Fee_Type)=9 then 'FEE'  when max(Fee_Type)=10 then 'DANCE' when max(Fee_Type)=11 then 'BUS' 
when max(Fee_Type)=14 then 'OTHER' when max(Fee_Type)=16 then 'LIBRARY FINE' when max(Fee_Type)=88 then 'BATCH TRANSFER FEE' END 'Fee Type',sum(a.No_Month_Fees)  'No of month',
sum(isnull(a.Term_Fee_I,0)) 'Term Fee I', sum(ISNULL(a.Term_Fee_II,0)) 'Term Fee II', '0' 'Addmission Fee',
sum((a.No_month_fees*a.month_fee))'Tuition Fees',sum((a.Term_Fee_II+a.Term_Fee_I+a.No_month_fees*a.month_fee))'Total' , cast(min(cast(f.iscancelled as int))as bit) iscancelled
from tblfeemaster a,tblstudentmaster b, tblbatchmaster c,tblcompanymaster d,tblclassmaster e, tbladmissionfeemaster f
where a.applicant_no = b.Student_Code  and isnull(a.isbounced,0)!=1 and convert(varchar,a.batch_code)=convert(varchar,c.batchcode)
 and a.acadmic_year=f.acadmic_year and convert(varchar,applicant_no)=applicant_type
and batch_for=a.class_id and e.class_name=a.class_Id and a.division=e.division and a.acadmic_year=e.acadmic_year and a.Acadmic_Year=d.CompanyCode and a.acadmic_year=c.acadmic_year
and a.class_id=e.class_name and (a.Term_Fee_II+a.Term_Fee_I+a.No_month_fees*a.month_fee)!=0   and a.acadmic_year={1} and isnull(Receipt_Amount,0)!=0 
{0}  group by applicant_no )  a  group by applicant_type  order by class_Name,Division ", condition, Convert.ToInt32(HttpContext.Current.Session["Year"]), condition1);
            decimal a = 0,b = 0, c = 0,d = 0,e = 0;


            dtKGReport04 = op.GetTable4Command(selectstatement);

            if (dtKGReport04.Rows.Count > 0)
            {
                dtKGReport04.Columns.AddRange(new DataColumn[]{
                    new DataColumn("Month"),
                    });
                DataRow row1 = dtKGReport04.NewRow();
                foreach (DataRow dr in dtKGReport04.Rows)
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
                        string previousmonth = op.ExecuteScalar4Command(string.Format(@"select isnull(No_Month_Fees,0) from tbladmissionfeemaster where applicant_type='{0}' and acadmic_year={1}", Convert.ToInt32(dr["student code"]), Convert.ToInt32(HttpContext.Current.Session["Year"])));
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
                data1 = dtKGReport04.DefaultView.ToTable(true, "Name", "Std", "Date", "Roll No", "Receipt No", "Addmission Fee", "Term Fee I", "Term Fee II", "Tuition Fees", "Total", "Batch_Code", "iscancelled");
                HttpContext.Current.Session["dtKG04"] = null;
                HttpContext.Current.Session["dtKG04"] = data1;

                decimal totalAmount = 0;
                BusinessEntities bussiness = null;

                foreach (DataRow row in dtKGReport04.Rows)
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
                    //bussiness.PaidFee = Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);
                    //totalAmount += Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);
                    bussiness.Name = Convert.ToString(row["Name"]).ToUpper();
                    bussiness.StudentCode = Convert.ToString(row["Addmission Fee"]).ToUpper();
                    bussiness.Remarks = Convert.ToString(row["Term Fee I"]);
                    bussiness.institute = Convert.ToString(row["Term Fee II"]);
                    bussiness.BranchName = Convert.ToString(row["IsCancelled"]);

                    bussiness.TutionFee = Convert.ToInt32(row["Tuition Fees"]);
                    bussiness.Address = Convert.ToString(row["Total"]);
                    a += Convert.ToDecimal(Convert.ToString(row["Addmission Fee"]) == "" ? "0.00" : row["Addmission Fee"]);
                    b += Convert.ToDecimal(Convert.ToString(row["Term Fee I"]) == "" ? "0.00" : row["Term Fee I"]);
                    e += Convert.ToDecimal(Convert.ToString(row["Term Fee II"]) == "" ? "0.00" : row["Term Fee II"]);
                    c += Convert.ToDecimal(Convert.ToString(row["Tuition Fees"]) == "" ? "0.00" : row["Tuition Fees"]);
                    d += Convert.ToDecimal(Convert.ToString(row["Total"]) == "" ? "0.00" : row["Total"]);
                    bussiness.Amount = a;
                    bussiness.NewAmount = b;
                    bussiness.PaidFee = e;
                    bussiness.NetFee = c;
                    bussiness.TotalFee = d;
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

                    //if (Convert.ToString(row["paymentmode"]).ToLower() == "1")
                    //    Cash += Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);

                    //else if (Convert.ToString(row["paymentmode"]).ToLower() == "3")
                    //    Online += Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);
                    //else if (Convert.ToString(row["paymentmode"]).ToLower() == "2")
                    //    Cheque += Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);

                    //// bussiness.ChequeNo = Convert.ToInt32(row["Cheque_DD_No"]);
                    //bussiness.NewAmount = Cash;
                    //bussiness.NEWAmount = Cheque;
                    //bussiness.GrandBus = Online;
                    //bussiness.Address = terms;
                    //bussiness.Mother_Office_Address = Convert.ToString(row["Month"] == DBNull.Value ? "" : row["Month"]);
                    //bussiness.Destination = admin_type;
                    //bussiness.TotalFee = totalAmount;
                    //bussiness.Source = Convert.ToString(row["payment"]);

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
        DataTable dtKGreport03 = new DataTable();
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

            string selectstatement = string.Format(@"select max(ReceiptNo) as 'Receipt No',max(convert(varchar,applicant_type))applicant_type, max(RollNo)'Roll No',max(Name)'Name', 
max(Year)'Year', max(Date)'Date',max(Batch_Code)Batch_Code, max(Std)'Std',max(class_Name)'class_Name', max(Division)'Division',max(Acadmic_Year)Acadmic_Year,
 max(FeeType)'Fee Type', sum(Noofmonth)'No of month',sum(TermFeeI)'Term Fee I', sum(TermFeeII)'Term Fee II',
sum(AddmissionFee)'Addmission Fee', sum(TuitionFees)'Tuition Fees',sum(Total)  'Total', cast(min(cast(iscancelled as int))as bit) iscancelled from
(
select max(receipt_no) 'ReceiptNo',max(convert(varchar,a.applicant_type))applicant_type,max(a.roll_number) 'RollNo',(max(surname) +' '+max(name)+ '' +max(father_name)) as 'Name',
max(acadmicyear) 'Year',max(convert(varchar,a.admission_date,101)) 'Date',max(a.Batch_Code)Batch_Code,max(d.class_Name)+'/'+max(a.Division) 'Std',
max(a.class_Name)class_Name, max(a.Division)Division,
max(a.Acadmic_Year)Acadmic_Year, 'ADMISSION' 'FeeType',sum(a.No_Month_Fees)'Noofmonth',
sum(isnull(a.Term_Fee_I,0)) 'TermFeeI', sum(ISNULL(a.Term_Fee_II,0)) 'TermFeeII',
sum(Addmission_Fee) as 'AddmissionFee',sum(a.NO_Month_Fees* b.month_fee) as 'TuitionFees',
sum((a.Term_Fee_I +a.Term_Fee_II+Addmission_Fee+a.NO_Month_Fees* b.month_fee))  'Total',cast(min(cast(a.iscancelled as int))as bit) iscancelled 
from tbladmissionfeemaster a,tblbatchmaster b, tblcompanymaster c ,tblclassmaster d 
where a.Acadmic_Year = c.CompanyCode and a.acadmic_year=b.acadmic_year and a.acadmic_year=d.acadmic_year and a.batch_code=b.batchcode and b.BatchCode=d.BatchCode and
  a.class_name=d.class_name and batch_for=a.class_name and  a.Division=d.division   and a.acadmic_year={1}  and fee_paid!=0.00
 {2} group by applicant_type
union all
select min(a.receipt_no) 'Receipt No',max(convert(varchar,a.applicant_no))applicant_no,max(a.roll_number) 'Roll No',
max(f.surname)+' '+max(f.name)+' '+max(f.father_name) as 'Name' ,max(acadmicyear) 'Year',max(convert(varchar,a.Created_On,101)) 'Date',
max(a.Batch_Code)Batch_Code,max(e.class_Name)+'/'+max(a.Division) 'Std',max(a.class_id) class_Name,max(a.Division)Division,max(a.Acadmic_Year)Acadmic_Year,
case when max(Fee_Type)=5 then 'UNIFORM'  when max(Fee_Type)=3 then 'COMPUTER'when max(Fee_Type)=6 then 'BOOK' when max(Fee_Type)=7 then 'ADDITIONAL' 
when max(Fee_Type)=8 then 'Transfer' when max(Fee_Type)=9 then 'FEE'  when max(Fee_Type)=10 then 'DANCE' when max(Fee_Type)=11 then 'BUS' 
when max(Fee_Type)=14 then 'OTHER' when max(Fee_Type)=16 then 'LIBRARY FINE' when max(Fee_Type)=88 then 'BATCH TRANSFER FEE' END 'Fee Type',sum(a.No_Month_Fees)  'No of month',
'0' 'Term Fee I', '0' 'Term Fee II', max(f.Addmission_Fee) 'Addmission Fee',
'0' 'Tuition Fees',max(f.Addmission_Fee) 'Total'   , cast(min(cast(f.iscancelled as int))as bit) iscancelled
from tblfeemaster a,tblstudentmaster b, tblbatchmaster c,tblcompanymaster d,tblclassmaster e, tbladmissionfeemaster f
where a.applicant_no = b.Student_Code  and isnull(a.isbounced,0)!=1 and convert(varchar,a.batch_code)=convert(varchar,c.batchcode) 
and a.acadmic_year=f.acadmic_year  and convert(varchar,a.applicant_no) = f.applicant_type
and batch_for=a.class_id and e.class_name=a.class_Id and a.division=e.division and a.acadmic_year=e.acadmic_year and a.Acadmic_Year=d.CompanyCode and a.acadmic_year=c.acadmic_year
and a.class_id=e.class_name  and a.acadmic_year={1} and isnull(Receipt_Amount,0)!=0 and a.installmentfee!=0 
{0}  group by applicant_no 
union all
select max(a.receipt_no) 'Receipt No',max(convert(varchar,a.applicant_no))applicant_no,max(a.roll_number) 'Roll No',
max(f.surname)+' '+max(f.name)+' '+max(f.father_name) as 'Name' ,max(acadmicyear) 'Year',max(convert(varchar,a.Created_On,101)) 'Date',
max(a.Batch_Code)Batch_Code,max(e.class_Name)+'/'+max(a.Division) 'Std',max(a.class_id) class_Name,max(a.Division)Division,max(a.Acadmic_Year)Acadmic_Year,
case when max(Fee_Type)=5 then 'UNIFORM'  when max(Fee_Type)=3 then 'COMPUTER'when max(Fee_Type)=6 then 'BOOK' when max(Fee_Type)=7 then 'ADDITIONAL' 
when max(Fee_Type)=8 then 'Transfer' when max(Fee_Type)=9 then 'FEE'  when max(Fee_Type)=10 then 'DANCE' when max(Fee_Type)=11 then 'BUS' 
when max(Fee_Type)=14 then 'OTHER' when max(Fee_Type)=16 then 'LIBRARY FINE' when max(Fee_Type)=88 then 'BATCH TRANSFER FEE' END 'Fee Type',sum(a.No_Month_Fees)  'No of month',
sum(isnull(a.Term_Fee_I,0)) 'Term Fee I', sum(ISNULL(a.Term_Fee_II,0)) 'Term Fee II', '0' 'Addmission Fee',
sum((a.No_month_fees*a.month_fee))'Tuition Fees',sum((a.Term_Fee_II+a.Term_Fee_I+a.No_month_fees*a.month_fee))'Total' , cast(min(cast(f.iscancelled as int))as bit) iscancelled
from tblfeemaster a,tblstudentmaster b, tblbatchmaster c,tblcompanymaster d,tblclassmaster e, tbladmissionfeemaster f
where a.applicant_no = b.Student_Code  and isnull(a.isbounced,0)!=1 and convert(varchar,a.batch_code)=convert(varchar,c.batchcode)
 and a.acadmic_year=f.acadmic_year and convert(varchar,applicant_no)=applicant_type
and batch_for=a.class_id and e.class_name=a.class_Id and a.division=e.division and a.acadmic_year=e.acadmic_year and a.Acadmic_Year=d.CompanyCode and a.acadmic_year=c.acadmic_year
and a.class_id=e.class_name and (a.Term_Fee_II+a.Term_Fee_I+a.No_month_fees*a.month_fee)!=0   and a.acadmic_year={1} and isnull(Receipt_Amount,0)!=0 
{0}  group by applicant_no )  a  group by applicant_type  order by class_Name,Division ", condition, Convert.ToInt32(HttpContext.Current.Session["Year"]), condition1);
            decimal a = 0, b = 0, c = 0,d = 0,e = 0;


            dtKGreport03 = op.GetTable4Command(selectstatement);

            if (dtKGreport03.Rows.Count > 0)
            {
                dtKGreport03.Columns.AddRange(new DataColumn[]{
                    new DataColumn("Month"),
                    });
                DataRow row1 = dtKGreport03.NewRow();

                foreach (DataRow dr in dtKGreport03.Rows)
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
                        string previousmonth = op.ExecuteScalar4Command(string.Format(@"select isnull(No_Month_Fees,0) from tbladmissionfeemaster where applicant_type='{0}' and acadmic_year={1} ", Convert.ToInt32(dr["student code"]), Convert.ToInt32(HttpContext.Current.Session["Year"])));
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
                data1 = dtKGreport03.DefaultView.ToTable(true, "Name", "Std", "Date", "Roll No", "Receipt No", "Addmission Fee", "Term Fee I", "Term Fee II", "Tuition Fees", "Total", "Batch_Code", "iscancelled");
                HttpContext.Current.Session["dtKG03"] = null;
                HttpContext.Current.Session["dtKG03"] = data1;

                decimal totalAmount = 0;
                BusinessEntities bussiness = null;

                foreach (DataRow row in dtKGreport03.Rows)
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
                    //bussiness.PaidFee = Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);
                    //totalAmount += Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);
                    bussiness.Name = Convert.ToString(row["Name"]).ToUpper();
                    bussiness.StudentCode = Convert.ToString(row["Addmission Fee"]).ToUpper();
                    bussiness.Remarks = Convert.ToString(row["Term Fee I"]);
                    bussiness.institute = Convert.ToString(row["Term Fee II"]);
                    bussiness.TutionFee = Convert.ToInt32(row["Tuition Fees"]);
                    bussiness.Address = Convert.ToString(row["Total"]);
                    bussiness.BranchName = Convert.ToString(row["IsCancelled"]);

                    a += Convert.ToDecimal(Convert.ToString(row["Addmission Fee"]) == "" ? "0.00" : row["Addmission Fee"]);
                    b += Convert.ToDecimal(Convert.ToString(row["Term Fee I"]) == "" ? "0.00" : row["Term Fee I"]);
                    e += Convert.ToDecimal(Convert.ToString(row["Term Fee II"]) == "" ? "0.00" : row["Term Fee II"]);
                    c += Convert.ToDecimal(Convert.ToString(row["Tuition Fees"]) == "" ? "0.00" : row["Tuition Fees"]);
                    d += Convert.ToDecimal(Convert.ToString(row["Total"]) == "" ? "0.00" : row["Total"]);
                    bussiness.Amount = a;
                    bussiness.NewAmount = b;
                    bussiness.PaidFee = e;
                    bussiness.NetFee = c;
                    bussiness.TotalFee = d;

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

                    //if (Convert.ToString(row["paymentmode"]).ToLower() == "1")
                    //    Cash += Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);

                    //else if (Convert.ToString(row["paymentmode"]).ToLower() == "3")
                    //    Online += Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);
                    //else if (Convert.ToString(row["paymentmode"]).ToLower() == "2")
                    //    Cheque += Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);

                    //// bussiness.ChequeNo = Convert.ToInt32(row["Cheque_DD_No"]);
                    //bussiness.NewAmount = Cash;
                    //bussiness.NEWAmount = Cheque;
                    //bussiness.GrandBus = Online;
                    //bussiness.Address = terms;
                    //// bussiness.ChequeNo = Convert.ToInt32(row["Cheque_DD_No"]);
                    //bussiness.Destination = admin_type;
                    //bussiness.TotalFee = totalAmount;
                    //bussiness.Source = Convert.ToString(row["payment"]);
                    //bussiness.Mother_Office_Address = Convert.ToString(row["Month"] == DBNull.Value ? "" : row["Month"]);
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
        DataTable dtadmission6 = new DataTable();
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



            string selectstatement = string.Format(@"select distinct receipt_no 'Receipt No',a.roll_number 'Roll No',(surname +' '+name+ '' +father_name) as 'Name',
acadmicyear 'Year',convert(varchar,a.admission_date,101) 'Date',a.Batch_Code,d.class_Name+'/'+a.Division 'Std',
a.Acadmic_Year,convert(varchar,a.idcard,0),convert(varchar,a.SchoolActivities,0),convert(varchar,a.Schoolfund,0),'ADMISSION' 'Fee Type',a.No_Month_Fees'No of month',
case when a.paymentmode=2 then 'Cheque / '+Cheque_DD_No when a.paymentmode=1 then 'Cash' 
when a.paymentmode=3 then 'Online' end 'paymentmode',a.id,isnull(a.Term_Fee_I,0) 'Term Fee I', ISNULL(a.Term_Fee_II,0) 'Term Fee II'
,Addmission_Fee as 'Addmission Fee',a.NO_Month_Fees* b.month_fee as 'Tuition Fees',(a.Term_Fee_I +a.Term_Fee_II+Addmission_Fee+a.NO_Month_Fees* b.month_fee)  'Total'
from tbladmissionfeemaster a,tblbatchmaster b, tblcompanymaster c ,tblclassmaster d 
where a.Acadmic_Year = c.CompanyCode and a.acadmic_year=b.acadmic_year and a.acadmic_year=d.acadmic_year and a.batch_code=b.batchcode and b.BatchCode=d.BatchCode and
fee_paid != '0.00' and a.class_name=d.class_name and batch_for=a.class_name and  a.Division=d.division {2} 
union all
select distinct receipt_no 'Receipt No',a.roll_number 'Roll No',
surname+' '+name+' '+father_name as 'Name' ,acadmicyear 'Year',convert(varchar,a.Created_On,101) 'Date',
a.Batch_Code,e.class_Name+'/'+a.Division 'Std',a.Acadmic_Year,''idcard,'' SchoolActivities,''Schoolfund,
case when Fee_Type=5 then 'UNIFORM'  when Fee_Type=3 then 'COMPUTER'when Fee_Type=6 then 'BOOK' when Fee_Type=7 then 'ADDITIONAL' 
when Fee_Type=8 then 'Transfer' when Fee_Type=9 then 'FEE'  when Fee_Type=10 then 'DANCE' when Fee_Type=11 then 'BUS' 
when Fee_Type=14 then 'OTHER' when Fee_Type=16 then 'LIBRARY FINE' when Fee_Type=88 then 'BATCH TRANSFER FEE' END 'Fee Type',a.No_Month_Fees  'No of month',
case when a.paymentmode=2 then 'Cheque / '+Cheque_DD_No when a.paymentmode=1 then 'Cash' when a.paymentmode=3 then 'Online' end 'paymentmode',
a.id,isnull(a.Term_Fee_I,0) 'Term Fee I', ISNULL(a.Term_Fee_II,0) 'Term Fee II' ,'0' 'Addmission Fee',
(a.No_month_fees*a.month_fee)'Tuition Fees',(Term_Fee_II+Term_Fee_I+a.No_month_fees*a.month_fee)'Total' 
from tblfeemaster a,tblstudentmaster b, tblbatchmaster c,tblcompanymaster d,tblclassmaster e
where a.applicant_no = b.Student_Code and isnull(Receipt_Amount,0)!=0 and isnull(isbounced,0)!=1 and convert(varchar,a.batch_code)=convert(varchar,c.batchcode) 
and batch_for=a.class_id and e.class_name=a.class_Id and a.division=e.division and a.acadmic_year=e.acadmic_year and a.Acadmic_Year=d.CompanyCode and a.acadmic_year=c.acadmic_year
and a.class_id=e.class_name
{0} order by  Date, receipt_no asc", condition, Convert.ToInt32(HttpContext.Current.Session["Year"]), condition1);
            decimal a = 0, b = 0, c = 0, d= 0,e= 0;


            dtadmission6 = op.GetTable4Command(selectstatement);

            if (dtadmission6.Rows.Count > 0)
            {
                dtadmission6.Columns.AddRange(new DataColumn[]{
                    new DataColumn("Month"),
                    });
                DataRow row1 = dtadmission6.NewRow();

                foreach (DataRow dr in dtadmission6.Rows)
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
                        string previousmonth = op.ExecuteScalar4Command(string.Format(@"select isnull(No_Month_Fees,0) from tbladmissionfeemaster where applicant_type='{0}' and acadmic_year={1}", Convert.ToInt32(dr["student code"]), Convert.ToInt32(HttpContext.Current.Session["Year"])));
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

                data1 = dtadmission6.DefaultView.ToTable(true, "Date", "Name", "Std", "Roll No", "Receipt No", "Addmission Fee", "Term Fee I", "Term Fee II", "Tuition Fees", "Total");
                HttpContext.Current.Session["dt4"] = data1;

                decimal totalAmount = 0;
                BusinessEntities bussiness = null;

                foreach (DataRow row in dtadmission6.Rows)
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
                    //bussiness.PaidFee = Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);
                    //totalAmount += Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);
                    bussiness.Name = Convert.ToString(row["Name"]).ToUpper();
                    bussiness.StudentCode = Convert.ToString(row["Addmission Fee"]).ToUpper();
                    bussiness.Remarks = Convert.ToString(row["Term Fee I"]);
                    bussiness.institute = Convert.ToString(row["Term Fee II"]);
                    bussiness.TutionFee = Convert.ToInt32(row["Tuition Fees"]);
                    bussiness.Address = Convert.ToString(row["Total"]);
                    a += Convert.ToDecimal(Convert.ToString(row["Addmission Fee"]) == "" ? "0.00" : row["Addmission Fee"]);
                    b += Convert.ToDecimal(Convert.ToString(row["Term Fee I"]) == "" ? "0.00" : row["Term Fee I"]);
                    e += Convert.ToDecimal(Convert.ToString(row["Term Fee II"]) == "" ? "0.00" : row["Term Fee II"]);
                    c += Convert.ToDecimal(Convert.ToString(row["Tuition Fees"]) == "" ? "0.00" : row["Tuition Fees"]);
                    d += Convert.ToDecimal(Convert.ToString(row["Total"]) == "" ? "0.00" : row["Total"]);
                    bussiness.Amount = a;
                    bussiness.NewAmount = b;
                    bussiness.PaidFee = e;
                    bussiness.NetFee = c;
                    bussiness.TotalFee = d;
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

                    //if (Convert.ToString(row["paymentmode"]).ToLower() == "1")
                    //    Cash += Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);

                    //else if (Convert.ToString(row["paymentmode"]).ToLower() == "3")
                    //    Online += Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);
                    //else if (Convert.ToString(row["paymentmode"]).ToLower() == "2")
                    //    Cheque += Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);

                    //// bussiness.ChequeNo = Convert.ToInt32(row["Cheque_DD_No"]);
                    //bussiness.NewAmount = Cash;
                    //bussiness.NEWAmount = Cheque;
                    //bussiness.GrandBus = Online;
                    //bussiness.Address = terms;
                    //bussiness.Destination = admin_type;
                    //bussiness.TotalFee = totalAmount;
                    //bussiness.Mother_Office_Address = Convert.ToString(row["Month"] == DBNull.Value ? "" : row["Month"]);
                    //bussiness.Source = Convert.ToString(row["payment"]);
                    ilist.Add(bussiness);

                }
            }
        }
        catch (Exception ex)
        {

        }
        return ilist;
    }
}


