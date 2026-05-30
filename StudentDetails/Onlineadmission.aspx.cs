using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Net.Mail;
using System.Text;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class StudentDetails_ApplicantDetails : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            // Check if the query string contains all the required parameters
            if (HttpContext.Current.Request.QueryString["UserID"] != null &&
                HttpContext.Current.Request.QueryString["Mobile"] != null &&
                HttpContext.Current.Request.QueryString["EmailID"] != null &&
                HttpContext.Current.Request.QueryString["ClassName"] != null &&
                HttpContext.Current.Request.QueryString["ClassID"] != null)
            {
                // Check if the cookie exists
                HttpCookie myCookieOA = HttpContext.Current.Request.Cookies["motitp"];

                if (myCookieOA != null)
                {
                    // Avoid redirecting multiple times
                    if (Session["RedirectCount"] == null)
                    {
                        // Set session variable to track redirection
                        Session["RedirectCount"] = 1;

                        // Construct the new query string using values from the cookie
                        string newQueryString = HttpContext.Current.Request.Url.AbsolutePath +
                            "?UserID=" + Convert.ToString(myCookieOA["UserID"]) +
                            "&Mobile=" + Convert.ToString(myCookieOA["Mobile"]) +
                            "&EmailID=" + Convert.ToString(myCookieOA["EmailID"]) +
                            "&ClassName=" + Convert.ToString(myCookieOA["class_name"]) +
                            "&ClassID=" + Convert.ToString(myCookieOA["class_ID"]);

                        // Redirect to the new URL with the updated query string
                        HttpContext.Current.Response.Redirect(newQueryString);
                    }
                }
            }
        }
    }

    [WebMethod]
    public static string DisplayEducation()
    {
        string strResult = "";
        OperationClass operation = new OperationClass();
        DataTable State = operation.GetTable4Command(string.Format(@"select education from tblEducationforHomeTOSchool"));
        strResult = operation.ConvertDataTableTojSonString(State);
        return strResult;
    }
    [WebMethod]
    public static string DisplayFeildStudy()
    {
        string strResult = "";
        OperationClass operation = new OperationClass();
        DataTable State = operation.GetTable4Command(string.Format(@"select name from tblFeildStudyforHomeTOSchool"));
        strResult = operation.ConvertDataTableTojSonString(State);
        return strResult;
    }

    
        [WebMethod]
    public static string DisplayBloodGroup()
    {
        string strResult = "";
        OperationClass operation = new OperationClass();
        DataTable State = operation.GetTable4Command(string.Format(@"select BloodgroupName from tblBloodgroupMaster"));
        strResult = operation.ConvertDataTableTojSonString(State);
        return strResult;
    }
    [WebMethod]
    public static string DisplayCategoryMaster()
    {
        string strResult = "";
        OperationClass operation = new OperationClass();
        DataTable State = operation.GetTable4Command(string.Format(@"select categoryName from tblCategoryMaster"));
        strResult = operation.ConvertDataTableTojSonString(State);
        return strResult;
    }
    
    [WebMethod]
    public static string DisplayExperienceData()
    {
        string strResult = "";
        OperationClass operation = new OperationClass();
        DataTable State = operation.GetTable4Command(string.Format(@"select Year from tblExperienceforHomeTOSchool"));
        strResult = operation.ConvertDataTableTojSonString(State);
        return strResult;
    }
    [WebMethod]
    public static string InsertOnline(List<string> ilist)
    {
        string strResult = "";

        HttpCookie myCookieOA = HttpContext.Current.Request.Cookies["motitp"];
        if(myCookieOA == null)
        {        
            HttpContext.Current.Session["StudentID"] = null;
            HttpContext.Current.Session["StudentID"] = Convert.ToInt32(ilist[71]);
        }        

        OperationClass operation = new OperationClass();

        string maxstudentid = operation.ExecuteScalar4Command(string.Format(@"select UserId  from tblstudentuser  where UserId={0}", HttpContext.Current.Session["StudentID"]));
        if (maxstudentid == "0" || maxstudentid == null || maxstudentid == "")
        {
            strResult = "143";
            HttpContext.Current.Response.Redirect("../weblogin/weblogin.aspx", true);
        }
        string academicyear = operation.ExecuteScalar4Command(string.Format(@"select MAX(CompanyCode)as academicyear from tblcompanymaster"));
        HttpContext.Current.Session["StudentID"] = maxstudentid;
        DateTime dob = DateTime.ParseExact(ilist[6], "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo);
        ilist[6] = dob.ToString("MM/dd/yyyy");

        string query = string.Format(@"if not exists (Select * from tbl_ApplicantDetails where StudentUserID='{0}' ) begin insert into tbl_ApplicantDetails
(StudentUserID,FirstName,LastName,Gender,Nationality,Class,DOB,PerCountry,PerCode,PerState,PerCity,PerArea,PerLocality,PerStreet,PerFlat,
CurCountry,CurCode,CurState,CurCity,CurArea,CurLocality,CurStreet,CurFlat,TeliNo,Religion,Caste,Language,BloodGroup,IsSpecial,ApplicantPhoto,
FamilyPhoto,BirthCertificate,AadharCard,ClassCertificate,DisablityCertificate,CreatedOn,Category,
PERotherCountry,PERotherState,CURotherCountry,CURotherState,SpecialNeedYes,aadharcardphoto,
            FatherName,FatherOccupation,MotherName,FatherIncome,GuardianName,FatherMobno,FatherEmailid,familyimage,fphotoaadhar,acadmic_year,MotherMobno,MotherEmailid,
EnrollentNo,IsPreschool,PreviousSchoolAttended,
IsSiblingstudent,brotherclass,sisterclass,brothername,sistername,Sibling3class,Sibling3name,mphotoaadhar,fphotoaadharBack,Sphotoaadhar,
SphotoaadharBack,FatherQualification,MotherOccupation,MotherQualification,MotherIncome) values 
('{0}','{1}','{3}','{4}','{5}','{6}','{7}','{8}','{9}','{10}','{11}','{12}','{13}','{14}','{15}',
'{16}','{17}','{18}','{19}','{20}','{21}','{22}','{23}','{24}','{25}','{26}','{27}','{28}','{29}','{30}',
'{31}','{32}','{33}','{34}','{35}',getDate(),'{36}'  ,'{37}','{38}','{39}','{40}','{41}','{42}',
     '{43}','{44}','{45}','{46}', '{47}', '{48}', '{49}', '{50}',  '{51}',{52},'{53}','{54}'
,'{55}',{56},'{57}',
{58},'{59}','{60}','{61}','{62}','{63}','{64}','{65}','{66}','{67}','{68}','{69}','{70}','{71}','{72}') select 100 end else begin select -100 end ",
maxstudentid, ilist[0].ToUpper(), ilist[1].ToUpper(), ilist[2].ToUpper(), ilist[3], ilist[4], ilist[5], ilist[6], ilist[7].ToUpper(), ilist[8], ilist[9], ilist[10],
ilist[11], ilist[12], ilist[13], ilist[14], ilist[15].ToUpper(), ilist[16], ilist[17], ilist[18], ilist[19], ilist[20], ilist[21], ilist[22], ilist[23], ilist[24], ilist[25], ilist[26], ilist[27], ilist[28],
ilist[29], ilist[30], ilist[31], ilist[32], ilist[33], ilist[34], ilist[35]
, ilist[36], ilist[37], ilist[38], ilist[39], ilist[40].ToUpper(), ilist[41],
       ilist[42].ToUpper(), ilist[43], ilist[44].ToUpper(), ilist[45].ToUpper(), ilist[46].ToUpper(), ilist[47], ilist[48], ilist[49], ilist[50], academicyear, ilist[51], ilist[52].ToLower(),
       ilist[53], ilist[54], ilist[55].ToUpper(), ilist[56], ilist[57].ToUpper(), ilist[58].ToUpper(), ilist[59].ToUpper(), ilist[60].ToUpper(), ilist[61], ilist[62].ToUpper(), ilist[63],
       ilist[64], ilist[65], ilist[66], ilist[67], ilist[68], ilist[69], ilist[70]);

        strResult = operation.ExecuteScalar4Command(query);
        if (strResult == "100")
        {
            operation.ExecuteScalar4Command(string.Format(@"Update tblStudentuser set ProfileStatus=4 where UserId='{0}' ", maxstudentid));
            HttpCookie myCookie = new HttpCookie("motitp");
            HttpContext.Current.Session["StudentID"] = maxstudentid;
            HttpContext.Current.Response.Cookies.Add(myCookie);
            //Add key-values in the cookie
            myCookie.Values.Add("studid", maxstudentid.ToString());

            myCookie.Expires.AddDays(1);

        }

        if (strResult == "-100")
        {

            maxstudentid = operation.ExecuteScalar4Command(string.Format(@"Select StudentUserID from tbl_ApplicantDetails where  FirstName='{0}'and TeliNo='{1}' ", ilist[0].ToUpper(), ilist[23]));
            HttpCookie myCookie = new HttpCookie("motitp");
            HttpContext.Current.Response.Cookies.Add(myCookie);
            //Add key-values in the cookie
            myCookie.Values.Add("studid", maxstudentid.ToString());
            myCookie.Expires.AddDays(1);
        }

        return strResult;
    }
    [WebMethod]
    public static string DisplayState()
    {
        string strResult = "";
        OperationClass operation = new OperationClass();
        DataTable State = operation.GetTable4Command(string.Format(@"Select distinct States from tblStates order by States"));
        strResult = operation.ConvertDataTableTojSonString(State);
        return strResult;
    }

    [WebMethod]
    public static string DisplayReligion()
    {
        string strResult = "";
        OperationClass operation = new OperationClass();
        DataTable State = operation.GetTable4Command(string.Format(@"Select distinct ReligionName from tblReligionNameMaster order by ReligionName"));
        strResult = operation.ConvertDataTableTojSonString(State);
        return strResult;
    }

    [WebMethod]
    public static string DisplayCaste()
    {
        string strResult = "";
        OperationClass operation = new OperationClass();
        DataTable State = operation.GetTable4Command(string.Format(@"Select distinct Caste from tblCasteMaster order by Caste"));
        strResult = operation.ConvertDataTableTojSonString(State);
        return strResult;
    }

    [WebMethod]
    public static string DisplayQualification()
    {
        string strResult = "";
        OperationClass operation = new OperationClass();
        DataTable State = operation.GetTable4Command(string.Format(@"select education from tbl_Education"));
        strResult = operation.ConvertDataTableTojSonString(State);
        return strResult;
    }
    [WebMethod]
    public static string DisplayOccupation()
    {
        string strResult = "";
        OperationClass operation = new OperationClass();
        DataTable State = operation.GetTable4Command(string.Format(@"Select Service FROM tbl_Occupation where id in (1,2,9,10) "));
        strResult = operation.ConvertDataTableTojSonString(State);
        return strResult;
    }


    [WebMethod]
    public static string DisplayOccupationfather()
    {
        string strResult = "";
        OperationClass operation = new OperationClass();
        DataTable State = operation.GetTable4Command(string.Format(@"Select Service FROM tbl_Occupation where id in (1,2,9,11) "));
        strResult = operation.ConvertDataTableTojSonString(State);
        return strResult;
    }   


    [WebMethod]
    public static string DisplayIncome()
    {
        string strResult = "";
        OperationClass operation = new OperationClass();
        DataTable State = operation.GetTable4Command(string.Format(@"Select Income from tbl_Income"));
        strResult = operation.ConvertDataTableTojSonString(State);
        return strResult;
    }

    [WebMethod]
    public static string DisplayCurrentWorkData()
    {
        string strResult = "";
        OperationClass operation = new OperationClass();
        DataTable State = operation.GetTable4Command(string.Format(@"select name from tblCurrentWorkforHomeTOSchool"));
        strResult = operation.ConvertDataTableTojSonString(State);
        return strResult;
    }

}