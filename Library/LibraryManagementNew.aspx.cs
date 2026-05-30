using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.Services;
using System.Data;
using System.Globalization;

public partial class Library_LibraryManagementNew : System.Web.UI.Page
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
    public static string GetDetails(string AccessionNo)
    {
        string strResult = "";
        OperationClass operation=new OperationClass();
        string selectStatement = string.Format(@"Select Book_category,Author,BookTitle,status,RackNumber from tblbookmaster where BookCode='{0}'", AccessionNo);
        DataTable dt = operation.GetTable4Command(selectStatement);
        strResult = operation.ConvertDataTableTojSonString(dt);
        return strResult;
    }
    //Autocomplete AccessionNO
    [WebMethod]
    public static List<string> AccessAutoComple(string AccessionNo)
    {
        List<string> ilist = new List<string>();
        OperationClass operation = new OperationClass();

//        string sql = string.Format(@"Select distinct a.BookCode,c.categoryname,a.Author,a.BookTitle,a.status,a.RackNumber from  tblbookmaster a, tblbooktypemaster c
//where   a.Book_Category=c.category_id  and  BookCode not in (Select distinct AccessionNo from tbl_Libraryentry where active=1 )
//and BookCode Like '%{0}%'", AccessionNo);

        string sql = string.Format(@"Select distinct a.BookCode,c.categoryname,a.Author,a.BookTitle,a.status,a.RackNumber from  tblbookmaster a, tblbooktypemaster c
where  BookCode not in (Select distinct AccessionNo from tbl_Libraryentry where active=1 )
and BookCode Like '%{0}%'", AccessionNo);
        DataTable dt = operation.GetTable4Command(sql);

        foreach (DataRow row in dt.Rows)
        {
            ilist.Add(row["BookCode"].ToString() + " | " + row["categoryname"].ToString() + " | " + row["Author"].ToString()
                + " | " + row["BookTitle"].ToString() + " | " + row["status"].ToString() + " | " + row["RackNumber"].ToString());
        }

        return ilist;
    }
   

    [WebMethod]
    public static List<string> GetStudentNameAutoComple(string StudentCode)
    {
        List<string> ilist = new List<string>();
        OperationClass operation = new OperationClass();

        List<BusinessEntities> sectionBatchList = OperationClass.CheckSectionBatchmaster(Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(HttpContext.Current.Session["UserID"]));
        List<string> batchCodes = sectionBatchList.Select(x => x.BatchCode).Where(code1 => !string.IsNullOrWhiteSpace(code1)).ToList();
        string BatchCodeList = "'" + string.Join("','", batchCodes) + "'";
        string sql = string.Format(@"Select distinct Applicant_type,a.Surname,a.Name,a.Father_Name,b.BatchCode,b.Batch_ID,c.PRN_No,
CONVERT(varchar(10), DATEADD(DAY, +15, GETDATE()),103)DueDate  from tbladmissionfeemaster a,tblbatchmaster	b,tblstudentmaster c
where applicant_type like '{0}%' and a.Class_Name=b.Batch_for and a.Applicant_type=c.Student_Code and Applicant_type!='NEW'
and a.acadmic_year= b.acadmic_year and a.acadmic_year={1} and a.batch_code in ({2})", StudentCode,HttpContext.Current.Session["year"],BatchCodeList);
        DataTable dt = operation.GetTable4Command(sql);

        foreach (DataRow row in dt.Rows)
        {
            ilist.Add(row["Applicant_type"].ToString() + " | " + row["Surname"].ToString() + " | " + row["Name"].ToString()
                + " | " + row["Father_Name"].ToString() + " | " + row["BatchCode"].ToString() + " | " + row["Batch_ID"].ToString() + " | " + row["PRN_No"].ToString() + " | " + row["DueDate"].ToString());
        }
        return ilist;
    }
    [WebMethod]
    public static List<string> GetStudentNameAutoCompleAru(string StudentCode)
    {
        List<string> ilist = new List<string>();
        OperationClass operation = new OperationClass();
        List<BusinessEntities> sectionBatchList = OperationClass.CheckSectionBatchmaster(Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(HttpContext.Current.Session["UserID"]));
        List<string> batchCodes = sectionBatchList.Select(x => x.BatchCode).Where(code1 => !string.IsNullOrWhiteSpace(code1)).ToList();
        string BatchCodeList = string.Join(",", batchCodes);
        string[] AruName = { "@StudentCode", "@year", "@BatchCode" };
        object[] AruValue = { StudentCode, HttpContext.Current.Session["year"],BatchCodeList };
        DataTable dt = operation.Arvind_Returndt("Arvind_GetStudentDataForLibraryBookIssue", AruName, AruValue);
        foreach (DataRow row in dt.Rows)
        {
            ilist.Add(row["Applicant_type"].ToString() + " | " + row["Surname"].ToString() + " | " + row["Name"].ToString()
                + " | " + row["Father_Name"].ToString() + " | " + row["BatchCode"].ToString() + " | " + row["Batch_ID"].ToString() + " | " + row["PRN_No"].ToString() + " | " + row["DueDate"].ToString());
        }
        return ilist;
    }
    [WebMethod]
    public static List<string> Aru_AccessAutoComple(string AccessionNo)
    {
        List<string> ilist = new List<string>();
        OperationClass operation = new OperationClass();         
        string[] AruName = { "@AccessionNo" };
        object[] AruValue = { AccessionNo };
        DataTable dt = operation.Arvind_Returndt("Arvind_GetStudentDataForLibraryBookIssueList", AruName, AruValue);
        foreach (DataRow row in dt.Rows)
        {
            ilist.Add(row["BookCode"].ToString() + " | " + row["categoryname"].ToString() + " | " + row["Author"].ToString()
                + " | " + row["BookTitle"].ToString() + " | " + row["status"].ToString() + " | " + row["RackNumber"].ToString());
        }

        return ilist;
    }
    [WebMethod]
    public static string studentcode1(string StudentCode) 
    {
        string strResult = "";
        OperationClass operation = new OperationClass();
        string selectStatement = string.Format(@"select Applicant_type,a.SurName,a.Name,a.Father_Name,batchCode,PRN_No,CONVERT(varchar(10), DATEADD(DAY, +15, GETDATE()),103)	DueDate  
 from tbladmissionfeemaster a,tblbatchmaster_new b,tblstudentmaster c where 
 a.batch_id=b.batch_id and a.acadmic_year=b.acadmic_year and  a.Applicant_type=c.Student_Code
 and Applicant_type='{0}'", StudentCode);
        DataTable dt = operation.GetTable4Command(selectStatement);
            strResult= operation.ConvertDataTableTojSonString(dt);
            return strResult;
    }



    [WebMethod]
    public static string InsetMethod(string StudentCode, string AccessionNo, string BooksTaken, string IssueDate, string DueDate, string RadioVal, string StaffID)
   {
        string strREsult = "";
        string selectStatement = "";
        OperationClass operation = new OperationClass();
        DateTime dateofissue = DateTime.ParseExact(IssueDate, "dd/MM/yyyy", CultureInfo.InvariantCulture);
        DateTime dateofreturn = DateTime.ParseExact(DueDate, "dd/MM/yyyy", CultureInfo.InvariantCulture);

        string a = dateofreturn.ToString("MM/dd/yyyy");
        string b = dateofissue.ToString("MM/dd/yyyy");
        try
        {
            if (RadioVal == "1")
            {
                selectStatement = string.Format(@"IF NOT EXISTS (SELECT Id FROM tbl_Libraryentry WHERE  AccessionNo = '{1}'  and active=1 )
BEGIN
INSERT INTO tbl_Libraryentry 
	(studentcode,AccessionNo,noofbooktaken,Issuedate,active,created_on,created_by,DueDate,Borrowtype)
	  VALUES ('{0}', '{1}', '{2}','{3}',1, GETDATE(),'{4}','{5}','Student')	
  select @@Identity
end else 
begin 
select '-10'
end",
            StudentCode,
            AccessionNo,
           BooksTaken,
          b
,
            Convert.ToInt32(HttpContext.Current.Session["UserID"].ToString()), a);  //used for created by
            }
            else if (RadioVal == "2")
            {
                //                selectStatement = string.Format(@"IF NOT EXISTS (SELECT Id FROM tbl_Libraryentry WHERE  AccessionNo = '{1}'  and active=1 )
                //BEGIN
                //INSERT INTO tbl_Libraryentry 
                //	(StaffId,AccessionNo,noofbooktaken,Issuedate,active,created_on,created_by,DueDate,Borrowtype)	 
                //    VALUES ('{0}', '{1}', '{2}','{3}',1, GETDATE(),'{4}','{5}','Staff')	
                //  select @@Identity
                //end else 
                //begin 
                //select '-10'
                //end",
                //            StaffID,
                //            AccessionNo,
                //           BooksTaken,
                //           b,
                //            Convert.ToInt32(HttpContext.Current.Session["UserID"].ToString()),a);
                selectStatement = string.Format(@"IF NOT EXISTS (SELECT Id FROM tbl_Libraryentry WHERE  AccessionNo = '{1}'  and active=1 )
BEGIN
INSERT INTO tbl_Libraryentry 
	(StaffId,AccessionNo,noofbooktaken,Issuedate,active,created_on,created_by,DueDate,Borrowtype)
	  VALUES ('{0}', '{1}', '{2}','{3}',1, GETDATE(),'{4}','{5}','Staff')	
  select @@Identity
end else 
begin 
select '-10'
end",
                            StaffID,
                            AccessionNo,
                           BooksTaken,
                          b
                ,
                            Convert.ToInt32(HttpContext.Current.Session["UserID"].ToString()), a);  //used for created by
            }



            strREsult = operation.ExecuteScalar4Command(selectStatement);
            if (strREsult == null)
            {
                strREsult = "-10";
            }
        }
        catch(Exception acc)
        {
            strREsult = "-100";
        }
        return strREsult;
    }



    [WebMethod]
    public static string TakenBooks(string StudentCode)  
    {
        string strREsult = "";
        OperationClass operation = new OperationClass();

        string strQuery = string.Format(@"if exists(Select * from tbl_Libraryentry where studentcode='{0}') begin Select isnull(sum(noofbooktaken),0) from tbl_Libraryentry where studentcode='{0}'
and active=1 end else begin select 0 end", StudentCode);

        strREsult = operation.ExecuteScalar4Command(strQuery);

        return strREsult;
    }


    [WebMethod]
    public static List<string> GetStaffName(string StaffName)
    {
        List<string> ilist = new List<string>();
        OperationClass operation = new OperationClass();
        string FullName = "";

        //string sql = string.Format(@"Select Id, Name, Gender,MarritalStatus,CONVERT(varchar(10), DATEADD(DAY, +15, GETDATE()),103)DueDate from tbl_HRInterviewMaster where name like '%{0}%' ", StaffName);
        //string sql = string.Format(@"select distinct Staff_ID,name,MarritalStatus,CONVERT(varchar(10), DATEADD(DAY, +15, GETDATE()), 103)DueDate,*from tbl_HRStaffNew
        // where acadmic_year = {1} and name like '%{0}%' ", StaffName,Convert.ToInt32(HttpContext.Current.Session["Year"]));
        #region //New
        string sql = string.Format(@"select distinct Staff_ID as Id,Gender,name,MarritalStatus,CONVERT(varchar(10), DATEADD(DAY, +15, GETDATE()), 103)DueDate from tbl_HRStaffNew
         where acadmic_year = {1} and name like '%{0}%' ", StaffName, Convert.ToInt32(HttpContext.Current.Session["Year"]));
        #endregion
        DataTable dt = operation.GetTable4Command(sql);

        foreach (DataRow row in dt.Rows)
        {

            if (row["Gender"].ToString() == "1")
            {
                // Male 
                FullName = row["Name"].ToString().ToUpper();
                //ilist.Add(FullName + " | " + row["Interview_Date"].ToString() + " | " + row["Id"].ToString());
                ilist.Add(row["Name"].ToString().ToUpper() + " | " + row["Id"].ToString() + " | " + row["DueDate"].ToString());
            }
            else
            {
                // Female
                if (row["MarritalStatus"].ToString() == "1")
                {
                    // Married
                    //FullName = "MRS. " + row["Name"].ToString().ToUpper();
                    ilist.Add(row["Name"].ToString().ToUpper() + " | " + row["Id"].ToString() + " | " + row["DueDate"].ToString());
                }
                else
                {
                    // Unmarried
                    //FullName = "MISS. " + row["Name"].ToString().ToUpper();
                    ilist.Add(row["Name"].ToString().ToUpper() + " | " + row["Id"].ToString() + " | " + row["DueDate"].ToString());
                }
            }

        }

        return ilist;

    }




    [WebMethod]
    public static string GetAvailableBooks(string Author, string Category, string Title)
    {
        string strResult = "";
        OperationClass operation = new OperationClass();
        string statement = string.Format(@"Select Count(*)-(Select Count(*) from tbl_Libraryentry where active=1 and AccessionNo in (Select distinct BookCode from 
tblbookmaster where Author='{0}' and BookTitle='{1}')) from tblbookmaster where Author='{0}' and BookTitle='{1}' ",Author,Title);

        strResult = operation.ExecuteScalar4Command(statement);

        return strResult;
    }




}