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

public partial class Entry_HomeWorkEntry : System.Web.UI.Page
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
    public static string getstudent1()
    {
        string strResult = string.Empty;
        DataTable dt = new DataTable();
        string qry = string.Empty;
        OperationClass operation = new OperationClass();

        qry = string.Format(@"select * from tblhomeworkentry where acadmic_year={0} order by Created_On desc

", HttpContext.Current.Session["year"]);
        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);

        return strResult;
    }


    [WebMethod]
    public static string deleteBranch1(string id)
    {
        string strResult = string.Empty;
        DataTable dt = new DataTable();
        string qry = string.Empty;
        OperationClass operation = new OperationClass();

        qry = string.Format(@"delete from tblhomeworkentry where id={0};", id);
        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);

        return strResult;
    }


    [WebMethod]
    public static string DeleteMssg(string ID)
    {
        OperationClass operation = new OperationClass();
        string strResult = "";
        string query = string.Format(@"if exists(Select * from tblhomeworkentry where id='{0}')
begin delete from tblhomeworkentry where id='{0}'
 Select 100
end else begin select -100 end
 ", ID);
        strResult = operation.ExecuteScalar4Command(query);
        return strResult;
    }


    [WebMethod]
    public static string EditBranch112(string Id)
    {
        string strResult = string.Empty;
        DataTable dt = new DataTable();
        string qry = string.Empty;
        OperationClass operation = new OperationClass();

        qry = string.Format(@"select * from tblhomeworkentry where acadmic_year={1} and id={0};", Id, HttpContext.Current.Session["year"]);
        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);

        return strResult;
    }
    [WebMethod]
    public static List<BusinessEntities> EditBranch2(string Id)
    {
        OperationClass operation = new OperationClass();
        string insertstatement = " ";

        List<BusinessEntities> ilist = new List<BusinessEntities>();
        string condition = "";
        try
        {

            if (Id != "2")
            {
                insertstatement = string.Format(@"select * from tblhomeworkentry where acadmic_year={1} and id={0};", Id, HttpContext.Current.Session["year"], condition);
            }



            else
            {
                insertstatement = string.Format(@"select id,date,[day] Day,Batch_Code,Class_ID,Division,homeworkdesciption,active
 from tblhomeworkentry where acadmic_year=7 and id=2", HttpContext.Current.Session["year"], condition);
            }



            DataTable datamission = operation.GetTable4Command(insertstatement);
            if (datamission.Rows.Count > 0)
            {


                foreach (DataRow dt in datamission.Rows)
                {
                    BusinessEntities business = new BusinessEntities();

                    business.Year = Convert.ToInt32(dt["id"]);
                    business.Date = Convert.ToString(dt["date"]);
                    business.DayStatus = Convert.ToString(dt["Day"]);
                    business.Status = Convert.ToString(dt["Batch_Code"]);
                    business.Subject = Convert.ToString(dt["subject"]);
                    business.GRNumber = Convert.ToString(dt["Class_ID"]);
                    business.Division = Convert.ToString(dt["Division"] == "NULL" ? "" : dt["Division"]);

                    business.GroupName = Convert.ToString(dt["homeworkdesciption"] == "NULL" ? "" : dt["homeworkdesciption"]);
                    business.RollNumber = Convert.ToInt32(dt["active"]);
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
    public static string InsertupdateMarkDetails(List<string> ilist)
    {

        string strResult = "";
        string date = "";
        DateTime datestart = new DateTime();
        DateTime newdate = new DateTime();
        DateTime newdate1 = new DateTime();
        OperationClass operationclass = new OperationClass();
        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            operationclass.AcadmicYear();
        string result = "";
        string conn = "";
      //  ilist[5] = DecoderReplacementFallback();
        ilist[5] = ilist[5].Replace("'","''");
        ilist[16] = ilist[16].Replace("'", "''");
        string viku = "";
        viku = "1";
        if (ilist[14] != "")
        {
            viku = "2";
        }
        if (ilist[16] != "")
        {
            viku = "3";
        }
        OperationClass Operation1 = new OperationClass();
        try
        {
            if (ilist[0] != "null" && ilist[0] != "" && ilist[0] != "dd/MM/yyyy" && ilist[0] != null)
            {
                newdate = DateTime.ParseExact(ilist[0], "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                ilist[0] = newdate.ToString("dd/MM/yyyy");
            }
            else
            {
                ilist[0] = null;
            }
            if (ilist[13] != "null" && ilist[13] != "" && ilist[13] != "dd/MM/yyyy" && ilist[13] != null)
            {
                newdate1 = DateTime.ParseExact(ilist[13], "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                ilist[13] = newdate1.ToString("MM/dd/yyyy");
            }
            else
            {
                ilist[13] = null;
            }
            if (ilist[6] == "1")
            {
                result = string.Format(@"if not exists(select id from tblhomeworkentry where date='{0}' and homeworkdesciption=N'{5}' and Batch_Code='{2}' 
and Class_ID='{3}' and Division='{4}' and  filepath='{15}' and filename='{16}' and  imagepath='{18}' and imagename='{19}')
 begin insert into tblhomeworkentry(date,Day,Batch_Code,Class_ID,Division,homeworkdesciption,Acadmic_Year,
 created_on,created_by,subject,Teachar_Name,semestertext,topic,chapter_name,submission_date,link,filepath,filename,category, imagepath, imagename)
 values('{0}' ,'{1}','{2}','{3}','{4}',N'{5}',{6},getdate(),{7},'{8}','{9}',N'{10}','{11}','{12}','{13}',N'{14}','{15}','{16}','{17}','{18}','{19}')
                    select @@identity end else select 0", ilist[0], ilist[1], ilist[2], ilist[3], ilist[4], ilist[5].Replace("'", "''").Trim(),
                          Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(HttpContext.Current.Session["Userid"]),
                          ilist[10], ilist[9], ilist[17], ilist[11], ilist[12], ilist[13], ilist[16], ilist[14], ilist[15], viku, ilist[18], ilist[19]);

                
            }
            else
            {
                // result = string.Format(@"update tblholidaylist set date='{0}',subject='{2}',todayday='{1}' where id={4} select -100", ilist[0], ilist[1], ilist[2], ilist[4],ilist[5]);

                result = string.Format(@"
if exists(select * from tblhomeworkentry where id='{8}' ) 
begin update tblhomeworkentry set Batch_Code='{2}' ,subject=N'{12}'
, Class_ID='{3}' , Division='{4}',Day='{1}',homeworkdesciption=N'{5}',modified_by='{10}',modified_on=getdate(),chapter_name='{13}',
submission_date='{14}',link='{15}',category='{16}',IsMobileUpload=0  where id='{8}' select -100 end else select -250", date, ilist[1], ilist[2], ilist[3], ilist[4],
     ilist[5].Replace("'", "''").Trim(), ilist[6], ilist[7], ilist[8], Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(HttpContext.Current.Session["Userid"]), ilist[9], ilist[10].Replace("'", "''").Trim(), ilist[12], ilist[13], ilist[16], viku);               
            }
            conn = Operation1.ExecuteScalar4Command(result);
            SendNotificationdata(ilist[2].Trim(), ilist[3].Trim(), ilist[4].Trim(), ilist[5].Replace("'", "''").Trim(), ilist[11].Trim());
            if(ilist[14].Trim() !="" || ilist[18].Trim() != "")
            {                
                SendEmaildata(ilist[2].Trim(), ilist[3].Trim(), ilist[4].Trim(), ilist[5].Replace("'", "''").Trim(), ilist[11].Trim(), ilist[14].Trim(), ilist[15].Trim(), ilist[18].Trim(), ilist[19].Trim());
            }
            
        }
        catch (Exception)
        {
        }
        return conn;
    }


    [WebMethod]
    public static string SendNotificationdata(string Section, string Standard, string Division,string description, string Subject)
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
            SqlCommand cmd = new SqlCommand("SkApi_SendHomeworkNotificationStudentdata", con);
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
                // Simulate a background task (replace with your actual logic)
                Task.Delay(5000).Wait(); // Example: delay for 5 seconds
                                         // You can perform any kind of background task here
                Console.WriteLine("Background task completed!");
                foreach (DataRow dtRow in Studentdt.Rows)
            {

                url = string.Format(@"https://notify.esuor.com/api/Notification/PostNotification?TokenID=51080B32-9FAF-4651-A7AC-AA1A76AC172B&ids={0}&Message={1}&Title={2}&key1=Homework&key2=Student&ProjectId=DEM",
                        Convert.ToString(dtRow["DeviceID"].ToString().Trim()), description, msg1);

                ServicePointManager.Expect100Continue = true;
                ServicePointManager.SecurityProtocol = (SecurityProtocolType)3072;
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Ssl3 | SecurityProtocolType.Ssl3 | SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;
                ServicePointManager.ServerCertificateValidationCallback = delegate { return true; };
                var client = new RestClient(url);
                var request = new RestRequest("", Method.Get);
                request.AddHeader("ClientID", "LvG0KJVGlRmf3YdKclpLa3VkYEzuqpUZ");
                request.AddHeader("clientSecret", "A5D3QwD3yRw4aFUI");
                var response = client.Execute(request);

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
    public static string SendEmaildata(string batchcode, string classname, string Division, string description, string Subject, string filepath, string filename, string imagpath, string imgname)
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
        if (Path != "" && Path != null && Path != "null" && Path != "NULL")
        {
            try
            {
                Task.Run(() =>
                {
                    // Simulate a background task (replace with your actual logic)
                    Task.Delay(5000).Wait(); // Example: delay for 5 seconds
                                             // You can perform any kind of background task here
                    Console.WriteLine("Background task completed!");

                    Int32 totalmailcount = 1;
                    for (int s = 0; s < dt.Rows.Count; s++)
                    {
                        try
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
                            mail.Attachments.Dispose();
                            SmtpServer.Dispose();
                        }
                        catch (Exception ex)
                        {
                            //Console.WriteLine(ex.Message +  Convert.ToString(dt.Rows[s]["email_id"]).Trim().ToLower()));
                            // Optionally break out of the loop if sending fails
                            continue;
                        }
                        totalmailcount++;
                    }
                    if (dt.Rows.Count == totalmailcount)
                    {
                        System.GC.Collect();
                        System.GC.WaitForPendingFinalizers();
                        if (File.Exists(Convert.ToString(Path)))
                        {
                            try
                            {
                                File.Delete((Convert.ToString(Path)));
                            }
                            catch (Exception jp)
                            {
                                Console.WriteLine(jp.Message);
                            }
                        }
                    }
                    //if (System.IO.File.Exists(Path))
                    //{
                    //    System.IO.File.Delete(Path);
                    //}
                });


            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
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
    public static string GetPageNo(string BankId, string BatchCode, string Sub, string Topic)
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
    public static string GetTeacherList(string batch,string std)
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
    public static string GetTeacherList1(string batch, string std)
    {
        string strResult = string.Empty;
        string qry = string.Empty;
        System.Data.DataTable dtTeacher = new System.Data.DataTable();
        OperationClass operation = new OperationClass();

        qry = string.Format(@"select distinct teachar_name from tblhomeworkentry where acadmic_year={0} and batch_code='{1}' and class_id='{2}' and teachar_name is not null", Convert.ToInt32(HttpContext.Current.Session["Year"]), batch, std);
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
    public static List<string> GetSubjectCodewithbatchidsemester1(string BankId, string BatchCode, string semester)
    {
        List<string> ilist = new List<string>();
        string selectStatement = "";
        OperationClass operation = new OperationClass();
        if (BankId == "JR.COLLEGE")
        {
            selectStatement = string.Format(@"select distinct subject from tblhomeworkentry where acadmic_year={0} and batch_code='{1}' and class_id='{2}' and teachar_name='{3}'",
               HttpContext.Current.Session["Year"], BankId, BatchCode,semester);

        }
        else
        {
            selectStatement = string.Format(@"select distinct subject from tblhomeworkentry where acadmic_year={0} and batch_code='{1}' and class_id='{2}' and teachar_name='{3}'",
                HttpContext.Current.Session["Year"], BankId, BatchCode,semester);
        }
        DataTable dt = operation.GetTable4Command(selectStatement);
        if (dt.Rows.Count > 0)
        {
            foreach (DataRow row in dt.Rows)
            {
                ilist.Add(row["subject"].ToString());
            }
        }

        return ilist;
    }




    [WebMethod]
    public static List<BusinessEntities> existholydetail1(string ID)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();
        try
        {
            string sql = "";


            sql = string.Format(@"select id,day,batch_code, CONVERT(varchar,Date, 103) Date,class_id,division,teachar_name,semestertext,subject,topic,chapter_name,homeworkdesciption,link,filepath,filename,CONVERT(varchar,SUBMISSION_DATE, 103) SUBMISSION_DATE from tblhomeworkentry  where  ID='{0}'", ID);

            DataTable dt = operation.GetTable4Command(sql);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();
                    bussiness.Class = Convert.ToInt32(row["ID"]);
                    bussiness.BatchFor = Convert.ToString(row["Date"]);
                    bussiness.BankName = Convert.ToString(row["batch_code"]);
                    bussiness.Datenew = Convert.ToString(row["day"]);
                    bussiness.Access = Convert.ToString(row["class_id"]);
                    bussiness.ClassGroup = Convert.ToString(row["division"]);
                    bussiness.Name = Convert.ToString(row["teachar_name"]);
                    bussiness.MotherMail = Convert.ToString(row["semestertext"]);
                    bussiness.FatherMail = Convert.ToString(row["subject"]);
                    bussiness.SelfMail = Convert.ToString(row["topic"]);
                    bussiness.admissionstd = Convert.ToString(row["Chapter_Name"]);
                    bussiness.FilledDate = Convert.ToString(row["homeworkdesciption"]);
                    bussiness.Subject = Convert.ToString(row["SUBMISSION_DATE"]);
                    bussiness.LeaveReason = Convert.ToString(row["Link"]);
                  //  bussiness.First_Sibling_Name = Convert.ToString(row["FileName"]);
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
    public static List<BusinessEntities> existholydetail(string section, string class1, string div, string teacher, string semestertext, string topic, string sub)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();
        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            operation.AcadmicYear();
        try
        {
            string sql = "";
            if (section == "0")
            {
                sql = string.Format(@"select ID,CONVERT(varchar,Date, 103) Date, SubjectName, Day, batchcode, semestertext, textassignment, topic from tbl_TeacherAssigment where textassignment is not null");

            }
            else if (section != "YYY" && class1 == "YYY" && div == "YYY" && teacher == "YYY"  && topic == "YYY" && sub == "YYY")
            {
                sql = string.Format(@"select id, IsMobileUpload,case when IsMobileUpload=1 then ApiUrl+replace(FilePath,'../','') else
FilePath end FilePath,case when IsMobileUpload=1 then ApiUrl+replace(imagepath collate database_default,'../','') else
imagename end imagename, CONVERT(varchar,Date, 103) Date,class_id,division,teachar_name,semestertext,subject,topic,chapter_name,homeworkdesciption,link,filename,CONVERT(varchar,SUBMISSION_DATE, 103) SUBMISSION_DATE 
from  tblhomeworkentry as a
left join tblcompanymaster as b  on acadmic_year=CompanyCode where acadmic_year={0} and batch_code='{1}'  order by a.Created_On desc", Convert.ToInt32(HttpContext.Current.Session["Year"]), section);
            }
            else if (section != "YYY" && class1 != "YYY" &&  div.ToUpper() == "SELECT"  && teacher == "YYY" && topic == "YYY" && sub == "YYY")
            {
                sql = string.Format(@"select id, IsMobileUpload,case when IsMobileUpload=1 then ApiUrl+replace(FilePath,'../','') else
FilePath end FilePath,case when IsMobileUpload=1 then ApiUrl+replace(imagepath collate database_default,'../','') else
imagename end imagename, CONVERT(varchar,Date, 103) Date,class_id,division,teachar_name,semestertext,subject,topic,chapter_name,homeworkdesciption,link,filename,CONVERT(varchar,SUBMISSION_DATE, 103) SUBMISSION_DATE from 
 tblhomeworkentry as a
left join tblcompanymaster as b  on acadmic_year=CompanyCode where acadmic_year={0} and batch_code='{1}' and class_id='{2}'  order by a.Created_On desc", Convert.ToInt32(HttpContext.Current.Session["Year"]), section, class1);
            }
            else if (section != "YYY" && class1 != "YYY" && div.ToUpper() != "SELECT" && teacher == "YYY" && topic == "YYY" && sub == "YYY")
            {
                sql = string.Format(@"select id, IsMobileUpload,case when IsMobileUpload=1 then ApiUrl+replace(FilePath,'../','') else
FilePath end FilePath,case when IsMobileUpload=1 then ApiUrl+replace(imagepath collate database_default,'../','') else
imagename end imagename, CONVERT(varchar,Date, 103) Date,class_id,division,teachar_name,semestertext,subject,topic,chapter_name,homeworkdesciption,link,filename,CONVERT(varchar,SUBMISSION_DATE, 103) SUBMISSION_DATE
from  tblhomeworkentry as a
left join tblcompanymaster as b  on acadmic_year=CompanyCode where acadmic_year={0} and batch_code='{1}' and class_id='{2}' and division='{3}'  order by a.Created_On desc", Convert.ToInt32(HttpContext.Current.Session["Year"]), section, class1, div);
            }
            else if (section != "YYY" && class1 != "YYY" && div.ToUpper() != "SELECT" && teacher != "YYY" && topic == "YYY" && sub == "YYY")
            {
                sql = string.Format(@"select id, IsMobileUpload,case when IsMobileUpload=1 then ApiUrl+replace(FilePath,'../','') else
FilePath end FilePath,case when IsMobileUpload=1 then ApiUrl+replace(imagepath collate database_default,'../','') else
imagename end imagename, CONVERT(varchar,Date, 103) Date,class_id,division,teachar_name,semestertext,subject,topic,chapter_name,homeworkdesciption,link,filename,CONVERT(varchar,SUBMISSION_DATE, 103) SUBMISSION_DATE 
from  tblhomeworkentry as a
left join tblcompanymaster as b  on acadmic_year=CompanyCode where acadmic_year={0} and batch_code='{1}' and class_id='{2}' and division='{3}' and teachar_name='{4}'  order by a.Created_On desc", Convert.ToInt32(HttpContext.Current.Session["Year"]), section, class1, div, teacher);
            }
            else if (section != "YYY" && class1 != "YYY" && div.ToUpper() != "SELECT" && teacher != "YYY" && topic == "YYY" && sub != "YYY")
            {
                sql = string.Format(@"select id, IsMobileUpload,case when IsMobileUpload=1 then ApiUrl+replace(FilePath,'../','') else
FilePath end FilePath,case when IsMobileUpload=1 then ApiUrl+replace(imagepath collate database_default,'../','') else
imagename end imagename, CONVERT(varchar,Date, 103) Date,class_id,division,teachar_name,semestertext,subject,topic,chapter_name,homeworkdesciption,link,filename,CONVERT(varchar,SUBMISSION_DATE, 103) SUBMISSION_DATE 
from  tblhomeworkentry as a
left join tblcompanymaster as b  on acadmic_year=CompanyCode where acadmic_year={0} and batch_code='{1}' and class_id='{2}' and division='{3}' and teachar_name='{4}'  and subject='{6}'  order by a.Created_On desc", Convert.ToInt32(HttpContext.Current.Session["Year"]), section, class1, div, teacher, semestertext, sub);
            }
            else if (section != "YYY" && class1 != "YYY" && div.ToUpper() != "SELECT" && teacher != "YYY" && topic != "YYY" && sub != "YYY")
            {
               // sql = string.Format(@"select id, CONVERT(varchar,Date, 103) Date,class_id,division,teachar_name,semestertext,subject,topic,chapter_name,homeworkdesciption,link,filepath,filename,imagepath,imagename,CONVERT(varchar,SUBMISSION_DATE, 103) SUBMISSION_DATE from tblhomeworkentry where acadmic_year={0} and batch_code='{1}' and class_id='{2}' and division='{3}' and teachar_name='{4}'  and topic='{6}' and subject='{7}'  order by Created_On desc", Convert.ToInt32(HttpContext.Current.Session["Year"]), section, class1, div, teacher, semestertext, topic, sub);
                sql = string.Format(@"select id,IsMobileUpload,
CONVERT(varchar,Date, 103) Date,class_id,division,teachar_name,semestertext,
subject,topic,chapter_name,homeworkdesciption,link,filepath,case when IsMobileUpload=1 then ApiUrl+replace(FilePath,'../','') else
FilePath end FilePath,filename,
imagepath,--imagename
case when IsMobileUpload=1 then ApiUrl+replace(imagepath collate database_default,'../','') else
imagename end imagename,
CONVERT(varchar,SUBMISSION_DATE, 103) SUBMISSION_DATE
from tblhomeworkentry as a
left join tblcompanymaster as b  on acadmic_year=CompanyCode
where acadmic_year={0} and batch_code='{1}' and class_id='{2}' and division='{3}' and teachar_name='{4}'  and topic='{6}' and subject='{7}'  order by a.Created_On desc", Convert.ToInt32(HttpContext.Current.Session["Year"]), section, class1, div, teacher, semestertext, topic, sub);
            }
            else
            {

                //sql = string.Format(@"select id, CONVERT(varchar,Date, 103) Date,class_id,division,teachar_name,semestertext,subject,topic,chapter_name,homeworkdesciption,link,filepath,filename,imagepath,imagename,CONVERT(varchar,SUBMISSION_DATE, 103) SUBMISSION_DATE from tblhomeworkentry where acadmic_year={0}  order by Created_On desc", Convert.ToInt32(HttpContext.Current.Session["Year"]));
                sql = string.Format(@"select id,IsMobileUpload,
CONVERT(varchar,Date, 103) Date,class_id,division,teachar_name,semestertext,
subject,topic,chapter_name,homeworkdesciption,link,filepath,case when IsMobileUpload=1 then ApiUrl+replace(FilePath,'../','') else
FilePath end FilePath,filename,
imagepath,--imagename
case when IsMobileUpload=1 then ApiUrl+replace(imagepath collate database_default,'../','') else
imagename end imagename,
CONVERT(varchar,SUBMISSION_DATE, 103) SUBMISSION_DATE
from tblhomeworkentry as a
left join tblcompanymaster as b  on acadmic_year=CompanyCode
where acadmic_year={0}  order by a.Created_On desc", Convert.ToInt32(HttpContext.Current.Session["Year"]));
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
                    bussiness.LeaveReason = Convert.ToString(row["Link"]);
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
    [webmethod]
    public static List<BusinessEntities> gethomework()
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();
         if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            operation.AcadmicYear();
        try
        {                           
             DataTable dt = new DataTable();
             using (SqlConnection moti = new SqlConnection(WebConfigurationManager.ConnectionStrings["SqlCon"].ToString()))
             {
                 moti.Open();
                 SqlCommand di_ = new SqlCommand("Arvind_GetHomeworkData", moti);
                 di_.CommandType = CommandType.StoredProcedure;
                 di_.Parameters.AddWithValue("@acadmic_year", Convert.ToInt32(HttpContext.Current.Session["Year"]));
                 SqlDataAdapter da = new SqlDataAdapter(di_);
                 da.Fill(dt);
                 moti.Close();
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
                         bussiness.LeaveReason = Convert.ToString(row["Link"]);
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
            #region
            //            string sql = string.Format(@"select distinct class_name, case when class_name='PLAY GROUP' then '1' when class_name='NURSERY' then '2'
//when class_name='JUNIOR KG' then '3' when class_name='SENIOR KG' then '4' else class_id end class_id from tblclassmaster 
//where acadmic_year={1} and batchcode='{0}'  order by class_id", BatchCode.Trim().ToUpper(), Convert.ToInt32(HttpContext.Current.Session["Year"]));
//            DataTable dtstandard = operation.GetTable4Command(sql);
            //for (int i = 0; i < dtstandard.Rows.Count; i++)
            //{
            //    BusinessEntities business = new BusinessEntities();
            //    business.ClassFor = Convert.ToString(dtstandard.Rows[i]["class_name"]);
            //    ilist.Add(business);
            //}
            #endregion
            string sql = string.Format(@"select Batch_for as 'class_name' from tblBatchmaster where upper(BatchCode) = '{0}' and acadmic_year={1}   order by 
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
    public static List<BusinessEntities> GetStandard1(string BatchCode)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();
        try
        {
            string sql = string.Format("select distinct class_id from tblhomeworkentry where  acadmic_year={1} and batch_code='{0}'", BatchCode.Trim().ToUpper(), Convert.ToInt32(HttpContext.Current.Session["Year"]));
            DataTable dtstandard = operation.GetTable4Command(sql);
            for (int i = 0; i < dtstandard.Rows.Count; i++)
            {
                BusinessEntities business = new BusinessEntities();
                business.ClassFor = Convert.ToString(dtstandard.Rows[i]["class_id"]);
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
}