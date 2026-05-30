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

public partial class Reports_HomeWork_Report : System.Web.UI.Page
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
    public static List<BusinessEntities> existholydetail(
     string StartDate, string EndDate, string section,
     string class1, string div, string teacher,
     string semestertext, string topic, string sub)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();
        DataTable dt = new DataTable();
        string condition = "";

        try
        {
            int year = Convert.ToInt32(HttpContext.Current.Session["Year"]);

            // ================= DATE FILTER =================
            if (!string.IsNullOrEmpty(StartDate) && !string.IsNullOrEmpty(EndDate))
            {
                condition += " AND CONVERT(varchar,h.Date,103) BETWEEN '"
                            + StartDate + "' AND '" + EndDate + "'";
            }

            // ================= OTHER FILTERS =================
            if (section != "YYY")
                condition += " AND h.batch_code='" + section + "'";

            if (class1 != "YYY")
                condition += " AND h.class_id='" + class1 + "'";

            if (div != "YYY")
                condition += " AND h.division='" + div + "'";

            if (teacher != "YYY")
                condition += " AND h.teachar_name='" + teacher + "'";

            if (sub != "YYY")
                condition += " AND h.subject='" + sub + "'";

            //if (topic != "YYY")
            //    condition += " AND h.topic='" + topic + "'";

            // ================= MAIN QUERY =================
            string sql = string.Format(@"
        SELECT  
            h.id,
            CONVERT(varchar,h.Date,103) AS Date,
            h.class_id,
            h.division,
            h.teachar_name,
            h.semestertext,
            h.subject,
            h.topic,

            CASE 
                WHEN COUNT(s.assignmentstatus)=0 THEN 'Not Assigned'
                WHEN COUNT(CASE WHEN s.assignmentstatus='Completed' THEN 1 END)=COUNT(*) 
                    THEN 'Completed'
                ELSE 'Pending'
            END AS assignmentstatus,

            h.homeworkdesciption,
            h.link,
            h.filepath,
            h.filename,
            CONVERT(varchar,h.SUBMISSION_DATE,103) AS SUBMISSION_DATE

        FROM tblhomeworkentry h
        LEFT JOIN tbl_StudentAssignmnet s 
            ON h.id = s.ID   -- join only

        WHERE h.acadmic_year = {0}
        {1}

        GROUP BY 
            h.id, h.Date, h.class_id, h.division,
            h.teachar_name, h.semestertext,
            h.subject, h.topic,
            h.homeworkdesciption,
            h.link, h.filepath, h.filename,
            h.SUBMISSION_DATE,
            h.Created_On

        ORDER BY h.Created_On DESC
        ", year, condition);

            dt = operation.GetTable4Command(sql);

            if (dt.Rows.Count > 0)
            {
                HttpContext.Current.Session["dt"] = dt;

                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities obj = new BusinessEntities();

                    obj.Class = Convert.ToInt32(row["id"]);
                    obj.BatchFor = row["Date"].ToString();
                    obj.Access = row["class_id"].ToString();
                    obj.ClassGroup = row["division"].ToString();
                    obj.Name = row["teachar_name"].ToString();
                    obj.MotherMail = row["semestertext"].ToString();
                    obj.FatherMail = row["subject"].ToString();
                    //obj.SelfMail = row["topic"].ToString();
                    obj.admissionstd = row["assignmentstatus"].ToString(); // 👈 STATUS
                    obj.FilledDate = row["homeworkdesciption"].ToString();
                    obj.Subject = row["SUBMISSION_DATE"].ToString();
                    obj.LeaveReason = row["link"].ToString();
                    obj.First_Sibling_Name = row["filename"].ToString();

                    ilist.Add(obj);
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
    public static void ViewFile(string section, string class1, string div, string teacher, string start, string end)
    {
        try
        {

            DataTable dtadmission = (DataTable)HttpContext.Current.Session["dt"];
            
            //  DataTable stcancell = (DataTable)HttpContext.Current.Session["dtcancel"];
            Reports_HomeWork_Report dc = new Reports_HomeWork_Report();
            dailycollectioncreatehtml1(dtadmission, "HomeWorkReport", "HomeWork Report", 3,  section,  class1,  div,  teacher,  start,  end);

        }
        catch (Exception ex)
        {
            throw;
        }
    }

    public static string dailycollectioncreatehtml1(DataTable dt, string FileName, string HearderName, Int32 MinusColumn, string section,string class1,string div,string teacher,string start,string end)
    {
        try
        {
            StringBuilder sb = new StringBuilder();


            int year = Convert.ToInt32(HttpContext.Current.Session["Year"]);
            // ================= SESSION VARIABLES =================
            //string section = Convert.ToString(HttpContext.Current.Session["section"]);
            //string class1 = Convert.ToString(HttpContext.Current.Session["class1"]);
            //string div = Convert.ToString(HttpContext.Current.Session["division"]);
            //string teacher = Convert.ToString(HttpContext.Current.Session["teacher"]);
            //string start = Convert.ToString(HttpContext.Current.Session["date"]);
            //string end = Convert.ToString(HttpContext.Current.Session["date1"]);
            string test = DateTime.Now.ToString("dd/MM/yyyy");

            // ================= FILTER DATA =================
            DataView dvV = new DataView(dt);
            DataTable dtfilter = dvV.ToTable(true, "ID", "Date", "class_id", "division",
                "teachar_name", "subject", "topic",  "assignmentstatus", "SUBMISSION_DATE");

            // ================= HTML START =================
            sb.Append("<!DOCTYPE html>");
            sb.Append("<html>");
            sb.Append("<head>");

            sb.Append("<style>");
            sb.Append("body{font-family:'Times New Roman'; font-size:14px;}");
            sb.Append(".title{font-size:26px; font-weight:bold; text-align:center; text-decoration:underline; margin-top:20px; margin-bottom:25px;}");
            sb.Append(".infoTable{width:80%; margin:0 auto 25px auto; font-size:18px;}");
            sb.Append(".infoTable td{padding:8px 20px;}");
            sb.Append(".mainTable{width:95%; margin:auto; border-collapse:collapse; font-size:14px;}");
            sb.Append(".mainTable th, .mainTable td{border:1px solid #000; padding:6px;}");
            sb.Append(".mainTable th{background-color:#e6e6e6; font-weight:bold;}");
            sb.Append("@media print{ body{margin:10mm;} }");
            sb.Append("</style>");

            sb.Append("</head>");
            sb.Append("<body>");

            // ================= TITLE =================
            sb.Append("<div class='title'>Homework Status Report</div>");

            // ================= HEADER INFO =================
            sb.Append("<table class='infoTable'>");

            sb.Append("<tr>");
            sb.Append("<td><b>Section</b> : " + section + "</td>");
            sb.Append("<td style='text-align:right;'><b>Generated on</b> : " + test + "</td>");
            sb.Append("</tr>");

            sb.Append("<tr>");
            sb.Append("<td><b>Standard</b> : " + class1 + "</td>");
            sb.Append("<td style='text-align:right;'><b>Teacher Name</b> : " + teacher + "</td>");
            sb.Append("</tr>");

            sb.Append("<tr>");
            sb.Append("<td><b>Division</b> : " + div + "</td>");
            sb.Append("<td style='text-align:right;'><b>Selected Date</b> : " + start + " To " + end + "</td>");
            sb.Append("</tr>");

            sb.Append("</table>");

            // ================= MAIN TABLE =================
            sb.Append("<table class='mainTable'>");

            sb.Append("<tr>");
            sb.Append("<th>Sr No.</th>");
            sb.Append("<th>Assigned On</th>");
            sb.Append("<th>Standard / Div.</th>");
           // sb.Append("<th>Roll No.</th>");
            sb.Append("<th>Class Teacher</th>");
            sb.Append("<th>Subject</th>");
            sb.Append("<th>Assigned Status</th>");
            sb.Append("<th>Submission Date</th>");
            sb.Append("</tr>");

            // ================= LOOP DATA =================
            for (int y = 0; y < dtfilter.Rows.Count; y++)
            {
                DataView dvdetails = new DataView(dt, "ID= " + Convert.ToString(dtfilter.Rows[y]["ID"]), "", DataViewRowState.CurrentRows);
                DataTable dtnew = dvdetails.ToTable();

                sb.Append("<tr>");
                sb.Append("<td style='text-align:center;'>" + (y + 1) + "</td>");
                sb.Append("<td>" + Convert.ToString(dtnew.Rows[0]["Date"]) + "</td>");
                sb.Append("<td>" + Convert.ToString(dtnew.Rows[0]["class_id"]) + " / " + Convert.ToString(dtnew.Rows[0]["division"]) + "</td>");
                //sb.Append("<td style='text-align:center;'>" + Convert.ToString(dtnew.Rows[0]["Roll_No"]) + "</td>");
                sb.Append("<td>" + Convert.ToString(dtnew.Rows[0]["teachar_name"]) + "</td>");
                sb.Append("<td>" + Convert.ToString(dtnew.Rows[0]["subject"]) + "</td>");
                sb.Append("<td style='text-align:center;'>" + Convert.ToString(dtnew.Rows[0]["assignmentstatus"]) + "</td>");
                sb.Append("<td style='text-align:center;'>" + Convert.ToString(dtnew.Rows[0]["SUBMISSION_DATE"]) + "</td>");
                sb.Append("</tr>");
            }

            sb.Append("</table>");
            sb.Append("</body>");
            sb.Append("</html>");

            // ================= SAVE FILE =================
            string folderPath = HttpContext.Current.Server.MapPath("../reportfiles/");
            if (!Directory.Exists(folderPath))
                Directory.CreateDirectory(folderPath);

            string filePath = folderPath + FileName + ".html";

            if (File.Exists(filePath))
                File.Delete(filePath);

            File.WriteAllText(filePath, sb.ToString());

            return FileName + ".html";
        }
        catch (Exception ex)
        {
            return "";
        }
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
            string sql = string.Format(@"select Batch_for, case when Batch_for='PLAY GROUP' then '1' when Batch_for='NURSERY' then '2'
when Batch_for='LKG' then '3' when Batch_for='UKG' then '4' else batch_id end batch_id from tblBatchmaster where upper(BatchCode) = '{0}' 
and acadmic_year={1}   order by batch_id ", BatchCode.Trim().ToUpper(), Convert.ToInt32(HttpContext.Current.Session["Year"]));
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