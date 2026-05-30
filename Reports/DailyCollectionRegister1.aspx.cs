using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;
using System.Globalization;

public partial class Reports_DailyCollectionRegister : System.Web.UI.Page
{

    protected void Page_Load(object sender, EventArgs e)
    {
        //if (Session["UserName"] == null)
        //{
        //    Response.Redirect("~/frmlogin.aspx", false);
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

    }
    [WebMethod]
    public static List<BusinessEntities> GetDailyCollection(string startdate, string enddate, string student, string batchcode, string ClassID, string Division)
    {
        OperationClass operation = new OperationClass();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        BusinessEntities bussiness = new BusinessEntities();

        try
        {
            string condition = "", condition1 = "";
            DateTime datestart = new DateTime();
            DataTable data = new DataTable();
            DateTime dateend = new DateTime();
            if (startdate != "" && enddate == "")
            {
                datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                startdate = datestart.ToString("MM/dd/yyyy");
                condition = condition + " and  DATEDIFF(d,convert(varchar,a.created_on,101),'" + startdate + "')=0";
                //orderClause = " order by a.created_on asc";
            }
            if (startdate != "" && enddate != "")
            {
                datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                startdate = datestart.ToString("MM/dd/yyyy");

                dateend = DateTime.ParseExact(enddate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                enddate = dateend.ToString("MM/dd/yyyy");

                condition1 = condition1 + " and  DATEDIFF(d,convert(varchar,a.admission_date,101),'" + startdate + "')<=0 and DATEDIFF(d,convert(varchar,a.admission_date,101), '" + enddate + "')>=0";
                condition = condition + " and  DATEDIFF(d,convert(varchar,a.created_on,101),'" + startdate + "')<=0 and DATEDIFF(d,convert(varchar,a.created_on,101), ' " + enddate + "')>=0";
                //orderClause = " order by a.created_on asc";
            }
            if (student != "")
            {
                if (student.ToLower() != "yyy" && student.ToLower() != "new")
                {
                    condition = condition + " and  rtrim(ltrim(lower(applicant_type))) ='" + student.ToLower().Trim() + "'";
                    condition1 += " and applicant_no=" + student.ToLower().Trim();
                }

            }
            if (batchcode != "" && batchcode.ToLower().Trim() != "select")
            {
                if (batchcode.ToLower() != "yyy")
                {
                    condition = condition + " and a.batch_code in (select Batch_Code from tblbatchmaster where rtrim(ltrim(lower(Batch_Code)))='" + batchcode.ToLower().Trim() + "' and Acadmic_Year=" + Convert.ToInt32(HttpContext.Current.Session["Year"]) + ")";
                    condition1 += " and a.batch_code in (select Batch_Code from tblbatchmaster where rtrim(ltrim(lower(Batch_Code)))='" + batchcode.ToLower().Trim() + "' and Acadmic_Year=" + Convert.ToInt32(HttpContext.Current.Session["Year"]) + ")";
                }
            }

            if (ClassID != "" && ClassID != "0" && ClassID.ToLower().Trim() != "select")
            {
                condition += " and a.class_id='" + ClassID + "'";
                condition1 += " and a.class_name='" + ClassID + "'";
            }

            if (Division != "" && Division != "0" && Division != "null" && Division.ToLower().Trim() != "select")
            {
                condition += " and lower(a.division)='" + Division + "'";
                condition1 += " and lower(a.division)='" + Division + "'";
            }

            //remove acadmic year
            string selectstatement = string.Format(@"select distinct receipt_no 'Receipt No',gr_number 'GR No',applicant_type
'Student Code',a.roll_number 'Roll No',surname+' '+name+' '+father_name as 'Name',isnull(a.Addmission_fee,0) 'Admission', isnull(a.month_fee,0) 'Month' ,isnull(a.ItLabFee,0) 'Computer_Fee',
isnull(a.Term_Fee_I,0) 'Term_Fee_I',isnull(a.Term_fee_II,0) 'Term_Fee_II',isnull(a.other_fee,0) 'Other_Fee',0 'Additional_fee',isnull(a.no_month_fees,0) 'No Of Month',isnull(a.uniform_fee,0) 'uniform_fee',0 'no_of_set',
isnull(a.book_fee, 0) 'book_fee',isnull(a.balance_fee,0) 'Balance Fees',isnull(a.MaterialCharge,0) Materialcharges, isnull(a.IDCard,0) ID_Card,
isnull(a.bookfee,0) bookfee,isnull(a.Sportsfee,0) sportfee, isnull(a.SchoolActivities,0) SchoolActivities,isnull(cheque_dd_no,0)'Cheque No',Convert(varchar,cheque_date,103) 'Cheque Date',acadmicyear 'Year',convert(varchar,a.Created_On,103) 'Date',
'Admission' 'Fee Type',a.Batch_Code,Roman_Keyword+'/'+a.Division 'Std',a.isrenewed,a.Acadmic_Year,'SCHOOL' INSTITUTE  
from tbladmissionfeemaster a,tblbatchmaster b, tblcompanymaster c ,tblclassmaster d
where convert(varchar,a.batch_code) =convert(varchar,b.batchcode)  and a.Acadmic_Year = c.CompanyCode and fee_paid != '0.00' and 
a.class_name=d.class_name  {2} and batch_for=a.class_name and a.acadmic_year=b.acadmic_year  and a.Iscancelled=0
and a.batch_code=b.batchCode and a.acadmic_year=d.acadmic_year and a.division=d.division 
union all
select distinct receipt_no 'Receipt No',a.gr_number 'GR No',convert(varchar,applicant_no) 'Student Code',a.roll_number 'Roll No',
surname+' '+name+' '+father_name as 'Name',0 'Admission',isnull(a.month_fee,0) 'Month' ,isnull(a.computer_fee,0) 'Computer_Fee',
0 'Term_Fee_I',isnull(a.Term_fee_II,0) 'Term_Fee_II',isnull(a.other_fee,0) 'Other_Fee',isnull(a.Additional_fee,0)'Additional_fee',isnull(a.no_month_fees,0) 'No Of Month',isnull(a.uniform_fee,0) 'uniform_fee',isnull(a.no_of_set,0) 'no_of_set',
isnull(a.book_fee, 0) 'book_fee',isnull(a.balance_Amount,0) 'Balance Fees',0 Materialcharges, 0 ID_Card,
isnull(Examfee,0) bookfee,0 sportfee,0 SchoolActivities,isnull(cheque_dd_no,0)'Cheque No',Convert(varchar,cheque_date,103) 'Cheque Date',acadmicyear 'Year',convert(varchar,a.Created_On,103) 'Date',
case when Fee_Type=2 then 'TUITION' when Fee_Type=3 then 'COMP' when Fee_Type=4 then 'TR' when Fee_Type=5 then 'UNIFORM' 
when Fee_Type=6 then 'BOOK' when Fee_Type=7 then 'MISCELANEOUS' when Fee_Type=8 then 'PARTICULAR' 
when Fee_Type=9 then 'MONTH'  when Fee_Type=10 then 'DANCE' 
when Fee_Type=11 then 'BUS' when Fee_Type=12 then 'INSTALL' when Fee_Type=13 then 'Exam' when Fee_Type=14 then 'OTHER' 
END	 'Fee Type',a.Batch_Code,Roman_Keyword+'/'+a.Division 'Std',a.gr_number 'GR No',a.Acadmic_Year,'SCHOOL' INSTITUTE 
from tblfeemaster a,tblstudentmaster b, tblbatchmaster c,tblcompanymaster d,tblclassmaster e
where a.applicant_no = b.Student_Code and convert(varchar,a.batch_code)=convert(varchar,c.batchcode) 
and c.batch_for=a.class_id and e.class_name=a.class_Id and a.acadmic_year=e.acadmic_year and a.Acadmic_Year=d.CompanyCode and a.acadmic_year=c.acadmic_year and a.division=e.division
{0}  ", condition, Convert.ToInt32(HttpContext.Current.Session["Year"]), condition1);
            DataTable dtadmission = operation.GetTable4Command(selectstatement);
            if (dtadmission.Rows.Count > 0)
            {
                DataTable IdTable = new DataTable();
                int count = 1;
                decimal totalAmount = 0;
                //  BusinessEntities bussiness = null;

                if (IdTable == null || IdTable.Rows.Count == 0)
                {
                    IdTable = new DataTable();
                    IdTable.Columns.Add("Receipt No");       //1
                    IdTable.Columns.Add("Student Code");
                    IdTable.Columns.Add("Name");             //3
                    IdTable.Columns.Add("Std");
                    //4
                    IdTable.Columns.Add("Admission");
                    IdTable.Columns.Add("Month");            //6
                    IdTable.Columns.Add("ID_Card");
                    IdTable.Columns.Add("No Of Month");      //8
                    IdTable.Columns.Add("Cheque No");
                    IdTable.Columns.Add("Cheque Date");      //10
                    IdTable.Columns.Add("Computer_Fee");
                    IdTable.Columns.Add("Term_Fee_I");       //12
                    IdTable.Columns.Add("Term_Fee_II");
                    IdTable.Columns.Add("Other_fee");        //14
                    IdTable.Columns.Add("Additional_fee");
                    IdTable.Columns.Add("uniform_fee");      //16
                    IdTable.Columns.Add("book_fee");
                    IdTable.Columns.Add("sportfee");
                    IdTable.Columns.Add("bookfee");
                    IdTable.Columns.Add("Materialcharges");
                    IdTable.Columns.Add("SchoolActivities");
                    IdTable.Columns.Add("Total Fees");
                    IdTable.Columns.Add("Balance Fees");


                }
                decimal total = 0;
                decimal GrandPaidFee = 0, GrandDupLc = 0, grandsport = 0, grandbookfee1 = 0, grandschoolact = 0, grandmatcharge = 0, GrandAdmission = 0, GrandTuition = 0, GrandTermI = 0, GrandTermII = 0, GrandComputer = 0, GrandOther = 0, GrandMonth = 0, GrandCalender = 0, GrandIDCard = 0, Grandsport = 0, GrandUniform = 0, GrandAdditionalFee = 0, GrandBook = 0;
                foreach (DataRow row in dtadmission.Rows)
                {

                    bussiness = new BusinessEntities();
                    bussiness.SrNo = count;
                    bussiness.Date = Convert.ToString(row["date"]);
                    bussiness.Acadmicyear = Convert.ToString(row["year"]).ToUpper();
                    bussiness.RollNumber = Convert.ToInt32(row["Roll No"]);
                    bussiness.ReceiptNo = Convert.ToInt16(row["receipt no"]);

                    bussiness.strClass = Convert.ToString(row["Std"]);
                    bussiness.BatchCode = Convert.ToString(row["Batch_Code"]);
                    bussiness.GRNumber = Convert.ToString(row["Gr No"]).ToUpper();
                    //bussiness.PaidFee = Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);
                    //totalAmount += Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);
                    bussiness.Name = Convert.ToString(row["Name"]).ToUpper();
                    bussiness.StudentCode = Convert.ToString(row["student code"]).ToUpper();

                    //bussiness.Month = Convert.ToInt32(row["No Of Month"]);
                    bussiness.monthfee = Convert.ToDecimal(row["Month"]) * Convert.ToInt32(row["No Of Month"]);
                  
                    GrandMonth += Convert.ToDecimal(row["Month"]) * Convert.ToInt32(row["No Of Month"]);
                    bussiness.GrandTotalFee += Convert.ToDecimal(row["Month"]) * Convert.ToInt32(row["No Of Month"]);

                    bussiness.RenewAmount = Convert.ToDecimal(row["Balance Fees"]);
                    bussiness.Grandsport += Convert.ToDecimal(row["Balance Fees"]);

                    string Month = "";

                    if (Convert.ToString(row["fee type"]) == "Admission" || Convert.ToString(row["fee type"]) == "MONTH")
                    {
                        Int32 intMonth = Convert.ToInt32(Convert.ToString(row["No Of Month"]) == "" ? "0" : Convert.ToString(row["No Of Month"]));
                        if (Convert.ToString(row["Fee Type"]) == "Admission")
                        {
                            Month = operation.GetMonth(6);
                            for (int i = 0; i < intMonth; i++)
                            {
                                if (i == intMonth - 1)
                                {
                                    if (i + 6 != 6)
                                    {
                                        if (intMonth <= 6)
                                            Month = Month + "-" + operation.GetMonth(i + 6);
                                        else
                                            Month = Month + "-" + operation.GetMonth(i - 6);
                                    }
                                }
                            }
                        }
                        else
                        {
                            string sqlmonth = string.Format(@"select distinct isnull(No_Month_Fees,0) from tblstudentmaster a,tbladmissionfeemaster b,tblbatchmaster c
where b.batch_code=c.batchcode and convert(varchar,student_code)=applicant_type and ispassed=0 and b.acadmic_year={1} and isnull(iscancelled,0)=0 and  b.class_name=c.batch_for and
student_code={0}", Convert.ToString(row["student code"]).Trim(), Convert.ToInt32(HttpContext.Current.Session["Year"]));
                            string NoofMonth = operation.ExecuteScalar4Command(sqlmonth);
                            string sqlmonthfee = string.Format(@"select distinct isnull(sum(No_Month_Fees),0)
 from tblfeemaster a,tblbatchmaster b where a.batch_code=b.batchcode and a.acadmic_year={1} and applicant_no={0} and receipt_no!={2} and a.class_id=b.batch_for", Convert.ToString(row["student code"]).Trim(), Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(row["receipt no"]));
                            string NoofMonth_fee = operation.ExecuteScalar4Command(sqlmonthfee);
                            Month = "";
                            string PreviousMonth = Convert.ToString(Convert.ToInt32(NoofMonth == "" ? "0" : NoofMonth) + Convert.ToInt32(NoofMonth_fee == "" ? "0" : NoofMonth_fee));
                            if (Convert.ToInt32(PreviousMonth) <= 6)
                                intMonth = Convert.ToInt32(PreviousMonth == "0" ? "0" : PreviousMonth) + 6;
                            else
                                intMonth = Convert.ToInt32(PreviousMonth == "0" ? "0" : PreviousMonth) - 6;
                            if (intMonth <= 6)
                            {
                                Month = operation.GetMonth(intMonth);
                                if (((Convert.ToInt32(PreviousMonth == "0" ? "0" : PreviousMonth) + 6) + (Convert.ToInt32(Convert.ToString(row["No Of Month"]) == "" ? "0" : Convert.ToString(row["No Of Month"])) - 1)) != Convert.ToInt32(PreviousMonth == "0" ? "0" : PreviousMonth) + 6)
                                    Month = Month + "-" + operation.GetMonth(Convert.ToInt32(PreviousMonth == "0" ? "0" : PreviousMonth) + 6 + Convert.ToInt32(Convert.ToString(row["No Of Month"]) == "" ? "0" : Convert.ToString(row["No Of Month"])) - 1);
                            }
                            else
                            {
                                Month = operation.GetMonth(intMonth);
                                int MonthNew = Convert.ToInt32(Convert.ToString(row["No Of Month"]) == "" ? "0" : Convert.ToString(row["No Of Month"]));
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
                    bussiness.Month_String = Month;

                    ///asasasasas

                    bussiness.ChequeNo = Convert.ToInt32(row["Cheque No"]);
                    bussiness.ChequeDate = Convert.ToString(row["Cheque Date"]) == "01/01/1900" ? "--/--/----" : Convert.ToString(row["Cheque Date"]) == "01/01/1900" ? "--/--/----" : Convert.ToString(row["Cheque Date"]);

                    bussiness.ComputerFee = Convert.ToDecimal(row["Computer_Fee"]);
                    GrandComputer += Convert.ToDecimal(row["Computer_Fee"]);
                    bussiness.GrandTotalFee += Convert.ToDecimal(row["Computer_Fee"]);

                    bussiness.TermFee1 = Convert.ToDecimal(row["Term_Fee_I"]);
                    GrandTermI += Convert.ToDecimal(row["Term_Fee_I"]);
                    bussiness.GrandTotalFee += Convert.ToDecimal(row["Term_Fee_I"]);

                    bussiness.TermFee2 = Convert.ToDecimal(row["Term_Fee_II"]);
                    GrandTermII += Convert.ToDecimal(row["Term_Fee_II"]);
                    bussiness.GrandTotalFee += Convert.ToDecimal(row["Term_Fee_II"]);
                    //  bussiness.ComputerFee = Convert.ToDecimal(row["Computer_fee"]);

                    bussiness.OtherFee = Convert.ToDecimal(row["Other_fee"]);
                    GrandOther += Convert.ToDecimal(row["Other_fee"]);
                    bussiness.GrandTotalFee += Convert.ToDecimal(row["Other_fee"]);

                    bussiness.AdmissionFee = Convert.ToDecimal(row["Admission"]);
                    GrandAdmission += Convert.ToDecimal(row["Admission"]);
                    bussiness.GrandTotalFee += Convert.ToDecimal(row["Admission"]);

                    bussiness.bookfees = Convert.ToDecimal(row["book_fee"]);
                    GrandBook += Convert.ToDecimal(row["book_fee"]);
                    bussiness.GrandTotalFee += Convert.ToDecimal(row["book_fee"]);

                    bussiness.RenewAmount = Convert.ToDecimal(row["uniform_fee"]) * Convert.ToInt32(row["no_of_set"]);
                    bussiness.UniformSet = Convert.ToInt32(row["no_of_set"]);
                    GrandUniform += Convert.ToDecimal(row["uniform_fee"]) * Convert.ToInt32(row["no_of_set"]);
                    bussiness.GrandTotalFee += Convert.ToDecimal(row["uniform_fee"]) * Convert.ToInt32(row["no_of_set"]);

                    bussiness.AdditionalFee = Convert.ToDecimal(row["Additional_fee"]);
                    GrandAdditionalFee += Convert.ToDecimal(row["Additional_fee"]);
                    bussiness.GrandTotalFee += Convert.ToDecimal(row["Additional_fee"]);

                    bussiness.sports = Convert.ToDecimal(row["sportfee"]);
                    grandsport += Convert.ToDecimal(row["sportfee"]);
                    bussiness.GrandTotalFee += Convert.ToDecimal(row["sportfee"]);

                    bussiness.BookFee1 = Convert.ToDecimal(row["bookfee"]);
                    grandbookfee1+= Convert.ToDecimal(row["bookfee"]);
                    bussiness.GrandTotalFee += Convert.ToDecimal(row["bookfee"]);

                    bussiness.MisFee = Convert.ToDecimal(row["Materialcharges"]);
                    grandmatcharge += Convert.ToDecimal(row["Materialcharges"]);
                    bussiness.GrandTotalFee += Convert.ToDecimal(row["Materialcharges"]);

                    bussiness.schoolactivity = Convert.ToDecimal(row["SchoolActivities"]);
                    grandschoolact += Convert.ToDecimal(row["SchoolActivities"]);
                    bussiness.GrandTotalFee += Convert.ToDecimal(row["SchoolActivities"]);

                    totalAmount += bussiness.GrandTotalFee;
                    bussiness.GrandTotalPaidFee = totalAmount;
                    bussiness.Remarks = Convert.ToString(row["fee type"]);
                    bussiness.institute = Convert.ToString(row["INSTITUTE"]);

                    //Total Fees
                    bussiness.GrandAdmission = GrandAdmission;
                    bussiness.GrandMonth = GrandMonth;
                    bussiness.GrandTuition = GrandTuition;
                    bussiness.GrandComputer = GrandComputer;
                    bussiness.GrandAdditionalFee = GrandAdditionalFee;
                    bussiness.GrandOther = GrandOther;
                    bussiness.GrandTermI = GrandTermI;
                    bussiness.GrandTermII = GrandTermII;
                    bussiness.Grandsport = grandsport;
                    bussiness.Grandbookfees = grandbookfee1;
                    bussiness.GrandMaterialCharge = grandmatcharge;
                    bussiness.Grandschoolactivity = grandschoolact;
                    bussiness.GrandUniform = GrandUniform;
                    bussiness.GrandBook = GrandBook;
                    // bussiness.GrandTotalPaidFee=grandto
                    bussiness.TutionFee = Convert.ToDecimal(row["ID_Card"]);
                    GrandTuition += Convert.ToDecimal(row["ID_Card"]);
                    bussiness.GrandTotalFee += Convert.ToDecimal(row["ID_Card"]);




                    //string admin_type;
                    //if (Convert.ToString(row["fee type"]) == "Admission")
                    //{
                    //    if (Convert.ToInt32(row["isrenewed"]) == 0)
                    //    {
                    //        admin_type = "New";
                    //    }
                    //    else
                    //    {
                    //        admin_type = "ReNew";
                    //    }
                    //}
                    //else
                    //{
                    //    admin_type = "-";
                    //}
                    //bussiness.Destination = admin_type;
                    // bussiness.TotalFee = totalAmount;
                    //data = dtadmission.DefaultView.ToTable(true, "Receipt No", "Student Code", "Name", "Std", "Roll No", "Date", "fee_paid", "Month", "Computer_Fee", "Term_Fee_I", "Term_Fee_II", "Other_fee", "Additional_fee", "Year");
                    //HttpContext.Current.Session["dt"] = data;
                    ilist.Add(bussiness);
                    // HttpContext.Current.Session["dt"] = IdTable;

                    IdTable.Rows.Add((bussiness.ReceiptNo),   //1
               (bussiness.StudentCode),
                (bussiness.Name),                        //3
                (bussiness.strClass),
                        //5
                (bussiness.AdmissionFee),
                (bussiness.monthfee),                     //7
                (bussiness.TutionFee),
                (bussiness.Month_String),                //9
                (bussiness.ChequeNo),
                (bussiness.ChequeDate),                  //11
                (bussiness.ComputerFee),
                (bussiness.TermFee1),                    //13
               (bussiness.TermFee2),
                (bussiness.OtherFee),                    //15
               (bussiness.AdditionalFee),
                (bussiness.RenewAmount),                 //17
                  (bussiness.bookfees),
                (bussiness.sports),
                (bussiness.BookFee1),
                (bussiness.MisFee),//19
                (bussiness.schoolactivity),
                 (bussiness.GrandTotalFee)
                );
                    count++;
                }


                IdTable.Rows.Add(
                    (""), (""), (""), (""), //1
                    (GrandAdmission),            //6
                    (GrandMonth),
                    (GrandTuition),             //8
                    (""),
                    (""),                       //10
                    (""),
                    (GrandComputer),            //12
                    (GrandTermI),
                    (GrandTermII),              //14
                    (GrandOther),
                     (GrandAdditionalFee),      //16
                     (GrandUniform),
                     (GrandBook),              //18
                     (grandsport),
                     (grandbookfee1),
                     (grandmatcharge),
                     (grandschoolact),
                     (bussiness.GrandTotalPaidFee),  //20
                     (bussiness.Grandsport)
                    );
                HttpContext.Current.Session["dt"] = IdTable;
                //IdTable = (DataTable)HttpContext.Current.Session["dt"]; 
                //  idtable=HttpContext.Current.Session["Tabs"]= sbyte;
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
            string.Format(@"SELECT distinct a.receipt_no 'Receipt No',gr_number 'GR No',applicant_type Studentcode,
surname+' '+name+' '+father_name as 'Name',fee_refund 'Amount',acadmicyear 'Year',convert(varchar,a.Created_On,103) 'Date',
'CF' 'Fee Type',BatchCode,a.created_on,isnull(istransfer,0) istransfer,a.Acadmic_Year
FROM tbladmissioncancellationdetails a,tbladmissionfeemaster b,tblbatchmaster c,tblcompanymaster d
WHERE  b.batch_code=c.batchcode and b.Acadmic_Year = d.CompanyCode and a.receipt_no = b.receipt_no {0} and batch_for=a.class_name and a.acadmic_year=b.acadmic_year
and a.batch_code=b.batchCode and a.acadmic_year=d.acadmic_year and  a.class_name=b.batch_for and a.division=d.division union all SELECT 
distinct a.receipt_no 'Receipt No',a.gr_number 'GR No',a.applicant_type Studentcode,a.surname+' '+a.name+' '+a.father_name 
as 'Name',Refund_amount 'Amount',acadmicyear 'Year',convert(varchar,a.Created_On,103) 'Date','TF' 'Fee Type',BatchCode,
a.created_on,isnull(istransfer,0) istransfer,a.Acadmic_Year FROM tblstudenttransferdetails a,tbladmissionfeemaster b,
tblbatchmaster c,tblcompanymaster d WHERE  a.applicant_no = b.Student_Code and convert(varchar,a.batch_code)=convert(varchar,c.batchcode) 
and batch_for=a.class_id and e.class_name=a.class_Id and a.acadmic_year=e.acadmic_year and a.Acadmic_Year=d.CompanyCode and a.acadmic_year=c.acadmic_year and a.division=e.division and  a.batch_code=c.batch_for
and a.class_id=e.class_name and 
a.receipt_no = b.receipt_no and Refund_amount is not null and Refund_amount !='0.00' {0} {1}", condition, orderClause));

            if (dtTFCF.Rows.Count > 0)
            {
                decimal totalAmount = 0;
                foreach (DataRow rr in dtTFCF.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();
                    bussiness.Date = Convert.ToString(rr["date"]);

                    bussiness.Acadmicyear = Convert.ToString(rr["year"]).ToUpper();
                    bussiness.ReceiptNo = Convert.ToInt16(rr["receipt no"]);

                    bussiness.BatchCode = Convert.ToString(rr["BatchCode"]);
                    bussiness.GRNumber = Convert.ToString(rr["Gr No"]).ToUpper();

                    bussiness.PaidFee = Convert.ToDecimal(Convert.ToString(rr["amount"]) == "" ? "0.00" : rr["amount"]);
                    totalAmount += Convert.ToDecimal(Convert.ToString(rr["amount"]) == "" ? "0.00" : rr["amount"]);

                    bussiness.Name = Convert.ToString(rr["Name"]).ToUpper();
                    bussiness.StudentCode = Convert.ToString(rr["studentcode"]).ToUpper();
                    bussiness.Remarks = Convert.ToString(rr["fee type"]);
                    bussiness.TotalFee = totalAmount;

                    ilist.Add(bussiness);

                }
            }
        }
        catch (Exception) { return null; }
        return ilist;
    }

    [WebMethod]
    public static void ViewFile()
    {
        try
        {
            DataTable IdTable = new DataTable();
            OperationClass operation = new OperationClass();
            //DataTable dtadmission = (DataTable)HttpContext.Current.Session["dt"];
            IdTable = (DataTable)HttpContext.Current.Session["dt"];
            //HttpContext.Current.Session["dt"] = IdTable;
            operation.createhtml1(IdTable, "PaidFeeRegister", "Paid Fee Register", 0);
        }
        catch (Exception)
        {
            throw;
        }

    }

}
