using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Web.Services;
using System.Text;
using System.Data;
using System.Globalization;
using System.Data.SqlClient;

public partial class Master_StudentUIDNO : System.Web.UI.Page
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
                condition += "a.studentcode='" + studentcode + "'";
            }
            List<BusinessEntities> sectionBatchList = OperationClass.CheckSectionBatchmaster(Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(HttpContext.Current.Session["UserID"]));
            List<string> batchCodes = sectionBatchList.Select(x => x.BatchCode).Where(code => !string.IsNullOrWhiteSpace(code)).ToList();
            string BatchCodeList = "'" + string.Join("','", batchCodes) + "'";

            if (isupdate == "1")
            {
                insertstatement = string.Format(@"select student_Code, (a.name + ' ' + a.Father_Name + ' ' + a.SurName)name, (b.Class_name + '/' + Division)Standard,b.Roll_Number,b.Gr_Number,a.Isactive, case 
when a.Uid='' then 'NULL'
when a.Uid='NULL' then 'NULL'
end 'Uid'
from tblstudentmaster a,tbladmissionfeemaster b where b.Acadmic_Year={0} and isnull(iscancelled,0)!=1 and b.Batch_Code in ({2}) {1} and convert(varchar,a.Student_Code)=b.Applicant_type and ( Uid='' or uid is null or uid='null')", HttpContext.Current.Session["year"], condition,BatchCodeList);
            }
            else
            {
                insertstatement = string.Format(@"select student_Code, (a.name + ' ' + a.Father_Name + ' ' + a.SurName)name, (b.Class_name + '/' + Division)Standard,b.Roll_Number,b.Gr_Number,a.Isactive ,Uid
from tblstudentmaster a,tbladmissionfeemaster b where b.Acadmic_Year={0} and isnull(iscancelled,0)!=1 and b.Batch_Code in ({2}) {1} and a.Uid !='NULL' and uid !='' and  convert(varchar,a.Student_Code)=b.Applicant_type ", HttpContext.Current.Session["year"], condition,BatchCodeList);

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
                   // business.GRNumber = Convert.ToString(dt["Gr_Number"]);

                    business.Date = ((Convert.ToString(dt["Uid"])) == "NULL" ? "" : (Convert.ToString(dt["Uid"])));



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
    public static string InsertupdateMarkDetailsAru(List<StudentUIDData> studentList)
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
            dt.Columns.Add("Uid");

            foreach (var item in studentList)
            {
                dt.Rows.Add(item.StudentCode,item.Uid);
            }
            SqlConnection con = new OperationClass().GetConnection();
            new SqlCommand(@"CREATE TABLE #TempUID (StudentCode VARCHAR(100),Uid VARCHAR(100))", con).ExecuteNonQuery();
            using (SqlBulkCopy bulk = new SqlBulkCopy(con))
            {
                bulk.DestinationTableName = "#TempUID";
                bulk.WriteToServer(dt);
            }
            new SqlCommand(@"update SM set SM.Uid = T.Uid from tblstudentmaster SM inner join #TempUID T on SM.student_code = T.StudentCode", con).ExecuteNonQuery();
            con.Close();
            strResult = "1";            
        }
        catch (Exception ex)
        {
            strResult = ex.Message;
        }
        return strResult;
    }

    public class StudentUIDData
    {
        public string StudentCode { get; set; }

        public string Uid { get; set; }       
    }
    [WebMethod]
    public static string InsertupdateMarkDetails1(List<string> ilist)
    {

        string strResult = "";
        string date = Convert.ToString(ilist[3]);
        DateTime datestart = new DateTime();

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
                date = Convert.ToString(ilist[3]);
                //    datestart = DateTime.ParseExact(date, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                //    date = datestart.ToString("MM/dd/yyyy");
                //    //dtt = DateTime.ParseExact(ilist[3],"dd/MM/yyyy",DateTimeFormatInfo.InvariantInfo,DateTimeStyles.None);
                //    //date = dtt.ToString("MM/dd/yyyy");
            }

            string updaterecords = string.Format(@" begin update tblstudentmaster set Uid='{0}' where student_Code={1}   select 1 end ", date, ilist[5], HttpContext.Current.Session["Year"]);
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
            dt.Columns.Add("Uid");
            foreach (var item in DataList)
            {
                dt.Rows.Add(item.StudentCode, item.Value);
            }            
            return CommonHelper.BulkUpdateStudentData(dt, "tblstudentmaster", "student_code", "StudentCode", "Uid");
        }
        catch (Exception ex)
        {
            return ex.Message;
        }
    }
}