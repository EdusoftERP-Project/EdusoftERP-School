using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.Services;
using System.Data;
using System.Globalization;

public partial class StudentDetails_ApplicantDetails : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        HttpCookie myCookieOA = Request.Cookies["motitp"];
        HttpCookie myCookie = Request.Cookies["myCookie"];
        if (myCookieOA == null)
        {
            Response.Redirect("~/weblogin.aspx", false);
        }
        else
        {
            string StudentnameOA = myCookieOA["StudentnameOA"].ToString();
            string StudentIDOA = myCookieOA["StudentIDOA"].ToString();
            string mobilenumberOA = myCookieOA["mobilenumberOA"].ToString();
          


            //Yes userId is found. Mission accomplished.
            HttpContext.Current.Session["Studentname"] = StudentnameOA;
            HttpContext.Current.Session["StudentID"] = StudentIDOA;
            HttpContext.Current.Session["mobilenumber"] = mobilenumberOA;

            if (!IsPostBack)
            {
                if (Request.QueryString["class"] != null)
                {
                    if (ClientScript.IsStartupScriptRegistered("Ispostback") == false)
                        ClientScript.RegisterStartupScript(GetType(), "Ispostback", "javascript:selectedclass('" + Convert.ToString(Request.QueryString["class"]) + "');", true);
                }
            }
         
        }
    }

    [WebMethod]
    public static string InsertOnline(List<string> ilist)
    {
        string strResult = "";

        HttpCookie myCookieOA1 = HttpContext.Current.Request.Cookies["myCookieOA"];
        

        OperationClass operation = new OperationClass();

        string maxstudentid = operation.ExecuteScalar4Command(string.Format(@"select UserId  from tblstudentuser  where UserId={0}", HttpContext.Current.Session["StudentID"]));
        if(maxstudentid == "0" || maxstudentid==null)
        {
            strResult = "143";
            HttpContext.Current.Response.Redirect("~/login.aspx", false);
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
ilist[11], ilist[12],ilist[13],ilist[14],ilist[15].ToUpper(),ilist[16],ilist[17],ilist[18],ilist[19],ilist[20],ilist[21],ilist[22],ilist[23],ilist[24],ilist[25],ilist[26],ilist[27],ilist[28],
ilist[29],ilist[30],ilist[31],ilist[32],ilist[33],ilist[34],ilist[35]
, ilist[36], ilist[37], ilist[38], ilist[39], ilist[40].ToUpper(), ilist[41],
       ilist[42].ToUpper(), ilist[43], ilist[44].ToUpper(), ilist[45].ToUpper(), ilist[46].ToUpper(), ilist[47], ilist[48], ilist[49], ilist[50], academicyear, ilist[51], ilist[52].ToLower(),
       ilist[53], ilist[54], ilist[55].ToUpper(), ilist[56], ilist[57].ToUpper(), ilist[58].ToUpper(), ilist[59].ToUpper(), ilist[60].ToUpper(), ilist[61], ilist[62].ToUpper(), ilist[63],
       ilist[64], ilist[65], ilist[66], ilist[67], ilist[68], ilist[69], ilist[70]);

        strResult=operation.ExecuteScalar4Command(query);
        if (strResult == "100") {
            operation.ExecuteScalar4Command(string.Format(@"Update tblStudentuser set ProfileStatus=4 where UserId='{0}' ", maxstudentid));
            HttpCookie myCookie = new HttpCookie("myCookie");
            HttpContext.Current.Session["StudentID"] = maxstudentid;
            HttpContext.Current.Response.Cookies.Add(myCookie);
            //Add key-values in the cookie
            myCookie.Values.Add("studid", maxstudentid.ToString());

            myCookie.Expires.AddDays(1);

        }

        if (strResult == "-100")
        {

            maxstudentid = operation.ExecuteScalar4Command(string.Format(@"Select StudentUserID from tbl_ApplicantDetails where  FirstName='{0}'and TeliNo='{1}' ", ilist[0].ToUpper(), ilist[23]));
            HttpCookie myCookie = new HttpCookie("myCookie");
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
        DataTable State = operation.GetTable4Command(string.Format(@"Select distinct Religion from tblReligionMaster order by Religion"));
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
}