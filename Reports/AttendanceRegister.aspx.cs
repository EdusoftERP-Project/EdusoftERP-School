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
public partial class Reports_AttendanceRegister : System.Web.UI.Page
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
    public static List<BusinessEntities> Getteacher(string division, string standard)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            string selectstatment = string.Format(@"select AssigneTeacher from tblclassmaster where acadmic_year={0} and
          class_name='{1}' and division='{2}'", Convert.ToInt32(HttpContext.Current.Session["Year"]), standard, division);

            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                {
                    BusinessEntities business = new BusinessEntities();

                    business.strClass = Convert.ToString(rows["AssigneTeacher"]).ToUpper();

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
    public static List<BusinessEntities> GetPreviousDate(string batch_id, int semester, string Class)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();

        //string batch_id = ""; int semester = 0; string Class = "";
        BusinessEntities bussinesss = new BusinessEntities();
        try
        {
            //DateTime datestart = new DateTime();
            //datestart = DateTime.ParseExact(TodaysDate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
            //TodaysDate = datestart.ToString("MM/dd/yyyy");


            string updatedDate = string.Format("select convert (varchar,(select max(AttendenceDate)  from tblstudentAttendencedetails where acadmic_year={0} and batch_code='{1}' and class_name='{3}' and semester={2}),103) AttendenceDate", Convert.ToInt32(HttpContext.Current.Session["Year"]), batch_id, semester, Class.Trim());
            //DateTime.Parse(selectstatment).ToString("MM/dd/yyyy");

            //string selectstatment1 = string.Format(@"select max(AttendenceDate) from tblstudentAttendance  where acadmic_year=16", TodaysDate);

            DataTable dt = opration.GetTable4Command(updatedDate);
            HttpContext.Current.Session["previousDate"] = dt;
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow rows in dt.Rows)
                    bussinesss.Date = Convert.ToString(rows["AttendenceDate"]);
                ilist.Add(bussinesss);

            }
            else
            {
                bussinesss.Date = "0";
            }

        }
        catch (Exception ex)
        {
        }
        return ilist;
    }


    [WebMethod]
    public static List<BusinessEntities> GetStudentDetails(string studentCode, string batchcode, string startdate, string enddate, string Class, string Division)
    {
        OperationClass operation = new OperationClass();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        try
        {
            string condition = "", orderClause = "", condition1 = "", condtnstdcode = "", con="";
            DateTime datestart = new DateTime();
            DateTime dateend = new DateTime();
            string date = startdate + " - " + enddate;
            HttpContext.Current.Session["date"] = date;
            if (studentCode != "")
            {
                if (studentCode.ToLower() != "yyy")
                {
                    condition = condition + " and  rtrim(ltrim(lower(studentcode))) ='" + studentCode.ToLower().Trim() + "'";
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
from tblstudentAttendencedetails a,tblstudentmaster b where  a.studentcode = b.student_code and a.acadmic_year={0} {5} {2} ", Convert.ToInt32(HttpContext.Current.Session["Year"]), condition1, condition, orderClause, batchcode, condtnstdcode));

            DataTable dtadmission = operation.GetTable4Command(
                    string.Format(@"select distinct isnull(a.Roll_Number,0) Roll_Number,convert(varchar,Student_Code) as studentcode,
isnull(Self_Moblie_Number,0) 'Self_Mobile',isnull(Mother_Mobile_Number,0) 'Mother_Mobile',isnull(Father_Mobile_number,0) 'Father_Mobile',
Name +' '+Father_Name+' '+ Surname as 'Name',upper('YYY') batchcode,batch_for BatchFor,upper(division) div,
Ltrim(Rtrim(present)) present,day(a.AttendenceDate) as 'days',Month(a.AttendenceDate) as 'MM',
upper (LEFT(DATENAME(MONTH,[AttendenceDate]),3) ) + '-' + CAST(YEAR(AttendenceDate) AS VARCHAR(4)) MONTH,day_status
from tblstudentAttendencedetails a,tblstudentmaster b,tblbatchmaster c 
where a.acadmic_year=c.acadmic_year and  a.studentcode = b.student_code and batch_for=class_name and a.acadmic_year={0} {2} ", Convert.ToInt32(HttpContext.Current.Session["Year"]), condition1, condition, orderClause));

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
    public static List<BusinessEntities> GetDate(string batchcode, string startdate, string enddate, string studentCode, string Class, string Division)
    {
        OperationClass operation = new OperationClass();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        try
        {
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
    public static List<BusinessEntities> GetStudents(string batchcode, string startdate, string enddate, string studentCode,string Class,string Division)
    {
        OperationClass operation = new OperationClass();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        try
        {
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
                // createhtml(dtadmission);
                // operation.createhtml(dtadmission, "AttendenceRegister", "Attendence Register");
                //HttpContext.Current.Session["dtGetStudent"] = dtadmission;
                foreach (DataRow row in dtadmission.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();

                    bussiness.RollNumber = Convert.ToInt32(row["Roll_Number"]);
                    bussiness.StudentCode = Convert.ToString(row["code"]);
                    bussiness.Name = Convert.ToString(row["Name"]).ToUpper();
                    bussiness.BatchCode = Convert.ToString(row["BatchCode"]);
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
