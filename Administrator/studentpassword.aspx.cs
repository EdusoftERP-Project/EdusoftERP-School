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
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Net;
using System.Net.Mail;

public partial class Document_studentpassword : System.Web.UI.Page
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

            string New_UserName_forDisplay = myCookie["New_UserName_forDisplay"].ToString();
            string version = myCookie["version"].ToString();

            HttpContext.Current.Session["New_UserName_forDisplay"] = New_UserName_forDisplay;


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
            HttpContext.Current.Session["version"] = version;
        }

    }
    [WebMethod]
    public static List<BusinessEntities> GETDETAILS(string batch, string ClassID, string division, string student)
    {
        OperationClass op = new OperationClass();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        DataTable dt = new DataTable();
        string insert = "", condition = "";
        try
        {
            if (batch != "Select" && batch != "0")
            {
                if (batch.ToLower() != "yyy")
                {
                    condition = " and a.batch_code = '" + batch + "'";
                }
            }
            if (ClassID != "" && ClassID != "0")
            {
                condition += " and a.class_name=ltrim(rtrim('" + ClassID + "'))";
            }
            if (division != "" && division != "0" && division != "null" && division != "Select")
            {
                condition += " and lower(a.division)='" + division + "'";
            }
            if (student.ToLower() != "yyy" && student != "0" && student != "null")
            {

                condition += " and d.student_code='" + student + "'";

            }
            insert = string.Format(@"select Applicant_type,a.Roll_Number,upper(a.name)+' '+upper(a.father_name)+' '+upper(a.surname)as Name,a.class_name +'/'+a.Division 'class',d.logincode
,Self_Moblie_Number,Father_Mobile_number,Mother_Mobile_Number,lower(Email_Address) as Email
from tbladmissionfeemaster a,tblclassmaster c,tblstudentmaster d
where a.Batch_code=c.BatchCode 
and a.class_name=c.class_name and isnull(iscancelled,0)=0 and a.division=c.division {0}  
and a.Applicant_type=convert(varchar,student_code) and a.acadmic_year={1} and a.acadmic_year=c.acadmic_year 
group by a.Class_name,Applicant_type,a.Surname,a.Name,a.Father_Name,a.Division,a.Roll_Number
,d.logincode,c.Roman_Keyword,d.Father_Mobile_number,d.Mother_Mobile_Number,d.Self_Moblie_Number,Email_Address
order by a.Roll_Number, a.Name,a.Class_name,Applicant_type,a.Surname,a.Father_Name,a.Division
,d.logincode,c.Roman_Keyword", condition, Convert.ToInt32(HttpContext.Current.Session["Year"]));
            dt = op.GetTable4Command(insert);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    BusinessEntities bs = new BusinessEntities();
                    bs.Name = Convert.ToString(dr["Name"]);
                    bs.strClass = Convert.ToString(dr["Class"]);
                    bs.RollNumber = Convert.ToInt32(dr["Roll_Number"]);
                    // bs.Division = Convert.ToString(dr["Division"]).ToUpper() == "NULL" ? "" : Convert.ToString(dr["Division"]).ToUpper();
                    bs.StudentCode = Convert.ToString(dr["Applicant_type"]).ToUpper();
                    bs.Code = Convert.ToString(dr["logincode"]);
                    bs.Password = Convert.ToString(dr["logincode"]);
                    bs.SelfMobile = Convert.ToString(dr["Self_Moblie_Number"] == DBNull.Value ? "0" : dr["Self_Moblie_Number"]);
                    bs.FatherMobile = Convert.ToString(dr["Father_Mobile_number"] == DBNull.Value ? "0" : dr["Father_Mobile_number"]);
                    bs.MotherMobile = Convert.ToString(dr["Mother_Mobile_Number"] == DBNull.Value ? "0" : dr["Mother_Mobile_Number"]);
                    bs.Email = Convert.ToString(dr["Email"] == " " ? "-" : dr["Email"] == null ? "-" : dr["Email"]);
                    ilist.Add(bs);
                }
            }


            string insert1 = string.Format(@"select
a.class_name +'/'+a.Division 'Standard/ Division',a.Roll_Number 'Roll No',upper(a.name)+' '+upper(a.father_name)+' '+upper(a.surname)as 'Student Name',
Applicant_type as 'User ID',d.logincode 'Password',Self_Moblie_Number 'Mobile No' ,lower(Email_Address) as 'Email'

from tbladmissionfeemaster a,tblclassmaster c,tblstudentmaster d
where a.Batch_code=c.BatchCode 
and a.class_name=c.class_name and isnull(iscancelled,0)=0 and a.division=c.division {0}  
and a.Applicant_type=convert(varchar,student_code) and a.acadmic_year={1} and a.acadmic_year=c.acadmic_year 
group by a.Class_name,Applicant_type,a.Surname,a.Name,a.Father_Name,a.Division,a.Roll_Number
,d.logincode,c.Roman_Keyword,d.Father_Mobile_number,d.Mother_Mobile_Number,d.Self_Moblie_Number,Email_Address
order by a.Roll_Number, a.Name,a.Class_name,Applicant_type,a.Surname,a.Father_Name,a.Division
,d.logincode,c.Roman_Keyword", condition, Convert.ToInt32(HttpContext.Current.Session["Year"]));
            DataTable dt1 = op.GetTable4Command(insert1);


            HttpContext.Current.Session["studentpassword"] = dt1;

        }
        catch (Exception ex)
        {
        }

        return ilist;
    }

    [WebMethod]
    public static string UpdatePassword(string studentCode, string newPassword)
    {
        Encryption encryption = new Encryption();
        OperationClass opration = new OperationClass();

        try
        {
            // ✅ Trim spaces from new password
            newPassword = newPassword.Trim();

            string currentPassword;

            // ✅ Get current password from tblStudentMaster
            DataTable dtStudent = opration.GetTable4Command(string.Format(@"
            SELECT logincode  
            FROM tblStudentMaster
            WHERE student_code = '{0}'",
                studentCode, Convert.ToInt32(HttpContext.Current.Session["Year"])));

            if (dtStudent.Rows.Count > 0)
            {
                currentPassword = dtStudent.Rows[0]["logincode"].ToString().Trim(); // also trim current password

                // ✅ Check if NEW password is same as OLD
                if (currentPassword == newPassword)
                {
                    return "NEW_PASSWORD_SAME_AS_OLD"; // ❌ Don't allow reuse
                }

                // ✅ Update only tblStudentMaster
                int ret = Convert.ToInt32(opration.ExecuteScalar4Command(string.Format(@"
                IF EXISTS(SELECT student_code FROM tblStudentMaster 
                          WHERE student_code='{0}')
                BEGIN
                    UPDATE tblStudentMaster 
                    SET logincode='{2}', Modified_On=GETDATE(), Modified_By='{3}'
                    WHERE student_code='{0}'
                    SELECT 100
                END
                ELSE SELECT 50
            ", studentCode,
                   Convert.ToInt32(HttpContext.Current.Session["Year"]),
                   newPassword, // ✅ already trimmed
                   Convert.ToInt32(HttpContext.Current.Session["UserID"]))));

                if (ret == 100)
                    return "OK";
                else
                    return "FAIL";
            }
            else
            {
                return "USER_NOT_FOUND"; // ❌ No student found
            }
        }
        catch (Exception ex)
        {
            return "ERROR: " + ex.Message;
        }
    }



    [WebMethod]
    public static string sendmsg(string batch, string ClassID, string division, string student, string phn)
    {
        OperationClass op = new OperationClass();
        string SMSUSER = op.ExecuteScalar4Command(string.Format(@"select SMSUSER from forsms where SMSUSER='mishra'"));//"signumitechnology123@gmail.com";// use sender’s email id here..

        string SMSPWD = op.ExecuteScalar4Command(string.Format(@"select SMSPWD from forsms where SMSPWD='123456'")); //"signum123"; // sender password here…

        string username = op.ExecuteScalar4Command(string.Format(@"select SMSID from forsms where SMSID='IRISNL'"));
        string str = string.Empty;
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        DataTable dt = new DataTable();
        string insert = "", condition = "";
        try
        {
            string[] phno = phn.Split(',');

            if (batch != "Select" && batch != "0")
            {
                if (batch.ToLower() != "yyy")
                {
                    condition = " and a.batch_code = '" + batch + "'";
                }
            }
            if (ClassID != "" && ClassID != "0")
            {
                condition += " and a.class_name=ltrim(rtrim('" + ClassID + "'))";
            }
            if (division != "" && division != "0" && division != "null" && division != "Select")
            {
                condition += " and lower(a.division)='" + division + "'";
            }
            if (student.ToLower() != "yyy" && student != "0" && student != "null")
            {

                condition += " and d.student_code='" + student + "'";

            }


            for (int i = 0; i < phno.Length; i++)
            {
                //                insert = string.Format(@"select student_code,logincode from tblstudentmaster where Father_Mobile_number={0} or 
                //Mother_Mobile_Number={0} or Self_Moblie_Number={0}", phno[i], student);
                insert = string.Format(@"select distinct  student_code,logincode,Self_Moblie_Number
 from tblstudentmaster a,tbladmissionfeemaster b where  
 b.Applicant_type=CONVERT(varchar,a.student_code) and  rtrim(ltrim(lower(applicant_type))) !='new'
  and isnull(iscancelled,0)=0 and Self_Moblie_Number={0}", phno[i], student);

                dt = op.GetTable4Command(insert);
                if (dt.Rows.Count > 0)
                {
                    foreach (DataRow dr in dt.Rows)
                    {
                        //string url = string.Format(@"http://mainadmin.dove-sms.com/sendsms.jsp?user=" + username + "&password=" + password + "&mobiles={0}&sms={1}&senderid=" + userid + "", txtContactNo.Text, txtmessage.Text);
                        string msg1 = "Dear Student Your Login Details Are: Your ID:" + Convert.ToString(dr["student_code"]).ToUpper() + " and Your Password:" + Convert.ToString(dr["logincode"]) + " .";
                        //msg1 = Regex.Replace(msg1, @"\r\n", @"%0A");
                        string msg2 = Convert.ToString(dr["Self_Moblie_Number"] == DBNull.Value ? "0" : dr["Self_Moblie_Number"] == "0" ? "0" : dr["Self_Moblie_Number"]);
                        // string msg2 = "9699016611";
                        msg2 = Regex.Replace(msg2, @"\r\n", @"%0A");
                        msg2 = Regex.Replace(msg2, @" ", @"");

                        //string url = string.Format(@"http://login.businesslead.co.in:/sendSMS?username=signumit&message=" + msg1 + "&sendername=" + SMSUSER + "&smstype=TRANS&numbers=" + msg2 + "&apikey=f59a7478-c64e-4c16-b00e-8f156db38d39");

                        //Commented NK
                        //string url = string.Format(@"http://mobicomm.dove-sms.com/mobicomm//submitsms.jsp?user=Shyampat&key=961866f5a9XX&mobile={0}&message={1}&senderid=GPMAND&accusage=1", msg1, msg2);

                        //Code NK
                        string url = string.Format(@"http://mobicomm.dove-sms.com/mobicomm//submitsms.jsp?user=Mishra&key=ed989ac038XX&mobile={1}&message={0}&senderid=IRISNL&accusage=1", msg1, msg2);



                        //System.Diagnostics.Process.Start(url);
                        WebRequest req = null;
                        WebResponse res = null;
                        req = WebRequest.Create(url);
                        res = req.GetResponse();
                        str = "1";
                    }
                }
            }



            // HttpContext.Current.Session["studentpassword"] = dt;

        }
        catch (Exception ex)
        {
            str = "0";
        }

        return str;
    }
    #region tryed for mail
    [webmethod]
    public static string sendEmail(string mail)
    {
        string abc = "";
        try
        {

            string senderID = "contact.edusofterp@gmail.com";// use sender’s email id here..                        
            string senderPassword = "signum123";  // sender password here…
            int smtpPort = 587;
            var smtpHost = "smtp.gmail.com";
            string to = mail;
            string subj = "Testing";
            string body = "Testing";
            SmtpClient smtp = new SmtpClient
            {
                Host = smtpHost,
                Port = smtpPort,
                EnableSsl = true,
                DeliveryMethod = SmtpDeliveryMethod.Network,
                UseDefaultCredentials = false,
                Credentials = new System.Net.NetworkCredential(senderID, senderPassword),
                Timeout = 30000,

            };
            System.Net.Mail.MailMessage message = new System.Net.Mail.MailMessage(senderID, to, subj, body);//add ur receiver id                       
            //MailAddress bcc = new MailAddress(Convert.ToString(moti["Bcc"]).Trim());
            //message.Bcc.Add(bcc);
            smtp.Send(message);
            //MessageBox.Show("Mail Sended Sucessfully");   

        }
        catch (Exception ex)
        {
        }
        return abc;

    }
    #endregion

    [WebMethod]
    public static string viewfile()
    {

        try
        {
            Document_studentpassword vl = new Document_studentpassword();
            DataTable data1 = (DataTable)HttpContext.Current.Session["studentpassword"];
            vl.studentpassword(data1, "studentpassword", "Password List", 0);

        }
        catch (Exception ex)
        {
            throw;
        }
        return "success";
    }
    public void studentpassword(DataTable dt, string FileName, string HearderName, Int32 MinusColumn)
    {
        try
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            sb.Append("<font style='font-size:11.0pt; font-family:Calibri;'>");
            sb.Append("<BR><BR><BR>");
            decimal Tuitionfee = 0, Computerfee = 0, Termii = 0, Examfee = 0;
            Int32 columncount = dt.Columns.Count - MinusColumn;
            sb.Append("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:11.0pt; font-family:Calibri; background:white;'> <TR>");
            if (dt.Rows.Count <= 65536)
            {
                sb.Append("<TD colspan='7'>");
                OperationClass operation = new OperationClass();
                string SchoolName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");
                sb.Append("<div align='center' style='width:1000px;color:blue;'><font size='4px'>" + SchoolName + "</font></div>");
                sb.Append("<div align='center' style='width:1000px;color:red;'><font size='3px'>" + HearderName + "-" + DateTime.Today.ToString("MM/dd/yyyy") + "</font></div>");

                sb.Append("</td></TR><TR>");
                sb.Append("<Td align='center'>Sr No</Td>");
                for (Int32 z = 0; z < columncount; z++)
                {
                    sb.Append("<Td align='center'>");
                    sb.Append("<B>");
                    sb.Append(dt.Columns[z].ColumnName);
                    sb.Append("</B>");
                    sb.Append("</Td>");
                }
                sb.Append("</TR>");
                //Get DataTable Column's Row 
                var count = 1;
                foreach (DataRow row in dt.Rows)
                {
                    sb.Append("<TR>");
                    sb.Append("<Td align='left'>" + count + "</td>");
                    count++;
                    for (int i = 0; i <= columncount - 1; i++)
                    {
                        if (i == 0 || i == 3 || i == 4)
                            sb.Append("<Td align='center'>");
                        else if (i == 1 || i == 6 || i == 9 || i == 2)
                            sb.Append("<Td align='left'>");
                        else
                            sb.Append("<Td align='left'>");

                        sb.Append(row[i].ToString() == "" ? "-" : row[i].ToString());
                        sb.Append("</Td>");



                    }
                    sb.Append("</TR>");
                }
            }

            sb.Append("<TR>");
            sb.Append("</TR>");
            sb.Append("</Table>");
            sb.Append("</font>");

            if (!Directory.Exists(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"])))
                Directory.CreateDirectory(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]));

            FileInfo ff = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]) + "/" + FileName + ".xls");
            FileInfo ff1 = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/") + FileName + ".html");
            if (ff.Exists)
                ff.Delete();
            if (ff1.Exists)
                ff1.Delete();

            StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + FileName + ".html", false);
            StreamWriter sw1 = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]) + "/" + FileName + ".html", false);
            sw.WriteLine(sb);
            sw.Close();

            sw1.WriteLine(sb);
            sw1.Close();
            sb = null;
        }
        catch (Exception ex)
        {

        }
    }
    [WebMethod]
    public static Int32 SendMail(string StudentEmailID)
    {
        DataTable sanketkanagal = (DataTable)HttpContext.Current.Session["studentpassword"];
        int returnStr = -1;

        OperationClass Aru = new OperationClass();
        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            Aru.AcadmicYear();
        try
        {
            String[] moti_code = StudentEmailID.Split(',');

            foreach (string babu in moti_code)
            {
                foreach (DataRow moti in sanketkanagal.Rows)
                {
                    if (babu.Trim() == Convert.ToString(moti["Email"].ToString().Trim()))
                    {
                        string[] AruName = { "@Userid", "@Password" };
                        object[] AruValue = { Convert.ToString(moti["User ID"]), Convert.ToString(moti["Password"]) };
                        DataTable dt = Aru.Arvind_Returndt("Arvind_SendedEmailContain", AruName, AruValue);
                        string senderID = Convert.ToString(dt.Rows[0]["SenderID"]);
                        string senderPassword = Convert.ToString(dt.Rows[0]["NetworkCredPassword"]);
                        int smtpPort = Convert.ToInt32(dt.Rows[0]["smtpPort"]);
                        var smtpHost = Convert.ToString(dt.Rows[0]["smtpHost"]);
                        string to = Convert.ToString(babu).Trim();
                        string subj = Convert.ToString(dt.Rows[0]["Subject"]);
                        string body = Convert.ToString(dt.Rows[0]["BobyMsg"]);
                        SmtpClient smtp = new SmtpClient
                        {
                            Host = smtpHost,
                            Port = smtpPort,
                            EnableSsl = true,
                            DeliveryMethod = SmtpDeliveryMethod.Network,
                            UseDefaultCredentials = false,
                            Credentials = new System.Net.NetworkCredential(senderID, senderPassword),
                            Timeout = 30000,

                        };
                        System.Net.Mail.MailMessage message = new System.Net.Mail.MailMessage(senderID, to, subj, body);
                        MailAddress bcc = new MailAddress(Convert.ToString(dt.Rows[0]["Bcc"]).Trim());
                        message.Bcc.Add(bcc);
                        smtp.Send(message);
                        returnStr = 143;
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }

        return returnStr;
    }
}