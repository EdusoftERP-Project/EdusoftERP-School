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
public partial class OnlineAdmission_newpagestudentrejectedreport : System.Web.UI.Page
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
    public static List<BusinessEntities> GetStudents(string Type, string Class, string startdate, string enddate, string Stream)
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


        if (Class == "0" )
        {
            strQuery = string.Format(@"Select a.StudentUserID,a.LastName+' '+FirstName+' '+FatherName Name,a.FatherEmailid studentemailid, convert(varchar, a.createdon, 103) createdon,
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
when a.Class='16' then 'SR.KG'
when a.Class='17' then 'XI- COMMERCE'
when a.Class='18' then 'XII-COMMERCE'
end class,   a.TeliNo from tbl_ApplicantDetails a,tblStudentUser b--,tbl_FatherDetails c 
where b.UserID=a.StudentUserID  and ProfileStatus=4 {2} and b.isrejected=1  order by StudentUserID", Class, Type, condition);
        }
        else if (Class != "0" )
        {
            strQuery = string.Format(@"Select a.StudentUserID,a.LastName+' '+FirstName+' '+FatherName Name,a.FatherEmailid studentemailid, convert(varchar, a.createdon, 103) createdon, 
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
when a.Class='16' then 'SR.KG'
when a.Class='17' then 'XI- COMMERCE'
when a.Class='18' then 'XII-COMMERCE'
end class,   a.TeliNo from tbl_ApplicantDetails a,tblStudentUser b--,tbl_FatherDetails c 
where b.UserID=a.StudentUserID  and ProfileStatus=4 and Class='{0}' {2} and b.isrejected=1 order by StudentUserID", Class, Type, condition);
        }
      
        DataTable dt = operation.GetTable4Command(strQuery);

        if (dt.Rows.Count > 0)
        {
            foreach (DataRow rr in dt.Rows)
            {
                BusinessEntities bs = new BusinessEntities();
                bs.StudentCode = Convert.ToString(rr["StudentUserID"]);
                bs.Name = Convert.ToString(rr["Name"]);
                bs.FatherMail = Convert.ToString(rr["studentemailid"]);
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
    public static List<BusinessEntities> GetStudents1(string Type, string Class, string Stream)
    {
        string strResult = "", strQuery = "", condition = "";
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();

        DateTime datestart = new DateTime();
        DateTime dateend = new DateTime();

        if (Class == "0" )
        {
            strQuery = string.Format(@"Select a.StudentUserID,a.LastName+' '+FirstName+' '+FatherName Name,a.FatherEmailid studentemailid, convert(varchar, a.createdon, 103) createdon,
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
when a.Class='16' then 'SR.KG'
when a.Class='17' then 'XI- COMMERCE'
when a.Class='18' then 'XII-COMMERCE'
end class,  a.TeliNo from tbl_ApplicantDetails a,tblStudentUser b--,tbl_FatherDetails c 
where b.UserID=a.StudentUserID and ProfileStatus=4 and b.isrejected=1  order by StudentUserID", Class, Type, condition);
        }
        else if (Class != "0")
        {
            strQuery = string.Format(@"Select a.StudentUserID,a.LastName+' '+FirstName+' '+FatherName Name,a.FatherEmailid studentemailid, convert(varchar, a.createdon, 103) createdon,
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
when a.Class='16' then 'SR.KG'
when a.Class='17' then 'XI- COMMERCE'
when a.Class='18' then 'XII-COMMERCE'
end class,  a.TeliNo from tbl_ApplicantDetails a,tblStudentUser b--,tbl_FatherDetails c 
where b.UserID=a.StudentUserID  and ProfileStatus=4 and Class='{0}' and b.isrejected=1 order by StudentUserID", Class, Type, condition);
        }
    
        DataTable dt = operation.GetTable4Command(strQuery);

        if (dt.Rows.Count > 0)
        {
            foreach (DataRow rr in dt.Rows)
            {
                BusinessEntities bs = new BusinessEntities();
                bs.StudentCode = Convert.ToString(rr["StudentUserID"]);
                bs.Name = Convert.ToString(rr["Name"]);
                bs.FatherMail = Convert.ToString(rr["studentemailid"]);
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

        StringBuilder sb = new StringBuilder();

        string document1 = "", document2 = "", document3 = "", document4 = "", document5 = "", document6 = "";

        DataTable orgdt = operation.GetTable4Command("Select * from tblOrgMaster");

        DataTable ApplicantDT = operation.GetTable4Command(string.Format(@"Select *,case When Nationality='1' then 'Indian' else 'Other' end NationText,
Convert(varchar,DOB,103)'BithDate',case When ISSpecial='1' then 'YES' else 'NO' end Special from tbl_ApplicantDetails where StudentUserID='{0}' ", ID));

        string applicantimg = operation.ExecuteScalar4Command(string.Format(@"Select ApplicantPhoto from tbl_ApplicantDetails where StudentUserID='{0}' ", ID));

        string Motherphoto = operation.ExecuteScalar4Command(string.Format(@"Select MotherPhoto from tbl_fatherdetails where StudentUserID='{0}' ", ID));
        string Fatherphoto = operation.ExecuteScalar4Command(string.Format(@"Select FatherPhoto from tbl_fatherdetails where StudentUserID='{0}' ", ID));

        applicantimg = applicantimg.Substring(3, applicantimg.Length - 3);
        Motherphoto = Motherphoto.Substring(3, Motherphoto.Length - 3);
        Fatherphoto = Fatherphoto.Substring(3, Fatherphoto.Length - 3);

        sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
        sb.Append("<BR>");
        sb.Append("<header valign='top'>");
        sb.Append("<Table border='0' cellspacing='0' cellpadding='0' style='font-size:10.5pt; font-family:calibri; width:100%;background:white;' align='center' >");
        sb.Append("<Tr><Td align='left' rowspan='4'>");
        {
            sb.Append("<img style='width:85px; height:80px;' src=\"" + operation.MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/logo.png")) + "\"/></td>");
            sb.Append(@"<Td align='left' style='margin:0px; '>
                    <font style='font-size:13.0pt;text-align:center; font-family:book-antiqua; marin:0px;font-weight:bold; color:blue; padding-left:20px; text-transform: capitalize'> SMT. KAMALADEVI GAURIDUTT MITTAL,</br><span style='font-weight:bold; padding-left:20px;'> COLLEGE OF ARTS & COMMERCE </span></font></Td><td rowspan='4' align='left'>&nbsp;<img style=' width:85px; height:80px;' id='img_" + ApplicantDT.Rows[0]["StudentUserID"] + "' src=\"" + HttpContext.Current.Server.MapPath(Convert.ToString(applicantimg)) + "\"/></td>");
            sb.Append("<tr><Td align='left' style='word-wrap: break-word; margin-top:0px; font-family:book-antiqua; padding-left:20px;'>" + Convert.ToString(orgdt.Rows[0]["address"]) + "</Td></Tr>");
            sb.Append("<tr><Td align='left' style='word-wrap: break-word; margin-top:0px; font-family:book-antiqua; padding-left:20px;'>Phone No: " + Convert.ToString(orgdt.Rows[0]["telephoneno"]) + "</Td></Tr>");
        }
        sb.Append("</td></tr></Table><br />");
        sb.Append("<Table border='1' cellspacing='0' cellpadding='4' style='font-size:10.5pt; font-family:calibri; width:15%;background:white;height: 25px' align='right' >");
        sb.Append("<Tr><Td align='left'></td>");
        sb.Append("</tr></Table>");

        sb.Append("<Table border='0' cellspacing='0' cellpadding='0' style='font-size:10.5pt; font-family:calibri; width:100%;background:white;' align='center' >");
        //  sb.Append("<Tr><Td align='left'></td>"); 
        sb.Append("<Tr><Td align='left'><span style='font-weight:bold;'>Form No:</span> KGMOA" + ApplicantDT.Rows[0]["StudentUserID"] + "</td><Td align='center'><span  style='font-weight:bold;'>Application ID:</span> OA" + ApplicantDT.Rows[0]["StudentUserID"] + "</td><Td align='right''><span style='font-weight:bold;'>Academic Year:</span> " + ApplicantDT.Rows[0]["academicyear"] + "</td>");
        sb.Append("</tr></Table>");
        sb.Append("</header>");

        sb.Append("<h3 style='color:red;'><b><u>APPLICANT DETAILS: </u></b></h3>");
        #region Applicant Details

        string Name = Convert.ToString(ApplicantDT.Rows[0]["LastName"].ToString() + ' ' + ApplicantDT.Rows[0]["FirstName"].ToString() + ' ' + ApplicantDT.Rows[0]["FatherName"].ToString());
        string PerAddr = Convert.ToString(ApplicantDT.Rows[0]["PerFlat"].ToString() + ' ' + ApplicantDT.Rows[0]["PerStreet"].ToString() + ' ' + ApplicantDT.Rows[0]["PerLocality"].ToString() + ' ' +
            ApplicantDT.Rows[0]["PerArea"].ToString() + ' ' + ApplicantDT.Rows[0]["PerCity"].ToString() + ' ' + ApplicantDT.Rows[0]["PerCode"].ToString() + ' ' + ApplicantDT.Rows[0]["PerState"].ToString()).ToUpper();

        string CurAddr = Convert.ToString(ApplicantDT.Rows[0]["CurFlat"].ToString() + ' ' + ApplicantDT.Rows[0]["CurStreet"].ToString() + ' ' + ApplicantDT.Rows[0]["CurLocality"].ToString() + ' ' +
                ApplicantDT.Rows[0]["CurArea"].ToString() + ' ' + ApplicantDT.Rows[0]["CurCity"].ToString() + ' ' + ApplicantDT.Rows[0]["CurCode"].ToString() + ' ' + ApplicantDT.Rows[0]["CurState"].ToString()).ToUpper();

        sb.Append("<Table border='1' cellspacing='0' cellpadding='4' style='font-size:10.5pt; font-family:calibri; width:100%;background:white;' align='center' >");
        sb.Append("<tr><td style='font-weight:bold;'>Student Name</td><td colspan='3'>" + Name.ToString().ToUpper() + "</td></tr>");
        sb.Append("<tr><td style='font-weight:bold;'>Gender</td><td>" + ApplicantDT.Rows[0]["Gender"].ToString().ToUpper() + "</td><td style='font-weight:bold;'>Nationality</td><td>" + ApplicantDT.Rows[0]["NationText"].ToString().ToUpper() + "</td></tr>");
        sb.Append("<tr><td style='font-weight:bold;'>Class & Stream</td><td>" + ApplicantDT.Rows[0]["Class"].ToString().ToUpper() + " - " + ApplicantDT.Rows[0]["stream"].ToString().ToUpper() + "</td><td style='font-weight:bold;'>Specialization Subject</td><td>" + ApplicantDT.Rows[0]["specialize"].ToString().ToUpper() + "</td></tr>");
        sb.Append("<tr><td style='font-weight:bold;'>Date of Birth</td><td>" + ApplicantDT.Rows[0]["BithDate"] + "</td><td style='font-weight:bold;'>Blood Group</td><td>" + ApplicantDT.Rows[0]["BloodGroup"].ToString().ToUpper() + "</td></tr>");
        sb.Append("<tr><td style='font-weight:bold;'>Current Address</td><td colspan='3'>" + PerAddr.ToString().ToUpper() + "</td></tr>");
        sb.Append("<tr><td style='font-weight:bold;'>Native Address</td><td colspan='3'>" + CurAddr.ToString().ToUpper() + "</td></tr>");
        sb.Append("<tr><td style='font-weight:bold;'>Religion</td><td>" + ApplicantDT.Rows[0]["Religion"].ToString().ToUpper() + "</td><td style='font-weight:bold;'>Caste</td><td>" + ApplicantDT.Rows[0]["Caste"].ToString().ToUpper() + "</td></tr>");
        sb.Append("<tr><td style='font-weight:bold;'>Sub Cast</td><td>" + ApplicantDT.Rows[0]["SubCast"].ToString().ToUpper() + "</td><td style='font-weight:bold;'>Category</td><td>" + ApplicantDT.Rows[0]["Category"].ToString().ToUpper() + "</td></tr>");
        sb.Append("<tr><td style='font-weight:bold;'>Mother Tongue</td><td>" + ApplicantDT.Rows[0]["Language"].ToString().ToUpper() + "</td><td style='font-weight:bold;'>E-Mail ID</td><td>" + ApplicantDT.Rows[0]["studentemailid"] + "</td></tr>");
        sb.Append("<tr><td style='font-weight:bold;'>Contact No.</td><td>" + ApplicantDT.Rows[0]["TeliNo"] + "</td><td style='font-weight:bold;'>Aadhar Card No.</td><td>" + ApplicantDT.Rows[0]["AadharCard"] + "</td></tr>");

        sb.Append("<tr><td style='font-weight:bold;'>Place Of Birth</td><td>" + ApplicantDT.Rows[0]["PlaceofBirth"].ToString().ToUpper() + "</td><td style='font-weight:bold;'></td><td></td></tr>");
        sb.Append("<tr><td style='font-weight:bold; color:red;' colspan='4'>Documents Submitted :</td></tr>");
        if (ApplicantDT.Rows[0]["ApplicantPhoto"].ToString() != "")
        {
            if (ApplicantDT.Rows[0]["ApplicantPhoto"].ToString() != "")
            {
                document1 = "Yes";
            }
            else
            {
                document1 = "";
            }
        }

        if (ApplicantDT.Rows[0]["FamilyPhoto"].ToString() != "")
        {
            if (ApplicantDT.Rows[0]["FamilyPhoto"].ToString() != "")
            {
                document2 = "Yes";
            }
            else
            {
                document2 = "";
            }
        }

        if (ApplicantDT.Rows[0]["aadharcardback"].ToString() != "")
        {
            if (ApplicantDT.Rows[0]["aadharcardback"].ToString() != "")
            {
                document3 = "Yes";
            }
            else
            {
                document3 = "";
            }
        }

        if (ApplicantDT.Rows[0]["BirthCertificate"].ToString() != "")
        {
            if (ApplicantDT.Rows[0]["BirthCertificate"].ToString() != "")
            {
                document4 = "Yes";
            }
            else
            {
                document4 = "";
            }
        }

        if (ApplicantDT.Rows[0]["ClassCertificate"].ToString() != "")
        {
            if (ApplicantDT.Rows[0]["ClassCertificate"].ToString() != "")
            {
                document5 = "Yes";
            }
            else
            {
                document5 = "";
            }
        }

        if (ApplicantDT.Rows[0]["DisablityCertificate"].ToString() != "")
        {
            if (ApplicantDT.Rows[0]["DisablityCertificate"].ToString() != "")
            {
                document6 = "Yes";
            }
            else
            {
                document6 = "";
            }
        }

        sb.Append("<tr><td style='font-weight:bold;'>Applicant Photo</td><td>" + document1 + "</td><td style='font-weight:bold;'>Birth Certificate</td><td>" + document4 + "</td></tr>");
        sb.Append("<tr><td style='font-weight:bold;'>Aadhar Crad Front</td><td>" + document2 + "</td><td style='font-weight:bold;'>Aadhar Crad Back</td><td>" + document3 + "</td></tr>");
        sb.Append("<tr><td style='font-weight:bold;'>Marksheet</td><td>" + document5 + "</td><td style='font-weight:bold;'>Caste Certificate</td><td>" + document6 + "</td></tr>");
        sb.Append("</Table>");

        #endregion Applicant Details

        DataTable FatherDT = operation.GetTable4Command(string.Format(@"Select *,case when Decesed='1' then 'NO' else 'YES' end 'DeceseText',
case when relation='1' then 'Father' else 'Guardian' end 'RelText',case when Married='1' then 'Married' else 'Single' end 'MarText' from tbl_FatherDetails where StudentUserID='{0}' ", ID));

        sb.Append("<h3 style='color:red;'><b><u>PARENTS DETAILS: </u></b></h3>");
        #region Father Details

        string FatherName = Convert.ToString(FatherDT.Rows[0]["Name"].ToString() + ' ' + FatherDT.Rows[0]["LastName"].ToString());

        sb.Append("<Table border='1' cellspacing='0' cellpadding='4' style='font-size:10.5pt; font-family:calibri; width:100%;background:white;' align='center' >");
        sb.Append("<tr><td style='font-weight:bold;'>Father Name</td><td colspan='3'>" + FatherName.ToString().ToUpper() + "</td></tr>");
        sb.Append("<tr><td style='font-weight:bold;'>Age</td><td>" + FatherDT.Rows[0]["Age"] + "</td><td style='font-weight:bold;'>Mobile No.</td><td>" + FatherDT.Rows[0]["Mobile"] + "</td></tr>");
        sb.Append("<tr><td style='font-weight:bold;'>E-Mail ID</td><td>" + FatherDT.Rows[0]["Email"] + "</td><td style='font-weight:bold;'>Occupation</td><td>" + FatherDT.Rows[0]["Occupation"].ToString().ToUpper() + "</td></tr>");
        sb.Append("<tr><td style='font-weight:bold;'>Annual Income</td><td>" + FatherDT.Rows[0]["Income"].ToString().ToUpper() + "</td><td style='font-weight:bold;'>Dependants</td><td>" + FatherDT.Rows[0]["Dependent"].ToString().ToUpper() + "</td></tr>");
        sb.Append("<tr><td style='font-weight:bold;'>Mother Name</td><td>" + FatherDT.Rows[0]["mothername"].ToString().ToUpper() + " " + FatherDT.Rows[0]["motherlastname"].ToString().ToUpper() + "</td><td style='font-weight:bold;'>Age</td><td>" + FatherDT.Rows[0]["motherlastage"] + "</td></tr>");
        //sb.Append("<tr><td style='font-weight:bold;' colspan='4'>Educational Details :</td></tr>");
        //sb.Append("<tr><td style='font-weight:bold;'>Highest Qualification</td><td>" + FatherDT.Rows[0]["Qualification"] + "</td><td colspan='2'></td></tr>");
        //sb.Append("<tr><td style='font-weight:bold;'>Institute Name</td><td>" + FatherDT.Rows[0]["Isntitute"] + "</td><td style='font-weight:bold;'>Institute City</td><td>" + FatherDT.Rows[0]["City"] + "</td></tr>");
        //sb.Append("<tr><td style='font-weight:bold;'>SSC From</td><td>" + FatherDT.Rows[0]["School"] + "</td><td style='font-weight:bold;'>Passing Year</td><td>" + FatherDT.Rows[0]["Year"] + "</td></tr>");
        sb.Append("<tr><td style='font-weight:bold; color:red;' colspan='4'>Parents Documents Details :</td></tr>");
        sb.Append("<tr><td style='font-weight:bold;'>Aadhar Card No.</td><td>" + FatherDT.Rows[0]["AadharCardNo"] + "</td><td style='font-weight:bold;'>Address Proof</td><td>" + FatherDT.Rows[0]["AddressProof"] + "</td></tr>");
        sb.Append("</Table>");

        #endregion Father Details

        sb.Append("<h3 style='color:red;'><b><u>SIBLING DETAILS: </u></b></h3>");
        #region Sibling Details

        // string FatherName = Convert.ToString(FatherDT.Rows[0]["Name"].ToString() + ' ' + FatherDT.Rows[0]["LastName"].ToString());

        sb.Append("<Table border='1' cellspacing='0' cellpadding='4' style='font-size:10.5pt; font-family:calibri; width:100%;background:white;' align='center' >");
        sb.Append("<tr><td style='font-weight:bold;'>Brother Name</td><td>" + FatherDT.Rows[0]["brothername"].ToString().ToUpper() + "</td><td style='font-weight:bold;'>Class</td><td>" + FatherDT.Rows[0]["BrotherNO"].ToString().ToUpper() + "</td></tr>");
        sb.Append("<tr><td style='font-weight:bold;'>Sister Name</td><td>" + FatherDT.Rows[0]["sistername"].ToString().ToUpper() + "</td><td style='font-weight:bold;'>Class</td><td>" + FatherDT.Rows[0]["SisterNO"].ToString().ToUpper() + "</td></tr>");
        sb.Append("</Table>");

        #endregion Sibling Details


        sb.Append("<h3 style='color:red;'><b><u>Select/Opted Paper Section: </u></b></h3>");
        #region Paper Section
        //  string b = ApplicantDT.Rows[0]["CourseName"];

        //string[] a = ApplicantDT.Rows[0]["CourseName"].Split('/');

        string[] a = (ApplicantDT.Rows[0]["CourseName"].ToString()).Split('/');

        // string FatherName = Convert.ToString(FatherDT.Rows[0]["Name"].ToString() + ' ' + FatherDT.Rows[0]["LastName"].ToString());

        sb.Append("<Table border='1' cellspacing='0' cellpadding='4' style='font-size:10.5pt; font-family:calibri; width:100%;background:white;' align='center' >");
        int count = 1;
        int countpp = 2;
        int pp = 1;
        for (int p = 0; p < a.Length - 1; p++)
        {
            sb.Append("<tr><td colspan='1'> " + count + "-" + a[p] + "</td><td colspan='1'> " + countpp + "-" + a[pp] + "</td></tr>");
            count = count + 2;
            countpp = countpp + 2;
            pp = pp + 2;
            p = p + 1;
        }

        //sb.Append("<tr><td style='font-weight:bold;'>Sister Name</td><td>" + FatherDT.Rows[0]["sistername"].ToString().ToUpper() + "</td><td style='font-weight:bold;'>Class</td><td>" + FatherDT.Rows[0]["SisterNO"].ToString().ToUpper() + "</td></tr>");
        sb.Append("</Table>");

        #endregion Paper Section






        sb.Append("<h3 style='color:red;'><b><u>Education Details Section: </u></b></h3>");

        #region Education Details

        //  string FatherName1 = Convert.ToString(FatherDT.Rows[0]["Name"].ToString() + ' ' + FatherDT.Rows[0]["LastName"].ToString());

        sb.Append("<Table border='1' cellspacing='0' cellpadding='4' style='font-size:10.5pt; font-family:calibri; width:100%;background:white;' align='center' >");
        sb.Append("<tr><td style='font-weight:bold;'>Name Of Examination</td><td style='font-weight:bold;'>Name Of Board/University</td><td style='font-weight:bold;'>Name Of School/College</td><td style='font-weight:bold;'>Date Of Passing</td><td style='font-weight:bold;'>Seat No.</td><td style='font-weight:bold;'>Certificate No.</td><td style='font-weight:bold;'>Grade/Marks Obtained</td><td style='font-weight:bold;'>Out Of</td></tr>");
        if (ApplicantDT.Rows[0]["Class"].ToString() == "11")
        {
            sb.Append("<tr><td>" + ApplicantDT.Rows[0]["Name_Of_SSC_Examination"] + "</td><td>" + ApplicantDT.Rows[0]["SSC_BoardandUniversity"] + "</td><td>" + ApplicantDT.Rows[0]["SSC_SchoolandCollge"] + "</td><td>" + ApplicantDT.Rows[0]["SSC_Passing"] + "</td><td>" + ApplicantDT.Rows[0]["SSC_Seat_No"] + "</td><td>" + ApplicantDT.Rows[0]["SSC_Certicate_No"] + "</td><td>" + ApplicantDT.Rows[0]["SSC_GradeandMarksObtained"] + "</td><td>" + ApplicantDT.Rows[0]["SSC_Out_Of"] + "</td></tr>");
        }
        else if (ApplicantDT.Rows[0]["Class"].ToString() == "13")
        {
            sb.Append("<tr><td>" + ApplicantDT.Rows[0]["Name_Of_SSC_Examination"] + "</td><td>" + ApplicantDT.Rows[0]["SSC_BoardandUniversity"] + "</td><td>" + ApplicantDT.Rows[0]["SSC_SchoolandCollge"] + "</td><td>" + ApplicantDT.Rows[0]["SSC_Passing"] + "</td><td>" + ApplicantDT.Rows[0]["SSC_Seat_No"] + "</td><td>" + ApplicantDT.Rows[0]["SSC_Certicate_No"] + "</td><td>" + ApplicantDT.Rows[0]["SSC_GradeandMarksObtained"] + "</td><td>" + ApplicantDT.Rows[0]["SSC_Out_Of"] + "</td></tr>");
            sb.Append("<tr><td>" + ApplicantDT.Rows[0]["Name_Of_FYJC_Examination"] + "</td><td>" + ApplicantDT.Rows[0]["FYJC_BoardandUniversity"] + "</td><td>" + ApplicantDT.Rows[0]["FYJC_SchoolandCollge"] + "</td><td>" + ApplicantDT.Rows[0]["FYJC_Passing"] + "</td><td>" + ApplicantDT.Rows[0]["FYJC_Seat_No"] + "</td><td>" + ApplicantDT.Rows[0]["FYJC_Certicate_No"] + "</td><td>" + ApplicantDT.Rows[0]["FYJC_GradeandMarksObtained"] + "</td><td>" + ApplicantDT.Rows[0]["FYJC_Out_Of"] + "</td></tr>");
        }
        else if (ApplicantDT.Rows[0]["Class"].ToString() == "13")
        {
            sb.Append("<tr><td>" + ApplicantDT.Rows[0]["Name_Of_SSC_Examination"] + "</td><td>" + ApplicantDT.Rows[0]["SSC_BoardandUniversity"] + "</td><td>" + ApplicantDT.Rows[0]["SSC_SchoolandCollge"] + "</td><td>" + ApplicantDT.Rows[0]["SSC_Passing"] + "</td><td>" + ApplicantDT.Rows[0]["SSC_Seat_No"] + "</td><td>" + ApplicantDT.Rows[0]["SSC_Certicate_No"] + "</td><td>" + ApplicantDT.Rows[0]["SSC_GradeandMarksObtained"] + "</td><td>" + ApplicantDT.Rows[0]["SSC_Out_Of"] + "</td></tr>");
            sb.Append("<tr><td>" + ApplicantDT.Rows[0]["Name_Of_FYJC_Examination"] + "</td><td>" + ApplicantDT.Rows[0]["FYJC_BoardandUniversity"] + "</td><td>" + ApplicantDT.Rows[0]["FYJC_SchoolandCollge"] + "</td><td>" + ApplicantDT.Rows[0]["FYJC_Passing"] + "</td><td>" + ApplicantDT.Rows[0]["FYJC_Seat_No"] + "</td><td>" + ApplicantDT.Rows[0]["FYJC_Certicate_No"] + "</td><td>" + ApplicantDT.Rows[0]["FYJC_GradeandMarksObtained"] + "</td><td>" + ApplicantDT.Rows[0]["FYJC_Out_Of"] + "</td></tr>");
            sb.Append("<tr><td>" + ApplicantDT.Rows[0]["Name_Of_HSC_Examination"] + "</td><td>" + ApplicantDT.Rows[0]["HSC_BoardandUniversity"] + "</td><td>" + ApplicantDT.Rows[0]["HSC_SchoolandCollge"] + "</td><td>" + ApplicantDT.Rows[0]["HSC_Passing"] + "</td><td>" + ApplicantDT.Rows[0]["HSC_Seat_No"] + "</td><td>" + ApplicantDT.Rows[0]["HSC_Certicate_No"] + "</td><td>" + ApplicantDT.Rows[0]["HSC_GradeandMarksObtained"] + "</td><td>" + ApplicantDT.Rows[0]["HSC_Out_Of"] + "</td></tr>");
        }
        else if (ApplicantDT.Rows[0]["Class"].ToString() == "14")
        {
            sb.Append("<tr><td>" + ApplicantDT.Rows[0]["Name_Of_SSC_Examination"] + "</td><td>" + ApplicantDT.Rows[0]["SSC_BoardandUniversity"] + "</td><td>" + ApplicantDT.Rows[0]["SSC_SchoolandCollge"] + "</td><td>" + ApplicantDT.Rows[0]["SSC_Passing"] + "</td><td>" + ApplicantDT.Rows[0]["SSC_Seat_No"] + "</td><td>" + ApplicantDT.Rows[0]["SSC_Certicate_No"] + "</td><td>" + ApplicantDT.Rows[0]["SSC_GradeandMarksObtained"] + "</td><td>" + ApplicantDT.Rows[0]["SSC_Out_Of"] + "</td></tr>");
            sb.Append("<tr><td>" + ApplicantDT.Rows[0]["Name_Of_FYJC_Examination"] + "</td><td>" + ApplicantDT.Rows[0]["FYJC_BoardandUniversity"] + "</td><td>" + ApplicantDT.Rows[0]["FYJC_SchoolandCollge"] + "</td><td>" + ApplicantDT.Rows[0]["FYJC_Passing"] + "</td><td>" + ApplicantDT.Rows[0]["FYJC_Seat_No"] + "</td><td>" + ApplicantDT.Rows[0]["FYJC_Certicate_No"] + "</td><td>" + ApplicantDT.Rows[0]["FYJC_GradeandMarksObtained"] + "</td><td>" + ApplicantDT.Rows[0]["FYJC_Out_Of"] + "</td></tr>");
            sb.Append("<tr><td>" + ApplicantDT.Rows[0]["Name_Of_HSC_Examination"] + "</td><td>" + ApplicantDT.Rows[0]["HSC_BoardandUniversity"] + "</td><td>" + ApplicantDT.Rows[0]["HSC_SchoolandCollge"] + "</td><td>" + ApplicantDT.Rows[0]["HSC_Passing"] + "</td><td>" + ApplicantDT.Rows[0]["HSC_Seat_No"] + "</td><td>" + ApplicantDT.Rows[0]["HSC_Certicate_No"] + "</td><td>" + ApplicantDT.Rows[0]["HSC_GradeandMarksObtained"] + "</td><td>" + ApplicantDT.Rows[0]["HSC_Out_Of"] + "</td></tr>");
            sb.Append("<tr><td>" + ApplicantDT.Rows[0]["Name_Of_FY_Examination"] + "</td><td>" + ApplicantDT.Rows[0]["FY_BoardandUniversity"] + "</td><td>" + ApplicantDT.Rows[0]["FY_SchoolandCollge"] + "</td><td>" + ApplicantDT.Rows[0]["FY_Passing"] + "</td><td>" + ApplicantDT.Rows[0]["FY_Seat_No"] + "</td><td>" + ApplicantDT.Rows[0]["FY_Certicate_No"] + "</td><td>" + ApplicantDT.Rows[0]["FY_GradeandMarksObtained"] + "</td><td>" + ApplicantDT.Rows[0]["FY_Out_Of"] + "</td></tr>");
        }
        else if (ApplicantDT.Rows[0]["Class"].ToString() == "15")
        {
            sb.Append("<tr><td>" + ApplicantDT.Rows[0]["Name_Of_SSC_Examination"] + "</td><td>" + ApplicantDT.Rows[0]["SSC_BoardandUniversity"] + "</td><td>" + ApplicantDT.Rows[0]["SSC_SchoolandCollge"] + "</td><td>" + ApplicantDT.Rows[0]["SSC_Passing"] + "</td><td>" + ApplicantDT.Rows[0]["SSC_Seat_No"] + "</td><td>" + ApplicantDT.Rows[0]["SSC_Certicate_No"] + "</td><td>" + ApplicantDT.Rows[0]["SSC_GradeandMarksObtained"] + "</td><td>" + ApplicantDT.Rows[0]["SSC_Out_Of"] + "</td></tr>");
            sb.Append("<tr><td>" + ApplicantDT.Rows[0]["Name_Of_FYJC_Examination"] + "</td><td>" + ApplicantDT.Rows[0]["FYJC_BoardandUniversity"] + "</td><td>" + ApplicantDT.Rows[0]["FYJC_SchoolandCollge"] + "</td><td>" + ApplicantDT.Rows[0]["FYJC_Passing"] + "</td><td>" + ApplicantDT.Rows[0]["FYJC_Seat_No"] + "</td><td>" + ApplicantDT.Rows[0]["FYJC_Certicate_No"] + "</td><td>" + ApplicantDT.Rows[0]["FYJC_GradeandMarksObtained"] + "</td><td>" + ApplicantDT.Rows[0]["FYJC_Out_Of"] + "</td></tr>");
            sb.Append("<tr><td>" + ApplicantDT.Rows[0]["Name_Of_HSC_Examination"] + "</td><td>" + ApplicantDT.Rows[0]["HSC_BoardandUniversity"] + "</td><td>" + ApplicantDT.Rows[0]["HSC_SchoolandCollge"] + "</td><td>" + ApplicantDT.Rows[0]["HSC_Passing"] + "</td><td>" + ApplicantDT.Rows[0]["HSC_Seat_No"] + "</td><td>" + ApplicantDT.Rows[0]["HSC_Certicate_No"] + "</td><td>" + ApplicantDT.Rows[0]["HSC_GradeandMarksObtained"] + "</td><td>" + ApplicantDT.Rows[0]["HSC_Out_Of"] + "</td></tr>");
            sb.Append("<tr><td>" + ApplicantDT.Rows[0]["Name_Of_FY_Examination"] + "</td><td>" + ApplicantDT.Rows[0]["FY_BoardandUniversity"] + "</td><td>" + ApplicantDT.Rows[0]["FY_SchoolandCollge"] + "</td><td>" + ApplicantDT.Rows[0]["FY_Passing"] + "</td><td>" + ApplicantDT.Rows[0]["FY_Seat_No"] + "</td><td>" + ApplicantDT.Rows[0]["FY_Certicate_No"] + "</td><td>" + ApplicantDT.Rows[0]["FY_GradeandMarksObtained"] + "</td><td>" + ApplicantDT.Rows[0]["FY_Out_Of"] + "</td></tr>");
            sb.Append("<tr><td>" + ApplicantDT.Rows[0]["Name_Of_SY_Examination"] + "</td><td>" + ApplicantDT.Rows[0]["SY_BoardandUniversity"] + "</td><td>" + ApplicantDT.Rows[0]["SY_SchoolandCollge"] + "</td><td>" + ApplicantDT.Rows[0]["SY_Passing"] + "</td><td>" + ApplicantDT.Rows[0]["SY_Seat_No"] + "</td><td>" + ApplicantDT.Rows[0]["SY_Certicate_No"] + "</td><td>" + ApplicantDT.Rows[0]["SY_GradeandMarksObtained"] + "</td><td>" + ApplicantDT.Rows[0]["SY_Out_Of"] + "</td></tr>");
        }




        // sb.Append("<tr><td>" + ApplicantDT.Rows[0]["Name_Of_TY_Examination"] + "</td><td>" + ApplicantDT.Rows[0]["TY_BoardandUniversity"] + "</td><td>" + ApplicantDT.Rows[0]["TY_SchoolandCollge"] + "</td><td>" + ApplicantDT.Rows[0]["TY_Passing"] + "</td><td>" + ApplicantDT.Rows[0]["TY_Seat_No"] + "</td><td>" + ApplicantDT.Rows[0]["TY_Certicate_No"] + "</td><td>" + ApplicantDT.Rows[0]["TY_GradeandMarksObtained"] + "</td><td>" + ApplicantDT.Rows[0]["TY_Out_Of"] + "</td></tr>");



        sb.Append("</Table>");

        #endregion Education Details

        sb.Append("<h3 style='color:red;'><b><u>Declaration By Student: </u></b></h3>");
        #region Declaration By Student

        sb.Append("<Table border='1' cellspacing='0' cellpadding='4' style='font-size:10.5pt; font-family:calibri; width:100%;background:white;' align='center' >");
        sb.Append("<tr><td style='font-weight:bold;'>I hereby declare that, I have read the rules related to admission and the information filled in by me in this form is accurate and true to the best of my knowledge,I will be responsible for any discrepancy arising out of the form signed by me and i understand that,in absence of any document the final admission will not be granted and/or admission will stand cancelled.  </br></br>I am aware of the Maharashtra Prohibition of Ragging Act 1999 and I state that I will abide by all the rules and regulation of said Act.</br></br>Place:</br><span style='padding-right: 75%;'>Date:</span> <span>Signature of Student</span></td></tr>");
        sb.Append("</Table>");
        sb.Append("</tr></Table>");

        #endregion Declaration By Student

        sb.Append("<h3 style='color:red;'><b><u>Declaration by Guardian: </u></b></h3>");

        #region Declaration by Guardian

        sb.Append("<Table border='1' cellspacing='0' cellpadding='4' style='font-size:10.5pt; font-family:calibri; width:100%;background:white;' align='center' >");
        sb.Append("<tr ><td style='font-weight:bold;'  rowspan='4'>I hereby declare that, I have read the rules related to admission and the information filled in by me in this form is accurate and true to the best of my knowledge,I will be responsible for any discrepancy arising out of the form signed by me and i understand that,in absence of any document the final admission will not be granted and/or admission will stand cancelled.  </br></br>I am aware of the Maharashtra Prohibition of Ragging Act 1999 and I state that I will abide by all the rules and regulation of said Act.</br>Place:</br><span style='padding-right: 10%;'>Date:</span> <span style='padding-right: 4%;'>Signature of Father</span > <span style='padding-right: 4%;'>Signature of Mother</span>  <span>Signature of Student</span></td><td rowspan='4' align='left'>&nbsp;<img style=' width:90px; height:80px;' id='img_" + ApplicantDT.Rows[0]["StudentUserID"] + "' src=\"" + HttpContext.Current.Server.MapPath(Convert.ToString(Motherphoto)) + " \"/></br><span style='font-weight:bold;'>Mother's Photo</span><td rowspan='4' align='left'>&nbsp;<img style=' width:90px; height:80px;' id='img_" + ApplicantDT.Rows[0]["StudentUserID"] + "' src=\"" + HttpContext.Current.Server.MapPath(Convert.ToString(Fatherphoto)) + "\"/></br><span style='font-weight:bold;'>Father's Photo</span></tr>");
        sb.Append("</Table>");
        sb.Append("</tr></Table>");

        #endregion Declaration by Guardian

        sb.Append("<h3 style='color:red;'><b><u>For College /Institute use only: </u></b></h3>");

        #region For College /Institute

        // string FatherName = Convert.ToString(FatherDT.Rows[0]["Name"].ToString() + ' ' + FatherDT.Rows[0]["LastName"].ToString());

        sb.Append("<Table border='1' cellspacing='0' cellpadding='4' style='font-size:10.5pt; font-family:calibri; width:100%;background:white;' align='center' >");
        sb.Append("<tr><td style='font-weight:bold;'>Designation</td><td colspan='2'>Remark/particulars/Recommendations</td><td style='font-weight:bold;'>Signature and Date</td></tr>");
        sb.Append("<tr><td style='font-weight:bold;'>Admission Clerk</td><td colspan='2'></td><td style='font-weight:bold;'></td></tr>");
        sb.Append("<tr><td style='font-weight:bold;'>Admission Committee</td><td colspan='2'></td><td style='font-weight:bold;'></td></tr>");
        sb.Append("<tr><td style='font-weight:bold;'>Accountat/Cashier</td><td colspan='1'>Cash Received</td><td colspan='1'>Receipt No.</td><td style='font-weight:bold;'></td></tr>");
        sb.Append("<tr><td style='font-weight:bold;'>Registrar/Office Superintendent</td><td colspan='2'></td><td style='font-weight:bold;'></td></tr>");
        sb.Append("<tr><td style='font-weight:bold;'>Principal/Director</td><td colspan='2'></td><td style='font-weight:bold;'></td></tr>");

        sb.Append("</Table>");

        #endregion For College /Institute


        string findcurrentdate = operation.ExecuteScalar4Command(string.Format(@"SELECT CONVERT(VARCHAR(10), getdate(), 103)"));

        sb.Append("<br /><br /><br /><br /><br /><h3 style='text-align:center;'><b>DECLARATION</b></h3>");
        sb.Append("<h5 style='text-align:left; font-size:14px;'>I hereby certify that each part of the application and the information inserted here in have been read carefully and it is true and correct.</h5><br />");
        sb.Append("<h5 style='text-align:left; font-size:14px;'><b>Date: " + findcurrentdate + "</b> </h5><br /><br />");

        sb.Append("<Table border='0' cellspacing='0' cellpadding='0' style='font-size:10.5pt; font-family:calibri; width:100%;background:white;' align='center' >");
        sb.Append("<Tr><Td align='center'><span style='font-weight:bold;'>Applicant Signature</span></td><Td align='center'><span  style='font-weight:bold;'>Receiver Signature</span></td>");
        sb.Append("</tr></Table>");
        using (StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("reportfiles/") + "/" + FileName + ".html", false))
        {
            sw.WriteLine(sb);
            sw.Close();
            sb = null;
        }

    }
}