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

public partial class HR_Interview : System.Web.UI.Page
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

        //if (Session["UserName"] == null)
        //{
        //    Response.Redirect("~/frmlogin.aspx", false);
        //    return;
        //}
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

        string qry = string.Format(@"SELECT DISTINCT GroupName FROM tblworkgroupmaster;");
        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);

        return strResult;
    }

    //[WebMethod]
    //public static List<string> GetPostAutocomplete(string PostName)
    //{
    //    List<string> ilist = new List<string>();
    //    OperationClass operation = new OperationClass();
    //    string qry = string.Empty;
    //    DataTable dt = new DataTable();

    //    qry = string.Format(@"SELECT DISTINCT GroupName FROM tblworkgroupmaster;");
    //    dt = operation.GetTable4Command(qry);

    //    foreach (DataRow drow in dt.Rows)
    //    {
    //        ilist.Add(drow[0].ToString().ToUpper());
    //    }

    //    return ilist;
    //}

    [WebMethod]
    public static string NewInterviewDetails(string Interview_Date, string Name, string Address, string ContactNo, string Gender, string Email, string Reference, string Post, string Experience, string Education, string Remark, string MarritalStatus, string val, string apointmentmode, string StaffType, string Dept)
    {
        string strResult = string.Empty;
        string qry = "";
        DateTime InterviewDate = DateTime.Now;
        OperationClass operation = new OperationClass();

        if (val == "-1")
        {
            strResult = "-1";
        }
        else if (val == "1")
        {
            InterviewDate = DateTime.ParseExact(Interview_Date, "dd/MM/yyyy",DateTimeFormatInfo.InvariantInfo,DateTimeStyles.None);
            string str1 = InterviewDate.ToString("MM/dd/yyyy");
            qry = string.Format(@"INSERT INTO tbl_HRInterviewMaster (Interview_Date, Name, Address, ContactNo, Gender, Email, Reference, Post, Experience, Education, Remark, MarritalStatus, Created_On, Created_By,Appointmentmode,StaffType,Department,isduplicate,iscancel)
VALUES('{0}', '{1}', '{2}', '{3}', '{4}', '{5}', '{6}', '{7}', '{8}', '{9}', '{10}', '{11}', GETDATE(), '{12}','{13}','{14}','{15}',0,0);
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
                   Dept.ToUpper()
                   );
        }
        else if (val == "2")
        {
            qry = string.Format(@"IF NOT EXISTS(SELECT Id FROM tbl_HRInterviewMaster WHERE Name = '{1}')
BEGIN
    UPDATE tbl_HRInterviewMaster SET Name = '{1}', ModifiedOn = GETDATE(), ModifiedBy = '{1}' WHERE Id = {2}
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

     Convert.ToInt32(HttpContext.Current.Session["UserID"].ToString()));
        }
        strResult = operation.ExecuteScalar4Command(qry);
        if (strResult == null)
        {
            strResult="-100";
        }
        return strResult;
    }


    [WebMethod]

    public static string UpdateHRInterview(string Interview_Date, string Name, string Address, string ContactNo, string Gender, string Email, string Reference, string Post, string Experience, string Education, string Remark, string MarritalStatus, string val, string Id, string apointmentmode, string StaffType, string Dept)
    {
        string strResult = string.Empty;
        DataTable dt = new DataTable();
        string qry = "";
        DateTime InterviewDate = DateTime.Now;
        OperationClass operation = new OperationClass();
        InterviewDate = DateTime.ParseExact(Interview_Date, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
        string str1 = InterviewDate.ToString("MM/dd/yyyy");
        qry = string.Format(@"UPDATE tbl_HRInterviewMaster
	SET Interview_Date = '{0}', Name = '{1}', Address = '{2}', ContactNo = '{3}', Gender = '{4}', Email = '{5}', Reference = '{6}', Post = '{7}', Experience ='{8}', Education = '{9}', Remark='{10}', MarritalStatus='{11}', Modified_On = GETDATE(), Modified_By = '{12}',Appointmentmode='{14}',StaffType='{15}',Department='{16}'
	WHERE Id = {13};
	SELECT '200';", str1, Name, Address, ContactNo, Gender, Email, Reference, Post, Experience, Education, Remark, MarritalStatus,
     Convert.ToInt32(HttpContext.Current.Session["UserID"]), Id, apointmentmode.ToUpper(), StaffType,Dept);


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

        qry = string.Format(@"select Id, isnull(convert(varchar,Interview_Date,103),'')Interview_Date , Name, Address, ContactNo, Gender, Email, Reference, Post, Experience,Education, Appointmentmode,MarritalStatus,StaffType,Department from tbl_HRInterviewMaster where Id='{0}';", Id);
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
        Appointmentmode,MarritalStatus from tbl_HRInterviewMaster");
        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);

        return strResult;
    
    }

}
