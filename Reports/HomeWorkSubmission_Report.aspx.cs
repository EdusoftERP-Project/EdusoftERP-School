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

public partial class Reports_HomeWorkSubmission_Report : System.Web.UI.Page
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
    public static List<BusinessEntities> existholydetail(string StartDate, string EndDate, string radio, string section, string class1, string div, string teacher, string semestertext, string topic, string sub, string studentcode)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();
        DataTable data = new DataTable();
        DateTime datestart = new DateTime();
        DataTable dtadmission1 = new DataTable();
        DateTime dateend = new DateTime();
        string condition = "", condition1 = "";
        try
        {            
            if (StartDate != "" && EndDate != "")
            {
                datestart = DateTime.ParseExact(StartDate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                StartDate = datestart.ToString("MM/dd/yyyy");

                dateend = DateTime.ParseExact(EndDate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                EndDate = dateend.ToString("MM/dd/yyyy");                
                condition = condition + " and  DATEDIFF(d,convert(varchar,a.created_on,101),'" + StartDate + "')<=0 and DATEDIFF(d,convert(varchar,a.created_on,101), ' " + EndDate + "')>=0";
            }
            HttpContext.Current.Session["date"] = StartDate;
            HttpContext.Current.Session["date1"] = EndDate;
            HttpContext.Current.Session["section"] = section;
            HttpContext.Current.Session["class1"] = class1;
            HttpContext.Current.Session["division"] = div;
            HttpContext.Current.Session["teacher"] = teacher;
            HttpContext.Current.Session["semester"] = semestertext;
            HttpContext.Current.Session["topic"] = topic;
            HttpContext.Current.Session["subject"] = sub;
            #region admin
            string sql = "";
            if (radio == "1")
            {
                if (section == "0")
                {
                    sql = string.Format(@"select ID, CONVERT(varchar,Date, 103) Date, SubjectName, Day, batchcode, semestertext, textassignment, topic from tbl_TeacherAssigment where textassignment is not null");

                }
                else if (section != "YYY" && class1 == "YYY" && div == "YYY" && teacher == "YYY" && semestertext == "YYY" && topic == "YYY" && sub == "YYY")
                {
                    sql = string.Format(@"select id, CONVERT(varchar,Date, 103) Date,class_id,division,teachar_name,semestertext,subject,topic,chapter_name,homeworkdesciption,link,filepath,filename,CONVERT(varchar,SUBMISSION_DATE, 103) SUBMISSION_DATE from tblhomeworkentry where acadmic_year={0}  and batch_code='{1}' {2} order by Created_On desc", Convert.ToInt32(HttpContext.Current.Session["Year"]), section, condition);
                }
                else if (section != "YYY" && class1 != "YYY" && div == "YYY" && teacher == "YYY" && semestertext == "YYY" && topic == "YYY" && sub == "YYY")
                {
                    sql = string.Format(@"select id, CONVERT(varchar,Date, 103) Date,class_id,division,teachar_name,semestertext,subject,topic,chapter_name,homeworkdesciption,link,filepath,filename,CONVERT(varchar,SUBMISSION_DATE, 103) SUBMISSION_DATE from tblhomeworkentry where acadmic_year={0}  and batch_code='{1}' and class_id='{2}' {3} order by Created_On desc", Convert.ToInt32(HttpContext.Current.Session["Year"]), section, class1, condition);
                }
                else if (section != "YYY" && class1 != "YYY" && div != "YYY" && teacher == "YYY" && semestertext == "YYY" && topic == "YYY" && sub == "YYY")
                {
                    sql = string.Format(@"select id, CONVERT(varchar,Date, 103) Date,class_id,division,teachar_name,semestertext,subject,topic,chapter_name,homeworkdesciption,link,filepath,filename,CONVERT(varchar,SUBMISSION_DATE, 103) SUBMISSION_DATE from tblhomeworkentry where acadmic_year={0}  and batch_code='{1}' and class_id='{2}' and division='{3}'  {4} order by Created_On desc", Convert.ToInt32(HttpContext.Current.Session["Year"]), section, class1, div, condition);
                }
                else if (section != "YYY" && class1 != "YYY" && div != "YYY" && teacher != "YYY" && semestertext == "YYY" && topic == "YYY" && sub == "YYY")
                {
                    sql = string.Format(@"select id, CONVERT(varchar,Date, 103) Date,class_id,division,teachar_name,semestertext,subject,topic,chapter_name,homeworkdesciption,link,filepath,filename,CONVERT(varchar,SUBMISSION_DATE, 103) SUBMISSION_DATE from tblhomeworkentry where acadmic_year={0}  and batch_code='{1}' and class_id='{2}' and division='{3}' and teachar_name='{4}' {5} order by Created_On desc", Convert.ToInt32(HttpContext.Current.Session["Year"]), section, class1, div, teacher, condition);
                }
                else if (section != "YYY" && class1 != "YYY" && div != "YYY" && teacher != "YYY" && semestertext != "YYY" && topic == "YYY" && sub == "YYY")
                {
                    sql = string.Format(@"select id, CONVERT(varchar,Date, 103) Date,class_id,division,teachar_name,semestertext,subject,topic,chapter_name,homeworkdesciption,link,filepath,filename,CONVERT(varchar,SUBMISSION_DATE, 103) SUBMISSION_DATE from tblhomeworkentry where acadmic_year={0}  and batch_code='{1}' and class_id='{2}' and division='{3}' and teachar_name='{4}' semestertext='{5}' and subject='{6}' and {7} order by Created_On desc", Convert.ToInt32(HttpContext.Current.Session["Year"]), section, class1, div, teacher, semestertext, sub, condition);
                }
                else if (section != "YYY" && class1 != "YYY" && div != "YYY" && teacher != "YYY" && semestertext != "YYY" && topic != "YYY" && sub == "YYY")
                {
                    sql = string.Format(@"select id, CONVERT(varchar,Date, 103) Date,class_id,division,teachar_name,semestertext,subject,topic,chapter_name,homeworkdesciption,link,filepath,filename,CONVERT(varchar,SUBMISSION_DATE, 103) SUBMISSION_DATE from tblhomeworkentry where acadmic_year={0}  and batch_code='{1}' and class_id='{2}' and division='{3}' and teachar_name='{4}' semestertext='{5}' and subject='{6}' and topic='{7}' and {8} order by Created_On desc", Convert.ToInt32(HttpContext.Current.Session["Year"]), section, class1, div, teacher, semestertext, sub, topic, condition);
                }
                else
                {

//                    sql = string.Format(@"select distinct CONVERT(varchar,a.Date, 103) Date,b.roll_number,a.batch_code,a.class_id,a.division,b.teachar_name,a.semestertext,a.subject,a.topic,a.chapter_name,
//CONVERT(varchar,a.SUBMISSION_DATE, 103) SUBMISSION_DATE,s_code,b.assignmentstatus,count(b.Roll_Number) 
// over(partition by b.section,b.class,b.division,b.SubjectName,b.semestertext,b.topic) as assignmentdone,done_pre from tblhomeworkentry a,tbl_StudentAssignmnet b where a.acadmic_year={0} and
//a.batch_code=b.section and a.class_id=b.class and a.division=b.division and a.acadmic_year=b.acadmic_Year and 
// a.Teachar_Name=b.Teachar_Name and  a.topic=b.topic and a.semestertext=b.semestertext and a.chapter_name=b.chapter_name ", Convert.ToInt32(HttpContext.Current.Session["Year"]), condition);

                    sql = string.Format(@"select  CONVERT(varchar,a.Date, 103) Date,b.roll_number,a.batch_code,a.class_id,a.division,b.teachar_name,a.semestertext,a.subject,a.topic,a.chapter_name,
CONVERT(varchar,a.SUBMISSION_DATE, 103) SUBMISSION_DATE,s_code,b.assignmentstatus,count(b.Roll_Number) 
 over(partition by b.section,b.class,b.division,b.SubjectName,b.semestertext,b.topic) as assignmentdone,done_pre from tblhomeworkentry a,tbl_StudentAssignmnet b where a.acadmic_year={0} and
a.batch_code=b.section and a.class_id=b.class and a.division=b.division and a.acadmic_year=b.acadmic_Year and 
 a.Teachar_Name=b.Teachar_Name and  a.topic=b.topic and a.chapter_name=b.chapter_name {1} order by a.Created_On desc", Convert.ToInt32(HttpContext.Current.Session["Year"]), condition);
               
                }
                DataTable dt = operation.GetTable4Command(sql);
                if (dt.Rows.Count > 0)
                {
                    data = dt.DefaultView.ToTable(true, "Date", "class_id", "division", "semestertext", "teachar_name", "subject", "topic", "Chapter_Name", "SUBMISSION_DATE");
                    HttpContext.Current.Session["dt"] = data;
                    decimal totalAmount = 0;
                    foreach (DataRow row in dt.Rows)
                    {
                        BusinessEntities bussiness = new BusinessEntities();
                        // bussiness.Class = Convert.ToInt32(row["ID"]);
                        bussiness.BatchFor = Convert.ToString(row["Date"]);
                        bussiness.Access = Convert.ToString(row["class_id"]);
                        bussiness.ClassGroup = Convert.ToString(row["division"]);
                        bussiness.Name = Convert.ToString(row["teachar_name"]);
                        bussiness.MotherMail = Convert.ToString(row["semestertext"]);
                        bussiness.FatherMail = Convert.ToString(row["subject"]);
                        bussiness.SelfMail = Convert.ToString(row["topic"]);
                        bussiness.FilledDate = Convert.ToString(row["assignmentdone"]);
                        bussiness.admissionstd = Convert.ToString(row["Chapter_Name"]);
                        // bussiness.FilledDate = Convert.ToString(row["homeworkdesciption"]);
                        bussiness.Subject = Convert.ToString(row["SUBMISSION_DATE"]);
                        bussiness.Address = Convert.ToString(row["assignmentstatus"]);
                        bussiness.LeaveReason = Convert.ToString(row["s_code"]);
                        // bussiness.First_Sibling_Name = Convert.ToString(row["FileName"]);
                        int totalstudent = Convert.ToInt16(row["s_code"]);
                        totalAmount += Convert.ToDecimal(Convert.ToString(row["assignmentdone"]) == "" ? "0.00" : row["assignmentdone"]);
                        //int doneass=Convert.ToInt16(row["assignmentdone"]);
                        bussiness.GrandTotalBalanceFee = totalAmount;
                        //int total= totalstudent - doneass ;
                        //bussiness.ReceiptNo = total;
                        if (radio == "1")
                        {
                            decimal temp = (Convert.ToDecimal(row["assignmentdone"]) * 100) / (Convert.ToDecimal(row["s_code"]));
                            // bussiness.GrandTermI = temp;
                            row["Done_pre"] = Math.Round(Convert.ToDecimal(temp), MidpointRounding.AwayFromZero);
                            bussiness.GrandTermI = Convert.ToDecimal(row["Done_pre"]);
                        }
                        //bussiness.FilledDate = Convert.ToString(row["assignmentstatus"]);
                        ilist.Add(bussiness);
                    }
                }
            }
            #endregion 
            #region student 
            else if (radio == "2")
            {
                string studentBatch = operation.ExecuteScalar4Command(string.Format(@"select class_name from tbladmissionfeemaster  where acadmic_year={0} and applicant_type='{1}' ", HttpContext.Current.Session["Year"], studentcode));
                string division = operation.ExecuteScalar4Command(string.Format(@"select division from tbladmissionfeemaster  where acadmic_year={0} and applicant_type='{1}' ", HttpContext.Current.Session["Year"], studentcode));
                string rollnumber = operation.ExecuteScalar4Command(string.Format(@"select roll_number from tbladmissionfeemaster  where acadmic_year={0} and applicant_type='{1}' ", HttpContext.Current.Session["Year"], studentcode));
                sql = string.Format(@"select distinct CONVERT(varchar,a.Date, 103) Date,b.roll_number,a.batch_code,a.class_id,a.division,b.teachar_name,a.semestertext,a.subject,a.topic,a.chapter_name,
CONVERT(varchar,a.SUBMISSION_DATE, 103) SUBMISSION_DATE,s_code,b.assignmentstatus,count(b.Roll_Number) 
 over(partition by b.section,b.class,b.division,b.SubjectName,b.semestertext,b.topic) as assignmentdone,done_pre,b.submitted_date from tblhomeworkentry a,tbl_StudentAssignmnet b
  where a.acadmic_year=9 and b.roll_number='{4}' and b.class='{2}' and b.division='{3}' and  
a.batch_code=b.section and a.class_id=b.class and a.division=b.division and a.acadmic_year=b.acadmic_Year and 
 a.Teachar_Name=b.Teachar_Name and  a.topic=b.topic  and a.chapter_name=b.chapter_name {1}
 union 
 select distinct CONVERT(varchar,a.Date, 103) Date,b.roll_number,a.batch_code,a.class_id,a.division,b.teachar_name,a.semestertext,a.subject,a.topic,a.chapter_name,
CONVERT(varchar,a.SUBMISSION_DATE, 103) SUBMISSION_DATE,s_code,'' assignmentstatus,''  assignmentdone,done_pre,'' submitted_date from tblhomeworkentry a,tbl_StudentAssignmnet b
  where a.acadmic_year=9 and b.roll_number='{4}' and b.class='{2}' and b.division='{3}' and  
a.batch_code=b.section and a.class_id=b.class and a.division=b.division and a.acadmic_year=b.acadmic_Year and 
 a.Teachar_Name=b.Teachar_Name and  a.topic=b.topic  and a.chapter_name=b.chapter_name 
 and a.Chapter_Name not in( select Chapter_Name from tbl_StudentAssignmnet where Roll_Number='{4}' and class='{2}' and division='{3}' and assignmentstatus='Done') {1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), condition,studentBatch,division,rollnumber);
                
                DataTable dt = operation.GetTable4Command(sql);
                if (dt.Rows.Count > 0)
                {
                    data = dt.DefaultView.ToTable(true, "Date", "class_id", "division", "semestertext", "teachar_name", "subject", "topic", "Chapter_Name", "SUBMISSION_DATE");
                    HttpContext.Current.Session["dt"] = data;
                    decimal totalAmount = 0;
                    foreach (DataRow row in dt.Rows)
                    {
                        BusinessEntities bussiness = new BusinessEntities();
                        // bussiness.Class = Convert.ToInt32(row["ID"]);
                        bussiness.BatchFor = Convert.ToString(row["Date"]);
                        bussiness.Access = Convert.ToString(row["class_id"]);
                        bussiness.ClassGroup = Convert.ToString(row["division"]);
                        bussiness.Name = Convert.ToString(row["teachar_name"]);
                        bussiness.MotherMail = Convert.ToString(row["semestertext"]);
                        bussiness.FatherMail = Convert.ToString(row["subject"]);
                        bussiness.SelfMail = Convert.ToString(row["topic"]);
                        bussiness.FilledDate = Convert.ToString(row["assignmentdone"]);
                        bussiness.admissionstd = Convert.ToString(row["Chapter_Name"]);
                        // bussiness.FilledDate = Convert.ToString(row["homeworkdesciption"]);
                        bussiness.Subject = Convert.ToString(row["SUBMISSION_DATE"]);
                        bussiness.Address = Convert.ToString(row["assignmentstatus"]);
                        bussiness.LeaveReason = Convert.ToString(row["s_code"]);
                        bussiness.UserName = Convert.ToString(row["submitted_date"]);
                        // bussiness.First_Sibling_Name = Convert.ToString(row["FileName"]);
                        int totalstudent = Convert.ToInt16(row["s_code"]);
                        totalAmount += Convert.ToDecimal(Convert.ToString(row["assignmentdone"]) == "" ? "0.00" : row["assignmentdone"]);
                        //int doneass=Convert.ToInt16(row["assignmentdone"]);
                        bussiness.GrandTotalBalanceFee = totalAmount;
                        //int total= totalstudent - doneass ;
                        //bussiness.ReceiptNo = total;
                        if (radio == "1")
                        {
                            decimal temp = (Convert.ToDecimal(row["assignmentdone"]) * 100) / (Convert.ToDecimal(row["s_code"]));
                            // bussiness.GrandTermI = temp;
                            row["Done_pre"] = Math.Round(Convert.ToDecimal(temp), MidpointRounding.AwayFromZero);
                            bussiness.GrandTermI = Convert.ToDecimal(row["Done_pre"]);
                        }
                        //bussiness.FilledDate = Convert.ToString(row["assignmentstatus"]);
                        ilist.Add(bussiness);
                    }
                }
            }
            #endregion
            else
            {
               // string studentBatch = operation.ExecuteScalar4Command(string.Format(@"select Batch_ID  from tbladmissionfeemaster where Acadmic_Year='{0}' and Applicant_type='{1}' ", HttpContext.Current.Session["Year"], studentcode));
                //string rollnumbar = operation.ExecuteScalar4Command(string.Format(@"select Roll_Number  from tbladmissionfeemaster where Acadmic_Year='{0}' and Applicant_type='{1}' ", HttpContext.Current.Session["Year"], studentcode));
              
                 if (section != "YYY" && class1 != "YYY" && div != "YYY" && teacher != "YYY" &&   topic == "YYY" && sub == "YYY")
                {
                    sql = string.Format(@"select distinct b.roll_number,CONVERT(varchar,c.Date, 103) Date,upper(b.surname)  +' '+upper(b.name)+' '+upper(b.father_name) as'name',a.class,b.division, 
c.Subject+'-'+c.topic 
 subject_name,a.Chapter_Name
 ,CONVERT(varchar,c.Date, 103)+'-'+  CONVERT(varchar,c.SUBMISSION_DATE, 103)  SUBMISSION_DATE,'' assignmentstatus,'' submitted_date 
from tbl_StudentAssignmnet a,tbladmissionfeemaster b,tblhomeworkentry c where a.acadmic_year={0} and  c.batch_code='{1}' and c.class_id='{2}' and c.division='{3}'  and c.teachar_name='{4}' and  DATEDIFF(d,convert(varchar,c.Date,101),'{9}')<=0 and DATEDIFF(d,convert(varchar,c.Date,101), '{10}')>=0  and  a.class=b.class_name and b.class_name=c.class_id and a.division=b.division
 and a.class=c.class_id and a.division=c.division and a.topic = c.topic and a.chapter_name=c.chapter_name 
and
a.acadmic_year=b.acadmic_year
", Convert.ToInt32(HttpContext.Current.Session["Year"]), section, class1, div, teacher, semestertext, sub, topic, condition,StartDate,EndDate);
                }
                else if (section != "YYY" && class1 != "YYY" && div != "YYY" && teacher != "YYY"  && topic == "YYY" && sub != "YYY")
                {
                    sql = string.Format(@"select distinct b.roll_number,CONVERT(varchar,c.Date, 103) Date,upper(b.surname)  +' '+upper(b.name)+' '+upper(b.father_name) as'name',a.class,b.division, 
c.Subject+'-'+c.topic 
 subject_name,a.Chapter_Name
 ,CONVERT(varchar,c.Date, 103)+'-'+  CONVERT(varchar,c.SUBMISSION_DATE, 103)  SUBMISSION_DATE,'' assignmentstatus,'' submitted_date 
from tbl_StudentAssignmnet a,tbladmissionfeemaster b,tblhomeworkentry c where a.acadmic_year={0} and  c.batch_code='{1}' and c.class_id='{2}' and c.division='{3}' and c.teachar_name='{4}' and c.subject='{6}'  and  DATEDIFF(d,convert(varchar,c.Date,101),'{9}')<=0 and DATEDIFF(d,convert(varchar,c.Date,101), '{10}')>=0 and  a.class=b.class_name and b.class_name=c.class_id and a.division=b.division
 and a.class=c.class_id and a.division=c.division and a.topic = c.topic and a.chapter_name=c.chapter_name 
and
a.acadmic_year=b.acadmic_year
", Convert.ToInt32(HttpContext.Current.Session["Year"]), section, class1, div, teacher, semestertext, sub, topic, condition,StartDate,EndDate);
                }
                else if (section != "YYY" && class1 != "YYY" && div != "YYY" && teacher != "YYY" && topic != "YYY" && sub != "YYY")
                {
                    sql = string.Format(@"select distinct b.roll_number,CONVERT(varchar,c.Date, 103) Date,upper(b.surname)  +' '+upper(b.name)+' '+upper(b.father_name) as'name',a.class,b.division, 
c.Subject+'-'+c.topic 
 subject_name,a.Chapter_Name
 ,CONVERT(varchar,c.Date, 103)+'-'+  CONVERT(varchar,c.SUBMISSION_DATE, 103)  SUBMISSION_DATE,'' assignmentstatus,'' submitted_date 
from tbl_StudentAssignmnet a,tbladmissionfeemaster b,tblhomeworkentry c where a.acadmic_year={0} and  c.batch_code='{1}' and c.class_id='{2}' and c.division='{3}' and c.teachar_name='{4}' and c.subject='{6}' and c.topic='{7}' and    DATEDIFF(d,convert(varchar,c.Date,101),'{9}')<=0 and DATEDIFF(d,convert(varchar,c.Date,101), '{10}')>=0 and  a.class=b.class_name and b.class_name=c.class_id and a.division=b.division
 and a.class=c.class_id and a.division=c.division and a.topic = c.topic and a.chapter_name=c.chapter_name 
and
a.acadmic_year=b.acadmic_year
", Convert.ToInt32(HttpContext.Current.Session["Year"]), section, class1, div, teacher, semestertext, sub, topic, condition,StartDate,EndDate);
                }
                else
                {

                sql = string.Format(@"select distinct b.roll_number,CONVERT(varchar,c.Date, 103) Date,upper(b.surname)  +' '+upper(b.name)+' '+upper(b.father_name) as'name',a.class,b.division, 
c.Subject+'-'+c.topic 
 subject_name,a.Chapter_Name
 ,CONVERT(varchar,c.Date, 103)+'-'+  CONVERT(varchar,c.SUBMISSION_DATE, 103)  SUBMISSION_DATE,'' assignmentstatus,'' submitted_date 
from tbl_StudentAssignmnet a,tbladmissionfeemaster b,tblhomeworkentry c where a.acadmic_year={0} and  c.batch_code='{1}' and c.class_id='{2}' and c.division='{3}' and  DATEDIFF(d,convert(varchar,c.Date,101),'{9}')<=0 and DATEDIFF(d,convert(varchar,c.Date,101), '{10}')>=0  and  a.class=b.class_name and b.class_name=c.class_id and a.division=b.division
 and a.class=c.class_id and a.division=c.division and a.topic = c.topic and a.chapter_name=c.chapter_name 
and
a.acadmic_year=b.acadmic_year
", Convert.ToInt32(HttpContext.Current.Session["Year"]), section, class1, div, teacher, semestertext, sub, topic, condition,StartDate,EndDate);
                }

                decimal totalAmount = 0;
                DataTable dt = operation.GetTable4Command(sql);

                for (int p = 0; p<dt.Rows.Count; p++)
                {

                    string vv = operation.ExecuteScalar4Command(string.Format(@"select assignmentstatus from tbl_StudentAssignmnet where Acadmic_Year={0}  and Chapter_Name='{1}' and Roll_Number={2}", HttpContext.Current.Session["Year"], dt.Rows[p]["Chapter_Name"].ToString(), dt.Rows[p]["Roll_Number"]));

                    if (vv == "")
                    {
                        dt.Rows[p]["assignmentstatus"] = "-";
                    }
                    else
                    {
                        dt.Rows[p]["assignmentstatus"] = vv;
                    }
                }

                if (dt.Rows.Count > 0)
                {
                    HttpContext.Current.Session["dt"] = dt;
                   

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
    public static void ViewFile()
    {
        try
        {

            DataTable dtadmission = (DataTable)HttpContext.Current.Session["dt"];
            //  DataTable stcancell = (DataTable)HttpContext.Current.Session["dtcancel"];
            Reports_HomeWorkSubmission_Report dc = new Reports_HomeWorkSubmission_Report();
            dailycollectioncreatehtml1(dtadmission, "AssignmentReport", "Assignment Report", 3);

        }
        catch (Exception ex)
        {
            throw;
        }
    }

    public static string dailycollectioncreatehtml1(DataTable dt, string FileName, string HearderName, Int32 MinusColumn)
    {
        Int32 i = 0;
        OperationClass operation = new OperationClass();
        try
        {
            string dataLogo = "";
            string path = HttpContext.Current.Server.MapPath("../Images/gks_logo10.png");

            string schoolName = string.Format(@"select companyname from tblcompanymaster where isselected=1");
            string name = operation.ExecuteScalar4Command(schoolName);
            string schoolAddress = string.Format(@"select address from tblcompanymaster where isselected=1");
            string AcadmicYear = operation.ExecuteScalar4Command(string.Format(@"select acadmicyear from tblcompanymaster where Companycode={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
            string address = operation.ExecuteScalar4Command(schoolAddress);
            StringBuilder sb = new StringBuilder();
            DataTable dtGetWorkingDay = new DataTable();


            //DataTable dtfilter = dvV.ToTable(true, "StudentCode", "Name", "Roll_No");
            var start = HttpContext.Current.Session["date"];
            var end = HttpContext.Current.Session["date1"];
            sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            sb.Append("<head>");
            sb.Append("<style type='text/css'>  .outertabletoptd  { text-align: center; border: solid 1px; border-color:#000000; border-left:0; } ");
            sb.Append(" .signborder { border:solid 1px; text-align: center; border-bottom:0; border-right:0;}");
            sb.Append(" .rightborder  { border-right:solid 1px; text-align: center; }");
            sb.Append(" .bottomborder  { border-bottom:solid 1px; text-align: center; }");
            sb.Append(" .bottomtopborder  { border-bottom:solid 1px; border-top:solid 1px; text-align: center; }");
            sb.Append(" .righttopborder  { border-top:solid 1px; border-right:solid 1px; text-align: center; }");
            sb.Append(" .startborder  { border-top:solid 1px; border-right:0; text-align: center; border-left: }");
            sb.Append(" .topborder  { border-top:solid 1px; text-align: center; }");
            sb.Append(" .leftborder  { border-left:solid 1px; text-align: center; }");
            sb.Append(" .lefttopborder  { border-left:solid 1px; border-top:solid 1px; text-align: center; }");
            sb.Append(" .leftbottomborder  { border-left:solid 1px; border-bottom:solid 1px;  text-align: center; }");
            sb.Append(" .leftbottomtopborder  { border-left:solid 1px; border-bottom:solid 1px; border-top:solid 1px;  text-align: center; }");
            sb.Append(" .leftbottomrightborder  { border-left:solid 1px;border-right:solid 1px;border-top:solid 1px;  text-align: center; }");
            sb.Append(" .zerorightborder  { border:solid 1px; }");
            sb.Append("div { border-top:solid 1px; border-bottom:solid 1px;  }");
            //sb.Append("table , tr, td, thead, tbody {page-break-inside: avoid !important;}");
            //sb.Append("thead, tbody {page-break-inside: avoid; page-break-before: always;}");
            sb.Append("</style>");
            sb.Append("</head>");
            sb.Append("<div style='font-size:8.0pt; font-family:Calibri; border: solid 1px;'>");
            sb.Append("<table cellSpacing='0' cellPadding='2' style='font-size:30.0pt; font-family:Lucida Fax; width:100%;'>");
            //sb.Append("<tr>");
            //sb.Append("<td rowspan='3' style='text-align:left; width:15%; display: table-header-group;' >&emsp;");
            // sb.Append("<img style='width:120px;height:100px;' src=\"" + MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/Picture4.png")) + "\"/></td>");
            //sb.Append("<td style='font-family:Lucida Fax; font-size:14pt; text-align:left;' rowspan='1'>" + name + "</td>");
            //sb.Append("<td rowspan='2' style='font-family:Lucida Fax; font-size:10pt; text-align:left;'>" + address + "</td>");
            // sb.Append("<td rowspan='3' colspan='2'><table>");
            // DateTime dateTime = DateTime.Now;
            //var SignatureDate = "2016-08-29 10:44:10.977";
            // var datetime = dateTime.split();
            // var dtPart = datetime[0];
            // var timepart = datetime[1]; 
            String test = DateTime.Now.ToString("dd/MM/yyy");
            var section = HttpContext.Current.Session["section"];
            var class1 = HttpContext.Current.Session["class1"];
            var div = HttpContext.Current.Session["division"];
            var teacher = HttpContext.Current.Session["teacher"];
            var sem = HttpContext.Current.Session["semester"];
            var topic = HttpContext.Current.Session["topic"];
            var subject = HttpContext.Current.Session["subject"];
            if (teacher.Equals("--YYY--"))
            {
                sb.Append("<tr><td colspan=2></td><td  style='font-size:13pt;line-height: 25px; width:112px; ' colspan='0'>&emsp;&emsp; Date </td><td style='text-transform: capitalize;font-size:13pt; width:130px'>" + " : " + test + "</td></tr>");
                sb.Append("<tr>");
                sb.Append("<td  style='font-size:13pt;line-height: 25px; width:207px; ' colspan='0'>&emsp;&emsp; Sub. Teacher </td><td style='text-transform: capitalize;font-size:10pt; width:255px'>" + " : " + teacher + "</td>");
                sb.Append("<td  style='font-size:13pt;line-height: 25px; width:112px; ' colspan='0'>&emsp;&emsp; Batch </td><td style='text-transform: capitalize;font-size:10pt;'>" + " : -</td>");
                sb.Append("</tr>");
                sb.Append("<tr>");
                sb.Append("<td  style='font-size:13pt;line-height: 25px; width:168px; ' colspan='0'>&emsp;&emsp; Sem. </td><td style='text-transform: capitalize;font-size:10pt; '>" + " : -</td>");
                sb.Append("<td  style='font-size:13pt;line-height: 25px; width:112px; ' colspan='0'>&emsp;&emsp; Subj. </td><td style='text-transform: capitalize;font-size:10pt;'>" + " : -</td>");
                sb.Append("<td  style='font-size:13pt;line-height: 25px; width:112px; ' colspan='0'>&emsp;&emsp; Topic </td><td style='text-transform: capitalize;font-size:10pt; width:95px;'>" + " : -</td>");
                sb.Append("</tr>");
                sb.Append("<br/>");
                sb.Append("<td style='font-size:13pt;line-height: 25px; width:168px; ' colspan='0'>&emsp;&emsp; Date </td><td style='text-transform: capitalize;font-size:8pt; '>" + " : " + start + "&nbsp;to&nbsp;" + end + " </td>");
            }
            else if (section.Equals("YYY"))
            {
                sb.Append("<tr><td colspan=2></td><td  style='font-size:13pt;line-height: 25px; width:112px; ' colspan='0'>&emsp;&emsp; Date </td><td style='text-transform: capitalize;font-size:13pt; width:130px'>" + " : " + test + "</td></tr>");
                sb.Append("<tr>");
                sb.Append("<td  style='font-size:13pt;line-height: 25px; width:207px; ' colspan='0'>&emsp;&emsp; Section </td><td style='text-transform: capitalize;font-size:10pt; width:255px'>" + " : " + section + "</td>");
                sb.Append("<td  style='font-size:13pt;line-height: 25px; width:112px; ' colspan='0'>&emsp;&emsp; Standard </td><td style='text-transform: capitalize;font-size:10pt;'>" + " : " + class1 + " </td>");
                sb.Append("</tr>");
                sb.Append("<tr>");
                sb.Append("<td  style='font-size:13pt;line-height: 25px; width:168px; ' colspan='0'>&emsp;&emsp; Division </td><td style='text-transform: capitalize;font-size:10pt; '>" + " : " + div + "</td>");
                sb.Append("<td  style='font-size:13pt;line-height: 25px; width:112px; ' colspan='0'>&emsp;&emsp; Teacher </td><td style='text-transform: capitalize;font-size:10pt;'>" + " : " + teacher + "</td>");
                sb.Append("</tr>");
                sb.Append("<tr>");
                //sb.Append("<td  style='font-size:13pt;line-height: 25px; width:207px; ' colspan='0'>&emsp;&emsp; Semester </td><td style='text-transform: capitalize;font-size:10pt; width:255px'>" + " : " + sem + "</td>");
                sb.Append("<td  style='font-size:13pt;line-height: 25px; width:112px; ' colspan='0'>&emsp;&emsp; Subject </td><td style='text-transform: capitalize;font-size:10pt;'>" + " : " + subject + "</td>");
                sb.Append("<td  style='font-size:13pt;line-height: 25px; width:207px; ' colspan='0'>&emsp;&emsp; Topic </td><td style='text-transform: capitalize;font-size:10pt; width:255px'>" + " : " + topic + "</td>");
                sb.Append("</tr>");
                sb.Append("<tr>");
               
                sb.Append("<td style='font-size:13pt;line-height: 25px; width:168px; ' colspan='0'>&emsp;&emsp; Date </td><td style='text-transform: capitalize;font-size:8pt; '>" + " : " + start + "&nbsp;to&nbsp;" + end + " </td>");
                sb.Append("</tr>");

            }
            else if (subject.Equals("--YYY--"))
            {
                sb.Append("<tr><td colspan=2></td><td  style='font-size:13pt;line-height: 25px; width:112px; ' colspan='0'>&emsp;&emsp; Date </td><td style='text-transform: capitalize;font-size:13pt; width:130px'>" + " : " + test + "</td></tr>");
                sb.Append("<tr>");
                sb.Append("<td  style='font-size:13pt;line-height: 25px; width:207px; ' colspan='0'>&emsp;&emsp; Sub. Teacher </td><td style='text-transform: capitalize;font-size:10pt; width:255px'>" + " : " + teacher + "</td>");
                //sb.Append("<td  style='font-size:13pt;line-height: 25px; width:112px; ' colspan='0'>&emsp;&emsp; Batch </td><td style='text-transform: capitalize;font-size:10pt;'>" + " : " + batch + "</td>");
                sb.Append("</tr>");
                sb.Append("<tr>");
                //sb.Append("<td  style='font-size:13pt;line-height: 25px; width:168px; ' colspan='0'>&emsp;&emsp; Sem. </td><td style='text-transform: capitalize;font-size:10pt; '>" + " : " + semster + "</td>");
                sb.Append("<td  style='font-size:13pt;line-height: 25px; width:112px; ' colspan='0'>&emsp;&emsp; Subj. </td><td style='text-transform: capitalize;font-size:10pt;'>" + " : " + subject + "</td>");
                sb.Append("<td  style='font-size:13pt;line-height: 25px; width:112px; ' colspan='0'>&emsp;&emsp; Topic </td><td style='text-transform: capitalize;font-size:10pt; width:95px;'>" + " : -</td>");
                sb.Append("</tr>");
                sb.Append("<br/>");
                sb.Append("<td style='font-size:13pt;line-height: 25px; width:168px; ' colspan='0'>&emsp;&emsp; Date </td><td style='text-transform: capitalize;font-size:8pt; '>" + " : " + start + "&nbsp;to&nbsp;" + end + " </td>");
            }
            else if (topic.Equals("--YYY--"))
            {
                sb.Append("<tr><td colspan=2></td><td  style='font-size:13pt;line-height: 25px; width:112px; ' colspan='0'>&emsp;&emsp; Date </td><td style='text-transform: capitalize;font-size:13pt; width:130px'>" + " : " + test + "</td></tr>");
                sb.Append("<tr>");
                sb.Append("<td  style='font-size:13pt;line-height: 25px; width:207px; ' colspan='0'>&emsp;&emsp; Sub. Teacher </td><td style='text-transform: capitalize;font-size:10pt; width:255px'>" + " : " + teacher + "</td>");
                //sb.Append("<td  style='font-size:13pt;line-height: 25px; width:112px; ' colspan='0'>&emsp;&emsp; Batch </td><td style='text-transform: capitalize;font-size:10pt;'>" + " : " + batch + "</td>");
                sb.Append("</tr>");
                sb.Append("<tr>");
                //sb.Append("<td  style='font-size:13pt;line-height: 25px; width:168px; ' colspan='0'>&emsp;&emsp; Sem. </td><td style='text-transform: capitalize;font-size:10pt; '>" + " : " + semster + "</td>");
                sb.Append("<td  style='font-size:13pt;line-height: 25px; width:112px; ' colspan='0'>&emsp;&emsp; Subj. </td><td style='text-transform: capitalize;font-size:10pt;'>" + " : " + subject + "</td>");
                sb.Append("<td  style='font-size:13pt;line-height: 25px; width:112px; ' colspan='0'>&emsp;&emsp; Topic </td><td style='text-transform: capitalize;font-size:10pt; width:95px;'>" + " : " + topic + "</td>");
                sb.Append("</tr>");
                sb.Append("<br/>");
                sb.Append("<td style='font-size:13pt;line-height: 25px; width:168px; ' colspan='0'>&emsp;&emsp; Date </td><td style='text-transform: capitalize;font-size:8pt; '>" + " : " + start + "&nbsp;to&nbsp;" + end + " </td>");


            }
            else
            {
                sb.Append("<tr><td colspan=2></td><td  style='font-size:13pt;line-height: 25px; width:112px; ' colspan='0'>&emsp;&emsp; Date </td><td style='text-transform: capitalize;font-size:13pt; width:130px'>" + " : " + test + "</td></tr>");
                sb.Append("<tr>");
                sb.Append("<td  style='font-size:13pt;line-height: 25px; width:207px; ' colspan='0'>&emsp;&emsp; Section </td><td style='text-transform: capitalize;font-size:10pt; width:255px'>" + " : " + section + "</td>");
                sb.Append("<td  style='font-size:13pt;line-height: 25px; width:112px; ' colspan='0'>&emsp;&emsp; Standard </td><td style='text-transform: capitalize;font-size:10pt;'>" + " : " + class1 + " </td>");
                sb.Append("</tr>");
                sb.Append("<tr>");
                sb.Append("<td  style='font-size:13pt;line-height: 25px; width:168px; ' colspan='0'>&emsp;&emsp; Division </td><td style='text-transform: capitalize;font-size:10pt; '>" + " : " + div + "</td>");
                sb.Append("<td  style='font-size:13pt;line-height: 25px; width:112px; ' colspan='0'>&emsp;&emsp; Teacher </td><td style='text-transform: capitalize;font-size:10pt;'>" + " : " + teacher + "</td>");
                sb.Append("</tr>");
                sb.Append("<tr>");
                //sb.Append("<td  style='font-size:13pt;line-height: 25px; width:207px; ' colspan='0'>&emsp;&emsp; Semester </td><td style='text-transform: capitalize;font-size:10pt; width:255px'>" + " : " + sem + "</td>");
                sb.Append("<td  style='font-size:13pt;line-height: 25px; width:112px; ' colspan='0'>&emsp;&emsp; Subject </td><td style='text-transform: capitalize;font-size:10pt;'>" + " : " + subject + "</td>");
                sb.Append("<td  style='font-size:13pt;line-height: 25px; width:207px; ' colspan='0'>&emsp;&emsp; Topic </td><td style='text-transform: capitalize;font-size:10pt; width:255px'>" + " : " + topic + "</td>");
                sb.Append("</tr>");
                sb.Append("<tr>");
              
                sb.Append("<td style='font-size:13pt;line-height: 25px; width:168px; ' colspan='0'>&emsp;&emsp; Date </td><td style='text-transform: capitalize;font-size:8pt; '>" + " : " + start + "&nbsp;to&nbsp;" + end + " </td>");
                sb.Append("</tr>");
            }
            //sb.Append("<tr>");
            //sb.Append("<td style='font-family:Lucida Fax; font-size:14pt; text-align:center; color:blue;'>" + name + "</td>");
            //sb.Append("</tr>");
            //sb.Append("<tr>");
            //sb.Append("<td style='font-family:Lucida Fax; font-size:10pt; text-align:center;'>" + address + "</td>");
            //sb.Append("</tr></table></td>");
            //sb.Append("</tr>");
            //sb.Append("<tr><td style='font-family:Lucida Fax; font-size:10pt; text-align:center;'  >" + address + "</td></tr>");
            //sb.Append("<tr><td style='font-family:Lucida Fax; font-size:12pt; text-align:center;' >&nbsp;</td></tr>");
            sb.Append("<br/>");
            sb.Append("</table>");
            sb.Append("<center><font size='5px';family='calibri'><u>HomeWork-Submission-Report</u></font></center>"); ;
            sb.Append("<table cellSpacing='0' border='solid 1px'; cellPadding='2' style='font-size:7.0pt; font-family:Lucida Fax; width:100%;'>");

            DataTable dtsubject = new DataTable();
            dtsubject = operation.GetTable4Command(string.Format(@"select distinct Roll_Number from tbladmissionfeemaster where Acadmic_Year={0} and class_name='{1}' and division='{2}'", HttpContext.Current.Session["Year"], HttpContext.Current.Session["class1"],HttpContext.Current.Session["division"]));


            DataTable vicky = (DataTable)HttpContext.Current.Session["dt11"];


            #region header


            DataView dvV = new DataView(dt);
            DataTable dtfiler = dvV.ToTable(true, "roll_number", "subject_name", "chapter_name", "submission_date");


            for (int y = 0; y < 1; y++)//dtfiler.Rows.Count
            {
                DataView dvdetails = new DataView(dt, "roll_number=" + Convert.ToString(dtfiler.Rows[y][0]), "", DataViewRowState.CurrentRows);
                DataTable dtnew = dvdetails.ToTable();

                sb.Append("<tr><td rowspan='3'>Sr No</td><td rowspan='3'>Roll No</td><td rowspan='3'>Student Name</td>");

                for (int p = 0; p < dtnew.Rows.Count; p++)
                {
                    sb.Append("<td>" + dtnew.Rows[p]["subject_name"] + "</td>");
                }
                sb.Append("</tr>");

                sb.Append("<tr>");

                for (int p = 0; p < dtnew.Rows.Count; p++)
                {
                    sb.Append("<td>" + dtnew.Rows[p]["chapter_name"] + "</td>");
                }
                sb.Append("</tr>");

                sb.Append("<tr>");

                for (int p = 0; p < dtnew.Rows.Count; p++)
                {
                    sb.Append("<td>" + dtnew.Rows[p]["submission_date"] + "</td>");
                }
                sb.Append("</tr>");


            }

            #endregion header


            DataView dvV1 = new DataView(dt);
            DataTable dtfiler1 = dvV1.ToTable(true, "roll_number", "name", "assignmentstatus");
            int countpp = 0;
            foreach (DataRow row in dtsubject.Rows)
            {

                DataView dvstudentwise = new DataView(dt, "roll_number=" + Convert.ToString(row["roll_number"]) + " ", "roll_number", DataViewRowState.CurrentRows);
                DataTable dtnew1 = dvstudentwise.ToTable();
                countpp++;
                sb.Append("<tr>");
                sb.Append("<td>" + countpp + "</td>");


                sb.Append("<td>" + dtnew1.Rows[0]["roll_number"] + "</td>");
                sb.Append("<td>" + dtnew1.Rows[0]["name"] + "</td>");
                var date = dtnew1.Rows[0]["SUBMISSION_DATE"];
                for (int p = 0; p < dtnew1.Rows.Count; p++)
                {
                    //DataView dvstudentwise111 = new DataView(vicky, "roll_number=" + Convert.ToString(row["roll_number"]) + " ", "roll_number", DataViewRowState.OriginalRows);
                    //DataTable dtnew111 = dvstudentwise111.ToTable();

                    sb.Append("<td>" + dtnew1.Rows[p]["assignmentstatus"] + "</td>");

                }


                sb.Append("</tr>");



            }

            //DataView dvV111 = new DataView(vicky);
            //DataTable dtfiler111 = dvV.ToTable(true, "roll_number", "assignmentstatus");


            //for (int y = 0; y < dtsubject.Rows.Count; y++)//dtfiler.Rows.Count
            //{
            //    DataView dvdetails = new DataView(vicky, "roll_number=" + Convert.ToString(dtfiler.Rows[y][0]), "", DataViewRowState.CurrentRows);
            //    DataTable dtnew = dvdetails.ToTable();

            //    for (int p = 0; p < dtnew.Rows.Count; p++)
            //    {
            //        sb.Append("<td>" + dtnew.Rows[p]["assignmentstatus"] + "</td>");
            //    }
            //    sb.Append("</tr>");


            //}



            sb.Append("</table>");
            sb.Append("</div>");

             if (!Directory.Exists(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"])))
                Directory.CreateDirectory(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]));

            FileInfo ff = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]) + "/" + FileName + ".xls");
            FileInfo ff1 = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/") + FileName + ".html");
            if (ff.Exists)
                ff.Delete();
            if (ff1.Exists)
                ff1.Delete();

            //StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]) + "/" + FileName + ".xls", false);
            StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + FileName + ".html", false);
            StreamWriter sw1 = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]) + "/" + FileName + ".html", false);
            sw.WriteLine(sb);
            sw.Close();

            sw1.WriteLine(sb);
            sw1.Close();
            sb = null;
            
        }
        catch (Exception m)
        {

        }
        return FileName + ".html";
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
                HttpContext.Current.Session["Year"], BankId, BatchCode, semester);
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
            string sql = string.Format("select Batch_for from tblBatchmaster where upper(BatchCode) = '{0}' and acadmic_year={1}", BatchCode.Trim().ToUpper(), Convert.ToInt32(HttpContext.Current.Session["Year"]));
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