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
using System.Threading;
using System.Globalization;
using System.Text;
using System.Xml.Linq;
using System.Text;
using System.IO;


public partial class BankDetails_BankMaster : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["UserName"] == null)
        {
            Response.Redirect("~/frmlogin.aspx", false);
            return;
        }
    }
    //methods for Bank
    [WebMethod]
    public static string SubmitBankDetails(List<string> BankDetails)
    {
        OperationClass operation = new OperationClass();
        string query = "", result = "";
        try
        {
            if (BankDetails[0] == "1")
            {
                query = string.Format(@"if not exists(select * from tblbankmaster where Bank_Name='{0}' and Branch='{1}' )
                                begin 
                                insert into tblbankmaster(Bank_name,branch,Address,CreatedBy,CreateOn, phoneno)
                                values('{0}','{1}','{2}',{3},getdate(),{5}) select 100 end
                                else begin select -100 end", BankDetails[1].ToUpper(), BankDetails[2].ToUpper(), BankDetails[3].ToUpper(), HttpContext.Current.Session["UserId"], Convert.ToInt32(HttpContext.Current.Session["Year"]), BankDetails[5].ToUpper());
            }
            else if (BankDetails[0] == "2")
            {
                query = string.Format(@"update tblbankmaster set Bank_name='{0}',branch='{1}',Address='{2}',modifiedby={3},modifiedon=getdate(),phoneno={6} where bank_id={4}  select 150",
                                BankDetails[1].ToUpper(), BankDetails[2].ToUpper(), BankDetails[3].ToUpper(), HttpContext.Current.Session["UserId"], BankDetails[4], Convert.ToInt32(HttpContext.Current.Session["Year"]), BankDetails[5].ToUpper());
            }
            result = operation.ExecuteScalar4Command(query);
        }
        catch (Exception fdg)
        {
        }
        return result;
    }
    [WebMethod]
    public static string SubmitCashDetails(List<string> CashDetails)
    {
        OperationClass operation = new OperationClass();
        string query = "", result = "";
        try
        {
            if (CashDetails[0] == "1")
            {
//                query = string.Format(@"if not exists(select * from TblCashNameType where TypeName='{0}' and Acadmic_Year={2})
//                                begin 
//                                insert into TblCashNameType(TypeName,Created_By,Created_On,Acadmic_Year)
//                                values('{0}',{1},getdate(),{2}) select 100 end
//                                else begin select -100 end", CashDetails[1].ToUpper(), HttpContext.Current.Session["UserId"], Convert.ToInt32(HttpContext.Current.Session["Year"]));

                query = string.Format(@"if not exists(select * from TblCashNameType where TypeName='{0}')
                                begin 
                                insert into TblCashNameType(TypeName,Created_By,Created_On)
                                values('{0}',{1},getdate()) select 100 end
                                else begin select -100 end", CashDetails[1].ToUpper(), HttpContext.Current.Session["UserId"], Convert.ToInt32(HttpContext.Current.Session["Year"]));
            
            
            
            }
            else if (CashDetails[0] == "2")
            {
                query = string.Format(@"update TblCashNameType set TypeName='{0}',modified_by={1},modified_on=getdate() where ID={2}  select 150",
                                CashDetails[1].ToUpper(), HttpContext.Current.Session["UserId"], CashDetails[2], Convert.ToInt32(HttpContext.Current.Session["Year"]));
            }
            result = operation.ExecuteScalar4Command(query);
        }
        catch (Exception fdg)
        {
            throw fdg;
        }
        return result;
    }
    [WebMethod]
    public static List<BusinessEntities> getExistingDetails(int bankid)
    {
        List<BusinessEntities> details = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();
        try
        {
            DataTable dt = operation.GetTable4Command(string.Format(@"select bank_id,bank_name,branch,address,phoneno from tblbankmaster where bank_id='" + bankid + "' and Acadmic_year='" + Convert.ToInt32(HttpContext.Current.Session["Year"]) + "'"));
            if (dt.Rows.Count != 0)
            {
                foreach (DataRow rows in dt.Rows)
                {
                    BusinessEntities list = new BusinessEntities();
                    list.ID = Convert.ToInt16(rows["bank_id"]);
                    list.BankName = Convert.ToString(rows["bank_name"]);
                    list.BranchName = Convert.ToString(rows["branch"]);
                    list.Address = Convert.ToString(rows["address"]);
                    list.ATD = Convert.ToString(rows["phoneno"]);
                    details.Add(list);

                }
            }
        }
        catch (Exception)
        {
            return null;

        }
        return details;
    }
    [WebMethod]
    public static List<BusinessEntities> getExistingCashDetails(int cashid)
    {
        List<BusinessEntities> details = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();
        try
        {
            DataTable dt = operation.GetTable4Command(string.Format(@"select ID,TypeName from TblCashNameType where ID='" + cashid  + Convert.ToInt32(HttpContext.Current.Session["Year"]) + "'"));
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                {
                    BusinessEntities list = new BusinessEntities();
                    list.ID = Convert.ToInt16(rows["ID"]);
                    list.BankName = Convert.ToString(rows["TypeName"]);
                    details.Add(list);
                }
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return details;
    }

    [WebMethod]
    public static List<BusinessEntities> getAllBankDetails()
    {
        List<BusinessEntities> details = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();
        try
        {
            DataTable dt = operation.GetTable4Command(string.Format(@"select bank_id,bank_name,Branch,address from tblbankmaster"));
            if (dt.Rows.Count != 0)
            {
                foreach (DataRow rows in dt.Rows)
                {
                    BusinessEntities list = new BusinessEntities();
                    list.ID = Convert.ToInt16(rows["bank_id"]);
                    list.BankName = Convert.ToString(rows["bank_name"]);
                    list.BranchName = Convert.ToString(rows["branch"]);
                    list.Address = Convert.ToString(rows["address"]);
                    details.Add(list);
                }
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return details;
    }

    [WebMethod]
    public static List<BusinessEntities> getAllCashDetails()
    {
        List<BusinessEntities> details = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();
        try
        {
            DataTable dt = operation.GetTable4Command(string.Format(@"select ID,TypeName from TblCashNameType"));
            if (dt.Rows.Count != 0)
            {
                foreach (DataRow rows in dt.Rows)
                {
                    BusinessEntities list = new BusinessEntities();
                    list.ID = Convert.ToInt16(rows["ID"]);
                    list.BankName = Convert.ToString(rows["TypeName"]);
                    details.Add(list);
                }
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return details;
    }
    //methods for account
    [WebMethod]
    public static string SubmitAccDetails(List<string> AccDetails)
    {
        OperationClass operation = new OperationClass();
        string query = "", result = "";
        try
        {
            DateTime date = new DateTime();
            if (AccDetails[7] != "null" && AccDetails[7] != "" && AccDetails[7] != "dd/MM/yyyy" && AccDetails[7] != null)
            {
                date = DateTime.ParseExact(AccDetails[7], "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                AccDetails[7] = date.ToString("MM/dd/yyyy");
            }
            else
            {
                AccDetails[7] = null;
            }
            if (AccDetails[0] == "1")
            {
                query = string.Format(@"if not exists(select * from tblAccountMaster where Bank_ID='{0}' and account_number='{1}' and ifsc_code='{3}')
                                begin 
                                insert into tblAccountMaster(Bank_id,Account_number,holdername,ifsc_code,Acc_type,opening_amount,opening_date,isActive,CreatedBy,CreatedOn,Email_id,Phone_no)
                                values({0},'{1}','{2}','{3}','{4}',{5},'{6}','{7}',{8},Getdate(),'{10}','{11}')select @@identity   end
                                else begin select -100 end
                                DECLARE @ID varchar(2);
                                set @ID=@@identity;

                                insert into tblTransactionDetails(account_id,trans_type,remark,amount,opening_balance,closing_balance,createdby,trans_date,createdon,trans_mode)
                                values(@ID,'deposit','Opening Balance',{5},{5},{5},{8},'{6}',Getdate(),'Cash',{9})
                                ", AccDetails[1], AccDetails[2], AccDetails[3], AccDetails[4], AccDetails[5], AccDetails[6], AccDetails[7], AccDetails[8],
                                 HttpContext.Current.Session["UserId"], Convert.ToInt32(HttpContext.Current.Session["Year"]), AccDetails[11], AccDetails[10]);

            }
            else if (AccDetails[0] == "2")
            {
                //query = string.Format(@"update tblAccountMaster set Bank_id='{0}',Account_number='{1}',holdername='{2}',ifsc_code='{3}',Acc_type='{4}',opening_amount={5},opening_date='{6}',isActive={7},modifiedby={8},modifiedon=getdate() where account_id={9} select 150",
                //                AccDetails[1], AccDetails[2], AccDetails[3], AccDetails[4], AccDetails[5], AccDetails[6], AccDetails[7], AccDetails[8] == "" ? "0" : AccDetails[8] == "null" ? "0" : AccDetails[8] == null ? "0" : AccDetails[8], AccDetails[0], HttpContext.Current.Session["UserId"]);
                query = string.Format(@"update tblAccountMaster set Bank_id='{0}',Account_number='{1}',holdername='{2}',ifsc_code='{3}',Acc_type='{4}',opening_amount={5},
opening_date='{6}',isActive={7},modifiedby='{9}',modifiedon=getdate() ,Phone_No={10}, Email_Id='{11}' where account_id={8} select -10",
                                                                     AccDetails[1], AccDetails[2], AccDetails[3], AccDetails[4], AccDetails[5], AccDetails[6], AccDetails[7], AccDetails[8] == "" ? "0" : AccDetails[8] == "null" ? "0" : AccDetails[8] == null ? "0" : AccDetails[8], AccDetails[9], HttpContext.Current.Session["UserId"], Convert.ToInt32(HttpContext.Current.Session["Year"]), AccDetails[11]);

            }
            result = operation.ExecuteScalar4Command(query);
        }
        catch (Exception d)
        {
        }
        return result;
    }
    [WebMethod]
    public static List<BusinessEntities> getExistingAccDetails(int accID)
    {

        List<BusinessEntities> details = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();
        try
        {
            DataTable dt = operation.GetTable4Command(string.Format(@"select account_id,a.bank_id,bank_name,account_number,holdername,ifsc_code,acc_type,convert(varchar,Opening_date,103)[Opening date],opening_amount,isActive 
,Email_Id,Phone_No,b.Branch
from tblAccountMaster a,tblbankmaster b where a.bank_id=b.bank_id"));
            if (dt.Rows.Count != 0)
            {
                foreach (DataRow rows in dt.Rows)
                {
                    BusinessEntities list = new BusinessEntities();
                    list.ID = Convert.ToInt32(rows["bank_id"]);
                    list.AccountId = Convert.ToInt32(rows["account_id"]);
                    list.Name = Convert.ToString(rows["holdername"]);
                    list.BatchCode1 = Convert.ToString(rows["bank_name"]);
                    list.AccountNo = Convert.ToString(rows["account_number"]);
                    list.IFSC = Convert.ToString(rows["ifsc_code"]);
                    list.AccountType = Convert.ToString(rows["acc_type"]);
                    list.Date = Convert.ToString(rows["Opening date"]);
                    list.Opening = Convert.ToDecimal(rows["opening_amount"]);
                    list.IsCencelled = Convert.ToBoolean(rows["isActive"]);
                    list.MotherMobile = Convert.ToString(rows["Phone_No"]);
                    list.Mother_Email_Address = Convert.ToString(rows["Email_Id"]);
                    list.Monday = Convert.ToString(rows["branch"]);
                    details.Add(list);

                }
            }
        }
        catch (Exception asa)
        {

            throw;
        }
        return details;


    }
    [WebMethod]
    public static List<BusinessEntities> getAllAccDetails()
    {

        List<BusinessEntities> details = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();
        try
        {
            DataTable dt = operation.GetTable4Command(string.Format(@"select a.account_id,b.bank_name,b.branch,a.account_number, upper(ifsc_code)ifsc_code,Convert(varchar,Opening_date,103) Opening_date,opening_amount  from tblAccountMaster a inner join  tblbankmaster b 
                                        on a.bank_id=b.bank_id"));
            if (dt.Rows.Count != 0)
            {
                foreach (DataRow rows in dt.Rows)
                {
                    BusinessEntities list = new BusinessEntities();
                    list.AccountId = Convert.ToInt32(rows["account_id"]);
                    list.BankName = Convert.ToString(rows["bank_name"]);
                    list.BranchName = Convert.ToString(rows["branch"]);
                    list.AccountNo = Convert.ToString(rows["account_number"]);
                    list.IFSC = Convert.ToString(rows["ifsc_code"]);
                    list.Date = Convert.ToString(rows["Opening_date"]);
                    list.Opening = Convert.ToDecimal(rows["opening_amount"]);
                    details.Add(list);
                }
            }
        }
        catch (Exception fg)
        {

            throw;
        }
        return details;


    }

    [WebMethod]
    public static int SubmitTransaction(List<string> TransDetails)
    {
        OperationClass operation = new OperationClass();
        string query, query1;
        int result = 0;
        decimal closing = 0, opening = 0;
        try
        {
            DateTime date = new DateTime();

            if (TransDetails[6] != "null" && TransDetails[6] != "" && TransDetails[6] != "dd/MM/yyyy" && TransDetails[6] != null)
            {
                date = DateTime.ParseExact(TransDetails[6], "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                TransDetails[6] = date.ToString("MM/dd/yyyy");
            }
            else
            {
                TransDetails[6] = null;
            }
            if (TransDetails[9] != "null" && TransDetails[9] != "" && TransDetails[9] != "dd/MM/yyyy" && TransDetails[9] != null)
            {
                date = DateTime.ParseExact(TransDetails[9], "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                TransDetails[9] = date.ToString("MM/dd/yyyy");
            }
            else
            {
                TransDetails[9] = null;
            }
            query1 = string.Format(@"select Closing_balance from tblTransactionDetails where trans_id=(select max(trans_id) from tblTransactionDetails where account_id={0})", TransDetails[0]);

            opening = Convert.ToDecimal(operation.ExecuteScalar4Command(query1));
            if (TransDetails[1].ToString() == "withdraw")
            {
                closing = opening - Convert.ToDecimal(TransDetails[4]);

            }
            else if (TransDetails[1].ToString() == "deposit")
            {
                closing = opening + Convert.ToDecimal(TransDetails[4]);

            }
            query = string.Format(@"insert into tblTransactionDetails(account_id,trans_type,trans_mode,remark,amount,cheque_no,cheque_date,bank_name,branch,opening_balance,closing_balance,createdby,createdon,trans_date,Batch)
                             values({0},'{1}','{2}','{3}',{4},{5},'{6}','{7}','{8}',{9},{10},{11},getdate(),'{12}','{14}')",
                             TransDetails[0], TransDetails[1], TransDetails[2], TransDetails[3], TransDetails[4], TransDetails[5] == "" ? "0" : TransDetails[5] == "null" ? "0" : TransDetails[5] == null ? "0" : TransDetails[5],
                             TransDetails[6], TransDetails[7], TransDetails[8], opening, closing, HttpContext.Current.Session["UserID"], TransDetails[9], Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToString(TransDetails[10]));
            result = operation.Insert4Command(query);
        }
        catch (Exception)
        {
        }
        return result;
    }

    [WebMethod]
    public static int SubmitCashTransaction(List<string> CashTransDetails)
    {
        OperationClass operation = new OperationClass();
        string query, query1;
        int result = 0;
        string vvv = "";
        decimal closing = 0, opening = 0, previouspaid = 0, balance = 0;
        try
        {
            DateTime date = new DateTime();

            if (CashTransDetails[3] != "null" && CashTransDetails[3] != "" && CashTransDetails[3] != "dd/MM/yyyy" && CashTransDetails[3] != null)
            {
                date = DateTime.ParseExact(CashTransDetails[3], "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                CashTransDetails[3] = date.ToString("MM/dd/yyyy");
            }
            else
            {
                CashTransDetails[3] = null;
            }
            DataTable dt = operation.GetTable4Command(string.Format(@"select Top 1 isnull(BalanceCashAmount,0) as PreviousPaid from tblCashTransaction where Created_By={0} order by ID desc", Convert.ToInt32(HttpContext.Current.Session["UserID"])));
            if (dt.Rows.Count > 0)
            {
                query1 = string.Format(@"select Top 1 isnull(BalanceCashAmount,0) as PreviousPaid from tblCashTransaction where Created_By={0} order by ID desc", Convert.ToInt32(HttpContext.Current.Session["UserID"]));
                opening = Convert.ToDecimal(operation.ExecuteScalar4Command(query1));
            }
            else
            {
                opening = 0;
            }
            if (CashTransDetails[0].ToString() == "withdraw")
            {
                closing = opening - Convert.ToDecimal(CashTransDetails[4]);
                if (Convert.ToInt32(CashTransDetails[4]) > Convert.ToInt32(dt.Rows[0]["PreviousPaid"]))
                {
                    result = 120;
                }
                else
                {
                    query = string.Format(@"insert into tblCashTransaction(TranscationType,CashToID,CashToName,CashAmount,PreviousCashPaidAmount,BalanceCashAmount,CashDescribtion,CashDate,Created_On,Created_By)
                             values('{0}',{1},'{2}',{3},{4},{5},'{6}','{7}',getdate(),{8})",
                                     CashTransDetails[0], CashTransDetails[1], CashTransDetails[2], CashTransDetails[4], previouspaid, closing,
                                     CashTransDetails[5], CashTransDetails[3], HttpContext.Current.Session["UserID"], Convert.ToInt32(HttpContext.Current.Session["Year"]));
                    result = operation.Insert4Command(query);
                }
            }
            else if (CashTransDetails[0].ToString() == "deposit")
            {
                closing = opening + Convert.ToDecimal(CashTransDetails[4]);
                query = string.Format(@"insert into tblCashTransaction(TranscationType,CashToID,CashToName,CashAmount,PreviousCashPaidAmount,BalanceCashAmount,CashDescribtion,CashDate,Created_On,Created_By)
                             values('{0}',{1},'{2}',{3},{4},{5},'{6}','{7}',getdate(),{8})",
                                     CashTransDetails[0], CashTransDetails[1], CashTransDetails[2], CashTransDetails[4], previouspaid, closing,
                                     CashTransDetails[5], CashTransDetails[3], HttpContext.Current.Session["UserID"], Convert.ToInt32(HttpContext.Current.Session["Year"]));
                result = operation.Insert4Command(query);
            }

        }
        catch (Exception ex)
        {
            throw ex;
        }
        return result;
    }

    [WebMethod]
    public static int CheckCashBalance()
    {
        OperationClass operation = new OperationClass();
        int result = 0;
        try
        {
            result = Convert.ToInt32(operation.ExecuteScalar4Command(string.Format(@"select Top 1 isnull(BalanceCashAmount,0) as PreviousPaid from tblCashTransaction where Created_By={0} order by ID desc", Convert.ToInt32(HttpContext.Current.Session["UserId"]))));
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return result;
    }
    [WebMethod]
    public static List<BusinessEntities> SubmitCollection(List<string> TransDetails)
    {
        List<BusinessEntities> details = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();
        DataSet ds = new DataSet();
        ds = new BankStatement();
        int cnt = 1;
        string query, query1;
        int result = 0;
        decimal closing = 0, opening = 0;
        try
        {
            string condition = "", condition1 = "", orderClause = "", conn = "", conn1 = "", account = "", batch = "";
            DateTime date = new DateTime();
            DateTime datestart = new DateTime();
            DateTime dateend = new DateTime();
            if (TransDetails[10] != "" && TransDetails[11] == "")
            {

                datestart = DateTime.ParseExact(TransDetails[10], "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                TransDetails[10] = datestart.ToString("MM/dd/yyyy");

                condition = condition + " and  DATEDIFF(d,convert(varchar,a.trans_date,101),'" + TransDetails[10] + "')=0";
                orderClause = " order by aconvert(varchar,a.trans_date,103) asc";
            }
            if (TransDetails[10] != "" && TransDetails[11] != "")
            {
                datestart = DateTime.ParseExact(TransDetails[10], "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                TransDetails[10] = datestart.ToString("MM/dd/yyyy");

                dateend = DateTime.ParseExact(TransDetails[11], "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                TransDetails[11] = dateend.ToString("MM/dd/yyyy");

                //conn = condition + " and  DATEDIFF(d,convert(varchar,a.trans_date,101),'" + TransDetails[10] + "')<=0 and DATEDIFF(d,convert(varchar,a.trans_date,101),'" + TransDetails[11] + "')>=0";
                conn = condition + " and  DATEDIFF(d,convert(varchar,a.CreatedOn,101),'" + TransDetails[10] + "')<=0 and DATEDIFF(d,convert(varchar,a.CreatedOn,101),'" + TransDetails[11] + "')>=0";
                conn1 = condition + " and  DATEDIFF(d,convert(varchar,a.created_on,101),'" + TransDetails[10] + "')<=0 and DATEDIFF(d,convert(varchar,a.created_on,101),'" + TransDetails[11] + "')>=0";
                orderClause = " order by CreatedOn";
            }

            if (TransDetails[6] != "null" && TransDetails[6] != "" && TransDetails[6] != "dd/MM/yyyy" && TransDetails[6] != null)
            {
                date = DateTime.ParseExact(TransDetails[6], "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                TransDetails[6] = date.ToString("MM/dd/yyyy");
            }
            else
            {
                TransDetails[6] = null;
            }
            if (TransDetails[9] != "null" && TransDetails[9] != "" && TransDetails[9] != "dd/MM/yyyy" && TransDetails[9] != null)
            {
                date = DateTime.ParseExact(TransDetails[9], "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                TransDetails[9] = date.ToString("MM/dd/yyyy");
            }
            else
            {
                TransDetails[9] = null;
            }
            if (TransDetails[12] != "" && TransDetails[12] != "0" && TransDetails[12] != "Select")
            {
                account = "and  a.account_id='" + TransDetails[12] + "'";
            }
            if (TransDetails[13] != "" && TransDetails[13] != "0" && TransDetails[13] != "Select" && TransDetails[13] != "1")
            {
                batch = "and a.batch='" + TransDetails[13] + "'";
            }

            DataTable dt = operation.GetTable4Command(string.Format(@"select  convert(varchar(12),a.trans_date,103) date,a.amount,a.trans_type,a.trans_mode,isnull((a.cheque_no),0) [cheque no],
b.bank_name,a.closing_balance,Account_number,a.batch,a.Amount as paid 
        from tblTransactionDetails a,tblbankmaster b,tblAccountMaster c 
        where a.account_id=b.bank_id and a.account_id=c.account_id {2}
        order by CreateOn", Convert.ToInt32(HttpContext.Current.Session["Year"]), TransDetails[0], conn, account, batch));
            HttpContext.Current.Session["dtaccount"] = dt;
            if (dt.Rows.Count > 0)
            {
                string newbatch = "";
                foreach (DataRow rows in dt.Rows)
                {
                    CultureInfo cultureInfo = Thread.CurrentThread.CurrentCulture;
                    TextInfo textInfo = cultureInfo.TextInfo;
                    BusinessEntities list = new BusinessEntities();
                    list.BankName = Convert.ToString(rows["bank_name"]);
                    list.ChequeNo = Convert.ToInt32(rows["cheque no"]);
                    list.TransType = Convert.ToString(rows["trans_type"]);
                    list.TransMode = Convert.ToString(rows["trans_mode"]);
                    list.ORAL = Convert.ToString(rows["amount"]);
                    list.Date = Convert.ToString(rows["date"]);
                    list.Occupation = Convert.ToString(rows["closing_balance"]);
                    list.AC = Convert.ToString(rows["Account_number"]);
                    if (Convert.ToString(rows["batch"]) == "")
                    {
                        newbatch = "OPENING BALANCE";
                    }
                    else
                    {
                        newbatch = Convert.ToString(rows["batch"]);
                    }
                    list.BatchCode = Convert.ToString(newbatch);
                    list.Amount = Convert.ToInt32(rows["paid"]);
                    details.Add(list);
                    //DataRow dr1 = ds.Tables["BankStatement"].NewRow();
                    //dr1["SrNo"] = cnt;
                    //dr1["Date"] = Convert.ToString(rows["date"]);
                    //dr1["Particular"] = "By" + " " + textInfo.ToTitleCase(Convert.ToString(rows["trans_mode"]));
                    //string Mode = Convert.ToString(rows["trans_type"]).ToLower();
                    //if (Mode == "deposit")
                    //{
                    //    dr1["Credit"] = Convert.ToDecimal(rows["amount"]);
                    //}
                    //else
                    //    dr1["Credit"] = "";

                    //string Mode1 = Convert.ToString(rows["trans_type"]).ToLower();
                    //if (Mode1 == "withdraw")
                    //{
                    //    dr1["Debit"] = Convert.ToDecimal(rows["amount"]); ;
                    //}
                    //else
                    //    dr1["Debit"] = "";
                    //dr1["Closing Amount"] = Convert.ToDecimal(rows["closing_balance"]);
                    //dr1["Bank Name"] = Convert.ToString(rows["bank_name"]);
                    //ds.Tables["BankStatement"].Rows.Add(dr1);
                    //cnt++;

                }
            }

        }
        catch (Exception ex)
        {
            throw ex;
        }
        return details;
    }
    [WebMethod]
    public static List<BusinessEntities> BindBankDetails(Int32 MenuID)
    {
        List<BusinessEntities> details = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();

        string query = "";
        if (MenuID == 3)
            query = string.Format(@"select distinct bank_id,bank_name from tblbankmaster where bank_id in (select distinct bank_id from tblAccountMaster)");
        else
            query = string.Format(@"select distinct bank_id,bank_name from tblbankmaster");

        DataTable dt = operation.GetTable4Command(query);
        if (dt.Rows.Count > 0)
        {

            foreach (DataRow rows in dt.Rows)
            {
                BusinessEntities list = new BusinessEntities();
                list.ID = Convert.ToInt16(rows["bank_ID"]);
                list.BankName = Convert.ToString(rows["bank_name"]).ToUpper();

                details.Add(list);
            }
        }
        return details;
    }
    [WebMethod]

    public static List<BusinessEntities> BindAccountDetails(int bankid)
    {
        List<BusinessEntities> details = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();

        string query = string.Format(@"select distinct a.account_id,a.account_number,b.branch from tblAccountMaster a inner join tblbankmaster b on a.bank_id=b.bank_id where a.bank_id='" + bankid + "' and a.isactive=1");

        DataTable dt = operation.GetTable4Command(query);
        if (dt.Rows.Count > 0)
        {
            foreach (DataRow rows in dt.Rows)
            {
                BusinessEntities list = new BusinessEntities();
                list.AccountNo = Convert.ToString(rows["account_number"]).ToUpper();
                list.BranchName = Convert.ToString(rows["branch"]).ToUpper();
                list.ID = Convert.ToInt32(rows["account_id"]);
                details.Add(list);
            }
        }
        return details;
    }
    [WebMethod]
    public static List<BusinessEntities> getBankBalance(string accno)
    {

        List<BusinessEntities> details = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();

        try
        {
            DataTable dt = operation.GetTable4Command(string.Format(@"select a.bank_name,a.branch,b.account_number,c.opening_balance,c.closing_balance from tblbankmaster a 
                                            inner join tblAccountMaster b on a.bank_id=b.bank_id
                                            inner join tblTransactionDetails c on b.account_id=c.account_id where c.trans_id=(select max(trans_id) from tblTransactionDetails )and c.account_id='" + accno + "'"));
            if (dt.Rows.Count != 0)
            {
                foreach (DataRow rows in dt.Rows)
                {
                    BusinessEntities list = new BusinessEntities();
                    list.BankName = Convert.ToString(rows["bank_name"]);
                    list.AccountNo = Convert.ToString(rows["account_number"]);
                    list.BranchName = Convert.ToString(rows["branch"]);
                    list.Opening = Convert.ToDecimal(rows["opening_balance"]);
                    list.Closing = Convert.ToDecimal(rows["closing_balance"]);
                    details.Add(list);

                }
            }
        }
        catch (Exception)
        {

            throw;
        }
        return details;


    }

    [WebMethod]
    public static List<BusinessEntities> getBankAccountBalance(string BankID)
    {
        List<BusinessEntities> details = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();
        try
        {
            //            string sql = string.Format(@"select a.bank_name,a.branch,b.account_number,c.opening_balance,c.closing_balance from tblbankmaster a 
            //                                            inner join tblAccountMaster b on a.bank_id=b.bank_id
            //                                            inner join tblTransactionDetails c on b.account_id=c.account_id 
            //where c.account_id in(select account_id from tblAccountMaster where bank_id={0}) and c.trans_type='DEPOSIT'", BankID);
            //            string sql = string.Format(@" select  convert(varchar(12),a.trans_date,103) date,account_number,a.Opening_Balance,a.amount,a.trans_type,a.trans_mode,isnull((a.cheque_no),0) [cheque no],
            //b.bank_name,b.branch,a.closing_balance , c.ifsc_code, c.acc_type from tblTransactionDetails a,tblbankmaster b, tblAccountmaster c where  a.account_id=c.account_id and 
            //b.Bank_ID=c.Bank_ID and  a.account_id=b.bank_id and c.Acadmic_Year=b.Acadmic_year and b.Acadmic_year=a.acadmic_year and b.bank_Id={1} and b.acadmic_year={0}", Convert.ToString(HttpContext.Current.Session["Year"]), BankID);

            //   string sql = string.Format(@" select(select distinct bank_name from tblbankmaster a, tblAccountMaster b where a.bank_id={0} and a.acadmic_year=b.Acadmic_Year and a.acadmic_year={1} and a.Bank_ID=b.Bank_ID)[BankName],
//(select distinct branch from tblbankmaster a, tblAccountMaster b where a.bank_id={0} and a.acadmic_year=b.Acadmic_Year and a.Bank_ID=b.Bank_ID and a.acadmic_year={1})[branch],
//(select distinct acc_type from tblbankmaster a, tblAccountMaster b where a.bank_id={0} and a.Bank_ID=b.Bank_ID and a.acadmic_year=b.Acadmic_Year and a.acadmic_year={1})[acc_type],
//(select distinct upper( ifsc_code)ifsc_code from tblbankmaster a, tblAccountMaster b where a.bank_id={0} and a.Bank_ID=b.Bank_ID and a.acadmic_year=b.Acadmic_Year and a.acadmic_year={1})[ifsc_code],
//(select distinct Account_number from tblbankmaster a, tblAccountMaster b where a.bank_id={0} and a.Bank_ID=b.Bank_ID and a.acadmic_year=b.Acadmic_Year and a.acadmic_year={1})[Account_number],
//(select  isnull(sum(amount),0) [credit] from tblTransactionDetails a, tblaccountmaster b
//where trans_type='deposit' and b.bank_id={0} and a.account_id=b.account_id and a.acadmic_year=b.Acadmic_Year and a.acadmic_year={1}) [credit],
//(select  DISTINCT sum(ISNULL(Opening_Balance,0)) [credit] from tblTransactionDetails a, tblaccountmaster b
//where trans_type='deposit' and b.bank_id={0} and a.account_id=b.account_id and a.acadmic_year=b.Acadmic_Year and a.acadmic_year={1}) [opening balance],
//(select isnull(sum(Amount),0) [last amount] from tblTransactionDetails a, tblaccountmaster b
//where trans_type='deposit' and b.bank_id={0} and a.account_id=b.account_id and a.acadmic_year=b.Acadmic_Year and a.acadmic_year={1})[last amount],
//(select isnull(amount,0) [debit] from tblTransactionDetails where trans_type='withdraw' and acadmic_year={1} and Account_ID={0})[Withdraw]", BankID, Convert.ToInt32(HttpContext.Current.Session["Year"]));

            string sql = string.Format(@" select(select distinct bank_name from tblbankmaster a, tblAccountMaster b where a.bank_id={0} and  a.Bank_ID=b.Bank_ID)[BankName],
(select distinct branch from tblbankmaster a, tblAccountMaster b where a.bank_id={0} })[branch],
(select distinct acc_type from tblbankmaster a, tblAccountMaster b where a.bank_id={0} and a.Bank_ID=b.Bank_ID )[acc_type],
(select distinct upper( ifsc_code)ifsc_code from tblbankmaster a, tblAccountMaster b where a.bank_id={0} and a.Bank_ID=b.Bank_ID )[ifsc_code],
(select distinct Account_number from tblbankmaster a, tblAccountMaster b where a.bank_id={0} and a.Bank_ID=b.Bank_ID )[Account_number],
(select  isnull(sum(amount),0) [credit] from tblTransactionDetails a, tblaccountmaster b
where trans_type='deposit' and b.bank_id={0} and a.account_id=b.account_id ) [credit],
(select  DISTINCT sum(ISNULL(Opening_Balance,0)) [credit] from tblTransactionDetails a, tblaccountmaster b
where trans_type='deposit' and b.bank_id={0} and a.account_id=b.account_id ) [opening balance],
(select isnull(sum(Amount),0) [last amount] from tblTransactionDetails a, tblaccountmaster b
where trans_type='deposit' and b.bank_id={0} and a.account_id=b.account_id )[last amount],
(select isnull(amount,0) [debit] from tblTransactionDetails where trans_type='withdraw')[Withdraw]", BankID, Convert.ToInt32(HttpContext.Current.Session["Year"]));
            
            DataTable dt = operation.GetTable4Command(sql);
            HttpContext.Current.Session["BankDetails"] = dt;
            if (dt.Rows.Count != 0)
            {
                foreach (DataRow rows in dt.Rows)
                {
                    BusinessEntities list = new BusinessEntities();
                    list.BankName = Convert.ToString(rows["BankName"]);
                    list.IFSC = Convert.ToString(rows["ifsc_code"]);
                    list.AccountType = Convert.ToString(rows["acc_type"]);
                    list.AccountNo = Convert.ToString(rows["Account_number"]);
                    list.BranchName = Convert.ToString(rows["branch"]);
                    list.Amount = Convert.ToDecimal(rows["credit"]);
                    // list.TransType = Convert.ToString(rows["trans_type"]);
                    list.Opening = Convert.ToDecimal(rows["opening balance"]);
                    list.Closing = Convert.ToDecimal(rows["last amount"]);
                    list.AdditionalFee = Convert.ToDecimal(Convert.ToString(rows["Withdraw"]) == "" ? "0" : Convert.ToString(rows["Withdraw"]));
                    details.Add(list);
                }
            }
        }
        catch (Exception)
        {
            throw;
        }
        return details;


    }

    [WebMethod]
    public static List<BusinessEntities> getBankAccountDetails(string BankID, string AccountID)
    {

        List<BusinessEntities> details = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();

        try
        {
            DataTable dt = operation.GetTable4Command(string.Format(@"select a.bank_name,a.branch,b.account_number,account_id 
from tblbankmaster a inner join tblAccountMaster b on a.bank_id=b.bank_id where b.bank_id={0} and account_id={1}", BankID, AccountID));
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                {
                    BusinessEntities list = new BusinessEntities();
                    list.ID = Convert.ToInt32(rows["account_id"]);
                    list.BankName = Convert.ToString(rows["bank_name"]);
                    list.AccountNo = Convert.ToString(rows["account_number"]);
                    list.BranchName = Convert.ToString(rows["branch"]);
                    details.Add(list);

                }
            }
        }
        catch (Exception df)
        {

            throw;
        }
        return details;


    }

    [WebMethod]
    public static string SubmitAccountLinkingDetails(List<string> ilist)
    {
        OperationClass operation = new OperationClass();
        string Result = "";
        try
        {
            string Query = "";
            for (int i = 1; i < 4; i++)
            {

                //Query = string.Format(@"if not exists(select * from tblAccountLinkingDetails where account_id={0} and lower(fee_type)=lower('{1}') and Batch_Id='{3}') begin insert into tblAccountLinkingDetails(Account_ID,Fee_type,Created_by,Batch_Id,acadmic_year) values({0},upper('{1}'),{2},{3},{4}) select @@identity end else begin select -2 end", ilist[0], ilist[i], Convert.ToInt32(HttpContext.Current.Session["UserID"]), i, Convert.ToInt32(HttpContext.Current.Session["Year"]));
                Query = string.Format(@"if not exists(select * from tblAccountLinkingDetails where account_id={0} and lower(fee_type)=lower('{1}') and Batch_Id='{3}') 
begin insert into tblAccountLinkingDetails(Account_ID,Fee_type,Created_by,Batch_Id,acadmic_year) values({0},upper('{1}'),{2},{3},{4}) select @@identity end else begin select 2 end", ilist[0], ilist[i], Convert.ToInt32(HttpContext.Current.Session["UserID"]), i, Convert.ToInt32(HttpContext.Current.Session["Year"]));
                Result = operation.ExecuteScalar4Command(Query);
            }
        }
        catch (Exception df)
        {
            return "-1";
        }
        return Result;
    }

    [WebMethod]
    public static List<BusinessEntities> getBankAccountLinkDetails(string BankID, string AccountID)
    {

        List<BusinessEntities> details = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();

        try
        {
            DataTable dt = operation.GetTable4Command(string.Format(@"select distinct a.bank_name,a.branch,b.account_number,b.account_id from tblbankmaster a inner join tblAccountMaster b on a.bank_id=b.bank_id inner join tblAccountLinkingDetails c on c.account_id=b.account_id where b.bank_id={0} and c.account_id={1}", BankID, AccountID));
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                {
                    DataTable dtdetails = operation.GetTable4Command(string.Format(@"select distinct fee_type,batch_id,id
 from tblAccountLinkingDetails where Account_Id={0} and acadmic_year={1} order by id asc", Convert.ToInt32(rows["account_id"]), Convert.ToInt32(HttpContext.Current.Session["Year"])));
                    if (dtdetails.Rows.Count > 0)
                    {
                        string[,] array = new string[(dtdetails.Rows.Count / 3), 3];
                        int x = 0;
                        for (int y = 0; y < (dtdetails.Rows.Count / 3); y++)
                        {
                            BusinessEntities list = new BusinessEntities();
                            list.ID = Convert.ToInt32(rows["account_id"]);
                            list.BankName = Convert.ToString(rows["bank_name"]);
                            list.AccountNo = Convert.ToString(rows["account_number"]);
                            list.BranchName = Convert.ToString(rows["branch"]);

                            for (int z = 0; z < 3; z++)
                            {
                                switch (Convert.ToString(dtdetails.Rows[z + x]["batch_id"]))
                                {
                                    case "1":
                                        list.Remark1 = Convert.ToString(dtdetails.Rows[z + x]["fee_type"]);
                                        break;
                                    case "2":
                                        list.Remark2 = Convert.ToString(dtdetails.Rows[z + x]["fee_type"]);
                                        break;
                                    case "3":
                                        list.Remark3 = Convert.ToString(dtdetails.Rows[z + x]["fee_type"]);
                                        break;
                                }
                            }
                            x = x + 3;
                            details.Add(list);
                        }
                    }
                }
            }
        }
        catch (Exception df)
        {

            throw;
        }
        return details;


    }

    [WebMethod]
    public static List<BusinessEntities> bindYear()
    {
        List<BusinessEntities> details = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();

        DataTable dt = operation.GetTable4Command(string.Format(@"select companycode from tblcompanymaster"));

        if (dt.Rows.Count > 0)
        {
            foreach (DataRow rows in dt.Rows)
            {
                BusinessEntities list = new BusinessEntities();
                list.Acadmicyear = Convert.ToString(rows["acadmicyear"]).ToUpper();
                list.ID = Convert.ToInt32(rows["companycode"]);
                details.Add(list);
            }
        }
        return details;
    }

    [WebMethod]
    public static List<BusinessEntities> getTransDetails(int accno, string Year)
    {

        List<BusinessEntities> details = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();
        string remark = "";
        try
        {
            DataTable dt = operation.GetTable4Command(string.Format(
            @"select  convert(varchar(12),a.trans_date,103) date,a.amount,a.trans_type,a.trans_mode,isnull((a.cheque_no),0) [cheque no],b.bank_name,a.closing_balance,Upper(batch) Remark 
            from tblTransactionDetails a,tblbankmaster b where a.account_id=b.bank_id and account_id={1} order by CreateOn", Year, accno));
            DataSet ds = new DataSet();
            ds = new BankStatement();
            int cnt = 1;
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                {
                    CultureInfo cultureInfo = Thread.CurrentThread.CurrentCulture;
                    TextInfo textInfo = cultureInfo.TextInfo;
                    BusinessEntities list = new BusinessEntities();
                    list.BankName = Convert.ToString(rows["bank_name"]);
                    list.ChequeNo = Convert.ToInt32(rows["cheque no"]);
                    list.TransType = Convert.ToString(rows["trans_type"]);
                    list.TransMode = Convert.ToString(rows["trans_mode"]);
                    list.ORAL = Convert.ToString(rows["amount"]);
                    list.Date = Convert.ToString(rows["date"]);
                    list.Occupation = Convert.ToString(rows["closing_balance"]);
                    if (Convert.ToString(rows["Remark"]) != "")
                    {
                        remark = Convert.ToString(rows["Remark"]);
                    }
                    else
                    {
                        remark = "OPENING BALANCE";
                    }
                    list.Remark1 = Convert.ToString(remark);
                    details.Add(list);
                    DataRow dr1 = ds.Tables["BankStatement"].NewRow();
                    dr1["SrNo"] = cnt;
                    dr1["Date"] = Convert.ToString(rows["date"]);
                    dr1["Remark"] = Convert.ToString(remark);
                    dr1["Particular"] = "By" + " " + textInfo.ToTitleCase(Convert.ToString(rows["trans_mode"]));
                    string Mode = Convert.ToString(rows["trans_type"]).ToLower();
                    if (Mode == "deposit")
                    {
                        dr1["Credit"] = Convert.ToDecimal(rows["amount"]);
                    }
                    else
                        dr1["Credit"] = "";

                    string Mode1 = Convert.ToString(rows["trans_type"]).ToLower();
                    if (Mode1 == "withdraw")
                    {
                        dr1["Debit"] = Convert.ToDecimal(rows["amount"]); ;
                    }
                    else
                        dr1["Debit"] = "";
                    dr1["Closing Amount"] = Convert.ToDecimal(rows["closing_balance"]);
                    dr1["Bank Name"] = Convert.ToString(rows["bank_name"]);
                    ds.Tables["BankStatement"].Rows.Add(dr1);
                    cnt++;

                }
            }
            HttpContext.Current.Session["Statement"] = dt;
        }
        catch (Exception df)
        {

            throw;
        }
        return details;
    }

    [WebMethod]
    public static List<BusinessEntities> getCashTransDetails(string Year, string CashType, string CashTypeName)
    {
        List<BusinessEntities> cashdetails = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();
        DataTable newdt1 = new DataTable();
        DataTable newdt2 = new DataTable();
        DataTable dt = new DataTable();
        string remark = "";
        try
        {
            if (Convert.ToString(CashType) == "1" && Convert.ToString(CashTypeName) == "YYY")
            {
                dt = operation.GetTable4Command(string.Format(
                               @"select CONVERT(varchar,CashDate,103) as Date,CashToName,case
when CashDescribtion!='' or CashDescribtion!=null then upper(CashDescribtion) 
when CashDescribtion='' or CashDescribtion=null then '-' 
End
'CashDescribtion',upper(TranscationType) as TranscationType,CashAmount,BalanceCashAmount from tblCashTransaction 
where  Created_By={2} order by Created_On", CashType, Year, Convert.ToInt32(HttpContext.Current.Session["UserId"])));
            }
            else
            {
                dt = operation.GetTable4Command(string.Format(
               @"select CONVERT(varchar,CashDate,103) as Date,CashToName,case
when CashDescribtion!='' or CashDescribtion!=null then upper(CashDescribtion) 
when CashDescribtion='' or CashDescribtion=null then '-' 
End
'CashDescribtion',upper(TranscationType) as TranscationType,CashAmount,BalanceCashAmount from tblCashTransaction 
where CashToID={0} and Created_By={2} order by Created_On", CashType, Year, Convert.ToInt32(HttpContext.Current.Session["UserId"])));
            }
            int cnt = 1;
            if (dt.Rows.Count > 0)
            {
                newdt1.Columns.AddRange(new DataColumn[] {
            new DataColumn("Sr No."),new DataColumn("Date"),new DataColumn("Description"),new DataColumn("Debit"),new DataColumn("Credit"),new DataColumn("Balance"),new DataColumn("CashToName"),
            });
                foreach (DataRow rows in dt.Rows)
                {
                    DataRow row = newdt1.NewRow();
                    row[0] = cnt;
                    row[1] = Convert.ToString(rows["Date"]);
                    row[2] = Convert.ToString(rows["CashDescribtion"]);
                    if (Convert.ToString(rows["TranscationType"]) == "DEPOSIT")
                    {
                        row[3] = Convert.ToString(rows["CashAmount"]);
                    }
                    else
                    {
                        row[3] = Convert.ToString(0.00);
                    }
                    if (Convert.ToString(rows["TranscationType"]) == "WITHDRAW")
                    {
                        row[4] = Convert.ToString(rows["CashAmount"]);
                    }
                    else
                    {
                        row[4] = Convert.ToString(0.00);
                    }
                    row[5] = Convert.ToString(rows["BalanceCashAmount"]);
                    row[6] = Convert.ToString(rows["CashToName"]);
                    newdt1.Rows.Add(row);
                    newdt2 = newdt1;
                    cnt++;
                }
                if (newdt2.Rows.Count > 0)
                {
                    foreach (DataRow dr in newdt2.Rows)
                    {
                        BusinessEntities buss = new BusinessEntities();
                        buss.ID = Convert.ToInt32(dr["Sr No."]);
                        buss.Date = Convert.ToString(dr["Date"]);
                        buss.Destination = Convert.ToString(dr["Description"]);
                        buss.NewAmount = Convert.ToInt32(dr["Debit"]);
                        buss.Amount = Convert.ToInt32(dr["Credit"]);
                        buss.balanceamount = Convert.ToInt32(dr["Balance"]);
                        buss.AccountType = Convert.ToString(dr["CashToName"]);
                        cashdetails.Add(buss);
                    }
                }
            }
            HttpContext.Current.Session["CashStatement"] = newdt2;
        }
        catch (Exception df)
        {
            throw df;
        }
        return cashdetails;
    }

    [WebMethod]
    public static Int32 FunctionDelete(string BankID, string AccountID)
    {
        OperationClass opration = new OperationClass();
        try
        {
            string sql = string.Format("delete from tblAccountLinkingDetails where Account_Id={0} and acadmic_year={1}", Convert.ToInt32(AccountID), Convert.ToInt32(HttpContext.Current.Session["Year"]));
            return (opration.Insert4Command(sql));
        }
        catch (Exception) { return -1; }
    }

    [WebMethod]
    public static List<BusinessEntities> GetExistingBranchDetails(string ID)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            string sql = string.Format("select distinct Branch from tblbankmaster where Bank_ID={0} and Acadmic_Year={1}", ID, Convert.ToInt32(HttpContext.Current.Session["year"]));
            DataTable dt = opration.GetTable4Command(sql);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();
                    bussiness.BranchName = Convert.ToString(row["Branch"]);

                    ilist.Add(bussiness);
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
    public static string ViewFile()
    {
        OperationClass operation = new OperationClass();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        try
        {
            DataTable dtadmission = (DataTable)(HttpContext.Current.Session["BankDetails"]);
            if (dtadmission.Rows.Count > 0)
                CreatebankdetailsinHTML(dtadmission, "BankDetails", "Bank Details");
            // operation.createhtml(dtadmission, "AttendanceRegister", "Attendance Register", 0);
            //operation.creatExcel(dtadmission, "AttendanceRegister", "Attendance Register", 0);
        }
        catch (Exception)
        {
            return null;
        }
        return "success";
    }

    public static string MakeImageSrcData(string filename)
    {
        FileStream fs = new FileStream(filename, FileMode.Open, FileAccess.Read);
        byte[] filebytes = new byte[fs.Length];
        fs.Read(filebytes, 0, Convert.ToInt32(fs.Length));
        return "data:image/png;base64," +
          Convert.ToBase64String(filebytes, Base64FormattingOptions.None);
    }

    public static string CreatebankdetailsinHTML(DataTable dt, string FileName, string HeaderName)
    {
        DataTable dts = (DataTable)HttpContext.Current.Session["BankDetails"];
        StringBuilder sb = new StringBuilder();
        DataTable dtsc = new DataTable();
        OperationClass operation = new OperationClass();
        try
        {

            int m = 19;
            sb.Append("<!doctype html");
            sb.Append("<html>");
            sb.Append("<head>");
            sb.Append("<style type='text/css'>  .outertabletoptd  { text-align: left; border: solid 1px; border-color:#000000; border-left:0; } ");
            sb.Append(" .signborder { border:solid 1px;  border-bottom:0; border-right:0;}");
            sb.Append(" .signzeroleftborder { border:solid 1px; text-align: left; border-bottom:0; border-right:0; border-left:0;}");
            sb.Append(" .rightborder  { border-right:solid 1px; text-align: left; }");
            sb.Append(" .righttopborder  { border-top:solid 1px; border-right:solid 1px; text-align: left; }");
            sb.Append(" .zerorightborder  { border:solid 1px; border-right:0; border-left:0; text-align: left; }");
            sb.Append(" .startborder  { border-top:solid 1px; border-right:0; text-align: center; border-left:0 }");
            sb.Append(" .topborder  { border-top:solid 1px; text-align: left; }");
            sb.Append(" .bottomborder  { border-bottom:solid 1px; text-align: left; }");
            sb.Append(" .leftborder  { border-left:solid 1px; text-align: left; }");
            sb.Append(" .rightzerobottomleftborder { border-right:solid 1px; border-left:solid 1px; border-top:0;  text-align: left; }");
            //sb.Append(" div { border-top: solid 1px; border-bottom: solid 1px;}");
            sb.Append(" .leftbottomborder { border-bottom: solid 1px; border-left: solid 1px;}");
            sb.Append(" td { text-align: left; }");
            sb.Append("</style>");
            sb.Append("</head>");
            string str = string.Format("Select Orgname, trust, address from tblorgmaster");
            dtsc = operation.GetTable4Command(str);
            sb.Append("<table cellpadding='3' cellspacing='0' style='width:100%;'>");
            sb.Append("<tr><td rowspan='3' class='leftbottomborder topborder' style='text-align:right;'><img style='width:85px; margin:0px; height:60px;' src=\"" + MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/Picture3.png")) + "\"/></td>");
            sb.Append("<td  class='rightborder topborder' style='text-align:center; fant-family:Algerian; font-weight:bold; font-size:12px;'>" + Convert.ToString(dtsc.Rows[0]["trust"]) + "'S</td></tr>");
            sb.Append("<tr><td  class='rightborder' style='text-align:center; font-family:cooper black; font-size:21px; color:maroon;'>" + Convert.ToString(dtsc.Rows[0]["Orgname"]) + "</td></tr>");
            sb.Append("<tr><td  class='rightborder bottomborder' style='text-align:center; font-family:verdana; font-weight:bold; font-size:12px;'>" + Convert.ToString(dtsc.Rows[0]["address"]) + "</td></tr>");
            sb.Append("<tr><td  class='leftbottomborder rightborder' colspan='2' style='text-align:center; font-size:12px font-family:verdana;'>" + HeaderName + "</td></tr>");
            sb.Append("</table>");
            sb.Append("<table cellpadding='3' cellspacing='0' style='width:100%;'>");
            sb.Append(@"<tr><td class='leftbottomborder'>Sr No.</td><td class='leftbottomborder'>Bank Name</td><td class='leftbottomborder'>Branch</td>
<td  class='leftbottomborder'>Account Type</td><td  class='leftbottomborder'>Account No</td> <td  class='leftbottomborder'>IFSC Code</td><td  class='leftbottomborder'>Openning Amount</td>
<td  class='leftbottomborder'>Credit</td> <td  class='leftbottomborder'>Debit</td><td  class='rightborder leftbottomborder'>Closing Amount</td></tr>");
            int cnt = 1;
            for (int i = 0; i < dts.Rows.Count; i++)
            {
                if (dts.Rows[0]["Withdraw"] == DBNull.Value)
                {
                    dt.Rows[0]["Withdraw"] = "0";
                }
                sb.Append("<tr>");
                sb.Append("<td class='leftbottomborder'>" + cnt + "</td>");
                sb.Append("<td class='leftbottomborder'>" + Convert.ToString(dts.Rows[i]["BankName"]) + "</td>");
                sb.Append("<td class='leftbottomborder'>" + Convert.ToString(dts.Rows[i]["branch"]) + "</td>");
                sb.Append("<td class='leftbottomborder'>" + Convert.ToString(dts.Rows[i]["acc_type"]) + "</td>");
                sb.Append("<td class='leftbottomborder'>" + Convert.ToString(dts.Rows[i]["Account_number"]) + "</td>");
                sb.Append("<td class='leftbottomborder'>" + Convert.ToString(dts.Rows[i]["ifsc_code"]) + "</td>");
                sb.Append("<td class='leftbottomborder'>" + Convert.ToDecimal(dts.Rows[i]["opening balance"]) + "</td>");
                sb.Append("<td class='leftbottomborder'>" + Convert.ToDecimal(dts.Rows[i]["credit"]) + "</td>");
                sb.Append("<td class='leftbottomborder'>" + Convert.ToDecimal(dts.Rows[i]["Withdraw"]) + "</td>");
                sb.Append("<td class='leftbottomborder rightborder'>" + Convert.ToDecimal(Convert.ToDecimal(dts.Rows[i]["last amount"]) - Convert.ToDecimal(dts.Rows[i]["Withdraw"])) + "</td>");

                sb.Append("</tr>");
                if (m == i)
                {
                    sb.Append("</table><div style='page-break-after:always;'></div>");
                    sb.Append("<table cellpadding='3' cellspacing='0' style='width:100%;'>");
                    sb.Append("<tr><td rowspan='3' class='leftbottomborder topborder' style='text-align:right;'><img style='width:85px; margin:0px; height:60px;' src=\"" + MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/Picture3.png")) + "\"/></td>");
                    sb.Append("<td  class='rightborder topborder' style='text-align:center; fant-family:Algerian; font-weight:bold; font-size:12px;'>" + Convert.ToString(dtsc.Rows[0]["trust"]) + "'S</td></tr>");
                    sb.Append("<tr><td  class='rightborder' style='text-align:center; font-family:cooper black; font-size:21px; color:maroon;'>" + Convert.ToString(dtsc.Rows[0]["Orgname"]) + "</td></tr>");
                    sb.Append("<tr><td  class='rightborder bottomborder' style='text-align:center; font-family:verdana; font-weight:bold; font-size:12px;'>" + Convert.ToString(dtsc.Rows[0]["address"]) + "</td></tr>");
                    sb.Append("<tr><td  class='leftbottomborder rightborder' colspan='2' style='text-align:center; font-size:12px font-family:verdana;'>" + HeaderName + "</td></tr>");
                    sb.Append("</table>");
                    sb.Append("<table cellpadding='3' cellspacing='0' style='width:100%;'>");
                    sb.Append(@"<tr><td class='leftbottomborder'>Sr No.</td><td class='leftbottomborder'>Bank Name</td><td class='leftbottomborder'>Branch</td>
<td  class='leftbottomborder'>Account No</td><td  class='leftbottomborder'>Account Type</td> <td  class='leftbottomborder'>IFSC Code</td><td  class='rightborder leftbottomborder'>Openning Amount</td>
<td  class='rightborder leftbottomborder'>Credit</td> <td  class='rightborder leftbottomborder'>Debit</td><td  class='rightborder leftbottomborder'>Closing Amount</td></tr>");
                    m += 20;
                    cnt++;
                }
            }
            sb.Append("</table>");
            sb.Append("</html>");
            StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + FileName + ".html");
            //  StreamWriter sw1 = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + FileName + ".xls");
            sw.WriteLine(sb);
            sw.Close();
            //sw1.WriteLine(sb);
            //sw1.Close();
            sb = null;

        }
        catch (Exception rf)
        {
            throw rf;
        }
        return FileName + ".html";
    }
    [WebMethod]
    public static string CreatebankstatementdetailsinHTML()
    {
        DataTable dts = (DataTable)HttpContext.Current.Session["Statement"];
        string FileName = "Statement";
        string HeaderName = "Bank Statement";
        string emptyvalue = "";
        string empvalue = "";
        StringBuilder sb = new StringBuilder();
        DataTable dtsc = new DataTable();
        DataSet ds = new DataSet();
        ds = new BankStatement();
        int cnt = 1;

        OperationClass operation = new OperationClass();
        try
        {
            sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            sb.Append("<font style='font-size:10.0pt; font-family:Calibri;'>");
            sb.Append("<BR><BR><BR>");
            //sb.Append("<center><Table border='1' bgColor='#ffffff' borderColor='#00000' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; background:white; width:80%'> <TR style='border:1px solid black;'>");

            foreach (DataRow rows in dts.Rows)
            {
                CultureInfo cultureInfo = Thread.CurrentThread.CurrentCulture;
                TextInfo textInfo = cultureInfo.TextInfo;
                DataRow dr1 = ds.Tables["BankStatement"].NewRow();
                dr1["SrNo"] = cnt;
                dr1["Date"] = Convert.ToString(rows["date"]);
                dr1["Remark"] = Convert.ToString(rows["Remark"]);
                dr1["Particular"] = "By" + " " + textInfo.ToTitleCase(Convert.ToString(rows["trans_mode"]));
                string Mode = Convert.ToString(rows["trans_type"]).ToLower();
                if (Mode == "deposit")
                {
                    dr1["Credit"] = Convert.ToDecimal(rows["amount"]);
                }
                else
                    dr1["Credit"] = "";

                string Mode1 = Convert.ToString(rows["trans_type"]).ToLower();
                if (Mode1 == "withdraw")
                {
                    dr1["Debit"] = Convert.ToDecimal(rows["amount"]); ;
                }
                else
                    dr1["Debit"] = "";
                dr1["Closing Amount"] = Convert.ToDecimal(rows["closing_balance"]);
                dr1["Bank Name"] = Convert.ToString(rows["bank_name"]);
                ds.Tables["BankStatement"].Rows.Add(dr1);
                cnt++;
            }
            sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            sb.Append("<font style='font-size:10.0pt; font-family:Calibri;'>");
            sb.Append("<BR><BR><BR>");
            sb.Append("<center><Table border='1' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; background:white; width:100%'>");
            string str = string.Format("Select Orgname, trust, address from tblorgmaster");
            dtsc = operation.GetTable4Command(str);
            //sb.Append("<table cellpadding='0' border='0' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; background:white; width:100%'> <TR style='border:1px solid;'>");
            sb.Append("<tr><td rowspan='3'style='text-align:right;'><img style='width:85px; margin:0px; height:60px;' src=\"" + MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/Picture3.png")) + "\"/></td>");
            sb.Append("<td colspan='7' style='text-align:center; fant-family:Algerian; font-weight:bold; font-size:12px;'>" + Convert.ToString(dtsc.Rows[0]["trust"]) + "'S</td></tr>");
            sb.Append("<tr><td colspan='7' style='text-align:center; font-family:cooper; font-size:21px; color:maroon;'>" + Convert.ToString(dtsc.Rows[0]["Orgname"]) + "</td></tr>");
            sb.Append("<tr><td colspan='7' style='text-align:center; font-family:verdana; font-weight:bold; font-size:12px;'>" + Convert.ToString(dtsc.Rows[0]["address"]) + "</td></tr>");

            sb.Append("<tr><td colspan='7'>");
            sb.Append("<table border='1' bgColor='#ffffff' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; background:white; width:100%'> <TR style='border:1px solid;'>");
            sb.Append("<tr><td colspan='7' style='text-align:center; font-size:12px font-family:verdana;'><b>" + HeaderName + "</b></td></tr>");
            sb.Append("<tr><td colspan='7' style='text-align:left; font-size:12px font-family:verdana;'>Bank Name:&nbsp;" + dts.Rows[0]["bank_name"] + "</td></tr>");
            sb.Append("<tr><td align='center'><b>Sr No.</b></td><td align='center'><b>Date</b></td><td align='left'><b>Batch</b></td><td align='center'><b>Particular</b></td><td align='center'><b>Debit</b></td> <td align='center'><b>Credit</b></td><td align='center'><b>Closing Amount</b></td></tr>");
            foreach (DataRow row in ds.Tables["BankStatement"].Rows)
            {
                sb.Append("<tr><td align='center'>" + row["SrNo"] + "</td>");
                sb.Append("<td align='center'>" + row["Date"] + "</td>");
                sb.Append("<td align='left'>" + row["Remark"] + "</td>");
                sb.Append("<td align='center'>" + row["Particular"] + "</td>");
                if (row["Debit"] != "")
                {
                    emptyvalue = Convert.ToString(row["Debit"]);
                }
                else
                {
                    emptyvalue = "-";
                }
                sb.Append("<td align='center'>" + emptyvalue + "</td>");
                if (row["Credit"] != "")
                {
                    empvalue = Convert.ToString(row["Credit"]);
                }
                else
                {
                    empvalue = "-";
                }
                sb.Append("<td align='center'>" + empvalue + "</td>");
                sb.Append("<td align='center'>" + row["Closing Amount"] + "</td></tr>");
            }

            sb.Append("</table>");
            sb.Append("</td></tr></Table></center>");
            sb.Append("</font>");
            if (!Directory.Exists(HttpContext.Current.Server.MapPath("../reportfiles/" + HttpContext.Current.Session["UserName"] + "/")))
                Directory.CreateDirectory(HttpContext.Current.Server.MapPath("../reportfiles/" + HttpContext.Current.Session["UserName"] + "/"));

            FileInfo ff = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/" + HttpContext.Current.Session["UserName"] + "/" + FileName + ".html"));
            if (ff.Exists)
                ff.Delete();
            StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + FileName + ".html", false);
            StreamWriter sw1 = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]) + "/" + FileName + ".html", false);
            sw.WriteLine(sb);
            sw.Close();

            sw1.WriteLine(sb);
            sw1.Close();
            sb = null;

        }

        catch (Exception rf)
        {

        }
        return FileName + ".html";
    }

    [WebMethod]
    public static string CreateCashstatementdetailsinHTML()
    {
        DataTable dts = (DataTable)HttpContext.Current.Session["CashStatement"];
        string FileName = "CashStatement";
        string HeaderName = "Cash Statement";
        string emptyvalue = "";
        string empvalue = "";
        StringBuilder sb = new StringBuilder();
        DataTable dtsc = new DataTable();
        DataSet ds = new DataSet();
        ds = new BankStatement();
        int cnt = 1;
        OperationClass operation = new OperationClass();
        try
        {
            sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            sb.Append("<font style='font-size:10.0pt; font-family:Calibri;'>");
            sb.Append("<BR><BR><BR>");
            sb.Append("<center><Table border='1' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; background:white; width:100%'>");
            string str = string.Format("Select Orgname, trust, address from tblorgmaster");
            dtsc = operation.GetTable4Command(str);
            sb.Append("<table cellpadding='0' border='1' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; background:white; width:100%'> <TR style='border:1px solid;'>");
            //sb.Append("<tr><td rowspan='3'style='text-align:right;'><img style='width:85px; margin:0px; height:60px;' src=\"" + MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/Picture3.png")) + "\"/></td>");
            sb.Append("<tr>");
            sb.Append("<td colspan='" + dts.Rows.Count + "' style='text-align:center; fant-family:Algerian; font-weight:bold; font-size:12px;'>" + Convert.ToString(dtsc.Rows[0]["trust"]) + "'S</td></tr>");
            sb.Append("<tr><td style='text-align:center; font-family:cooper; font-size:21px; color:maroon;' colspan='" + dts.Rows.Count + "'>" + Convert.ToString(dtsc.Rows[0]["Orgname"]) + "</td></tr>");
            sb.Append("<tr><td style='text-align:center; font-family:verdana; font-weight:bold; font-size:12px;' colspan='" + dts.Rows.Count + "'>" + Convert.ToString(dtsc.Rows[0]["address"]) + "</td></tr>");
            sb.Append("<tr><td>");
            sb.Append("<table border='1' bgColor='#ffffff' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; background:white; width:100%'> <TR style='border:1px solid;'>");
            sb.Append("<tr><td colspan='" + dts.Rows.Count + "' style='text-align:center; font-size:12px font-family:verdana;'><b>" + HeaderName + "</b></td></tr>");            
            sb.Append("<tr><td align='center'><b>Sr No.</b></td><td align='center'><b>Date</b></td><td align='left'><b>Cash To</b></td><td align='center'><b>Description</b></td><td align='center'><b>Debit</b></td> <td align='center'><b>Credit</b></td><td align='center'><b>Balance Amount</b></td></tr>");
            //sb.Append("<tr>");
            foreach (DataRow row in dts.Rows)
            {
                sb.Append("<tr><td align='center'>" + row["Sr No."] + "</td>");
                sb.Append("<td align='center'>" + row["Date"] + "</td>");
                sb.Append("<td align='center'>" + row["CashToName"] + "</td>");
                sb.Append("<td align='center'>" + row["Description"] + "</td>");
                sb.Append("<td align='center'>" + row["Debit"] + ".00</td>");
                sb.Append("<td align='center'>" + row["Credit"] + ".00</td>");
                sb.Append("<td align='center'>" + row["Balance"] + ".00</td></tr>");
                cnt++;
            }
            sb.Append("</Table>");            
            sb.Append("</td></tr></Table></center>");
            sb.Append("</font>");
            if (!Directory.Exists(HttpContext.Current.Server.MapPath("../reportfiles/" + HttpContext.Current.Session["UserName"] + "/")))
                Directory.CreateDirectory(HttpContext.Current.Server.MapPath("../reportfiles/" + HttpContext.Current.Session["UserName"] + "/"));

            FileInfo ff = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/" + HttpContext.Current.Session["UserName"] + "/" + FileName + ".html"));
            if (ff.Exists)
                ff.Delete();
            StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + FileName + ".html", false);
            StreamWriter sw1 = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]) + "/" + FileName + ".html", false);
            sw.WriteLine(sb);
            sw.Close();

            sw1.WriteLine(sb);
            sw1.Close();
            sb = null;

        }

        catch (Exception rf)
        {
            throw rf;
        }
        return FileName + ".html";
    }

    [WebMethod]
    public static string CreatecollectionstatementdetailsinHTML()
    {
        DataTable dts = (DataTable)HttpContext.Current.Session["dtaccount"];
        string FileName = "CollectionStatement";
        string HeaderName = "Collection Statement";
        string emptyvalue = "";
        string empvalue = "";
        StringBuilder sb = new StringBuilder();
        DataTable dtsc = new DataTable();
        DataSet ds = new DataSet();
        ds = new BankStatement();
        int cnt = 1;

        OperationClass operation = new OperationClass();
        try
        {
            sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            sb.Append("<font style='font-size:10.0pt; font-family:Calibri;'>");
            sb.Append("<BR><BR><BR>");
            //sb.Append("<center><Table border='1' bgColor='#ffffff' borderColor='#00000' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; background:white; width:80%'> <TR style='border:1px solid black;'>");
            sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            sb.Append("<font style='font-size:10.0pt; font-family:Calibri;'>");
            sb.Append("<BR><BR><BR>");
            sb.Append("<center><Table border='1' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; background:white; width:100%'>");
            string str = string.Format("Select Orgname, trust, address from tblorgmaster");
            dtsc = operation.GetTable4Command(str);
            //sb.Append("<table cellpadding='0' border='0' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; background:white; width:100%'> <TR style='border:1px solid;'>");
            sb.Append("<tr><td rowspan='3'style='text-align:right;'><img style='width:85px; margin:0px; height:60px;' src=\"" + MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/Picture3.png")) + "\"/></td>");
            sb.Append("<td colspan='7' style='text-align:center; fant-family:Algerian; font-weight:bold; font-size:12px;'>" + Convert.ToString(dtsc.Rows[0]["trust"]) + "'S</td></tr>");
            sb.Append("<tr><td colspan='7' style='text-align:center; font-family:cooper; font-size:21px; color:maroon;'>" + Convert.ToString(dtsc.Rows[0]["Orgname"]) + "</td></tr>");
            sb.Append("<tr><td colspan='7' style='text-align:center; font-family:verdana; font-weight:bold; font-size:12px;'>" + Convert.ToString(dtsc.Rows[0]["address"]) + "</td></tr>");

            sb.Append("<tr><td colspan='7'>");
            sb.Append("<table border='1' bgColor='#ffffff' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; background:white; width:100%'> <TR style='border:1px solid;'>");
            sb.Append("<tr><td colspan='7' style='text-align:center; font-size:12px font-family:verdana;'><b>" + HeaderName + "</b></td></tr>");
            //sb.Append("<tr><td colspan='7' style='text-align:left; font-size:12px font-family:verdana;'>Bank Name:&nbsp;" + dts.Rows[0]["bank_name"] + "</td></tr>");
            sb.Append("<tr><td align='center'><b>Sr No.</b></td><td align='center'><b>Date</b></td><td align='left'><b>Bank Name</b></td><td align='center'><b>Account Number</b></td><td align='center'><b>Batch</b></td><td align='center'><b>Credit</b></td><td align='center'><b>Balance</b></td></tr>");
            int i = 0;
            int cash = 0, cheque = 0, total = 0;
            string newbatch = "";
            foreach (DataRow row in dts.Rows)
            {
                i += 1;
                sb.Append("<tr><td align='center'>" + i + "</td>");
                sb.Append("<td align='center'>" + row["date"] + "</td>");
                sb.Append("<td align='left'>" + row["bank_name"] + "</td>");
                sb.Append("<td align='center'>" + row["Account_number"] + "</td>");
                if (Convert.ToString(row["batch"]) == "")
                {
                    newbatch = "OPENING BALANCE";
                }
                else
                {
                    newbatch = Convert.ToString(row["batch"]);
                }
                sb.Append("<td align='center'>" + newbatch + "</td>");
                sb.Append("<td align='center'>" + row["paid"] + "</td>");
                sb.Append("<td align='center'>" + row["closing_balance"] + "</td></tr>");
                if (Convert.ToString(row["trans_mode"]).ToUpper() == "CASH")
                {
                    cash += Convert.ToInt32(row["paid"]);
                }
                else
                {
                    cash += 0;
                }
                if (Convert.ToString(row["trans_mode"]).ToUpper() == "CHEQUE")
                {
                    cheque += Convert.ToInt32(row["paid"]);
                }
                else
                {
                    cheque += 0;
                }
            }
            total = cash + cheque;
            sb.Append("<tr><td align='center' colspan='3'>CASH:&nbsp; " + cash + ".00</td>");
            sb.Append("<td align='center' colspan='2'>CHEQUE:&nbsp;" + cheque + ".00</td>");
            sb.Append("<td align='center' colspan='2'>TOTAL:&nbsp;" + total + ".00</td></tr>");
            sb.Append("</table>");
            sb.Append("</td></tr></Table></center>");
            sb.Append("</font>");
            if (!Directory.Exists(HttpContext.Current.Server.MapPath("../reportfiles/" + HttpContext.Current.Session["UserName"] + "/")))
                Directory.CreateDirectory(HttpContext.Current.Server.MapPath("../reportfiles/" + HttpContext.Current.Session["UserName"] + "/"));
            FileInfo ff = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/" + HttpContext.Current.Session["UserName"] + "/" + FileName + ".html"));
            if (ff.Exists)
                ff.Delete();
            StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + FileName + ".html", false);
            StreamWriter sw1 = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]) + "/" + FileName + ".html", false);
            sw.WriteLine(sb);
            sw.Close();
            sw1.WriteLine(sb);
            sw1.Close();
            sb = null;
        }
        catch (Exception rf)
        {
            throw rf;
        }
        return FileName + ".html";
    }

    [WebMethod]
    public static List<BusinessEntities> getCashToType()
    {
        string insertname = "";
        string result = "";
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opretion = new OperationClass();
        try
        {
            insertname = string.Format(@"select distinct(ID),TypeName from TblCashNameType order by ID");
            //result = opretion.ExecuteScalar4Command();
            System.Data.DataTable dt = opretion.GetTable4Command(insertname);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                {
                    BusinessEntities business = new BusinessEntities();
                    business.ID = Convert.ToInt32(rows["ID"]);
                    business.Monday = Convert.ToString(rows["TypeName"]);
                    ilist.Add(business);
                }
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return ilist;
    }

    [WebMethod]
    public static string downloadCashTransaction(string CashTo, string Date, int Amount)
    {
        OperationClass operation = new OperationClass();
        string FileName = "CashPaidReceipt";
        try
        {
            if (!Directory.Exists(HttpContext.Current.Server.MapPath("../reportfiles/")))
                Directory.CreateDirectory(HttpContext.Current.Server.MapPath("../reportfiles/"));
            FileInfo ff = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/" + FileName + ".html"));
            if (ff.Exists)
                ff.Delete();
            string schoolName = string.Format(@"select companyname from tblcompanymaster where isselected=1");
            string name = operation.ExecuteScalar4Command(schoolName);
            string schoolAddress = string.Format(@"select address from tblcompanymaster where isselected=1");
            string AcadmicYear = operation.ExecuteScalar4Command(string.Format(@"select acadmicyear from tblcompanymaster where Companycode={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
            string address = operation.ExecuteScalar4Command(schoolAddress);
            string Phone = operation.ExecuteScalar4Command(string.Format(@"select telephoneno from tblorgmaster"));
            string newaddress = Convert.ToString(schoolAddress);
            var str = address.Split(','); string a = "", b = "";
            for (int ie = 0; ie < str.Length; ie++)
            {
                if (ie > 2)
                    b = b + " " + str[ie];
                else if (ie < 3)
                    a = a + " " + str[ie];
            }
            StringBuilder sb = new StringBuilder();
            sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            sb.Append("<BR>");

            sb.Append("<header valign='top'>");
            sb.Append("<Table border='0' cellspacing='0' cellpadding='0' style='font-size:10.5pt; font-family:calibri; width:100%;background:white;'>");
            sb.Append("<Tr>");

            sb.Append(@"<Td style='text-align:center;margin:0px; '><font style='font-size:algerian; marin:0px;'>&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;</font><br/>
<font style='font-size:12.0pt; font-family:cooper black; marin:0px; text-align:center;'>&emsp;&emsp;&emsp;" + name + "</font></Td>");
            sb.Append("<tr><Td style='word-wrap: break-word; margin-top:0px; text-align:center;'>&emsp;&emsp;" + System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(Convert.ToString(a)) + "</Td></Tr>");
            sb.Append("<tr><Td style='word-wrap: break-word; margin-top:0px; text-align:center;'>&emsp;&emsp;" + System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(Convert.ToString(b)) + "&emsp;<font style='font-size:algerian; marin:0px;'>&emsp;Tel.:" + Convert.ToString(Phone) + @"</font></Td></Tr>");
            sb.Append("</td></tr></Table>");
            sb.Append("</header>");
            sb.Append("<Table style='width:100%; text-align:center;'><tr><td  style='width:100%; align:center;'><font style='font-size:23px; font-family:calibri;'> <b>PAID-RECEIPT</b></font></td></tr></Table>");
            sb.Append("<Table style='width:576px;font-family:Times New Roman;'border='0'>");
            sb.Append("<tr><td colspan='3'>_____________________________________________________________________<td>");
            sb.Append("<tr><td style='font-size:14.0pt; align:center;' colspan='2'>&nbsp;Date &emsp;&emsp;&nbsp;:&nbsp;" + Convert.ToString(Date) + "</td></tr>");
            sb.Append("<tr><td style='font-size:14.0pt; align:center;' colspan='3'>&nbsp;Paid To &emsp;:&nbsp;" + Convert.ToString(CashTo) + "</td></tr>");
            sb.Append("<tr><td style='font-size:14.0pt; align:center;' >&nbsp;Amount&emsp;:&nbsp;" + Convert.ToString(Amount) + ".00</td></tr>");
            sb.Append("<tr><td colspan='3'>_____________________________________________________________________<td>");
            sb.Append("<tr><td colspan='2' style='font-size:14.0pt;'>&nbsp;Receiver Signature</td><td style='font-size:14.0pt; width:189px; ' >&emsp;Username</td></tr>");
            string username = operation.ExecuteScalar4Command(string.Format(@"select UPPER(UserName) as UserName from tblUserMaster where UserId={0}", Convert.ToInt32(HttpContext.Current.Session["UserId"])));
            sb.Append("<tr><td colspan='2' style='font-size:14.0pt;'>&nbsp;</td><td style='font-size:14.0pt; width:189px; ' >&emsp;" + username + "</td></tr>");
            sb.Append("</Table>");
            using (StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + FileName + ".html", false))
            {
                sw.WriteLine(sb);
                sw.Close();
                sb = null;
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return FileName + ".html";
    }
}

