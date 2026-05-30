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
using System.Net;
using System.IO;
using System.Diagnostics;
using System.Xml;
using System.Text.RegularExpressions;
using System.Text;

public partial class Entry_DanceEntry : System.Web.UI.Page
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
    public static string InsertupdateDanceFee(List<string> ilist)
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
            if (ilist[21] != "null" && ilist[21] != "" && ilist[21] != "dd/MM/yyyy" && ilist[21] != null)
            {
                date = DateTime.ParseExact(ilist[21], "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                // ilist[21] = date.ToString("MM/dd/yyyy");
                var Time = DateTime.Now.ToString("HH:mm:ss");
                ilist[21] = date.ToString("MM/dd/yyyy") + ' ' + Time;
            }
            else
            {
                ilist[21] = null;
            }
            ilist[9] = Convert.ToString(ilist[9] == "null" ? "0" : ilist[9] == "" ? "0" : ilist[9]);
            string insertstatement = "";
            string sqlStudCount = string.Format(@"select count(applicant_no) from tblfeemaster where fee_type=");
            if (ilist[13] == "1")
            {
                string sqlReceiptNo = string.Format(@"select isnull(max(receipt_no),0)+1 from tblfeemaster where 
acadmic_year={0} and fee_type=10", System.Convert.ToInt32(HttpContext.Current.Session["Year"]));

                Int32 ReceiptNo = Convert.ToInt32(operationclass.ExecuteScalar4Command(sqlReceiptNo));
                insertstatement = string.Format(@"insert into tblfeemaster(
Acadmic_Year,Applicant_No,GR_Number,Batch_Code,Roll_Number,Receipt_Amount,Particulars,Fee_Type,Due_Date,Cheque_Date,Cheque_DD_No,Bank_Name,
Branch,Created_On,Created_By,Class_ID,Division,No_month_fees,ispaid,computer_fee,term_fee_II,dance_Fee,receipt_no,dance_type,penalty_amount,currency, paymentmode, Original_Created_on)
values({0},{1},'{2}','{3}',{4},{5},'{6}',{7},'{8}','{9}',{10},'{11}','{12}','{21}',{13},'{14}','{15}',{16},1,0,0,{19},{20},'{22}',{23},'{24}',{25}, getdate()) 
select {20}", Convert.ToInt32(HttpContext.Current.Session["Year"]),
  ilist[0], ilist[1], ilist[2], ilist[3], ilist[4], ilist[5], ilist[6], ilist[7], ilist[8], ilist[9], ilist[10], ilist[11],
Convert.ToInt32(HttpContext.Current.Session["UserID"]), ilist[17].Trim(), ilist[16].ToUpper(), ilist[15], ilist[18], ilist[19], ilist[20],
   ReceiptNo, ilist[21], ilist[24], ilist[23], ilist[26], ilist[27]);

                strResult = operationclass.ExecuteScalar4Command(insertstatement);

                if (Convert.ToInt32(strResult) == Convert.ToInt32(ReceiptNo))
                {
                    insertstatement = string.Format(@"update tblfeemaster set balance_amount={0} where Acadmic_Year={1} and isbounced=1 and fee_type=10 and applicant_no={2} select {3} ",
                                      ilist[14], Convert.ToInt32(HttpContext.Current.Session["Year"]), ilist[0], ReceiptNo);
                    strResult = operationclass.ExecuteScalar4Command(insertstatement);
                    //addTOSessionMobile(ilist[25],ilist[4]);
                }

                operationclass.Insert4Command(string.Format(@"if not exists(select * from tblreceiptmaster where acadmic_year={1}) 
begin insert into tblreceiptmaster (Receipt_No,acadmic_year,Created_on,Created_By) values({0},{1},getdate(),{2}) end else begin 
update tblreceiptmaster set Receipt_No={0},Modified_on=getdate(),Modified_By={2} where acadmic_year={1} end", ReceiptNo,
         Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(HttpContext.Current.Session["UserID"])));
            }
            else
            {
                insertstatement = string.Format(@"update tblfeemaster set
Acadmic_Year={0},Applicant_No={1},GR_Number='{2}',Batch_Code='{3}',Roll_Number={4},Receipt_Amount={5},Particulars='{6}',Fee_Type={7},
Due_Date='{8}',Cheque_Date='{9}',Cheque_DD_No={10},Bank_Name='{11}',Branch='{12}',Modified_On=getdate(),modified_By={13},Class_ID='{14}',
Division='{15}',No_month_fees={16},dance_Fee={20},dance_type='{22}',currency='{23}', paymentmode={24}
where receipt_no={17} AND fee_type=10 and acadmic_year={0} select {17} 
", Convert.ToInt32(HttpContext.Current.Session["Year"]), ilist[0], ilist[1], ilist[2], ilist[3], ilist[4], ilist[5], ilist[6],
 ilist[7], ilist[8], ilist[9], ilist[10], ilist[11],
Convert.ToInt32(HttpContext.Current.Session["UserID"]), ilist[17].Trim(), ilist[16].ToUpper(), ilist[15], ilist[12], ilist[18], ilist[19],
ilist[20], ilist[21], ilist[24], ilist[26], ilist[27]);
                strResult = operationclass.ExecuteScalar4Command(insertstatement);

                if (Convert.ToInt32(strResult) == Convert.ToInt32(ilist[12]))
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
            List<BusinessEntities> sectionBatchList = OperationClass.CheckSectionBatchmaster(Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(HttpContext.Current.Session["UserID"]));
            List<string> batchCodes = sectionBatchList.Select(x => x.BatchCode).Where(code => !string.IsNullOrWhiteSpace(code)).ToList();
            string BatchCodeList = "'" + string.Join("','", batchCodes) + "'";
            string sqladmission = string.Format(@"select distinct student_code code,upper(A.Name) Name,upper(a.Father_Name) Father_Name, 
upper(a.Surname) Surname,upper(a.GR_Number) GR_Number,a.Class_Name,a.batch_code,a.division,d.No_month_fees,a.Roll_Number,
isnull(a.Isdiscount,0) Isdiscount,Discount_Month ,convert(varchar(12),d.Cheque_Date,103) Chequedate,d.Cheque_DD_No,d.Bank_Name,d.currency,
d.Branch,f.Created_On,d.dance_type,e.dancefee,d.receipt_amount,isnull(d.penalty_amount,0) penalty_amount,convert(varchar(12),d.created_on,103) 'date',case when Father_Mobile_number>9  then Father_Mobile_number else '' end 'Fatherno',
case	 when Mother_Mobile_Number>9 then Mother_Mobile_Number else '' end 'Motherno',
case	 when Self_Moblie_Number>9 then Self_Moblie_Number else '' end 'Selfno' , d.paymentmode , isnull(d.balance_amount,0) balance_amount
from tbladmissionfeemaster a,tblstudentmaster c,tblfeemaster d ,tbldancefeemaster e ,tblstudentregisterfordance f
where a.applicant_type=convert(varchar,student_code) and ltrim(rtrim(a.class_name))=ltrim(rtrim(d.class_id)) and a.applicant_type=f.applicant_type and
ltrim(rtrim(f.class_name))=ltrim(rtrim(a.class_name)) and d.dance_type=e.Code and a.roll_number=d.roll_number  
and a.acadmic_year={1} and  d.receipt_no={0} and fee_type=10 and a.Batch_Code in ({2})", ReceiptNumber, Convert.ToInt32(HttpContext.Current.Session["Year"]), BatchCodeList);
            DataTable dtadmission = opration.GetTable4Command(sqladmission);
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
                    bussiness.strClass = Convert.ToString(row["Class_Name"]);
                    bussiness.BatchCode = Convert.ToString(row["batch_code"]);
                    bussiness.Division = Convert.ToString(row["division"]);
                    bussiness.dancefee = Convert.ToDecimal(row["dancefee"]);
                    bussiness.Isselected = Convert.ToBoolean(row["Isdiscount"]);
                    bussiness.DiscountMonth = Convert.ToDecimal(row["Discount_Month"]);
                    bussiness.Amount = Convert.ToDecimal(row["penalty_amount"]);
                    bussiness.GrandBalance = Convert.ToDecimal(row["balance_amount"]);
                    bussiness.GRNumber1 = Convert.ToString(row["currency"]);
                    string sph = "", fph = "", mph = "", call = "";

                    sph = Convert.ToString(row["Selfno"] == "" ? "0" : row["Selfno"] == null ? "0" : row["Selfno"]);
                    fph = Convert.ToString(row["Fatherno"] == "" ? "0" : row["Fatherno"] == null ? "0" : row["Fatherno"]);
                    mph = Convert.ToString(row["Motherno"] == "" ? "0" : row["Motherno"] == null ? "0" : row["Motherno"]);

                    call = sph != "0" && fph != "0" && mph != "0" ? call = sph + "," + fph + "," + mph :
                           sph != "0" && fph != "0" && mph == "0" ? call = sph + "," + fph :
                           sph != "0" && fph == "0" && mph != "0" ? call = sph + "," + mph :
                           sph == "0" && fph != "0" && mph != "0" ? call = fph + "," + mph : sph;
                    bussiness.SelfMobile = call;

                    bussiness.Month = Convert.ToInt32(row["No_month_fees"]);
                    bussiness.RollNumber = Convert.ToInt32(row["Roll_Number"]);
                    bussiness.PaidFee = Convert.ToDecimal(row["Receipt_Amount"]);
                    string sqlNoofMonth_fee = opration.ExecuteScalar4Command(string.Format(@"select isnull(sum(No_month_fees),0) from tblfeemaster 
where  acadmic_year={1} and  isnull(isbounced,0) !=1  and fee_type=10 and  applicant_no={0}",
                    bussiness.StudentCode, Convert.ToInt32(HttpContext.Current.Session["Year"])));

                    bussiness.PaidFeeNEW = Convert.ToDecimal(sqlNoofMonth_fee);
                    bussiness.DanceType = opration.ExecuteScalar4Command(string.Format(@"select distinct UPPER(Ltrim(Rtrim(dance_type))) from tbldancefeemaster where acadmic_year={0} and code={1}",
                           Convert.ToInt32(HttpContext.Current.Session["year"]), Convert.ToString(row["dance_type"])));

                    //bussiness.Amount = Convert.ToDecimal(row["penalty_amount"]);
                    //string period = opration.ExecuteScalar4Command(string.Format(@"select distinct duration from tbldancefeemaster where dance_type='{1}' and acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["year"]), bussiness.DanceType));
                    string period = opration.ExecuteScalar4Command(string.Format(@"select distinct duration from tbldancefeemaster 
                        where code='{1}' and acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["year"]), Convert.ToString(row["dance_type"])));
                    bussiness.Duration = Convert.ToInt32(period == "" || period == null ? "0" : period);

                    string pending = opration.ExecuteScalar4Command(string.Format(@"select isnull(No_month_fees,0) from tblfeemaster where fee_type=10 and isnull(isbounced,0)=0 and receipt_no={0} and acadmic_year={1}", ReceiptNumber, Convert.ToInt32(HttpContext.Current.Session["year"])));
                    bussiness.num = Convert.ToInt32(pending == "" ? "0" : pending == null ? "0" : pending);

                    //bussiness.ChequeNo = Convert.ToInt32(row["Cheque_DD_No"]);
                    bussiness.NativeAddress = Convert.ToString(dtadmission.Rows[0]["paymentmode"] == "" ? "1" : dtadmission.Rows[0]["paymentmode"] == DBNull.Value ? "1" : dtadmission.Rows[0]["paymentmode"]);

                    bussiness.cheque = Convert.ToString(row["Cheque_DD_No"]);
                    bussiness.BankName = Convert.ToString(row["Bank_Name"]).ToUpper() == "NULL" ? "" : Convert.ToString(row["Bank_Name"]).ToUpper();
                    bussiness.BranchName = Convert.ToString(row["Branch"]).ToUpper() == "NULL" ? "" : Convert.ToString(row["Branch"]).ToUpper();
                    bussiness.ChequeDate = Convert.ToString(row["Chequedate"]) == "01/01/1900" ? "" : Convert.ToString(row["Chequedate"]); ;
                    bussiness.CreatedDate = Convert.ToString(row["Created_On"]);
                    bussiness.Acadmicyear = Convert.ToString(row["date"]);
                    bussiness.strClass1 = Convert.ToString(row["dance_type"]);
                    string isbounce = opration.ExecuteScalar4Command(string.Format(@"select isnull(isbounced,0) from tblfeemaster  
where fee_type=10 and isbounced=1 and acadmic_year={1} and applicant_no={0}",
                    bussiness.StudentCode, Convert.ToInt32(HttpContext.Current.Session["Year"])));
                    bussiness.Caste = Convert.ToString(isbounce == "True" ? "1" : isbounce == "False" ? "0" : isbounce == "" ? "0" : isbounce == "null" ? "0" : isbounce);

                    string isbounced = opration.ExecuteScalar4Command(string.Format(@"select isnull(isbounced,0) 
from tblfeemaster  where fee_type=10 and isbounced=1 and acadmic_year={1} and applicant_no={0} and receipt_no={2}",
                    bussiness.StudentCode, Convert.ToInt32(HttpContext.Current.Session["Year"]), ReceiptNumber));

                    bussiness.SubCaste = Convert.ToString(isbounced == "True" ? "1" : isbounced == "False" ? "0" : isbounced == "" ? "0" : isbounced == "null" ? "0" : isbounced);

                    ilist.Add(bussiness);
                }
            }
        }

        catch (Exception)
        {

        }
        return ilist;
    }

    [WebMethod]
    public static List<BusinessEntities> GetDanceType()
    {
        OperationClass operation = new OperationClass();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        try
        {

            string sqlTution = string.Format(@"select distinct Code,Dance_type,DanceFee from tbldancefeemaster where acadmic_year={0}",
Convert.ToInt32(HttpContext.Current.Session["Year"]));

            DataTable dt = operation.GetTable4Command(sqlTution);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                {
                    BusinessEntities business = new BusinessEntities();
                    business.ID = Convert.ToInt32(rows["Code"]);
                    business.DanceType = Convert.ToString(rows["Dance_type"]).ToUpper();
                    business.DanceFee = Convert.ToDecimal(rows["DanceFee"]);
                    ilist.Add(business);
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
    public static List<BusinessEntities> GetdetailsOnStudentEnter(string student)
    {
        OperationClass operation = new OperationClass();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        try
        {
            string condition = "";
            if (student.Trim() != "")
            {
                if (student.ToLower() != "new")
                {
                    condition = condition + " and d.applicant_type ='" + student.ToLower().Trim() + "'";
                }
                List<BusinessEntities> sectionBatchList = OperationClass.CheckSectionBatchmaster(Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(HttpContext.Current.Session["UserID"]));
                List<string> batchCodes = sectionBatchList.Select(x => x.BatchCode).Where(code => !string.IsNullOrWhiteSpace(code)).ToList();
                string BatchCodeList = "'" + string.Join("','", batchCodes) + "'";
                string sqlTution = string.Format(@"if not exists(select distinct applicant_type from  tblStudentRegisterforDance 
where Acadmic_year={1} and applicant_type={2} and Batch_Code in ({3})) begin select 333 end else begin select distinct d.applicant_type ,upper(a.Name) Name ,upper(a.Father_Name) Father_Name, 
upper(a.Surname) Surname,upper(a.GR_Number) GR_Number,d.Class_Name,d.batch_code,a.division,d.Roll_Number,dancetype,dancefee,d.created_on,case when Father_Mobile_number>9  then Father_Mobile_number else '' end 'Fatherno',
case	 when Mother_Mobile_Number>9 then Mother_Mobile_Number else '' end 'Motherno',
case	 when Self_Moblie_Number>9 then Self_Moblie_Number else '' end 'Selfno' 
from tbladmissionfeemaster a,tblbatchmaster b,tblstudentregisterfordance d,tblstudentmaster e
where convert(varchar,a.applicant_type)=convert(varchar,d.applicant_type)  and d.gr_number=a.gr_number  and a.class_name=b.batch_for  
and a.acadmic_year=b.acadmic_year and  d.applicant_type=e.Student_Code 
and a.class_name=d.class_name and a.acadmic_year={1} and a.class_name=d.class_name  and isnull(iscancelled,0)=0 and a.Batch_Code in ({3}) {0} end",
                       condition, Convert.ToInt32(HttpContext.Current.Session["Year"]), student, BatchCodeList);

                string result = operation.ExecuteScalar4Command(sqlTution);
                if (result != "333")
                {
                    DataTable dtadmission = operation.GetTable4Command(sqlTution);
                    if (dtadmission.Rows.Count > 0)
                    {
                        foreach (DataRow row in dtadmission.Rows)
                        {
                            BusinessEntities bussiness = new BusinessEntities();
                            bussiness.StudentCode = Convert.ToString(row["applicant_type"]).ToLower();
                            bussiness.Name = Convert.ToString(row["Name"]);
                            bussiness.FatherName = Convert.ToString(row["Father_name"]);
                            bussiness.SurName = Convert.ToString(row["surname"]);
                            bussiness.GRNumber = Convert.ToString(row["GR_Number"]);
                            bussiness.strClass = Convert.ToString(row["class_Name"]);
                            bussiness.BatchCode = Convert.ToString(row["batch_code"]);
                            bussiness.Division = Convert.ToString(row["division"]);
                            bussiness.RollNumber = Convert.ToInt32(row["Roll_Number"]);
                            string sph = "", fph = "", mph = "", call = "";

                            sph = Convert.ToString(row["Selfno"] == "" ? "0" : row["Selfno"] == null ? "0" : row["Selfno"]);
                            fph = Convert.ToString(row["Fatherno"] == "" ? "0" : row["Fatherno"] == null ? "0" : row["Fatherno"]);
                            mph = Convert.ToString(row["Motherno"] == "" ? "0" : row["Motherno"] == null ? "0" : row["Motherno"]);

                            call = sph != "0" && fph != "0" && mph != "0" ? call = sph + "," + fph + "," + mph :
                                   sph != "0" && fph != "0" && mph == "0" ? call = sph + "," + fph :
                                   sph != "0" && fph == "0" && mph != "0" ? call = sph + "," + mph :
                                   sph == "0" && fph != "0" && mph != "0" ? call = fph + "," + mph : sph;
                            bussiness.SelfMobile = call;
                            string balance = operation.ExecuteScalar4Command(
                                            string.Format(@"select isnull(balance_amount,0) from tblfeemaster
                        where isbounced=1 and balance_amount!=0 and fee_type=10 and acadmic_year={0} and applicant_no={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), bussiness.StudentCode));
                            bussiness.BalanceFee = Convert.ToDecimal(balance == "" || balance == null ? "0" : balance);
                            bussiness.DanceFee = Convert.ToDecimal(row["dancefee"]);


                            bussiness.DanceType = operation.ExecuteScalar4Command(string.Format(@"select distinct UPPER(Ltrim(Rtrim(dance_type))) from tbldancefeemaster where acadmic_year={0} and code={1}",
                               Convert.ToInt32(HttpContext.Current.Session["year"]), Convert.ToString(row["dancetype"])));

                            string sqlNoofMonth_fee = operation.ExecuteScalar4Command(string.Format(@"select isnull(sum(No_month_fees),0) from tblfeemaster 
                        where  acadmic_year={1} and  isnull(isbounced,0) !=1  and fee_type=10 and  applicant_no={0}",
                            bussiness.StudentCode, Convert.ToInt32(HttpContext.Current.Session["Year"])));

                            bussiness.Dancemonth = Convert.ToInt32(sqlNoofMonth_fee == "" ? "0" : sqlNoofMonth_fee == null ? "0" : sqlNoofMonth_fee);

                            string period = operation.ExecuteScalar4Command(string.Format(@"select distinct duration from tbldancefeemaster 
                        where code='{1}' and acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["year"]), Convert.ToString(row["dancetype"])));

                            bussiness.strClass1 = Convert.ToString(row["dancetype"]);
                            bussiness.Duration = Convert.ToInt32(period == "" || period == null ? "0" : period);
                            bussiness.CreatedDate = Convert.ToString(row["created_on"]);
                            ilist.Add(bussiness);
                        }
                    }
                }
                else
                {
                    return ilist = null;
                }
            }
        }
        catch (Exception)
        {

        }
        return ilist;
    }

    [WebMethod]
    public static string DelDanceReceptCS(List<string> ilist)
    {
        OperationClass operationclass = new OperationClass();
        string strResult = "", result = "", val = "10";
        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            operationclass.AcadmicYear();
        try
        {
            //result = operationclass.SendMailAfterDeletion(ilist[1], ilist[3], ilist[6], val, ilist[0], ilist[4]);
            //if (result == "true")
            //{
            string sql = string.Format(@"if exists(select * from tblfeemaster where Applicant_no={1} and fee_type=10 and 
                    Receipt_No={0} and Acadmic_Year={3}) 
            begin delete from tblfeemaster where Receipt_No={0} and class_id='{2}' and Applicant_no={1} and Acadmic_Year={3} 
            and fee_type=10 select 100 end else begin  select 150 end", ilist[0], ilist[1],
                 ilist[5], Convert.ToInt32(HttpContext.Current.Session["Year"]), ilist[6]);

            strResult = operationclass.ExecuteScalar4Command(sql);
            //}
        }
        catch (Exception)
        {
        }
        return strResult;
    }

    [WebMethod]
    public static decimal GetDanceFees(string Dancetype)
    {
        decimal amount = 0;
        try
        {
            OperationClass operationclass = new OperationClass();

            string sql = "";

            sql = string.Format(@"select isnull(dancefee,'0.00') from tbldancefeemaster where  
                dance_type='{0}' and acadmic_year={1}", Dancetype, Convert.ToInt32(HttpContext.Current.Session["year"]));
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
    public static void ViewFile(string ReceiptNo, string month)
    {
        try
        {
            OperationClass operationclass = new OperationClass();
            Entry_DanceEntry pr = new Entry_DanceEntry();
            List<BusinessEntities> sectionBatchList = OperationClass.CheckSectionBatchmaster(Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(HttpContext.Current.Session["UserID"]));
            List<string> batchCodes = sectionBatchList.Select(x => x.BatchCode).Where(code => !string.IsNullOrWhiteSpace(code)).ToList();
            string BatchCodeList = "'" + string.Join("','", batchCodes) + "'";
            string date = operationclass.ExecuteScalar4Command(string.Format(@""));

            DataTable dt = operationclass.GetTable4Command(string.Format(@"select distinct upper(companyname) SchoolName,Receipt_no Receiptno,a.Roll_Number RollNumber,isnull(dancefee,0) dancefee,
upper(SurName+' '+Name) as 'Name',case when isnull(a.Gr_Number,0)=0 then 'N.A' else a.Gr_Number end 'GRNumber',
Applicant_no 'code',Penalty_amount, Receipt_Amount 'TotalFee',Receipt_Amount 'PaidFee',0 'Balance',convert(varchar,a.Created_On,103) date,dance_fee,No_month_fees,
Roman_Keyword 'Class',g.address,isnull(upper(c.Division),'') division,case when ltrim(rtrim(Cheque_DD_No))='null' then '0' 
else isnull(Cheque_DD_No,0) end cno,convert(varchar(12),Cheque_date,103) cdate,isnull(Bank_Name,'') bank,isnull(Branch,'') Branch,k.UserName,
case when ISNULL(a.Modified_By,'')!='' then a.Modified_By else a.Created_By end 'user' , a.currency, a.paymentmode 
 from tblfeemaster a,tblStudentRegisterforDance  b,tblcompanymaster g,tblclassmaster c,tblstudentmaster d,tblUserMaster k 
where applicant_no=student_code and a.Created_By=k.UserId and a.applicant_no=b.applicant_type and ltrim(rtrim(a.Class_ID))=ltrim(rtrim(c.Class_Name)) and 
a.division=c.division and a.acadmic_year=g.companycode and a.acadmic_year=c.acadmic_year and a.acadmic_year=c.acadmic_year and fee_type=10 and receipt_no={0} and a.acadmic_year={1} and a.Batch_Code in ({2})", ReceiptNo, Convert.ToInt32(HttpContext.Current.Session["Year"]), BatchCodeList));


            Entry_DanceEntry rsdsds = new Entry_DanceEntry();
            // HttpContext.Current.Session["FileName"] = operationclass.createTextFiledancefee(dt, "DanceFeeReceipt.txt", "Dance Fees", month);

            HttpContext.Current.Session["FileName"] = rsdsds.createTextFiledancefee(dt, "DanceFeeReceipt.txt", "Dance Fees", month);
        }

        catch (Exception m)
        {

            throw;
        }
    }

    [WebMethod]
    public static List<string> GetStudentCode(string surname)
    {
        List<string> ilist = new List<string>();
        OperationClass opration = new OperationClass();
        try
        {
            string selectstatment = string.Format(@"SELECT distinct  applicant_type,surname+' '+name+' '+father_name as 'Name',class_name,division 
FROM tblStudentRegisterforDance a,tblstudentmaster b where a.applicant_type=b.student_code and (ltrim(rtrim(surname)) like '{0}%' 
or ltrim(rtrim(applicant_type)) like '{0}%') and  a.acadmic_year={1}", surname, Convert.ToInt32(HttpContext.Current.Session["Year"]));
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
    public static void addTOSessionMobile(string data, string Amount)
    {
        try
        {
            string SMSUSER = ConfigurationManager.AppSettings["SMSUSER"].ToString();//"signumitechnology123@gmail.com";// use sender’s email id here..

            string SMSPWD = ConfigurationManager.AppSettings["SMSPWD"].ToString(); //"signum123"; // sender password here…

            string username = ConfigurationManager.AppSettings["SMSID"].ToString();

            //string url = string.Format(@"http://mainadmin.dove-sms.com/sendsms.jsp?user=" + username + "&password=" + password + "&mobiles={0}&sms={1}&senderid=" + userid + "", txtContactNo.Text, txtmessage.Text);
            string msg1 = "Day-Boarding Fee\nThank you for payment of Rs." + Amount + "/- only";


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


    public object createTextFiledancefee(DataTable dt, string FileName, string HeaderName, string month)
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
                sb.Append("<img style='width:85px; margin:0px; height:80px;' src=\"" + operation.MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/Picture3.png")) + "\"/></td>");

                sb.Append("</td>");
                sb.Append(@"<Td style='text-align:left;margin:0px; '><font style='font-size:algerian; marin:0px;'>&emsp;&emsp;&emsp;&emsp;" + HttpContext.Current.Session["trust"].ToString() + @"</font><br/>
                    <font style='font-size:11.0pt;text-align:center; font-family:cooper black; marin:0px; color:blue;'>" + Convert.ToString(dt.Rows[0]["SchoolName"]) + "</font></Td>");
                sb.Append("<tr><Td style='word-wrap: break-word; margin-top:0px; text-align:center;'>" + System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(Convert.ToString(a)) + "</Td></Tr>");
                sb.Append("<tr><Td style='word-wrap: break-word; margin-top:0px; text-align:center;'>" + System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(Convert.ToString(b)) + "</Td></Tr>");
                sb.Append("</td></tr></Table>");
                sb.Append("</header>");
                sb.Append("<Table align='center'><tr><td><font style='font-size:12.0pt; font-family:calibri;color:red'> RECEIPT(DAY BOARDING)</font></td></tr></Table>");
                sb.Append("<table align='center' cellSpacing='0' cellPadding='0'><tr><td colspan='3'>_____________________________________________________________________</td></tr>");
                //sb.Append("<tr><td><font style='font-size:11.0pt; font-family:Times New Roman'>Academic Year&nbsp;:" + "&nbsp;&nbsp;" + Convert.ToString(HttpContext.Current.Session["acadmicyear"]) + "</font></td>");
                //sb.Append(@"<td colspan='2' style='width:30%'><font style='font-size:11.0pt; font-family:Times New Roman;' align='left'>&emsp;&emsp;&emsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&emsp;&emsp;&emsp;Date&emsp;&emsp;&emsp;&nbsp;&nbsp;:&nbsp;" + Convert.ToString(dt.Rows[0]["date"]) + "</font></td></tr>");
                //sb.Append("<td colspan='2' width='30%'><font style='font-size:11.0pt; font-family:Times New Roman' color:red;>Receipt No&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;:&nbsp;&nbsp;" + "&nbsp;&nbsp;" + Convert.ToString(dt.Rows[0]["ReceiptNo"]) + "&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;Student Code&nbsp;:&nbsp;" + Convert.ToString(dt.Rows[0]["code"]) + "</font></td>");
                //sb.Append("<tr><td colspan='3'><font style='font-size:11.0pt; font-family:Times New Roman';>Student's Name&nbsp;&nbsp;&nbsp;:" + "&nbsp;&nbsp;" + Convert.ToString(dt.Rows[0]["Name"]) + "</font></td></tr>");
                //sb.Append("<tr><td colspan='2' style='width:30%'><font style='font-size:11.0pt; font-family:Times New Roman'>Class&emsp;&emsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;:&nbsp;&nbsp;" + Convert.ToString(dt.Rows[0]["class"]) + "&emsp;&emsp; &emsp; &emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp; Division&emsp; &emsp;:&nbsp;" + Convert.ToString(dt.Rows[0]["division"]) + "</font></td></tr>");

                //sb.Append("<tr><td style='font-size:14.0pt; ' colspan='2'>&nbsp;Acadmic Year &emsp;:&nbsp;" + Convert.ToString(HttpContext.Current.Session["acadmicyear"]) + "</td><td style='width:18%; font-size:14.0pt; '>Date &emsp;&emsp;&nbsp;&nbsp;:&nbsp;" + Convert.ToString(dt.Rows[0]["date"]) + "</td>");
                sb.Append("<tr><td style='font-size:14.0pt;' colspan='4'>&nbsp;Academic Year&nbsp;&nbsp;&nbsp;&nbsp;:&nbsp;" + Convert.ToString(HttpContext.Current.Session["acadmicyear"]) + "&emsp;&emsp;&nbsp;Date&emsp;&emsp;&emsp;&nbsp;&nbsp;&nbsp;:" + Convert.ToString(dt.Rows[0]["date"]) + "</td>");
                sb.Append("</tr>");
                // sb.Append("<tr><td style='font-size:14.0pt; ' colspan='2'>&nbsp;Receipt No &emsp;&emsp;&nbsp;:&nbsp;" + Convert.ToString(dt.Rows[0]["ReceiptNo"]) + "</td><td style='width:189px; font-size:14.0pt; '>Student Code &nbsp;:&nbsp;" + Convert.ToString(dt.Rows[0]["code"]) + "</td></tr>");
                sb.Append("<tr><td style='font-size:14.0pt; ' colspan='1'>&nbsp;Receipt No &emsp;&emsp;&nbsp;:&nbsp;" + Convert.ToString(dt.Rows[0]["ReceiptNo"]) + "</td><td style='font-size:14.0pt;'colspan='2'>&emsp;&emsp;&emsp;&emsp;Student Code&nbsp;:&nbsp;" + Convert.ToString(dt.Rows[0]["code"]) + "</td></tr>");
                // sb.Append("<tr><td style='font-size:14.0pt; ' colspan='3'>&nbsp;Student's Name &nbsp;&emsp;:&nbsp;" + Convert.ToString(dt.Rows[0]["Name"]) + "</td></tr>");
                sb.Append("<tr><td style='font-size:13.0pt; ' colspan='3'>&nbsp;Student's Name&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;:&nbsp;&nbsp;" + Convert.ToString(dt.Rows[0]["Name"]) + "</td></tr>");
                sb.Append("<tr><td style='font-size:12.0pt;'colspan='4' >&nbsp;Class &emsp;&emsp;&emsp;&emsp;&emsp;&emsp;:&nbsp;&nbsp;" + Convert.ToString(dt.Rows[0]["class"]) + "&emsp;&emsp;&emsp;&nbsp;&nbsp;Division&emsp;&emsp;&emsp;&nbsp;&nbsp;&nbsp;:&nbsp;" + Convert.ToString(dt.Rows[0]["division"]) + "</td></tr>");

                sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td></tr>");
                sb.Append("<tr><td><font style='font-size:11.0pt; font-family:Times New Roman;'>Sr No.&nbsp;&emsp;</font>");
                sb.Append("<span style='width:15px;'></span>");
                sb.Append("<font style='font-size:11.0pt; font-family:Times New Roman;'>Particulars </font>");
                sb.Append("</td><td style='width:30%'>");
                sb.Append("<font style='font-size:11.0pt; font-family:Times New Roman;'>&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;Amount(Rs.)</font></td></tr>");
                //sb.Append("<tr><td colspan='2' style='font-size:14.0pt;'>&nbsp;Sr No. &emsp;Particular's</td><td style='font-size:14.0pt; width:200px;'>Amount(Rs.)</td></tr>");

                sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td></tr>");
                Int32 i = 1;
                decimal totalAmount = 0;

                if (Convert.ToString(dt.Rows[0]["Dance_Fee"]) != "" && Convert.ToString(dt.Rows[0]["Dance_Fee"]) != "" && Convert.ToString(dt.Rows[0]["Dance_Fee"]) != "0" && Convert.ToString(dt.Rows[0]["Dance_Fee"]) != "0.00")
                {
                    sb.Append("<tr><td style='width:30%'><font style='font-size:11.0pt; font-family:Times New Roman'>" + i + "</font>");
                    sb.Append("<span style='width:15px'></span>");
                    sb.Append("<font style='font-size:11.0pt; font-family:Times New Roman'>.&emsp;Day Boarding Fee</font></td>");
                    sb.Append("<td  style='width:10%; text-align:right;'>");
                   // sb.Append("<font style='font-size:11.0pt; font-family:Times New Roman; margin-right:142;'>" + month + "</font>");
                    sb.Append("<font style='font-size:10.0pt; font-family:Times New Roman; margin-right:70;'>" + Convert.ToDecimal(Convert.ToDecimal(dt.Rows[0]["Dance_Fee"]) * Convert.ToInt32(dt.Rows[0]["No_Month_Fees"])) + "</font>");
                    sb.Append("</td><td  style='width:30%;'>  </td></tr>");
                    totalAmount += Convert.ToDecimal(Convert.ToDecimal(dt.Rows[0]["Dance_Fee"]) * Convert.ToInt32(dt.Rows[0]["No_Month_Fees"]));
                    i++;
                }
                if (Convert.ToString(dt.Rows[0]["Penalty_amount"]) != "" && Convert.ToString(dt.Rows[0]["Penalty_amount"]) != "" && Convert.ToString(dt.Rows[0]["Penalty_amount"]) != "0" && Convert.ToString(dt.Rows[0]["Penalty_amount"]) != "0.00")
                {
                    sb.Append("<tr><td style='width:30%;'><font style='font-size:11.0pt; font-family:Times New Roman'>" + " " + "</font>");
                    sb.Append("<span style='width:15px'></span>");
                    sb.Append("<font style='font-size:11.0pt; font-family:Times New Roman'>&nbsp;&nbsp;&nbsp;Penalty Fee</font></td>");
                    sb.Append("<td  style='width:10%; text-align:right;'>");
                    sb.Append("<font style='font-size:11.0pt; font-family:Times New Roman; margin-right:70;'>" + Convert.ToString(dt.Rows[0]["Penalty_Amount"]).PadLeft(10, ' ') + "</font>");
                    sb.Append("</td><td  style='width:30%;'>  </td></tr>");
                    totalAmount += Convert.ToDecimal(dt.Rows[0]["Penalty_amount"]);
                }
                sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td></tr>");
                sb.Append("<tr><td style='width:30%'><font style='font-size:11.0pt; font-family:Times New Roman'>Fee Paid:</font></td>");
                sb.Append("<td  style='width:10%; text-align:right;'><font style='font-size:11.0pt; font-family:Times New Roman; margin-right:92; '>&emsp;&emsp;&emsp;&emsp;" + Convert.ToString(totalAmount.ToString().Contains(".") == false ? totalAmount.ToString() + ".00" : totalAmount.ToString()).PadLeft(10, ' ') + "</font></td></tr>");
                //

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
                    sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td><tr>");
                    sb.Append("<tr><td style='width:30%'><font style='font-size:11pt; font-family:Times New Roman'>Payment Mode:&nbsp;&nbsp;&nbsp;CASH</font></td></tr>");
                }

                sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td></tr>");

                if (Convert.ToString(dt.Rows[0]["paymentmode"]) == "2")
                {
                    sb.Append("<tr style='height:15px;'></tr>");
                    sb.Append("<tr><td colspan='3' style='width:30%'>");
                    sb.Append("<font style='font-size:14.0pt; font-family:Book Antiqua; color:#0de88d;'>");
                    sb.Append("Note: If Cheque Bounced, Penalty will be Rs.500/-");
                    sb.Append("</font></td></tr>");
                }

                sb.Append("<tr><td style='width:30%; height:126px;'></td></tr>");

                sb.Append("<tr>");

                /* ===== Left Side ===== */
                sb.Append("<td style='width:50%; font-size:14pt; font-family:Times New Roman;'>");
                sb.Append("Generated By: " + Convert.ToString(HttpContext.Current.Session["UserName"]));
                sb.Append("</td>");

                /* ===== Right Side ===== */
                sb.Append("<td style='width:50%; text-align:center;'>");

                /* --- Receiver Text (First Line) --- */
                string imagePath = HttpContext.Current.Server.MapPath("../Images/RoundStamp.jpeg");

                if (File.Exists(imagePath))
                {
                    sb.Append("<div style='margin-top:-35%;'>");
                    sb.Append("<img style='width:80px; height:80px; margin-left: 76%;' src=\"" + operation.MakeImageSrcData(imagePath) + "\"/>");
                    sb.Append("</div>");
                }
                sb.Append("<div style='white-space:nowrap; font-size:14pt; font-family:Times New Roman;margin-left: 58%;'>");
                sb.Append("Receiver's Signature");
                sb.Append("</div>");

                /* --- Stamp Image (Below Text) --- */


                sb.Append("</td>");
                sb.Append("</tr>");
                sb.Append("</table>");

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
