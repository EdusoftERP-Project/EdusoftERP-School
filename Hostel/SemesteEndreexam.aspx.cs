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

public partial class Entry_SemesteEndreexam : System.Web.UI.Page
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
    public static List<string> GetStudentCode(string surname, int Year, int batchid)
    {
        List<string> ilist = new List<string>();
        OperationClass opration = new OperationClass();
        try
        {
            string selectstatment = "";
            selectstatment = string.Format(@"select Student_Code,a.SurName,a.Name,a.Father_Name,a.Gr_Number,a.roll_number,
Self_Moblie_Number,Father_Mobile_number,Mother_Mobile_Number from tblstudentmaster b,tbladmissionfeemaster a 
where convert(varchar,b.student_code) = a.applicant_type and lower(applicant_type) != 'new' 
and (LTrim(RTrim(lower(a.SurName))) like '{0}%' or LTrim(RTrim(lower(a.Name))) like '{0}%' 
or a.Applicant_type like '{0}') and a.acadmic_year={1} and a.Batch_ID={2} order by student_code", surname, Year, batchid);
            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                {
                    ilist.Add(Convert.ToString(rows["Student_Code"]) + "  |  " + 
                        Convert.ToString(rows["SurName"]).ToUpper() + "  |  " +
                        Convert.ToString(rows["Name"]).ToUpper() + "  |  " + 
                        Convert.ToString(rows["Father_Name"]).ToUpper() + "  |  " +
                        Convert.ToString(rows["GR_Number"]).ToUpper() + "  |  " + 
                        Convert.ToString(rows["Roll_number"]).ToUpper() + "  |  " + 
                        Convert.ToString(rows["Self_Moblie_Number"]).ToUpper() + "  |  " +
                        Convert.ToString(rows["Father_Mobile_number"]).ToUpper() + "  |  " + 
                        Convert.ToString(rows["Mother_Mobile_number"]).ToUpper());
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
    public static List<BusinessEntities> GetSubjectCodewithbatchid(string batch, string semester, int DegJun,int Year) 
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            opration.AcadmicYear();

        try
        {
            string condition = "";
            if (DegJun == 2)
            {
                condition = "and semester='" + semester + "'";
            }
            string selectstatment = string.Format(@"SELECT distinct SubjectCode,title FROM tblcoursemaster where acadmic_year={0} and batch_id={1} {3} order by SubjectCode",Year, batch, semester, condition);
            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                {
                    BusinessEntities business = new BusinessEntities();
                    business.SubjectCode = Convert.ToString(rows["SubjectCode"]);
                    business.Title = Convert.ToString(rows["title"]);
                    ilist.Add(business);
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
    public static string InsertupdateReexamtudentDetails(List<string> ilist)
    {

        //DateTime dsss = Convert.ToDateTime( ilist[25]);
        string strResult = "";
        OperationClass operationclass = new OperationClass();
        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            operationclass.AcadmicYear();
        string table = "", tablesub = "", condition = "", condition1 = "";


        string sqlGetClass = string.Format(@"select class from tblbatchmaster where batch_id={0} and acadmic_year={1}",
            ilist[0], Convert.ToInt32(HttpContext.Current.Session["year"]));
        string sada = operationclass.ExecuteScalar4Command(sqlGetClass);

        if (ilist[25] == "1")
        {
            table = "tblreexamstudentdetails";
            tablesub = "tblreexamsubjectcode";
            if (sada == "11" || sada == "12")
            {
                condition = ",examattempt";
                condition1 = "," + Convert.ToInt32(ilist[27]) + "";
            }

        }
        else
        {
            table = "tblAtktexamstudentdetails";
            tablesub = "tblAtktexamsubjectcode";
        }

        try
        {
            DateTime datedue = new DateTime();
            if (ilist[12] != "" && ilist[12] != "null" && ilist[12] != "dd/mm/yyyy" && ilist[12] != null)
            {
                datedue = DateTime.ParseExact(ilist[12], "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                ilist[12] = datedue.ToString("MM/dd/yyyy");
            }
            else
                ilist[12] = null;

            if (ilist[14] != "" && ilist[14] != "null" && ilist[14] != "dd/mm/yyyy" && ilist[14] != null)
            {
                datedue = DateTime.ParseExact(ilist[14], "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                ilist[14] = datedue.ToString("MM/dd/yyyy");
            }
            else
                ilist[14] = null;

            if (ilist[23] != "" && ilist[23] != "null" && ilist[23] != "dd/mm/yyyy" && ilist[23] != null)
            {
                datedue = DateTime.ParseExact(ilist[23], "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                ilist[23] = datedue.ToString("MM/dd/yyyy");
            }
            else
                ilist[23] = null;

            string insertstatement = ""; Int32 strreceiptno = 0;
            if (ilist[18] == "1")
                strreceiptno = Convert.ToInt32(operationclass.ExecuteScalar4Command(@"select is(nullmax(isnull(receipt_no,0)),0)+1 
                from " + table + "") == "NULL" ? "1" :
                              operationclass.ExecuteScalar4Command(@"select max(isnull(receipt_no,0))+1 from " + table + "") == "" ? "1" :
                              operationclass.ExecuteScalar4Command(@"select max(isnull(receipt_no,0))+1 from " + table + ""));
            else
                strreceiptno = Convert.ToInt32(ilist[24] == "" ? "0" : ilist[24] == "null" ? "0" : ilist[24]);

            if (ilist[18] == "1")
            {
                insertstatement = string.Format(@"begin insert into {23}(
Batch_ID,StudentCode,Name,Gr_Number,Roll_Number,Class,Division,Internal,SemesterEnd,ATKT,TOTALFEEAMOUNT,PAIDFEE,BALANCE,DUEDATE,CHEQUENO,
BANKNAME,BRANCH,CHEQUEDATE,acadmic_year,Created_By,Created_On,SEMESTER,Receipt_No {25})values(
{0},{1},'{2}','{3}',{4},{5},'{6}',{7},{8},{9},{10},{11},{12},'{13}',{14},'{15}','{16}','{17}',{18},{19},GETDATE(),{20},{21} {24})
select @@IDENTITY end",
    Convert.ToInt32(ilist[0] == "" ? "0" : ilist[0] == "null" ? "0" : ilist[0]),
    Convert.ToInt32(ilist[1] == "" ? "0" : ilist[1] == "null" ? "0" : ilist[1]),
    ilist[2] == "null" ? "" : ilist[2].Replace("'", "''"), ilist[3] == "null" ? "" : ilist[3].Replace("'", "''"),
                             Convert.ToInt32(ilist[4] == "" ? "0" : ilist[4] == "null" ? "0" : ilist[4]),
                             Convert.ToInt32(ilist[5] == "" ? "0" : ilist[5] == "null" ? "0" : ilist[5]),
                             ilist[6] == "null" ? "" : ilist[6].Replace("'", "''"),
                             Convert.ToInt32(ilist[7] == "" ? "0" : ilist[7] == "null" ? "0" : ilist[7]),
                             Convert.ToInt32(ilist[8] == "" ? "0" : ilist[8] == "null" ? "0" : ilist[8]),
                             0,
                             Convert.ToDecimal(ilist[9] == "" ? "0" : ilist[9] == "null" ? "0" : ilist[9]),
                             Convert.ToDecimal(ilist[10] == "" ? "0" : ilist[10] == "null" ? "0" : ilist[10]),
                             Convert.ToDecimal(ilist[11] == "" ? "0" : ilist[11] == "null" ? "0" : ilist[11]),
                             ilist[12],
                             Convert.ToInt32(ilist[13] == "" ? "0" : ilist[13] == "null" ? "0" : ilist[13]),
                             ilist[14],
                             ilist[15] == "null" ? "" : ilist[15].Replace("'", "''"),
                             ilist[16] == "null" ? "" : ilist[16].Replace("'", "''"),
                             Convert.ToInt32(ilist[17] == "" ? "0" : ilist[17] == "null" ? "0" : ilist[17]),
                             Convert.ToInt32(HttpContext.Current.Session["UserID"]),
                             Convert.ToInt32(ilist[19] == "" ? "0" : ilist[19] == "null" ? "0" : ilist[19]),
                             strreceiptno, ilist[25], table, condition1, condition);
                strResult = operationclass.ExecuteScalar4Command(insertstatement);
            }
            else
            {
                //
                insertstatement = string.Format(@"begin insert into {23}(
Batch_ID,StudentCode,Name,Gr_Number,Roll_Number,Class,Division,Internal,SemesterEnd,ATKT,TOTALFEEAMOUNT,PAIDFEE,BALANCE,DUEDATE,CHEQUENO,
BANKNAME,BRANCH,CHEQUEDATE,acadmic_year,Created_By,Created_On,SEMESTER,Receipt_No {25})values(
{0},{1},'{2}','{3}',{4},{5},'{6}',{7},{8},{9},{10},{11},{12},'{13}',{14},'{15}','{16}','{17}',{18},{19},'{26}',{20},{21} {24})
select @@IDENTITY end",
                  Convert.ToInt32(ilist[0] == "" ? "0" : ilist[0] == "null" ? "0" : ilist[0]),
                  Convert.ToInt32(ilist[1] == "" ? "0" : ilist[1] == "null" ? "0" : ilist[1]),
                  ilist[2] == "null" ? "" : ilist[2].Replace("'", "''"), ilist[3] == "null" ? "" : ilist[3].Replace("'", "''"),
                                           Convert.ToInt32(ilist[4] == "" ? "0" : ilist[4] == "null" ? "0" : ilist[4]),
                                           Convert.ToInt32(ilist[5] == "" ? "0" : ilist[5] == "null" ? "0" : ilist[5]),
                                           ilist[6] == "null" ? "" : ilist[6].Replace("'", "''"),
                                           Convert.ToInt32(ilist[7] == "" ? "0" : ilist[7] == "null" ? "0" : ilist[7]),
                                           Convert.ToInt32(ilist[8] == "" ? "0" : ilist[8] == "null" ? "0" : ilist[8]),
                                           0,
                                           Convert.ToDecimal(ilist[9] == "" ? "0" : ilist[9] == "null" ? "0" : ilist[9]),
                                           Convert.ToDecimal(ilist[10] == "" ? "0" : ilist[10] == "null" ? "0" : ilist[10]),
                                           Convert.ToDecimal(ilist[11] == "" ? "0" : ilist[11] == "null" ? "0" : ilist[11]),
                                           ilist[12],
                                           Convert.ToInt32(ilist[13] == "" ? "0" : ilist[13] == "null" ? "0" : ilist[13]),
                                           ilist[14],
                                           ilist[15] == "null" ? "" : ilist[15].Replace("'", "''"),
                                           ilist[16] == "null" ? "" : ilist[16].Replace("'", "''"),
                                           Convert.ToInt32(ilist[17] == "" ? "0" : ilist[17] == "null" ? "0" : ilist[17]),
                                           Convert.ToInt32(HttpContext.Current.Session["UserID"]),
                                           Convert.ToInt32(ilist[19] == "" ? "0" : ilist[19] == "null" ? "0" : ilist[19]),
                                           ilist[24], ilist[25], table, condition1, condition,ilist[23]);
                strResult = operationclass.ExecuteScalar4Command(insertstatement);
            }

            //@@@ add examattempt
            //INSERT INTO TBLREEXAMSUBJECT
            if (strResult != "-2" && strResult != "null" && strResult != "")
            {
                string InternalSubjectCode = ilist[20].ToUpper();
                string SemesterSubjectCode = ilist[21].ToUpper();
                if (InternalSubjectCode != "" && InternalSubjectCode != "NULL")
                {
                    string[] InternalArray = InternalSubjectCode.Split(',');
                    foreach (string icode in InternalArray)
                    {
                        string strTitle = operationclass.ExecuteScalar4Command(string.Format(@"SELECT distinct upper(title) FROM tblcoursemaster where acadmic_year={0} and batch_id={1} and semester={2} and upper(SubjectCode)=upper('{3}')", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(ilist[0] == "" ? "0" : ilist[0] == "null" ? "0" : ilist[0]), Convert.ToInt32(ilist[19] == "" ? "0" : ilist[19] == "null" ? "0" : ilist[19]), icode));
                        string insert = string.Format(@" 
if not exists(select * from {8} where SubjectCode='{1}' and Title='{2}' and Exam=1 and StudentCode={3} and 
Acadmic_Year={4} and Batch_ID={5} and Semester={6})
begin
insert into {8}(ReExamID,SubjectCode,Title,Exam,StudentCode,Acadmic_Year,Batch_ID,Semester) 
values({0},'{1}','{2}',1,{3},{4},{5},{6}) select @@IDENTITY
end else begin insert into {8}(ReExamID,SubjectCode,Title,Exam,StudentCode,Acadmic_Year,Batch_ID,Semester) 
values({0},'{1}','{2}',1,{3},{4},{5},{6}) select @@IDENTITY end ", strResult, icode, strTitle,
Convert.ToInt32(ilist[1] == "" ? "0" : ilist[1] == "null" ? "0" : ilist[1]),
Convert.ToInt32(HttpContext.Current.Session["Year"]),
Convert.ToInt32(ilist[0] == "" ? "0" : ilist[0] == "null" ? "0" : ilist[0]),
Convert.ToInt32(ilist[19] == "" ? "0" : ilist[19] == "null" ? "0" : ilist[19]), ilist[25], tablesub, Convert.ToInt32(ilist[27]));
                        operationclass.ExecuteScalar4Command(insert);
                    }
                }
                if (SemesterSubjectCode != "" && SemesterSubjectCode != "NULL")
                {
                    string[] SemesterArray = SemesterSubjectCode.Split(',');
                    foreach (string scode in SemesterArray)
                    {
                        string strTitle = operationclass.ExecuteScalar4Command(string.Format(@"SELECT distinct upper(title) FROM tblcoursemaster where acadmic_year={0} and batch_id={1} and semester={2} and upper(SubjectCode)=upper('{3}')", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(ilist[0] == "" ? "0" : ilist[0] == "null" ? "0" : ilist[0]), Convert.ToInt32(ilist[19] == "" ? "0" : ilist[19] == "null" ? "0" : ilist[19]), scode));
                        string strinsert = string.Format(@"if not exists(select * from {8} 
where SubjectCode='{1}' and Title='{2}' and Exam=2 and StudentCode={3} and Acadmic_Year={4} and Batch_ID={5} and Semester={6}) 
begin
insert into {8}(ReExamID,SubjectCode,Title,Exam,StudentCode,Acadmic_Year,Batch_ID,Semester) 
values({0},'{1}','{2}',2,{3},{4},{5},{6}) select @@IDENTITY end else begin 
insert into {8}(ReExamID,SubjectCode,Title,Exam,StudentCode,Acadmic_Year,Batch_ID,Semester) 
values({0},'{1}','{2}',2,{3},{4},{5},{6}) select @@IDENTITY
end ",
 strResult, scode, strTitle, Convert.ToInt32(ilist[1] == "" ? "0" : ilist[1] == "null" ? "0" : ilist[1]),
 Convert.ToInt32(HttpContext.Current.Session["Year"]),
 Convert.ToInt32(ilist[0] == "" ? "0" : ilist[0] == "null" ? "0" : ilist[0]),
  Convert.ToInt32(ilist[19] == "" ? "0" : ilist[19] == "null" ? "0" : ilist[19]), ilist[25], tablesub, Convert.ToInt32(ilist[27]));
                        operationclass.ExecuteScalar4Command(strinsert);
                    }
                }
                string parti = "";
                int fee_type = 0;

                //for re-exam and atkt exam
                if (ilist[25] == "1")
                {
                    parti = "Semester Re-Exam Fee";
                    fee_type = 11;
                }
                else
                {
                    parti = "Semester ATKT Fee";
                    fee_type = 12;
                }
                if (ilist[18] == "1")
                {
                    //insert into tblfeemaster for details collection
                    insertstatement = string.Format(@"insert into tblfeemaster(Acadmic_Year,Applicant_No,GR_Number,Batch_Id,Roll_Number,
Receipt_Amount,Particulars,Fee_Type,Cheque_Date,Cheque_DD_No,Bank_Name,Branch,Created_On,Created_By,Ispaid,receipt_no)values(
{0},{1},'{2}',{3},{4},{5},'{6}',{7},'{8}',{9},'{10}','{11}',getdate(),{12},{13},{14}) 
select {14}", Convert.ToInt32(HttpContext.Current.Session["Year"]), ilist[1], ilist[3], ilist[0], ilist[4],
     ilist[10], parti, fee_type,
           ilist[14], Convert.ToInt32(ilist[13] == "null" ? "0" : ilist[13] == "" ? "0" : ilist[13]), ilist[15], ilist[16],
           Convert.ToInt32(HttpContext.Current.Session["UserID"]), 1, strreceiptno);
                }
                else
                {
                    //                    insertstatement = string.Format(@"update tblfeemaster set
                    //Acadmic_Year={0},Applicant_No={1},GR_Number='{2}',Batch_Id={3},Roll_Number={4},Receipt_Amount={5},Particulars='{6}',Fee_Type={7},
                    //Cheque_Date='{8}',Cheque_DD_No={9},Bank_Name='{10}',Branch='{11}',Modified_On=getdate(),Created_By={12},Ispaid={13}
                    //where receipt_no={14} and fee_type=11 and acadmic_year={0} select {14} 
                    //", Convert.ToInt32(HttpContext.Current.Session["Year"]), ilist[1], ilist[3], ilist[0], ilist[4],
                    //     ilist[10], "Semester Re-Exam Fee", 11,
                    //           ilist[14], Convert.ToInt32(ilist[13] == "null" ? "0" : ilist[13] == "" ? "0" : ilist[13]), ilist[15], ilist[16],
                    //           Convert.ToInt32(HttpContext.Current.Session["UserID"]), 1, strreceiptno);

                    //insert into tblfeemaster for details collection


                    insertstatement = string.Format(@"insert into tblfeemaster(Acadmic_Year,Applicant_No,GR_Number,Batch_Id,Roll_Number,
Receipt_Amount,Particulars,Fee_Type,Cheque_Date,Cheque_DD_No,Bank_Name,Branch,Modified_On,Created_By,Ispaid,receipt_no,Created_On)values(
{0},{1},'{2}',{3},{4},{5},'{6}',{7},'{8}',{9},'{10}','{11}',getdate(),{12},{13},{14},'{15}') 
select {14}", Convert.ToInt32(HttpContext.Current.Session["Year"]), ilist[1], ilist[3], ilist[0], ilist[4],
     ilist[10], parti, fee_type,
           ilist[14], Convert.ToInt32(ilist[13] == "null" ? "0" : ilist[13] == "" ? "0" : ilist[13]), ilist[15], ilist[16],
           Convert.ToInt32(HttpContext.Current.Session["UserID"]), 1, ilist[24],ilist[23]);
                }

                strResult = operationclass.ExecuteScalar4Command(insertstatement);
                // strResult = Convert.ToString(strreceiptno);
            }

        }
        catch (Exception)
        {
            return null;
        }
        return strResult;
    }
    [WebMethod]
    //public static List<BusinessEntities> GetExistingReExamDetails(string BatchID, string StudentCode, string Semester)
    public static List<BusinessEntities> GetExistingReExamDetails(string ReceiptNo, string type)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            opration.AcadmicYear();
        try
        {
            string sql = "";
            string table = "", tablesub = "";
            if (type == "1")
            {
                table = "tblreexamstudentdetails";
                tablesub = "tblreexamsubjectcode";

            }
            else
            {
                table = "tblAtktexamstudentdetails";
                tablesub = "tblAtktexamsubjectcode";
            }
            //sql = string.Format("select *,convert(varchar,created_on,103) createdon,convert(varchar,DUEDATE,103) DUE_DATE,convert(varchar,CHEQUEDATE,103)CHEQUE_DATE from tblreexamstudentdetails where StudentCode={0} and batch_id={1} and semester={2}", StudentCode, BatchID, Semester);
            sql = string.Format(@"select a.*,convert(varchar,a.created_on,103) createdon,convert(varchar,DUEDATE,103) DUE_DATE,
convert(varchar,CHEQUEDATE,103)CHEQUE_DATE,BatchCode,Batch_for from {1} a,tblbatchmaster b 
where a.batch_id=b.batch_id and  receipt_no={0}", ReceiptNo, table);
            DataTable dt = opration.GetTable4Command(sql);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();
                    bussiness.ID = Convert.ToInt32(row["ID"]);
                    bussiness.BatchCode = Convert.ToString(row["BatchCode"]).ToUpper();
                    bussiness.BatchFor = Convert.ToString(row["Batch_for"]).ToUpper();
                    bussiness.BatchID = Convert.ToInt32(row["batch_Id"]);
                    bussiness.ReceiptNo = Convert.ToInt32(row["Receipt_no"]);
                    bussiness.StudentCode = Convert.ToString(row["StudentCode"]);
                    bussiness.Name = Convert.ToString(row["Name"]).ToUpper() == "NULL" ? "" : Convert.ToString(row["Name"]).ToUpper();
                    bussiness.strClass = Convert.ToString(row["Class"]);
                    bussiness.Division = Convert.ToString(row["Division"]).ToUpper();
                    bussiness.GRNumber = Convert.ToString(row["Gr_Number"]);
                    bussiness.RollNumber = Convert.ToInt32(row["Roll_Number"]);
                    bussiness.Date = Convert.ToString(row["createdon"]);
                    bussiness.Semster = Convert.ToString(row["semester"]);
                    bussiness.TotalFee = Convert.ToDecimal(row["TOTALFEEAMOUNT"]);
                    bussiness.PaidFee = Convert.ToDecimal(row["PAIDFEE"]);
                    bussiness.BalanceFee = Convert.ToDecimal(row["BALANCE"]);
                    bussiness.DueDate = Convert.ToString(row["DUE_DATE"]) == "01/01/1900" ? "" : Convert.ToString(row["DUE_DATE"]);
                    bussiness.ChequeNo = Convert.ToInt32(row["CHEQUENO"]);
                    bussiness.BankName = Convert.ToString(row["BANKNAME"]) == "null" ? "" : Convert.ToString(row["BANKNAME"]).ToUpper();
                    bussiness.BranchName = Convert.ToString(row["BRANCH"]) == "null" ? "" : Convert.ToString(row["BRANCH"]).ToUpper();
                    bussiness.ChequeDate = Convert.ToString(row["CHEQUE_DATE"]) == "01/01/1900" ? "" : Convert.ToString(row["CHEQUE_DATE"]);
                    bussiness.Isinternal = Convert.ToBoolean(row["Internal"]);
                    bussiness.Issemester = Convert.ToBoolean(row["SemesterEnd"]);
                    bussiness.Year = Convert.ToInt32(row["acadmic_year"]);
                   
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
    public static List<BusinessEntities> GetExistingReExamsubjectDetails(string ID, string type, int ExamAttempt)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            opration.AcadmicYear();
        try
        {
            string table = "", tablesub = "", condition = "";
            if (type == "1")
            {
                table = "tblreexamstudentdetails";
                tablesub = "tblreexamsubjectcode";

            }
            else
            {
                table = "tblAtktexamstudentdetails";
                tablesub = "tblAtktexamsubjectcode";
            }
            //if (ExamAttempt != 0)
            //    condition = "and examattempt=" + ExamAttempt + "";

            string[] Reexamid = ID.Split(',');
            if (Reexamid.Length > 0)
            {
                if (Reexamid.Length == 1)
                {
                    DataTable dtsubjectCode = opration.GetTable4Command(string.Format(@"select * from {1} where ReExamID={0} {2}", ID, tablesub, condition));
                    if (dtsubjectCode.Rows.Count > 0)
                    {
                        foreach (DataRow row in dtsubjectCode.Rows)
                        {
                            BusinessEntities bussiness = new BusinessEntities();
                            bussiness.SubjectCode = Convert.ToString(row["SubjectCode"]).ToUpper();
                            bussiness.Exam = Convert.ToString(row["Exam"]);
                            ilist.Add(bussiness);
                        }
                    }
                }
                else
                {
                    string ss = (string.Format(@"select * from {1} where ReExamID in ({0}) {2}", ID, tablesub, condition));

                    //string ss = (string.Format(@"select * from {1} where ReExamID={0} {2}", ID, tablesub, condition));
                    DataTable dtsubjectCode = opration.GetTable4Command(ss);
                    if (dtsubjectCode.Rows.Count > 0)
                    {
                        foreach (DataRow row in dtsubjectCode.Rows)
                        {
                            BusinessEntities bussiness = new BusinessEntities();
                            bussiness.SubjectCode = Convert.ToString(row["SubjectCode"]).ToUpper();
                            bussiness.Exam = Convert.ToString(row["Exam"]);
                            ilist.Add(bussiness);
                        }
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
    public static Int32 FunctionDelete(string ID, string type)
    {
        int feetype;
        string table = "", tablesub = "";
        if (type == "1")
        {
            feetype = 11;
            table = "tblreexamstudentdetails";
            tablesub = "tblreexamsubjectcode";

        }
        else
        {
            feetype = 12;
            table = "tblAtktexamstudentdetails";
            tablesub = "tblAtktexamsubjectcode";
        }
        OperationClass opration = new OperationClass();
        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            opration.AcadmicYear();
        try
        {
            string idReceipt = opration.ExecuteScalar4Command(string.Format(@"select Receipt_No from {1} where ID={0}", ID, table));
            //string idReceipt = opration.ExecuteScalar4Command(string.Format(@"select Receipt_No from {1} where ID={0}", ID, table));
           
                opration.Insert4Command(string.Format(@"delete from tblfeemaster where Receipt_No={0} and Fee_Type={1}", idReceipt,feetype));
            
            
            string sql = string.Format("delete from {1} where id={0}     delete from {2} where ReExamID={0}", ID, table, tablesub);
            return (opration.Insert4Command(sql));
        }
        catch (Exception) { return -1; }     
    }

    [WebMethod]
    public static List<BusinessEntities> GetDetailsOnStudentCode(string studentcode, string Semester, string type, int Examattempt)
    {
        string batchid = "";
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            opration.AcadmicYear();
        try
        {
            string table = "", tablesub = "", condition = "", condition1 = "";
            if (type == "1")
            {
                table = "tblreexamstudentdetails";
                tablesub = "tblreexamsubjectcode";
                if (Examattempt != 0)
                    condition = " and Examattempt=" + Examattempt + "";

            }
            else
            {
                table = "tblAtktexamstudentdetails";
                tablesub = "tblAtktexamsubjectcode";
            }

            if (Semester != "0")
                condition1 = "and semester=" + Semester + "";

            string selectstatment = "", ExamID = "";

            string getReSubjectId = string.Format(@"select id from {3} where studentcode={0} and 
                                    acadmic_year={2} {4} ", studentcode, batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), table, condition);
            DataTable dtReSubjectId = opration.GetTable4Command(getReSubjectId);

            selectstatment = string.Format(@"select c.ID,Student_Code,a.SurName,a.Name,a.Father_Name,a.Gr_Number,b.roll_number,Self_Moblie_Number,
                Father_Mobile_number,Mother_Mobile_Number,sum(Paidfee) PaidFee from tblstudentmaster a,tbladmissionfeemaster b,{4} c 
                where convert(varchar,a.student_code) = applicant_type and lower(applicant_type) != 'new' and student_code={0}
                and c.studentcode=a.student_code and b.acadmic_year={2} {5}
                group by  c.ID,Student_Code,a.SurName,a.Name,a.Father_Name,a.Gr_Number,b.roll_number,
                Self_Moblie_Number,Father_Mobile_number,Mother_Mobile_Number 
                order by student_code", studentcode, batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), Semester, table, condition1);
            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt == null || dt.Rows.Count == 0)
            {
                selectstatment = string.Format(@"select ID,Student_Code,a.SurName,a.Name,a.Father_Name,a.Gr_Number,b.roll_number,
                Self_Moblie_Number,Father_Mobile_number,Mother_Mobile_Number,0 PaidFee from tblstudentmaster a,tbladmissionfeemaster b 
                where convert(varchar,a.student_code) = applicant_type and lower(applicant_type) != 'new' and student_code={0}  
                and b.acadmic_year={2} order by student_code", studentcode, batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]));
                dt = opration.GetTable4Command(selectstatment);
            }
            // selectstatment = string.Format(@"select c.ID,Student_Code,a.SurName,a.Name,a.Father_Name,a.Gr_Number,a.roll_number,Self_Moblie_Number,Father_Mobile_number,Mother_Mobile_Number,sum(Paidfee) PaidFee
            //from tblstudentmaster a inner join tbladmissionfeemaster b on convert(varchar,a.student_code) = applicant_type 
            //inner join tblreexamstudentdetails c on a.student_code=c.studentcode
            //where lower(applicant_type) != 'new'  and  c.semester={3} and 
            //student_code={0} and c.batch_id={1} and c.studentcode=a.student_code and b.acadmic_year={2}
            //group by  c.ID,Student_Code,a.SurName,a.Name,a.Father_Name,a.Gr_Number,a.roll_number,Self_Moblie_Number,Father_Mobile_number,Mother_Mobile_Number 
            //union all
            //select 0 as ID, Student_Code,a.SurName,a.Name,a.Father_Name,a.Gr_Number,a.roll_number,Self_Moblie_Number,Father_Mobile_number,Mother_Mobile_Number,0 as PaidFee
            //from tblstudentmaster a inner join tbladmissionfeemaster b on convert(varchar,a.student_code) = applicant_type and lower(applicant_type) != 'new' 
            //where student_code={0} and batch_id={1}  and b.acadmic_year={2} 
            //", studentcode, batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]),Semester);

            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();
                    bussiness.Name = Convert.ToString(row["Name"]);
                    bussiness.FatherName = Convert.ToString(row["Father_Name"]);
                    bussiness.SurName = Convert.ToString(row["SurName"]);
                    bussiness.GRNumber = Convert.ToString(row["Gr_Number"]);
                    bussiness.RollNumber = Convert.ToInt32(row["roll_number"].ToString());
                    bussiness.SelfMobile = Convert.ToString(row["Self_Moblie_Number"]);
                    bussiness.FatherMobile = Convert.ToString(row["Father_Mobile_number"]);
                    bussiness.MotherMobile = Convert.ToString(row["Mother_Mobile_Number"]);
                    bussiness.PaidFee = Convert.ToDecimal(row["PaidFee"]);
                    if (dtReSubjectId.Rows.Count > 0)
                    {
                        foreach (DataRow rr in dtReSubjectId.Rows)
                        {
                            if (Convert.ToString(rr["ID"]) != "")
                            {
                                if (ExamID == "")
                                    ExamID = Convert.ToString(rr["ID"]);
                                else
                                    ExamID = ExamID + "," + Convert.ToString(rr["ID"]);
                            }

                        }
                    }
                    bussiness.Exam = ExamID;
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
    public static void ViewFile(string ReceiptNo, string type, string feeStatus)
    {
        try
        {
            OperationClass operationclass = new OperationClass();
            //Create Text File 
            //get data from tbladdminsion
            //Create Text File 
            //get data from tbladdminsion
            string table = "", tablesub = "", examName = "";
            if (type == "1")
            {
                table = "tblreexamstudentdetails";
                tablesub = "tblreexamsubjectcode";
                examName = "Semester Re-Exam";

            }
            else
            {
                table = "tblAtktexamstudentdetails";
                tablesub = "tblAtktexamsubjectcode";
                examName = "Semester Atkt-Exam";
            }
            DataTable dt = operationclass.GetTable4Command(string.Format(@"select a.ID,Receipt_No Receiptno,isnull(Roll_Number,0) Rollnumber,upper(Name) as 'Name',case when isnull(Gr_Number,0)=0 then 'N.A' else Gr_Number end 'GRNumber',upper(StudentCode) 'code', TOTALFEEAMOUNT 'TotalFee',PAIDFEE 'PaidFee',BALANCE 'Balance',convert(varchar,a.created_on,103) date,Batch_for 'Class',Stream,Class_Group, isnull(upper(Divison),'') division,case  WHEN SEMESTER=1 THEN 'First Semester' WHEN SEMESTER=2 THEN 'Second Semester'	WHEN SEMESTER=3 THEN 'Third Semester'	WHEN SEMESTER=4 THEN 'Fourth Semester'	end SEMESTER,upper(Companyname) Collegename,Address,
upper(Username) from {1} a,tblbatchmaster b,tblcompanymaster c,tblusermaster d where a.batch_id=b.batch_Id and receipt_no={0} and companycode={2} and userid={3}", ReceiptNo, table, Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(HttpContext.Current.Session["UserID"])));
           // HttpContext.Current.Session["FileName"] = operationclass.createREExamTextFile(dt, "semesterreexamreceipt.txt", examName, tablesub, feeStatus);
       //     HttpContext.Current.Session["FileName"] = operationclass.createREExamTextFile_HTML(dt, "semesterreexamreceipt", examName, tablesub, feeStatus);
        }
        catch (Exception)
        {

            throw;
        }

    }
}
