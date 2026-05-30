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
using System.IO;
using System.Text;
public partial class Entry_computerfeeentry : System.Web.UI.Page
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
            string Access = myCookie["Access"].ToString();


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
            HttpContext.Current.Session["Access"] = Access;
        }
    }  

    [WebMethod]
    public static string newaddTOSessionMobile(string AdmissionFormNo, string ApplicantNo)
    {
        string result = "";
        OperationClass operation = new OperationClass();
        try
        {
            string SMSUSER = operation.ExecuteScalar4Command(string.Format(@"select SMSUSER,* from forsms where SMSUSER='mishra'"));//"signumitechnology123@gmail.com";// use sender’s email id here..

            string SMSPWD = operation.ExecuteScalar4Command(string.Format(@"select SMSPWD,* from forsms where SMSPWD='123456'")); //"signum123"; // sender password here…

            string username = operation.ExecuteScalar4Command(string.Format(@"select SMSID,* from forsms where SMSID='IRISNL'"));

            //            DataTable dtadmissiondetail = operation.GetTable4Command(string.Format(@"select (Name+' '+ Father_Name+' '+Surname) as Name,Class_Name, Fee_Paid
            //from tbladmissionfeemaster where Form_Number='{0}'", AdmissionFormNo));
            DataTable dtadmissiondetail = operation.GetTable4Command(string.Format(@"select a.Receipt_No,Applicant_No as ApplicantNo,(Name+' '+ Father_Name+' '+Surname) as Name,
a.Class_ID,a.Batch_Code,a.Division,a.Receipt_Amount,b.Fee_Paid,Total_Fee,contact_no
from tblfeemaster a,tbladmissionfeemaster b where a.Acadmic_Year=b.Acadmic_Year
 and convert(varchar,a.Applicant_No)=convert(varchar,b.Applicant_type)and a.Batch_Code=b.Batch_Code and a.Class_ID=b.Class_Name 
and a.Division=b.Division and  Applicant_No={1} and a.Receipt_No={0} 
and a.Acadmic_Year={2} ", AdmissionFormNo, ApplicantNo, Convert.ToInt32(HttpContext.Current.Session["year"])));
            //string Password = operation.ExecuteScalar4Command(string.Format(@"select PasswordRaw from tblstudentmaster where Form_Number={0}", AdmissionFormNo));
            string TotalFee = operation.ExecuteScalar4Command(string.Format(@"select Total_Fee from tbladmissionfeemaster where Applicant_type='{0}'", AdmissionFormNo));
            //string studentfatherno = operation.ExecuteScalar4Command(string.Format(@"select contact_no from tbladmissionfeemaster where Applicant_type='{0}'", AdmissionFormNo));
            string studentfatherno = Convert.ToString(dtadmissiondetail.Rows[0]["contact_no"].ToString());
            //string totalreceidamount = operation.ExecuteScalar4Command(string.Format(@"select SUM(Fee_Paid) Fee_Paid from tbladmissionfeemaster where Applicant_type='{0}' and Acadmic_Year={1}", ApplicantNo, Convert.ToInt32(HttpContext.Current.Session["year"])));

            DataTable dtpaid = operation.GetTable4Command(string.Format(@"select SUM(Fee_Paid) Fee_Paid from tbladmissionfeemaster where Applicant_type='{0}' and Acadmic_Year={1}", ApplicantNo, Convert.ToInt32(HttpContext.Current.Session["year"])));

            DataTable dtreceipt = operation.GetTable4Command(string.Format(@"select SUM(Receipt_Amount) Receipt_Amount from tblfeemaster where Applicant_No={0} and Acadmic_Year={1}", ApplicantNo, Convert.ToInt32(HttpContext.Current.Session["year"])));

            // string totaladmisionfeepaidamount = operation.ExecuteScalar4Command(string.Format(@"select SUM(Receipt_Amount) Receipt_Amount from tblfeemaster where Applicant_No={0} and Acadmic_Year={1}", ApplicantNo, Convert.ToInt32(HttpContext.Current.Session["year"])));

            decimal totalfeepaid = Convert.ToDecimal(Convert.ToDecimal(dtpaid.Rows[0]["Fee_Paid"] == "" ? "0" : dtpaid.Rows[0]["Fee_Paid"]) + Convert.ToDecimal(dtreceipt.Rows[0]["Receipt_Amount"] == "" ? "0" : dtreceipt.Rows[0]["Receipt_Amount"]));

            if (studentfatherno != "0")
            {
                result = "100";
            }
            else
            {
                result = "101";
            }

            string msg1 = "Your Computer fees has been done in section " + dtadmissiondetail.Rows[0]["Batch_Code"] + ", standard/div " + dtadmissiondetail.Rows[0]["Class_ID"] + "/ " + dtadmissiondetail.Rows[0]["Division"] + ", Your Name " + dtadmissiondetail.Rows[0]["Name"] + " / student code " + dtadmissiondetail.Rows[0]["ApplicantNo"] + " and Total paid Amount " + totalfeepaid + " from Total Amount Rs." + dtadmissiondetail.Rows[0]["Total_Fee"] + " and \n Thank you for payment of Rs." + dtadmissiondetail.Rows[0]["Receipt_Amount"] + "/- only.";
            string msg2 = studentfatherno;
            msg2 = Regex.Replace(msg2, @"\r\n", @"%0A");
            msg2 = Regex.Replace(msg2, @" ", @"");

            string url = string.Format(@"http://mobicomm.dove-sms.com/mobicomm//submitsms.jsp?user=Mishra&key=ed989ac038XX&mobile={1}&message={0}&senderid=IRISNL&accusage=1", msg1, msg2);
            WebRequest req = null;
            WebResponse res = null;
            req = WebRequest.Create(url);
            res = req.GetResponse();

        }
        catch (Exception ex)
        {
            Console.WriteLine("StartSending0", ex.Message);
        }
        return result;
    }


    [WebMethod]
    public static string InsertupdateFee(List<string> ilist)
    {

        string strResult = "Error";
        OperationClass operationclass = new OperationClass();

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
                //ilist[20] = date.ToString("MM/dd/yyyy");
                var Time = DateTime.Now.ToString("HH:mm:ss");
                ilist[20] = date.ToString("MM/dd/yyyy") + ' ' + Time;
            }

            else
            {
                ilist[20] = null;
            }
            string insertstatement = "";

            if (HttpContext.Current.Session["UserName"] != null)
            {

                if (ilist[17] == "1")
                {
                    Int32 ReceiptNo = Convert.ToInt32(operationclass.ExecuteScalar4Command(string.Format(@"select isnull(max(receipt_no),0)+1 from tblfeemaster where 
acadmic_year={0} and fee_type=3 ", System.Convert.ToInt32(HttpContext.Current.Session["Year"]))));

                    //                insertstatement = string.Format(@"insert into tblfeemaster(
                    //Acadmic_Year,Applicant_No,GR_Number,Batch_Code,Class_ID,Division,Roll_Number,Receipt_Amount,Particulars,Fee_Type,Due_Date,
                    //Cheque_Date,Cheque_DD_No,Bank_Name,Branch,Created_On,Created_By,
                    //No_month_fees,Nofocompmonth,ispaid,receipt_no,penalty_amount,installmentfee,ExamFee,computer_fee,term_fee_II,Month_Fee,Exams,latefee,discount,term_fee_I,fivehundred,onethousand,twothousand)
                    //values({0},{1},'{2}','{3}','{4}','{5}',{6},{7},'','{8}','{9}','{10}','{11}','{12}','{13}',
                    //'{14}',
                    //{15},{16},{17},{18},{19},{20},{21},{22},{23},{24},{25},'{26}',{27},{28},{29},'{30}','{31}','{32}') 
                    //select {19}", Convert.ToInt32(HttpContext.Current.Session["year"]), ilist[1], ilist[2], ilist[3].Trim(), ilist[4].Trim(), ilist[5].Trim(), ilist[6], ilist[7], ilist[26], ilist[21],
                    //            ilist[13], ilist[14], ilist[15], ilist[16], ilist[20], Convert.ToInt32(HttpContext.Current.Session["UserID"]), ilist[18], ilist[19], ilist[24], ReceiptNo, ilist[25],
                    //            ilist[8], ilist[9], ilist[11], ilist[32], ilist[12], ilist[27], ilist[28], ilist[30], ilist[31], ilist[33], ilist[34], ilist[35]);

                    insertstatement = string.Format(@"insert into tblfeemaster(
Acadmic_Year,Applicant_No,GR_Number,Batch_Code,Class_ID,Division,Roll_Number,Receipt_Amount,Particulars,Fee_Type,Due_Date,
Cheque_Date,Cheque_DD_No,Bank_Name,Branch,Created_On,Created_By,
No_month_fees,Nofocompmonth,ispaid,receipt_no,penalty_amount,installmentfee,ExamFee,computer_fee,term_fee_II,Month_Fee,Exams,latefee,
discount,term_fee_I,currency,paymentmode,balance_Amount, Original_Created_on)
values({0},{1},'{2}','{3}','{4}','{5}',{6},{7},'','{8}','{9}','{10}','{11}','{12}','{13}',
'{14}',
{15},{16},{17},{18},{19},{20},{21},{22},{23},{24},{25},'{26}',{27},{28},{29},'{30}',{31},{32}, getdate()) 
select {19}", Convert.ToInt32(HttpContext.Current.Session["year"]), ilist[1], ilist[2], ilist[3].Trim(), ilist[4].Trim(), ilist[5].Trim(), ilist[6], ilist[7], ilist[26], ilist[21],
                 ilist[13], ilist[14], ilist[15], ilist[16], ilist[20], Convert.ToInt32(HttpContext.Current.Session["UserID"]), ilist[18], ilist[19], ilist[24], ReceiptNo, ilist[25],
                 ilist[8], ilist[9], ilist[11], ilist[32], ilist[12], ilist[27], ilist[28], ilist[30] == "" ? "0" : ilist[30], ilist[31], ilist[33], ilist[34], ilist[23]);

                    strResult = operationclass.ExecuteScalar4Command(insertstatement);

                    if (Convert.ToInt32(strResult) == Convert.ToInt32(ReceiptNo))
                    {
                        insertstatement = string.Format(@"update tblfeemaster set balance_amount={0} where Acadmic_Year={1} and isbounced=1 and Fee_Type=3 and 
                            applicant_no={2} select {3} ", ilist[23], Convert.ToInt32(HttpContext.Current.Session["Year"]), ilist[1], ReceiptNo);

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
Applicant_No={1},GR_Number='{2}',
Batch_Code='{3}',Roll_Number={4},Receipt_Amount={5},Nofocompmonth='{6}',

Fee_Type=3,latefee='{7}',Cheque_Date='{8}',Cheque_DD_No='{9}',

Bank_Name='{10}',Branch='{11}',Modified_On=getdate(),modified_By={12},

Class_ID='{13}',Division='{14}',No_month_fees={15},computer_fee={16},

term_fee_II={17},Month_Fee={18},installmentfee={19},ExamFee={20},

Exams='{21}',Penalty_amount='{22}',discount={24},term_fee_I={25},

currency='{26}',paymentmode={27}, Created_On='{28}' , balance_amount={29} 

where receipt_no={23} AND fee_type=3 and acadmic_year={0} and Batch_Code='{3}'
select {23}", Convert.ToInt32(HttpContext.Current.Session["year"]), ilist[1],

                ilist[2], ilist[3], ilist[6], ilist[7],

                ilist[19], ilist[28], ilist[13], ilist[14] == "" ? "0" : ilist[14],
                ilist[15],
                ilist[16], Convert.ToInt32(HttpContext.Current.Session["UserID"]),

                ilist[4].Trim(), ilist[5].Trim(),
        ilist[18], ilist[11], ilist[10], ilist[12],
        ilist[8], ilist[9],
        ilist[27], ilist[25], ilist[0], discou, ilist[31],

        ilist[33], ilist[34], ilist[20], ilist[23]);





                    strResult = operationclass.ExecuteScalar4Command(insertstatement);

                    if (strResult == ilist[0])
                    {
                        //addTOSessionMobile(ilist[29], ilist[7]);
                    }
                }
            }
        }
        catch (Exception es)
        {

        }
        return strResult;
    }
    [WebMethod]
    public static List<BusinessEntities> GetdetailsOnStudentEnter(string student)
    {
        OperationClass operation = new OperationClass();
        Int32 CompMonth = 0, TuitMonth = 0;
        decimal Termfee = 0, Installmentfee = 0, TermfeeI = 0;
        decimal discountamount = 0;
        decimal sql1 = 0;
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        try
        {
            string condition = "", Exams = "", Exam = ""; decimal discountfee = 0; string[] Exm12; Int32 Exax = 0;
            if (student.Trim() != "")
            {
                if (student.ToLower() != "new")
                {
                    condition = condition + " and student_code =" + student.ToLower().Trim();
                }
                string ReceiptNo = operation.ExecuteScalar4Command(string.Format
                (@"SELECT top 1 receipt_no FROM tblfeemaster where fee_type=3 and applicant_no={0} and acadmic_year={1} order by applicant_no desc",
                student, System.Convert.ToInt32(HttpContext.Current.Session["Year"])));
                List<BusinessEntities> sectionBatchList = OperationClass.CheckSectionBatchmaster(Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(HttpContext.Current.Session["UserID"]));
                List<string> batchCodes = sectionBatchList.Select(x => x.BatchCode).Where(code => !string.IsNullOrWhiteSpace(code)).ToList();
                string BatchCodeList = "'" + string.Join("','", batchCodes) + "'";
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
a.class_name=b.batch_for  and Batch_Code in ({2})", condition,
Convert.ToInt32(HttpContext.Current.Session["Year"]),BatchCodeList);

                DataTable dtadmission = operation.GetTable4Command(sqlTution);
                if (dtadmission.Rows.Count > 0)
                {
                    foreach (DataRow row in dtadmission.Rows)
                    {
                        BusinessEntities bussiness = new BusinessEntities();

                        DataTable Feemaster = operation.GetTable4Command(string.Format(@"select distinct applicant_no,
(select ISNULL(SUM(No_month_fees),0) from tblfeemaster where Applicant_No={1} and Fee_Type=9 and Acadmic_Year={0} and ISNULL(IsBounced,0)=0) NoTuition,
(select ISNULL(SUM(nofocompmonth),0) from tblfeemaster where Applicant_No={1} and Fee_Type=3 and Acadmic_Year={0} and ISNULL(IsBounced,0)=0) NoComputer,
(select ISNULL(SUM(installmentfee),0) from tblfeemaster where Applicant_No={1} and Fee_Type=9 and Acadmic_Year={0} and ISNULL(IsBounced,0)=0) Installmntfee,
(select ISNULL(SUM(term_fee_I),0) from tblfeemaster where Applicant_No={1} and Fee_Type=9 and Acadmic_Year={0} and ISNULL(IsBounced,0)=0) TermFeeI,
(select ISNULL(SUM(term_fee_II),0) from tblfeemaster where Applicant_No={1} and Fee_Type=9 and Acadmic_Year={0} and ISNULL(IsBounced,0)=0) TermFee,
(select min(ISNULL(Exams,0)) from tblfeemaster where Applicant_No={1} and Fee_Type=9 and Acadmic_Year={0} and ISNULL(IsBounced,0)=0) Exam1,
(select max(ISNULL(Exams,0)) from tblfeemaster where Applicant_No={1} and Fee_Type=9 and Acadmic_Year={0} and ISNULL(IsBounced,0)=0) Exam2
from tblfeemaster where Fee_Type=3 and 
Acadmic_Year={0} and Applicant_No={1} and ISNULL(IsBounced,0)=0", Convert.ToInt32(HttpContext.Current.Session["year"]), Convert.ToString(row["code"])));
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
                        where applicant_no='{0}' and acadmic_year={1}", student, Convert.ToInt32(HttpContext.Current.Session["Year"]));
                        string str1 = operation.ExecuteScalar4Command(str);
                        if (str1 == "")
                        {
                            string str2 = string.Format(@"select isbounced from tbladmissionfeemaster where isbounced=1 and acadmic_year={0}
and applicant_type='{1}'", Convert.ToInt32(HttpContext.Current.Session["Year"]), student);
                            str3 = operation.ExecuteScalar4Command(str2);
                            if (str3 == "True")
                                bussiness.InstallmentFee = Convert.ToDecimal(dtadmission.Rows[0]["Fee_Paid"]);
                            else
                                bussiness.InstallmentFee = (Convert.ToDecimal(row["Net_Fee"]) - (Convert.ToDecimal(row["Fee_Paid"]) + Convert.ToDecimal(Installmentfee.ToString() == "" ? "0" : Installmentfee.ToString()) + Convert.ToDecimal(discountfee.ToString() == "" ? "0" : discountfee.ToString() == "null" ? "0" : discountfee.ToString())));
                        }

                        string str4 = string.Format(@"select isbounced from tbladmissionfeemaster where isbounced=1 and acadmic_year={0}
and applicant_type='{1}'", Convert.ToInt32(HttpContext.Current.Session["Year"]), student);
                        string str5 = operation.ExecuteScalar4Command(str4);
                        if (str1 != "" && str5 == "True" && str3.ToUpper() != "TRUE")
                            bussiness.InstallmentFee = (Convert.ToDecimal(row["Net_Fee"])) - (Convert.ToDecimal(row["Fee_Paid"]));
                        else if (str3.ToUpper() != "TRUE")
                            bussiness.InstallmentFee = (Convert.ToDecimal(row["Net_Fee"])) - (Convert.ToDecimal(row["Fee_Paid"]) + Convert.ToDecimal(Installmentfee.ToString() == "" ? "0" : Installmentfee.ToString()) + Convert.ToDecimal(discountfee.ToString() == "" ? "0" : discountfee.ToString() == "null" ? "0" : discountfee.ToString()));

                        bussiness.PaidFee = Convert.ToDecimal((Convert.ToDecimal(row["Fee_Paid"]) + Convert.ToDecimal(Installmentfee.ToString() == "" ? "0" : Installmentfee.ToString()) + Convert.ToDecimal(discountfee.ToString() == "" ? "0" : discountfee.ToString() == "null" ? "0" : discountfee.ToString())));
                        string txtbalance1 = "";
                        string txtbalance2 = "";
                        string txtbalance = operation.ExecuteScalar4Command(string.Format(@" select top 1(Receipt_Amount) from tblfeemaster 
where Acadmic_Year={0} and Applicant_No={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), bussiness.StudentCode));
                        if (txtbalance == "")
                        {
                            txtbalance1 = operation.ExecuteScalar4Command(string.Format(@"select isbounced from tbladmissionfeemaster where acadmic_year={0}
and applicant_type='{1}'", Convert.ToInt32(HttpContext.Current.Session["Year"]), bussiness.StudentCode));
                            if (txtbalance1.ToUpper() == "TRUE")
                            {
                                txtbalance2 = operation.ExecuteScalar4Command(string.Format(@"select penalty_amount from tbladmissionfeemaster where acadmic_year={0}
and applicant_type='{1}'", Convert.ToInt32(HttpContext.Current.Session["Year"]), bussiness.StudentCode));
                            }

                        }
                        string balance = operation.ExecuteScalar4Command(
                                       string.Format(@"select isnull(balance_amount,0) from tblfeemaster
where isbounced=1 and fee_type=3 and acadmic_year={0} and applicant_no={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), bussiness.StudentCode));

                        bussiness.BalanceFee = Convert.ToDecimal(balance == "" || balance == null ? "0" : balance) + Convert.ToDecimal(txtbalance2 == "" || txtbalance2 == null ? "0" : txtbalance2);


                        string CompPaidWithADM = operation.ExecuteScalar4Command(string.Format(@"Select Computer_fee from tbladmissionfeemaster where acadmic_year='{0}' 
and applicant_type='{1}' ", Convert.ToInt32(HttpContext.Current.Session["year"]), Convert.ToString(row["code"])));
                        
                        string totalpaid = operation.ExecuteScalar4Command(string.Format(@"
(select isnull(sum(receipt_amount),0)+isnull(sum(discount),0) from tblfeemaster   
where convert(varchar,applicant_no)={1} and acadmic_year={0} and fee_type=3 and isnull(isbounced,0)!=1)",
    Convert.ToInt32(HttpContext.Current.Session["year"]), Convert.ToString(row["code"])));

                        

                        if (Convert.ToInt32(dtadmission.Rows[0]["TrustDiscount"]) == 2)
                            discountamount = (Convert.ToDecimal(row["Discount_Fee"]) / 100) * Convert.ToDecimal(row["Total_Fee"]);

                        else if (Convert.ToInt32(dtadmission.Rows[0]["TrustDiscount"]) == 1)
                            discountamount = Convert.ToDecimal(row["Discount_Fee"] == "" ? "0.00" : row["Discount_Fee"]);
                        else
                            discountamount = 0;
                        //string str1 = string.Format(@"select total_fee from tbladmssionfeemaster where acadmic_year={0}and applicant_type='{1}'", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToString(row["student_code"]));
                        
                        //Original Code
                        //if (Convert.ToInt32(row["Isdiscount"]) == 1)
                        //    sql1 = Convert.ToDecimal(row["Total_Fee"]) - Convert.ToDecimal(Convert.ToDecimal(discountamount) + Convert.ToDecimal(totalpaid == "" ? "0" : totalpaid)) - Convert.ToDecimal(row["Total_Fee"]);
                        //else
                        //    sql1 = decimal.Round((Convert.ToDecimal(row["BITLabfee"])*computer)  + (Convert.ToDecimal(balance == "" ? "0" : balance)) - (Convert.ToDecimal(totalpaid == "" ? "0" : totalpaid)), 2, MidpointRounding.AwayFromZero);
                        

                        //Code NEW
                        if (Convert.ToInt32(row["Isdiscount"]) == 1)
                            sql1 = Convert.ToDecimal(row["Total_Fee"]) - Convert.ToDecimal(Convert.ToDecimal(discountamount) + Convert.ToDecimal(totalpaid == "" ? "0" : totalpaid) + Convert.ToDecimal(CompPaidWithADM == "" ? "0" : CompPaidWithADM)) - Convert.ToDecimal(row["Total_Fee"]);
                        else
                            sql1 = decimal.Round((Convert.ToDecimal(row["BITLabfee"]) * computer) + (Convert.ToDecimal(balance == "" ? "0" : balance)) - (Convert.ToDecimal(totalpaid == "" ? "0" : totalpaid) + Convert.ToDecimal(CompPaidWithADM == "" ? "0" : CompPaidWithADM)), 2, MidpointRounding.AwayFromZero);
                        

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
    public static string GetStudentCodeFromRef(string RefNO)
    {
        string strResult = "";
        OperationClass operation = new OperationClass();
        string selectStatement = string.Format(@"If Exists(Select * from tblstudentmaster where Ref_No='{0}')
begin Select Student_Code from tblstudentmaster where Ref_No='{0}' end else begin select -10 end", RefNO);

        strResult = operation.ExecuteScalar4Command(selectStatement);

        return strResult;
    }
    [WebMethod]
    public static void ViewFile(string ReceiptNo, string Tmonth, string Cmonth, string Batchcode)
    {
        try
        {
            OperationClass operationclass = new OperationClass();
            string Month = "";
            List<BusinessEntities> sectionBatchList = OperationClass.CheckSectionBatchmaster(Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(HttpContext.Current.Session["UserID"]));
            List<string> batchCodes12 = sectionBatchList.Select(x => x.BatchCode).Where(code => !string.IsNullOrWhiteSpace(code)).ToList();
            string BatchCodeList = "'" + string.Join("','", batchCodes12) + "'";
            DataTable dtPaymentmode = operationclass.GetTable4Command(string.Format(@"select distinct Receipt_no Receiptno,Applicant_no 'code',upper(SurName+' '+Name) as 'Name',
a.Roll_Number RollNumber,case when isnull(a.Gr_Number,0)=0 then 'N.A' else a.Gr_Number end 'GRNumber',a.class_id 'Class',isnull(upper(a.Division),'') division,isnull(latefee,0) latefee,a.currency,
case when ltrim(rtrim(Cheque_DD_No))='null' then '0' else isnull(Cheque_DD_No,'0') end cno,convert(varchar(12),Cheque_date,103) cdate,isnull(a.term_fee_I,0) term_fee_I,isnull(a.term_fee_II,0) term_fee_II,
a.month_fee,isnull(a.computer_fee,0) computer_fee,ISNULL(a.ExamFee,0) ExamFee,isnull(a.installmentfee,0) installmentfee,No_Month_Fees,ISNULL(a.Nofocompmonth,0) Noofcompmonth,Receipt_Amount 'TotalFee',Receipt_Amount 'PaidFee',
isnull(a.balance_Amount,0) 'Balance',convert(varchar,a.Created_On,103) date,Penalty_Amount,b.month_fee 'MonthFee',isnull(Bank_Name,'') bank,isnull(Branch,'') Branch,k.UserName,upper(companyname) SchoolName,
g.address,case when ISNULL(a.Modified_By,'')!='' then a.Modified_By else a.Created_By end 'user' ,a.Discount,g.phonenumber,a.batch_code,a.paymentmode, isnull(a.discount_note,'') discount_note
from tblfeemaster a,tblbatchmaster b,tblcompanymaster g,tblclassmaster c,tblstudentmaster d,tblUserMaster k 
where applicant_no=student_code and a.Modified_By=k.UserId and b.Acadmic_Year=c.Acadmic_Year and a.Acadmic_Year=b.Acadmic_Year and a.class_id=b.batch_for and  
a.acadmic_year=g.companycode and a.Class_ID=c.Class_name and fee_type=3  and a.paymentmode=3  and receipt_no={0} and a.acadmic_year={1} and a.Class_ID='{2}'
and a.Batch_Code in ({3}) ",
                                                                     ReceiptNo, Convert.ToInt32(HttpContext.Current.Session["Year"]), Batchcode, BatchCodeList));

            if (dtPaymentmode.Rows.Count > 0)
            {
                DataTable dt = operationclass.GetTable4Command(string.Format(@"select distinct a.Receipt_no Receiptno,Applicant_no 'code',upper(d.SurName+' '+d.Name') as 'Name',
a.Roll_Number RollNumber,case when isnull(a.Gr_Number,0)=0 then 'N.A' else a.Gr_Number end 'GRNumber',a.class_id 'Class',isnull(upper(a.Division),'') division,isnull(latefee,0) latefee,a.currency,
case when ltrim(rtrim(a.Cheque_DD_No))='null' then '0' else isnull(a.Cheque_DD_No,'0') end cno,convert(varchar(12),a.Cheque_date,103) cdate,isnull(a.term_fee_I,0) term_fee_I,isnull(a.term_fee_II,0) term_fee_II,
a.month_fee,isnull(a.computer_fee,0) computer_fee,ISNULL(a.ExamFee,0) ExamFee,isnull(a.installmentfee,0) installmentfee,a.No_Month_Fees,ISNULL(a.Nofocompmonth,0) Noofcompmonth,Receipt_Amount 'TotalFee',Receipt_Amount 'PaidFee',
isnull(a.balance_Amount,0) 'Balance',convert(varchar,a.Created_On,103) date,a.Penalty_Amount,b.month_fee 'MonthFee',isnull(a.Bank_Name,'') bank,isnull(a.Branch,'') Branch,k.UserName,upper(companyname) SchoolName,
g.address,case when ISNULL(a.Modified_By,'')!='' then a.Modified_By else a.Created_By end 'user' ,a.Discount,g.phonenumber,a.batch_code,a.paymentmode,  isnull(a.discount_note,'') discount_note, 
isnull(p.total_fee,0) 'batchtotal', a.ID, b.noofcomputermonth comp,Fee_Type
from tblfeemaster a,tblbatchmaster b,tblcompanymaster g,tblclassmaster c,tblstudentmaster d,tblUserMaster k , tbladmissionfeemaster p 
where applicant_no=student_code and a.Modified_By=k.UserId and b.Acadmic_Year=c.Acadmic_Year and a.Acadmic_Year=b.Acadmic_Year and a.class_id=b.batch_for and  
a.acadmic_year=g.companycode and a.Class_ID=c.Class_name and fee_type=3 and a.receipt_no={0} and a.acadmic_year={1} and convert(varchar,a.applicant_no)=p.applicant_type
and a.acadmic_year=p.acadmic_year and p.Batch_Code='{2}' and a.Batch_Code in ({3})",
                                                                     ReceiptNo, Convert.ToInt32(HttpContext.Current.Session["Year"]), Batchcode, BatchCodeList));


                Entry_computerfeeentry allse = new Entry_computerfeeentry();

                HttpContext.Current.Session["FileName"] = allse.createTextFileFeeReceipt(dt, "FeeReceipt", "Fees Receipt", Tmonth, Cmonth);
            }

            else
            {

                DataTable dt = operationclass.GetTable4Command(string.Format(@"select distinct a.Receipt_no Receiptno,Applicant_no 'code',upper(d.SurName+' '+d.Name) as 'Name',
a.Roll_Number RollNumber,case when isnull(a.Gr_Number,0)=0 then 'N.A' else a.Gr_Number end 'GRNumber',a.class_id 'Class',isnull(upper(a.Division),'') division,isnull(latefee,0) latefee,a.currency,
case when ltrim(rtrim(a.Cheque_DD_No))='null' then '0' else isnull(a.Cheque_DD_No,'0') end cno,convert(varchar(12),a.Cheque_date,103) cdate,isnull(a.term_fee_I,0) term_fee_I,isnull(a.term_fee_II,0) term_fee_II,
a.month_fee,isnull(a.computer_fee,0) computer_fee,ISNULL(a.ExamFee,0) ExamFee,isnull(a.installmentfee,0) installmentfee,a.No_Month_Fees,ISNULL(a.Nofocompmonth,0) Noofcompmonth,Receipt_Amount 'TotalFee',Receipt_Amount 'PaidFee',
isnull(a.balance_Amount,0) 'Balance',convert(varchar,a.Created_On,103) date,a.Penalty_Amount,b.month_fee 'MonthFee',isnull(a.Bank_Name,'') bank,isnull(a.Branch,'') Branch,k.UserName,upper(companyname) SchoolName,
g.address,case when ISNULL(a.Modified_By,'')!='' then a.Modified_By else a.Created_By end 'user' ,a.Discount,g.phonenumber,a.batch_code,a.paymentmode, isnull(a.discount_note,'') discount_note,
isnull(p.total_fee,0) 'batchtotal', a.ID, b.noofcomputermonth comp,Fee_Type
from tblfeemaster a,tblbatchmaster b,tblcompanymaster g,tblclassmaster c,tblstudentmaster d,tblUserMaster k , tbladmissionfeemaster p 
where applicant_no=student_code and a.Created_By=k.UserId and b.Acadmic_Year=c.Acadmic_Year and a.Acadmic_Year=b.Acadmic_Year and a.class_id=b.batch_for and  
a.acadmic_year=g.companycode and a.Class_ID=c.Class_name and fee_type=3 and a.receipt_no={0} and a.acadmic_year={1} and convert(varchar,a.applicant_no)=p.applicant_type
and a.acadmic_year=p.acadmic_year and p.Batch_Code='{2}' and a.Batch_Code in ({3})",
                                                     ReceiptNo, Convert.ToInt32(HttpContext.Current.Session["Year"]), Batchcode, BatchCodeList));


                Entry_computerfeeentry allse = new Entry_computerfeeentry();
                HttpContext.Current.Session["FileName"] = allse.createTextFileFeeReceipt(dt, "FeeReceipt", "Fees Receipt", Tmonth, Cmonth);
                HttpContext.Current.Session["moti"] = dt;
            }

        }
        catch (Exception)
        {

            throw;
        }
    }



    public object createTextFileFeeReceipt(DataTable dt, string FileName, string HeaderName, string Tmonth, string Cmonth)
    {
        OperationClass operation = new OperationClass();
        try
        {
           
            if (!Directory.Exists(HttpContext.Current.Server.MapPath("../reportfiles/" + Convert.ToString(HttpContext.Current.Session["UserName"]))))
                Directory.CreateDirectory(HttpContext.Current.Server.MapPath("../reportfiles/" + Convert.ToString(HttpContext.Current.Session["Username"])));

            FileInfo ff = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles") + Convert.ToString(HttpContext.Current.Session["Username"]) + "/" + FileName + ".html");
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
                sb.Append("<Table border='0' cellspacing='0' cellpadding='0' style='font-size:10.5pt; font-family:Book Antiqua; width:100%;background:white;'>");
                sb.Append("<Tr><Td align='right' rowspan='4' style='margin:0px;'>");
                sb.Append("<img style='width:85px; margin:0px; height:80px;' src=\"" + operation.MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/Picture3.png")) + "\"/></td>");
                //sb.Append(@"<Td style='text-align:left;margin:0px; '><font style='font-size:algerian; marin:0px;'>&emsp;" + HttpContext.Current.Session["trust"].ToString() + @"</font><br/>




                //                sb.Append(@"<Td style='text-align:left;margin:0px; '><font style='font-size:algerian; color:red; marin:0px;'>&emsp;&emsp;&emsp;" + HttpContext.Current.Session["trust"].ToString() + @"</font><br/>
                //                <font style='font-size:16.0pt;text-align:center; font-family:cooper black; marin:0px;color:blue'>&emsp;&emsp;" + Convert.ToString(dt.Rows[0]["SchoolName"]) + "</font></Td>");

                sb.Append("<Td align='left' style='padding-left: 20px;'>");
                // sb.Append("<span style='font-size:13px;'>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;SHREE SANATAN DHARAM EDUCATION SOCIETY (REGD.)</span><br/>");
                sb.Append("<span style='font-size:18px; font-family:Book Antiqua;color:#03789c;'><b>" + Convert.ToString(orgdt.Rows[0]["orgname"]) + " </b></span></td>");
                // sb.Append("<tr><Td style='word-wrap: break-word; margin-top:0px; color:#03789c;  padding-left: 50px;'>" + System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(Convert.ToString(a)) + "</Td></Tr>");
                sb.Append("<tr><Td style='word-wrap: break-word; margin-top:0px; color:#03789c;  padding-left: 20px;'>" + Convert.ToString(orgdt.Rows[0]["address"]) + "</Td></Tr>");

                sb.Append("<tr><Td style='word-wrap: break-word; margin-top:0px; color:#03789c; padding-left: 20px;'>Tel: " + Convert.ToString(orgdt.Rows[0]["telephoneno"]) + "  " + Convert.ToString(orgdt.Rows[0]["alternateno"]) + "</Td></Tr>");
                sb.Append("</td></tr></Table>");

                sb.Append("</header>");


                if (Convert.ToString(dt.Rows[0]["batch_code"]) == "JR.COLLEGE")
                {
                    sb.Append("<Table align='center' style='margin-top:10px;'><tr><td align='center'><font style='font-size:20px; font-family:Book Antiqua;'> <b>COMPUTER - RECEIPT</b></font></td></tr><tr><td align='center'><b>JUNIOR COLLEGE</b></td></tr></Table>");
                }
                else
                {
                    sb.Append("<Table align='center' style='margin-top:10px;'><tr><td align='center'><font style='font-size:20px; font-family:Book Antiqua;'> <b>COMPUTER - RECEIPT</b></font></td></tr><tr><td align='center'><b>" + Convert.ToString(dt.Rows[0]["batch_code"]) + "</b></td></tr></Table>");
                }


                sb.Append("<table align='center' cellSpacing='0' cellPadding='0'>");

                if (Convert.ToString(dt.Rows[0]["batch_code"]) == "JR.COLLEGE")
                {
                    sb.AppendFormat(@"<tr><td colspan='4' style='border-top:solid 1px black'>
  <table style='width:100%;font-size:14.0pt; font-family:Book Antiqua;' align='center' cellspacing='0' cellpadding='0'>
    <tbody>
      <tr>
      <td style='width:25%;'>Academic Year </td>
      <td style='width:25%;'>:&nbsp;{0} </td>
      <td style='width:25%;'>Date</td>
      <td style='width:25%;'>:&nbsp;{1} </td>
    </tr>
      <tr>
      <td style='width:25%;'>Student Code</td>
      <td style='width:25%;'>:&nbsp;{3} </td>
      <td style='width:25%;'>Receipt No</td>
      <td style='width:25%;'>:&nbsp;{2} </td>
    </tr>
       
      <tr>
      <td style='width:25%;'>Student's Name </td>
      <td  colspan='3'>:&nbsp;{4} </td>
    </tr>
       <tr>
      <td style='width:25%;'>Standard </td>
      <td  colspan='3'>:&nbsp;{5} </td>
    </tr>
      <tr>
      <td style='width:25%;'>Division </td>
      <td  colspan='3'>:&nbsp;{6} </td>
    </tr>
  </tbody></table>
  </td>
</tr>", Convert.ToString(HttpContext.Current.Session["acadmicyear"]), Convert.ToString(dt.Rows[0]["date"]), Convert.ToString(dt.Rows[0]["ReceiptNo"]), Convert.ToString(dt.Rows[0]["code"]), Convert.ToString(dt.Rows[0]["Name"]), Convert.ToString(dt.Rows[0]["class"]), Convert.ToString(dt.Rows[0]["division"]));
                }
                else
                {

                    sb.AppendFormat(@"<tr><td colspan='4' style='border-top:solid 1px black'>
  <table style='width:100%;font-size:14.0pt; font-family:Book Antiqua;' align='center' cellspacing='0' cellpadding='0'>
    <tbody>
      <tr>
      <td style='width:25%;'>Academic Year </td>
      <td style='width:25%;'>:&nbsp;{0} </td>
      <td style='width:25%;'>Date</td>
      <td style='width:25%;'>:&nbsp;{1} </td>
    </tr>
      <tr>
      <td style='width:15%;'>Student Code</td>
      <td style='width:20%;'>:&nbsp;{3} </td>
      <td style='width:20%;'>Receipt No</td>
      <td style='width:32%;'>:&nbsp;{2} </td>
    </tr>
       
      <tr>
      <td style='width:15%;'>Student's Name </td>
      <td style='width:30%;' colspan='3'>:&nbsp;{4} </td>
    </tr>
       <tr>
      <td style='width:11%;'>Standard </td>
      <td style='width:20%;'>:&nbsp;{5} </td>
      <td style='width:18%;'>Division </td>
      <td style='width:32%;'>:&nbsp;{6} </td>
    </tr>
  </tbody></table>
  </td>
</tr>", Convert.ToString(HttpContext.Current.Session["acadmicyear"]), Convert.ToString(dt.Rows[0]["date"]), Convert.ToString(dt.Rows[0]["ReceiptNo"]), Convert.ToString(dt.Rows[0]["code"]), Convert.ToString(dt.Rows[0]["Name"]), Convert.ToString(dt.Rows[0]["class"]), Convert.ToString(dt.Rows[0]["Division"]));
                }

                //sb.Append("<tr><td style='font-size:11pt; ' >&nbsp;Division &emsp;&emsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;:&nbsp;" + Convert.ToString(dt.Rows[0]["division"]) + "</td><td style='width:170px; '></td><td style='width:189px; '>Roll No &emsp;:&nbsp;" + Convert.ToString(dt.Rows[0]["Rollnumber"]) + "</td></tr>");
                sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td><tr>");
                sb.Append("<tr><td colspan='2' style='font-size:14.0pt;'>&nbsp;Sr No. &emsp;Particular's</td><td style='font-size:14.0pt; width:200px; text-align:right; padding-right:10px;'>Amount(Rs.)</td></tr>");
                sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td></tr>");
                Int32 i = 1;
                decimal totalAmount = 0;

                string Month = "", Months = "";
                string strmonth = "", str1month = "";
                #region month
                if (Convert.ToString(dt.Rows[0]["fee_type"]) == "9")
                {

                    Int32 intMonth = 0;

                    string previousmonth = operation.ExecuteScalar4Command(
string.Format(@"select isnull(No_Month_Fees,0) from tbladmissionfeemaster where acadmic_year={1} and applicant_type='{0}'", dt.Rows[0]["code"], Convert.ToInt32(HttpContext.Current.Session["Year"])));


                    string NoofMonth_fee = operation.ExecuteScalar4Command(
string.Format(@"select isnull(sum(No_Month_Fees),0) from tblfeemaster where applicant_no='{0}' and fee_type=9 and acadmic_year={1} and isnull(isbounced,0)!=1 and id<{2}", dt.Rows[0]["code"], Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dt.Rows[0]["Id"])));

                    Int32 PMonth = Convert.ToInt32(previousmonth == "" ? "0" : previousmonth) + Convert.ToInt32(NoofMonth_fee == "" ? "0" : NoofMonth_fee) + 1;

                    intMonth = Convert.ToInt32(dt.Rows[0]["No_Month_Fees"]) - 1;

                    str1month = Convert.ToString(operation.GetMMonth(PMonth.ToString()));
                    strmonth = Convert.ToString(operation.GetMMonth((PMonth + intMonth).ToString()));
                    if (str1month != strmonth)
                        Month = str1month + "-" + strmonth;
                    else
                        Month = str1month;

                }
                #endregion


                #region computer
                if (Convert.ToInt32(dt.Rows[0]["Noofcompmonth"]) > 0)
                {
                    Int32 intMonths = 0, PMonth = 0; string str2 = "", str21 = "";

                    string previousmonth = operation.ExecuteScalar4Command(
string.Format(@"select isnull(b.noofcomputermonth,0)
 from tblstudentmaster a,tbladmissionfeemaster b,tblbatchmaster c where b.batch_code=c.batchcode and b.class_name=c.batch_for and 
convert(varchar,student_code)=applicant_type and b.acadmic_year={1} and isnull(iscancelled,0)=0 and b.acadmic_year=c.acadmic_year and 
student_code={0}", dt.Rows[0]["code"], Convert.ToInt32(HttpContext.Current.Session["Year"])));

                    string NoofMonth_fee = operation.ExecuteScalar4Command(
string.Format(@"select sum(Nofocompmonth)from tblfeemaster where applicant_no='{0}' and fee_type in (9,3) and acadmic_year={1} and id<{2}", dt.Rows[0]["code"], Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dt.Rows[0]["Id"])));

                    if (Convert.ToInt32(dt.Rows[0]["comp"]) == 1)
                    {
                        intMonths = Convert.ToInt32(dt.Rows[0]["Noofcompmonth"]) * 1 - 1;
                        PMonth = Convert.ToInt32(Convert.ToInt32(previousmonth == "" ? "0" : previousmonth) + Convert.ToInt32(NoofMonth_fee == "" ? "0" : NoofMonth_fee)) * 1 + 1;
                    }
                    else if (Convert.ToInt32(dt.Rows[0]["comp"]) == 2)
                    {
                        intMonths = Convert.ToInt32(dt.Rows[0]["Noofcompmonth"]) * 3 - 1;
                        PMonth = Convert.ToInt32(Convert.ToInt32(previousmonth == "" ? "0" : previousmonth) + Convert.ToInt32(NoofMonth_fee == "" ? "0" : NoofMonth_fee)) * 3 + 1;
                    }
                    else if (Convert.ToInt32(dt.Rows[0]["comp"]) == 3)
                    {
                        intMonths = Convert.ToInt32(dt.Rows[0]["Noofcompmonth"]) * 6 - 1;
                        PMonth = Convert.ToInt32(Convert.ToInt32(previousmonth == "" ? "0" : previousmonth) + Convert.ToInt32(NoofMonth_fee == "" ? "0" : NoofMonth_fee)) * 6 + 1;
                    }
                    else if (Convert.ToInt32(dt.Rows[0]["comp"]) == 4)
                    {
                        intMonths = Convert.ToInt32(dt.Rows[0]["Noofcompmonth"]) * 12 - 1;
                        PMonth = Convert.ToInt32(Convert.ToInt32(previousmonth == "" ? "0" : previousmonth) + Convert.ToInt32(NoofMonth_fee == "" ? "0" : NoofMonth_fee)) * 12 + 1;
                    }

                    str21 = Convert.ToString(operation.GetMMonth(PMonth.ToString()));
                    str2 = Convert.ToString(operation.GetMMonth((PMonth + intMonths).ToString()));
                    if (str21 == str2)
                        Months = str21;
                    else
                        Months = str21 + "-" + str2;
                }
                #endregion

                if (Convert.ToString(dt.Rows[0]["Month_Fee"]) != "" && Convert.ToString(dt.Rows[0]["Month_Fee"]) != "" && Convert.ToString(dt.Rows[0]["Month_Fee"]) != "0" && Convert.ToString(dt.Rows[0]["Month_Fee"]) != "0.00")
                {
                    sb.Append("<tr><td style='width:500px; font-size:14.0pt;'>&nbsp;" + i + "&emsp;&emsp;&emsp;Tuition Fee</td><td style=' width:150px;font-size:14.0pt; '>" + Month + "</td>");
                    sb.Append("<td style='width:150px; font-size:14.0pt;  text-align:right; padding-right:20px;'>&emsp;" + Convert.ToString(Convert.ToDecimal(dt.Rows[0]["Month_Fee"]) * Convert.ToInt32(dt.Rows[0]["No_Month_Fees"])).PadLeft(10, ' ') + "</td></tr>");
                    totalAmount += Convert.ToDecimal(dt.Rows[0]["Month_Fee"]) * Convert.ToInt32(dt.Rows[0]["No_Month_Fees"]);
                    i++;
                }
                if (Convert.ToString(dt.Rows[0]["batch_code"]) == "JR.COLLEGE")
                {
                    if (Convert.ToString(dt.Rows[0]["term_fee_I"]) != "" && Convert.ToString(dt.Rows[0]["Term_Fee_I"]) != "" && Convert.ToString(dt.Rows[0]["Term_Fee_I"]) != "0" && Convert.ToString(dt.Rows[0]["Term_Fee_I"]) != "0.00")
                    {
                        sb.Append("<tr><td style='width:500px; font-size:14.0pt; '>&nbsp;" + i + "&emsp;&emsp;&emsp;Tuition/Term 1 Fee</td><td style=' width:150px;font-size:14.0pt; '></td>");
                        sb.Append("<td style=' width:150px; font-size:14.0pt;   text-align:right; padding-right:20px;'>&emsp;&nbsp;&nbsp;" + Convert.ToString(Convert.ToDecimal(dt.Rows[0]["Term_Fee_I"])).PadLeft(10, ' ') + "</td></tr>");
                        totalAmount += Convert.ToDecimal(dt.Rows[0]["Term_Fee_I"]);
                        i++;
                    }
                }
                else
                {
                    if (Convert.ToString(dt.Rows[0]["term_fee_I"]) != "" && Convert.ToString(dt.Rows[0]["Term_Fee_I"]) != "" && Convert.ToString(dt.Rows[0]["Term_Fee_I"]) != "0" && Convert.ToString(dt.Rows[0]["Term_Fee_I"]) != "0.00")
                    {
                        sb.Append("<tr><td style='width:500px; font-size:14.0pt; '>&nbsp;" + i + "&emsp;&emsp;&emsp;I-Term Fee</td><td style=' width:150px;font-size:14.0pt; '></td>");
                        sb.Append("<td style=' width:150px; font-size:14.0pt;    text-align:right; padding-right:20px;'>&emsp;&nbsp;&nbsp;" + Convert.ToString(Convert.ToDecimal(dt.Rows[0]["Term_Fee_I"])).PadLeft(10, ' ') + "</td></tr>");
                        totalAmount += Convert.ToDecimal(dt.Rows[0]["Term_Fee_I"]);
                        i++;
                    }
                }

                if (Convert.ToString(dt.Rows[0]["batch_code"]) == "JR.COLLEGE")
                {
                    if (Convert.ToString(dt.Rows[0]["term_fee_II"]) != "" && Convert.ToString(dt.Rows[0]["Term_Fee_II"]) != "" && Convert.ToString(dt.Rows[0]["Term_Fee_II"]) != "0" && Convert.ToString(dt.Rows[0]["Term_Fee_II"]) != "0.00")
                    {
                        sb.Append("<tr><td style='width:500px; font-size:14.0pt; '>&nbsp;" + i + "&emsp;&emsp;&emsp;Tuition/Term 2 Fee</td><td style=' width:150px;font-size:14.0pt; '></td>");
                        sb.Append("<td style=' width:150px; font-size:14.0pt;    text-align:right; padding-right:20px;'>" + Convert.ToString(Convert.ToDecimal(dt.Rows[0]["Term_Fee_II"])).PadLeft(10, ' ') + "</td></tr>");
                        totalAmount += Convert.ToDecimal(dt.Rows[0]["Term_Fee_II"]);
                        i++;
                    }
                }
                else
                {
                    if (Convert.ToString(dt.Rows[0]["term_fee_II"]) != "" && Convert.ToString(dt.Rows[0]["Term_Fee_II"]) != "" && Convert.ToString(dt.Rows[0]["Term_Fee_II"]) != "0" && Convert.ToString(dt.Rows[0]["Term_Fee_II"]) != "0.00")
                    {
                        sb.Append("<tr><td style='width:500px; font-size:14.0pt; '>&nbsp;" + i + "&emsp;&emsp;&emsp;II-Term Fee</td><td style=' width:150px;font-size:14.0pt; '></td>");
                        sb.Append("<td style=' width:150px; font-size:14.0pt;    text-align:right; padding-right:20px;'>" + Convert.ToString(Convert.ToDecimal(dt.Rows[0]["Term_Fee_II"])).PadLeft(10, ' ') + "</td></tr>");

                        totalAmount += Convert.ToDecimal(dt.Rows[0]["Term_Fee_II"]);
                        i++;
                    }
                }


                if (Convert.ToString(dt.Rows[0]["computer_fee"]) != "" && Convert.ToString(dt.Rows[0]["computer_fee"]) != "" && Convert.ToString(dt.Rows[0]["computer_fee"]) != "0" && Convert.ToString(dt.Rows[0]["computer_fee"]) != "0.00")
                {
                    sb.Append("<tr><td style='width:500px; font-size:14.0pt; '>&nbsp;" + i + "&emsp;&emsp;&emsp;Computer Fee</td><td style=' width:150px;font-size:14.0pt; '>" + Months + "</td>");
                    sb.Append("<td style=' width:150px; font-size:14.0pt;  text-align:right; padding-right:20px;'>" + Convert.ToString(Convert.ToDecimal(dt.Rows[0]["computer_fee"]) * Convert.ToInt32(dt.Rows[0]["Noofcompmonth"])).PadLeft(10, ' ') + "</font></td></tr>");
                    totalAmount += Convert.ToDecimal(dt.Rows[0]["computer_fee"]) * Convert.ToInt32(dt.Rows[0]["Noofcompmonth"]);
                    i++;
                }
                if (Convert.ToString(dt.Rows[0]["ExamFee"]) != "" && Convert.ToString(dt.Rows[0]["ExamFee"]) != "" && Convert.ToString(dt.Rows[0]["ExamFee"]) != "0" && Convert.ToString(dt.Rows[0]["ExamFee"]) != "0.00")
                {
                    sb.Append("<tr><td style='width:500px; font-size:14.0pt; '>&nbsp;" + i + "&emsp;&emsp;&emsp;Exam Fee</td><td style=' width:150px;font-size:14.0pt; '></td>");
                    sb.Append("<td style=' width:150px; font-size:14.0pt;  text-align:right; padding-right:20px;'>&emsp;&nbsp;&nbsp;" + Convert.ToString(Convert.ToDecimal(dt.Rows[0]["ExamFee"])).PadLeft(10, ' ') + "</td></tr>");
                    totalAmount += Convert.ToDecimal(dt.Rows[0]["ExamFee"]);
                    i++;
                }
                if (Convert.ToString(dt.Rows[0]["installmentfee"]) != "" && Convert.ToString(dt.Rows[0]["installmentfee"]) != "" && Convert.ToString(dt.Rows[0]["installmentfee"]) != "0" && Convert.ToString(dt.Rows[0]["installmentfee"]) != "0.00")
                {
                    sb.Append("<tr><td style='width:500px; font-size:14.0pt; '>&nbsp;" + i + "&emsp;&emsp;&emsp;Installment / Other Fee</td><td style=' width:150px;font-size:14.0pt; '></td>");
                    sb.Append("<td style=' width:150px; font-size:14.0pt;  text-align:right; padding-right:20px;'>&emsp;&nbsp;&nbsp;&nbsp;&nbsp;" + Convert.ToString(Convert.ToDecimal(dt.Rows[0]["installmentfee"])).PadLeft(10, ' ') + "</td></tr>");
                    totalAmount += Convert.ToDecimal(dt.Rows[0]["installmentfee"]);
                    i++;
                }
                if (Convert.ToString(dt.Rows[0]["latefee"]) != "" && Convert.ToString(dt.Rows[0]["latefee"]) != "" && Convert.ToString(dt.Rows[0]["latefee"]) != "0" && Convert.ToString(dt.Rows[0]["latefee"]) != "0.00")
                {
                    sb.Append("<tr><td style='width:500px; font-size:14.0pt; '>&nbsp;" + i + "&emsp;&emsp;&emsp;Late Fee</td><td style=' width:150px;font-size:14.0pt; '></td>");
                    sb.Append("<td style=' width:150px; font-size:14.0pt;  text-align:right; padding-right:20px;'>&emsp;&nbsp;&nbsp;" + Convert.ToString(Convert.ToDecimal(dt.Rows[0]["latefee"])).PadLeft(10, ' ') + "</td></tr>");
                    totalAmount += Convert.ToDecimal(dt.Rows[0]["latefee"]);
                    i++;
                }
                if (Convert.ToString(dt.Rows[0]["Penalty_amount"]) != "0" && Convert.ToString(dt.Rows[0]["Penalty_amount"]) != "0.00" && (dt.Rows[0]["Penalty_amount"]) != "")
                {
                    sb.Append("<tr><td style='width:500px; font-size:14.0pt; '>&nbsp;" + i + "&emsp;&emsp;&emsp;Penalty Amount</td><td style=' width:150px;font-size:14.0pt; '></td>");
                    sb.Append("<td style=' width:150px; font-size:14.0pt;  text-align:right; padding-right:20px;'> &emsp;&nbsp;&nbsp;" + Convert.ToString(Convert.ToDecimal(dt.Rows[0]["Penalty_amount"])).PadLeft(10, ' ') + "</td></tr>");
                    totalAmount += Convert.ToDecimal(dt.Rows[0]["Penalty_amount"]);
                    i++;
                }



                //if (Convert.ToString(dt.Rows[0]["paymentmode"]) != "3")
                //{
                //sb.Append("<tr><td colspan='6' style='border-top:solid 1px black'></td><tr>");
                //sb.Append("<tr><td style='width:189px; font-size:14pt; '><b>Yearly Fee &emsp;&emsp;&emsp; &emsp; </b>" + Convert.ToDecimal(dt.Rows[0]["batchtotal"]) + "</td>");
                //sb.Append("<td style='width:189px; font-size:14pt; ' align='left'><b>Net Amount</b> </td>");
                //sb.Append("<td style='width:189px; font-size:14pt; ' align='left'><b>Selected Amount</b> </td>");
                //if (Convert.ToString(dt.Rows[0]["TotalFee"]) != "0")
                //{

                //    // sb.Append("<td style=' width:189px; font-size:14.0pt;  text-align:left;'> &emsp;" + Convert.ToString(Convert.ToDecimal(dt.Rows[0]["TotalFee"])).PadLeft(10, ' ') + "</td></tr>");
                //    sb.Append("<td> &emsp;&emsp;" + Convert.ToString(totalAmount.ToString().Contains(".") == false ? totalAmount.ToString() + ".00" : totalAmount.ToString()).PadLeft(10, ' ') + "</td>");
                //}
                //else
                //{
                //    sb.Append("<td > &emsp;&emsp;" + Convert.ToString(totalAmount.ToString().Contains(".") == false ? totalAmount.ToString() + ".00" : totalAmount.ToString()).PadLeft(10, ' ') + "</td>");
                //}
                //}
                // sb.Append("<td style='width:189px; font-size:11pt; text-align:right;'> <font style='padding-right:120px;'>" + Convert.ToString(totaluniformbook.ToString().Contains(".") == false ? totaluniformbook.ToString() + ".00" : totaluniformbook.ToString()).PadLeft(10, ' ') + "</font></td>");


//                string Previous_Balance = operation.ExecuteScalar4Command(string.Format(@"select 
//isnull(
//(select isnull(total_fee,0) from tbladmissionfeemaster where applicant_type='{2}' and acadmic_year={1})
//-
//(select isnull(Fee_Paid,0)+isnull(Discount_Fee,0)-isnull(latefees,0) from tbladmissionfeemaster where applicant_type='{2}' and acadmic_year={1}  and isnull(isbounced,0)=0)
//-
//(select isnull(sum(receipt_amount),0) +isnull(sum(Discount),0)-isnull(sum(latefee),0) from tblfeemaster where applicant_no='{2}' and acadmic_year={1} and fee_type in (9,3) 
//  and isnull(isbounced,0)=0 and receipt_no <(select receipt_no from tblfeemaster where applicant_no='{2}' and acadmic_year={1} and receipt_no={0} and fee_type=9)),0) 'Previous Balance'
//from tbladmissionfeemaster where applicant_type='{2}' and acadmic_year={1}",
//                       Convert.ToString(dt.Rows[0]["Receiptno"]), Convert.ToInt32(HttpContext.Current.Session["year"]), Convert.ToString(dt.Rows[0]["code"])));


              sb.Append("<tr><td colspan='6' style='border-top:solid 1px black'></td><tr>");
              //sb.Append("<tr><td style='width:189px; font-size:14pt; '><b>Previous Balance &emsp;&emsp; </b>" + Previous_Balance + "</td>");
              sb.Append("<tr><td style='width:189px; font-size:14pt; '></td>");

                sb.Append("<td style='width:30%; font-size:14pt; ' align='left'><b>Received Amount</b></td>");
                if (Convert.ToString(dt.Rows[0]["Discount"]) != "0")
                {

                    //sb.Append("<tr><td style='width:189px; font-size:11pt; '>&nbsp;" + i + "&emsp;&emsp;&emsp;Installment Fees</td><td style=' width:170px;font-size:11pt; '></td>");
                    sb.Append("<td style=' width:189px; font-size:14.0pt; text-align:right; padding-right:20px;'> &emsp;" + Convert.ToString(Convert.ToDecimal(dt.Rows[0]["PaidFee"])).PadLeft(10, ' ') + "</td></tr>");
                    //sb.Append("<td style='width:189px; font-size:11pt; text-align:right;'> <font style='padding-right:120px;'>" + "0.00".PadLeft(10, ' ') + "</font></td></tr>");


                }
                else
                {
                    sb.Append("<td > &emsp;&emsp;" + Convert.ToString(totalAmount.ToString().Contains(".") == false ? totalAmount.ToString() + ".00" : totalAmount.ToString()).PadLeft(10, ' ') + "</td>");
                }
                if (Convert.ToInt32(dt.Rows[0]["Discount"]).ToString() != "0")
                {
                    sb.Append("<tr><td colspan='6' style='border-top:solid 1px black'></td><tr>");

                    //sb.Append("<tr><td style='width:189px; font-size:14pt; '><b>Concession Amount&emsp;&emsp;</b>" + Convert.ToString(dt.Rows[0]["Discount"]) + "</td>");
                    sb.Append("<tr><td style='width:189px; font-size:14pt; '><b>Concession Amount&emsp;&nbsp; &nbsp;</b>" + Convert.ToString(dt.Rows[0]["Discount"]) + "</td>");
                    
                    sb.Append("<td style='width:30%; font-size:14pt; ' align='left'><b>Balance Amount</b></td>");
                    if (Convert.ToInt32(dt.Rows[0]["Balance"] == "" ? "0" : dt.Rows[0]["Balance"]).ToString() != "" || Convert.ToInt32(dt.Rows[0]["Balance"] == "" ? "0" : dt.Rows[0]["Balance"]).ToString() != "0" || dt.Rows[0]["Balance"] == DBNull.Value)
                    {
                        sb.Append("<td style=' width:189px; font-size:14.0pt; text-align:right; padding-right:20px;'> &emsp;" + Convert.ToString(Convert.ToString(dt.Rows[0]["Balance"] == "" ? "0.00" : dt.Rows[0]["Balance"])).PadLeft(10, ' ') + "</td></tr>");
                    }
                    else
                    {
                        sb.Append("<td style=' width:189px; font-size:14.0pt; text-align:right; padding-right:20px;'> &emsp;" + Convert.ToString(Convert.ToString(dt.Rows[0]["Balance"] == "" ? "0.00" : dt.Rows[0]["Balance"])).PadLeft(10, ' ') + "</td></tr>");

                    }                    
                }
                else
                {
                    sb.Append("<tr><td colspan='6' style='border-top:solid 1px black'></td><tr>");
                    sb.Append("<tr><td style='width:189px; font-size:14pt; '></td>");

                    sb.Append("<td style='width:30%; font-size:14pt; ' align='left'><b>Balance Amount</b></td>");
                    if (Convert.ToInt32(dt.Rows[0]["Balance"] == "" ? "0" : dt.Rows[0]["Balance"]).ToString() != "" || Convert.ToInt32(dt.Rows[0]["Balance"] == "" ? "0" : dt.Rows[0]["Balance"]).ToString() != "0" || dt.Rows[0]["Balance"] == DBNull.Value)
                    {
                        //sb.Append("<td > &emsp;&emsp; " + Convert.ToString(dt.Rows[0]["Balance"] == "" ? "0.00" : dt.Rows[0]["Balance"]) + "</td></tr>");

                        sb.Append("<td style=' width:189px; font-size:14.0pt; text-align:right; padding-right:20px;'> &emsp;" + Convert.ToString(Convert.ToString(dt.Rows[0]["Balance"] == "" ? "0.00" : dt.Rows[0]["Balance"])).PadLeft(10, ' ') + "</td></tr>");
                    }
                    else
                    {
                        //sb.Append("<td > &emsp;&emsp; " + Convert.ToString(dt.Rows[0]["Balance"] == "" ? "0.00" : dt.Rows[0]["Balance"]) + "</td>");
                        sb.Append("<td style=' width:189px; font-size:14.0pt; text-align:right; padding-right:20px;'> &emsp;" + Convert.ToString(Convert.ToString(dt.Rows[0]["Balance"] == "" ? "0.00" : dt.Rows[0]["Balance"])).PadLeft(10, ' ') + "</td></tr>");

                    }
                }




                //if (Convert.ToString(dt.Rows[0]["paymentmode"]) != "3")
                //{

                //}
            }

            if (Convert.ToInt32(dt.Rows[0]["Discount"]).ToString() != "0" && Convert.ToString(dt.Rows[0]["discount_note"]) != "")
            {
                sb.Append("<tr><td colspan='6' style='border-top:solid 1px black'></td><tr>");
                sb.Append("<tr><td colspan='6'>Concession Reason:-" + Convert.ToString(dt.Rows[0]["discount_note"]) + "</td><tr>");
                //sb.Append("<tr><td style='width:30%;><font style='font-size:14.0pt; font-family:Book Antiqua'>Concession Reason :&emsp;&emsp;" + Convert.ToString(dt.Rows[0]["discount_note"]) + "</font></td></tr>");
                //sb.Append("<td style='width:189px; font-size:11pt; text-align:right;'> <font style='padding-right:120px;'>" + "0.00".PadLeft(10, ' ') + "</font></td></tr>");
                //sb.Append("<td style='width:189px font-size:11pt; text-align:right;'><font style='panding-right:120px;'>" + Convert.ToString(dt.Rows[0]["Discount"]) + "</font></td>");
            }

            sb.Append("<tr><td colspan='3' style='height:30px;'></td></tr>");


            if (Convert.ToString(dt.Rows[0]["paymentmode"]) == "1")
            {
                //if (Convert.ToString(dt.Rows[0]["Isdiscount"]).ToLower() == "true" || dt.Rows[0]["Isdiscount"] == "1")
                //{
                //    sb.Append("<tr><td style='width:30%; text-align: center;'><font style='font-size:14.0pt; font-family:Book Antiqua; color: red; font-weight: bold;'>THIS STUDENT IS RTE STUDENT</font></td></tr>");
                //}
                //else
                sb.Append("<tr><td style='width:30%' colspan='3'><font style='font-size:14.0pt; font-family:Book Antiqua'>Payment Mode:&nbsp;&nbsp;&nbsp;CASH</font></td></tr>");
            }
            else if (Convert.ToString(dt.Rows[0]["paymentmode"]) == "2")
            {
                sb.Append("<tr><td style='width:30%' colspan='3'><font style='font-size:14.0pt; font-family:Book Antiqua'>Payment Mode:&nbsp;&nbsp;&nbsp;CHEQUE</font></td></tr>");
                // sb.Append("<tr><td colspan='3' style='width:30%;border-top:solid 1px black;'><font style='font-size:14.0pt; font-family:Book Antiqua'>Cheque No&nbsp; :" + Convert.ToString(dt.Rows[0]["cno"]).PadLeft(10, ' ') + "</font></td></tr>");
                sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td></tr>");
                sb.Append("<tr><td colspan='3'><table cellspacing='0' cellpadding='0' >");
                // card
                sb.Append("<tr><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>Cheque No. &nbsp; </td><td colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>:&nbsp;" + Convert.ToString(dt.Rows[0]["cno"]) + "</font></td></tr>");
                //if (Convert.ToString(dt.Rows[0]["bank"]).Length < 10)
                //{
                //    sb.Append("<tr><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>Bank Name </td><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>:&nbsp;" + Convert.ToString(dt.Rows[0]["bank"]).ToUpper().PadLeft(10, ' ') + "</font></td>");
                //}
                //else
                //{
                //    sb.Append("<tr><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>Bank Name </td><td colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>:&nbsp;" + Convert.ToString(dt.Rows[0]["bank"]).ToUpper().Substring(0, 10).PadLeft(10, ' ') + "</font></td>");
                //}
                sb.Append("<tr><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>Bank Name </td><td colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>:&nbsp;" + Convert.ToString(dt.Rows[0]["bank"]).ToUpper() + "</font></td>");

                //if (Convert.ToString(dt.Rows[0]["Branch"]).Length < 10)
                //{
                //    sb.Append("<tr><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>Branch </td><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>:&nbsp;" + Convert.ToString(dt.Rows[0]["Branch"]).ToUpper().PadLeft(10, ' ') + "</font></td>");
                //}
                //else
                //{
                //    sb.Append("<tr><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>Branch </td><td colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>:&nbsp;" + Convert.ToString(dt.Rows[0]["Branch"]).ToUpper().Substring(0, 10).PadLeft(10, ' ') + "</font></td>");
                //}
                sb.Append("<tr><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>Branch </td><td colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>:&nbsp;" + Convert.ToString(dt.Rows[0]["Branch"]).ToUpper() + "</font></td>");

                sb.Append("</table></td></tr>");
                //  sb.Append("<tr><td style='font-size:14.0pt;' colspan='3'>Branch&emsp;&emsp;&emsp;:&emsp;" + Convert.ToString(dt.Rows[0]["Branch"]).PadLeft(10, ' ').ToUpper() + "</td></tr>");
            }
            else if (Convert.ToString(dt.Rows[0]["paymentmode"]) == "4")
            {
                sb.Append("<tr><td style='width:30%' colspan='3'><font style='font-size:14.0pt; font-family:Book Antiqua'>Payment Mode:&nbsp;&nbsp;&nbsp;DD</font></td></tr>");
                //  sb.Append("<tr><td colspan='3' style='width:30%;border-top:solid 1px black;'><font style='font-size:14.0pt; font-family:Book Antiqua'>PAYORDER&nbsp; :" + Convert.ToString(dt.Rows[0]["cno"]).PadLeft(10, ' ') + "</font></td></tr>");

                sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td></tr>");
                sb.Append("<tr><td colspan='3'><table cellspacing='0' cellpadding='0' >");
                // card
                sb.Append("<tr><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>DD No &nbsp; </td><td colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>:&nbsp;" + Convert.ToString(dt.Rows[0]["cno"]) + "</font></td></tr>");
                sb.Append("<tr><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>Bank Name </td><td colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>:&nbsp;" + Convert.ToString(dt.Rows[0]["bank"]).ToUpper() + "</font></td>");
                sb.Append("<tr><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>Branch </td><td colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>:&nbsp;" + Convert.ToString(dt.Rows[0]["Branch"]).ToUpper() + "</font></td>");

                sb.Append("</table></td></tr>");
            }
            else if (Convert.ToString(dt.Rows[0]["paymentmode"]) == "3")
            {
                sb.Append("<tr><td colspan='3' style='width:30%'><font style='font-size:14.0pt; font-family:Book Antiqua'>Payment Mode:&nbsp;&nbsp;&nbsp;ONLINE</font></td></tr>");

                // card
                sb.Append("<tr><td style='width:30%;border-top:solid 1px black;' colspan='3'><font style='font-size:14.0pt; font-family:Book Antiqua'>Reference No. &nbsp; :" + Convert.ToString(dt.Rows[0]["cno"]) + "</font></td></tr>");

                sb.Append("<tr><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>Bank Name </td><td colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>:&nbsp;" + Convert.ToString(dt.Rows[0]["bank"]).ToUpper() + "</font></td>");


            }

            else if (Convert.ToString(dt.Rows[0]["paymentmode"]) == "5")
            {
                sb.Append("<tr><td style='width:30%' colspan='3'><font style='font-size:14.0pt; font-family:Book Antiqua'>Payment Mode : UPI</font></td></tr>");
                sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td></tr>");
                sb.Append("<tr><td colspan='3'><table cellspacing='0' cellpadding='0' >");
                // card
                sb.Append("<tr><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>Reference No. &nbsp; </td><td colspan='1'><font style='font-size:14.0pt; font-family:Book Antiqua'>:&nbsp;" + Convert.ToString(dt.Rows[0]["cno"]) + "</font></td></tr>");
                sb.Append("<tr><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>Bank Name </td><td colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>:&nbsp;" + Convert.ToString(dt.Rows[0]["bank"]).ToUpper() + "</font></td>");

                sb.Append("</table></td></tr>");
            }

            if (Convert.ToString(dt.Rows[0]["paymentmode"]) == "2")
            {
                sb.Append("<tr><td colspan='3' style='width:30%'><font style='font-size:14.0pt; font-family:Book Antiqua; color: #0de88d;'>Note:If Cheque Bounced,Penalty will be Rs.500/-</font></td></tr>");
            }

            //sb.Append("<tr><td style='width:30%; height:70px;'></td></tr>");
            sb.Append("<tr><td style='width:30%; height:90px;'></td>");
            sb.Append("<td style='width:30%; height:90px;'><img style='width:80px; margin:0px; height:69px;' src=\"" + operation.MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/RoundStamp.jpeg")) + "\"/></td></tr>");
            sb.Append("<tr><td style='width:55%'>");
            sb.Append("<font style='font-size:14.0pt; font-family:Times New Roman;'>Generated By:" + Convert.ToString(HttpContext.Current.Session["UserName"]) + "</font>");
            sb.Append("</td><td colspan='3'>");
            sb.Append("<font style='font-size:14.0pt; font-family:Times New Roman;margin-right:0;'>Receiver's Signature </font>");

            sb.Append("</td></tr></table>");

            sb.Append("<Table border='0' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; width:100%; background:white;'>");
            sb.Append("<tr><td height='20px'></td></tr>");
            sb.Append("<td>");
            //sb.Append("<tr style='color:red' ><td colspan='3' <font style='font-size:10.5pt;   font-family:Times New Roman; '>NOTE:" + Convert.ToString(dt.Rows[0]["Note"]) + "</font>");
            sb.Append("<font style='font-size:14.0pt; font-family:Times New Roman; color:red;'>Note: After admission, total fees/ part of fees, once paid will not be refunded or transferable or adjustable for cancellation of admission under any circumstances.</font>");
            sb.Append("</td></tr>");
            sb.Append("</table>");

            using (StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]) + "/" + FileName + ".html", false))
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
    public static void ViewFileold(string ReceiptNo, string Tmonth, string Cmonth)
    {
        OperationClass operationclass = new OperationClass();
        try
        {
            
            Entry_computerfeeentry compreceipt = new Entry_computerfeeentry();
            string Month = "";

            DataTable dtPaymentmode = operationclass.GetTable4Command(string.Format(@"select distinct Receipt_no Receiptno,Applicant_no 'code',upper(SurName+' '+Name+' '+Father_Name+' ') as 'Name',
a.Roll_Number RollNumber,case when isnull(a.Gr_Number,0)=0 then 'N.A' else a.Gr_Number end 'GRNumber',a.class_id 'Class',isnull(upper(a.Division),'') division,isnull(latefee,0) latefee,a.currency,
case when ltrim(rtrim(Cheque_DD_No))='null' then '0' else isnull(Cheque_DD_No,0) end cno,convert(varchar(12),Cheque_date,103) cdate,isnull(a.term_fee_I,0) term_fee_I,isnull(a.term_fee_II,0) term_fee_II,a.month_fee,
isnull(a.computer_fee,0) computer_fee,ISNULL(a.ExamFee,0) ExamFee,isnull(a.installmentfee,0) installmentfee,No_Month_Fees,ISNULL(a.Nofocompmonth,0) Noofcompmonth,Receipt_Amount 'TotalFee',Receipt_Amount 'PaidFee',
0 'Balance',convert(varchar,a.Created_On,103) date,Penalty_Amount,b.month_fee 'MonthFee',isnull(Bank_Name,'') bank,isnull(Branch,'') Branch,k.UserName,upper(companyname) SchoolName,
g.address,case when ISNULL(a.Modified_By,'')!='' then a.Modified_By else a.Created_By end 'user' ,a.Discount,g.phonenumber,a.batch_code
,a.paymentmode,a.ID
from tblfeemaster a,tblbatchmaster b,tblcompanymaster g,tblclassmaster c,tblstudentmaster d,tblUserMaster k 
where applicant_no=student_code and a.Modified_By=k.UserId and b.Acadmic_Year=c.Acadmic_Year and a.Acadmic_Year=b.Acadmic_Year and a.class_id=b.batch_for and  
a.acadmic_year=g.companycode and a.Class_ID=c.Class_name  and a.paymentmode=3  and fee_type=3 and receipt_no={0} and a.acadmic_year={1}",
                                                 ReceiptNo, Convert.ToInt32(HttpContext.Current.Session["Year"])));

            if (dtPaymentmode.Rows.Count > 0)
            {
                DataTable dt = operationclass.GetTable4Command(string.Format(@"select distinct Receipt_no Receiptno,Applicant_no 'code',upper(SurName+' '+Name+' '+Father_Name+' ') as 'Name',
a.Roll_Number RollNumber,case when isnull(a.Gr_Number,0)=0 then 'N.A' else a.Gr_Number end 'GRNumber',a.class_id 'Class',isnull(upper(a.Division),'') division,isnull(latefee,0) latefee,a.currency,
case when ltrim(rtrim(Cheque_DD_No))='null' then '0' else isnull(Cheque_DD_No,0) end cno,convert(varchar(12),Cheque_date,103) cdate,isnull(a.term_fee_I,0) term_fee_I,isnull(a.term_fee_II,0) term_fee_II,a.month_fee,
isnull(a.computer_fee,0) computer_fee,ISNULL(a.ExamFee,0) ExamFee,isnull(a.installmentfee,0) installmentfee,No_Month_Fees,ISNULL(a.Nofocompmonth,0) Noofcompmonth,Receipt_Amount 'TotalFee',Receipt_Amount 'PaidFee',
0 'Balance',convert(varchar,a.Created_On,103) date,Penalty_Amount,b.month_fee 'MonthFee',isnull(Bank_Name,'') bank,isnull(Branch,'') Branch,k.UserName,upper(companyname) SchoolName,
g.address,case when ISNULL(a.Modified_By,'')!='' then a.Modified_By else a.Created_By end 'user' ,a.Discount,g.phonenumber,a.batch_code
,a.paymentmode,a.ID
from tblfeemaster a,tblbatchmaster b,tblcompanymaster g,tblclassmaster c,tblstudentmaster d,tblUserMaster k 
where applicant_no=student_code and a.Modified_By=k.UserId and b.Acadmic_Year=c.Acadmic_Year and a.Acadmic_Year=b.Acadmic_Year and a.class_id=b.batch_for and  
a.acadmic_year=g.companycode and a.Class_ID=c.Class_name and fee_type=3 and receipt_no={0} and a.acadmic_year={1}",
                                                    ReceiptNo, Convert.ToInt32(HttpContext.Current.Session["Year"])));

                //HttpContext.Current.Session["FileName"] = operationclass.createTextFileFeeReceipt(dt, "FeeReceipt", "Fees Receipt", Tmonth, Cmonth);
                HttpContext.Current.Session["FileName"] = compreceipt.createTextFileFeeReceipt(dt, "FeeReceipt", "Fees Receipt", Tmonth, Cmonth);

            }

            else
            {
                DataTable dt = operationclass.GetTable4Command(string.Format(@"select distinct Receipt_no Receiptno,Applicant_no 'code',upper(SurName+' '+Name+' '+Father_Name+' ') as 'Name',
a.Roll_Number RollNumber,case when isnull(a.Gr_Number,0)=0 then 'N.A' else a.Gr_Number end 'GRNumber',a.class_id 'Class',isnull(upper(a.Division),'') division,isnull(latefee,0) latefee,a.currency,
case when ltrim(rtrim(Cheque_DD_No))='null' then '0' else isnull(Cheque_DD_No,0) end cno,convert(varchar(12),Cheque_date,103) cdate,isnull(a.term_fee_I,0) term_fee_I,isnull(a.term_fee_II,0) term_fee_II,a.month_fee,
isnull(a.computer_fee,0) computer_fee,ISNULL(a.ExamFee,0) ExamFee,isnull(a.installmentfee,0) installmentfee,No_Month_Fees,ISNULL(a.Nofocompmonth,0) Noofcompmonth,Receipt_Amount 'TotalFee',Receipt_Amount 'PaidFee',
0 'Balance',convert(varchar,a.Created_On,103) date,Penalty_Amount,b.month_fee 'MonthFee',isnull(Bank_Name,'') bank,isnull(Branch,'') Branch,k.UserName,upper(companyname) SchoolName,
g.address,case when ISNULL(a.Modified_By,'')!='' then a.Modified_By else a.Created_By end 'user' ,a.Discount,g.phonenumber,a.batch_code
,a.paymentmode,a.ID
from tblfeemaster a,tblbatchmaster b,tblcompanymaster g,tblclassmaster c,tblstudentmaster d,tblUserMaster k 
where applicant_no=student_code and a.Created_By=k.UserId and b.Acadmic_Year=c.Acadmic_Year and a.Acadmic_Year=b.Acadmic_Year and a.class_id=b.batch_for and  
a.acadmic_year=g.companycode and a.Class_ID=c.Class_name and fee_type=3 and receipt_no={0} and a.acadmic_year={1}",
                                                     ReceiptNo, Convert.ToInt32(HttpContext.Current.Session["Year"])));


                //HttpContext.Current.Session["FileName"] = operationclass.createTextFileFeeReceipt(dt, "FeeReceipt", "Fees Receipt", Tmonth, Cmonth);
                HttpContext.Current.Session["FileName"] = compreceipt.createTextFileFeeReceipt(dt, "FeeReceipt", "Fees Receipt", Tmonth, Cmonth);
            }
        }
        catch (Exception)
        {

            throw;
        }
    }

    public object createTextFileFeeReceiptold(DataTable dt, string FileName, string HeaderName, string Tmonth, string Cmonth)
    {
        OperationClass operation = new OperationClass();
        try
        {
            if (!Directory.Exists(HttpContext.Current.Server.MapPath("../reportfiles/" + Convert.ToString(HttpContext.Current.Session["UserName"]))))
                Directory.CreateDirectory(HttpContext.Current.Server.MapPath("../reportfiles/" + Convert.ToString(HttpContext.Current.Session["Username"])));

            FileInfo ff = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles") + Convert.ToString(HttpContext.Current.Session["Username"]) + "/" + FileName + ".html");
            if (ff.Exists)
                ff.Delete();
            StringBuilder sb = new StringBuilder();
            sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            sb.Append("<BR>");
            if (dt.Rows.Count < 65536)
            {
                
                DataTable orgdt = operation.GetTable4Command("Select * from tblOrgMaster");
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
                sb.Append("<Table border='0' cellspacing='0' cellpadding='0' style='font-size:10.5pt; font-family:Book Antiqua; width:100%;background:white;'>");
                sb.Append("<Tr><Td align='right' rowspan='4' style='margin:0px;'>");
                sb.Append("<img style='width:85px; margin:0px; height:80px;' src=\"" + operation.MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/Picture3.png")) + "\"/></td>");         
                sb.Append("<Td align='left' style='padding-left: 20px;'>");
                // sb.Append("<span style='font-size:13px;'>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;SHREE SANATAN DHARAM EDUCATION SOCIETY (REGD.)</span><br/>");
                sb.Append("<span style='font-size:18px; font-family:Book Antiqua;color:#03789c;'><b>" + Convert.ToString(orgdt.Rows[0]["orgname"]) + " </b></span></td>");
                // sb.Append("<tr><Td style='word-wrap: break-word; margin-top:0px; color:#03789c;  padding-left: 50px;'>" + System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(Convert.ToString(a)) + "</Td></Tr>");
                sb.Append("<tr><Td style='word-wrap: break-word; margin-top:0px; color:#03789c;  padding-left: 20px;'>" + Convert.ToString(orgdt.Rows[0]["address"]) + "</Td></Tr>");

                sb.Append("<tr><Td style='word-wrap: break-word; margin-top:0px; color:#03789c; padding-left: 20px;'>Tel: " + Convert.ToString(orgdt.Rows[0]["telephoneno"]) + "  " + Convert.ToString(orgdt.Rows[0]["alternateno"]) + "</Td></Tr>");
                sb.Append("</td></tr></Table>");

                sb.Append("</header>");
                
                if (Convert.ToString(dt.Rows[0]["batch_code"]) == "JR.COLLEGE")
                {
                    sb.Append("<Table align='center' style='margin-top:10px;'><tr><td align='center'><font style='font-size:20px; font-family:Book Antiqua;'> <b>COMPUTER - RECEIPT</b></font></td></tr><tr><td align='center'><b>JUNIOR COLLEGE</b></td></tr></Table>");
                }
                else
                {
                    sb.Append("<Table align='center' style='margin-top:10px;'><tr><td align='center'><font style='font-size:20px; font-family:Book Antiqua;'> <b>COMPUTER - RECEIPT</b></font></td></tr><tr><td align='center'><b>" + Convert.ToString(dt.Rows[0]["batch_code"]) + "</b></td></tr></Table>");
                }
                sb.Append("<table align='center' cellSpacing='0' cellPadding='0'>");

                if (Convert.ToString(dt.Rows[0]["batch_code"]) == "JR.COLLEGE")
                {
                    sb.AppendFormat(@"<tr><td colspan='4' style='border-top:solid 1px black'>
  <table style='width:100%;font-size:14.0pt; font-family:Book Antiqua;' align='center' cellspacing='0' cellpadding='0'>
    <tbody>
      <tr>
      <td style='width:25%;'>Academic Year </td>
      <td style='width:25%;'>:&nbsp;{0} </td>
      <td style='width:25%;'>Date</td>
      <td style='width:25%;'>:&nbsp;{1} </td>
    </tr>
      <tr>
      <td style='width:25%;'>Student Code</td>
      <td style='width:25%;'>:&nbsp;{3} </td>
      <td style='width:25%;'>Receipt No</td>
      <td style='width:25%;'>:&nbsp;{2} </td>
    </tr>
       
      <tr>
      <td style='width:25%;'>Student's Name </td>
      <td  colspan='3'>:&nbsp;{4} </td>
    </tr>
       <tr>
      <td style='width:25%;'>Class </td>
      <td  colspan='3'>:&nbsp;{5} </td>
    </tr>
      <tr>
      <td style='width:25%;'>Division </td>
      <td  colspan='3'>:&nbsp;{6} </td>
    </tr>
  </tbody></table>
  </td>
</tr>", Convert.ToString(HttpContext.Current.Session["acadmicyear"]), Convert.ToString(dt.Rows[0]["date"]), Convert.ToString(dt.Rows[0]["ReceiptNo"]), Convert.ToString(dt.Rows[0]["code"]), Convert.ToString(dt.Rows[0]["Name"]), Convert.ToString(dt.Rows[0]["class"]), Convert.ToString(dt.Rows[0]["division"]));
                }
                else
                {

                    sb.AppendFormat(@"<tr><td colspan='4' style='border-top:solid 1px black'>
  <table style='width:100%;font-size:14.0pt; font-family:Book Antiqua;' align='center' cellspacing='0' cellpadding='0'>
    <tbody>
      <tr>
      <td style='width:25%;'>Academic Year </td>
      <td style='width:25%;'>:&nbsp;{0} </td>
      <td style='width:25%;'>Date</td>
      <td style='width:25%;'>:&nbsp;{1} </td>
    </tr>
      <tr>
      <td style='width:15%;'>Student Code</td>
      <td style='width:20%;'>:&nbsp;{3} </td>
      <td style='width:20%;'>Receipt No</td>
      <td style='width:32%;'>:&nbsp;{2} </td>
    </tr>
       
      <tr>
      <td style='width:15%;'>Student's Name </td>
      <td style='width:30%;' colspan='3'>:&nbsp;{4} </td>
    </tr>
       <tr>
      <td style='width:11%;'>Class </td>
      <td style='width:20%;'>:&nbsp;{5} </td>
      <td style='width:18%;'>Division </td>
      <td style='width:32%;'>:&nbsp;{6} </td>
    </tr>
  </tbody></table>
  </td>
</tr>", Convert.ToString(HttpContext.Current.Session["acadmicyear"]), Convert.ToString(dt.Rows[0]["date"]), Convert.ToString(dt.Rows[0]["ReceiptNo"]), Convert.ToString(dt.Rows[0]["code"]), Convert.ToString(dt.Rows[0]["Name"]), Convert.ToString(dt.Rows[0]["class"]), Convert.ToString(dt.Rows[0]["Division"]));
                }

                //sb.Append("<tr><td style='font-size:11pt; ' >&nbsp;Division &emsp;&emsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;:&nbsp;" + Convert.ToString(dt.Rows[0]["division"]) + "</td><td style='width:170px; '></td><td style='width:189px; '>Roll No &emsp;:&nbsp;" + Convert.ToString(dt.Rows[0]["Rollnumber"]) + "</td></tr>");
                sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td><tr>");
                sb.Append("<tr><td colspan='2' style='font-size:14.0pt;'>&nbsp;Sr No. &emsp;Particular's</td><td style='font-size:14.0pt; width:200px; text-align:right; padding-right:10px;'>Amount(Rs.)</td></tr>");
                sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td></tr>");
                Int32 i = 1;
                decimal totalAmount = 0;

                string Month = "", Months = "";
                string strmonth = "", str1month = "";            


                #region computer
                if (Convert.ToInt32(dt.Rows[0]["Noofcompmonth"]) > 0)
                {
                    Int32 intMonths = 0, PMonth = 0; string str2 = "", str21 = "";

                    string previousmonth = operation.ExecuteScalar4Command(
string.Format(@"select isnull(b.noofcomputermonth,0)
 from tblstudentmaster a,tbladmissionfeemaster b,tblbatchmaster c where b.batch_code=c.batchcode and b.class_name=c.batch_for and 
convert(varchar,student_code)=applicant_type and b.acadmic_year={1} and isnull(iscancelled,0)=0 and b.acadmic_year=c.acadmic_year and 
student_code={0}", dt.Rows[0]["code"], Convert.ToInt32(HttpContext.Current.Session["Year"])));

                    string NoofMonth_fee = operation.ExecuteScalar4Command(
string.Format(@"select sum(Nofocompmonth)from tblfeemaster where applicant_no='{0}' and fee_type in (3) and acadmic_year={1} and id<{2}", dt.Rows[0]["code"], Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dt.Rows[0]["Id"])));

                    if (Convert.ToInt32(dt.Rows[0]["Noofcompmonth"]) == 1)
                    {
                        intMonths = Convert.ToInt32(dt.Rows[0]["Noofcompmonth"]) * 1 - 1;
                        PMonth = Convert.ToInt32(Convert.ToInt32(previousmonth == "" ? "0" : previousmonth) + Convert.ToInt32(NoofMonth_fee == "" ? "0" : NoofMonth_fee)) * 1 + 1;
                    }
                    else if (Convert.ToInt32(dt.Rows[0]["Noofcompmonth"]) == 2)
                    {
                        intMonths = Convert.ToInt32(dt.Rows[0]["Noofcompmonth"]) * 3 - 1;
                        PMonth = Convert.ToInt32(Convert.ToInt32(previousmonth == "" ? "0" : previousmonth) + Convert.ToInt32(NoofMonth_fee == "" ? "0" : NoofMonth_fee)) * 3 + 1;
                    }
                    else if (Convert.ToInt32(dt.Rows[0]["Noofcompmonth"]) == 3)
                    {
                        intMonths = Convert.ToInt32(dt.Rows[0]["Noofcompmonth"]) * 6 - 1;
                        PMonth = Convert.ToInt32(Convert.ToInt32(previousmonth == "" ? "0" : previousmonth) + Convert.ToInt32(NoofMonth_fee == "" ? "0" : NoofMonth_fee)) * 6 + 1;
                    }
                    else if (Convert.ToInt32(dt.Rows[0]["Noofcompmonth"]) == 4)
                    {
                        intMonths = Convert.ToInt32(dt.Rows[0]["Noofcompmonth"]) * 12 - 1;
                        PMonth = Convert.ToInt32(Convert.ToInt32(previousmonth == "" ? "0" : previousmonth) + Convert.ToInt32(NoofMonth_fee == "" ? "0" : NoofMonth_fee)) * 12 + 1;
                    }

                    str21 = Convert.ToString(operation.GetMMonth(PMonth.ToString()));
                    str2 = Convert.ToString(operation.GetMMonth((PMonth + intMonths).ToString()));
                    if (str21 == str2)
                        Months = str21;
                    else
                        Months = str21 + "-" + str2;
                }
                #endregion
                if (Convert.ToString(dt.Rows[0]["Month_Fee"]) != "" && Convert.ToString(dt.Rows[0]["Month_Fee"]) != "" && Convert.ToString(dt.Rows[0]["Month_Fee"]) != "0" && Convert.ToString(dt.Rows[0]["Month_Fee"]) != "0.00")
                {
                    sb.Append("<tr><td style='width:300px; font-size:14.0pt;'>&nbsp;" + i + "&emsp;&emsp;&emsp;Tuition Fee</td><td style=' width:170px;font-size:14.0pt; '>" + Tmonth + "</td>");
                    sb.Append("<td style='width:189px; font-size:14.0pt;  text-align:right; padding-right:20px;'>&emsp;" + Convert.ToString(Convert.ToDecimal(dt.Rows[0]["Month_Fee"]) * Convert.ToInt32(dt.Rows[0]["No_Month_Fees"])).PadLeft(10, ' ') + "</td></tr>");
                    totalAmount += Convert.ToDecimal(dt.Rows[0]["Month_Fee"]) * Convert.ToInt32(dt.Rows[0]["No_Month_Fees"]);
                    i++;
                }
                if (Convert.ToString(dt.Rows[0]["batch_code"]) == "JR.COLLEGE")
                {
                    if (Convert.ToString(dt.Rows[0]["term_fee_I"]) != "" && Convert.ToString(dt.Rows[0]["Term_Fee_I"]) != "" && Convert.ToString(dt.Rows[0]["Term_Fee_I"]) != "0" && Convert.ToString(dt.Rows[0]["Term_Fee_I"]) != "0.00")
                    {
                        sb.Append("<tr><td style='width:300px; font-size:14.0pt; '>&nbsp;" + i + "&emsp;&emsp;&emsp;Tuition/Term 1 Fee</td><td style=' width:170px;font-size:14.0pt; '></td>");
                        sb.Append("<td style=' width:189px; font-size:14.0pt;   text-align:right; padding-right:20px;'>&emsp;&nbsp;&nbsp;" + Convert.ToString(Convert.ToDecimal(dt.Rows[0]["Term_Fee_I"])).PadLeft(10, ' ') + "</td></tr>");
                        totalAmount += Convert.ToDecimal(dt.Rows[0]["Term_Fee_I"]);
                        i++;
                    }
                }
                else
                {
                    if (Convert.ToString(dt.Rows[0]["term_fee_I"]) != "" && Convert.ToString(dt.Rows[0]["Term_Fee_I"]) != "" && Convert.ToString(dt.Rows[0]["Term_Fee_I"]) != "0" && Convert.ToString(dt.Rows[0]["Term_Fee_I"]) != "0.00")
                    {
                        sb.Append("<tr><td style='width:300px; font-size:14.0pt; '>&nbsp;" + i + "&emsp;&emsp;&emsp;I-Term Fee</td><td style=' width:170px;font-size:14.0pt; '></td>");
                        sb.Append("<td style=' width:189px; font-size:14.0pt;    text-align:right; padding-right:20px;'>&emsp;&nbsp;&nbsp;" + Convert.ToString(Convert.ToDecimal(dt.Rows[0]["Term_Fee_I"])).PadLeft(10, ' ') + "</td></tr>");
                        totalAmount += Convert.ToDecimal(dt.Rows[0]["Term_Fee_I"]);
                        i++;
                    }
                }

                if (Convert.ToString(dt.Rows[0]["batch_code"]) == "JR.COLLEGE")
                {
                    if (Convert.ToString(dt.Rows[0]["term_fee_II"]) != "" && Convert.ToString(dt.Rows[0]["Term_Fee_II"]) != "" && Convert.ToString(dt.Rows[0]["Term_Fee_II"]) != "0" && Convert.ToString(dt.Rows[0]["Term_Fee_II"]) != "0.00")
                    {
                        sb.Append("<tr><td style='width:300px; font-size:14.0pt; '>&nbsp;" + i + "&emsp;&emsp;&emsp;Tuition/Term 2 Fee</td><td style=' width:170px;font-size:14.0pt; '></td>");
                        sb.Append("<td style=' width:189px; font-size:14.0pt;   text-align:right; padding-right:20px;'>&emsp;&nbsp;&nbsp;" + Convert.ToString(Convert.ToDecimal(dt.Rows[0]["Term_Fee_II"])).PadLeft(10, ' ') + "</td></tr>");
                        totalAmount += Convert.ToDecimal(dt.Rows[0]["Term_Fee_II"]);
                        i++;
                    }
                }
                else
                {
                    if (Convert.ToString(dt.Rows[0]["term_fee_II"]) != "" && Convert.ToString(dt.Rows[0]["Term_Fee_II"]) != "" && Convert.ToString(dt.Rows[0]["Term_Fee_II"]) != "0" && Convert.ToString(dt.Rows[0]["Term_Fee_II"]) != "0.00")
                    {
                        sb.Append("<tr><td style='width:300px; font-size:14.0pt; '>&nbsp;" + i + "&emsp;&emsp;&emsp;II-Term Fee</td><td style=' width:170px;font-size:14.0pt; '></td>");
                        sb.Append("<td style=' width:189px; font-size:14.0pt;   text-align:right; padding-right:20px;'>&emsp;&nbsp;&nbsp;" + Convert.ToString(Convert.ToDecimal(dt.Rows[0]["Term_Fee_II"])).PadLeft(10, ' ') + "</td></tr>");
                        totalAmount += Convert.ToDecimal(dt.Rows[0]["Term_Fee_II"]);
                        i++;
                    }
                }
                //if (Convert.ToString(dt.Rows[0]["computer_fee"]) != "" && Convert.ToString(dt.Rows[0]["computer_fee"]) != "" && Convert.ToString(dt.Rows[0]["computer_fee"]) != "0" && Convert.ToString(dt.Rows[0]["computer_fee"]) != "0.00")
                //{
                //    sb.Append("<tr><td style='width:300px; font-size:14.0pt; '>&nbsp;" + i + "&emsp;&emsp;&emsp;Computer Fee</td><td style=' width:170px;font-size:14.0pt; '>" + Cmonth + "</td>");
                //    sb.Append("<td style=' width:189px; font-size:14.0pt;  text-align:right; padding-right:20px;'><font style='padding-right:120px;'>&emsp;&nbsp;&nbsp;" + Convert.ToString(Convert.ToDecimal(dt.Rows[0]["computer_fee"]) * Convert.ToInt32(dt.Rows[0]["Noofcompmonth"])).PadLeft(10, ' ') + "</font></td></tr>");
                //    totalAmount += Convert.ToDecimal(dt.Rows[0]["computer_fee"]) * Convert.ToInt32(dt.Rows[0]["Noofcompmonth"]);
                //    i++;
                //}

                if (Convert.ToString(dt.Rows[0]["batch_code"]) == "JR.COLLEGE")
                {
                    if (Convert.ToString(dt.Rows[0]["computer_fee"]) != "" && Convert.ToString(dt.Rows[0]["computer_fee"]) != "" && Convert.ToString(dt.Rows[0]["computer_fee"]) != "0" && Convert.ToString(dt.Rows[0]["computer_fee"]) != "0.00")
                    {
                        sb.Append("<tr><td style='width:500px; font-size:14.0pt; '>&nbsp;" + i + "&emsp;&emsp;&emsp;Computer Fee</td><td style=' width:150px;font-size:14.0pt; '>" + Months + "</td>");
                        sb.Append("<td style=' width:150px; font-size:14.0pt;  text-align:right; padding-right:20px;'>" + Convert.ToString(Convert.ToDecimal(dt.Rows[0]["computer_fee"]) * Convert.ToInt32(dt.Rows[0]["Noofcompmonth"])).PadLeft(10, ' ') + "</font></td></tr>");
                        totalAmount += Convert.ToDecimal(dt.Rows[0]["computer_fee"]) * Convert.ToInt32(dt.Rows[0]["Noofcompmonth"]);
                        i++;
                    }
                }
                else
                {
                    if (Convert.ToString(dt.Rows[0]["computer_fee"]) != "" && Convert.ToString(dt.Rows[0]["computer_fee"]) != "" && Convert.ToString(dt.Rows[0]["computer_fee"]) != "0" && Convert.ToString(dt.Rows[0]["computer_fee"]) != "0.00")
                    {
                        sb.Append("<tr><td style='width:500px; font-size:14.0pt; '>&nbsp;" + i + "&emsp;&emsp;&emsp;Computer Fee</td><td style=' width:150px;font-size:14.0pt; '>" + Months + "</td>");
                        sb.Append("<td style=' width:150px; font-size:14.0pt;  text-align:right; padding-right:20px;'>" + Convert.ToString(Convert.ToDecimal(dt.Rows[0]["computer_fee"]) * Convert.ToInt32(dt.Rows[0]["Noofcompmonth"])).PadLeft(10, ' ') + "</font></td></tr>");
                        totalAmount += Convert.ToDecimal(dt.Rows[0]["computer_fee"]) * Convert.ToInt32(dt.Rows[0]["Noofcompmonth"]);
                        i++;
                    }
                }

                if (Convert.ToString(dt.Rows[0]["ExamFee"]) != "" && Convert.ToString(dt.Rows[0]["ExamFee"]) != "" && Convert.ToString(dt.Rows[0]["ExamFee"]) != "0" && Convert.ToString(dt.Rows[0]["ExamFee"]) != "0.00")
                {
                    sb.Append("<tr><td style='width:300px; font-size:14.0pt; '>&nbsp;" + i + "&emsp;&emsp;&emsp;Exam Fee</td><td style=' width:170px;font-size:14.0pt; '></td>");
                    sb.Append("<td style=' width:189px; font-size:14.0pt;  text-align:right; padding-right:20px;'>&emsp;&nbsp;&nbsp;" + Convert.ToString(Convert.ToDecimal(dt.Rows[0]["ExamFee"])).PadLeft(10, ' ') + "</td></tr>");
                    totalAmount += Convert.ToDecimal(dt.Rows[0]["ExamFee"]);
                    i++;
                }
                if (Convert.ToString(dt.Rows[0]["installmentfee"]) != "" && Convert.ToString(dt.Rows[0]["installmentfee"]) != "" && Convert.ToString(dt.Rows[0]["installmentfee"]) != "0" && Convert.ToString(dt.Rows[0]["installmentfee"]) != "0.00")
                {
                    sb.Append("<tr><td style='width:325px; font-size:14.0pt; '>&nbsp;" + i + "&emsp;&emsp;&emsp;Installment / Other Fee</td><td style=' width:170px;font-size:14.0pt; '></td>");
                    sb.Append("<td style=' width:189px; font-size:14.0pt;  text-align:right; padding-right:20px;'>&emsp;&nbsp;&nbsp;&nbsp;&nbsp;" + Convert.ToString(Convert.ToDecimal(dt.Rows[0]["installmentfee"])).PadLeft(10, ' ') + "</td></tr>");
                    totalAmount += Convert.ToDecimal(dt.Rows[0]["installmentfee"]);
                    i++;
                }
                if (Convert.ToString(dt.Rows[0]["latefee"]) != "" && Convert.ToString(dt.Rows[0]["latefee"]) != "" && Convert.ToString(dt.Rows[0]["latefee"]) != "0" && Convert.ToString(dt.Rows[0]["latefee"]) != "0.00")
                {
                    sb.Append("<tr><td style='width:300px; font-size:14.0pt; '>&nbsp;" + i + "&emsp;&emsp;&emsp;Late Fee</td><td style=' width:170px;font-size:14.0pt; '></td>");
                    sb.Append("<td style=' width:189px; font-size:14.0pt;  text-align:right; padding-right:20px;'>&emsp;&nbsp;&nbsp;" + Convert.ToString(Convert.ToDecimal(dt.Rows[0]["latefee"])).PadLeft(10, ' ') + "</td></tr>");
                    totalAmount += Convert.ToDecimal(dt.Rows[0]["latefee"]);
                    i++;
                }
                if (Convert.ToString(dt.Rows[0]["Penalty_amount"]) != "0" && Convert.ToString(dt.Rows[0]["Penalty_amount"]) != "0.00" && (dt.Rows[0]["Penalty_amount"]) != "")
                {
                    sb.Append("<tr><td style='width:300px; font-size:14.0pt; '>&nbsp;" + i + "&emsp;&emsp;&emsp;Penalty Amount</td><td style=' width:170px;font-size:14.0pt; '></td>");
                    sb.Append("<td style=' width:189px; font-size:14.0pt;  text-align:right; padding-right:20px;'> &emsp;&nbsp;&nbsp;" + Convert.ToString(Convert.ToDecimal(dt.Rows[0]["Penalty_amount"])).PadLeft(10, ' ') + "</td></tr>");
                    totalAmount += Convert.ToDecimal(dt.Rows[0]["Penalty_amount"]);
                    i++;
                }

                if (Convert.ToString(dt.Rows[0]["paymentmode"]) != "3")
                {
                    //sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td><tr>");
                    //sb.Append("<tr><td style='width:189px; font-size:14pt; '>Total Fees</td><td style='width:170px '></td>");
                    if (Convert.ToString(dt.Rows[0]["TotalFee"]) != "0")
                    {

                        // sb.Append("<td style=' width:189px; font-size:14.0pt;  text-align:left;'> &emsp;" + Convert.ToString(Convert.ToDecimal(dt.Rows[0]["TotalFee"])).PadLeft(10, ' ') + "</td></tr>");
                       // sb.Append("<td style='width:189px; font-size:14.0pt; text-align:right; padding-right:20px;'> &emsp;" + Convert.ToString(totalAmount.ToString().Contains(".") == false ? totalAmount.ToString() + ".00" : totalAmount.ToString()).PadLeft(10, ' ') + "</td>");
                    }
                    else
                    {
                        //sb.Append("<td style='width:189px; font-size:14.0pt; text-align:right; padding-right:20px;'> &emsp;" + Convert.ToString(totalAmount.ToString().Contains(".") == false ? totalAmount.ToString() + ".00" : totalAmount.ToString()).PadLeft(10, ' ') + "</td>");
                    }
                }
                // sb.Append("<td style='width:189px; font-size:11pt; text-align:right;'> <font style='padding-right:120px;'>" + Convert.ToString(totaluniformbook.ToString().Contains(".") == false ? totaluniformbook.ToString() + ".00" : totaluniformbook.ToString()).PadLeft(10, ' ') + "</font></td>");

                sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td><tr>");
                sb.Append("<tr><td style='width:189px; font-size:14pt; '>Paid Fees</td><td style='width:170px '></td>");
                if (Convert.ToString(dt.Rows[0]["Discount"]) != "0")
                {

                    //sb.Append("<tr><td style='width:189px; font-size:11pt; '>&nbsp;" + i + "&emsp;&emsp;&emsp;Installment Fees</td><td style=' width:170px;font-size:11pt; '></td>");
                    sb.Append("<td style=' width:189px; font-size:14.0pt; text-align:right; padding-right:20px;'> &emsp;" + Convert.ToString(Convert.ToDecimal(dt.Rows[0]["PaidFee"])).PadLeft(10, ' ') + "</td></tr>");
                    //sb.Append("<td style='width:189px; font-size:11pt; text-align:right;'> <font style='padding-right:120px;'>" + "0.00".PadLeft(10, ' ') + "</font></td></tr>");


                }
                else
                {
                    sb.Append("<td style='width:189px; font-size:14.0pt; text-align:right; padding-right:20px;'> &emsp;" + Convert.ToString(totalAmount.ToString().Contains(".") == false ? totalAmount.ToString() + ".00" : totalAmount.ToString()).PadLeft(10, ' ') + "</td>");
                }
                if (Convert.ToInt32(dt.Rows[0]["Discount"]).ToString() != "0")
                {
                    sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td><tr>");
                    sb.Append("<tr><td style='width:189px; font-size:14pt; '>Discount</td><td style='width:170px '></td>");
                    sb.Append("<td style=' width:189px; font-size:14.0pt; text-align:right; padding-right:20px;'> &emsp;" + Convert.ToString(dt.Rows[0]["Discount"]) + "</td></tr>");
                    //sb.Append("<tr><td   colspan='3' style='font-size:14.0pt;  text-align:left;'>Concession Reason : &emsp;" + Convert.ToString(dt.Rows[0]["discount_note"]).ToUpper() + "</td></tr>");

                    //sb.Append("<td style='width:189px; font-size:11pt; text-align:right;'> <font style='padding-right:120px;'>" + "0.00".PadLeft(10, ' ') + "</font></td></tr>");
                    //sb.Append("<td style='width:189px font-size:11pt; text-align:right;'><font style='panding-right:120px;'>" + Convert.ToString(dt.Rows[0]["Discount"]) + "</font></td>");
                }


                if (Convert.ToString(dt.Rows[0]["paymentmode"]) != "3")
                {
                    if (Convert.ToInt32(dt.Rows[0]["Balance"] == "" ? "0" : dt.Rows[0]["Balance"]).ToString() != "" || Convert.ToInt32(dt.Rows[0]["Balance"] == "" ? "0" : dt.Rows[0]["Balance"]).ToString() != "0" || dt.Rows[0]["Balance"] == DBNull.Value)
                    {
                        sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td><tr>");
                        sb.Append("<tr><td style='width:189px; font-size:14pt; '>Balance</td><td style='width:170px '></td>");
                        sb.Append("<td style=' width:189px; font-size:14.0pt; text-align:right; padding-right:20px;'> &emsp;&emsp;&emsp;" + Convert.ToString(dt.Rows[0]["Balance"] == "" ? "0.00" : dt.Rows[0]["Balance"]) + "</td></tr>");

                    }
                    else
                    {
                        sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td><tr>");
                        sb.Append("<tr><td style='width:189px; font-size:14pt; '>Balance</td><td style='width:170px '></td>");
                        sb.Append("<td style=' width:189px; font-size:14.0pt; text-align:right; padding-right:20px;'> &emsp;" + Convert.ToString(dt.Rows[0]["Balance"] == "" ? "0.00" : dt.Rows[0]["Balance"]) + "</td></tr>");
                    }
                }
            }

            if (Convert.ToInt32(dt.Rows[0]["Discount"]).ToString() != "0" && Convert.ToString(dt.Rows[0]["discount_note"]) != "")
            {
                sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td><tr>");
                //sb.Append("<tr><td style='width:189px; font-size:14pt; '>Discount</td><td style='width:170px '></td>");
                //sb.Append("<td style=' width:189px; font-size:14.0pt;  text-align:left;'> &emsp;" + Convert.ToString(dt.Rows[0]["Discount"]) + "</td></tr>");
                sb.Append("<tr><td   colspan='3' style='font-size:14.0pt; text-align:right; padding-right:20px;'>Concession Reason : &emsp;" + Convert.ToString(dt.Rows[0]["discount_note"]).ToUpper() + "</td></tr>");

                //sb.Append("<td style='width:189px; font-size:11pt; text-align:right;'> <font style='padding-right:120px;'>" + "0.00".PadLeft(10, ' ') + "</font></td></tr>");
                //sb.Append("<td style='width:189px font-size:11pt; text-align:right;'><font style='panding-right:120px;'>" + Convert.ToString(dt.Rows[0]["Discount"]) + "</font></td>");
            }

            sb.Append("<tr><td colspan='3' style='height:30px;'></td></tr>");


            if (Convert.ToString(dt.Rows[0]["paymentmode"]) == "1")
            {
                //if (Convert.ToString(dt.Rows[0]["Isdiscount"]).ToLower() == "true" || dt.Rows[0]["Isdiscount"] == "1")
                //{
                //    sb.Append("<tr><td style='width:30%; text-align: center;'><font style='font-size:14.0pt; font-family:Book Antiqua; color: red; font-weight: bold;'>THIS STUDENT IS RTE STUDENT</font></td></tr>");
                //}
                //else
                sb.Append("<tr><td style='width:30%' colspan='3'><font style='font-size:14.0pt; font-family:Book Antiqua'>Payment Mode:&nbsp;&nbsp;&nbsp;CASH</font></td></tr>");
            }
            else if (Convert.ToString(dt.Rows[0]["paymentmode"]) == "2")
            {
                sb.Append("<tr><td style='width:30%' colspan='3'><font style='font-size:14.0pt; font-family:Book Antiqua'>Payment Mode:&nbsp;&nbsp;&nbsp;CHEQUE</font></td></tr>");
                // sb.Append("<tr><td colspan='3' style='width:30%;border-top:solid 1px black;'><font style='font-size:14.0pt; font-family:Book Antiqua'>Cheque No&nbsp; :" + Convert.ToString(dt.Rows[0]["cno"]).PadLeft(10, ' ') + "</font></td></tr>");
                sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td></tr>");
                sb.Append("<tr><td colspan='3'><table cellspacing='0' cellpadding='0' >");
                // card
                sb.Append("<tr><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>Cheque No. &nbsp; </td><td colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>:&nbsp;" + Convert.ToString(dt.Rows[0]["cno"]).PadLeft(10, ' ') + "</font></td></tr>");
                if (Convert.ToString(dt.Rows[0]["bank"]).Length < 10)
                {
                    sb.Append("<tr><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>Bank Name </td><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>:&nbsp;" + Convert.ToString(dt.Rows[0]["bank"]).ToUpper().PadLeft(10, ' ') + "</font></td>");
                }
                else
                {
                    sb.Append("<tr><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>Bank Name </td><td colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>:&nbsp;" + Convert.ToString(dt.Rows[0]["bank"]).ToUpper().Substring(0, 10).PadLeft(10, ' ') + "</font></td>");
                }
                if (Convert.ToString(dt.Rows[0]["Branch"]).Length < 10)
                {
                    sb.Append("<tr><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>Branch </td><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>:&nbsp;" + Convert.ToString(dt.Rows[0]["Branch"]).ToUpper().PadLeft(10, ' ') + "</font></td>");
                }
                else
                {
                    sb.Append("<tr><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>Branch </td><td colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>:&nbsp;" + Convert.ToString(dt.Rows[0]["Branch"]).ToUpper().Substring(0, 10).PadLeft(10, ' ') + "</font></td>");
                }
                sb.Append("</table></td></tr>");
                //  sb.Append("<tr><td style='font-size:14.0pt;' colspan='3'>Branch&emsp;&emsp;&emsp;:&emsp;" + Convert.ToString(dt.Rows[0]["Branch"]).PadLeft(10, ' ').ToUpper() + "</td></tr>");
            }
            else if (Convert.ToString(dt.Rows[0]["paymentmode"]) == "4")
            {
                sb.Append("<tr><td style='width:30%' colspan='3'><font style='font-size:14.0pt; font-family:Book Antiqua'>Payment Mode:&nbsp;&nbsp;&nbsp;PAYORDER</font></td></tr>");
                //  sb.Append("<tr><td colspan='3' style='width:30%;border-top:solid 1px black;'><font style='font-size:14.0pt; font-family:Book Antiqua'>PAYORDER&nbsp; :" + Convert.ToString(dt.Rows[0]["cno"]).PadLeft(10, ' ') + "</font></td></tr>");

                sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td></tr>");
                sb.Append("<tr><td colspan='3'><table cellspacing='0' cellpadding='0' >");
                // card
                sb.Append("<tr><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>PAYORDER &nbsp; </td><td colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>:&nbsp;" + Convert.ToString(dt.Rows[0]["cno"]).PadLeft(10, ' ') + "</font></td></tr>");
                if (Convert.ToString(dt.Rows[0]["bank"]).Length < 10)
                {
                    sb.Append("<tr><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>Bank Name </td><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>:&nbsp;" + Convert.ToString(dt.Rows[0]["bank"]).ToUpper().PadLeft(10, ' ') + "</font></td>");
                }
                else
                {
                    sb.Append("<tr><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>Bank Name </td><td colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>:&nbsp;" + Convert.ToString(dt.Rows[0]["bank"]).ToUpper().Substring(0, 10).PadLeft(10, ' ') + "</font></td>");
                }
                if (Convert.ToString(dt.Rows[0]["Branch"]).Length < 10)
                {
                    sb.Append("<tr><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>Branch </td><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>:&nbsp;" + Convert.ToString(dt.Rows[0]["Branch"]).ToUpper().PadLeft(10, ' ') + "</font></td>");
                }
                else
                {
                    sb.Append("<tr><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>Branch </td><td colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>:&nbsp;" + Convert.ToString(dt.Rows[0]["Branch"]).ToUpper().Substring(0, 10).PadLeft(10, ' ') + "</font></td>");
                }
                sb.Append("</table></td></tr>");
            }
            else if (Convert.ToString(dt.Rows[0]["paymentmode"]) == "3")
            {
                sb.Append("<tr><td colspan='3' style='width:30%'><font style='font-size:14.0pt; font-family:Book Antiqua'>Payment Mode:&nbsp;&nbsp;&nbsp;ONLINE</font></td></tr>");

                // card
                sb.Append("<tr><td style='width:30%;border-top:solid 1px black;' colspan='3'><font style='font-size:14.0pt; font-family:Book Antiqua'>Refrence No. &nbsp; :" + Convert.ToString(dt.Rows[0]["cno"]).PadLeft(10, ' ') + "</font></td></tr>");

                //if (Convert.ToString(dt.Rows[0]["bank"]).Length < 10)
                //{
                //    sb.Append("<tr><td style='width:30%'><font style='font-size:14.0pt; font-family:Book Antiqua'>Bank Name :" + Convert.ToString(dt.Rows[0]["bank"]).ToUpper().PadLeft(10, ' ') + "</font></td>");
                //}
                //else
                //{
                //    sb.Append("<tr><td style='width:30%'><font style='font-size:14.0pt; font-family:Book Antiqua'>Bank Name :" + Convert.ToString(dt.Rows[0]["bank"]).ToUpper().Substring(0, 10).PadLeft(10, ' ') + "</font></td>");
                //}

            }

            else if (Convert.ToString(dt.Rows[0]["paymentmode"]) == "5")
            {
                sb.Append("<tr><td style='width:30%' colspan='3'><font style='font-size:14.0pt; font-family:Book Antiqua'>Payment Mode : CARD</font></td></tr>");
                sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td></tr>");
                sb.Append("<tr><td colspan='3'><table cellspacing='0' cellpadding='0' >");
                // card
                sb.Append("<tr><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>Refrence No. &nbsp; </td><td colspan='1'><font style='font-size:14.0pt; font-family:Book Antiqua'>:&nbsp;" + Convert.ToString(dt.Rows[0]["cno"]).PadLeft(10, ' ') + "</font></td></tr>");
                if (Convert.ToString(dt.Rows[0]["bank"]).Length < 10)
                {
                    sb.Append("<tr><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>Bank Name </td><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>:&nbsp;" + Convert.ToString(dt.Rows[0]["bank"]).ToUpper().PadLeft(10, ' ') + "</font></td>");
                }
                else
                {
                    sb.Append("<tr><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>Bank Name </td><td colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>:&nbsp;" + Convert.ToString(dt.Rows[0]["bank"]).ToUpper().Substring(0, 10).PadLeft(10, ' ') + "</font></td>");
                }
                sb.Append("</table></td></tr>");
            }

            if (Convert.ToString(dt.Rows[0]["paymentmode"]) == "2")
            {
                sb.Append("<tr><td colspan='3' style='width:30%'><font style='font-size:14.0pt; font-family:Book Antiqua; color: #0de88d;'>Note:If Cheque Bounced,Penalty will be Rs.500/-</font></td></tr>");
            }

            //sb.Append("<tr><td style='width:30%; height:70px;'></td></tr>");
            sb.Append("<tr><td style='width:30%; height:90px;'></td>");
            sb.Append("<td style='width:30%; height:90px;'><img style='width:80px; margin:0px; height:69px;' src=\"" + operation.MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/RoundStamp.jpeg")) + "\"/></td></tr>");
            sb.Append("<tr><td style='width:55%'>");
            sb.Append("<font style='font-size:14.0pt; font-family:Times New Roman;'>Generated By:" + Convert.ToString(HttpContext.Current.Session["UserName"]) + "</font>");
            sb.Append("</td><td colspan='3'>");
            sb.Append("<font style='font-size:14.0pt; font-family:Times New Roman;margin-right:0;'>Receiver's Signature </font>");

            sb.Append("</td></tr></table>");

            sb.Append("<Table border='0' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; width:100%; background:white;'>");
            sb.Append("<tr><td height='20px'></td></tr>");
            sb.Append("<td>");
            //sb.Append("<tr style='color:red' ><td colspan='3' <font style='font-size:10.5pt;   font-family:Times New Roman; '>NOTE:" + Convert.ToString(dt.Rows[0]["Note"]) + "</font>");
            sb.Append("<font style='font-size:14.0pt; font-family:Times New Roman; color:red;'>Note: After admission, total fees/ part of fees, once paid will not be refunded or transferable or adjustable for cancellation of admission under any circumstances.</font>");
            sb.Append("</td></tr>");
            sb.Append("</table>");

            using (StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]) + "/" + FileName + ".html", false))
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

        try
        {
            List<BusinessEntities> sectionBatchList = OperationClass.CheckSectionBatchmaster(Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(HttpContext.Current.Session["UserID"]));
            List<string> batchCodes = sectionBatchList.Select(x => x.BatchCode).Where(code => !string.IsNullOrWhiteSpace(code)).ToList();
            string BatchCodeList = "'" + string.Join("','", batchCodes) + "'";
            DataTable dtadmission = opration.GetTable4Command(string.Format(@"select distinct applicant_no code,upper(a.Name) Name ,upper(a.Father_Name) Father_Name,a.Roll_Number,a.Class_Name,Fee_Paid,Net_Fee,c.Total_Fee BTotal_fee, 
upper(a.Surname) Surname ,upper(a.GR_Number) GR_Number,batchcode,a.division,isnull(c.Month_Fee,0) Month_fee,isnull(c.Term_FeeI,0) Term_FeesI,isnull(c.Term_FeeII,0) Term_FeesII,isnull(a.noofcomputermonth,0) noofcomputermonth,Discount_Fee,TrustDiscount,
ISNULL(c.Bookfee,0) BExamfee,isnull(c.ITLabfee,0) ITLabfee,isnull(b.term_fee_I,0) term_fee_I,isnull(b.term_fee_II,0) term_fee_II,isnull(b.computer_fee,0) computer_fee,ISNULL(b.ExamFee,0) ExamFee,a.Exam,b.Exams,isnull(b.Penalty_Amount,0) Penalty_Amount,
isnull(Receipt_Amount,0) Receipt_Amount,b.No_month_fees,isnull(b.installmentfee,0) installmentfee,ISNULL(Nofocompmonth,0) Nofocompmonth,convert(varchar(12),b.Cheque_Date,103) Chequedate,b.Cheque_DD_No,isnull(b.latefee,0) latefee,
            a.No_Month_Fees Admonth,c.Noofcomputermonth Compduration,b.Bank_Name,b.Branch,convert(varchar(12),b.Created_On,103) date,b.Id,b.fivehundred,b.onethousand,b.twothousand,b.currency,
case when Father_Mobile_number>9  then Father_Mobile_number else '' end 'Fatherno',
case	 when Mother_Mobile_Number>9 then Mother_Mobile_Number else '' end 'Motherno',
case	 when Self_Moblie_Number>9 then Self_Moblie_Number else '' end 'Selfno',b.discount
,b.paymentmode, b.balance_Amount 
from tbladmissionfeemaster a,tblfeemaster b,tblbatchmaster c ,tblstudentmaster d
where a.Class_name=c.Batch_for and a.Acadmic_Year=b.Acadmic_Year and applicant_type=convert(varchar,student_code) and a.acadmic_year=c.acadmic_year and applicant_type=convert(varchar,applicant_no) and 
ltrim(rtrim(batch_for))=ltrim(rtrim(class_id)) and a.acadmic_year={1} and b.receipt_no={0} AND fee_type=3 and a.Batch_Code in ({2})", ReceiptNumber, Convert.ToInt32(HttpContext.Current.Session["year"]), BatchCodeList));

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
(select (select sum(ISNULL(Nofocompmonth,0)) from tblfeemaster where Applicant_No='{1}' and Fee_Type=3 and Acadmic_Year={0} and isnull(IsBounced,0)=0)
+
(select ISNULL(noofcomputermonth,0)  from tbladmissionfeemaster where IsCancelled=0 and Applicant_type='{1}' and Acadmic_Year={0})) compmonth,
(select (select isnull(sum(ISNULL(No_month_fees,0)),0) from tblfeemaster where Applicant_No='{1}' and Fee_Type=9 and Acadmic_Year={0} and isnull(IsBounced,0)=0)
+
(select ISNULL(No_Month_Fees,0)  from tbladmissionfeemaster where IsCancelled=0 and Applicant_type='{1}' and Acadmic_Year={0})) TuitionMonth,
(select (select isnull(sum(ISNULL(term_fee_I,0)),0) from tblfeemaster where Applicant_No='{1}' and Fee_Type=9 and Acadmic_Year={0} and isnull(IsBounced,0)=0))'TermI',
(select (select isnull(sum(ISNULL(term_fee_II,0)),0) from tblfeemaster where Applicant_No='{1}' and Fee_Type=9 and Acadmic_Year={0} and isnull(IsBounced,0)=0)
+

(select ISNULL(Term_Fee_II,0)  from tbladmissionfeemaster where IsCancelled=0 and Applicant_type='{1}' and Acadmic_Year={0})) TermII,
(select ISNULL(SUM(installmentfee),0) from tblfeemaster where Applicant_No={1} and Fee_Type=9 and Acadmic_Year={0} and ISNULL(IsBounced,0)=0) Installmntfee,
(select min(ISNULL(Exams,0)) from tblfeemaster where Applicant_No={1} and Fee_Type=9 and Acadmic_Year={0} and ISNULL(IsBounced,0)=0 and Exams!='0' and receipt_no!={2}) Exam1,
(select max(ISNULL(Exams,0)) from tblfeemaster where Applicant_No={1} and Fee_Type=9 and Acadmic_Year={0} and ISNULL(IsBounced,0)=0 and receipt_no!={2}) Exam2
,paymentmode, balance_Amount
from tblfeemaster where Fee_Type=3 and 
Acadmic_Year={0} and Applicant_No={1} and ISNULL(IsBounced,0)=0", Convert.ToInt32(HttpContext.Current.Session["year"]), Convert.ToString(row["code"]), ReceiptNumber));
                    if (Feemaster.Rows.Count > 0)
                    {
                        foreach (DataRow rows in Feemaster.Rows)
                        {
                            CompMonth = Convert.ToInt32(rows["compmonth"] == "" ? "0" : rows["compmonth"]);
                            TuitMonth = Convert.ToInt32(rows["TuitionMonth"] == "" ? "0" : rows["TuitionMonth"]);
                            Termfeen1 = Convert.ToDecimal(rows["TermI"] == "" ? "0" :  rows["TermI"]);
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
                    bussiness.GRNumber = Convert.ToString(row["GR_Number"]);
                    bussiness.strClass = Convert.ToString(row["class_Name"]);
                    bussiness.BatchCode = Convert.ToString(row["batchcode"]);
                    bussiness.Division = Convert.ToString(row["division"]);
                    bussiness.LateFee = Convert.ToDecimal(row["latefee"]);
                    bussiness.BalanceFee = Convert.ToDecimal(row["balance_Amount"]);
                    bussiness.RollNumber = Convert.ToInt32(row["Roll_Number"]);
                    bussiness.Amount = Convert.ToDecimal(row["penalty_amount"]);
                    bussiness.PaidFee = Convert.ToDecimal(row["Receipt_Amount"]);
                    string sph = "", fph = "", mph = "", call = "";

                    sph = Convert.ToString(row["Selfno"] == "" ? "0" : row["Selfno"] == null ? "0" : row["Selfno"]);
                    fph = Convert.ToString(row["Fatherno"] == "" ? "0" : row["Fatherno"] == null ? "0" : row["Fatherno"]);
                    mph = Convert.ToString(row["Motherno"] == "" ? "0" : row["Motherno"] == null ? "0" : row["Motherno"]);

                    call = sph != "0" && fph != "0" && mph != "0" ? call = sph + "," + fph + "," + mph :
                           sph != "0" && fph != "0" && mph == "0" ? call = sph + "," + fph :
                           sph != "0" && fph == "0" && mph != "0" ? call = sph + "," + mph :
                           sph == "0" && fph != "0" && mph != "0" ? call = fph + "," + mph : sph;
                    bussiness.SelfMobile = call;

                    //-- bussiness.Address = Convert.ToInt32(row["paymentmode"] == DBNull.Value ? 1 : row["paymentmode"] == 0 ? 1 : row["paymentmode"]);  // SrNo
                    bussiness.SrNo = Convert.ToInt32(row["paymentmode"] == DBNull.Value ? 1 : row["paymentmode"]); 
                    bussiness.BankName = Convert.ToString(row["Bank_Name"]);
                    bussiness.BranchName = Convert.ToString(row["Branch"]);
                    bussiness.ChequeDate = Convert.ToString(row["Chequedate"]) == "01/01/1900" ? "" : Convert.ToString(row["Chequedate"]);
                    //bussiness.ChequeNo = Convert.ToInt32(row["Cheque_DD_No"]);
                    bussiness.cheque = Convert.ToString(row["Cheque_DD_No"]);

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
where fee_type=3 and isbounced=1 and acadmic_year={1} and applicant_no={0} and receipt_no={2}",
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
    public static string getbankname()
    {
        string strResult = string.Empty;
        DataTable dt = new DataTable();
        string qry = string.Empty;
        OperationClass operation = new OperationClass();

        qry = string.Format(@"select bankid,bankname from tblbankname ");
        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);
        return strResult;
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