using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Xml.Linq;
using System.Web.Services;
using System.Collections.Generic;
using System.IO;
using System.Text;

public partial class Reports_COURSEDETAILS : System.Web.UI.Page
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
    public static List<BusinessEntities> getbookdetails(string BatchCode, string strclass, string division)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();
        try
        {
            string sql = string.Format("select BookName,BookId from tblstudentbookmaster where upper(Batch_Code)='{0}' and Acadmic_Year={1} and Class='{2}' and division='{3}'", BatchCode.Trim().ToUpper(), Convert.ToInt32(HttpContext.Current.Session["Year"]), strclass, division);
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
    //[WebMethod]
    //public static List<BusinessEntities> teachersubjectdetails()
    //{
    //   List<BusinessEntities> ilist=new List<BusinessEntities>();
    //   OperationClass operation = new OperationClass();
    //    try
    //    {
    //        if (Convert.ToString(HttpContext.Current.Session["UserName"]) == "admin")
    //        {

    //        }
    //    }
    //    catch (Exception ex)
    //    {
    //    }
    //    return ilist;
    //}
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
            //if (ilist[2] == "0")
            //{
            if (Convert.ToString(ilist[5]) == "1")
            {
                string bookid = operation.ExecuteScalar4Command(string.Format(@"select bookid from tblstudentbookmaster where bookname='{0}' and acadmic_year={1} and batch_code='{2}' and class='{3}' and division='{4}'", Convert.ToString(ilist[4].ToUpper()), Convert.ToInt32(HttpContext.Current.Session["Year"]), ilist[0].ToString().Trim().ToUpper(), ilist[1].ToString().Trim().ToUpper(), ilist[3].ToString().Trim().ToUpper()));
                dt = operation.GetTable4Command(string.Format(@"select a.Bookid,a.BookName,b.moduleid,b.modulename,c.indexid,c.Indexname, b.Ischecked as Modulecheck,c.Ischecked as Indexcheck 
from tblstudentbookmaster a right join tblstudentmodulemaster b on a.bookid=b.bookid 
left join tblStudentIndexmaster c on a.bookid=c.bookid and b.moduleid=c.moduleid
where a.acadmic_year={0} and a.bookid={1} and a.acadmic_year=b.acadmic_year and c.Ischecked=1 and b.Ischecked=c.Ischecked
", Convert.ToInt32(HttpContext.Current.Session["Year"]), bookid));
            }
            else
            {
                string bookid = operation.ExecuteScalar4Command(string.Format(@"select bookid from tblstudentbookmaster where bookname='{0}' and acadmic_year={1} and batch_code='{2}' and class='{3}' and division='{4}'", Convert.ToString(ilist[4].ToUpper()), Convert.ToInt32(HttpContext.Current.Session["Year"]), ilist[0].ToString().Trim().ToUpper(), ilist[1].ToString().Trim().ToUpper(), ilist[3].ToString().Trim().ToUpper()));
                dt = operation.GetTable4Command(string.Format(@"select a.Bookid,a.BookName,b.moduleid,b.modulename,c.indexid,c.Indexname, b.Ischecked as Modulecheck,c.Ischecked as Indexcheck 
from tblstudentbookmaster a right join tblstudentmodulemaster b on a.bookid=b.bookid 
left join tblStudentIndexmaster c on a.bookid=c.bookid and b.moduleid=c.moduleid
where a.acadmic_year={0} and a.bookid={1} and a.acadmic_year=b.acadmic_year and isnull(c.Ischecked,0) !=1
", Convert.ToInt32(HttpContext.Current.Session["Year"]), bookid));
            }
            //            }
            //            else if (ilist[2] != "" && (ilist[4] == "" || ilist[4] == "Select"))
            //            {
            //                dt = operation.GetTable4Command(string.Format(@"select a.ID,b.Teacher_Name,a.Date,c.BookName from tblstudentcourseentry a,tblTeacherMaster b,tblstudentbookmaster c
            //where a.Teacher_Code=b.Teacher_Code and a.BookId=c.BookId and a.Acadmic_Year =c.Acadmic_Year and a.acadmic_year={0} and a.batch_code='{1}' and a.class='{2}'", Convert.ToInt32(HttpContext.Current.Session["Year"]), ilist[0].ToUpper(), ilist[2].ToUpper()));
            //            }
            //            else if (ilist[2] != "" && ilist[4] != "" && (ilist[5] == "" || ilist[5] == "0"))
            //            {
            //                    dt = operation.GetTable4Command(string.Format(@"select a.ID,b.Teacher_Name,a.Date,c.BookName from tblstudentcourseentry a,tblTeacherMaster b,tblstudentbookmaster c
            //where a.Teacher_Code=b.Teacher_Code and a.BookId=c.BookId and a.Acadmic_Year =c.Acadmic_Year and a.acadmic_year={0} and a.batch_code='{1}' and a.class='{2}' and a.division='{3}' and a.teacher_code={4}", Convert.ToInt32(HttpContext.Current.Session["Year"]), ilist[0].ToUpper(), ilist[2].ToUpper(), ilist[4].ToUpper(), ilist[6]));

            //            }
            //            else if (ilist[2] != "" && ilist[4] != "" && ilist[5] != "")
            //            {
            //                string bookid = operation.ExecuteScalar4Command(string.Format(@"select bookid from tblstudentbookmaster where bookname='{0}' and acadmic_year={1} and batch_code='{2}' and class='{3}'", Convert.ToString(ilist[5].ToUpper()), Convert.ToInt32(HttpContext.Current.Session["Year"]), ilist[0].ToString().Trim().ToUpper(), ilist[2].ToString().Trim().ToUpper()));
            //                dt = operation.GetTable4Command(string.Format(@"select a.ID,b.Teacher_Name,a.Date,c.BookName from tblstudentcourseentry a,tblTeacherMaster b,tblstudentbookmaster c
            //where a.Teacher_Code=b.Teacher_Code and a.BookId=c.BookId and a.Acadmic_Year =c.Acadmic_Year and a.acadmic_year={0} and a.batch_code='{1}' and a.class='{2}' and a.division='{3}' and a.bookid={4}", Convert.ToInt32(HttpContext.Current.Session["Year"]), ilist[0].ToUpper(), ilist[2].ToUpper(), ilist[4].ToUpper(), bookid));
            //            }
            //            else
            //            {
            //                string bookid = operation.ExecuteScalar4Command(string.Format(@"select bookid from tblstudentbookmaster where bookname='{0}' and acadmic_year={1} and batch_code='{2}' and class='{3}'", Convert.ToString(ilist[5].ToUpper()), Convert.ToInt32(HttpContext.Current.Session["Year"]), ilist[0].ToString().Trim().ToUpper(), ilist[2].ToString().Trim().ToUpper()));
            //                dt = operation.GetTable4Command(string.Format(@"select a.ID,b.Teacher_Name,a.Date,c.BookName from tblstudentcourseentry a,tblTeacherMaster b,tblstudentbookmaster c
            //where a.Teacher_Code=b.Teacher_Code and a.BookId=c.BookId and a.Acadmic_Year =c.Acadmic_Year and a.acadmic_year={0} and a.batch_code='{1}' and a.class='{2}' and a.division='{3}' and a.bookid={4} and a.Teacher_Code={5}", Convert.ToInt32(HttpContext.Current.Session["Year"]), ilist[0].ToUpper(), ilist[2].ToUpper(), ilist[4].ToUpper(), bookid, ilist[6]));
            //            }
            foreach (DataRow dr in dt.Rows)
            {
                BusinessEntities buss = new BusinessEntities();
                buss.ID = Convert.ToInt32(dr["Bookid"]);
                buss.BookName = Convert.ToString(dr["BookName"]);
                buss.AccountId = Convert.ToInt32(dr["moduleid"] == DBNull.Value ? "" : dr["moduleid"]);
                buss.Name = Convert.ToString(dr["modulename"] == DBNull.Value ? "" : dr["modulename"]);
                buss.ColContactNo = Convert.ToString(dr["indexid"] == DBNull.Value ? "0" : dr["indexid"]);
                buss.Name1 = Convert.ToString(dr["Indexname"] == DBNull.Value ? "" : dr["Indexname"]);
                buss.Is_Handicap = Convert.ToString(dr["Modulecheck"] == DBNull.Value ? "0" : dr["Modulecheck"]);
                buss.Remark1 = Convert.ToString(dr["Indexcheck"] == DBNull.Value ? "0" : dr["Indexcheck"]);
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
    public static List<BusinessEntities> checkmodule(string ModuleId, string subjectname, int value, string BatchCode, string strclass, string division)
    {
        string result = "";
        OperationClass operation = new OperationClass();
        DataTable dt = new DataTable();
        List<BusinessEntities> ilist1 = new List<BusinessEntities>();
        try
        {
            string bookid = operation.ExecuteScalar4Command(string.Format(@"select  BookId from tblstudentbookmaster where BookName='{0}' and acadmic_year={1} and batch_code='{2}' and class='{3}' and division='{4}'", subjectname, Convert.ToInt16(HttpContext.Current.Session["Year"]), BatchCode, strclass, division));
            if (value == 1)
            {
                string moduleupdate = operation.ExecuteScalar4Command(string.Format(@"if exists(select  * from tblstudentmodulemaster where bookid={0} and moduleid={1} and acadmic_year={2} and batch_code='{3}' and class='{4}' and division='{5}'
) begin update tblstudentmodulemaster set Ischecked=1 where bookid={0} and moduleid={1} and acadmic_year={2} and batch_code='{3}' and class='{4}' and division='{5}'  select 0 end else begin select -2 end ", bookid, ModuleId, Convert.ToInt16(HttpContext.Current.Session["Year"]), BatchCode, strclass, division));
                if (moduleupdate == "0")
                {
                    string indexupdate = operation.ExecuteScalar4Command(string.Format(@"if exists(select  * from tblStudentIndexmaster where bookid={0} and moduleid={1} and acadmic_year={2}
) begin update tblStudentIndexmaster set Ischecked=1 where bookid={0} and moduleid={1} and acadmic_year={2} and batch_code='{3}' and class='{4}' and division='{5}' select 0 end else begin select -2 end ", bookid, ModuleId, Convert.ToInt16(HttpContext.Current.Session["Year"]), BatchCode, strclass, division));
                }
                dt = operation.GetTable4Command(string.Format(@"select a.Bookid,a.BookName,b.moduleid,b.modulename,c.indexid,c.Indexname, b.Ischecked as Modulecheck,c.Ischecked as Indexcheck
from tblstudentbookmaster a right join tblstudentmodulemaster b on a.bookid=b.bookid 
left join tblStudentIndexmaster c on a.bookid=c.bookid and b.moduleid=c.moduleid
where a.acadmic_year={0} and a.bookid={1} and a.acadmic_year=b.acadmic_year and isnull(c.Ischecked,1)=1 and a.batch_code='{2}' and a.class='{3}' and a.division='{4}'
", Convert.ToInt32(HttpContext.Current.Session["Year"]), bookid, BatchCode, strclass, division));
            }
            else
            {
                string moduleupdate = operation.ExecuteScalar4Command(string.Format(@"if exists(select  * from tblstudentmodulemaster where bookid={0} and moduleid={1} and acadmic_year={2} and batch_code='{3}' and class='{4}' and division='{5}'
) begin update tblstudentmodulemaster set Ischecked=0 where bookid={0} and moduleid={1} and acadmic_year={2} and batch_code='{3}' and class='{4}' and division='{5}' select 0 end else begin select -2 end ", bookid, ModuleId, Convert.ToInt16(HttpContext.Current.Session["Year"]), BatchCode, strclass, division));
                if (moduleupdate == "0")
                {
                    string indexupdate = operation.ExecuteScalar4Command(string.Format(@"if exists(select  * from tblStudentIndexmaster where bookid={0} and moduleid={1} and acadmic_year={2} and batch_code='{3}' and class='{4}' and division='{5}'
) begin update tblStudentIndexmaster set Ischecked=0 where bookid={0} and moduleid={1} and acadmic_year={2} and batch_code='{3}' and class='{4}' and division='{5}' select 0 end else begin select -2 end ", bookid, ModuleId, Convert.ToInt16(HttpContext.Current.Session["Year"]), BatchCode, strclass, division));
                }
                dt = operation.GetTable4Command(string.Format(@"select a.Bookid,a.BookName,b.moduleid,b.modulename,c.indexid,c.Indexname, b.Ischecked as Modulecheck,c.Ischecked as Indexcheck
from tblstudentbookmaster a right join tblstudentmodulemaster b on a.bookid=b.bookid 
left join tblStudentIndexmaster c on a.bookid=c.bookid and b.moduleid=c.moduleid
where a.acadmic_year={0} and a.bookid={1} and a.acadmic_year=b.acadmic_year and a.batch_code='{2}' and a.class='{3}' and a.division='{4}'
", Convert.ToInt32(HttpContext.Current.Session["Year"]), bookid, BatchCode, strclass, division));
            }
            foreach (DataRow dr in dt.Rows)
            {
                BusinessEntities buss = new BusinessEntities();
                buss.ID = Convert.ToInt32(dr["Bookid"]);
                buss.BookName = Convert.ToString(dr["BookName"]);
                buss.AccountId = Convert.ToInt32(dr["moduleid"] == DBNull.Value ? "" : dr["moduleid"]);
                buss.Name = Convert.ToString(dr["modulename"] == DBNull.Value ? "" : dr["modulename"]);
                buss.ColContactNo = Convert.ToString(dr["indexid"] == DBNull.Value ? "0" : dr["indexid"]);
                buss.Name1 = Convert.ToString(dr["Indexname"] == DBNull.Value ? "" : dr["Indexname"]);
                buss.Is_Handicap = Convert.ToString(dr["Modulecheck"]);
                buss.Remark1 = Convert.ToString(dr["Indexcheck"]);
                ilist1.Add(buss);
            }
        }
        catch (Exception ex)
        {

        }
        return ilist1;
    }
    [WebMethod]
    public static List<BusinessEntities> checkIndex(string IndexId, string subjectname, int value, string BatchCode, string strclass, string division)
    {
        string result = "";
        OperationClass operation = new OperationClass();
        DataTable dt = new DataTable();
        List<BusinessEntities> ilist1 = new List<BusinessEntities>();
        try
        {
            string bookid = operation.ExecuteScalar4Command(string.Format(@"select  BookId from tblstudentbookmaster where BookName='{0}' and acadmic_year={1} and batch_code='{2}' and class='{3}' and division='{4}' ", subjectname, Convert.ToInt16(HttpContext.Current.Session["Year"]), BatchCode, strclass, division));
            string moduleid = operation.ExecuteScalar4Command(string.Format(@"
select moduleid from tblStudentIndexmaster where indexid={0} and bookid={1} and acadmic_year={2} and batch_code='{3}' and class='{4}' and division='{5}'", IndexId, bookid, Convert.ToInt16(HttpContext.Current.Session["Year"]), BatchCode, strclass, division));
            if (value == 1)
            {
                string moduleupdate = operation.ExecuteScalar4Command(string.Format(@"if exists(select  * from tblStudentIndexmaster where bookid={0} and moduleid={1} and acadmic_year={2} and batch_code='{3}' and class='{4}' and division='{5}'
) begin update tblstudentmodulemaster set Ischecked=1 where bookid={0} and moduleid={1} and acadmic_year={2} and batch_code='{3}' and class='{4}' and division='{5}' select 0 end else begin select -2 end ", bookid, moduleid, Convert.ToInt16(HttpContext.Current.Session["Year"]), BatchCode, strclass, division));
                if (moduleupdate == "0")
                {
                    string indexupdate = operation.ExecuteScalar4Command(string.Format(@"if exists(select  * from tblStudentIndexmaster where bookid={0} and IndexId={1} and moduleid={2} and acadmic_year={3} and batch_code='{4}' and class='{5}' and division='{6}'
) begin update tblStudentIndexmaster set Ischecked=1 where bookid={0} and IndexId={1} and moduleid={2} and acadmic_year={3} and batch_code='{4}' and class='{5}' and division='{6}' select 0 end else begin select -2 end ", bookid, IndexId, moduleid, Convert.ToInt16(HttpContext.Current.Session["Year"]), BatchCode, strclass, division));
                }
                dt = operation.GetTable4Command(string.Format(@"select a.Bookid,a.BookName,b.moduleid,b.modulename,c.indexid,c.Indexname, b.Ischecked as Modulecheck,c.Ischecked as Indexcheck
from tblstudentbookmaster a right join tblstudentmodulemaster b on a.bookid=b.bookid 
left join tblStudentIndexmaster c on a.bookid=c.bookid and b.moduleid=c.moduleid
where a.acadmic_year={0} and a.bookid={1} and a.acadmic_year=b.acadmic_year and a.batch_code='{2}' and a.class='{3}' and a.division='{4}'
", Convert.ToInt32(HttpContext.Current.Session["Year"]), bookid, BatchCode, strclass, division));
            }
            else
            {

                string indexupdate = operation.ExecuteScalar4Command(string.Format(@"if exists(select  * from tblStudentIndexmaster where bookid={0} and moduleid={2} and IndexId={1} and acadmic_year={3} and batch_code='{4}' and class='{5}' and division='{6}'
) begin update tblStudentIndexmaster set Ischecked=0 where bookid={0} and Indexid={1} and moduleid={2} and acadmic_year={3} and batch_code='{4}' and class='{5}' and division='{6}' select 0 end else begin select -2 end ", bookid, IndexId, moduleid, Convert.ToInt16(HttpContext.Current.Session["Year"]), BatchCode, strclass, division));

                dt = operation.GetTable4Command(string.Format(@"select a.Bookid,a.BookName,b.moduleid,b.modulename,c.indexid,c.Indexname, b.Ischecked as Modulecheck,c.Ischecked as Indexcheck
from tblstudentbookmaster a right join tblstudentmodulemaster b on a.bookid=b.bookid 
left join tblStudentIndexmaster c on a.bookid=c.bookid and b.moduleid=c.moduleid
where a.acadmic_year={0} and a.bookid={1} and a.acadmic_year=b.acadmic_year and a.batch_code='{2}' and a.class='{3}' and a.division='{4}'
", Convert.ToInt32(HttpContext.Current.Session["Year"]), bookid, BatchCode, strclass, division));
            }
            foreach (DataRow dr in dt.Rows)
            {
                BusinessEntities buss = new BusinessEntities();
                buss.ID = Convert.ToInt32(dr["Bookid"]);
                buss.BookName = Convert.ToString(dr["BookName"]);
                buss.AccountId = Convert.ToInt32(dr["moduleid"] == DBNull.Value ? "" : dr["moduleid"]);
                buss.Name = Convert.ToString(dr["modulename"] == DBNull.Value ? "" : dr["modulename"]);
                buss.ColContactNo = Convert.ToString(dr["indexid"] == DBNull.Value ? "0" : dr["indexid"]);
                buss.Name1 = Convert.ToString(dr["Indexname"] == DBNull.Value ? "" : dr["Indexname"]);
                buss.Is_Handicap = Convert.ToString(dr["Modulecheck"]);
                buss.Remark1 = Convert.ToString(dr["Indexcheck"]);
                ilist1.Add(buss);
            }
        }
        catch (Exception ex)
        {

        }
        return ilist1;
    }
}