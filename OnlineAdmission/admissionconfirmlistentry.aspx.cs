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

public partial class OnlineAdmission_admissionconfirmlistentry : System.Web.UI.Page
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
            //string Sname = myCookie["Sname"].ToString();
            //string trust = myCookie["trust"].ToString();
            string Access = myCookie["Access"].ToString();


            //Yes userId is found. Mission accomplished.
            HttpContext.Current.Session["UserName"] = UName;
            HttpContext.Current.Session["acadmicyear"] = AC;

            HttpContext.Current.Session["UserID"] = UI;
            HttpContext.Current.Session["Name"] = Name;
            HttpContext.Current.Session["GroupID"] = GroupID;
            HttpContext.Current.Session["GroupName"] = GroupName;
            HttpContext.Current.Session["Year"] = Year;
            //HttpContext.Current.Session["Sname"] = Sname;
            //HttpContext.Current.Session["trust"] = trust;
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


        if (Class == "0")
        {
            strQuery = string.Format(@"Select a.StudentUserID,a.LastName+' '+FirstName+' '+FatherName Name,a.studentemailid from tbl_ApplicantDetails a,tblStudentUser b,tbl_FatherDetails c 
where b.UserID=a.StudentUserID and b.UserID=c.StudentUserID and ProfileStatus=6 and IsInterviewd=1 and isnull(admissionconfirmed, 0)=0 {2} order by StudentUserID", Class, Type, condition);
        }
        else
        {
            strQuery = string.Format(@"Select a.StudentUserID,a.LastName+' '+FirstName+' '+FatherName Name,a.studentemailid from tbl_ApplicantDetails a,tblStudentUser b,tbl_FatherDetails c 
where b.UserID=a.StudentUserID and b.UserID=c.StudentUserID and ProfileStatus=6 and Class='{0}' and IsInterviewd=1 and isnull(admissionconfirmed, 0)=0 {2} order by StudentUserID", Class, Type, condition);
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
                operation.ExecuteScalar4Command(string.Format(@"Update tblStudentUser set admissionconfirmed='1' where UserId in ({0}) ", code));
                string findmail = operation.ExecuteScalar4Command(string.Format(@"select studentemailid from tbl_applicantdetails where studentuserid={0}", code));
                string SenderID = operation.ExecuteScalar4Command(string.Format(@"select senderID from tblemailsms"));
                //string SenderID = "sanketbane022@gmail.com";
                //string To = "signumtechnology@gmail.com";
                string To = findmail;
                string CEmaiID = SenderID;

                var smtpHost = operation.ExecuteScalar4Command(string.Format(@"select smtpHost from tblemailsms"));
                int smtpPort = 587; //FOR WITHOUT HOSTING
                //int smtpPort = 25;  //FOR HOSTING
                //int smtpPort = 625;  //FOR HOSTING

                string body = "";
                string body1 = "";

                body = "";

                string findfirstname = operation.ExecuteScalar4Command(string.Format(@"select firstname from tbl_applicantdetails where studentuserid={0}", code));

                string findlastname = operation.ExecuteScalar4Command(string.Format(@"select lastname from tbl_applicantdetails where studentuserid={0}", code));

                string findmiddlename = operation.ExecuteScalar4Command(string.Format(@"select name from tbl_fatherdetails where studentuserid={0}", code));

                string findclassname = operation.ExecuteScalar4Command(string.Format(@"select class from tbl_applicantdetails where studentuserid={0}", code));

                string findstreamname = operation.ExecuteScalar4Command(string.Format(@"select stream from tbl_applicantdetails where studentuserid={0}", code));

                MailMessage mm = new MailMessage(SenderID, To);
                string sanketurl = "https://support.google.com/accounts/answer/6010255?hl=en#zippy=%2Cif-less-secure-app-access-is-on-for-your-account";
                mm.Body = "Dear Candidate,<br />Congratulations!<br /> "+ findlastname +" "+ findfirstname+" "+findmiddlename+" you are eligible for the "+findclassname+"-"+findstreamname+" in our college. Kindly confirm your admission by making payment of the 2000/- fees within 24 hours using Google Pay or NEFT. <br /><br />Demo College<br />Bank Name: Yes Bank<br />A/C No. : SB-98767777777<br />IFSC Code: YES8989999<br />Branch: Mahakali, Andheri East<br /><br />After Payment, kindly send UTR Copy / Acknowledgment Receipt of Google payment with your Admission No. and Name to Mr. AAAA YYYY on Whatsapp Number- 987899899. This step is a mendatory, failure which make the transaction null and void.<br /><br />Regards,<br />K.G. MITTAL COLLEGE";

                mm.Subject = "for Admission";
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
    public static void GetStudentDetails(string ID)
    {
        createStaticHTML(ID, "Application1");
    }

    public static void createStaticHTML(string ID, string FileName)
    {
        OperationClass operation = new OperationClass();
        if (!Directory.Exists(HttpContext.Current.Server.MapPath("../reportfiles/" + Convert.ToString(HttpContext.Current.Session["UserName"]))))
            Directory.CreateDirectory(HttpContext.Current.Server.MapPath("../reportfiles/" + Convert.ToString(HttpContext.Current.Session["Username"])));

        FileInfo ff = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles") + Convert.ToString(HttpContext.Current.Session["Username"]) + "/" + FileName + ".html");
        if (ff.Exists)
            ff.Delete();
        StringBuilder sb = new StringBuilder();

        DataTable orgdt = operation.GetTable4Command("Select * from tblOrgMaster");

        sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
        sb.Append("<BR>");
        sb.Append("<header valign='top'>");
        sb.Append("<Table border='0' cellspacing='0' cellpadding='0' style='font-size:10.5pt; font-family:calibri; width:100%;background:white;padding-left:50px;' align='center' >");
        sb.Append("<Tr><Td align='right' rowspan='4' style='margin:0px;'>");
        {
            sb.Append("<img style='width:85px; margin:0px; height:80px;' src=\"" + operation.MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/Picture3.png")) + "\"/></td>");
            sb.Append(@"<Td align='center' style='margin:0px; '><font style='font-size:algerian; marin:0px;'>&emsp;&emsp;" + orgdt.Rows[0]["trust"] + @"</font><br/>
                    <font style='font-size:11.0pt;text-align:center; font-family:cooper black; marin:0px; color:blue;'>" + orgdt.Rows[0]["OrgName"] + "</font></Td><td style='width:20%;'>&nbsp;</td>");
            //sb.Append("<tr><Td style='word-wrap: break-word; margin-top:0px; text-align:left;'>&emsp;&emsp;&emsp;" + System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(Convert.ToString(a)) + "</Td></Tr>");
            //sb.Append("<tr><Td style='word-wrap: break-word; margin-top:0px;'>&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;" + System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(Convert.ToString(b)) + "</Td></Tr>");

            sb.Append("<tr><Td align='center' style='word-wrap: break-word; margin-top:0px;'>" + Convert.ToString(orgdt.Rows[0]["address"]) + "</Td><td style='width:20%;'>&nbsp;</td></Tr>");
            sb.Append("<tr><Td align='center' style='word-wrap: break-word; margin-top:0px;'>Phone No: " + Convert.ToString(orgdt.Rows[0]["telephoneno"]) + " / 7666250540</Td></Tr>");
        }
        sb.Append("</td></tr></Table>");
        sb.Append("</header>");

        DataTable ApplicantDT = operation.GetTable4Command(string.Format(@"Select *,case When Nationality='1' then 'Indian' else 'Other' end NationText,
Convert(varchar,DOB,103)'BithDate',case When ISSpecial='1' then 'YES' else 'NO' end Special from tbl_ApplicantDetails where StudentUserID='{0}' ", ID));

        sb.Append("<h3><u>APPLICANT DETAILS: </u></h3>");
        #region Applicant Details

        string Name = Convert.ToString(ApplicantDT.Rows[0]["LastName"].ToString() + ' ' + ApplicantDT.Rows[0]["FirstName"].ToString() + ' ' + ApplicantDT.Rows[0]["FatherName"].ToString());
        string PerAddr = Convert.ToString(ApplicantDT.Rows[0]["PerFlat"].ToString() + ' ' + ApplicantDT.Rows[0]["PerStreet"].ToString() + ' ' + ApplicantDT.Rows[0]["PerLocality"].ToString() + ' ' +
            ApplicantDT.Rows[0]["PerArea"].ToString() + ' ' + ApplicantDT.Rows[0]["PerCity"].ToString() + ' ' + ApplicantDT.Rows[0]["PerCode"].ToString() + ' ' + ApplicantDT.Rows[0]["PerState"].ToString()).ToUpper();

        string CurAddr = Convert.ToString(ApplicantDT.Rows[0]["CurFlat"].ToString() + ' ' + ApplicantDT.Rows[0]["CurStreet"].ToString() + ' ' + ApplicantDT.Rows[0]["CurLocality"].ToString() + ' ' +
                ApplicantDT.Rows[0]["CurArea"].ToString() + ' ' + ApplicantDT.Rows[0]["CurCity"].ToString() + ' ' + ApplicantDT.Rows[0]["CurCode"].ToString() + ' ' + ApplicantDT.Rows[0]["CurState"].ToString()).ToUpper();

        sb.Append("<Table border='1' cellspacing='0' cellpadding='4' style='font-size:10.5pt; font-family:calibri; width:100%;background:white;' align='center' >");
        //sb.Append("<tr><td style='font-weight:bold;' colspan='4'>Personal Details :</td></tr>");
        sb.Append("<tr><td style='font-weight:bold;' colspan='4'>Personal Details :<span style='text-align:right;padding-left:60%;'>Application ID: OA" + ID + "</span></td></tr>");
        sb.Append("<tr><td style='font-weight:bold;'>Name</td><td colspan='3'>" + Name + "</td></tr>");
        sb.Append("<tr><td style='font-weight:bold;'>Gender</td><td>" + ApplicantDT.Rows[0]["Gender"] + "</td><td style='font-weight:bold;'>Nationality</td><td>" + ApplicantDT.Rows[0]["NationText"] + "</td></tr>");
        sb.Append("<tr><td style='font-weight:bold;'>Standard</td><td>" + ApplicantDT.Rows[0]["Class"] + " - " + ApplicantDT.Rows[0]["stream"] + "</td><td style='font-weight:bold;'>DOB</td><td>" + ApplicantDT.Rows[0]["BithDate"] + "</td></tr>");
        sb.Append("<tr><td style='font-weight:bold;'>Permanent Address</td><td colspan='3'>" + PerAddr + "</td></tr>");
        sb.Append("<tr><td style='font-weight:bold;'>Current Address</td><td colspan='3'>" + CurAddr + "</td></tr>");
        sb.Append("<tr><td style='font-weight:bold;' colspan='4'>Other Details :</td></tr>");
        sb.Append("<tr><td style='font-weight:bold;'>Religion</td><td>" + ApplicantDT.Rows[0]["Religion"] + "</td><td style='font-weight:bold;'>Cast</td><td>" + ApplicantDT.Rows[0]["Caste"] + "</td></tr>");
        sb.Append("<tr><td style='font-weight:bold;'>Mother Tounge</td><td>" + ApplicantDT.Rows[0]["Language"].ToString().ToUpper() + "</td><td style='font-weight:bold;'>Blood Group</td><td>" + ApplicantDT.Rows[0]["BloodGroup"] + "</td></tr>");
        sb.Append("<tr><td style='font-weight:bold;'>Aadhar No</td><td>" + ApplicantDT.Rows[0]["AadharCard"] + "</td><td style='font-weight:bold;'>Child has Special Needs</td><td>" + ApplicantDT.Rows[0]["Special"] + "</td></tr>");
        sb.Append("<tr><td style='font-weight:bold;' colspan='4'>Document Submitted :</td></tr>");
        if (ApplicantDT.Rows[0]["ApplicantPhoto"].ToString() != "")
        {
            sb.Append("<tr><td></td><td style='font-weight:bold;' colspan='3'>Applicant Photo</td></tr>");
        }
        if (ApplicantDT.Rows[0]["FamilyPhoto"].ToString() != "")
        {
            sb.Append("<tr><td></td><td style='font-weight:bold;' colspan='3'>Aadhar Card Photo</td></tr>");
        }
        if (ApplicantDT.Rows[0]["BirthCertificate"].ToString() != "")
        {
            sb.Append("<tr><td></td><td style='font-weight:bold;' colspan='3'>Birth Certificate</td></tr>");
        }
        if (ApplicantDT.Rows[0]["ClassCertificate"].ToString() != "")
        {
            sb.Append("<tr><td></td><td style='font-weight:bold;' colspan='3'>Marksheet</td></tr>");
        }
        if (ApplicantDT.Rows[0]["DisablityCertificate"].ToString() != "")
        {
            sb.Append("<tr><td></td><td style='font-weight:bold;' colspan='3'>Leaving Certificate</td></tr>");
        }
        sb.Append("</Table>");

        #endregion Applicant Details




        DataTable FatherDT = operation.GetTable4Command(string.Format(@"Select *,case when Decesed='1' then 'NO' else 'YES' end 'DeceseText',
case when relation='1' then 'Father' else 'Guardian' end 'RelText',case when Married='1' then 'Married' else 'Single' end 'MarText' from tbl_FatherDetails where StudentUserID='{0}' ", ID));

        sb.Append("<h3><u>FATHER DETAILS: </u></h3>");
        #region Father Details

        string FatherName = Convert.ToString(FatherDT.Rows[0]["Name"].ToString() + ' ' + FatherDT.Rows[0]["LastName"].ToString());

        sb.Append("<Table border='1' cellspacing='0' cellpadding='4' style='font-size:10.5pt; font-family:calibri; width:100%;background:white;' align='center' >");
        sb.Append("<tr><td style='font-weight:bold;' colspan='4'>Personal Details :</td></tr>");
        sb.Append("<tr><td style='font-weight:bold;'>Name</td><td colspan='3'>" + FatherName + "</td></tr>");
        sb.Append("<tr><td style='font-weight:bold;'>Decesed</td><td>" + FatherDT.Rows[0]["DeceseText"] + "</td><td style='font-weight:bold;'>Relation With Child</td><td>" + FatherDT.Rows[0]["RelText"] + "</td></tr>");
        sb.Append("<tr><td style='font-weight:bold;'>Age</td><td>" + FatherDT.Rows[0]["Age"] + "</td><td style='font-weight:bold;'>Martial Status</td><td>" + FatherDT.Rows[0]["MarText"] + "</td></tr>");
        sb.Append("<tr><td style='font-weight:bold;'>Contact No</td><td>" + FatherDT.Rows[0]["Mobile"] + "</td><td style='font-weight:bold;'>Email</td><td>" + FatherDT.Rows[0]["Email"] + "</td></tr>");
        sb.Append("<tr><td style='font-weight:bold;' colspan='4'>Educational Details :</td></tr>");
        sb.Append("<tr><td style='font-weight:bold;'>Highest Qualification</td><td>" + FatherDT.Rows[0]["Qualification"] + "</td><td colspan='2'></td></tr>");
        sb.Append("<tr><td style='font-weight:bold;'>Institute Name</td><td>" + FatherDT.Rows[0]["Isntitute"] + "</td><td style='font-weight:bold;'>Institute City</td><td>" + FatherDT.Rows[0]["City"] + "</td></tr>");
        sb.Append("<tr><td style='font-weight:bold;'>SSC From</td><td>" + FatherDT.Rows[0]["School"] + "</td><td style='font-weight:bold;'>Passing Year</td><td>" + FatherDT.Rows[0]["Year"] + "</td></tr>");
        sb.Append("<tr><td style='font-weight:bold;' colspan='4'>Employment Details :</td></tr>");
        sb.Append("<tr><td style='font-weight:bold;'>Occupation</td><td>" + FatherDT.Rows[0]["Occupation"] + "</td><td style='font-weight:bold;'>Employer Name</td><td>" + FatherDT.Rows[0]["Year"] + "</td></tr>");
        sb.Append("<tr><td style='font-weight:bold;'>Annual Income</td><td>" + FatherDT.Rows[0]["Income"] + "</td><td style='font-weight:bold;'>No of Dependents</td><td>" + FatherDT.Rows[0]["Dependent"] + "</td></tr>");
        sb.Append("<tr><td style='font-weight:bold;'>Office Address</td><td colspan='3'>" + FatherDT.Rows[0]["OfficeAddress"].ToString().ToUpper() + "</td></tr>");
        sb.Append("<tr><td style='font-weight:bold;' colspan='4'>Document Submitted :</td></tr>");
        sb.Append("<tr><td style='font-weight:bold;'>Aadhar No</td><td colspan='3'>" + FatherDT.Rows[0]["AadharCardNo"] + "</td></tr>");
        sb.Append("<tr><td style='font-weight:bold;'>Address Proof</td><td colspan='3'>" + FatherDT.Rows[0]["AddressProof"] + "</td></tr>");
        sb.Append("</Table>");

        #endregion Father Details


        DataTable MotherDT = operation.GetTable4Command(string.Format(@"Select *,case when Decesed='1' then 'NO' else 'YES' end 'DeceseText',
case when relation='1' then 'Father' else 'Guardian' end 'RelText',case when Married='1' then 'Married' else 'Single' end 'MarText' from tbl_MotherDetails where StudentUserID='{0}' ", ID));

        sb.Append("<h3><u>MOTHER DETAILS: </u></h3>");
        #region Mother Details

        string MotherName = Convert.ToString(MotherDT.Rows[0]["Name"].ToString() + ' ' + MotherDT.Rows[0]["LastName"].ToString());

        sb.Append("<Table border='1' cellspacing='0' cellpadding='4' style='font-size:10.5pt; font-family:calibri; width:100%;background:white;' align='center' >");
        sb.Append("<tr><td style='font-weight:bold;' colspan='4'>Personal Details :</td></tr>");
        sb.Append("<tr><td style='font-weight:bold;'>Name</td><td colspan='3'>" + MotherName + "</td></tr>");
        sb.Append("<tr><td style='font-weight:bold;'>Decesed</td><td>" + MotherDT.Rows[0]["DeceseText"] + "</td><td style='font-weight:bold;'>Relation With Child</td><td>" + MotherDT.Rows[0]["RelText"] + "</td></tr>");
        sb.Append("<tr><td style='font-weight:bold;'>Age</td><td>" + MotherDT.Rows[0]["Age"] + "</td><td style='font-weight:bold;'>Martial Status</td><td>" + MotherDT.Rows[0]["MarText"] + "</td></tr>");
        sb.Append("<tr><td style='font-weight:bold;'>Contact No</td><td>" + MotherDT.Rows[0]["Mobile"] + "</td><td style='font-weight:bold;'>Email</td><td>" + MotherDT.Rows[0]["Email"] + "</td></tr>");
        sb.Append("<tr><td style='font-weight:bold;' colspan='4'>Educational Details :</td></tr>");
        sb.Append("<tr><td style='font-weight:bold;'>Highest Qualification</td><td>" + MotherDT.Rows[0]["Qualification"] + "</td><td colspan='2'></td></tr>");
        sb.Append("<tr><td style='font-weight:bold;'>Institute Name</td><td>" + MotherDT.Rows[0]["Isntitute"] + "</td><td style='font-weight:bold;'>Institute City</td><td>" + MotherDT.Rows[0]["City"] + "</td></tr>");
        sb.Append("<tr><td style='font-weight:bold;'>SSC From</td><td>" + MotherDT.Rows[0]["School"] + "</td><td style='font-weight:bold;'>Passing Year</td><td>" + MotherDT.Rows[0]["Year"] + "</td></tr>");
        sb.Append("<tr><td style='font-weight:bold;' colspan='4'>Employment Details :</td></tr>");
        sb.Append("<tr><td style='font-weight:bold;'>Occupation</td><td>" + MotherDT.Rows[0]["Occupation"] + "</td><td style='font-weight:bold;'>Employer Name</td><td>" + MotherDT.Rows[0]["Year"] + "</td></tr>");
        sb.Append("<tr><td style='font-weight:bold;'>Annual Income</td><td>" + MotherDT.Rows[0]["Income"] + "</td><td colspan='2'></td></tr>");
        sb.Append("<tr><td style='font-weight:bold;'>Office Address</td><td colspan='3'>" + MotherDT.Rows[0]["OfficeAddress"].ToString().ToUpper() + "</td></tr>");
        sb.Append("<tr><td style='font-weight:bold;' colspan='4'>Document Submitted :</td></tr>");
        sb.Append("<tr><td style='font-weight:bold;'>Aadhar No</td><td colspan='3'>" + MotherDT.Rows[0]["AadharCardNo"] + "</td></tr>");
        sb.Append("<tr><td style='font-weight:bold;'>Address Proof</td><td colspan='3'>" + MotherDT.Rows[0]["AddressProof"] + "</td></tr>");
        sb.Append("</Table>");

        #endregion Mother Details



        sb.Append("</Table>");
        using (StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["Username"]) + "/" + FileName + ".html", false))
        {
            sw.WriteLine(sb);
            sw.Close();
            sb = null;
        }
    }
}