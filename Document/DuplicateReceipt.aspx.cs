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
using System.Text;
using System.IO;
using System.Globalization;

public partial class Document_DuplicateReceipt : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        //if (Session["UserName"] == null)
        //{
        //    Response.Redirect("~/frmlogin.aspx", false);
        //    return;
        //}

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
    public static List<BusinessEntities> Getsearchdetails(string gprnumber, string studentname, string jointdate, string surname, string studentid)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            string selectstatment = "", condition = "";

            if (gprnumber != "")
            {
                condition = condition + " and  gr_number='" + gprnumber + "'";
            }
            if (studentname != "")
            {
                condition = condition + " and  name='" + studentname + "'";
            }
            if (surname != "")
            {
                condition = condition + " and  SurName='" + surname + "'";
            }
            if (jointdate != "")
            {
                DateTime datajoint = new DateTime();

                datajoint = DateTime.ParseExact(jointdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                jointdate = datajoint.ToString("MM/dd/yyyy");

                condition = condition + " and  DATEDIFF(D,CONVERT(VARCHAR(10),a.created_on,101),'" + jointdate + "') = 0";
            }

            if (studentid != "")
            {
                condition = condition + " and  Applicant_Type='" + studentid + "'";
            }

            selectstatment = string.Format(@"SELECT distinct ROW_NUMBER() OVER (ORDER BY Receipt_No) AS Sr,Applicant_Type 'Code',
Roll_Number 'RN', Upper(SurName)+' '+upper(Name)+' '+Upper(Father_Name) as 'Name',Gr_Number GR,convert(varchar,b.Roman_Keyword)+' - '+a.Division as 'Standard',convert(varchar(12),Admission_Date,103) as 'Admission Date',
            IsCancelled 'InActive',Receipt_No 'Receipt No'
            FROM  tbladmissionfeemaster a,tblclassmaster b where a.IsCancelled=0 and a.Acadmic_Year=b.Acadmic_year and a.division=b.division and a.Class_name=b.Class_name and a.Acadmic_Year={1} {0}", condition, Convert.ToInt32(HttpContext.Current.Session["Year"]));

            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                HttpContext.Current.Session["dt"] = dt;
                foreach (DataRow rows in dt.Rows)
                {
                    BusinessEntities business = new BusinessEntities();
                    business.ReceiptNo = Convert.ToInt32(rows["Receipt No"]);
                    business.RollNumber = Convert.ToInt32(rows["RN"]);
                    business.StudentCode = Convert.ToString(rows["Code"]);
                    business.Name = Convert.ToString(rows["Name"]);
                    business.Date = Convert.ToString(rows["Admission Date"]);
                    business.GRNumber = Convert.ToString(rows["GR"]);
                    business.Division = Convert.ToString(rows["Standard"]);
                    if (Convert.ToInt32(rows["InActive"]) == 0)
                    {
                        business.Status = "Active";
                    }
                    else
                        business.Status = "Inactive";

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
    public static List<string> getgrnumber(string grnumber)
    {
        OperationClass oc = new OperationClass();
        List<string> ilist = new List<string>();
        try
        {
            string select = string.Format(@"Select distinct gr_number from tbladmissionfeemaster WHERE GR_Number is not null and 
GR_Number<>'' and Acadmic_Year={0} and gr_number like '{1}%'", Convert.ToInt32(HttpContext.Current.Session["Year"]), grnumber);
            DataTable dt = oc.GetTable4Command(select);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                    ilist.Add(Convert.ToString(rows["GR_Number"]));
            }
        }
        catch (Exception ex)
        { }
        return ilist;
    }

    [WebMethod]
    public static List<string> getName(string name)
    {

        List<string> ilist = new List<string>();
        OperationClass operation = new OperationClass();
        try
        {
            DataTable dt = operation.GetTable4Command(string.Format(@"select Distinct Name From tbladmissionfeemaster where  Acadmic_Year={0} and isnull(iscancelled,0)=0 and lower(name) like '{1}%'", Convert.ToInt32(HttpContext.Current.Session["Year"]), name));
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                    ilist.Add(Convert.ToString(rows["Name"]));
            }
        }
        catch (Exception ex)
        {
        }
        return ilist;
    }

    [WebMethod]
    public static List<string> getSurName(string surname)
    {

        List<string> ilist = new List<string>();
        OperationClass operation = new OperationClass();
        try
        {
            DataTable dt = operation.GetTable4Command(string.Format(@"select Distinct SurName From tbladmissionfeemaster where Acadmic_Year={0} and isnull(iscancelled,0)=0 and lower(surname) like '{1}%'", Convert.ToInt32(HttpContext.Current.Session["Year"]), surname));
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                    ilist.Add(Convert.ToString(rows["SurName"]));
            }
        }
        catch (Exception ex)
        {
        }
        return ilist;
    }

    [WebMethod]
    public static List<string> getStudentCode(string studentcode)
    {

        List<string> ilist = new List<string>();
        OperationClass operation = new OperationClass();
        try
        {
            DataTable dt = operation.GetTable4Command(string.Format(@"select Distinct Applicant_Type From tbladmissionfeemaster where Acadmic_Year={0} and isnull(iscancelled,0)=0 and lower(applicant_type) like '{1}%'", Convert.ToInt32(HttpContext.Current.Session["Year"]), studentcode));
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                    ilist.Add(Convert.ToString(rows["Applicant_Type"]));
            }
        }
        catch (Exception ex)
        {
        }
        return ilist;
    }

    [WebMethod]
    public static List<BusinessEntities> FeeDetails(string studentCode, string Receipt)
    {
        OperationClass operation = new OperationClass();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        DataTable dtrow = new DataTable();
        try
        {
            string selectstatement = "";
            if (studentCode == "" || studentCode.ToUpper() == "NEW")
            {
                selectstatement = string.Format(@"select distinct receipt_no 'Receipt No',gr_number 'GR No',
applicant_type Studentcode,surname+' '+name+' '+father_name as 'Name',fee_paid 'Amount',acadmicyear 'Year',convert(varchar,a.Created_On,103) 'Date','AF' 'Fee Type',BatchCode,a.created_on,isnull(istransfer,0) istransfer,a.Acadmic_Year,Roman_Keyword std,a.division,1 fee_type,a.id,isnull(No_Month_Fees,0) 'noofmonth',
case when paymentmode=2 then 'Cheque' when paymentmode=3 then 'Online' when paymentmode=4 then 'Pay Order' 
when paymentmode=1 then 'Card' else 'Cash' end paymentmode from tbladmissionfeemaster a,tblbatchmaster b, tblcompanymaster c ,tblclassmaster d
where a.batch_id=b.batch_id and a.Acadmic_Year = c.CompanyCode and fee_paid != '0.00' AND  a.class_id=d.class_id and a.acadmic_year={0} and Receipt_No={1}
", Convert.ToInt32(HttpContext.Current.Session["Year"]), Receipt);
            }
            else
            {
                //                selectstatement = string.Format(@"
                //select distinct convert(varchar,applicant_no) Studentcode,receipt_no 'Receipt No','2' tables,a.gr_number 'GR No',a.computer_fee,Nofocompmonth,
                //a.id,(select  isnull(month(created_on),'') from tblstudentregisterforbus where Acadmic_Year={0} and applicant_type='{1}')'rdate',
                //(select isnull(month(created_on),0) from tblstudentregisterfordance where Acadmic_Year={0} and applicant_type='{1}')'ddate',c.noofcomputermonth comp,0,
                //surname+' '+name+' '+father_name as 'Name',receipt_amount 'Amount' ,acadmicyear 'Year',
                //convert(varchar,a.Created_On,103) 'Date',
                //case 
                //     when Fee_Type=9 then 'FEE'
                //     when Fee_Type=10 then 'DF'
                //     when Fee_Type=11 then 'BF'
                //     when Fee_Type=3 then 'COMPUTER'
                //END	 'Fee Type',c.BatchCode,a.created_on, 0 istransfer,a.Acadmic_Year,Roman_Keyword std,a.division,Fee_Type,a.id,isnull(No_Month_Fees,0) 'noofmonth',
                //case when paymentmode=2 then 'Cheque' when paymentmode=3 then 'Online' when paymentmode=4 then 'Pay Order' 
                //when paymentmode=5 then 'UPI' else 'Cash' end paymentmode
                //from tblfeemaster a,tblstudentmaster b, tblbatchmaster c,tblcompanymaster d,tblclassmaster e
                //where a.applicant_no =convert(varchar, b.Student_Code)  and a.Acadmic_Year=d.CompanyCode   
                //and c.Acadmic_Year=e.Acadmic_year and a.Acadmic_Year=c.Acadmic_Year and
                //a.class_id=e.class_name and fee_type in(3,9,10,11) and c.batch_for=e.class_name and a.acadmic_year={0} and applicant_no='{1}' ",
                //                        Convert.ToInt32(HttpContext.Current.Session["Year"]), studentCode);


                selectstatement = string.Format(@"
select distinct convert(varchar,applicant_no) Studentcode,receipt_no 'Receipt No','2' tables,a.gr_number 'GR No',isnull(a.computer_fee,0)computer_fee,Nofocompmonth,
a.id,(select  isnull(month(created_on),'') from tblstudentregisterforbus where Acadmic_Year=31 and applicant_type='65')'rdate',
(select isnull(month(created_on),0) from tblstudentregisterfordance where Acadmic_Year=31 and applicant_type='65')'ddate',c.noofcomputermonth comp,0,
surname+' '+name+' '+father_name as 'Name',receipt_amount 'Amount' ,acadmicyear 'Year',
convert(varchar,a.Created_On,103) 'Date',
case 
     when Fee_Type=9 then 'FEE'
     when Fee_Type=10 then 'DF'
     when Fee_Type=11 then 'BUS'
     when Fee_Type=3 then 'COMPUTER'
     when Fee_Type=14 then 'OF' 
     when Fee_Type=5 then 'UF' 
     when Fee_Type=6 then 'BF' 
     --when Fee_Type=7 then 'MF' 
END	 'Fee Type',c.BatchCode,a.created_on, 0 istransfer,a.Acadmic_Year,Roman_Keyword std,a.division,Fee_Type,a.id,isnull(No_Month_Fees,0) 'noofmonth',
case when paymentmode=2 then 'Cheque' when paymentmode=3 then 'Online' when paymentmode=4 then 'Pay Order' 
when paymentmode=5 then 'UPI' else 'Cash' end paymentmode
from tblfeemaster a,tblstudentmaster b, tblbatchmaster c,tblcompanymaster d,tblclassmaster e
where a.applicant_no =convert(varchar, b.Student_Code)  and a.Acadmic_Year=d.CompanyCode   
and c.Acadmic_Year=e.Acadmic_year and a.Acadmic_Year=c.Acadmic_Year and
a.class_id=e.class_name and fee_type in(3,9,10,11,14,5,6) and c.batch_for=e.class_name and a.acadmic_year={0} and applicant_no='{1}'",
                        Convert.ToInt32(HttpContext.Current.Session["Year"]), studentCode);




            }
            DataTable dtfees = operation.GetTable4Command(selectstatement);

            if (dtfees.Rows.Count > 0)
            {
                DataTable data = new DataTable();
                string str = "", str1 = "";
                data = dtfees.Clone();
                HttpContext.Current.Session["dt"] = dtfees;
                int count = 1;
                decimal totalAmount = 0;
                BusinessEntities bussiness = null;
                foreach (DataRow row in dtfees.Rows)
                {
                    bussiness = new BusinessEntities();
                    bussiness.SrNo = count;
                    bussiness.Date = Convert.ToString(row["date"]);

                    bussiness.Acadmicyear = Convert.ToString(row["year"]).ToUpper();
                    bussiness.ReceiptNo = Convert.ToInt16(row["receipt no"]);
                    bussiness.strClass = Convert.ToString(row["division"]) == "" ? Convert.ToString(row["std"]) : Convert.ToString(row["std"]) + "-" + Convert.ToString(row["division"]);

                    bussiness.BatchCode = Convert.ToString(row["BatchCode"]);
                    bussiness.Publication = Convert.ToString(row["paymentmode"]);
                    bussiness.GRNumber = Convert.ToString(row["Gr No"]).ToUpper();
                    bussiness.PaidFee = Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);
                    totalAmount += Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);

                    bussiness.Name = Convert.ToString(row["Name"]).ToUpper();
                    bussiness.StudentCode = Convert.ToString(row["studentcode"]).ToUpper();
                    bussiness.Remarks = Convert.ToString(row["fee type"]);
                    bussiness.Remark1 = Convert.ToString(row["fee_type"]);
                    bussiness.TotalFee = totalAmount;

                    string Month = "", Months = "";

                    #region month
                    if (Convert.ToString(row["fee_type"]) == "9")
                    {
                        Int32 intMonth = 0;

                        string previousmonth = operation.ExecuteScalar4Command(
string.Format(@"select isnull(No_Month_Fees,0)
 from tblstudentmaster a,tbladmissionfeemaster b,tblbatchmaster c where b.batch_code=c.batchcode and b.class_name=c.batch_for and 
convert(varchar,student_code)=applicant_type and ispassed=0 and b.acadmic_year={1} and isnull(iscancelled,0)=0 and b.acadmic_year=c.acadmic_year and 
student_code={0}", row["studentcode"], Convert.ToInt32(HttpContext.Current.Session["Year"])));

                        string NoofMonth_fee = operation.ExecuteScalar4Command(
    string.Format(@"select sum(No_Month_Fees)from tblfeemaster where applicant_no='{0}' and fee_type=9 and acadmic_year={1} and id<{2}", row["studentcode"], Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(row["Id"])));

                        Int32 PMonth = Convert.ToInt32(previousmonth == "" ? "0" : previousmonth) + Convert.ToInt32(NoofMonth_fee == "" ? "0" : NoofMonth_fee) + 1;

                        if (Convert.ToInt32(row["tables"]) == 2)
                            intMonth = Convert.ToInt32(row["noofmonth"]) - 1;
                        else
                            intMonth = 0;

                        str1 = Convert.ToString(operation.GetMMonth(PMonth.ToString()));
                        str = Convert.ToString(operation.GetMMonth((PMonth + intMonth).ToString()));
                        if (str1 != str)
                            Month = str1 + "-" + str;
                        else
                            Month = str1;

                    }
                    #endregion

                    #region computer
                    if (Convert.ToInt32(row["computer_fee"]) > 0)
                    {
                        Int32 intMonths = 0, PMonth = 0; string str2 = "", str21 = "";

                        string previousmonth = operation.ExecuteScalar4Command(
string.Format(@"select isnull(b.noofcomputermonth,0)
 from tblstudentmaster a,tbladmissionfeemaster b,tblbatchmaster c where b.batch_code=c.batchcode and b.class_name=c.batch_for and 
convert(varchar,student_code)=applicant_type and b.acadmic_year={1} and isnull(iscancelled,0)=0 and b.acadmic_year=c.acadmic_year and 
student_code={0}", row["studentcode"], Convert.ToInt32(HttpContext.Current.Session["Year"])));

                        string NoofMonth_fee = operation.ExecuteScalar4Command(
    string.Format(@"select sum(Nofocompmonth)from tblfeemaster where applicant_no='{0}' and fee_type=9 and acadmic_year={1} and id<{2}", row["studentcode"], Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(row["Id"])));

                        if (Convert.ToInt32(row["comp"]) == 1)
                        {
                            intMonths = Convert.ToInt32(row["Nofocompmonth"]) * 1 - 1;
                            PMonth = Convert.ToInt32(Convert.ToInt32(previousmonth == "" ? "0" : previousmonth) + Convert.ToInt32(NoofMonth_fee == "" ? "0" : NoofMonth_fee)) * 1 + 1;
                        }
                        else if (Convert.ToInt32(row["comp"]) == 2)
                        {
                            intMonths = Convert.ToInt32(row["Nofocompmonth"]) * 3 - 1;
                            PMonth = Convert.ToInt32(Convert.ToInt32(previousmonth == "" ? "0" : previousmonth) + Convert.ToInt32(NoofMonth_fee == "" ? "0" : NoofMonth_fee)) * 3 + 1;
                        }
                        else if (Convert.ToInt32(row["comp"]) == 3)
                        {
                            intMonths = Convert.ToInt32(row["Nofocompmonth"]) * 6 - 1;
                            PMonth = Convert.ToInt32(Convert.ToInt32(previousmonth == "" ? "0" : previousmonth) + Convert.ToInt32(NoofMonth_fee == "" ? "0" : NoofMonth_fee)) * 6 + 1;
                        }
                        else if (Convert.ToInt32(row["comp"]) == 4)
                        {
                            intMonths = Convert.ToInt32(row["Nofocompmonth"]) * 12 - 1;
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

                    #region
                    else if (Convert.ToString(row["fee_type"]) == "10")
                    {
                        Int32 intMonth = 0, a = 0, b = 0;

                        string NoofMonth_fee = operation.ExecuteScalar4Command(
   string.Format(@"select sum(No_Month_Fees)from tblfeemaster where applicant_no='{0}' and fee_type=10 and acadmic_year={1} and id<{2}",
   row["studentcode"], Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(row["Id"])));

                        Int32 PMonth = Convert.ToInt32(row["ddate"]) + Convert.ToInt32(NoofMonth_fee == "" ? "0" : NoofMonth_fee);

                        string strmon = operation.ExecuteScalar4Command(
   string.Format(@"select sum(No_Month_Fees)from tblfeemaster where applicant_no='{0}' and fee_type=10 and acadmic_year={1} and id={2}",
   row["studentcode"], Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(row["Id"])));

                        Int32 Dmonth = Convert.ToInt32(strmon == "" ? "0" : strmon);

                        if (PMonth > 12)
                            b = PMonth - 12;
                        else
                            b = PMonth;

                        Int32 total = Convert.ToInt32(Dmonth) + Convert.ToInt32(PMonth);
                        for (int i = PMonth; i < total; i++)
                        {
                            if (Convert.ToInt32(i) > 12)
                                a = i - 12;
                            else
                                a = i;
                        }
                        str1 = Convert.ToString(operation.GetMonthDan(b.ToString()));
                        str = Convert.ToString(operation.GetMonthDan(a.ToString()));
                        if (str1 != str)
                            Month = str1 + "-" + str;
                        else
                            Month = str1;
                    }
                    #endregion

                    #region

                    if (Convert.ToString(row["fee_type"]) == "11")
                    {
                        Int32 intMonth = 0, a = 0, b = 0;

                        string NoofMonth_fee = operation.ExecuteScalar4Command(
   string.Format(@"select sum(No_Month_Fees)from tblfeemaster where applicant_no='{0}' and fee_type=11 and acadmic_year={1} and id<{2}",
   row["studentcode"], Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(row["Id"])));

                        Int32 PMonth = Convert.ToInt32(row["rdate"]) + Convert.ToInt32(NoofMonth_fee == "" ? "0" : NoofMonth_fee);

                        string strmon = operation.ExecuteScalar4Command(
   string.Format(@"select sum(No_Month_Fees)from tblfeemaster where applicant_no='{0}' and fee_type=11 and acadmic_year={1} and id={2}",
   row["studentcode"], Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(row["Id"])));

                        Int32 Dmonth = Convert.ToInt32(strmon == "" ? "0" : strmon);

                        if (PMonth > 12)
                            b = PMonth - 12;
                        else
                            b = PMonth;

                        Int32 total = Convert.ToInt32(Dmonth) + Convert.ToInt32(PMonth);
                        for (int i = PMonth; i < total; i++)
                        {
                            if (Convert.ToInt32(i) > 12)
                                a = i - 12;
                            else
                                a = i;
                        }
                        str1 = Convert.ToString(operation.GetMonthDan(b.ToString()));
                        str = Convert.ToString(operation.GetMonthDan(a.ToString()));
                        if (str1 != str)
                            Month = str1 + "-" + str;
                        else
                            Month = str1;
                    }

                    #endregion
                    #region

                    if (Convert.ToString(row["fee_type"]) == "14")
                    {
                        Int32 intMonth = 0, a = 0, b = 0;

                        string NoofMonth_fee = operation.ExecuteScalar4Command(
   string.Format(@"select sum(No_Month_Fees)from tblfeemaster where applicant_no='{0}' and fee_type=14 and acadmic_year={1} and id<{2}",
   row["studentcode"], Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(row["Id"])));

                        Int32 PMonth = Convert.ToInt32(row["rdate"]) + Convert.ToInt32(NoofMonth_fee == "" ? "0" : NoofMonth_fee);

                        string strmon = operation.ExecuteScalar4Command(
   string.Format(@"select sum(No_Month_Fees)from tblfeemaster where applicant_no='{0}' and fee_type=14 and acadmic_year={1} and id={2}",
   row["studentcode"], Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(row["Id"])));

                        Int32 Dmonth = Convert.ToInt32(strmon == "" ? "0" : strmon);

                        if (PMonth > 12)
                            b = PMonth - 12;
                        else
                            b = PMonth;

                        Int32 total = Convert.ToInt32(Dmonth) + Convert.ToInt32(PMonth);
                        for (int i = PMonth; i < total; i++)
                        {
                            if (Convert.ToInt32(i) > 12)
                                a = i - 12;
                            else
                                a = i;
                        }
                        str1 = Convert.ToString(operation.GetMonthDan(b.ToString()));
                        str = Convert.ToString(operation.GetMonthDan(a.ToString()));
                        if (str1 != str)
                            Month = str1 + "-" + str;
                        else
                            Month = str1;
                    }

                    #endregion

                    #region

                    if (Convert.ToString(row["fee_type"]) == "5")
                    {
                        Int32 intMonth = 0, a = 0, b = 0;

                        string NoofMonth_fee = operation.ExecuteScalar4Command(
   string.Format(@"select sum(No_Month_Fees)from tblfeemaster where applicant_no='{0}' and fee_type=5 and acadmic_year={1} and id<{2}",
   row["studentcode"], Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(row["Id"])));

                        Int32 PMonth = Convert.ToInt32(row["rdate"]) + Convert.ToInt32(NoofMonth_fee == "" ? "0" : NoofMonth_fee);

                        string strmon = operation.ExecuteScalar4Command(
   string.Format(@"select sum(No_Month_Fees)from tblfeemaster where applicant_no='{0}' and fee_type=5 and acadmic_year={1} and id={2}",
   row["studentcode"], Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(row["Id"])));

                        Int32 Dmonth = Convert.ToInt32(strmon == "" ? "0" : strmon);

                        if (PMonth > 12)
                            b = PMonth - 12;
                        else
                            b = PMonth;

                        Int32 total = Convert.ToInt32(Dmonth) + Convert.ToInt32(PMonth);
                        for (int i = PMonth; i < total; i++)
                        {
                            if (Convert.ToInt32(i) > 12)
                                a = i - 12;
                            else
                                a = i;
                        }
                        str1 = Convert.ToString(operation.GetMonthDan(b.ToString()));
                        str = Convert.ToString(operation.GetMonthDan(a.ToString()));
                        if (str1 != str)
                            Month = str1 + "-" + str;
                        else
                            Month = str1;
                    }

                    #endregion

                    #region

                    if (Convert.ToString(row["fee_type"]) == "6")
                    {
                        Int32 intMonth = 0, a = 0, b = 0;

                        string NoofMonth_fee = operation.ExecuteScalar4Command(
   string.Format(@"select sum(No_Month_Fees)from tblfeemaster where applicant_no='{0}' and fee_type=6 and acadmic_year={1} and id<{2}",
   row["studentcode"], Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(row["Id"])));

                        Int32 PMonth = Convert.ToInt32(row["rdate"]) + Convert.ToInt32(NoofMonth_fee == "" ? "0" : NoofMonth_fee);

                        string strmon = operation.ExecuteScalar4Command(
   string.Format(@"select sum(No_Month_Fees)from tblfeemaster where applicant_no='{0}' and fee_type=6 and acadmic_year={1} and id={2}",
   row["studentcode"], Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(row["Id"])));

                        Int32 Dmonth = Convert.ToInt32(strmon == "" ? "0" : strmon);

                        if (PMonth > 12)
                            b = PMonth - 12;
                        else
                            b = PMonth;

                        Int32 total = Convert.ToInt32(Dmonth) + Convert.ToInt32(PMonth);
                        for (int i = PMonth; i < total; i++)
                        {
                            if (Convert.ToInt32(i) > 12)
                                a = i - 12;
                            else
                                a = i;
                        }
                        str1 = Convert.ToString(operation.GetMonthDan(b.ToString()));
                        str = Convert.ToString(operation.GetMonthDan(a.ToString()));
                        if (str1 != str)
                            Month = str1 + "-" + str;
                        else
                            Month = str1;
                    }

                    #endregion

                    bussiness.Remark2 = Month.ToUpper();
                    bussiness.Source = str1.ToUpper();
                    bussiness.Destination = str.ToUpper();
                    bussiness.Address = Months.ToUpper();
                    data.ImportRow(row);
                    ilist.Add(bussiness);
                    count++;

                }
                dtrow = data;
            }

        }
        catch (Exception)
        {
            return null;
        }
        return ilist;
    }

    [WebMethod]
    public static void ViewFile(string ReceiptNo, string month, Int32 Type, string Cmonth)
    {
        try
        {
            DataTable dt = new DataTable();
            OperationClass operationclass = new OperationClass();       
            Document_DuplicateReceipt pr = new Document_DuplicateReceipt();
            string Month = "";


            if (Convert.ToInt32(Type) == 9)
            {
                DataTable dtPaymentmode = operationclass.GetTable4Command(string.Format(@"select *  from tblfeemaster where  fee_type=9  and paymentmode=3  and receipt_no={0} and acadmic_year={1}",
                                                                     ReceiptNo, Convert.ToInt32(HttpContext.Current.Session["Year"])));

                if (dtPaymentmode.Rows.Count > 0)
                {
                    dt = operationclass.GetTable4Command(string.Format(@"select distinct a.Receipt_no Receiptno,Applicant_no 'code',upper(d.SurName+' '+d.Name+' '+d.Father_Name) as 'Name',
a.Roll_Number RollNumber,case when isnull(a.Gr_Number,0)=0 then 'N.A' else a.Gr_Number end 'GRNumber',a.batch_code,Roman_Keyword 'Class',isnull(upper(a.Division),'') division,isnull(latefee,0) latefee,
case when ltrim(rtrim(a.Cheque_DD_No))='null' then '0' else isnull(a.Cheque_DD_No,0) end cno,convert(varchar(12),a.Cheque_date,103) cdate,isnull(a.term_fee_I,0) term_fee_I,isnull(a.term_fee_II,0) term_fee_II,a.month_fee,
isnull(a.computer_fee,0) computer_fee,ISNULL(a.ExamFee,0) ExamFee,isnull(a.installmentfee,0) installmentfee,a.No_Month_Fees,ISNULL(a.Nofocompmonth,0) Noofcompmonth,Receipt_Amount 'TotalFee',Receipt_Amount 'PaidFee',
0 'Balance',convert(varchar,a.Created_On,103) date,a.Penalty_Amount,b.month_fee 'MonthFee',isnull(a.Bank_Name,'') bank,isnull(a.Branch,'') Branch, d.Name as UserName,upper(companyname) SchoolName,
g.address,case when ISNULL(a.Modified_By,'')!='' then a.Modified_By else a.Created_By end 'user' ,a.Discount, a.currency, a.paymentmode, 
isnull(p.total_fee,0) 'batchtotal', a.ID, b.noofcomputermonth comp,Fee_Type
from tblfeemaster a,tblbatchmaster b,tblcompanymaster g,tblclassmaster c,tblstudentmaster d, tbladmissionfeemaster p 
where applicant_no=student_code and a.Created_By=a.applicant_no and b.Acadmic_Year=c.Acadmic_Year and a.Acadmic_Year=b.Acadmic_Year and a.class_id=b.batch_for and  
a.acadmic_year=g.companycode and a.Class_ID=c.Class_name and fee_type=9 and convert(varchar,a.applicant_no)=p.applicant_type and a.acadmic_year=p.acadmic_year and 
a.receipt_no={0} and a.acadmic_year={1}", ReceiptNo, Convert.ToInt32(HttpContext.Current.Session["Year"]), Type));
                }

                else
                {
                    dt = operationclass.GetTable4Command(string.Format(@"select distinct a.Receipt_no Receiptno,Applicant_no 'code',upper(d.SurName+' '+d.Name+' '+d.Father_Name) as 'Name',
a.Roll_Number RollNumber,case when isnull(a.Gr_Number,0)=0 then 'N.A' else a.Gr_Number end 'GRNumber',a.batch_code,Roman_Keyword 'Class',isnull(upper(a.Division),'') division,isnull(latefee,0) latefee,
case when ltrim(rtrim(a.Cheque_DD_No))='null' then '0' else isnull(a.Cheque_DD_No,0) end cno,convert(varchar(12),a.Cheque_date,103) cdate,isnull(a.term_fee_I,0) term_fee_I,isnull(a.term_fee_II,0) term_fee_II,a.month_fee,
isnull(a.computer_fee,0) computer_fee,ISNULL(a.ExamFee,0) ExamFee,isnull(a.installmentfee,0) installmentfee,a.No_Month_Fees,ISNULL(a.Nofocompmonth,0) Noofcompmonth,Receipt_Amount 'TotalFee',Receipt_Amount 'PaidFee',
0 'Balance',convert(varchar,a.Created_On,103) date,a.Penalty_Amount,b.month_fee 'MonthFee',isnull(a.Bank_Name,'') bank,isnull(a.Branch,'') Branch,k.UserName,upper(companyname) SchoolName,
g.address,case when ISNULL(a.Modified_By,'')!='' then a.Modified_By else a.Created_By end 'user' ,a.Discount, a.currency, a.paymentmode, 
isnull(p.total_fee,0) 'batchtotal', a.ID, b.noofcomputermonth comp,Fee_Type
from tblfeemaster a,tblbatchmaster b,tblcompanymaster g,tblclassmaster c,tblstudentmaster d,tblUserMaster k , tbladmissionfeemaster p 
where applicant_no=student_code and a.Created_By=k.UserId and b.Acadmic_Year=c.Acadmic_Year and a.Acadmic_Year=b.Acadmic_Year and a.class_id=b.batch_for and  
a.acadmic_year=g.companycode and a.Class_ID=c.Class_name and fee_type=9 and convert(varchar,a.applicant_no)=p.applicant_type and a.acadmic_year=p.acadmic_year and 
a.receipt_no={0} and a.acadmic_year={1}", ReceiptNo, Convert.ToInt32(HttpContext.Current.Session["Year"]), Type));
                }
                HttpContext.Current.Session["FileName"] = pr.createTextFileFeeReceipt(dt, "TuitionFeeReceipt", "Duplicate Tuition Fees", month, Cmonth);
            }

            if (Convert.ToInt32(Type) == 3)
            {
                DataTable dtPaymentmode = operationclass.GetTable4Command(string.Format(@"select *  from tblfeemaster where  fee_type=3  and paymentmode=3  and receipt_no={0} and acadmic_year={1}",
                                                                   ReceiptNo, Convert.ToInt32(HttpContext.Current.Session["Year"])));

                if (dtPaymentmode.Rows.Count > 0)
                {
                    dt = operationclass.GetTable4Command(string.Format(@"select distinct Receipt_no Receiptno,Applicant_no 'code',upper(SurName+' '+Name+' '+Father_Name) as 'Name',
a.Roll_Number RollNumber,case when isnull(a.Gr_Number,0)=0 then 'N.A' else a.Gr_Number end 'GRNumber',batch_code,Roman_Keyword 'Class',isnull(upper(a.Division),'') division,isnull(latefee,0) latefee,
case when ltrim(rtrim(Cheque_DD_No))='null' then '0' else isnull(Cheque_DD_No,0) end cno,convert(varchar(12),Cheque_date,103) cdate,isnull(a.term_fee_I,0) term_fee_I,isnull(a.term_fee_II,0) term_fee_II,a.month_fee,
isnull(a.computer_fee,0) computer_fee,ISNULL(a.ExamFee,0) ExamFee,isnull(a.installmentfee,0) installmentfee,No_Month_Fees,ISNULL(a.Nofocompmonth,0) Noofcompmonth,Receipt_Amount 'TotalFee',Receipt_Amount 'PaidFee',
0 'Balance',convert(varchar,a.Created_On,103) date,Penalty_Amount,b.month_fee 'MonthFee',isnull(Bank_Name,'') bank,isnull(Branch,'') Branch,Name as UserName,upper(companyname) SchoolName,
g.address,case when ISNULL(a.Modified_By,'')!='' then a.Modified_By else a.Created_By end 'user' ,a.Discount, a.currency, a.paymentmode
from tblfeemaster a,tblbatchmaster b,tblcompanymaster g,tblclassmaster c,tblstudentmaster d
where applicant_no=student_code and a.Created_By=a.applicant_no and b.Acadmic_Year=c.Acadmic_Year and a.Acadmic_Year=b.Acadmic_Year and a.class_id=b.batch_for and  
a.acadmic_year=g.companycode and a.Class_ID=c.Class_name and fee_type=3 and 
receipt_no={0} and a.acadmic_year={1}", ReceiptNo, Convert.ToInt32(HttpContext.Current.Session["Year"]), Type));
                }
                else
                {
                    dt = operationclass.GetTable4Command(string.Format(@"select distinct Receipt_no Receiptno,Applicant_no 'code',upper(SurName+' '+Name+' '+Father_Name) as 'Name',
a.Roll_Number RollNumber,case when isnull(a.Gr_Number,0)=0 then 'N.A' else a.Gr_Number end 'GRNumber',batch_code,Roman_Keyword 'Class',isnull(upper(a.Division),'') division,isnull(latefee,0) latefee,
case when ltrim(rtrim(Cheque_DD_No))='null' then '0' else isnull(Cheque_DD_No,0) end cno,convert(varchar(12),Cheque_date,103) cdate,isnull(a.term_fee_I,0) term_fee_I,isnull(a.term_fee_II,0) term_fee_II,a.month_fee,
isnull(a.computer_fee,0) computer_fee,ISNULL(a.ExamFee,0) ExamFee,isnull(a.installmentfee,0) installmentfee,No_Month_Fees,ISNULL(a.Nofocompmonth,0) Noofcompmonth,Receipt_Amount 'TotalFee',Receipt_Amount 'PaidFee',
0 'Balance',convert(varchar,a.Created_On,103) date,Penalty_Amount,b.month_fee 'MonthFee',isnull(Bank_Name,'') bank,isnull(Branch,'') Branch,k.UserName,upper(companyname) SchoolName,
g.address,case when ISNULL(a.Modified_By,'')!='' then a.Modified_By else a.Created_By end 'user' ,a.Discount, a.currency, a.paymentmode
from tblfeemaster a,tblbatchmaster b,tblcompanymaster g,tblclassmaster c,tblstudentmaster d,tblUserMaster k 
where applicant_no=student_code and a.Created_By=k.UserId and b.Acadmic_Year=c.Acadmic_Year and a.Acadmic_Year=b.Acadmic_Year and a.class_id=b.batch_for and  
a.acadmic_year=g.companycode and a.Class_ID=c.Class_name and fee_type=3 and 
receipt_no={0} and a.acadmic_year={1}", ReceiptNo, Convert.ToInt32(HttpContext.Current.Session["Year"]), Type));
                }
                HttpContext.Current.Session["FileName"] = pr.createTextFileCompReceipt(dt, "ComputerFeeReceipt", "Duplicate Computer Fees", month, Cmonth);
            }

            if (Convert.ToInt32(Type) == 11)
            {
                dt = operationclass.GetTable4Command(string.Format(@"select distinct upper(companyname) SchoolName,Receipt_no Receiptno,a.Roll_Number RollNumber,
upper(SurName+' '+Name+' '+Father_Name) as 'Name',case when isnull(a.Gr_Number,0)=0 then 'N.A' else a.Gr_Number end 'GRNumber',Bus_Fee,
Applicant_no 'code', Receipt_Amount 'TotalFee',Receipt_Amount 'PaidFee',0 'Balance',convert(varchar,a.Created_On,103) date,g.address,isnull(busfee,0) busfee,
Roman_Keyword 'Class',Penalty_Amount,no_month_fees 'danceMonth',isnull(upper(a.Division),'') division,month(b.created_on) 'rdate',
No_Month_Fees,case when ltrim(rtrim(Cheque_DD_No))='null' then '0' else isnull(Cheque_DD_No,0) end cno,convert(varchar(12),Cheque_date,103) cdate,
isnull(Bank_Name,'') bank,isnull(Branch,'') Branch, k.UserName,case when ISNULL(a.Modified_By,'')!='' then a.Modified_By else a.Created_By end 'user'
from tblfeemaster a,tblstudentregisterforbus b,tblcompanymaster g,tblclassmaster c,tblstudentmaster d,tblUserMaster k  
where applicant_no=student_code and a.Created_By=k.UserId and b.Acadmic_Year=c.Acadmic_Year and a.Acadmic_Year=b.Acadmic_year 
and a.class_id=b.class_name and a.Class_ID=c.Class_name and fee_type=11 and receipt_no={0} and a.acadmic_year={1}",
                           ReceiptNo, Convert.ToInt32(HttpContext.Current.Session["Year"])));

                HttpContext.Current.Session["FileName"] = operationclass.createTextFilebusfee(dt, "busfeereceipt.txt", "Duplicate Bus Fees", month);
            }
            if (Convert.ToInt32(Type) == 10)
            {
                dt = operationclass.GetTable4Command(string.Format(@"select distinct upper(companyname) SchoolName,Receipt_no Receiptno,a.Roll_Number RollNumber,
upper(SurName+' '+Name+' '+Father_Name) as 'Name',case when isnull(a.Gr_Number,0)=0 then 'N.A' else a.Gr_Number end 'GRNumber',Dance_Fee,
Applicant_no 'code', Receipt_Amount 'TotalFee',Receipt_Amount 'PaidFee',0 'Balance',convert(varchar,a.Created_On,103) date,g.address,isnull(dancefee,0) dancefee,
Roman_Keyword 'Class',Penalty_Amount,no_month_fees 'danceMonth',isnull(upper(a.Division),'') division,month(b.created_on) 'rdate',
No_Month_Fees,case when ltrim(rtrim(Cheque_DD_No))='null' then '0' else isnull(Cheque_DD_No,0) end cno,convert(varchar(12),Cheque_date,103) cdate,
isnull(Bank_Name,'') bank,isnull(Branch,'') Branch,k.UserName,case when ISNULL(a.Modified_By,'')!='' then a.Modified_By else a.Created_By end 'user' 
from tblfeemaster a,tblstudentregisterfordance b,tblcompanymaster g,tblUserMaster k,tblclassmaster c,
tblstudentmaster d 
where applicant_no=student_code and a.Created_By=k.UserId and a.acadmic_year=c.acadmic_year and 
a.Acadmic_Year=g.CompanyCode and a.class_id=b.class_name and a.Class_ID=c.Class_name and fee_type=10 and 
receipt_no={0} and a.acadmic_year={1}", ReceiptNo, Convert.ToInt32(HttpContext.Current.Session["Year"])));

                HttpContext.Current.Session["FileName"] = operationclass.createTextFiledancefee(dt, "DanceFeeReceipt.txt", "Duplicate Day Boarding Fees", month);
            }
            if (Convert.ToInt32(Type) == 14)
            {
                dt = operationclass.GetTable4Command(string.Format(@"select distinct upper(companyname) SchoolName,Receipt_no Receiptno,a.Roll_Number RollNumber,
upper(SurName+' '+Name+' '+Father_Name) as 'Name',case when isnull(a.Gr_Number,0)=0 then 'N.A' else a.Gr_Number end 'GRNumber',other_fee,
Applicant_no 'code', Receipt_Amount 'TotalFee',Receipt_Amount 'PaidFee',0 'Balance',convert(varchar,a.Created_On,103) date,g.address,isnull(other_fee,0) other_fee,
Roman_Keyword 'Class',Penalty_Amount,no_month_fees 'danceMonth',isnull(upper(a.Division),'') division,month(b.created_on) 'rdate',
No_Month_Fees,case when ltrim(rtrim(Cheque_DD_No))='null' then '0' else isnull(Cheque_DD_No,0) end cno,convert(varchar(12),Cheque_date,103) cdate,
isnull(Bank_Name,'') bank,isnull(Branch,'') Branch,k.UserName,case when ISNULL(a.Modified_By,'')!='' then a.Modified_By else a.Created_By end 'user' 
from tblfeemaster a,tblstudentregisterfordance b,tblcompanymaster g,tblUserMaster k,tblclassmaster c,
tblstudentmaster d 
where applicant_no=student_code and a.Created_By=k.UserId and a.acadmic_year=c.acadmic_year and 
a.Acadmic_Year=g.CompanyCode and a.class_id=b.class_name and a.Class_ID=c.Class_name and fee_type=14 and 
receipt_no={0} and a.acadmic_year={1}", ReceiptNo, Convert.ToInt32(HttpContext.Current.Session["Year"])));

                HttpContext.Current.Session["FileName"] = operationclass.createTextFileOtherfee(dt, "OtherFeeReceipt.txt", "Duplicate Other Fees", month);
               
            }

            if (Convert.ToInt32(Type) == 5)
            {
                dt = operationclass.GetTable4Command(string.Format(@"select distinct upper(companyname) SchoolName,Receipt_no Receiptno,a.Roll_Number RollNumber,
upper(SurName+' '+Name+' '+Father_Name) as 'Name',case when isnull(a.Gr_Number,0)=0 then 'N.A' else a.Gr_Number end 'GRNumber',uniform_fee,
Applicant_no 'code', Receipt_Amount 'TotalFee',Receipt_Amount 'PaidFee',0 'Balance',convert(varchar,a.Created_On,103) date,g.address,isnull(uniform_fee,0) uniform_fee,
Roman_Keyword 'Class',Penalty_Amount,no_month_fees 'uniformmonth',isnull(upper(a.Division),'') division,month(b.created_on) 'rdate',
No_Month_Fees,case when ltrim(rtrim(Cheque_DD_No))='null' then '0' else isnull(Cheque_DD_No,0) end cno,convert(varchar(12),Cheque_date,103) cdate,
isnull(Bank_Name,'') bank,isnull(Branch,'') Branch,k.UserName,case when ISNULL(a.Modified_By,'')!='' then a.Modified_By else a.Created_By end 'user' 
from tblfeemaster a,tblstudentregisterfordance b,tblcompanymaster g,tblUserMaster k,tblclassmaster c,
tblstudentmaster d 
where applicant_no=student_code and a.Created_By=k.UserId and a.acadmic_year=c.acadmic_year and 
a.Acadmic_Year=g.CompanyCode and a.class_id=b.class_name and a.Class_ID=c.Class_name and fee_type=5 and 
receipt_no={0} and a.acadmic_year={1}", ReceiptNo, Convert.ToInt32(HttpContext.Current.Session["Year"])));

                HttpContext.Current.Session["FileName"] = operationclass.createTextFileUniofee(dt, "UniformFeeReceipt", "Duplicate Uniform Fees", month);
            }

            if (Convert.ToInt32(Type) == 6)
            {
                dt = operationclass.GetTable4Command(string.Format(@"select distinct upper(companyname) SchoolName,Receipt_no Receiptno,a.Roll_Number RollNumber,
upper(SurName+' '+Name+' '+Father_Name) as 'Name',case when isnull(a.Gr_Number,0)=0 then 'N.A' else a.Gr_Number end 'GRNumber',book_fee,
Applicant_no 'code', Receipt_Amount 'TotalFee',Receipt_Amount 'PaidFee',0 'Balance',convert(varchar,a.Created_On,103) date,g.address,isnull(book_fee,0) book_fee,
Roman_Keyword 'Class',Penalty_Amount,no_month_fees 'bookMonth',isnull(upper(a.Division),'') division,month(b.created_on) 'rdate',
No_Month_Fees,case when ltrim(rtrim(Cheque_DD_No))='null' then '0' else isnull(Cheque_DD_No,0) end cno,convert(varchar(12),Cheque_date,103) cdate,
isnull(Bank_Name,'') bank,isnull(Branch,'') Branch,k.UserName,case when ISNULL(a.Modified_By,'')!='' then a.Modified_By else a.Created_By end 'user' 
from tblfeemaster a,tblstudentregisterfordance b,tblcompanymaster g,tblUserMaster k,tblclassmaster c,
tblstudentmaster d 
where applicant_no=student_code and a.Created_By=k.UserId and a.acadmic_year=c.acadmic_year and 
a.Acadmic_Year=g.CompanyCode and a.class_id=b.class_name and a.Class_ID=c.Class_name and fee_type=6 and 
receipt_no={0} and a.acadmic_year={1}", ReceiptNo, Convert.ToInt32(HttpContext.Current.Session["Year"])));

                HttpContext.Current.Session["FileName"] = operationclass.createTextFileBookfee(dt, "BookFeeReceipt.txt", "Duplicate Book Fees", month);
            }          
        }
        catch (Exception)
        {
            throw;
        }
    }



    public object createTextFileFeeReceipt(DataTable dt, string FileName, string HeaderName, string Tmonth, string Cmonth)
    {
        try
        {
            OperationClass operation = new OperationClass();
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
                //                if (Convert.ToString(dt.Rows[0]["computer_fee"]) != "0.00")
                //                {

                //                    sb.Append(@"<Td style='text-align:center;margin:0px; '><font style='font-size:algerian; marin:0px;'></font><br/>
                //<font style='font-size:12.0pt; color:blue; font-family:cooper black; marin:0px;'>DATATECH COMPUTER ACADEMY</font></Td>");
                //                    sb.Append("<tr><Td style='word-wrap: break-word; margin-top:0px; text-align:center;'>2, MAGAN MAHAL, SIR M.V.ROAD MUMBAI, ANDHERI(E), MUMBAI - 400 069</Td></Tr>");


                //                }

                //                else
                {


                    sb.Append("<img style='width:85px; margin:0px; height:80px;' src=\"" + operation.MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/Picture3.png")) + "\"/></td>");

                    sb.Append("<Td align='left' style='padding-left: 50px;'>");
                    // sb.Append("<span style='font-size:13px;'>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;SHREE SANATAN DHARAM EDUCATION SOCIETY (REGD.)</span><br/>");
                    sb.Append("<span style='font-size:18px; font-family:Book Antiqua; color:#03789c;'><b>" + orgdt.Rows[0]["Orgname"] + "</b></span></td>");
                    // sb.Append("<tr><Td style='word-wrap: break-word; margin-top:0px; text-align:left; color:#03789c;   padding-left: 50px;'>" + System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(Convert.ToString(a)) + "</Td></Tr>");
                    sb.Append("<tr><Td style='word-wrap: break-word; margin-top:0px; text-align:left; color:#03789c;   padding-left: 50px;'>" + orgdt.Rows[0]["address"] + "</Td></Tr>");

                    sb.Append("<tr><Td style='word-wrap: break-word; margin-top:0px; padding-left: 50px; color:#03789c;'>Tel: " + Convert.ToString(orgdt.Rows[0]["telephoneno"]) + "  " + Convert.ToString(orgdt.Rows[0]["alternateno"]) + "</Td></Tr>");

                }
                sb.Append("</td></tr></Table>");
                sb.Append("</header>");


                if (Convert.ToString(dt.Rows[0]["batch_code"]) == "JR.COLLEGE")
                {
                    sb.Append("<Table align='center' border='0' cellspacing='0' cellpadding='0' style='margin-top:20px;'><tr><td align='center'><font style='font-size:23px; color:red; font-family:Book Antiqua;color:red;'> &emsp;<b>DUPLICATE FEE-RECEIPT</b></font></td></tr><tr><td align='center'>&emsp;JUNIOR COLLEGE</td></tr></Table>");
                }
                else
                {
                    sb.Append("<Table align='center' border='0' cellspacing='0' cellpadding='0'  style='margin-top:20px;'><tr><td align='center'><font style='font-size:23px; color:red; font-family:Book Antiqua;color:red;'> &emsp;<b>DUPLICATE FEE-RECEIPT</b></font></td></tr><tr><td align='center'>&emsp;" + dt.Rows[0]["batch_code"] + "</td></tr></Table>");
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
                        sb.Append("<td style=' width:150px; font-size:14.0pt;   text-align:right; padding-right:20px;'>&emsp;&nbsp;&nbsp;" + Convert.ToString(Convert.ToDecimal(dt.Rows[0]["Term_Fee_II"])).PadLeft(10, ' ') + "</td></tr>");
                        totalAmount += Convert.ToDecimal(dt.Rows[0]["Term_Fee_II"]);
                        i++;
                    }
                }
                else
                {
                    if (Convert.ToString(dt.Rows[0]["term_fee_II"]) != "" && Convert.ToString(dt.Rows[0]["Term_Fee_II"]) != "" && Convert.ToString(dt.Rows[0]["Term_Fee_II"]) != "0" && Convert.ToString(dt.Rows[0]["Term_Fee_II"]) != "0.00")
                    {
                        sb.Append("<tr><td style='width:500px; font-size:14.0pt; '>&nbsp;" + i + "&emsp;&emsp;&emsp;II-Term Fee</td><td style=' width:150px;font-size:14.0pt; '></td>");
                        sb.Append("<td style=' width:150px; font-size:14.0pt;   text-align:right; padding-right:20px;'>&emsp;&nbsp;&nbsp;" + Convert.ToString(Convert.ToDecimal(dt.Rows[0]["Term_Fee_II"])).PadLeft(10, ' ') + "</td></tr>");
                        totalAmount += Convert.ToDecimal(dt.Rows[0]["Term_Fee_II"]);
                        i++;
                    }
                }


                if (Convert.ToString(dt.Rows[0]["computer_fee"]) != "" && Convert.ToString(dt.Rows[0]["computer_fee"]) != "" && Convert.ToString(dt.Rows[0]["computer_fee"]) != "0" && Convert.ToString(dt.Rows[0]["computer_fee"]) != "0.00")
                {
                    sb.Append("<tr><td style='width:500px; font-size:14.0pt; '>&nbsp;" + i + "&emsp;&emsp;&emsp;Computer Fee</td><td style=' width:150px;font-size:14.0pt; '>" + Months + "</td>");
                    sb.Append("<td style=' width:150px; font-size:14.0pt;  text-align:right; padding-right:20px;'>&emsp;&nbsp;&nbsp;" + Convert.ToString(Convert.ToDecimal(dt.Rows[0]["computer_fee"]) * Convert.ToInt32(dt.Rows[0]["Noofcompmonth"])).PadLeft(10, ' ') + "</font></td></tr>");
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
                sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td><tr>");
                sb.Append("<tr><td style='width:189px; font-size:14pt; '><b>Yearly Fee&emsp;&emsp;&emsp;&emsp;</b>" + Convert.ToDecimal(dt.Rows[0]["batchtotal"]) + "</td>");
                sb.Append("<td style='width:189px; font-size:14pt; ' align='right'><b>Net Amount</b> </td>");
                if (Convert.ToString(dt.Rows[0]["TotalFee"]) != "0")
                {

                    // sb.Append("<td style=' width:189px; font-size:14.0pt;  text-align:left;'> &emsp;" + Convert.ToString(Convert.ToDecimal(dt.Rows[0]["TotalFee"])).PadLeft(10, ' ') + "</td></tr>");
                    sb.Append("<td style='width:189px; font-size:14.0pt; text-align:right; padding-right:20px;'> &emsp;" + Convert.ToString(totalAmount.ToString().Contains(".") == false ? totalAmount.ToString() + ".00" : totalAmount.ToString()).PadLeft(10, ' ') + "</td>");
                }
                else
                {
                    sb.Append("<td style='width:189px; font-size:14.0pt; text-align:right; padding-right:20px;'> &emsp;" + Convert.ToString(totalAmount.ToString().Contains(".") == false ? totalAmount.ToString() + ".00" : totalAmount.ToString()).PadLeft(10, ' ') + "</td>");
                }
                //}
                // sb.Append("<td style='width:189px; font-size:11pt; text-align:right;'> <font style='padding-right:120px;'>" + Convert.ToString(totaluniformbook.ToString().Contains(".") == false ? totaluniformbook.ToString() + ".00" : totaluniformbook.ToString()).PadLeft(10, ' ') + "</font></td>");


                string Previous_Balance = operation.ExecuteScalar4Command(string.Format(@"select 
isnull(
(select isnull(total_fee,0) from tbladmissionfeemaster where applicant_type='{2}' and acadmic_year={1})
-
(select isnull(Fee_Paid,0)+isnull(Discount_Fee,0) from tbladmissionfeemaster where applicant_type='{2}' and acadmic_year={1}  and isnull(isbounced,0)=0)
-
(select isnull(sum(receipt_amount),0) +isnull(sum(Discount),0) from tblfeemaster where applicant_no='{2}' and acadmic_year={1} and fee_type in (9,3) 
  and isnull(isbounced,0)=0 and Created_On <(select Created_On from tblfeemaster where applicant_no='{2}' and acadmic_year={1} and receipt_no={0} and fee_type=9)),0) 'Previous Balance'
from tbladmissionfeemaster where applicant_type='{2}' and acadmic_year={1}",
                       Convert.ToString(dt.Rows[0]["Receiptno"]), Convert.ToInt32(HttpContext.Current.Session["year"]), Convert.ToString(dt.Rows[0]["code"])));


                sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td><tr>");
                sb.Append("<tr><td style='width:189px; font-size:14pt; '><b>Previous Balance&emsp;</b>" + Previous_Balance + "</td>");
                sb.Append("<td style='width:189px; font-size:14pt; ' align='right'><b>Received Amount</b></td>");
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

                string yearly_Balance = operation.ExecuteScalar4Command(string.Format(@"select 
isnull(
(select isnull(total_fee,0) from tbladmissionfeemaster where applicant_type='{2}' and acadmic_year={1})
-
(select isnull(Fee_Paid,0)+isnull(Discount_Fee,0) from tbladmissionfeemaster where applicant_type='{2}' and acadmic_year={1}   and isnull(isbounced,0)=0)
-
(select isnull(sum(receipt_amount),0)+isnull(sum(Discount),0)  from tblfeemaster where applicant_no='{2}' and acadmic_year={1}   and isnull(isbounced,0)=0
and fee_type in (9,3) and Created_On <=(select Created_On from tblfeemaster where applicant_no='{2}' and acadmic_year={1} and receipt_no={0} and fee_type=9)),0) 'yearly Balancee'
from tbladmissionfeemaster where applicant_type='{2}' and acadmic_year={1}",
                                           Convert.ToString(dt.Rows[0]["Receiptno"]), Convert.ToInt32(HttpContext.Current.Session["year"]), Convert.ToString(dt.Rows[0]["code"])));



                //if (Convert.ToString(dt.Rows[0]["paymentmode"]) != "3")
                //{
                if (Convert.ToInt32(dt.Rows[0]["Balance"] == "" ? "0" : dt.Rows[0]["Balance"]).ToString() != "" || Convert.ToInt32(dt.Rows[0]["Balance"] == "" ? "0" : dt.Rows[0]["Balance"]).ToString() != "0" || dt.Rows[0]["Balance"] == DBNull.Value)
                {
                    sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td><tr>");
                    sb.Append("<tr><td style='width:189px; font-size:14pt; '><b>Yearly Balance&emsp;&emsp;</b>" + yearly_Balance + "</td>");
                    sb.Append("<td style='width:189px; font-size:14pt; ' align='right'><b>Net Balance</b></td>");
                    //     sb.Append("<td style=' width:189px; font-size:14.0pt; text-align:right; padding-right:20px;'> &emsp;&emsp;&emsp;" + Convert.ToString(dt.Rows[0]["Balance"] == "" ? "0" : dt.Rows[0]["Balance"]) + "</td></tr>");
                    sb.Append("<td style=' width:189px; font-size:14.0pt; text-align:right; padding-right:20px;'> &emsp;&emsp;&emsp;" + (Convert.ToDecimal(totalAmount) - Convert.ToDecimal(dt.Rows[0]["PaidFee"]) - Convert.ToDecimal(dt.Rows[0]["Discount"])) + "</td></tr>");

                }
                else
                {
                    sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td><tr>");
                    sb.Append("<tr><td style='width:189px; font-size:14pt; '><b>Yearly Balance&emsp;&emsp;</b>" + yearly_Balance + "</td>");
                    sb.Append("<td style='width:189px; font-size:14pt; ' align='right'><b>Net Balance</b></td>");
                    sb.Append("<td style=' width:189px; font-size:14.0pt; text-align:right; padding-right:20px;'> &emsp;" + (Convert.ToDecimal(totalAmount) - Convert.ToDecimal(dt.Rows[0]["PaidFee"]) - Convert.ToDecimal(dt.Rows[0]["Discount"])) + "</td></tr>");
                }
                //}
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

            sb.Append("<tr><td style='width:30%; height:70px;'></td></tr>");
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

    public object createTextFileCompReceipt(DataTable dt, string FileName, string HeaderName, string Tmonth, string Cmonth)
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
                        b = b + " " + str[ie];
                    else if (ie < 3)
                        a = a + " " + str[ie];
                }
                sb.Append("<header valign='top'>");
                sb.Append("<Table border='0' cellspacing='0' cellpadding='0' style='font-size:10.5pt; font-family:Book Antiqua; width:100%;background:white;'>");
                sb.Append("<Tr><Td align='right' rowspan='4' style='margin:0px;'>");
                //                if (Convert.ToString(dt.Rows[0]["computer_fee"]) != "0.00")
                //                {

                //                    sb.Append(@"<Td style='text-align:center;margin:0px; '><font style='font-size:algerian; marin:0px;'></font><br/>
                //<font style='font-size:12.0pt; color:blue; font-family:cooper black; marin:0px;'>DATATECH COMPUTER ACADEMY</font></Td>");
                //                    sb.Append("<tr><Td style='word-wrap: break-word; margin-top:0px; text-align:center;'>2, MAGAN MAHAL, SIR M.V.ROAD MUMBAI, ANDHERI(E), MUMBAI - 400 069</Td></Tr>");


                //                }

                //                else
                {


                    sb.Append("<img style='width:85px; margin:0px; height:80px;' src=\"" + operation.MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/Picture3.png")) + "\"/></td>");

                    sb.Append("<Td align='left' style='padding-left: 50px;'>");
                    // sb.Append("<span style='font-size:13px;'>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;SHREE SANATAN DHARAM EDUCATION SOCIETY (REGD.)</span><br/>");
                    sb.Append("<span style='font-size:18px; font-family:Book Antiqua; color:#03789c;'><b>" + Convert.ToString(orgdt.Rows[0]["orgname"]) + " </b></span></td>");
                    sb.Append("<tr><Td style='word-wrap: break-word; margin-top:0px; text-align:left; color:#03789c;   padding-left: 50px;'>" + System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(Convert.ToString(a)) + "</Td></Tr>");

                    sb.Append("<tr><Td style='word-wrap: break-word; margin-top:0px; padding-left: 50px; color:#03789c;'>Tel: " + Convert.ToString(orgdt.Rows[0]["telephoneno"]) + "  " + Convert.ToString(orgdt.Rows[0]["alternateno"]) + "</Td></Tr>");

                }
                sb.Append("</td></tr></Table>");
                sb.Append("</header>");


                if (Convert.ToString(dt.Rows[0]["batch_code"]) == "JR.COLLEGE")
                {
                    sb.Append("<Table align='center' border='0' cellspacing='0' cellpadding='0' style='margin-top:20px;'><tr><td align='center'><font style='font-size:23px; color:red; font-family:Book Antiqua;color:red;'> &emsp;<b>COMPUTER-RECEIPT</b></font></td></tr><tr><td align='center'>&emsp;JUNIOR COLLEGE</td></tr></Table>");
                }
                else
                {
                    sb.Append("<Table align='center' border='0' cellspacing='0' cellpadding='0'  style='margin-top:20px;'><tr><td align='center'><font style='font-size:23px; color:red; font-family:Book Antiqua;color:red;'> &emsp;<b>COMPUTER-RECEIPT</b></font></td></tr><tr><td align='center'>&emsp;" + dt.Rows[0]["batch_code"] + " ENGLISH MEDIUM</td></tr></Table>");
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
                        sb.Append("<tr><td style='width:300px; font-size:14.0pt; '>&nbsp;" + i + "&emsp;I.T/Computer Fee</td><td style=' width:170px;font-size:14.0pt;'>" + Cmonth + "</td>");
                        sb.Append("<td style=' width:189px; font-size:14.0pt;  text-align:right;'><font style='padding-right:20px;'>&emsp;" + Convert.ToString(Convert.ToDecimal(dt.Rows[0]["computer_fee"]) * Convert.ToInt32(dt.Rows[0]["Noofcompmonth"])).PadLeft(10, ' ') + "</font></td></tr>");
                        totalAmount += Convert.ToDecimal(dt.Rows[0]["computer_fee"]) * Convert.ToInt32(dt.Rows[0]["Noofcompmonth"]);
                        i++;
                    }
                }
                else
                {
                    if (Convert.ToString(dt.Rows[0]["computer_fee"]) != "" && Convert.ToString(dt.Rows[0]["computer_fee"]) != "" && Convert.ToString(dt.Rows[0]["computer_fee"]) != "0" && Convert.ToString(dt.Rows[0]["computer_fee"]) != "0.00")
                    {
                        sb.Append("<tr><td style='width:300px; font-size:14.0pt; '>&nbsp;" + i + "&emsp;Computer / IT Fee</td><td style=' width:170px;font-size:14.0pt;'>" + Cmonth + "</td>");
                        sb.Append("<td style=' width:189px; font-size:14.0pt;  text-align:right;'><font style='padding-right:20px;'>&emsp;" + Convert.ToString(Convert.ToDecimal(dt.Rows[0]["computer_fee"]) * Convert.ToInt32(dt.Rows[0]["Noofcompmonth"])).PadLeft(10, ' ') + "</font></td></tr>");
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
                    sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td><tr>");
                    sb.Append("<tr><td style='width:189px; font-size:14pt; '>Total Fees</td><td style='width:170px '></td>");
                    if (Convert.ToString(dt.Rows[0]["TotalFee"]) != "0")
                    {

                        // sb.Append("<td style=' width:189px; font-size:14.0pt;  text-align:left;'> &emsp;" + Convert.ToString(Convert.ToDecimal(dt.Rows[0]["TotalFee"])).PadLeft(10, ' ') + "</td></tr>");
                        sb.Append("<td style='width:189px; font-size:14.0pt; text-align:right; padding-right:20px;'> &emsp;" + Convert.ToString(totalAmount.ToString().Contains(".") == false ? totalAmount.ToString() + ".00" : totalAmount.ToString()).PadLeft(10, ' ') + "</td>");
                    }
                    else
                    {
                        sb.Append("<td style='width:189px; font-size:14.0pt; text-align:right; padding-right:20px;'> &emsp;" + Convert.ToString(totalAmount.ToString().Contains(".") == false ? totalAmount.ToString() + ".00" : totalAmount.ToString()).PadLeft(10, ' ') + "</td>");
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
                sb.Append("<tr><td style='width:30%'><font style='font-size:14.0pt; font-family:Book Antiqua'>Payment Mode:&nbsp;&nbsp;&nbsp;CASH</font></td></tr>");
            }
            else if (Convert.ToString(dt.Rows[0]["paymentmode"]) == "2")
            {
                sb.Append("<tr><td style='width:30%'><font style='font-size:14.0pt; font-family:Book Antiqua'>Payment Mode:&nbsp;&nbsp;&nbsp;CHEQUE</font></td></tr>");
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
                sb.Append("<tr><td style='width:30%'><font style='font-size:14.0pt; font-family:Book Antiqua'>Payment Mode:&nbsp;&nbsp;&nbsp;DD</font></td></tr>");
                //  sb.Append("<tr><td colspan='3' style='width:30%;border-top:solid 1px black;'><font style='font-size:14.0pt; font-family:Book Antiqua'>PAYORDER&nbsp; :" + Convert.ToString(dt.Rows[0]["cno"]).PadLeft(10, ' ') + "</font></td></tr>");

                sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td></tr>");
                sb.Append("<tr><td colspan='3'><table cellspacing='0' cellpadding='0' >");
                // card
                sb.Append("<tr><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>DD No &nbsp; </td><td colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>:&nbsp;" + Convert.ToString(dt.Rows[0]["cno"]).PadLeft(10, ' ') + "</font></td></tr>");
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
                sb.Append("<tr><td style='width:30%'><font style='font-size:14.0pt; font-family:Book Antiqua'>Payment Mode : UPI</font></td></tr>");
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

            sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td><tr>");
            sb.Append("<tr><td style='width:189px; font-size:14.0pt; ' colspan='3'>Note: This Fees includes Computer / IT and Smart Class Fees</td></tr>");


            sb.Append("<tr><td style='width:30%; height:70px;'></td></tr>");
            sb.Append("<tr><td style='width:55%'>");
            sb.Append("<font style='font-size:14.0pt; font-family:Times New Roman;'>Generated By:" + Convert.ToString(HttpContext.Current.Session["UserName"]) + "</font>");
            sb.Append("</td><td colspan='3'>");
            sb.Append("<font style='font-size:14.0pt; font-family:Times New Roman;margin-right:0;'>Receiver's Signature </font>");

            sb.Append("</td></tr></table>");

            sb.Append("<Table border='0' cellSpacing='0' cellPadding='0' style='display:none; font-size:10.0pt; font-family:Calibri; width:100%; background:white;'>");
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
   

}
