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
using System;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.Web;
using System.Configuration;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.IO;
using System.Globalization;
using System.Text;
using System.Reflection;
using Microsoft.Office.Interop.Word;
using PdfToImage;

public partial class Account_ExpensePettyCashTransaction : System.Web.UI.Page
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

    //insert company details
    [WebMethod]
    public static string InsertupdateExpenditureDetails(List<string> ilist)
    {
        string strResult = "", attDate = "";

        OperationClass operationclass = new OperationClass();

        DateTime date = new DateTime();
        date = DateTime.ParseExact(ilist[1], "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
        attDate = date.ToString("dd/MM/yyyy");


        if (ilist[0] == "2")
        {
            //decimal convertamount = Convert.ToDecimal(ilist[2]);
            //string convertamount = operationclass.ExecuteScalar4Command(string.Format(@"select Amount from tblpettycashtransaction where and  PettyCashType={0} and  academic_year={1} ", ilist[7], Convert.ToInt32(HttpContext.Current.Session["year"])));
            //string checkprevopenbalance = operationclass.ExecuteScalar4Command(string.Format(@"select BalanceAmount  from tbl_PettyCashEntry where id ='{0}' and Acadamic_Year={1} ", ilist[7], Convert.ToInt32(HttpContext.Current.Session["year"])));
            //string updateopenbalance = operationclass.ExecuteScalar4Command(string.Format(@"update tbl_PettyCashEntry set BalanceAmount={0}+{1} where ID ='{2}' and Acadamic_Year={3}  ", checkprevopenbalance, convertamount, ilist[5], Convert.ToInt32(HttpContext.Current.Session["year"])));

            string convertamount = operationclass.ExecuteScalar4Command(string.Format(@"select ExpenseAmount from tblpettycashtransaction where ID='{0}' and  academic_year={1} ", ilist[4], Convert.ToInt32(HttpContext.Current.Session["year"])));
            string checkprevopenbalance = operationclass.ExecuteScalar4Command(string.Format(@"select BalanceAmount  from tbl_PettyCashEntry where AccountHolderName ='{0}' and Acadamic_Year={1} ", ilist[7], Convert.ToInt32(HttpContext.Current.Session["year"])));
            string updateopenbalance = operationclass.ExecuteScalar4Command(string.Format(@"update tbl_PettyCashEntry set BalanceAmount={0}+{1} where AccountHolderName ='{2}' and Acadamic_Year={3}  ", checkprevopenbalance, convertamount, ilist[7], Convert.ToInt32(HttpContext.Current.Session["year"])));
        }

        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            operationclass.AcadmicYear();
        try
        {
            string insertstatement = "";
            if (ilist[0] == "1")
            {
                insertstatement = string.Format(@"if exists( select * from  tblExpenditureMaster  where Acadamic_Year={4} and Expenditure_Code='{5}') 
begin insert into tblpettycashtransaction 
(Date,ExpenseAmount,Description,Created_On,Created_By, academic_year, Expenditure_code, Expenditure_type,PettyCashType)
  values('{0}','{1}','{2}',getdate(),{3}, {4},'{5}','{6}','{7}')
  select 100 end else begin select 150 end", attDate, ilist[2], ilist[3], HttpContext.Current.Session["UserID"], Convert.ToInt32(HttpContext.Current.Session["Year"]), ilist[5], ilist[6], ilist[7]);
            }
            else
            {
                insertstatement = string.Format(@"if exists(select * from tblpettycashtransaction where ID={0}) 
    begin update tblpettycashtransaction  
    set Date = '{1}', ExpenseAmount='{2}', Description='{3}',Modified_On= GETDATE(),
                                    Modified_By= {4}, Expenditure_type='{5}', Expenditure_code='{6}',PettyCashType='{7}'
                                    where ID={0} select 50 end else begin select 150 end ", ilist[4], attDate, ilist[2], ilist[3], HttpContext.Current.Session["UserID"], ilist[6], ilist[5], ilist[7]);
            }



            decimal convertamount = Convert.ToDecimal(ilist[2]);
            string checkprevopenbalance = operationclass.ExecuteScalar4Command(string.Format(@"select BalanceAmount  from tbl_PettyCashEntry where  AccountHolderName ='{0}' and Acadamic_Year={1} ", ilist[7], Convert.ToInt32(HttpContext.Current.Session["year"])));
            if (!String.IsNullOrEmpty(checkprevopenbalance))
            {
                string updateopenbalance = operationclass.ExecuteScalar4Command(string.Format(@"update tbl_PettyCashEntry set BalanceAmount={0}-{1} where AccountHolderName ='{2}' and Acadamic_Year={3}  ", checkprevopenbalance, convertamount, ilist[7], Convert.ToInt32(HttpContext.Current.Session["year"])));

            }            
            //  string updateopenbalance = operationclass.ExecuteScalar4Command(string.Format(@"update tbl_PettyCashEntry set BalanceAmount={0}-{1} where AccountHolderName ='{2}' and Acadamic_Year={3}  ", checkprevopenbalance, convertamount, ilist[7], Convert.ToInt32(HttpContext.Current.Session["year"])));



            strResult = operationclass.ExecuteScalar4Command(insertstatement);

        }
        catch (Exception ex)
        {
            return null;
        }
        return strResult;
    }

    [WebMethod]
    public static string fnGetExistingReceiptDetails()
    {
        string strResult = string.Empty;
        string qry = string.Empty;
        System.Data.DataTable dt = new System.Data.DataTable();
        OperationClass operation = new OperationClass();

        qry = string.Format(@"SELECT MAX(ID)+1 as ID FROM tblpettycashtransaction;");
        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);
        return strResult;
    }

    [WebMethod]
    public static List<BusinessEntities> GetExistingExpenditureDetailsforAddtable()
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            string sql = string.Format(@"select a.ID, convert(varchar,Date,103) Date,b.PettyCashType,ExpenseAmount as Amount, Description, Expenditure_type ,a.PettyCashType as PettyCashId,Expenditure_Name
                                        from tblpettycashtransaction a,tbl_PettyCashEntry b,tblExpenditureMaster c
                                        where Expenditure_type is not null and a.PettyCashType=convert(varchar(50),b.AccountHolderName) and b.acadamic_year={0}
                                        and convert(varchar(10),c.Expenditure_Code)=a.Expenditure_type
                                        order by a.Created_On", Convert.ToInt32(HttpContext.Current.Session["year"]));
            System.Data.DataTable dt = opration.GetTable4Command(sql);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();
                    bussiness.CollgCode = Convert.ToString(row["ID"]);
                    bussiness.FatherName = Convert.ToString(row["Date"]);
                    bussiness.SurName = Convert.ToString(row["Amount"]);
                    bussiness.GRNumber = Convert.ToString(row["Description"]);
                    bussiness.Period = Convert.ToString(row["PettyCashType"]);
                    bussiness.MotherMail = Convert.ToString(row["Expenditure_Name"]);
                    bussiness.Name = Convert.ToString(row["PettyCashId"]);
                    //bussiness.Name = Convert.ToString(row["Expenditure_Name"]);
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
    public static string fnGetExistingReceiptAtferSubmit()
    {
        string strResult = string.Empty;
        string qry = string.Empty;
        System.Data.DataTable dt = new System.Data.DataTable();
        OperationClass operation = new OperationClass();

        qry = string.Format(@"SELECT MAX(ID) as ID FROM tblExpenditure_Entry;");
        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);
        return strResult;
    }

    [WebMethod]
    public static List<BusinessEntities> GetExistingExpenditureDetails(int ReceptNo)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            string sql = string.Format(@"
                                        select a.ID,convert(varchar,Date,103) Date,ExpenseAmount,a.PettyCashType as PettyCashId,b.PettyCashType,Description,Expenditure_Name,
                                        Expenditure_type from tblpettycashtransaction a,tbl_PettyCashEntry b,tblExpenditureMaster c
                                         where a.ID={0}   and b.Acadamic_Year={1}
                                         and convert(varchar(10),c.Expenditure_Code)=a.Expenditure_type
                                        and a.PettyCashType=convert(varchar(10),b.AccountHolderName)", ReceptNo, Convert.ToInt32(HttpContext.Current.Session["year"]));
                                       System.Data.DataTable dt = opration.GetTable4Command(sql);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {

//                    string checkprevopenbalance = opration.ExecuteScalar4Command(string.Format(@"select BalanceAmount
//                    from tbl_PettyCashEntry where PettyCashType ='{0}'", Convert.ToString(row["PettyCashType"])));
//                    string updateopenbalance = opration.ExecuteScalar4Command(string.Format(@"update tbl_PettyCashEntry set BalanceAmount={0}+{1} where PettyCashType='{2}'", checkprevopenbalance, Convert.ToString(row["ExpenseAmount"]), Convert.ToString(row["PettyCashType"])));


                    BusinessEntities bussiness = new BusinessEntities();
                    bussiness.CollgCode = Convert.ToString(row["ID"]);
                    bussiness.FatherName = Convert.ToString(row["Date"]);
                    bussiness.SurName = Convert.ToString(row["ExpenseAmount"]);
                    bussiness.GRNumber = Convert.ToString(row["Description"]);
                    bussiness.MotherMail = Convert.ToString(row["Expenditure_Name"]);
                    bussiness.FatherMobile = Convert.ToString(row["Expenditure_type"]);
                    bussiness.Period = Convert.ToString(row["PettyCashType"]);
                    bussiness.Name = Convert.ToString(row["PettyCashId"]);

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
    public static string GetExpList(string paymenttype)
    {
        string strResult = string.Empty;
        string qry = string.Empty;
        System.Data.DataTable dtBanks = new System.Data.DataTable();
        OperationClass operation = new OperationClass();
        qry = string.Format(@"SELECT DISTINCT Expenditure_Code, Expenditure_Name FROM tblExpenditureMaster where Acadamic_Year={0} and AccountHolder='{1}' ORDER BY Expenditure_Name;", Convert.ToInt32(HttpContext.Current.Session["year"]),paymenttype);
        dtBanks = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dtBanks);

        return strResult;
    }

     [WebMethod]
    public static string GetExpenseTypeList(string std)
    {
        string strResult = string.Empty;
        string qry = string.Empty;
        System.Data.DataTable dtBanks = new System.Data.DataTable();
        OperationClass operation = new OperationClass();
        qry = string.Format(@"SELECT DISTINCT Expenditure_Code, Expenditure_Name FROM tblExpenditureMaster where Acadamic_Year={0} and AccountHolder='{1}' ORDER BY Expenditure_Name;", Convert.ToInt32(HttpContext.Current.Session["year"]), std);
        dtBanks = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dtBanks);

        return strResult;
    }

    
    [WebMethod]
    public static string GetTypeList()
    {
        string strResult = string.Empty;
        OperationClass operation = new OperationClass();
        System.Data.DataTable dt = new System.Data.DataTable();

        //string qry = string.Format(@"select ID,PettyCashType from tbl_PettyCashEntry where Acadamic_Year={0} order by id ASC;", Convert.ToInt32(HttpContext.Current.Session["year"]));
        string qry = string.Format(@"select AccountHolderName [ID],PettyCashType from tbl_PettyCashEntry where Acadamic_Year={0}  order by id ASC;", Convert.ToInt32(HttpContext.Current.Session["year"]));
        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);

        return strResult;
    }
    [WebMethod]
    public static string GetTypeList1(string std)
    {
        string strResult = string.Empty;
        OperationClass operation = new OperationClass();
        System.Data.DataTable dt = new System.Data.DataTable();
        string qry = string.Format(@"select AccountHolderName [ID],PettyCashType from tbl_PettyCashEntry 
                   where Acadamic_Year={0} and AccountHolderName != '{1}' order by id ASC;", Convert.ToInt32(HttpContext.Current.Session["year"]), std);
        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);

        return strResult;
    }



}