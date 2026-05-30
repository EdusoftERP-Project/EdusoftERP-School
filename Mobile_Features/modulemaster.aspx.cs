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


public partial class Master_modulemaster : System.Web.UI.Page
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
    public static string InsertupdateCourseDetails(List<string> ilist)
    {
        string strResult = "";
        OperationClass operationclass = new OperationClass();
        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            operationclass.AcadmicYear();
        try
        {
            string insertstatement = "";
            string bookid = operationclass.ExecuteScalar4Command(string.Format(@"select bookid from tblstudentbookmaster where bookname='{0}' and acadmic_year={1} and batch_code='{2}' and class='{3}'", Convert.ToString(ilist[5].ToUpper()), Convert.ToInt32(HttpContext.Current.Session["Year"]), ilist[0].ToString().Trim().ToUpper(), ilist[1].ToString().Trim().ToUpper()));
            int z = 3, x = 4;
            for (int i = 0; i < 7; i++)
            {
                insertstatement = string.Format(@"if not exists(select * from tblstudentmodulemaster 
where (rtrim(ltrim(LOWER(ModuleId)))='{0}' or ModuleName=N'{1}')
and rtrim(ltrim(LOWER(Acadmic_Year)))={4}  and Class='{3}' and upper(Batch_Code)='{2}' and rtrim(ltrim(LOWER(BookId)))={6})
begin
insert into tblstudentmodulemaster(
ModuleId,
ModuleName,
Batch_Code,
Class,
Acadmic_Year,
Created_On,
Created_By,
BookId)
values('{0}',N'{1}','{2}','{3}','{4}',getdate(),'{5}',{6})
select @@IDENTITY
end else begin select -2 end",
Convert.ToString(ilist[6]), ilist[2].ToString().Trim().ToUpper().Replace("'", "''"), ilist[0].ToString().Trim().ToUpper(), ilist[1].ToString().Trim().ToUpper(),
Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(HttpContext.Current.Session["UserID"]), bookid);

                strResult = operationclass.ExecuteScalar4Command(insertstatement);

                if (Convert.ToInt32(ilist[3]) == 1 && Convert.ToString(strResult) != "-2")
                {
                    for (int ii = 1; ii < 5; ii++)
                    {
                        if (ii != 2)
                        {
                            operationclass.ExecuteScalar4Command(string.Format(@"if not exists(select * from tblstudentmodulemaster 
where (rtrim(ltrim(LOWER(ModuleId)))='{0}' or ModuleName=N'{1}')
and rtrim(ltrim(LOWER(Acadmic_Year)))={4}  and Class='{3}' and upper(Batch_Code)='{2}' and rtrim(ltrim(LOWER(BookId)))={6})
begin insert into tblstudentmodulemaster(ModuleId,
ModuleName,
Batch_Code,
Class,
Acadmic_Year,
Created_On,
Created_By,
BookId)
values('{0}',N'{1}','{2}','{3}','{4}',getdate(),'{5}',{6})
select @@IDENTITY end else begin select -2 end",
    Convert.ToString(ilist[6]), ilist[2].ToString().Trim().ToUpper().Replace("'", "''"), ilist[0].ToString().Trim().ToUpper(), ilist[1].ToString().Trim().ToUpper(),
Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(HttpContext.Current.Session["UserID"]), bookid));
                        }
                    }
                }
            }
        }
        catch (Exception)
        {
            return null;
        }
        return strResult;
    }
    [WebMethod]
    public static List<BusinessEntities> GetExistingCourseDetails(string BatchCode, string strclass, string book)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            //string batchID = opration.ExecuteScalar4Command(string.Format(@"select distinct upper(BatchCode) from tblbatchmaster where lower(rtrim(ltrim(batchcode)))='{0}' and Acadmic_Year={1}", BatchCode.Trim().ToUpper(), Convert.ToInt32(HttpContext.Current.Session["Year"])));
            DataTable dtColumns = new DataTable();
            dtColumns.Columns.AddRange(new DataColumn[] { 
                    new DataColumn("ModuleId"), 
                    new DataColumn("ModuleName"), 
                    new DataColumn("Batch_Code"), 
                    new DataColumn("Class"), 
                    new DataColumn("Acadmic_Year")                    
                });
            //subjectcode
            string bookid = opration.ExecuteScalar4Command(string.Format(@"select bookid from tblstudentbookmaster where bookname='{0}' and acadmic_year={1} and batch_code='{2}' and class='{3}'", book.ToUpper().Trim(), Convert.ToInt32(HttpContext.Current.Session["Year"]), BatchCode.ToUpper().Trim(), strclass.ToUpper().Trim()));
            string sql = string.Format(@"select * from tblstudentmodulemaster where upper(Batch_Code)='{0}' and Acadmic_Year={1} and Class='{2}' and bookid={3} 
order by ModuleId asc", BatchCode.Trim().ToUpper(), Convert.ToInt32(HttpContext.Current.Session["Year"]), strclass, bookid);
            DataTable dtsubject = opration.GetTable4Command(sql);
            DataView dvsubjectcode = new DataView(dtsubject);
            foreach (DataRow row in dvsubjectcode.ToTable(true, "ModuleId").Rows)
            {
                BusinessEntities bussiness = new BusinessEntities();
                DataTable dt = opration.GetTable4Command(string.Format("select a.* from tblstudentmodulemaster a,tblbatchmaster b where a.Batch_Code=b.BatchCode and upper(a.Batch_Code)='{0}' and a.Acadmic_Year={1} and lower(ModuleId)=lower({2}) and class=batch_for and class='{3}' and bookid={4}", BatchCode.ToUpper(), Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToString(row[0]), strclass, bookid));
                if (dt.Rows.Count > 0)
                {
                    bussiness.SubjectCode = Convert.ToString(dt.Rows[0]["ModuleId"]);
                    bussiness.Title = Convert.ToString(dt.Rows[0]["ModuleName"]);
                }

                ilist.Add(bussiness);
            }
        }
        catch (Exception)
        {
        }
        HttpContext.Current.Session["ilist"] = ilist;
        return ilist;
    }

    [WebMethod]
    public static Int32 FunctionDelete(string BatchCode, string strclass, string book)
    {
        OperationClass opration = new OperationClass();
        try
        {
            string batchID = opration.ExecuteScalar4Command(string.Format(@"select distinct upper(BatchCode) from tblbatchmaster where lower(rtrim(ltrim(batchcode)))='{0}' and Acadmic_Year={1} ", BatchCode.Trim().ToUpper(), Convert.ToInt32(HttpContext.Current.Session["Year"])));
            string bookid = opration.ExecuteScalar4Command(string.Format(@"select bookid from tblstudentbookmaster where bookname='{0}' and acadmic_year={1} and batch_code='{2}' and class='{3}'", book.ToUpper().Trim(), Convert.ToInt32(HttpContext.Current.Session["Year"]), BatchCode.ToUpper().Trim(), strclass.ToUpper().Trim()));
            string sql = string.Format("delete from tblstudentmodulemaster where upper(Batch_Code)='{0}' and class='{1}' and bookid={2}", BatchCode.ToUpper().Trim(), strclass, bookid);
            return (opration.Insert4Command(sql));
        }
        catch (Exception) { return -1; }
    }
    [WebMethod]
    public static List<BusinessEntities> getbookdetails(string BatchCode, string strclass)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();
        try
        {
            string sql = string.Format("select BookName from tblstudentbookmaster where upper(Batch_Code)='{0}' and Acadmic_Year={1} and Class='{2}'", BatchCode.Trim().ToUpper(), Convert.ToInt32(HttpContext.Current.Session["Year"]), strclass);
            DataTable dtstandard = operation.GetTable4Command(sql);
            for (int i = 0; i < dtstandard.Rows.Count; i++)
            {
                BusinessEntities business = new BusinessEntities();
                business.ClassFor = Convert.ToString(dtstandard.Rows[i]["BookName"]);
                ilist.Add(business);
            }
        }
        catch (Exception ex)
        {
        }
        return ilist;

    }
}