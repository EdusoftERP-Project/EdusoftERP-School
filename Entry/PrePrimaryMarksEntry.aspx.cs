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

public partial class Entry_PrePrimaryMarksEntry : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

        if (!IsPostBack)
        {
            OperationClass opration = new OperationClass();
            HttpContext.Current.Session["Subject"] = null;
            HttpContext.Current.Session["subjectid"] = null;
            if (Request.QueryString["Section"] != null && Request.QueryString["StudentCode"] != null && Request.QueryString["Standard"] != null && Request.QueryString["Division"] != null &&
                Request.QueryString["Semester"] != null && Request.QueryString["Subject"] != null && Request.QueryString["Isupdate"] != null && Request.QueryString["Year"] != null && Request.QueryString["UserID"] != null)
            {
                Session["Section"] = Request.QueryString["Section"].ToString();
                Session["StudentCode"] = Request.QueryString["StudentCode"].ToString();
                Session["Standard"] = Request.QueryString["Standard"].ToString();
                Session["Division"] = Request.QueryString["Division"].ToString();
                Session["Semester"] = Request.QueryString["Semester"].ToString();
                Session["Subject"] = Request.QueryString["Subject"].ToString();
                Session["Isupdate"] = Request.QueryString["Isupdate"].ToString();
                HttpContext.Current.Session["Subject"] = Request.QueryString["Subject"].ToString();
                HttpContext.Current.Session["Year"] = Request.QueryString["Year"].ToString();

                string Userid = string.Format(@"select distinct Staff_ID,name from tbl_hrstaffnew where staffuser='{0}' and acadmic_year={1}",
Request.QueryString["UserID"].ToString(), Request.QueryString["Year"].ToString());
                DataTable dt1 = opration.GetTable4Command(Userid);
                HttpContext.Current.Session["UserID"] = dt1.Rows[0]["Staff_ID"];
                HttpContext.Current.Session["Name"] = dt1.Rows[0]["name"];

                string selectstatment = string.Format(@"select distinct subjectCode from tblcoursemaster 
where class_name='{0}' and semester={1} and acadmic_year={2} and BatchCode='{3}' and Title like'%{4}%'",
Request.QueryString["Standard"].ToString(), Request.QueryString["Semester"].ToString(), Convert.ToInt32(HttpContext.Current.Session["Year"]), Request.QueryString["Section"].ToString(), Request.QueryString["Subject"].ToString());
                DataTable dt = opration.GetTable4Command(selectstatment);
                Session["subjectCodeid"] = dt.Rows[0]["subjectCode"];
            }
            else
            {
                HttpCookie myCookie = Request.Cookies["myCookie"];
                if (myCookie == null)
                {
                    Response.Redirect("~/frmlogin.aspx", false);
                    return;
                }
                if (!string.IsNullOrEmpty(myCookie.Values["UName"]))
                {
                    string UName = myCookie.Values["UName"].ToString();
                    string Ay = myCookie.Values["AC"].ToString();
                    string UI = myCookie.Values["UI"].ToString();
                    string Yr = myCookie.Values["Year"].ToString();
                    string tr = myCookie.Values["trust"].ToString();
                    string Ac = myCookie.Values["Access"].ToString();
                    string sn = myCookie.Values["Sname"].ToString();
                    string Name = myCookie.Values["Name"].ToString();
                    string GroupID = myCookie["GroupID"].ToString();
                    string GroupName = myCookie["GroupName"].ToString();


                    HttpContext.Current.Session["UserName"] = UName;
                    HttpContext.Current.Session["acadmicyear"] = Ay;
                    HttpContext.Current.Session["Year"] = Yr;
                    HttpContext.Current.Session["UserID"] = UI;
                    HttpContext.Current.Session["trust"] = tr;
                    HttpContext.Current.Session["Access"] = Ac;
                    HttpContext.Current.Session["Sname"] = sn;
                    HttpContext.Current.Session["Name"] = Name;
                }
            }
        }
    }



    [WebMethod]
    public static List<BusinessEntities> getexamid(string subject, string std, string sem)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();
        try
        {
            string sql = string.Format("select exam from tblcoursemaster where acadmic_year={1} and class_name='{2}' and title='{0}' and semester={3} and maxmarks='NAA'", subject.Trim().ToUpper(), Convert.ToInt32(HttpContext.Current.Session["Year"]), std, sem);
            DataTable dtstandard = operation.GetTable4Command(sql);
            for (int i = 0; i < dtstandard.Rows.Count; i++)
            {
                BusinessEntities business = new BusinessEntities();
                business.ClassFor = Convert.ToString(dtstandard.Rows[i]["exam"]);
                ilist.Add(business);
            }
        }
        catch (Exception ex)
        {
        }
        return ilist;


    }













    [WebMethod]
    public static List<BusinessEntities> GetStudentDetails(string BatchID, string SubjectCode, string Semester, int Isupdate, string ExamID, string studentCode, string ClassID, string Division)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        string TotalA = "";
        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            opration.AcadmicYear();

        try
        {
            string selectstatment = "";
            if (Isupdate == 1)
            {
                selectstatment = @"select b.student_Code code,a.roll_number,upper(b.surname+' '+b.name+' '+b.father_name) as 'Name' from tbladmissionfeemaster a,tblstudentmaster b where 
convert(varchar,b.student_Code)=applicant_type and isnull(iscancelled,0)=0 and rtrim(ltrim(lower(applicant_type))) !='new'";

                if (studentCode.ToUpper() == "YYY" || studentCode.Trim() == "")
                    selectstatment += string.Format(@" and batch_code='{0}' and student_Code not in (select StudentCode from tblstudentmarksdetails 
where Semester={3} and exam  in({2}) and batch_code='{0}' and Acadmic_Year={1} and subjectcode='{4}' and class_id='{5}'
and lower(division)='{6}') and a.Acadmic_Year={1}  and class_name='{5}' and lower(division)='{6}' order by a.roll_number",
BatchID, Convert.ToInt32(HttpContext.Current.Session["Year"]), ExamID, Semester, SubjectCode, ClassID, Division.ToLower());
                else
                    selectstatment += string.Format(@" and batch_code='{0}' and student_Code not in 
(select StudentCode from tblstudentmarksdetails where Semester={3} and exam  in({2}) and batch_code='{0}' and 
Acadmic_Year={1} and subjectcode='{4}' and StudentCode={5}  and class_id='{6}' and lower(division)='{7}') 
and a.Acadmic_Year={1} and student_code={5}  and class_name='{6}' and lower(division)='{7}' order by a.roll_number",
BatchID, Convert.ToInt32(HttpContext.Current.Session["Year"]), ExamID, Semester, SubjectCode, studentCode, ClassID, Division);
            }
            else
            {
                string count = opration.ExecuteScalar4Command(string.Format(@"select count(*) from tblstudentMarksDetails where Batch_Code='{0}' and Semester={1} and subjectcode='{2}' and Acadmic_year={3} and class_id='{4}' and lower(division)='{5}' ", BatchID, Semester, SubjectCode, Convert.ToInt32(HttpContext.Current.Session["Year"]), ClassID, Division.ToLower()));
                if (count != "" && count != "0" && count != "null" && count != null)
                {
                    selectstatment = @"select distinct b.studentCode code,a.roll_number,upper(a.surname+' '+a.name+' '+a.father_name) as 'Name'

from tbladmissionfeemaster a,tblstudentmarksdetails b where 
convert(varchar,b.studentCode)=applicant_type and rtrim(ltrim(lower(applicant_type))) !='new'";

                    if (studentCode.ToUpper() == "YYY" || studentCode.Trim() == "")
                        selectstatment += string.Format(@" and a.batch_Code='{0}' and a.batch_Code=b.Batch_Code and b.exam in({2}) and Semester={3} and subjectcode='{4}'  and b.class_id='{5}' and lower(b.division)='{6}' and a.Class_Name='{5}' and lower(a.division)='{6}' and a.Acadmic_Year={1} and a.acadmic_year=b.acadmic_year order by a.roll_number", BatchID.Trim().ToUpper(), Convert.ToInt32(HttpContext.Current.Session["Year"]), ExamID, Semester, SubjectCode, ClassID, Division);
                    else
                        selectstatment += string.Format(@" and a.batch_Code='{0}' and a.batch_Code=b.Batch_Code and b.exam in({2}) and studentcode={5}  and b.class_id='{6}' and lower(b.division)='{7}' and a.Class_Name='{5}' and lower(a.division)='{6}' and a.Acadmic_Year={1} and studentcode={5} and a.acadmic_year=b.acadmic_year order by a.roll_number", BatchID.Trim().ToUpper(), Convert.ToInt32(HttpContext.Current.Session["Year"]), ExamID, Semester, SubjectCode, studentCode, ClassID, Division);
                }
                else
                {
                    return null;
                }
            }

            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities bussinesss = new BusinessEntities();
                    bussinesss.StudentCode = Convert.ToString(row["code"]);
                    bussinesss.RollNumber = Convert.ToInt32(row["roll_number"]);
                    bussinesss.Name = Convert.ToString(row["Name"]);
                    string countTotal = opration.ExecuteScalar4Command(string.Format(@"select ISNULL(SUM(convert(int,marks)),0) from tblstudentMarksDetails a,tblcoursemaster b
                                where a.Acadmic_year=b.acadmic_year and a.subjectcode=b.subjectCode and a.Semester=b.Semester and a.Exam=b.Exam and a.Class_Id=b.class_name and 
                                StudentCode='{0}' and a.subjectcode='{1}' and a.Semester={2} and a.Acadmic_year={3}", Convert.ToString(row["code"]), SubjectCode, Semester, Convert.ToInt32(HttpContext.Current.Session["year"])));

                    bussinesss.num = Convert.ToInt32(countTotal == "" ? "0" : countTotal == "null" ? "0" : countTotal);
                    TotalA = opration.ExecuteScalar4Command(string.Format(@"select SUM(CONVERT(int,replace(maxmarks,'NA',0))) from tblcoursemaster where 
                        class_name='{2}'  and Exam<=15 and Semester ={0} and acadmic_year={1} and subjectCode={3}",
                                    Semester, Convert.ToInt32(HttpContext.Current.Session["Year"]), ClassID, SubjectCode));
                    bussinesss.UniformFee = Convert.ToDecimal(TotalA);
                    ilist.Add(bussinesss);
                }
            }
        }
        catch (Exception ex)
        {
        }
        return ilist;
    }

    [WebMethod]
    public static List<BusinessEntities> GetMaxMarks(string BatchID, string SubjectCode, Int32 Semester, string ExamID, string strclass)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            opration.AcadmicYear();

        DataTable dtmarks = opration.GetTable4Command(string.Format(@"select distinct exam,maxmarks from tblcoursemaster a,tblbatchmaster b where semester={0} and upper(b.batchCode)='{1}' and 
a.acadmic_year={3} and subjectCode='{2}' and exam in ({4}) and class_name='{5}'
and a.acadmic_year=b.acadmic_year order by exam desc", Semester, BatchID.ToUpper(), SubjectCode, Convert.ToInt32(HttpContext.Current.Session["Year"]),
                                                                    ExamID, strclass));
        if (dtmarks.Rows.Count > 0)
        {
            for (int i = 0; i < dtmarks.Rows.Count; i++)
            {
                BusinessEntities bussinesss = new BusinessEntities();

                bussinesss.Exam = Convert.ToString(dtmarks.Rows[i]["exam"]);
                bussinesss.MaxMarks = Convert.ToString(dtmarks.Rows[i]["maxmarks"]).ToUpper(); ;
                ilist.Add(bussinesss);

            }
        }
        return ilist;
    }

    [WebMethod]
    public static string GetMarkDetails(string SubjectCode, Int32 studentcode, Int32 RollNumber, Int32 Exam, Int32 Semester, string BatchID, string strclass, string Division)
    {
        OperationClass opration = new OperationClass();
        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            opration.AcadmicYear();

        string Marks = "0";
        try
        {
            Marks = opration.ExecuteScalar4Command(string.Format(@"select marks from tblstudentmarksdetails where subjectcode='{0}' and studentcode={1} 
and exam={3} and semester={4} and class_id='{5}' and division='{6}' and acadmic_year={7}", SubjectCode, studentcode, RollNumber, Exam, Semester, strclass, Division,
Convert.ToInt32(HttpContext.Current.Session["Year"])));
            if (Marks == "")
                Marks = "0";
        }
        catch (Exception)
        {
            return "0";
        }
        return Marks;
    }


    [WebMethod]
    public static string InsertupdateMarkDetails(List<string> ilist)
    {
        string strResult = "";
        OperationClass operationclass = new OperationClass();
        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            operationclass.AcadmicYear();

        try
        {
            if (ilist[6].ToUpper() != "AA")
            {
            string insertstatement = "";
            if (ilist[8] == "1")
            {
                insertstatement = string.Format(@"if not exists(select * from tblstudentMarksDetails where Batch_Code='{0}' and StudentCode={1} and Exam={3} and Semester={4} and upper(subjectcode)='{5}' and Acadmic_year={7} and class_Id='{9}' and lower(division)=lower('{10}'))
begin insert into tblstudentMarksDetails(
Batch_Code,
StudentCode,
Roll_Number,
Exam,
Semester,
SubjectCode,
Marks,
Acadmic_year,
Created_on,
Created_by,
class_Id,
division

)
values('{0}',{1},{2},{3},{4},'{5}','{6}',{7},getdate(),{8},'{9}','{10}')
select @@IDENTITY
end else begin select -2 end", ilist[0].Trim().ToUpper(),
                             Convert.ToInt32(ilist[1] == "" ? "0" : ilist[1] == "null" ? "0" : ilist[1]),
                             Convert.ToInt32(ilist[2] == "" ? "0" : ilist[2] == "null" ? "0" : ilist[2]),
                             ilist[3], ilist[4], ilist[5].ToUpper().Replace("'", "''"), ilist[6],
                             Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(HttpContext.Current.Session["UserID"]), ilist[9], ilist[10].ToUpper());

            }
            else
            {

                insertstatement = string.Format(@"if not exists(select * from tblstudentMarksDetails where Batch_Code='{0}' and StudentCode={1} and Exam={3} and Semester={4} and upper(subjectcode)='{5}' and Acadmic_year={7} and class_Id='{10}' and lower(division)=lower('{11}'))
begin insert into tblstudentMarksDetails(
Batch_Code,
StudentCode,
Roll_Number,
Exam,
Semester,
SubjectCode,
Marks,
Acadmic_year,
Created_on,
Created_by,
class_Id,
division
)
values('{0}',{1},{2},{3},{4},'{5}','{6}',{7},getdate(),{8},'{10}','{11}')
select @@IDENTITY
end else begin 
update tblstudentMarksDetails set
Batch_Code='{0}',
StudentCode={1},
Roll_Number={2},
Exam={3},
Semester={4},
Marks='{6}',
Modified_on=getdate(),
Modified_by={8},class_id='{10}',division='{11}'
where StudentCode={1} and Exam={3} and Semester={4} and upper(SubjectCode)='{5}' and Acadmic_year={7} select {9}


end", ilist[0].Trim().ToUpper(),
             Convert.ToInt32(ilist[1] == "" ? "0" : ilist[1] == "null" ? "0" : ilist[1]),
             Convert.ToInt32(ilist[2] == "" ? "0" : ilist[2] == "null" ? "0" : ilist[2]),
             ilist[3], ilist[4], ilist[5].ToUpper().Replace("'", "''"), ilist[6],
             Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(HttpContext.Current.Session["UserID"]), Convert.ToInt32(ilist[7] == "" ? "0" : ilist[7] == "null" ? "0" : ilist[7]), ilist[9], ilist[10].ToUpper());

            }
            strResult = operationclass.ExecuteScalar4Command(insertstatement);
        }
        }
        catch (Exception)
        {
            return null;
        }
        return strResult;
    }

    [WebMethod]
    public static string GetMaxMarksone(string SubjectCode, Int32 Exam, Int32 Semester, string BatchID, string strclass)
    {
        OperationClass opration = new OperationClass();
        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            opration.AcadmicYear();

        string MaxMarks = "0";
        try
        {

            MaxMarks = opration.ExecuteScalar4Command(string.Format(@"select distinct MaxMarks from tblCourseMaster a,tblbatchmaster b 
where subjectcode='{0}' and exam={1} and semester={2} and upper(a.batchCode)='{3}' and class_name='{4}' and 
batch_for=class_name and a.acadmic_year=b.acadmic_year and a.acadmic_year={5}", SubjectCode, Exam, Semester, BatchID.Trim().ToUpper(), strclass, Convert.ToInt32(HttpContext.Current.Session["Year"])));
            if (MaxMarks == "")
                MaxMarks = "0";
        }
        catch (Exception)
        {
            return "0";
        }
        return MaxMarks;
    }
    
    [WebMethod]
    public static List<string> GetBatchCodeOnKeyEnter(string BatchCode)
    {
        List<string> ilist = new List<string>();
        OperationClass opration = new OperationClass();
        try
        {
            string selectstatment = string.Format(@"select BatchId,batchCode from tblbatchcodemaster where ltrim(rtrim(batchcode)) like '{1}%' and acadmic_year={0} and ltrim(rtrim(batchcode)) not like 'prim%' and ltrim(rtrim(batchcode)) not like 'seco%'", Convert.ToInt32(HttpContext.Current.Session["Year"]), BatchCode.Trim());
            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                    ilist.Add(Convert.ToString(rows["batchCode"]));

            }

        }
        catch (Exception ec)
        {
            return null;
        }
        return ilist;
    }
}
