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

public partial class Entry_TopicEntry : System.Web.UI.Page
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
    public static List<BusinessEntities> GetStandard(string BatchCode)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();
        try
        {
            string sql = string.Format("select Batch_for from tblBatchmaster where upper(BatchCode) = '{0}' and acadmic_year={1}", BatchCode.Trim().ToUpper(), Convert.ToInt32(HttpContext.Current.Session["Year"]));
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
    public static List<BusinessEntities> GetStandard1(string BatchCode)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();
        try
        {
            string sql = string.Format("select distinct standard from tbl_topic where acadmic_year={1} and section='{0}'", BatchCode.Trim().ToUpper(), Convert.ToInt32(HttpContext.Current.Session["Year"]));
            DataTable dtstandard = operation.GetTable4Command(sql);
            for (int i = 0; i < dtstandard.Rows.Count; i++)
            {
                BusinessEntities business = new BusinessEntities();
                business.ClassFor = Convert.ToString(dtstandard.Rows[i]["standard"]);
                ilist.Add(business);
            }
        }
        catch (Exception ex)
        {
        }
        return ilist;


    }

    [WebMethod]
    public static List<BusinessEntities> GetBatchcodemastercourse(string ID)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();
        string sql = "";
        try
        {
            if (ID == "1")
                sql = string.Format(@"select distinct batchCode from tblbatchcodemaster where ltrim(rtrim(batchcode)) like 'pre%' 
                                    and acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"]));
            else if (ID == "2")
                sql = string.Format(@"select  batchCode from tblbatchcodemaster where acadmic_year={0}  ORDER BY  
CASE batchCode
         WHEN 'PRE-PRIMARY' THEN 4
         WHEN 'PRIMARY' THEN 3
         WHEN 'SECONDARY' THEN 2
           WHEN 'JR.COLLEGE' THEN 1
   ELSE 0
END desc
", Convert.ToInt32(HttpContext.Current.Session["Year"]));
            else if (ID == "3")
                sql = string.Format(@"select distinct batchCode from tblbatchcodemaster where ltrim(rtrim(batchcode)) like 'seco%' 
                                    and acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"]));
            else if (ID == "4")
                sql = string.Format(@"select distinct batchCode from tblbatchcodemaster where ltrim(rtrim(batchcode)) like 'jr%' 
                                    and acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"]));
            else
                sql = string.Format(@"select distinct batchCode from tblbatchcodemaster where ltrim(rtrim(batchcode)) like 'kind%' 
                                    and acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"]));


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
    public static List<BusinessEntities> GetBatchcodemastercourse1(string ID)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();
        string sql = "";
        try
        {
            if (ID == "1")
                sql = string.Format(@"select distinct batchCode from tblbatchcodemaster where ltrim(rtrim(batchcode)) like 'pre%' 
                                    and acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"]));
            else if (ID == "2")
                sql = string.Format(@"select distinct section from tbl_topic where acadmic_year={0}
", Convert.ToInt32(HttpContext.Current.Session["Year"]));
            else if (ID == "3")
                sql = string.Format(@"select distinct batchCode from tblbatchcodemaster where ltrim(rtrim(batchcode)) like 'seco%' 
                                    and acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"]));
            else if (ID == "4")
                sql = string.Format(@"select distinct batchCode from tblbatchcodemaster where ltrim(rtrim(batchcode)) like 'jr%' 
                                    and acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"]));
            else
                sql = string.Format(@"select distinct batchCode from tblbatchcodemaster where ltrim(rtrim(batchcode)) like 'kind%' 
                                    and acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"]));


            DataTable dtstandard = operation.GetTable4Command(sql);
            for (int i = 0; i < dtstandard.Rows.Count; i++)
            {
                BusinessEntities business = new BusinessEntities();

                business.BatchCode = Convert.ToString(dtstandard.Rows[i]["section"]);
                ilist.Add(business);
            }
        }
        catch (Exception ex)
        {
        }
        return ilist;
    }


    [WebMethod]
    public static string InsertNotes(string Section, string standard, string Semester, string Subject, string topic, string radio,string ID)
    {
        string strResult = "", insertStatement = "";
        DateTime newdate = new DateTime();
        OperationClass operation = new OperationClass();
        try
        {
            if (radio == "1")
            {

                insertStatement = string.Format(@"if not exists(Select * from tbl_topic where  textassignment=N'{5}' and Standard='{2}')begin Insert into tbl_topic 
(Section,Standard,SubjectName,CreatedOn,CreatedBy, semestertext, textassignment, Acadmic_Year, Category)values('{0}','{1}','{2}',getDate(),{3},'{4}',N'{5}','{6}', 1)select 100 end else begin select -100 end",
        Section, standard, Subject, Convert.ToInt32(HttpContext.Current.Session["UserID"]), Semester, topic, Convert.ToInt32(HttpContext.Current.Session["Year"]));
            }

            else
            {
                //                string checkid = operation.ExecuteScalar4Command(string.Format(@"select ID from tbl_topic where Date='{0}' and day='{1}' and 
                //                batchcode='{2}' and semestertext='{3}' and SubjectName='{4}'", Date, Day, batchcodetext, semestertext, Sub));

                insertStatement = string.Format(@"if exists(select * from tbl_topic where ID={0}) begin update tbl_topic  
    set textassignment=N'{1}',ModifiedOn= GETDATE(),
 ModifiedBy= {2} where ID={0} select 50 end else begin select -100 end ", ID, topic,HttpContext.Current.Session["UserID"]);
            }

            strResult = operation.ExecuteScalar4Command(insertStatement);
            if (strResult == null)
            {
                strResult = "-120";
            }

            return strResult;
        }

        catch (Exception)
        {
        }
        return strResult;
    }

    [WebMethod]
    public static List<string> GetSubjectCodewithbatchidsemester(string BankId, string BatchCode, string semester)
    {
        List<string> ilist = new List<string>();
       string selectStatement = "";
        OperationClass operation = new OperationClass();
        if (BankId == "JR.COLLEGE")
        {
             selectStatement = string.Format(@"select distinct Title from tblcoursemaster where acadmic_year={0}  and class_name='{2}'" ,
                HttpContext.Current.Session["Year"], BankId, BatchCode);
           
        }
        else
        {
            selectStatement = string.Format(@"select distinct Title from tblcoursemaster where acadmic_year={0}  and class_name='{2}'",
                HttpContext.Current.Session["Year"], BankId, BatchCode, semester);
        }
        DataTable dt = operation.GetTable4Command(selectStatement);
        if (dt.Rows.Count > 0)
        {
            foreach (DataRow row in dt.Rows)
            {
                ilist.Add(row["Title"].ToString());
            }
        }

        return ilist;
    }

    [WebMethod]
    public static List<string> GetSubjectCodewithbatchidsemester1(string BankId, string BatchCode, string semester)
    {
        List<string> ilist = new List<string>();
        string selectStatement = "";
        OperationClass operation = new OperationClass();
        if (BankId == "JR.COLLEGE")
        {
            selectStatement = string.Format(@"select distinct subjectname from tbl_topic where acadmic_year={0} and section='{1}' and standard='{2}'",
               HttpContext.Current.Session["Year"], BankId, BatchCode);
        }
        else
        {
            selectStatement = string.Format(@"select distinct subjectname from tbl_topic where acadmic_year={0} and section='{1}' and standard='{2}'",
                HttpContext.Current.Session["Year"], BankId, BatchCode, semester);
        }
        DataTable dt = operation.GetTable4Command(selectStatement);
        if (dt.Rows.Count > 0)
        {
            foreach (DataRow row in dt.Rows)
            {
                ilist.Add(row["subjectname"].ToString());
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
    public static List<BusinessEntities> existholydetail(string Section, string standard, string Semester, string Subject, string radio)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();
        try
        {
            string sql = "";
            if (Section != "0" && standard == "0" && Subject == "YYY")
            {
                sql = string.Format(@"select id,subjectname,section,standard,semestertext,textassignment from tbl_topic where acadmic_year={0} and section='{1}'", Convert.ToInt32(HttpContext.Current.Session["Year"]),Section);
            }
           else if (Section != "0" && standard != "0" && Subject == "YYY")
            {
                sql = string.Format(@"select id,subjectname,section,standard,semestertext,textassignment from tbl_topic where acadmic_year={0} and section='{1}' and standard='{2}'", Convert.ToInt32(HttpContext.Current.Session["Year"]), Section, standard);
            }
            else if (Section != "0" && standard != "0" && Subject != "YYY")
            {
                sql = string.Format(@"select id,subjectname,section,standard,semestertext,textassignment from tbl_topic where acadmic_year={0} and section='{1}' and standard='{2}' and subjectname='{3}'", Convert.ToInt32(HttpContext.Current.Session["Year"]), Section, standard, Subject);
            }
            else
            {

                sql = string.Format(@"select id,subjectname,section,standard,semestertext,textassignment from tbl_topic where acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"]));
            }
            
            DataTable dt = operation.GetTable4Command(sql);

            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();
                      bussiness.Class = Convert.ToInt32(row["ID"]);
                      bussiness.BatchFor = Convert.ToString(row["section"]);
                     bussiness.Access = Convert.ToString(row["standard"]);
                      bussiness.ClassGroup = Convert.ToString(row["subjectname"]);
                    bussiness.Name = Convert.ToString(row["textassignment"]);
                    bussiness.MotherMail = Convert.ToString(row["semestertext"]);
                   // bussiness.FatherMail = Convert.ToString(row["batchcode"]);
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
        string query = string.Format(@"if exists(Select * from tbl_topic where Id='{0}')
begin delete from tbl_topic where Id='{0}'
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

    [WebMethod]
    public static string GetBranchList1(string BankId, string BatchCode)
    {

        string strResult = string.Empty;
        string qry = string.Empty;
        DataTable dt = new DataTable();
        OperationClass operation = new OperationClass();

        string checkbatchid = operation.ExecuteScalar4Command(string.Format(@"select batch_id from tblbatchmaster where batchcode='{0}' and acadmic_year='{1}'", BatchCode, HttpContext.Current.Session["Year"]));

        qry = string.Format(@"SELECT distinct SubjectName FROM tbl_topic WHERE batchid ={0} and acadmic_year='{1}' and semestertext='{2}';", checkbatchid, HttpContext.Current.Session["Year"], BankId);
        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);
        return strResult;
    }


    [WebMethod]
    public static List<string> GetBatchCodeOnKeyEnter(string BatchCode)
    {
        List<string> ilist = new List<string>();
        OperationClass opration = new OperationClass();
        try
        {
            string selectstatment = string.Format(@"SELECT distinct UPPER(BatchCode) BatchCode,UPPER(Batch_for) Batch_for,class,upper(Divison) Divison,isnull(Current_Strength,0) Current_Strength,Max_student_Class,batch_Id,acadmic_year,total_fee FROM tblbatchmaster where acadmic_year={0} and batchCode like '{1}%' order by class", Convert.ToInt32(HttpContext.Current.Session["Year"]), BatchCode.Trim());
            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                    ilist.Add(Convert.ToString(rows["BatchCode"]) + "|" +
                        Convert.ToString(rows["Batch_for"]) + "|" +
                        Convert.ToString(rows["class"]) + "|" +
                        Convert.ToString(rows["divison"]) + "|" +
                        //Convert.ToString(rows["total_fee"]) + "|" +
                        //Convert.ToString(rows["Current_Strength"]) + "|" +
                        //Convert.ToString(rows["Max_student_Class"]) + "|" +
                        Convert.ToString(rows["batch_id"]) + "|" +
                        Convert.ToString(rows["total_fee"]) + "|" +
                        Convert.ToString(rows["Max_student_Class"]) + "|" +
                        Convert.ToString(rows["Current_Strength"])
                        );

            }

        }
        catch (Exception ex)
        {
        }
        return ilist;
    }

    [WebMethod]
    public static string Getsubwithoutsem(string BatchCode)
    {

        string strResult = string.Empty;
        string qry = string.Empty;
        DataTable dt = new DataTable();
        OperationClass operation = new OperationClass();

        string checkbatchid = operation.ExecuteScalar4Command(string.Format(@"select batch_id from tblbatchmaster where batchcode='{0}' and acadmic_year='{1}'", BatchCode, HttpContext.Current.Session["Year"]));

        qry = string.Format(@"SELECT distinct Title FROM tblcoursemaster WHERE batch_id ={0} and acadmic_year='{1}'", checkbatchid, HttpContext.Current.Session["Year"]);
        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);
        return strResult;
    }

    [WebMethod]
    public static string Getsem(string Date, string BatchCode)
    {

        DateTime AttDate = DateTime.ParseExact(Date, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
        string TodayDate = AttDate.ToString("MM/dd/yyyy");
        string actualsemester = "";
        string actualsemesterint = "", strREsult = "";
        string strResult = string.Empty;
        string qry = string.Empty;
        DataTable dt = new DataTable();
        OperationClass operation = new OperationClass();
        DataTable dtmerdge = new DataTable();

        string checkbatchid = operation.ExecuteScalar4Command(string.Format(@"select batch_id from tblbatchmaster where batchcode='{0}' and acadmic_year='{1}'", BatchCode, HttpContext.Current.Session["Year"]));

        string findclass = operation.ExecuteScalar4Command(string.Format(@"select class from tblbatchmaster where batch_id={0}", checkbatchid));

        string checksem = operation.ExecuteScalar4Command(string.Format(@"Select 100 where DATEDIFF(D,CONVERT(varchar(10),'{0}',101),(Select StartDate from tblbatchmaster where Batch_ID='{1}'))<=0
and DATEDIFF(D,CONVERT(varchar(10),'{0}',101),(Select EndDate from tblbatchmaster where Batch_ID='{1}'))>=0", TodayDate, checkbatchid));

        string checksem1 = operation.ExecuteScalar4Command(string.Format(@"Select 100 where DATEDIFF(D,CONVERT(varchar(10),'{0}',101),(Select AnotherStartDate from tblbatchmaster where Batch_ID='{1}'))<=0
and DATEDIFF(D,CONVERT(varchar(10),'{0}',101),(Select AnotherEndDate from tblbatchmaster where Batch_ID='{1}'))>=0", TodayDate, checkbatchid));

        if (findclass == "13")
        {
            if (checksem == "100")
            {
                actualsemester = "FIRST SEMESTER";
                actualsemesterint = "1";
            }

            else if (checksem1 == "200")
            {
                actualsemester = "SECOND SEMESTER";
                actualsemesterint = "2";
            }

            else if (checksem == "" && checksem1 == "")
            {
                actualsemester = "";
                actualsemesterint = "";
            }
        }

        else if (findclass == "14")
        {
            if (checksem == "100")
            {
                actualsemester = "THIRD SEMESTER";
                actualsemesterint = "3";
            }

            else if (checksem1 == "200")
            {
                actualsemester = "FOURTH SEMESTER";
                actualsemesterint = "4";
            }

            else if (checksem == "" && checksem1 == "")
            {
                actualsemester = "";
                actualsemesterint = "";
            }
        }

        if (findclass == "15")
        {
            if (checksem == "100")
            {
                actualsemester = "FIFTH SEMESTER";
                actualsemesterint = "5";
            }

            else if (checksem1 == "200")
            {
                actualsemester = "SIXTH SEMESTER";
                actualsemesterint = "6";
            }

            else if (checksem == "" && checksem1 == "")
            {
                actualsemester = "";
                actualsemesterint = "";
            }
        }

        string sanketbane = string.Format(@"select companycode from tblcompanymaster where companycode=37");
        dt = operation.GetTable4Command(sanketbane);

        dt.Columns.AddRange(new DataColumn[]
                    {
                    new DataColumn("semestertext"),
                     new DataColumn("semesterint")
                    });

        foreach (DataRow row in dt.Rows)
        {

            row["semestertext"] = actualsemester;
            row["semesterint"] = actualsemesterint;
        }

        dtmerdge.Merge(dt);
        strREsult = operation.ConvertDataTableTojSonString(dtmerdge);

        return strREsult;
    }


    [WebMethod]
    public static string Getsem1(string Date, string BatchCode)
    {

        DateTime AttDate = DateTime.ParseExact(Date, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
        string TodayDate = AttDate.ToString("MM/dd/yyyy");
        string actualsemester = "";
        string actualsemesterint = "", strREsult = "";
        string strResult = string.Empty;
        string qry = string.Empty;
        DataTable dt = new DataTable();
        OperationClass operation = new OperationClass();
        DataTable dtmerdge = new DataTable();

        string checkbatchid = operation.ExecuteScalar4Command(string.Format(@"select batch_id from tblbatchmaster where batchcode='{0}' and acadmic_year='{1}'", BatchCode, HttpContext.Current.Session["Year"]));

        // string findclass = operation.ExecuteScalar4Command(string.Format(@"select class from tblbatchmaster where batch_id={0}", checkbatchid));


        //string checkbatchid = operation.ExecuteScalar4Command(string.Format(@"select batch_id from tblbatchmaster where batchcode='{0}' and acadmic_year='{1}'", BatchCode, HttpContext.Current.Session["Year"]));

        qry = string.Format(@"SELECT distinct semestertext,semester FROM tbl_topic WHERE batchid ={0} and acadmic_year='{1}'", checkbatchid, HttpContext.Current.Session["Year"]);
        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);
        return strResult;
    }


    [WebMethod]
    public static List<string> GetBatchCodeOnKeyEnterUpdation(string BatchCode)
    {
        List<string> ilist = new List<string>();
        OperationClass opration = new OperationClass();
        try
        {
            string selectstatment = string.Format(@"SELECT distinct UPPER(BatchCode) BatchCode,UPPER(Batch_for) Batch_for,class,upper(Divison) Divison,isnull(Current_Strength,0) Current_Strength,Max_student_Class,batch_Id,acadmic_year,total_fee FROM tblbatchmaster where acadmic_year={0} and batchCode like '{1}%' order by class", Convert.ToInt32(HttpContext.Current.Session["Year"]), BatchCode.Trim());
            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                    ilist.Add(Convert.ToString(rows["BatchCode"]) + "|" +
                        Convert.ToString(rows["Batch_for"]) + "|" +
                        Convert.ToString(rows["class"]) + "|" +
                        Convert.ToString(rows["divison"]) + "|" +
                        //Convert.ToString(rows["total_fee"]) + "|" +
                        //Convert.ToString(rows["Current_Strength"]) + "|" +
                        //Convert.ToString(rows["Max_student_Class"]) + "|" +
                        Convert.ToString(rows["batch_id"]) + "|" +
                        Convert.ToString(rows["total_fee"]) + "|" +
                        Convert.ToString(rows["Max_student_Class"]) + "|" +
                        Convert.ToString(rows["Current_Strength"])
                        );

            }

        }
        catch (Exception ex)
        {
        }
        return ilist;
    }

    [WebMethod]
    public static List<BusinessEntities> existholydetail1(string ID)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();
        try
        {
            string sql = "";
            if (ID == "0")
            {
                sql = string.Format(@"select ID, CONVERT(varchar,Date, 103) Date, SubjectName, Day, batchcode, semestertext, textassignment from tbl_topic where textassignment is not null");

            }
            else
            {
                sql = string.Format(@"select id,subjectname,section,standard,semestertext,textassignment from tbl_topic where  ID={0}", ID);

            }
            DataTable dt = operation.GetTable4Command(sql);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();
                    bussiness.Class = Convert.ToInt32(row["ID"]);
                    bussiness.BatchFor = Convert.ToString(row["section"]);
                    bussiness.Access = Convert.ToString(row["standard"]);
                    bussiness.ClassGroup = Convert.ToString(row["subjectname"]);
                    bussiness.Name = Convert.ToString(row["textassignment"]);
                    bussiness.MotherMail = Convert.ToString(row["semestertext"]);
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
}