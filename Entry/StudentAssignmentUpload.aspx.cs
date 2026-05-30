using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.Services;
using System.Data;
using System.Globalization;
using System.Windows.Forms;


public partial class Entry_StudentAssignmentUpload : System.Web.UI.Page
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

        //if (Session["UserName"] == null)
        //{
        //    Response.Redirect("~/frmlogin.aspx", false);
        //    return;
        //}
    }


    [WebMethod]
    public static List<BusinessEntities> GetSubjectType(string strclass)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            string selectstatment = string.Format(@"select distinct subjectCode,Title from tblcoursemaster 
where class_name='{0}' and acadmic_year={1} ", strclass.Trim(), Convert.ToInt32(HttpContext.Current.Session["Year"]));
            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                {
                    BusinessEntities business = new BusinessEntities();
                    business.Title = Convert.ToString(rows["Title"]).ToUpper();
                    business.Code = Convert.ToString(rows["subjectCode"]);
                    ilist.Add(business);
                }

            }

        }
        catch (Exception ec)
        {
            return null;
        }
        return ilist;
    }


    [WebMethod]
    public static string InsertNotes(string batch, string std, string div, string sub, string Path, string FileName, string Date, string Day, string radio)
    {
        string strResult = "", insertStatement = "";
        DateTime newdate = new DateTime();
        OperationClass operation = new OperationClass();
        try
        {

            if (Date != "null" && Date != "" && Date != "dd/MM/yyyy" && Date != null)
            {
                newdate = DateTime.ParseExact(Date, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                Date = newdate.ToString("MM/dd/yyyy");
            }
            else
            {
                Date = null;
            }

            if (radio == "1")
            {

                insertStatement = string.Format(@"if not exists(Select * from tbl_TeacherAssigment where id='-10')begin Insert into tbl_TeacherAssigment 
(Section,Standard,SubjectName,Divsion,FilePath,FileName,CreatedOn,CreatedBy,ModifiedOn,ModifiedBy, Date, Day,Acadmic_year,Division)values
('{0}','{1}','{3}','{2}','{4}','{5}',getDate(),'{8}',null,null,'{6}','{7}','{9}','{2}')select 100 end else begin select -100 end",
        batch, std, div, sub, Path, FileName, Date, Day, HttpContext.Current.Session["UserID"], HttpContext.Current.Session["year"]);
            }

            else
            {
                string checkid = operation.ExecuteScalar4Command(string.Format(@"select ID from tbl_TeacherAssigment where  day='{7}' and 
                Standard='{1}' and Divsion='{2}' and SubjectName='{3}' and FileName='{5}'", batch, std, div, sub, Path, FileName, Date, Day));

                insertStatement = string.Format(@"if exists(select * from tbl_TeacherAssigment where ID={0}) begin update tbl_TeacherAssigment  
    set Date='{1}',Day='{2}',FileName='{3}',ModifiedOn= GETDATE(),
 ModifiedBy= {4} where ID={0} select 50 end else begin select -100 end ",
batch, std, div, sub, Path, FileName, Date, Day, HttpContext.Current.Session["UserID"], HttpContext.Current.Session["year"]);
            }

            strResult = operation.ExecuteScalar4Command(insertStatement);
            if (strResult == null)
            {
                strResult = "-100";
            }

            return strResult;
        }

        catch (Exception)
        {
        }
        return strResult;
    }

    [WebMethod]
    public static List<string> GetSubjectCodewithbatchidsemester(string Batch, string Semester, string Subject)
    {
        List<string> ilist = new List<string>();
        string selectStatement = "";
        OperationClass operation = new OperationClass();

        selectStatement = string.Format(@"Select distinct subjectCode,Title from tblcoursemaster where Batch_ID='{0}' and Semester='{1}' and acadmic_year='{2}' and 
Title like '%{3}%' ",
            Batch, Semester, HttpContext.Current.Session["Year"], Subject);

        DataTable dt = operation.GetTable4Command(selectStatement);
        if (dt.Rows.Count > 0)
        {
            foreach (DataRow row in dt.Rows)
            {
                ilist.Add(row["Title"].ToString() + " | " + row["subjectCode"].ToString());
            }
        }

        return ilist;
    }

    [WebMethod]
    public static string GetDayName(string Date)
    {
        string strResult = "";
        OperationClass operation = new OperationClass();
        if (Date != "")
        {
            DateTime today = DateTime.ParseExact(Date, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
            Date = today.ToString("MM/dd/yyyy");

            strResult = operation.ExecuteScalar4Command(string.Format(@"select DATENAME(weekday,'{0}')", Date));
        }
        else
        {
            strResult = operation.ExecuteScalar4Command(string.Format(@"select DATENAME(weekday,getDate())"));
        }
        return strResult;
    }

    [WebMethod]
    public static List<BusinessEntities> existholydetail(string ID)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();
        try
        {
            string sql = "";
            if (ID == "0")
            {
                sql = string.Format(@"select  ID,Section,Divsion,Standard,SubjectName,FileName,CONVERT(varchar,Date, 103) Date,Day from tbl_TeacherAssigment where FileName is not null");

            }
            else
            {
                sql = string.Format(@"select  ID,Section,Divsion,Standard,SubjectName,FileName,CONVERT(varchar,Date, 103) Date,Day from tbl_TeacherAssigment where ID={0}", ID);

            }
            DataTable dt = operation.GetTable4Command(sql);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();
                    bussiness.Class = Convert.ToInt32(row["ID"]);
                    bussiness.BatchFor = Convert.ToString(row["Date"]);
                    bussiness.Access = Convert.ToString(row["Day"]);
                    bussiness.ClassGroup = Convert.ToString(row["SubjectName"]);
                    bussiness.Name = Convert.ToString(row["FileName"]);
                    bussiness.MotherMail = Convert.ToString(row["Section"]);
                    bussiness.FatherMail = Convert.ToString(row["Standard"]);
                    bussiness.Division = Convert.ToString(row["Divsion"]);
                    ilist.Add(bussiness);
                }
            }
        }
        catch (Exception ex)
        {
            return null;
        }
        return ilist;
    }

    [WebMethod]
    public static string DeleteMssg(string ID)
    {
        OperationClass operation = new OperationClass();
        string strResult = "";
        string query = string.Format(@"if exists(Select * from tbl_TeacherAssigment where Id='{0}')
begin delete from tbl_TeacherAssigment where Id='{0}'
 Select 100
end else begin select -100 end
 ", ID);
        strResult = operation.ExecuteScalar4Command(query);
        return strResult;
    }

    [WebMethod]
    public static string GetBranchList(string BankId, string BatchCode)
    {

        string strResult = string.Empty;
        string qry = string.Empty;
        DataTable dt = new DataTable();
        OperationClass operation = new OperationClass();

        string checkbatchid = operation.ExecuteScalar4Command(string.Format(@"select batch_id from tblbatchmaster where batchcode='{0}' and acadmic_year='{1}'", BatchCode, HttpContext.Current.Session["Year"]));

        qry = string.Format(@"SELECT distinct Title FROM tblcoursemaster WHERE batch_id ={0} and acadmic_year='{1}' and semester={2};", checkbatchid, HttpContext.Current.Session["Year"], BankId);
        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);
        return strResult;
    }

}