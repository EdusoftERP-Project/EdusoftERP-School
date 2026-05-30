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
using System.Web.Services;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;


public partial class Account_TDSPAYMENTENTRY : System.Web.UI.Page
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
    public static string chkpaid(string Bill_No, string Year)
    {
        string strresult = "";
        string qry = "";
        DataTable dt = new DataTable();
        OperationClass operation = new OperationClass();
        try
        {
            //strresult = operation.ExecuteScalar4Command(string.Format(@"if exists (select Bill_EntryNo from tblPaymentEntry where Bill_EntryNo={0} and  Acadamic_Year={1} ) select 1 else select 0", Bill_No, Year));
            strresult = operation.ExecuteScalar4Command(string.Format(@" select istdspaid_unpaid from tblBillEntry where Bill_Id='{0}' and  Acadamic_Year='{1}' ",
                Bill_No, Year));

        }
        catch
        {
            Exception ex;
        }
        return strresult;

    }

    [WebMethod]
    public static string getrate(string rate)
    {
        string strresult = "";
        string qry = "";
        DataTable dt = new DataTable();
        OperationClass operation = new OperationClass();
        try
        {
            //qry = string.Format(@"select ratetds,(select cast (convert(decimal (10,2),ratetds * BillAmount/100) as nvarchar )as TDSAMT from tblBillEntry where Bill_Id={0} and Acadamic_Year={1}) as TDSAMT from tblBillEntry where Bill_Id={0} and Acadamic_Year={1}", rate, HttpContext.Current.Session["year"]);
            qry = string.Format(@"select ratetds,TotalTDSAmount as TDSAMT from tblBillEntry where Bill_Id={0} ", rate, HttpContext.Current.Session["year"]);

            dt = operation.GetTable4Command(qry);
            strresult = operation.ConvertDataTableTojSonString(dt);
        }
        catch
        {
            Exception ex;
        }
        return strresult;

    }

    [WebMethod]
    public static string InsertupdateBillPaymenEntryDetails(List<string> ilist)
    {
        OperationClass operationclass = new OperationClass();
        string strResult = "";

        // =========================
        // COMMON VARIABLES
        // =========================
        decimal newAmount = Convert.ToDecimal(
            ilist[9] == "" || ilist[9] == "null" ? "0" : ilist[9]
        );

        string newBank = ilist[5];
        string newAccount = ilist[6];



        try
        {
            DateTime date = new DateTime();
            if (ilist[1] != "null" && ilist[1] != "" && ilist[1] != "MM/dd/yyyy" && ilist[1] != null)
            {
                date = DateTime.ParseExact(ilist[1], "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                ilist[1] = date.ToString("MM/dd/yyyy");
            }
            else
            {
                ilist[1] = null;
            }

            if (ilist[7] != "null" && ilist[7] != "" && ilist[7] != "MM/dd/yyyy" && ilist[7] != null)
            {
                date = DateTime.ParseExact(ilist[7], "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                ilist[7] = date.ToString("MM/dd/yyyy");
            }
            else
            {
                ilist[7] = null;
            }

            if (ilist[17] != "null" && ilist[17] != "" && ilist[17] != "MM/dd/yyyy" && ilist[17] != null)
            {
                date = DateTime.ParseExact(ilist[17], "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                ilist[17] = date.ToString("MM/dd/yyyy");
            }
            else
            {
                ilist[17] = null;
            }

            if (ilist[22] != "")
            {
                ilist[22] = ilist[22].Replace("%", "");
            }

            if (ilist[16] == "5")
            {


                if (ilist[23] != "")
                {
                    if (ilist[23] != "ABCD0000000000")
                    {

                    }
                }
            }
            else
            {
                ilist[23] = "";
            }
        }
        catch (Exception ex)
        {
        }

        try
        {
            string insertstatement = "", chkupdate = "", deletestatement = ""; string updatestatement = "";
            string NoForTransID = operationclass.ExecuteScalar4Command(string.Format(@"Select count(*)+1 from tblPaymentEntry where TranId is not null and Acadamic_Year='{0}' ",
                HttpContext.Current.Session["Year"]));

            if (ilist[11] == "1")
            {
                if (ilist[16] != "3")
                {
                    insertstatement = string.Format(@"insert into tblPaymentEntry(Bill_Invoice_No,
Bank_Code,Bill_EntryNo,CompanyExpense_Code,Cheque_Date,ChequeNo,Cheque_Amount,
Is_Cheque_Cash,
Rateofamount,Acadamic_Year,Created_On,Created_By,Ecs_Date,Ecs_Amount,Rateoftds,TranId,Bank_Name,Branch_Name,AccountNo,istdspaid_unpaid)
values('{0}',{1},{2},{3},'{4}','{5}',{6},{7},{8},{9},getdate(),{10},'{11}',{12},{13},'{14}','{16}','{17}','{18}','1')
declare @identity varchar(14) set  @identity= @@identity 
 update tblPaymentEntry set 
 TranId='ABCD'+RIGHT('0000000000'+{15},10) WHERE Bill_EntryNo={2}
 update tblBillEntry set istdspaid_unpaid=1 where Bill_Id='{2}'
select 100
",
    ilist[0], Convert.ToInt32(ilist[15] == "" ? "1" : ilist[15] == "null" ? "1" : ilist[15]),    //1
    ilist[20], ilist[12], ilist[7], (ilist[8] == "" ? "0" : ilist[8] == "null" ? "0" : ilist[8]),    //5
    Convert.ToDecimal(ilist[9] == "" ? "0" : ilist[9] == "null" ? "0" : ilist[9]), ilist[16],    //7
    Convert.ToDecimal(ilist[10] == "" ? "0" : ilist[10] == "null" ? "0" : ilist[10]), Convert.ToInt32(ilist[21]), Convert.ToInt32(HttpContext.Current.Session["UserID"]),    //10
    ilist[17], Convert.ToDecimal(ilist[18] == "" ? "0" : ilist[18] == "null" ? "0" : ilist[18]), ilist[22], ilist[23], NoForTransID, ilist[5], ilist[6] //15
    , ilist[24]);
                }
                else
                {
                    insertstatement = string.Format(@"insert into tblPaymentEntry(Bill_Invoice_No,
Bank_Code,Bill_EntryNo,CompanyExpense_Code,Cheque_Date,ChequeNo,Cheque_Amount,Is_Cheque_Cash,
Rateofamount,Acadamic_Year,Created_On,Created_By,Ecs_Date,Ecs_Amount,Rateoftds,TranId,Bank_Name,Branch_Name,AccountNo,istdspaid_unpaid)
values('{0}',{1},{2},{3},'{4}',{5},{6},{7},{8},{9},getdate(),{10},{12},{13},'{14}','{15}','{16}','{18}','{17}','1') 
update tblPaymentEntry set TranId=null WHERE Bill_EntryNo={2}
update tblBillEntry set istdspaid_unpaid=1 where Bill_Id='{2}'
select 100",
ilist[0], Convert.ToInt32(ilist[15] == "" ? "1" : ilist[15] == "null" ? "1" : ilist[15]),    //1
ilist[20], ilist[12], ilist[7], Convert.ToInt32(ilist[8] == "" ? "0" : ilist[8] == "null" ? "0" : ilist[8]),    //5
Convert.ToDecimal(ilist[9] == "" ? "0" : ilist[9] == "null" ? "0" : ilist[9]), ilist[16],    //7
Convert.ToDecimal(ilist[10] == "" ? "0" : ilist[10] == "null" ? "0" : ilist[10]), Convert.ToInt32(ilist[21]), Convert.ToInt32(HttpContext.Current.Session["UserID"]),    //10
ilist[17], Convert.ToDecimal(ilist[18] == "" ? "0" : ilist[18] == "null" ? "0" : ilist[18]), ilist[22], ilist[23], NoForTransID, ilist[5], ilist[6] //17,
,ilist[25]);
                }

                strResult = operationclass.ExecuteScalar4Command(insertstatement);

                //string paid = string.Format(@"update tblPaymentEntry set istdspaid_unpaid=1 where Bill_EntryNo={0}", ilist[20]);
                //operationclass.ExecuteScalar4Command(paid);

                //                string checkprevopenbalance = operationclass.ExecuteScalar4Command(string.Format(@"select openingbalance from tbl_AccountBankAccount where BankId in (select id from tbl_accountBankList where BankName='{0}')  and AccountNo='{1}'", ilist[5], ilist[6]));
                //                string updateopenbalance = operationclass.ExecuteScalar4Command(string.Format(@"update tbl_AccountBankAccount set openingbalance={0}-{2} 
                //where BankId in (select id from tbl_accountBankList where BankName='{3}') and AccountNo='{1}'", checkprevopenbalance,ilist[6], ilist[9], ilist[5]));




                //                string paid = string.Format(@"update tblPaymentEntry set tdspayment=1 where Bill_EntryNo={0}", ilist[20]);
                //                operationclass.ExecuteScalar4Command(paid);
                //                string tdspaid = string.Format(@"update tblBillEntry set  istdspaid_unpaid=1 where Bill_Id={0} ", ilist[14],ilist[21]);
                //                operationclass.ExecuteScalar4Command(tdspaid);
                //                string PaidAmount = string.Format(@"select Sum(Cheque_Amount)+Sum(Rateofamount)+Sum(Ecs_Amount) from tblPaymentEntry where Bill_Invoice_No='{0}'", ilist[0]);
                //                operationclass.ExecuteScalar4Command(PaidAmount);

                // 2️⃣ BANK BALANCE IMPACT (OUTFLOW)
                // ------------------------------
                // 🔻 openingbalance = openingbalance - newAmount
                operationclass.ExecuteScalar4Command(string.Format(@"
            UPDATE tbl_AccountBankAccount
            SET openingbalance = openingbalance - {0}
            WHERE BankId IN (
                SELECT Id FROM tbl_accountBankList WHERE BankName = '{1}'
            )
            AND AccountNo = '{2}'",
                    newAmount,
                    newBank,
                    newAccount
                ));

            }
            else if (ilist[11] == "2")
            {
                // 1️⃣ FETCH OLD PAYMENT DETAILS
                // ------------------------------
                decimal oldAmount = 0;
                string oldBank = "";
                string oldAccount = "";

                DataTable dtOld = operationclass.GetTable4Command(string.Format(@"
            SELECT ISNULL(Cheque_Amount,0), Bank_Name, AccountNo
            FROM tblPaymentEntry
            WHERE Pay_ID = {0}", ilist[24]));

                if (dtOld.Rows.Count > 0)
                {
                    oldAmount = Convert.ToDecimal(dtOld.Rows[0][0]);
                    oldBank = Convert.ToString(dtOld.Rows[0][1]);
                    oldAccount = Convert.ToString(dtOld.Rows[0][2]);
                }

                insertstatement = string.Format(@"update tblPaymentEntry SET Bill_Invoice_No={0},
Bank_Code={1},CompanyExpense_Code={2},Cheque_Date='{3}',
ChequeNo={4},Cheque_Amount={5},ID_Name='{8}',ID_No='{9}',Ecs_Date='{10}',Ecs_Amount={11} where Pay_ID = {24} select 50", ilist[0], ilist[18], ilist[15], ilist[7], Convert.ToInt32(ilist[8] == "" ? "0" : ilist[8] == "null" ? "0" : ilist[8]), Convert.ToInt32(ilist[9] == "" ? "0" : ilist[9] == "null" ? "0" : ilist[9]), ilist[10],
Convert.ToString(ilist[11] == "" ? "0" : ilist[11] == "null" ? "0" : ilist[11].ToUpper()), Convert.ToString(ilist[20] == "" ? "0" : ilist[20] == "null" ? "0" : ilist[20].ToUpper()),
Convert.ToString(ilist[21] == "" ? "0" : ilist[21] == "null" ? "0" : ilist[21].ToUpper()), ilist[22], Convert.ToDecimal(ilist[23] == "" ? "0" : ilist[23] == "null" ? "0" : ilist[23]), ilist[12], Convert.ToInt32(ilist[13] == "" ? "0" : ilist[13] == "null" ? "0" : ilist[13]), Convert.ToInt32(ilist[26]), Convert.ToInt32(HttpContext.Current.Session["UserID"]), ilist[16]);
                strResult = operationclass.ExecuteScalar4Command(insertstatement);
                // 3️⃣ DELTA CALCULATION
                // ------------------------------
                decimal delta = newAmount - oldAmount;

                // 4️⃣ BANK BALANCE CORRECTION
                // ------------------------------
                if (oldBank == newBank && oldAccount == newAccount)
                {
                    // SAME BANK → APPLY DELTA ONLY
                    operationclass.ExecuteScalar4Command(string.Format(@"
                UPDATE tbl_AccountBankAccount
                SET openingbalance = openingbalance - {0}
                WHERE BankId IN (
                    SELECT Id FROM tbl_accountBankList WHERE BankName = '{1}'
                )
                AND AccountNo = '{2}'",
                        delta,
                        oldBank,
                        oldAccount
                    ));
                }
                else
                {
                    // BANK / ACCOUNT CHANGED

                    // 🔁 ADD BACK TO OLD BANK
                    operationclass.ExecuteScalar4Command(string.Format(@"
                UPDATE tbl_AccountBankAccount
                SET openingbalance = openingbalance + {0}
                WHERE BankId IN (
                    SELECT Id FROM tbl_accountBankList WHERE BankName = '{1}'
                )
                AND AccountNo = '{2}'",
                        oldAmount,
                        oldBank,
                        oldAccount
                    ));

                    // 🔻 SUBTRACT FROM NEW BANK
                    operationclass.ExecuteScalar4Command(string.Format(@"
                UPDATE tbl_AccountBankAccount
                SET openingbalance = openingbalance - {0}
                WHERE BankId IN (
                    SELECT Id FROM tbl_accountBankList WHERE BankName = '{1}'
                )
                AND AccountNo = '{2}'",
                        newAmount,
                        newBank,
                        newAccount
                    ));
                }

            }
            else
            {
                // 🔁 FETCH OLD PAYMENT BEFORE DELETE
                decimal oldAmount = 0;
                string oldBank = "";
                string oldAccount = "";

                DataTable dtOld = operationclass.GetTable4Command(string.Format(@"
    SELECT ISNULL(Cheque_Amount,0), Bank_Name, AccountNo
    FROM tblPaymentEntry
    WHERE Pay_ID = {0}", ilist[24]));

                if (dtOld.Rows.Count > 0)
                {
                    oldAmount = Convert.ToDecimal(dtOld.Rows[0][0]);
                    oldBank = Convert.ToString(dtOld.Rows[0][1]);
                    oldAccount = Convert.ToString(dtOld.Rows[0][2]);

                    // 🔁 ADD BACK TO BANK
                    operationclass.ExecuteScalar4Command(string.Format(@"
        UPDATE tbl_AccountBankAccount
        SET openingbalance = openingbalance + {0}
        WHERE BankId IN (
            SELECT Id FROM tbl_accountBankList WHERE BankName = '{1}'
        )
        AND AccountNo = '{2}'",
                        oldAmount,
                        oldBank,
                        oldAccount
                    ));
                }

                deletestatement = string.Format(@"Delete from tblPaymentEntry where Pay_ID={0} select 30", ilist[24]);
                strResult = operationclass.ExecuteScalar4Command(deletestatement);
            }
            chkupdate = string.Format(@"update tblBillEntry SET Is_BillPaid_UnPaid =1 where Bill_Id={0} and balance_amount=0 and Acadamic_Year='{1}' select 100",
                ilist[20], ilist[21]);
            updatestatement = operationclass.ExecuteScalar4Command(chkupdate);

        }
        catch (Exception ex)
        {
            return null;
        }
        return strResult;
    }

    [WebMethod]
    public static List<string> GetBill_Invoice_NowithDetails1(string Bill_Invoice_No)
    {
        List<string> ilist = new List<string>();

        try
        {
            OperationClass opration = new OperationClass();

            string selectstatment = string.Format(@"SELECT distinct Bill_Id,Company_Expense_Code,CompanyExpense_Name,
UPPER(Bill_Invoice_No)Bill_Invoice_No,CONVERT(VARCHAR(10), Date, 103)AS Date,UPPER(For_College_School)For_College_School,UPPER(Particulars)Particulars,
AmountToPay,Expenditure_Code,Is_BillPaid_UnPaid,isnull(Balance_Amount,0) Balance_Amount,isnull(Paid_Amount,0) Paid_Amount 
FROM tblBillEntry a,tblCompanyExpenseMaster where Bill_Invoice_No like '{0}%' and a.Company_Expense_Code=CompanyExpense_Code", Bill_Invoice_No, Convert.ToInt32(HttpContext.Current.Session["Year"]));


            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                {
                    ilist.Add(Convert.ToString(rows["Bill_Invoice_No"]) + "|" +
                        Convert.ToString(rows["Company_Expense_Code"]) + "|" +
                        Convert.ToString(rows["CompanyExpense_Name"]) + "|" +
                        Convert.ToInt32(rows["Bill_Id"]) + "|" +
                        Convert.ToString(rows["Date"]) + "|" +
                        Convert.ToString(rows["For_College_School"]) + "|" +
                        Convert.ToString(rows["Particulars"]) + "|" +
                        Convert.ToDecimal(rows["AmountToPay"]) + "|" +
                        Convert.ToString(rows["Expenditure_Code"]) + "|" +
                        Convert.ToString(rows["Is_BillPaid_UnPaid"]) + "|" +
                        Convert.ToString(rows["Balance_Amount"]) + "|" +
                        Convert.ToString(rows["Paid_Amount"]));
                }
            }
        }
        catch (Exception ex)
        {
        }
        return ilist;
    }

    [WebMethod]
    public static List<string> GetBill_NowithDetails(string Bill_No, string Year, string val)
    {
        List<string> ilist = new List<string>();
        string selectstatment = "";
        try
        {
            OperationClass opration = new OperationClass();
            if (val == "1")
            {

                selectstatment = string.Format(@"SELECT distinct Bill_Id,Company_Expense_Code,CompanyExpense_Name,
UPPER(Bill_Invoice_No)Bill_Invoice_No,CONVERT(VARCHAR(10), Date, 103)AS Date,UPPER(For_College_School)For_College_School,UPPER(Particulars)Particulars,
BillAmount,Expenditure_Code,Is_BillPaid_UnPaid,isnull(Balance_Amount,0) Balance_Amount,isnull(Paid_Amount,0) Paid_Amount,a.RateTDS,a.TotalTDSAmount
FROM tblBillEntry a,tblCompanyExpenseMaster where Bill_Id like '{0}%'  and a.Company_Expense_Code=CompanyExpense_Code", Bill_No, Year);

            }
            else
            {
                selectstatment = string.Format(@"SELECT distinct Bill_Id,Company_Expense_Code,CompanyExpense_Name,
UPPER(a.Bill_Invoice_No)Bill_Invoice_No,CONVERT(VARCHAR(10), Date, 103)AS Date,UPPER(For_College_School)For_College_School,
UPPER(Particulars)Particulars,
BillAmount,Expenditure_Code,Is_BillPaid_UnPaid,isnull(Balance_Amount,0) Balance_Amount,isnull(Paid_Amount,0) Paid_Amount,
rate as 'RateTDS',c.ChequeNo,c.TranId,c.Bank_Name,c.AccountNo
FROM tblBillEntry a,tblCompanyExpenseMaster b,tblpaymentEntry c,TBL_ACCOUNTBANKLIST d ,tbl_AccountBankAccount f
where  a.Bill_Invoice_No=c.Bill_Invoice_No  and Rateofamount!='NULL' and 
d.id=f.id and a.Bill_Id like '{0}%'  and a.Company_Expense_Code=b.CompanyExpense_Code", Bill_No, Year);
            }


            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                {
                    if (val == "1")
                    {
                        ilist.Add(Convert.ToString(rows["Bill_Id"]) + "|" +
                            Convert.ToString(rows["Company_Expense_Code"]) + "|" +
                            Convert.ToString(rows["CompanyExpense_Name"]) + "|" +
                            Convert.ToString(rows["Bill_Invoice_No"]) + "|" +
                            Convert.ToString(rows["Date"]) + "|" +
                            Convert.ToString(rows["For_College_School"]) + "|" +
                            Convert.ToString(rows["Particulars"]) + "|" +
                            Convert.ToDecimal(rows["BillAmount"] == DBNull.Value ? "0" : rows["BillAmount"]) + "|" +
                            Convert.ToString(rows["Expenditure_Code"]) + "|" +
                            Convert.ToString(rows["Is_BillPaid_UnPaid"]) + "|" +
                            Convert.ToString(rows["Balance_Amount"]) + "|" +
                            Convert.ToString(rows["Paid_Amount"]) + "|" +
                            Convert.ToString(rows["RateTDS"]));
                    }
                    else
                    {
                        ilist.Add(Convert.ToString(rows["Bill_Id"]) + "|" +
                       Convert.ToString(rows["Company_Expense_Code"]) + "|" +
                       Convert.ToString(rows["CompanyExpense_Name"]) + "|" +
                       Convert.ToString(rows["Bill_Invoice_No"]) + "|" +
                       Convert.ToString(rows["Date"]) + "|" +
                       Convert.ToString(rows["For_College_School"]) + "|" +
                       Convert.ToString(rows["Particulars"]) + "|" +
                       Convert.ToDecimal(rows["BillAmount"] == DBNull.Value ? "0" : rows["BillAmount"]) + "|" +
                       Convert.ToString(rows["Expenditure_Code"]) + "|" +
                       Convert.ToString(rows["Is_BillPaid_UnPaid"]) + "|" +
                       Convert.ToString(rows["Balance_Amount"]) + "|" +
                       Convert.ToString(rows["Paid_Amount"]) + "|" +
                       Convert.ToString(rows["RateTDS"]) + "|" +
                       Convert.ToInt64(rows["ChequeNo"] == DBNull.Value ? "0" : rows["ChequeNo"]) + "|" +
                       Convert.ToString(rows["TranId"] == DBNull.Value ? "0" : rows["TranId"]) + "|" +
                       Convert.ToString(rows["Bank_Name"]) + "|" +
                       Convert.ToInt64(rows["AccountNo"]));
                    }
                }
            }
        }
        catch (Exception ex)
        {
        }
        return ilist;
    }

    [WebMethod]
    public static List<string> GetBill_Invoice_NowithDetails2(string Bill_Invoice_No)
    {
        List<string> ilist = new List<string>();

        try
        {
            OperationClass opration = new OperationClass();
            string selectstatment = string.Format(@"SELECT distinct Bill_Id,Company_Expense_Code,CompanyExpense_Name,
UPPER(a.Bill_Invoice_No)Bill_Invoice_No,CONVERT(VARCHAR(10), Date, 103)AS Date,UPPER(For_College_School)For_College_School,UPPER(Particulars)Particulars,
AmountToPay,Expenditure_Code,Is_BillPaid_UnPaid,isnull(Balance_Amount,0) Balance_Amount,isnull(Paid_Amount,0) Paid_Amount 
FROM tblBillEntry a,tblCompanyExpenseMaster c,tblpaymententry p where a.Bill_Invoice_no like '{0}[0-9]%' and a.Acadamic_Year={1} 
and a.Company_Expense_Code=c.CompanyExpense_Code and p.bill_entryno=a.bill_id", Bill_Invoice_No, Convert.ToInt32(HttpContext.Current.Session["Year"]));
            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                {
                    //    DateTime t = Convert.ToDateTime(rows["Date"]);

                    ilist.Add(Convert.ToString(rows["Bill_Id"]) + "|" + Convert.ToString(rows["Company_Expense_Code"]) + "|" +
                        Convert.ToString(rows["CompanyExpense_Name"]) + "|" + Convert.ToString(rows["Bill_Invoice_No"]) + "|" +
                        Convert.ToString(rows["Date"]) + "|" + Convert.ToString(rows["For_College_School"]) + "|" +
                        Convert.ToString(rows["Particulars"]) + "|" + Convert.ToDecimal(rows["AmountToPay"]) + "|" +
                        Convert.ToString(rows["Expenditure_Code"]) + "|" + Convert.ToString(rows["Is_BillPaid_UnPaid"]) + "|" + Convert.ToString(rows["Balance_Amount"]) + "|" + Convert.ToString(rows["Paid_Amount"]));
                }


            }

        }
        catch (Exception ex)
        {
        }
        return ilist;
    }

    [WebMethod]
    public static List<BusinessEntities> GetBill_Invoice_NoForUpdate(string Bill_No)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        try
        {
            OperationClass opration = new OperationClass();
            string selectstatment = string.Format(@"SELECT distinct Bill_Id,a.Company_Expense_Code,CompanyExpense_Name,is_Cheque_Cash,
UPPER(a.Bill_Invoice_No)Bill_Invoice_No,CONVERT(VARCHAR(10), Date, 103)AS Date,p.Bank_Code,isnull(p.ChequeNo,0) ChequeNo,
isnull(p.Cheque_Amount,0) Cheque_Amount,isnull(p.Voucher_No,0) Voucher_No,isnull(p.ID_Name,0) ID_Name,isnull(p.ID_No,0) ID_No,
CONVERT(VARCHAR(10),Cash_Date, 103)AS Cash_Date,isnull(p.Cash_Amount,0) Cash_Amount,CONVERT(VARCHAR(10), ecs_Date, 103)AS ecs_Date,isnull(p.ecs_amount,0) ecs_amount,
b.Bank_Name,b.Branch,b.Account_No,CONVERT(VARCHAR(10), Cheque_Date, 103)AS Cheque_Date,UPPER(For_College_School)For_College_School,UPPER(Particulars)Particulars,p.pay_id,
AmountToPay,Expenditure_Code,Is_BillPaid_UnPaid,isnull(Balance_Amount,0) Balance_Amount,isnull(Paid_Amount,0) Paid_Amount FROM tblBillEntry a,tblCompanyExpenseMaster c,
tblpaymententry p,tblbankmaster b where p.bill_entryNo=a.Bill_Id and p.CompanyExpense_Code=c.CompanyExpense_Code and Bill_Id={0} and a.Acadamic_Year={1} and 
a.Company_Expense_Code=p.CompanyExpense_Code and b.bank_Id=isnull(p.Bank_Code,2)", Bill_No, Convert.ToInt32(HttpContext.Current.Session["Year"]));
            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                {

                    BusinessEntities business = new BusinessEntities();
                    business.Bill_No = Convert.ToInt16(rows["Bill_Id"]);
                    business.Company_Expense_Code = Convert.ToInt16(rows["Company_Expense_Code"]);
                    business.CompanyExpense_Name = Convert.ToString(rows["CompanyExpense_Name"]);
                    business.Bill_Invoice_No = Convert.ToString(rows["Bill_Invoice_No"]);
                    business.Date = Convert.ToString(rows["Date"]);
                    business.For_College_School = Convert.ToString(rows["For_College_School"]);
                    business.Particulars = Convert.ToString(rows["Particulars"]);
                    business.AmountToPay = Convert.ToDouble(rows["AmountToPay"]);
                    business.Expenditure_Code = Convert.ToString(rows["Expenditure_Code"]);
                    business.Is_BillPaid_UnPaid = Convert.ToInt16(rows["Is_BillPaid_UnPaid"]);
                    business.BalanceFee = Convert.ToDecimal(rows["Balance_Amount"]);
                    business.PaidFee = Convert.ToDecimal(rows["Paid_Amount"]);
                    business.isbounced = Convert.ToInt16(rows["is_Cheque_Cash"]);
                    business.BatchCode = Convert.ToString(rows["Bank_Code"]);
                    business.ChequeNo = Convert.ToInt32(rows["ChequeNo"]);
                    business.Amount = Convert.ToDecimal(rows["Cheque_Amount"]);
                    business.VoucherNo = Convert.ToString(rows["Voucher_No"]);
                    business.Name = Convert.ToString(rows["ID_Name"]);
                    business.ID = Convert.ToInt16(rows["ID_No"]);
                    business.Datenew = Convert.ToString(rows["Cash_Date"]);
                    business.AmountToPay = Convert.ToDouble(rows["Cash_Amount"]);
                    business.DueDate = Convert.ToString(rows["ecs_Date"]);
                    business.BankName = Convert.ToString(rows["Bank_Name"]);
                    business.BranchName = Convert.ToString(rows["Branch"]);
                    business.MM = Convert.ToString(rows["Account_No"]);
                    business.ChequeDate = Convert.ToString(rows["Cheque_Date"]);
                    business.DiscountFee = Convert.ToDecimal(rows["ecs_amount"]);
                    business.Is_BillPaid_UnPaid1 = Convert.ToString(rows["pay_id"]);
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
    public static List<string> GetBill_Invoice_NowithDetails3(string Bill_Invoice_No)
    {
        List<string> ilist = new List<string>();
        OperationClass opration = new OperationClass();
        try
        {
            string sql = string.Format(@"select b.Bill_Invoice_No,b.bill_id,CONVERT(VARCHAR(10),b.Date, 103)AS Date,c.CompanyExpense_Code,c.CompanyExpense_Name,b.Particulars,isnull(p.Bank_Code,0) as Bank_Code, b.AmountToPay,CONVERT(VARCHAR(10),p.Cheque_Date, 103)AS Cheque_Date,p.ChequeNo,p.Cheque_Amount,p.Is_Cheque_Cash,p.Voucher_No,p.Name_Of_Person_TakingCash,p.ID_Name,p.ID_No,p.Ecs_Type,p.Description,CONVERT(VARCHAR(10),p.Ecs_Date, 103)AS Ecs_Date,p.Ecs_Amount,p.Pay_ID,m.Account_No,
CONVERT(VARCHAR(10),p.Cash_Date, 103)AS Cash_Date,p.Cash_Amount,m.Bank_Name,m.Branch,b.Particulars,b.AmountToPay 
from  dbo.tblCompanyExpenseMaster c , dbo.tblBillEntry b , dbo.tblPaymentEntry p ,dbo.tblBankMaster m
where b.Company_Expense_Code=c.CompanyExpense_Code and p.Bill_EntryNo = b.Bill_id and isnull(p.bank_code,1)=m.Bank_Id  and b.Bill_Invoice_No  like '{0}%'  and b.Is_BillPaid_UnPaid=1
", Bill_Invoice_No, Convert.ToInt32(HttpContext.Current.Session["Year"]));

            DataTable dt = opration.GetTable4Command(sql);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    ilist.Add((Convert.ToInt32(row["Bill_Id"]) + "|" + Convert.ToInt32(row["CompanyExpense_Code"]) + "|" +
                        Convert.ToString(row["Bill_Invoice_No"])).ToUpper() + "|" + Convert.ToInt32(row["Bank_Code"]) + "|" +
                        Convert.ToString(row["Date"]) + "|" + Convert.ToString(row["CompanyExpense_Name"]) + "|" +
                        Convert.ToString(row["Particulars"]) + "|" + Convert.ToDecimal(row["AmountToPay"]) + "|" +
                        (Convert.ToString(row["Bank_Name"])).ToUpper() + "|" +
                        Convert.ToString(row["Branch"]) + "|" + Convert.ToString(row["Cheque_Date"]) + "|" +
                        Convert.ToInt32(row["ChequeNo"]) + "|" + Convert.ToString(row["Cheque_Amount"]) + "|" +
                        Convert.ToString(row["Is_Cheque_Cash"]) + "|" + Convert.ToString(row["Voucher_No"]) + "|" +
                        Convert.ToString(row["Name_Of_Person_TakingCash"]) + "|" +
                        Convert.ToString(row["ID_Name"]) + "|" +
                        Convert.ToString(row["ID_No"]) + "|" +
                        Convert.ToString(row["Cash_Date"]) + "|" + Convert.ToString(row["Cash_Amount"]) + "|" +
                         Convert.ToString(row["Account_No"]) + "|" +
                         Convert.ToString(row["Ecs_Date"]) + "|" + Convert.ToString(row["Ecs_Amount"]) + "|" + Convert.ToInt32(row["Pay_ID"]));

                }
            }
        }
        catch (Exception ex)
        {
        }
        return ilist;
    }

    [WebMethod]
    public static string ViewFile(string Bill_EntryNo, string CompanyCode)
    {
        string returnStr = "";
        OperationClass operation = new OperationClass();
        try
        {
            string sql = "";
            int billNo =
                Convert.ToInt32(operation.ExecuteScalar4Command(string.Format(@"SELECT Bill_EntryNo FROM tblPaymentEntry WHERE Bill_Invoice_No = '{0}' AND CompanyExpense_Code = {1} AND Acadamic_Year = {2};", Bill_EntryNo, CompanyCode, Convert.ToInt32(HttpContext.Current.Session["Year"]))));

            Int32 Bank_Code = Convert.ToInt32(operation.ExecuteScalar4Command(string.Format(@"select Bank_Code from tblPaymentEntry
 where bill_entryno={0} and Acadamic_Year={1}", billNo, Convert.ToInt32(HttpContext.Current.Session["Year"]))));

            if (Bank_Code == 1)
            {

                sql = string.Format(@" select c.CompanyExpense_Name,c.CompanyExpense_Address,c.Proprieter_Name, p.Cheque_Amount,CONVERT(VARCHAR(10), p.Cheque_Date, 105)AS Cheque_Date,p.ChequeNo,
 p.Voucher_No,p.Cash_Amount,p.Name_Of_Person_TakingCash,p.ID_Name,p.ID_No,CONVERT(VARCHAR(10), p.Cash_Date, 105)AS Cash_Date ,p.Is_Cheque_Cash,
p.Bill_Invoice_No,CONVERT(VARCHAR(10), p.Ecs_Date, 105)AS Ecs_Date,p.Ecs_Amount
 from tblPaymentEntry p,tblCompanyExpenseMaster c
 where c.CompanyExpense_Code=p.CompanyExpense_Code 
 and p.Bill_EntryNo={0} and p.CompanyExpense_Code={1}", billNo, CompanyCode);
            }
            else
            {
                sql = string.Format(@"
 select c.CompanyExpense_Name,c.CompanyExpense_Address,c.Proprieter_Name,m.Bank_Name, p.Cheque_Amount,CONVERT(VARCHAR(10), p.Cheque_Date, 105)AS Cheque_Date,p.ChequeNo,
 p.Voucher_No,p.Cash_Amount,p.Name_Of_Person_TakingCash,p.ID_Name,p.ID_No,CONVERT(VARCHAR(10), p.Cash_Date, 105)AS Cash_Date ,p.Is_Cheque_Cash,p.Bill_Invoice_No,m.Account_No,CONVERT(VARCHAR(10), p.Ecs_Date, 105)AS Ecs_Date,p.Ecs_Amount
 from tblPaymentEntry p,tblCompanyExpenseMaster c,dbo.tblBankMaster m
 where c.CompanyExpense_Code=p.CompanyExpense_Code AND
 isnull(p.Bank_Code,1)=m.Bank_Id and p.Bill_EntryNo={0} and p.CompanyExpense_Code={1}", billNo, CompanyCode);
            }

            DataTable dt = operation.GetTable4Command(sql);
            Account_TDSPAYMENTENTRY bl = new Account_TDSPAYMENTENTRY();
            bl.createTextFile_in_HTML2(dt, "Receipt", "Bill Payment Receipt");

        }
        catch (Exception ex)
        {
            throw;
        }
        return returnStr;

    }

    public string createTextFile_in_HTML2(System.Data.DataTable dt, string FileName, string HeaderName)
    {
        StringBuilder sb = new StringBuilder();
        try
        {
            sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            sb.Append("<BR>");
            if (dt.Rows.Count <= 65536)
            {
                OperationClass operation = new OperationClass();

                sb.Append("<header valign='top'>");
                sb.Append("<Table border='0' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; width:130%; background:white;'>");
                sb.Append("<Tr><Td align='center' style='margin-top:0px;' rowspan='3' colspan='3'>");
                sb.Append("<img style='width:115px;padding-left: 72px;margin-top:0px;height:110px;' src=\"" + MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/gks_logo10.jpg")) + "\"/></td>");

                sb.Append("<Td align='left'>");
                sb.Append("<span style='font-size:14.0pt; font-family:algerian;'>UPANAGAR SHIKHSHAN MANDAL</span><br/>");
                sb.Append("<span style='font-size:16.0pt; font-family:Cooper Black;'>NIGHT DEGREE COLLEGE</span>");
                //sb.Append("<Tr><Td align='center'>" + Convert.ToString(dt.Rows[0]["Address"]) + "</Td></Tr>");
                sb.Append("<tr><td align='left'><span style='font-size:11.0pt; font-family:Calibri;'>GILDERLANE MUN. SCHOOL BLDG., BELASIS BRIDGE, OPP. RLY. STN.,<br/>MUMBAI CENTRAL, MUMBAI - 400008.");
                sb.Append("&nbsp;&nbsp;&nbsp;TEL NO.: 23088333</span></Td>");
                sb.Append("</Td></Tr></TABLE>");
                sb.Append("</header>");

                //sb.Append("<tr><Td align='center'><font>" + Convert.ToString(dt.Rows[0]["Address"]) + "</font></br><font>TEL: 022-28353002</font></Td></tr>");



                sb.Append("<table align='center'><tr><td align='left' colspan='3'><font style='font-size:14.0pt; font-family:Book Antiqua;'>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; RECEIPT(" + FileName.ToUpper() + ")</font></td></tr></table>");

                sb.Append("<table border='0' align='center' cellpadding='0' cellspacing='0'border='0'><tr><td colspan='2' align='center'>___________________________________________________________________________</td></tr><tr><td colspan='3'>");

                sb.Append("<font style='font-size:11.5t; font-family:Book Antiqua;'>Academic Year&nbsp;&nbsp;&nbsp;:" + "&nbsp;" + Convert.ToString(HttpContext.Current.Session["acadmicyear"]) + "</font></td></tr>");
                sb.Append("<tr><td>&nbsp;</td><td>&nbsp;</td></tr>");
                sb.Append("<tr><td align='center'>Bill Invoice Number : </td><td>" + Convert.ToString(dt.Rows[0]["Bill_Invoice_No"]).ToUpper() + "</td></tr>");
                sb.Append("<tr><td align='center'>Company Name : </td><td>" + Convert.ToString(dt.Rows[0]["CompanyExpense_Name"]).ToUpper() + "</td></tr>");
                sb.Append("<tr><td align='center'>Address : </td><td>" + Convert.ToString(dt.Rows[0]["CompanyExpense_Address"]).ToUpper() + "</td></tr>");
                sb.Append("<tr><td align='center'>Proprieter Name : </td><td>" + Convert.ToString(dt.Rows[0]["Proprieter_Name"]).ToUpper() + "</td></tr>");
                sb.Append("<tr><td align='center'>Cheque Amount : </td><td>" + Convert.ToString(dt.Rows[0]["Cheque_amount"]).ToUpper() + "</td></tr>");
                sb.Append("<tr><td align='center'>Cash Amount : </td><td>" + Convert.ToString(dt.Rows[0]["cash_amount"]).ToUpper() + "</td></tr>");
                sb.Append("<tr><td align='center'>Date : </td><td>" + Convert.ToString(dt.Rows[0]["cheque_date"]).ToUpper() + "</td></tr>");
                sb.Append("</table>");
                // sb.Append("</footer>");
            }
            if (!Directory.Exists(HttpContext.Current.Server.MapPath("../reportfiles/Admin/")))
                Directory.CreateDirectory(HttpContext.Current.Server.MapPath("../reportfiles/Admin/"));

            FileInfo ff1 = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/Admin/") + "/" + FileName + ".html");
            if (ff1.Exists)
                ff1.Delete();
            StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/Admin/") + FileName + ".html", false);
            {
                sw.WriteLine(sb);
                sw.Close();
                sb = null;
            }
        }
        catch (Exception ex)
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
    public static List<string> GetEcsBank_NamewithDetails(string Bank_Name)
    {
        List<string> ilist = new List<string>();
        OperationClass opration = new OperationClass();
        try
        {

            //            string selectstatment = string.Format(@"SELECT distinct Bank_Id,UPPER(Bank_IFSC_Code)Bank_IFSC_Code,UPPER(Bank_Name)Bank_Name,
            //UPPER(Branch)Branch,Account_No,UPPER(Location)Location,Contact_No,UPPER(Address)Address,Is_Cancel_Bank FROM tblBankMaster where bank_name like '{0}%' ", Bank_Name);

            string selectstatment = string.Format(@"SELECT distinct a.Id as Bank_Id,c.IFSCCode as Bank_IFSC_Code,IsSelected as Is_Cancel_Bank, a.BankName as Bank_Name,c.ContactNumber as Contact_No,c.Address, b.AccountNo as Account_No ,c.Branch,'' as Location FROM tbl_accountBankList a,tbl_AccountBankAccount b ,TBL_ACCOUNTBANKMASTER c
where a.BankName like '{1}%' and a.Id=b.BankId and b.Branch=c.Branch ", Convert.ToInt32(HttpContext.Current.Session["Year"]), Bank_Name);
            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                    ilist.Add(Convert.ToInt32(rows["Bank_Id"]) + "|" + Convert.ToString(rows["Bank_IFSC_Code"]) + "|"
                    + Convert.ToString(rows["Bank_Name"]) + "|" + Convert.ToString(rows["Branch"]) + "|" + Convert.ToString(rows["Account_No"]) + "|"
                        + Convert.ToString(rows["Location"]) + "|" + Convert.ToString(rows["Contact_No"]) + "|" + Convert.ToString(rows["Address"]) + "|"
                        + Convert.ToString(rows["Is_Cancel_Bank"]));


            }

        }
        catch (Exception ex)
        {
        }
        return ilist;
    }

    [WebMethod]
    public static List<string> GetBank_NamewithDetails(string Bank_Name)
    {
        List<string> ilist = new List<string>();
        OperationClass opration = new OperationClass();
        try
        {
            //            string selectstatment = string.Format(@"SELECT distinct Bank_Id,UPPER(Bank_IFSC_Code)Bank_IFSC_Code,account_no,UPPER(Bank_Name)Bank_Name,
            //UPPER(Branch)Branch,UPPER(Location)Location,Contact_No,UPPER(Address)Address,Is_Cancel_Bank FROM tblBankMaster where bank_name like '{1}%' ", Convert.ToInt32(HttpContext.Current.Session["Year"]), Bank_Name);


            string selectstatment = string.Format(@"SELECT distinct a.Id,a.BankName,b.AccountNo ,c.Branch FROM tbl_accountBankList a,tbl_AccountBankAccount b ,TBL_ACCOUNTBANKMASTER c
where a.BankName like '{1}%' and a.Id=b.BankId and b.Branch=c.Branch ", Convert.ToInt32(HttpContext.Current.Session["Year"]), Bank_Name);


            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                    ilist.Add(Convert.ToInt32(rows["Id"]) + "|" + Convert.ToString(rows["bankname"]) + "|" + Convert.ToString(rows["Branch"]) + "|" + Convert.ToString(rows["AccountNo"]));

            }

        }
        catch (Exception ex)
        {
        }
        return ilist;
    }

    [WebMethod]
    public static List<BusinessEntities> GetExistingBillPaymentDetailsforaddtable(string Bill_Invoice_No, string Bill_No)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            string sql = string.Format(@"select b.Bank_Name,p.Bill_EntryNo,p.Bill_invoice_No,c.companyExpense_PhoneNo,p.Bill_EntryNo,c.CompanyExpense_Name,CONVERT(VARCHAR(10),p.Cheque_Date, 103)AS Cheque_Date,
isnull(p.Cheque_Amount,0) Cheque_Amount,CONVERT(VARCHAR(10),p.Cash_Date, 103)AS Cash_Date,isnull(p.Cash_Amount,0) Cash_Amount,CONVERT(VARCHAR(10),p.Ecs_Date, 103)AS Ecs_Date,
isnull(p.Ecs_Amount,0) Ecs_Amount,p.Is_Cheque_Cash from tblpaymententry p,tblCompanyExpenseMaster c,tblbankmaster b where bill_invoice_no like'{0}%'
 and p.Bill_EntryNo={1} and p.CompanyExpense_Code=c.CompanyExpense_Code and b.bank_id=isnull(p.bank_code,2) ", Bill_Invoice_No, Bill_No, Convert.ToInt32(HttpContext.Current.Session["Year"]));
            DataTable dt = opration.GetTable4Command(sql);
            decimal totalamt = 0;
            int cnt = 0;
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();
                    bussiness.Bill_No = Convert.ToInt16(row["Bill_EntryNo"]);
                    bussiness.BankName = Convert.ToString(row["Bank_Name"]);
                    bussiness.Bill_Invoice_No = Convert.ToString(row["Bill_Invoice_No"]).ToUpper();
                    bussiness.ChequeDate = Convert.ToString(row["Cheque_Date"]);
                    bussiness.Datenew = Convert.ToString(row["Cash_Date"]);
                    bussiness.Date = Convert.ToString(row["Ecs_Date"]);
                    bussiness.ChequeNo = Convert.ToInt16(row["Cheque_Amount"]);
                    bussiness.Colnum = Convert.ToInt16(row["Cash_Amount"]);
                    bussiness.NO = Convert.ToInt16(row["Ecs_Amount"]);
                    if (Convert.ToString(row["Is_Cheque_Cash"]) == "3")
                        totalamt = totalamt + Convert.ToInt16(row["Cheque_Amount"]);
                    else if (Convert.ToString(row["Is_Cheque_Cash"]) == "4")
                        totalamt = totalamt + Convert.ToInt16(row["Cash_Amount"]);
                    else
                        totalamt = totalamt + Convert.ToInt16(row["Ecs_Amount"]);
                    bussiness.CompanyExpense_Name = Convert.ToString(row["CompanyExpense_Name"]);
                    bussiness.isInOutPaid = Convert.ToString(row["Is_Cheque_Cash"]);
                    bussiness.ContactNo = Convert.ToString(row["companyExpense_PhoneNo"]);
                    bussiness.TotalFee = totalamt;
                    ilist.Add(bussiness);
                }
            }
        }
        catch (Exception ex)
        {
        }
        return ilist;
    }

    //    [WebMethod]
    //    public static string ValidateDate(string Date, string Year)
    //    {
    //        string strResult = "";
    //        OperationClass operation = new OperationClass();

    //        DateTime dateAttendence = DateTime.ParseExact(Date, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
    //        string FormatDate = dateAttendence.ToString("MM/dd/yyyy");

    //        string MonthWisedate = dateAttendence.ToString("MM/dd/yyyy");

    //        string checkRange = string.Format(@"if exists(Select StartDate,EndDate,* from tblcompanymaster where '{0}'>=StartDate and '{0}'<=EndDate and CompanyCode='{1}' )
    //begin Select 100  end else begin select -100 end", MonthWisedate, Year);

    //        strResult = operation.ExecuteScalar4Command(checkRange);

    //        return strResult;
    //    }

    [WebMethod]
    public static string ValidateDate(string Date, string Year)
    {
        string strResult = "";
        OperationClass operation = new OperationClass();

        // Parse date (dd/MM/yyyy)
        DateTime checkDate = DateTime.ParseExact(
            Date,
            "dd/MM/yyyy",
            CultureInfo.InvariantCulture
        );

        if (string.IsNullOrEmpty(Year) || Year == "0")
        {
            Year = HttpContext.Current.Session["Year"].ToString();
        }

        string[] paramName =
        {
            "@CheckDate",
            "@CompanyCode"
        };

        object[] paramValue =
        {
            checkDate,
            Convert.ToInt32(Year)
        };

        DataTable dt = operation.Arvind_Returndt(
            "Sp_ValidateDateByAcademicYear",
            paramName,
            paramValue
        );

        if (dt.Rows.Count > 0)
        {
            strResult = dt.Rows[0]["Result"].ToString();
        }

        return strResult;
    }

}
