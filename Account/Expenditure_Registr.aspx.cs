using System;
using System.Collections;
using System.Collections.Generic;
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
using System.Globalization;
using System.IO;
using System.Text;

public partial class Account_Expenditure_Registr : System.Web.UI.Page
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
    public static List<BusinessEntities> GetFeeReceipt(string startdate, string enddate, string BankName, string Expenditure_Name, string Branch, string AccountNo)
    {
        OperationClass operation = new OperationClass();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        try
        {
            string condition = "", orderClause = "";
            DateTime datestart = new DateTime();
            DateTime dateend = new DateTime();
            string date2 = startdate + "-" + enddate;
            string dt = "";
            DataTable bankid = new DataTable();



            HttpContext.Current.Session["date"] = date2;
            if (startdate != "" && enddate == "")
            {

                datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                startdate = datestart.ToString("MM/dd/yyyy");

                condition = condition + " and  DATEDIFF(d,convert(varchar,a.createdon,101),'" + startdate + "')=0";

                orderClause = " order by a.created_on asc";
            }
            if (startdate != "" && enddate != "")
            {

                datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                startdate = datestart.ToString("MM/dd/yyyy");


                dateend = DateTime.ParseExact(enddate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                enddate = dateend.ToString("MM/dd/yyyy");

               // condition = condition + " and  DATEDIFF(d,convert(varchar,a.createdon,101),'" + startdate + "')<=0 and DATEDIFF(d,convert(varchar,a.createdon,101),'" + enddate + "')>=0";
          //      orderClause = " order by a.createdon asc";
            }
            #region Old
            //            if (Expenditure_Name == "0")
            //            {

            //dt = string.Format(@"select a.ID,Expenditure_type,Expenditure_Name,Expenditure_date,a.Amount,Discriptions,
            //case when Payement_Type=11 then 'CASH' when Payement_Type=21 then 'CHEQUE'     when Payement_Type=31 then 'TRANSFER' 
            //end Payement_Type,AccountNo as Account,VOUCHER_NO,CreatedOn
            //Who,cheque_no   as 'cheque_no',cheque_date,d.BankName as bank_name,branch_name,
            //datepart(year,convert(datetime, Expenditure_Date, 103)) as ranjeet,datepart(month,convert(datetime, Expenditure_Date, 103)) as ranjeet1 ,datepart(day,convert(datetime, Expenditure_Date, 103)) as ranjeet2 
            //from tblExpenditure_Entry a,tblExpenditureMaster b ,tbl_AccountBankAccount c,tbl_accountBankList d
            //where b.Expenditure_Code=a.Expenditure_type  
            //and a.bank_name='{2}' and branch_name='{4}' and Account='{5}' and  DATEDIFF(d,convert(varchar,a.createdon,101),'{0}')<=0  and DATEDIFF(d,convert(varchar,a.createdon,101),'{1}')>=0  
            //and a.Account=c.Id and a.bank_name=d.Id
            //union 
            //SELECT  distinct  a.Id,isnull(null,0) as Expenditure_type,null as  Expenditure_Name,CONVERT(varchar, a.TransactionDate,103) as TransactionDate,Amount,
            //[Description]  COLLATE DATABASE_DEFAULT as Description , case when a.TransactionType=1 then 'CASH' when a.TransactionType=2 then 'CHEQUE'when a.TransactionType=3 then 'TRANSFER' end TransactionType ,
            //AccountNo, null as VOUCHER_NO, a.CreatedOn, ChequeNo, ChequeDate, c.BankName,d.Branch,
            //datepart(year,TransactionDate) as ranjeet,datepart(month,TransactionDate) as ranjeet1 ,datepart(day,TransactionDate) as ranjeet2
            //FROM tbl_AccountTransaction a,tbl_AccountBankAccount b,tbl_accountBankList c,tbl_AccountBankMaster d where c.Id=b.BankId and b.Branch=d.Id
            //and AccountNo='{5}'and  d.Branch='{4}' and c.BankName='{2}' 
            //and DATEDIFF(d,convert(varchar (50),a.TransactionDate,101),'{0}')<=0 and DATEDIFF(d,convert(varchar (50),a.TransactionDate,101),'{1}')>=0  
            //and a.AccountId=b.Id and a.BranchId=b.Branch  and (a.TransactionType= 2 or a.TransactionType = 3)
            //union all
            //SELECT  distinct  a.Id ,isnull(null,0) as PettyCashType,null as  Expenditure_Name,Date  COLLATE DATABASE_DEFAULT as TransactionDate,Amount,
            //Description  as Description , PaymentMode as TransactionType  ,
            //a.AccountNumber, null as VOUCHER_NO, a.Created_On  as Created_On , ChequeNo, null as ChequeDate,a.BankName,a.Branch,
            //datepart(year,convert(datetime, Date, 103)) as ranjeet,datepart(month,convert(datetime, Date, 103)) as ranjeet1 ,datepart(day,convert(datetime, Date, 103)) as ranjeet2 
            //FROM tblLoanaaccountentry a where  a.AccountNumber='{5}'and  a.Branch='{4}' and a.BankName='{2}'
            //and DATEDIFF(d,convert(datetime,a.Date,103),'{0}')<=0 and DATEDIFF(d,convert(datetime,a.Date,103),'{1}')>=0 
            //union all
            //SELECT  distinct  a.Pay_ID ,isnull(null,0) as PettyCashType,b.Expenditure_Code as  Expenditure_Name,CONVERT(varchar, a.Cheque_Date,103) as TransactionDate,Cheque_Amount,
            //Particulars  as Description , case when a.Is_Cheque_Cash=4 then 'CASH' when a.Is_Cheque_Cash=3 then 'CHEQUE'when a.Is_Cheque_Cash=5 then 'TRANSFER' end TransactionType ,
            //a.AccountNo, null as VOUCHER_NO, a.Created_On  as Created_On , ChequeNo, null as ChequeDate,a.Bank_Name,a.Branch_Name,
            //datepart(year,convert(datetime, Cheque_Date, 103)) as ranjeet,datepart(month,convert(datetime, Cheque_Date, 103)) as ranjeet1 ,
            //datepart(day,convert(datetime, Cheque_Date, 103)) as ranjeet2 
            //FROM tblPaymentEntry a ,tblBillEntry b, tblExpenditureMaster c where  a.AccountNo='{5}' and a.Bank_Name='{2}' 
            //and DATEDIFF(d,convert(varchar (50),a.Cheque_Date,101),'{0}')<=0 and DATEDIFF(d,convert(varchar (50),a.Cheque_Date,101),'{1}')>=0 
            // and  a.Bill_EntryNo=b.Bill_Id and a.Bill_Invoice_No=b.Bill_Invoice_No
            //order by ranjeet,ranjeet1,ranjeet2 asc;", startdate, enddate, BankName, Expenditure_Name, Branch, AccountNo);
            //            }
            //            else
            //            {

            //               dt = string.Format(@"select a.ID,Expenditure_type,Expenditure_Name,Expenditure_date,a.Amount,Discriptions,
            //case when Payement_Type=11 then 'CASH' when Payement_Type=21 then 'CHEQUE'     when Payement_Type=31 then 'TRANSFER' 
            //end Payement_Type,AccountNo as Account,VOUCHER_NO,a.CreatedOn
            //Who,cheque_no  as 'cheque_no',cheque_date,d.BankName as bank_name,branch_name,
            //datepart(year,convert(datetime, Expenditure_Date, 103)) as ranjeet,datepart(month,convert(datetime, Expenditure_Date, 103))
            //as ranjeet1 ,datepart(day,convert(datetime, Expenditure_Date, 103)) as ranjeet2 
            //from tblExpenditure_Entry a,tblExpenditureMaster b ,tbl_AccountBankAccount c,tbl_accountBankList d
            //where b.Expenditure_Code=a.Expenditure_type  
            //and Expenditure_type='{3}' and a.bank_name='{2}' and branch_name='{4}' and Account='{5}'
            //and  DATEDIFF(d,convert(varchar,a.createdon,101),'{0}')<=0 
            //and DATEDIFF(d,convert(varchar,a.createdon,101),'{1}')>=0  
            //and a.Account=c.Id and a.bank_name=d.Id
            //union all 
            //SELECT  distinct  a.Id,isnull(null,0) as Expenditure_type,null as  Expenditure_Name,CONVERT(varchar, a.TransactionDate,103) as TransactionDate,Amount,
            //[Description]  COLLATE DATABASE_DEFAULT as Description , case when a.TransactionType=1 then 'CASH' when a.TransactionType=2 then 'CHEQUE'when a.TransactionType=3 then 'TRANSFER' end TransactionType ,
            //AccountNo, null as VOUCHER_NO, a.CreatedOn, ChequeNo, ChequeDate, c.BankName,d.Branch,
            //datepart(year,TransactionDate) as ranjeet,datepart(month,TransactionDate) as ranjeet1 ,datepart(day,TransactionDate) as ranjeet2
            //FROM tbl_AccountTransaction a,tbl_AccountBankAccount b,tbl_accountBankList c,tbl_AccountBankMaster d where c.Id=b.BankId and b.Branch=d.Id
            //and AccountNo='{5}'and  d.Branch='{4}' and c.BankName='{2}' 
            //and DATEDIFF(d,convert(varchar (50),a.TransactionDate,101),'{0}')<=0 and DATEDIFF(d,convert(varchar (50),a.TransactionDate,101),'{1}')>=0  
            //and a.AccountId=b.BankId and a.BranchId=b.Branch  and (a.TransactionType= 2 or a.TransactionType = 3) 
            //union all
            //SELECT  distinct  a.Pay_ID ,isnull(null,0) as PettyCashType,b.Expenditure_Code as  Expenditure_Name,CONVERT(varchar, a.Cheque_Date,103) as TransactionDate,Cheque_Amount,
            //Particulars  as Description , case when a.Is_Cheque_Cash=4 then 'CASH' when a.Is_Cheque_Cash=3 then 'CHEQUE'when a.Is_Cheque_Cash=5 then 'TRANSFER' end TransactionType ,
            //a.AccountNo, null as VOUCHER_NO, a.Created_On  as Created_On , ChequeNo, null as ChequeDate,a.Bank_Name,a.Branch_Name,
            //datepart(year,convert(datetime, Cheque_Date, 103)) as ranjeet,datepart(month,convert(datetime, Cheque_Date, 103)) as ranjeet1 ,
            //datepart(day,convert(datetime, Cheque_Date, 103)) as ranjeet2 
            //FROM tblPaymentEntry a ,tblBillEntry b, tblExpenditureMaster c where  a.AccountNo='{5}' and a.Bank_Name='{2}' 
            //and DATEDIFF(d,convert(varchar (50),a.Cheque_Date,101),'{0}')<=0 and DATEDIFF(d,convert(varchar (50),a.Cheque_Date,101),'{1}')>=0 
            //and a.Bill_EntryNo=b.Bill_Id and a.Bill_Invoice_No=b.Bill_Invoice_No
            //order by ranjeet,ranjeet1,ranjeet2 asc;", startdate, enddate, BankName, Expenditure_Name, Branch, AccountNo);

            //            }
            #endregion

            dt = string.Format(@"select a.ID,Expenditure_type,Expenditure_Name,Expenditure_date,a.Amount,Discriptions,
            case when Payement_Type=11 then 'CASH' when Payement_Type=21 then 'CHEQUE'     when Payement_Type=31 then 'TRANSFER' 
            end Payement_Type,AccountNo as Account,VOUCHER_NO,a.CreatedOn
            Who,cheque_no   as 'cheque_no',cheque_date,d.BankName as bank_name,branch_name,
            datepart(year,convert(datetime, Expenditure_Date, 103)) as ranjeet,datepart(month,convert(datetime, Expenditure_Date, 103)) as ranjeet1 ,datepart(day,convert(datetime, Expenditure_Date, 103)) as ranjeet2 
            from tblExpenditure_Entry a,tblExpenditureMaster b ,tbl_AccountBankAccount c,tbl_accountBankList d
            where b.Expenditure_Code=a.Expenditure_type  
            and a.bank_name='{2}' and branch_name='{4}' and a.AccountHolderName='{5}' and  DATEDIFF(d,convert(varchar,a.createdon,101),'{0}')<=0  and DATEDIFF(d,convert(varchar,a.createdon,101),'{1}')>=0  
            and a.Account=c.AccountNo and a.bank_name=d.Id and Expenditure_type=(case when '{3}'='0' then Expenditure_type else '{3}' end)
            union all
            SELECT  distinct  a.Id,isnull(null,0) as Expenditure_type,null as  Expenditure_Name,CONVERT(varchar, a.TransactionDate,103) as TransactionDate,Amount,
            [Description]  COLLATE DATABASE_DEFAULT as Description , case when a.TransactionType=1 then 'CASH' when a.TransactionType=2 then 'CHEQUE'when a.TransactionType=3 then 'TRANSFER' end TransactionType ,
            AccountNo, null as VOUCHER_NO, a.CreatedOn, ChequeNo, ChequeDate, c.BankName,d.Branch,
            datepart(year,TransactionDate) as ranjeet,datepart(month,TransactionDate) as ranjeet1 ,datepart(day,TransactionDate) as ranjeet2
            FROM tbl_AccountTransaction a,tbl_AccountBankAccount b,tbl_accountBankList c,tbl_AccountBankMaster d where c.Id=b.BankId and b.Branch=d.Branch
            and AccountId='{5}'and  d.Branch='{4}' and c.id='{2}' 
            and DATEDIFF(d,convert(varchar (50),a.TransactionDate,101),'{0}')<=0 and DATEDIFF(d,convert(varchar (50),a.TransactionDate,101),'{1}')>=0  
            and a.AccountId=b.AccountHolderName and a.BranchId=b.Branch  and (a.TransactionType= 2 or a.TransactionType = 3)
            union all
            SELECT  distinct  a.Id ,isnull(null,0) as PettyCashType,null as  Expenditure_Name,Date  COLLATE DATABASE_DEFAULT as TransactionDate,Amount,
            Description  as Description , PaymentMode as TransactionType  ,
            a.AccountNumber, null as VOUCHER_NO, a.Created_On  as Created_On , ChequeNo, null as ChequeDate,a.BankName,a.Branch,
            datepart(year,convert(datetime, Date, 103)) as ranjeet,datepart(month,convert(datetime, Date, 103)) as ranjeet1 ,datepart(day,convert(datetime, Date, 103)) as ranjeet2 
            FROM tblLoanaaccountentry a where  a.AccountNumber='{5}'and  a.Branch='{4}' and a.BankName='{2}'
            and DATEDIFF(d,convert(datetime,a.Date,103),'{0}')<=0 and DATEDIFF(d,convert(datetime,a.Date,103),'{1}')>=0 
            union all
            SELECT  distinct  a.Pay_ID ,isnull(null,0) as PettyCashType,b.Expenditure_Code as  Expenditure_Name,CONVERT(varchar, a.Cheque_Date,103) as TransactionDate,Cheque_Amount,
            Particulars  as Description , case when a.Is_Cheque_Cash=4 then 'CASH' when a.Is_Cheque_Cash=3 then 'CHEQUE'when a.Is_Cheque_Cash=5 then 'TRANSFER' end TransactionType ,
            a.AccountNo, null as VOUCHER_NO, a.Created_On  as Created_On , ChequeNo, null as ChequeDate,a.Bank_Name,a.Branch_Name,
            datepart(year,convert(datetime, Cheque_Date, 103)) as ranjeet,datepart(month,convert(datetime, Cheque_Date, 103)) as ranjeet1 ,
            datepart(day,convert(datetime, Cheque_Date, 103)) as ranjeet2 
            FROM tblPaymentEntry a ,tblBillEntry b, tblExpenditureMaster c where  a.AccountNo='{5}' and a.Bank_Name='{2}' 
            and DATEDIFF(d,convert(varchar (50),a.Cheque_Date,101),'{0}')<=0 and DATEDIFF(d,convert(varchar (50),a.Cheque_Date,101),'{1}')>=0 
             and  a.Bill_EntryNo=b.Bill_Id and a.Bill_Invoice_No=b.Bill_Invoice_No
            order by ranjeet,ranjeet1,ranjeet2 asc;", startdate, enddate, BankName, Expenditure_Name, Branch, AccountNo);
            DataTable dtadmission = operation.GetTable4Command(dt);

            if (dtadmission.Rows.Count > 0)
            {
                //save datatable for download
                HttpContext.Current.Session["dt"] = dtadmission;
                // operation.createhtml(dtadmission, "FeeReceiptRegister", "Installment Receipt Register");
                int cnt = 0;
                decimal GrandPaidFee = 0;
                foreach (DataRow row in dtadmission.Rows)
                {
                    cnt += 1;
                    BusinessEntities bussiness = new BusinessEntities();
                    bussiness.SrNo = cnt;
                    bussiness.CollgCode = Convert.ToString(row["ID"]);
                    bussiness.ID = Convert.ToInt32(row["Expenditure_type"]);
                    bussiness.Name = Convert.ToString(row["Expenditure_Name"]).ToLower();
                    bussiness.FatherName = Convert.ToString(row["Expenditure_date"]);
                    bussiness.SurName = Convert.ToString(row["Amount"]);
                    bussiness.GRNumber = Convert.ToString(row["Discriptions"]);
                    bussiness.FormNumber = Convert.ToString(row["Payement_Type"]).ToLower(); 
                    bussiness.CreatedDate = Convert.ToString(row["Who"]);
                    bussiness.ChequeDate = Convert.ToString(row["cheque_no"]);
                    bussiness.DueDate = Convert.ToString(row["cheque_date"]);
                    bussiness.BankName = Convert.ToString(row["bank_name"]);
                    bussiness.BranchName = Convert.ToString(row["Account"]);
                    bussiness.VoucherNo = Convert.ToString(row["VOUCHER_NO"]);

                    GrandPaidFee += Convert.ToDecimal(Convert.ToString(row["Amount"]) == "" ? "0.00" : row["Amount"]);
                    bussiness.TotalFee = GrandPaidFee;
                    ilist.Add(bussiness);
                    HttpContext.Current.Session["TotalAmount"] = GrandPaidFee;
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
    public static List<BusinessEntities> GetFeeReceiptOnBatchEnter(string startdate, string enddate, string student, string batchcode, string Feetype)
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
            //if (student != "")
            //{
            //    if (student.ToLower() != "yyy")
            //    {
            //        condition = condition + " and applicant_no=" + student.Trim();
            //    }
            //    orderClause = "  order by a.batch_id asc";

            //}
            if (batchcode != "")
            {
                if (batchcode.ToLower() != "yyy")
                {
                    //condition = condition + " and  rtrim(ltrim(lower(batchcode)))='" + batchcode.ToLower().Trim() + "'";
                    condition = condition + " and a.batch_ID in (select Batch_ID from tblbatchmaster_new where rtrim(ltrim(lower(BatchCode)))like '" + batchcode.ToLower().Trim() + "%' and Acadmic_Year=" + Convert.ToInt32(HttpContext.Current.Session["Year"]) + ")";
                }
                orderClause = " order by BatchCode asc";
            }
            if (Feetype != "")
            {
                Feetype = Feetype.Trim().ToLower() == "r" ? "2" : "3";
                condition = condition + " and  fee_type=" + Feetype;
                orderClause = "  order by a.batch_id asc";

            }

            // selectstatment = string.Format(@"select Emp_Id ,Name,convert(varchar,joint_date,103) joint_date ,b.Designation,Mobile_No from employee_master a,designation_master b where a.designation=b.id  {0}", condition);


            DataTable dtadmission = operation.GetTable4Command(
                    string.Format(@"select BatchCode,

Name +' '+
Father_Name+' '+ Surname as 'Name',
a.GR_Number GR,
isnull(a.Roll_Number,0) RN,
convert(varchar,Applicant_No) as 'Student Code',
Receipt_No 'Receipt No',
receipt_amount 'Paid Fees', convert(varchar,a.created_on,103) Date ,'{3}' 'Acadmic Year',0
Balance_fee
 from tblfeemaster a,tblbatchmaster_new b,tblstudentmaster c where a.batch_id = b.batch_id and a.Applicant_No=c.Student_Code and a.acadmic_year={0} {1} {2}", Convert.ToInt32(HttpContext.Current.Session["Year"]), condition, orderClause, Convert.ToString(HttpContext.Current.Session["acadmicyear"])));
            if (dtadmission.Rows.Count > 0)
            {
                //save datatable for download
                HttpContext.Current.Session["dt"] = dtadmission;
                // operation.createhtml(dtadmission, "FeeReceiptRegister", "Installment Receipt Register");
                int cnt = 0;
                decimal GrandPaidFee = 0;
                foreach (DataRow row in dtadmission.Rows)
                {
                    cnt += 1;
                    BusinessEntities bussiness = new BusinessEntities();
                    bussiness.SrNo = cnt;
                    bussiness.ReceiptNo = Convert.ToInt32(row["Receipt No"]);
                    bussiness.RollNumber = Convert.ToInt32(row["RN"]);
                    bussiness.StudentCode = Convert.ToString(row["Student Code"]);
                    bussiness.Name = Convert.ToString(row["Name"]);
                    bussiness.BatchCode = Convert.ToString(row["BatchCode"]);
                    bussiness.GRNumber = Convert.ToString(row["GR"]);
                    //bussiness.PaidFee = Convert.ToDecimal(row["Fee_Paid"]);

                    bussiness.PaidFee = Convert.ToDecimal(row["Paid Fees"]);
                    GrandPaidFee += Convert.ToDecimal(row["Paid Fees"]);
                    bussiness.GrandTotalPaidFee = GrandPaidFee;

                    bussiness.BalanceFee = Convert.ToDecimal(row["Balance_fee"]);
                    bussiness.Date = Convert.ToString(row["Date"]);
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
    public static List<BusinessEntities> GetFeeReceiptOnStudentEnter(string startdate, string enddate, string student, string batchcode, string Feetype)
    {
        OperationClass operation = new OperationClass();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        try
        {
            string condition = "", orderClause = "";

            if (student != "")
            {
                if (student.ToLower() != "yyy")
                {
                    condition = condition + " and applicant_no='" + student.Trim() + "'";
                }
                orderClause = "  order by a.batch_id asc";

            }
            if (Feetype != "")
            {
                Feetype = Feetype.Trim().ToLower() == "r" ? "2" : "3";
                condition = condition + " and  fee_type=" + Feetype;
                orderClause = "  order by a.batch_id asc";

            }
            DataTable dtadmission = operation.GetTable4Command(
                    string.Format(@"select BatchCode,Name +' '+ Father_Name+' '+ Surname as 'Name',a.GR_Number GR,isnull(a.Roll_Number,0) RN,
convert(varchar,Applicant_No) as 'Student Code',Receipt_No 'Receipt No',receipt_amount 'Paid Fees', convert(varchar,a.created_on,103) Date ,
'{3}' 'Acadmic Year',0 Balance_fee
 from tblfeemaster a,tblbatchmaster_new b,tblstudentmaster c where a.batch_id = b.batch_id and a.Applicant_No=c.Student_Code and a.acadmic_year={0} {1} {2}",
 Convert.ToInt32(HttpContext.Current.Session["Year"]), condition, orderClause, Convert.ToString(HttpContext.Current.Session["acadmicyear"])));
            if (dtadmission.Rows.Count > 0)
            {
                HttpContext.Current.Session["dt"] = dtadmission;
                // operation.createhtml(dtadmission, "FeeReceiptRegister", "Installment Receipt Register");
                int cnt = 0;
                decimal GrandPaidFee = 0;
                foreach (DataRow row in dtadmission.Rows)
                {
                    cnt += 1;
                    BusinessEntities bussiness = new BusinessEntities();
                    bussiness.SrNo = cnt;
                    bussiness.ReceiptNo = Convert.ToInt32(row["Receipt No"]);
                    bussiness.RollNumber = Convert.ToInt32(row["RN"]);
                    bussiness.StudentCode = Convert.ToString(row["Student Code"]);
                    bussiness.Name = Convert.ToString(row["Name"]);
                    bussiness.BatchCode = Convert.ToString(row["BatchCode"]);
                    bussiness.GRNumber = Convert.ToString(row["GR"]);
                    bussiness.PaidFee = Convert.ToDecimal(row["Paid Fees"]);
                    GrandPaidFee += Convert.ToDecimal(row["Paid Fees"]);
                    bussiness.GrandTotalPaidFee = GrandPaidFee;

                    bussiness.BalanceFee = Convert.ToDecimal(row["Balance_fee"]);
                    bussiness.Date = Convert.ToString(row["Date"]);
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
    public static void createhtml(string dtsb, string FileName, string HearderName)
    {
        try
        {
            OperationClass operation = new OperationClass();
            StringBuilder sb = new StringBuilder();
            sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            sb.Append("<font style='font-size:11.0pt; font-family:Calibri;'>");
            sb.Append("<BR><BR><BR>");
            sb.Append("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:11.0pt; font-family:Calibri; background:white; margin:0px auto;'> <TR>");
            string SchoolName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");
            string Address = operation.ExecuteScalar4Command("select upper(Address) from tblcompanymaster where Isselected=1");
            sb.Append("<div align='center' style='width:100%; font-size:21px; font-weight:bold; font-family:book-antiqua;'>" + SchoolName + "</div>");
            sb.Append("<div align='center' style='width:100%; font-size:15px; font-weight:bold; font-family:book-antiqua;'>" + Address + "</div>");
            sb.Append("<div align='center' style='width:100%;font-weight:bold; font-family:book-antiqua; color:red'><font size='3px'>" + HearderName + " : " + DateTime.Now.ToString("dd/MM/yyyy") + "</font></div>");
            sb.Append("<tr>");
            sb.Append(dtsb);
            sb.Append("</tr>");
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
    }


    [WebMethod]
    public static void createExcel(string dtsb, string FileName, string HearderName)
    {
        try
        {
            OperationClass operation = new OperationClass();
            StringBuilder sb = new StringBuilder();
            sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            sb.Append("<font style='font-size:11.0pt; font-family:Calibri;'>");
            sb.Append("<BR><BR><BR>");
            sb.Append("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:11.0pt; font-family:Calibri; background:white; margin:0px auto;'> <TR>");
            string SchoolName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");
            string Address = operation.ExecuteScalar4Command("select upper(Address) from tblcompanymaster where Isselected=1");
            sb.Append("<div align='center' style='width:100%; font-size:21px; font-weight:bold; font-family:book-antiqua;'>" + SchoolName + "</div>");
            sb.Append("<div align='center' style='width:100%; font-size:15px; font-weight:bold; font-family:book-antiqua;'>" + Address + "</div>");
            sb.Append("<div align='center' style='width:100%;font-weight:bold; font-family:book-antiqua; color:red'><font size='3px'>" + HearderName + " : " + DateTime.Now.ToString("dd/MM/yyyy") + "</font></div>");
            //sb.Append("<tr>");
            sb.Append(dtsb);
            //sb.Append("</tr>");
            sb.Append("</table>");
            sb.Append("</font></body></html>");

            // Save to file
            string folderPath = HttpContext.Current.Server.MapPath("../reportfiles/");
            string fullPath = Path.Combine(folderPath, FileName + ".xls");

            if (!Directory.Exists(folderPath))
                Directory.CreateDirectory(folderPath);

            File.WriteAllText(fullPath, sb.ToString(), Encoding.UTF8);
        }
        catch (Exception ex)
        {
            File.WriteAllText(HttpContext.Current.Server.MapPath("~/reportfiles/error_excel_log.txt"), ex.ToString());
            throw new Exception("Error while generating Excel file.");
        }
    }


    protected void ExportToWord(object sender, EventArgs e)
    {
        Response.Cache.SetCacheability(HttpCacheability.NoCache);
        HttpContext.Current.Request.Cookies.Clear();
        DataTable data1 = (DataTable)HttpContext.Current.Session["dt"];
           DataTable dtadmission = (DataTable)HttpContext.Current.Session["dt"];
            decimal total = (decimal)HttpContext.Current.Session["TotalAmount"];
        if (dtadmission.Rows.Count > 0)
        {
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
            string CollegeName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");
            //context.Response.Write("<div align='center'  style='width:100%;'><font size='7'>" + CollegeName + "</font></div>");
            //context.Response.Write("<div style='width:100%;'><span style='align:right;'><font size='5'>Batch Code:" + dt.Rows[0]["batchcode"] + "</font></span>&emsp;&emsp;&emsp;&emsp;<span><font size='5'>Class:" + dt.Rows[0]["class"] + "</font></span>&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;<span style='align:left;'><font size='5'>Division:" + dt.Rows[0]["divison"] + "</font></span></div>");


            context.Response.Write("<Td align='center'>");
            context.Response.Write("<span style='font-size:12pt; font-family:algerian; align='center'>ORISSA ENGINEERING COLLEGE</span><br/>");
            // context.Response.Write("<span style='font-size:16pt; font-family:Cooper Black; align='center'>NIGHT DEGREE COLLEGE</span>");
            //StringBuilder sb = new StringBuilder();
            context.Response.Write("<tr><td align='center'><span style='font-size:11.0pt; font-family:Calibri; div align='center'><br/>NABAJYOTI VIHAR, NIJIGARH KURKI, POST HARIRAJPUR, JATNI,BHUBANESHWAR, ODISHA 752050");
            //   context.Response.Write("<tr><td align='left'><b> Batch Code </b>" + Rows.Add(Convert.ToString(data1.Rows[i]["BatchCode"])+ "<br/>");
            context.Response.Write("&nbsp;&nbsp;&nbsp;TEL NO.: 06758 239 723</span><br/><br/></Td>");
            //context.Response.Write("<tr><td align='center'>&nbsp;&nbsp;&emsp;&emsp;&nbsp;&nbsp;&emsp;&emsp;<b> Batch Code </b>" + Convert.ToString(data1.Rows[0]["BatchCode"]) + "<br/>");
            context.Response.Write("</Td></Tr></TABLE>");
            context.Response.Write("</header>");



            //if (HttpContext.Current.Session["BatchFor"] != null)
            //{
            //    context.Response.Write("<tr style='border:0'><td colspan='26'style='border-right:0px;'>"); context.Response.Write("<div align='left' style='width:4  0%;'><font size='3px'><b>" + htEmpInformaiton["BatchFor"].ToString() + "</b><b> Div:" + htEmpInformaiton["div"].ToString() + "</b> &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<b>" + htEmpInformaiton["MONTH"].ToString() + "</b></font></div>");
            //}

            context.Response.Write("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; background:white;'> <TR>");

            int coulumncount = 0;
                  coulumncount = dtadmission.Columns.Count;
                for (int z = 0; z < coulumncount; z++)
                {

                    context.Response.Write("<Td>");

                    context.Response.Write("<B>");
                    context.Response.Write(dtadmission.Columns[z].ColumnName);
                    context.Response.Write("</B>");
                    context.Response.Write("</Td>");
                }
                context.Response.Write("</TR>");

                foreach (DataRow row in dtadmission.Rows)
                {

                    context.Response.Write("<TR>");
                    for (int i = 0; i <= coulumncount - 1; i++)
                    {
                        context.Response.Write("<Td>");
                        context.Response.Write(row[i].ToString());
                        context.Response.Write("</Td>");
                    }
                    context.Response.Write("</TR>");
                  
                }
                context.Response.Write("<tr><td></td><td></td><td></td><td>Total Amount=</td><td style='text-align:  center;border:1px solid black;padding-right: 17px;colspan: 5;'>" + total + "</td></tr>");
        
            context.Response.Write("</Table>");
            context.Response.Write("</font>");
            context.Response.Flush();
            context.Response.End();
        }
    }

    [WebMethod]
    public static string GetBankList1()
    {
        string strResult = string.Empty;
        OperationClass operation = new OperationClass();
        DataTable dt = new DataTable();

        string qry = string.Format(@"SELECT ID,Cash_Account FROM tblCashAccount ORDER BY Cash_Account;");
        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);

        return strResult;
    }

    [WebMethod]
    public static string GetBankList()
    {
        string strResult = string.Empty;
        string qry = string.Empty;
        System.Data.DataTable dtBanks = new System.Data.DataTable();
        OperationClass operation = new OperationClass();

        qry = string.Format(@"SELECT DISTINCT BankName, Id FROM TBL_ACCOUNTBANKLIST ORDER BY BankName;");
        dtBanks = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dtBanks);

        return strResult;
    }

    [WebMethod]
    public static string GetExpList(string AccountNumber)
    {
        string strResult = string.Empty;
        string qry = string.Empty;
        DataTable dtBanks = new DataTable();
        OperationClass operation = new OperationClass();

        qry = string.Format(@"select DISTINCT Expenditure_Code,Expenditure_Name from tblExpenditureMaster
where AccountHolder in (select AccountHolderName from tbl_accountbankaccount where Id='{0}')ORDER BY Expenditure_Name;", AccountNumber);

        dtBanks = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dtBanks);

        return strResult;
    }


    [WebMethod]
    public static string GetBranchList1(string BankId)
     {
        string strResult = string.Empty;
        string qry = string.Empty;
        System.Data.DataTable dt = new System.Data.DataTable();
        OperationClass operation = new OperationClass();
        //        qry = string.Format(@"SELECT a.Id,b.BankName  BankName, a.Branch Branch FROM tbl_AccountBankMaster a, TBL_ACCOUNTBANKLIST b 
        //WHERE a.BankName = '{0}' and a.BankName=b.id and Acadmic_year={1}", BankId, Convert.ToInt32(HttpContext.Current.Session["year"]));
        qry = string.Format(@"SELECT b.BankName  BankName, a.Branch Branch,a.id FROM tbl_AccountBankMaster a, TBL_ACCOUNTBANKLIST b 
WHERE a.id = '{0}' and a.BankName=b.BankName and Acadmic_year={1}  ;", BankId, Convert.ToInt32(HttpContext.Current.Session["year"]));
        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);
        return strResult;
    }
    [WebMethod]
    public static string GetAccountNumbers(string BankName, string Branch)
    {
        string strResult = string.Empty;
        string qry = string.Empty;
        System.Data.DataTable dt = new System.Data.DataTable();
        OperationClass operation = new OperationClass();
        //qry = string.Format(@" SELECT a.Id, a.AccountNo FROM tbl_AccountBankAccount a WHERE a.BankId = '{0}' AND a.Branch= '{1}'  and Acadamic_Year={2}  ", BankName, Branch, Convert.ToInt32(HttpContext.Current.Session["year"]));
        qry = string.Format(@"  SELECT a.Id, a.AccountNo FROM tbl_AccountBankAccount a, TBL_ACCOUNTBANKLIST b, tbl_AccountBankMaster c
WHERE a.BankId='{0}' AND a.Branch = '{1}' and c.BankName=b.BankName and
a.BankId=b.id and a.Branch=c.Branch and
 a.Acadamic_Year={2}  ", BankName, Branch, Convert.ToInt32(HttpContext.Current.Session["year"]));
        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);
        return strResult;
    }

}