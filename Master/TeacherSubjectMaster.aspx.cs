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

public partial class Master_TaecherMaster : System.Web.UI.Page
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
    public static string InsertupdateTeacherDetails(List<string> ilist)
    {
        string strResult = "";
        OperationClass operationclass = new OperationClass();

        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            operationclass.AcadmicYear();
        try
        {
            string insertstatement = "";
            if (ilist[3] == "1")
            {            
//                insertstatement = string.Format(@"if not exists(select * from tblteachermaster
//where batch_id={0} and lower(rtrim(ltrim(TeacherName)))=lower(rtrim(ltrim('{1}'))) and class={2} and Acadmic_Year={3}
//and division='{4}' and subjectcode='{5}') 
//begin insert into tblteachermaster
//                (Batch_Id,TeacherName,class,Acadmic_Year,division,SubjectCode,CreatedBy)
//                values({0},'{1}','{2}',{3},'{4}','{5}',{6})
//select 100 end else begin select 150 end ", ilist[0], ilist[1].ToUpper(), ilist[2],
//Convert.ToInt32(HttpContext.Current.Session["Year"]), ilist[4].ToUpper(),ilist[5], HttpContext.Current.Session["UserID"]);
                
                /*New Entry*/
                DateTime date;
                string joiningdate;
                date=DateTime.ParseExact(ilist[7],"dd/mm/yyyy",DateTimeFormatInfo.InvariantInfo,DateTimeStyles.None);
                joiningdate = date.ToString("MM/dd/yyyy");
                
                insertstatement = string.Format(@"if not exists(select * from tblteachermaster
                where batchcode='{0}' and classname={2} and Acadmic_Year={3}
                and division='{4}' and subjectcode='{5}') 
                begin insert into tblteachermaster
                                (batchcode,TeacherName,classname,Acadmic_Year,division,SubjectCode,CreatedBy,dateofjoining)
                                values('{0}','{1}','{2}',{3},'{4}','{5}',{6},{7})
                select 100 end else begin select 120 end ", ilist[0], ilist[1].ToUpper(), ilist[2],
Convert.ToInt32(HttpContext.Current.Session["Year"]), ilist[4].ToUpper(), ilist[5], HttpContext.Current.Session["UserID"], joiningdate);
            }
            else
            {
                insertstatement = string.Format(@"if exists(select * from tblteachermaster 
where TeacherId={7}  and Acadmic_Year={3}) begin update tblteachermaster set
                batchcode='{0}',TeacherName=upper('{1}'),classname={2},Acadmic_Year={3},division=upper('{4}'),SubjectCode='{5}',
                ModifiedBy= '{6}',dateofjoining={8} where TeacherId={7} select 50 end else begin select 150 end ",
 ilist[0].ToUpper(), ilist[1].ToUpper(), ilist[2], Convert.ToInt32(HttpContext.Current.Session["Year"]),
 ilist[4].ToUpper(), ilist[5] == "" ? "0" : ilist[5] == null ? "0" : ilist[5] == "null" ? "0" : ilist[5],
 HttpContext.Current.Session["UserID"], ilist[6],ilist[7]);

            }
            strResult = operationclass.ExecuteScalar4Command(insertstatement);

        }
        catch (Exception ex)
        {
            return null;
        }
        return strResult;
    }

    [WebMethod]
    public static List<BusinessEntities> GetTeacherDetails(Int32 BatchCode, string Classname, string Division)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            string condition = "";
            if (Classname != "" && Classname != "0")
            {
                condition += " and a.class=" + Classname;
            }

            if (Division != "" && Division != "0" && Division != "null")
            {
                condition += " and lower(a.division)='" + Division + "'";
            }
            //string sql = string.Format("select c.student_code,a.batch_id,BatchCode,upper(a.name) +' '+upper(a.father_name)+' '+upper(a.surname) as'name',a.gr_number,a.roll_number,class,Divison,case when isnull(Father_Mobile_number,0) != 0   then convert(varchar,Self_Moblie_Number)+','+convert(varchar,Father_Mobile_number)     when ISNULL(Mother_Mobile_Number,0) !=0 then convert(varchar,Self_Moblie_Number)+','+convert(varchar,Father_Mobile_number)+','+convert(varchar,Mother_Mobile_Number) else convert(varchar,Self_Moblie_Number) end 'contact' from tbladmissionfeemaster a,tblbatchmaster b,tblstudentmaster c where applicant_type = convert(varchar,c.student_code) and a.batch_id=b.batch_id and a.batch_id in(select distinct Batch_ID from tblbatchmaster where lower(ltrim(rtrim(BatchCode)))=lower(ltrim(rtrim('{0}'))) and Acadmic_Year={1}) and c.student_code not in (select StudentCode from tblstudentMarksDetails where Acadmic_Year={1} and batch_id in(select distinct Batch_ID from tblbatchmaster where lower(ltrim(rtrim(BatchCode)))=lower(ltrim(rtrim('{0}'))))) order by c.student_code", BatchCode, Convert.ToInt32(HttpContext.Current.Session["Year"]));
            string sql = string.Format(@"SELECT TeacherId, TeacherName, a.Division, SubjectCode, a.Acadmic_Year,c.batchcode BatchCode,
            b.class_name,roman_keyword FROM tblteachermaster a,tblclassmaster b,tblbatchmaster c where  
            convert(varchar,a.batchcode)  =convert(varchar,c.batchcode)  

and a.classname=b.class_name and a.batchcode='{0}' and a.acadmic_year={1} {2}", BatchCode, Convert.ToInt32(HttpContext.Current.Session["Year"]), condition);

            DataTable dt = opration.GetTable4Command(sql);
            if (dt.Rows.Count > 0)
            {
                HttpContext.Current.Session["dt"] = dt;
                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();

                    //bussiness.ID = Convert.ToInt32(row["Batch_ID"]);
                    bussiness.BatchCode = Convert.ToString(row["BatchCode"]);
                    bussiness.Name = Convert.ToString(row["TeacherName"]);
                    bussiness.strClass = Convert.ToString(row["Classname"]);
                    bussiness.Division = Convert.ToString(row["Division"]).ToUpper() == "NULL" ? "" : Convert.ToString(row["Division"]).ToUpper();
                    bussiness.StudentCode = Convert.ToString(row["TeacherId"]);
                    bussiness.Acadmicyear = Convert.ToString(row["acadmic_year"]);
                    bussiness.ClassGroup = Convert.ToString(row["class_name"]);
                    bussiness.Remark1 = Convert.ToString(row["roman_keyword"]);
                    bussiness.Subject = Convert.ToString(row["SubjectCode"]);
                    ilist.Add(bussiness);
                }
            }
        }
        catch (Exception o)
        {
        }
        return ilist;
    }

    [WebMethod]
    public static List<BusinessEntities> GetExistingTeacherDetails(Int32 TeacherId)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            string condition = "";
            string sql = string.Format(@"SELECT TeacherId, TeacherName, a.Batch_Id Batch_ID, a.Class , a.Division, SubjectCode, a.Acadmic_Year,c.batchcode BatchCode,
            class_name,roman_keyword FROM tblteachermaster a,tblclassmaster b,tblbatchmaster c where  
            a.batch_id=c.batch_id and a.class=b.class_id  and TeacherId={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]),TeacherId);
            DataTable dt = opration.GetTable4Command(sql);
            if (dt.Rows.Count > 0)
            {
                HttpContext.Current.Session["dt"] = dt;
                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();
                    bussiness.ID = Convert.ToInt32(row["Batch_ID"]);
                    bussiness.BatchCode = Convert.ToString(row["BatchCode"]);
                    bussiness.Name = Convert.ToString(row["TeacherName"]);
                    bussiness.strClass = Convert.ToString(row["Class"]);
                    bussiness.Division = Convert.ToString(row["Division"]).ToUpper() == "NULL" ? "" : Convert.ToString(row["Division"]).ToUpper();
                    bussiness.StudentCode = Convert.ToString(row["TeacherId"]);
                    bussiness.Acadmicyear = Convert.ToString(row["acadmic_year"]);
                    bussiness.ClassGroup = Convert.ToString(row["class_name"]);
                    bussiness.Remark1 = Convert.ToString(row["roman_keyword"]);
                    bussiness.Subject = Convert.ToString(row["SubjectCode"]);
                    ilist.Add(bussiness);
                }
            }
        }
        catch (Exception m)
        {
        }
        return ilist;
    }

    [WebMethod]
    public static string Deletebatch(Int32 TeacherId)
    {
        string strresult = "0";
        try
        {
            OperationClass opration = new OperationClass();
            string sql = (
            string.Format(@"if exists(select * from tblteachermaster where TeacherId={0}) 
                            begin 
                            delete from tblteachermaster where TeacherId={0}
                            select 100 
                            end 
                            else 
                            begin 
                            select 50 
                            end ", TeacherId));
            strresult = opration.ExecuteScalar4Command(sql);
        }
        catch (Exception k)
        {
            return "-1";
        }
        return strresult;
    }

    [WebMethod]
    public static List<BusinessEntities> GetExistingTeacherDetails(string ID)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            string sql = string.Format(@"select teacherid,teachername,batchcode,classname,division,subjectcode,acadmic_year,convert(varchar(10),dateofjoining,110) dateofjoining 
from tblteachermaster 
 where Acadmic_Year={1} and teacherid={0}", ID,
 Convert.ToInt32(HttpContext.Current.Session["Year"]));
            DataTable dt = opration.GetTable4Command(sql);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();

                    //bussiness.BatchID = Convert.ToInt32(row["Batch_ID"]);
                    bussiness.ID = Convert.ToInt32(row["teacherid"]);
                    bussiness.Name = Convert.ToString(row["Teachername"]).ToUpper();
                    bussiness.BatchCode = Convert.ToString(row["BatchCode"]).ToUpper();
                    bussiness.Year = Convert.ToInt32(row["classname"]);
                    bussiness.Division = Convert.ToString(row["division"]).ToUpper();
                    bussiness.BirthDate = Convert.ToString(row["dateofjoining"]);
                    bussiness.Destination = Convert.ToString(row["subjectcode"]).ToUpper();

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
    public static List<BusinessEntities> GetExistingTeacherDetailsOnEnter()
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            string sql = string.Format("select * from tblteachermaster  where Acadmic_Year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"]));
            DataTable dt = opration.GetTable4Command(sql);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();

                    bussiness.ID = Convert.ToInt32(row["Teacherid"]);
                    bussiness.Name = Convert.ToString(row["Teachername"]).ToUpper();
                    bussiness.BatchCode = Convert.ToString(row["BatchCode"]).ToUpper();
                    bussiness.Year = Convert.ToInt32(row["classname"]);
                    bussiness.Division = Convert.ToString(row["division"]).ToUpper();
                    bussiness.BirthDate = Convert.ToString(row["dateofjoining"]);
                    bussiness.Destination = Convert.ToString(row["subjectcode"]).ToUpper();

                    ilist.Add(bussiness);

                }
            }
        }
        catch (Exception v)
        {
        }
        return ilist;
    }
}
