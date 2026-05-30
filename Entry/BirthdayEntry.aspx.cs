using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.Services;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;

public partial class Entry_BirthdayEntry : System.Web.UI.Page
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

    }
    [WebMethod]
    public static List<BusinessEntities> getstudent(string batch, string standard, string division, string studentcode, string isupdate)
    {
        OperationClass operation = new OperationClass();
        string insertstatement = "";
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        string condition = "";
        try
        {

            if (batch != "Select" && batch != "" && batch != "YYY")
            {
                condition += "and b.batch_Code='" + batch + "'";
            }
            if (standard != "Select" && standard != "")
            {
                condition += "and b.class_name='" + standard + "'";
            }
            if (division != "Select" && division != "")
            {
                condition += "and b.division='" + division + "'";
            }
            if (studentcode != "" && studentcode != "YYY")
            {
                condition += "and a.student_code='" + studentcode + "'";
            }
            List<BusinessEntities> sectionBatchList = OperationClass.CheckSectionBatchmaster(Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(HttpContext.Current.Session["UserID"]));
            List<string> batchCodes = sectionBatchList.Select(x => x.BatchCode).Where(code => !string.IsNullOrWhiteSpace(code)).ToList();
            string BatchCodeList = "'" + string.Join("','", batchCodes) + "'";

            if (isupdate == "1")
            {
                insertstatement = string.Format(@"select student_Code, (a.name + ' ' + a.Father_Name + ' ' + a.SurName)name, (b.Class_name + '/' + Division)Standard,b.Roll_Number,a.Gr_Number,Convert(varchar,a.Birth_date,103)Birth_date
from tblstudentmaster a,tbladmissionfeemaster b where b.Acadmic_Year={0} and isnull(iscancelled,0)!=1  and b.Batch_Code in ({2})  {1}  and convert(varchar,a.Student_Code)=b.Applicant_type order by b.Roll_Number ", HttpContext.Current.Session["year"], condition,BatchCodeList);
            }
            else
            {
                insertstatement = string.Format(@"select student_Code, (a.name + ' ' + a.Father_Name + ' ' + a.SurName)name, (b.Class_name + '/' + Division)Standard,b.Roll_Number,a.Gr_Number,Convert(varchar,a.Birth_date,103)Birth_date
from tblstudentmaster a,tbladmissionfeemaster b where b.Acadmic_Year={0} and isnull(iscancelled,0)!=1 and b.Batch_Code in ({2}) {1}  and convert(varchar,a.Student_Code)=b.Applicant_type  order by b.Roll_Number", HttpContext.Current.Session["year"], condition,BatchCodeList);

            }

            DataTable datamission = operation.GetTable4Command(insertstatement);
            if (datamission.Rows.Count > 0)
            {
                foreach (DataRow dt in datamission.Rows)
                {
                    BusinessEntities business = new BusinessEntities();
                    business.Name = Convert.ToString(dt["name"]);
                    business.StudentCode = Convert.ToString(dt["student_Code"]);
                    business.Status = Convert.ToString(dt["Standard"]);
                    business.RollNumber = Convert.ToInt32(dt["Roll_Number"]);
                    business.GRNumber = Convert.ToString(dt["Birth_date"]);
                    business.Date = ((Convert.ToString(dt["Birth_date"])) == "NULL" ? "" : (Convert.ToString(dt["Birth_date"])));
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
    public static string InsertupdateMarkDetailsAru(List<StudentBirthDateData> studentList)
    {
        string strResult = "";
        try
        {
            if (studentList == null || studentList.Count == 0)
            {
                return "No Data Found";
            }

            DataTable dt = new DataTable();
            dt.Columns.Add("StudentCode");
            dt.Columns.Add("BirthDate");

            foreach (var item in studentList)
            {
                DateTime d = DateTime.ParseExact(item.BirthDate.Trim(),"dd/MM/yyyy",CultureInfo.InvariantCulture);
                string convertdate = d.ToString("MM/dd/yyyy");
                dt.Rows.Add(item.StudentCode,convertdate);
            }
            SqlConnection con = new OperationClass().GetConnection();
            new SqlCommand(@"CREATE TABLE #TempBirthDate (StudentCode VARCHAR(100),BirthDate VARCHAR(100))", con).ExecuteNonQuery();
            using (SqlBulkCopy bulk = new SqlBulkCopy(con))
            {
                bulk.DestinationTableName = "#TempBirthDate";
                bulk.WriteToServer(dt);
            }
            new SqlCommand(@"update SM set SM.Birth_date = convert(datetime, T.BirthDate, 101) from tblstudentmaster SM inner join #TempBirthDate T on SM.student_code = T.StudentCode", con).ExecuteNonQuery();
            con.Close();
            strResult = "1";
        }
        catch (Exception ex)
        {
            strResult = ex.Message;
        }

        return strResult;
    }

    public class StudentBirthDateData
    {
        public string StudentCode { get; set; }

        public string BirthDate { get; set; }
    }
    [WebMethod]
    public static string InsertupdateMarkDetails1(List<string> ilist)
    {

        string strResult = "";
        
        DateTime datestart = new DateTime();
        IFormatProvider culture = new System.Globalization.CultureInfo("fr-FR", true);
        //string date = Convert.ToString(DateTime.Parse(ilist[3].Trim(), culture, System.Globalization.DateTimeStyles.AssumeLocal));
        string date = Convert.ToString(DateTime.Parse(ilist[3].Trim(), culture, System.Globalization.DateTimeStyles.AssumeLocal));
        string convertdate = "";
        OperationClass operationclass = new OperationClass();
        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            operationclass.AcadmicYear();

        try
        {
            if (date == " ")
            {
                date = "NULL";
            }
            else
            {
                DateTime d=DateTime.ParseExact(ilist[3].Trim(), "dd/MM/yyyy", CultureInfo.InvariantCulture);
                convertdate = d.ToString("MM/dd/yyyy");
                //date = operationclass.ExecuteScalar4Command(string.Format(@"select CONVERT(datetime,'{0}',111)",convertdate));
                //    datestart = DateTime.ParseExact(date, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                //    date = datestart.ToString("MM/dd/yyyy");
                //    //dtt = DateTime.ParseExact(ilist[3],"dd/MM/yyyy",DateTimeFormatInfo.InvariantInfo,DateTimeStyles.None);
                //    //date = dtt.ToString("MM/dd/yyyy");
            }

            string updaterecords = string.Format(@" begin update tblstudentmaster set Birth_date=CONVERT(datetime,'{0}',111) where student_Code={1}   select 1 end ", convertdate, ilist[5], HttpContext.Current.Session["Year"]);
            strResult = operationclass.ExecuteScalar4Command(updaterecords);
        }
        catch (Exception)
        {
        }
        return strResult;
    }


    [WebMethod]
    public static List<BusinessEntities> GetBatchcodemaster()
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();
        try
        {
            //  string sql = string.Format("select distinct batchcode from tblbatchcodemaster where acadmic_year={0} order by batchcode asc", Convert.ToInt32(HttpContext.Current.Session["Year"]));

            // string sql = string.Format("select distinct batchcode,BatchId from tblbatchcodemaster where acadmic_year={0} order by BatchId asc", Convert.ToInt32(HttpContext.Current.Session["Year"]));

            string sql = string.Format(@"select  BatchCode, batchId from tblbatchcodemaster where acadmic_year={0}
order by  case
when BatchCode= 'PRE-PRIMARY' THEN 1
WHEN BatchCode= 'PRIMARY' THEN 2
WHEN BatchCode= 'SECONDARY' THEN 3
WHEN BatchCode= 'JR.COLLEGE' THEN 4
END ",
                   Convert.ToInt32(HttpContext.Current.Session["Year"]));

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
    public static string InsertupdateMarkDetails(List<CommonHelper.StudentCommonData> DataList)
    {
        try
        {
            if (DataList == null || DataList.Count == 0)
            {
                return "No Data Found";
            }
            DataTable dt = new DataTable();
            dt.Columns.Add("StudentCode");
            dt.Columns.Add("Birth_date");
            foreach (var item in DataList)
            {
                DateTime d = DateTime.ParseExact(item.Value,"dd/MM/yyyy",CultureInfo.InvariantCulture);
                string BirthDate =d.ToString("MM/dd/yyyy");
                dt.Rows.Add(item.StudentCode,BirthDate);
            }
            return CommonHelper.BulkUpdateStudentData(dt,"tblstudentmaster","student_code","StudentCode","Birth_date");
        }
        catch (Exception ex)
        {
            return ex.Message;
        }
    }
}
