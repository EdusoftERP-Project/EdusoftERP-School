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
using System.Text;
using System.IO;
using System.Globalization;
using System.Net;
using System.Net.Mail;
using System.Reflection;
using PdfToImage;
using System.Diagnostics;
using System.Xml;
using System.Text.RegularExpressions;
using System.Data.Common;
using System.Data.SqlClient;
using System.Text;

public partial class OnlineAdmission_StudentVerificationInDetails : System.Web.UI.Page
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
        string firstname = Request.QueryString["stcode"];
        HttpContext.Current.Session["firstnamepp"] = firstname;

        if (!IsPostBack)
        {
            if (Request.QueryString["stcode"] != null)
            {
                if (ClientScript.IsStartupScriptRegistered("Ispostback") == false)
                    ClientScript.RegisterStartupScript(GetType(), "Ispostback", "javascript:Getindexdetails('" + Convert.ToString(Request.QueryString["stcode"]) + "');", true);
            }
        }


    }

         [WebMethod]
    public static List<BusinessEntities> Getsearchdetails()
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            string StudCode="";
            string selectstatment = "", condition = "";

            selectstatment = string.Format(@"SELECT b.studentuserid 'Code',
Upper(b.lastname)+' '+upper(b.firstName) as 'Name', convert(varchar(10), a.createdon, 103) createdon,
Upper(b.Fathername) as 'father Name', a.mobile, b.acadmic_year,
case  when b.Class='1' then 'I'
when b.Class='2' then 'II'
when b.Class='3' then 'III'
when b.Class='4' then 'IV'
when b.Class='5' then 'V'
when b.Class='6' then 'VI'
when b.Class='7' then 'VII'
when b.Class='8' then 'VIII'
when b.Class='9' then 'IX'
when b.Class='10' then 'X'
when b.Class='11' then 'XI- SCIENCE'
when b.Class='12' then 'XII- SCIENCE'
when b.Class='13' then 'PG'
when b.Class='14' then 'NURSERY'
when b.Class='15' then 'JR.KG'
when b.Class='16' then 'SR'
when b.Class='17' then 'XI- COMMERCE'
when b.Class='18' then 'XII-COMMERCE'
end class, 
''stream, b.gender, convert(varchar(10), b.dob, 103) dob,
Upper(b.perflat)+', '+upper(b.perstreet)+', '+Upper(b.perlocality)+', '+Upper(b.perarea)+', '+Upper(b.percity)
+' - '+Upper(b.percode) as 'permanant address',
Upper(b.curflat)+', '+upper(b.curstreet)+', '+Upper(b.curlocality)+', '+Upper(b.curarea)+', '+Upper(b.curcity)
+' - '+Upper(b.curcode) as 'native address', b.religion, b.caste, b.category, b.language, b.FatherEmailid studentemailid, b.aadharcard,
case when b.applicantphoto is null then '' when b.applicantphoto = '' then '' else 'Uploaded' end as applicantphoto,
case when b.birthcertificate is null then '' when b.birthcertificate = '' then '' else 'Uploaded' end as birthcertificate,
case when b.classcertificate is null then '' when b.classcertificate = '' then '' else 'Uploaded' end as marksheet,
case when b.Sphotoaadhar is null then '' when b.Sphotoaadhar = '' then '' else 'Uploaded' end as Sphotoaadhar,
case when b.familyimage is null then '' when b.familyimage = '' then '' else 'Uploaded' end as aadharcardfront,
case when b.fphotoaadhar is null then '' when b.Fphotoaadhar = '' then '' else 'Uploaded' end as fphotoaadhar,
case when b.mphotoaadhar is null then '' when b.mphotoaadhar = '' then '' else 'Uploaded' end as Mphotoaadhar,
--case when d.AddressPath is null then '' when d.AddressPath = '' then '' else 'Uploaded' end as MotherPhoto,
b.applicantphoto 'applicantphoto1',
b.birthcertificate 'birthcertificate1',
b.Sphotoaadhar 'Sphotoaadhar',
b.fphotoaadhar 'fphotoaadhar',
b.familyimage 'aadharcardfront1',
b.mphotoaadhar 'mphotoaadhar',
Upper(b.Mothername) as 'mother Name','' girlof,'' tehsil
FROM  tblstudentuser a,tbl_applicantdetails b
where  a.userid=b.studentuserid and a.userid={2}",
    condition, Convert.ToInt32(HttpContext.Current.Session["Year"]), HttpContext.Current.Session["firstnamepp"]);

            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                HttpContext.Current.Session["dt"] = dt;
                foreach (DataRow rows in dt.Rows)
                {
                   // string acp = opration.ExecuteScalar4Command(string.Format(@" select acadmicyear from tblcompanymaster  where CompanyCode={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
                    string acp = opration.ExecuteScalar4Command(string.Format(@" select max(acadmicyear)acadmicyear from tblcompanymaster ", Convert.ToInt32(HttpContext.Current.Session["Year"])));

                    BusinessEntities business = new BusinessEntities();
                    business.ReceiptNo = Convert.ToInt32(rows["Code"]);
                    business.MotherMail = Convert.ToString(rows["Name"]).ToUpper();
                    business.StudentCode = Convert.ToString(rows["createdon"]);
                    business.CollgCode = Convert.ToString(rows["father Name"]).ToUpper();
                    business.Author = Convert.ToString(rows["mobile"]);
                    business.Name = Convert.ToString(acp).Trim().ToUpper();
                    business.Date = Convert.ToString(rows["class"]).ToUpper();
                    //business.GRNumber = Convert.ToString(rows["GR"]);
                    business.Division = Convert.ToString(rows["stream"]).ToUpper();
                    business.Stream = Convert.ToString(rows["gender"]).ToUpper();
                    business.BankName = Convert.ToString(rows["dob"]);
                    business.FatherMail = Convert.ToString(rows["permanant address"]).ToUpper();
                    business.Mother_Email_Address = Convert.ToString(rows["native address"]).ToUpper();
                    business.Mother_Office_Address = Convert.ToString(rows["religion"]).ToUpper();
                    if (Convert.ToString(rows["caste"]).ToUpper()!="--SELECT--")
                    {
                        business.Mother_Qualification = Convert.ToString(rows["caste"]).ToUpper();
                    }
                    else
                    {
                        business.Mother_Qualification = "-";
                    }
                    if (Convert.ToString(rows["category"]).ToUpper()=="0")
                    {
                        business.MotherMobile = "-";
                    }
                    else
                    {
                        business.MotherMobile = Convert.ToString(rows["category"]).ToUpper();
                    }
                  
                    business.MotherName = Convert.ToString(rows["language"]).ToUpper();
                    business.MotherOccupation = Convert.ToString(rows["studentemailid"]);
                    business.MotherTongue = Convert.ToString(rows["Sphotoaadhar"]);
                    business.Father_Email_Address = Convert.ToString(rows["applicantphoto"]);
                    business.Father_Office_Address = Convert.ToString(rows["birthcertificate"]);
                    business.Father_Qualification = Convert.ToString(rows["marksheet"]);
                    //business.FatherName = Convert.ToString(rows["castecertificate"]);
                    business.FatherOccupation = Convert.ToString(rows["aadharcardfront"]);
                    business.AgencyName = Convert.ToString(rows["Sphotoaadhar"]);

                    business.Imagepath = Convert.ToString(rows["fphotoaadhar"]);
                    business.ImagepathF = Convert.ToString(rows["mphotoaadhar"]);
                   // business.ImagepathM = Convert.ToString(rows["aadharcardback"]);
                   // business.K = Convert.ToString(rows["castecertificate"]);
                   // business.L = Convert.ToString(rows["aadharcardfront"]);
                   // business.M = Convert.ToString(rows["aadharcardback"]);

                    business.AM = Convert.ToString(rows["applicantphoto1"]);
                    business.PM = Convert.ToString(rows["birthcertificate1"]);
                    business.PRA = Convert.ToString(rows["aadharcardfront1"]);
                    business.PRA1 = Convert.ToString(rows["mphotoaadhar1"]);
                   // business.PRA1 = Convert.ToString(rows["aadharcardfront1"]);
                    business.PRO = Convert.ToString(rows["mphotoaadhar"]);
                    business.PRO1 = Convert.ToString(rows["fphotoaadhar"]);

                 //   business.J = Convert.ToString(rows["StudentSignature"]);
                   // business.N = Convert.ToString(rows["FatherPhoto"]);
                    //business.P = Convert.ToString(rows["MotherPhoto"]);

                   // business.Q = Convert.ToString(rows["StudentSignature1"]);
                    business.R = Convert.ToString(rows["Sphotoaadhar1"]);
                    business.SS = Convert.ToString(rows["fphotoaadhar1"]);
                   // business.TW = Convert.ToString(rows["subcast"]);
                    business.UT = Convert.ToString(rows["mother name"]);
                    business.YY = Convert.ToString(rows["girlof"]);
                    business.WRT = Convert.ToString(rows["tehsil"]);
                    //if (Convert.ToInt32(rows["InActive"]) == 0)
                    //{
                    //    business.Status = "Active";
                    //}
                    //else
                    //    business.Status = "Inactive";

                    ilist.Add(business);
                }
            }
        }
        catch (Exception m)
        {
        }
        return ilist;
    }

    [WebMethod]
    public static List<string> getgrnumber(string grnumber)
    {
        OperationClass oc = new OperationClass();
        List<string> ilist = new List<string>();
        string two = "";
        try
        {
            two = grnumber.Remove(0, 5);
            string select = string.Format(@"select Distinct UserId From tblstudentuser where UserId={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), two);

            DataTable dt = oc.GetTable4Command(select);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                    ilist.Add(Convert.ToString(rows["UserId"]));
            }
        }
        catch (Exception m)
        { }
        return ilist;
    }

    [WebMethod]
    public static List<string> getFormNo(string formno)
    {
        OperationClass oc = new OperationClass();
        List<string> ilist = new List<string>();
        try
        {
            
            string select = string.Format(@"Select distinct Form_Number from tbladmissionfeemaster WHERE Form_Number is not null and 
Form_Number<>''  and Form_Number like '{0}%' and Acadmic_Year={1}", formno, Convert.ToInt32(HttpContext.Current.Session["Year"]));

            DataTable dt = oc.GetTable4Command(select);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                    ilist.Add(Convert.ToString(rows["Form_Number"]));
            }
        }
        catch (Exception m)
        { }
        return ilist;
    }

    [WebMethod]
    public static List<string> getName(string name)
    {

        List<string> ilist = new List<string>();
        OperationClass operation = new OperationClass();
        try
        {
            DataTable dt = operation.GetTable4Command(string.Format(@"select Distinct FirstName From tbl_ApplicantDetails where  
lower(FirstName) like '{1}%'", Convert.ToInt32(HttpContext.Current.Session["Year"]), name));
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                    ilist.Add(Convert.ToString(rows["FirstName"]));
            }
        }
        catch (Exception l)
        {
        }
        return ilist;
    }

    [WebMethod]
    public static List<string> getSurName(string surname)
    {

        List<string> ilist = new List<string>();
        OperationClass operation = new OperationClass();
        try
        {
            DataTable dt = operation.GetTable4Command(string.Format(@"select Distinct SurName From tbladmissionfeemaster where Acadmic_Year={0} and lower(surname) like '{1}%'", Convert.ToInt32(HttpContext.Current.Session["Year"]), surname));
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                    ilist.Add(Convert.ToString(rows["SurName"]));
            }
        }
        catch (Exception u)
        {
        }
        return ilist;
    }

    [WebMethod]
    public static List<string> getPRN(string PRN_Numbers)
    {
        OperationClass oc = new OperationClass();
        List<string> ilist = new List<string>();
        try
        {

            string select = string.Format(@"select Distinct TeliNo From tblstudentuser where TeliNo='{1}'", Convert.ToInt32(HttpContext.Current.Session["Year"]), PRN_Numbers);

            DataTable dt = oc.GetTable4Command(select);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                    ilist.Add(Convert.ToString(rows["TeliNo"]));
            }
        }
        catch (Exception m)
        {
        }
        return ilist;
    }

    [WebMethod]
    public static List<string> getStudentCode(string surname)
    {

        List<string> ilist = new List<string>();
        OperationClass operation = new OperationClass();
        string two = "";
        try
        {
            two = surname.Remove(0, 2);
            DataTable dt = operation.GetTable4Command(string.Format(@"select Distinct UserId From tblstudentuser where UserId={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), two));
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                    ilist.Add(Convert.ToString(rows["UserId"]));
            }
        }
        catch (Exception b)
        {
        }
        return ilist;
    }

    [WebMethod]
    public static string addTOSession(string surname)
    {
        string returnStr = "a";
        bool status = true;
        try
        {
            OperationClass opr = new OperationClass();
            //# region email
            //string SenderID = opr.ExecuteScalar4Command(string.Format(@"select senderID from tblemailsms"));
            //string findmail = opr.ExecuteScalar4Command(string.Format(@"select studentemailid from tbl_applicantdetails where studentuserid={0}", surname));
            ////string To = "signumtechnology@gmail.com";
            //string To = findmail;
            //string CEmaiID = SenderID;

            //var smtpHost = opr.ExecuteScalar4Command(string.Format(@"select smtpHost from tblemailsms"));
            //int smtpPort = 587; //FOR WITHOUT HOSTING
            ////int smtpPort = 25;  //FOR HOSTING

            //string body = "";

            //MailMessage mm = new MailMessage(SenderID, To);

            //mm.Body = "Dear Candidate,<br /> Your application has been selected for interview, tomorrow 11 am your interview has been schedule.<br /> Come to college tomorrow with all your Educational Certificates and get a set of xerox.<br /><br /> From,<br /> K.G. MITTAL COLLEGE,<br /> Malad, Wast.";

            //mm.Subject = "for Interview";
            //mm.IsBodyHtml = true;
            ////mm1.IsBodyHtml = true;
            //SmtpClient smtp = new SmtpClient();
            //smtp.Host = smtpHost;
            //smtp.EnableSsl = true;
            //System.Net.NetworkCredential NetworkCred = new System.Net.NetworkCredential();
            //NetworkCred.UserName = opr.ExecuteScalar4Command(string.Format(@"select senderID from tblemailsms"));//"Sender's mail id"
            //NetworkCred.Password = opr.ExecuteScalar4Command(string.Format(@"select senderPassword from tblemailsms"));//"password"

            //smtp.UseDefaultCredentials = true;
            //smtp.Credentials = NetworkCred;
            //smtp.Port = smtpPort;
            //smtp.Send(mm);
            //status = true;
            //#endregion email

            string mobile = opr.ExecuteScalar4Command(string.Format(@"select telino from tbl_applicantdetails where studentuserid={0}", surname));

            string SMSUSER = "IRISNL";//"signumitechnology123@gmail.com";// use sender’s email id here..

            string SMSPWD = "123456"; //"signum123"; // sender password here…

            string username = "mishra";

            string msg1 = "Dear Candidate,\n Your application has been verified, Payment Link will SMS you shortly.\n\n From,\n K.G. MITTAL COLLEGE,\n Malad, Wast.";
            //msg1 = Regex.Replace(msg1, @"\r\n", @"%0A");
            string msg2 = mobile;
            msg2 = Regex.Replace(msg2, @"\r\n", @"%0A");
            msg2 = Regex.Replace(msg2, @" ", @"");
            //string url = string.Format(@"http://sms1.businesslead.co.in:/sendSMS?username=Signum&message=" + msg1 + "&sendername=" + SMSUSER + "&smstype=TRANS&numbers=" + msg2 + "&apikey=f59a7478-c64e-4c16-b00e-8f156db38d39");

            //string url = string.Format(@"http://mobicomm.dove-sms.com/mobicomm//submitsms.jsp?user=Mishra&key=ed989ac038XX&mobile={1}&message={0}&senderid=IRISNL&accusage=1", msg1, msg2);

            string url = string.Format(@"http://103.233.79.246//submitsms.jsp?user=EDUSOFT&key=c25eb5aea9XX&mobile={1}&message={0}&senderid=VICTOR&accusage=1", msg1, msg2);

            WebRequest req = null;
            WebResponse res = null;
            req = WebRequest.Create(url);
            res = req.GetResponse();


        }
        catch (Exception ex)
        { }
        return returnStr;
    }

    [WebMethod]
    public static string InsertMother(List<string> ilist)
    {
        string strREsult = "";
        OperationClass operation = new OperationClass();

        string two = "";
        two = ilist[0].Remove(0, 2);
        string code = Convert.ToString(two);

        string strQuery = string.Format(@"update tblstudentuser set isverified=1 where userid={0}",code);
        strREsult = operation.ExecuteScalar4Command(strQuery);

        //string findmail = operation.ExecuteScalar4Command(string.Format(@"select email studentemailid from tbl_fatherdetails where studentuserid={0}", code));

        //SendMail(findmail);
       // SendMail(code);
        return strREsult;
    }

    [WebMethod]
    public static string InsertMotherReject(List<string> ilist)
    {
        string strREsult = "";
        OperationClass operation = new OperationClass();

        string two = "";
        two = ilist[0].Remove(0, 2);
        string code = Convert.ToString(two);

        string strQuery = string.Format(@"update tblstudentuser set isrejected=1 where userid={0}", code);
        strREsult = operation.ExecuteScalar4Command(strQuery);

        string findmail = operation.ExecuteScalar4Command(string.Format(@"select studentemailid from tbl_applicantdetails where studentuserid={0}", code));

        //SendMail(findmail);
       // SendMail1(code);
        return strREsult;
    }

    [WebMethod]
    public static void SendMail(string code)
    {
        bool status = true;
        try
        {
            using (MemoryStream memoryStream = new MemoryStream())
            {
                //OperationClass opr = new OperationClass();
                //string SenderID = opr.ExecuteScalar4Command(string.Format(@"select senderID from tblemailsms"));
                ////string To = "signumtechnology@gmail.com";
                //string To = findmail;
                //string CEmaiID = SenderID;

                //var smtpHost = opr.ExecuteScalar4Command(string.Format(@"select smtpHost from tblemailsms"));
                ////int smtpPort = 587; //FOR WITHOUT HOSTING
                //int smtpPort = 25;  //FOR HOSTING
                //MailMessage mm = new MailMessage(SenderID, To);
                //string body = "";
                //mm.Body = "Dear Candidate,<br /> Your application has been Verified for Admission. <br /> You will get Payment Link for future study.<br /><br /> From,<br /> K.G. MITTAL COLLEGE,<br /> Malad, Wast.";

                //mm.Subject = "for Interview";

                //mm.IsBodyHtml = true;

                //SmtpClient smtp = new SmtpClient();
                //smtp.Host = smtpHost;
                //smtp.EnableSsl = true;
                //System.Net.NetworkCredential NetworkCred = new System.Net.NetworkCredential();
                //NetworkCred.UserName = opr.ExecuteScalar4Command(string.Format(@"select senderID from tblemailsms"));//"Sender's mail id"
                //NetworkCred.Password = opr.ExecuteScalar4Command(string.Format(@"select senderPassword from tblemailsms"));//"password"
                //smtp.UseDefaultCredentials = true;
                //smtp.Credentials = NetworkCred;
                //smtp.Port = smtpPort;
                //smtp.Send(mm);
                //status = true;

                OperationClass opr = new OperationClass();
                //# region email
                //string SenderID = opr.ExecuteScalar4Command(string.Format(@"select senderID from tblemailsms"));
                //string findmail = opr.ExecuteScalar4Command(string.Format(@"select studentemailid from tbl_applicantdetails where studentuserid={0}", surname));
                ////string To = "signumtechnology@gmail.com";
                //string To = findmail;
                //string CEmaiID = SenderID;

                //var smtpHost = opr.ExecuteScalar4Command(string.Format(@"select smtpHost from tblemailsms"));
                //int smtpPort = 587; //FOR WITHOUT HOSTING
                ////int smtpPort = 25;  //FOR HOSTING

                //string body = "";

                //MailMessage mm = new MailMessage(SenderID, To);

                //mm.Body = "Dear Candidate,<br /> Your application has been selected for interview, tomorrow 11 am your interview has been schedule.<br /> Come to college tomorrow with all your Educational Certificates and get a set of xerox.<br /><br /> From,<br /> K.G. MITTAL COLLEGE,<br /> Malad, Wast.";

                //mm.Subject = "for Interview";
                //mm.IsBodyHtml = true;
                ////mm1.IsBodyHtml = true;
                //SmtpClient smtp = new SmtpClient();
                //smtp.Host = smtpHost;
                //smtp.EnableSsl = true;
                //System.Net.NetworkCredential NetworkCred = new System.Net.NetworkCredential();
                //NetworkCred.UserName = opr.ExecuteScalar4Command(string.Format(@"select senderID from tblemailsms"));//"Sender's mail id"
                //NetworkCred.Password = opr.ExecuteScalar4Command(string.Format(@"select senderPassword from tblemailsms"));//"password"

                //smtp.UseDefaultCredentials = true;
                //smtp.Credentials = NetworkCred;
                //smtp.Port = smtpPort;
                //smtp.Send(mm);
                //status = true;
                //#endregion email

                string mobile = opr.ExecuteScalar4Command(string.Format(@"select telino from tbl_applicantdetails where studentuserid={0}", code));

                string SMSUSER = "IRISNL";//"signumitechnology123@gmail.com";// use sender’s email id here..

                string SMSPWD = "123456"; //"signum123"; // sender password here…

                string username = "mishra";

                string msg1 = "Dear Candidate,\nYour application has been verified, Payment Details/Link will SMS you shortly.\n\nFrom,\n Demo School,\nMahakali, Andheri,\nMumbai.";
                //msg1 = Regex.Replace(msg1, @"\r\n", @"%0A");
                string msg2 = mobile;
                msg2 = Regex.Replace(msg2, @"\r\n", @"%0A");
                msg2 = Regex.Replace(msg2, @" ", @"");
                //string url = string.Format(@"http://sms1.businesslead.co.in:/sendSMS?username=Signum&message=" + msg1 + "&sendername=" + SMSUSER + "&smstype=TRANS&numbers=" + msg2 + "&apikey=f59a7478-c64e-4c16-b00e-8f156db38d39");

                //string url = string.Format(@"http://mobicomm.dove-sms.com/mobicomm//submitsms.jsp?user=Mishra&key=ed989ac038XX&mobile={1}&message={0}&senderid=IRISNL&accusage=1", msg1, msg2);

                string url = string.Format(@"http://103.233.79.246//submitsms.jsp?user=EDUSOFT&key=c25eb5aea9XX&mobile={1}&message={0}&senderid=VICTOR&accusage=1", msg1, msg2);

                WebRequest req = null;
                WebResponse res = null;
                req = WebRequest.Create(url);
                res = req.GetResponse();

            }
        }
        catch (Exception ex)
        {
            status = false;
        }
        //return status;
    }

    [WebMethod]
    public static void SendMail1(string code)
    {
        bool status = true;
        try
        {
            using (MemoryStream memoryStream = new MemoryStream())
            {
                //OperationClass opr = new OperationClass();
                //string SenderID = opr.ExecuteScalar4Command(string.Format(@"select senderID from tblemailsms"));
                ////string To = "signumtechnology@gmail.com";
                //string To = findmail;
                //string CEmaiID = SenderID;

                //var smtpHost = opr.ExecuteScalar4Command(string.Format(@"select smtpHost from tblemailsms"));
                ////int smtpPort = 587; //FOR WITHOUT HOSTING
                //int smtpPort = 25;  //FOR HOSTING
                //MailMessage mm = new MailMessage(SenderID, To);
                //string body = "";
                //mm.Body = "Dear Candidate,<br /> Your application has been Verified for Admission. <br /> You will get Payment Link for future study.<br /><br /> From,<br /> K.G. MITTAL COLLEGE,<br /> Malad, Wast.";

                //mm.Subject = "for Interview";

                //mm.IsBodyHtml = true;

                //SmtpClient smtp = new SmtpClient();
                //smtp.Host = smtpHost;
                //smtp.EnableSsl = true;
                //System.Net.NetworkCredential NetworkCred = new System.Net.NetworkCredential();
                //NetworkCred.UserName = opr.ExecuteScalar4Command(string.Format(@"select senderID from tblemailsms"));//"Sender's mail id"
                //NetworkCred.Password = opr.ExecuteScalar4Command(string.Format(@"select senderPassword from tblemailsms"));//"password"
                //smtp.UseDefaultCredentials = true;
                //smtp.Credentials = NetworkCred;
                //smtp.Port = smtpPort;
                //smtp.Send(mm);
                //status = true;

                OperationClass opr = new OperationClass();
                //# region email
                //string SenderID = opr.ExecuteScalar4Command(string.Format(@"select senderID from tblemailsms"));
                //string findmail = opr.ExecuteScalar4Command(string.Format(@"select studentemailid from tbl_applicantdetails where studentuserid={0}", surname));
                ////string To = "signumtechnology@gmail.com";
                //string To = findmail;
                //string CEmaiID = SenderID;

                //var smtpHost = opr.ExecuteScalar4Command(string.Format(@"select smtpHost from tblemailsms"));
                //int smtpPort = 587; //FOR WITHOUT HOSTING
                ////int smtpPort = 25;  //FOR HOSTING

                //string body = "";

                //MailMessage mm = new MailMessage(SenderID, To);

                //mm.Body = "Dear Candidate,<br /> Your application has been selected for interview, tomorrow 11 am your interview has been schedule.<br /> Come to college tomorrow with all your Educational Certificates and get a set of xerox.<br /><br /> From,<br /> K.G. MITTAL COLLEGE,<br /> Malad, Wast.";

                //mm.Subject = "for Interview";
                //mm.IsBodyHtml = true;
                ////mm1.IsBodyHtml = true;
                //SmtpClient smtp = new SmtpClient();
                //smtp.Host = smtpHost;
                //smtp.EnableSsl = true;
                //System.Net.NetworkCredential NetworkCred = new System.Net.NetworkCredential();
                //NetworkCred.UserName = opr.ExecuteScalar4Command(string.Format(@"select senderID from tblemailsms"));//"Sender's mail id"
                //NetworkCred.Password = opr.ExecuteScalar4Command(string.Format(@"select senderPassword from tblemailsms"));//"password"

                //smtp.UseDefaultCredentials = true;
                //smtp.Credentials = NetworkCred;
                //smtp.Port = smtpPort;
                //smtp.Send(mm);
                //status = true;
                //#endregion email

                string mobile = opr.ExecuteScalar4Command(string.Format(@"select telino from tbl_applicantdetails where studentuserid={0}", code));

                string SMSUSER = "IRISNL";//"signumitechnology123@gmail.com";// use sender’s email id here..

                string SMSPWD = "123456"; //"signum123"; // sender password here…

                string username = "mishra";

                string msg1 = "Dear Candidate,\nYour application has been Rejected.\n\nFrom,\nDemo school,\nMahakali, Andheri,\nMumbai.";
                //msg1 = Regex.Replace(msg1, @"\r\n", @"%0A");
                string msg2 = mobile;
                msg2 = Regex.Replace(msg2, @"\r\n", @"%0A");
                msg2 = Regex.Replace(msg2, @" ", @"");
                //string url = string.Format(@"http://sms1.businesslead.co.in:/sendSMS?username=Signum&message=" + msg1 + "&sendername=" + SMSUSER + "&smstype=TRANS&numbers=" + msg2 + "&apikey=f59a7478-c64e-4c16-b00e-8f156db38d39");

                //string url = string.Format(@"http://mobicomm.dove-sms.com/mobicomm//submitsms.jsp?user=Mishra&key=ed989ac038XX&mobile={1}&message={0}&senderid=IRISNL&accusage=1", msg1, msg2);

                string url = string.Format(@"http://103.233.79.246//submitsms.jsp?user=EDUSOFT&key=c25eb5aea9XX&mobile={1}&message={0}&senderid=VICTOR&accusage=1", msg1, msg2);

                WebRequest req = null;
                WebResponse res = null;
                req = WebRequest.Create(url);
                res = req.GetResponse();

            }
        }
        catch (Exception ex)
        {
            status = false;
        }
        //return status;
    }
}