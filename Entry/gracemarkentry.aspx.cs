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

public partial class Entry_gracemarkentry : System.Web.UI.Page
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
    public static List<BusinessEntities> GetBatchcodemastercourse(string ID)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();
        string sql = "";
        try
        {
            if (ID == "1")
                sql = string.Format(@"select distinct batchCode from tblbatchcodemaster where ltrim(rtrim(batchcode)) like 'pre%' 
                                    and acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"]));
            else if (ID == "2")
                sql = string.Format(@"select distinct batchCode from tblbatchcodemaster where ltrim(rtrim(batchcode)) like 'prim%' 
                                    and acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"]));
            else if (ID == "3")
                sql = string.Format(@"select distinct batchCode from tblbatchcodemaster where ltrim(rtrim(batchcode)) like 'seco%' 
                                    and acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"]));
            else if (ID == "4")
                sql = string.Format(@"select distinct batchCode from tblbatchcodemaster where ltrim(rtrim(batchcode)) like 'jr%' 
                                    and acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"]));
            else
                sql = string.Format(@"select distinct batchCode from tblbatchcodemaster where ltrim(rtrim(batchcode)) like 'kind%' 
                                    and acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"]));


            DataTable dtstandard = operation.GetTable4Command(sql);
            for (int i = 0; i < dtstandard.Rows.Count; i++)
            {
                BusinessEntities business = new BusinessEntities();

                business.BatchCode = Convert.ToString(dtstandard.Rows[i]["batchcode"]);
                ilist.Add(business);
            }
        }
        catch (Exception ex)
        {
        }
        return ilist;
    }


    [WebMethod]
    public static List<BusinessEntities> GetStandard(string BatchCode)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();
        try
        {
            string sql = string.Format(@"select Batch_for from tblBatchmaster where upper(BatchCode) = '{0}' and acadmic_year={1}  and Batch_for ='ix'  order by 
case when Batch_for ='v' then 1
when Batch_for ='vi' then 2
when Batch_for ='vii' then 3
when Batch_for ='viii' then 4
when Batch_for ='ix' then 5
when Batch_for ='x' then 6
end", BatchCode.Trim().ToUpper(), Convert.ToInt32(HttpContext.Current.Session["Year"]));
            DataTable dtstandard = operation.GetTable4Command(sql);
            for (int i = 0; i < dtstandard.Rows.Count; i++)
            {
                BusinessEntities business = new BusinessEntities();
                business.ClassFor = Convert.ToString(dtstandard.Rows[i]["Batch_for"]);
                ilist.Add(business);
            }
        }
        catch (Exception ex)
        {
        }
        return ilist;


    }



    [WebMethod]
    public static List<BusinessEntities> GetStudentDetails(string BatchCode, string SubjectCode, Int32 Semester, Int32 Isupdate, string ExamID, string studentCode, string ClassID, string Division)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        string TotalA = "";
        string TotalB = "";
        string TotalC = "";

        string minmarks = "";
        string minmarks1 = "";
        string ninth = "";
        string countTotalA = "", countTotalB = "", countTotalC = "",countpreviousgrace = "",countpreviousgraceunit = "";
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
                    selectstatment += string.Format(@" and Batch_Code='{0}' and student_Code in (select StudentCode from tblstudentmarksdetails 
where Semester={3} and exam  in({2}) and Batch_Code='{0}' and Acadmic_Year={1} and subjectcode='{4}' and class_name='{5}' 
and lower(division)='{6}') and a.Acadmic_Year={1}  and class_name='{5}' and lower(division)='{6}' order by a.roll_number",
BatchCode, Convert.ToInt32(HttpContext.Current.Session["Year"]), ExamID, Semester, SubjectCode, ClassID, Division.ToLower());
                else
                    selectstatment += string.Format(@" and Batch_Code='{0}' and student_Code  in 
(select StudentCode from tblstudentmarksdetails where Semester={3} and exam  in({2}) and Batch_Code='{0}' and 
Acadmic_Year={1} and subjectcode='{4}' and StudentCode={5}  and class_name='{6}' and lower(division)='{7}') 
and a.Acadmic_Year={1} and student_code={5}  and class_name='{6}' and lower(division)='{7}' order by a.roll_number",
BatchCode, Convert.ToInt32(HttpContext.Current.Session["Year"]), ExamID, Semester, SubjectCode, studentCode, ClassID, Division);
            }
            else
            {
                string count = opration.ExecuteScalar4Command(string.Format(@"select count(*) from tblstudentMarksDetails where Batch_Code='{0}' and Semester={1} and subjectcode='{2}' and Acadmic_year={3} and class_id='{4}' and lower(division)='{5}'", BatchCode, Semester, SubjectCode, Convert.ToInt32(HttpContext.Current.Session["Year"]), ClassID, Division.ToLower()));
                if (count != "" && count != "0" && count != "null" && count != null)
                {
                    selectstatment = @"select distinct b.studentCode code,a.roll_number,upper(a.surname+' '+a.name+' '+a.father_name) as 'Name'

from tbladmissionfeemaster a,tblstudentmarksdetails b where 
convert(varchar,b.studentCode)=applicant_type and rtrim(ltrim(lower(applicant_type))) !='new'";

                    if (studentCode.ToUpper() == "YYY" || studentCode.Trim() == "")
                        selectstatment += string.Format(@" and a.Batch_Code='{0}' and a.batch_code=b.Batch_Code and b.exam in({2}) and Semester={3} and subjectcode='{4}'  and b.class_id='{5}' and lower(b.division)='{6}' and a.Acadmic_Year={1}  order by a.roll_number", BatchCode, Convert.ToInt32(HttpContext.Current.Session["Year"]), ExamID, Semester, SubjectCode, ClassID, Division);
                    else
                        selectstatment += string.Format(@" and a.Batch_Code='{0}' and a.batch_code=b.Batch_Code and b.exam in({2}) and studentcode={5}  and b.class_id='{6}' and lower(b.division)='{7}' and a.Acadmic_Year={1} and studentcode={5} order by a.roll_number", BatchCode, Convert.ToInt32(HttpContext.Current.Session["Year"]), ExamID, Semester, SubjectCode, studentCode, ClassID, Division);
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
                    if (Semester == 3)
                    {
                        countTotalA = opration.ExecuteScalar4Command(string.Format(@"select ISNULL(SUM(convert(int,marks)),0) from tblstudentMarksDetails a,tblcoursemaster b
                                where a.Acadmic_year=b.acadmic_year and a.subjectcode=b.subjectCode and a.Semester=b.Semester and a.Exam=b.Exam and a.Class_Id=b.class_name and 
                                StudentCode='{0}' and a.subjectcode='{1}' and a.Semester=3 and a.Acadmic_year={3}", Convert.ToString(row["code"]), SubjectCode, Semester, Convert.ToInt32(HttpContext.Current.Session["year"])));

                        countpreviousgrace = opration.ExecuteScalar4Command(string.Format(@"  select ISNULL(SUM(convert(int,Grace)),0) from tblstudentGraceDetails where Exam<=30   and Acadmic_year={3} and subjectcode='{1}' and StudentCode={0}  and  Semester=1", Convert.ToString(row["code"]), SubjectCode, Semester, Convert.ToInt32(HttpContext.Current.Session["year"])));

                        countpreviousgraceunit = opration.ExecuteScalar4Command(string.Format(@"  select ISNULL(SUM(convert(int,Grace)),0) from tblstudentGraceDetails where Exam<=30   and Acadmic_year={3} and subjectcode='{1}' and StudentCode={0}  and  Semester=3", Convert.ToString(row["code"]), SubjectCode, Semester, Convert.ToInt32(HttpContext.Current.Session["year"])));
                                  
                        if (Isupdate == 1 || Isupdate == 2)
                            countTotalB = opration.ExecuteScalar4Command(string.Format(@"select ISNULL(SUM(convert(int,marks)),0) from tblstudentMarksDetails a,tblcoursemaster b
 where a.Acadmic_year=b.acadmic_year and a.subjectcode=b.subjectCode and a.Semester=b.Semester and a.Exam=b.Exam and a.Class_Id=b.class_name and 
   StudentCode='{0}' and a.subjectcode='{1}' and a.Semester=1 and a.Acadmic_year={3}", Convert.ToString(row["code"]), SubjectCode, Semester, Convert.ToInt32(HttpContext.Current.Session["year"])));
                        if (Isupdate == 1 || Isupdate == 2)
                            countTotalC = opration.ExecuteScalar4Command(string.Format(@"select ISNULL(SUM(convert(int,marks)),0) from tblstudentMarksDetails a,tblcoursemaster b
 where a.Acadmic_year=b.acadmic_year and a.subjectcode=b.subjectCode and a.Semester=b.Semester and a.Exam=b.Exam and a.Class_Id=b.class_name and 
   StudentCode='{0}' and a.subjectcode='{1}' and a.Semester in(1,3) and a.Acadmic_year={3}", Convert.ToString(row["code"]), SubjectCode, Semester, Convert.ToInt32(HttpContext.Current.Session["year"])));
                        else
                            countTotalC = opration.ExecuteScalar4Command(string.Format(@"select ISNULL(SUM(convert(int,marks)),0) from tblstudentMarksDetails a,tblcoursemaster b
 where a.Acadmic_year=b.acadmic_year and a.subjectcode=b.subjectCode and a.Semester=b.Semester and a.Exam=b.Exam and a.Class_Id=b.class_name and 
   StudentCode='{0}' and a.subjectcode='{1}' and a.Semester=3 and a.Acadmic_year={3}", Convert.ToString(row["code"]), SubjectCode, Semester, Convert.ToInt32(HttpContext.Current.Session["year"])));


                    }
                    if (Semester == 1)
                    {
                        countpreviousgrace = opration.ExecuteScalar4Command(string.Format(@"  select ISNULL(SUM(convert(int,Grace)),0) from tblstudentGraceDetails where Exam<=30   and Acadmic_year={3} and subjectcode='{1}' and StudentCode={0}  and  Semester=1", Convert.ToString(row["code"]), SubjectCode, Semester, Convert.ToInt32(HttpContext.Current.Session["year"])));

                        countpreviousgraceunit = opration.ExecuteScalar4Command(string.Format(@"  select ISNULL(SUM(convert(int,Grace)),0) from tblstudentGraceDetails where Exam<=30   and Acadmic_year={3} and subjectcode='{1}' and StudentCode={0}  and  Semester=3", Convert.ToString(row["code"]), SubjectCode, Semester, Convert.ToInt32(HttpContext.Current.Session["year"])));
                                              
                        countTotalA = opration.ExecuteScalar4Command(string.Format(@"select ISNULL(SUM(convert(int,marks)),0) from tblstudentMarksDetails a,tblcoursemaster b
where a.Acadmic_year=b.acadmic_year and a.subjectcode=b.subjectCode and a.Semester=b.Semester and a.Exam=b.Exam and a.Class_Id=b.class_name and 
 StudentCode='{0}' and a.subjectcode='{1}' and a.Semester=3 and a.Acadmic_year={3}", Convert.ToString(row["code"]), SubjectCode, Semester, Convert.ToInt32(HttpContext.Current.Session["year"])));

                        countTotalB = opration.ExecuteScalar4Command(string.Format(@"select ISNULL(SUM(convert(int,marks)),0) from tblstudentMarksDetails a,tblcoursemaster b
 where a.Acadmic_year=b.acadmic_year and a.subjectcode=b.subjectCode and a.Semester=b.Semester and a.Exam=b.Exam and a.Class_Id=b.class_name and 
   StudentCode='{0}' and a.subjectcode='{1}' and a.Semester=1 and a.Acadmic_year={3}", Convert.ToString(row["code"]), SubjectCode, Semester, Convert.ToInt32(HttpContext.Current.Session["year"])));

                        countTotalC = opration.ExecuteScalar4Command(string.Format(@"select ISNULL(SUM(convert(int,marks)),0) from tblstudentMarksDetails a,tblcoursemaster b
 where a.Acadmic_year=b.acadmic_year and a.subjectcode=b.subjectCode and a.Semester=b.Semester and a.Exam=b.Exam and a.Class_Id=b.class_name and 
   StudentCode='{0}' and a.subjectcode='{1}' and a.Semester in(1,3) and a.Acadmic_year={3}", Convert.ToString(row["code"]), SubjectCode, Semester, Convert.ToInt32(HttpContext.Current.Session["year"])));






                    }
                    if (Semester == 4)
                    {
                        countpreviousgrace = opration.ExecuteScalar4Command(string.Format(@"  select ISNULL(SUM(convert(int,Grace)),0) from tblstudentGraceDetails where Exam<=30   and Acadmic_year={3} and subjectcode='{1}' and StudentCode={0}  and  Semester=2", Convert.ToString(row["code"]), SubjectCode, Semester, Convert.ToInt32(HttpContext.Current.Session["year"])));

                        countpreviousgraceunit = opration.ExecuteScalar4Command(string.Format(@"  select ISNULL(SUM(convert(int,Grace)),0) from tblstudentGraceDetails where Exam<=30   and Acadmic_year={3} and subjectcode='{1}' and StudentCode={0}  and  Semester=4", Convert.ToString(row["code"]), SubjectCode, Semester, Convert.ToInt32(HttpContext.Current.Session["year"])));
                     
                         
                        countTotalA = opration.ExecuteScalar4Command(string.Format(@"select ISNULL(SUM(convert(int,marks)),0) from tblstudentMarksDetails a,tblcoursemaster b
where a.Acadmic_year=b.acadmic_year and a.subjectcode=b.subjectCode and a.Semester=b.Semester and a.Exam=b.Exam and a.Class_Id=b.class_name and 
 StudentCode='{0}' and a.subjectcode='{1}' and a.Semester=4 and a.Acadmic_year={3}", Convert.ToString(row["code"]), SubjectCode, Semester, Convert.ToInt32(HttpContext.Current.Session["year"])));

                        countTotalB = opration.ExecuteScalar4Command(string.Format(@"select ISNULL(SUM(convert(int,marks)),0) from tblstudentMarksDetails a,tblcoursemaster b
 where a.Acadmic_year=b.acadmic_year and a.subjectcode=b.subjectCode and a.Semester=b.Semester and a.Exam=b.Exam and a.Class_Id=b.class_name and 
   StudentCode='{0}' and a.subjectcode='{1}' and a.Semester=2 and a.Acadmic_year={3}", Convert.ToString(row["code"]), SubjectCode, Semester, Convert.ToInt32(HttpContext.Current.Session["year"])));

                        countTotalC = opration.ExecuteScalar4Command(string.Format(@"select ISNULL(SUM(convert(int,marks)),0) from tblstudentMarksDetails a,tblcoursemaster b
 where a.Acadmic_year=b.acadmic_year and a.subjectcode=b.subjectCode and a.Semester=b.Semester and a.Exam=b.Exam and a.Class_Id=b.class_name and 
   StudentCode='{0}' and a.subjectcode='{1}' and a.Semester in(4,2) and a.Acadmic_year={3}", Convert.ToString(row["code"]), SubjectCode, Semester, Convert.ToInt32(HttpContext.Current.Session["year"])));


                    }
                    if (Semester == 2)
                    {
                        countpreviousgrace = opration.ExecuteScalar4Command(string.Format(@"  select ISNULL(SUM(convert(int,Grace)),0) from tblstudentGraceDetails where Exam<=30   and Acadmic_year={3} and subjectcode='{1}' and StudentCode={0}  and  Semester=2", Convert.ToString(row["code"]), SubjectCode, Semester, Convert.ToInt32(HttpContext.Current.Session["year"])));

                        countpreviousgraceunit = opration.ExecuteScalar4Command(string.Format(@"  select ISNULL(SUM(convert(int,Grace)),0) from tblstudentGraceDetails where Exam<=30   and Acadmic_year={3} and subjectcode='{1}' and StudentCode={0}  and  Semester=4", Convert.ToString(row["code"]), SubjectCode, Semester, Convert.ToInt32(HttpContext.Current.Session["year"])));
                         

                        countTotalA = opration.ExecuteScalar4Command(string.Format(@"select ISNULL(SUM(convert(int,marks)),0) from tblstudentMarksDetails a,tblcoursemaster b
where a.Acadmic_year=b.acadmic_year and a.subjectcode=b.subjectCode and a.Semester=b.Semester and a.Exam=b.Exam and a.Class_Id=b.class_name and 
 StudentCode='{0}' and a.subjectcode='{1}' and a.Semester=4 and a.Acadmic_year={3}", Convert.ToString(row["code"]), SubjectCode, Semester, Convert.ToInt32(HttpContext.Current.Session["year"])));

                        countTotalB = opration.ExecuteScalar4Command(string.Format(@"select ISNULL(SUM(convert(int,marks)),0) from tblstudentMarksDetails a,tblcoursemaster b
 where a.Acadmic_year=b.acadmic_year and a.subjectcode=b.subjectCode and a.Semester=b.Semester and a.Exam=b.Exam and a.Class_Id=b.class_name and 
   StudentCode='{0}' and a.subjectcode='{1}' and a.Semester=2 and a.Acadmic_year={3}", Convert.ToString(row["code"]), SubjectCode, Semester, Convert.ToInt32(HttpContext.Current.Session["year"])));

                        countTotalC = opration.ExecuteScalar4Command(string.Format(@"select ISNULL(SUM(convert(int,marks)),0) from tblstudentMarksDetails a,tblcoursemaster b
 where a.Acadmic_year=b.acadmic_year and a.subjectcode=b.subjectCode and a.Semester=b.Semester and a.Exam=b.Exam and a.Class_Id=b.class_name and 
   StudentCode='{0}' and a.subjectcode='{1}' and a.Semester in(4,2) and a.Acadmic_year={3}", Convert.ToString(row["code"]), SubjectCode, Semester, Convert.ToInt32(HttpContext.Current.Session["year"])));


                    }
                    bussinesss.num = Convert.ToInt32(countTotalA == "" ? "0" : countTotalA == "null" ? "0" : countTotalA);
                    bussinesss.Phone = Convert.ToInt32(countTotalB == "" ? "0" : countTotalB == "null" ? "0" : countTotalB);
                    bussinesss.Total1 = Convert.ToInt32(countTotalC == "" ? "0" : countTotalC == "null" ? "0" : countTotalC);
                    if (Semester == 3)
                    {

                        TotalA = opration.ExecuteScalar4Command(string.Format(@"select SUM(CONVERT(int,replace(maxmarks,'NAA',0))) from tblcoursemaster where 
                        class_name='{2}'  and Exam<=15 and Semester =3 and acadmic_year={1} and subjectCode={3}",
                                        Semester, Convert.ToInt32(HttpContext.Current.Session["Year"]), ClassID, SubjectCode));
                        TotalB = opration.ExecuteScalar4Command(string.Format(@"select SUM(CONVERT(int,replace(maxmarks,'NAA',0))) from tblcoursemaster where 
                        class_name='{2}'  and Exam>=16 and Semester =3 and acadmic_year={1} and subjectCode={3}",
                                          Semester, Convert.ToInt32(HttpContext.Current.Session["Year"]), ClassID, SubjectCode));
                        TotalC = opration.ExecuteScalar4Command(string.Format(@"select SUM(CONVERT(int,replace(maxmarks,'NAA',0))) from tblcoursemaster where 
                        class_name='{2}' and Semester =3 and acadmic_year={1} and subjectCode={3}",
                                          Semester, Convert.ToInt32(HttpContext.Current.Session["Year"]), ClassID, SubjectCode));
                    }
                    if (Semester == 4)
                    {
                        TotalA = opration.ExecuteScalar4Command(string.Format(@"select SUM(CONVERT(int,replace(maxmarks,'NAA',0))) from tblcoursemaster where 
                        class_name='{2}'  and Exam<=15 and Semester =4 and acadmic_year={1} and subjectCode={3}",
                                      Semester, Convert.ToInt32(HttpContext.Current.Session["Year"]), ClassID, SubjectCode));
                        TotalB = opration.ExecuteScalar4Command(string.Format(@"select SUM(CONVERT(int,replace(maxmarks,'NAA',0))) from tblcoursemaster where 
                        class_name='{2}'  and Exam>=16 and Semester =4 and acadmic_year={1} and subjectCode={3}",
                                          Semester, Convert.ToInt32(HttpContext.Current.Session["Year"]), ClassID, SubjectCode));
                        TotalC = opration.ExecuteScalar4Command(string.Format(@"select SUM(CONVERT(int,replace(maxmarks,'NAA',0))) from tblcoursemaster where 
                        class_name='{2}' and Semester =4 and acadmic_year={1} and subjectCode={3}",
                                          Semester, Convert.ToInt32(HttpContext.Current.Session["Year"]), ClassID, SubjectCode));
                    }
                    if (Semester == 1)
                    {
                        TotalA = opration.ExecuteScalar4Command(string.Format(@"select SUM(CONVERT(int,replace(maxmarks,'NAA',0))) from tblcoursemaster where 
                        class_name='{2}'  and Exam<=15 and Semester =3 and acadmic_year={1} and subjectCode={3}",
                                                            Semester, Convert.ToInt32(HttpContext.Current.Session["Year"]), ClassID, SubjectCode));
                        TotalB = opration.ExecuteScalar4Command(string.Format(@"select SUM(CONVERT(int,replace(maxmarks,'NAA',0))) from tblcoursemaster where 
                        class_name='{2}'  and Exam>=16 and Semester =1 and acadmic_year={1} and subjectCode={3}",
                                          Semester, Convert.ToInt32(HttpContext.Current.Session["Year"]), ClassID, SubjectCode));
                        TotalC = opration.ExecuteScalar4Command(string.Format(@"select SUM(CONVERT(int,replace(maxmarks,'NAA',0))) from tblcoursemaster where 
                        class_name='{2}' and Semester in (1,3) and acadmic_year={1} and subjectCode={3}",
                                          Semester, Convert.ToInt32(HttpContext.Current.Session["Year"]), ClassID, SubjectCode));
                    }
                    if (Semester == 2)
                    {
                        TotalA = opration.ExecuteScalar4Command(string.Format(@"select SUM(CONVERT(int,replace(maxmarks,'NAA',0))) from tblcoursemaster where 
                        class_name='{2}'  and Exam<=15 and Semester =4 and acadmic_year={1} and subjectCode={3}",
                                      Semester, Convert.ToInt32(HttpContext.Current.Session["Year"]), ClassID, SubjectCode));
                        TotalB = opration.ExecuteScalar4Command(string.Format(@"select SUM(CONVERT(int,replace(maxmarks,'NAA',0))) from tblcoursemaster where 
                        class_name='{2}'  and Exam>=16 and Semester =2 and acadmic_year={1} and subjectCode={3}",
                                          Semester, Convert.ToInt32(HttpContext.Current.Session["Year"]), ClassID, SubjectCode));
                        TotalC = opration.ExecuteScalar4Command(string.Format(@"select SUM(CONVERT(int,replace(maxmarks,'NAA',0))) from tblcoursemaster where 
                        class_name='{2}' and Semester in(4,2) and acadmic_year={1} and subjectCode={3}",
                                          Semester, Convert.ToInt32(HttpContext.Current.Session["Year"]), ClassID, SubjectCode));
                    }
                    if (ClassID == "IX" || ClassID == "X" || ClassID.ToUpper() == "NINTH" || ClassID.ToUpper() == "NINTEH" || ClassID.ToUpper() == "TENTH")
                    {
                        if (Semester == 1)
                            ninth = opration.ExecuteScalar4Command(string.Format(@"select marks from tblstudentMarksDetails 
where Acadmic_year={0} and Exam=16 and Class_Id='{1}'
and StudentCode={2} and Semester=1
and RTRIM(LTRIM(upper(marks)))like 'A%' or RTRIM(LTRIM(upper(marks)))like 'B%' or
 RTRIM(LTRIM(upper(marks)))like 'C%' or  RTRIM(LTRIM(upper(marks)))like 'D%' or  RTRIM(LTRIM(upper(marks)))like 'E%'", Convert.ToInt32(HttpContext.Current.Session["Year"]), ClassID, Convert.ToString(row["code"]), BatchCode));
                    }

                    if (Semester == 1 || Semester == 3)
                    {
                        minmarks = opration.ExecuteScalar4Command(string.Format(@"  
 select SUM(CONVERT(int,replace(MinMarks,'NAA',0))) from tblcoursemaster where 
  subjectcode='{1}' and  class_name='{5}' and BatchCode='{4}' and Semester=1 and Acadmic_year={3}", Convert.ToString(row["code"]), SubjectCode, Semester, Convert.ToInt32(HttpContext.Current.Session["year"]), BatchCode, ClassID));


                        minmarks1 = opration.ExecuteScalar4Command(string.Format(@" select  SUM(CONVERT(int,replace(MinMarks,'NAA',0)))  from tblcoursemaster where 
  subjectcode='{1}' and  class_name='{5}' and BatchCode='{4}' and Semester=3 and Acadmic_year={3}", Convert.ToString(row["code"]), SubjectCode, Semester, Convert.ToInt32(HttpContext.Current.Session["year"]), BatchCode, ClassID));

                    }
                    else
                    {
                        minmarks = opration.ExecuteScalar4Command(string.Format(@"  
 select SUM(CONVERT(int,replace(MinMarks,'NAA',0))) from tblcoursemaster where 
  subjectcode='{1}' and  class_name='{5}' and BatchCode='{4}' and Semester=2 and Acadmic_year={3}", Convert.ToString(row["code"]), SubjectCode, Semester, Convert.ToInt32(HttpContext.Current.Session["year"]), BatchCode, ClassID));


                        minmarks1 = opration.ExecuteScalar4Command(string.Format(@" select  SUM(CONVERT(int,replace(MinMarks,'NAA',0)))  from tblcoursemaster where 
  subjectcode='{1}' and  class_name='{5}' and BatchCode='{4}' and Semester=4 and Acadmic_year={3}", Convert.ToString(row["code"]), SubjectCode, Semester, Convert.ToInt32(HttpContext.Current.Session["year"]), BatchCode, ClassID));


                    }
                    bussinesss.UniformFee = Convert.ToDecimal(TotalA == "" ? "0" : TotalA);
                    bussinesss.BalanceFee = Convert.ToDecimal(TotalB == "" ? "0" : TotalB);
                    bussinesss.UniformFee2 = Convert.ToDecimal(TotalC == "" ? "0" : TotalC);
                    bussinesss.StuDob = Convert.ToString(ninth == "" ? "0" : ninth);
                    bussinesss.StuSchool = Convert.ToString(minmarks == "" ? "0" : minmarks);
                    bussinesss.ParentName = Convert.ToString(minmarks1 == "" ? "0" : minmarks1);
                    bussinesss.Confirm = Convert.ToString(countpreviousgrace == "" ? "NAA" : countpreviousgrace == "0" ? "NAA" : countpreviousgrace);
                    bussinesss.StuComment = Convert.ToString(countpreviousgraceunit == "" ? "NAA" : countpreviousgraceunit == "0" ? "NAA" : countpreviousgraceunit);
                   


                    if (Semester == 1 || Semester == 3)
                    {
                        if (Semester == 1)
                        {
                            if (bussinesss.Phone > Convert.ToInt32(minmarks))
                            {
                              
                               // ilist.Add(bussinesss);
                            }
                            else
                            {
                                ilist.Add(bussinesss);
                            }
                        }
                        else
                        {
                            if (bussinesss.num > Convert.ToInt32(minmarks1))
                            {
                               
                               // ilist.Add(bussinesss);
                            }
                            else
                            {
                                ilist.Add(bussinesss);
                            }
                        }
                    }
                    else if (Semester == 2 || Semester == 4)
                    {
                        if (Semester == 2)
                        {
                            if (bussinesss.Phone > Convert.ToInt32(minmarks))
                            {
                               
                            }
                            else
                            {
                                ilist.Add(bussinesss);   
                            }
                        }
                        else
                        {
                            if (bussinesss.num > Convert.ToInt32(minmarks1))
                            {
                               // ilist.Add(bussinesss);
                            }
                            else
                            {
                              ilist.Add(bussinesss);   
                            }
                        }
                    }
                    else 
                    {
                        ilist.Add(bussinesss);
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
    public static List<BusinessEntities> GetMaxMarks(string BatchCode, string SubjectCode, Int32 Semester, string ExamID, string strclass)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            opration.AcadmicYear();

        DataTable dtmarks = new DataTable();
        DataTable dtmarks1 = new DataTable();
        DataTable dtmarks2 = new DataTable();
        DataTable dtmarks11 = new DataTable();
        if (Semester == 1)
        {
            dtmarks = opration.GetTable4Command(string.Format(@"select exam,maxmarks from tblcoursemaster where semester=3 and upper(BatchCode)='{1}' and 
acadmic_year={3} and subjectcode='{2}' and exam<=15 and class_name='{5}' ", Semester, BatchCode.ToUpper(), SubjectCode, Convert.ToInt32(HttpContext.Current.Session["Year"]),
                                                                    ExamID, strclass));
        }
        else if (Semester == 2)
        {
            dtmarks = opration.GetTable4Command(string.Format(@"select exam,maxmarks from tblcoursemaster where semester=4 and upper(BatchCode)='{1}' and 
acadmic_year={3} and subjectcode='{2}' and exam<=15 and class_name='{5}' ", Semester, BatchCode.ToUpper(), SubjectCode, Convert.ToInt32(HttpContext.Current.Session["Year"]),
                                                                    ExamID, strclass));
        }

        if (Semester == 1)
        {
            dtmarks1 = opration.GetTable4Command(string.Format(@"select exam,maxmarks from tblcoursemaster where semester=1 and upper(BatchCode)='{1}' and 
            acadmic_year={3} and subjectcode='{2}' and exam>15 and class_name='{5}'", Semester, BatchCode.ToUpper(), SubjectCode, Convert.ToInt32(HttpContext.Current.Session["Year"]),
                                                                       ExamID, strclass));

        }
        else if (Semester == 2)
        {
            dtmarks1 = opration.GetTable4Command(string.Format(@"select exam,maxmarks from tblcoursemaster where semester=2 and upper(BatchCode)='{1}' and 
            acadmic_year={3} and subjectcode='{2}' and exam>15 and class_name='{5}'", Semester, BatchCode.ToUpper(), SubjectCode, Convert.ToInt32(HttpContext.Current.Session["Year"]),
                                                                      ExamID, strclass));
        }
        else
        {
            dtmarks = opration.GetTable4Command(string.Format(@"select exam,maxmarks from tblcoursemaster where semester={0} and upper(BatchCode)='{1}' and 
            acadmic_year={3} and subjectcode='{2}' and exam in ({4}) and class_name='{5}'", Semester, BatchCode.ToUpper(), SubjectCode, Convert.ToInt32(HttpContext.Current.Session["Year"]),
                                                                       ExamID, strclass));
        }
//        dtmarks11 = opration.GetTable4Command(string.Format(@"select first.exam, first.maxmarks 
//from (select exam,maxmarks from tblcoursemaster where semester={0} and upper(BatchCode)='{1}' and 
//acadmic_year={3} and subjectcode='{2}' and exam in (8,9,10,11,12,13,14,15,16,17,18,19) and class_name='{1}') first
//union
//select last.exam, last.Minmarks 
//from (
//   select Exam, Minmarks from tblstudentGraceDetails where semester={0} and 
//acadmic_year={3} and subjectcode='{2}'  ) last", Semester, BatchCode.ToUpper(), SubjectCode, Convert.ToInt32(HttpContext.Current.Session["Year"]),
//                                                                       ExamID, strclass));
        dtmarks.Merge(dtmarks1);
       // dtmarks.Merge(dtmarks11);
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
    public static string GetMarkDetails(string SubjectCode, Int32 studentcode, Int32 RollNumber, Int32 Exam, Int32 Semester, string BatchCode, string strclass, string Division, string isupdate)
    {
        OperationClass opration = new OperationClass();
        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            opration.AcadmicYear();

        string Marks = "0";
        try
        {
            if (Semester == 1 && isupdate == "1")
                Marks = opration.ExecuteScalar4Command(string.Format(@"select marks from tblstudentmarksdetails where subjectcode='{0}' and studentcode={1} 
and exam={3} and semester=3 and class_id='{5}' and division='{6}'", SubjectCode, studentcode, RollNumber, Exam, Semester, strclass, Division));
            else if (Semester == 1 && isupdate == "2")
            {
                Marks = opration.ExecuteScalar4Command(string.Format(@"select marks from tblstudentmarksdetails where subjectcode='{0}' and studentcode={1} 
and exam={3} and semester in(1,3)  and class_id='{5}' and division='{6}'", SubjectCode, studentcode, RollNumber, Exam, Semester, strclass, Division));
            }
            else if (Semester == 2 && isupdate == "1")
            {
                Marks = opration.ExecuteScalar4Command(string.Format(@"select marks from tblstudentmarksdetails where subjectcode='{0}' and studentcode={1} 
and exam={3} and semester=4 and class_id='{5}' and division='{6}'", SubjectCode, studentcode, RollNumber, Exam, Semester, strclass, Division));
            }
            else if (Semester == 2 && isupdate == "2")
            {
                Marks = opration.ExecuteScalar4Command(string.Format(@"select marks from tblstudentmarksdetails where subjectcode='{0}' and studentcode={1} 
and exam={3} and semester in(4,2) and class_id='{5}' and division='{6}'", SubjectCode, studentcode, RollNumber, Exam, Semester, strclass, Division));
            }
            else
            {
                Marks = opration.ExecuteScalar4Command(string.Format(@"select marks from tblstudentmarksdetails where subjectcode='{0}' and studentcode={1} 
and exam={3} and semester={4} and class_id='{5}' and division='{6}'", SubjectCode, studentcode, RollNumber, Exam, Semester, strclass, Division));
            }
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
    public static string getsubject(string batch, string standard)
    {
        OperationClass op = new OperationClass();
        DataTable dt = new DataTable();
        string str = "";
        try
        {
            str = op.ExecuteScalar4Command(string.Format(@"select semester from tblcoursemaster where acadmic_year={0} and batchcode='{1}' and class_name='{2}' and semester=3", Convert.ToInt32(HttpContext.Current.Session["year"]), batch, standard));

        }
        catch (Exception ex)
        {
            return null;

        }
        return str;
    }

    [WebMethod]
    public static string InsertupdateMarkDetails(List<string> ilist)
    {
        string strResult = "";
        OperationClass operationclass = new OperationClass();
        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            operationclass.AcadmicYear();
        string totalgrace = ilist[6]+"+"+ilist[12];
        try
        {
            string insertstatement = "";

            if (ilist[8] == "1")
            {
                if (Convert.ToInt32(ilist[5]) >= 12 || Convert.ToString(ilist[5]) == null)
                {
                    insertstatement = string.Format(@"if not exists(select * from tblstudentGraceDetails where upper(Batch_Code)='{0}' and StudentCode={1} and Exam={3} and Semester={4} and upper(subjectcode)='{5}' and Acadmic_year={7} and class_id='{9}' and lower(division)=lower('{10}'))
begin insert into tblstudentGraceDetails(
Batch_Code,
StudentCode,
Roll_Number,
Exam,
Semester,
SubjectCode,
Grace,
Acadmic_year,
Created_on,
Created_by,
class_id,
division,
totalgrace,
Minmarks,oldmarks
)
values('{0}',{1},{2},{3},{4},'{5}','{6}',{7},getdate(),{8},'{9}','{10}','{11}','{12}','{13}')
select @@IDENTITY
end else begin select -2 end", Convert.ToString(ilist[0] == "" ? "0" : ilist[0] == "null" ? "0" : ilist[0].ToUpper()),
                                 Convert.ToInt32(ilist[1] == "" ? "0" : ilist[1] == "null" ? "0" : ilist[1]),
                                 Convert.ToInt32(ilist[2] == "" ? "0" : ilist[2] == "null" ? "0" : ilist[2]),
                                 ilist[3] == "" ? "18" : ilist[3] == null ? "18" : ilist[3], ilist[4], ilist[5].ToUpper().Replace("'", "''"), ilist[12],
                                 Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(HttpContext.Current.Session["UserID"]), ilist[9], ilist[10].ToUpper(), totalgrace, ilist[11], ilist[6]);
                }
                else
                {
                    insertstatement = string.Format(@"if not exists(select * from tblstudentGraceDetails where upper(Batch_Code)='{0}' and StudentCode={1} and Exam={3} and Semester={4} and upper(subjectcode)='{5}' and Acadmic_year={7} and class_id='{9}' and lower(division)=lower('{10}'))
begin insert into tblstudentGraceDetails(
Batch_Code,
StudentCode,
Roll_Number,
Exam,
Semester,
SubjectCode,
Grace,
Acadmic_year,
Created_on,
Created_by,
class_id,
division,
totalgrace,
Minmarks,oldmarks
)
values('{0}',{1},{2},{3},{4},'{5}','{6}',{7},getdate(),{8},'{9}','{10}','{11}','{12}','13')
select @@IDENTITY
end else begin select -2 end", Convert.ToString(ilist[0] == "" ? "0" : ilist[0] == "null" ? "0" : ilist[0].ToUpper()),
                                 Convert.ToInt32(ilist[1] == "" ? "0" : ilist[1] == "null" ? "0" : ilist[1]),
                                 Convert.ToInt32(ilist[2] == "" ? "0" : ilist[2] == "null" ? "0" : ilist[2]),
                                 ilist[3], ilist[4], ilist[5].ToUpper().Replace("'", "''"), ilist[12],
                                 Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(HttpContext.Current.Session["UserID"]), ilist[9], ilist[10].ToUpper(), totalgrace, ilist[11], ilist[6]);
                }
            }
            else
            {

                if (Convert.ToInt32(ilist[5]) >= 12)
                {
                    insertstatement = string.Format(@"if not exists(select * from tblstudentGraceDetails where upper(Batch_Code)='{0}' and StudentCode={1} and Exam={3} and Semester={4} and upper(subjectcode)='{5}' and Acadmic_year={7} and class_id='{10}' and lower(division)=lower('{11}'))
begin insert into tblstudentGraceDetails(
Batch_Code,
StudentCode,
Roll_Number,
Exam,
Semester,
SubjectCode,
Grace,
Acadmic_year,
Created_on,
Created_by,
class_id,
division,
totalgrace,
Minmarks,oldmarks
)
values('{0}',{1},{2},{3},{4},'{5}','{6}',{7},getdate(),{8},'{10}','{11}','{12}','{13}','{14}')
select @@IDENTITY
end else begin 
update tblstudentMarksDetails set
Batch_Code='{0}',
StudentCode={1},
Roll_Number={2},
Exam={3},
Semester={4},
Grace='{6}',
Modified_on=getdate(),
Modified_by={8},class_id='{10}',division='{11}',totalgrace='{12}',Minmarks='{13}',oldmarks='{14}'
where StudentCode={1} and Exam={3} and Semester={4} and upper(SubjectCode)='{5}' and Acadmic_year={7} select {9}


end", Convert.ToString(ilist[0] == "" ? "0" : ilist[0] == "null" ? "0" : ilist[0].ToUpper()),
                Convert.ToInt32(ilist[1] == "" ? "0" : ilist[1] == "null" ? "0" : ilist[1]),
                Convert.ToInt32(ilist[2] == "" ? "0" : ilist[2] == "null" ? "0" : ilist[2]),
               ilist[3], ilist[4], ilist[5].ToUpper().Replace("'", "''"), ilist[12],
                Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(HttpContext.Current.Session["UserID"]), Convert.ToInt32(ilist[7] == "" ? "0" : ilist[7] == "null" ? "0" : ilist[7]), ilist[9], ilist[10].ToUpper(), totalgrace, ilist[11], ilist[6]);
                }
                else
                {
                    insertstatement = string.Format(@"if not exists(select * from tblstudentGraceDetails where upper(Batch_Code)='{0}' and StudentCode={1} and Exam={3} and Semester={4} and upper(subjectcode)='{5}' and Acadmic_year={7} and class_id='{10}' and lower(division)=lower('{11}'))
begin insert into tblstudentGraceDetails(
Batch_Code,
StudentCode,
Roll_Number,
Exam,
Semester,
SubjectCode,
Grace,
Acadmic_year,
Created_on,
Created_by,
class_id,
division,
totalgrace,
Minmarks,oldmarks
)
values('{0}',{1},{2},{3},{4},'{5}','{6}',{7},getdate(),{8},'{10}','{11}','{12}','{13}','{14}')
select @@IDENTITY
end else begin 
update tblstudentGraceDetails set
Batch_Code='{0}',
StudentCode={1},
Roll_Number={2},
Exam={3},
Semester={4},
Grace='{6}',
Modified_on=getdate(),
Modified_by={8},class_id='{10}',division='{11}',totalgrace='{12}',Minmarks='{13}',oldmarks='{14}'
where StudentCode={1} and Exam={3} and Semester={4} and upper(SubjectCode)='{5}' and Acadmic_year={7} select {9}


end", Convert.ToString(ilist[0] == "" ? "0" : ilist[0] == "null" ? "0" : ilist[0].ToUpper()),
                 Convert.ToInt32(ilist[1] == "" ? "0" : ilist[1] == "null" ? "0" : ilist[1]),
                 Convert.ToInt32(ilist[2] == "" ? "0" : ilist[2] == "null" ? "0" : ilist[2]),
                 ilist[3], ilist[4], ilist[5].ToUpper().Replace("'", "''"), ilist[12],
                 Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(HttpContext.Current.Session["UserID"]), Convert.ToInt32(ilist[7] == "" ? "0" : ilist[7] == "null" ? "0" : ilist[7]), ilist[9], ilist[10].ToUpper(), totalgrace, ilist[11], ilist[6]);
                }
            }
            strResult = operationclass.ExecuteScalar4Command(insertstatement);

        }
        catch (Exception)
        {
            return null;
        }
        return strResult;
    }

    [WebMethod]
    public static string GetMaxMarksone(string SubjectCode, Int32 Exam, Int32 Semester, string BatchCode, string strclass)
    {
        OperationClass opration = new OperationClass();
        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            opration.AcadmicYear();

        string MaxMarks = "0";
        try
        {

            MaxMarks = opration.ExecuteScalar4Command(string.Format(@"select MaxMarks from tblCourseMaster where title='{0}' and exam={1} and semester={2} and BatchCode='{3}' and class_name='{4}'", SubjectCode, Exam, Semester, BatchCode, strclass));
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
            string selectstatment = string.Format(@"select BatchId,batchCode from tblbatchcodemaster where ltrim(rtrim(batchcode)) like '{1}%' and acadmic_year={0} and ltrim(rtrim(batchcode)) not like 'pre%' and ltrim(rtrim(batchcode)) not like 'pri%'", Convert.ToInt32(HttpContext.Current.Session["Year"]), BatchCode.Trim());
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


    [WebMethod]
    public static List<BusinessEntities> GetDivision(string batchcode, string classname)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            batchcode = "SECONDARY";
            classname = "iX";

            string selectstatment = string.Format(@"select distinct batchcode,Class_Name,division,class_id from tblclassmaster where batchcode='{0}' and Class_Name='{1}' and acadmic_year={2}", batchcode, classname, Convert.ToInt32(HttpContext.Current.Session["Year"]));

            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                {
                    BusinessEntities business = new BusinessEntities();

                    business.strClass = Convert.ToString(rows["Class_Name"]).ToUpper();
                    business.Class = Convert.ToInt32(rows["class_id"]);
                    business.Division = Convert.ToString(rows["division"]).ToUpper();
                    business.BatchCode = Convert.ToString(rows["batchcode"]).ToUpper();
                    ilist.Add(business);
                }
            }
        }
        catch (Exception)
        {
        }
        return ilist;
    }



    [WebMethod]
    public static List<BusinessEntities> GetSubjectType(string Semester, string BatchCode, string strclass)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            strclass = "IX";

            string selectstatment = string.Format(@"select distinct subjectCode,Title from tblcoursemaster 
where class_name='{0}' and semester={1} and acadmic_year={2} and BatchCode='{3}'", strclass.Trim(), Semester, Convert.ToInt32(HttpContext.Current.Session["Year"]), BatchCode.Trim());
            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                {
                    BusinessEntities business = new BusinessEntities();
                    business.Title = Convert.ToString(rows["Title"]).ToUpper();
                    business.Code = Convert.ToString(rows["subjectCode"]);
                    ilist.Add(business);
                }

            }

        }
        catch (Exception ec)
        {
            return null;
        }
        return ilist;
    }
}