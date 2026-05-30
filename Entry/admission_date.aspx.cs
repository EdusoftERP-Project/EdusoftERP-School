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

public partial class Entry_admission_date : System.Web.UI.Page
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
                condition += "and a.student_code='" + studentcode + "'";
            }


            if (isupdate == "1")
            {
                insertstatement = string.Format(@"select student_Code, (a.name + ' ' + a.Father_Name + ' ' + a.SurName)name,
(b.Class_name + '/' + Division)Standard,b.Roll_Number,a.Gr_Number,Convert(varchar,b.admissiondate,103)Birth_date
,AdmissionStd
from tblstudentmaster a,tbladmissionfeemaster b where b.Acadmic_Year={0} and isnull(iscancelled,0)!=1 {1}  and convert(varchar,a.Student_Code)=b.Applicant_type order by b.Roll_Number ", HttpContext.Current.Session["year"], condition);
            }
            else
            {
                insertstatement = string.Format(@"select student_Code, (a.name + ' ' + a.Father_Name + ' ' + a.SurName)name,
(b.Class_name + '/' + Division)Standard,b.Roll_Number,a.Gr_Number,Convert(varchar,b.admissiondate,103)Birth_date
,AdmissionStd
from tblstudentmaster a,tbladmissionfeemaster b where b.Acadmic_Year={0} and isnull(iscancelled,0)!=1 {1}  and convert(varchar,a.Student_Code)=b.Applicant_type  order by b.Roll_Number", HttpContext.Current.Session["year"], condition);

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
                    business.Date = ((Convert.ToString(dt["Birth_date"])) == "1900-01-01" ? "" : (Convert.ToString(dt["Birth_date"])) == "01/01/1900" ? "" : (Convert.ToString(dt["Birth_date"])));
                    business.admissionstd = Convert.ToString(dt["AdmissionStd"]);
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
    public static string InsertupdateMarkDetails(List<AdmissionData> studentList)
    {
        try
        {
            if (studentList == null || studentList.Count == 0)
                return "No Data Found";
            DataTable dt = new DataTable();
            dt.Columns.Add("StudentCode");dt.Columns.Add("AdmissionDate");dt.Columns.Add("AdmissionStd");
            foreach (var item in studentList)
            {
                string date = null;
                DateTime d;
                if (DateTime.TryParseExact( item.AdmissionDate,  "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out d))
                {
                    date = d.ToString("yyyy-MM-dd");
                }
                dt.Rows.Add(item.StudentCode,date,item.AdmissionStd);
            }
            using (SqlConnection con = new OperationClass().GetConnection())
            {
                new SqlCommand(@"Create Table #TempAdmission (StudentCode varchar(250),AdmissionDate date NULL,AdmissionStd varchar(100))", con).ExecuteNonQuery();
                using (SqlBulkCopy bulk = new SqlBulkCopy(con))
                {
                    bulk.DestinationTableName = "#TempAdmission";
                    bulk.WriteToServer(dt);
                }
                new SqlCommand(@"update AF set AF.admissiondate = T.AdmissionDate, AF.AdmissionStd = T.AdmissionStd from tbladmissionfeemaster AF inner join #TempAdmission T on AF.applicant_type = T.StudentCode
                                 update SM set SM.admissiondate = T.AdmissionDate from tblstudentmaster SM inner join #TempAdmission T on SM.student_code = T.StudentCode", con).ExecuteNonQuery();
            }
            return "1";
        }
        catch (Exception ex)
        {
            return ex.Message;
        }
    }   
    public class AdmissionData
    {
        public string AdmissionDate { get; set; }

        public string AdmissionStd { get; set; }

        public string RollNo { get; set; }

        public string StudentCode { get; set; }
    }
}