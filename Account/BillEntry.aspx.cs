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

public partial class Account_BillEntry : System.Web.UI.Page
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
    public static string getrate(string rate)
    {
        string strresult = "";
        string qry = "";
        DataTable dt = new DataTable();
        OperationClass operation = new OperationClass();
        try
        {
            //qry = string.Format(@"select ISNULL(rate,0)rate from tblCompanyExpenseMaster where CompanyExpense_Name='{0}'", rate);
            qry = string.Format(@"select ISNULL(rate,0)rate from tblCompanyExpenseMaster where CompanyExpense_Code='{0}' and Acadamic_Year={1}", rate,Convert.ToInt32(HttpContext.Current.Session["Year"]));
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
    public static string InsertupdateBillEntryDetails(List<string> ilist)
    {
        string strResult = "Error";
        OperationClass operationclass = new OperationClass();

        string Condition = "";

        try
        {

            if (ilist[22] != "MAHARASHTRA")
            {
                Condition = Condition + "IGST";
            }
            else
            {
                Condition = Condition + "CGST";
            }

            if (ilist[21]=="")
            {
                ilist[21] = "0";
            }
            DateTime date = new DateTime();
            if (ilist[3] != "null" && ilist[3] != "" && ilist[3] != "dd/MM/yyyy" && ilist[3] != null)
            {
                date = DateTime.ParseExact(ilist[3], "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                ilist[3] = date.ToString("MM/dd/yyyy");
            }
            else
            {
                ilist[3] = null;
            }
            if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
                operationclass.AcadmicYear();

            string insertstatement = "", deletestatement = "";
           
            string Company_Expense_Code = operationclass.ExecuteScalar4Command(string.Format(@"select distinct CompanyExpense_Code from tblCompanyExpenseMaster where lower(rtrim(ltrim(CompanyExpense_Code)))='{0}' ", ilist[18].ToString().Trim().ToLower(), ilist[16]));
            //string Expenditure_Code = operationclass.ExecuteScalar4Command(string.Format(@"select distinct Expenditure_Code from tblExpenditureMaster where lower(rtrim(ltrim(Expenditure_Name)))='{0}' ", ilist[7].ToString().Trim().ToLower()));


            string isbillpaid_unpaid = operationclass.ExecuteScalar4Command(string.Format(@"select distinct Is_BillPaid_UnPaid from tblBillEntry where SUBSTRING(bill_invoice_no, PATINDEX('%[^0 ]%', bill_invoice_no + ' '), LEN(bill_invoice_no))='{0}' and Acadamic_Year={1}", ilist[2].ToString().TrimStart(new Char[] { '0' }), ilist[0] ));
            string myQuery = string.Format(@"if exists(select * FROM tblbillentry 
             where SUBSTRING(bill_invoice_no, PATINDEX('%[^0 ]%', bill_invoice_no + ' '), LEN(bill_invoice_no)) = lower('{0}')) 
                begin select 200 end else begin select 100 end", ilist[2].ToString().TrimStart(new Char[] { '0' }));
            string myresult = operationclass.ExecuteScalar4Command(myQuery);

            // string Bill_Id = operationclass.ExecuteScalar4Command(string.Format(@"select distinct Bill_Id from tblBillEntry a,tblCompanyExpenseMaster b where lower(rtrim(ltrim(b.CompanyExpense_Code)))='{0}' and a.Acadamic_Year={1}", ilist[0].ToString().Trim().ToLower(), Convert.ToInt32(HttpContext.Current.Session["Year"])));

            string lastBillNo = operationclass.ExecuteScalar4Command(string.Format(@"select distinct ISNULL(max(bill_id),0)+1  from tblBillEntry where acadamic_year={0}
                                                                     ", Convert.ToInt32(HttpContext.Current.Session["Year"])));


            if (ilist[19] == "1")
            {

                if (myresult == "200")
                {
                    if ((isbillpaid_unpaid).Trim() == "0")
                    {
                        strResult = "-0";
                    }
                    else
                    {
                        strResult = "-10";
                    }
                }
                else
                {
                    insertstatement = string.Format(@"SET IDENTITY_INSERT tblBillEntry ON; insert into tblBillEntry(
Company_Expense_Code,Bill_Invoice_No,Date,Particulars,AmountToPay,Expenditure_Code,Is_BillPaid_UnPaid,Acadamic_Year,Created_On,Created_By,Balance_Amount,
billamount,{21},SGST,Amountoftds,bill_id,RateTDS,TotalGrossAmount,TotalGSTAmount,TotalTDSAmount,GrossAmount,TotalAmountToPay,States,AccountHolderName)
values({0},'{1}','{2}','{3}','{4}','{5}',{6},{7},getdate(),{8},{9},'{10}','{11}','{12}','{13}',{14},'{15}','{16}','{17}','{18}','{19}','{20}','{22}','{23}') select '{14}'", Company_Expense_Code, ilist[2],
ilist[3], ilist[5], ilist[17], ilist[7], ilist[20], Convert.ToInt32(HttpContext.Current.Session["Year"]),
Convert.ToInt32(HttpContext.Current.Session["UserID"]), ilist[17],
ilist[6],ilist[9],ilist[10],ilist[12],lastBillNo, ilist[11],ilist[14],ilist[15],ilist[16],ilist[8],ilist[13],Condition,ilist[22],ilist[23]
);
             strResult = operationclass.ExecuteScalar4Command(insertstatement);
                }
            }
            else if (ilist[19] == "2")
            {

                   insertstatement = string.Format(@"update tblBillEntry SET
                                    Company_Expense_Code={0},
                    Bill_Invoice_No='{1}',Date='{2}',Particulars='{3}', AmountToPay='{4}',Expenditure_Code='{5}',
                    Is_BillPaid_UnPaid={6}, Acadamic_Year={7},Created_On=getdate(), Modified_On={8},Balance_Amount={9},
                    billamount='{10}',{21}='{11}',SGST='{12}',Amountoftds='{13}',RateTDS='{15}',
                    TotalGrossAmount='{16}',TotalGSTAmount='{17}',TotalTDSAmount='{18}',GrossAmount='{19}',TotalAmountToPay='{20}',
                    States='{22}' ,AccountHolderName='{23}' where Bill_id={14} select {14}"
                    , Company_Expense_Code, ilist[2],
                    ilist[3], ilist[5], ilist[17], ilist[7], ilist[20], Convert.ToInt32(HttpContext.Current.Session["Year"]),
                    Convert.ToInt32(HttpContext.Current.Session["UserID"]), ilist[17],
                    ilist[6],ilist[9],ilist[10],ilist[12],ilist[1], ilist[11],
                    ilist[14], ilist[15], ilist[16], ilist[8], ilist[13], Condition,ilist[22],ilist[23]
                    );
                strResult = operationclass.ExecuteScalar4Command(insertstatement);

            }
            else
            {
                string sql = string.Format(@"select Bill_Invoice_No,bill_entryno,chequeno,cheque_amount,cash_amount,ecs_amount
from tblpaymententry where bill_entryno={0} and Acadamic_Year={1} ", ilist[1],ilist[16]);
                DataTable dt = operationclass.GetTable4Command(sql);

                if (dt.Rows.Count == 0)
                {

                    if (ilist[9] == "0")
                    {
                        deletestatement = string.Format(@"Delete from tblBillEntry where Bill_Id={0} and Is_BillPaid_UnPaid={1} and Acadamic_Year={2} select 3", 
                            ilist[1], ilist[9],ilist[16]);

                        strResult = operationclass.ExecuteScalar4Command(deletestatement);
                    }

                }
                else
                {
                    strResult = "-5";
                }
            }

        }

        catch (Exception ex)
        {
            return null;
        }
        return strResult;
    }

    [WebMethod]
    public static List<string> GetExistingBillNoDetails(string Bill_No)
    {
        List<string> ilist = new List<string>();
        OperationClass opration = new OperationClass();
        try
        {
             string sql = string.Format(@"
select distinct b.Bill_Id,b.Bill_Invoice_No,c.CompanyExpense_Code,c.CompanyExpense_Name,
CONVERT(VARCHAR(10),b.Date, 103)AS Date,b.bill_id,b.For_College_School,e.Expenditure_Name,
b.Particulars,b.AmountToPay,b.Expenditure_Code,b.Is_BillPaid_UnPaid 

from tblBillEntry b,tblCompanyExpenseMaster c ,tblExpenditureMaster e
where b.Company_Expense_Code=c.CompanyExpense_Code
 and  b.Acadamic_Year={1} and e.Expenditure_Code=b.Expenditure_Code and b.Bill_Id like '{0}%'", Bill_No, Convert.ToInt32(HttpContext.Current.Session["Year"]));
            
            DataTable dt = opration.GetTable4Command(sql);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    ilist.Add(Convert.ToString(row["Bill_id"]) + "|" + (Convert.ToString(row["Bill_Invoice_No"])).ToUpper() + "|" + Convert.ToInt32(row["CompanyExpense_Code"]) + "|" + (Convert.ToString(row["CompanyExpense_Name"])).ToUpper() + "|" + Convert.ToString(row["Date"]) + "|" + Convert.ToString(row["For_College_School"]) + "|" + Convert.ToString(row["Particulars"]) + "|" + Convert.ToDouble
(row["AmountToPay"]) + "|" + Convert.ToString(row["Expenditure_Code"]) + "|" + Convert.ToString(row["Is_BillPaid_UnPaid"]) + "|" + Convert.ToString(row["Expenditure_Name"]));
//+ "|" + Convert.ToString(row["BillAmount"]) + "|" + Convert.ToString(row["cgst"]) + "|" + Convert.ToString(row["sgst"]) + "|" + Convert.ToString(row["Amountoftds"]) + "|" +
//                         Convert.ToString(row["RateTDS"]));
                   
                }
            }
        }
        catch (Exception ex)
        {
        }
        return ilist;
    }
    [WebMethod]
    public static List<string> GetExistingBillInvoiceDetails(string Bill_Invoice_No)
    {
        List<string> ilist = new List<string>();
        OperationClass opration = new OperationClass();
        try
        {
            string sql = string.Format(@"
select distinct b.Bill_Invoice_No,c.CompanyExpense_Code,c.CompanyExpense_Name,
CONVERT(VARCHAR(10),b.Date, 103)AS Date,b.bill_id,b.For_College_School,e.Expenditure_Name,
b.Particulars,b.AmountToPay,b.Expenditure_Code,b.Is_BillPaid_UnPaid
from tblBillEntry b,tblCompanyExpenseMaster c ,tblExpenditureMaster e
where b.Company_Expense_Code=c.CompanyExpense_Code
and e.Expenditure_Code=b.Expenditure_Code and b.Bill_Invoice_No like '{0}%'", Bill_Invoice_No, Convert.ToInt32(HttpContext.Current.Session["Year"]));

            DataTable dt = opration.GetTable4Command(sql);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    ilist.Add((Convert.ToString(row["Bill_Invoice_No"])).ToUpper() + "|" +
                        Convert.ToInt32(row["CompanyExpense_Code"]) + "|" +
                        (Convert.ToString(row["CompanyExpense_Name"])).ToUpper() + "|" +
                        Convert.ToString(row["Date"]) + "|" +
                        Convert.ToString(row["For_College_School"]) + "|" +
                        Convert.ToString(row["Particulars"]) + "|" +
                        Convert.ToDouble(row["AmountToPay"]) + "|" +
                        Convert.ToString(row["Expenditure_Code"]) + "|" +
                        Convert.ToString(row["Is_BillPaid_UnPaid"]) + "|" +
                        Convert.ToString(row["Bill_id"]) + "|" +
                        Convert.ToString(row["Is_BillPaid_UnPaid"]) + "|" +
                        Convert.ToString(row["Expenditure_Name"]));

                }
            }
        }
        catch (Exception ex)
        {
        }
        return ilist;
    }
    [WebMethod]
    public static List<string> GetExistingBillInvoiceDetails1(string Bill_Invoice_No)
    {
        List<string> ilist = new List<string>();
        OperationClass opration = new OperationClass();
        try
        {
            string sql = string.Format(@"
select distinct b.Bill_Invoice_No,c.CompanyExpense_Code,c.CompanyExpense_Name,
CONVERT(VARCHAR(10),b.Date, 103)AS Date,b.bill_id,b.For_College_School,e.Expenditure_Name,
b.Particulars,b.AmountToPay,b.Expenditure_Code,b.Is_BillPaid_UnPaid 
from tblBillEntry b,tblCompanyExpenseMaster c ,tblExpenditureMaster e
where b.Company_Expense_Code=c.CompanyExpense_Code
 and  b.Acadamic_Year={1} and e.Expenditure_Code=b.Expenditure_Code and b.Is_BillPaid_UnPaid=0 and b.Bill_Invoice_No like '{0}[0-9]%'", Bill_Invoice_No, Convert.ToInt32(HttpContext.Current.Session["Year"]));
            DataTable dt = opration.GetTable4Command(sql);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    ilist.Add((Convert.ToString(row["Bill_Invoice_No"])).ToUpper() + "|" + Convert.ToInt32(row["CompanyExpense_Code"]) + "|" + (Convert.ToString(row["CompanyExpense_Name"])).ToUpper() + "|" + Convert.ToString(row["Date"]) + "|" + Convert.ToString(row["For_College_School"]) + "|" + Convert.ToString(row["Particulars"]) + "|" + Convert.ToDouble
(row["AmountToPay"]) + "|" + Convert.ToString(row["Expenditure_Code"]) + "|" + Convert.ToString(row["Is_BillPaid_UnPaid"]) + "|" + Convert.ToString(row["Bill_id"]) + "|" + Convert.ToString(row["Is_BillPaid_UnPaid"]) + "|" + Convert.ToString(row["Expenditure_Name"]));

                }
            }
        }
        catch (Exception ex)
        {
        }
        return ilist;
    }
    [WebMethod]
    public static List<BusinessEntities> GetExistingBillEntryDetails(string Bill_Invoice_No, string CompanyExpense_Name)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            string sql = "";
            sql = string.Format(@"select distinct Company_Expense_Code,Bill_Invoice_No,CompanyExpense_Name,Date,For_College_School,
Particulars,AmountToPay,Expenditure_Code,Is_BillPaid_UnPaid from 
tblBillEntry where Bill_Invoice_No={0} and Company_Expense_Code={1}", Bill_Invoice_No, CompanyExpense_Name, Convert.ToInt32(HttpContext.Current.Session["Year"]));

            //  DataSet ds = opration.GetDataSet4Command(sql);
            DataTable dt = opration.GetTable4Command(sql);
            foreach (DataRow row in dt.Rows)
            {
                BusinessEntities bussiness = new BusinessEntities();
                bussiness.Bill_Invoice_No = Convert.ToString(row["Bill_Invoice_No"]);
                bussiness.Company_Expense_Code = Convert.ToInt32(row["Company_Expense_Code"]);
                //bussiness.CompanyExpense_Name = Convert.ToString(row["CompanyExpense_Name"]);
                bussiness.Date = Convert.ToString(row["Date"]);
                bussiness.For_College_School = Convert.ToString(row["For_College_School"]);
                bussiness.Particulars = Convert.ToString(row["Particulars"]);
                bussiness.AmountToPay = Convert.ToDouble(row["AmountToPay"]);
                bussiness.Expenditure_Code = Convert.ToString(row["Expenditure_Code"]);
                bussiness.Is_BillPaid_UnPaid = Convert.ToInt32(row["Is_BillPaid_UnPaid"]);
               
                ilist.Add(bussiness);
            }
        }
        catch (Exception ex)
        {
        }
        return ilist;
    }
    [WebMethod]

    public static List<string> GetCompany_NamewithDetails2(string CompanyExpense_Name)
    {
        List<string> ilist = new List<string>();
        OperationClass opration = new OperationClass();
        try
        {
            if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
                opration.AcadmicYear();
            string selectstatment = string.Format(@"SELECT distinct CompanyExpense_Code,UPPER(CompanyExpense_Name) CompanyExpense_Name,UPPER(CompanyExpense_Address)CompanyExpense_Address,UPPER(Job_Of_Company)Job_Of_Company,CompanyExpense_PhoneNo,CompanyExpense_FaxNo,CompanyExpense_EmailID,UPPER(ServiceTax_RegNo)ServiceTax_RegNo,UPPER(Proprieter_Name)Proprieter_Name,UPPER(Proprieter_Address)Proprieter_Address,Proprieter_MobileNo,Proprieter_EmailID,Is_Cancel_Company,[State] FROM tblCompanyExpenseMaster where Acadamic_Year={0} ", Convert.ToInt32(HttpContext.Current.Session["Year"]));// changes
            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                    ilist.Add(Convert.ToString(rows["CompanyExpense_Code"]) + "|" + Convert.ToString(rows["CompanyExpense_Name"]) + "|" + Convert.ToString(rows["State"]));
            }

        }
        catch (Exception ex)
        {
        }
        return ilist;
    }
    [WebMethod]
    public static List<string> GetExistingExpenditureDetails(string Expenditure_Name, string AccountHolderName)
    {
        List<string> ilist = new List<string>();
        OperationClass opration = new OperationClass();
        try
        {
            string sql = string.Format("select distinct Expenditure_Code,Expenditure_Name,Is_Cancel_Expenditure,isnull(GST,0) as GST from tblExpenditureMaster where lower(ltrim(rtrim(Expenditure_Name))) like '{0}%' and Is_Cancel_Expenditure!=1 and AccountHolder='{2}' ", Expenditure_Name, Convert.ToInt32(HttpContext.Current.Session["Year"]), AccountHolderName);
            DataTable dt = opration.GetTable4Command(sql);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities business = new BusinessEntities();
                    ilist.Add(Convert.ToInt32(row["Expenditure_Code"]) + "|" + (Convert.ToString(row["Expenditure_Name"])).ToUpper() + "|" + Convert.ToString(row["Is_Cancel_Expenditure"]) + "|" + Convert.ToDecimal(row["GST"]));

                    business.totalcardAmount = Convert.ToDecimal(row["GST"]);

                }
            }
        }
        catch (Exception ex)
        {
        }
        return ilist;
    }


    [WebMethod]
    public static List<string> GetActualAmount(string Amount, string Expenditure_Name)
    {
        List<string> ilist = new List<string>() ;
        OperationClass opration = new OperationClass();
      //  var Netamount = Amount;
        try
        {
            string sql = string.Format(@"select distinct Expenditure_Code,Expenditure_Name,Is_Cancel_Expenditure,isnull(GST,0) as GST,isnull(TDS_Rate,0)TDS_Rate
from tblExpenditureMaster where lower(ltrim(rtrim(Expenditure_Name))) like '{0}%' and Is_Cancel_Expenditure!=1 ", Expenditure_Name, Convert.ToInt32(HttpContext.Current.Session["Year"]));
            DataTable dt = opration.GetTable4Command(sql);



            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    //BusinessEntities business = new BusinessEntities();

                    ilist.Add(Convert.ToInt32(row["Expenditure_Code"]) + "|" + (Convert.ToString(row["Expenditure_Name"])).ToUpper() + "|" + Convert.ToDecimal(row["TDS_Rate"]) + "|" + Convert.ToDecimal(row["GST"]));

                }
            }
            
        }
           
        catch (Exception ex)
        {
            
        }
        return ilist;
      
    }



    [WebMethod]
    public static List<string> GetExistingBillIdDetails(string Bill_Id, string Year)
    {
        List<string> ilist = new List<string>();
        OperationClass opration = new OperationClass();
        try
        {
            string sql = string.Format(@"
select distinct b.Bill_Invoice_No,c.CompanyExpense_Code,c.CompanyExpense_Name,
CONVERT(VARCHAR(10),b.Date, 103)AS Date,b.bill_id,b.For_College_School,
b.Particulars,b.AmountToPay,b.Expenditure_Code,b.Is_BillPaid_UnPaid,b.BillAmount,b.cgst,b.sgst,b.RateTDS,b.Amountoftds,b.TotalGrossAmount,
b.TotalGSTAmount,b.TotalTDSAmount,b.GrossAmount,b.TotalAmountToPay,b.States,b.IGST,f.PettyCashType,b.AccountHolderName
from tblBillEntry b,tblCompanyExpenseMaster c ,tblExpenditureMaster e,tbl_PettyCashEntry f
where b.Company_Expense_Code=c.CompanyExpense_Code and b.bill_id like '{0}%' and b.AccountHolderName=f.ID order by bill_id;", Bill_Id, Year);

            DataTable dt = opration.GetTable4Command(sql);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                   ilist.Add((Convert.ToString(row["Bill_Id"])).ToUpper() + "|" +
                        Convert.ToInt32(row["CompanyExpense_Code"]) + "|" +
                        (Convert.ToString(row["CompanyExpense_Name"])).ToUpper() + "|" +
                        Convert.ToString(row["Date"]) + "|" +

                        Convert.ToString(row["Particulars"]) + "|" +
                        Convert.ToInt32(row["AmountToPay"]) + "|" +
                        Convert.ToString(row["Expenditure_Code"]) + "|" +
                        Convert.ToString(row["Is_BillPaid_UnPaid"]) + "|" +
                        Convert.ToString(row["Bill_Invoice_No"]) + "|" +
                        Convert.ToString(row["Is_BillPaid_UnPaid"]) + "|" +

                         Convert.ToString(row["BillAmount"]) + "|" +
                         Convert.ToString(row["TotalGSTAmount"]) + "|" +
                         Convert.ToString(row["TotalGrossAmount"]) + "|" +
                         Convert.ToString(row["TotalTDSAmount"])  + "|" +

                         Convert.ToString(row["cgst"]) + "|" +
                         Convert.ToString(row["sgst"]) + "|" +
                         Convert.ToString(row["RateTDS"]) + "|" +
                         Convert.ToString(row["Amountoftds"]) + "|" +

                         Convert.ToString(row["GrossAmount"]) + "|" +
                         Convert.ToString(row["TotalAmountToPay"]) + "|" +
                          Convert.ToString(row["States"])+ "|" +
                          Convert.ToString(row["IGST"]) + "|" +
                          Convert.ToString(row["PettyCashType"]) + "|" +
                          Convert.ToString(row["AccountHolderName"])
                        );

                }
            }
        }
        catch (Exception ex)
        {
        }
        return ilist;
    }

    [WebMethod]
    public static List<BusinessEntities> GetAcadmicYear()
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            string selectstatment = string.Format(@"select companycode,acadmicyear,Isselected from tblcompanymaster 
order by acadmicyear desc", Convert.ToInt32(HttpContext.Current.Session["Year"]));
            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                {
                    BusinessEntities business = new BusinessEntities();
                    business.ID = Convert.ToInt32(rows["companycode"]);
                    business.Acadmicyear = Convert.ToString(rows["acadmicyear"]);
                    business.Isselected = Convert.ToBoolean(rows["Isselected"]);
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
    public static string GetDayName(string Date, string Year)
    {
        string strResult = "";
        OperationClass operation = new OperationClass();

         DateTime dateAttendence = DateTime.ParseExact(Date, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
            string FormatDate = dateAttendence.ToString("MM/dd/yyyy");
       
          string MonthWisedate = dateAttendence.ToString("MM/dd/yyyy");

          string checkRange = string.Format(@"if exists(Select Financial_start,Financial_end,* from tblcompanymaster where '{0}'>=Financial_start and '{0}'<=Financial_end and CompanyCode='{1}' )
begin Select 100  end else begin select -100 end", MonthWisedate,Year);

          strResult = operation.ExecuteScalar4Command(checkRange);

               

        return strResult;
    }


    [WebMethod]
    public static string InsertupdateCourseDetails(List<string> ilist)
    {
        string strResult = string.Empty;
        string qry = string.Empty;
        OperationClass operation = new OperationClass();
        string maibalance = "";

        DateTime TransactionDate = new DateTime();
        DateTime chequeDate = new DateTime();
        if (ilist[2] == "2")
        {
            string accountname = string.Format(@"select Cash_Account from tblCashAccount where ID={0}", ilist[7]);
            DataTable name = operation.GetTable4Command(accountname);
            string CashierName = name.Rows[0]["Cash_Account"].ToString();
            HttpContext.Current.Session["name"] = CashierName;
        }
        try
        {
            TransactionDate = DateTime.ParseExact(ilist[0], "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
            ilist[0] = TransactionDate.ToString("MM/dd/yyyy");

            maibalance = operation.ExecuteScalar4Command(string.Format(@"select OpeningBalance from tbl_AccountBankAccount where id='{0}' 
             and branch='{1}' and bankid ='{2}'", ilist[7], ilist[6], ilist[5]));


            if (ilist[2] == "1")
            {
                qry = string.Format(@"INSERT INTO tbl_AccountTransaction 
(TransactionDate, TransactionType, TransactionMode, BankId, BranchId, AccountId, ChequeNo, BankSlipNo, TransferBank, TransferBranch, Amount, [Description],  CreatedOn, CreatedBy, Acadmic_year,SectionName,IncomeType) VALUES
('" + ilist[0] + "', " + ilist[3] + ", " + ilist[4] + ",'" + ilist[5] + "', '" + ilist[6] + "', '" + ilist[7] + "',  '" + ilist[14] + "','" + ilist[8] + "','','','" + ilist[15] + "', '" + ilist[17].ToUpper() + "', GETDATE(), " + Convert.ToInt32(HttpContext.Current.Session["UserId"].ToString()) + ", " + Convert.ToInt32(HttpContext.Current.Session["Year"].ToString()) + ",'" + ilist[13] + "','" + ilist[16] + "'); SELECT @@IDENTITY;");

                decimal convertamount = Convert.ToDecimal(ilist[15]);
                string checkprevopenbalance = operation.ExecuteScalar4Command(string.Format(@"select openingbalance from tbl_AccountBankAccount where bankId={0} and Branch='{1}' and Id='{2}'", ilist[5], ilist[6], ilist[7]));
                string updateopenbalance = operation.ExecuteScalar4Command(string.Format(@"update tbl_AccountBankAccount set openingbalance={0}-{3} where bankid={4} and branch='{1}' and Id='{2}'", checkprevopenbalance, ilist[6], ilist[7], convertamount, ilist[5]));
            }
            else
            {
                string name = (string)HttpContext.Current.Session["name"];

                qry = string.Format(@"INSERT INTO tblCashTransaction 
(TransactionDate, TransactionType, TransactionMode, AccountId,Cashname,ChequeNo, Amount, [Description], CreatedBy, CreatedOn, Acadmic_year)
VALUES 
('" + ilist[0] + "', '" + ilist[3] + "', '" + ilist[4] + "', '" + ilist[7] + "','" + name.ToUpper() + "','" + ilist[11] + "','" + ilist[9] + "', '" + ilist[10].ToUpper() + "', '" + Convert.ToInt32(HttpContext.Current.Session["UserId"].ToString()) + "', GETDATE(), " + Convert.ToInt32(HttpContext.Current.Session["Year"].ToString()) + "); SELECT 10;");

                decimal convertamount = Convert.ToDecimal(ilist[15]);

                string checkprevopenbalance = operation.ExecuteScalar4Command(string.Format(@"select openingbalance from tbl_AccountBankAccount where bankId={0} and Branch='{1}' and Id='{2}'", ilist[5], ilist[6], ilist[7]));

                string updateopenbalance = operation.ExecuteScalar4Command(string.Format(@"update tbl_AccountBankAccount set openingbalance={0}-{3} where bankid={4} and branch='{1}' and Id='{2}'", checkprevopenbalance, ilist[6], ilist[7], convertamount, ilist[5]));

            }
            //}

            strResult = operation.ExecuteScalar4Command(qry);
        }
        catch (Exception ex)
        {
            return null;
        }
        return strResult;
    }


    [WebMethod]
    public static string Getsection()
    {
        string strResult = string.Empty;
        OperationClass operation = new OperationClass();
        System.Data.DataTable dt = new System.Data.DataTable();

        string qry = string.Format(@"select AccountHolderName as ID,PettyCashType from tbl_PettyCashEntry where Acadamic_Year={0}  order by id ASC;", Convert.ToInt32(HttpContext.Current.Session["year"]));
        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);

        return strResult;
    }

}
