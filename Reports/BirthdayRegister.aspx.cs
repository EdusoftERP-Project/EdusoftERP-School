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
using System.Text.RegularExpressions;
using System.Data.SqlClient;
using System.Threading.Tasks;
using System.Net;
using System.Web.Configuration;

public partial class Reports_BirthdayRegister : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {        

        if (Request.QueryString["Name"] == "Birthday")
            NormalExcelFileBirthday("0");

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
    public static List<BusinessEntities> GetBirthdaytoday(List<string> ilist)
    {
        OperationClass operation = new OperationClass();
        List<BusinessEntities> ilistNew = new List<BusinessEntities>();
        DataTable dts = new DataTable();
        try
        {
            string condition = "", sqlattendance = "";
            ilist[5] = ilist[5] == "0" ? "" : ilist[5].ToUpper() == "NULL" ? "" : ilist[5] == null ? "" : ilist[5];//BOOKFEE
            ilist[0] = ilist[0] == "0" ? "" : ilist[0].ToUpper() == "NULL" ? "" : ilist[0] == null ? "" : ilist[0];//BOOKFEE

            if (ilist[6] == "1")
            {
                DateTime datestart = new DateTime();
                DateTime dateend = new DateTime();
                HttpContext.Current.Session["date"] = ilist[2] + " - " + ilist[3];
                if (ilist[4] != "" && ilist[4] != "0")

                    condition += "and class_name='" + ilist[4] + "'";

                if (ilist[5] != "" && ilist[5].ToLower() != "select")

                    condition += " and lower(division)='" + ilist[5] + "'";

                if (ilist[7] != "" && ilist[7].ToUpper() != "YYY" && ilist[7].ToUpper() != "NULL" && ilist[7].ToLower() != "select")

                    condition += " and batch_code='" + ilist[7] + "'";

                if (ilist[2] != "" && ilist[3] == "")
                {
                    datestart = DateTime.ParseExact(ilist[2], "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                    ilist[2] = datestart.ToString("MM/dd/yyyy");
                }
                if (ilist[3] != "" && ilist[2] == "")
                {
                    datestart = DateTime.ParseExact(ilist[3], "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                    ilist[3] = datestart.ToString("MM/dd/yyyy");
                }
                if (ilist[2] != "" && ilist[3] != "")
                {
                    datestart = DateTime.ParseExact(ilist[2], "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                    ilist[2] = datestart.ToString("MM/dd/yyyy");
                    dateend = DateTime.ParseExact(ilist[3], "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                    ilist[3] = dateend.ToString("MM/dd/yyyy");
                }
            
                sqlattendance = string.Format(@"SELECT ROW_NUMBER() over( order by batchcode) as Sr, code,[Roll No],gr_number, Name,class_Name,batchcode,division,convert(varchar(10),birth_Date, 103) 'Birth Date',Standard, ContactNo
FROM (SELECT CASE WHEN CAST(convert(varchar(10),DATEADD(YEAR,DATEDIFF(YEAR, birth_date,'{1}'), birth_date), 111) AS DATETIME) < 
CAST(convert(varchar(10),'{1}', 111) AS DATETIME) THEN DATEADD(YEAR,DATEDIFF(YEAR, birth_date, '{1}') + 1, birth_date) ELSE 
DATEADD(YEAR,DATEDIFF(YEAR, birth_date,'{1}'),birth_date) END AS UpComingBirthDay, birth_date,convert(varchar,a.Student_Code) as code,
a.Roll_Number as 'Roll No',b.gr_number,a.name+' '+a.father_name+' '+a.surname as Name,b.acadmic_year,b.batch_code,c.class_id,c.class_Name,
d.batchcode,b.division ,roman_keyword+'/'+b.division as Standard, CONVERT(varchar,a.Self_Moblie_Number) as ContactNo 
FROM tblstudentmaster a,tbladmissionfeemaster b,tblclassmaster c,tblbatchmaster d where  CONVERT(varchar,Student_Code)=Applicant_type and b.applicant_type!='new' and
b.Batch_Code=d.BatchCode and b.Class_name=d.Batch_for and b.Division=c.division and c.BatchCode=d.BatchCode and c.Class_Name=d.Batch_for
and b.Acadmic_Year=d.Acadmic_Year and c.Acadmic_year=d.Acadmic_Year and isnull(b.iscancelled,0)=0) AS [table] WHERE DATEDIFF(d,convert(varchar,birth_date,101),'{1}')<=0 and 
DATEDIFF(d,convert(varchar,birth_date,101), '{2}')>=0 and acadmic_year={3} {4} order by birth_date",
                                              ilist[0], ilist[2], ilist[3], Convert.ToInt32(HttpContext.Current.Session["Year"]), condition);

            }
            else if (ilist[6] == "2")
            {
                if (ilist[4] != "" && ilist[4] != "0")
                    condition += "and b.class_name='" + ilist[4] + "'";

                if (ilist[5] != "" && ilist[5] != "0" && ilist[5] != "null" && ilist[5] != "Select")
                    condition += " and lower(b.division)='" + ilist[5] + "'";

                if (ilist[7] != "" && ilist[7].ToUpper() != "YYY" && ilist[7].ToUpper() != "NULL" && ilist[7] != "Select")
                    condition += " and b.batch_code='" + ilist[7] + "'";

                if (ilist[8] != "" && ilist[8] != "0" && ilist[8] != "null")
                    condition += " and day(birth_date)='" + ilist[8] + "'";

                if (ilist[9] != "" && ilist[9] != "0" && ilist[9] != "null")
                    condition += " and year(birth_date)='" + ilist[9] + "'";

                string abc = "", pqr="" ;

                abc = DateTime.Now.ToString("M/d/yyyy"); ;
                string[] dp = abc.Split('/');


                sqlattendance = string.Format(@"select ROW_NUMBER() over( order by d.batchcode) as Sr, convert(varchar,a.Student_Code) as code,a.Roll_Number as [Roll No],
a.gr_number,a.name+' '+a.father_name+' '+a.surname as Name,d.batch_for,c.class_Name,d.batchcode,roman_keyword+'/'+b.division as Standard,
b.division,convert(varchar(10),birth_Date, 103) 'Birth Date', CONVERT(varchar,a.Self_Moblie_Number) as ContactNo
FROM tblstudentmaster a,tbladmissionfeemaster b,tblclassmaster c,tblbatchmaster d where lower(b.applicant_type)!= 'new' and a.student_code=b.applicant_type and 
b.Acadmic_Year=c.Acadmic_Year and b.class_name=d.batch_for and b.class_name=c.class_name and isnull(b.iscancelled,0)=0 and
c.Acadmic_year=d.Acadmic_Year and b.Division=c.division
and month(birth_date)={4} and  day(birth_date)={5} and b.acadmic_year={1} {2} order by birth_Date",
ilist[1], Convert.ToInt32(HttpContext.Current.Session["Year"]), condition, ilist[0], dp[0], dp[1]);
            }
            DataTable dtadmission = operation.GetTable4Command(sqlattendance);
            HttpContext.Current.Session["dtStudentBirthday"] = dtadmission;
            if (dtadmission.Rows.Count > 0)
            {
                //   dts=da
                foreach (DataRow row in dtadmission.Rows)
                {
                    HttpContext.Current.Session["dt"] = dtadmission.DefaultView.ToTable(true, "Sr", "Name", "Roll No", "Standard", "Birth Date", "ContactNo");



                    BusinessEntities bussiness = new BusinessEntities();
                    bussiness.StudentCode = Convert.ToString(row["code"]);
                    bussiness.RollNumber = Convert.ToInt32(row["Roll No"]);
                    bussiness.Name = Convert.ToString(row["Name"]).ToUpper();
                    bussiness.Division = Convert.ToString(row["division"]).ToUpper();
                    bussiness.BatchFor = Convert.ToString(row["batchcode"]).ToUpper();
                    bussiness.ClassFor = Convert.ToString(row["class_Name"]).ToUpper();
                    bussiness.strClass = Convert.ToString(row["Standard"]).ToUpper();
                    bussiness.GRNumber = Convert.ToString(row["gr_Number"]);
                    bussiness.BirthDate = Convert.ToString(row["Birth Date"]);
                    bussiness.AC = Convert.ToString(row["ContactNo"]);
                    string sqlsmsquery = string.Format(@"select isnull(Self_Moblie_Number,'0') 'Self_Moblie_Number',isnull(Father_Mobile_number,'0') 'Father_Mobile_number',
isnull(Mother_Mobile_Number,'0') 'Mother_Mobile_Number',isnull(Father_Email_Address,'') Father_Email_Address,isnull(Mother_Email_Address,'')Mother_Email_Address
from tblstudentmaster where Convert(varchar,student_code)='{0}'", Convert.ToString(row["code"]));
                    DataTable dt1 = operation.GetTable4Command(sqlsmsquery);
                    if (dt1.Rows.Count > 0)
                    {
                        string sm = "", fm = "", mm = "";
                        if (dt1.Rows[0]["Father_Email_Address"] != null || dt1.Rows[0]["Father_Email_Address"] != "0")
                            if (Convert.ToString(dt1.Rows[0]["Father_Email_Address"]).Length > 5)
                                fm = Convert.ToString(dt1.Rows[0]["Father_Email_Address"]);
                        if (dt1.Rows[0]["Mother_Email_Address"] != null || dt1.Rows[0]["Mother_Email_Address"] != "0")
                            if (Convert.ToString(dt1.Rows[0]["Mother_Email_Address"]).Length > 5)
                                mm = Convert.ToString(dt1.Rows[0]["Mother_Email_Address"]);
                        string sph = "", fph = "", mph = "";
                        if (dt1.Rows[0]["Self_Moblie_Number"] != null || dt1.Rows[0]["Self_Moblie_Number"] != "0")
                            if (Convert.ToString(dt1.Rows[0]["Self_Moblie_Number"]).Length > 9)
                                sph = Convert.ToString(dt1.Rows[0]["Self_Moblie_Number"]);
                        if (dt1.Rows[0]["Father_Mobile_number"] != null || dt1.Rows[0]["Father_Mobile_number"] != "0")
                            if (Convert.ToString(dt1.Rows[0]["Father_Mobile_number"]).Length > 9)
                                fph = Convert.ToString(dt1.Rows[0]["Father_Mobile_number"]);
                        if (dt1.Rows[0]["Mother_Mobile_Number"] != null || dt1.Rows[0]["Mother_Mobile_Number"] != "0")
                            if (Convert.ToString(dt1.Rows[0]["Mother_Mobile_Number"]).Length > 9)
                                mph = Convert.ToString(dt1.Rows[0]["Mother_Mobile_Number"]);
                        bussiness.FatherMobile = (sph + " " + fph + " " + mph).Trim();
                    }
                    else
                    {
                        //bussiness.SelfMail = "";
                        bussiness.FatherMobile = "";
                    }
                    ilistNew.Add(bussiness);
                }
            }
        }
        catch (Exception y)
        {
            return null;
        }
        return ilistNew;
    }



    [WebMethod]
    public static List<BusinessEntities> GetBirthday(List<string> ilist)
    {
        OperationClass operation = new OperationClass();
        List<BusinessEntities> ilistNew = new List<BusinessEntities>();
        DataTable dts = new DataTable();
        try
        {
            string condition = "", sqlattendance = "";
            ilist[5] = ilist[5] == "0" ? "" : ilist[5].ToUpper() == "NULL" ? "" : ilist[5] == null ? "" : ilist[5];//BOOKFEE
            ilist[0] = ilist[0] == "0" ? "" : ilist[0].ToUpper() == "NULL" ? "" : ilist[0] == null ? "" : ilist[0];//BOOKFEE
            List<BusinessEntities> sectionBatchList = OperationClass.CheckSectionBatchmaster(Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(HttpContext.Current.Session["UserID"]));
            List<string> batchCodes = sectionBatchList.Select(x => x.BatchCode).Where(code1 => !string.IsNullOrWhiteSpace(code1)).ToList();
            string BatchCodeList = "'" + string.Join("','", batchCodes) + "'";
            if (ilist[6] == "1")
            {
                DateTime datestart = new DateTime();
                DateTime dateend = new DateTime();
                HttpContext.Current.Session["date"] = ilist[2] + " - " + ilist[3];
                if (ilist[4] != "" && ilist[4] != "0")

                    condition += "and class_name='" + ilist[4] + "'";

                if (ilist[5] != "" && ilist[5].ToLower() != "select")

                    condition += " and lower(division)='" + ilist[5] + "'";

                if (ilist[7] != "" && ilist[7].ToUpper() != "YYY" && ilist[7].ToUpper() != "NULL" && ilist[7].ToLower() != "select")

                    condition += " and batch_code='" + ilist[7] + "'";

                if (ilist[2] != "" && ilist[3] == "")
                {
                    datestart = DateTime.ParseExact(ilist[2], "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                    ilist[2] = datestart.ToString("MM/dd/yyyy");
                }
                if (ilist[3] != "" && ilist[2] == "")
                {
                    datestart = DateTime.ParseExact(ilist[3], "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                    ilist[3] = datestart.ToString("MM/dd/yyyy");
                }
                if (ilist[2] != "" && ilist[3] != "")
                {
                    datestart = DateTime.ParseExact(ilist[2], "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                    ilist[2] = datestart.ToString("MM/dd/yyyy");
                    dateend = DateTime.ParseExact(ilist[3], "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                    ilist[3] = dateend.ToString("MM/dd/yyyy");
                }
//                sqlattendance = string.Format(@"SELECT ROW_NUMBER() over( order by batchcode) as Sr, code,[Roll No],gr_number, Name,class_Name,batchcode,division,convert(varchar(10),birth_Date, 103) 'Birth Date',STD, ContactNo
//FROM (SELECT CASE WHEN CAST(convert(varchar(10),DATEADD(YEAR,DATEDIFF(YEAR, birth_date,'{1}'), birth_date), 111) AS DATETIME) < 
//CAST(convert(varchar(10),'{1}', 111) AS DATETIME) THEN DATEADD(YEAR,DATEDIFF(YEAR, birth_date, '{1}') + 1, birth_date) ELSE 
//DATEADD(YEAR,DATEDIFF(YEAR, birth_date,'{1}'),birth_date) END AS UpComingBirthDay, birth_date,convert(varchar,a.Student_Code) as code,
//a.Roll_Number as 'Roll No',b.gr_number,a.SurName+' '+a.Name+' '+a.Father_Name as Name,b.acadmic_year,b.batch_code,c.class_id,c.class_Name,
//d.batchcode,b.division ,roman_keyword+'/'+b.division as STD, CONVERT(varchar,a.Self_Moblie_Number) as ContactNo FROM tblstudentmaster a,tbladmissionfeemaster b,tblclassmaster c,tblbatchmaster d where  CONVERT(varchar,Student_Code)=Applicant_type and b.applicant_type!='new' and
//b.Batch_Code=d.BatchCode and b.Class_name=d.Batch_for and b.Division=c.division and c.BatchCode=d.BatchCode and c.Class_Name=d.Batch_for
//and b.Acadmic_Year=d.Acadmic_Year and c.Acadmic_year=d.Acadmic_Year)
// AS [table] WHERE CAST(convert(varchar(10),UpComingBirthDay, 111) AS DATETIME) BETWEEN CAST(convert(varchar(10),'{1}', 111) AS DATETIME) 
//AND '{2}' and acadmic_year={3} {4}
//order by batchcode,class_Name,[Roll No],sr asc", ilist[0], ilist[2], ilist[3], Convert.ToInt32(HttpContext.Current.Session["Year"]), condition);

                sqlattendance = string.Format(@"SELECT ROW_NUMBER() over( order by batchcode) as Sr, code,[Roll No],gr_number, Name,class_Name,batchcode,division,convert(varchar(10),birth_Date, 103) 'Birth Date',Standard, ContactNo
FROM (SELECT CASE WHEN CAST(convert(varchar(10),DATEADD(YEAR,DATEDIFF(YEAR, birth_date,'{1}'), birth_date), 111) AS DATETIME) < 
CAST(convert(varchar(10),'{1}', 111) AS DATETIME) THEN DATEADD(YEAR,DATEDIFF(YEAR, birth_date, '{1}') + 1, birth_date) ELSE 
DATEADD(YEAR,DATEDIFF(YEAR, birth_date,'{1}'),birth_date) END AS UpComingBirthDay, birth_date,convert(varchar,a.Student_Code) as code,
a.Roll_Number as 'Roll No',b.gr_number,a.name+' '+a.father_name+' '+a.surname as Name,b.acadmic_year,b.batch_code,c.class_id,c.class_Name,
d.batchcode,b.division ,roman_keyword+'/'+b.division as Standard, CONVERT(varchar,a.Self_Moblie_Number) as ContactNo 
FROM tblstudentmaster a,tbladmissionfeemaster b,tblclassmaster c,tblbatchmaster d where  CONVERT(varchar,Student_Code)=Applicant_type and b.applicant_type!='new' and
b.Batch_Code=d.BatchCode and b.Class_name=d.Batch_for and b.Division=c.division and c.BatchCode=d.BatchCode and c.Class_Name=d.Batch_for
and b.Acadmic_Year=d.Acadmic_Year and c.Acadmic_year=d.Acadmic_Year and isnull(b.iscancelled,0)=0) AS [table] WHERE DATEDIFF(d,convert(varchar,birth_date,101),'{1}')<=0 and 
DATEDIFF(d,convert(varchar,birth_date,101), '{2}')>=0 and acadmic_year={3} and b.batch_code in ({5}) {4} order by birth_date", 
                                              ilist[0], ilist[2], ilist[3], 
                                              Convert.ToInt32(HttpContext.Current.Session["Year"]), condition, BatchCodeList);

            }
            else if (ilist[6] == "2")
            {
                if (ilist[4] != "" && ilist[4] != "0")
                    condition += "and b.class_name='" + ilist[4] + "'";

                if (ilist[5] != "" && ilist[5] != "0" && ilist[5] != "null" && ilist[5] != "Select" && ilist[5].ToLower() != "select")
                    condition += " and lower(b.division)='" + ilist[5] + "'";

                if (ilist[7] != "" && ilist[7].ToUpper() != "YYY" && ilist[7].ToUpper() != "NULL" && ilist[7] != "Select" && ilist[7].ToLower() != "select")
                    condition += " and b.batch_code='" + ilist[7] + "'";

                if (ilist[8] != "" && ilist[8] != "0" && ilist[8] != "null")
                    condition += " and day(birth_date)='" + ilist[8] + "'";

                if (ilist[9] != "" && ilist[9] != "0" && ilist[9] != "null")
                    condition += " and year(birth_date)='" + ilist[9] + "'";

                sqlattendance = string.Format(@"select ROW_NUMBER() over( order by d.batchcode) as Sr, convert(varchar,a.Student_Code) as code,a.Roll_Number as [Roll No],
a.gr_number,a.name+' '+a.father_name+' '+a.surname as Name,d.batch_for,c.class_Name,d.batchcode,roman_keyword+'/'+b.division as Standard,
b.division,convert(varchar(10),birth_Date, 103) 'Birth Date', CONVERT(varchar,a.Self_Moblie_Number) as ContactNo
FROM tblstudentmaster a,tbladmissionfeemaster b,tblclassmaster c,tblbatchmaster d where lower(b.applicant_type)!= 'new' and a.student_code=b.applicant_type and 
b.Acadmic_Year=c.Acadmic_Year and b.class_name=d.batch_for and b.class_name=c.class_name and isnull(b.iscancelled,0)=0 and
c.Acadmic_year=d.Acadmic_Year and b.Division=c.division
and month(birth_date)={0} and b.acadmic_year={1} and b.batch_code in ({4}) {2} order by birth_Date",
ilist[1], Convert.ToInt32(HttpContext.Current.Session["Year"]), condition, ilist[0],BatchCodeList);
            }
            DataTable dtadmission = operation.GetTable4Command(sqlattendance);
            HttpContext.Current.Session["dtStudentBirthday"] = dtadmission;
            if (dtadmission.Rows.Count > 0)
            {
                //   dts=da
                foreach (DataRow row in dtadmission.Rows)
                {
                    HttpContext.Current.Session["dt"] = dtadmission.DefaultView.ToTable(true, "Sr", "Name", "Standard", "Roll No", "Birth Date", "ContactNo");



                    BusinessEntities bussiness = new BusinessEntities();
                    bussiness.StudentCode = Convert.ToString(row["code"]);
                    bussiness.RollNumber = Convert.ToInt32(row["Roll No"]);
                    bussiness.Name = Convert.ToString(row["Name"]).ToUpper();
                    bussiness.Division = Convert.ToString(row["division"]).ToUpper();
                    bussiness.BatchFor = Convert.ToString(row["batchcode"]).ToUpper();
                    bussiness.ClassFor = Convert.ToString(row["class_Name"]).ToUpper();
                    bussiness.strClass = Convert.ToString(row["Standard"]).ToUpper();
                    bussiness.GRNumber = Convert.ToString(row["gr_Number"]);
                    bussiness.BirthDate = Convert.ToString(row["Birth Date"]);
                    bussiness.AC = Convert.ToString(row["ContactNo"]);
                    string sqlsmsquery = string.Format(@"select isnull(Self_Moblie_Number,'0') 'Self_Moblie_Number',isnull(Father_Mobile_number,'0') 'Father_Mobile_number',
isnull(Mother_Mobile_Number,'0') 'Mother_Mobile_Number',isnull(Father_Email_Address,'') Father_Email_Address,isnull(Mother_Email_Address,'')Mother_Email_Address
from tblstudentmaster where Convert(varchar,student_code)='{0}'", Convert.ToString(row["code"]));
                    DataTable dt1 = operation.GetTable4Command(sqlsmsquery);
                    if (dt1.Rows.Count > 0)
                    {
                        string sm = "", fm = "", mm = "";
                        if (dt1.Rows[0]["Father_Email_Address"] != null || dt1.Rows[0]["Father_Email_Address"] != "0")
                            if (Convert.ToString(dt1.Rows[0]["Father_Email_Address"]).Length > 5)
                                fm = Convert.ToString(dt1.Rows[0]["Father_Email_Address"]);
                        if (dt1.Rows[0]["Mother_Email_Address"] != null || dt1.Rows[0]["Mother_Email_Address"] != "0")
                            if (Convert.ToString(dt1.Rows[0]["Mother_Email_Address"]).Length > 5)
                                mm = Convert.ToString(dt1.Rows[0]["Mother_Email_Address"]);
                        string sph = "", fph = "", mph = "";
                        if (dt1.Rows[0]["Self_Moblie_Number"] != null || dt1.Rows[0]["Self_Moblie_Number"] != "0")
                            if (Convert.ToString(dt1.Rows[0]["Self_Moblie_Number"]).Length > 9)
                                sph = Convert.ToString(dt1.Rows[0]["Self_Moblie_Number"]);
                        if (dt1.Rows[0]["Father_Mobile_number"] != null || dt1.Rows[0]["Father_Mobile_number"] != "0")
                            if (Convert.ToString(dt1.Rows[0]["Father_Mobile_number"]).Length > 9)
                                fph = Convert.ToString(dt1.Rows[0]["Father_Mobile_number"]);
                        if (dt1.Rows[0]["Mother_Mobile_Number"] != null || dt1.Rows[0]["Mother_Mobile_Number"] != "0")
                            if (Convert.ToString(dt1.Rows[0]["Mother_Mobile_Number"]).Length > 9)
                                mph = Convert.ToString(dt1.Rows[0]["Mother_Mobile_Number"]);
                        bussiness.FatherMobile = (sph + " " + fph + " " + mph).Trim();
                    }
                    else
                    {
                        //bussiness.SelfMail = "";
                        bussiness.FatherMobile = "";
                    }
                    ilistNew.Add(bussiness);
                }
            }
        }
        catch (Exception y)
        {
            return null;
        }
        return ilistNew;
    }

    [WebMethod]
    public static string ViewFile(List<string> ilist)
    {
        Reports_BirthdayRegister pr = new Reports_BirthdayRegister();
        OperationClass operation = new OperationClass();

        List<BusinessEntities> ilistNew = new List<BusinessEntities>();
        try
        {
            DataTable dtadmission = (DataTable)HttpContext.Current.Session["dt"];
            pr.createhtml1(dtadmission, "birthdayRegister", " Student's Birthday Report", 0);
        }
        catch (Exception)
        {
            return null;
        }
        return "success";
    }

    [WebMethod]
    public static string DownLoadFile(List<string> ilist)
    {
        OperationClass operation = new OperationClass();
        List<BusinessEntities> ilistNew = new List<BusinessEntities>();
        try
        {
            string condition = "", sqlattendance = "";
            if (ilist[4] != "" && ilist[4] != "0")
                condition += "and b.class_name='" + ilist[4] + "'";
            if (ilist[5] != "" && ilist[5] != "0" && ilist[5] != "null" && ilist[5] != "Select")
                condition += " and lower(b.division)='" + ilist[5] + "'";
            if (ilist[6] == "1")
            {
                if (ilist[4] != "" && ilist[4] != "0")
                    condition += "and b.class_name='" + ilist[4] + "'";
                if (ilist[5] != "" && ilist[5] != "0" && ilist[5] != "null" && ilist[5] != "Select")
                    condition += " and lower(b.division)='" + ilist[5] + "'";

                DateTime datestart = new DateTime();
                DateTime dateend = new DateTime();
                if (ilist[2] != "" && ilist[3] == "")
                {
                    datestart = DateTime.ParseExact(ilist[2], "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                    ilist[2] = datestart.ToString("MM/dd/yyyy");
                }
                if (ilist[3] != "" && ilist[2] == "")
                {
                    datestart = DateTime.ParseExact(ilist[3], "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                    ilist[3] = datestart.ToString("MM/dd/yyyy");
                }
                if (ilist[2] != "" && ilist[3] != "")
                {
                    datestart = DateTime.ParseExact(ilist[2], "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                    ilist[2] = datestart.ToString("MM/dd/yyyy");
                    dateend = DateTime.ParseExact(ilist[3], "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                    ilist[3] = dateend.ToString("MM/dd/yyyy");
                }
                sqlattendance = string.Format(@"SELECT distinct code, RN,gr_number, Names,class_Name,batchcode,division,convert(varchar(10),birth_Date, 103) birth_date
FROM (SELECT CASE WHEN CAST(convert(varchar(10),DATEADD(YEAR,DATEDIFF(YEAR, birth_date,'{1}'), birth_date), 111) 
AS DATETIME) < CAST(convert(varchar(10),'{1}', 111) AS DATETIME) THEN
DATEADD(YEAR,DATEDIFF(YEAR, birth_date, '{1}') + 1, birth_date) ELSE DATEADD(YEAR,DATEDIFF(YEAR, birth_date,'{1}'),
birth_date) END AS UpComingBirthDay, birth_date,convert(varchar,a.Student_Code) as code,a.Roll_Number as RN,b.gr_number,
a.SurName+' '+a.Name+' '+a.Father_Name as Names,b.acadmic_year,b.batch_code,c.class_id,c.class_Name,d.batchcode,b.division
 FROM tblstudentmaster a,tbladmissionfeemaster b,tblclassmaster c,tblbatchmaster d where b.applicant_type!= 'new' and
a.student_code=b.applicant_type and b.batch_code=c.batchcode and b.class_name=d.batch_for and b.class_name=c.class_name and c.batchcode=d.batchcode)
 AS [table] WHERE CAST(convert(varchar(10),UpComingBirthDay, 111) AS DATETIME) 
BETWEEN CAST(convert(varchar(10),'{1}', 111) AS DATETIME) AND '{2}' and acadmic_year={3} and batch_code='{0}' {4}
", ilist[7], ilist[2], ilist[3], Convert.ToInt32(HttpContext.Current.Session["Year"]), condition);
            }
            else if (ilist[6] == "2")
            {
                if (ilist[4] != "" && ilist[4] != "0")
                    condition += "and b.class_name='" + ilist[4] + "'";
                if (ilist[5] != "" && ilist[5] != "0" && ilist[5] != "null" && ilist[5] != "Select")
                    condition += " and lower(b.division)='" + ilist[5] + "'";

                sqlattendance = string.Format(@"select distinct convert(varchar,a.Student_Code) as code,a.Roll_Number as RN,
a.gr_number,a.SurName+' '+a.Name+' '+a.Father_Name as Names,d.batch_for,c.class_Name,b.division,convert(varchar(10),birth_Date, 103) birth_date
 FROM tblstudentmaster a,tbladmissionfeemaster b,tblclassmaster c,tblbatchmaster d where b.applicant_type!= 'new' and
a.student_code=b.applicant_type and b.batch_code=c.batchcode and b.batch_code=d.batchcode and d.batch_for=c.class_name and
b.class_name=c.class_name and c.batchcode=d.batchcode
and month(birth_date)={0} and b.acadmic_year={1} and b.batch_code='{3}' {2}",
ilist[1], Convert.ToInt32(HttpContext.Current.Session["Year"]), condition, ilist[7]);
            }
            DataTable dtadmission = operation.GetTable4Command(sqlattendance);

            if (dtadmission.Rows.Count > 0)
                HttpContext.Current.Session["dt"] = null;
                HttpContext.Current.Session["dt"] = dtadmission;
        }
        catch (Exception)
        {
            return null;
        }
        return "success";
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


    public void createhtml1(DataTable dt, string FileName, string HearderName, Int32 MinusColumn)
    {
        try
        {
            OperationClass operation = new OperationClass();
            decimal amount = 0;
            decimal total = 0;
            StringBuilder sb = new StringBuilder();
            string date = (string)HttpContext.Current.Session["date"];
            sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            sb.Append("<font style='font-size:11.0pt; font-family:Calibri;'>");
            sb.Append("<BR><BR><BR>");
            Int32 columncount = dt.Columns.Count - MinusColumn;
            sb.Append("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:11.0pt; font-family:Calibri; background:white; margin:0px auto;'> <TR>");
            if (dt.Rows.Count <= 65536)
            {
                sb.Append("<TD colspan='" + dt.Columns.Count + "'>");

                string SchoolName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");
                string Address = operation.ExecuteScalar4Command("select upper(Address) from tblcompanymaster where Isselected=1");

                sb.Append("<div align='center' style='width:900px; font-size:21px; font-weight:bold; font-family:algerian;'>" + SchoolName + "</div>");
                sb.Append("<div align='center' style='width:900px; font-size:15px; font-weight:bold; font-family:calibri;'>" + Address + "</div>");
                sb.Append("<div align='center' style='width:900px;font-weight:bold; font-family:calibri;'><font size='3px'>" + HearderName + " :- " + DateTime.Today.ToString("dd/MM/yyyy") + "</font></div>");

                sb.Append("</td></TR><TR>");
                sb.Append("<td style=' width:5%' class='rightborder' align='center'><b>Sr No.</b></td>");
                sb.Append("<td style=' width:10%' class='rightborder' align='center'><b>Student Name</b></td>");
                sb.Append("<td style=' width:5%' class='rightborder'  align='center'><b>Standard/Div</b></td>");
                sb.Append("<td style=' width:20%' class='rightborder' align='center'><b>Roll No</b></td>");
                sb.Append("<td style=' width:10%'  class='rightborder' align='center'><b>Date of Birth</b></td>");
                sb.Append("<td style=' width:5%' class='rightborder'  align='center'><b>Contact No</b></td>");
               
                sb.Append("</TR>");
                //for (Int32 z = 0; z < columncount; z++)
                //{

                //    sb.Append("<Td align='center' style='font-weight:bold;'>");
                //    sb.Append("<B>");

                //    sb.Append(dt.Columns[z].ColumnName);
                //    sb.Append("</B>");
                //    sb.Append("</Td>");
                //}
                
                // Get DataTable Column's Row 
                int count = 1;
                //foreach (DataRow row in dt.Rows)
                //{
                //    //Write in new row 
                    sb.Append("<TR>");
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {

                        sb.Append("<td style=' width:10%;text-align:center;' class='righttopborder'>" + Convert.ToString(dt.Rows[i]["Sr"]).ToUpper() + "</td>");
                        sb.Append("<td style=' width:20%;text-align:left;' class='righttopborder'>" + Convert.ToString(dt.Rows[i]["Name"]).ToUpper() + "</td>");
                        sb.Append("<td style=' width:10%;text-align:center;' class='righttopborder'>" + Convert.ToString(dt.Rows[i]["Standard"]).ToUpper() + "</td>");
                        sb.Append("<td style=' width:10%;text-align:center;' class='righttopborder'>" + Convert.ToString(dt.Rows[i]["Roll No"]).ToUpper() + "</td>");
                        sb.Append("<td style=' width:10%;text-align:center;' class='righttopborder'>" + Convert.ToString(dt.Rows[i]["Birth Date"]).ToUpper() + "</td>");
                        sb.Append("<td style=' width:10%;text-align:center;' class='righttopborder'>" + Convert.ToString(dt.Rows[i]["ContactNo"]).ToUpper() + "</td>");
                        


                    //    sb.Append("<Td align='left'>");
                    //    if (i == 0)
                    //    {
                    //        sb.Append(count++);
                    //    }
                    //    else
                    //    {
                    //        sb.Append(row[i].ToString() == "" ? "-" : row[i].ToString());
                    //    }
                    //    sb.Append("</Td>");

                    //    //if (i == 8 && FileName != "birthdayRegister")
                    //    //{
                    //    //    amount += Convert.ToDecimal(row[8]);
                    //    //}
                    //}
                    sb.Append("</TR>");
                }
            }

            total = amount;
            if (FileName != "birthdayRegister")
            {
                sb.Append("<tr>");
                sb.Append("<td colspan='8' align='center'>Total</td>");
                sb.Append("<td>" + total + "</td><td></td></tr>");
            }
            sb.Append("</Table>");
            sb.Append("</font>");

            if (!Directory.Exists(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"])))
                Directory.CreateDirectory(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]));

            FileInfo ff = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]) + "/" + FileName + ".xls");
            FileInfo ff1 = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/") + FileName + ".html");
            if (ff.Exists)
                ff.Delete();
            if (ff1.Exists)
                ff1.Delete();

            //StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]) + "/" + FileName + ".xls", false);
            StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + FileName + ".html", false);
            StreamWriter sw1 = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]) + "/" + FileName + ".html", false);
            sw.WriteLine(sb);
            sw.Close();

            sw1.WriteLine(sb);
            sw1.Close();
            sb = null;
        }
        catch (Exception m)
        {

        }
    }


    private void NormalExcelFileBirthday(string MinusColumn)
    {
        try
        {
            string moti = "Student's Birthday Report";
            DataTable dt = (DataTable)HttpContext.Current.Session["dt"];
            string date = (string)HttpContext.Current.Session["date"];
            if (dt.Rows.Count > 0)
            {
                HttpContext context = HttpContext.Current;
                context.Response.Clear();
                context.Response.ClearContent();
                context.Response.ClearHeaders();
                context.Response.Buffer = true;
                context.Response.ContentType = "application/vnd.ms-excel";
                context.Response.Write("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
                context.Response.AddHeader("content-disposition", "attachment;filename=StudentsBirthdayReport_" + DateTime.Now + ".xls");
                context.Response.ContentEncoding = Encoding.UTF8;
                context.Response.Charset = "";
                context.Response.Write("<font style='font-size:10.0pt; font-family:Calibri;'>");
                context.Response.Write("<BR><BR><BR>");
                OperationClass operation = new OperationClass();
                string Address = operation.ExecuteScalar4Command("select upper(Address) from tblcompanymaster where Isselected=1");
                string Acadmicyear = operation.ExecuteScalar4Command("select (acadmicyear) from tblcompanymaster where Isselected=1");
                string SchoolName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");
                context.Response.Write("<div align='center'  style='width:100%; font-family:algerian;font-size:20px;font-weight:bold;'>" + SchoolName.ToUpper() + "</div>");
                context.Response.Write("<div align='center'  style='color:blue;width:100%;font-family:Calibri;font-size:13px;font-weight:bold;'>" + Address.ToUpper() + "</div>");
                //context.Response.Write("<div align='center'  style='color:red;width:100%;font-family:Arial;font-size:14px;font-weight:bold;'>" + Convert.ToString(Request.QueryString["Heading"]) + " :- " +  DateTime.Today.ToString("dd/MM/yyyy") + "</div>");
                context.Response.Write("<div align='center'  style='color:red;width:100%;font-family:Arial;font-size:14px;font-weight:bold;'>" + moti + " :- " + DateTime.Today.ToString("dd/MM/yyyy") + "</div>");
                //context.Response.Write("<div align='center'  style='width:100%;font-family:Calibri;font-size:15px;font-weight:bold;'>Academic Year:-" + Acadmicyear + "</div>");
                context.Response.Write("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; background:white;'> <TR>");
                decimal Total = 0;
                if (dt.Rows.Count <= 65536)
                {
                    int ColumnNo = dt.Columns.Count;
                    if (MinusColumn != "" && MinusColumn != null && MinusColumn.ToLower() != "null")
                        ColumnNo = ColumnNo - Convert.ToInt32(MinusColumn);
                    //for (int i = 0; i < ColumnNo; i++)
                    //{
                    //    context.Response.Write("<Td>");
                    //    context.Response.Write("<B>");
                    //    context.Response.Write(dt.Columns[i].ColumnName.ToUpper());
                    //    context.Response.Write("</B>");
                    //    context.Response.Write("</Td>");
                    //}

                    context.Response.Write("<td style=' width:5%' class='rightborder' align='center'><b>Sr No.</b></td>");
                    context.Response.Write("<td style=' width:10%' class='rightborder' align='center'><b>Student Name</b></td>");
                    context.Response.Write("<td style=' width:5%' class='rightborder'  align='center'><b>Standard/Div</b></td>");
                    context.Response.Write("<td style=' width:20%' class='rightborder' align='center'><b>Roll No</b></td>");
                    context.Response.Write("<td style=' width:10%'  class='rightborder' align='center'><b>Date of Birth</b></td>");
                    context.Response.Write("<td style=' width:5%' class='rightborder'  align='center'><b>Contact No</b></td>");
                    
                    context.Response.Write("</TR>");
                    int count = 1;
                    foreach (DataRow row in dt.Rows)
                    {
                        context.Response.Write("<TR>");
                        for (int i = 0; i < ColumnNo; i++)
                        {

                            context.Response.Write("<Td style='text-align:left;'>");
                            if (i == 0)
                            {
                                context.Response.Write(count++);
                            }
                            else
                            {
                                context.Response.Write(row[i].ToString());
                            }
                            context.Response.Write("</Td>");
                        }
                        context.Response.Write("</TR>");
                    }
                }
                context.Response.Write("</Table>");
                context.Response.Write("</font>");
                context.Response.Flush();
                context.Response.End();
            }
        }
        catch (Exception ex)
        {

        }
    }
    [WebMethod]
    public static Int32 SendPending(string Studentcode)
    {
        DataTable sanketkanagal = (DataTable)HttpContext.Current.Session["dtStudentBirthday"];
        int returnStr = -1;

        OperationClass merijaan = new OperationClass();
        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            merijaan.AcadmicYear();
        try
        {
            String[] s_code = Studentcode.Split(',');

            foreach (string xx in s_code)
            {
                foreach (DataRow fsdf in sanketkanagal.Rows)
                {                    
                    if (xx.Trim() == Convert.ToString(fsdf["Code"].ToString().Trim()))
                    {
                     
                        String[] S_P_F_L_T = Convert.ToString(fsdf["Standard"].ToString().Trim()).Split('/');
                        var std = S_P_F_L_T[0];
                        var div = S_P_F_L_T[1];
                        DataTable di_ = merijaan.GetTable4Command(string.Format(@"select distinct batch_code from tbladmissionfeemaster where Applicant_type='{0}' and Acadmic_Year={1}", xx.Trim(), Convert.ToInt32(HttpContext.Current.Session["Year"])));                        
                        string[] paramName = { "@Section", "@std", "@div", "@student_code","@acadmic_year", "@created_by" };
                        object[] paramValue = { Convert.ToString(di_.Rows[0]["batch_code"].ToString()), std.Trim(), div.Trim(), xx.Trim(), Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToString(HttpContext.Current.Session["username"]) };
                        DataTable dt= merijaan.Arvind_Returndt("Arvind_InsertStudentNoticeForBirthdayMsg", paramName, paramValue);
                        returnStr = Convert.ToInt32(dt.Rows[0]["Msg"]);
                        SendNotificationdata(Convert.ToString(di_.Rows[0]["batch_code"].ToString()), std.Trim(), div.Trim() , xx.Trim(), Convert.ToString(dt.Rows[0]["Descs"]), Convert.ToString(dt.Rows[0]["subject"]));
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }

        return returnStr;
    }

    [WebMethod]
    public static string SendNotificationdata(string Section, string Standard, string Division, string StudentCode, string description, string Subject)
    {
        string result = "1";
        string url = "";
        OperationClass operation = new OperationClass();
        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            operation.AcadmicYear();
        try
        {
            string msg1 = "Subject : " + Subject + "";
            //string msg2 = mobile;
            string msg2 = "";
            msg2 = Regex.Replace(msg2, @"\r\n", @"%0A");
            msg2 = Regex.Replace(msg2, @" ", @"");
            SqlConnection con = new SqlConnection(WebConfigurationManager.ConnectionStrings["SqlCon"].ToString());
            con.Open();
            SqlCommand cmd = new SqlCommand("Arvind_SendNotificationStudentdata", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Batch_Code", Section);
            cmd.Parameters.AddWithValue("@Class_Name", Standard);
            cmd.Parameters.AddWithValue("@Division", Division);
            cmd.Parameters.AddWithValue("@studentcode", StudentCode);
            cmd.Parameters.AddWithValue("@Acadmic_Year", Convert.ToInt32(HttpContext.Current.Session["Year"]));
            //cmd.Parameters.AddWithValue("", Subject);
            //cmd.Parameters.AddWithValue("", description);
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable Studentdt = new DataTable();
            sda.Fill(Studentdt);
            con.Close();
            Task.Run(() =>
            {
                // Simulate a background task (replace with your actual logic)
                Task.Delay(5000).Wait(); // Example: delay for 5 seconds
                                         // You can perform any kind of background task here  
                foreach (DataRow dtRow in Studentdt.Rows)
                {
                    IEnumerable<string> description1 = description.Replace("&", "").Split().Take(20);
                    description = String.Join(Environment.NewLine, description1.ToArray()) + " .......";
                    description = description.Replace("\n", " ");
                    url = string.Format(@"https://cnotify.edusofterp.co.in/PostNotification.aspx?DeviceTokens={0}&Body={1}&Title={2}&Notice=Notice&SenderModule=Student&ProjectID=EDUDEM",
                                             Convert.ToString(dtRow["DeviceID"].ToString().Trim()), description, msg1);
                    ServicePointManager.Expect100Continue = true;
                    ServicePointManager.SecurityProtocol = (SecurityProtocolType)3072;
                    ServicePointManager.SecurityProtocol = SecurityProtocolType.Ssl3 | SecurityProtocolType.Ssl3 | SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;
                    ServicePointManager.ServerCertificateValidationCallback = delegate { return true; };
                    HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);
                    request.Method = "GET";
                    HttpWebResponse response = (HttpWebResponse)request.GetResponse();
                }
            });
        }
        catch (Exception ex)
        {
            Console.WriteLine("StartSending", url + ex.Message);
        }
        return result;
    }
}
