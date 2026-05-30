using System;
using System.Collections;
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
using System.Collections.Generic;
using System.IO;
using System.Text;

public partial class Entry_Teacher_Course_Entry : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        //if (Session["UserName"] == null)
        //{
        //    Response.Redirect("~/frmlogin.aspx", false);
        //    return;
        //}
        //if (Session["Acadmicyear"] == null)
        //{
        //    Response.Redirect("~/Master/CompanyMaster.aspx", false);
        //    return;
        //}
        //if (Session["Sname"] == null)
        //{
        //    Response.Redirect("~/Master/OrganisationMaster.aspx", false);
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
    public static List<BusinessEntities> getbookdetails(string BatchCode, string strclass)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();
        try
        {
            string sql = string.Format("select BookName,BookId from tblstudentbookmaster where upper(Batch_Code)='{0}' and Acadmic_Year={1} and Class='{2}'", BatchCode.Trim().ToUpper(), Convert.ToInt32(HttpContext.Current.Session["Year"]), strclass);
            DataTable dtstandard = operation.GetTable4Command(sql);
            for (int i = 0; i < dtstandard.Rows.Count; i++)
            {
                BusinessEntities business = new BusinessEntities();
                business.ClassFor = Convert.ToString(dtstandard.Rows[i]["BookName"]);
                business.ID = Convert.ToInt32(dtstandard.Rows[i]["BookId"]);
                ilist.Add(business);
            }
        }
        catch (Exception ex)
        {
        }
        return ilist;

    }
    [WebMethod]
    public static List<string> GetTeacherNameOnKeyEnter(string TeacherName)
    {
        List<string> ilist = new List<string>();
        OperationClass opration = new OperationClass();
        try
        {
            string selectstatment = string.Format(@"SELECT distinct Teacher_Code,upper(ltrim(rtrim(Teacher_name))) 'Teacher_Name',Email_Id 
FROM tblTeacherMaster where Acadamic_Year={0} and (Teacher_Name like '{1}%')and isnull(iscancel,0)=0 and Post like '%Teacher%' order by Teacher_Code ", Convert.ToInt32(HttpContext.Current.Session["Year"]), TeacherName.Trim());
            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                    ilist.Add(Convert.ToInt32(rows["Teacher_Code"]) + "|" + Convert.ToString(rows["Teacher_Name"]));
            }
        }
        catch (Exception)
        {
        }
        return ilist;
    }
    [WebMethod]
    public static string InsertupdateTeacherSubjectDetails(List<string> ilist)
    {
        string strResult = "";
        string subjectcode = "";
        OperationClass operation = new OperationClass();

        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            operation.AcadmicYear();
        try
        {
            string insertstatement = "";
            //string std = ilist[2].Trim();
            string bookid = operation.ExecuteScalar4Command(string.Format(@"select bookid from tblstudentbookmaster where bookname='{0}' and acadmic_year={1} and batch_code='{2}' and class='{3}'", Convert.ToString(ilist[5].ToUpper()), Convert.ToInt32(HttpContext.Current.Session["Year"]), ilist[0].ToString().Trim().ToUpper(), ilist[2].ToString().Trim().ToUpper()));
            string subject = string.Format(@"if not exists(select * from tblstudentbookmaster where Batch_Code='{0}' and 
                Class=ltrim(rtrim('{1}')) and Acadmic_Year={2}  and BookId={3}) begin select -2 end else begin select 0 end", ilist[0], ilist[2].Trim(), Convert.ToInt32(HttpContext.Current.Session["Year"]), bookid);
            strResult = operation.ExecuteScalar4Command(subject);

            if (ilist[3] == "1")
            {
                insertstatement = string.Format(@"if not exists(select * from tblstudentcourseentry
                    where Batch_Code='{0}' and Class='{2}' and Acadmic_Year={3}
                    and Division='{4}' and BookId='{5}' and Teacher_Code={1} ) 
                    begin insert into tblstudentcourseentry
                                    (Batch_Code,Teacher_Code,Class,Acadmic_Year,Division,BookId,Created_On,Created_By,Date)
                                    values('{0}',{1},'{2}',{3},'{4}','{5}',GETDATE(),{6},'{7}')
                    select 100 end else begin select 150 end ", ilist[0], ilist[6], ilist[2].Trim(),
Convert.ToInt32(HttpContext.Current.Session["Year"]), ilist[4].ToUpper(), bookid, HttpContext.Current.Session["UserID"], ilist[7]);
                strResult = operation.ExecuteScalar4Command(insertstatement);
            }
            else
            {
                string details = operation.ExecuteScalar4Command(string.Format(@"select Teacher_Code from tblTeacherMaster where Teacher_Name='{0}'", Convert.ToString(ilist[1])));
                string id = operation.ExecuteScalar4Command(string.Format(@"select distinct(Teacher_Code) from tblTeachermaster where Teacher_Code={0}", details, Convert.ToInt32(HttpContext.Current.Session["Year"])));
                insertstatement = string.Format(@"if  exists(select * from tblstudentcourseentry 
where Acadmic_Year={3} and ID={10}) begin update tblstudentcourseentry set
                Batch_Code='{0}',Teacher_Code={8},Class=ltrim(rtrim(upper('{2}'))),Acadmic_Year={3},
               Division=upper('{4}'),bookid={5},
               Modified_On=GETDATE(),Modified_By='{6}',Date='{11}' where ID={10} select 50 end else begin select 150 end ",
 ilist[0], ilist[1], ilist[2].Trim(), Convert.ToInt32(HttpContext.Current.Session["Year"]),
 ilist[4].ToUpper(), bookid,
 HttpContext.Current.Session["UserID"], ilist[6], details, id, ilist[9], ilist[7]);
                strResult = operation.ExecuteScalar4Command(insertstatement);
            }
        }
        catch (Exception m)
        {
            return null;
        }
        return strResult;
    }
    [WebMethod]
    public static List<BusinessEntities> getdetails(List<string> ilist)
    {
        string strResult = "";
        string subjectcode = "";
        DataTable dt = new DataTable();
        List<BusinessEntities> ilist1 = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();
        try
        {
            if (ilist[2] == "0")
            {
                if (ilist[6] == null || ilist[6] == "")
                {
//                    dt = operation.GetTable4Command(string.Format(@"select a.ID,b.Teacher_Name,a.Date,c.BookName from tblstudentcourseentry a,tblTeacherMaster b,tblstudentbookmaster c
//where a.Teacher_Code=b.Teacher_Code and a.BookId=c.BookId and a.Acadmic_Year =c.Acadmic_Year and a.acadmic_year={0} and a.batch_code='{1}'", Convert.ToInt32(HttpContext.Current.Session["Year"]), ilist[0].ToUpper()));
                    dt = operation.GetTable4Command(string.Format(@"select a.ID,b.Teacher_Name,a.Date,c.BookName from tblstudentcourseentry a,tblTeacherMaster b,tblstudentbookmaster c
where a.Teacher_Code=b.Teacher_Code and a.BookId=c.BookId and a.Acadmic_Year =c.Acadmic_Year and a.acadmic_year={0} ", Convert.ToInt32(HttpContext.Current.Session["Year"])));
                }
                else
                {
                    dt = operation.GetTable4Command(string.Format(@"select a.ID,b.Teacher_Name,a.Date,c.BookName from tblstudentcourseentry a,tblTeacherMaster b,tblstudentbookmaster c
where a.Teacher_Code=b.Teacher_Code and a.BookId=c.BookId and a.Acadmic_Year =c.Acadmic_Year and a.acadmic_year={0} and a.batch_code='{1}' and a.teacher_code={2}", Convert.ToInt32(HttpContext.Current.Session["Year"]), ilist[0].ToUpper(), ilist[6]));
               
                }
            }
            else if (ilist[2] != "" && (ilist[4] == "" || ilist[4] == "Select"))
            {
                dt = operation.GetTable4Command(string.Format(@"select a.ID,b.Teacher_Name,a.Date,c.BookName from tblstudentcourseentry a,tblTeacherMaster b,tblstudentbookmaster c
where a.Teacher_Code=b.Teacher_Code and a.BookId=c.BookId and a.Acadmic_Year =c.Acadmic_Year and a.acadmic_year={0} and a.batch_code='{1}' and a.class='{2}'", Convert.ToInt32(HttpContext.Current.Session["Year"]), ilist[0].ToUpper(), ilist[2].ToUpper()));
            }
            else if (ilist[2] != "" && ilist[4] != "" && (ilist[5] == "" || ilist[5] == "0"))
            {
                if (ilist[6] == null || ilist[6] == "")
                {
                    dt = operation.GetTable4Command(string.Format(@"select a.ID,b.Teacher_Name,a.Date,c.BookName from tblstudentcourseentry a,tblTeacherMaster b,tblstudentbookmaster c
where a.Teacher_Code=b.Teacher_Code and a.BookId=c.BookId and a.Acadmic_Year =c.Acadmic_Year and a.acadmic_year={0} and a.batch_code='{1}' and a.class='{2}' and a.division='{3}'", Convert.ToInt32(HttpContext.Current.Session["Year"]), ilist[0].ToUpper(), ilist[2].ToUpper(), ilist[4].ToUpper()));
                }
                else
                {
                    dt = operation.GetTable4Command(string.Format(@"select a.ID,b.Teacher_Name,a.Date,c.BookName from tblstudentcourseentry a,tblTeacherMaster b,tblstudentbookmaster c
where a.Teacher_Code=b.Teacher_Code and a.BookId=c.BookId and a.Acadmic_Year =c.Acadmic_Year and a.acadmic_year={0} and a.batch_code='{1}' and a.class='{2}' and a.division='{3}' and a.teacher_code={4}", Convert.ToInt32(HttpContext.Current.Session["Year"]), ilist[0].ToUpper(), ilist[2].ToUpper(), ilist[4].ToUpper(), ilist[6]));

                }
            }
            else if (ilist[2] != "" && ilist[4] != "" && ilist[5] != "" && ilist[6] == "")
            {
                string bookid = operation.ExecuteScalar4Command(string.Format(@"select bookid from tblstudentbookmaster where bookname='{0}' and acadmic_year={1} and batch_code='{2}' and class='{3}'", Convert.ToString(ilist[5].ToUpper()), Convert.ToInt32(HttpContext.Current.Session["Year"]), ilist[0].ToString().Trim().ToUpper(), ilist[2].ToString().Trim().ToUpper()));
                dt = operation.GetTable4Command(string.Format(@"select a.ID,b.Teacher_Name,a.Date,c.BookName from tblstudentcourseentry a,tblTeacherMaster b,tblstudentbookmaster c
where a.Teacher_Code=b.Teacher_Code and a.BookId=c.BookId and a.Acadmic_Year =c.Acadmic_Year and a.acadmic_year={0} and a.batch_code='{1}' and a.class='{2}' and a.division='{3}' and a.bookid={4}", Convert.ToInt32(HttpContext.Current.Session["Year"]), ilist[0].ToUpper(), ilist[2].ToUpper(), ilist[4].ToUpper(), bookid));
            }
            else
            {
                string bookid = operation.ExecuteScalar4Command(string.Format(@"select bookid from tblstudentbookmaster where bookname='{0}' and acadmic_year={1} and batch_code='{2}' and class='{3}'", Convert.ToString(ilist[5].ToUpper()), Convert.ToInt32(HttpContext.Current.Session["Year"]), ilist[0].ToString().Trim().ToUpper(), ilist[2].ToString().Trim().ToUpper()));
                dt = operation.GetTable4Command(string.Format(@"select a.ID,b.Teacher_Name,a.Date,c.BookName from tblstudentcourseentry a,tblTeacherMaster b,tblstudentbookmaster c
where a.Teacher_Code=b.Teacher_Code and a.BookId=c.BookId and a.Acadmic_Year =c.Acadmic_Year and a.acadmic_year={0} and a.batch_code='{1}' and a.class='{2}' and a.division='{3}' and a.bookid={4} and a.Teacher_Code={5}", Convert.ToInt32(HttpContext.Current.Session["Year"]), ilist[0].ToUpper(), ilist[2].ToUpper(), ilist[4].ToUpper(), bookid, ilist[6]));
            }
            foreach (DataRow dr in dt.Rows)
            {
                BusinessEntities buss = new BusinessEntities();
                buss.ID = Convert.ToInt32(dr["ID"]);
                buss.Name = Convert.ToString(dr["Teacher_Name"]);
                buss.Date = Convert.ToString(dr["Date"]);
                buss.BookName = Convert.ToString(dr["BookName"]);
                ilist1.Add(buss);
            }
        }
        catch (Exception ex)
        {
            return null;
        }
        return ilist1;
    }
    [WebMethod]
    public static List<BusinessEntities> getdetailsforupdate(int code)
    {
        string resultstring = "";
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();
        try
        {
            DataTable dt = operation.GetTable4Command(string.Format(@"select a.ID,a.BookId,a.Teacher_Code,a.batch_code,a.class,a.division,c.bookname,b.teacher_name,a.date from tblstudentcourseentry a, tblTeacherMaster b,tblstudentbookmaster c 
WHERE a.ID={0} AND a.acadmic_year={1} and a.bookid=c.bookid and b.teacher_code=a.teacher_code", code, Convert.ToInt32(HttpContext.Current.Session["Year"])));
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    BusinessEntities buss = new BusinessEntities();
                    buss.ID = Convert.ToInt32(dr["ID"]);
                    buss.Day = Convert.ToInt32(dr["BookId"]);
                    buss.NO = Convert.ToInt32(dr["Teacher_Code"]);
                    buss.BatchCode = Convert.ToString(dr["batch_code"]);
                    buss.Classname = Convert.ToString(dr["class"]);
                    buss.Division = Convert.ToString(dr["division"]);
                    buss.BookName = Convert.ToString(dr["bookname"]);
                    buss.Name = Convert.ToString(dr["teacher_name"]).ToUpper();
                    buss.Date = Convert.ToString(dr["date"]);
                    ilist.Add(buss);
                }
            }
        }
        catch (Exception ex)
        {

        }
        return ilist;
    }
}