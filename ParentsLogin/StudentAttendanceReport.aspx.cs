using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;
using System.Globalization;
using System.Text;
using System.IO;

public partial class Reports_StudentAttendanceReport : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        //if (Session["StudentCode"] == null)
        //{
        //    Response.Redirect("~/frmlogin.aspx", false);
        //    return;
        //}
        //if (Session["Acadmicyear"] == null)
        //{
        //    Response.Redirect("~/frmlogin.aspx", false);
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
    public static List<BusinessEntities> GetStudentDetails2()
    {
        OperationClass operation = new OperationClass();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        try
        {
            string studentCode = HttpContext.Current.Session["StudentCode"].ToString();
            string year = HttpContext.Current.Session["Year"].ToString();

            string[] months = { "June", "July", "August", "September", "October", "November", "December", "January", "February", "March", "April", "May" };
            int[] monthIds = { 6, 7, 8, 9, 10, 11, 12, 1, 2, 3, 4, 5 };

            for (int i = 0; i < months.Length; i++)
            {
                string monthName = months[i];
                int monthId = monthIds[i];

                Hashtable hs = new Hashtable();
                hs.Add("@studentCode", studentCode);
                hs.Add("@academicYearId", Convert.ToInt32(year));
                hs.Add("@attendanceMonth", monthName);

                DataTable dt = operation.SPFetchDatatable("isp_StudentAttendanceDetails", hs, true);

                int present = 0;
                int absent = 0;
                int total = 0;
                decimal avg = 0;

                if (dt != null && dt.Rows.Count > 0)
                {
                    present = dt.AsEnumerable().Count(r => (r["Present"] == DBNull.Value ? "" : r["Present"].ToString().Trim().ToUpper()) != "A" && (r["Present"] == DBNull.Value ? "" : r["Present"].ToString().Trim().ToUpper()) != "S");
                    absent = dt.AsEnumerable().Count(r => (r["Present"] == DBNull.Value ? "" : r["Present"].ToString().Trim().ToUpper()) == "A");
                    total = dt.AsEnumerable().Count(r => (r["Present"] == DBNull.Value ? "" : r["Present"].ToString().Trim().ToUpper()) != "S");
                    avg = total > 0 ? Math.Round((decimal)present * 100 / total, 0) : 0;
                }

                BusinessEntities bus = new BusinessEntities();
                bus.totalcardAmount = monthId;
                bus.institute = monthName;
                bus.GrandUniform = total;
                bus.SingleMonthFee = present;
                bus.GrandBook = absent;
                bus.ComputerMonth = avg;
                ilist.Add(bus);
            }
        }
        catch (Exception e)
        {
            return null;
        }
        return ilist;
    }

    private static string GetMonthName(int monthId)
    {
        string[] months = { "January", "February", "March", "April", "May", "June", "July", "August", "September", "October", "November", "December" };
        if (monthId >= 1 && monthId <= 12) return months[monthId - 1];
        return "";
    }

    [WebMethod]
    public static List<BusinessEntities> GetStudentattendenceDetails2(string val)
    {
        OperationClass operation = new OperationClass();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        try
        {
            string studentCode = HttpContext.Current.Session["StudentCode"].ToString().Trim();
            string year = HttpContext.Current.Session["Year"].ToString().Trim();
            string monthName = GetMonthName(Convert.ToInt32(val));

            Hashtable hs = new Hashtable();
            hs.Add("@studentCode", studentCode);
            hs.Add("@academicYearId", Convert.ToInt32(year));
            hs.Add("@attendanceMonth", monthName);

            DataTable dt = operation.SPFetchDatatable("isp_StudentAttendanceDetails", hs, true);

            if (dt != null && dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    string status = row["Present"] == DBNull.Value ? "" : row["Present"].ToString().Trim().ToUpper();
                    if (status != "S") // Exclude Sundays if consistent with dashboard
                    {
                        BusinessEntities bus = new BusinessEntities();
                        bus.state = row["Date"].ToString(); // SP already returns 'dd/MM/yyyy'
                        bus.AM = status == "A" ? "Absent" : "Present";
                        ilist.Add(bus);
                    }
                }
            }
        }
        catch (Exception e) { }
        return ilist;
    }

    [WebMethod]
    public static List<BusinessEntities> GetStudentpresentattendenceDetails2(string val)
    {
        OperationClass operation = new OperationClass();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        try
        {
            string studentCode = HttpContext.Current.Session["StudentCode"].ToString().Trim();
            string year = HttpContext.Current.Session["Year"].ToString().Trim();
            string monthName = GetMonthName(Convert.ToInt32(val));

            Hashtable hs = new Hashtable();
            hs.Add("@studentCode", studentCode);
            hs.Add("@academicYearId", Convert.ToInt32(year));
            hs.Add("@attendanceMonth", monthName);

            DataTable dt = operation.SPFetchDatatable("isp_StudentAttendanceDetails", hs, true);

            if (dt != null && dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    string status = row["Present"] == DBNull.Value ? "" : row["Present"].ToString().Trim().ToUpper();
                    if (status != "A" && status != "S") // Present logic: Not Absent and Not Sunday
                    {
                        BusinessEntities bus = new BusinessEntities();
                        bus.state = row["Date"].ToString();
                        bus.AM = "Present"; // Method already filters for present logic
                        ilist.Add(bus);
                    }
                }
            }
        }
        catch (Exception e) { }
        return ilist;
    }

    [WebMethod]
    public static List<BusinessEntities> GetStudentabsentattendenceDetails2(string val)
    {
        OperationClass operation = new OperationClass();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        try
        {
            string studentCode = HttpContext.Current.Session["StudentCode"].ToString().Trim();
            string year = HttpContext.Current.Session["Year"].ToString().Trim();
            string monthName = GetMonthName(Convert.ToInt32(val));

            Hashtable hs = new Hashtable();
            hs.Add("@studentCode", studentCode);
            hs.Add("@academicYearId", Convert.ToInt32(year));
            hs.Add("@attendanceMonth", monthName);

            DataTable dt = operation.SPFetchDatatable("isp_StudentAttendanceDetails", hs, true);

            if (dt != null && dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    string status = row["Present"] == DBNull.Value ? "" : row["Present"].ToString().Trim().ToUpper();
                    if (status == "A") // Absent logic
                    {
                        BusinessEntities bus = new BusinessEntities();
                        bus.state = row["Date"].ToString();
                        bus.AM = "Absent"; // Method filters for absent logic
                        ilist.Add(bus);
                    }
                }
            }
        }
        catch (Exception e) { }
        return ilist;
    }
    [WebMethod]
    public static List<BusinessEntities> GetStudentDetails(string studentCode, string startdate, string enddate)
    {
        OperationClass operation = new OperationClass();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        try
        {
            string condition = "", orderClause = "", condition1 = "", condtnstdcode = "", con="";
            DateTime datestart = new DateTime();
            DateTime dateend = new DateTime();

            string batchcode = operation.ExecuteScalar4Command(string.Format(@"select distinct(Batch_Code) from tblstudentattendencedetails where StudentCode={0} and Acadmic_year={1}", studentCode, HttpContext.Current.Session["Year"]));
            string Class = operation.ExecuteScalar4Command(string.Format(@"select distinct(Class_Name) from tblstudentattendencedetails where StudentCode={0} and Acadmic_year={1}", studentCode, HttpContext.Current.Session["Year"]));
            string Division = operation.ExecuteScalar4Command(string.Format(@"select distinct(Division) from tblstudentattendencedetails where StudentCode={0} and Acadmic_year={1}", studentCode, HttpContext.Current.Session["Year"]));
            string date = startdate + " - " + enddate;
            HttpContext.Current.Session["date"] = date;
            if (studentCode != "")
            {
                if (studentCode.ToLower() != "yyy")
                {
                    condition = condition + " and  rtrim(ltrim(lower(applicant_type))) ='" + studentCode.ToLower().Trim() + "'";
                }
                orderClause = "  order by a.batch_id asc";

            }
            if (batchcode != "")
            {
                if (batchcode.ToLower() != "yyy")
                {
                    condition = condition + " and convert(varchar,a.batch_code) in (select BatchCode from tblbatchmaster where rtrim(ltrim(lower(BatchCode)))='" + batchcode.ToLower().Trim() + "' and Acadmic_Year=" + Convert.ToInt32(HttpContext.Current.Session["Year"]) + ")";
                }
                orderClause = " order by convert(varchar,a.Admission_Date,103) asc";
            }
            if (Class != "" && Class != "0" && Class != "Select")
            {
                condition += " and a.class_name='" + Class + "'";
            }

            if (Division != "" && Division != "0" && Division != "null" && Division != "Select")
            {
                condition += " and lower(a.division)='" + Division + "'";
            }
            if (startdate != "" && enddate == "")
            {

                datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                startdate = datestart.ToString("MM/dd/yyyy");

                condition = condition + " and  DATEDIFF(d,convert(varchar,a.AttendenceDate,101),'" + startdate + "')=0";

                orderClause = " order by a.created_on asc";
            }
            if (startdate != "" && enddate != "")
            {

                datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                startdate = datestart.ToString("MM/dd/yyyy");

                dateend = DateTime.ParseExact(enddate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                enddate = dateend.ToString("MM/dd/yyyy");
                condition = condition + " and  DATEDIFF(d,convert(varchar,a.AttendenceDate,101),'" + startdate + "')<=0 and DATEDIFF(d,convert(varchar,a.AttendenceDate,101),'" + enddate + "')>=0";

                orderClause = " order by a.created_on asc";
            }
            DataTable dtdate = operation.GetTable4Command(
            string.Format(@"select distinct right('000' +convert(varchar(2), day(AttendenceDate)),2) as 'AttendenceDate'
from tblstudentAttendencedetails a,tblstudentmaster b where  a.studentcode = b.student_code and a.acadmic_year={0} {5} ", Convert.ToInt32(HttpContext.Current.Session["Year"]), condition1, condition, orderClause, batchcode, condtnstdcode));

            DataTable dtadmission = operation.GetTable4Command(
                    string.Format(@"select distinct isnull(a.Roll_Number,0) Roll_Number,convert(varchar,Student_Code) as studentcode,
isnull(Self_Moblie_Number,0) 'Self_Mobile',isnull(Mother_Mobile_Number,0) 'Mother_Mobile',isnull(Father_Mobile_number,0) 'Father_Mobile',
Name +' '+Father_Name+' '+ Surname as 'Name',upper('YYY') batchcode,batch_for BatchFor,upper(division) div,
Ltrim(Rtrim(present)) present,day(a.AttendenceDate) as 'days',Month(a.AttendenceDate) as 'MM',
upper (LEFT(DATENAME(MONTH,[AttendenceDate]),3) ) + '-' + CAST(YEAR(AttendenceDate) AS VARCHAR(4)) MONTH,day_status
from tblstudentAttendencedetails a,tblstudentmaster b,tblbatchmaster c 
where a.acadmic_year=c.acadmic_year and  a.studentcode = b.student_code and batch_for=class_name and a.acadmic_year={0} ", Convert.ToInt32(HttpContext.Current.Session["Year"]), condition1, condition, orderClause));

            DataTable dtmain = new DataTable();
            if (dtadmission.Rows.Count > 0)
            {
                dtmain.Columns.AddRange(new DataColumn[]
                {
                     new DataColumn("RN"),
                     new DataColumn("Name"),
                 });
                if (dtdate.Rows.Count > 0)
                {
                    var i = 0;
                    foreach (DataRow rr2 in dtdate.Rows)
                    {
                        dtmain.Columns.AddRange(new DataColumn[] { new DataColumn(dtdate.Rows[i]["AttendenceDate"].ToString()) });
                        i++;
                    }
                    dtmain.Columns.AddRange(new DataColumn[]
                {
                     new DataColumn("Present"),
                     new DataColumn("Working"),
                     new DataColumn("%(Atnd)"),
                });
                }
                var pre = "";
                DataView dvfilter = new DataView(dtadmission);
                DataTable dt = dvfilter.ToTable(true, "studentcode");
                foreach (DataRow rows in dt.Rows)
                {

                    foreach (DataRow rr2 in dtdate.Rows)
                    {

                        float TP = 0; float TW = 0;
                        var z = 2;

                        DataView dvstudentwise = new DataView(dtadmission, "studentcode=" + Convert.ToString(rows["studentcode"]) + " ", "days", DataViewRowState.OriginalRows);
                        DataRow row = dtmain.NewRow();
                        foreach (DataRow rr in dvstudentwise.ToTable().Rows)
                        {
                            Hashtable BatchDetails = new Hashtable();

                            BatchDetails.Add("div", rr["div"]);
                            BatchDetails.Add("BatchFor", rr["BatchFor"]);
                            BatchDetails.Add("MONTH", rr["MONTH"]);
                            HttpContext.Current.Session["BatchFor"] = BatchDetails;

                            row[0] = rr["Roll_Number"];
                            row[1] = rr["Name"];
                            if (dtdate.Rows.Count > 0)
                            {
                                row[z] = rr["present"];
                                if (row[z].ToString() == "P" || row[z].ToString() == "p")
                                {
                                    TP = TP + 1;
                                    TW = TW + 1;
                                }
                                else if (row[z].ToString() != "H" && row[z].ToString() != "U")
                                {
                                    TW = TW + 1;
                                }
                                z++;
                            }
                            row[z + 0] = TP;
                            row[z + 1] = TW;
                            row[z + 2] = Math.Round((TP / TW) * 100);
                        }
                        if (pre != row[1])
                        {
                            dtmain.Rows.Add(row);
                            pre = row[1].ToString();
                        }
                    }

                }

                if (dtadmission.Rows.Count > 0)
                {
                    int cnt = 0;
                    foreach (DataRow row in dtadmission.Rows)
                    {
                        BusinessEntities bussiness = new BusinessEntities();
                        bussiness.StudentCode = Convert.ToString(row["studentcode"]);
                        bussiness.Name = Convert.ToString(row["Name"]).ToUpper();
                        bussiness.FatherMobile = Convert.ToString(row["Father_Mobile"]);
                        bussiness.SelfMobile = Convert.ToString(row["Self_Mobile"]);
                        bussiness.Present = Convert.ToString(row["present"]);
                        bussiness.Date = Convert.ToString(row["days"]) + "/" + Convert.ToString(row["mm"]);
                        ilist.Add(bussiness);
                    }
                }

                HttpContext.Current.Session["dt"] = dtmain;
            }
        }
        catch (Exception ex)
        {
            return null;
        }
        return ilist;
    }
    [WebMethod]
    public static void ViewFile()
    {
        OperationClass operation = new OperationClass();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        try
        {
            DataTable dtadmission = (DataTable)(HttpContext.Current.Session["dt"]);
            //if (dtadmission.Rows.Count > 0)
                operation.createhtml(dtadmission, "AttendanceRegister", "Attendance Register", 0);
            //operation.creatExcel(dtadmission, "AttendanceRegister", "Attendance Register", 0);
        }
        catch (Exception)
        {
            throw;
        }        
    }
    [WebMethod]
    public static List<BusinessEntities> GetDate(string startdate, string enddate, string studentCode)
    {
        OperationClass operation = new OperationClass();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        try
        {
            string batchcode = operation.ExecuteScalar4Command(string.Format(@"select distinct(Batch_Code) from tblstudentattendencedetails where StudentCode={0} and Acadmic_year={1}", studentCode, HttpContext.Current.Session["Year"]));
            string Class = operation.ExecuteScalar4Command(string.Format(@"select distinct(Class_Name) from tblstudentattendencedetails where StudentCode={0} and Acadmic_year={1}", studentCode, HttpContext.Current.Session["Year"]));
            string Division = operation.ExecuteScalar4Command(string.Format(@"select distinct(Division) from tblstudentattendencedetails where StudentCode={0} and Acadmic_year={1}", studentCode, HttpContext.Current.Session["Year"]));
            string condition = "", orderClause = "", condition1 = "", condtnstdcode = "", con = "";
            DateTime datestart = new DateTime();
            DateTime dateend = new DateTime();
            if (studentCode != "YYY" && studentCode != "yyy")
            {
                condtnstdcode = " and Student_Code='" + studentCode + "'";
            }
            if (batchcode != "" && batchcode.ToUpper() != "YYY")
            {
                condition1 = " and  rtrim(ltrim(lower(batchcode)))='" + batchcode.ToLower().Trim() + "'";
            }
            if (Division != "0" && Division.ToLower() != "select")
            {
                con = " and division='"+Division.Trim()+"'";
            }
            if (Class != "0" && Class.ToLower() != "select" && Class !="Select")
            {
                con = " and class_name='" + Class.Trim() + "'";
            }
            if (startdate != "" && enddate == "")
            {

                datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                startdate = datestart.ToString("MM/dd/yyyy");

                condition = condition + " and  DATEDIFF(d,convert(varchar,a.AttendenceDate,101),'" + startdate + "')=0";

                // orderClause = " order by a.created_on asc";
            }
            if (startdate != "" && enddate != "")
            {

                datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                startdate = datestart.ToString("MM/dd/yyyy");


                dateend = DateTime.ParseExact(enddate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                enddate = dateend.ToString("MM/dd/yyyy");

                condition = condition + "and  DATEDIFF(d,convert(varchar,a.AttendenceDate,101),'" + startdate + "')<=0 and DATEDIFF(d,convert(varchar,a.AttendenceDate,101),'" + enddate + "')>=0";

                //orderClause = " order by a.created_on asc";
            }
            DataTable dtadmission = operation.GetTable4Command(
                     string.Format(@"select distinct day(a.AttendenceDate) as 'days',Month(a.AttendenceDate) as 'MM',day_status
from tblstudentAttendencedetails a,tblstudentmaster b where  a.studentcode = b.student_code and a.batch_code in(select distinct batchcode from tblbatchmaster where  acadmic_year={0} {1} ) and a.acadmic_year={0} {5} {2} {3}", Convert.ToInt32(HttpContext.Current.Session["Year"]), condition1, condition, orderClause, batchcode, condtnstdcode, Class, con));
            if (dtadmission.Rows.Count > 0)
            {
                // createhtml(dtadmission);
                // operation.createhtml(dtadmission, "AttendenceRegister", "Attendence Register");
                //HttpContext.Current.Session["dtdatedetails"] = dtadmission;
                foreach (DataRow row in dtadmission.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();

                    bussiness.Date = Convert.ToString(row["days"]) + "/" + Convert.ToString(row["mm"]);
                    bussiness.Day = Convert.ToInt32(row["days"]);
                    int DyStatus = Convert.ToInt32(row["day_status"]);
                    if (DyStatus == 1)
                    {
                        bussiness.DayStatus = "W";
                    }
                    else if (DyStatus == 2)
                    {
                        bussiness.DayStatus = "H";
                    }
                    else
                    {
                        bussiness.DayStatus = "U";
                    }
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
    public static List<BusinessEntities> GetStudents(string startdate, string enddate, string studentCode)
    {
        OperationClass operation = new OperationClass();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        try
        {
            string batchcode = operation.ExecuteScalar4Command(string.Format(@"select distinct(Batch_Code) from tblstudentattendencedetails where StudentCode={0} and Acadmic_year={1}", studentCode, HttpContext.Current.Session["Year"]));
            string Class = operation.ExecuteScalar4Command(string.Format(@"select distinct(Class_Name) from tblstudentattendencedetails where StudentCode={0} and Acadmic_year={1}", studentCode, HttpContext.Current.Session["Year"]));
            string Division = operation.ExecuteScalar4Command(string.Format(@"select distinct(Division) from tblstudentattendencedetails where StudentCode={0} and Acadmic_year={1}", studentCode, HttpContext.Current.Session["Year"]));
            string condition = "", orderClause = "", condition1 = "", condtnstdcode = "",con="";
            DateTime datestart = new DateTime();
            DateTime dateend = new DateTime();
            if (studentCode != "YYY" && studentCode != "yyy")
            {
                condtnstdcode = " and Student_Code='" + studentCode + "'";
            }
            if (Division != "" && Division.ToLower() != "select" && Division.ToLower() != "Select")
            {
                con = " and a.division='"+Division.Trim()+"'";
            }
            if (Class != "" && Class.ToLower() != "select" && Class.ToLower() != "Select")
            {
                con = " and a.class_name='" + Class.Trim() + "'";
            }
            if (batchcode != "" && batchcode != "YYY" && batchcode != "YYY")
            {
                condition1 = "  rtrim(ltrim(lower(batch_code)))='" + batchcode.ToLower().Trim() + "'";
            }
            if (startdate != "" && enddate == "")
            {
                datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                startdate = datestart.ToString("MM/dd/yyyy");
                condition = condition + " and  DATEDIFF(d,convert(varchar,a.AttendenceDate,101),'" + startdate + "')=0";
                // orderClause = " order by a.created_on asc";
            }
            if (startdate != "" && enddate != "")
            {
                datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                startdate = datestart.ToString("MM/dd/yyyy");
                dateend = DateTime.ParseExact(enddate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                enddate = dateend.ToString("MM/dd/yyyy");
                condition = condition + " and  DATEDIFF(d,convert(varchar,a.AttendenceDate,101),'" + startdate + "')<=0 and DATEDIFF(d,convert(varchar,a.AttendenceDate,101),'" + enddate + "')>=0";

                //orderClause = " order by a.created_on asc";
            }
            DataTable dtadmission = operation.GetTable4Command(
                     string.Format(@"select distinct isnull(a.Roll_Number,0) Roll_Number,
convert(varchar,Student_Code) as code,
Name +' '+
Father_Name+' '+ Surname as 'Name',
upper('{4}') batchcode,
b.GR_Number
from tblstudentAttendencedetails a,tblstudentmaster b where  a.studentcode = b.student_code and a.batch_code in(select distinct batchcode from tblbatchmaster where  acadmic_year={0} and {1}  ) and a.acadmic_year={0} {5} {2} {3} {6}", Convert.ToInt32(HttpContext.Current.Session["Year"]), condition1, condition, orderClause, batchcode, condtnstdcode, con));
            if (dtadmission.Rows.Count > 0)
            {
                foreach (DataRow row in dtadmission.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();
                    bussiness.RollNumber = Convert.ToInt32(row["Roll_Number"]);
                    bussiness.StudentCode = Convert.ToString(row["code"]);
                    bussiness.Name = Convert.ToString(row["Name"]).ToUpper();
                    bussiness.BatchCode = Convert.ToString(row["batchcode"]);
                    bussiness.GRNumber = Convert.ToString(row["GR_Number"]);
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
    public static string addTOSession(string data)
    {
        string returnStr = "a";
        try
        {
            string data1 = data.Replace(" ", ",");
            // data1 = data1.Replace(",,", ",");
            //string[] array=data.Split();
            if (data1.Trim() == "")
            {
                returnStr = "100";
            }
            else
                HttpContext.Current.Session["phonedata"] = data1;
        }
        catch (Exception ex)
        { }
        return returnStr;
    }

    [WebMethod]
    public static string addTOSessionMobile(string data)
    {
        string returnStr = "a";
        try
        {
            string data1 = data.Replace(" ", ",");
            // data1 = data1.Replace(",,", ",");
            //string[] array=data.Split();
            if (data1.Trim() == "")
            {
                returnStr = "100";
            }
            else
                HttpContext.Current.Session["phonedata"] = data1;
        }
        catch (Exception ex)
        { }
        return returnStr;
    }
}
