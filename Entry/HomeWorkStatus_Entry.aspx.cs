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
using System.IO;
using System.Text;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;
using System.Globalization;
using System.Windows.Forms;

public partial class Entry_HomeWorkStatus_Entry : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        //if (Session["UserName"] == null)
        //{
        //    Response.Redirect("~/frmlogin.aspx", false);
        //    return;
        //}
        //if (Session["Acadmicyear"] == null)
        //{
        //    Response.Redirect("~/Master/CompanyMaster.aspx", false);
        //    return;
        //}
        //if (Session["Sname"] == null)
        //{
        //    Response.Redirect("~/Master/OrganisationMaster.aspx", false);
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
    public static string InsertNotes(string section, string class1, string radio, string div, string teacher, string semestertext, string sub, string topic, string chapter, string rollno, string Status, string asd)
    {
        string strResult = "", insertStatement = "";
        var Chapter1 = chapter.Split('|');
        string firstName = Chapter1[0];
       // string lastName = Chapter1[1];
        OperationClass operation = new OperationClass();
        DateTime newdate1 = new DateTime();
        try
        {
            if (asd != "null" && asd != "" && asd != "dd/MM/yyyy" && asd != null)
            {
                newdate1 = DateTime.ParseExact(asd, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                asd = newdate1.ToString("MM/dd/yyyy");
            }
            else
            {
                asd = null;
            }

            if (radio == "1")
            {
                string total = operation.ExecuteScalar4Command(string.Format(@"select count(roll_number) roll_number1  from tbladmissionfeemaster where acadmic_year={0} and batch_code='{1}' and class_name='{2}' and iscancelled !=1 and division='{3}'",HttpContext.Current.Session["Year"],section,class1,div));

                insertStatement = string.Format(@"if not exists(Select * from tbl_StudentAssignmnet where id='-10')begin Insert into tbl_StudentAssignmnet 
(section,class,division,CreatedOn,CreatedBy,Teachar_Name, semestertext, Acadmic_Year, topic,chapter_name,Roll_Number,assignmentstatus,
submitted_date,s_code)values('{0}','{1}','{2}',getDate(),{3},'{4}','{5}','{6}','{7}',N'{8}', '{9}','{10}','{11}','{12}')
select 100 end else begin select -100 end",
               section, class1, div, HttpContext.Current.Session["UserID"], teacher, semestertext, HttpContext.Current.Session["Year"], topic, firstName, rollno, Status, asd, total);
            }
            else
            {

                insertStatement = string.Format(@"if exists(select * from tbl_StudentAssignmnet where ID={0}) begin delete from tbl_StudentAssignmnet where ID='{0}' select 50 end else begin select -100 end");

            }

            //            insertStatement = string.Format(@"if exists(select * from tbladmissionfeemaster where Batch_ID={0}) begin update tbladmissionfeemaster  
            //    set msgbox='{2}',assigmentstatus='{3}',a_sdate='{4}' where Batch_ID='{0}'  and Roll_Number='{1}' select 50 end else begin select -100 end", batch, rollno, msgbox, Status, asd);



            strResult = operation.ExecuteScalar4Command(insertStatement);
            if (strResult == null)
            {
                strResult = "-100";
            }

            return strResult;
        }

        catch (Exception)
        {
        }
        return strResult;
    }

    [WebMethod]
    public static string DeleteMssg(string ID)
    {
        OperationClass operation = new OperationClass();
        string strResult = "";
        string query = string.Format(@"if exists(Select * from tbl_StudentAssignmnet where id='{0}')
begin delete from tbl_StudentAssignmnet where id='{0}'
 Select 100
end else begin select -100 end
 ", ID);
        strResult = operation.ExecuteScalar4Command(query);
        return strResult;
    }

       

    [WebMethod]
    public static List<BusinessEntities> existholydetail(string section, string class1, string radio, string div, string teacher, string semestertext, string sub, string topic, string chapter)
    {

        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();
        string strResult = "", insertStatement = "";
        try
        {


            string sql = "";
            if (radio == "1")
            {
                var Chapter1 = chapter.Split('|');
                string firstName = Chapter1[0];
              //  string lastName = Chapter1[1];

                if (semestertext == "")
                {
                    sql = string.Format(@"select distinct a.ID,b.BatchID,a.Roll_Number,(Name+' '+Surname) name,CONVERT(varchar,b.Date, 103) Date,CONVERT(varchar,b.SUBMISSION_DATE, 103) SUBMISSION_DATE 
                  from tbladmissionfeemaster a,tbl_TeacherAssigment b,tbl_StudentAssignmnet c where b.BatchID='{0}' and   a.Batch_ID=b.BatchID and b.SubjectName='{1}' and b.batchcode='{2}' 
                and b.topic='{3}' and b.Teachar_Name='{4}' and b.Chapter_Name='{5}' and  a.Roll_Number not in (select Roll_Number from tbl_StudentAssignmnet where  BatchID='{0}' and  SubjectName='{1}' and batchcode='{2}'  and topic='{3}' and Teachar_Name='{4}' and Chapter_Name='{5}') ");
                }
                else
                {

                    sql = string.Format(@"  select id,a.batch_code,b.Roman_Keyword 'class',a.division,roll_number,(Name+' '+Surname) name from tbladmissionfeemaster a,tblclassmaster b 
 where a.acadmic_year={0}  and a.batch_code='{1}' and a.class_name='{2}' and a.division='{3}' 
 and a.acadmic_year=b.acadmic_year and a.batch_code=b.batchcode and a.class_name=b.class_name and a.division=b.division and   a.Roll_Number not in (select Roll_Number from tbl_StudentAssignmnet where acadmic_year={0} and section='{1}' and class='{2}' and division='{3}' 
  and topic='{4}' and Teachar_Name='{5}' and Chapter_Name='{6}')", HttpContext.Current.Session["Year"], section, class1, div,topic,teacher,firstName);
                }
                DataTable dt = operation.GetTable4Command(sql);
                if (dt.Rows.Count > 0)
                {
                    foreach (DataRow row in dt.Rows)
                    {
                        
                       
                        BusinessEntities bussiness = new BusinessEntities();
                        bussiness.Class = Convert.ToInt32(row["ID"]);
                        bussiness.BatchFor = Convert.ToString(row["Roll_Number"]);
                        bussiness.Access = Convert.ToString(row["batch_code"]);
                        bussiness.strClass = Convert.ToString(row["Class"]) + '/' + Convert.ToString(row["Division"]);
                       // bussiness.Name = Convert.ToString(row["SUBMISSION_DATE"]);
                        bussiness.ClassGroup = Convert.ToString(row["name"]);
                        //bussiness.Name = Convert.ToString(row["textassignment"]);
                        //bussiness.MotherMail = Convert.ToString(row["semestertext"]);
                        //bussiness.FatherMail = Convert.ToString(row["BatchID"]);
                        //bussiness.SelfMail = Convert.ToString(row["topic"]);
                        //bussiness.Access = Convert.ToString(row["Chapter_Name"]);
                        //bussiness.Subject = Convert.ToString(row["SUBMISSION_DATE"]);
                        //bussiness.Level = Convert.ToString(row["Link"]);
                        //bussiness.FilledDate = Convert.ToString(row["FileName"]);
                        ilist.Add(bussiness);
                    }
                }
            }
            else
            {
                sql = string.Format(@"  
    select a.id, c.Roman_Keyword 'class',a.division,a.roll_number,(b.Name+' '+b.Surname) name,assignmentstatus,CONVERT(varchar,submitted_date,103) Date from 
  tbl_StudentAssignmnet a,
  tbladmissionfeemaster b,tblclassmaster c where   a.acadmic_year=b.acadmic_year and b.batch_code=a.section and b.class_name=a.class and a.division=b.division and 
  a.roll_number=b.roll_number  and c.batchcode=a.section and c.class_name=a.class and a.division=c.division and b.class_name=c.class_name and 
  b.division=c.division and b.batch_code=c.batchcode and b.acadmic_year=c.acadmic_year and a.Acadmic_Year={0}", HttpContext.Current.Session["Year"]);

                DataTable dt = operation.GetTable4Command(sql);
                if (dt.Rows.Count > 0)
                {
                    foreach (DataRow row in dt.Rows)
                    {
                        BusinessEntities bussiness = new BusinessEntities();

                        bussiness.BatchFor = Convert.ToString(row["Roll_Number"]);
                        bussiness.Access = Convert.ToString(row["Date"]);
                        bussiness.Name = Convert.ToString(row["assignmentstatus"]);
                        bussiness.ClassGroup = Convert.ToString(row["name"]);
                        bussiness.strClass = Convert.ToString(row["Class"]) + '/' + Convert.ToString(row["Division"]);
                        //bussiness.Name = Convert.ToString(row["textassignment"]);
                        //bussiness.MotherMail = Convert.ToString(row["semestertext"]);
                        //bussiness.FatherMail = Convert.ToString(row["BatchID"]);
                        bussiness.Class = Convert.ToInt32(row["ID"]);
                        //bussiness.SelfMail = Convert.ToString(row["topic"]);
                        //bussiness.Access = Convert.ToString(row["Chapter_Name"]);
                        //bussiness.Subject = Convert.ToString(row["SUBMISSION_DATE"]);
                        //bussiness.Level = Convert.ToString(row["Link"]);
                        //bussiness.FilledDate = Convert.ToString(row["FileName"]);
                        ilist.Add(bussiness);
                    }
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
    public static string GetTopicName(string BankId, string BatchCode, string Sub)
    {

        string strResult = string.Empty;
        string qry = string.Empty;
        DataTable dt = new DataTable();
        OperationClass operation = new OperationClass();

        //string checkbatchid = operation.ExecuteScalar4Command(string.Format(@"select batch_id from tblbatchmaster where batchcode='{0}' and acadmic_year='{1}' and Teacher='{2}'", BatchCode, HttpContext.Current.Session["Year"]));

        if (BankId == "" || BankId == "null")
        {
            //  qry = string.Format(@"SELECT textassignment FROM tbl_topic WHERE batchid ={0} and acadmic_year='{1}' and SubjectName='{3}'", HttpContext.Current.Session["Year"], BankId, Sub);
            qry = string.Format(@"SELECT  a.ModuleName from tblstudentmodulemaster a, tblstudentbookmaster b WHERE batchid ={0} and acadmic_year='{1}' and SubjectName='{3}'", HttpContext.Current.Session["Year"], BankId, Sub);

        }

        else
        {
            //   qry = string.Format(@"select textassignment from tbl_topic where acadmic_year={0} and section='{1}' and standard='{2}' and subjectname='{3}'", HttpContext.Current.Session["Year"], BankId, BatchCode, Sub);
            qry = string.Format(@"select  a.ModuleName from tblstudentmodulemaster a, tblstudentbookmaster b where a.acadmic_year={0} and a.Batch_Code='{1}' and a.Class='{2}' 
and b.BookName='{3}' and a.Acadmic_Year=b.Acadmic_Year and a.Class=b.Class and a.BookId=b.BookId", HttpContext.Current.Session["Year"], BankId, BatchCode, Sub);

        }

        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);
        return strResult;
    }


    [WebMethod]
    public static string GetPageNo(string BankId, string BatchCode, string Sub, string topic)
    {

        string strResult = string.Empty;
        string qry = string.Empty;
        DataTable dt = new DataTable();
        OperationClass operation = new OperationClass();

        //string checkbatchid = operation.ExecuteScalar4Command(string.Format(@"select batch_id from tblbatchmaster where batchcode='{0}' and acadmic_year='{1}' and Teacher='{2}'", BatchCode, HttpContext.Current.Session["Year"]));

        if (BankId == "" || BankId == "null")
        {
            //  qry = string.Format(@"SELECT textassignment FROM tbl_topic WHERE batchid ={0} and acadmic_year='{1}' and SubjectName='{3}'", HttpContext.Current.Session["Year"], BankId, Sub);
            qry = string.Format(@"SELECT  c.IndexName from tblstudentmodulemaster a, tblstudentbookmaster b, tblStudentIndexmaster c  WHERE batchid ={0} and acadmic_year='{1}' and SubjectName='{3}'", HttpContext.Current.Session["Year"], BankId, Sub);

        }

        else
        {
            //   qry = string.Format(@"select textassignment from tbl_topic where acadmic_year={0} and section='{1}' and standard='{2}' and subjectname='{3}'", HttpContext.Current.Session["Year"], BankId, BatchCode, Sub);
            qry = string.Format(@"select c.IndexName from tblstudentmodulemaster a, tblstudentbookmaster b, tblStudentIndexmaster c 
where a.acadmic_year={0} and a.Batch_Code='{1}' and a.Class='{2}'  and a.Class=c.Class and a.BookId=c.BookId    
and b.BookName='{3}' and a.Acadmic_Year=b.Acadmic_Year and a.Acadmic_Year=c.Acadmic_Year  and a.Class=b.Class and a.BookId=b.BookId", HttpContext.Current.Session["Year"], BankId, BatchCode, Sub);

        }

        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);
        return strResult;
    }


    [WebMethod]
    public static string GetBranchList11(string BankId, string BatchCode, string Sub, string topic)
    {

        string strResult = string.Empty;
        string qry = string.Empty;
        DataTable dt = new DataTable();
        OperationClass operation = new OperationClass();

        //string checkbatchid = operation.ExecuteScalar4Command(string.Format(@"select BatchID from tbl_TeacherAssigment where batchcode='{0}' and Teachar_Name='{2}' and acadmic_year='{1}'", BatchCode, HttpContext.Current.Session["Year"]));

        if (BankId == "null")
        {
            qry = string.Format(@"select distinct Chapter_Name,CONVERT(varchar,Date, 103) Date, CONVERT(varchar,SUBMISSION_DATE, 103) SUBMISSIONDATE, b.Current_Strength  TotalStudent 
 from tblhomeworkentry a,tblbatchmaster b  where  a.acadmic_year={0} and
batch_code='{1}' and class_id='{2}'  and subject='{3}' and topic='{4}' and a.batch_code=b.batchcode and  a.acadmic_year=b.acadmic_year ", HttpContext.Current.Session["Year"], BankId, BatchCode, Sub, topic);
        }

        else
        {
            qry = string.Format(@"select distinct Chapter_Name,CONVERT(varchar,Date, 103) Date, CONVERT(varchar,SUBMISSION_DATE, 103) SUBMISSIONDATE
 from tblhomeworkentry   where acadmic_year={0} and   
batch_code='{1}' and class_id='{2}' and subject='{3}' and topic='{4}'", HttpContext.Current.Session["Year"], BankId, BatchCode, Sub, topic);
        }

        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);
        return strResult;
    }



    [WebMethod]
    public static List<string> GetSubjectCodewithbatchidsemester(string BankId, string BatchCode, string semester)
    {
        List<string> ilist = new List<string>();
        string selectStatement = "";
        OperationClass operation = new OperationClass();
        if (BankId == "JR.COLLEGE")
        {
            selectStatement = string.Format(@"select distinct BookName 'Title' from tblstudentbookmaster where acadmic_year={0}  and class='{2}'",
               HttpContext.Current.Session["Year"], BankId, BatchCode);

        }
        else
        {
            selectStatement = string.Format(@"select distinct BookName 'Title' from tblstudentbookmaster where acadmic_year={0}  and class='{2}'",
                HttpContext.Current.Session["Year"], BankId, BatchCode);
        }
        DataTable dt = operation.GetTable4Command(selectStatement);
        if (dt.Rows.Count > 0)
        {
            foreach (DataRow row in dt.Rows)
            {
                ilist.Add(row["Title"].ToString());
            }
        }

        return ilist;
    }

    [WebMethod]
    public static string GetTeacherList(string batch, string std)
    {
        string strResult = string.Empty;
        string qry = string.Empty;
        System.Data.DataTable dtTeacher = new System.Data.DataTable();
        OperationClass operation = new OperationClass();

        qry = string.Format(@"select distinct a.Teacher_code,a.Teacher_name from tblTeacherMaster a,tblclassmaster b 
where 
acadmic_year={0} and a.Teacher_code=b.teacher_code and b.batchcode='{1}' and class_name='{2}'", Convert.ToInt32(HttpContext.Current.Session["Year"]), batch, std);
        dtTeacher = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dtTeacher);

        return strResult;
    }

    [WebMethod]
    public static List<BusinessEntities> GetDivision(string batchcode, string classname)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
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
    public static List<BusinessEntities> GetStandard(string BatchCode)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();
        try
        {
            string sql = string.Format(@"select distinct class_name, case when class_name='PLAY GROUP' then '1' when class_name='NURSERY' then '2'
when class_name='JUNIOR KG' then '3' when class_name='SENIOR KG' then '4' else class_id end class_id from tblclassmaster 
where acadmic_year={1} and batchcode='{0}'  order by class_id", BatchCode.Trim().ToUpper(), Convert.ToInt32(HttpContext.Current.Session["Year"]));
            DataTable dtstandard = operation.GetTable4Command(sql);
            for (int i = 0; i < dtstandard.Rows.Count; i++)
            {
                BusinessEntities business = new BusinessEntities();
                business.ClassFor = Convert.ToString(dtstandard.Rows[i]["class_name"]);
                ilist.Add(business);
            }
        }
        catch (Exception ex)
        {
        }
        return ilist;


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
                sql = string.Format(@"select  batchCode from tblbatchcodemaster where acadmic_year={0} ORDER BY  
CASE batchCode
         WHEN 'PRE-PRIMARY' THEN 4
         WHEN 'PRIMARY' THEN 3
         WHEN 'SECONDARY' THEN 2
          WHEN 'JR.COLLEGE' THEN 1
   ELSE 0
END desc
", Convert.ToInt32(HttpContext.Current.Session["Year"]));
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
}