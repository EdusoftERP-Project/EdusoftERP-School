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
public partial class ParentsLogin_Busfeeentryforstudent : System.Web.UI.Page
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
            //http://localhost:1835/irisnew28092018/reportfiles/Admin/BusReceiptonline.html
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
    public static string InsertupdateAdmissionForm(List<string> ilist)
    {
        string strResult = "Error";
        OperationClass operationclass = new OperationClass();

        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            operationclass.AcadmicYear();
        try
        {
            DateTime date = new DateTime();
            if (ilist[8] != "null" && ilist[8] != "" && ilist[8] != "dd/MM/yyyy" && ilist[8] != null)
            {
                date = DateTime.ParseExact(ilist[8], "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                ilist[8] = date.ToString("MM/dd/yyyy");
            }
            else
            {
                ilist[8] = null;
            }
            if (ilist[7] != "null" && ilist[7] != "" && ilist[7] != "dd/MM/yyyy" && ilist[7] != null)
            {
                date = DateTime.ParseExact(ilist[7], "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                ilist[7] = date.ToString("MM/dd/yyyy");
            }
            else
            {
                ilist[7] = null;
            }

            if (ilist[21] != "null" && ilist[21] != "" && ilist[21] != "dd/MM/yyyy" && ilist[21] != null)
            {
                date = DateTime.ParseExact(ilist[21], "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                ilist[21] = date.ToString("MM/dd/yyyy");
            }
            else
            {
                ilist[21] = null;
            }
            string insertstatement = "";
            if (ilist[13] == "1")
            {
                //get receipt number
                Int32 ReceiptNo =
                Convert.ToInt32(
                operationclass.ExecuteScalar4Command(string.Format(@"select isnull(max(receipt_no),0)+1 from tblfeemaster where 
acadmic_year={0} and fee_type=11", System.Convert.ToInt32(HttpContext.Current.Session["Year"]))));

                insertstatement = string.Format(@"insert into tblfeemaster(
Acadmic_Year,Applicant_No,GR_Number,Batch_Code,Class_ID,Division,Roll_Number,Receipt_Amount,Particulars,Fee_Type,Due_Date,
Cheque_Date,Cheque_DD_No,Bank_Name,Branch,Created_On,Created_By,No_month_fees,Nofocompmonth,ispaid,receipt_no,penalty_amount,source,
destination,bus_Fee,computer_fee,paymentmode)
values({0},{1},'{2}','{3}','{4}','{5}',{6},{7},'{8}','{9}','{10}','{11}','{12}','{13}',
'{14}',{15},{16},{17},{18},{19},{20},'{21}','{22}','{23}',{24},{25},{26}) 
select {20}", Convert.ToInt32(HttpContext.Current.Session["year"]), ilist[0], ilist[1], ilist[2].Trim(), ilist[17].Trim(), ilist[16].Trim(), ilist[3], ilist[4], ilist[5],//7
ilist[6], ilist[7], ilist[8], ilist[9], ilist[10].ToUpper(), ilist[11], ilist[21], Convert.ToInt32(HttpContext.Current.Session["UserID"]), ilist[15]//16
,"0", "1", ReceiptNo,"0",ilist[22], ilist[23], ilist[20], "0", ilist[28]);//25

                strResult = operationclass.ExecuteScalar4Command(insertstatement);
               
                if (Convert.ToInt32(strResult) == Convert.ToInt32(ReceiptNo))
                {
                    HttpContext.Current.Session["strResult"] = strResult;
                    insertstatement = string.Format(@"update tblfeemaster set balance_amount={0} where Acadmic_Year={1} and isbounced=1 and fee_type=11 and applicant_no={2} select {3} ",
                        ilist[14]== ""?"0" : ilist[14], Convert.ToInt32(HttpContext.Current.Session["Year"]), ilist[0], ReceiptNo);
                    strResult = operationclass.ExecuteScalar4Command(insertstatement);
                   // addTOSessionMobile(ilist[25], ilist[4], strResult, ilist[9]);
                }

               // operationclass.Insert4Command(string.Format(@"if not exists(select * from tblreceiptmaster where acadmic_year={1}) begin insert into tblreceiptmaster (Receipt_No,acadmic_year,Created_on,Created_By) values({0},{1},getdate(),{2}) end else begin update tblreceiptmaster set Receipt_No={0},Modified_on=getdate(),Modified_By={2} where acadmic_year={1} end", ReceiptNo, Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(HttpContext.Current.Session["UserID"])));
            }
            else
            {                                     //currency='{24}'    isdiscount={25}
                insertstatement = string.Format(@"update tblfeemaster set
Acadmic_Year={0},Applicant_No={1},GR_Number='{2}',Batch_Code='{3}',Roll_Number={4},Receipt_Amount={5},Particulars='{6}',Fee_Type={7},Due_Date='{8}',
Cheque_Date='{9}',Cheque_DD_No={10},Bank_Name='{11}',Branch='{12}',Modified_On=getdate(),modified_By={13},Class_ID='{14}',Division='{15}',
No_month_fees={16},computer_fee={18},term_fee_II={19},bus_Fee={20},source='{22}',destination='{23}',currency='{24}',created_on='{25}', paymentmode={26}
where receipt_no={17} AND fee_type=11 and acadmic_year={0} select {17} 
", Convert.ToInt32(HttpContext.Current.Session["Year"]), ilist[0], ilist[1], ilist[2], ilist[3], ilist[4], ilist[5], ilist[6],
 ilist[7], ilist[8], Convert.ToInt64(ilist[9] == "null" ? "0" : ilist[9] == "" ? "0" : ilist[9]), ilist[10], ilist[11],
Convert.ToInt32(HttpContext.Current.Session["UserID"]), ilist[17].Trim(), ilist[16].ToUpper(), ilist[15], ilist[12], ilist[18],
ilist[19], ilist[20], ilist[21], ilist[22], ilist[23], ilist[26], ilist[21], ilist[28]);// ilist[27]  //ilist[24]    ilist[27]

                strResult = operationclass.ExecuteScalar4Command(insertstatement);

                if (strResult == ilist[12])
                {
                    //addTOSessionMobile(ilist[25], ilist[4]);
                }
            }
        }
        catch (Exception ex)
        {
            return ex.Message;
        }
        return strResult;
    }

    [WebMethod]
    public static List<BusinessEntities> GetExistingFeeEntryDetails(Int32 ReceiptNumber)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            opration.AcadmicYear();

        try
        {

            //string var = Convert.ToInt32() - Convert.ToInt32();   // add currency

            DataTable dtadmission = opration.GetTable4Command(
                                    string.Format(@"select applicant_no code,upper(a.Name) Name ,upper(a.Father_Name) Father_Name, 
upper(a.Surname) Surname ,upper(a.GR_Number) GR_Number,a.Class_name,batchcode,a.division,isnull(b.bus_Fee,0) bus_Fee,b.No_month_fees,
a.Roll_Number,isnull(Receipt_Amount,0) Receipt_Amount,batch_for,convert(varchar(12),b.created_on,103) created_on,convert(varchar(12),b.Cheque_Date,103) Chequedate,b.Cheque_DD_No,b.currency,
b.Bank_Name,b.Branch,month(convert(varchar,d.registrationdate,101)) 'Date',b.Id,isnull(b.Isdiscount,0) Isdiscount,Discount_Month,b.source,
b.destination,isnull(b.penalty_amount,0) penalty_amount,case when Father_Mobile_number>9  then Father_Mobile_number else '' end 'Fatherno',
case	 when Mother_Mobile_Number>9 then Mother_Mobile_Number else '' end 'Motherno',
case	 when Self_Moblie_Number>9 then Self_Moblie_Number else '' end 'Selfno' ,startmonth,endmonth
,b.paymentmode, case when b.paymentmode=1 then 'Cash'  when b.paymentmode=2 then 'Cheque'  when b.paymentmode=3 then 'Online' end Mode
from tbladmissionfeemaster a,tblfeemaster b,tblbatchmaster c,tblStudentRegisterforBus d ,tblstudentmaster e
where b.batch_code=c.batchcode  and  d.applicant_type=e.Student_Code and ltrim(rtrim(b.class_id))=ltrim(rtrim(c.batch_for)) and a.Applicant_type=convert(varchar,applicant_no) 
and a.Applicant_type=d.applicant_type and a.Acadmic_Year=b.Acadmic_Year and a.Acadmic_Year=c.Acadmic_Year and a.acadmic_year={1} and  
b.receipt_no={0}  AND fee_type=11", ReceiptNumber, Convert.ToInt32(HttpContext.Current.Session["Year"])));
            if (dtadmission.Rows.Count > 0)
            {
                foreach (DataRow row in dtadmission.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();
                    bussiness.StudentCode = Convert.ToString(row["code"]).ToLower();
                    bussiness.Date = Convert.ToString(row["created_on"]);
                    bussiness.Name = Convert.ToString(row["Name"]);
                    bussiness.FatherName = Convert.ToString(row["Father_name"]);
                    bussiness.SurName = Convert.ToString(row["surname"]);
                    bussiness.GRNumber = Convert.ToString(row["GR_Number"]);
                    bussiness.strClass = Convert.ToString(row["Class_name"]);
                    bussiness.BatchCode = Convert.ToString(row["batchcode"]);
                    //bussiness.BatchID = Convert.ToInt32(row["batch_id"]);
                    bussiness.Division = Convert.ToString(row["division"]);
                    bussiness.monthfee = Convert.ToDecimal(row["bus_fee"]);
                    //bussiness.TermFee = Convert.ToDecimal(row["term_fee_II"]);
                    //bussiness.ComputerFee = Convert.ToDecimal(row["Computer_Fee"]);
                    bussiness.Isselected = Convert.ToBoolean(row["Isdiscount"]);
                    bussiness.MinMarks = Convert.ToString(row["Discount_Month"]);
                    string sph = "", fph = "", mph = "", call = "";

                    sph = Convert.ToString(row["Selfno"] == "" ? "0" : row["Selfno"] == null ? "0" : row["Selfno"]);
                    fph = Convert.ToString(row["Fatherno"] == "" ? "0" : row["Fatherno"] == null ? "0" : row["Fatherno"]);
                    mph = Convert.ToString(row["Motherno"] == "" ? "0" : row["Motherno"] == null ? "0" : row["Motherno"]);

                    call = sph != "0" && fph != "0" && mph != "0" ? call = sph + "," + fph + "," + mph :
                           sph != "0" && fph != "0" && mph == "0" ? call = sph + "," + fph :
                           sph != "0" && fph == "0" && mph != "0" ? call = sph + "," + mph :
                           sph == "0" && fph != "0" && mph != "0" ? call = fph + "," + mph : sph;
                    bussiness.SelfMobile = call;
                    string isbounce = opration.ExecuteScalar4Command(string.Format(@"select isnull(isbounced,0) from tblfeemaster  
where fee_type=11 and isbounced=1 and acadmic_year={1} and applicant_no={0}",
                    bussiness.StudentCode, Convert.ToInt32(HttpContext.Current.Session["Year"])));
                    bussiness.Caste = Convert.ToString(isbounce == "True" ? "1" : isbounce == "False" ? "0" : isbounce == "" ? "0" : isbounce == "null" ? "0" : isbounce);

                    string isbounced = opration.ExecuteScalar4Command(string.Format(@"select isnull(isbounced,0) from tblfeemaster  
where fee_type=11 and isbounced=1 and acadmic_year={1} and applicant_no={0} and receipt_no={2}",
                    bussiness.StudentCode, Convert.ToInt32(HttpContext.Current.Session["Year"]), ReceiptNumber));
                    bussiness.SubCaste = Convert.ToString(isbounced == "True" ? "1" : isbounced == "False" ? "0" : isbounced == "" ? "0" : isbounced == "null" ? "0" : isbounced);
                    bussiness.Amount = Convert.ToDecimal(row["penalty_amount"]);
                    bussiness.Month = Convert.ToInt32(row["No_month_fees"]);
                    bussiness.RollNumber = Convert.ToInt32(row["Roll_Number"]);
                    bussiness.PaidFee = Convert.ToDecimal(row["Receipt_Amount"]);
                    //bussiness.BatchFor = Convert.ToString(row["batch_for"]);
                    bussiness.Source = Convert.ToString(row["source"]);
                    bussiness.Destination = Convert.ToString(row["destination"]);
                    bussiness.GRNumber1 = Convert.ToString(row["currency"]);
                    //bussiness.dis = Convert.ToBoolean(row["isdiscount"]);
                    string NoofMonth_fee = opration.ExecuteScalar4Command(
string.Format(@"select isnull(sum(No_month_fees),0)
                     from tblfeemaster  where acadmic_year={1} and applicant_no={0} and fee_type=11
and isnull(isbounced,0) !=1",
                    bussiness.StudentCode, Convert.ToInt32(HttpContext.Current.Session["Year"])));

                    bussiness.NO = Convert.ToInt32(NoofMonth_fee == "" ? "0" : NoofMonth_fee);
                    bussiness.PaidFeeNEW = Convert.ToDecimal(bussiness.NO * bussiness.monthfee);
                    //bussiness.ChequeNo = Convert.ToInt32(row["Cheque_DD_No"]);
                    bussiness.RailNative = Convert.ToString(row["Cheque_DD_No"]);
                    bussiness.BankName = Convert.ToString(row["Bank_Name"]).ToUpper() == "NULL" ? "" : Convert.ToString(row["Bank_Name"]).ToUpper();
                    bussiness.BranchName = Convert.ToString(row["Branch"]).ToUpper() == "NULL" ? "" : Convert.ToString(row["Branch"]).ToUpper();
                    bussiness.ChequeDate = Convert.ToString(row["Chequedate"]) == "01/01/1900" ? "" : Convert.ToString(row["Chequedate"]); ;
                    bussiness.CreatedDate = Convert.ToString(row["startmonth"]);
                    bussiness.Noofmonth = Convert.ToInt32(row["endmonth"]);

                    bussiness.NativeAddress = Convert.ToString(dtadmission.Rows[0]["paymentmode"] == "" ? "1" : dtadmission.Rows[0]["paymentmode"] == DBNull.Value ? "1" : dtadmission.Rows[0]["paymentmode"]);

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
    public static List<BusinessEntities> GetdetailsOnStudentEnter(string student)
    {
        OperationClass operation = new OperationClass();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        try
        {
            string condition = "";

            string isbounce = operation.ExecuteScalar4Command(string.Format(@"select isnull(isbounced,0) from tblfeemaster where applicant_no={0} and acadmic_year={1} and fee_type=11", student, Convert.ToInt32(HttpContext.Current.Session["Year"])));

            if (student.Trim() != "")
            {
                if (student.ToLower() != "new")
                {
                    condition = " and  rtrim(ltrim(d.applicant_type)) ='" + student.ToLower().Trim() + "'";
                }                                                                                                  //add currency 
                string sqlTution = string.Format(@"if not exists(select distinct applicant_type from  tblStudentRegisterforbus  
where Acadmic_year={1} and applicant_type={2}) begin select 30303011 end else begin select d.applicant_type code,upper(A.Name) Name ,upper(a.Father_Name) Father_Name, upper(a.Surname) Surname ,
upper(a.GR_Number) GR_Number,d.Class_name,d.batch_code,d.division,d.Roll_Number,d.currency,isnull(Isdiscount,0) Isdiscount,isnull(isdiscount,0) isdiscount,
Discount_Month,source,destination,Busfee,month(convert(varchar,d.registrationdate,101)) 'Date',case when Father_Mobile_number>9  then Father_Mobile_number else '' end 'Fatherno',
case	 when Mother_Mobile_Number>9 then Mother_Mobile_Number else '' end 'Motherno',
case	 when Self_Moblie_Number>9 then Self_Moblie_Number else '' end 'Selfno' ,startmonth,endmonth
from tbladmissionfeemaster a,tblbatchmaster b,tblStudentRegisterforBus d,tblstudentmaster e
where a.applicant_type=d.applicant_type  and  d.applicant_type=e.Student_Code and a.acadmic_year=b.acadmic_year and a.acadmic_year=d.acadmic_year and 
d.class_name=a.class_name  and  ltrim(rtrim(a.class_name))=ltrim(rtrim(b.batch_for)) and isnull(iscancelled,0)=0 and 
a.acadmic_year={1} {0} end", condition,
Convert.ToInt32(HttpContext.Current.Session["Year"]), student);

                string result = operation.ExecuteScalar4Command(sqlTution);
                if (result != "30303011")
                {
                    DataTable dtadmission = operation.GetTable4Command(sqlTution);

                    if (dtadmission.Rows.Count > 0)
                    {
                        foreach (DataRow row in dtadmission.Rows)
                        {
                            BusinessEntities bussiness = new BusinessEntities();
                            bussiness.StudentCode = Convert.ToString(row["code"]).ToLower();
                            bussiness.Name = Convert.ToString(row["Name"]);
                            bussiness.FatherName = Convert.ToString(row["Father_name"]);
                            bussiness.SurName = Convert.ToString(row["surname"]);
                            bussiness.GRNumber = Convert.ToString(row["GR_Number"]);
                            bussiness.strClass = Convert.ToString(row["class_name"]);
                            bussiness.BatchCode = Convert.ToString(row["batch_code"]);
                            bussiness.Division = Convert.ToString(row["division"]);
                            bussiness.Isselected = Convert.ToBoolean(row["Isdiscount"]);
                            bussiness.MinMarks = Convert.ToString(row["Discount_Month"]);
                            bussiness.Noofmonth = Convert.ToInt32(row["startmonth"] == DBNull.Value ? 1 : row["startmonth"]);
                            bussiness.TotalNoofMonth = Convert.ToInt32(row["endmonth"] == DBNull.Value ? 12 : row["endmonth"]);

                            string sph = "", fph = "", mph = "", call = "";

                            sph = Convert.ToString(row["Selfno"] == "" ? "0" : row["Selfno"] == null ? "0" : row["Selfno"]);
                            fph = Convert.ToString(row["Fatherno"] == "" ? "0" : row["Fatherno"] == null ? "0" : row["Fatherno"]);
                            mph = Convert.ToString(row["Motherno"] == "" ? "0" : row["Motherno"] == null ? "0" : row["Motherno"]);

                            call = sph != "0" && fph != "0" && mph != "0" ? call = sph + "," + fph + "," + mph :
                                   sph != "0" && fph != "0" && mph == "0" ? call = sph + "," + fph :
                                   sph != "0" && fph == "0" && mph != "0" ? call = sph + "," + mph :
                                   sph == "0" && fph != "0" && mph != "0" ? call = fph + "," + mph : sph;
                            bussiness.SelfMobile = call;

                            //uncomment for panalty
                            //                            string balance = operation.ExecuteScalar4Command(
                            //                                        string.Format(@"select isnull(balance_amount,0) from tblfeemaster where isbounced=1 and 
                            //                        balance_amount!=0 and fee_type=11 and acadmic_year={0} and applicant_no={1}",
                            //                                    Convert.ToInt32(HttpContext.Current.Session["Year"]), bussiness.StudentCode));
                            //                            bussiness.BalanceFee = Convert.ToDecimal(balance == "" || balance == null ? "0" : balance);

                            bussiness.BalanceFee = 0; //comment for panalty 

                            string NoofMonth =
                                operation.ExecuteScalar4Command(string.Format(@"select isnull(sum(No_month_fees),0)  from tblfeemaster b 
                        where applicant_no={0} and fee_type=11 and acadmic_year={1} and isnull(isbounced,0) !=1",
                                                bussiness.StudentCode, Convert.ToInt32(HttpContext.Current.Session["Year"])));
                            bussiness.NO = Convert.ToInt32(NoofMonth);
                            bussiness.Amount = Convert.ToDecimal(row["busfee"]);
                            bussiness.RollNumber = Convert.ToInt32(row["Roll_Number"]);
                            bussiness.Source = Convert.ToString(row["source"]);
                            bussiness.Destination = Convert.ToString(row["destination"]);
                            //bussiness.Date = Convert.ToString(row["Date"]);
                            bussiness.Date = Convert.ToString(row["startmonth"]);
                            bussiness.GRNumber1 = Convert.ToString(row["currency"]);
                            bussiness.Isselected = Convert.ToBoolean(row["Isdiscount"]);
                            //bussiness.Date = Convert.ToString(row["registrationdate"]);
                            ilist.Add(bussiness);

                        }
                    }
                }
                else
                {
                    return null;
                }
            }

        }
        catch (Exception ex)
        {

        }
        return ilist;
    }

    [WebMethod]
    public static string DelMonthReceptCS(List<string> ilist)
    {
        OperationClass operationclass = new OperationClass();
        string strResult = "";
        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            operationclass.AcadmicYear();
        try
        {
            string sql = string.Format(@"if exists(select * from tblfeemaster where Applicant_no={1} and  
Receipt_No={0} and Acadmic_Year={5} and fee_type=11) 
begin delete from tblfeemaster where Receipt_No={0} and Applicant_no={1} and Acadmic_Year={5} and fee_type=11 
select 100 end else begin  select 150 end", ilist[0], ilist[1], ilist[3],
            ilist[4], ilist[5], Convert.ToInt32(HttpContext.Current.Session["Year"]));

            strResult = operationclass.ExecuteScalar4Command(sql);
        }
        catch (Exception ex)
        {
        }
        return strResult;
    }



    [WebMethod]
    public static void ViewFile(string ReceiptNo, string month)
    {
        try
        {
            OperationClass operationclass = new OperationClass();
            ParentsLogin_Busfeeentryforstudent busf = new ParentsLogin_Busfeeentryforstudent();
            ReceiptNo = Convert.ToString(HttpContext.Current.Session["strResult"]);
            string Receipt = Convert.ToString(ReceiptNo);
            DataTable dt = operationclass.GetTable4Command(string.Format(@"select distinct upper(companyname) SchoolName,Receipt_no Receiptno,a.Roll_Number RollNumber,isnull(busfee,0) busfee,
upper(Name+' '+Father_Name+' '+SurName) as 'Name',case when isnull(a.Gr_Number,0)=0 then 'N.A' else a.Gr_Number end 'GRNumber',
Applicant_no 'code',Penalty_amount, Receipt_Amount 'TotalFee',Receipt_Amount 'PaidFee',0 'Balance',convert(varchar,a.Created_On,103) date,a.bus_fee,No_month_fees,
Roman_Keyword 'Class',g.address,isnull(upper(c.Division),'') division,No_Month_Fees,case when ltrim(rtrim(Cheque_DD_No))='null' then '0' 
else isnull(Cheque_DD_No,0) end cno,convert(varchar(12),Cheque_date,103) cdate,isnull(Bank_Name,'') bank,0 dance_fee,isnull(Branch,'') 
Branch,case when ISNULL(a.Modified_By,'')!='' then a.Modified_By else a.Created_By end 'user' 
,a.currency
from tblfeemaster a,tblStudentRegisterforBus  b,tblcompanymaster g,tblclassmaster c,tblstudentmaster d,tblUserMaster k  
where applicant_no=student_code and a.applicant_no=b.applicant_type and a.acadmic_year=g.companycode and a.acadmic_year=c.acadmic_year 
and ltrim(rtrim(a.Class_ID))=ltrim(rtrim(c.Class_Name)) and a.division=c.division and fee_type=11 and receipt_no={0} and a.acadmic_year={1}",
                                       Receipt, Convert.ToInt32(HttpContext.Current.Session["Year"])));

            

            HttpContext.Current.Session["FileName"] = busf.createTextFilebusfee1(dt, "BusReceiptonline", "Bus Fees", month);
            //SendReceiptONMail(dt.Rows[0]["code"].ToString(), Receipt, "busfeereceipt");
            SendReceiptONMail(dt.Rows[0]["code"].ToString(), Receipt, "BusReceiptonline");
        }
        catch (Exception m)
        {
            throw;
        }
    }

    public object createTextFilebusfee1(DataTable dt, string FileName, string HeaderName, string month)
    {
        try
        {
            if (!Directory.Exists(HttpContext.Current.Server.MapPath("../reportfiles/" + "Admin")))
                Directory.CreateDirectory(HttpContext.Current.Server.MapPath("../reportfiles/" + "Admin"));

            FileInfo ff = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles") + "Admin" + "/" + FileName + ".html");
            if (ff.Exists)
                ff.Delete();
            StringBuilder sb = new StringBuilder();
            sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            sb.Append("<BR>");
            if (dt.Rows.Count < 65536)
            {
                OperationClass operation = new OperationClass();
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
                sb.Append("<Tr><Td align='right' rowspan='3' style='margin:0px;'>");
                sb.Append("<img style='width:85px; margin:0px; height:60px;' src=\"" + MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/Picture3.png")) + "\"/></td>");
                sb.Append(@"<Td style='text-align:left;margin:0px; '><font style='font-size:algerian; marin:0px;'>&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;</font><br/>
<font style='font-size:12.0pt; font-family:cooper black; marin:0px;font-size: 16pt;color:blue;'>&emsp;&emsp;" + Convert.ToString(dt.Rows[0]["SchoolName"]) + "</font></Td>");
                sb.Append("<tr><Td style='word-wrap: break-word; margin-top:0px; color:red;text-align:left;'> &emsp;&emsp;&emsp;" + System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(Convert.ToString(a)) + "</Td></Tr>");
                sb.Append("<tr><Td style='word-wrap: break-word; margin-top:0px; text-align:left;'>&emsp;&emsp;&emsp;&emsp;&emsp;" + System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(Convert.ToString(b)) + "</Td></Tr>");
                sb.Append("</td></tr></Table>");
                sb.Append("</header>");
                sb.Append("<Table style='width:100%; text-align:center;'><tr><td  style='width:100%; align:center;'><font style='font-size:20px; font-family:calibri;'> <b>RECEIPT (" + HeaderName.ToUpper() + ")</b></font></td></tr></Table>");
                sb.Append("<Table style='width:576px;'>");
                sb.Append("<tr><td colspan='3'>_____________________________________________________________________<td>");
                //sb.Append("<tr><td style='font-size:11pt; ' colspan='2'>&nbsp;Acadmic Year &emsp;:&nbsp;" + Convert.ToString(HttpContext.Current.Session["acadmicyear"]) + "</td><td style='width:189px; font-size:11pt; '>Date &emsp;&emsp;&nbsp;&nbsp;:&nbsp;" + Convert.ToString(dt.Rows[0]["date"]) + "</td>");
                //sb.Append("</tr>");

                //sb.Append("<tr><td style='font-size:11pt; ' colspan='2'>&nbsp;Receipt No &emsp;&emsp;&nbsp;:&nbsp;" + Convert.ToString(dt.Rows[0]["ReceiptNo"]) + "</td><td style='width:189px; font-size:11pt; '>Student Code :&nbsp;" + Convert.ToString(dt.Rows[0]["code"]) + "2</td></tr>");

                //sb.Append("<tr><td style='font-size:11pt; ' colspan='3'>&nbsp;Student Name &nbsp;&emsp;:&nbsp;" + Convert.ToString(dt.Rows[0]["Name"]) + "</td></tr>");
                //sb.Append("<tr><td colspan='2' style='font-size:11pt;'>&nbsp;Class&emsp;&emsp;&emsp;&emsp;&emsp;:&nbsp;" + Convert.ToString(dt.Rows[0]["class"]) + "</td><td style='width:189px;'>Division &emsp;:&nbsp;" + Convert.ToString(dt.Rows[0]["division"]) + "</td></tr>");
                //sb.Append("<tr><td style='font-size:11pt; ' >&nbsp;Student Code &nbsp;&nbsp;&emsp;:&nbsp;" + Convert.ToString(dt.Rows[0]["code"]) + "</td><td style='width:170px; '></td><td style='width:189px; '>Class &emsp;&emsp;:&nbsp;" + Convert.ToString(dt.Rows[0]["class"]) + "</td></tr>");
                //sb.Append("<tr><td style='font-size:11pt; ' >&nbsp;Division &emsp;&emsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;:&nbsp;" + Convert.ToString(dt.Rows[0]["division"]) + "</td><td style='width:170px; '></td><td style='width:189px; '>Roll No &emsp;:&nbsp;" + Convert.ToString(dt.Rows[0]["Rollnumber"]) + "</td></tr>");
                sb.AppendFormat(@"<tr><td colspan='4'>
  <table style='width:100%;font-size:11.0pt; font-family:Times New Roman;' align='center' cellspacing='0' cellpadding='0'>
    <tbody>
      <tr>
      <td style='width:18%;'>Academic Year </td>
      <td style='width:20%;'>:&nbsp;{0} </td>
      <td style='width:18%;'>Date </td>
      <td style='width:32%;'>:&nbsp;{1} </td>
    </tr>
      <tr>
      <td style='width:18%;'>Receipt No </td>
      <td style='width:20%;'>:&nbsp;{2} </td>
      <td style='width:18%;'>Student Code </td>
      <td style='width:32%;'>:&nbsp;{3} </td>
    </tr>
       
      <tr>
      <td style='width:20%;'>Student's Name </td>
      <td style='width:30%;' colspan='3'>:&nbsp;{4} </td>
    </tr>
       <tr>
      <td style='width:18%;'>Class </td>
      <td style='width:20%;'>:&nbsp;{5} </td>
      <td style='width:18%;'>Division </td>
      <td style='width:32%;'>:&nbsp;{6} </td>
    </tr>
  </tbody></table>
  </td>
</tr>", Convert.ToString(HttpContext.Current.Session["acadmicyear"]), Convert.ToString(dt.Rows[0]["date"]), Convert.ToString(dt.Rows[0]["ReceiptNo"]), Convert.ToString(dt.Rows[0]["code"]), Convert.ToString(dt.Rows[0]["Name"]), Convert.ToString(dt.Rows[0]["class"]), Convert.ToString(dt.Rows[0]["division"]));

                sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td><tr>");
                sb.Append("<tr><td colspan='2'>&nbsp;Id &emsp;Particular</td><td style='font-size:11pt; width:189px; ' >&emsp;Amount(Rs.)</td></tr>");
                sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td><tr>");
                Int32 i = 1;
                decimal totalAmount = 0;
                if (Convert.ToString(dt.Rows[0]["busfee"]) != "" && Convert.ToString(dt.Rows[0]["busfee"]) != "" && Convert.ToString(dt.Rows[0]["busfee"]) != "0" && Convert.ToString(dt.Rows[0]["busfee"]) != "0.00")
                {
                    sb.Append("<tr><td style='width:189px; font-size:11pt; '>&nbsp;" + i + "&emsp;&nbsp;&nbsp;Bus Fees</td><td style=' width:170px;font-size:11pt; '>" + month + "</td>");
                    sb.Append("<td style=' width:189px; font-size:11pt;  text-align:right;'><font style='padding-right:120px;'>" + Convert.ToString(Convert.ToDecimal(dt.Rows[0]["busfee"]) * Convert.ToInt32(dt.Rows[0]["No_Month_Fees"])).PadLeft(10, ' ') + "</font></td></tr>");
                    totalAmount += Convert.ToDecimal(dt.Rows[0]["busfee"]) * Convert.ToInt32(dt.Rows[0]["No_Month_Fees"]);
                    i++;
                }
                sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td><tr>");
                sb.Append("<tr><td style='width:189px; font-size:11pt; '> &emsp; &emsp;Paid Fees</td><td style='width:170px '></td>");
                sb.Append("<td style='width:189px; font-size:11pt; text-align:right;'> <font style='padding-right:120px;'>" + Convert.ToString(totalAmount.ToString().Contains(".") == false ? totalAmount.ToString() + ".00" : totalAmount.ToString()).PadLeft(10, ' ') + "</font></td>");
                if (Convert.ToString(dt.Rows[0]["cno"]) != "0" && Convert.ToString(dt.Rows[0]["cno"]) != "null")
                {
                    sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td><tr>");
                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'> &emsp;Cheque No &emsp;:&emsp;" + Convert.ToString(dt.Rows[0]["cno"]).PadLeft(10, ' ') + "</td></tr>");
                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'> &emsp;Bank Name &nbsp; &nbsp;:&emsp;" + Convert.ToString(dt.Rows[0]["bank"]).PadLeft(10, ' ').ToUpper() + "</td></tr>");
                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'> &emsp;Branch &emsp; &nbsp;&emsp;:&emsp;" + Convert.ToString(dt.Rows[0]["Branch"]).PadLeft(10, ' ').ToUpper() + "</td></tr>");
                }

                if (Convert.ToString(dt.Rows[0]["cno"]) != "0" && Convert.ToString(dt.Rows[0]["cno"]) != "null")
                {
                    sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td><tr>");
                    sb.Append("<tr><td style='width:189px; font-size:11pt; ' colspan='3'> &emsp; Payment Mode&emsp;&emsp;&emsp;&emsp;:&nbsp;&nbsp;Online</td></tr>");
                    sb.Append("<tr><td style='width:189px; font-size:11pt; ' colspan='3'> &emsp;Received By&emsp;&emsp;&emsp;&emsp;:&nbsp;&nbsp;SELF</td></tr>");
                    sb.Append("<tr><td style='width:189px; font-size:11pt; ' colspan='3'> &emsp;Receiver's Signature&emsp;:</td></tr>");
                }
                else
                {
                    sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td><tr>");
                    if (Convert.ToString(dt.Rows[0]["currency"]).Length > 0)
                    {
                        //sb.Append("<tr><td colspan='4'>__________________________________________________________________________</td></tr>");
                        sb.AppendFormat(@"<tr>
		  <td style='width:35%;font-size:11.0pt;'>Currency: </td>
		  <td style='font-size:11.0pt;' colspan='3'> {0}</td>
		
	</tr>", Convert.ToString(dt.Rows[0]["currency"]).ToUpper().PadLeft(10, ' '));
                    }
                    sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td><tr>");
                    sb.Append("<tr><td style='width:189px; font-size:11pt; ' colspan='3'> &emsp;Received By&emsp;&emsp;&emsp;&emsp;:&nbsp;&nbsp;SELF</td></tr>");
                    sb.Append("<tr><td style='width:189px; font-size:11pt; ' colspan='3'> &emsp;Receiver's Signature&emsp;:</td></tr>");
                }
                sb.Append("</Table>");
                using (StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + "Admin" + "/" + FileName + ".html", false))
                {
                    sw.WriteLine(sb);
                    sw.Close();
                    sb = null;
                }
            }
        }
        catch (Exception d)
        {

        }

        return FileName + ".html";
    }

    public string MakeImageSrcData(string filename)
    {
        FileStream fs = new FileStream(filename, FileMode.Open, FileAccess.Read);
        byte[] filebytes = new byte[fs.Length];
        fs.Read(filebytes, 0, Convert.ToInt32(fs.Length));
        return "data:image/png;base64," +
          Convert.ToBase64String(filebytes, Base64FormattingOptions.None);
    }

    [WebMethod]
    public static List<string> GetStudentCode(string surname)
    {
        List<string> ilist = new List<string>();
        OperationClass opration = new OperationClass();
        try
        {
            string selectstatment = string.Format(@"SELECT distinct  applicant_type,surname+' '+name+' '+father_name as 'Name',class_name,division 
FROM tblStudentRegisterforBus a,tblstudentmaster b where a.applicant_type=b.student_code and (ltrim(rtrim(surname)) like '{0}%' 
or ltrim(rtrim(applicant_type)) like '{0}%' or ltrim(rtrim(name)) like '{0}%') and  a.acadmic_year={1}", surname, Convert.ToInt32(HttpContext.Current.Session["Year"]));
            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                    ilist.Add(Convert.ToString(rows["applicant_type"]) + " | " + Convert.ToString(rows["Name"]) + " | " + Convert.ToString(rows["class_name"]) + " | " + Convert.ToString(rows["division"]));

            }

        }
        catch (Exception)
        {
        }
        return ilist;
    }


    [WebMethod]
    public static string session(string txttotalfee, Int32 txtbusfee, string txtpaidfee, string txtsource, string txtdestination, Int32 pageno1, Int32 txtnoofmonth, Int32 txtnetpayable,string Hidden1,string Hidden2,string Hidden3,string Hidden4)
    {

        string strResult = string.Empty;


        string countt = (string)HttpContext.Current.Session["myValue"];
        Int32 counttds = Convert.ToInt32(countt) + 1;
        HttpContext.Current.Session["myValue"] = counttds;


        HttpContext.Current.Session["txttotalfee"] = txttotalfee;
        HttpContext.Current.Session["txtnetfee"] = txtnetpayable;
        HttpContext.Current.Session["txtpaidfee"] = txtpaidfee;
        HttpContext.Current.Session["txtbusfee"] = txtbusfee;
        HttpContext.Current.Session["txtsource"] = txtsource;
        HttpContext.Current.Session["txtnoofmonth"] = txtnoofmonth;
        HttpContext.Current.Session["txtdestination"] = txtdestination;
        HttpContext.Current.Session["pageno1"] = pageno1;

        HttpContext.Current.Session["Hidden1"] = Hidden1;
        HttpContext.Current.Session["Hidden2"] = Hidden2;
        HttpContext.Current.Session["Hidden3"] = Hidden3;
        HttpContext.Current.Session["Hidden4"] = Hidden4;


        BusinessEntities business = new BusinessEntities();
        OperationClass op = new OperationClass();
        string result = "";
        return result;

    }


    public static void addTOSessionMobile(string data, string Amount, string Receipt, string cheque)
    {
        try
        {
            string chequeno = "\n Cheque No:" + cheque + ".";
            string msg1 = "Dear Parent ,\n Thank you for payment of Rs." + Amount + "/- only.\n Receipt No:" + Receipt + "." + (cheque == "" ? "" : chequeno);
            string msg2 = data;

            msg2 = Regex.Replace(msg2, @"\r\n", @"%0A");
            msg2 = Regex.Replace(msg2, @" ", @"");

            string url = string.Format(@"http://login.signumitechnology.com/submitsms.jsp?user=Sanatan&key=9ba78abb7eXX&mobile=" + msg2 + "&message=" + msg1 + "&senderid=SANATN&accusage=1");

            string msg;

            //if ((!(string.IsNullOrEmpty(data))))
            //{
            //    MakeRequest(url, out msg);

            //    if (msg == "")
            //    {

            //        msg = "Message Send Sucessfully!!";
            //    }
            //}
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


}