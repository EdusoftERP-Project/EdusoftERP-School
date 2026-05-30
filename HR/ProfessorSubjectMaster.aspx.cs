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

public partial class HR_ProfessorSubjectMaster : System.Web.UI.Page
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
    public static List<BusinessEntities> GetBatchcodemaster()
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();
        try
        {
            string sql = string.Format("select distinct batchcode from tblbatchcodemaster where acadmic_year={0} order by batchcode asc", Convert.ToInt32(HttpContext.Current.Session["Year"]));
            DataTable dtstandard = operation.GetTable4Command(sql);
            for (int i = 0; i < dtstandard.Rows.Count; i++)
            {
                BusinessEntities business = new BusinessEntities();

                business.BatchCode = Convert.ToString(dtstandard.Rows[i]["batchcode"]);
                ilist.Add(business);
            }
        }
        catch (Exception ex)
        {
        }
        return ilist;
    }

    [WebMethod]
    public static List<BusinessEntities> GetDivision(string batchcode, string classname)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            string selectstatment = string.Format(@"select distinct batchcode,Class_Name,division,class_id from tblclassmaster where batchcode='{0}' and Class_Name='{1}' and acadmic_year={2}", batchcode, classname, Convert.ToInt32(HttpContext.Current.Session["Year"]));

            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                {
                    BusinessEntities business = new BusinessEntities();

                    business.strClass = Convert.ToString(rows["Class_Name"]).ToUpper();
                    business.Class = Convert.ToInt32(rows["class_id"]);
                    business.Division = Convert.ToString(rows["division"]).ToUpper();
                    business.BatchCode = Convert.ToString(rows["batchcode"]).ToUpper();
                    ilist.Add(business);
                }
            }
        }
        catch (Exception)
        {
        }
        return ilist;
    }


    [WebMethod]
    public static List<BusinessEntities> GetStandard(string BatchCode)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();
        try
        {
            string sql = string.Format("select upper(Batch_for) Batch_for from tblBatchmaster where upper(BatchCode) = '{0}' and acadmic_year={1}", BatchCode.Trim().ToUpper(), Convert.ToInt32(HttpContext.Current.Session["Year"]));
            DataTable dtstandard = operation.GetTable4Command(sql);
            for (int i = 0; i < dtstandard.Rows.Count; i++)
            {
                BusinessEntities business = new BusinessEntities();
                business.ClassFor = Convert.ToString(dtstandard.Rows[i]["Batch_for"]);
                ilist.Add(business);
            }
        }
        catch (Exception ex)
        {
        }
        return ilist;


    }


    [WebMethod]
    public static string InsertupdateProfessorSubjectDetails(List<string> ilist)
    {
        string strResult = "-2"; string BatchCode = "";
        OperationClass operationclass = new OperationClass();
        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            operationclass.AcadmicYear();
        try
        {
            string insertstatement = "";
            string Professor_Ids = ilist[0].Trim();
            string batchID = ilist[2].ToString().Trim();
            string Subject_Code = ilist[3].ToString();
            //string insertstatement = "";
            string semester = ilist[1].ToUpper().Trim();
            //string batchcode = ilist[2].ToUpper().Trim();
            //string subjects = ilist[3].ToUpper().Trim();

            if (ilist[4] == "1" || ilist[4] == "2")
            {

                insertstatement = string.Format(@"insert into tblProfessorSubjectDetails(
Professor_Id,
Batch_Id,
Subject_Code,
Acadamic_Year,
Semester,
created_on,
created_by,
Title)
values({0},{1},'{2}',{3},{4},getdate(),{5},'{6}')select 111", Professor_Ids, batchID, Subject_Code, Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(ilist[1] == "" ? "0" : ilist[1] == "null" ? "0" : ilist[1]), Convert.ToInt32(HttpContext.Current.Session["UserID"]),ilist[5]);
            }
            else
            {
                insertstatement = string.Format(@"update tblProfessorSubjectDetails SET Batch_Id={0},Subject_Code='{1}',
Acadamic_Year={2},Semester={3},Modifed_On=GETDATE(),Modified_By={5},Title='{6}' where 
Professor_id={4} select 123", batchID, Subject_Code, Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(ilist[1] == "" ? "0" : ilist[1] == "null" ? "0" : ilist[1]), Professor_Ids, Convert.ToInt32(HttpContext.Current.Session["UserID"]), ilist[5]);
            }


            strResult = operationclass.ExecuteScalar4Command(insertstatement);



        }

        catch (Exception ex)
        {
            strResult = "Error";
            return null;
        }
        return strResult;
    }

    private static object getdate()
    {
        throw new NotImplementedException();
    }


    [WebMethod]
    public static List<BusinessEntities> GetExistingProfesorSubjectDetails(string Professor_Name)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            // string Professor_Id = opration.ExecuteScalar4Command(string.Format(@"select distinct Professor_Id from tblProfessordetails where
            //lower(rtrim(ltrim(professor_name)))=='{0}' and Acadamic_Year={1}", Professor_Name.Trim().ToLower(), Convert.ToInt32(HttpContext.Current.Session["Year"])));

            string sql = "";
            sql = string.Format(@"select distinct s.Semester ,s.Batch_Id,b.BatchCode,s.Subject_code,c.Title from tblProfessorSubjectDetails s,tblbatchmaster_new b,tblcoursemaster c where s.Professor_Id={0} and s.Batch_Id=b.Batch_Id and s.Subject_code=c.Subjectcode and s.batch_ID=c.Batch_ID", Professor_Name, Convert.ToInt32(HttpContext.Current.Session["Year"]));

            //  DataSet ds = opration.GetDataSet4Command(sql);
            DataTable dt = opration.GetTable4Command(sql);
            foreach (DataRow row in dt.Rows)
            {
                BusinessEntities bussiness = new BusinessEntities();
                bussiness.Semester = Convert.ToString(row["Semester"]);
                // bussiness.ID = Convert.ToInt32(row["Subject_ID"]);
                bussiness.BatchCode = Convert.ToString(row["BatchCode"]).ToUpper() == "NULL" ? "" : Convert.ToString(row["BatchCode"]).ToUpper();
                bussiness.Title = Convert.ToString(row["Title"]).ToUpper() == "NULL" ? "" : Convert.ToString(row["Title"]).ToUpper();
                bussiness.BatchID = Convert.ToInt32(row["Batch_Id"]);
                bussiness.Subject = Convert.ToString(row["Subject_code"]);
                ilist.Add(bussiness);
            }
        }
        catch (Exception ex)
        {
        }
        return ilist;
    }

    [WebMethod]
    public static List<string> GetSubjectCodewithbatchidsemester(string batch, string Classname, string Subject)
    {
        List<string> ilist = new List<string>();
        OperationClass opration = new OperationClass();
        try
        {
            string selectstatment = "";
//            if (semester != "")
//                selectstatment = string.Format(@"select distinct SubjectCode,title from tblcoursemaster where batch_id in (select batch_id from tblbatchmaster_new where batchcode='{1}'
//and acadmic_year={0}) and acadmic_year={0} and semester={2}", Convert.ToInt32(HttpContext.Current.Session["Year"]), batch, semester);
//            else
//                selectstatment = string.Format(@"select distinct SubjectCode,title from tblcoursemaster where batch_id in (select batch_id from tblbatchmaster_new where batchcode='{1}'
//and acadmic_year={0}) and acadmic_year={0} and semester={2}", Convert.ToInt32(HttpContext.Current.Session["Year"]), batch);
            if (Classname != "")
            {
                selectstatment = string.Format(@"select distinct SubjectCode,title from tblcoursemaster 
where batchcode in (select batchcode from tblbatchmaster where batchcode='PRIMARY'
and acadmic_year=7) and acadmic_year=7 and class_name='FIRST' and title like 'E%' or subjectCode='0'", Convert.ToInt32(HttpContext.Current.Session["Year"]), batch, Classname, Subject);
            }
            else
            {
                selectstatment = string.Format(@"select distinct SubjectCode,title from tblcoursemaster 
where batchcode in (select batchcode from tblbatchmaster where batchcode='PRIMARY'
and acadmic_year=7) and acadmic_year=7 and class_name='FIRST' and title like 'E%' or subjectCode='0'", Convert.ToInt32(HttpContext.Current.Session["Year"]), batch, Classname, Subject);
            }

            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                    ilist.Add(Convert.ToString(rows["SubjectCode"]) + "|" + Convert.ToString(rows["title"]));

            }

        }
        catch (Exception ex)
        {
        }
        return ilist;
    }

    [WebMethod]
    public static Int32 functionupdate(int Professor_id)
    {
        List<string> ilist = new List<string>();
        OperationClass opration = new OperationClass();
        int val = 0;
        try
        {
            //string Professor_Id = opration.ExecuteScalar4Command(string.Format(@"select distinct Professor_Id from tblProfessordetails where lower(rtrim(ltrim(professor_name)))='{0}' and Acadamic_Year={1}", ilist[0].ToString().Trim().ToLower(), Convert.ToInt32(HttpContext.Current.Session["Year"])));
            // string batchID = opration.ExecuteScalar4Command(string.Format(@"select distinct batch_id from tblbatchmaster_new where lower(rtrim(ltrim(batchcode)))='{0}' and Acadmic_Year={1}", ilist[2].ToString().Trim().ToLower(), Convert.ToInt32(HttpContext.Current.Session["Year"])));
            // string Subject_Code = opration.ExecuteScalar4Command(string.Format(@"select distinct subjectCode from tbl_Timetablesubjectmaster where batch_id={0} and acadmic_year={1} and title='{2}'and semester={3}", batchID, Convert.ToInt32(HttpContext.Current.Session["Year"]), ilist[3].ToString(), Convert.ToInt32(ilist[1] == "" ? "0" : ilist[1] == "null" ? "0" : ilist[1])));
            //string Updatestatement = string.Format("update from tblProfessorSubjectDetails set batch_id={0} and semester={1}and Professor_Id={2} and Subject_Code='{3}'", batchID, ilist[1], Professor_Id, Subject_Code);
            //val = opration.Insert4Command(Updatestatement);
            string sql = string.Format("delete from tblProfessorSubjectDetails where Professor_Id={0}", Professor_id);
            return (opration.Insert4Command(sql));
        }
        catch (Exception ex)
        { 
            return val; }
        //  return val;
    }

    //    [WebMethod]
    //    public static List<string> GetProfessorName(string Professor_Name)
    //    {
    //        List<string> ilist = new List<string>();
    //        OperationClass opration = new OperationClass();

    //        try
    //        {
    //            string sql = string.Format(@"select Professor_id,Name from tbl_Professormaster 
    //            where (Name like '{0}%' and  Professor_id='{1}') and ", Professor_Name);
    //            DataTable dt = opration.GetTable4Command(sql);
    //            if (dt.Rows.Count > 0)
    //            {
    //                foreach (DataRow rows in dt.Rows)
    //                    ilist.Add(Convert.ToString(rows["Professor_Id"]) + "|" + Convert.ToString(rows["Name"]));

    //            }

    //        }
    //        catch (Exception ex)
    //        {
    //            return null;
    //        }
    //        return ilist;
    //    }



    [WebMethod]
    public static List<string> GetProfessorName(string Professor_Name)
    {
        List<string> ilist = new List<string>();
        OperationClass opration = new OperationClass();
        try
        {
            //string sql = string.Format("select * from tblProfessordetails where lower(ltrim(rtrim(Professor_Name)))=lower(ltrim(rtrim('{0}'))) and Acadamic_Year={1}", Professor_Name, Convert.ToInt32(HttpContext.Current.Session["Year"]));
            string sql = string.Format("select * from tbl_Professormaster where lower(ltrim(rtrim(Name))) like '{0}%'", Professor_Name);
            DataTable dt = opration.GetTable4Command(sql);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    ilist.Add(Convert.ToInt32(row["Professor_id"]) + "|" + (Convert.ToString(row["Name"])).ToUpper());

                }
            }
        }
        catch (Exception ex)
        {
        }
        return ilist;
    }

}
