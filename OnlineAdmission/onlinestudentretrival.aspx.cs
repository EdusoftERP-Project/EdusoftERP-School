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

public partial class OnlineAdmission_onlinestudentretrival : System.Web.UI.Page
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
        if (Session["UserName"] == null)
        {
            Response.Redirect("~/frmlogin.aspx", false);
            return;
        }
    }

    [WebMethod]
    public static List<BusinessEntities> Getsearchdetails(string studentname, string studentid, string PRN_Number, string GR)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            string selectstatment = "", condition = "";
            
            if (studentname != "")
            {
                condition = condition + " a.FirstName='" + studentname + "'";
            }
            
            if (studentid != "")
            {
                string two = "";
                two = studentid.Remove(0, 2);
                string code = Convert.ToString(two);
                condition = condition + "b.userid='" + code + "'";
            }

            if (PRN_Number != "")
            {
                //string two = "";
                //two = PRN_Number.Remove(0, 2);
                condition = condition + "b.Mobile='" + PRN_Number + "'";
            }

            if (GR != "")
            {
                string two = "";
                two = GR.Remove(0, 4);
                condition = condition + "b.userid='" + two + "'";
            }
            #region
//            selectstatment = string.Format(@"SELECT b.studentuserid 'Code',
//Upper(b.lastname)+' '+upper(b.firstName)+' '+Upper(c.Name) as 'Name', convert(varchar(10), a.createdon, 103) createdon,
//Upper(c.name)+' '+upper(c.lastName) as 'father Name', a.mobile, '' academicyear,
//case  when b.Class='1' then 'I'
//when b.Class='2' then 'II'
//when b.Class='3' then 'III'
//when b.Class='4' then 'IV'
//when b.Class='5' then 'V'
//when b.Class='6' then 'VI'
//when b.Class='7' then 'VII'
//when b.Class='8' then 'VIII'
//when b.Class='9' then 'IX'
//when b.Class='10' then 'X'
//when b.Class='11' then 'XI- SCIENCE'
//when b.Class='12' then 'XII- SCIENCE'
//when b.Class='13' then 'PG'
//when b.Class='14' then 'NURSERY'
//when b.Class='15' then 'JR.KG'
//when b.Class='16' then 'SR.KG'
//when b.Class='17' then 'XI- COMMERCE'
//when b.Class='18' then 'XII-COMMERCE'
//end class, 
//
//'' stream, b.gender, convert(varchar(10), b.dob, 103) dob,
//Upper(b.perflat)+', '+upper(b.perstreet)+', '+Upper(b.perlocality)+', '+Upper(b.perarea)+', '+Upper(b.percity)
//+' - '+Upper(b.percode) as 'permanant address',
//Upper(b.curflat)+', '+upper(b.curstreet)+', '+Upper(b.curlocality)+', '+Upper(b.curarea)+', '+Upper(b.curcity)
//+' - '+Upper(b.curcode) as 'native address', b.religion, b.caste, b.category, b.language, c.email studentemailid, b.aadharcard,
//case when b.applicantphoto is null then '' when b.applicantphoto = '' then '' else 'Uploaded' end as applicantphoto,
//case when b.birthcertificate is null then '' when b.birthcertificate = '' then '' else 'Uploaded' end as birthcertificate,
//case when b.classcertificate is null then '' when b.classcertificate = '' then '' else 'Uploaded' end as marksheet,
//case when b.DisablityCertificate is null then '' when b.DisablityCertificate = '' then '' else 'Uploaded' end as castecertificate,
//case when b.familyphoto is null then '' when b.familyphoto = '' then '' else 'Uploaded' end as aadharcardfront,
//case when b.aadharcardphoto is null then '' when b.aadharcardphoto = '' then '' else 'Uploaded' end as aadharcardback,
//
//case when c.FatherPhoto is null then '' when c.FatherPhoto = '' then '' else 'Uploaded' end as FatherPhoto,
//case when d.AddressPath is null then '' when d.AddressPath = '' then '' else 'Uploaded' end as MotherPhoto,
//b.applicantphoto 'applicantphoto1',
//b.birthcertificate 'birthcertificate1',
//classcertificate 'marksheet1',
//b.DisablityCertificate 'castecertificate1',
//b.familyphoto 'aadharcardfront1',
//b.aadharcardphoto 'aadharcardback1'
//FROM  tblstudentuser a,tbl_applicantdetails b,tbl_fatherdetails c,tbl_motherdetails d 
//where  a.userid=b.studentuserid and   a.userid=d.studentuserid  and 
//a.userid=c.studentuserid and b.studentuserid=b.studentuserid and 
//{0}",
//    condition, Convert.ToInt32(HttpContext.Current.Session["Year"]));
            #endregion
            selectstatment = string.Format(@"SELECT a.studentuserid 'Code',
Upper(a.LastName)+' '+upper(a.firstName)+' '+Upper(a.FatherName) as 'Name',
convert(varchar(10), a.createdon, 103) createdon,
Upper(a.LastName)+' '+upper(a.FatherName) as 'father Name', a.telino mobile, '' academicyear,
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
end class,
'' stream, a.gender, convert(varchar(10), a.dob, 103) dob,
Upper(a.perflat)+', '+upper(a.perstreet)+', '+Upper(a.perlocality)+', '+Upper(a.perarea)+', '+Upper(a.percity)
+' - '+Upper(a.percode) as 'permanant address',

Upper(a.curflat)+', '+upper(a.curstreet)+', '+Upper(a.curlocality)+', '+Upper(a.CurArea)+', '+Upper(a.curcity)
+' - '+Upper(a.curcode) as 'native address', a.religion, a.caste, a.category, a.language, a.FatherEmailid studentemailid, a.aadharcard,
case when a.applicantphoto is null then '' when a.applicantphoto = '' then '' else 'Uploaded' end as applicantphoto,
case when a.birthcertificate is null then '' when a.birthcertificate = '' then '' else 'Uploaded' end as birthcertificate,
case when a.classcertificate is null then '' when a.classcertificate = '' then '' else 'Uploaded' end as marksheet,
case when a.DisablityCertificate is null then '' when a.DisablityCertificate = '' then '' else 'Uploaded' end as castecertificate,
case when a.familyphoto is null then '' when a.familyphoto = '' then '' else 'Uploaded' end as aadharcardfront,
case when a.aadharcardphoto is null then '' when a.aadharcardphoto = '' then '' else 'Uploaded' end as aadharcardback,

case when a.Fphoto is null then '' when a.Fphoto = '' then '' else 'Uploaded' end as FatherPhoto,
case when a.mphoto is null then '' when a.mphoto = '' then '' else 'Uploaded' end as MotherPhoto,ApplicantPhoto as Mamtaphoto

FROM  tblstudentuser b,tbl_applicantdetails a
where  b.UserId=a.studentuserid and
{0}",
    condition, Convert.ToInt32(HttpContext.Current.Session["Year"]));
            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                HttpContext.Current.Session["dt"] = dt;
                foreach (DataRow rows in dt.Rows)
                {
                    string acp = opration.ExecuteScalar4Command(string.Format(@"select acadmicyear from tblcompanymaster  where CompanyCode={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));


                    BusinessEntities business = new BusinessEntities();
                    business.ReceiptNo = Convert.ToInt32(rows["Code"] == DBNull.Value ? "0" : rows["Code"]);
                    business.MotherMail = Convert.ToString(rows["Name"]).ToUpper();
                    business.StudentCode = Convert.ToString(rows["createdon"]);
                    business.CollgCode = Convert.ToString(rows["father Name"]).ToUpper();
                    business.Author = Convert.ToString(rows["mobile"] == DBNull.Value ? "0" : rows["mobile"]);
                    business.Name = Convert.ToString(acp).Trim().ToUpper();
                    business.Date = Convert.ToString(rows["class"]).ToUpper();
                    //business.GRNumber = Convert.ToString(rows["GR"]);
                    business.Division = Convert.ToString(rows["stream"]).ToUpper();
                    business.Stream = Convert.ToString(rows["gender"]).ToUpper();
                    business.BankName = Convert.ToString(rows["dob"] == DBNull.Value ? "0" : rows["dob"]);
                    business.FatherMail = Convert.ToString(rows["permanant address"]).ToUpper();
                    business.Mother_Email_Address = Convert.ToString(rows["native address"]).ToUpper();
                    business.Mother_Office_Address = Convert.ToString(rows["religion"]).ToUpper();
                    if(Convert.ToString(rows["caste"]).ToUpper()!="--SELECT--")
                    {
                        business.Mother_Qualification = Convert.ToString(rows["caste"] == DBNull.Value ? "" : rows["caste"]).ToUpper();
                    }
                    else
                    {
                        business.Mother_Qualification = "";
                    }
                    if (Convert.ToString(rows["category"]).ToUpper() != "0")
                    {
                        business.MotherMobile = Convert.ToString(rows["category"] == DBNull.Value ? "" : rows["category"]).ToUpper();
                    }
                    else
                    {
                        business.MotherMobile = "";
                    }                    
                    business.MotherName = Convert.ToString(rows["language"] == DBNull.Value ? "" : rows["language"]).ToUpper();
                    business.MotherOccupation = Convert.ToString(rows["studentemailid"] == DBNull.Value ? "" : rows["studentemailid"]);
                    business.MotherTongue = Convert.ToString(rows["aadharcard"] == DBNull.Value ? "0" : rows["aadharcard"]);
                    business.Father_Email_Address = Convert.ToString(rows["applicantphoto"] == DBNull.Value ? "" : rows["applicantphoto"]);
                    business.Father_Office_Address = Convert.ToString(rows["birthcertificate"] == DBNull.Value ? "" : rows["birthcertificate"]);
                    business.Father_Qualification = Convert.ToString(rows["marksheet"] == DBNull.Value ? "" : rows["marksheet"]);
                    business.FatherName = Convert.ToString(rows["castecertificate"] == DBNull.Value ? "" : rows["castecertificate"]);
                    business.FatherOccupation = Convert.ToString(rows["aadharcardfront"] == DBNull.Value ? "" : rows["aadharcardfront"]);
                    business.AgencyName = Convert.ToString(rows["aadharcardback"] == DBNull.Value ? "" : rows["aadharcardback"]);

                    business.Imagepath = Convert.ToString(rows["castecertificate"] == DBNull.Value ? "" : rows["castecertificate"]);
                    business.ImagepathF = Convert.ToString(rows["aadharcardfront"] == DBNull.Value ? "" : rows["aadharcardfront"]);
                    business.ImagepathM = Convert.ToString(rows["aadharcardback"] == DBNull.Value ? "" : rows["aadharcardback"]);
                    business.K = Convert.ToString(rows["castecertificate"] == DBNull.Value ? "" : rows["castecertificate"]);
                    business.L = Convert.ToString(rows["aadharcardfront"] == DBNull.Value ? "" : rows["aadharcardfront"]);
                    business.M = Convert.ToString(rows["aadharcardback"] == DBNull.Value ? "" : rows["aadharcardback"]);

                    business.AM = Convert.ToString(rows["Mamtaphoto"] == DBNull.Value ? "" : rows["Mamtaphoto"]);
                    //business.PM = Convert.ToString(rows["birthcertificate1"] == DBNull.Value ? "" : rows["birthcertificate1"]);
                    //business.PRA = Convert.ToString(rows["marksheet1"] == DBNull.Value ? "" : rows["marksheet1"]);
                    //business.PRA1 = Convert.ToString(rows["castecertificate1"] == DBNull.Value ? "" : rows["castecertificate1"]);
                    //business.PRO = Convert.ToString(rows["aadharcardfront1"] == DBNull.Value ? "" : rows["aadharcardfront1"]);
                    //business.PRO1 = Convert.ToString(rows["aadharcardback1"] == DBNull.Value ? "" : rows["aadharcardback1"]);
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

}