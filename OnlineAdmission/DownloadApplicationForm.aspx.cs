using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Web.Services;
using System.IO;
using System.Text;
using System.Globalization;
using System.Net;
using System.Net.Mail;
//using System.IO.DirectoryNotFoundException;

public partial class OnlineAdmission_DownloadApplicationForm : System.Web.UI.Page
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
    public static string getsystemdate()
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        string selectstatment = "";

        try
        {
            selectstatment = opration.ExecuteScalar4Command(string.Format(@"select convert(varchar, getdate(), 103)"));

        }
        catch (Exception ex)
        {
        }
        return selectstatment;
    }

    [WebMethod]
    public static List<BusinessEntities> GetStudents(string Type, string Class, string startdate, string enddate)
    {
        string strResult = "", strQuery = "", condition = "";
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();

        DateTime datestart = new DateTime();
        DateTime dateend = new DateTime();

        HttpContext.Current.Session["sessstartdate"] = startdate;
        HttpContext.Current.Session["sessenddate"] = enddate;

        if (startdate != "" && enddate == "")
        {
            datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
            startdate = datestart.ToString("MM/dd/yyyy");
            condition = condition + " and  DATEDIFF(d,convert(varchar,a.CreatedOn,101),'" + startdate + "')=0";
        }
        if (startdate != "" && enddate != "")
        {
            datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
            startdate = datestart.ToString("MM/dd/yyyy");

            dateend = DateTime.ParseExact(enddate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
            enddate = dateend.ToString("MM/dd/yyyy");

            condition = condition + " and  DATEDIFF(d,convert(varchar,a.CreatedOn,101),'" + startdate + "')<=0 and DATEDIFF(d,convert(varchar,a.CreatedOn,101), ' " + enddate + "')>=0";
        }
        if (startdate == "" && enddate == "")
        {
            datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
            startdate = HttpContext.Current.Session["sanketb"].ToString();

            dateend = DateTime.ParseExact(enddate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
            enddate = HttpContext.Current.Session["sanketb"].ToString();

            condition = condition + " and  DATEDIFF(d,convert(varchar,a.CreatedOn,101),'" + startdate + "')<=0 and DATEDIFF(d,convert(varchar,a.CreatedOn,101), ' " + enddate + "')>=0";
        }


        if (Class == "YYY")
        {
            strQuery = string.Format(@"Select distinct a.StudentUserID,a.LastName+' '+FirstName+' '+FatherName Name, convert(varchar, a.createdon, 103) createdon, 
case  when a.Class='1' then 'I'
when a.Class='2' then 'II'
when a.Class='3' then 'III'
when a.Class='4' then 'IV'
when a.Class='5' then 'V'
when a.Class='6' then 'VI'
when a.Class='7' then 'VII'
when a.Class='8' then 'VIII'
when a.Class='9' then 'IX'
when a.Class='10' then 'X'
when a.Class='11' then 'XI- SCIENCE'
when a.Class='12' then 'XII- SCIENCE'
when a.Class='13' then 'PG'
when a.Class='14' then 'NURSERY'
when a.Class='15' then 'JR.KG'
when a.Class='16' then 'SR'
when a.Class='17' then 'XI- COMMERCE'
when a.Class='18' then 'XII-COMMERCE'
end  as class,
 a.TeliNo from tbl_ApplicantDetails a,tblStudentUser b
where  ProfileStatus=4 {2} order by StudentUserID", Class, Type, condition);
        }
        else
        {
            strQuery = string.Format(@"Select distinct a.StudentUserID,a.LastName+' '+FirstName+' '+FatherName Name, convert(varchar, a.createdon, 103) createdon,
case  when a.Class='1' then 'I'
when a.Class='2' then 'II'
when a.Class='3' then 'III'
when a.Class='4' then 'IV'
when a.Class='5' then 'V'
when a.Class='6' then 'VI'
when a.Class='7' then 'VII'
when a.Class='8' then 'VIII'
when a.Class='9' then 'IX'
when a.Class='10' then 'X'
when a.Class='11' then 'XI- SCIENCE'
when a.Class='12' then 'XII- SCIENCE'
when a.Class='13' then 'PG'
when a.Class='14' then 'NURSERY'
when a.Class='15' then 'JR.KG'
when a.Class='16' then 'SR'
when a.Class='17' then 'XI- COMMERCE'
when a.Class='18' then 'XII-COMMERCE'
end  as class,
a.TeliNo from tbl_ApplicantDetails a,tblStudentUser b
where ProfileStatus=4 and Class='{0}' {2} order by StudentUserID", Class, Type, condition);
        }

        DataTable dt = operation.GetTable4Command(strQuery);

        if (dt.Rows.Count > 0)
        {
            foreach (DataRow rr in dt.Rows)
            {
                BusinessEntities bs = new BusinessEntities();
                bs.StudentCode = Convert.ToString(rr["StudentUserID"]);
                bs.Name = Convert.ToString(rr["Name"]);
                //bs.FatherMail = Convert.ToString(rr["studentemailid"]);
                bs.MotherMail = Convert.ToString(rr["createdon"]);
                bs.SelfMail = Convert.ToString(rr["class"]);
                //bs.N = Convert.ToString(rr["stream"]);
                //bs.M = Convert.ToString(rr["newcoursename"]);
                bs.K = Convert.ToString(rr["TeliNo"]);
                ilist.Add(bs);
            }
        }

        return ilist;
    }

    [WebMethod]
    public static List<BusinessEntities> GetStudents1(string Type, string Class)
    {
        string strResult = "", strQuery = "", condition = "";
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();

        DateTime datestart = new DateTime();
        DateTime dateend = new DateTime();
        string moticondition = "";
        if (Class != "")
        {
            if (Class.ToLower() != "yyy")
            {
                moticondition += " and applicant_type=" + Class.ToLower().Trim();
            }
        }
        if (Class == "YYY")
        {
            strQuery = string.Format(@"Select distinct a.StudentUserID,a.LastName+' '+FirstName+' '+FatherName Name, convert(varchar, a.createdon, 103) createdon,
case  when a.Class='1' then 'I'
when a.Class='2' then 'II'
when a.Class='3' then 'III'
when a.Class='4' then 'IV'
when a.Class='5' then 'V'
when a.Class='6' then 'VI'
when a.Class='7' then 'VII'
when a.Class='8' then 'VIII'
when a.Class='9' then 'IX'
when a.Class='10' then 'X'
when a.Class='11' then 'XI- SCIENCE'
when a.Class='12' then 'XII- SCIENCE'
when a.Class='13' then 'PG'
when a.Class='14' then 'NURSERY'
when a.Class='15' then 'JR.KG'
when a.Class='16' then 'SR'
when a.Class='17' then 'XI- COMMERCE'
when a.Class='18' then 'XII-COMMERCE'
end  as class,
a.TeliNo from tbl_ApplicantDetails a,tblStudentUser b 
where  ProfileStatus=4 order by StudentUserID", Class, Type, condition);
        }
        else
        {
            strQuery = string.Format(@"Select distinct a.StudentUserID,a.LastName+' '+FirstName+' '+FatherName Name, convert(varchar, a.createdon, 103) createdon,
case  when a.Class='1' then 'I'
when a.Class='2' then 'II'
when a.Class='3' then 'III'
when a.Class='4' then 'IV'
when a.Class='5' then 'V'
when a.Class='6' then 'VI'
when a.Class='7' then 'VII'
when a.Class='8' then 'VIII'
when a.Class='9' then 'IX'
when a.Class='10' then 'X'
when a.Class='11' then 'XI- SCIENCE'
when a.Class='12' then 'XII- SCIENCE'
when a.Class='13' then 'PG'
when a.Class='14' then 'NURSERY'
when a.Class='15' then 'JR.KG'
when a.Class='16' then 'SR'
when a.Class='17' then 'XI- COMMERCE'
when a.Class='18' then 'XII-COMMERCE'
end  as class,
a.TeliNo from tbl_ApplicantDetails a,tblStudentUser b
where ProfileStatus=4 and Class='{0}' order by StudentUserID", moticondition, Type, condition);
        }

        DataTable dt = operation.GetTable4Command(strQuery);

        if (dt.Rows.Count > 0)
        {
            foreach (DataRow rr in dt.Rows)
            {
                BusinessEntities bs = new BusinessEntities();
                bs.StudentCode = Convert.ToString(rr["StudentUserID"]);
                bs.Name = Convert.ToString(rr["Name"]);
                //bs.FatherMail = Convert.ToString(rr["studentemailid"]);
                bs.MotherMail = Convert.ToString(rr["createdon"]);
                bs.SelfMail = Convert.ToString(rr["class"]);
                //bs.N = Convert.ToString(rr["stream"]);
                //bs.M = Convert.ToString(rr["newcoursename"]);
                bs.K = Convert.ToString(rr["TeliNo"]);
                ilist.Add(bs);
            }
        }

        return ilist;
    }

    [WebMethod]
    public static string addTOSession(string data, string code)
    {
        string returnStr = "a";
        bool status = true;
        try
        {
            OperationClass operation = new OperationClass();
            string data1 = data.Replace(" ", ",");
            if (data1.Trim() == "")
            {
                returnStr = "100";
            }
            else
            {
                HttpContext.Current.Session["phonedata"] = data1;
                operation.ExecuteScalar4Command(string.Format(@"Update tblStudentUser set IsInterviewd='1' where UserId in ({0}) ", code));

                string findmail = operation.ExecuteScalar4Command(string.Format(@"select studentemailid from tbl_applicantdetails where studentuserid={0}", code));
                string SenderID = operation.ExecuteScalar4Command(string.Format(@"select senderID from tblemailsms"));
                //string SenderID = "sanketbane022@gmail.com";
                //string To = "signumtechnology@gmail.com";
                string To = findmail;
                string CEmaiID = SenderID;

                var smtpHost = operation.ExecuteScalar4Command(string.Format(@"select smtpHost from tblemailsms"));
                //int smtpPort = 587; //FOR WITHOUT HOSTING
                int smtpPort = 25;  //FOR HOSTING

                string body = "";
                string body1 = "";

                body = "";

                MailMessage mm = new MailMessage(SenderID, To);

                mm.Body = "Dear Candidate,<br /> Your application has been selected for interview, tomorrow 11 am your interview has been schedule.<br /> Come to college tomorrow with all your Educational Certificates and get a set of xerox.<br /><br /> From,<br /> Demo College,<br /> Mahakali, Andheri East.";

                mm.Subject = "for Interview";
                mm.IsBodyHtml = true;
                //mm1.IsBodyHtml = true;
                SmtpClient smtp = new SmtpClient();
                smtp.Host = smtpHost;
                smtp.EnableSsl = true;
                System.Net.NetworkCredential NetworkCred = new System.Net.NetworkCredential();
                NetworkCred.UserName = operation.ExecuteScalar4Command(string.Format(@"select senderID from tblemailsms"));//"Sender's mail id"
                NetworkCred.Password = operation.ExecuteScalar4Command(string.Format(@"select senderPassword from tblemailsms"));//"password"
                //NetworkCred.UserName = "sanketbane022@gmail.com";//"Sender's mail id"
                //NetworkCred.Password = "samsam@123";//"password"

                smtp.UseDefaultCredentials = true;
                smtp.Credentials = NetworkCred;
                smtp.Port = smtpPort;
                smtp.Send(mm);

                status = true;
            }
        }
        catch (Exception ex)
        { }
        return returnStr;
    }


    [WebMethod]
    public static string GetApplicationForm(string ID)
    {
        HttpCookie fathercookie = HttpContext.Current.Request.Cookies["myCookie"];
        string strREsult = "";
        //ID = fathercookie["stid"];
        createStaticHTML(ID, "OnlineApplicationForm");
        return strREsult;
    }

    public static void createStaticHTML(string ID, string FileName)
    {
        OperationClass operation = new OperationClass();

        if (!Directory.Exists(HttpContext.Current.Server.MapPath("reportfiles/")))
            Directory.CreateDirectory(HttpContext.Current.Server.MapPath("reportfiles/"));

        FileInfo ff = new FileInfo(HttpContext.Current.Server.MapPath("reportfiles") + "/" + FileName + ".html");
        if (ff.Exists)
            ff.Delete();
        FileInfo ff1 = new FileInfo(HttpContext.Current.Server.MapPath("../OnlineAdmission/reportfiles/") + "/" + FileName + ".html");
        if (ff1.Exists)
            ff1.Delete();
        #region  htmlstart


        StringBuilder sb = new StringBuilder();

        DataTable orgdt = operation.GetTable4Command("Select * from tblOrgMaster");

        string addresspp = operation.ExecuteScalar4Command("Select top 1 address from tblcompanymaster");

        string applicantimg = operation.ExecuteScalar4Command(string.Format(@"Select ApplicantPhoto from tbl_ApplicantDetails where StudentUserID='{0}' ", ID));

        string applicantFatherimg = operation.ExecuteScalar4Command(string.Format(@"select familyimage from tbl_ApplicantDetails where StudentUserID='{0}' ", ID));
        string applicantMotherimg = operation.ExecuteScalar4Command(string.Format(@"select familyimage from tbl_ApplicantDetails where StudentUserID='{0}' ", ID));
        //if (applicantimg != "")
        //{
        //    applicantimg = applicantimg.Substring(3, applicantimg.Length - 3);
        //}
        //if (applicantFatherimg != "")
        //{
        //    applicantFatherimg = applicantFatherimg.Substring(3, applicantFatherimg.Length - 3);
        //}
        //if (applicantMotherimg != "")
        //{
        //    applicantMotherimg = applicantMotherimg.Substring(3, applicantMotherimg.Length - 3);
        //}
        sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
        sb.Append("<BR>");
        sb.Append("<header valign='top'>");
        //      

        sb.Append("<Table border='0' cellspacing='0' cellpadding='0' style='font-size:10.5pt; font-family:Book Antiqua; width:100%;background:white;'>");

        sb.Append("<Tr><Td align='right' rowspan='4' style='margin:0px;'>");
        sb.Append("<img style='width:85px; margin:0px; height:80px;' src=\"" + operation.MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/Picture3.png")) + "\"/></td>");

        sb.Append("<Td align='left' style='padding-left: 50px;'>");
        sb.Append("<span style='font-size:20px; font-family:Book Antiqua;color:#03789c;'><b>" + Convert.ToString(orgdt.Rows[0]["orgname"]) + " </b></span></td>");

        if (System.IO.File.Exists(HttpContext.Current.Server.MapPath(Convert.ToString(applicantimg))))
        {
            sb.Append("<Td align='right' rowspan='4' style='margin:0px;'><img style='width:85px; margin:0px; height:80px;' src=\"" + operation.MakeImageSrcData(HttpContext.Current.Server.MapPath(Convert.ToString(applicantimg))) + "\"/></td></tr>");
        }
        else
        {
            sb.Append("<Td align='right' rowspan='4' style='margin:0px;'></td></tr>");

        }

        sb.Append("<tr><Td style='word-wrap: break-word; margin-top:0px; color:black;  padding-left: 50px;'>" + System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(Convert.ToString(addresspp)) + "</Td></Tr>");

        sb.Append("<tr><Td style='word-wrap: break-word; margin-top:0px; color:black; padding-left: 50px;'>Tel: " + Convert.ToString(orgdt.Rows[0]["telephoneno"]) + " / " + Convert.ToString(orgdt.Rows[0]["alternateno"]) + "</Td></Tr>");
        sb.Append("</td></tr>");

        sb.Append("</Table>");

        string latestyear = operation.ExecuteScalar4Command(string.Format(@"Select top 1 acadmicyear from tblcompanymaster order by acadmicyear desc "));


        sb.Append("<div style='    margin-top: 25px;'><b>Form No:</b>DSOA" + ID + " &emsp;&emsp;&emsp; &emsp; &emsp; &emsp; <b>Application ID:</b> OA" + ID + " &emsp;&emsp;&emsp;  &emsp;&emsp; &emsp; <b>Academic Year:</b> " + latestyear + " </div>");

        sb.Append("</header>");

        DataTable ApplicantDT = operation.GetTable4Command(string.Format(@"Select *,case When Nationality='1' then 'Indian' else 'Other' end NationText,case When Class='14' then 'NURSERY'  else 'JR.KG' end ClassText,
Convert(varchar,DOB,103)'BithDate',case When ISSpecial='1' then 'YES' else 'NO' end Special from tbl_ApplicantDetails where StudentUserID='{0}' ", ID));

        sb.Append("<h3 style='color:red;'><u>APPLICANT DETAILS: </u></h3>");
        #region Applicant Details

        string fathermailforappliant = operation.ExecuteScalar4Command(string.Format(@"Select FatherEmailid from tbl_ApplicantDetails where StudentUserID='{0}' ", ID));

        string Name = Convert.ToString(ApplicantDT.Rows[0]["LastName"].ToString() + ' ' + ApplicantDT.Rows[0]["FirstName"].ToString() + ' ' + ApplicantDT.Rows[0]["FatherName"].ToString());
        string PerAddr = Convert.ToString(ApplicantDT.Rows[0]["PerFlat"].ToString() + ' ' + ApplicantDT.Rows[0]["PerStreet"].ToString() + ' ' + ApplicantDT.Rows[0]["PerLocality"].ToString() + ' ' +
            ApplicantDT.Rows[0]["PerArea"].ToString() + ' ' + ApplicantDT.Rows[0]["PerCity"].ToString() + ' ' + ApplicantDT.Rows[0]["PerCode"].ToString() + ' ' + ApplicantDT.Rows[0]["PerState"].ToString()).ToUpper();

        string CurAddr = Convert.ToString(ApplicantDT.Rows[0]["CurFlat"].ToString() + ' ' + ApplicantDT.Rows[0]["CurStreet"].ToString() + ' ' + ApplicantDT.Rows[0]["CurLocality"].ToString() + ' ' +
                ApplicantDT.Rows[0]["CurArea"].ToString() + ' ' + ApplicantDT.Rows[0]["CurCity"].ToString() + ' ' + ApplicantDT.Rows[0]["CurCode"].ToString() + ' ' + ApplicantDT.Rows[0]["CurState"].ToString()).ToUpper();

        sb.Append("<Table border='1' cellspacing='0' cellpadding='4' style='font-size:10.5pt; font-family:calibri; width:100%;background:white;' align='center' >");
        //sb.Append("<tr><td style='font-weight:bold;' colspan='4'>Personal Details :</td></tr>");
        //sb.Append("<tr><td style='font-weight:bold;' colspan='4'>Personal Details :<span style='text-align:right;padding-left:60%;'>Application ID: OA" + ID + "</span></td></tr>");
        sb.Append("<tr><td style='font-weight:bold;'>Student Name</td><td colspan='3'>" + Name + "</td></tr>");
        sb.Append("<tr><td style='font-weight:bold;'>Gender</td><td>" + ApplicantDT.Rows[0]["Gender"] + "</td><td style='font-weight:bold;'>Nationality</td><td>" + ApplicantDT.Rows[0]["NationText"] + "</td></tr>");
        sb.Append("<tr><td style='font-weight:bold;'>Class</td><td>" + ApplicantDT.Rows[0]["ClassText"] + "</td><td style='font-weight:bold;'>Date of Birth</td><td>" + ApplicantDT.Rows[0]["BithDate"] + "</td></tr>");
        sb.Append("<tr><td style='font-weight:bold;'>Aadhar Card No.</td><td>" + ApplicantDT.Rows[0]["AadharCard"] + "</td><td style='font-weight:bold;'>Blood Group</td><td>" + ApplicantDT.Rows[0]["BloodGroup"] + "</td></tr>");
        sb.Append("<tr><td style='font-weight:bold;'>Enrollment No.</td><td>" + ApplicantDT.Rows[0]["EnrollentNo"] + "</td><td style='font-weight:bold;'>Previous Pre-School Attended</td><td>" + ApplicantDT.Rows[0]["PreviousSchoolAttended"] + "</td></tr>");
        sb.Append("<tr><td style='font-weight:bold;'>Current Address</td><td colspan='3'>" + CurAddr + "</td></tr>");
        sb.Append("<tr><td style='font-weight:bold;'>Native Address</td><td colspan='3'>" + PerAddr + "</td></tr>");
        sb.Append("<tr><td style='font-weight:bold;'>State</td><td>" + ApplicantDT.Rows[0]["CurState"] + "</td><td style='font-weight:bold;'>Country</td><td>" + ApplicantDT.Rows[0]["CurCountry"] + "</td></tr>");
        if (ApplicantDT.Rows[0]["Caste"].ToString().ToLower() == "--select--")
        {
            sb.Append("<tr><td style='font-weight:bold;'>Religion</td><td>" + ApplicantDT.Rows[0]["Religion"] + "</td><td style='font-weight:bold;'>Caste</td><td></td></tr>");
        }
        else
        {
            sb.Append("<tr><td style='font-weight:bold;'>Religion</td><td>" + ApplicantDT.Rows[0]["Religion"] + "</td><td style='font-weight:bold;'>Caste</td><td>" + ApplicantDT.Rows[0]["Caste"] + "</td></tr>");
        }
        sb.Append("<tr><td style='font-weight:bold;'>Category</td><td>" + ApplicantDT.Rows[0]["Category"] + "</td><td style='font-weight:bold;'>Mother Tounge</td><td>" + ApplicantDT.Rows[0]["Language"].ToString().ToUpper() + "</td></tr>");
        sb.Append("<tr><td style='font-weight:bold;'>E-Mail ID </td><td>" + fathermailforappliant + "</td><td style='font-weight:bold;'>Contact No</td><td>" + ApplicantDT.Rows[0]["TeliNo"].ToString().ToUpper() + "</td></tr>");
        sb.Append("</Table>");



        DataTable DocumentDT = operation.GetTable4Command(string.Format(@"Select
case when ApplicantPhoto!='' then 'yes' when ApplicantPhoto='' then 'NO'  end ApplicantPhoto , 
case when FamilyPhoto!='' then 'yes' when FamilyPhoto='' then 'NO'  end FamilyPhoto , 
case when BirthCertificate!='' then 'yes' when BirthCertificate='' then 'NO'  end BirthCertificate  ,
case when ClassCertificate!='' then 'yes' when ClassCertificate='' then 'NO'  end ClassCertificate , 
case when DisablityCertificate!='' then 'yes' when DisablityCertificate='NO' then ''  end DisablityCertificate  ,
case when aadharcardphoto!='' then 'yes' when aadharcardphoto='' then 'NO'  end aadharcardphoto, 
case when fphoto !='' then 'yes' when  fphoto ='' then 'NO' end fphoto,
case when mphoto !='' then 'yes' when  mphoto ='' then 'NO' end mphoto,
case when fphotoaadhar !='' then 'yes' when  fphotoaadhar ='' then 'NO' end fphotoaadhar,
case when Sphotoaadhar !='' then 'yes' when  Sphotoaadhar ='' then 'NO' end Sphotoaadhar,
case when familyimage !='' then 'yes' when  familyimage ='' then 'NO' end familyimage,
case when mphotoaadhar !='' then 'yes' when  mphotoaadhar ='' then 'NO' end mphotoaadhar

from tbl_ApplicantDetails where StudentUserID='{0}' ", ID));


        sb.Append("<h3 style=' /*margin-top: -1px;*/ color:red;'><u>Documents Submitted: </u></h3>");
        sb.Append("<Table border='1' cellspacing='0' cellpadding='4' style='/* margin-top: -15px; */font-size:10.5pt; font-family:calibri; width:100%;background:white;' align='center' >");

        //sb.Append("<tr><td style='font-weight:bold;'>Applicant Photo </td><td>" + DocumentDT.Rows[0]["ApplicantPhoto"].ToString().ToUpper() + "</td><td style='font-weight:bold;'>Birth Certificate</td><td>" + DocumentDT.Rows[0]["BirthCertificate"].ToString().ToUpper() + "</td></tr>");
        //sb.Append("<tr><td style='font-weight:bold;'>Applicant Aadhar Photo </td><td>" + DocumentDT.Rows[0]["Sphotoaadhar"].ToString().ToUpper() + "</td><td style='font-weight:bold;'>Father Aadhar Photo</td><td>" + DocumentDT.Rows[0]["fphotoaadhar"].ToString().ToUpper() + "</td></tr>");
        //sb.Append("<tr><td style='font-weight:bold;'>Family Photo</td><td>" + DocumentDT.Rows[0]["familyimage"].ToString().ToUpper() + "</td><td style='font-weight:bold;'>Mother Aadhar Photo</td><td>" + DocumentDT.Rows[0]["mphotoaadhar"].ToString().ToUpper() + "</td></tr>");
        sb.Append("<tr><td style='font-weight:bold;'>Applicant Photo </td><td>" + DocumentDT.Rows[0]["ApplicantPhoto"].ToString().ToUpper() + "</td><td style='font-weight:bold;'>Birth Certificate</td><td style='width: 7%;'></td></tr>");
        sb.Append("<tr><td style='font-weight:bold;'>Applicant Aadhar Photo </td><td></td><td style='font-weight:bold;'>Father Aadhar Photo</td><td style='width: 7%;'></td></tr>");
        sb.Append("<tr><td style='font-weight:bold;'>Family Photo</td><td></td><td style='font-weight:bold;'>Mother Aadhar Photo</td><td style='width: 7%;'></td></tr>");
        //  sb.Append("<tr><td style='font-weight:bold;'>Previous Report Card</td><td>" + DocumentDT.Rows[0]["ClassCertificate"] + "</td><td style='font-weight:bold;'>Leaving Certificate</td><td>" + DocumentDT.Rows[0]["DisablityCertificate"].ToString().ToUpper() + "</td></tr>");

        sb.Append("</Table>");
        #endregion Applicant Details




        //        DataTable FatherDT = operation.GetTable4Command(string.Format(@"Select *,case when Decesed='1' then 'NO' else 'YES' end 'DeceseText',
        //case when relation='1' then 'Father' else 'Guardian' end 'RelText',case when Married='1' then 'Married' else 'Single' end 'MarText' from tbl_FatherDetails where StudentUserID='{0}' ", ID));
        DataTable FatherDT = operation.GetTable4Command(string.Format(@"select Fathername +' '+  LastName  as FatherName,* from tbl_applicantdetails where StudentUserID='{0}' ", ID));
        sb.Append("<h3 style='color:red;'><u>FATHER DETAILS: </u></h3>");
        #region Father Details

        //string FatherName = Convert.ToString(FatherDT.Rows[0]["Name"].ToString() + ' ' + FatherDT.Rows[0]["LastName"].ToString());
        string FatherName = Convert.ToString(FatherDT.Rows[0]["FatherName"].ToString());

        sb.Append("<Table border='1' cellspacing='0' cellpadding='4' style='font-size:10.5pt; font-family:calibri; width:100%;background:white;' align='center' >");


        //sb.Append("<tr><td style='font-weight:bold;'>Father Name</td><td colspan='3'>" + FatherName + "</td></tr>");
        sb.Append("<tr><td style='font-weight:bold;width: 25%;'>Father Name</td><td style='width: 25%;'>" + FatherName + "</td><td style='font-weight:bold;width: 25%;'>Father Qualification</td><td style='width: 25%;'>" + FatherDT.Rows[0]["FatherQualification"] + "</td></tr>");
        sb.Append("<tr><td style='font-weight:bold; width: 25%;'>E-mail ID</td><td style='width: 25%;'>" + FatherDT.Rows[0]["FatherEmailid"] + "</td><td style='font-weight:bold;width: 25%;'>Mobile No</td><td style='width: 25%;'>" + FatherDT.Rows[0]["FatherMobno"] + "</td></tr>");
        sb.Append("<tr><td style='font-weight:bold; width: 25%;'>Occupation</td><td style='width: 25%;'>" + FatherDT.Rows[0]["FatherOccupation"] + "</td><td style='font-weight:bold;width: 25%;'>Annual Income</td><td style='width: 25%;'>" + FatherDT.Rows[0]["FatherIncome"] + "</td></tr>");




        //sb.Append("<tr><td style='font-weight:bold;'></td><td>" + FatherDT.Rows[0]["Occupation"] + "</td><td style='font-weight:bold;'>Employer Name</td><td>" + FatherDT.Rows[0]["Year"] + "</td></tr>");
        //sb.Append("<tr><td style='font-weight:bold;'>Office Address</td><td colspan='3'>" + FatherDT.Rows[0]["OfficeAddress"].ToString().ToUpper() + "</td></tr>");
        sb.Append("</Table>");

        DataTable fatherDocumentDT = operation.GetTable4Command(string.Format(@"Select
case when AadharCard!='' then 'yes' when AadharCard='' then ''  end AadharCard ,
case when AddressPath!='' then 'yes' when AddressPath='' then ''  end AddressPath 
from tbl_FatherDetails where StudentUserID='{0}' ", ID));

        #endregion Father Details




        //        DataTable MotherDT = operation.GetTable4Command(string.Format(@"Select *,case when Decesed='1' then 'NO' else 'YES' end 'DeceseText',
        //case when relation='1' then 'Father' else 'Guardian' end 'RelText',case when Married='1' then 'Married' else 'Single' end 'MarText' from tbl_MotherDetails where StudentUserID='{0}' ", ID));
        DataTable MotherDT = operation.GetTable4Command(string.Format(@"Select * from tbl_applicantdetails where StudentUserID='{0}' ", ID));
        sb.Append("<h3 style='color:red;'><u>MOTHER DETAILS: </u></h3>");
        #region Mother Details

        //string MotherName = Convert.ToString(MotherDT.Rows[0]["MotherName"].ToString() + ' ' + MotherDT.Rows[0]["LastName"].ToString());
        string MotherName = Convert.ToString(MotherDT.Rows[0]["MotherName"].ToString());

        sb.Append("<Table border='1' cellspacing='0' cellpadding='4' style='font-size:10.5pt; font-family:calibri; width:100%;background:white;' align='center' >");

        //sb.Append("<tr><td style='font-weight:bold;'>Mother Name</td><td colspan='3'>" + MotherName + "</td></tr>");
        //sb.Append("<tr><td style='font-weight:bold;'>E-mail ID</td><td>" + MotherDT.Rows[0]["MotherEmailid"] + "</td><td style='font-weight:bold;'>Mobile No</td><td>" + MotherDT.Rows[0]["MotherMobno"] + "</td></tr>");
        sb.Append("<tr><td style='font-weight:bold;width:25%'>Mother Name</td><td style='width:25%'>" + MotherName + "</td><td style='font-weight:bold;width:25%'>Mother Qualification</td><td >" + FatherDT.Rows[0]["MotherQualification"] + "</td></tr>");
        sb.Append("<tr><td style='font-weight:bold;width:25%'>E-mail ID</td><td style='width:25%'>" + FatherDT.Rows[0]["MotherEmailid"] + "</td><td style='font-weight:bold;width:25%'>Mobile No</td><td >" + FatherDT.Rows[0]["MotherMobno"] + "</td></tr>");
        sb.Append("<tr><td style='font-weight:bold;width:25%'>Occupation</td><td style='width:25%'>" + FatherDT.Rows[0]["MotherOccupation"] + "</td><td style='font-weight:bold;width:25%'>Annual Income</td><td>" + FatherDT.Rows[0]["MotherIncome"] + "</td></tr>");


        // sb.Append("<tr><td style='font-weight:bold;'>Highest Qualification</td><td>" + MotherDT.Rows[0]["Qualification"] + "</td><td style='font-weight:bold;'>Annual Income</td><td>" + MotherDT.Rows[0]["Income"] + "</td></tr>");
        //sb.Append("<tr><td style='font-weight:bold;'>Occupation</td><td>" + MotherDT.Rows[0]["Occupation"] + "</td><td style='font-weight:bold;'>Employer Name</td><td>" + MotherDT.Rows[0]["Year"] + "</td></tr>");
        //sb.Append("<tr><td style='font-weight:bold;'>Office Address</td><td colspan='3'>" + MotherDT.Rows[0]["OfficeAddress"].ToString().ToUpper() + "</td></tr>");

        sb.Append("</Table>");


        DataTable MotherDocumentDT = operation.GetTable4Command(string.Format(@"Select
case when AadharCard!='' then 'yes' when AadharCard='' then ''  end AadharCard ,
case when AddressPath!='' then 'yes' when AddressPath='' then ''  end AddressPath 
from tbl_MotherDetails where StudentUserID='{0}' ", ID));

        //sb.Append("<div style='    margin-top: 26px;'></div>");
        //sb.Append("<h3 style='  margin-top: -1px;color:red;'><u>Mother Documents Submitted: </u></h3>");

        //sb.Append("<Table border='1' cellspacing='0' cellpadding='4' style='margin-top: -15px;font-size:10.5pt; font-family:calibri; width:100%;background:white;' align='center' >");
        //sb.Append("<tr><td style='font-weight:bold;'>Aadhar Card No</td><td>" + MotherDocumentDT.Rows[0]["AadharCard"] + "</td><td style='font-weight:bold;'>Address Proof</td><td>" + MotherDocumentDT.Rows[0]["AddressPath"] + "</td></tr>");

        //sb.Append("</Table>");


        // //sb.Append("<tr><td style='font-weight:bold;' colspan='4'>Personal Details :</td></tr>");
        //// sb.Append("<tr><td style='font-weight:bold;'>Name</td><td colspan='3'>" + MotherName + "</td></tr>");
        // sb.Append("<tr><td style='font-weight:bold;'>Decesed</td><td>" + MotherDT.Rows[0]["DeceseText"] + "</td><td style='font-weight:bold;'>Relation With Child</td><td>" + MotherDT.Rows[0]["RelText"] + "</td></tr>");
        // sb.Append("<tr><td style='font-weight:bold;'>Age</td><td>" + MotherDT.Rows[0]["Age"] + "</td><td style='font-weight:bold;'>Martial Status</td><td>" + MotherDT.Rows[0]["MarText"] + "</td></tr>");
        // sb.Append("<tr><td style='font-weight:bold;'>Contact No</td><td>" + MotherDT.Rows[0]["Mobile"] + "</td><td style='font-weight:bold;'>Email</td><td>" + MotherDT.Rows[0]["Email"] + "</td></tr>");
        // sb.Append("<tr><td style='font-weight:bold;' colspan='4'>Educational Details :</td></tr>");

        // sb.Append("<tr><td style='font-weight:bold;'>Institute Name</td><td>" + MotherDT.Rows[0]["Isntitute"] + "</td><td style='font-weight:bold;'>Institute City</td><td>" + MotherDT.Rows[0]["City"] + "</td></tr>");
        // sb.Append("<tr><td style='font-weight:bold;'>SSC From</td><td>" + MotherDT.Rows[0]["School"] + "</td><td style='font-weight:bold;'>Passing Year</td><td>" + MotherDT.Rows[0]["Year"] + "</td></tr>");
        // sb.Append("<tr><td style='font-weight:bold;' colspan='4'>Employment Details :</td></tr>");

        // sb.Append("<tr><td colspan='2'></td></tr>");

        // sb.Append("<tr><td style='font-weight:bold;' colspan='4'>Document Submitted :</td></tr>");
        // sb.Append("<tr><td style='font-weight:bold;'>Aadhar No</td><td colspan='3'>" + MotherDT.Rows[0]["AadharCardNo"] + "</td></tr>");
        // sb.Append("<tr><td style='font-weight:bold;'>Address Proof</td><td colspan='3'>" + MotherDT.Rows[0]["AddressProof"] + "</td></tr>");


        #endregion Mother Details
        #region SIBLING DETAILS
        DataTable BrotherDT = operation.GetTable4Command(string.Format(@"select  case when IsSiblingstudent='3' then 'Yes' else 'No' end IsBrother	,brotherclass,	sisterclass,brothername,sistername,
Sibling3class,Sibling3name from tbl_ApplicantDetails where StudentUserID='{0}' ", ID));

        sb.Append("<h3 style='color:red;'><u>SIBLING DETAILS: </u></h3>");
        //sb.Append("<div align='center' style='margin-bottom: 10px;'><b> Status: " + BrotherDT.Rows[0]["IsBrother"] + "</b></div>");


        string bclass = "", sClass = "";

        if (BrotherDT.Rows[0]["brotherclass"] == "0") { bclass = ""; }
        if (BrotherDT.Rows[0]["Sisterclass"] == "0") { sClass = ""; }

        sb.Append("<Table border='1' cellspacing='0' cellpadding='4' style='font-size:10.5pt; font-family:calibri; width:100%;background:white;' align='center' >");

        sb.Append("<tr><td style='font-weight:bold; width:11%;'>Brother/Sister Name</td><td style='width:40%;'>" + BrotherDT.Rows[0]["brotherName"] + " </td><td style='font-weight:bold; width:10%;'>Class</td><td style='width:40%;'>" + BrotherDT.Rows[0]["brotherclass"] + "</td></tr>");
        sb.Append("<tr><td style='font-weight:bold; width:11%;'>Brother/Sister Name</td><td style='width:40%;'>" + BrotherDT.Rows[0]["sisterName"] + "  </td><td style='font-weight:bold; width:10%;'>Class</td><td style='width:40%;'>" + BrotherDT.Rows[0]["sisterclass"] + "</td></tr>");
        sb.Append("<tr><td style='font-weight:bold; width:11%;'>Brother/Sister Name</td><td style='width:40%;'>" + BrotherDT.Rows[0]["Sibling3name"] + "</td><td style='font-weight:bold; width:10%;'>Class</td><td style='width:40%;'>" + BrotherDT.Rows[0]["Sibling3class"] + "</td></tr>");


        sb.Append("</Table>");

        #endregion


        sb.Append("<h3 style='color:red;'><u>Declaration By Guardian:</u></h3>");

        sb.Append("<Table border='1' cellspacing='0' cellpadding='4' style='font-size:10.5pt; font-family:calibri; width:100%;background:white;' align='center' >");
        sb.Append(@"<tr><td style='font-weight:bold; font-size: 11.5pt;'> <p align='justify'> Dear Manager,<br/>
&emsp;&emsp;&emsp;&emsp;We wish to apply for an admission  for the Academic year 2023-2024 for 
Mst. / Miss ________________________________________________who is my child / ward. We have supplied the information requested in the attached form. 
We declare that it is true and accurate. We agree that, if it is later discovered that any information has been suppressed or found to be incorrect, this application may be rejected and could lead to termination from the school. 
We fully appreciate the fact that acceptance of this application is left entirely to the discretion of the school authorities and does not in any way guarantee admission. 
We hereby state that signing this application form implies unconditional acceptance of all the school's admission procedures and process rules, regulations and fees in force. 
We are conscious of and acknowledge the Constitutional Rights of the Management to administer this minority education institution according to their choice, and accept their decision on admissions, favourable or otherwise, as final and binding.
We further accept that trying to bring influence in any form or from any quarter shall summarily disqualify candidate. 
We have taken note of the long-standing stated policy of the school banning donation linked with admission. 
</p> <p align='right' style='font-weight:bold;'> <b>Your Faithfully,</b> </p>
<p  align='left' style='font-weight:bold;'> <b>Place:</b> </p>
<p align='left'>  <span><b>Date</b></span> &emsp;&emsp;&emsp;&emsp; &emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;<span><b>Signature of Father</b></span>&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;<span><b>Signature of Mother</b></span></p></td>");

        //if (System.IO.File.Exists(HttpContext.Current.Server.MapPath(Convert.ToString(applicantFatherimg))))
        //{
        //    sb.Append("<Td style='  text-align: center;  width: 18%;margin:0px;'><img style='width:85px; margin:0px; height:80px;' src=\"" + operation.MakeImageSrcData(HttpContext.Current.Server.MapPath(Convert.ToString(applicantFatherimg))) + "\"/> </br></br> Family&#39;s Photo </td>");
        //}
        //else {
        //    sb.Append("<Td style='  text-align: center;  width: 18%;margin:0px;'> </br></br> Family&#39;s Photo </td>");

        //}          

        sb.Append("</tr></Table>");
        sb.Append("<h3 style='color:red;'><u>Please Note:</u></h3>");
        sb.Append("<Table border='1' cellspacing='0' cellpadding='4' style='font-size:10.5pt; font-family:calibri; width:100%;background:white;' align='center' >");
        sb.Append(@"<tr><td style='font-weight:bold; font-size: 11.5pt;'> <p align='justify'> 
1.  There are NO DONATION LINKED ADMISSIONS. Beware of Unscrupulous/ Intermediaries/ Middle men/ Dalals who, for their personal gains, offer to intervene on your behalf. You could be deprived both of admission for your child as well as your hard earned money.<br/>
2.  In order to tackle the menace of intermediaries taking advantage of gullible parents, any attempt to bring influence will disqualify candidate. Your bringing to the notice our Vigilance cell, any information that will help us keep the admission process free intermediaries, will be kept confidential and will not jeopardise your child's admission. <br/>
3.  On account of inadequate schools the number of applications that we receive are well in excess of the number of children that we admit. Therefore results in disappointment to all who cannot be accommodated. While we do understand your concerns as a s parents, we trust you will appreciate our constraints in case your child is not admitted. After announcement of the admissions (as all seats would be filled up ). It would not be of any help to seek an appointment to put forward your case for special consideration. Your cooperation and understanding would be appreciated.<br/>
4.  Please don't give money to any person. The details of fees are given to you which should be paid in the school office and a receipt will be obtained for the same. <br/>
5.  The candidate will be selected based on the interaction with Parents and candidate by the Principal or one delegated by the same. <br/>
  </p></td>");
        sb.Append("</tr></Table>");
        #endregion  htmlstart
        
        //using (StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("reportfiles/") + "/" + FileName + ".html", false))
        using (StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../OnlineAdmission/reportfiles/") + "/" + FileName + ".html", false))
        {
            sw.WriteLine(sb);
            sw.Close();
            sb = null;
        }
    }
}