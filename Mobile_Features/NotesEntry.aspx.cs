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
using System.Data.SqlClient;
using System.Web.Configuration;
using System.Text.RegularExpressions;
using System.Net;
using RestSharp;
using System.Threading.Tasks;
using System.Net.Mail;
using Google.Apis.Auth.OAuth2;
using Google.Apis.Drive.v3;
using Google.Apis.Drive.v3.Data;
using Google.Apis.Services;
using System.Threading;

public partial class Entry_NotesEntry : System.Web.UI.Page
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
    public static string InsertupdateMarkDetails(List<string> ilist)
    {

       
        OperationClass Operation1 = new OperationClass();
        string conn = "", result = "";
        try
        {
            // Ensure teachar_name column exists
            try {
                Operation1.ExecuteScalar4Command("IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('notesentry') AND name = 'teachar_name') ALTER TABLE notesentry ADD teachar_name NVARCHAR(MAX)");
            } catch { }

            string embedUrl = ConvertToEmbedUrl(ilist[8]);
            if (ilist[4] == "1") // ADD
            {                
                result = string.Format(@"if not exists(select id from notesentry where date='{0}' and notes=N'{7}' and Batch_Code='{1}' 
and Class_ID='{2}' and Division='{3}' and imagepath='{10}' and pdf='{9}' and video='{8}' and acadmic_year={13}) 
begin insert into notesentry(date , Batch_Code, Class_ID, Division, BookName, topic, notes, Video,  pdf, imagepath, teachar_name, acadmic_year,Created_On,Created_By) values('{0}', '{1}', '{2}','{3}',N'{5}',N'{6}',N'{7}',N'{8}','{9}','{10}',N'{11}',{13},getdate(),'{14}') select @@identity end else select 0", 
                    ilist[0], ilist[1], ilist[2], ilist[3], ilist[4], ilist[5], ilist[6], ilist[7], embedUrl, ilist[9], ilist[10], ilist[11], ilist[12], 
                    Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(HttpContext.Current.Session["UserID"]));                
            }
            if (ilist[4] == "2") // UPDATE
            {
                result = string.Format(@"if exists(select id from notesentry where id={12} and acadmic_year={13}) 
begin update notesentry set date='{0}', Batch_Code='{1}', Class_ID='{2}', Division='{3}', BookName=N'{5}', topic=N'{6}', notes=N'{7}', Video=N'{8}',  pdf='{9}', imagepath='{10}', teachar_name=N'{11}',
modified_On=getdate(),modified_By='{14}',IsMobileUpload=0 where id={12} and acadmic_year={13} select -100 end else select -3", 
                    ilist[0], ilist[1], ilist[2], ilist[3], ilist[4], ilist[5], ilist[6], ilist[7], embedUrl, ilist[9], ilist[10], ilist[11], ilist[12], 
                    Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(HttpContext.Current.Session["UserID"]));
            } 
            conn = Operation1.ExecuteScalar4Command(result);
            SendNotificationdata(ilist[1], ilist[2], ilist[3], ilist[7], ilist[6]);
            if (ilist[9].Trim() != "" || ilist[10].Trim() != "")
            {
                SendEmaildata(ilist[1].Trim(), ilist[2].Trim(), ilist[3].Trim(), ilist[7].Replace("'", "''").Trim(), ilist[6].Trim(), ilist[9].Trim(), ilist[10].Trim());
            }
        }
        catch (Exception ex)
        {
        }
        return conn;
    }
    static string ConvertToEmbedUrl(string url)
    {
        if (string.IsNullOrWhiteSpace(url))
            return "";

        try
        {
            string videoId = "";

            // Shorts URL
            if (url.Contains("/shorts/"))
            {
                videoId = url.Split(new[] { "/shorts/" }, StringSplitOptions.None)[1]
                             .Split('?')[0];
            }
            // Watch URL
            else if (url.Contains("watch?v="))
            {
                videoId = url.Split(new[] { "watch?v=" }, StringSplitOptions.None)[1]
                             .Split('&')[0];
            }
            // youtu.be URL
            else if (url.Contains("youtu.be/"))
            {
                videoId = url.Split(new[] { "youtu.be/" }, StringSplitOptions.None)[1]
                             .Split('?')[0];
            }

            if (!string.IsNullOrEmpty(videoId))
                return "https://www.youtube.com/embed/" + videoId;

            // Not YouTube → return same URL
            return url;
        }
        catch
        {
            return url;
        }
    }

    [WebMethod]
    public static string SendNotificationdata(string Section, string Standard, string Division, string description, string Subject)
    {
        string result = "1";
        string url = "";
        OperationClass operation = new OperationClass();
        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            operation.AcadmicYear();
        try
        {
            string msg1 = "Subject : " + Subject + "";
            string msg2 = "";
            msg2 = Regex.Replace(msg2, @"\r\n", @"%0A");
            msg2 = Regex.Replace(msg2, @" ", @"");
            IEnumerable<string> description1 = description.Replace("&", "").Split().Take(20);
            description = String.Join(Environment.NewLine, description1.ToArray()) + " .......";
            description = description.Replace("\n", " ");
            SqlConnection con = new SqlConnection(WebConfigurationManager.ConnectionStrings["SqlCon"].ToString());
            con.Open();
            SqlCommand cmd = new SqlCommand("SkApi_SendNotesNotificationStudentdata", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Batch_Code", Section);
            cmd.Parameters.AddWithValue("@Class_Name", Standard);
            cmd.Parameters.AddWithValue("@Division", Division);
            //cmd.Parameters.AddWithValue("@studentcode", StudentCode);
            cmd.Parameters.AddWithValue("@Acadmic_Year", Convert.ToInt32(HttpContext.Current.Session["Year"]));
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable Studentdt = new DataTable();
            sda.Fill(Studentdt);
            con.Close();            
            Task.Run(() =>
            {
                Task.Delay(5000).Wait();
                foreach (DataRow dtRow in Studentdt.Rows)
                {
                    url = string.Format(@"https://cnotify.edusofterp.co.in/PostNotification.aspx?DeviceTokens={0}&Body={1}&Title={2}&Notice=Notes&SenderModule=Student&ProjectID=EDUDEM",
                                             Convert.ToString(dtRow["DeviceID"].ToString().Trim()), description, msg1);
                    ServicePointManager.Expect100Continue = true;
                    ServicePointManager.SecurityProtocol = (SecurityProtocolType)3072;
                    ServicePointManager.SecurityProtocol = SecurityProtocolType.Ssl3 | SecurityProtocolType.Ssl3 | SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;
                    ServicePointManager.ServerCertificateValidationCallback = delegate { return true; };
                    HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);
                    request.Method = "GET";
                    HttpWebResponse response = (HttpWebResponse)request.GetResponse();
                }
            });
        }
        catch (Exception ex)
        {
            Console.WriteLine("StartSending", url + ex.Message);
        }
        return result;
    }

    [WebMethod]
    public static string SendEmaildata(string batchcode, string classname, string Division, string description, string Subject, string filepath, string imagpath)
    {
        //return "Background task started.";
        string sk = "1", mails = "", Path = "";
        DataTable dt = new DataTable();
        OperationClass op = new OperationClass();

        if (filepath == "")
        {
            Path = Convert.ToString(HttpContext.Current.Server.MapPath(imagpath));
        }
        else { Path = Convert.ToString(HttpContext.Current.Server.MapPath(filepath)); }
        mails = string.Format(@"select distinct Applicant_type, email_id 
from tbladmissionfeemaster 
where Batch_Code='{0}' and Class_Name='{1}' and Division='{2}' and Acadmic_Year={3} and email_id !='' ", batchcode, classname, Division, Convert.ToInt32(HttpContext.Current.Session["Year"]));
        dt = op.GetTable4Command(mails);
        //Path = HttpContext.Current.Server.MapPath("~/TeacherAssigment/Homework/489.pdf");
        try
        {
            Task.Run(() =>
            {
                // Simulate a background task (replace with your actual logic)
                Task.Delay(5000).Wait(); // Example: delay for 5 seconds
                                         // You can perform any kind of background task here
                Console.WriteLine("Background task completed!");


                for (int s = 0; s < dt.Rows.Count; s++)
                {
                    MailMessage mail = new MailMessage();
                    SmtpClient SmtpServer = new SmtpClient("smtp.gmail.com");
                    mail.From = new MailAddress("edusofterpsolution@gmail.com");
                    mail.To.Add(Convert.ToString(dt.Rows[s]["email_id"]).Trim().ToLower());
                    mail.Subject = Subject;
                    mail.Body = description;
                    Attachment attachment = new Attachment((Path));//Find attached file of HomeWork
                    mail.Attachments.Add(attachment);

                    SmtpServer.Port = 587;
                    SmtpServer.Credentials = new System.Net.NetworkCredential("edusofterpsolution@gmail.com", "fztw zdkd vokz xhxy");//Homework20
                    SmtpServer.EnableSsl = true;

                    SmtpServer.Send(mail);
                }
                if (System.IO.File.Exists(Path))
                {
                    System.IO.File.Delete(Path);
                }
            });




        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message);
        }
        return sk;
    }

    [WebMethod]
    public static List<BusinessEntities> GetSubjectType(string strclass)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            string selectstatment = string.Format(@"select distinct subjectCode,Title from tblcoursemaster 
where class_name='{0}' and acadmic_year={1} ", strclass.Trim(), Convert.ToInt32(HttpContext.Current.Session["Year"]));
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
    public static string GetDayName(string Date)
    {
        string strResult = "";
        OperationClass operation = new OperationClass();
        if (Date != "")
        {
            DateTime today = DateTime.ParseExact(Date, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
            Date = today.ToString("MM/dd/yyyy");

            strResult = operation.ExecuteScalar4Command(string.Format(@"select DATENAME(weekday,'{0}')", Date));
        }
        else
        {
            strResult = operation.ExecuteScalar4Command(string.Format(@"select DATENAME(weekday,getDate())"));
        }
        return strResult;
    }


    [WebMethod]
    public static string GetTopicName(string BankId, string BatchCode, string Sub)
    {

        string strResult = string.Empty;
        string qry = string.Empty;
        DataTable dt = new DataTable();
        OperationClass operation = new OperationClass();       

        if (BankId == "" || BankId == "null")
        {        
            qry = string.Format(@"SELECT  a.ModuleName from tblstudentmodulemaster a, tblstudentbookmaster b WHERE batchid ={0} and acadmic_year='{1}' and SubjectName='{3}'", HttpContext.Current.Session["Year"], BankId, Sub);

        }

        else
        {          
            qry = string.Format(@"select  a.ModuleName from tblstudentmodulemaster a, tblstudentbookmaster b where a.acadmic_year={0} and a.Batch_Code='{1}' and a.Class='{2}' 
and b.BookName='{3}' and a.Acadmic_Year=b.Acadmic_Year and a.Class=b.Class and a.BookId=b.BookId", HttpContext.Current.Session["Year"], BankId, BatchCode, Sub);

        }

        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);
        return strResult;
    }



    [WebMethod]
    public static string GetPageNo(string BankId, string BatchCode, string Sub, string Topic)
    {

        string strResult = string.Empty;
        string qry = string.Empty;
        DataTable dt = new DataTable();
        OperationClass operation = new OperationClass();      
        if (BankId == "" || BankId == "null")
        {           
            qry = string.Format(@"SELECT  c.IndexName from tblstudentmodulemaster a, tblstudentbookmaster b, tblStudentIndexmaster c  WHERE batchid ={0} and acadmic_year='{1}' and SubjectName='{3}'", HttpContext.Current.Session["Year"], BankId, Sub);

        }

        else
        {          
            qry = string.Format(@"select c.IndexName from tblstudentmodulemaster a, tblstudentbookmaster b, tblStudentIndexmaster c 
where a.acadmic_year={0} and a.Batch_Code='{1}' and a.Class='{2}'  and a.Class=c.Class and a.BookId=c.BookId    
and b.BookName='{3}' and a.Acadmic_Year=b.Acadmic_Year and a.Acadmic_Year=c.Acadmic_Year  and a.Class=b.Class and a.BookId=b.BookId", HttpContext.Current.Session["Year"], BankId, BatchCode, Sub);

        }

        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);
        return strResult;
    }

    [WebMethod]
    public static string GetTeacherList(string batch, string std, string div)
    {
        string strResult = string.Empty;
        string qry = string.Empty;
        System.Data.DataTable dtTeacher = new System.Data.DataTable();
        OperationClass operation = new OperationClass();

        qry = string.Format(@"select distinct a.Teacher_code,a.Teacher_name from tblTeacherMaster a,tblclassmaster b 
where 
acadmic_year={0} and a.Teacher_code=b.teacher_code and b.batchcode='{1}' and class_name='{2}' and b.division='{3}'", Convert.ToInt32(HttpContext.Current.Session["Year"]), batch, std, div);
        dtTeacher = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dtTeacher);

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
            selectStatement = string.Format(@"select distinct BookName 'Title' from tblstudentbookmaster where acadmic_year={0}   and class='{2}'",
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
    public static string GetTopicName3(string batch, string standard, Int32 id)
    {

        string b = "";

        OperationClass operation = new OperationClass();
        try
        {
            string a = string.Format(@"select ModuleId, ModuleName from tblstudentmodulemaster where acadmic_year='{0}' and batch_code='{1}' and class='{2}' and BookId={3}", Convert.ToInt32(HttpContext.Current.Session["Year"]), batch, standard, id);
            DataTable dt = operation.GetTable4Command(a);
            b = operation.ConvertDataTableTojSonString(dt);

        }
        catch (Exception ex)
        {


        }
        return b;
    }      

    [WebMethod]
    public static List<BusinessEntities> updatenotes5(int id2)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();
        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
        {
            operation.AcadmicYear();
        }
        try
        {
            string sql = string.Format(@"select * from notesentry where acadmic_year={0} and id={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), id2);
            DataTable dta = operation.GetTable4Command(sql);
            if (dta.Rows.Count > 0)
            {
                foreach (DataRow row in dta.Rows)
                {
                    BusinessEntities bus = new BusinessEntities();
                    bus.AM = row["date"] != DBNull.Value ? Convert.ToDateTime(row["date"]).ToString("dd/MM/yyyy") : "";
                    bus.N = row["Batch_Code"].ToString();
                    bus.P = row["Class_ID"].ToString();
                    bus.Q = row["Division"].ToString();
                    bus.R = row["BookName"].ToString();
                    bus.L = row["topic"].ToString();
                    bus.K = row["notes"].ToString();
                    bus.M = row["imagepath"].ToString();
                    bus.ProjectName = row["pdf"].ToString();
                    bus.Sector_Name = row["Video"].ToString();
                    
                    string teacher = row["teachar_name"] != DBNull.Value ? row["teachar_name"].ToString() : "";
                    if (string.IsNullOrEmpty(teacher) || teacher.ToUpper() == "NULL")
                    {
                        // Fallback to tblclassmaster
                        string tQry = string.Format(@"select top 1 a.Teachar_name from tblTeacherMaster a inner join tblclassmaster b on a.Teacher_code=b.teachar_code where b.batchcode='{0}' and b.class_name='{1}' and b.division='{2}' and b.acadmic_year={3}", bus.N, bus.P, bus.Q, Convert.ToInt32(HttpContext.Current.Session["Year"]));
                        teacher = operation.ExecuteScalar4Command(tQry);
                    }
                    bus.Name = teacher ?? "";
                    ilist.Add(bus);

                }
            }

        }
        catch (Exception ex)
        {


        }
        return ilist;
    }

    [WebMethod]
    public static List<BusinessEntities> updatenotes554()
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();
        try
        {
            string sql = string.Format(@"select * from notesentry where acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"]));
            DataTable dta = operation.GetTable4Command(sql);
            if (dta.Rows.Count > 0)
            {
                foreach (DataRow row in dta.Rows)
                {
                    BusinessEntities bus = new BusinessEntities();
                    bus.StuAge = Convert.ToInt32(row["id"]);
                    bus.AadharNo = row["date"].ToString();
                    bus.AC = row["Batch_Code"].ToString();
                    bus.AC1 = row["Class_ID"].ToString();
                    bus.Acadmicyear = row["Division"].ToString();
                    bus.Access = row["BookName"].ToString();
                    bus.Confirm = row["topic"].ToString();
                    bus.EnqDate = row["notes"].ToString();
                    bus.Stdand = row["imagepath"].ToString();
                    bus.ParentName = row["pdf"].ToString();
                    bus.EnyStuName = row["Video"].ToString();
                    ilist.Add(bus);

                }
            }

        }
        catch (Exception ex)
        {


        }
        return ilist;
    }

    [WebMethod]
    public static string deletenotes(int id2)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();
        string sql = "";
        try
        {
            sql = operation.ExecuteScalar4Command(string.Format(@"delete from notesentry where acadmic_year={0} and id={1} select 100", Convert.ToInt32(HttpContext.Current.Session["Year"]), id2));

        }
        catch (Exception ex)
        {


        }
        return sql;
    }

    [WebMethod]
    public static List<BusinessEntities> getbookname2(string batch, string class2)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();
        try
        {
            string sql = string.Format(@"select BookId, BookName from tblstudentbookmaster where acadmic_year={0} and batch_code='{1}' and class='{2}'", Convert.ToInt32(HttpContext.Current.Session["Year"]), batch, class2);
            DataTable dta = new DataTable();
            dta = operation.GetTable4Command(sql);
            if (dta.Rows.Count > 0)
            {
                foreach (DataRow row in dta.Rows)
                {
                    BusinessEntities bus = new BusinessEntities();
                    bus.UID = Convert.ToInt32(row["BookId"]);
                    bus.N = Convert.ToString(row["BookName"].ToString() == "" ? "" : row["BookName"]);
                    ilist.Add(bus);
                }
            }

        }
        catch (Exception e)
        {

        }
        return ilist;


    }

    [WebMethod]
    public static List<BusinessEntities> existholydetail(string section, string class1, string div, string teacher, string semestertext, string topic, string sub)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();
        try
        {
            string sql = "";
            if (section == "0")
            {
                sql = string.Format(@"select ID, CONVERT(varchar,Date, 103) Date, SubjectName, Day, batchcode, semestertext, textassignment, topic from tbl_TeacherAssigment where textassignment is not null");

            }
            else if (section != "YYY" && class1 == "YYY" && div == "YYY" && teacher == "YYY" && topic == "YYY" && sub == "YYY")
            {
                sql = string.Format(@"select id, CONVERT(varchar,Date, 103) Date,class_id,division,teachar_name,semestertext,subject,topic,chapter_name,homeworkdesciption,link,filepath,filename,CONVERT(varchar,SUBMISSION_DATE, 103) SUBMISSION_DATE from tblhomeworkentry where acadmic_year={0} and batch_code='{1}'  order by Created_On desc", Convert.ToInt32(HttpContext.Current.Session["Year"]), section);
            }
            else if (section != "YYY" && class1 != "YYY" && div == "YYY" && teacher == "YYY" && topic == "YYY" && sub == "YYY")
            {
                sql = string.Format(@"select id, CONVERT(varchar,Date, 103) Date,class_id,division,teachar_name,semestertext,subject,topic,chapter_name,homeworkdesciption,link,filepath,filename,CONVERT(varchar,SUBMISSION_DATE, 103) SUBMISSION_DATE from tblhomeworkentry where acadmic_year={0} and batch_code='{1}' and class_id='{2}'  order by Created_On desc", Convert.ToInt32(HttpContext.Current.Session["Year"]), section, class1);
            }
            else if (section != "YYY" && class1 != "YYY" && div != "YYY" && teacher == "YYY" && topic == "YYY" && sub == "YYY")
            {
                sql = string.Format(@"select id, CONVERT(varchar,Date, 103) Date,class_id,division,teachar_name,semestertext,subject,topic,chapter_name,homeworkdesciption,link,filepath,filename,CONVERT(varchar,SUBMISSION_DATE, 103) SUBMISSION_DATE from tblhomeworkentry where acadmic_year={0} and batch_code='{1}' and class_id='{2}' and division='{3}'  order by Created_On desc", Convert.ToInt32(HttpContext.Current.Session["Year"]), section, class1, div);
            }
            else if (section != "YYY" && class1 != "YYY" && div != "YYY" && teacher != "YYY" && topic == "YYY" && sub == "YYY")
            {
                sql = string.Format(@"select id, CONVERT(varchar,Date, 103) Date,class_id,division,teachar_name,semestertext,subject,topic,chapter_name,homeworkdesciption,link,filepath,filename,CONVERT(varchar,SUBMISSION_DATE, 103) SUBMISSION_DATE from tblhomeworkentry where acadmic_year={0} and batch_code='{1}' and class_id='{2}' and division='{3}' and teachar_name='{4}'  order by Created_On desc", Convert.ToInt32(HttpContext.Current.Session["Year"]), section, class1, div, teacher);
            }
            //else if (section != "YYY" && class1 != "YYY" && div != "YYY" && teacher != "YYY"  && topic == "YYY" && sub == "YYY")
            //{
            //    sql = string.Format(@"select id, CONVERT(varchar,Date, 103) Date,class_id,division,teachar_name,semestertext,subject,topic,chapter_name,homeworkdesciption,link,filepath,filename,CONVERT(varchar,SUBMISSION_DATE, 103) SUBMISSION_DATE from tblhomeworkentry where acadmic_year={0} and batch_code='{1}' and class_id='{2}' and division='{3}' and teachar_name='{4}' and semestertext='{5}'  order by Created_On desc", Convert.ToInt32(HttpContext.Current.Session["Year"]), section, class1, div, teacher,semestertext);
            //}
            else if (section != "YYY" && class1 != "YYY" && div != "YYY" && teacher != "YYY" && topic == "YYY" && sub != "YYY")
            {
                sql = string.Format(@"select id, CONVERT(varchar,Date, 103) Date,class_id,division,teachar_name,semestertext,subject,topic,chapter_name,homeworkdesciption,link,filepath,filename,CONVERT(varchar,SUBMISSION_DATE, 103) SUBMISSION_DATE from tblhomeworkentry where acadmic_year={0} and batch_code='{1}' and class_id='{2}' and division='{3}' and teachar_name='{4}'  and subject='{6}'  order by Created_On desc", Convert.ToInt32(HttpContext.Current.Session["Year"]), section, class1, div, teacher, semestertext, sub);
            }
            else if (section != "YYY" && class1 != "YYY" && div != "YYY" && teacher != "YYY" && topic != "YYY" && sub != "YYY")
            {
                sql = string.Format(@"select id, CONVERT(varchar,Date, 103) Date,class_id,division,teachar_name,semestertext,subject,topic,chapter_name,homeworkdesciption,link,filepath,filename,imagepath,imagename,CONVERT(varchar,SUBMISSION_DATE, 103) SUBMISSION_DATE from tblhomeworkentry where acadmic_year={0} and batch_code='{1}' and class_id='{2}' and division='{3}' and teachar_name='{4}'  and topic='{6}' and subject='{7}'  order by Created_On desc", Convert.ToInt32(HttpContext.Current.Session["Year"]), section, class1, div, teacher, semestertext, topic, sub);
            }
            else
            {

                sql = string.Format(@"select id, CONVERT(varchar,Date, 103) Date,class_id,division,teachar_name,semestertext,subject,topic,chapter_name,homeworkdesciption,link,filepath,filename,imagepath,imagename,CONVERT(varchar,SUBMISSION_DATE, 103) SUBMISSION_DATE from tblhomeworkentry where acadmic_year={0}  order by Created_On desc", Convert.ToInt32(HttpContext.Current.Session["Year"]));
            }
            DataTable dt = operation.GetTable4Command(sql);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();
                    bussiness.Class = Convert.ToInt32(row["ID"]);
                    bussiness.BatchFor = Convert.ToString(row["Date"]);
                    bussiness.Access = Convert.ToString(row["class_id"]);
                    bussiness.ClassGroup = Convert.ToString(row["division"]);
                    bussiness.Name = Convert.ToString(row["teachar_name"]);
                    bussiness.MotherMail = Convert.ToString(row["semestertext"]);
                    bussiness.FatherMail = Convert.ToString(row["subject"]);
                    bussiness.SelfMail = Convert.ToString(row["topic"]);
                    bussiness.admissionstd = Convert.ToString(row["Chapter_Name"]);
                    bussiness.FilledDate = Convert.ToString(row["homeworkdesciption"]);
                    bussiness.Subject = Convert.ToString(row["SUBMISSION_DATE"]);
                    bussiness.EnyStuName = Convert.ToString(row["Link"]);
                    if (Convert.ToString(row["FileName"]).Contains(".pdf"))
                    {
                        bussiness.First_Sibling_Name = Convert.ToString(row["FileName"]);
                        bussiness.Imagepath = "-";
                    }
                    else
                    {
                        bussiness.First_Sibling_Name = "-";
                        bussiness.Imagepath = Convert.ToString(row["FileName"]);
                    }
                    bussiness.Imagepath = Convert.ToString(row["imagename"]);
                    ilist.Add(bussiness);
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

    [WebMethod]
    public static List<BusinessEntities> GetBatchcodemastercourse1(string ID)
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
                sql = string.Format(@"select distinct batch_code from tblhomeworkentry where acadmic_year={0}   order by batch_code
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

                business.BatchCode = Convert.ToString(dtstandard.Rows[i]["batch_code"]);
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
            /*string sql = string.Format(@"select distinct class_name, case when class_name='PLAY GROUP' then '1' when class_name='NURSERY' then '2'
when class_name='JUNIOR KG' then '3' when class_name='SENIOR KG' then '4' else class_id end class_id from tblclassmaster 
where acadmic_year={1} and batchcode='{0}'  order by class_id", BatchCode.Trim().ToUpper(), Convert.ToInt32(HttpContext.Current.Session["Year"]));*/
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
    public static List<BusinessEntities> updatenotes()
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();
        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            operation.AcadmicYear();
        try
        {
            #region
            //            string sql = string.Format(@"select id,date,Batch_Code,Class_ID,Division,BookName,topic,notes,
//case when IsMobileUpload=1 then ApiUrl+replace(imagepath collate database_default,'../','') else
//imagepath end imagepath,--imagepath,
//--pdf,
//case when IsMobileUpload=1 then ApiUrl+replace(pdf collate database_default,'../','') else
//pdf end pdf,
//Video,IsMobileUpload from notesentry as a
//left join tblcompanymaster as b  on acadmic_year=CompanyCode where acadmic_year={0} order by date desc", Convert.ToInt32(HttpContext.Current.Session["Year"]));

            //            DataTable dta = operation.GetTable4Command(sql);
            #endregion
            DataTable dta = new DataTable();
             using (SqlConnection moti = new SqlConnection(WebConfigurationManager.ConnectionStrings["SqlCon"].ToString()))
             {
                 moti.Open();
                List<BusinessEntities> sectionBatchList = OperationClass.CheckSectionBatchmaster(Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(HttpContext.Current.Session["UserID"]));
                List<string> batchCodes = sectionBatchList.Select(x => x.BatchCode).Where(code1 => !string.IsNullOrWhiteSpace(code1)).ToList();
                string BatchCodeList = string.Join(",", batchCodes);
                SqlCommand di_ = new SqlCommand("Arvind_GetNoteEntryData", moti);
                 di_.CommandType = CommandType.StoredProcedure;
                 di_.Parameters.AddWithValue("@acadmic_year", Convert.ToInt32(HttpContext.Current.Session["Year"]));
                di_.Parameters.AddWithValue("@BatchCodeList", BatchCodeList);
                SqlDataAdapter da = new SqlDataAdapter(di_);
                 da.Fill(dta);
                 moti.Close();
                 if (dta.Rows.Count > 0)
                 {
                     foreach (DataRow row in dta.Rows)
                     {
                         BusinessEntities bus = new BusinessEntities();
                         bus.StuAge = Convert.ToInt32(row["id"]);
                         bus.AadharNo = row["date"] != DBNull.Value ? Convert.ToDateTime(row["date"]).ToString("dd/MM/yyyy") : "";
                         bus.AC = row["Batch_Code"].ToString();
                         bus.AC1 = row["Class_ID"].ToString();
                         bus.Acadmicyear = row["Division"].ToString();
                         bus.Access = row["BookName"].ToString();
                         bus.Confirm = row["topic"].ToString();
                         bus.EnqDate = row["notes"].ToString();
                         bus.Stdand = row["imagepath"].ToString();
                         bus.ParentName = row["pdf"].ToString();
                         bus.EnyStuName = row["Video"].ToString();
                         bus.Imagepath = row["imagepath"].ToString();
                         bus.First_Sibling_Name = row["pdf"].ToString();
                         ilist.Add(bus);

                     }
                 }
             }

        }
        catch (Exception ex)
        {
        }
        return ilist;
    }
}