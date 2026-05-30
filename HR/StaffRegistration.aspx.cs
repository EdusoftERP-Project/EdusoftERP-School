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


public partial class HR_StaffRegistration : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        //if (Session["UserName"] == null)
        //{
        //    Response.Redirect("~/frmlogin.aspx", false);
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

    }


    [WebMethod]
    public static string GetPostList()
    {
        string strResult = string.Empty;
        OperationClass operation = new OperationClass();
        System.Data.DataTable dt = new System.Data.DataTable();

        string qry = string.Format(@"SELECT distinct  Designation FROM tblDesignationMaster ORDER BY Designation;");
        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);

        return strResult;
    }

    [WebMethod]
    public static string GetDepartment()
    {
        string strResult = string.Empty;
        OperationClass operation = new OperationClass();
        System.Data.DataTable dt = new System.Data.DataTable();

        string qry = string.Format(@"SELECT DISTINCT Department FROM tbl_departmentmaster;");
        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);

        return strResult;
    }

    [WebMethod]
    public static string NewInterviewDetails(string Interview_Date, string Name, string Address, string ContactNo, string Gender, string Email, string Reference, string Post, string Experience, string Education, string Remark, string MarritalStatus, string val, string apointmentmode, string StaffType, string Dept, string ContactNo1, string ContactNo2, string SSC, string SSCPER, string GRADUATION, string GRADPER, string POSRGRADUATION, string GRADPOSTGRAD, string SPECIALIZATION, string GRADSPEC, string DOB, int Age, string station, int outof)
    {
        string strResult = string.Empty;
        string qry = "";
        DateTime InterviewDate = DateTime.Now;
        DateTime DOB1 = DateTime.Now;

        OperationClass operation = new OperationClass();

        if (val == "-1")
        {
            strResult = "-1";
        }
        else if (val == "1")
        {
            InterviewDate = DateTime.ParseExact(Interview_Date, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);

            DOB1 = DateTime.ParseExact(DOB, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);

            string str1 = InterviewDate.ToString("MM/dd/yyyy");
            string str2 = DOB1.ToString("MM/dd/yyyy");

            qry = string.Format(@"INSERT INTO tbl_hrstaff (Interview_Date, Name, Address, ContactNo, Gender, Email, Reference, Post, Experience, Education, Remark, MarritalStatus, Created_On, Created_By,Appointmentmode,StaffType,Department,DOB,Age,ContactNo1,ContactNo2,SSC,SSCPER,GRADUATION,GRADPER,POSRGRADUATION,GRADPOSTGRAD,SPECIALIZATION,GRADSPEC,station,outof)
VALUES('{0}', '{1}', '{2}', '{3}', '{4}', '{5}', '{6}', '{7}', '{8}', '{9}', '{10}', '{11}', GETDATE(), '{12}','{13}','{14}','{15}','{16}','{17}','{18}','{19}','{20}','{21}','{22}','{23}','{24}','{25}','{26}','{27}','{28}',{29});
SELECT @@IDENTITY;",
                   str1,
                   Name.ToUpper(),
                   Address.ToUpper(),
                   ContactNo,
                   Gender.ToUpper(),
                   Email.ToLower(),
                   Reference.ToUpper(),
                   Post.ToUpper(),
                   Experience,
                   Education.ToUpper(),
                   Remark.ToUpper(),
                   MarritalStatus,
                   Convert.ToInt32(HttpContext.Current.Session["UserId"]),
                   apointmentmode.ToUpper(),
                   StaffType,
                   Dept,
                   str2,
                   Age,
                   ContactNo1,
                   ContactNo1,
                   SSC,
                   SSCPER,
                   GRADUATION,
                   GRADPER,
                   POSRGRADUATION,
                   GRADPOSTGRAD,
                   SPECIALIZATION,
                   GRADSPEC,
                   station,
                   outof
                                       );
        }
        else if (val == "2")
        {
            qry = string.Format(@"IF NOT EXISTS(SELECT Id FROM tbl_hrstaff WHERE Name = '{1}')
BEGIN
    UPDATE tbl_HRInterviewMaster SET Name = '{1}', ModifiedOn = GETDATE(), ModifiedBy = '{12}' WHERE Id = {2}
    SELECT '200'
END
ELSE
BEGIN
	SELECT '-1'
END",
 InterviewDate,
   Name.ToUpper(),
   Address.ToUpper(),
   ContactNo,
   Gender.ToUpper(),
   Email.ToLower(),
   Reference.ToUpper(),
   Post.ToUpper(),
   Experience,
   Education.ToUpper(),
   Remark.ToUpper(),
   MarritalStatus,
    Convert.ToInt32(HttpContext.Current.Session["UserId"]),
                   apointmentmode.ToUpper(),
                   StaffType,
                   Dept,
                   DOB1,
                   Age,
                   ContactNo1,
                   ContactNo1,
                   SSC,
                   SSCPER,
                   GRADUATION,
                   GRADPER,
                   POSRGRADUATION,
                   GRADPOSTGRAD,
                   SPECIALIZATION,
                   GRADSPEC,

     Convert.ToInt32(HttpContext.Current.Session["UserID"].ToString()),
     station,
     outof);
        }
        strResult = operation.ExecuteScalar4Command(qry);

        //if (strResult == "10")
        //{
        //    //string staffuser = operation.ExecuteScalar4Command(string.Format(@"select (SUBSTRING(Name,1,2)) + +  (SUBSTRING(ContactNo,6,4)) from tbl_HRInterviewMAster where ID='{0}'", Staff_ID));
        //    string staffuser = operation.ExecuteScalar4Command(string.Format(@"select  'GPM'+ +  (SUBSTRING(ContactNo,6,2))+ +(SUBSTRING(Name,1,2)) from tbl_HRInterviewMAster where ID='{0}'", ilist[0]));
        //    string staffpass = operation.ExecuteScalar4Command(string.Format(@"select (SUBSTRING(Name,1,2) + +  CONVERT(VARCHAR, DATEPART(mi,GETDATE()))+ +CONVERT(varchar,DATEPART(S,GETDATE()))++SUBSTRING(Address,1,2)) AS 'PASSWORD' from tbl_HRInterviewMAster where ID='{0}'", ilist[0]));
        //    string insertpass = string.Format(@"update tbl_HRStaff set StaffPassword='{0}',StaffUser='{2}' where Staff_ID='{1}' ", staffpass, ilist[0], staffuser);
        //    strResult = operation.ExecuteScalar4Command(insertpass);
        //    strResult = staffuser + ' ' + staffpass;
        //}









        if (strResult == null)
        {
            strResult = "-100";
        }
        return strResult;
    }


    [WebMethod]

    public static string UpdateHRInterview(string Interview_Date, string Name, string Address, string ContactNo, string Gender, string Email, string Reference, string Post, string Experience, string Education, string Remark, string MarritalStatus, string val, string Id, string apointmentmode, string StaffType, string Dept, string ContactNo1, string ContactNo2, string SSC, string SSCPER, string GRADUATION, string GRADPER, string POSRGRADUATION, string GRADPOSTGRAD, string SPECIALIZATION, string GRADSPEC, string DOB, int Age, string station, int outof)
    {
        string strResult = string.Empty;
        DataTable dt = new DataTable();
        string qry = "";
        DateTime InterviewDate = DateTime.Now;
        DateTime DOB1 = DateTime.Now;
        OperationClass operation = new OperationClass();
        InterviewDate = DateTime.ParseExact(Interview_Date, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
        string str1 = InterviewDate.ToString("MM/dd/yyyy");
        string str2 = DOB1.ToString("MM/dd/yyyy");

        qry = string.Format(@"UPDATE tbl_hrstaff
	SET Interview_Date = '{0}', Name = '{1}', Address = '{2}', ContactNo = '{3}', Gender = '{4}', Email = '{5}', Reference = '{6}', Post = '{7}', Experience ='{8}', Education = '{9}', Remark='{10}', MarritalStatus='{11}', Modified_On = GETDATE(), Modified_By = '{12}',Appointmentmode='{14}',StaffType='{15}',Department='{16}',DOB='{17}',Age='{18}',ContactNo1='{19}',ContactNo2='{20}',SSC='{21}',SSCPER='{22}',GRADUATION='{23}',GRADPER='{24}',POSRGRADUATION='{25}',GRADPOSTGRAD='{26}',SPECIALIZATION='{27}',GRADSPEC='{28}',station='{29}',outof={30}
	WHERE Id = {13};
	SELECT '200';", str1, Name, Address, ContactNo, Gender, Email, Reference, Post, Experience, Education, Remark, MarritalStatus,
     Convert.ToInt32(HttpContext.Current.Session["UserID"]), Id, apointmentmode.ToUpper(), StaffType, Dept, str2, Age, ContactNo1, ContactNo2, SSC, SSCPER, GRADUATION, GRADPER, POSRGRADUATION, GRADPOSTGRAD, SPECIALIZATION, GRADSPEC, station, outof);


        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);
        return strResult;
    }


    [WebMethod]
    public static string EditHR2(string Id)
    {
        string strResult = string.Empty;
        DataTable dt = new DataTable();
        string qry = string.Empty;
        OperationClass operation = new OperationClass();

        qry = string.Format(@"select Id, isnull(convert(varchar,Interview_Date,103),'')Interview_Date , Name, Address, ContactNo, Gender, Email, Reference, Post, Experience,Education, Appointmentmode,MarritalStatus,StaffType,Department,isnull(convert(varchar,DOB,103),'')DOB,Age,ContactNo1,ContactNo2,SSC,SSCPER,
GRADUATION,GRADPER,POSRGRADUATION,GRADPOSTGRAD,SPECIALIZATION,GRADSPEC,station,outof from tbl_hrstaff where Id='{0}';", Id);
        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);

        return strResult;
    }

    [WebMethod]
    public static string DisplayHRInformation()
    {
        string strResult = string.Empty;
        DataTable dt = new DataTable();
        string qry = string.Empty;
        OperationClass operation = new OperationClass();

        qry = string.Format(@"select Id, isnull(convert(varchar,Interview_Date,103),'')Interview_Date,Name, Address,ContactNo,Gender, Email,Reference,Post,Experience,Education,
        Department,MarritalStatus,isnull(convert(varchar,DOB,103),'')DOB,Age,ContactNo1,ContactNo2,SSC,SSCPER,
isnull(GRADUATION,'')GRADUATION,isnull(CAST(GRADPER AS varchar(10)),'')GRADPER,isnull(POSRGRADUATION,'')POSRGRADUATION,isnull(CAST(GRADPOSTGRAD AS varchar(10)),'')GRADPOSTGRAD,isnull(SPECIALIZATION,'')SPECIALIZATION,isnull(CAST(GRADSPEC AS varchar(10)),'')GRADSPEC,station,outof from tbl_hrstaff");
        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);

        return strResult;

    }

    [WebMethod]
    public static string DeleteHR2(string Id)
    {
        string strResult = string.Empty;
        DataTable dt = new DataTable();
        string qry = string.Empty;
        OperationClass operation = new OperationClass();

        qry = string.Format(@"delete from tbl_hrstaff where Id='{0}';", Id);
        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);

        return strResult;
    }

    [WebMethod]
    public static List<string> EditStaff(int Professor_id)
    
    {
        List<string> ilist = new List<string>();
        OperationClass op = new OperationClass();
        string FullName = string.Empty;
        string sql = string.Empty;
        DataTable dt;
        try
        {
            sql = string.Format(@"SELECT Name, Gender, MarritalStatus,Email,ContactNo,Address,Education,Id as 'Staff_Id',Experience,
station,contactno1,contactno2,reference,experience,GRADUATION,POSRGRADUATION,SPECIALIZATION,stafftype
FROM tbl_HRInterviewMaster
where id='{0}'", Professor_id);
            dt = op.GetTable4Command(sql);

            foreach (DataRow row in dt.Rows)
            {

                if (row["Gender"].ToString() == "1")
                {
                    // Male 
                    FullName = "MR. " + row["Name"].ToString().ToUpper();
                    ilist.Add(FullName + " | " + row["Address"].ToString() + " | " + row["ContactNo"].ToString() + " | "
                    + row["Email"].ToString() + " | " + row["Gender"].ToString() + " | " + row["MarritalStatus"].ToString() + " | " + row["Education"].ToString() + " | " + row["Staff_Id"].ToString() + " | " + row["Experience"].ToString() + " | " + row["station"].ToString() + " | " + row["contactno1"].ToString() + " | " + row["contactno2"].ToString() + " | " + row["reference"].ToString() + " | " + row["GRADUATION"].ToString() + " | " + row["POSRGRADUATION"].ToString() + " | " + row["SPECIALIZATION"].ToString() + " | " + row["stafftype"].ToString());
                }
                else
                {
                    // Female
                    if (row["MarritalStatus"].ToString() == "2")
                    {
                        // Married
                        FullName = "MRS. " + row["Name"].ToString().ToUpper();
                        ilist.Add(FullName + " | " + row["Address"].ToString() + " | " + row["ContactNo"].ToString() + " | "
                           + row["Email"].ToString() + " | " + row["Gender"].ToString() + " | " + row["MarritalStatus"].ToString() + " | " + row["Education"].ToString() + " | " + row["Staff_Id"].ToString() + " | " + row["Experience"].ToString() + " | " + row["station"].ToString() + " | " + row["contactno1"].ToString() + " | " + row["contactno2"].ToString() + " | " + row["reference"].ToString() + " | " + row["GRADUATION"].ToString() + " | " + row["POSRGRADUATION"].ToString() + " | " + row["SPECIALIZATION"].ToString() + " | " + row["stafftype"].ToString());
                    }
                    else
                    {
                        // Unmarried
                        FullName = "MISS. " + row["Name"].ToString().ToUpper();
                        ilist.Add(FullName + " | " + row["Address"].ToString() + " | " + row["ContactNo"].ToString() + " | "
                     + row["Email"].ToString() + " | " + row["Gender"].ToString() + " | " + row["MarritalStatus"].ToString() + " | " + row["Education"].ToString() + " | " + row["Staff_Id"].ToString() + " | " + row["Experience"].ToString() + " | " + row["station"].ToString() + " | " + row["contactno1"].ToString() + " | " + row["contactno2"].ToString() + " | " + row["reference"].ToString() + " | " + row["GRADUATION"].ToString() + " | " + row["POSRGRADUATION"].ToString() + " | " + row["SPECIALIZATION"].ToString() + " | " + row["stafftype"].ToString());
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