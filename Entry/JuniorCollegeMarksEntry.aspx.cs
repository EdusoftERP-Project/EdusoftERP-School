using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.Services;
using System.Data;

public partial class Entry_JuniorCollegeMarksEntry : System.Web.UI.Page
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
    public static List<BusinessEntities> GetSubjectType(string strclass)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            string selectstatment = string.Format(@"select distinct subjectCode,Title from tblJRcoursemaster 
where acadmic_year={1} and BatchCode='{0}'", strclass.Trim(), Convert.ToInt32(HttpContext.Current.Session["Year"]));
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


    [WebMethod]
    public static List<BusinessEntities> GetMaxMarks(string SubjectCode, string ExamID, string strclass)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            opration.AcadmicYear();

        DataTable dtmarks = new DataTable();
        DataTable dtmarks1 = new DataTable();
        DataTable dtmarks2 = new DataTable();
       
        dtmarks = opration.GetTable4Command(string.Format(@"select exam,maxmarks from tblJRcoursemaster where  
        acadmic_year={1} and subjectcode='{0}' and exam in ({2}) and BatchCode='{3}'", SubjectCode, Convert.ToInt32(HttpContext.Current.Session["Year"]),
        ExamID, strclass));
       
        dtmarks.Merge(dtmarks1);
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
    public static List<BusinessEntities> GetStudentDetails(string BatchCode, string Division, string SubjectCode, Int32 Isupdate, string ExamID, string studentCode, string ClassID)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass(); 
        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            opration.AcadmicYear();

        try
        {
            string selectstatment = "select b.student_Code,a.roll_number,upper(b.name+' '+b.father_name+' '+b.surname) as 'Name' from tbladmissionfeemaster a,tblstudentmaster b where convert(varchar,b.student_Code)=applicant_type and rtrim(ltrim(lower(applicant_type))) !='new'";
            if (Isupdate == 1)
            {
                if (studentCode.ToUpper() == "YYY" || studentCode.Trim() == "")
                    selectstatment += string.Format(@" and Batch_Code='{4}' and Division='{5}'  and Class_name='{0}' and student_Code not in (select StudentCode from tblJRstudentmarksdetails where  exam  in({2}) and Class_id='{0}' and Acadmic_Year={1} and subjectcode='{3}' and Division='{5}') and a.Acadmic_Year={1} and isnull(iscancelled,0)=0 order by a.roll_number", ClassID, Convert.ToInt32(HttpContext.Current.Session["Year"]), ExamID, SubjectCode, BatchCode, Division);
                else
                    selectstatment += string.Format(@" and Batch_Code='{5}' and Class_name='{0}' and student_Code not in (select StudentCode from tblJRstudentmarksdetails where  exam  in({2}) and Class_id='{0}' and Acadmic_Year={1} and subjectcode='{3}' and StudentCode={4} and Division='{6}') and a.Acadmic_Year={1} and student_Code={4} and Division='{6}' and isnull(iscancelled,0)=0 order by a.roll_number", ClassID, Convert.ToInt32(HttpContext.Current.Session["Year"]), ExamID, SubjectCode, studentCode, BatchCode, Division);

            }
            else
            {
                string count = opration.ExecuteScalar4Command(string.Format(@"select count(*) from tblJRstudentMarksDetails where Batch_Code='{0}'  and subjectcode='{1}' and Acadmic_year={2} and Class_ID='{3}' ", BatchCode, SubjectCode, Convert.ToInt32(HttpContext.Current.Session["Year"]), ClassID));
                if (count != "" && count != "0" && count != "null" && count != null)
                {
                    if (studentCode.ToUpper() == "YYY" || studentCode.Trim() == "")
                        selectstatment += string.Format(@" and Batch_Code='{0}' and student_Code in (select StudentCode from tblJRstudentmarksdetails where subjectcode='{3}' and Acadmic_Year={1} and Class_ID='{4}' and Division='{5}' and exam in({2})) and a.Acadmic_Year={1}  and isnull(iscancelled,0)=0 order by a.roll_number", BatchCode, Convert.ToInt32(HttpContext.Current.Session["Year"]), ExamID, SubjectCode, ClassID, Division);
                    else
                        selectstatment += string.Format(@" and Batch_Code='{0}' and student_Code in (select StudentCode from tblJRstudentmarksdetails where subjectcode='{3}' and Acadmic_Year={1} and Class_ID='{5}' and Division='{6}' and exam in({2}) and studentcode={4}) and a.Acadmic_Year={1}  and student_Code={4}  and isnull(iscancelled,0)=0 order by a.roll_number", BatchCode, Convert.ToInt32(HttpContext.Current.Session["Year"]), ExamID, SubjectCode, studentCode, ClassID, Division);

                }
                else
                {
                    return null;
                }
            }
            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                Int32 z = 0;
                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities bussinesss = new BusinessEntities();
                    bussinesss.StudentCode = Convert.ToString(row["student_Code"]);
                    bussinesss.RollNumber = Convert.ToInt32(row["roll_number"]);
                    bussinesss.Name = Convert.ToString(row["Name"]);
                    ilist.Add(bussinesss);
                    //z++;
                }
            }
        }
        catch (Exception ex)
        {
        }

        return ilist;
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
            string insertstatement = "";
            if (ilist[8] == "1")
            {
                    insertstatement = string.Format(@"if not exists(select * from tblJRstudentMarksDetails where upper(Batch_Code)='{0}' and StudentCode={1} and Exam='{3}' and Semester={4} and upper(subjectcode)='{5}' and Acadmic_year={7} and class_id='{9}' and lower(division)=lower('{10}'))
begin insert into tblJRstudentMarksDetails(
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
class_id,
division
)
values('{0}',{1},{2},'{3}',{4},'{5}','{6}',{7},getdate(),{8},'{9}','{10}')
select @@IDENTITY
end else begin select -2 end", Convert.ToString(ilist[0] == "" ? "0" : ilist[0] == "null" ? "0" : ilist[0].ToUpper()),
                                 Convert.ToInt32(ilist[1] == "" ? "0" : ilist[1] == "null" ? "0" : ilist[1]),
                                 Convert.ToInt32(ilist[2] == "" ? "0" : ilist[2] == "null" ? "0" : ilist[2]),
                              ilist[3], ilist[4], ilist[5].ToUpper().Replace("'", "''"), ilist[6],
                                 Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(HttpContext.Current.Session["UserID"]), ilist[9], ilist[10].ToUpper());

            }
            else
            {

                
                    insertstatement = string.Format(@"if not exists(select * from tblJRstudentMarksDetails where upper(Batch_Code)='{0}' and StudentCode={1} and Exam={3} and Semester={4} and upper(subjectcode)='{5}' and Acadmic_year={7} and class_id='{10}' and lower(division)=lower('{11}'))
begin insert into tblJRstudentMarksDetails(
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
class_id,
division
)
values('{0}',{1},{2},{3},{4},'{5}','{6}',{7},getdate(),{8},'{10}','{11}')
select @@IDENTITY
end else begin 
update tblJRstudentMarksDetails set
Batch_Code='{0}',
StudentCode={1},
Roll_Number={2},
Exam={3},
Semester={4},
Marks='{6}',
Modified_on=getdate(),
Modified_by={8},class_id='{10}',division='{11}'
where StudentCode={1} and Exam={3} and Semester={4} and upper(SubjectCode)='{5}' and Acadmic_year={7} select {9}


end", Convert.ToString(ilist[0] == "" ? "0" : ilist[0] == "null" ? "0" : ilist[0].ToUpper()),
                Convert.ToInt32(ilist[1] == "" ? "0" : ilist[1] == "null" ? "0" : ilist[1]),
                Convert.ToInt32(ilist[2] == "" ? "0" : ilist[2] == "null" ? "0" : ilist[2]),
              ilist[3], ilist[4], ilist[5].ToUpper().Replace("'", "''"), ilist[6],
                Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(HttpContext.Current.Session["UserID"]), Convert.ToInt32(ilist[7] == "" ? "0" : ilist[7] == "null" ? "0" : ilist[7]), ilist[9], ilist[10].ToUpper());
             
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
    public static string GetMarkDetails(string SubjectCode, Int32 studentcode, Int32 RollNumber, Int32 Exam, string BatchCode, string strclass, string Division)
    {
        OperationClass opration = new OperationClass();
        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            opration.AcadmicYear();

        string Marks = "0";
        try
        {
          Marks = opration.ExecuteScalar4Command(string.Format(@"select marks from tblJRstudentmarksdetails where subjectcode='{0}' and studentcode={1} 
and exam={3} and class_id='{4}' and division='{5}' ", SubjectCode, studentcode, RollNumber, Exam, strclass, Division));
          
            if (Marks == "")
                Marks = "0";
        }
        catch (Exception)
        {
            return "0";
        }
        return Marks;
    }
   




}