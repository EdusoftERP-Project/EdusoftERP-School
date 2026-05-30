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

public partial class Entry_ExamTimeTableEntry : System.Web.UI.Page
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
    public static List<BusinessEntities> GetCourseCodeDetails(string BatchID, string semester, string IsUpdate, string ClassID)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            opration.AcadmicYear();
        string selectstatment = "";

        try
        {
            if (IsUpdate == "1")
            {
               DataTable selectstatment2 = opration.GetTable4Command(string.Format(@"SELECT distinct SubjectCode,title FROM tblcoursemaster where acadmic_year={0} and 
BatchCode='{1}' and semester='{2}' and class_name=ltrim(rtrim('{5}')) order by SubjectCode asc", Convert.ToInt32(HttpContext.Current.Session["Year"]), BatchID,
       semester, 0, IsUpdate == "1" ? "not in" : "in", ClassID));


               if (BatchID == "JR.COLLEGE" && BatchID != "PRIMARY" && BatchID != "SECONDARY" && BatchID != "PRE-PRIMARY")
               {
                   selectstatment = string.Format(@"SELECT distinct SubjectCode,title FROM tblJRcoursemaster where acadmic_year={0} and 
section='{1}'  and SubjectCode {4}
(select SubjectCode from tblExamtimetablemaster where BatchCode='{1}' and acadmic_year={0}
and semester='{2}' and class_name=ltrim(rtrim('{5}'))) and batchcode=ltrim(rtrim('{5}'))
group by SubjectCode,title order by SubjectCode asc", Convert.ToInt32(HttpContext.Current.Session["Year"]), BatchID,
   semester, 0, IsUpdate == "1" ? "not in" : "in", ClassID);
               }
               else
               {
                   if (selectstatment2.Rows.Count > 0)
                   {
                       selectstatment = string.Format(@"SELECT distinct SubjectCode,title FROM tblcoursemaster where acadmic_year={0} and 
BatchCode='{1}' and semester='{2}' and SubjectCode {4} 
(select SubjectCode from tblExamtimetablemaster where BatchCode='{1}' and acadmic_year={0} 
and semester='{2}' and class_name=ltrim(rtrim('{5}')))  and class_name=ltrim(rtrim('{5}')) order by SubjectCode asc", Convert.ToInt32(HttpContext.Current.Session["Year"]), BatchID,
       semester, 0, IsUpdate == "1" ? "not in" : "in", ClassID);
                   }
               }

            }
            else
            {
                selectstatment = string.Format(@"select SubjectCode,title,convert(varchar,ExamDate,103) ExamDate,ExamStartTime,ExamEndTime,Blockid from 
                tblExamtimetablemaster where upper(BatchCode)='{0}' and acadmic_year={1} and semester={2} and class_name=ltrim(rtrim('{3}')) order by SubjectCode asc", BatchID,
                Convert.ToInt32(HttpContext.Current.Session["Year"]), semester, ClassID);
            }
            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities bussinesss = new BusinessEntities();
                    bussinesss.SubjectCode = Convert.ToString(row["SubjectCode"]);
                    bussinesss.Title = Convert.ToString(row["title"]);
                    if (IsUpdate == "2")
                    {
                        bussinesss.Date = Convert.ToString(row["ExamDate"]);
                        DateTime StartTime = new DateTime();
                        StartTime = Convert.ToDateTime((row["ExamStartTime"]));
                        DateTime EndTime = new DateTime();
                        EndTime = Convert.ToDateTime((row["ExamEndTime"]));

                        bussinesss.Time = Convert.ToString(StartTime.ToString("hh:mm tt"));
                        bussinesss.Remark1 = Convert.ToString(EndTime.ToString("hh:mm tt"));
                        bussinesss._Stdand = Convert.ToString(row["Blockid"] == DBNull.Value ? "0" : row["Blockid"]);
                    }
                    ilist.Add(bussinesss);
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
    public static string InsertupdateExamtimeTableDetails(List<string> ilist)
    {
        string strResult = "";
        string Title="";
        OperationClass operationclass = new OperationClass();
        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            operationclass.AcadmicYear();

        try
        {
            if (ilist[0] == "JR.COLLEGE" && ilist[0] != "PRIMARY" && ilist[0] != "SECONDARY" && ilist[0] != "PRE-PRIMARY")
            {
                Title = operationclass.ExecuteScalar4Command(string.Format(@"select distinct isnull(title,'')title from tbljrcoursemaster where 
upper(section)='{1}' and acadmic_year={0} and upper(subjectcode)='{2}' and batchcode=ltrim(rtrim('{3}'))", Convert.ToInt32(HttpContext.Current.Session["Year"]), ilist[0],
 ilist[1], ilist[6]));
            }
            else
            {
                Title = operationclass.ExecuteScalar4Command(string.Format(@"select distinct isnull(title,'') from tblcoursemaster where 
semester={2} and upper(BatchCode)='{0}' and acadmic_year={3} and upper(subjectcode)='{1}' and class_name=ltrim(rtrim('{4}'))",
                   ilist[0].ToUpper().Trim(), ilist[1], ilist[2].ToUpper(), Convert.ToInt32(HttpContext.Current.Session["Year"]), ilist[6]));
            }
//             Title = operationclass.ExecuteScalar4Command(string.Format(@"select distinct isnull(title,'') from tblcoursemaster where 
//semester={2} and upper(BatchCode)='{0}' and acadmic_year={3} and upper(subjectcode)='{1}' and class_name=ltrim(rtrim('{4}'))",
//                ilist[0].ToUpper().Trim(), ilist[1], ilist[2].ToUpper(), Convert.ToInt32(HttpContext.Current.Session["Year"]), ilist[6]));
            if (Title == "")
                return "-3";


            if (ilist[3] != null && ilist[3] != "" && ilist[3] != "null")
            {
                DateTime date = DateTime.ParseExact(ilist[3], "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                ilist[3] = date.ToString("MM/dd/yyyy");
            }
            else
                ilist[3] = null;



            string insertstatement = "";
            if (ilist[4] == "1")
            {
                insertstatement = string.Format(@"if not exists(select * from tblExamtimetablemaster 
where upper(subjectcode)='{0}' and upper(BatchCode)='{2}' and exam_id={3} and acadmic_year={4} and semester={5} 
and class_name=ltrim(rtrim('{8}')))
begin
insert into tblExamtimetablemaster(SubjectCode,Title,BatchCode,Exam_ID,Acadmic_year,semester,ExamDate,ExamStartTime,Created_On,Created_by,
class_name,ExamEndTime,blockid)
values('{0}','{1}','{2}',{3},{4},'{5}','{6}','{9}',getdate(),{7},'{8}','{10}','{11}') select 100
end
else
begin
select -2
end", ilist[1].ToUpper().Replace("'", "''"),
    Title.ToUpper(), Convert.ToString(ilist[0] == "" ? "0" : ilist[0] == "null" ? "0" : ilist[0].ToUpper().Trim()),
                             Convert.ToInt32(ilist[5] == "" ? "0" : ilist[5] == "null" ? "0" : ilist[5]),
                             Convert.ToInt32(HttpContext.Current.Session["Year"]),
                             Convert.ToInt32(ilist[2] == "" ? "0" : ilist[2] == "null" ? "0" : ilist[2]),
                             ilist[3], Convert.ToInt32(HttpContext.Current.Session["UserID"]), ilist[6].Trim(), ilist[7], ilist[8], ilist[9]);
            }
            else
            {
                insertstatement = string.Format(@"if exists(select * from tblExamtimetablemaster 
where upper(subjectcode)='{0}' and upper(BatchCode)='{2}' and exam_id={3} and acadmic_year={4} and class_name=ltrim(rtrim('{8}')) and semester={5})
begin
update tblExamtimetablemaster set Title='{1}',ExamDate='{6}',ExamStartTime='{9}',ExamEndTime='{10}',Modified_On=getdate(),Modified_by={7},Blockid='{11}'
where SubjectCode='{0}'and  BatchCode='{2}' and Exam_ID={3} and Acadmic_year={4} and semester='{5}' and class_name='{8}'
select 50
end
else
begin
select -2
end", ilist[1].ToUpper().Replace("'", "''"),
     Title.ToUpper(), Convert.ToString(ilist[0] == "" ? "0" : ilist[0] == "null" ? "0" : ilist[0].ToUpper().Trim()),
                              Convert.ToInt32(ilist[5] == "" ? "0" : ilist[5] == "null" ? "0" : ilist[5]),
                              Convert.ToInt32(HttpContext.Current.Session["Year"]),

                              Convert.ToInt32(ilist[2] == "" ? "0" : ilist[2] == "null" ? "0" : ilist[2]),
                              ilist[3], Convert.ToInt32(HttpContext.Current.Session["UserID"]), ilist[6].Trim(), ilist[7], ilist[8],ilist[9]);
            }
            strResult = operationclass.ExecuteScalar4Command(insertstatement);

        }
        catch (Exception)
        {
            return null;
        }
        return strResult;
    }

}
