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
        if (Session["UserName"] == null)
        {
            Response.Redirect("~/frmlogin.aspx", false);
            return;
        }
        if (Session["Acadmicyear"] == null)
        {
            Response.Redirect("~/Master/CompanyMaster.aspx", false);
            return;
        }
    }

    [WebMethod]
    public static string InsertupdateTeacherSubjectDetails(List<string> ilist)
    {
        string strResult = "";
       // string subjectcode = "";
        OperationClass operation = new OperationClass();

        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            operation.AcadmicYear();
        try
        {
            string insertstatement = "";
            //string std = ilist[2].Trim();
            //string subject = string.Format(@"select distinct(id),subject_name from  tblsubjectmaster");
            //strResult = operation.ExecuteScalar4Command(subject);

            if (ilist[5] == "1")
            {
                insertstatement = string.Format(@"if not exists(select * from tblteachersubjectentry where BatchCode='{1}' and Class_Name='{2}' and Division='{3}'
                                  and SubjectCode='{4}' and Acadamic_Year='{5}')  begin insert into tblteachersubjectentry
                                  (TeacherCode,BatchCode,Class_Name,Division,SubjectCode,Acadamic_Year,Created_On,Created_By)
                                   values('{0}','{1}','{2}','{3}','{4}','{5}',GETDATE(),{6})
                                   select 100 end else begin select 150 end ", 
                                   ilist[4], ilist[0].ToUpper(), ilist[1].ToUpper(), ilist[2].ToUpper(), ilist[3], //4
                                   Convert.ToInt32(HttpContext.Current.Session["Year"]),HttpContext.Current.Session["UserID"]);
               strResult = operation.ExecuteScalar4Command(insertstatement);
            }
            else 
            {
                
                insertstatement = string.Format(@"if  exists(select * from tblteachersubjectentry 
                                where  BatchCode='{1}' and Class_Name='{2}' and Division='{3}'
                                  and SubjectCode='{4}' and Acadamic_Year='{5}')
                                begin update tblteachersubjectentry set TeacherCode='{0}' ,Modified_On=getdate(),Modified_By={6}
                                where   BatchCode='{1}' and Class_Name='{2}' and Division='{3}'
                                  and SubjectCode='{4}' and Acadamic_Year='{5}'
                                select 50 end else begin select 150 end ",
                                ilist[4], ilist[0].ToUpper(), ilist[1].ToUpper(), ilist[2].ToUpper(), ilist[3],
                                   Convert.ToInt32(HttpContext.Current.Session["Year"]), HttpContext.Current.Session["UserID"]);
                strResult = operation.ExecuteScalar4Command(insertstatement);


                 // =============================================================================================================================================

//                insertstatement = string.Format(@"if  exists(select * from tblteachersubjectentry 
//where TeacherCode={8} and Acadamic_Year={3} and Teacherid={9}) begin update tblteachersubjectentry set
//                Batchcode='{0}',TeacherCode={8},class_name=ltrim(rtrim(upper('{2}'))),Acadamic_Year={3},
//               division=upper('{4}'),SubjectCode='{5}',
//               Modified_On=GETDATE(),Modified_By='{6}' where TeacherCode={8} select 50 end else begin select 150 end ",
// ilist[0], ilist[8], std, Convert.ToInt32(HttpContext.Current.Session["Year"]),
// ilist[4].ToUpper(), ilist[5].Trim(),
// HttpContext.Current.Session["UserID"], ilist[6], details, id);
//                strResult = operation.ExecuteScalar4Command(insertstatement);

                // =============================================================================================================================================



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

            
            //            string selectstatment = string.Format(@"SELECT distinct Teacher_Code,upper(ltrim(rtrim(Teacher_name))) 'Teacher_Name',Email_Id 
//FROM tblTeacherMaster where Acadamic_Year={0} and (Teacher_Name like '{1}%')and isnull(iscancel,0)=0 and Post like '%Teacher%' order by Teacher_Code ", Convert.ToInt32(HttpContext.Current.Session["Year"]), TeacherName.Trim());


            string selectstatment = string.Format(@"SELECT distinct Teacher_Code,upper(ltrim(rtrim(Teacher_name))) 'Teacher_Name',Email_Id 
FROM tblTeacherMaster where Acadamic_Year={0} and (Teacher_Name like '%{1}%')and isnull(iscancel,0)=0  order by Teacher_Code ", Convert.ToInt32(HttpContext.Current.Session["Year"]), TeacherName.Trim());
           
            
            
            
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
    public static List<BusinessEntities> GetExistingExpenditureDetailsforAddtable()
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            List<BusinessEntities> sectionBatchListfsdf = OperationClass.CheckSectionBatchmaster(Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(HttpContext.Current.Session["UserID"]));
            List<string> batchCodessfsf = sectionBatchListfsdf.Select(x => x.BatchCode).Where(code1 => !string.IsNullOrWhiteSpace(code1)).ToList();
            string BatchCodeListsdd = "'" + string.Join("','", batchCodessfsf) + "'";
            string sql = string.Format("select  distinct(a.Teacherid),b.Name,a.Batchcode ,a.Class_name ,a.Division ,c.Subject_name from tblTeacherSubjectEntry a,tbl_HRStaffnew b ,tblsubjectmaster c where b.Staff_ID=a.TeacherCode  and a.subjectcode=c.id" +
                " and a.Acadamic_year={0} and BatchCode in ({1}) order by Teacherid ", Convert.ToInt32(HttpContext.Current.Session["Year"]),BatchCodeListsdd);
            System.Data.DataTable dt = opration.GetTable4Command(sql);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();
                    bussiness.CollgCode = Convert.ToString(row["Teacherid"]);
                    //bussiness.ID = Convert.ToInt32(row["Expenditure_Code"]);
                    bussiness.Name = Convert.ToString(row["Name"]).ToUpper();
                    bussiness.FatherName = Convert.ToString(row["Batchcode"]);
                    bussiness.SurName = Convert.ToString(row["Class_name"]);
                    bussiness.GRNumber = Convert.ToString(row["Division"]);
                    bussiness.FormNumber = Convert.ToString(row["Subject_name"]);
                    ilist.Add(bussiness);
                }
            }
        }
        catch (Exception ex)
        {
        }
        return ilist;
    }



    [WebMethod]
    public static List<BusinessEntities> GetExistingBatchDetails(string Teacherid)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            opration.AcadmicYear();
        try
        {
            string sql = "";
            if (Teacherid == "0")
            {
                sql = string.Format(@"select a.subjectcode, a.Teacherid,TeacherCode,a.Batchcode ,a.Class_name ,a.Division ,c.Subject_name,b.Name  
 from tblTeacherSubjectEntry a,tbl_HRStaffnew b ,tblsubjectmaster c  where Teacherid='{0}' and  b.Staff_ID=a.TeacherCode  and a.subjectcode=c.id and  a.Acadamic_Year={1} order by Teacherid", Teacherid, Convert.ToInt32(HttpContext.Current.Session["Year"]));
            }
            else
            {
                sql = string.Format(@"select a.subjectcode, a.Teacherid,TeacherCode,a.Batchcode ,a.Class_name ,a.Division ,c.Subject_name,b.Name 
 from tblTeacherSubjectEntry a,tbl_HRStaffnew b ,tblsubjectmaster c  where Teacherid='{0}' and  b.Staff_ID=a.TeacherCode  and a.subjectcode=c.id and  a.Acadamic_Year={1} order by Teacherid", Teacherid, Convert.ToInt32(HttpContext.Current.Session["Year"]));
            }
            DataTable dt = opration.GetTable4Command(sql);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();
                    bussiness.CollgCode = Convert.ToString(row["Teacherid"]);
                    bussiness.ID = Convert.ToInt32(row["TeacherCode"]);
                    bussiness.Name = Convert.ToString(row["Name"]).ToUpper();
                    bussiness.FatherName = Convert.ToString(row["Batchcode"]).ToUpper();
                    bussiness.SurName = Convert.ToString(row["Class_name"]).ToUpper();
                    bussiness.GRNumber = Convert.ToString(row["Division"]).ToUpper();
                    bussiness.FormNumber = Convert.ToString(row["Subject_name"]).ToUpper();
                    bussiness.Month = Convert.ToInt32(row["subjectcode"]);
                                    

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
            string selectstatment = string.Format(@"select distinct(id),subject_name from  tblsubjectmaster where Acadmic_Year={0}",Convert.ToString(HttpContext.Current.Session["Year"]));
            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                {
                    BusinessEntities business = new BusinessEntities();
                    business.ID = Convert.ToInt32(rows["id"]);
                    business.Title = Convert.ToString(rows["subject_name"]);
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
    public static string Getsubject()
    {
        string strResult = "", statement = "";
        OperationClass operation = new OperationClass();
        statement = string.Format(@"select distinct(id),subject_name from  tblsubjectmaster where Acadmic_Year={0}",Convert.ToString(HttpContext.Current.Session["Year"]));
        DataTable dt = operation.GetTable4Command(statement);
        strResult = operation.ConvertDataTableTojSonString(dt);
        return strResult;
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
    public static string GetBankList()
    {
        string strResult = string.Empty;
        string qry = string.Empty;
        System.Data.DataTable dtBanks = new System.Data.DataTable();
        OperationClass operation = new OperationClass();

        qry = string.Format(@"SELECT DISTINCT Staff_ID,Name FROM tbl_HRStaffnew where department like '%teacher%' and acadmic_year={0} ORDER BY name;", Convert.ToString(HttpContext.Current.Session["Year"]));
        dtBanks = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dtBanks);

        return strResult;
    }


    [WebMethod]
    public static List<BusinessEntities> getexistingteacher(string Batch, string Class, string Division)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();
        string condition = "";
        try
        {
            string selectdetails = string.Format(@"select distinct(a.BatchCode),a.Class_Name,a.Division,b.subject_name,Upper(c.Teacher_Name) as 'Teacher_Name',a.TeacherCode from tblTeacherSubjectEntry a,tblsubjectmaster b,tblTeacherMaster c where a.batchcode='{0}' and a.Class_Name='{1}' and a.Division='{2}' and a.SubjectCode=b.id and c.Teacher_Code=a.TeacherCode and a.Acadamic_Year='{3}'", Batch, Class, Division, Convert.ToInt32(HttpContext.Current.Session["Year"]));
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
                    buss.Subject = Convert.ToString(rows["subject_name"]);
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


    [WebMethod]
    public static Int32 FunctionDelete(string BatchCode, string Section, string Division)
    {
        OperationClass opration = new OperationClass();
        try
        {
            string batchID = opration.ExecuteScalar4Command(string.Format(@"select distinct Teacherid from tblteachersubjectentry where lower(rtrim(ltrim(batchcode)))='{0}'
and Acadamic_Year={1} and Class_Name='{2}' and Division='{3}'", BatchCode.Trim().ToLower(), Convert.ToInt32(HttpContext.Current.Session["Year"]), Section, Division));

            string sql = string.Format("delete from tblteachersubjectentry where upper(batchcode)='{0}' and Acadamic_Year={1}  and Class_Name=lower(ltrim(rtrim('{2}'))) and Division=lower(ltrim(rtrim('{3}')))",
                BatchCode.ToUpper().Trim(), Convert.ToInt32(HttpContext.Current.Session["Year"]), Section, Division);
            return (opration.Insert4Command(sql));
        }
        catch (Exception) { return -1; }
    }



    
}
