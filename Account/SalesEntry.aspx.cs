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
using System.IO;
using System.Text;
using System.Drawing;
using System.Windows.Forms;
using System.Drawing.Imaging;
using QRCoder;

public partial class Account_SalesEntry : System.Web.UI.Page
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
            qry = string.Format(@"select ISNULL(rate,0)rate from tblCompanyIncomeMaster where CompanyIncome_Name='{0}'", rate);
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

        try
        {
            // -----------------------
            // 1. Handle Bill Date (ilist[2])
            // -----------------------
            DateTime billDate;
            string dateString = ilist[2].Trim().Replace("\"", "");
            if (!string.IsNullOrEmpty(dateString) && dateString != "dd/MM/yyyy")
            {
                billDate = DateTime.ParseExact(dateString, "dd/MM/yyyy", CultureInfo.InvariantCulture);
                ilist[2] = billDate.ToString("yyyy-MM-dd");
            }
            else
            {
                ilist[2] = null;
            }

            // -----------------------
            // 2. Academic Year from ilist[7]
            // -----------------------
            string acadYear = ilist[7];

            // -----------------------
            // 3. Lookup Master Codes
            // -----------------------
            string companyExpenseCode = operationclass.ExecuteScalar4Command(
                "SELECT TOP 1 CompanyIncome_Code FROM tblCompanyIncomeMaster " +
                "WHERE LOWER(RTRIM(LTRIM(CompanyIncome_Code))) = '" + ilist[5].Trim().ToLower() + "'");
            // -----------------------
            // Lookup Expenditure_Code dynamically
            // -----------------------
            string expenditureCode = operationclass.ExecuteScalar4Command(@"
SELECT TOP 1 Expenditure_Code
FROM tblIncomeMaster
WHERE 
    LOWER(RTRIM(LTRIM(Expenditure_Name))) = '" + ilist[6].Replace("'", "''").ToLower() + @"'
    AND Acadamic_Year = " + ilist[7] + @"
");


            // -----------------------
            // 4. Check Existing Bill
            // -----------------------
            string existingBill = operationclass.ExecuteScalar4Command(
                "SELECT TOP 1 Is_BillPaid_UnPaid FROM tblsalesentry " +
                "WHERE Bill_Invoice_No='" + ilist[1].Trim() + "' AND Acadamic_Year=" + acadYear);

            string lastBillNo = operationclass.ExecuteScalar4Command(
                "SELECT ISNULL(MAX(Bill_Id), 0) + 1 FROM tblsalesentry");



            // -----------------------
            // 5. Insert Operation
            // -----------------------
            if (ilist[16] == "1") // Insert
            {
                if (!string.IsNullOrEmpty(existingBill))
                {
                    strResult = existingBill == "0" ? "0" : "-10";
                    return strResult;
                }

                string insertQuery = @"
INSERT INTO tblsalesentry
(
    Company_Expense_Code,   -- ilist[0]
    Bill_Invoice_No,        -- ilist[1]
    Date,                   -- ilist[2]
    For_College_School,     -- ilist[3]
    Particulars,            -- ilist[4]
    AmountToPay,            -- ilist[5]
    Expenditure_Code,       -- ilist[6]
    Acadamic_Year,          -- ilist[7]
    BillAmount,             -- ilist[8]
    CGST,                   -- ilist[9]
    SGST,                   -- ilist[10]
    Costradio,              -- ilist[11]
    Product_Service,        -- ilist[12]
    Balance_Amount,         -- ilist[13]
    CostAmount,             -- ilist[14]
    Noofstudent,            -- ilist[15]
    Is_BillPaid_UnPaid,     -- default 0
    Created_On,
    Created_By
)
VALUES
(
    '" + ilist[0].Replace("'", "''") + @"',
    '" + ilist[1].Replace("'", "''") + @"',
    '" + ilist[2].Replace("'", "''") + @"',
    " + ilist[3] + @",
    '" + ilist[4].Replace("'", "''") + @"',
    " + ilist[5] + @",
    '" + expenditureCode + @"',
    " + ilist[7] + @",
    " + ilist[8] + @",
    " + ilist[9] + @",
    " + ilist[10] + @",
    " + ilist[11] + @",
    '" + ilist[12].Replace("'", "''") + @"',
    " + ilist[13] + @",
    " + ilist[14] + @",
    " + ilist[15] + @",
    0,
    GETDATE(),
    " + HttpContext.Current.Session["UserID"] + @"
);
SELECT SCOPE_IDENTITY();
";

                strResult = operationclass.ExecuteScalar4Command(insertQuery);
            }

            // -----------------------
            // 6. Update Operation
            // -----------------------
            else if (ilist[16] == "2") // Update
            {
                string updateQuery = @"
UPDATE tblsalesentry
SET
    Company_Expense_Code = '" + ilist[0].Replace("'", "''") + @"',
    Bill_Invoice_No = '" + ilist[1].Replace("'", "''") + @"',
    Date = '" + ilist[2].Replace("'", "''") + @"',
    For_College_School = " + ilist[3] + @",
    Particulars = '" + ilist[4].Replace("'", "''") + @"',
    AmountToPay = " + ilist[5] + @",
    Expenditure_Code = '" + expenditureCode + @"',
    Acadamic_Year = " + ilist[7] + @",
    BillAmount = " + ilist[8] + @",
    CGST = " + ilist[9] + @",
    SGST = " + ilist[10] + @",
    Costradio = " + ilist[11] + @",
    Product_Service = '" + ilist[12].Replace("'", "''") + @"',
    Balance_Amount = " + ilist[13] + @",
    CostAmount = " + ilist[14] + @",
    Noofstudent = " + ilist[15] + @",
    Modified_On = GETDATE(),
    Modified_By = " + HttpContext.Current.Session["UserID"] + @"
WHERE
    Bill_Id = " + ilist[14] + @" AND Acadamic_Year = " + ilist[7] + @";
SELECT " + ilist[14] + @";
";

                strResult = operationclass.ExecuteScalar4Command(updateQuery);
            }


            // -----------------------
            // 7. Delete Operation
            // -----------------------
            else if (ilist[16] == "3") // Delete
            {
                string deleteQuery = @"
DELETE FROM tblsalesentry
WHERE Bill_Id = " + ilist[14] + @" AND Acadamic_Year = " + ilist[7] + @";
";

                strResult = operationclass.ExecuteScalar4Command(deleteQuery);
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
select distinct b.Bill_Id,b.Bill_Invoice_No,c.CompanyIncome_Code ,c.CompanyIncome_Name ,
CONVERT(VARCHAR(10),b.Date, 103)AS Date,b.bill_id,b.For_College_School,e.Expenditure_Name,
b.Particulars,b.AmountToPay,b.Expenditure_Code,b.Is_BillPaid_UnPaid 

from tblsalesentry b,tblCompanyIncomeMaster c ,tblExpenditureMaster e
where b.Company_Expense_Code=c.CompanyIncome_Code
 and  b.Acadamic_Year={1} and e.Expenditure_Code=b.Expenditure_Code and b.Bill_Id like '{0}%'", Bill_No, Convert.ToInt32(HttpContext.Current.Session["Year"]));

            DataTable dt = opration.GetTable4Command(sql);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    ilist.Add(Convert.ToString(row["Bill_id"]) + "|" + (Convert.ToString(row["Bill_Invoice_No"])).ToUpper() + "|" + Convert.ToInt32(row["CompanyIncome_Code"]) + "|" + (Convert.ToString(row["CompanyIncome_Name"])).ToUpper() + "|" + Convert.ToString(row["Date"]) + "|" + Convert.ToString(row["For_College_School"]) + "|" + Convert.ToString(row["Particulars"]) + "|" + Convert.ToDouble
(row["AmountToPay"]) + "|" + Convert.ToString(row["Expenditure_Code"]) + "|" + Convert.ToString(row["Is_BillPaid_UnPaid"]) + "|" + Convert.ToString(row["Expenditure_Name"]));


                }
            }
        }
        catch (Exception ex)
        {
        }
        return ilist;
    }
    [WebMethod]
    public static List<string> GetExistingBillInvoiceDetails(string Bill_Invoice_No, string Year)
    {
        List<string> ilist = new List<string>();
        OperationClass opration = new OperationClass();

        try
        {
            string sql = string.Format(@"
SELECT DISTINCT 
    b.Bill_Invoice_No,
    c.CompanyIncome_Code,
    c.CompanyIncome_Name,
    CONVERT(VARCHAR(10), b.Date, 103) AS Date,
    b.bill_id,
    b.For_College_School,
    i.Expenditure_Name,  -- ✅ from tblIncomeMaster
    b.Costradio,
    b.Noofstudent,
    b.CostAmount,
    b.BillAmount,
    b.Product_Service,
    b.Particulars,
    b.AmountToPay,
    b.Expenditure_Code,
    b.Is_BillPaid_UnPaid
FROM 
    tblsalesentry b,
    tblCompanyIncomeMaster c,
    tblIncomeMaster i  -- ✅ joined instead of tblExpenditureMaster
WHERE 
    b.Company_Expense_Code = c.CompanyIncome_Code
    AND i.Expenditure_Code = b.Expenditure_Code  -- ✅ correct FK relation
    AND b.Bill_Invoice_No LIKE '{0}%'
    AND b.Acadamic_Year = '{1}'", Bill_Invoice_No, Year);

            DataTable dt = opration.GetTable4Command(sql);

            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    ilist.Add(
                        (Convert.ToString(row["Bill_Invoice_No"])).ToUpper() + "|" +
                        Convert.ToInt32(row["CompanyIncome_Code"]) + "|" +
                        (Convert.ToString(row["CompanyIncome_Name"])).ToUpper() + "|" +
                        Convert.ToString(row["Date"]) + "|" +
                        Convert.ToString(row["For_College_School"]) + "|" +
                        Convert.ToString(row["Particulars"]) + "|" +
                        Convert.ToDouble(row["AmountToPay"]) + "|" +
                        Convert.ToString(row["Expenditure_Code"]) + "|" +
                        Convert.ToString(row["Is_BillPaid_UnPaid"]) + "|" +
                        Convert.ToString(row["Bill_id"]) + "|" +
                        Convert.ToString(row["Is_BillPaid_UnPaid"]) + "|" +
                        Convert.ToString(row["Expenditure_Name"]) + "|" +  // ✅ now from tblIncomeMaster
                        Convert.ToString(row["BillAmount"]) + "|" +
                        Convert.ToString(row["Costradio"]) + "|" +
                        Convert.ToString(row["Noofstudent"]) + "|" +
                        Convert.ToString(row["CostAmount"]) + "|" +
                        Convert.ToString(row["Product_Service"])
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
    public static List<string> GetExistingBillInvoiceDetails1(string Bill_Invoice_No)
    {
        List<string> ilist = new List<string>();
        OperationClass opration = new OperationClass();
        try
        {
            string sql = string.Format(@"
select distinct b.Bill_Invoice_No,c.CompanyIncome_Code,c.CompanyIncome_Name,
CONVERT(VARCHAR(10),b.Date, 103)AS Date,b.bill_id,b.For_College_School,e.Expenditure_Name,
b.Particulars,b.AmountToPay,b.Expenditure_Code,b.Is_BillPaid_UnPaid 
from tblsalesentry b,tblCompanyIncomeMaster c ,tblExpenditureMaster e
where b.Company_Expense_Code=c.CompanyIncome_Code
 and  b.Acadamic_Year={1} and e.Expenditure_Code=b.Expenditure_Code and b.Is_BillPaid_UnPaid=0 and b.Bill_Invoice_No like '{0}[0-9]%'", Bill_Invoice_No, Convert.ToInt32(HttpContext.Current.Session["Year"]));
            DataTable dt = opration.GetTable4Command(sql);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    ilist.Add((Convert.ToString(row["Bill_Invoice_No"])).ToUpper() + "|" + Convert.ToInt32(row["CompanyIncome_Code"]) + "|" + (Convert.ToString(row["CompanyIncome_Name"])).ToUpper() + "|" + Convert.ToString(row["Date"]) + "|" + Convert.ToString(row["For_College_School"]) + "|" + Convert.ToString(row["Particulars"]) + "|" + Convert.ToDouble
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
    public static List<BusinessEntities> GetExistingBillEntryDetails(string Bill_Invoice_No, string CompanyIncome_Name)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            string sql = "";
            sql = string.Format(@"select distinct Company_Expense_Code,Bill_Invoice_No,CompanyIncome_Name,Date,For_College_School,
Particulars,AmountToPay,Expenditure_Code,Is_BillPaid_UnPaid from 
tblsalesentry where Bill_Invoice_No={0} and Company_Expense_Code={1}", Bill_Invoice_No, CompanyIncome_Name, Convert.ToInt32(HttpContext.Current.Session["Year"]));

            //  DataSet ds = opration.GetDataSet4Command(sql);
            DataTable dt = opration.GetTable4Command(sql);
            foreach (DataRow row in dt.Rows)
            {
                BusinessEntities bussiness = new BusinessEntities();
                bussiness.Bill_Invoice_No = Convert.ToString(row["Bill_Invoice_No"]);
                bussiness.Company_Expense_Code = Convert.ToInt32(row["Company_Expense_Code"]);
                //bussiness.CompanyIncome_Name = Convert.ToString(row["CompanyIncome_Name"]);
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

    public static List<string> GetCompany_NamewithDetails2(string CompanyIncome_Name)
    {
        List<string> ilist = new List<string>();
        OperationClass opration = new OperationClass();
        try
        {

            string selectstatment = string.Format(@"SELECT distinct CompanyIncome_Code,UPPER(CompanyIncome_Name) 
CompanyIncome_Name,UPPER(CompanyIncome_Address)CompanyIncome_Address,UPPER(Job_Of_Company)Job_Of_Company,CompanyIncome_PhoneNo,
CompanyIncome_FaxNo,CompanyIncome_EmailID,UPPER(ServiceTax_RegNo)ServiceTax_RegNo,UPPER(Proprieter_Name)Proprieter_Name,
UPPER(Proprieter_Address)Proprieter_Address,Proprieter_MobileNo,Proprieter_EmailID,Is_Cancel_Company FROM tblCompanyIncomeMaster where Is_Cancel_Company!=1 and  Acadamic_Year={0}
", Convert.ToInt32(HttpContext.Current.Session["Year"]));// changes
            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                    ilist.Add(Convert.ToString(rows["CompanyIncome_Code"]) + "|" + Convert.ToString(rows["CompanyIncome_Name"]));

            }

        }
        catch (Exception ex)
        {
        }
        return ilist;
    }
    [WebMethod]
    public static List<string> GetExistingExpenditureDetails(string Expenditure_Name, string Companyname)
    {
        List<string> ilist = new List<string>();
        OperationClass opration = new OperationClass();
        try
        {
            string sql = string.Format("select distinct * from tblIncomeMaster where lower(ltrim(rtrim(Expenditure_Name))) like '{0}%' and Is_Cancel_Expenditure!=1 and  Acadamic_Year={1} and AccountHolderName='{2}'   ", Expenditure_Name, Convert.ToInt32(HttpContext.Current.Session["Year"]), Companyname);
            DataTable dt = opration.GetTable4Command(sql);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    ilist.Add(Convert.ToInt32(row["Expenditure_Code"]) + "|" +
                        (Convert.ToString(row["Expenditure_Name"])).ToUpper() + "|" +
                        Convert.ToString(row["Is_Cancel_Expenditure"]));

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
            string[] paramName = { "@Acadamic_Year", "@bill_id" };
            object[] paramValue = { Convert.ToInt32(HttpContext.Current.Session["Year"]), Bill_Id };
            DataTable dt = opration.GetTable("sp_BillIdDetails", paramName, paramValue);
            HttpContext.Current.Session["dt"] = dt;

            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {

                    ilist.Add(
                        Convert.ToString(row["Bill_Invoice_No"]).ToUpper() + "|" +
                        Convert.ToString(row["CompanyIncome_Code"]) + "|" +
                        Convert.ToString(row["CompanyIncome_Name"]).ToUpper() + "|" +
                        Convert.ToString(row["Date"]) + "|" +
                        Convert.ToString(row["bill_id"]) + "|" +
                        Convert.ToString(row["PettyCashType"]) + "|" +
                        Convert.ToString(row["Expenditure_Name"]) + "|" +
                        Convert.ToString(row["Product_Service"]) + "|" +
                        Convert.ToString(row["Particulars"]) + "|" +
                        Convert.ToString(row["AmountToPay"]) + "|" +
                        Convert.ToString(row["Expenditure_Code"]) + "|" +
                        Convert.ToString(row["Is_BillPaid_UnPaid"]) + "|" +
                        Convert.ToString(row["BillAmount"]) + "|" +
                        Convert.ToString(row["cgst"]) + "|" +
                        Convert.ToString(row["sgst"]) + "|" +
                        Convert.ToString(row["Amountoftds"]) + "|" +
                        Convert.ToString(row["Rate"]) + "|" +
                        Convert.ToString(row["Costradio"]) + "|" +
                        Convert.ToString(row["Noofstudent"]) + "|" +
                        Convert.ToString(row["CostAmount"]) + "|" +
                        Convert.ToString(row["For_College_School"]) + "|" +
                        Convert.ToString(row["Expenditure_Name"])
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
order by case when companycode={0} then 1
else 2 end ", Convert.ToInt32(HttpContext.Current.Session["Year"]));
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
begin Select 100  end else begin select -100 end", MonthWisedate, Year);
        strResult = operation.ExecuteScalar4Command(checkRange);
        return strResult;
    }

    [WebMethod]
    public static string Getsectionold()
    {
        string strResult = string.Empty;
        OperationClass operation = new OperationClass();

        System.Data.DataTable dt = new System.Data.DataTable();
        string qry = string.Format(@"select id, PettyCashType from tbl_PettyCashEntry where Acadamic_Year={0} ", Convert.ToInt32(HttpContext.Current.Session["Year"]));
        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);

        return strResult;
    }
    [WebMethod]
    public static string Getsection()
    {
        string strResult = string.Empty;
        OperationClass operation = new OperationClass();
        System.Data.DataTable dt = new System.Data.DataTable();
        string qry = string.Format(@"select  AccountHolderName as id,PettyCashType from tbl_PettyCashEntry where Acadamic_Year={0}  order by id ASC;", Convert.ToInt32(HttpContext.Current.Session["Year"]));
        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);

        return strResult;
    }
    [WebMethod]
    public static string ProductService()

    {
        string strResult = string.Empty;
        OperationClass operation = new OperationClass();

        System.Data.DataTable dt = new System.Data.DataTable();
        string qry = string.Format(@"select Id , Class_Name  from Enquiryclass --where Acadmic_year={0} ", Convert.ToInt32(HttpContext.Current.Session["Year"]));
        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);

        return strResult;
    }

    [WebMethod]
    public static string ViewFile(string SerialNo, string Year, string area)
    {
        try
        {
            area = area.Replace("\n", "<br>");
            OperationClass operation = new OperationClass();
            string[] paramName = { "@Acadamic_Year", "@bill_id" };
            object[] paramValue = { Convert.ToInt32(HttpContext.Current.Session["Year"]), SerialNo };
            DataTable dtview = operation.GetTable("sp_BillIdDetails", paramName, paramValue);
            if (dtview.Rows.Count > 0)
            {


                return Account_SalesEntry.Createdancepaidfeeinhtml1(dtview, "DancePaidfeeRegister", "Account Over All ExpenseReport", SerialNo, Year, area);

            }
            else
            {
                return null;
            }

        }
        catch (Exception ex)
        {
            return null;
        }

    }

    public static string Createdancepaidfeeinhtml1(DataTable dt, string FileName, string HeaderName, string SerialNo, string Year, string area)
    {
        try
        {
            DataRow client1 = dt.Rows[0];
            string accountTypeValue = client1["AccountType"].ToString();
            string accountType = "";

            if (accountTypeValue == "1")
                accountType = "Saving Account";
            else if (accountTypeValue == "2")
                accountType = "Current Account";
            else
                accountType = "N/A";  // or "N/A" default

            if (!Directory.Exists(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"])))
                Directory.CreateDirectory(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]));

            FileInfo ff = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]) + "/" + FileName + ".xls");
            FileInfo ff1 = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/") + FileName + ".html");
            if (ff.Exists)
                ff.Delete();
            if (ff1.Exists)
                ff1.Delete();
            string date;
            OperationClass operation = new OperationClass();
            DataTable MyCompanydetails = operation.GetTable4Command(string.Format(@"
   select * from tblcompanymaster where CompanyCode={0}",
        Convert.ToInt32(HttpContext.Current.Session["Year"])));

            DataRow Companydetails = MyCompanydetails.Rows[0];
            string invoiceNo = dt.Rows[0][0].ToString().ToUpper();
            string escapedInvoiceNo = invoiceNo.Replace("'", "\\'");
            StringBuilder sb = new StringBuilder();
            sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            sb.Append("<html lang='en'><head>");
            sb.Append("<meta charset='UTF-8'>");
            sb.Append("<meta name='viewport' content='width=device-width, initial-scale=1.0'>");
            sb.Append("<title>" + dt.Rows[0][0].ToString().ToUpper() + "</title>");
            sb.Append("<style>");
            sb.Append("body {margin: 0;padding: 0;font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif;background: #333;}");
            sb.Append(".container {width: 794px;margin: 40px auto;padding: 40px;background: #fff;border: 1px solid #ccc;box-shadow: 0 0 20px rgba(0,0,0,0.4);}");
            sb.Append(".header {text-align: right;} .header h2 {margin: 0;font-size: 24px;} .header p {margin: 2px 0;font-size: 12px;}.invoice-box {margin-top: 20px;}");
            sb.Append(".invoice-title { font-size: 18px;font-weight: bold;border: 1px solid #ccc;display: inline-block;padding: 5px 10px;}");
            sb.Append(".section {margin-top: 20px;} .section h4 {margin-bottom: 5px;} ");
            sb.Append("table {width: 100%;border-collapse: collapse;font-size: 14px;margin-top: 10px;}");
            sb.Append("th, td {/*border: 1px solid #ccc;padding: 8px;*/text-align: left;}.right {text-align: right;}");
            sb.Append(" .bank-details {border: 1px solid #ccc;padding: 10px;margin-top: 20px;font-size: 14px;}");
            sb.Append(" .signature-section {/*display: flex;justify-content: space-between;*/ margin-top: 40px;padding-right: 91px;}");
            sb.Append(" .signature-section img {height: 120px;}");
            sb.Append(" .footer {text-align: center;font-size: 20px;margin-top: 14px;font-family: auto;}");
            sb.Append(" .print-button {text-align: center;margin: 20px;}");
            sb.Append(" .print-button button {padding: 10px 20px;font-size: 16px; background-color: #007bff;color: white;border: none;border-radius: 4px;cursor: pointer;}");
            sb.Append(" .print-button button:hover {background-color: #0056b3;}");
            sb.Append("  @media print {body {background: white;}.print-button,body > *:not(.container) {display: none;}");
            sb.Append("@media print {.footer {position: fixed; bottom: 0;}}");

            //sb.Append("  @media print {.container {padding-left: 0px !important;padding-right: 0px !important;padding-top: 0px !important;padding-bottom: 0px !important;}.print-button {display: none; }}");
            sb.Append(" .container {margin: 0; box-shadow: none;border: none;}}");
            sb.Append(" </style>");
            sb.Append("<script src='https://cdnjs.cloudflare.com/ajax/libs/html2pdf.js/0.10.1/html2pdf.bundle.min.js'></script>");

            sb.Append(@"<script>
  

            debugger;
 
            function downloadPDF() {
         debugger;
const container = document.querySelector('.container');
    const element = document.getElementById('invoice');

    if (container && element) {
        // Backup original styles
        const originalStyle = {
            marginLeft: container.style.marginLeft,
            marginRight: container.style.marginRight,
            marginTop: container.style.marginTop,
            marginBottom: container.style.marginBottom,
            paddingLeft: container.style.paddingLeft,
            paddingRight: container.style.paddingRight,
            paddingTop: container.style.paddingTop,
            paddingBottom: container.style.paddingBottom,
            width: container.style.width,
            border: container.style.border
        };

        // Apply compact print styles
        container.style.marginLeft = '0px';
        container.style.marginRight = '0px';
        container.style.marginTop = '0px';
        container.style.marginBottom = '0px';
        container.style.paddingLeft = '0px';
        container.style.paddingRight = '0px';
        container.style.paddingTop = '0px';
        container.style.paddingBottom = '0px';
        container.style.width = '718px';
        container.style.border = 'none';

        const options = {
            margin: 0.3,
            filename: 'Invoice "" + escapedInvoiceNo + @"".pdf',
            image: { type: 'jpeg', quality: 0.98 },
            html2canvas: { scale: 2, useCORS: true },
            jsPDF: { unit: 'in', format: 'a4', orientation: 'portrait' },
            pagebreak: { mode: ['avoid-all', 'css', 'legacy'] }
        };

        html2pdf().set(options).from(element).save().then(() => {
            // Restore original style after download
            container.style.marginLeft = originalStyle.marginLeft;
            container.style.marginRight = originalStyle.marginRight;
            container.style.marginTop = originalStyle.marginTop;
            container.style.marginBottom = originalStyle.marginBottom;
            container.style.paddingLeft = originalStyle.paddingLeft;
            container.style.paddingRight = originalStyle.paddingRight;
            container.style.paddingTop = originalStyle.paddingTop;
            container.style.paddingBottom = originalStyle.paddingBottom;
            container.style.width = originalStyle.width;
            container.style.border = originalStyle.border;
        });
    }
                }





        var originalStyle = {};

    function applyPrintStyle() {
        var container = document.querySelector('.container');
        if (container) {
      
            originalStyle.paddingLeft = container.style.paddingLeft;
            originalStyle.paddingRight = container.style.paddingRight;
            originalStyle.paddingTop = container.style.paddingTop;
            originalStyle.paddingBottom = container.style.paddingBottom;

   
            container.style.paddingLeft = '5px';
            container.style.paddingRight = '0px';
            container.style.paddingTop = '0px';
            container.style.paddingBottom = '0px';

          
            window.onafterprint = function () {
                container.style.paddingLeft = originalStyle.paddingLeft;
                container.style.paddingRight = originalStyle.paddingRight;
                container.style.paddingTop = originalStyle.paddingTop;
                container.style.paddingBottom = originalStyle.paddingBottom;
            };

            window.print();
        }
    }
</script>");
            sb.Append(" </head>");
            sb.Append(" <body>");
            sb.Append("<div class='print-button'>");

            sb.Append("<button style='margin-right: 15px;' onclick='applyPrintStyle()'>");
            sb.Append("<img src='https://img.icons8.com/ios-filled/20/000000/print.png' style='vertical-align: middle; margin-right: 6px;'/>");
            sb.Append("Print Invoice</button>");

            sb.Append("<button onclick='downloadPDF()' style='background-color: #ff0000e3;'>");
            sb.Append("<img src='https://img.icons8.com/ios-filled/20/000000/export-pdf.png' style='vertical-align: middle; margin-right: 6px;'/>");
            sb.Append("Download as PDF</button>");

            sb.Append("</div>");

            //sb.Append(" <div class='container'><div class='header'><span class='invoice-title'>INVOICE</span><img style='width:160px;margin-top:0px; margin-right:15px; height:69px; padding-left:82%;' src=\"" + operation.MakeImageSrcData(HttpContext.Current.Server.MapPath("../Logo-Edusoft-ERp.jpg")) + "\"/>");

            sb.Append("<div class='container' id='invoice' >");

            sb.Append("<div class='header'>");

            sb.Append("<div style='display: flex; justify-content: space-between; align-items: center;'>");

            sb.Append("<span class='invoice-title' style='font-size: 22px;font-weight: bold;border: none;font-family: auto;'>INVOICE</span>");


            sb.Append("<img style='width:90px; height:80px;' src=\"" + client1["LogoPath"] + "\"/>");

            sb.Append("</div>");

            sb.Append("<div style='text-transform: capitalize;'>");
            sb.Append(" <Table>");
            sb.Append(" <Tr><td style='width: 35%;'>&nbsp;</td><td style='text-align: right;'><b style='font-size:20px;font-family:emoji;text-align: right;'>" + client1["PettyCashType"] + "</b></TD></TR>");
            sb.Append(" <Tr><td style='width: 40%;'>&nbsp;</td><td style='text-align: right;font-size:18px;    font-family: auto;'>" + Companydetails["Address"].ToString().ToLower() + "</TD></TR>");
            sb.Append(" <Tr><td style='width: 35%;'>&nbsp;</td><td style='text-align: right;font-size:18px;    font-family: auto;'>Contact: +91-" + Companydetails["phonenumber"].ToString().ToLower() + "</TD></TR>");
            sb.Append(" </Table>");
            sb.Append("</div>");

            sb.Append(" <div class='invoice-box'>");

            sb.Append(" <p style=' background-color: #00000036;font-family:auto;font-size: 20px;text-align: left;'><strong>&nbsp;Invoice : " + dt.Rows[0][0].ToString().ToUpper() + "</strong>  <br>");
            DateTime parsedDate;
            if (DateTime.TryParseExact(dt.Rows[0][3].ToString(), "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out parsedDate))
            {
                sb.Append(" &nbsp;Invoice Date: "
                          + parsedDate.ToString("dd/MM/yyyy")
                          + ", "
                          + parsedDate.DayOfWeek
                          + " <br> </p></div>");
            }

            sb.Append("<div class='section'>");

            DataTable Client_dt = operation.GetTable4Command(string.Format(@"
    SELECT * FROM tblCompanyIncomeMaster 
    WHERE Acadamic_Year = {0} AND CompanyIncome_Code = {1}",
                Convert.ToInt32(HttpContext.Current.Session["Year"]),
                dt.Rows[0][1]
            ));

            if (Client_dt.Rows.Count > 0)
            {
                DataRow client = Client_dt.Rows[0];

                sb.Append("<table style='font-family: auto;width: 67%;text-transform: lowercase;text-transform: capitalize;font-size: 20px;'>");
                sb.Append("<tr><td style='border: solid 0px;padding-top: 0px;padding-bottom: 0px'>Invoiced To</td></tr>");
                sb.Append("<tr><td style='border: solid 0px;padding-top: 0px;padding-bottom: 0px'><b>" + client["CompanyIncome_Name"].ToString().ToLower() + "</b></td></tr>");
                sb.Append("<tr><td style='border: solid 0px;padding-top: 0px;padding-bottom: 0px'>" + client["CompanyIncome_Address"].ToString().ToLower() + "</td></tr>");
                sb.Append("</table>");
            }
            else
            {
                sb.Append("<table><tr><td><b>Company not found</b></td></tr></table>");
            }

            sb.Append("</div>");



            sb.Append("<div class='section'>");
            sb.Append("<table style='border: solid 1px;font-size: 20px;font-family: auto;font-size: 22px;'>");
            sb.Append("<tbody><tr style='background-color: #0000009c;color: white;font-family: auto;'>");
            sb.Append("<th style='/*padding-top: 0px;padding-bottom: 0px;*/'>Description</th>");
            sb.Append("<th style='/*padding-top: 0px;padding-bottom: 0px;*/'>&nbsp;</th>");
            sb.Append("<th class='right' style='/*padding-top: 0px;padding-bottom: 0px;*/'>Payment</th>");
            sb.Append("<th style='/*padding-top: 0px;padding-bottom: 0px;*/width: 6%;'>&nbsp;</th>");
            sb.Append("</tr>");
            //sb.Append("<tr style='background-color: #0000003d;color: black;font-family: auto;font-size: 22px;'>");
            //sb.Append("<th Colspan='4' style='/*padding-top: 0px;padding-bottom: 0px;*/'>" + client1["Product_Service"] + "</th>");
            //sb.Append("</tr>");
            sb.Append("<tr style='border-top: solid 1px;    font-size: 20px;'>");
            //sb.Append("<td style='/*padding-top: 0px;padding-bottom: 0px;*/text-transform: capitalize;'>" + area.ToLower() + "</td>");
            sb.Append("<td style='/*padding-top: 0px;padding-bottom: 0px;*/'>" + area + "</td>");
            sb.Append("<td class='right' style='/*padding-top: 0px;padding-bottom: 0px;*/'>&nbsp;</td>");
            sb.Append("<td class='right' style='padding-top: 0px;padding-bottom: 0px;vertical-align:top;    font-size: 20px;'>" + client1["BillAmount"] + "</td>");
            sb.Append("</tr>");

            sb.Append("<tr style='border-top: solid 1px;background-color: #0000003d;color: black;font-family: auto;    font-size: 20px;'>");
            sb.Append("<td class='right' style='/*padding-top: 0px;padding-bottom: 0px;*/'>&nbsp;</td>");
            sb.Append("<th style='text-align: right;/*padding-top: 0px;padding-bottom: 0px;*/'>Sub Total</th>");
            sb.Append("<th class='right' style='/*padding-top: 0px;padding-bottom: 0px;*/'>" + client1["BillAmount"] + "</th>");
            sb.Append("<th class='right' style='/*padding-top: 0px;padding-bottom: 0px;*/'></th>");
            sb.Append("</tr>");


            sb.Append("<tr style='border-top: solid 1px;    font-size: 20px;'>");
            sb.Append("<td class='right' style='/*padding-top: 0px;padding-bottom: 0px;*/'>&nbsp;</td>");
            sb.Append("<td style='text-align: right;/*padding-top: 0px;padding-bottom: 0px;*/'>SGST 9%</td>");
            sb.Append("<td class='right' style='/*padding-top: 0px;padding-bottom: 0px;*/'>" + client1["cgst"] + "</td>");
            sb.Append("</tr>");

            sb.Append("<tr style='border-top: solid 1px;background-color: #0000003d;color: black;font-family: auto;    font-size: 20px;'>");
            sb.Append("<td class='right' style='/*padding-top: 0px;padding-bottom: 0px;*/'>&nbsp;</td>");
            sb.Append("<td style='text-align: right;/*padding-top: 0px;padding-bottom: 0px;*/'>CGST 9%</td>");
            sb.Append("<td class='right' style='/*padding-top: 0px;padding-bottom: 0px;*/'>" + client1["sgst"] + "</td>");
            sb.Append("<th class='right' style='/*padding-top: 0px;padding-bottom: 0px;*/'></th>");
            sb.Append("</tr>");

            sb.Append("<tr style='border-top: solid 1px;    font-size: 20px;'>");
            sb.Append("<td class='right' style='/*padding-top: 0px;padding-bottom: 0px;*/'>&nbsp;</td>");
            sb.Append("<th style='text-align: right;/*padding-top: 0px;padding-bottom: 0px;*/'>Grand Total</th>");
            sb.Append("<th class='right' style='/*padding-top: 0px;padding-bottom: 0px;*/'>" + client1["AmountToPay"] + "</th>");
            sb.Append("</tr>");

            sb.Append("</tbody></table>");
            sb.Append("</div>");

            sb.Append("<div class='bank-details' style='padding-left: 1px;/*padding-top: 0px;*/border: none;font-family: auto;padding-right: 30px;margin-top: 0px;'>");
            sb.Append("<table style='margin-top: 0px;'><tr><td><table style='margin-top: 0px;border: 1px solid black;font-size: 18px;'>");
            sb.Append("<tr><td colspan='3' style='font-size: 20px;'><b><u>Bank Account Details</u></b></td></tr>");
            sb.Append("<tr><td >Beneficiary Name</td><td >:</td><td >" + client1["PettyCashType"] + "</td></tr>");
            sb.Append("<tr><td >Bank Name</td><td >:</td><td >" + client1["Bankname"] + "</td></tr>");
            sb.Append("<tr><td >Branch</td><td >:</td><td >" + client1["Branch"] + "</td></tr>");
            sb.Append("<tr><td >Account No</td><td >:</td><td >" + client1["AccountNo"] + "</td></tr>");
            sb.Append("<tr><td >IFSC Code</td><td >:</td><td >" + client1["IFSCCode"] + "</td></tr>");
            sb.Append("<tr><td >Account Type</td><td >:</td><td >" + accountType + "</td></tr>");
            sb.Append("<tr><td >PAN No</td><td >:</td><td >" + client1["PanCardNo"] + "</td></tr>");
            sb.Append("</table></td><td><table style='margin-top: 0px;margin-top: 0px;font-size: 20px;font-family: auto;'>");

            string qrBase64 = GenerateUPIQRCode(
     client1["UpiId"] == DBNull.Value ? "" : client1["UpiId"].ToString(),
     client1["PettyCashType"] == DBNull.Value ? "" : client1["PettyCashType"].ToString(),
     client1["AmountToPay"] == DBNull.Value ? 0 : Convert.ToDecimal(client1["AmountToPay"]),
     client1["LogoPath"] == DBNull.Value ? "" : client1["LogoPath"].ToString()
 );

            //string qrBase64 = GenerateUPIQRCode("7021568828@naviaxis", "Avnish Virendra Yadav", Convert.ToDecimal(client1["AmountToPay"]));

            sb.Append("<tr><td colspan='8' style='text-align: right;'>");
            sb.Append("<img src='" + qrBase64 + "' alt='QR Code' style='height:140px;width:140px;' />");
            sb.Append("</td></tr>");


            sb.Append("<tr><td style='text-align: right;'><b>" + client1["UpiId"] + "</b></td></tr>");
            sb.Append("</table></td><tr></table>");
            sb.Append("</div>");

            sb.Append("<div style='display: flex; justify-content: space-between;'>");


            sb.Append("<div style='flex: 1; padding: 10px;margin-top: 75px;    text-align: left;font-family: auto;'>");
            sb.Append("<p style='margin: 0;font-size: 18px;'>A Product of</p>");
            sb.Append("<p style='font-weight: bold; margin: 0;font-size: 18px;'>ROBONIC INFOTECH</p>");
            sb.Append("</div>");



            sb.Append("<div style='flex: 1; padding: 10px; text-align: right;'>");
            sb.Append("<p style='margin: 0;'><strong style='font-size: 18px;font-family: auto;'>For EDUSOFTERP</strong></p>");


            sb.Append("<p style='margin: 5px 0;'>");
            sb.Append("<img style='height: 70px; vertical-align: middle; margin-right: 10px;' src=\"" + operation.MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/RoundStamp.jpeg")) + "\"/>");
            sb.Append("<img style='height: 70px; vertical-align: middle;' src=\"" + operation.MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/Signature.png")) + "\"/>");
            sb.Append("</p>");

            sb.Append("<p style='margin: 0;'><em style='font-family: auto;font-size: 18px;'>Authorized Signatory</em></p>");
            sb.Append("</div>");

            sb.Append("</div>");




            sb.Append("<div class='footer'>");

            sb.Append("www.edusofterp.in");
            sb.Append("</div>");
            sb.Append("</div>");
            sb.Append("</body></html>");
            //StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + FileName + ".html", false);
            StreamWriter sw = new StreamWriter(
    HttpContext.Current.Server.MapPath("../reportfiles/") + FileName + ".html",
    false,
    Encoding.UTF8
);

            //StreamWriter sw1 = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]) + "/" + FileName + ".html", false);
            StreamWriter sw1 = new StreamWriter(
    HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]) + "/" + FileName + ".html",
    false,
    Encoding.UTF8
);

            sw.WriteLine(sb);
            sw.Close();

            sw1.WriteLine(sb);
            sw1.Close();
            sb = null;


            return "Avnish";
        }
        catch (Exception d)
        {
            return null;
        }
    }
    public static string GenerateUPIQRCode(string upiId, string name, decimal amount, string logoPath)
    {
        string upiUrl = string.Format(@"upi://pay?pa={0}&pn={1}&am={2}&cu=INR", upiId, name, amount);

        using (QRCodeGenerator qrGenerator = new QRCodeGenerator())
        {
            QRCodeData qrCodeData = qrGenerator.CreateQrCode(upiUrl, QRCodeGenerator.ECCLevel.Q);
            using (QRCode qrCode = new QRCode(qrCodeData))
            {
                // ✅ Resolve server path safely
                string physicalLogoPath = HttpContext.Current.Server.MapPath(logoPath);

                Bitmap logo = (Bitmap)System.Drawing.Image.FromFile(physicalLogoPath);
                Bitmap qrCodeImage = qrCode.GetGraphic(20, Color.Black, Color.White, logo, 45, 18, false);

                using (MemoryStream ms = new MemoryStream())
                {
                    qrCodeImage.Save(ms, ImageFormat.Png);
                    string base64 = Convert.ToBase64String(ms.ToArray());
                    return string.Format(@"data:image/png;base64,{0}", base64);

                }
            }
        }
    }

    public void Createdancepaidfeeinhtml(DataTable dt, string FileName, string HeaderName, string SerialNo, string Year)//TRANFER CERTIFICATE/SCHOOL LEAVING CERTIFICATE
    {
        try
        {
            if (!Directory.Exists(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"])))
                Directory.CreateDirectory(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]));

            FileInfo ff = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]) + "/" + FileName + ".xls");
            FileInfo ff1 = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/") + FileName + ".html");
            if (ff.Exists)
                ff.Delete();
            if (ff1.Exists)
                ff1.Delete();
            string date;
            date = Convert.ToString(dt.Rows[0]["Contract_Start_date"]);
            StringBuilder sb = new StringBuilder();
            sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            sb.Append("<BR>");
            sb.Append("<style type='text/css'>  .outertabletoptd  { text-align: center; border: solid 1px; border-color:#000000;text-transform:capitalize; border-left:0; } ");
            //sb.Append(" .signborder { border:solid 1px; text-align: center; border-bottom:0; border-right:0;}");
            //sb.Append(" .rightborder  { border-right:solid 1px; text-align: center; }");
            sb.Append(" .bottomborder  { border-bottom:solid black 1px;  }");
            sb.Append(" .bottomtopborder  { border-bottom:solid black 1px; border-top: solid black 1px; }");
            //sb.Append(" .righttopborder  { border-top:solid 1px; border-right:solid 1px; text-align: center; }");
            //sb.Append(" .startborder  { border-top:solid 1px; border-right:0; text-align: center; border-left: }");
            sb.Append(" .topborder  { border-top:solid black 1px;}");
            //sb.Append(" .leftborder  { border-left:solid 1px; text-align: center; }");
            //sb.Append(" .lefttopborder  { border-left:solid 1px; border-top:solid 1px; text-align: center; }");
            //sb.Append(" .leftbottomborder  { border-left:solid 1px; border-bottom:solid 1px;  text-align: center; }");
            //sb.Append(" .leftbottomtopborder  { border-left:solid 1px; border-bottom:solid 1px; border-top:solid 1px;  text-align: center; }");
            //sb.Append(" .leftbottomrightborder  { border-left:solid 1px;border-right:solid 1px;border-top:solid 1px;  text-align: center; }");
            sb.Append(" .rj  { border-style: none;}");
            //sb.Append("div { border-top:solid 1px; border-bottom:solid 1px;  }");
            //sb.Append("table , tr, td, thead, tbody {page-break-inside: avoid !important;}");
            //sb.Append("thead, tbody {page-break-inside: avoid; page-break-before: always;}");


            sb.Append("</style>");

            if (dt.Rows.Count < 65536)
            {
                OperationClass operation = new OperationClass();

                DataTable dtmain = operation.GetTable4Command(string.Format(@"select distinct CompanyCode,CompanyName,phonenumber,Address,emailaddress,acadmicyear from tblcompanymaster  
	            where CompanyCode={0}", Convert.ToInt32(HttpContext.Current.Session["year"])));
                DataTable dttrust = operation.GetTable4Command(string.Format(@"select trust,schoolregistration from tblorgmaster"));
                string batch = Convert.ToString(HttpContext.Current.Session["BatchFor"]);


                //                 DataTable ranjeet = operation.GetTable4Command(string.Format(@"
                //select distinct b.Bill_Invoice_No,c.CompanyIncome_Code,c.CompanyIncome_Name,
                //CONVERT(VARCHAR(10),b.Date, 103)AS Date,b.bill_id,b.For_College_School,e.Expenditure_Name,
                //b.Particulars,b.AmountToPay,b.Expenditure_Code,b.Is_BillPaid_UnPaid,b.BillAmount,b.cgst,b.sgst,b.Amountoftds,c.Rate,Costradio,Noofstudent,CostAmount,CompanyIncome_Address,Job_Of_Company 
                //from tblsalesentry b,tblCompanyIncomeMaster c ,tblExpenditureMaster e
                //where b.Company_Expense_Code=c.CompanyIncome_Code
                //and e.Expenditure_Code=b.Expenditure_Code and b.bill_id='{0}' and b.Acadamic_Year='{1}' order by bill_id;", SerialNo,Year));

                DataTable ranjeet = operation.GetTable4Command(string.Format(@"
    select distinct b.Bill_Invoice_No,c.CompanyIncome_Code,c.CompanyIncome_Name,d.Contract_Start_date,d.Contract_End_date,
    CONVERT(VARCHAR(10),b.Date, 103)AS Date,b.bill_id,b.For_College_School,
    b.Particulars,b.AmountToPay,b.Expenditure_Code,b.Is_BillPaid_UnPaid,b.BillAmount,b.cgst,b.sgst,b.Amountoftds,c.Rate,Costradio,Noofstudent,CostAmount,CompanyIncome_Address,Job_Of_Company 
    from tblsalesentry b,tblCompanyIncomeMaster c,tblProductmaster d
    where b.Company_Expense_Code=c.CompanyIncome_Code
    --and e.Expenditure_Code=b.Expenditure_Code 
    and b.bill_id='{0}' and b.Acadamic_Year='{1}' order by bill_id;", SerialNo, Year));

                //DataTable uid = operation.GetTable4Command(string.Format(@"select uid_no from tblUidNumber where batch='{0}'", batch));
                string address = string.Empty;
                string Description = string.Empty;

                if (ranjeet.Rows.Count > 0)
                {
                    address = Convert.ToString(ranjeet.Rows[0]["CompanyIncome_Address"]);
                    Description = Convert.ToString(ranjeet.Rows[0]["Particulars"]);
                }
                else
                {

                }
                ;
                //string Collegename = Convert.ToString(dtmain.Rows[0]["CompanyName"]);
                // string DOB = Convert.ToString(dt.Rows[0]["DOB"]);
                var str = address.Split(','); string a = "", b = "";
                for (int ie = 0; ie < str.Length; ie++)
                {
                    if (ie > 2)
                        b = b + " " + str[ie];
                    else if (ie < 3)
                        a = a + " " + str[ie];
                }


                //var str1 = Description.Split(','); string c = "", d = "";
                //for (int iu = 0; iu < str.Length; iu++)
                //{
                //    if (iu > 2)
                //        d = d + " " + str1[iu];
                //    else if (iu < 3)
                //        c = c + " " + str1[iu];
                //}
                sb.Append("</br>");
                sb.Append("</br>");
                sb.Append("<header valign='top'>");
                sb.Append("<Table border='0' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Book Antiqua; width:91%; background:white;margin-left: 8%;'>");
                sb.Append("<Tr>");

                sb.Append("<Td align='left'>");
                sb.Append("<img style='width:160px;margin-top:0px; margin-right:15px; height:50px; padding-left:82%;' src=\"" + operation.MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/sit1.png")) + "\"/></td>");

                sb.Append("<Td align='right' style='margin-top:0px;' rowspan='3' colspan='3'>");
                sb.Append("<tr><td align='right'><span style='font-size:14.0pt; font-family:Book Antiqua;font-weight: bold;'>EDUSOFTERP</span></td>");
                sb.Append("<tr><td align='right'><span style='font-size:10.0pt; font-family:Book Antiqua; color:black;font-weight: bold;'>#05, Tripathi Nagar, Opp Mahakali Caves,Last Bus Stop, Mahakali Caves,");
                sb.Append("<tr><td align='right'><span style='font-size:10.0pt; font-family:Book Antiqua; color:black;font-weight: bold;'>Andheri (East), Mumbai, Maharashtra – 400 093.");
                sb.Append("<tr><td align='right'><span style='font-size:10.0pt; font-family:Book Antiqua; color:black;font-weight: bold;'>Tel.: +91-7666250540 Mob.: +91-9870 786 783");
                //sb.Append("</br>TEL NO.: 022-28353002</span></Td></Tr>");

                sb.Append("</Td></Tr></Tr></TABLE>");
                sb.Append("</header>");

                sb.Append("<Table border='1' cellspacing='0' cellpadding='4' style='font-size:10.5pt; font-family:Book Antiqua; width:100%;background:#dab8ea;' align='center' >");

                sb.Append("<tr><td style='font-weight:bold;border-style: none;font-size: 14pt; '>Invoice #" + ranjeet.Rows[0]["Bill_Invoice_No"] + "</td></tr>");
                sb.Append("<tr><td style='font-weight:bold;border-style: none;'>Invoice Date:" + ranjeet.Rows[0]["Date"] + "</td></tr>");
                sb.Append("<tr><td style='font-weight:bold;border-style: none;'></td></tr>");
                sb.Append("<tr><td style='font-weight:bold;border-style: none;'></td></tr>");
                sb.Append("</Table>");

                sb.Append("</br>");

                sb.Append("<header valign='top'>");
                sb.Append("<Table border='0' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Book Antiqua; width:91%; background:white;margin-left: 0%;'>");
                sb.Append("<Tr>");
                sb.Append("<Td align='left'>");
                sb.Append("<Td align='left' style='margin-top:0px;' rowspan='3' colspan='3'>");
                sb.Append("<tr><td align='left'><span style='font-size:13.0pt; font-family:Book Antiqua;font-weight: bold;'>Invoiced To</span></td>");
                sb.Append("<tr><td align='left'><span style='font-size:14.0pt; font-family:Book Antiqua; color:black;font-weight: bold;'>" + ranjeet.Rows[0]["CompanyIncome_Name"] + "");
                sb.Append("<tr><td align='left'><span style='font-size:10.0pt; font-family:Book Antiqua; color:black;font-weight: bold;'>" + a + ",");
                sb.Append("<tr><td align='left'><span style='font-size:10.0pt; font-family:Book Antiqua; color:black;font-weight: bold;'>" + b + ".");

                // sb.Append("<tr><td align='left'><span style='font-size:10.0pt; font-family:Book Antiqua; color:black;font-weight: bold;'>Tel.: +91-7666250540 Mob.: +91-9870 786 783");
                sb.Append("</Td></Tr></Tr></TABLE>");
                sb.Append("</header>");
                // sb.Append("</br>");
                sb.Append("</br>");


                decimal BillAmt = 0;
                BillAmt = Convert.ToDecimal(ranjeet.Rows[0]["BillAmount"]);
                sb.Append("<Table border='1' id='raaanjeet' cellspacing='0' cellpadding='4' style='font-size:10.5pt; font-family:Book Antiqua; width:100%;background:#dab8ea;' align='center' >");
                sb.Append("<tr style='background-color: #b547e8;'><td    style='font-weight:bold;text-align: center; font-size:14.0pt;width: 80%; padding-right: 69%;border-right-style: none;'>Description</td><td   style='font-weight:bold;text-align: center;font-size:14.0pt;border-left-style: none;'>Payment</td></tr>");
                //sb.Append("<tr><td  class='raj' style='font-weight:bold;text-align: left; '>" + Convert.ToString(dt.Rows[0]["Particulars"]) + "</td><td  style='font-weight:bold;text-align: center;border-left-style: none;'></td></tr>");
                sb.Append("<tr><td    style='font-weight:bold;text-align: center; font-size:14.0pt;width: 80%;padding-right: 57%;border-right-style: none;'>EdusoftERP:Edition2023</td><td   style='font-weight:bold;text-align: center;font-size:14.0pt;border-left-style: none;'>" + ranjeet.Rows[0]["BillAmount"] + "</td></tr>");
                sb.Append("<tr><td style='font-weight:bold;text-align: left;border-right-style: none;    height: 30px;'> " + Convert.ToString(dt.Rows[0]["Product_Service"]) + " </td><td  style='font-weight:bold;text-align: left;border-left-style: none;'></td></tr>");
                sb.Append("<tr><td style='font-weight:bold;text-align: left;border-right-style: none;    height: 30px;'>From " + Convert.ToString(dt.Rows[0]["Contract_Start_date"]) + " To " + Convert.ToString(dt.Rows[0]["Contract_End_date"]) + " </td><td  style='font-weight:bold;text-align: left;border-left-style: none;'></td></tr>");
                sb.Append("<tr><td style='font-weight:bold;text-align: right;    height: 20px;'>Total</td><td  style='font-weight:bold;text-align: center;border-left-style: none;'>" + ranjeet.Rows[0]["BillAmount"] + "</td></tr>");
                sb.Append("<tr><td style='font-weight:bold;text-align: right;    height: 20px;'>SGST 9 %</td><td  style='font-weight:bold;text-align: center;border-left-style: none;'>" + dt.Rows[0]["sgst"] + "</td></tr>");
                sb.Append("<tr><td style='font-weight:bold;text-align: right;    height: 20px;'>CGST 9 %</td><td  style='font-weight:bold;text-align: center;border-left-style: none;'>" + dt.Rows[0]["cgst"] + "</td></tr>");
                sb.Append("<tr><td style='font-weight:bold;text-align: right;border-right-style: none;'>Grand Total</td><td  style='font-weight:bold;text-align: center;border-left-style: none;'>" + ranjeet.Rows[0]["AmountToPay"] + "</td></tr>");
                sb.Append("<tr><td  style='font-weight:bold;text-align: left;border-right-style: none;'>In Figure: " + NumberToText(Convert.ToInt32(BillAmt), true) + " Only/- </td></tr>");
                sb.Append("</Table>");

                sb.Append("</br>");


                sb.Append("<header valign='top'>");
                sb.Append("<Table border='1' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Book Antiqua; width:100%; background:white;margin-left: 0%;'>");
                sb.Append("<Tr>");

                DataTable AccountsDetails = operation.GetTable4Command(string.Format(@"select b.BankName ,c.Branch,AccountNo,a.IFSCCode 
                                from tbl_AccountBankAccount a, TBL_ACCOUNTBANKLIST b ,tbl_AccountBankMaster c 
                                where AccountHolderName='1' and a.BankId=b.id
                                and a.Branch=c.Branch"));




                sb.Append("<Td align='left' Style='border: none;'>");

                sb.Append("<Td align='center' style='margin-top:0px;' rowspan='9' colspan='3'>");
                sb.Append("<img style='width:200px;margin-top:0px; margin-right:15px; height:200px;' src=\"" + operation.MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/qrscan.png")) + "\"/></td>");
                sb.Append("</Td>");
                sb.Append("<Td  class='rj' align='left' style='margin-top:0px;' rowspan='8' colspan='3'> </Td>");
                sb.Append("<tr><td class='rj' align='left'><span style='font-size:14.0pt; font-family:Book Antiqua;font-weight: bold;'><u>Bank Account Details</u></span></td>");
                sb.Append("<tr><td class='rj'align='left'><span style='font-size:12.0pt; font-family:Book Antiqua; color:black;font-weight: bold;'>Beneficiary Name <span style='margin-left: 11%;'>:<span>EDUSOFTERP</span></Td></Tr> ");
                sb.Append("<tr><td class='rj' align='left'><span style='font-size:12.0pt; font-family:Book Antiqua; color:black;font-weight: bold;'>Bank Name<span style='margin-left: 111px;'>:</span><span>" + Convert.ToString(AccountsDetails.Rows[0]["BankName"]) + "</span></Td></Tr>");
                sb.Append("<tr><td  class='rj'align='left'><span style='font-size:12.0pt; font-family:Book Antiqua; color:black;font-weight: bold;'>Branch<span style='margin-left: 145px;'>:</span><span>" + Convert.ToString(AccountsDetails.Rows[0]["Branch"]) + "</span></Td> </Tr>");
                sb.Append("<tr><td class='rj' align='left'><span style='font-size:12.0pt; font-family:Book Antiqua; color:black;font-weight: bold;'>Account No<span style='margin-left: 112px;'>:</span><span>" + Convert.ToString(AccountsDetails.Rows[0]["AccountNo"]) + "</span></Td></Tr>");
                sb.Append("<tr ><td class='rj'class='rj' align='left'><span style='font-size:12.0pt; font-family:Book Antiqua; color:black;font-weight: bold;'>IFSC Code<span style='margin-left: 119px;'>:</span><span>" + Convert.ToString(AccountsDetails.Rows[0]["IFSCCode"]) + "</span></Td></Tr>");
                sb.Append("<tr ><td class='rj'align='left'><span style='font-size:12.0pt; font-family:Book Antiqua; color:black;font-weight: bold;'>Account Type<span style='margin-left: 97px;'>:</span><span> CA</span></Td></Tr>");
                sb.Append("<tr><td  class='rj' align='left'><span style='font-size:12.0pt; font-family:Book Antiqua; color:black;font-weight: bold;'>PAN<span style='margin-left: 164px;'>:</span><span>ANNPM0788P</span></Td></Tr>");
                sb.Append("</Td>");
                sb.Append("</Tr></TABLE>");
                sb.Append("</header>");
                sb.Append("</Table>");
                sb.Append("</br>");


                sb.Append("<Table border='1' id='raaanjeet' cellspacing='0' cellpadding='4' style='font-size:10.5pt; font-family:Book Antiqua; width:100%;border: none;' align='center' >");
                sb.Append("<tr><td    style='font-weight:bold;text-align: RIGHT; font-size:14.0pt;width: 80%;border: none;'>For EDUSOFTERP</td></tr>");
                sb.Append("<tr><td style=' text-align:right;border: none;'><img style='width:124px;margin-top:0px; height:96px;' src=\"" + operation.MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/Stamp.png")) + "\"/> <img style='width:124px;margin-top:0px; margin-right:15px; height:96px;' src=\"" + operation.MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/Signs.png")) + "\"/></TD></tr>");
                sb.Append("<tr><td   style='font-weight:bold;text-align: right;border: none;'>Authorized Signatory</td></tr>");
                sb.Append("</Table>");




                sb.Append("</div>");


                //StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]) + "/" + FileName + ".xls", false);
                StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + FileName + ".html", false);
                StreamWriter sw1 = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]) + "/" + FileName + ".html", false);
                sw.WriteLine(sb);
                sw.Close();

                sw1.WriteLine(sb);
                sw1.Close();
                sb = null;
            }
        }
        catch (Exception d)
        {

        }
    }

    public static string NumberToText(int number, bool isUK)
    {
        if (number == 0) return "Zero";
        string and = isUK ? "and " : ""; // deals with UK or US numbering
        if (number == -2147483648) return "Minus Two Billion One Hundred " + and +
        "Forty Seven Million Four Hundred " + and + "Eighty Three Thousand " +
        "Six Hundred " + and + "Forty Eight";
        int[] num = new int[4];
        int first = 0;
        int u, h, t;
        System.Text.StringBuilder sb = new System.Text.StringBuilder();
        if (number < 0)
        {
            sb.Append("Minus ");
            number = -number;
        }
        string[] words0 = { "", "One ", "Two ", "Three ", "Four ", "Five ", "Six ", "Seven ", "Eight ", "Nine " };
        string[] words1 = { "Ten ", "Eleven ", "Twelve ", "Thirteen ", "Fourteen ", "Fifteen ", "Sixteen ", "Seventeen ", "Eighteen ", "Nineteen " };
        string[] words2 = { "Twenty ", "Thirty ", "Forty ", "Fifty ", "Sixty ", "Seventy ", "Eighty ", "Ninety " };
        string[] words3 = { "Thousand ", "Million ", "Billion " };
        num[0] = number % 1000;           // units
        num[1] = number / 1000;
        num[2] = number / 1000000;
        num[1] = num[1] - 1000 * num[2];  // thousands
        num[3] = number / 1000000000;     // billions
        num[2] = num[2] - 1000 * num[3];  // millions
        for (int i = 3; i > 0; i--)
        {
            if (num[i] != 0)
            {
                first = i;
                break;
            }
        }
        for (int i = first; i >= 0; i--)
        {
            if (num[i] == 0) continue;
            u = num[i] % 10;              // ones
            t = num[i] / 10;
            h = num[i] / 100;             // hundreds
            t = t - 10 * h;               // tens
            if (h > 0) sb.Append(words0[h] + "Hundred ");
            if (u > 0 || t > 0)
            {
                if (h > 0 || i < first) sb.Append(and);
                if (t == 0)
                    sb.Append(words0[u]);
                else if (t == 1)
                    sb.Append(words1[u]);
                else
                    sb.Append(words2[t - 2] + words0[u]);
            }
            if (i != 0) sb.Append(words3[i - 1]);
        }
        return sb.ToString().TrimEnd();
    }

}