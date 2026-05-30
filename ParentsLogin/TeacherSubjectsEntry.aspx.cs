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

public partial class Entry_TeacherSubjectsEntry : System.Web.UI.Page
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
        HttpCookie motiCookie = Request.Cookies["myCookie"];
        if (motiCookie == null)
        {
            Response.Redirect("~/frmlogin.aspx", false);
        }
        else
        {
            string motiName = motiCookie["Studentname"].ToString();
            string AC = motiCookie["AC"].ToString();

            string moticode = motiCookie["StudentCode"].ToString();
            string moticlass = motiCookie["class"].ToString();
            string motibatch = motiCookie["batch"].ToString();
            string Year = motiCookie["Year"].ToString();
            string Sname = motiCookie["Sname"].ToString();
            string trust = motiCookie["trust"].ToString();

            //Yes userId is found. Mission accomplished.
            HttpContext.Current.Session["Studentname"] = motiName;
            HttpContext.Current.Session["acadmicyear"] = AC;

            HttpContext.Current.Session["StudentCode"] = moticode;
            HttpContext.Current.Session["class"] = moticlass;
            HttpContext.Current.Session["batch"] = motibatch;
            HttpContext.Current.Session["Year"] = Year;
            HttpContext.Current.Session["Sname"] = Sname;
            HttpContext.Current.Session["trust"] = trust;
        }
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
            string std = ilist[2].Trim();
            string subject = string.Format(@"if not exists(select * from tblcoursemaster where batchcode='{0}' and 
                class_name=ltrim(rtrim('{1}')) and acadmic_year={2}  and subjectCode={3}) begin select -2 end else begin select 0 end", ilist[0], std, Convert.ToInt32(HttpContext.Current.Session["Year"]), ilist[5]);
            strResult = operation.ExecuteScalar4Command(subject);

            if (ilist[3] == "1")
            {
                insertstatement = string.Format(@"if not exists(select * from tblteachersubjectentry
                    where batchcode='{0}' and class_name='{2}' and Acadamic_Year={3}
                    and division='{4}' and subjectcode='{5}' and TeacherCode={1} ) 
                    begin insert into tblteachersubjectentry
                                    (Batchcode,TeacherCode,class_name,Acadamic_Year,division,SubjectCode,Created_On,Created_By)
                                    values('{0}',{1},'{2}',{3},'{4}','{5}',GETDATE(),{6})
                    select 100 end else begin select 150 end ", ilist[0], ilist[6], std,
Convert.ToInt32(HttpContext.Current.Session["Year"]), ilist[4].ToUpper(), ilist[5].Trim(), HttpContext.Current.Session["UserID"]);
                strResult = operation.ExecuteScalar4Command(insertstatement);
            }
            else
            {
                string details = operation.ExecuteScalar4Command(string.Format(@"select Teacher_Code from tblTeacherMaster where Teacher_Name='{0}'",Convert.ToString(ilist[1])));
                string id = operation.ExecuteScalar4Command(string.Format(@"select distinct(Teacherid) from tblteachersubjectentry where TeacherCode={0} and Acadamic_Year={1}",details,Convert.ToInt32(HttpContext.Current.Session["Year"])));
                insertstatement = string.Format(@"if  exists(select * from tblteachersubjectentry 
where TeacherCode={8} and Acadamic_Year={3} and Teacherid={9}) begin update tblteachersubjectentry set
                Batchcode='{0}',TeacherCode={8},class_name=ltrim(rtrim(upper('{2}'))),Acadamic_Year={3},
               division=upper('{4}'),SubjectCode='{5}',
               Modified_On=GETDATE(),Modified_By='{6}' where TeacherCode={8} select 50 end else begin select 150 end ",
 ilist[0], ilist[8], std, Convert.ToInt32(HttpContext.Current.Session["Year"]),
 ilist[4].ToUpper(), ilist[5].Trim(),
 HttpContext.Current.Session["UserID"], ilist[6],details,id);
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
    public static List<string> GetSubjectCodewithbatchid(string batch, string standard)
    {
        List<string> ilist = new List<string>();
        OperationClass opration = new OperationClass();
        try
        {
            string selectstatment = string.Format(@"SELECT distinct SubjectCode,title FROM tblcoursemaster where acadmic_year={0} and batchcode='{1}' and class_name=ltrim(rtrim('{2}')) order by SubjectCode", Convert.ToInt32(HttpContext.Current.Session["Year"]), batch, standard);
            //string selectstatment = string.Format(@"SELECT distinct id,subject_name FROM tblcoursemaster");
            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                    ilist.Add(Convert.ToString(rows["SubjectCode"]) + " | " + Convert.ToString(rows["title"]));

            }

        }
        catch (Exception m)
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
    public static string Deletedetails(Int32 code)
    {
        string strresult = "0";
        try
        {
            OperationClass opration = new OperationClass();
            string sql = (
            string.Format(@"if exists(select * from tblTeacherSubjectEntry where TeacherId={0}) 
                            begin 
                            delete from tblTeacherSubjectEntry where TeacherId={0}
                            select 100 
                            end 
                            else 
                            begin 
                            select 50 
                            end ", code));
            strresult = opration.ExecuteScalar4Command(sql);
        }
        catch (Exception)
        {
            return "-1";
        }
        return strresult;
    }

    [WebMethod]
    public static List<BusinessEntities> GetExistingBatchDetails(string CLASS_ID, string batchcode)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            opration.AcadmicYear();
        try
        {
            string sql = "";
            if (CLASS_ID == "0")
            {
                sql = string.Format(@"select a.BatchCode,a.Class_Name,a.Division,a.Subjectname,b.Teacher_Name,a.Teacherid FROM tblTeacherSubjectEntry a, tblTeacherMaster b where BatchCode='{0}' and b.Teacher_Code=a.Teacherid and a.Acadamic_Year={1}", batchcode, Convert.ToInt32(HttpContext.Current.Session["Year"]));
            }
            else
            {
                sql = string.Format(@"select a.BatchCode,a.Class_Name,a.Division,a.Subjectname,b.Teacher_Name,a.Teacherid FROM tblTeacherSubjectEntry a, tblTeacherMaster b where BatchCode='{0}' and b.Teacher_Code=a.Teacherid and a.Acadamic_Year={1}", batchcode, Convert.ToInt32(HttpContext.Current.Session["Year"]));
            }
            DataTable dt = opration.GetTable4Command(sql);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();
                    bussiness.ID = Convert.ToInt32(row["Teacherid"]);
                    bussiness.SurName = Convert.ToString(row["Teacher_Name"]);
                    bussiness.BatchCode = Convert.ToString(row["BatchCode"]);
                    bussiness.strClass = Convert.ToString(row["Class_Name"]);
                    bussiness.Division = Convert.ToString(row["Division"]);
                    bussiness.Subject = Convert.ToString(row["Subjectname"]).ToUpper();
                    bussiness.strClass1 = Convert.ToString(row["subjectcode"]);
                    string Title = opration.ExecuteScalar4Command(string.Format(@"
select distinct Title from tblcoursemaster where acadmic_year={0} and subjectCode={1} and class_name='{2}'", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(row["SubjectCode"]), Convert.ToString(row["class_name"])));

                    bussiness.Source = Convert.ToString(Title == "null" ? "" : Title);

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
    public static List<BusinessEntities> GetSubjectType(string BatchCode, string strclass)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            string selectstatment = string.Format(@"SELECT distinct SubjectCode,title FROM tblcoursemaster where acadmic_year={0} and batchcode='{1}' and class_name=ltrim(rtrim('{2}')) order by SubjectCode", Convert.ToInt32(HttpContext.Current.Session["Year"]), BatchCode, strclass);
            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                {
                    BusinessEntities business = new BusinessEntities();
                    business.Code = Convert.ToString(rows["SubjectCode"]);
                    business.Title = Convert.ToString(rows["title"]);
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
    public static List<BusinessEntities> getdetails()
    {

        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass op = new OperationClass();
        try
        {
            string displaytime = string.Format(@"select distinct(batchcode) from tblTeacherSubjectEntry");
            DataTable dt = op.GetTable4Command(displaytime);
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                BusinessEntities buss = new BusinessEntities();
                buss.BatchCode = Convert.ToString(dt.Rows[i]["batchcode"]);
                ilist.Add(buss);
            }

        }
        catch (Exception ex)
        {

        }
        return ilist;
    }

    [WebMethod]
    public static List<BusinessEntities> getstandart(string Batch)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();
        try
        {
            string diplayclass = string.Format(@"select distinct(Class_Name) from tblTeacherSubjectEntry where batchcode='{0}'", Batch);
            DataTable dt = operation.GetTable4Command(diplayclass);
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                BusinessEntities bus = new BusinessEntities();
                bus.Classname = Convert.ToString(dt.Rows[i]["Class_Name"]).ToUpper();
                ilist.Add(bus);
            }
        }
        catch (Exception ex)
        {
        }
        return ilist;
    }

    [WebMethod]
    public static List<BusinessEntities> getdivision(string Batch, string Class)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();
        try
        {
            string diplayclass = string.Format(@"select distinct(division) from tblTeacherSubjectEntry where batchcode='{0}' and Class_Name='{1}'", Batch, Class);
            DataTable dt = operation.GetTable4Command(diplayclass);
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                BusinessEntities bus = new BusinessEntities();
                bus.Division = Convert.ToString(dt.Rows[i]["division"]).ToUpper();
                ilist.Add(bus);
            }
        }
        catch (Exception ex)
        {
        }
        return ilist;
    }
    [WebMethod]
    public static List<BusinessEntities> getexistingteacher(string Batch, string Class, string Division)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();
        string condition = "";
        try
        {
            string selectdetails = string.Format(@"select distinct(a.BatchCode),a.Class_Name,a.Division,b.title,Upper(c.Teacher_Name) as 'Teacher_Name',a.TeacherCode from tblTeacherSubjectEntry a,tblcoursemaster b,tblTeacherMaster c where a.batchcode='{0}' and a.Class_Name='{1}' and a.Division='{2}' and a.SubjectCode=b.subjectcode and c.Teacher_Code=a.TeacherCode and a.Acadamic_Year='{3}'", Batch, Class, Division, Convert.ToInt32(HttpContext.Current.Session["Year"]));
            DataTable dt = operation.GetTable4Command(selectdetails);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                {
                    BusinessEntities buss = new BusinessEntities();
                    buss.ID = Convert.ToInt32(rows["TeacherCode"]);
                    buss.BatchCode = Convert.ToString(rows["BatchCode"]);
                    buss.Classname = Convert.ToString(rows["Class_Name"]);
                    buss.Division = Convert.ToString(rows["Division"]);
                    buss.Subject = Convert.ToString(rows["title"]);
                    buss.Name = Convert.ToString(rows["Teacher_Name"]);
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
