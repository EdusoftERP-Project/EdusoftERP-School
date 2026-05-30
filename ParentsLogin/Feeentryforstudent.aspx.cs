using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;
using System.Globalization;
using System.Net;
using System.IO;
using System.Diagnostics;
using System.Xml;
using System.Text.RegularExpressions;
using System.Text;
using System.Net;
using System.Net.Mail;

public partial class ParentsLogin_Feeentryforstudent : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["StudentCode"] == null)
        {
            Response.Redirect("~/frmlogin.aspx", false);
            return;
        }
        if (Session["Acadmicyear"] == null)
        {
            Response.Redirect("~/frmlogin.aspx", false);
            return;
        }
    
    }

    public static void SendReceiptONMail(string StudentCode, string ReceiptNo, string FileName)
    {
        try
        {
            OperationClass operation = new OperationClass();
            string MailFrom = ConfigurationManager.AppSettings["FromEmailAddress"].ToString();
            string MailPass = ConfigurationManager.AppSettings["FromEmailPassword"].ToString();
            string Fathermail = "", Self = "", Mothermail = "";
            string Main = "";
            DataTable dt = operation.GetTable4Command(string.Format(@"Select SurName+' '+Name+' '+Father_Name Name,Father_Email_Address ,Email_Address,Mother_Email_Address 
                      from tblstudentmaster where Student_Code='{0}' ", StudentCode));

            Fathermail = dt.Rows[0]["Father_Email_Address"].ToString();
            Self = dt.Rows[0]["Email_Address"].ToString();
            Mothermail = dt.Rows[0]["Mother_Email_Address"].ToString();

            if (Fathermail != "" || Fathermail != "0")
            {
                Main = Fathermail;
            }
            else if (Self != "" || Self != "0")
            {
                Main = Self;
            }
            else if (Mothermail != "" || Mothermail != "0")
            {
                Main = Mothermail;
            }

            MailMessage mail = new MailMessage();
            SmtpClient smtpServer = new SmtpClient("smtp.gmail.com");
            mail.From = new MailAddress(MailFrom);

            mail.To.Add(Main.ToString());
            mail.Subject = "Payment Processed Sucessfully";
            mail.Body = string.Format(@"Respected Parent,<br/> Your Payment has been processed successfully with Receipt No. <b>" + ReceiptNo + "</b> .<br/> Please find the attachment of receipt. <br/> Thanks and Regards. ");
            mail.IsBodyHtml = true;

            System.Net.Mail.Attachment attachments;
            //attachments = new System.Net.Mail.Attachment("~/reportfiles/Admin/" + FileName + ".html");
            string FilePath = "../reportfiles/Admin/" + FileName + ".html";
            attachments = new System.Net.Mail.Attachment(HttpContext.Current.Server.MapPath(FilePath));
            //http://localhost:1835/irisnew28092018/reportfiles/Admin/FeeReceiptonline.html
            mail.Attachments.Add(attachments);

            smtpServer.Port = 587;
            smtpServer.Credentials = new System.Net.NetworkCredential(MailFrom, MailPass);
            smtpServer.EnableSsl = true;
            smtpServer.Send(mail);

        }
        catch (Exception acc)
        {
        }
    }
    [WebMethod]
    public static List<string> GetStudentCode_Newwithstudencode(Int32 isCondition, string surname)
    {
        List<string> ilist = new List<string>();
        OperationClass opration = new OperationClass();
        try
        {
            string selectstatment = "";
            if (isCondition == 0)
            {
                //selectstatment = string.Format(@"select Student_Code,SurName,Name,Father_Name,Gr_Number,Form_Number from tblstudentmaster a where (rtrim(ltrim(lower(a.surname))) like '%{0}%' or rtrim(ltrim(a.student_code)) like '%{0}%' or  rtrim(ltrim(a.name)) like '%{0}%') and student_code in(select convert(int,applicant_type) from tbladmissionfeemaster where lower(applicant_type)!='new') order by a.surname", surname, Convert.ToInt32(HttpContext.Current.Session["Year"]));
                selectstatment = string.Format(@"select distinct Student_Code,a.SurName,a.Name,a.Father_Name,b.Gr_Number,b.Form_Number,Batch_Code,Class_name,Division from tblstudentmaster a, tbladmissionfeemaster b where (rtrim(ltrim(lower(a.surname))) like '%{0}%' or rtrim(ltrim(a.student_code)) like '%{0}%' or  rtrim(ltrim(a.name)) like '%{0}%')  and convert(varchar,a.Student_Code)=b.Applicant_type and convert(varchar,student_code) in(select applicant_type from tbladmissionfeemaster where lower(applicant_type)!='new') order by a.surname", surname, Convert.ToInt32(HttpContext.Current.Session["Year"]));
            }
            else if (isCondition == 24)
                selectstatment = string.Format(@"select distinct Student_Code,a.SurName,a.Name,a.Father_Name,b.Gr_Number,b.roll_number,
Class_name,b.batch_code,division from tblstudentmaster a,tbladmissionfeemaster b,tblbatchmaster c where
convert(varchar,b.batch_code) =convert(varchar,c.batchcode)    and convert(varchar,student_code)=applicant_type and (rtrim(ltrim(lower(a.surname))) like '%{0}%' or 
rtrim(ltrim(lower(a.Name))) like '%{0}%' or rtrim(ltrim(a.student_code)) like '%{0}%')  and b.acadmic_year={1} and isnull(iscancelled,0)=0 and batch_for=class_name order by student_code", surname, Convert.ToInt32(HttpContext.Current.Session["Year"]));


            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                {
                    if (isCondition == 24)
                        ilist.Add(Convert.ToString(rows["SurName"]).ToUpper() + "  |  " + Convert.ToString(rows["Name"]).ToUpper() + "  |  " + Convert.ToString(rows["Father_Name"]).ToUpper() + "  |  " + Convert.ToString(rows["GR_Number"]).ToUpper() + "  |  " + Convert.ToString(rows["Roll_number"]).ToUpper() + " | " + Convert.ToString(rows["Student_Code"]) + " | " + Convert.ToString(rows["Class_name"]) + "  |  " + Convert.ToString(rows["batch_code"]).ToUpper() + "  |  " + Convert.ToString(rows["division"]).ToUpper() + "  |  " + Convert.ToString(rows["division"]).ToUpper());
                    else
                        ilist.Add(Convert.ToString(rows["SurName"]).ToUpper() + "  |  " + Convert.ToString(rows["Name"]).ToUpper() + "  |  " + Convert.ToString(rows["Father_Name"]).ToUpper() + "  |  " + Convert.ToString(rows["batchCode"]).ToUpper() + "  |  " + Convert.ToString(rows["GR_Number"]).ToUpper() + "  |  " + Convert.ToString(rows["Batch_for"]).ToUpper() + "  |  " + Convert.ToString(rows["Roll_number"]).ToUpper() + "  |  " + Convert.ToString(rows["Balance_fee"]).ToUpper() + "  |  " + Convert.ToString(rows["Due_Date"]).ToUpper() + "  |  " + Convert.ToString(rows["batch_id"]).ToUpper() + "  |  " + Convert.ToString(rows["Student_Code"]) + "  |  " + Convert.ToString(rows["Class"]) + "  |  " + Convert.ToString(rows["Division"]));
                }
            }
        }

        catch (Exception EX)
        {
        }
        return ilist;
    }


    [WebMethod]
    public static List<BusinessEntities> GetdetailsOnStudentEnter111(string student)
    {
        OperationClass operation = new OperationClass();
        Int32 CompMonth = 0, TuitMonth = 0;
        decimal Termfee = 0, Installmentfee = 0, TermfeeI = 0;
        decimal discountamount = 0;
        decimal sql1 = 0;
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        string Receipt = Convert.ToString(HttpContext.Current.Session["Receipt_No"]);
        string AcadmicCode = Convert.ToString(HttpContext.Current.Session["Year"]);
        string studentCode = Convert.ToString(HttpContext.Current.Session["StudentCode"]);
        try
        {
            string condition = "", Exams = "", Exam = ""; decimal discountfee = 0; string[] Exm12; Int32 Exax = 0;
            if (studentCode.Trim() != "")
            {
                if (studentCode.ToLower() != "new")
                {
                    condition = condition + " and student_code =" + studentCode.ToLower().Trim();
                }
                string ReceiptNo = operation.ExecuteScalar4Command(string.Format
                (@"SELECT top 1 receipt_no FROM tblfeemaster where fee_type=9 and applicant_no={0} and acadmic_year={1} order by applicant_no desc",
                studentCode, AcadmicCode));

                string sqlTution = string.Format(@"select distinct student_code code,upper(A.Name) Name ,upper(a.Father_Name) Father_Name, upper(a.Surname) Surname,a.currency,
upper(a.GR_Number) GR_Number,Class_Name,batchcode,a.division,a.Roll_Number,isnull(Isdiscount,0) Isdiscount,isnull(b.Term_FeeI,0) BTerm_FeeI,isnull(b.Term_FeeII,0) BTerm_FeeII,isnull(b.ITLabfee,0) BITLabfee,
b.Month_Fee BMonth_Fee,isnull(b.bookfee,0) Bbookfee,isnull(a.Term_Fee_I,0) TermFeeI,isnull(a.Term_Fee_II,0) TermFeeII,a.Exam,No_Month_Fees,Discount_Month,isnull(b.Total_fee,0) BTotal_fee,
ISNULL(a.Net_Fee,0) Net_Fee,ISNULL(a.Total_Fee,0) Total_Fee,isnull(a.Discount_Fee,0) Discount_Fee,ISNULL(a.TrustDiscount,0) TrustDiscount,ISNULL(a.Noofcomputermonth,0) Nocomputermonth,
(ISNULL(a.Fee_Paid,0) - (ISNULL(a.noofbookset,0) * ISNULL(a.Book_fee,0)) + (ISNULL(a.uniform_fee,0))) Fee_Paid,ISNULL(b.Noofcomputermonth,0) Noofcomputermonth,
case when Father_Mobile_number>9  then Father_Mobile_number else '' end 'Fatherno',
case	 when Mother_Mobile_Number>9 then Mother_Mobile_Number else '' end 'Motherno',
case	 when Self_Moblie_Number>9 then Self_Moblie_Number else '' end 'Selfno'  ,isnull(a.penalty_amount,0)penalty_amount
from tbladmissionfeemaster a,tblbatchmaster b,tblstudentmaster c 
where a.applicant_type=convert(varchar,student_code) and convert(varchar,a.batch_code)=convert(varchar,b.batchcode) 
and a.acadmic_year={1} and a.Acadmic_Year=b.Acadmic_Year and isnull(iscancelled,0)=0 {0} and 
a.class_name=b.batch_for", condition, AcadmicCode);

                DataTable dtadmission = operation.GetTable4Command(sqlTution);
                if (dtadmission.Rows.Count > 0)
                {
                    foreach (DataRow row in dtadmission.Rows)
                    {
                        BusinessEntities bussiness = new BusinessEntities();

                        DataTable Feemaster = operation.GetTable4Command(string.Format(@"select distinct applicant_no,
(select ISNULL(SUM(No_month_fees),0) from tblfeemaster where Applicant_No={1} and Fee_Type=9 and Acadmic_Year={0} and ISNULL(IsBounced,0)=0) NoTuition,
(select ISNULL(SUM(nofocompmonth),0) from tblfeemaster where Applicant_No={1} and Fee_Type=9 and Acadmic_Year={0} and ISNULL(IsBounced,0)=0) NoComputer,
(select ISNULL(SUM(installmentfee),0) from tblfeemaster where Applicant_No={1} and Fee_Type=9 and Acadmic_Year={0} and ISNULL(IsBounced,0)=0) Installmntfee,
(select ISNULL(SUM(term_fee_I),0) from tblfeemaster where Applicant_No={1} and Fee_Type=9 and Acadmic_Year={0} and ISNULL(IsBounced,0)=0) TermFeeI,
(select ISNULL(SUM(term_fee_II),0) from tblfeemaster where Applicant_No={1} and Fee_Type=9 and Acadmic_Year={0} and ISNULL(IsBounced,0)=0) TermFee,
(select min(ISNULL(Exams,0)) from tblfeemaster where Applicant_No={1} and Fee_Type=9 and Acadmic_Year={0} and ISNULL(IsBounced,0)=0) Exam1,
(select max(ISNULL(Exams,0)) from tblfeemaster where Applicant_No={1} and Fee_Type=9 and Acadmic_Year={0} and ISNULL(IsBounced,0)=0) Exam2
from tblfeemaster where Fee_Type=9 and 
Acadmic_Year={0} and Applicant_No={1} and ISNULL(IsBounced,0)=0", AcadmicCode, Convert.ToString(row["code"])));
                        if (Feemaster.Rows.Count > 0)
                        {
                            foreach (DataRow rows in Feemaster.Rows)
                            {
                                CompMonth = Convert.ToInt32(rows["NoComputer"] == "" ? "0" : rows["NoComputer"]);
                                TuitMonth = Convert.ToInt32(rows["NoTuition"] == "" ? "0" : rows["NoTuition"]);
                                TermfeeI = Convert.ToDecimal(rows["TermFeeI"] == "" ? "0" : rows["TermFeeI"]);
                                Termfee = Convert.ToDecimal(rows["TermFee"] == "" ? "0" : rows["TermFee"]);

                                Installmentfee = Convert.ToDecimal(rows["Installmntfee"] == "" ? "0" : rows["Installmntfee"]);
                                Exams = Convert.ToString(rows["Exam1"] == rows["Exam2"] ? rows["Exam1"] : rows["Exam1"] != rows["Exam2"] ? Convert.ToString(rows["Exam1"] + "," + rows["Exam2"]) : rows["Exam1"]);
                            }
                        }
                        else
                        {
                            CompMonth = 0; TuitMonth = 0; Installmentfee = 0; Termfee = 0; Exams = "0";
                        }
                        bussiness.StudentCode = Convert.ToString(row["code"]).ToLower();
                        bussiness.Name = Convert.ToString(row["Name"]);
                        bussiness.FatherName = Convert.ToString(row["Father_name"]);
                        bussiness.SurName = Convert.ToString(row["surname"]);
                        bussiness.GRNumber = Convert.ToString(row["GR_Number"]);
                        bussiness.strClass = Convert.ToString(row["class_Name"]);
                        bussiness.BatchCode = Convert.ToString(row["batchcode"]);
                        bussiness.Division = Convert.ToString(row["division"]);
                        bussiness.Isselected = Convert.ToBoolean(row["Isdiscount"]);
                        bussiness.MinMarks = Convert.ToString(row["Discount_Month"]);
                        bussiness.RollNumber = Convert.ToInt32(row["Roll_Number"]);
                        bussiness.num = Convert.ToInt32(row["Isdiscount"]);
                        bussiness.DiscountMonth = Convert.ToInt32(row["Discount_Month"]);
                        //bussiness.PaidFee = Convert.ToDecimal(row["Fee_Paid"]);

                        bussiness.BMonthfee = Convert.ToDecimal(row["BMonth_Fee"]);
                        bussiness.Month = Convert.ToInt32(Convert.ToInt32(row["No_Month_Fees"]) + Convert.ToInt32(TuitMonth));
                        bussiness.TermFee1 = Convert.ToDecimal(row["BTerm_FeeI"]) - Convert.ToDecimal(Convert.ToDecimal(row["TermFeeI"]) + Convert.ToDecimal(TermfeeI.ToString() == "" ? "0" : TermfeeI.ToString()));
                        bussiness.BTermFee = Convert.ToDecimal(row["BTerm_FeeII"]) - Convert.ToDecimal(Convert.ToDecimal(row["TermFeeII"]) + Convert.ToDecimal(Termfee.ToString() == "" ? "0" : Termfee.ToString()));
                        bussiness.BExamFee = Convert.ToDecimal(row["Bbookfee"]);

                        string sph = "", fph = "", mph = "", call = "";

                        sph = Convert.ToString(row["Selfno"] == "" ? "0" : row["Selfno"] == null ? "0" : row["Selfno"]);
                        fph = Convert.ToString(row["Fatherno"] == "" ? "0" : row["Fatherno"] == null ? "0" : row["Fatherno"]);
                        mph = Convert.ToString(row["Motherno"] == "" ? "0" : row["Motherno"] == null ? "0" : row["Motherno"]);

                        call = sph != "0" && fph != "0" && mph != "0" ? call = sph + "," + fph + "," + mph :
                               sph != "0" && fph != "0" && mph == "0" ? call = sph + "," + fph :
                               sph != "0" && fph == "0" && mph != "0" ? call = sph + "," + mph :
                               sph == "0" && fph != "0" && mph != "0" ? call = fph + "," + mph : sph;
                        bussiness.SelfMobile = call;
                        #region Computer
                        bussiness.BComputerFee = Convert.ToDecimal(row["BITLabfee"]);
                        bussiness.ComputerMonth = Convert.ToInt32(Convert.ToInt32(row["Nocomputermonth"]) + Convert.ToInt32(CompMonth));
                        int computer = 0;
                        if (Convert.ToInt32(row["Noofcomputermonth"]) == 1)
                        {
                            bussiness.ComputerDuration = 12;
                            bussiness.RollNumber1 = Convert.ToInt32(Convert.ToInt32(row["Nocomputermonth"]) + Convert.ToInt32(CompMonth));
                            computer = 12;
                        }
                        else if (Convert.ToInt32(row["Noofcomputermonth"]) == 2)
                        {
                            bussiness.ComputerDuration = 4;
                            bussiness.RollNumber1 = Convert.ToInt32(Convert.ToInt32(row["Nocomputermonth"]) + Convert.ToInt32(CompMonth)) * 3;
                            computer = 4;
                        }
                        else if (Convert.ToInt32(row["Noofcomputermonth"]) == 3)
                        {
                            bussiness.ComputerDuration = 2;
                            bussiness.RollNumber1 = Convert.ToInt32(Convert.ToInt32(row["Nocomputermonth"]) + Convert.ToInt32(CompMonth)) * 6;
                            computer = 2;
                        }
                        else if (Convert.ToInt32(row["Noofcomputermonth"]) == 4)
                        {
                            bussiness.ComputerDuration = 1;
                            bussiness.RollNumber1 = Convert.ToInt32(Convert.ToInt32(row["Nocomputermonth"]) + Convert.ToInt32(CompMonth)) * 12;
                            computer = 1;
                        }
                        else
                            bussiness.ComputerDuration = 0;

                        #endregion

                        #region EXam
                        Exam = Convert.ToString(row["Exam"]);
                        string[] Exm2 = Exams.Split(',');
                        string[] Exm1 = Exam.Split(',');
                        Exm12 = Exm2.Concat(Exm1).ToArray();
                        foreach (string pqr in Exm12)
                        {
                            if (pqr.Trim() == "1")
                                Exax = 1;
                            else if (pqr.Trim() == "2")
                                Exax = 2;
                        }
                        bussiness.ExamType = Convert.ToString(Exax);

                        #endregion

                        if (Convert.ToInt32(row["TrustDiscount"]) == 1)
                            discountfee = Convert.ToInt32(row["Discount_Fee"]);
                        else if (Convert.ToInt32(row["TrustDiscount"]) == 2)
                            discountfee = (Convert.ToDecimal(row["Discount_Fee"]) / 100) * Convert.ToDecimal(row["BTotal_fee"]);
                        else
                            discountfee = 0;
                        string str3 = "";
                        string str = string.Format(@"select top 1(convert(varchar,created_on,103))date from tblfeemaster  
                        where applicant_no='{0}' and acadmic_year={1}", studentCode, AcadmicCode);
                        string str1 = operation.ExecuteScalar4Command(str);
                        if (str1 == "")
                        {
                            string str2 = string.Format(@"select isbounced from tbladmissionfeemaster where isbounced=1 and acadmic_year={0}
and applicant_type='{1}'", AcadmicCode, studentCode);
                            str3 = operation.ExecuteScalar4Command(str2);
                            if (str3 == "True")
                                bussiness.InstallmentFee = Convert.ToDecimal(dtadmission.Rows[0]["Fee_Paid"]);
                            else
                                bussiness.InstallmentFee = (Convert.ToDecimal(row["Net_Fee"]) - (Convert.ToDecimal(row["Fee_Paid"]) + Convert.ToDecimal(Installmentfee.ToString() == "" ? "0" : Installmentfee.ToString()) + Convert.ToDecimal(discountfee.ToString() == "" ? "0" : discountfee.ToString() == "null" ? "0" : discountfee.ToString())));
                        }

                        Int32 ReceiptNo11 = Convert.ToInt32(operation.ExecuteScalar4Command(string.Format(@"select isnull(max(receipt_no),0)+1 from tblfeemaster where 
acadmic_year={0} ", System.Convert.ToInt32(HttpContext.Current.Session["Year"]))));

                        bussiness.ReceiptNo = ReceiptNo11;
                        string totalnoofmonth = string.Format(@"
select distinct ISNULL(a.No_Month_Fees,0)+ (select  sum(ISNULL(No_month_fees,0))   from tblfeemaster where Applicant_No={1} and acadmic_year={0})
  from tbladmissionfeemaster a,tblfeemaster b
where Applicant_type='{1}' and a.Acadmic_Year={0} and a.Acadmic_Year=b.Acadmic_Year and a.Applicant_type=b.Applicant_No and a.Batch_Code=b.Batch_Code 
and a.Class_Name=b.Class_ID", AcadmicCode, studentCode);

                        string totalnoofmonth1 = operation.ExecuteScalar4Command(totalnoofmonth);

                        bussiness.TotalNoofMonth = Convert.ToDecimal(Convert.ToDecimal(12) - Convert.ToDecimal(totalnoofmonth1 == "" ? "0" : totalnoofmonth1));

                        string str4 = string.Format(@"select isbounced from tbladmissionfeemaster where isbounced=1 and acadmic_year={0}
and applicant_type='{1}'", AcadmicCode, studentCode);
                        string str5 = operation.ExecuteScalar4Command(str4);
                        if (str1 != "" && str5 == "True" && str3.ToUpper() != "TRUE")
                            bussiness.InstallmentFee = (Convert.ToDecimal(row["Net_Fee"])) - (Convert.ToDecimal(row["Fee_Paid"]));
                        else if (str3.ToUpper() != "TRUE")
                            bussiness.InstallmentFee = (Convert.ToDecimal(row["Net_Fee"])) - (Convert.ToDecimal(row["Fee_Paid"]) + Convert.ToDecimal(Installmentfee.ToString() == "" ? "0" : Installmentfee.ToString()) + Convert.ToDecimal(discountfee.ToString() == "" ? "0" : discountfee.ToString() == "null" ? "0" : discountfee.ToString()));

                        bussiness.PaidFee = Convert.ToDecimal((Convert.ToDecimal(row["Fee_Paid"]) + Convert.ToDecimal(Installmentfee.ToString() == "" ? "0" : Installmentfee.ToString()) + Convert.ToDecimal(discountfee.ToString() == "" ? "0" : discountfee.ToString() == "null" ? "0" : discountfee.ToString())));
                        string txtbalance1 = "";
                        string txtbalance2 = "";

                        string txtbalance = operation.ExecuteScalar4Command(string.Format(@" select top 1(Receipt_Amount) from tblfeemaster 
where Acadmic_Year={0} and Applicant_No={1}", AcadmicCode, bussiness.StudentCode));
                        if (txtbalance == "")
                        {
                            txtbalance1 = operation.ExecuteScalar4Command(string.Format(@"select isbounced from tbladmissionfeemaster where acadmic_year={0}
and applicant_type='{1}'", AcadmicCode, bussiness.StudentCode));
                            if (txtbalance1.ToUpper() == "TRUE")
                            {
                                txtbalance2 = operation.ExecuteScalar4Command(string.Format(@"select penalty_amount from tbladmissionfeemaster where acadmic_year={0}
and applicant_type='{1}'", AcadmicCode, bussiness.StudentCode));
                            }

                        }
                        string balance = operation.ExecuteScalar4Command(
                                       string.Format(@"select isnull(balance_amount,0) from tblfeemaster
where isbounced=1 and fee_type=9 and acadmic_year={0} and applicant_no={1}", AcadmicCode, bussiness.StudentCode));

                        bussiness.BalanceFee = Convert.ToDecimal(balance == "" || balance == null ? "0" : balance) + Convert.ToDecimal(txtbalance2 == "" || txtbalance2 == null ? "0" : txtbalance2);
                        string totalpaid = operation.ExecuteScalar4Command(string.Format(@"select isnull(
(select (Fee_Paid - (isnull(uniform_fee,0)) - (isnull(book_fee,0)*noofbookset)) from tbladmissionfeemaster where applicant_type='{1}' and acadmic_year={0}and isnull(isbounced,0)!=1),0)
+
(select isnull(sum(receipt_amount),0)+isnull(sum(discount),0) from tblfeemaster   
where convert(varchar,applicant_no)={1} and acadmic_year={0} and fee_type=9 and isnull(isbounced,0)!=1)",
    AcadmicCode, Convert.ToString(row["code"])));

                        if (Convert.ToInt32(dtadmission.Rows[0]["TrustDiscount"]) == 2)
                            discountamount = (Convert.ToDecimal(row["Discount_Fee"]) / 100) * Convert.ToDecimal(row["Total_Fee"]);

                        else if (Convert.ToInt32(dtadmission.Rows[0]["TrustDiscount"]) == 1)
                            discountamount = Convert.ToDecimal(row["Discount_Fee"] == "" ? "0.00" : row["Discount_Fee"]);
                        else
                            discountamount = 0;
                        //string str1 = string.Format(@"select total_fee from tbladmssionfeemaster where acadmic_year={0}and applicant_type='{1}'", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToString(row["student_code"]));
                        if (Convert.ToInt32(row["Isdiscount"]) == 1)
                            sql1 = Convert.ToDecimal(row["Total_Fee"]) - Convert.ToDecimal(Convert.ToDecimal(discountamount) + Convert.ToDecimal(totalpaid == "" ? "0" : totalpaid)) - Convert.ToDecimal(row["Total_Fee"]);
                        else
                            sql1 = decimal.Round(Convert.ToDecimal(row["Total_Fee"]) + Convert.ToDecimal(row["penalty_amount"]) + (Convert.ToDecimal(balance == "" ? "0" : balance) - (Convert.ToDecimal(row["BITLabfee"]) * computer)) - (Convert.ToDecimal(discountamount) + Convert.ToDecimal(totalpaid == "" ? "0" : totalpaid)), 2, MidpointRounding.AwayFromZero);
                        bussiness.GrandDiscount = Convert.ToDecimal(sql1);
                        ilist.Add(bussiness);
                    }
                }
            }
        }
        catch (Exception es)
        {

        }
        return ilist;
    }

    [WebMethod]
    public static string InsertupdateFee(List<string> ilist)
    {

        string strResult = "Error";
        OperationClass operationclass = new OperationClass();
        HttpContext.Current.Session["strResult"] = null;
        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            operationclass.AcadmicYear();
        try
        {
            DateTime date = new DateTime();
            if (ilist[13] != "null" && ilist[13] != "" && ilist[13] != "dd/MM/yyyy" && ilist[13] != null)
            {
                date = DateTime.ParseExact(ilist[13], "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                ilist[13] = date.ToString("MM/dd/yyyy");
            }
            else
            {
                ilist[13] = null;
            }
            if (ilist[20] != "null" && ilist[20] != "" && ilist[20] != "dd/MM/yyyy" && ilist[20] != null)
            {
                date = DateTime.ParseExact(ilist[20], "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                ilist[20] = date.ToString("MM/dd/yyyy");
            }
            else
            {
                ilist[20] = null;
            }
            string insertstatement = "";
            if (ilist[17] == "1")
            {
                Int32 ReceiptNo = Convert.ToInt32(operationclass.ExecuteScalar4Command(string.Format(@"select isnull(max(receipt_no),0)+1 from tblfeemaster where 
acadmic_year={0} ", System.Convert.ToInt32(HttpContext.Current.Session["Year"]))));

                if (ilist[31]=="")
                {
                    ilist[31] = "0";
                }
                if (ilist[32] == "")
                {
                    ilist[32] = "0";
                }

                insertstatement = string.Format(@"insert into tblfeemaster(
Acadmic_Year,Applicant_No,GR_Number,Batch_Code,Class_ID,Division,Roll_Number,Receipt_Amount,Particulars,Fee_Type,Due_Date,
Cheque_Date,Cheque_DD_No,Bank_Name,Branch,Created_On,Created_By,
No_month_fees,Nofocompmonth,ispaid,receipt_no,penalty_amount,installmentfee,ExamFee,computer_fee,term_fee_II,Month_Fee,Exams,latefee,discount,term_fee_I,
currency,balance_amount,PreviousInstallment,paymentmode)
values({0},{1},'{2}','{3}','{4}','{5}',{6},{7},'','{8}','{9}','{10}','{11}','{12}','{13}',
'{14}',
{15},{16},{17},{18},{19},{20},{21},{22},{23},{24},{25},'{26}',{27},{28},{29},'{30}','{31}',{32},{33}) 
select {19}", Convert.ToInt32(HttpContext.Current.Session["year"]), ilist[1], ilist[2], ilist[3].Trim(), ilist[4].Trim(), ilist[5].Trim(), ilist[6], ilist[7], ilist[26],
            ilist[21], ilist[13], ilist[14], ilist[15], ilist[16], ilist[20], Convert.ToInt32(HttpContext.Current.Session["UserID"]), ilist[18], ilist[19], ilist[24],
            ReceiptNo, ilist[25] == "" ? "0" : ilist[25],
             ilist[8], ilist[9], ilist[11], ilist[32], ilist[12]//25
             , ilist[27], ilist[28], ilist[30], ilist[31], ilist[33], ilist[23] == "" ? "0" : ilist[23], ilist[34], ilist[35]);

                strResult = operationclass.ExecuteScalar4Command(insertstatement);

                if (Convert.ToInt32(strResult) == Convert.ToInt32(ReceiptNo))
                {
                    HttpContext.Current.Session["strResult"] = strResult;
                    insertstatement = string.Format(@"update tblfeemaster set balance_amount={0} where Acadmic_Year={1} and isbounced=1 and Fee_Type=9 and 
                            applicant_no={2} select {3} ", ilist[23] == "" ? "0" : ilist[23], Convert.ToInt32(HttpContext.Current.Session["Year"]), ilist[1], ReceiptNo);

                    strResult = operationclass.ExecuteScalar4Command(insertstatement);
                    //addTOSessionMobile(ilist[29], ilist[7]);
                }
            }
            else
            {
                decimal discou = 0;
                if (ilist[30] == "")
                {
                    discou = 0;
                }
                else
                {
                    discou = Convert.ToDecimal(ilist[30]);
                }
                insertstatement = string.Format(@"update tblfeemaster set 
Applicant_No={1},GR_Number='{2}',Batch_Code='{3}',Roll_Number={4},Receipt_Amount={5},Nofocompmonth='{6}',Fee_Type=9,latefee='{8}',
Cheque_Date='{9}',Cheque_DD_No={10},Bank_Name='{11}',Branch='{12}',Modified_On=getdate(),modified_By={13},Class_ID='{14}',Division='{15}',
No_month_fees={16},computer_fee={17},term_fee_II={27},Month_Fee={19},installmentfee={20},ExamFee={21},Exams='{22}',Penalty_amount='{23}',discount={25},term_fee_I={26},currency='{29}'
,Created_on='{30}',paymentmode={31} where receipt_no={24} AND fee_type=9 and acadmic_year={0} select {24}", Convert.ToInt32(HttpContext.Current.Session["year"]), ilist[1], ilist[2], ilist[3],
                                                                      ilist[6], ilist[7], ilist[19], ilist[26] == "" ? "9" : ilist[26], ilist[28], ilist[13], ilist[14] == "" ? "0" : ilist[14], ilist[15], ilist[16],
                                        Convert.ToInt32(HttpContext.Current.Session["UserID"]), ilist[4].Trim(), ilist[5].Trim(),
                                        ilist[18], ilist[11], ilist[10], ilist[12], ilist[8], ilist[9], ilist[27], ilist[25]==""?"0":ilist[25], ilist[0], discou, ilist[31], ilist[32],
ilist[2], ilist[33], ilist[20], ilist[35]);





                strResult = operationclass.ExecuteScalar4Command(insertstatement);

                if (strResult == ilist[0])
                {
                    //addTOSessionMobile(ilist[29], ilist[7]);
                }
            }
        }
        catch (Exception es)
        {

        }
        return strResult;
    }
//    [WebMethod]
//    public static string InsertupdateFee(List<string> ilist)
//    {

//        string strResult = "Error";
//        OperationClass operationclass = new OperationClass();

//        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
//            operationclass.AcadmicYear();
//        try
//        {
//            DateTime date = new DateTime();
//            if (ilist[13] != "null" && ilist[13] != "" && ilist[13] != "dd/MM/yyyy" && ilist[13] != null)
//            {
//                date = DateTime.ParseExact(ilist[13], "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
//                ilist[13] = date.ToString("MM/dd/yyyy");
//            }
//            else
//            {
//                ilist[13] = null;
//            }
//            if (ilist[20] != "null" && ilist[20] != "" && ilist[20] != "dd/MM/yyyy" && ilist[20] != null)
//            {
//                //    if (ilist[17] == "1")
//                //    {
//                //        date = DateTime.ParseExact(ilist[20], "MM/dd/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
//                //        ilist[20] = date.ToString("MM/dd/yyyy");
//                //    }
//                //    else
//                //    {
//                date = DateTime.ParseExact(ilist[20], "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
//                ilist[20] = date.ToString("MM/dd/yyyy");
//                // }
//            }
//            else
//            {
//                ilist[20] = null;
//            }
//            string insertstatement = "";
//            if (ilist[17] == "1")
//            {
//                Int32 ReceiptNo = Convert.ToInt32(operationclass.ExecuteScalar4Command(string.Format(@"select isnull(max(receipt_no),0)+1 from tblfeemaster where 
//acadmic_year={0} ", System.Convert.ToInt32(HttpContext.Current.Session["Year"]))));

//                //                insertstatement = string.Format(@"insert into tblfeemaster(
//                //Acadmic_Year,Applicant_No,GR_Number,Batch_Code,Class_ID,Division,Roll_Number,Receipt_Amount,Particulars,Fee_Type,Due_Date,
//                //Cheque_Date,Cheque_DD_No,Bank_Name,Branch,Created_On,Created_By,
//                //No_month_fees,Nofocompmonth,ispaid,receipt_no,penalty_amount,installmentfee,ExamFee,computer_fee,term_fee_II,Month_Fee,Exams,latefee,discount,term_fee_I,fivehundred,onethousand,twothousand)
//                //values({0},{1},'{2}','{3}','{4}','{5}',{6},{7},'','{8}','{9}','{10}','{11}','{12}','{13}',
//                //'{14}',
//                //{15},{16},{17},{18},{19},{20},{21},{22},{23},{24},{25},'{26}',{27},{28},{29},'{30}','{31}','{32}') 
//                //select {19}", Convert.ToInt32(HttpContext.Current.Session["year"]), ilist[1], ilist[2], ilist[3].Trim(), ilist[4].Trim(), ilist[5].Trim(), ilist[6], ilist[7], ilist[26], ilist[21],
//                //            ilist[13], ilist[14], ilist[15], ilist[16], ilist[20], Convert.ToInt32(HttpContext.Current.Session["UserID"]), ilist[18], ilist[19], ilist[24], ReceiptNo, ilist[25],
//                //            ilist[8], ilist[9], ilist[11], ilist[32], ilist[12], ilist[27], ilist[28], ilist[30], ilist[31], ilist[33], ilist[34], ilist[35]);

//                insertstatement = string.Format(@"insert into tblfeemaster(
//Acadmic_Year,Applicant_No,GR_Number,Batch_Code,Class_ID,Division,Roll_Number,Receipt_Amount,Particulars,Fee_Type,Due_Date,
//Cheque_Date,Cheque_DD_No,Bank_Name,Branch,Created_On,Created_By,
//No_month_fees,Nofocompmonth,ispaid,receipt_no,penalty_amount,installmentfee,ExamFee,computer_fee,term_fee_II,Month_Fee,Exams,latefee,discount,term_fee_I,currency,Discount_Note,paymentmode,txtcard,txtcardDate,txtCbank)
//values({0},{1},'{2}','{3}','{4}','{5}',{6},{7},'','{8}','{9}','{10}','{11}','{12}','{13}',
//'{14}',
//{15},{16},{17},{18},{19},{20},{21},{22},{23},{24},{25},'{26}',{27},{28},{29},'{30}','{31}',{32},'{33}','{34}','{35}') 
//select {19}", Convert.ToInt32(HttpContext.Current.Session["year"]), ilist[1], ilist[2], ilist[3].Trim(), ilist[4].Trim(), ilist[5].Trim(), ilist[6], ilist[7], ilist[26], ilist[21],
//             ilist[13], ilist[14], ilist[15], ilist[16], ilist[20], Convert.ToInt32(HttpContext.Current.Session["UserID"]), ilist[18], ilist[19], ilist[24], ReceiptNo, ilist[25],
//             ilist[8], ilist[9], ilist[11], ilist[32], ilist[12], ilist[27], ilist[28], ilist[30], ilist[31], ilist[33], ilist[34], ilist[35], ilist[36], ilist[37], ilist[38]);

//                strResult = operationclass.ExecuteScalar4Command(insertstatement);

//                if (Convert.ToInt32(strResult) == Convert.ToInt32(ReceiptNo))
//                {
//                    insertstatement = string.Format(@"update tblfeemaster set balance_amount={0} where Acadmic_Year={1} and isbounced=1 and Fee_Type=9 and 
//                            applicant_no={2} select {3} ", ilist[23]=="" ?"0":ilist[23], Convert.ToInt32(HttpContext.Current.Session["Year"]), ilist[1], ReceiptNo);

//                    strResult = operationclass.ExecuteScalar4Command(insertstatement);
//                    //addTOSessionMobile(ilist[29], ilist[7]);
//                }
//            }
//            else
//            {
//                decimal discou = 0;
//                if (ilist[30] == "")
//                {
//                    discou = 0;
//                }
//                else
//                {
//                    discou = Convert.ToDecimal(ilist[30]);
//                }
//                insertstatement = string.Format(@"update tblfeemaster set 
//Applicant_No={1},GR_Number='{2}',Batch_Code='{3}',Roll_Number={4},Receipt_Amount={5},Nofocompmonth='{6}',Fee_Type=9,latefee='{8}',
//Cheque_Date='{9}',Cheque_DD_No={10},Bank_Name='{11}',Branch='{12}',Modified_On=getdate(),modified_By={13},Class_ID='{14}',Division='{15}',
//No_month_fees={16},computer_fee={17},term_fee_II={27},Month_Fee={19},installmentfee={20},ExamFee={21},Exams='{22}',Penalty_amount='{23}',discount={25},term_fee_I={26},currency='{29}',Discount_Note='{31}'
//,Created_on='{30}',paymentmode={32},txtcard='{33}',txtcardDate='{34}',txtCbank='{35}' where receipt_no={24} AND fee_type=9 and acadmic_year={0} select {24}", Convert.ToInt32(HttpContext.Current.Session["year"]), ilist[1], ilist[2], ilist[3],
//                                                                      ilist[6], ilist[7], ilist[19], ilist[26] == "" ? "9" : ilist[26], ilist[28], ilist[13], ilist[14] == "" ? "0" : ilist[14], ilist[15], ilist[16],
//                                        Convert.ToInt32(HttpContext.Current.Session["UserID"]), ilist[4].Trim(), ilist[5].Trim(),
//                                               ilist[18], ilist[11], ilist[10], ilist[12], ilist[8], ilist[9], ilist[27], ilist[25], ilist[0], discou, ilist[31], ilist[32],
//ilist[2], ilist[33], ilist[20], ilist[34], ilist[35], ilist[36], ilist[37], ilist[38]);





//                strResult = operationclass.ExecuteScalar4Command(insertstatement);

//                if (strResult == ilist[0])
//                {
//                    //addTOSessionMobile(ilist[29], ilist[7]);
//                }
//            }
//        }
//        catch (Exception es)
//        {

//        }
//        return strResult;
//    }

    [WebMethod]
    public static List<BusinessEntities> GetdetailsOnStudentEnter(string student)
    {
        OperationClass operation = new OperationClass();

        Int32 CompMonth = 0, TuitMonth = 0;
        decimal Termfee = 0, Installmentfee = 0, TermfeeI = 0;
        decimal discountamount = 0;
        decimal sql1 = 0;
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        string Receipt = Convert.ToString(HttpContext.Current.Session["Receipt_No"]);
        string AcadmicCode = Convert.ToString(HttpContext.Current.Session["Year"]);
        string studentCode = Convert.ToString(HttpContext.Current.Session["StudentCode"]);
        try
        {
            string condition = "", Exams = "", Exam = ""; decimal discountfee = 0; string[] Exm12; Int32 Exax = 0;
            if (studentCode.Trim() != "")
            {
                if (studentCode.ToLower() != "new")
                {
                    condition = condition + " and student_code =" + studentCode.ToLower().Trim();
                }
                string ReceiptNo = operation.ExecuteScalar4Command(string.Format
                (@"SELECT top 1 receipt_no FROM tblfeemaster where fee_type=9 and applicant_no={0} and acadmic_year={1} order by applicant_no desc",
                studentCode, AcadmicCode));

                string sqlTution = string.Format(@"select distinct student_code code,upper(A.Name) Name ,upper(a.Father_Name) Father_Name, upper(a.Surname) Surname,a.currency,
upper(a.GR_Number) GR_Number,Class_Name,batchcode,a.division,a.Roll_Number,isnull(Isdiscount,0) Isdiscount,isnull(b.Term_FeeI,0) BTerm_FeeI,isnull(b.Term_FeeII,0) BTerm_FeeII,isnull(b.ITLabfee,0) BITLabfee,
b.Month_Fee BMonth_Fee,isnull(b.bookfee,0) Bbookfee,isnull(a.Term_Fee_I,0) TermFeeI,isnull(a.Term_Fee_II,0) TermFeeII,a.Exam,No_Month_Fees,Discount_Month,isnull(b.Total_fee,0) BTotal_fee,
ISNULL(a.Net_Fee,0) Net_Fee,ISNULL(a.Total_Fee,0) Total_Fee,isnull(a.Discount_Fee,0) Discount_Fee,ISNULL(a.TrustDiscount,0) TrustDiscount,ISNULL(a.Noofcomputermonth,0) Nocomputermonth,
(ISNULL(a.Fee_Paid,0) - (ISNULL(a.noofbookset,0) * ISNULL(a.Book_fee,0)) + (ISNULL(a.uniform_fee,0))) Fee_Paid,ISNULL(b.Noofcomputermonth,0) Noofcomputermonth,
case when Father_Mobile_number>9  then Father_Mobile_number else '' end 'Fatherno',
case	 when Mother_Mobile_Number>9 then Mother_Mobile_Number else '' end 'Motherno',
case	 when Self_Moblie_Number>9 then Self_Moblie_Number else '' end 'Selfno'  ,isnull(a.penalty_amount,0)penalty_amount
from tbladmissionfeemaster a,tblbatchmaster b,tblstudentmaster c 
where a.applicant_type=convert(varchar,student_code) and convert(varchar,a.batch_code)=convert(varchar,b.batchcode) 
and a.acadmic_year={1} and a.Acadmic_Year=b.Acadmic_Year and isnull(iscancelled,0)=0 {0} and 
a.class_name=b.batch_for", condition, AcadmicCode);

                DataTable dtadmission = operation.GetTable4Command(sqlTution);
                if (dtadmission.Rows.Count > 0)
                {
                    foreach (DataRow row in dtadmission.Rows)
                    {
                        BusinessEntities bussiness = new BusinessEntities();

                        DataTable Feemaster = operation.GetTable4Command(string.Format(@"select distinct applicant_no,
(select ISNULL(SUM(No_month_fees),0) from tblfeemaster where Applicant_No={1} and Fee_Type=9 and Acadmic_Year={0} and ISNULL(IsBounced,0)=0) NoTuition,
(select ISNULL(SUM(nofocompmonth),0) from tblfeemaster where Applicant_No={1} and Fee_Type=9 and Acadmic_Year={0} and ISNULL(IsBounced,0)=0) NoComputer,
(select ISNULL(SUM(installmentfee),0) from tblfeemaster where Applicant_No={1} and Fee_Type=9 and Acadmic_Year={0} and ISNULL(IsBounced,0)=0) Installmntfee,
(select ISNULL(SUM(term_fee_I),0) from tblfeemaster where Applicant_No={1} and Fee_Type=9 and Acadmic_Year={0} and ISNULL(IsBounced,0)=0) TermFeeI,
(select ISNULL(SUM(term_fee_II),0) from tblfeemaster where Applicant_No={1} and Fee_Type=9 and Acadmic_Year={0} and ISNULL(IsBounced,0)=0) TermFee,
(select min(ISNULL(Exams,0)) from tblfeemaster where Applicant_No={1} and Fee_Type=9 and Acadmic_Year={0} and ISNULL(IsBounced,0)=0) Exam1,
(select max(ISNULL(Exams,0)) from tblfeemaster where Applicant_No={1} and Fee_Type=9 and Acadmic_Year={0} and ISNULL(IsBounced,0)=0) Exam2
from tblfeemaster where Fee_Type=9 and 
Acadmic_Year={0} and Applicant_No={1} and ISNULL(IsBounced,0)=0", AcadmicCode, Convert.ToString(row["code"])));
                        if (Feemaster.Rows.Count > 0)
                        {
                            foreach (DataRow rows in Feemaster.Rows)
                            {
                                CompMonth = Convert.ToInt32(rows["NoComputer"] == "" ? "0" : rows["NoComputer"]);
                                TuitMonth = Convert.ToInt32(rows["NoTuition"] == "" ? "0" : rows["NoTuition"]);
                                TermfeeI = Convert.ToDecimal(rows["TermFeeI"] == "" ? "0" : rows["TermFeeI"]);
                                Termfee = Convert.ToDecimal(rows["TermFee"] == "" ? "0" : rows["TermFee"]);

                                Installmentfee = Convert.ToDecimal(rows["Installmntfee"] == "" ? "0" : rows["Installmntfee"]);
                                Exams = Convert.ToString(rows["Exam1"] == rows["Exam2"] ? rows["Exam1"] : rows["Exam1"] != rows["Exam2"] ? Convert.ToString(rows["Exam1"] + "," + rows["Exam2"]) : rows["Exam1"]);
                            }
                        }
                        else
                        {
                            CompMonth = 0; TuitMonth = 0; Installmentfee = 0; Termfee = 0; Exams = "0";
                        }
                        bussiness.StudentCode = Convert.ToString(row["code"]).ToLower();
                        bussiness.Name = Convert.ToString(row["Name"]);
                        bussiness.FatherName = Convert.ToString(row["Father_name"]);
                        bussiness.SurName = Convert.ToString(row["surname"]);
                        bussiness.GRNumber = Convert.ToString(row["GR_Number"]);
                        bussiness.strClass = Convert.ToString(row["class_Name"]);
                        bussiness.BatchCode = Convert.ToString(row["batchcode"]);
                        bussiness.Division = Convert.ToString(row["division"]);
                        bussiness.Isselected = Convert.ToBoolean(row["Isdiscount"]);
                        bussiness.MinMarks = Convert.ToString(row["Discount_Month"]);
                        bussiness.RollNumber = Convert.ToInt32(row["Roll_Number"]);
                        bussiness.num = Convert.ToInt32(row["Isdiscount"]);
                        bussiness.DiscountMonth = Convert.ToInt32(row["Discount_Month"]);
                        //bussiness.PaidFee = Convert.ToDecimal(row["Fee_Paid"]);

                        bussiness.BMonthfee = Convert.ToDecimal(row["BMonth_Fee"]);
                        bussiness.Month = Convert.ToInt32(Convert.ToInt32(row["No_Month_Fees"]) + Convert.ToInt32(TuitMonth));
                        bussiness.TermFee1 = Convert.ToDecimal(row["BTerm_FeeI"]) - Convert.ToDecimal(Convert.ToDecimal(row["TermFeeI"]) + Convert.ToDecimal(TermfeeI.ToString() == "" ? "0" : TermfeeI.ToString()));
                        bussiness.BTermFee = Convert.ToDecimal(row["BTerm_FeeII"]) - Convert.ToDecimal(Convert.ToDecimal(row["TermFeeII"]) + Convert.ToDecimal(Termfee.ToString() == "" ? "0" : Termfee.ToString()));
                        bussiness.BExamFee = Convert.ToDecimal(row["Bbookfee"]);

                        string sph = "", fph = "", mph = "", call = "";

                        sph = Convert.ToString(row["Selfno"] == "" ? "0" : row["Selfno"] == null ? "0" : row["Selfno"]);
                        fph = Convert.ToString(row["Fatherno"] == "" ? "0" : row["Fatherno"] == null ? "0" : row["Fatherno"]);
                        mph = Convert.ToString(row["Motherno"] == "" ? "0" : row["Motherno"] == null ? "0" : row["Motherno"]);

                        call = sph != "0" && fph != "0" && mph != "0" ? call = sph + "," + fph + "," + mph :
                               sph != "0" && fph != "0" && mph == "0" ? call = sph + "," + fph :
                               sph != "0" && fph == "0" && mph != "0" ? call = sph + "," + mph :
                               sph == "0" && fph != "0" && mph != "0" ? call = fph + "," + mph : sph;
                        bussiness.SelfMobile = call;
                        #region Computer
                        bussiness.BComputerFee = Convert.ToDecimal(row["BITLabfee"]);
                        bussiness.ComputerMonth = Convert.ToInt32(Convert.ToInt32(row["Nocomputermonth"]) + Convert.ToInt32(CompMonth));
                        int computer = 0;
                        if (Convert.ToInt32(row["Noofcomputermonth"]) == 1)
                        {
                            bussiness.ComputerDuration = 12;
                            bussiness.RollNumber1 = Convert.ToInt32(Convert.ToInt32(row["Nocomputermonth"]) + Convert.ToInt32(CompMonth));
                            computer = 12;
                        }
                        else if (Convert.ToInt32(row["Noofcomputermonth"]) == 2)
                        {
                            bussiness.ComputerDuration = 4;
                            bussiness.RollNumber1 = Convert.ToInt32(Convert.ToInt32(row["Nocomputermonth"]) + Convert.ToInt32(CompMonth)) * 3;
                            computer = 4;
                        }
                        else if (Convert.ToInt32(row["Noofcomputermonth"]) == 3)
                        {
                            bussiness.ComputerDuration = 2;
                            bussiness.RollNumber1 = Convert.ToInt32(Convert.ToInt32(row["Nocomputermonth"]) + Convert.ToInt32(CompMonth)) * 6;
                            computer = 2;
                        }
                        else if (Convert.ToInt32(row["Noofcomputermonth"]) == 4)
                        {
                            bussiness.ComputerDuration = 1;
                            bussiness.RollNumber1 = Convert.ToInt32(Convert.ToInt32(row["Nocomputermonth"]) + Convert.ToInt32(CompMonth)) * 12;
                            computer = 1;
                        }
                        else
                            bussiness.ComputerDuration = 0;

                        #endregion

                        #region EXam
                        Exam = Convert.ToString(row["Exam"]);
                        string[] Exm2 = Exams.Split(',');
                        string[] Exm1 = Exam.Split(',');
                        Exm12 = Exm2.Concat(Exm1).ToArray();
                        foreach (string pqr in Exm12)
                        {
                            if (pqr.Trim() == "1")
                                Exax = 1;
                            else if (pqr.Trim() == "2")
                                Exax = 2;
                        }
                        bussiness.ExamType = Convert.ToString(Exax);

                        #endregion

                        if (Convert.ToInt32(row["TrustDiscount"]) == 1)
                            discountfee = Convert.ToInt32(row["Discount_Fee"]);
                        else if (Convert.ToInt32(row["TrustDiscount"]) == 2)
                            discountfee = (Convert.ToDecimal(row["Discount_Fee"]) / 100) * Convert.ToDecimal(row["BTotal_fee"]);
                        else
                            discountfee = 0;
                        string str3 = "";
                        string str = string.Format(@"select top 1(convert(varchar,created_on,103))date from tblfeemaster  
                        where applicant_no='{0}' and acadmic_year={1}", studentCode, AcadmicCode);
                        string str1 = operation.ExecuteScalar4Command(str);
                        if (str1 == "")
                        {
                            string str2 = string.Format(@"select isbounced from tbladmissionfeemaster where isbounced=1 and acadmic_year={0}
and applicant_type='{1}'", AcadmicCode, studentCode);
                            str3 = operation.ExecuteScalar4Command(str2);
                            if (str3 == "True")
                                bussiness.InstallmentFee = Convert.ToDecimal(dtadmission.Rows[0]["Fee_Paid"]);
                            else
                                bussiness.InstallmentFee = (Convert.ToDecimal(row["Net_Fee"]) - (Convert.ToDecimal(row["Fee_Paid"]) + Convert.ToDecimal(Installmentfee.ToString() == "" ? "0" : Installmentfee.ToString()) + Convert.ToDecimal(discountfee.ToString() == "" ? "0" : discountfee.ToString() == "null" ? "0" : discountfee.ToString())));
                        }

                        string str4 = string.Format(@"select isbounced from tbladmissionfeemaster where isbounced=1 and acadmic_year={0}
and applicant_type='{1}'", AcadmicCode, studentCode);
                        string str5 = operation.ExecuteScalar4Command(str4);
                        if (str1 != "" && str5 == "True" && str3.ToUpper() != "TRUE")
                            bussiness.InstallmentFee = (Convert.ToDecimal(row["Net_Fee"])) - (Convert.ToDecimal(row["Fee_Paid"]));
                        else if (str3.ToUpper() != "TRUE")
                            bussiness.InstallmentFee = (Convert.ToDecimal(row["Net_Fee"])) - (Convert.ToDecimal(row["Fee_Paid"]) + Convert.ToDecimal(Installmentfee.ToString() == "" ? "0" : Installmentfee.ToString()) + Convert.ToDecimal(discountfee.ToString() == "" ? "0" : discountfee.ToString() == "null" ? "0" : discountfee.ToString()));

                        bussiness.PaidFee = Convert.ToDecimal((Convert.ToDecimal(row["Fee_Paid"]) + Convert.ToDecimal(Installmentfee.ToString() == "" ? "0" : Installmentfee.ToString()) + Convert.ToDecimal(discountfee.ToString() == "" ? "0" : discountfee.ToString() == "null" ? "0" : discountfee.ToString())));
                        string txtbalance1 = "";
                        string txtbalance2 = "";
                        string txtbalance = operation.ExecuteScalar4Command(string.Format(@" select top 1(Receipt_Amount) from tblfeemaster 
where Acadmic_Year={0} and Applicant_No={1}", AcadmicCode, bussiness.StudentCode));
                        if (txtbalance == "")
                        {
                            txtbalance1 = operation.ExecuteScalar4Command(string.Format(@"select isbounced from tbladmissionfeemaster where acadmic_year={0}
and applicant_type='{1}'", AcadmicCode, bussiness.StudentCode));
                            if (txtbalance1.ToUpper() == "TRUE")
                            {
                                txtbalance2 = operation.ExecuteScalar4Command(string.Format(@"select penalty_amount from tbladmissionfeemaster where acadmic_year={0}
and applicant_type='{1}'", AcadmicCode, bussiness.StudentCode));
                            }

                        }
                        string balance = operation.ExecuteScalar4Command(
                                       string.Format(@"select isnull(balance_amount,0) from tblfeemaster
where isbounced=1 and fee_type=9 and acadmic_year={0} and applicant_no={1}", AcadmicCode, bussiness.StudentCode));

                        bussiness.BalanceFee = Convert.ToDecimal(balance == "" || balance == null ? "0" : balance) + Convert.ToDecimal(txtbalance2 == "" || txtbalance2 == null ? "0" : txtbalance2);
                        string totalpaid = operation.ExecuteScalar4Command(string.Format(@"select isnull(
(select (Fee_Paid - (isnull(uniform_fee,0)) - (isnull(book_fee,0)*noofbookset)) from tbladmissionfeemaster where applicant_type='{1}' and acadmic_year={0}and isnull(isbounced,0)!=1),0)
+
(select isnull(sum(receipt_amount),0)+isnull(sum(discount),0) from tblfeemaster   
where convert(varchar,applicant_no)={1} and acadmic_year={0} and fee_type=9 and isnull(isbounced,0)!=1)",
    Convert.ToInt32(HttpContext.Current.Session["year"]), Convert.ToString(row["code"])));

                        if (Convert.ToInt32(dtadmission.Rows[0]["TrustDiscount"]) == 2)
                            discountamount = (Convert.ToDecimal(row["Discount_Fee"]) / 100) * Convert.ToDecimal(row["Total_Fee"]);

                        else if (Convert.ToInt32(dtadmission.Rows[0]["TrustDiscount"]) == 1)
                            discountamount = Convert.ToDecimal(row["Discount_Fee"] == "" ? "0.00" : row["Discount_Fee"]);
                        else
                            discountamount = 0;
                        //string str1 = string.Format(@"select total_fee from tbladmssionfeemaster where acadmic_year={0}and applicant_type='{1}'", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToString(row["student_code"]));
                        if (Convert.ToInt32(row["Isdiscount"]) == 1)
                            sql1 = Convert.ToDecimal(row["Total_Fee"]) - Convert.ToDecimal(Convert.ToDecimal(discountamount) + Convert.ToDecimal(totalpaid == "" ? "0" : totalpaid)) - Convert.ToDecimal(row["Total_Fee"]);
                        else
                            sql1 = decimal.Round(Convert.ToDecimal(row["Total_Fee"]) + Convert.ToDecimal(row["penalty_amount"]) + (Convert.ToDecimal(balance == "" ? "0" : balance) - (Convert.ToDecimal(row["BITLabfee"]) * computer)) - (Convert.ToDecimal(discountamount) + Convert.ToDecimal(totalpaid == "" ? "0" : totalpaid)), 2, MidpointRounding.AwayFromZero);
                        bussiness.GrandDiscount = Convert.ToDecimal(sql1);
                        ilist.Add(bussiness);
                    }
                }
            }
        }
        catch (Exception es)
        {

        }
        return ilist;
    }

    [WebMethod]
    public static void ViewFile(string ReceiptNo, string Tmonth, string Cmonth)
    {
        try
        {
            OperationClass operationclass = new OperationClass();
            string Month = "";
            ReceiptNo = Convert.ToString(HttpContext.Current.Session["strResult"]);
            string AcadmicCode = Convert.ToString(HttpContext.Current.Session["Year"]);
            string Receipt = Convert.ToString(ReceiptNo);
            DataTable dt = operationclass.GetTable4Command(string.Format(@"select distinct Receipt_no Receiptno,Applicant_no 'code',upper(SurName+' '+Name+' '+Father_Name+' ') as 'Name',
a.Roll_Number RollNumber,case when isnull(a.Gr_Number,0)=0 then 'N.A' else a.Gr_Number end 'GRNumber',a.class_id 'Class',isnull(upper(a.Division),'') division,isnull(latefee,0) latefee,a.currency,
case when ltrim(rtrim(Cheque_DD_No))='null' then '0' else isnull(Cheque_DD_No,'0') end cno,convert(varchar(12),Cheque_date,103) cdate,isnull(a.term_fee_I,0) term_fee_I,isnull(a.term_fee_II,0) term_fee_II,
a.month_fee,isnull(a.computer_fee,0) computer_fee,ISNULL(a.ExamFee,0) ExamFee,isnull(a.installmentfee,0) installmentfee,No_Month_Fees,ISNULL(a.Nofocompmonth,0) Noofcompmonth,Receipt_Amount 'TotalFee',Receipt_Amount 'PaidFee',
isnull(a.balance_Amount,0) 'Balance',convert(varchar,a.Created_On,103) date,Penalty_Amount,b.month_fee 'MonthFee',isnull(Bank_Name,'') bank,isnull(Branch,'') Branch,upper(companyname) SchoolName,
g.address,case when ISNULL(a.Modified_By,'')!='' then a.Modified_By else a.Created_By end 'user' ,a.Discount,g.phonenumber,a.batch_code,a.paymentmode
from tblfeemaster a,tblbatchmaster b,tblcompanymaster g,tblclassmaster c,tblstudentmaster d,tblUserMaster k 
where applicant_no=student_code and b.Acadmic_Year=c.Acadmic_Year and a.Acadmic_Year=b.Acadmic_Year and a.class_id=b.batch_for and  
a.acadmic_year=g.companycode and a.Class_ID=c.Class_name and fee_type=9 and receipt_no={0} and a.acadmic_year={1}",
                                           Receipt, AcadmicCode));

            ParentsLogin_Feeentryforstudent sdsds = new ParentsLogin_Feeentryforstudent();

            HttpContext.Current.Session["FileName"] = sdsds.createTextFileFeeReceipt(dt, "FeeReceiptonline", "Fees Receipt", Tmonth, Cmonth);
            SendReceiptONMail(dt.Rows[0]["code"].ToString(), Receipt, "FeeReceiptonline");
        }
        catch (Exception)
        {

            throw;
        }
    }


    public object createTextFileFeeReceipt(DataTable dt, string FileName, string HeaderName, string Tmonth, string Cmonth)
    {
        try
        {
            OperationClass operation = new OperationClass();
            if (!Directory.Exists(HttpContext.Current.Server.MapPath("../reportfiles/" + "Admin")))
                Directory.CreateDirectory(HttpContext.Current.Server.MapPath("../reportfiles/" + "Admin"));

            FileInfo ff = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles") + "Admin" + "/" + FileName + ".html");
            if (ff.Exists)
                ff.Delete();
            StringBuilder sb = new StringBuilder();

            DataTable orgdt = operation.GetTable4Command("Select * from tblOrgMaster");


            sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            sb.Append("<BR>");
            if (dt.Rows.Count < 65536)
            {

                string address = Convert.ToString(dt.Rows[0]["address"]);
                var str = address.Split(','); string a = "", b = "";
                for (int ie = 0; ie < str.Length; ie++)
                {
                    if (ie > 2)
                        b = b + " " + str[ie];
                    else if (ie < 3)
                        a = a + " " + str[ie];
                }
                sb.Append("<header valign='top'>");
                sb.Append("<Table border='0' cellspacing='0' cellpadding='0' style='font-size:10.5pt; font-family:calibri; width:100%;background:white;'>");
                sb.Append("<Tr><Td align='right' rowspan='4' style='margin:0px;'>");
                //                if (Convert.ToString(dt.Rows[0]["computer_fee"]) != "0.00")
                //                {

                //                    sb.Append(@"<Td style='text-align:center;margin:0px; '><font style='font-size:algerian; marin:0px;'></font><br/>
                //<font style='font-size:12.0pt; color:blue; font-family:cooper black; marin:0px;'>DATATECH COMPUTER ACADEMY</font></Td>");
                //                    sb.Append("<tr><Td style='word-wrap: break-word; margin-top:0px; text-align:center;'>2, MAGAN MAHAL, SIR M.V.ROAD MUMBAI, ANDHERI(E), MUMBAI - 400 069</Td></Tr>");


                //                }

                //                else
               // {


                    sb.Append("<img style='width:85px; margin:0px; height:80px;' src=\"" + operation.MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/Picture3.png")) + "\"/></td>");
                    //sb.Append(@"<Td style='text-align:left;margin:0px; '><font style='font-size:algerian; marin:0px;'>&emsp;" + HttpContext.Current.Session["trust"].ToString() + @"</font><br/>
                    sb.Append(@"<Td style='text-align:left;margin:0px; '><font style='font-size:algerian; marin:0px;'>&emsp;&emsp;&emsp;&emsp;" + HttpContext.Current.Session["trust"].ToString() + @"</font><br/>
                    <font style='font-size:11.0pt;text-align:center; font-family:cooper black; marin:0px; color:blue;'>" + Convert.ToString(dt.Rows[0]["SchoolName"]) + "</font></Td>");
                    sb.Append("<tr><Td style='word-wrap: break-word; margin-top:0px; text-align:left;'>&emsp;&emsp;&emsp;" + System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(Convert.ToString(a)) + "</Td></Tr>");
                    sb.Append("<tr><Td style='word-wrap: break-word; margin-top:0px;'>&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;" + System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(Convert.ToString(b)) + "</Td></Tr>");
                    sb.Append("<tr><Td style='word-wrap: break-word; margin-top:0px;'>&emsp;&emsp;&emsp;&emsp;&emsp;Phone No: " + Convert.ToString(orgdt.Rows[0]["telephoneno"]) + " / " + Convert.ToString(orgdt.Rows[0]["alternateno"]) + "</Td></Tr>");
                    // sb.Append("</td></tr></Table>");
              //  }
                sb.Append("</td></tr></Table>");
                sb.Append("</header>");

                sb.Append("<Table align='center' border='0'><tr><td align='center'><font style='font-size:23px; color:red; font-family:calibri;color:red;'> &emsp;<b>FEE-RECEIPT</b></font></td></tr><tr><td align='center'>&emsp;" + dt.Rows[0]["batch_code"] + "(SECTION)</td></tr></Table>");

                //sb.Append("<Table align='center' border='0'><tr><td align='center'><font style='font-size:23px; color:red; font-family:calibri;color:red;'> &emsp;<b>FEE-RECEIPT</b></font></td></tr><tr><td align='center'>&emsp;" + dt.Rows[0]["batch_code"] + "(SECTION)</td></tr>");
                //sb.Append("<tr><td>Phone No: " + Convert.ToString(orgdt.Rows[0]["telephoneno"]) + " / " + Convert.ToString(orgdt.Rows[0]["alternateno"]) + "</td></tr></table>");

                sb.Append("<Table style='width:100%;font-family:Times New Roman;'border='0'>");

                sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td>");
                //sb.Append("<tr><td style='font-size:14.0pt; ' colspan='2'>&nbsp;Acadmic Year &emsp;:&nbsp;" + Convert.ToString(HttpContext.Current.Session["acadmicyear"]) + "</td><td style='width:18%; font-size:14.0pt; '>Date &emsp;&emsp;&nbsp;&nbsp;:&nbsp;" + Convert.ToString(dt.Rows[0]["date"]) + "</td>");
                sb.Append("<tr><td style='font-size:14.0pt;' colspan='4'>&nbsp;Academic Year&nbsp;&nbsp;&nbsp;&nbsp;:&nbsp;" + Convert.ToString(HttpContext.Current.Session["acadmicyear"]) + "&emsp;&emsp;&nbsp;Date&emsp;&emsp;&emsp;&nbsp;&nbsp;&nbsp;:" + Convert.ToString(dt.Rows[0]["date"]) + "</td>");
                sb.Append("</tr>");
                // sb.Append("<tr><td style='font-size:14.0pt; ' colspan='2'>&nbsp;Receipt No &emsp;&emsp;&nbsp;:&nbsp;" + Convert.ToString(dt.Rows[0]["ReceiptNo"]) + "</td><td style='width:189px; font-size:14.0pt; '>Student Code &nbsp;:&nbsp;" + Convert.ToString(dt.Rows[0]["code"]) + "</td></tr>");
                sb.Append("<tr><td style='font-size:14.0pt; ' colspan='1'>&nbsp;Receipt No &emsp;&emsp;&nbsp;:&nbsp;" + Convert.ToString(dt.Rows[0]["ReceiptNo"]) + "</td><td style='font-size:14.0pt;'colspan='2'>&emsp;&emsp;&emsp;&emsp;Student Code&nbsp;:&nbsp;" + Convert.ToString(dt.Rows[0]["code"]) + "</td></tr>");
                // sb.Append("<tr><td style='font-size:14.0pt; ' colspan='3'>&nbsp;Student's Name &nbsp;&emsp;:&nbsp;" + Convert.ToString(dt.Rows[0]["Name"]) + "</td></tr>");
                sb.Append("<tr><td style='font-size:13.0pt; ' colspan='3'>&nbsp;Student's Name&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;:&nbsp;&nbsp;" + Convert.ToString(dt.Rows[0]["Name"]) + "</td></tr>");
                sb.Append("<tr><td style='font-size:12.0pt;'colspan='4' >&nbsp;Class &emsp;&emsp;&emsp;&emsp;&emsp;&emsp;:&nbsp;&nbsp;" + Convert.ToString(dt.Rows[0]["class"]) + "&emsp;&emsp;&emsp;&nbsp;&nbsp;Division&emsp;&emsp;&emsp;&nbsp;&nbsp;&nbsp;:&nbsp;" + Convert.ToString(dt.Rows[0]["division"]) + "</td></tr>");
                //sb.Append("<tr><td style='font-size:11pt; ' >&nbsp;Division &emsp;&emsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;:&nbsp;" + Convert.ToString(dt.Rows[0]["division"]) + "</td><td style='width:170px; '></td><td style='width:189px; '>Roll No &emsp;:&nbsp;" + Convert.ToString(dt.Rows[0]["Rollnumber"]) + "</td></tr>");
                sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td><tr>");
                sb.Append("<tr><td colspan='2' style='font-size:14.0pt;'>&nbsp;Sr No. &emsp;Particular's</td><td style='font-size:14.0pt; width:200px;'>Amount(Rs.)</td></tr>");
                sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td></tr>");
                Int32 i = 1;
                decimal totalAmount = 0;
                if (Convert.ToString(dt.Rows[0]["Month_Fee"]) != "" && Convert.ToString(dt.Rows[0]["Month_Fee"]) != "" && Convert.ToString(dt.Rows[0]["Month_Fee"]) != "0" && Convert.ToString(dt.Rows[0]["Month_Fee"]) != "0.00")
                {
                    sb.Append("<tr><td style='width:189px; font-size:14.0pt;'>&nbsp;" + i + "&emsp;&emsp;&emsp;Month Fee</td><td style=' width:170px;font-size:14.0pt; '></td>");
                    sb.Append("<td style='width:189px; font-size:14.0pt;  text-align:left;'>&emsp;" + Convert.ToString(Convert.ToDecimal(dt.Rows[0]["Month_Fee"]) * Convert.ToInt32(dt.Rows[0]["No_Month_Fees"])).PadLeft(10, ' ') + "</td></tr>");
                    totalAmount += Convert.ToDecimal(dt.Rows[0]["Month_Fee"]) * Convert.ToInt32(dt.Rows[0]["No_Month_Fees"]);
                    i++;
                }
                if (Convert.ToString(dt.Rows[0]["term_fee_I"]) != "" && Convert.ToString(dt.Rows[0]["Term_Fee_I"]) != "" && Convert.ToString(dt.Rows[0]["Term_Fee_I"]) != "0" && Convert.ToString(dt.Rows[0]["Term_Fee_I"]) != "0.00")
                {
                    sb.Append("<tr><td style='width:189px; font-size:14.0pt; '>&nbsp;" + i + "&emsp;&emsp;&emsp;I-Term Fee</td><td style=' width:170px;font-size:14.0pt; '></td>");
                    sb.Append("<td style=' width:189px; font-size:14.0pt;  text-align:left;'>&emsp;" + Convert.ToString(Convert.ToDecimal(dt.Rows[0]["Term_Fee_I"])).PadLeft(10, ' ') + "</td></tr>");
                    totalAmount += Convert.ToDecimal(dt.Rows[0]["Term_Fee_I"]);
                    i++;
                }
                if (Convert.ToString(dt.Rows[0]["term_fee_II"]) != "" && Convert.ToString(dt.Rows[0]["Term_Fee_II"]) != "" && Convert.ToString(dt.Rows[0]["Term_Fee_II"]) != "0" && Convert.ToString(dt.Rows[0]["Term_Fee_II"]) != "0.00")
                {
                    sb.Append("<tr><td style='width:189px; font-size:14.0pt; '>&nbsp;" + i + "&emsp;&emsp;&emsp;II-Term Fee</td><td style=' width:170px;font-size:14.0pt; '></td>");
                    sb.Append("<td style=' width:189px; font-size:14.0pt;  text-align:left;'>&emsp;&nbsp;&nbsp;" + Convert.ToString(Convert.ToDecimal(dt.Rows[0]["Term_Fee_II"])).PadLeft(10, ' ') + "</td></tr>");
                    totalAmount += Convert.ToDecimal(dt.Rows[0]["Term_Fee_II"]);
                    i++;
                }
                if (Convert.ToString(dt.Rows[0]["computer_fee"]) != "" && Convert.ToString(dt.Rows[0]["computer_fee"]) != "" && Convert.ToString(dt.Rows[0]["computer_fee"]) != "0" && Convert.ToString(dt.Rows[0]["computer_fee"]) != "0.00")
                {
                    sb.Append("<tr><td style='width:189px; font-size:14.0pt; '>&nbsp;" + i + "&emsp;&emsp;&emsp;Computer Fee</td><td style=' width:170px;font-size:14.0pt; '></td>");
                    sb.Append("<td style=' width:189px; font-size:14.0pt;  text-align:left;'><font style='padding-right:120px;'>&emsp;" + Convert.ToString(Convert.ToDecimal(dt.Rows[0]["computer_fee"]) * Convert.ToInt32(dt.Rows[0]["Noofcompmonth"])).PadLeft(10, ' ') + "</font></td></tr>");
                    totalAmount += Convert.ToDecimal(dt.Rows[0]["computer_fee"]) * Convert.ToInt32(dt.Rows[0]["Noofcompmonth"]);
                    i++;
                }
                if (Convert.ToString(dt.Rows[0]["ExamFee"]) != "" && Convert.ToString(dt.Rows[0]["ExamFee"]) != "" && Convert.ToString(dt.Rows[0]["ExamFee"]) != "0" && Convert.ToString(dt.Rows[0]["ExamFee"]) != "0.00")
                {
                    sb.Append("<tr><td style='width:189px; font-size:14.0pt; '>&nbsp;" + i + "&emsp;&emsp;&emsp;Exam Fee</td><td style=' width:170px;font-size:14.0pt; '></td>");
                    sb.Append("<td style=' width:189px; font-size:14.0pt;  text-align:left;'>&emsp;" + Convert.ToString(Convert.ToDecimal(dt.Rows[0]["ExamFee"])).PadLeft(10, ' ') + "</td></tr>");
                    totalAmount += Convert.ToDecimal(dt.Rows[0]["ExamFee"]);
                    i++;
                }
                if (Convert.ToString(dt.Rows[0]["installmentfee"]) != "" && Convert.ToString(dt.Rows[0]["installmentfee"]) != "" && Convert.ToString(dt.Rows[0]["installmentfee"]) != "0" && Convert.ToString(dt.Rows[0]["installmentfee"]) != "0.00")
                {
                    sb.Append("<tr><td style='width:189px; font-size:14.0pt; '>&nbsp;" + i + "&emsp;&emsp;&emsp;Installment Fee</td><td style=' width:170px;font-size:14.0pt; '></td>");
                    sb.Append("<td style=' width:189px; font-size:14.0pt;  text-align:left;'>&emsp;" + Convert.ToString(Convert.ToDecimal(dt.Rows[0]["installmentfee"])).PadLeft(10, ' ') + "</td></tr>");
                    totalAmount += Convert.ToDecimal(dt.Rows[0]["installmentfee"]);
                    i++;
                }
                if (Convert.ToString(dt.Rows[0]["latefee"]) != "" && Convert.ToString(dt.Rows[0]["latefee"]) != "" && Convert.ToString(dt.Rows[0]["latefee"]) != "0" && Convert.ToString(dt.Rows[0]["latefee"]) != "0.00")
                {
                    sb.Append("<tr><td style='width:189px; font-size:14.0pt; '>&nbsp;" + i + "&emsp;&emsp;&emsp;Late Fee</td><td style=' width:170px;font-size:14.0pt; '></td>");
                    sb.Append("<td style=' width:189px; font-size:14.0pt;  text-align:left;'>&emsp;" + Convert.ToString(Convert.ToDecimal(dt.Rows[0]["latefee"])).PadLeft(10, ' ') + "</td></tr>");
                    totalAmount += Convert.ToDecimal(dt.Rows[0]["latefee"]);
                    i++;
                }
                if (Convert.ToString(dt.Rows[0]["Penalty_amount"]) != "0" && Convert.ToString(dt.Rows[0]["Penalty_amount"]) != "0.00" && (dt.Rows[0]["Penalty_amount"]) != "")
                {
                    sb.Append("<tr><td style='width:189px; font-size:14.0pt; '>&nbsp;" + i + "&emsp;&emsp;&emsp;Penalty Amount</td><td style=' width:170px;font-size:14.0pt; '></td>");
                    sb.Append("<td style=' width:189px; font-size:14.0pt;  text-align:left;'> &emsp;" + Convert.ToString(Convert.ToDecimal(dt.Rows[0]["Penalty_amount"])).PadLeft(10, ' ') + "</td></tr>");
                    totalAmount += Convert.ToDecimal(dt.Rows[0]["Penalty_amount"]);
                    i++;
                }
                sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td><tr>");
                sb.Append("<tr><td style='width:189px; font-size:14pt; '>Total Fees</td><td style='width:170px '></td>");
                if (Convert.ToString(dt.Rows[0]["TotalFee"]) != "0")
                {

                    // sb.Append("<td style=' width:189px; font-size:14.0pt;  text-align:left;'> &emsp;" + Convert.ToString(Convert.ToDecimal(dt.Rows[0]["TotalFee"])).PadLeft(10, ' ') + "</td></tr>");
                    sb.Append("<td style='width:189px; font-size:14.0pt; text-align:left;'> &emsp;" + Convert.ToString(totalAmount.ToString().Contains(".") == false ? totalAmount.ToString() + ".00" : totalAmount.ToString()).PadLeft(10, ' ') + "</td>");
                }
                else
                {
                    sb.Append("<td style='width:189px; font-size:14.0pt; text-align:left;'> &emsp;" + Convert.ToString(totalAmount.ToString().Contains(".") == false ? totalAmount.ToString() + ".00" : totalAmount.ToString()).PadLeft(10, ' ') + "</td>");
                }
                // sb.Append("<td style='width:189px; font-size:11pt; text-align:right;'> <font style='padding-right:120px;'>" + Convert.ToString(totaluniformbook.ToString().Contains(".") == false ? totaluniformbook.ToString() + ".00" : totaluniformbook.ToString()).PadLeft(10, ' ') + "</font></td>");

                sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td><tr>");
                sb.Append("<tr><td style='width:189px; font-size:14pt; '>Paid Fees</td><td style='width:170px '></td>");
                if (Convert.ToString(dt.Rows[0]["Discount"]) != "0")
                {

                    //sb.Append("<tr><td style='width:189px; font-size:11pt; '>&nbsp;" + i + "&emsp;&emsp;&emsp;Installment Fees</td><td style=' width:170px;font-size:11pt; '></td>");
                    sb.Append("<td style=' width:189px; font-size:14.0pt;  text-align:left;'> &emsp;" + Convert.ToString(Convert.ToDecimal(dt.Rows[0]["PaidFee"])).PadLeft(10, ' ') + "</td></tr>");
                    //sb.Append("<td style='width:189px; font-size:11pt; text-align:right;'> <font style='padding-right:120px;'>" + "0.00".PadLeft(10, ' ') + "</font></td></tr>");


                }
                else
                {
                    sb.Append("<td style='width:189px; font-size:14.0pt; text-align:left;'> &emsp;" + Convert.ToString(totalAmount.ToString().Contains(".") == false ? totalAmount.ToString() + ".00" : totalAmount.ToString()).PadLeft(10, ' ') + "</td>");
                }
                if (Convert.ToInt32(dt.Rows[0]["Discount"]).ToString() != "0")
                {
                    sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td><tr>");
                    sb.Append("<tr><td style='width:189px; font-size:14pt; '>Discount</td><td style='width:170px '></td>");
                    sb.Append("<td style=' width:189px; font-size:14.0pt;  text-align:left;'> &emsp;" + Convert.ToString(dt.Rows[0]["Discount"]) + "</td></tr>");

                    //sb.Append("<td style='width:189px; font-size:11pt; text-align:right;'> <font style='padding-right:120px;'>" + "0.00".PadLeft(10, ' ') + "</font></td></tr>");
                    //sb.Append("<td style='width:189px font-size:11pt; text-align:right;'><font style='panding-right:120px;'>" + Convert.ToString(dt.Rows[0]["Discount"]) + "</font></td>");
                }

                if (Convert.ToInt32(dt.Rows[0]["Balance"] == "" ? "0" : dt.Rows[0]["Balance"]).ToString() != "" || Convert.ToInt32(dt.Rows[0]["Balance"] == "" ? "0" : dt.Rows[0]["Balance"]).ToString() != "0" || dt.Rows[0]["Balance"] == DBNull.Value)
                {
                    sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td><tr>");
                    sb.Append("<tr><td style='width:189px; font-size:14pt; '>Balance</td><td style='width:170px '></td>");
                    sb.Append("<td style=' width:189px; font-size:14.0pt;  text-align:left;'> &emsp;" + Convert.ToString(dt.Rows[0]["Balance"] == "" ? "0" : dt.Rows[0]["Balance"]) + "</td></tr>");

                }
                else
                {
                    sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td><tr>");
                    sb.Append("<tr><td style='width:189px; font-size:14pt; '>Balance</td><td style='width:170px '></td>");
                    sb.Append("<td style=' width:189px; font-size:14.0pt;  text-align:left;'> &emsp;" + Convert.ToString(dt.Rows[0]["Balance"] == "" ? "0" : dt.Rows[0]["Balance"]) + "</td></tr>");
                }
            }
            sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td><tr>");

            if (Convert.ToString(dt.Rows[0]["cno"]) != "0" && Convert.ToString(dt.Rows[0]["cno"]) != "null" && Convert.ToString(dt.Rows[0]["cno"]) != "" && Convert.ToString(dt.Rows[0]["paymentmode"]) == "2")
            {
              //  sb.Append("<tr><td style='font-size:14.0pt;' colspan='3'>Payment Mode:&nbsp;&nbsp;&nbsp;CHEQUE</td></tr>");
             //   sb.Append("<tr><td style='font-size:14.0pt;' colspan='3'>Cheque No &emsp;&nbsp;:&emsp;" + Convert.ToString(dt.Rows[0]["cno"]).PadLeft(10, ' ') + "</td></tr>");

             //   sb.Append("<tr><td style='font-size:14.0pt;' colspan='3'>Bank Name &emsp;:&emsp;" + Convert.ToString(dt.Rows[0]["bank"]).PadLeft(10, ' ').ToUpper() + "</td></tr>");
               // if (Convert.ToString(dt.Rows[0]["Branch"]) != "")
              //      sb.Append("<tr><td style='font-size:14.0pt;' colspan='3'>Branch&emsp;&emsp;&emsp;:&emsp;" + Convert.ToString(dt.Rows[0]["Branch"]).PadLeft(10, ' ').ToUpper() + "</td></tr>");
            }
            //sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td><tr>");
            if (Convert.ToString(dt.Rows[0]["cno"]) != "0" && Convert.ToString(dt.Rows[0]["cno"]) != "null" && Convert.ToString(dt.Rows[0]["cno"]) != "" && Convert.ToString(dt.Rows[0]["paymentmode"]) == "3")
            {
                sb.Append("<tr><td style='font-size:14.0pt;' colspan='3'>Payment Mode:&nbsp;&nbsp;&nbsp;ONLINE</td></tr>");
                sb.Append("<tr><td style='font-size:14.0pt;' colspan='3'>Refrence No. &emsp;&nbsp;:&emsp;" + Convert.ToString(dt.Rows[0]["cno"]).PadLeft(10, ' ') + "</td></tr>");
                sb.Append("<tr><td style='font-size:14.0pt;' colspan='3'>Bank Name &emsp;:&emsp;" + Convert.ToString(dt.Rows[0]["bank"]).PadLeft(10, ' ').ToUpper() + "</td></tr>");
               // if (Convert.ToString(dt.Rows[0]["Branch"]) != "")
                    //sb.Append("<tr><td style='font-size:14.0pt;' colspan='3'>Branch&emsp;&emsp;&emsp;:&emsp;" + Convert.ToString(dt.Rows[0]["Branch"]).PadLeft(10, ' ').ToUpper() + "</td></tr>");
            }

            if (Convert.ToString(dt.Rows[0]["Currency"]).Length > 0)
            {
                //sb.Append("<tr><td colspan='4'>__________________________________________________________________________</td></tr>");
                sb.AppendFormat(@"<tr>
		  <td style='width:35%;font-size:14.0pt;'>Currency: </td>
		  <td style='font-size:14.0pt;' colspan='3'> {0}</td>
		
	</tr>", Convert.ToString(dt.Rows[0]["Currency"]).ToUpper().PadLeft(10, ' '));
            }

            if (Convert.ToString(dt.Rows[0]["cno"]) != "0" && Convert.ToString(dt.Rows[0]["cno"]) != "null" && Convert.ToString(dt.Rows[0]["cno"]) != "" && Convert.ToString(dt.Rows[0]["paymentmode"]) == "2")
            {
                sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td><tr>");
                //  sb.Append("<tr><td style='width:189px; font-size:14.0pt; ' colspan='3'>Note: Cheque Bounce is liable to penalty of rupees Rs.200/-</td></tr>");
               // sb.Append("<tr><td style='width:189px; font-size:14.0pt; ' colspan='3'>Note: Cheque Bounce is liable to penalty of 500/- Rs</td></tr>");
               // sb.Append("<tr><td style='width:189px; font-size:14.0pt; ' colspan='3'>Received By&emsp;&emsp;&emsp;&emsp;:&nbsp;&nbsp;" + Convert.ToString(HttpContext.Current.Session["UserName"]) + "</td></tr>");
               // sb.Append("<tr><td style='width:189px; font-size:14.0pt; ' colspan='3'>Receiver's Signature&emsp;:</td></tr>");
                //  sb.Append("<tr><td style='width:30%'colspan='3'><font style='font-size:14.0pt; font-family:Times New Roman;'>This is computer generated receipt,requires no signature.</font>");
            }

            else
            {
                sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td><tr>");
                sb.Append("<tr><td style='width:189px; font-size:14.0pt; ' colspan='3'>Received By&emsp;&emsp;&emsp;&emsp;:&nbsp;&nbsp;SELF</td></tr>");
               // sb.Append("<tr><td style='width:189px; font-size:14.0pt; ' colspan='3'>Receiver's Signature&emsp;:</td></tr>");
                // sb.Append("<tr><td style='width:30%'colspan='3'><font style='font-size:14.0pt; font-family:Times New Roman;'>This is computer generated receipt,requires no signature.</font>");
            }
            sb.Append("<br/>");

            //  sb.Append("<tr><td style='width:189px; font-size:14.0pt; ' colspan='3'>Fees is not refundable&emsp;</td></tr>");
            sb.Append("</Table>");
            using (StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + "Admin" + "/" + FileName + ".html", false))
            {
                sw.WriteLine(sb);
                sw.Close();
                sb = null;
            }

        }
        catch (Exception d)
        {

        }
        return FileName + ".html";
    }

    [WebMethod]
    public static List<BusinessEntities> GetExistingFeeEntryDetails(Int32 ReceiptNumber)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        string Exams = "", Exam = ""; string[] Exm12; string[] Exm13;
        Int32 CompMonth = 0, TuitMonth = 0, Exax = 0, Exax3 = 0;
        decimal Termfee = 0, Installmentfee = 0, discountfee = 0, Termfeen1 = 0;
        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            opration.AcadmicYear();
        string AcadmicCode = Convert.ToString(HttpContext.Current.Session["Year"]);
        string Receipt = Convert.ToString(HttpContext.Current.Session["Receipt_No"]);
        try
        {
            DataTable dtadmission = opration.GetTable4Command(string.Format(@"select distinct applicant_no code,upper(a.Name) Name ,upper(a.Father_Name) Father_Name,a.Roll_Number,a.Class_Name,Fee_Paid,Net_Fee,c.Total_Fee BTotal_fee, 
upper(a.Surname) Surname ,upper(a.GR_Number) GR_Number,batchcode,a.division,isnull(c.Month_Fee,0) Month_fee,isnull(c.Term_FeeI,0) Term_FeesI,isnull(c.Term_FeeII,0) Term_FeesII,isnull(a.noofcomputermonth,0) noofcomputermonth,Discount_Fee,TrustDiscount,
ISNULL(c.Bookfee,0) BExamfee,isnull(c.ITLabfee,0) ITLabfee,isnull(b.term_fee_I,0) term_fee_I,isnull(b.term_fee_II,0) term_fee_II,isnull(b.computer_fee,0) computer_fee,ISNULL(b.ExamFee,0) ExamFee,a.Exam,b.Exams,isnull(b.Penalty_Amount,0) Penalty_Amount,
isnull(Receipt_Amount,0) Receipt_Amount,b.No_month_fees,isnull(b.installmentfee,0) installmentfee,txtcard,txtcardDate,txtCbank,ISNULL(Nofocompmonth,0) Nofocompmonth,convert(varchar(12),b.Cheque_Date,103) Chequedate,b.Cheque_DD_No,isnull(b.latefee,0) latefee,
            a.No_Month_Fees Admonth,c.Noofcomputermonth Compduration,b.Bank_Name,b.Branch,convert(varchar(12),b.Created_On,103) date,b.Id,b.fivehundred,b.onethousand,b.twothousand,b.currency,b.Discount_Note,isnull(b.paymentmode,0) Paymentmode,
case when Father_Mobile_number>9  then Father_Mobile_number else '' end 'Fatherno',
case	 when Mother_Mobile_Number>9 then Mother_Mobile_Number else '' end 'Motherno',
case	 when Self_Moblie_Number>9 then Self_Moblie_Number else '' end 'Selfno',b.discount
from tbladmissionfeemaster a,tblfeemaster b,tblbatchmaster c ,tblstudentmaster d
where a.Class_name=c.Batch_for and a.Acadmic_Year=b.Acadmic_Year and applicant_type=convert(varchar,student_code) and a.acadmic_year=c.acadmic_year and applicant_type=convert(varchar,applicant_no) and 
ltrim(rtrim(batch_for))=ltrim(rtrim(class_id)) and a.acadmic_year={1} and b.receipt_no={0} AND fee_type=9", Receipt, AcadmicCode));

            //            DataTable dtadmission = opration.GetTable4Command(string.Format(@"select distinct applicant_no code,upper(a.Name) Name ,upper(a.Father_Name) Father_Name,a.Roll_Number,a.Class_Name,Fee_Paid,Net_Fee,c.Total_Fee BTotal_fee, 
            //upper(a.Surname) Surname ,upper(a.GR_Number) GR_Number,batchcode,a.division,isnull(c.Month_Fee,0) Month_fee,isnull(c.Term_FeeI,0) Term_FeesI,isnull(c.Term_FeeII,0) Term_FeesII,isnull(a.noofcomputermonth,0) noofcomputermonth,Discount_Fee,TrustDiscount,
            //ISNULL(c.Bookfee,0) BExamfee,isnull(c.ITLabfee,0) ITLabfee,isnull(b.term_fee_I,0) term_fee_I,isnull(b.term_fee_II,0) term_fee_II,isnull(b.computer_fee,0) computer_fee,ISNULL(b.ExamFee,0) ExamFee,a.Exam,b.Exams,isnull(b.Penalty_Amount,0) Penalty_Amount,
            //isnull(Receipt_Amount,0) Receipt_Amount,b.No_month_fees,isnull(b.installmentfee,0) installmentfee,ISNULL(Nofocompmonth,0) Nofocompmonth,convert(varchar(12),b.Cheque_Date,103) Chequedate,b.Cheque_DD_No,isnull(b.latefee,0) latefee,
            //a.No_Month_Fees Admonth,c.Noofcomputermonth Compduration,b.Bank_Name,b.Branch,convert(varchar(12),b.Created_On,103) date,b.Id,b.currency,
            //case when Father_Mobile_number>9  then Father_Mobile_number else '' end 'Fatherno',
            //case	 when Mother_Mobile_Number>9 then Mother_Mobile_Number else '' end 'Motherno',
            //case	 when Self_Moblie_Number>9 then Self_Moblie_Number else '' end 'Selfno',b.discount
            //from tbladmissionfeemaster a,tblfeemaster b,tblbatchmaster c ,tblstudentmaster d
            //where a.Class_name=c.Batch_for and a.Acadmic_Year=b.Acadmic_Year and applicant_type=convert(varchar,student_code) and a.acadmic_year=c.acadmic_year and applicant_type=convert(varchar,applicant_no) and 
            //ltrim(rtrim(batch_for))=ltrim(rtrim(class_id)) and a.acadmic_year={1} and b.receipt_no={0} AND fee_type=9", ReceiptNumber, Convert.ToInt32(HttpContext.Current.Session["year"])));

            if (dtadmission.Rows.Count > 0)
            {
                foreach (DataRow row in dtadmission.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();
                    DataTable Feemaster = opration.GetTable4Command(string.Format(@"select distinct applicant_no,
(select (select sum(ISNULL(Nofocompmonth,0)) from tblfeemaster where Applicant_No='{1}' and Fee_Type=9 and Acadmic_Year={0} and isnull(IsBounced,0)=0)
+
(select ISNULL(noofcomputermonth,0)  from tbladmissionfeemaster where IsCancelled=0 and Applicant_type='{1}' and Acadmic_Year={0})) compmonth,
(select (select sum(ISNULL(No_month_fees,0)) from tblfeemaster where Applicant_No='{1}' and Fee_Type=9 and Acadmic_Year={0} and isnull(IsBounced,0)=0)
+
(select ISNULL(No_Month_Fees,0)  from tbladmissionfeemaster where IsCancelled=0 and Applicant_type='{1}' and Acadmic_Year={0})) TuitionMonth,
(select (select sum(ISNULL(term_fee_I,0)) from tblfeemaster where Applicant_No='{1}' and Fee_Type=9 and Acadmic_Year={0} and isnull(IsBounced,0)=0))'TermI',
(select (select sum(ISNULL(term_fee_II,0)) from tblfeemaster where Applicant_No='{1}' and Fee_Type=9 and Acadmic_Year={0} and isnull(IsBounced,0)=0)
+

(select ISNULL(Term_Fee_II,0)  from tbladmissionfeemaster where IsCancelled=0 and Applicant_type='{1}' and Acadmic_Year={0})) TermII,
(select ISNULL(SUM(installmentfee),0) from tblfeemaster where Applicant_No={1} and Fee_Type=9 and Acadmic_Year={0} and ISNULL(IsBounced,0)=0) Installmntfee,
(select min(ISNULL(Exams,0)) from tblfeemaster where Applicant_No={1} and Fee_Type=9 and Acadmic_Year={0} and ISNULL(IsBounced,0)=0 and Exams!='0' and receipt_no!={2}) Exam1,
(select max(ISNULL(Exams,0)) from tblfeemaster where Applicant_No={1} and Fee_Type=9 and Acadmic_Year={0} and ISNULL(IsBounced,0)=0 and receipt_no!={2}) Exam2
from tblfeemaster where Fee_Type=9 and 
Acadmic_Year={0} and Applicant_No={1} and ISNULL(IsBounced,0)=0", AcadmicCode, Convert.ToString(row["code"]), ReceiptNumber));
                    if (Feemaster.Rows.Count > 0)
                    {
                        foreach (DataRow rows in Feemaster.Rows)
                        {
                            CompMonth = Convert.ToInt32(rows["compmonth"] == "" ? "0" : rows["compmonth"]);
                            TuitMonth = Convert.ToInt32(rows["TuitionMonth"] == "" ? "0" : rows["TuitionMonth"]);
                            Termfeen1 = Convert.ToDecimal(rows["TermI"] == "" ? "0" : rows["TermI"]);
                            Termfee = Convert.ToDecimal(rows["TermII"] == "" ? "0" : rows["TermII"]);

                            Installmentfee = Convert.ToDecimal(rows["Installmntfee"] == "" ? "0" : rows["Installmntfee"]);
                            Exams = Convert.ToString(rows["Exam1"] == rows["Exam2"] ? rows["Exam1"] : rows["Exam1"] != rows["Exam2"] ? Convert.ToString(rows["Exam1"] + "," + rows["Exam2"]) : rows["Exam1"]);
                        }
                    }
                    else
                    {
                        CompMonth = 0; TuitMonth = 0; Installmentfee = 0; Termfee = 0; Exams = "0";
                    }

                    bussiness.StudentCode = Convert.ToString(row["code"]).ToLower();
                    bussiness.Name = Convert.ToString(row["Name"]);
                    bussiness.FatherName = Convert.ToString(row["Father_name"]);
                    bussiness.SurName = Convert.ToString(row["surname"]);
                    bussiness.LocalAddress = Convert.ToString(row["Roll_Number"]);

                    bussiness.GRNumber = Convert.ToString(row["GR_Number"]);
                    bussiness.strClass = Convert.ToString(row["class_Name"]);
                    bussiness.BatchCode = Convert.ToString(row["batchcode"]);
                    bussiness.Division = Convert.ToString(row["division"]);
                    bussiness.LateFee = Convert.ToDecimal(row["latefee"]);
                    bussiness.RollNumber = Convert.ToInt32(row["Roll_Number"]);
                    bussiness.Amount = Convert.ToDecimal(row["penalty_amount"]);
                    bussiness.PaidFee = Convert.ToDecimal(row["Receipt_Amount"]);
                    bussiness.DanceCode = Convert.ToInt32(row["Paymentmode"] == "0" ? 1 : Convert.ToDecimal(row["Paymentmode"]));
                    string sph = "", fph = "", mph = "", call = "";

                    sph = Convert.ToString(row["Selfno"] == "" ? "0" : row["Selfno"] == null ? "0" : row["Selfno"]);
                    fph = Convert.ToString(row["Fatherno"] == "" ? "0" : row["Fatherno"] == null ? "0" : row["Fatherno"]);
                    mph = Convert.ToString(row["Motherno"] == "" ? "0" : row["Motherno"] == null ? "0" : row["Motherno"]);

                    call = sph != "0" && fph != "0" && mph != "0" ? call = sph + "," + fph + "," + mph :
                           sph != "0" && fph != "0" && mph == "0" ? call = sph + "," + fph :
                           sph != "0" && fph == "0" && mph != "0" ? call = sph + "," + mph :
                           sph == "0" && fph != "0" && mph != "0" ? call = fph + "," + mph : sph;
                    bussiness.SelfMobile = call;
                    bussiness.BankName = Convert.ToString(row["Bank_Name"]);
                    bussiness.BranchName = Convert.ToString(row["Branch"]);
                    bussiness.ChequeDate = Convert.ToString(row["Chequedate"]) == "01/01/1900" ? "" : Convert.ToString(row["Chequedate"]);
                    //bussiness.ChequeNo = Convert.ToInt32(row["Cheque_DD_No"]);
                    bussiness.cheque = Convert.ToString(row["Cheque_DD_No"]);

                    bussiness.vendor = Convert.ToString(row["txtcard"]);
                    bussiness.PRA = Convert.ToString(row["txtcardDate"]) == "" ? "" : Convert.ToString(row["txtcardDate"]);
                    bussiness.PRA1 = Convert.ToString(row["txtCbank"]);

                    bussiness.BMonthfee = Convert.ToDecimal(row["Month_fee"]);
                    bussiness.Month = Convert.ToInt32(row["No_month_fees"]);
                    bussiness.Dancemonth = Convert.ToInt32(TuitMonth);
                    bussiness.TermFee1 = Convert.ToDecimal(Convert.ToDecimal(row["Term_FeesI"]) - Convert.ToDecimal(Termfee.ToString() == "" ? "0" : Termfeen1.ToString() == "null" ? "0" : Termfeen1.ToString()));
                    bussiness.TotalFee = Convert.ToDecimal(row["term_fee_I"]);
                    bussiness.TotalFeeNEW = Convert.ToDecimal(row["Term_FeesI"]);
                    bussiness.BTermFee = Convert.ToDecimal(Convert.ToDecimal(row["Term_FeesII"]) - Convert.ToDecimal(Termfee.ToString() == "" ? "0" : Termfee.ToString() == "null" ? "0" : Termfee.ToString()));
                    bussiness.TermFee = Convert.ToDecimal(row["term_fee_II"]);
                    bussiness.TermFee2 = Convert.ToDecimal(row["Term_FeesII"]);
                    bussiness.Notebook_name = Convert.ToString(row["fivehundred"]);
                    bussiness.NoteBookName = Convert.ToString(row["onethousand"]);
                    bussiness.NoteBook_quantity = Convert.ToString(row["twothousand"]);
                    bussiness.Date = Convert.ToString(row["date"]);
                    bussiness.GRNumber1 = Convert.ToString(row["currency"]);
                    bussiness.institute = Convert.ToString(row["Discount_Note"]);
                    //bussiness.GrandBook = Convert.ToString(row["currency"]);//ToString(row["currency"]);




                    #region Computer
                    bussiness.BComputerFee = Convert.ToDecimal(row["ITLabfee"]);
                    bussiness.ComputerDuration = Convert.ToInt32(row["Compduration"]);
                    bussiness.num = Convert.ToInt32(row["Nofocompmonth"]);
                    bussiness.ComputerMonth = Convert.ToInt32(CompMonth.ToString() == "" ? "0" : CompMonth.ToString() == "null" ? "0" : CompMonth.ToString());

                    if (Convert.ToInt32(row["Compduration"]) == 1)
                    {
                        bussiness.ComputerDuration = 12;
                        bussiness.RollNumber1 = Convert.ToInt32(CompMonth.ToString() == "" ? "0" : CompMonth.ToString() == "null" ? "0" : CompMonth.ToString());
                    }
                    else if (Convert.ToInt32(row["Compduration"]) == 2)
                    {
                        bussiness.ComputerDuration = 4;
                        bussiness.RollNumber1 = Convert.ToInt32(CompMonth.ToString() == "" ? "0" : CompMonth.ToString() == "null" ? "0" : CompMonth.ToString()) * 3;
                    }
                    else if (Convert.ToInt32(row["Compduration"]) == 3)
                    {
                        bussiness.ComputerDuration = 2;
                        bussiness.RollNumber1 = Convert.ToInt32(CompMonth.ToString() == "" ? "0" : CompMonth.ToString() == "null" ? "0" : CompMonth.ToString()) * 6;
                    }
                    else if (Convert.ToInt32(row["Compduration"]) == 4)
                    {
                        bussiness.ComputerDuration = 1;
                        bussiness.RollNumber1 = Convert.ToInt32(CompMonth.ToString() == "" ? "0" : CompMonth.ToString() == "null" ? "0" : CompMonth.ToString()) * 12;
                    }
                    else
                    {
                        bussiness.ComputerDuration = 0;
                    }
                    #endregion

                    #region Exam

                    bussiness.BExamFee = Convert.ToDecimal(row["BExamfee"]);

                    Exam = Convert.ToString(row["Exam"]);
                    string[] Exm2 = Exams.Split(',');
                    string[] Exm1 = Exam.Split(',');
                    Exm12 = Exm2.Concat(Exm1).ToArray();
                    foreach (string pqr in Exm12)
                    {
                        if (pqr.Trim() == "1")
                            Exax = 1;
                        else if (pqr.Trim() == "2")
                            Exax = 2;
                    }
                    bussiness.ExamType = Convert.ToString(Exax);
                    int a = 0, b = 0;
                    bussiness.Exam = Convert.ToString(row["Exams"]);
                    string exat = Convert.ToString(row["Exams"]);
                    Exm13 = exat.Split(',');
                    foreach (string abc in Exm13)
                    {
                        if (abc.Trim() == "1")
                            a = 1;
                        else if (abc.Trim() == "2")
                            b = 1;
                    }
                    if (a == 1 && b == 0)
                        Exax3 = 1;
                    if (a == 0 && b == 1)
                        Exax3 = 2;
                    if (a == 1 && b == 1)
                        Exax3 = 3;

                    bussiness.ExamType1 = Convert.ToString(Exax3);

                    #endregion

                    if (Convert.ToInt32(row["TrustDiscount"] == DBNull.Value ? 0 : row["TrustDiscount"]) == 1)
                        discountfee = Convert.ToInt32(row["Discount_Fee"]);
                    else if (Convert.ToInt32(row["TrustDiscount"] == DBNull.Value ? 0 : row["TrustDiscount"]) == 2)
                        discountfee = (Convert.ToDecimal(row["Discount_Fee"]) / 100) * Convert.ToDecimal(row["BTotal_fee"]);
                    else
                        discountfee = 0;

                    bussiness.InstallmentFee = Convert.ToDecimal(row["installmentfee"]);
                    bussiness.GrandAdditionalFee = Convert.ToDecimal(Convert.ToDecimal(row["Fee_Paid"]) + Convert.ToDecimal(discountfee) + Convert.ToDecimal(Installmentfee.ToString() == "" ? "0" : Installmentfee.ToString()));
                    bussiness.GrandMaterialCharge = Convert.ToDecimal(row["Net_Fee"]) - Convert.ToDecimal(Convert.ToDecimal(row["Fee_Paid"]) + Convert.ToDecimal(discountfee) + Convert.ToDecimal(Installmentfee.ToString() == "" ? "0" : Installmentfee.ToString()));

                    string isbounced = opration.ExecuteScalar4Command(string.Format(@"select isnull(isbounced,0) from tblfeemaster  
where fee_type=9 and isbounced=1 and acadmic_year={1} and applicant_no={0} and receipt_no={2}",
                   bussiness.StudentCode, Convert.ToInt32(HttpContext.Current.Session["Year"]), ReceiptNumber));
                    bussiness.DiscountFee = Convert.ToDecimal(row["discount"] == DBNull.Value ? 0 : row["discount"]);
                    bussiness.SubCaste = Convert.ToString(isbounced == "True" ? "1" : isbounced == "False" ? "0" : isbounced == "" ? "0" : isbounced == "null" ? "0" : isbounced);
                    ilist.Add(bussiness);
                }
            }
        }
        catch (Exception ex)
        {

        }
        return ilist;
    }

    //[WebMethod]
    //public static string addTOSession(string data)
    //{
    //    string returnStr = "a";
    //    try
    //    {

    //        string data1 = data.Replace(" ", ",");
    //        // data1 = data1.Replace(",,", ",");
    //        //string[] array=data.Split();
    //        if (data1.Trim() == "")
    //        {
    //            returnStr = "100";
    //        }
    //        else
    //            HttpContext.Current.Session["phonedata"] = data1;
    //    }
    //    catch (Exception ex)
    //    { }
    //    return returnStr;
    //}

    //[WebMethod]
    //public static string addTOSessionMobile(string data)
    //{
    //    string returnStr = "a";
    //    try
    //    {

    //        string data1 = data.Replace(" ", ",");
    //        // data1 = data1.Replace(",,", ",");
    //        //string[] array=data.Split();
    //        if (data1.Trim() == "")
    //        {
    //            returnStr = "100";
    //        }
    //        else
    //            HttpContext.Current.Session["phonedata"] = data1;
    //    }
    //    catch (Exception ex)
    //    { }
    //    return returnStr;
    //}

    [WebMethod]
    public static void addTOSessionMobile(string data, string Amount)
    {
        try
        {
            string SMSUSER = ConfigurationManager.AppSettings["SMSUSER"].ToString();//"signumitechnology123@gmail.com";// use sender’s email id here..

            string SMSPWD = ConfigurationManager.AppSettings["SMSPWD"].ToString(); //"signum123"; // sender password here…

            string username = ConfigurationManager.AppSettings["SMSID"].ToString();

            //string url = string.Format(@"http://mainadmin.dove-sms.com/sendsms.jsp?user=" + username + "&password=" + password + "&mobiles={0}&sms={1}&senderid=" + userid + "", txtContactNo.Text, txtmessage.Text);
            string msg1 = "All Fee \n Thank you for payment of Rs." + Amount + "/- only";


            //msg1 = Regex.Replace(msg1, @"\r\n", @"%0A");
            string msg2 = "8652393360";

            msg2 = Regex.Replace(msg2, @"\r\n", @"%0A");
            msg2 = Regex.Replace(msg2, @" ", @"");
            string url = string.Format(@"http://sms1.businesslead.co.in:/sendSMS?username=Signum&message=" + msg1 + "&sendername=" + SMSUSER + "&smstype=TRANS&numbers=" + msg2 + "&apikey=f59a7478-c64e-4c16-b00e-8f156db38d39");

            //     string url = string.Format(@"http://mainadmin.dove-sms.com/sendsms.jsp?&username=" + SMSUSER + "&password=" + SMSPWD + "&sendername=" + username + "&mobileno=" + msg2 + "&message=" + msg1);
            //Response.Redirect(url);
            string msg;

            if ((!(string.IsNullOrEmpty(data))))
            {
                MakeRequest(url, out msg);

                if (msg == "")
                {

                    msg = "Message Send Sucessfully!!";
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("StartSending0", ex.Message);
        }
    }
    public static void MakeRequest(string url, out string msg)
    {
        // Stopwatch timer = new Stopwatch();
        msg = "";
        System.IO.StreamReader respBody = default(System.IO.StreamReader);
        System.Net.HttpWebRequest fr = default(System.Net.HttpWebRequest);
        string str = "";

        Xml xml = new Xml();

        fr = (System.Net.HttpWebRequest)System.Net.HttpWebRequest.Create(url);


        try
        {
            if ((fr.GetResponse().ContentLength > 0))
            {
                respBody = new System.IO.StreamReader(fr.GetResponse().GetResponseStream());
                while (!respBody.EndOfStream)
                {
                    str = respBody.ReadToEnd();

                }

                XmlDocument xdoc = new XmlDocument();
                xdoc.LoadXml(str);

                XmlNode MyNode = xdoc.SelectSingleNode("smslist/error/error-description");
                msg = MyNode.InnerXml;
                respBody.Close();
            }
            else
            {
                msg = "Error Please Enter Valid Phone number and Message";
            }


        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);

        }
    }

    [WebMethod]
    public static string bankname()
    {
        string strResult = string.Empty;
        compliment p = new compliment();
        BusinessEntities business = new BusinessEntities();
        OperationClass op = new OperationClass();
        string result = string.Format(@"select distinct bankid , bankname  from tblbankname order by bankname");
        DataTable dt = op.GetTable4Command(result);
        result = p.ConvertDataTableTojSonString(dt);
        return result;

    }


    [WebMethod]
    public static string session(string txtmonthfee, string txttermfee, string txtexamfee, string txtinstallment, string computermonth, string tuimonth, string Exam, string termf1, string termf2, Int32 hiddenmonth, Int32 pageno1)
    {
              
        string strResult = string.Empty;
        compliment p = new compliment();
        HttpContext.Current.Session["txtmonthfee"] = txtmonthfee;
        HttpContext.Current.Session["txttermfee"] = txttermfee;
        HttpContext.Current.Session["txtexamfee"] = txtexamfee;
        HttpContext.Current.Session["txtinstallment"] = txtinstallment;
       
        string countt = (string)HttpContext.Current.Session["myValue"];
        Int32 counttds = Convert.ToInt32(countt) + 1;
        HttpContext.Current.Session["myValue"] = counttds;
        HttpContext.Current.Session["hiddenmonth"] = hiddenmonth;        
        HttpContext.Current.Session["computermonth"] = computermonth;
        HttpContext.Current.Session["tuimonth"] = tuimonth;
        HttpContext.Current.Session["Exam"] = Exam;
        HttpContext.Current.Session["termf1"] = termf1;
        HttpContext.Current.Session["termf2"] = termf2;

        HttpContext.Current.Session["pageno1"] = pageno1;
        BusinessEntities business = new BusinessEntities();
        OperationClass op = new OperationClass();
        string result = "";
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
                    row.Add(col.ColumnName, dr[col]);
                }
                tableRows.Add(row);
            }
            return serializer.Serialize(tableRows);
        }
    }
}