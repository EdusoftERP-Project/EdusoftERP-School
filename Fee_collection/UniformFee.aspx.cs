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
using System.Windows.Forms;
using System.Text;




public partial class Entry_UniformFee : System.Web.UI.Page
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
    public static string getsee()
    {
        string jaishreeram = "", paymodename = "";
        DataTable dtmoti = null;
        OperationClass moti = new OperationClass();
        try
        {

            dtmoti = (DataTable)HttpContext.Current.Session["moti"];
            if (dtmoti != null)
            {
                if (Convert.ToString(dtmoti.Rows[0]["paymentmode"]) == "1")
                {
                    paymodename = "CASH";
                }
                else if (Convert.ToString(dtmoti.Rows[0]["paymentmode"]) == "2")
                {
                   // paymodename = "CHEQUE/";
                    paymodename += "Cheque No:" + Convert.ToString(dtmoti.Rows[0]["cno"]) + " of " + Convert.ToString(dtmoti.Rows[0]["bank"] == DBNull.Value ? "" : dtmoti.Rows[0]["bank"] == "Select" ? "" : dtmoti.Rows[0]["bank"]).ToUpper();
                    // Convert.ToString(dt.Rows[0]["Branch"]).ToUpper();                  
                }
                else if (Convert.ToString(dtmoti.Rows[0]["paymentmode"]) == "4")
                {
                   // paymodename = "DD/";
                    paymodename += "DD No." + Convert.ToString(dtmoti.Rows[0]["cno"]) + " of " + Convert.ToString(dtmoti.Rows[0]["bank"] == DBNull.Value ? "" : dtmoti.Rows[0]["bank"] == "Select" ? "" : dtmoti.Rows[0]["bank"]).ToUpper();
                    // Convert.ToString(dt.Rows[0]["Branch"]).ToUpper() ;                  
                }
                else if (Convert.ToString(dtmoti.Rows[0]["paymentmode"]) == "3")
                {
                    paymodename = "ONLINE/";
                    paymodename += "Reference No." + Convert.ToString(dtmoti.Rows[0]["cno"]) + " of " + Convert.ToString(dtmoti.Rows[0]["bank"] == DBNull.Value ? "" : dtmoti.Rows[0]["bank"] == "Select" ? "" : dtmoti.Rows[0]["bank"]).ToUpper();
                    // Convert.ToString(dt.Rows[0]["Branch"]).ToUpper() ;
                }

                else if (Convert.ToString(dtmoti.Rows[0]["paymentmode"]) == "5")
                {

                    paymodename = "UPI ";
                    paymodename = Convert.ToString(dtmoti.Rows[0]["cno"]) + " of " + Convert.ToString(dtmoti.Rows[0]["bank"] == DBNull.Value ? "" : dtmoti.Rows[0]["bank"] == "Select" ? "" : dtmoti.Rows[0]["bank"]).ToUpper();
                    //Convert.ToString(dt.Rows[0]["bank"]).ToUpper();
                }
                DataTable kgnl = moti.GetTable4Command(string.Format(@"select Contact_no from tbladmissionfeemaster where upper(Applicant_type)='{0}' and Acadmic_Year='{1}'", Convert.ToString(dtmoti.Rows[0]["code"]), Convert.ToInt32(HttpContext.Current.Session["Year"])));
                //string motoparents = "Dear Parents, Your payment has been received of :" + dtmoti.Rows[0]["Name"] + "Student Code:" + dtmoti.Rows[0]["code"] + ",\n Thank you for payment of Rs." + dtmoti.Rows[0]["PaidFee"] + "/- only with the receipt no:" + dtmoti.Rows[0]["receiptno"] + ". \n Regards." + Convert.ToString(HttpContext.Current.Session["Sname"]).ToUpper() + "";
                string motoparents = "Dear Parents\n, You have paid the amount Rs-" + dtmoti.Rows[0]["PaidFee"] + " by " + paymodename + " with the receipt no:" + dtmoti.Rows[0]["receiptno"] + ", For: " + dtmoti.Rows[0]["Name"] + ",Student Code:" + dtmoti.Rows[0]["code"] + "\n Regards," + Convert.ToString(HttpContext.Current.Session["Sname"]).ToUpper() + "";
                string motiwhatsappno = Convert.ToString(kgnl.Rows[0]["contact_no"].ToString());
                string motino = motiwhatsappno;
                motino = Regex.Replace(motino, @"\r\n", @"%0A");
                motino = Regex.Replace(motino, @" ", @"");
                if (motino.Length <= 0)
                {
                    motino = "+91" + motino;
                }
                motino = motino.Replace(" ", "");
                string babuapi = ConfigurationManager.AppSettings["sona"].ToString();
                jaishreeram = (babuapi + motino + "&text=" + motoparents + "&source=&data=&app_absent");
            }

        }

        catch (Exception sorry)
        {
            Console.WriteLine("\nMessage ---\n{0}", sorry.Message);
        }
        return jaishreeram;
    }

    [WebMethod]
    public static List<BusinessEntities> GetSize(string UniformTypeID)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            string selectstatment = string.Format(@"select distinct size from tbluniformfeeMasternew where acadmic_year={0} 
and uniform_type={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), UniformTypeID);

            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                {
                    BusinessEntities business = new BusinessEntities();
                    business.size = Convert.ToString(rows["size"]).ToUpper();
                    ilist.Add(business);
                }
            }
        }
        catch (Exception)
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
    public static List<BusinessEntities> GetpaidOtherfeedetails(string student, string receipt_no)
    {
        OperationClass operation = new OperationClass();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        try
        {
            string msg = "";
            string condition = "";

            if (student.Trim() != "")
            {
                if (student.ToLower() != "new")
                {
                    condition = condition + " and applicant_no =" + student.ToLower().Trim();
                }

                if (receipt_no != "0" && receipt_no != "000" && receipt_no != "")
                {
                    condition = condition + " and receipt_no =" + receipt_no.Trim();
                }

                //                DataTable dtadmission = operation.GetTable4Command(
                //                       string.Format(@"select distinct ISNULL(Receipt_Amount,0) Receipt_Amount,Book_type,Balance_Amount from tblbookfee 
                // where Other_Fee_Type=6 and Acadmic_Year={1} {0}", condition, Convert.ToInt32(HttpContext.Current.Session["Year"])));
                DataTable dtadmission = operation.GetTable4Command(
                  string.Format(@"select distinct Sum(Receipt_Amount) Receipt_Amount,MAx(No_Of_set) Book_type,Min(Balance_Amount) Balance_Amount 
from tbluniformfee 
 where uniform_Fee_Type=5 and Acadmic_Year={1} {0}", condition, Convert.ToInt32(HttpContext.Current.Session["Year"])));
                if (Convert.ToString(dtadmission.Rows[0]["Balance_Amount"].ToString()) == "0.00")
                {
                    MessageBox.Show("Already Paid");
                    //   msg = "90";

                }
                else
                {
                    if (dtadmission.Rows.Count > 0)
                    {
                        foreach (DataRow row in dtadmission.Rows)
                        {
                            BusinessEntities bussiness = new BusinessEntities();

                            bussiness.Remark1 = Convert.ToString(row["Book_type"]).ToUpper();
                            bussiness.PaidFee = Convert.ToDecimal(row["Receipt_Amount"]);
                            bussiness.BalanceFee = Convert.ToDecimal(row["Balance_Amount"]);
                            ilist.Add(bussiness);

                        }
                    }
                }
            }
            // ViewState["Var"] = Count;
            //  HttpContext.Current.Session["rdx"] = msg;
        }
        catch (Exception ex)
        {
            return null;
        }
        return ilist;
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
            if (ilist[13] == "1")
            {
                Int32 ReceiptNo = Convert.ToInt32(
operationclass.ExecuteScalar4Command(string.Format(@"select isnull(max(receipt_no),0)+1 from tblfeemaster where acadmic_year={0} and 
fee_type=5", System.Convert.ToInt32(HttpContext.Current.Session["Year"]))));

                insertstatement = string.Format(@"insert into tbluniformfee(Acadmic_Year,Applicant_No,GR_Number,Batch_code,Roll_Number,
Receipt_Amount,uniform_Fee_Type,Cheque_Date,Cheque_DD_No,Bank_Name,Branch,Created_On,Created_By,Class_name,Division,receipt_no,currency,
balance_Amount,Cansessionamount,Consessiondescription,uniform_size,uniform_fee,No_Of_set,Paymentmode)
values({0},{1},'{2}','{3}',{4},{5},'{6}','{7}',{8},'{9}','{10}',getdate(),'{11}','{12}','{13}','{14}','{15}','{16}',{17},'{18}','{19}',{20},'{21}',{22}) select {14}",
 Convert.ToInt32(HttpContext.Current.Session["Year"]), ilist[0], ilist[1], ilist[2], ilist[3],
 ilist[4], ilist[6], ilist[8], Convert.ToInt64(ilist[9] == "null" ? "0" : ilist[9] == "" ? "0" : ilist[9]), ilist[10],
 ilist[11], Convert.ToInt32(HttpContext.Current.Session["UserID"]), ilist[17].Trim(), ilist[16].ToUpper(), ReceiptNo,
 ilist[26], ilist[14], ilist[27], ilist[28], ilist[21], ilist[30], ilist[19], ilist[29]);

                strResult = operationclass.ExecuteScalar4Command(insertstatement);

                if (Convert.ToInt32(strResult) == Convert.ToInt32(ReceiptNo))
                {

                    insertstatement = string.Format(@"insert into tblfeemaster(Acadmic_Year,Applicant_No,GR_Number,Batch_Code,Roll_Number,
Receipt_Amount,Particulars,Fee_Type,Due_Date,Cheque_Date,Cheque_DD_No,Bank_Name,Branch,Created_On,Created_By,Class_ID,Division,
No_month_fees,ispaid,Uniform_type,No_Of_set,receipt_no,uniform_size,uniform_fee,penalty_amount,Discount,currency,Paymentmode, Original_Created_on)
values({0},{1},'{2}','{3}',{4},{5},'{6}',{7},'{8}','{9}',{10},'{11}','{12}','{20}',{13},'{14}','{15}',0,1,upper('{17}'),upper('{18}'),{19},'{21}',{22},{23},{24},'{25}',{26}, getdate()) 
select {19}", Convert.ToInt32(HttpContext.Current.Session["Year"]), ilist[0], ilist[1], ilist[2], ilist[3],
 ilist[4], ilist[5], ilist[6], ilist[7], ilist[8], Convert.ToInt64(ilist[9] == "null" ? "0" : ilist[9] == "" ? "0" : ilist[9]), ilist[10],
 ilist[11], Convert.ToInt32(HttpContext.Current.Session["UserID"]), ilist[17].Trim(), ilist[16].ToUpper(), ilist[15],
 ilist[18], ilist[19], ReceiptNo, ilist[20], ilist[21], ilist[22], ilist[23], 0, ilist[26], ilist[29]);

                    strResult = operationclass.ExecuteScalar4Command(insertstatement);
                 
                    //addTOSessionMobile(ilist[25], ilist[4]);
                }

                if (Convert.ToInt32(strResult) == Convert.ToInt32(ReceiptNo))
                {
                    //insertstatement = string.Format(@"update tblfeemaster set balance_amount={0} where Acadmic_Year={1} and isbounced=1 and fee_type=5 and applicant_no={2} select {3} ",
                    //               ilist[14], Convert.ToInt32(HttpContext.Current.Session["Year"]), ilist[0], ReceiptNo);
                    //strResult = operationclass.ExecuteScalar4Command(insertstatement);
                    //                    insertstatement = string.Format(@"update tblUniformstock
                    //                        set
                    //                        stock=isnull(stock,0)-{1},borrowed=isnull(borrowed,0)+{1},remaining=isnull(stock,0)-{1},
                    //                        Modified_on=getdate(),Modified_by={2} 
                    //                        where uniform_type={0} and size='{5}'
                    //                        select {4} ", ilist[18], ilist[19], Convert.ToInt32(HttpContext.Current.Session["UserID"]),
                    //                                    System.Convert.ToInt32(HttpContext.Current.Session["Year"]), ReceiptNo, ilist[21]);

                    //                    strResult = operationclass.ExecuteScalar4Command(insertstatement);
                    //addTOSessionMobile(ilist[25], ilist[4]);
                }
            }
            else
            {
                insertstatement = string.Format(@"update tbluniformfee set Acadmic_Year={0},Applicant_No={1},GR_Number='{2}',Batch_code='{3}',Roll_Number={4},
Receipt_Amount={5},uniform_Fee_Type='{6}',Cheque_Date='{7}',Cheque_DD_No={8},Bank_Name='{9}',Branch='{10}',Modified_On=getdate(),modified_By={11},Class_name='{12}',Division='{13}',receipt_no='{14}'
,currency='{15}',balance_Amount={16},Cansessionamount={17},Consessiondescription='{18}',uniform_size='{19}',uniform_fee='{20}',No_Of_set='{21}', Paymentmode={22} 
where  receipt_no={14}  and Uniform_Fee_Type=5 and acadmic_year={0} select {14}",
Convert.ToInt32(HttpContext.Current.Session["Year"]), ilist[0], ilist[1], ilist[2], ilist[3],
ilist[4], ilist[6], ilist[8], Convert.ToInt64(ilist[9] == "null" ? "0" : ilist[9] == "" ? "0" : ilist[9]), ilist[10],
ilist[11], Convert.ToInt32(HttpContext.Current.Session["UserID"]), ilist[17].Trim(), ilist[16].ToUpper(), ilist[12],
ilist[26], ilist[14], Convert.ToInt32(ilist[27] == "null" ? "0" : ilist[27] == "" ? "0" : ilist[27]), ilist[28], ilist[21], ilist[30], ilist[19], ilist[29]);

                strResult = operationclass.ExecuteScalar4Command(insertstatement);

                
                if (Convert.ToInt32(strResult) == Convert.ToInt32(ilist[12]))
                {
                    insertstatement = string.Format(@"update tblfeemaster set
Acadmic_Year={0},Applicant_No={1},GR_Number='{2}',Batch_Code='{3}',Roll_Number={4},Receipt_Amount={5},Particulars='{6}',Fee_Type={7},
Due_Date='{8}',Cheque_Date='{9}',Cheque_DD_No={10},Bank_Name='{11}',Branch='{12}',Modified_On=getdate(),modified_By={13},Class_ID='{14}',
Division='{15}',Uniform_type=upper('{18}'),No_Of_set='{19}',uniform_size='{20}',currency='{21}' , Paymentmode={22} 
 where receipt_no={17}  and fee_type=5 and acadmic_year={0} select {17} 
", Convert.ToInt32(HttpContext.Current.Session["Year"]), ilist[0], ilist[1], ilist[2], ilist[3], ilist[4],
 ilist[5], ilist[6], ilist[7], ilist[8], Convert.ToInt64(ilist[9] == "null" ? "0" : ilist[9] == "" ? "0" : ilist[9]),
 ilist[10], ilist[11], Convert.ToInt32(HttpContext.Current.Session["UserID"]), ilist[17].Trim(), ilist[16].ToUpper(), ilist[15], ilist[12],
 ilist[18], ilist[19], ilist[21], ilist[26], ilist[29]);
                  
                    
                  strResult = operationclass.ExecuteScalar4Command(insertstatement);
                    //addTOSessionMobile(ilist[25], ilist[4]);
                }
                if (Convert.ToInt32(strResult) == Convert.ToInt32(ilist[12]))
                {
                    //                    if (Convert.ToInt32(ilist[24]) < Convert.ToInt32(ilist[19]))
                    //                    {
                    //                        Int32 actualset = Convert.ToInt32(ilist[19]) - Convert.ToInt32(ilist[24]);

                    //                        insertstatement = string.Format(@"update tblUniformstock
                    //                        set
                    //                       stock=isnull(stock,0)-{1},  borrowed=isnull(borrowed,0)+{1},remaining=isnull(remaining,0)-{1},
                    //                        Modified_on=getdate(),Modified_by={2} 
                    //                        where uniform_type={0} and size='{5}'
                    //                        select {4} ", ilist[18], actualset, Convert.ToInt32(HttpContext.Current.Session["UserID"]),
                    //                                    System.Convert.ToInt32(HttpContext.Current.Session["Year"]), ilist[12], ilist[21]);
                    //                        strResult = operationclass.ExecuteScalar4Command(insertstatement);
                    //                    }
                    //                    else if (Convert.ToInt32(ilist[24]) > Convert.ToInt32(ilist[19]))
                    //                    {
                    //                        Int32 actualset = Convert.ToInt32(ilist[24]) - Convert.ToInt32(ilist[19]);

                    //                        insertstatement = string.Format(@"update tblUniformstock
                    //                        set
                    //                        stock=isnull(stock,0)+{1},  borrowed=isnull(borrowed,0)-{1},remaining=isnull(remaining,0)+{1},
                    //                        Modified_on=getdate(),Modified_by={2} 
                    //                        where uniform_type={0} and size='{5}'
                    //                        select {4} ", ilist[18], actualset, Convert.ToInt32(HttpContext.Current.Session["UserID"]),
                    //                                    System.Convert.ToInt32(HttpContext.Current.Session["Year"]), ilist[12], ilist[21]);
                    //                        strResult = operationclass.ExecuteScalar4Command(insertstatement);
                    //                    }

                }
            }

        }
        catch (Exception b)
        {
            return null;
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
            List<BusinessEntities> sectionBatchList = OperationClass.CheckSectionBatchmaster(Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(HttpContext.Current.Session["UserID"]));
            List<string> batchCodes = sectionBatchList.Select(x => x.BatchCode).Where(code => !string.IsNullOrWhiteSpace(code)).ToList();
            string BatchCodeList = "'" + string.Join("','", batchCodes) + "'";
            DataTable dtadmission = opration.GetTable4Command(
                         string.Format(@"select distinct student_code Studentcode,upper(b.Name) Name ,upper(b.Father_Name) Father_Name, upper(b.Surname) Surname ,upper(b.GR_Number) GR_Number,
batchcode,a.batch_code,a.Class_name,e.uniform_fee,e.penalty_amount,a.division,b.Roll_Number,isnull(a.Receipt_Amount,0) Receipt_Amount,batch_for,convert(varchar(12),a.Cheque_Date,103) Chequedate,a.Cheque_DD_No,a.Bank_Name,a.Branch,
convert(varchar(12),b.Created_On,103) date,e.Uniform_type,e.uniform_fee,e.uniform_size ,a.No_Of_set,a.balance_amount,a.Cansessionamount,a.Consessiondescription,
case when Father_Mobile_number>9  then Father_Mobile_number else '' end 'Fatherno',
case	 when Mother_Mobile_Number>9 then Mother_Mobile_Number else '' end 'Motherno',
case	 when Self_Moblie_Number>9 then Self_Moblie_Number else '' end 'Selfno',e.currency, a.Paymentmode 
from tbluniformfee a,tblstudentmaster b,tblbatchmaster c,tblfeemaster e where a.applicant_no=b.student_code
and a.Roll_number=e.Roll_Number and a.Applicant_no=e.Applicant_no and e.uniform_fee!=0.00
and a.receipt_no={0} and a.acadmic_year={1} and a.acadmic_year=c.acadmic_year 
 and ltrim(rtrim(batch_for))=ltrim(rtrim(class_name)) and a.Batch_Code in ({2}) ", ReceiptNumber,
Convert.ToInt32(HttpContext.Current.Session["Year"]),BatchCodeList));
            if (dtadmission.Rows.Count > 0)
            {
                foreach (DataRow row in dtadmission.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();
                    bussiness.StudentCode = Convert.ToString(row["Studentcode"]).ToLower();
                    bussiness.Name = Convert.ToString(row["Name"]);
                    bussiness.FatherName = Convert.ToString(row["Father_name"]);
                    bussiness.SurName = Convert.ToString(row["surname"]);
                    bussiness.GRNumber = Convert.ToString(row["GR_Number"]);
                    bussiness.strClass = Convert.ToString(row["Class_name"]);
                    bussiness.BatchCode = Convert.ToString(row["batchcode"]);
                    //bussiness.BatchID = Convert.ToInt32(row["batch_id"]);
                    bussiness.Division = Convert.ToString(row["division"]);
                    bussiness.TotalFee = Convert.ToDecimal(row["uniform_fee"]);
                    //bussiness.Month = Convert.ToInt32(row["No_Of_set"]);
                    bussiness.RollNumber = Convert.ToInt32(row["Roll_Number"]);
                    bussiness.PaidFee = Convert.ToDecimal(row["Receipt_Amount"]);
                    bussiness.NetFee = Convert.ToDecimal(row["balance_Amount"]);
                    //bussiness.NetFee = Convert.ToString(row["batch_for"]);
                    //bussiness.ChequeNo = Convert.ToInt32(row["Cheque_DD_No"]);
                    bussiness.BankName = Convert.ToString(row["Bank_Name"]).ToUpper() == "NULL" ? "" : Convert.ToString(row["Bank_Name"]).ToUpper();
                    bussiness.BranchName = Convert.ToString(row["Branch"]).ToUpper() == "NULL" ? "" : Convert.ToString(row["Branch"]).ToUpper();
                    bussiness.ChequeDate = Convert.ToString(row["Chequedate"]) == "01/01/1900" ? "" : Convert.ToString(row["Chequedate"]); ;
                    bussiness.CreatedDate = Convert.ToString(row["date"]);
                    bussiness.Remark1 = Convert.ToString(row["uniform_type"]).ToUpper();
                    bussiness.Remark2 = Convert.ToString(row["uniform_size"]).ToUpper();
                    bussiness.ITFee = Convert.ToDecimal(row["uniform_fee"]);
                    bussiness.GRNumber1 = Convert.ToString(row["currency"]);
                    bussiness.Amount = Convert.ToDecimal(row["penalty_amount"]);
                    bussiness.SingleMonthFee = Convert.ToDecimal(row["Cansessionamount"] == "" ? "0" : row["Cansessionamount"] == "null" ? "0" : row["Cansessionamount"]);
                    bussiness.ObtainExam = Convert.ToString(row["Consessiondescription"]);

                    bussiness.SrNo = Convert.ToInt32(row["paymentmode"] == DBNull.Value ? 1 : row["paymentmode"]);
                    bussiness.cheque = Convert.ToString(row["Cheque_DD_No"]);

                    string sph = "", fph = "", mph = "", call = "";

                    sph = Convert.ToString(row["Selfno"] == "" ? "0" : row["Selfno"] == null ? "0" : row["Selfno"]);
                    fph = Convert.ToString(row["Fatherno"] == "" ? "0" : row["Fatherno"] == null ? "0" : row["Fatherno"]);
                    mph = Convert.ToString(row["Motherno"] == "" ? "0" : row["Motherno"] == null ? "0" : row["Motherno"]);

                    call = sph != "0" && fph != "0" && mph != "0" ? call = sph + "," + fph + "," + mph :
                           sph != "0" && fph != "0" && mph == "0" ? call = sph + "," + fph :
                           sph != "0" && fph == "0" && mph != "0" ? call = sph + "," + mph :
                           sph == "0" && fph != "0" && mph != "0" ? call = fph + "," + mph : sph;
                    bussiness.SelfMobile = call;
                    Int32 set1 = 0, set2 = 0;

                    string type = "", set = "0", size = "", unifee1 = "0", unifee2 = "0", size1 = "", size2 = "";

                    type = Convert.ToString(row["uniform_type"]);
                    set = Convert.ToString(row["No_Of_set"]);
                    size = Convert.ToString(row["uniform_size"]);

                    string[] sts = set.Split(',');
                    string[] tpes = type.Split(',');
                    string[] sizs = size.Split(',');

                    string uni1 = "", uni2 = "";

                    for (int p = 0; p < tpes.Length; p++)
                    {
                        if (p == 0)
                        {
                            uni1 = tpes[p];
                            unifee1 = opration.ExecuteScalar4Command(string.Format(@"select ISNULL(NewAmount,0) from tblUniformFeeMasterNew 
                        where Acadmic_Year={0} and Uniform_type='{1}' and Size='{2}'", Convert.ToInt32(HttpContext.Current.Session["year"]), Convert.ToString(tpes[p]), Convert.ToString(sizs[p])));
                            set1 = Convert.ToInt32(sts[p]);
                            size1 = Convert.ToString(sizs[p]);
                        }
                        else if (p == 1)
                        {
                            uni2 = tpes[p];
                            unifee2 = opration.ExecuteScalar4Command(string.Format(@"select ISNULL(NewAmount,0) from tblUniformFeeMasterNew 
                        where Acadmic_Year={0} and Uniform_type='{1}' and Size='{2}'", Convert.ToInt32(HttpContext.Current.Session["year"]), Convert.ToString(tpes[p]), Convert.ToString(sizs[p])));
                            set2 = Convert.ToInt32(sts[p]);
                            size2 = Convert.ToString(sizs[p]);
                        }
                    }
                    bussiness.UniformType = Convert.ToString(uni1 == "" ? "0" : uni1);
                    bussiness.UniformType2 = Convert.ToString(uni2 == "" ? "0" : uni2);

                    bussiness.UniformSet = Convert.ToInt32(set1);
                    bussiness.UniformSet2 = Convert.ToInt32(set2);

                    bussiness.Unifomrsize = Convert.ToString(size1);
                    bussiness.Unifomrsize2 = Convert.ToString(size2);

                    bussiness.UniformFee = Convert.ToDecimal(unifee1);
                    bussiness.UniformFee2 = Convert.ToDecimal(unifee2);

                    //bussiness.UniformSet = Convert.ToInt32(row["No_Of_set"] == null ? 0 : Convert.ToDecimal(row["No_Of_set"]));
                    string isbounce = opration.ExecuteScalar4Command(string.Format(@"select isnull(isbounced,0) from tblfeemaster  
where fee_type=5 and isbounced=1 and acadmic_year={1} and applicant_no={0}",
                    bussiness.StudentCode, Convert.ToInt32(HttpContext.Current.Session["Year"])));
                    bussiness.Source = Convert.ToString(isbounce == "True" ? "1" : isbounce == "False" ? "0" : isbounce == "" ? "0" : isbounce == "null" ? "0" : isbounce);

                    string isbounced = opration.ExecuteScalar4Command(string.Format(@"select isnull(isbounced,0) from tblfeemaster  
where fee_type=5 and isbounced=1 and acadmic_year={1} and applicant_no={0} and receipt_no={2}",
                    bussiness.StudentCode, Convert.ToInt32(HttpContext.Current.Session["Year"]), ReceiptNumber));

                    bussiness.Destination = Convert.ToString(isbounced == "True" ? "1" : isbounced == "False" ? "0" : isbounced == "" ? "0" : isbounced == "null" ? "0" : isbounced);
                    //bussiness.RenewAmount = Convert.ToDecimal(row["newamount"]);
                    //bussiness.UniformType = Convert.ToString(row["uniform_type"]).ToUpper();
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
    public static void ViewFile(string ReceiptNo)
    {
        try
        {
            OperationClass operationclass = new OperationClass();
            List<BusinessEntities> sectionBatchList = OperationClass.CheckSectionBatchmaster(Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(HttpContext.Current.Session["UserID"]));
            List<string> batchCodes = sectionBatchList.Select(x => x.BatchCode).Where(code => !string.IsNullOrWhiteSpace(code)).ToList();
            string BatchCodeList = "'" + string.Join("','", batchCodes) + "'";
            string sqll = string.Format(@"select distinct upper(companyname) SchoolName,ltrim(rtrim(g.address)) Address,e.Receipt_no Receiptno,e.Roll_Number RollNumber,upper(Name+' '+SurName) as 'Name',
case when isnull(e.Gr_Number,0)=0 then 'N.A' else e.Gr_Number end 'GRNumber',e.Applicant_no 'code', e.Receipt_Amount 'TotalFee',
e.Receipt_Amount 'PaidFee',Penalty_Amount,convert(varchar,e.Created_On,103) date,c.Roman_Keyword 'Class',e.Receipt_amount,
isnull(upper(e.Division),'') division,f.uniform_type,e.No_Of_set,e.Uniform_size,f.Uniform_fee,b.batchcode,c.Class_name,e.balance_amount,e.Cansessionamount,e.Consessiondescription,
case when ltrim(rtrim(e.Cheque_DD_No))='null' then '0' else isnull(e.Cheque_DD_No,0) end cno,convert(varchar(12),e.Cheque_date,103) cdate,
isnull(e.Bank_Name,'') bank,isnull(e.Branch,'') Branch,  e.paymentmode , e.currency   
from tblbatchmaster b,tblclassmaster c,tblstudentmaster d, tbluniformfee e,tblcompanymaster g,tblfeemaster f
where e.applicant_no=d.student_code  and convert(varchar,e.batch_code)=convert(varchar,b.batchcode)  and 
convert(varchar,e.Class_name) = convert(varchar,c.Class_name) and f.acadmic_year=g.companycode and f.acadmic_year=b.acadmic_year and
c.division=f.division and f.Fee_type=5 and 
ltrim(rtrim(e.Class_name))=ltrim(rtrim(f.Class_id)) and fee_type=5 and e.receipt_no={0} and e.acadmic_year={1}
 and e.Batch_Code in ({2})", ReceiptNo, Convert.ToInt32(HttpContext.Current.Session["Year"]),BatchCodeList);
            DataTable dt = operationclass.GetTable4Command(sqll);
            Entry_UniformFee rdfs = new Entry_UniformFee();
            HttpContext.Current.Session["FileName"] = rdfs.createuniformTextFileextra_inHtml(dt, "Uniformfeereceipt", "UNIFORM FEE RECEIPT", 1);
            HttpContext.Current.Session["moti"] = dt;
        }
        catch (Exception m)
        {
            throw;
        }
    }


    public object createuniformTextFileextra_inHtml(DataTable dt, string FileName, string HeaderName, Int32 isuniform)
    {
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
                OperationClass operation = new OperationClass();
                DataTable orgdt = operation.GetTable4Command("Select * from tblOrgMaster");
                string address = Convert.ToString(dt.Rows[0]["address"]);
                var str = address.Split(','); string a = "", b = "";
                for (int ie = 0; ie < str.Length; ie++)
                {
                    if (ie > 2)
                    {
                        if (ie == 3)
                        {
                            b = b + " " + str[ie];
                        }
                        else
                        {
                            b = b + "," + str[ie];
                        }
                    }
                    else if (ie < 3)
                    {
                        if (ie != 0)
                        {
                            a = a + "" + str[ie].Trim() + "," + " ";
                        }
                        else
                        {
                            a = a + "" + str[ie] + "," + " ";
                        }
                    }
                }
                //sb.Append("<header valign='top'>");
                //sb.Append("<Table border='0' cellspacing='0' cellpadding='0' style='font-size:10.5pt; font-family:calibri; width:100%;background:white;'>");
                //sb.Append("<Tr><Td align='right' rowspan='3' style='margin:0px;'>");              
                //sb.Append(@"<Td style='text-align:center;margin:0px; '><font style='font-size:12.0pt;text-align:center; font-family:cooper black; marin:0px; color:blue;'>&emsp;" + Convert.ToString(dt.Rows[0]["SchoolName"]) + "</font></Td>");
                //sb.Append("<tr><Td style='word-wrap: break-word; margin-top:0px; text-align:center;'>" + Convert.ToString(dt.Rows[0]["address"]) + "</Td></Tr>");               
                //sb.Append("</td></tr></Table>");
                //sb.Append("</header>");

                sb.Append("<header valign='top'>");
                sb.Append("<Table border='0' cellspacing='0' cellpadding='0' style='font-size:10.5pt; font-family:Book Antiqua; width:100%;background:white;'>");
                sb.Append("<Tr><Td align='right' rowspan='4' style='margin:0px;'>");
                sb.Append("<img style='width:85px; margin:0px; height:80px;' src=\"" + operation.MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/Picture3.png")) + "\"/></td>");
                sb.Append("<Td align='left' style='padding-left: 20px;'>");
                sb.Append("<span style='font-size:18px; font-family:Book Antiqua;color:#03789c;'><b>" + Convert.ToString(orgdt.Rows[0]["orgname"]) + " </b></span></td>");
                sb.Append("<tr><Td style='word-wrap: break-word; margin-top:0px; color:#03789c;  padding-left: 20px;'>" + Convert.ToString(orgdt.Rows[0]["address"]) + "</Td></Tr>");

                sb.Append("<tr><Td style='word-wrap: break-word; margin-top:0px; color:#03789c; padding-left: 20px;'>Tel: " + Convert.ToString(orgdt.Rows[0]["telephoneno"]) + "  " + Convert.ToString(orgdt.Rows[0]["alternateno"]) + "</Td></Tr>");
                sb.Append("</td></tr></Table>");

                sb.Append("</header>");

                Int32 i = 1, set1 = 0, set2 = 0;

                string type = "", size = "", set = "0", unifee1 = "0", unifee2 = "0";
                type = Convert.ToString(dt.Rows[0]["uniform_type"]);
                set = Convert.ToString(dt.Rows[0]["no_of_set"]);
                size = Convert.ToString(dt.Rows[0]["Uniform_size"]);

                string[] sts = set.Split(',');
                string[] tpes = type.Split(',');
                string[] szes = size.Split(',');

                string uni1 = "", uni2 = "";
                for (int p = 0; p < tpes.Length; p++)
                {
                    if (p == 0)
                    {
                        uni1 = operation.ExecuteScalar4Command(string.Format(@"select distinct isnull(type,0) 
from tbluniformtypemaster f where acadmic_year={0} and ID={1}", Convert.ToInt32(HttpContext.Current.Session["year"]), Convert.ToString(tpes[0])));
                        unifee1 = operation.ExecuteScalar4Command(string.Format(@"select ISNULL(NewAmount,0) from tblUniformFeeMasterNew 
                        where Acadmic_Year={0} and Uniform_type={1} and Size='{2}'", Convert.ToInt32(HttpContext.Current.Session["year"]), Convert.ToString(tpes[p]), Convert.ToString(szes[p])));
                        set1 = Convert.ToInt32(sts[0]);
                    }
                    else if (p == 1)
                    {
                        uni2 = operation.ExecuteScalar4Command(string.Format(@"select distinct isnull(type,0) 
from tbluniformtypemaster f where acadmic_year={0} and ID={1}", Convert.ToInt32(HttpContext.Current.Session["year"]), Convert.ToString(tpes[1])));
                        unifee2 = operation.ExecuteScalar4Command(string.Format(@"select ISNULL(NewAmount,0) from tblUniformFeeMasterNew 
                        where Acadmic_Year={0} and Uniform_type={1} and Size='{2}'", Convert.ToInt32(HttpContext.Current.Session["year"]), Convert.ToString(tpes[p]), Convert.ToString(szes[p])));

                        set2 = Convert.ToInt32(sts[1]);
                    }
                }
                // sb.Append("<Table style='width:100%; text-align:center;'><tr><td  style='width:100%; align:center; color:RED;'><font style='font-size:20px; font-family:calibri;'> <b>RECEIPT</b></font></td></tr></Table>");
                if (Convert.ToString(dt.Rows[0]["batchcode"]) == "JR.COLLEGE")
                {
                    sb.Append("<Table align='center' style='margin-top:10px;'><tr><td align='center'><font style='font-size:20px; font-family:Book Antiqua;'> <b>UNIFORM - RECEIPT</b></font></td></tr><tr><td align='center'><b>JUNIOR COLLEGE</b></td></tr></Table>");
                }
                else
                {
                    sb.Append("<Table align='center' style='margin-top:10px;'><tr><td align='center'><font style='font-size:20px; font-family:Book Antiqua;'> <b>UNIFORM - RECEIPT</b></font></td></tr><tr><td align='center'><b>" + Convert.ToString(dt.Rows[0]["batchcode"]) + "</b></td></tr></Table>");
                }
                decimal Totalamount = 0;
                decimal totaluniformbook = 0;
                //sb.Append("<Table style='width:576px;'>");
                //sb.Append("<tr><td colspan='3'>_____________________________________________________________________<td>");               
                //sb.Append("<tr><td style='font-size:14.0pt;' colspan='1'>&nbsp;Academic Year </td><td style='font-size:14.0pt;' colspan='1'>:&nbsp;" + Convert.ToString(HttpContext.Current.Session["acadmicyear"]) + " </td><td style='font-size:14.0pt;' colspan='1'>Date </td><td style='font-size:14.0pt;' colspan='1'>:&nbsp;" + Convert.ToString(dt.Rows[0]["date"]) + "</td>");
                //sb.Append("</tr>");              
                //sb.Append("<tr><td style='font-size:14.0pt; ' colspan='1'>&nbsp;Receipt No </td><td style='font-size:14.0pt;' colspan='1'>:&nbsp;" + Convert.ToString(dt.Rows[0]["ReceiptNo"]) + "</td><td style='font-size:14.0pt;'colspan='1'>Student Code </td><td style='font-size:14.0pt;' colspan='1'>:&nbsp;" + Convert.ToString(dt.Rows[0]["code"]) + "</td></tr>");               
                //sb.Append("<tr><td style='font-size:13.0pt; ' colspan='1'>&nbsp;Student's Name </td><td style='font-size:14.0pt;' colspan='1'>:&nbsp;" + Convert.ToString(dt.Rows[0]["Name"]) + "</td></tr>");
                //sb.Append("<tr><td style='font-size:12.0pt;'colspan='1' >&nbsp;Class </td><td style='font-size:14.0pt;' colspan='1'>:&nbsp;" + Convert.ToString(dt.Rows[0]["class"]) + "</td><td style='font-size:14.0pt;' colspan='1'>Division</td><td style='font-size:14.0pt;' colspan='1'>:&nbsp;" + Convert.ToString(dt.Rows[0]["division"]) + "</td></tr>");

                //sb.Append("</Table>");
                //sb.Append("<Table style='width:576px;'>");
                sb.Append("<table align='center' cellSpacing='0' cellPadding='0'>");

                if (Convert.ToString(dt.Rows[0]["batchcode"]) == "JR.COLLEGE")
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
                sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td><tr>");
                sb.Append("<tr><td colspan='2'>&nbsp;Sr No. &nbsp; &emsp;Particular</td><td style='font-size:11pt; width:189px; ' >Amount(Rs.)</td></tr>");
                sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td><tr>");

                if (Convert.ToString(dt.Rows[0]["PaidFee"]) != "0" && Convert.ToString(dt.Rows[0]["PaidFee"]) != "0.00" && (dt.Rows[0]["PaidFee"]) != "")
                {
                    sb.Append("<tr><td style='width:189px; font-size:11pt; '>&nbsp;" + i + "&emsp;&nbsp;&nbsp;Uniform Fee</td><td style=' width:170px;font-size:11pt; '></td>");
                    sb.Append("<td style=' width:189px; font-size:11pt;  text-align:right;'> <font style='padding-right:120px;'>" + Convert.ToString(Convert.ToDecimal(dt.Rows[0]["PaidFee"])).PadLeft(10, ' ') + "</font></td></tr>");
                    if (uni1 != "" && uni2 != "")
                        sb.Append("<tr><td style='width:189px; font-size:11pt;' colspan='2'>&emsp; &emsp;Uniform Type&emsp; &emsp;" + Convert.ToString(uni1) + " ,<br>&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;" + Convert.ToString(uni2) + "</br></td></tr>");
                    else if (uni1 != "" && uni2 == "")
                        sb.Append("<tr><td style='width:189px; font-size:11pt;' colspan='2'>&emsp; &emsp;Uniform Type&emsp; &emsp;" + Convert.ToString(uni1) + "</td></tr>");
                    //if (uni1 != "" && uni2 != "")
                    //    sb.Append("<td style='width:170px; font-size:11pt; text-align:center; '>" + Convert.ToString(uni1) + " , " + Convert.ToString(uni2) + "</td><td style=' width:189px;font-size:11pt; '></td></tr>");
                    //else if (uni1 != "" && uni2 == "")
                    //    sb.Append("<td style='width:170px; font-size:11pt; text-align:center; '>" + Convert.ToString(uni1) + "</td><td style=' width:189px;font-size:11pt; '></td></tr>");
                    if (set1 != 0 && set2 != 0)
                        sb.Append("<tr><td style='width:189px; font-size:11pt;' colspan='2'>&emsp; &emsp;No of Set&emsp;&emsp;&emsp; &emsp;" + Convert.ToString(set1) + " , " + Convert.ToString(set2) + "</td></tr>");
                    else if (set1 != 0 && set2 == 0)
                        sb.Append("<tr><td style='width:189px; font-size:11pt;' colspan='2'>&emsp; &emsp;No of Set&emsp;&emsp;&emsp; &emsp;" + Convert.ToString(set1) + "</td></tr>");
                    //if (set1 != 0 && set2 != 0)
                    //    sb.Append("<td style='width:170px; font-size:11pt; text-align:center; '>" + Convert.ToString(set1) + " , " + Convert.ToString(set2) + "</td><td style=' width:189px;font-size:11pt; '></td></tr>");
                    //else if (set1 != 0 && set2 == 0)
                    //    sb.Append("<td style='width:170px; font-size:11pt; text-align:center; '>" + Convert.ToString(set1) + "</td><td style=' width:189px;font-size:11pt; '></td></tr>");

                    totaluniformbook += Convert.ToDecimal(dt.Rows[0]["PaidFee"]);
                    i++;
                }

                sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td><tr>");
                sb.Append("<tr><td style='width:189px; font-size:11pt; '>Fee Paid</td><td style='width:170px '></td>");
                sb.Append("<td style='width:189px; font-size:11pt; text-align:right;'> <font style='padding-right:120px;'>" + Convert.ToString(totaluniformbook.ToString().Contains(".") == false ? totaluniformbook.ToString() + ".00" : totaluniformbook.ToString()).PadLeft(10, ' ') + "</font></td>");
                if (Convert.ToString(dt.Rows[0]["Cansessionamount"]) == "0.00" || Convert.ToString(dt.Rows[0]["Cansessionamount"]) == "")
                {
                }
                else
                {
                    sb.Append("<tr><td style='width:189px; font-size:11pt; '>Cansession Amount</td><td style='width:170px '></td>");
                    sb.Append("<td style='width:189px; font-size:11pt; text-align:right;'> <font style='padding-right:120px;'>" + Convert.ToString(dt.Rows[0]["Cansessionamount"]).PadLeft(10, ' ') + "</font></td>");
                }
                sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td><tr>");
                sb.Append("<tr><td style='width:189px; font-size:11pt; '>Net Amount</td><td style='width:170px '></td>");
                sb.Append("<td style='width:189px; font-size:11pt; text-align:right;'> <font style='padding-right:120px;'>" + Convert.ToString(dt.Rows[0]["uniform_fee"]).PadLeft(10, ' ') + "</font></td>");
                sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td><tr>");
                sb.Append("<tr><td style='width:189px; font-size:11pt; '>Balance Amount</td><td style='width:170px '></td>");
                sb.Append("<td style='width:189px; font-size:11pt; text-align:right;'> <font style='padding-right:120px;'>" + Convert.ToString(dt.Rows[0]["balance_amount"]).PadLeft(10, ' ') + "</font></td>");

                sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td><tr>");
                if (Convert.ToString(dt.Rows[0]["cno"]) != "0" && Convert.ToString(dt.Rows[0]["cno"]) != "null" && Convert.ToString(dt.Rows[0]["paymentmode"]) == "2")
                {

                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Payment Mode:&nbsp;&nbsp;&nbsp;CHEQUE</td></tr>");
                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Cheque No &emsp;&nbsp;:&emsp;" + Convert.ToString(dt.Rows[0]["cno"]) + "</td></tr>");
                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Bank Name &emsp;:&emsp;" + Convert.ToString(dt.Rows[0]["bank"]).ToUpper() + "</td></tr>");
                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Branch&emsp;&emsp;&emsp;:&emsp;" + Convert.ToString(dt.Rows[0]["Branch"]).ToUpper() + "</td></tr>");

                }
                if (Convert.ToString(dt.Rows[0]["cno"]) != "0" && Convert.ToString(dt.Rows[0]["cno"]) != "null" && Convert.ToString(dt.Rows[0]["paymentmode"]) == "3")
                {

                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Payment Mode:&nbsp;&nbsp;&nbsp;ONLINE</td></tr>");
                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Reference No &emsp;&nbsp;:&emsp;" + Convert.ToString(dt.Rows[0]["cno"]) + "</td></tr>");
                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Bank Name &emsp;:&emsp;" + Convert.ToString(dt.Rows[0]["bank"]).ToUpper() + "</td></tr>");
                    //sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Branch&emsp;&emsp;&emsp;:&emsp;" + Convert.ToString(dt.Rows[0]["Branch"]).PadLeft(10, ' ').ToUpper() + "</td></tr>");

                }
                if (Convert.ToString(dt.Rows[0]["cno"]) != "0" && Convert.ToString(dt.Rows[0]["cno"]) != "null" && Convert.ToString(dt.Rows[0]["paymentmode"]) == "4")
                {

                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Payment Mode:&nbsp;&nbsp;&nbsp;DD</td></tr>");
                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>DD No &emsp;&nbsp;:&emsp;" + Convert.ToString(dt.Rows[0]["cno"]) + "</td></tr>");
                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Bank Name &emsp;:&emsp;" + Convert.ToString(dt.Rows[0]["bank"]).ToUpper() + "</td></tr>");
                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Branch&emsp;&emsp;&emsp;:&emsp;" + Convert.ToString(dt.Rows[0]["Branch"]).ToUpper() + "</td></tr>");

                }
                if (Convert.ToString(dt.Rows[0]["cno"]) != "0" && Convert.ToString(dt.Rows[0]["cno"]) != "null" && Convert.ToString(dt.Rows[0]["paymentmode"]) == "5")
                {

                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Payment Mode:&nbsp;&nbsp;&nbsp;UPI</td></tr>");
                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Reference No &emsp;&nbsp;:&emsp;" + Convert.ToString(dt.Rows[0]["cno"]) + "</td></tr>");
                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Bank Name &emsp;:&emsp;" + Convert.ToString(dt.Rows[0]["bank"]).ToUpper() + "</td></tr>");
                    //sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Branch&emsp;&emsp;&emsp;:&emsp;" + Convert.ToString(dt.Rows[0]["Branch"]).PadLeft(10, ' ').ToUpper() + "</td></tr>");

                }
                if (Convert.ToString(dt.Rows[0]["paymentmode"]) == "1")
                {
                    //sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td><tr>");
                    sb.Append("<tr><td style='width:30%'><font style='font-size:11pt; font-family:Times New Roman'>Payment Mode:&nbsp;&nbsp;&nbsp;CASH</font></td></tr>");
                }
                if (Convert.ToString(dt.Rows[0]["Currency"]).Length > 0)
                {
                    //sb.Append("<tr><td colspan='4'>__________________________________________________________________________</td></tr>");
                    sb.AppendFormat(@"<tr>
		  <td style='width:35%;font-size:14.0pt;'>Currency: </td>
		  <td style='font-size:14.0pt;' colspan='3'> {0}</td>
		
	</tr>", Convert.ToString(dt.Rows[0]["Currency"]).ToUpper().PadLeft(10, ' '));
                }
                if (Convert.ToString(dt.Rows[0]["cno"]) != "0" && Convert.ToString(dt.Rows[0]["cno"]) != "null" && Convert.ToString(dt.Rows[0]["paymentmode"]) == "2")
                {
                    sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td><tr>");
                    sb.Append("<tr><td style='width:189px; font-size:11pt; ' colspan='3'>Note: Cheque Bounced Penalty &emsp;Rs.200/-</td></tr>");
                    //sb.Append("<tr><td style='width:189px; font-size:11pt; ' colspan='3'>Received By&emsp;&emsp;&emsp;&emsp;:&nbsp;&nbsp;" + Convert.ToString(HttpContext.Current.Session["UserName"]) + "</td></tr>");
                    // sb.Append("<tr><td style='width:189px; font-size:11pt; ' colspan='3'>Receiver's Signature&emsp;:</td></tr>");
                }
                else
                {
                    //sb.Append("<tr><td style='width:189px; font-size:11pt; ' colspan='3'>Received By&emsp;&emsp;&emsp;&emsp;:&nbsp;&nbsp;" + Convert.ToString(HttpContext.Current.Session["UserName"]) + "</td></tr>");
                    //sb.Append("<tr><td style='width:189px; font-size:11pt; ' colspan='3'>Receiver's Signature&emsp;:</td></tr>");
                }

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
                sb.Append("</Table>");
                using (StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]) + "/" + FileName + ".html", false))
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
    public static decimal GetUniformFees(string Uniformtype, string size, string studentcode)
    {
        decimal amount = 0;
        try
        {
            OperationClass operationclass = new OperationClass();
            string admissiontype = operationclass.ExecuteScalar4Command(string.Format(@"select upper(rtrim(ltrim(isnull(Admission_type,'')))) 
from tbladmissionfeemaster where rtrim(ltrim(applicant_type))='{0}' and acadmic_year={1}", studentcode,
  Convert.ToInt32(HttpContext.Current.Session["year"])));
            string sql = "";

            sql = string.Format(@"select isnull(newamount,'0.00') from tbluniformfeemasternew where lower(uniform_type)=lower('{0}') 
and acadmic_year={1} and lower(size)=lower('{2}') ", Uniformtype, Convert.ToInt32(HttpContext.Current.Session["year"]), size);

            string stramt = operationclass.ExecuteScalar4Command(sql);
            amount = Convert.ToDecimal(stramt == "" ? "0.00" : stramt);
        }
        catch (Exception)
        {

            return amount;
        }
        return amount;
    }

    [WebMethod]
    public static List<BusinessEntities> GetdetailsOnStudentEnter(string student)
    {
        OperationClass operation = new OperationClass();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        try
        {
            string condition = "";
            if (student.Trim() != "")
            {
                List<BusinessEntities> sectionBatchList = OperationClass.CheckSectionBatchmaster(Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(HttpContext.Current.Session["UserID"]));
                List<string> batchCodes = sectionBatchList.Select(x => x.BatchCode).Where(code => !string.IsNullOrWhiteSpace(code)).ToList();
                string BatchCodeList = "'" + string.Join("','", batchCodes) + "'";
                if (student.ToLower() != "new")
                    condition = condition + " and student_code =" + student.ToLower().Trim();

                string sql_details = string.Format(@"if exists(select distinct student_code code,upper(isnull(A.Name,'')) Name ,upper(isnull(a.Father_Name,'')) Father_Name, upper(isnull(a.Surname,'')) Surname ,
upper(b.GR_Number) GR_Number,Class_Name,batchcode,b.division,0 Term_FeeII,b.Roll_Number ,case when Father_Mobile_number>9  then Father_Mobile_number else '' end 'Fatherno',
case	 when Mother_Mobile_Number>9 then Mother_Mobile_Number else '' end 'Motherno',case	 when Self_Moblie_Number>9 then Self_Moblie_Number else '' end 'Selfno' 
from tblstudentmaster a,tbladmissionfeemaster b,tblbatchmaster c where 
convert(varchar,b.batch_code)=convert(varchar,c.batchcode)  and 
convert(varchar,student_code)=applicant_type and (b.acadmic_year={1}) and isnull(iscancelled,0)=0 {0})
begin
select distinct student_code code,upper(isnull(A.Name,'')) Name ,upper(isnull(a.Father_Name,'')) Father_Name, upper(isnull(a.Surname,'')) Surname  ,upper(b.GR_Number) GR_Number,Class_Name,
batchcode,b.division,0 Term_FeeII,b.Roll_Number ,case when Father_Mobile_number>9  then Father_Mobile_number else '' end 'Fatherno',
case	 when Mother_Mobile_Number>9 then Mother_Mobile_Number else '' end 'Motherno',case	 when Self_Moblie_Number>9 then Self_Moblie_Number else '' end 'Selfno' 
from tblstudentmaster a,tbladmissionfeemaster b,tblbatchmaster c where 
convert(varchar,b.batch_code)=convert(varchar,c.batchcode)  and 
convert(varchar,student_code)=applicant_type and (b.acadmic_year={1}) and isnull(iscancelled,0)=0 {0}
end else begin
select distinct student_code code,upper(isnull(A.Name,'')) Name ,upper(isnull(a.Father_Name,'')) Father_Name, upper(isnull(a.Surname,'')) Surname ,upper(b.GR_Number) GR_Number,Class_Name,
batchcode,b.division,0 Term_FeeII,b.Roll_Number ,case when Father_Mobile_number>9  then Father_Mobile_number else '' end 'Fatherno',
case	 when Mother_Mobile_Number>9 then Mother_Mobile_Number else '' end 'Motherno',case	 when Self_Moblie_Number>9 then Self_Moblie_Number else '' end 'Selfno' 
from tblstudentmaster a,tbladmissionfeemaster b,tblbatchmaster c where 
convert(varchar,b.batch_code)=convert(varchar,c.batchcode)  and 
convert(varchar,student_code)=applicant_type and (b.acadmic_year={1}-1) and isnull(iscancelled,0)=0 and b.Batch_Code in ({2}) {0} end"
                 , condition, Convert.ToInt32(HttpContext.Current.Session["Year"]), BatchCodeList);
                DataTable dtadmission = operation.GetTable4Command(sql_details);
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
                        bussiness.strClass = Convert.ToString(row["class_Name"]);
                        bussiness.BatchCode = Convert.ToString(row["batchcode"]);
                        //bussiness.BatchID = Convert.ToInt32(row["batch_id"]);
                        bussiness.Division = Convert.ToString(row["division"]);
                        string sph = "", fph = "", mph = "", call = "";

                        sph = Convert.ToString(row["Selfno"] == "" ? "0" : row["Selfno"] == null ? "0" : row["Selfno"]);
                        fph = Convert.ToString(row["Fatherno"] == "" ? "0" : row["Fatherno"] == null ? "0" : row["Fatherno"]);
                        mph = Convert.ToString(row["Motherno"] == "" ? "0" : row["Motherno"] == null ? "0" : row["Motherno"]);

                        call = sph != "0" && fph != "0" && mph != "0" ? call = sph + "," + fph + "," + mph :
                               sph != "0" && fph != "0" && mph == "0" ? call = sph + "," + fph :
                               sph != "0" && fph == "0" && mph != "0" ? call = sph + "," + mph :
                               sph == "0" && fph != "0" && mph != "0" ? call = fph + "," + mph : sph;
                        bussiness.SelfMobile = call;
                        bussiness.RollNumber = Convert.ToInt32(row["Roll_Number"]);
                        string balance = operation.ExecuteScalar4Command(
                                         string.Format(@"select isnull(balance_amount,0)  from tblfeemaster a, tblbatchmaster b
where isbounced=1 and ltrim(rtrim(a.class_id))=ltrim(rtrim(b.batch_for)) and fee_type=5 and a.acadmic_year={0} and applicant_no={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), bussiness.StudentCode));
                        bussiness.BalanceFee = Convert.ToDecimal(balance == "" || balance == null ? "0" : balance);
                        //bussiness.BatchFor = Convert.ToString(row["batch_for"]);
                        ilist.Add(bussiness);
                    }
                }
            }
        }
        catch (Exception)
        {
            return null;
        }
        return ilist;
    }

    [WebMethod]
    public static string DelUniformReceptCS(List<string> ilist)
    {
        OperationClass operationclass = new OperationClass();
        string strResult = "", result = "", val = "5";
        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            operationclass.AcadmicYear();
        try
        {
            operationclass.SendMailAfterDeletion(ilist[1], ilist[3], ilist[5], val, ilist[0], ilist[4]);
            if (result == "true")
            {
                string sql = string.Format(@"delete from tblfeemaster where Receipt_No={0} and Applicant_no={1} and 
            Batch_id={2} and roll_number={3} and Acadmic_Year={4} and fee_type=5 and class_id={5}", ilist[0], ilist[1], ilist[3],
                ilist[4], Convert.ToInt32(HttpContext.Current.Session["Year"]), ilist[5]);
                strResult = operationclass.ExecuteScalar4Command(sql);
            }
        }
        catch (Exception)
        {
        }
        return strResult;
    }

    [WebMethod]
    public static List<BusinessEntities> GetUniformType()
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            string selectstatment = string.Format(@"SELECT ID,Type FROM tblUniformTypeMaster where acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"]));
            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                {
                    BusinessEntities business = new BusinessEntities();
                    business.UniformType = Convert.ToString(rows["Type"]);
                    business.ID = Convert.ToInt16(rows["ID"]);
                    ilist.Add(business);
                }
            }

        }
        catch (Exception ex)
        {
        }
        return ilist;
    }

    [WebMethod]
    public static List<BusinessEntities> GetUniformAlert(Int32 uniform, string size)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {


            string uniformalert = string.Format(@"select isnull(a.stock,0) stock,b.Type,a.size,b.Id from tblUniformstock a,
tblUniformTypeMaster b where a.uniform_type=b.id and uniform_type={0} and size='{1}'", uniform, size);

            DataTable dt = opration.GetTable4Command(uniformalert);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                {
                    BusinessEntities business = new BusinessEntities();
                    business.num = Convert.ToInt32(rows["stock"]);
                    business.UniformType = Convert.ToString(rows["Type"]).ToUpper();
                    business.Source = Convert.ToString(rows["Size"]).ToUpper();
                    business.ID = Convert.ToInt32(rows["ID"]);
                    ilist.Add(business);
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
            string msg1 = "Uniform Fee \n Thank you for payment of Rs." + Amount + "/- only";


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


}
