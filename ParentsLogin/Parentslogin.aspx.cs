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
using iTextSharp.text;
using iTextSharp.text.pdf;
using iTextSharp.text.html;
using iTextSharp.text.html.simpleparser;
using System.Net.NetworkInformation;

public partial class ParentsLogin_Parentslogin : System.Web.UI.Page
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
        if (!Page.IsPostBack)
        {
            HttpContext.Current.Session["Website"] = null;
            MeriJanu();
            OperationClass moti = new OperationClass();
            bool isProcedure = true;
            Hashtable hs = new Hashtable();
            hs.Add("@flag", "ContactUS");
            hs.Add("@academicYear", 0);
            DataTable dt = moti.SPFetchDatatable("isp_getPreLoginScreensData", hs, isProcedure);
            HttpContext.Current.Session["Website"] = dt.Rows[0]["School_Link"];


            Hashtable hs1 = new Hashtable();
            hs1.Add("@Acadmic_Year", HttpContext.Current.Session["Year"]);
            hs1.Add("@studentCode", HttpContext.Current.Session["StudentCode"]);
            DataTable dt1 = moti.SPFetchDatatable("isp_studentProfileInformationDetails", hs1, isProcedure);
            HttpContext.Current.Session["StudentPhoto"] = dt1.Rows[0]["photo"];
        }
    }
    public string MeriJanu()
    {

        //bool result = false;
        string result = "0";
        try
        {
            Ping p = new Ping();

            // Create a kaho of 32 bytes of data to be transmitted.
            string kaho = "aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa";
            byte[] chale_kay = Encoding.ASCII.GetBytes(kaho);

            // Wait 10 seconds for a reply.
            int timeout = 10000;

            // Set Hai_chalte for transmission:
            // The data can go through 64 gateways or routers
            // before it is destroyed, and the data packet
            // cannot be fragmented.
            PingOptions Hai_chalte = new PingOptions(64, true);

            // Send the request.
            PingReply motireply = p.Send("www.google.com", timeout, chale_kay, Hai_chalte);

            if (motireply.Status == IPStatus.Success)
            {
                Console.WriteLine("Address: {0}", motireply.Address.ToString());
                Console.WriteLine("RoundTrip time: {0}", motireply.RoundtripTime);
                Console.WriteLine("Time to live: {0}", motireply.Options.Ttl);
                Console.WriteLine("Don't fragment: {0}", motireply.Options.DontFragment);
                Console.WriteLine("Buffer size: {0}", motireply.Buffer.Length);
                result = "1";//True condtion
            }
            else
            {
                Console.WriteLine(motireply.Status);
                result = "0";//false               
            }

        }
        catch
        {
            result = "0";
        }
        HttpContext.Current.Session["AA"] = result;
        return result;
    }
    [WebMethod]
    public static List<BusinessEntities> GetFinalAcadmicYear(string Acadmic)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass babu = new OperationClass();
        try
        {
            HttpCookie moti = HttpContext.Current.Request.Cookies["myCookie"];
            string motiName = moti["Studentname"].ToString();
            string AC = moti["AC"].ToString();

            string moticode = moti["StudentCode"].ToString();
            string moticlass = moti["class"].ToString();
            string motibatch = moti["batch"].ToString();
            string Year = moti["Year"].ToString();
            string Sname = moti["Sname"].ToString();
            string trust = moti["trust"].ToString();

            //Yes userId is found. Mission accomplished.                        
            babu.ExecuteScalar4Command(string.Format(@"update tbladmissionfeemaster set isselected=0 where applicant_type='{0}' ", Convert.ToString(moticode)));
            babu.ExecuteScalar4Command(string.Format(@"update tbladmissionfeemaster set isselected=1 where Acadmic_Year={0} and applicant_type='{1}'", Year, Convert.ToString(moticode)));
            if (Acadmic != "")
            {
                DataTable dtmoti = babu.GetTable4Command(string.Format(@"select distinct acadmicyear from tbladmissionfeemaster left outer join tblcompanymaster on Acadmic_Year=companycode where companycode={0} ", Convert.ToInt32(Acadmic)));
                HttpCookie motiCookie = new HttpCookie("myCookie");
                HttpContext.Current.Session.Remove("Year");
                HttpContext.Current.Session.Remove("acadmicyear");
                HttpContext.Current.Session["Year"] = Convert.ToString(Acadmic);
                HttpContext.Current.Session["acadmicyear"] = Convert.ToString(dtmoti.Rows[0]["acadmicyear"]);
                //  myCookie.Expires = DateTime.Now.AddHours(-1);
                motiCookie.Values.Add("Studentname", motiName);
                motiCookie.Values.Add("AC", HttpContext.Current.Session["acadmicyear"].ToString());
                motiCookie.Values.Add("studentcode", moticode);
                motiCookie.Values.Add("class", moticlass);
                motiCookie.Values.Add("batch", motibatch);
                motiCookie.Values.Add("Year", HttpContext.Current.Session["Year"].ToString());
                motiCookie.Values.Add("Sname", Sname);
                motiCookie.Values.Add("trust", trust);
                //myCookie.Expires.AddDays(1);
                motiCookie.Expires.AddMinutes(1);
                HttpContext.Current.Response.Cookies.Add(motiCookie);
            }

            //string selectstatment = string.Format(@"select companycode,acadmicyear,Isselected from tblcompanymaster --where companycode={0}", Convert.ToInt32(HttpContext.Current.Session["Year"]));
            string selectstatment = string.Format(@"select top 1 Acadmic_Year as 'companycode' ,acadmicyear,a.Isselected from tbladmissionfeemaster  as a
left outer join tblcompanymaster as b on Acadmic_Year=companycode where applicant_type='{1}' and isnull(acadmicyear,0)!='0'
order by acadmicyear desc", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToString(moticode));
            DataTable dtbabu = babu.GetTable4Command(selectstatment);
            if (dtbabu.Rows.Count > 0)
            {
                foreach (DataRow rows in dtbabu.Rows)
                {
                    BusinessEntities business = new BusinessEntities();
                    business.ID = Convert.ToInt32(rows["companycode"]);
                    business.Acadmicyear = Convert.ToString(rows["acadmicyear"]);
                    business.Isselected = Convert.ToBoolean(rows["Isselected"]);
                    ilist.Add(business);
                }

            }
        }
        catch (Exception ex)
        {
        }
        return ilist;
    }

    [WebMethod]
    public static object GetInOutTime(string studId)
    {
        string intime = "--:-- --";
        string outtime = "--:-- --";
        OperationClass op = new OperationClass();
        try
        {
            DataTable dt = op.GetTable4Command(string.Format(@" select top 1 intime, outtime from tblstudentattendencedetails where studentcode = '" + studId + @"' and convert(date, attendencedate) = convert(date, getdate()) order by id desc"));
            if (dt != null && dt.Rows.Count > 0)
            {
                DataRow row = dt.Rows[0];
                if (row["InTime"] != DBNull.Value)
                {
                    intime = Convert.ToDateTime(row["InTime"]).ToString("hh:mm tt");
                }
                if (row["outtime"] != DBNull.Value)
                {
                    outtime = Convert.ToDateTime(row["outtime"]).ToString("hh:mm tt");
                }
                else
                {
                    intime = "--:-- --";
                    outtime = "--:-- --";
                }
            }
        }
        catch (Exception)
        {
            intime = "Error";
            outtime = "Error";
        }
        return new { InTime = intime, OutTime = outtime };
    }

    [WebMethod]
    public static object GetFeedetails(string studId, string Year)
    {
        string PendingFees = "0";
        string Total_paid = "0";
        string AcademicFees = "0";
        try
        {
            OperationClass op = new OperationClass();

            bool isProcedure = true;
            Hashtable hs = new Hashtable();
            hs.Add("@studentCode", studId);
            hs.Add("@academicYearId", Convert.ToInt32(Year));
            DataTable dt = op.SPFetchDatatable("isp_getStudentFeesDetails", hs, isProcedure);
            if (dt != null && dt.Rows.Count > 0)
            {
                DataRow row = dt.Rows[0];
                if (row["PendingFees"] != DBNull.Value)
                    PendingFees = Convert.ToDecimal(row["PendingFees"]).ToString("N0");

                if (row["Total_paid"] != DBNull.Value)
                    Total_paid = Convert.ToDecimal(row["Total_paid"]).ToString("N0");

                if (row["Yearly_Fees"] != DBNull.Value)
                    AcademicFees = Convert.ToDecimal(row["Yearly_Fees"]).ToString("N0");
            }
        }
        catch (Exception)
        {
            PendingFees = "Error";
            Total_paid = "Error";
            AcademicFees = "Error";
        }

        return new
        {
            PendingFees = PendingFees,
            PaidFees = Total_paid,
            AcademicFees = AcademicFees
        };
    }

    [WebMethod]
    public static object GetMonthlyAttendance()
    {
        OperationClass op = new OperationClass();
        List<object> monthlyData = new List<object>();
        string studentCode = HttpContext.Current.Session["StudentCode"].ToString();
        string year = HttpContext.Current.Session["Year"].ToString();

        // Fetch months dynamically from GetMonth table
        DataTable dtMonths = op.GetTable4Command("SELECT * FROM GetMonth ORDER BY MonthID");

        foreach (DataRow row in dtMonths.Rows)
        {
            int monthID = Convert.ToInt32(row["MonthID"]);
            string monthName = row["Month"].ToString(); // can also use MonthName if preferred
            Hashtable hs = new Hashtable();
            hs.Add("@studentCode", studentCode);
            hs.Add("@academicYearId", Convert.ToInt32(year));
            hs.Add("@attendanceMonth", monthName);

            DataTable dt = op.SPFetchDatatable("isp_StudentAttendanceDetails", hs, true);

            int present = 0;
            int absent = 0;
            int total = 0;
            decimal pct = 0;

            decimal absentPct = 0;

            if (dt != null && dt.Rows.Count > 0)
            {
                present = dt.AsEnumerable().Count(r => r.Field<string>("Present") != "A" && r.Field<string>("Present") != "S");
                absent = dt.AsEnumerable().Count(r => r.Field<string>("Present") == "A");
                total = dt.AsEnumerable().Count(r => r.Field<string>("Present") != "S");
                pct = total > 0 ? Math.Round((decimal)present * 100 / total, 1) : 0;
                absentPct = total > 0 ? Math.Round((decimal)absent * 100 / total, 1) : 0;
            }

            // Include Absent explicitly in response
            monthlyData.Add(new
            {
                MonthID = monthID,
                MonthName = monthName,
                Total = total,
                Present = present,
                Absent = absent,
                Percentage = pct,
                AbsentPercentage = absentPct
            });
        }

        return monthlyData;
    }


    [WebMethod]
    public static object GetIDCardDetails()
    {
        try
        {
            OperationClass oc = new OperationClass();
            string studentCode = Convert.ToString(HttpContext.Current.Session["StudentCode"]);
            string year = Convert.ToString(HttpContext.Current.Session["Year"]);

            Hashtable hs1 = new Hashtable();
            hs1.Add("@Acadmic_Year", year);
            hs1.Add("@studentCode", studentCode);

            DataTable dt = oc.SPFetchDatatable("isp_studentProfileInformationDetails", hs1, true);

            if (dt != null && dt.Rows.Count > 0)
            {
                DataRow r = dt.Rows[0];
                
                string name = dt.Columns.Contains("full_name") ? Convert.ToString(r["full_name"]) : "";
                
                string std = dt.Columns.Contains("Class_Name") ? Convert.ToString(r["Class_Name"]) : "";
                string div = dt.Columns.Contains("Division") ? Convert.ToString(r["Division"]) : "";
                string rollNo = dt.Columns.Contains("Roll_Number") ? Convert.ToString(r["Roll_Number"]) : "0";
                
                string section = string.IsNullOrEmpty(div) ? std : std + "/" + div;

                string photoPath = dt.Columns.Contains("photo") ? Convert.ToString(r["photo"]) : "";
                if (string.IsNullOrEmpty(photoPath))
                {
                    photoPath = "../Images/Student/NoPhoto.jpg";
                }
                
                string exactAcademicYear = dt.Columns.Contains("academic_year") ? Convert.ToString(r["academic_year"]) : year;
                
                string resAddress = dt.Columns.Contains("Res_Address") ? Convert.ToString(r["Res_Address"]).ToUpper() : "";

                // Fetch Dynamic School Data
                DataTable orgDt = oc.GetTable4Command("select top 1 isnull(OrgName, 'SCHOOL NAME MISSING') as OrgName from tblorgmaster");
                string schoolName = "EDUSOFTERP DEMO SCHOOL";
                if (orgDt != null && orgDt.Rows.Count > 0)
                {
                    schoolName = Convert.ToString(orgDt.Rows[0]["OrgName"]);
                }

                return new
                {
                    Name = name,
                    Photo = photoPath,
                    StudentCode = studentCode,
                    RollNo = rollNo,
                    Section = section,
                    Standard = std,
                    AcademicYear = exactAcademicYear,
                    SchoolName = schoolName,
                    SchoolAddress = resAddress
                };
            }


        }
        catch (Exception ex) { return new { Error = ex.Message }; }
        return null;
    }
}