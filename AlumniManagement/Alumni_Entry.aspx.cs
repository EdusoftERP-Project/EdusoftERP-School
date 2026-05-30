using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.Services;
using System.Data;
using System.Globalization;
using System.IO;
using System.Text;

public partial class Entry_Alumni_Entry : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["UserName"] == null)
        {
            Response.Redirect("~/admin.aspx", false);
            return;
        }
    }

    [WebMethod]
    public static string GetBookByName(string bkName)
    {
        string result = string.Empty;
        OperationClass operation = new OperationClass();
        List<string> ilist = new List<string>();
        try
        {
            string sql = string.Format(@"select Applicant_type,Name,ContactNo,Email,EmpName,passingyear,admissiondate  from tblalumni where passingyear ={0}", bkName);
            DataTable dt = operation.GetTable4Command(sql);
            result = operation.ConvertDataTableTojSonString(dt);
            return result;
        }
        catch (Exception ex)
        {
            return null;
        }
   
    }

    [WebMethod]
    public static string admission(string Date)
   {
        string result = string.Empty;
        OperationClass operation = new OperationClass();
        List<string> ilist = new List<string>();
        try
        {
            string sql = string.Format(@"select Applicant_type,Name,ContactNo,Email,EmpName,passingyear,DATEPART(year,AdmissionDate) admissiondate  from tblalumni where passingyear ={0}", Date);
            DataTable dt = operation.GetTable4Command(sql);
            result = operation.ConvertDataTableTojSonString(dt);
            return result;
        }
        catch (Exception ex)
        {
            return null;
        }

    }

    [WebMethod]
    public static string GetBookByAccession(string Accession)
    {
        string strResult = string.Empty;
        OperationClass operation = new OperationClass();
        List<string> ilist = new List<string>();
        try
        {
            string sql = string.Format(@"select Applicant_type,Name,ContactNo,Email,EmpName,passingyear,admissiondate from tblalumni where name LIKE '%{0}%'", Accession);
            DataTable dt = operation.GetTable4Command(sql);
            // dt = operation.GetTable4Command(sql);
            strResult = operation.ConvertDataTableTojSonString(dt);
            return strResult;
        }
        catch (Exception ex)
        {
            return null;
        }
    }
       
    public static string GetDetails1(string studentcode)
    {
        string strResult = "";
        OperationClass operation = new OperationClass();
      //  string selectStatement = string.Format(@"Select Applicant_type,name,AcadmicYear,ContactNo,admissiondate from tblalumni where name='{0}'", studentcode);
        string selectStatement = string.Format(@"Select Applicant_type,name,AcadmicYear,ContactNo,admissiondate from tblalumni where name like'%{0}%'", studentcode);
       
        DataTable dt = operation.GetTable4Command(selectStatement);
        strResult = operation.ConvertDataTableTojSonString(dt);
        return strResult;
    }

    [WebMethod]
    public static List<string> GetDetails(string studentcode)
    {
        List<string> ilist = new List<string>();
        OperationClass operation = new OperationClass();
        try
        {
            string selectStatement = string.Format(@"Select Applicant_type,name,AcadmicYear,ContactNo,admissiondate,passingyear from tblalumni where name='{0}'", studentcode);
           // string selectStatement = string.Format(@"Select Applicant_type,name,AcadmicYear,ContactNo,admissiondate from tblalumni where name like '%{0}%' ", studentcode);
            DataTable dt = operation.GetTable4Command(selectStatement);
            foreach (DataRow row in dt.Rows)
            {
                ilist.Add(row["name"].ToString());
            }
        }
        catch (Exception acc)
        {
        }
        return ilist;
    }
    [WebMethod]
    public static List<string> GetDetailsMobile(string ContactNo)
    {
        List<string> ilist = new List<string>();
        OperationClass operation = new OperationClass();
        try
        {
            string selectStatement = string.Format(@"Select Applicant_type,name,ContactNo,AcadmicYear,ContactNo,admissiondate from tblalumni where ContactNo like'%{0}%'", ContactNo);
            // string selectStatement = string.Format(@"Select Applicant_type,name,AcadmicYear,ContactNo,admissiondate from tblalumni where name like '%{0}%' ", studentcode);
            DataTable dt = operation.GetTable4Command(selectStatement);
            foreach (DataRow row in dt.Rows)
            {
                ilist.Add(row["ContactNo"].ToString());
            }
        }
        catch (Exception acc)
        {
        }
        return ilist;
    }
    [WebMethod]
    public static string EditRack(string RackName)
    {
        string strResult = string.Empty;
        DataTable dt = new DataTable();
        string qry = string.Empty;
        OperationClass operation = new OperationClass();

        qry = string.Format(@"select Applicant_type,Surname,Name,Fathername,ContactNo,Email,EmpName,Duration,office_adress,details,passingyear,alternetemailid,DATEPART(year,AdmissionDate) admissiondate,landlineno,address,Mobileno,std,remarks from tblAlumni where ContactNo='{0}' ", RackName);
        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);

        return strResult;
    }


    [WebMethod]
    public static List<BusinessEntities> GetExistingRackDetails(string Applicant)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {

//            string sql = string.Format(@"select a.student_code,a.surname,a.name,a.father_name,convert(varchar(10),NewAdmissionDate,103) year,b.passingyear,a.Self_Moblie_Number as 'Mobile',a.corrstdcode,a.corradd,a.student_email,b.alternetemailid,b.empname,b.duration,b.office_adress,b.details
//    					 from tblstudentmaster a,tblAlumni b where convert(varchar,b.applicant_type)=convert(varchar,a.student_code) and student_email='{0}'", Applicant);

            string sql = string.Format(@" select Applicant_type,Surname,Name,FatherName,DATEPART(year,AdmissionDate) year,passingyear,ContactNo 
as 'Mobile',Landlineno,address,Email,alternetemailid,empname,duration,office_adress,details,Mobileno from tblAlumni where  Email='{0}'", Applicant);

           
            DataTable dt = opration.GetTable4Command(sql);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();
                    bussiness.Access = Convert.ToString(row["Applicant_type"]);
                    bussiness.Weight = Convert.ToString(row["Surname"]);
                    bussiness.Name = Convert.ToString(row["Name"]);
                    bussiness.FatherName = Convert.ToString(row["FatherName"]);
                    bussiness.Date = Convert.ToString(row["year"]);
                    bussiness.SelfMobile = Convert.ToString(row["Mobile"]);
                    bussiness.Code = Convert.ToString(row["Landlineno"]);
                    bussiness.LocalAddress = Convert.ToString(row["address"]);
                    bussiness.Email = Convert.ToString(row["Email"]).ToLower();
                    bussiness.PassYear = Convert.ToString(row["passingyear"]);
                    bussiness.Applicant = Convert.ToString(row["alternetemailid"]).ToLower();
                    bussiness.Exam = Convert.ToString(row["empname"]);
                    bussiness.DD = Convert.ToString(row["duration"]);
                    bussiness.Address = Convert.ToString(row["office_adress"]);
                    bussiness.Sector_Details = Convert.ToString(row["details"]);
                    bussiness.FatherMobile = Convert.ToString(row["Mobileno"]);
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
    public static List<string> studentautocomplete(string studentcode)
    {
        List<string> ilist = new List<string>();
        OperationClass operation = new OperationClass();
        try
        {
            string sql = string.Format(@"select student_code,surname,name,father_name,DATEPART(year, Created_On) as 'year',
Self_Moblie_Number as 'Mobile',finalregistrationnumber as corrstdcode,student_email,Res_Address as 'ResidenceAdd'
,std=(select top 1 Class_Name from tbladmissionfeemaster where Applicant_type=Student_Code and Applicant_type!='New' order by ID)
from tblstudentmaster
		  where --student_code='{0}'
 (LTrim(RTrim(lower(SurName))) like '{0}%' or rtrim(ltrim(Name)) like '{0}%' or student_code like '{0}%')
", studentcode);
            DataTable dt = operation.GetTable4Command(sql);
            foreach (DataRow row in dt.Rows)
            {
                ilist.Add(row["student_code"].ToString() + " | " + row["surname"].ToString() + " | " + row["name"].ToString()
                    + " | " + row["father_name"].ToString() + " | " + row["year"].ToString() + " | " + row["Mobile"].ToString()
                     + "|" + row["corrstdcode"].ToString().ToUpper() + " | " + row["student_email"].ToString().ToLower() + " | " + row["ResidenceAdd"].ToString() + " | " + row["std"].ToString());
            }
        }
        catch (Exception acc)
        { 
        }
        return ilist;
    }
    [WebMethod]
    public static List<BusinessEntities> GetStudentList()
     {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
        string strResult = "", statement = "";
        OperationClass operation = new OperationClass();
        statement = string.Format(@"select distinct  convert(varchar,date,103)date , Applicant_type,Surname,(Surname+' '+ Name) as Name,FatherName,DATEPART(year,AdmissionDate) year,
                                     passingyear,ContactNo as 'Mobile',
                                  Email,alternetemailid,address,empname,duration,office_adress,details,Mobileno from tblAlumni ");
        DataTable dt = operation.GetTable4Command(statement);
    
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();
                    bussiness.Datenew = Convert.ToString(row["date"]);
                    bussiness.Access = Convert.ToString(row["Applicant_type"]);
                    bussiness.Weight = Convert.ToString(row["Surname"]);
                    bussiness.Name = Convert.ToString(row["Name"]);
                    bussiness.FatherName = Convert.ToString(row["FatherName"]);
                    bussiness.Date = Convert.ToString(row["year"]);
                    bussiness.SelfMobile = Convert.ToString(row["Mobile"]);
                  //  bussiness.Code = Convert.ToString(row["Landlineno"]);
                    bussiness.LocalAddress = Convert.ToString(row["address"]);
                    bussiness.Email = Convert.ToString(row["Email"]).ToLower();
                    bussiness.PassYear = Convert.ToString(row["passingyear"]);
                    bussiness.Applicant = Convert.ToString(row["alternetemailid"]).ToLower();
                    bussiness.Exam = Convert.ToString(row["empname"]);
                    bussiness.DD = Convert.ToString(row["duration"]);
                    bussiness.Address = Convert.ToString(row["office_adress"]);
                    bussiness.Sector_Details = Convert.ToString(row["details"]);
                    bussiness.FatherMobile = Convert.ToString(row["Mobileno"]);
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
    //public static string Insertupdate(string Applicant, string ID, string Radioval)
    public static string Insertupdate(List<string> ilist)
    {
        string strResult = "";
        OperationClass operation = new OperationClass();

        DateTime date = new DateTime();

        if (!string.IsNullOrEmpty(ilist[21]))
        {
            date = DateTime.ParseExact(ilist[21], "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
            ilist[21] = date.ToString("yyyy-MM-dd");
        }

        if (ilist[7].ToString() == "1")   // INSERT
        {
            if (ilist[0].ToString().ToUpper() != "NEW")
            {
                string insertstatement = string.Format(@"
            IF NOT EXISTS (SELECT 1 FROM tblAlumni WHERE applicant_type='{0}')
            BEGIN
                INSERT INTO tblAlumni
                (
                applicant_type,
                surname,
                name,
                fathername,
                contactno,
                email,
                EmpName,
                Duration,
                office_adress,
                details,
                passingyear,
                alternetemailid,
                AcadmicYear,
                admissiondate,
                landlineno,
                address,
                Mobileno,
                std,
                remarks,
                date
                )
                VALUES
                (
                '{0}','{1}','{2}','{3}','{4}','{5}',
                '{6}','{7}','{8}','{9}','{10}','{11}',
                '{12}','{13}','{14}','{15}','{16}',
                '{17}','{18}','{19}'
                )
                SELECT 100
            END
            ELSE
            BEGIN
                SELECT -100
            END",
                ilist[0], ilist[8], ilist[9], ilist[10], ilist[12], ilist[14],
                ilist[3], ilist[4], ilist[5], ilist[6], ilist[1], ilist[2],
                HttpContext.Current.Session["Year"], ilist[16], ilist[17],
                ilist[15], ilist[18], ilist[19], ilist[20], ilist[21]);

                strResult = operation.ExecuteScalar4Command(insertstatement);
            }
            else
            {
                string insertstatement = string.Format(@"
            INSERT INTO tblAlumni
            (
            applicant_type,
            surname,
            name,
            fathername,
            contactno,
            email,
            EmpName,
            Duration,
            office_adress,
            details,
            passingyear,
            alternetemailid,
            AcadmicYear,
            admissiondate,
            landlineno,
            address,
            Mobileno,
            std,
            remarks,
            date
            )
            VALUES
            (
            '{0}','{1}','{2}','{3}','{4}','{5}',
            '{6}','{7}','{8}','{9}','{10}','{11}',
            '{12}','{13}','{14}','{15}','{16}',
            '{17}','{18}','{19}'
            )
            SELECT 100",
                ilist[0], ilist[8], ilist[9], ilist[10], ilist[12], ilist[14],
                ilist[3], ilist[4], ilist[5], ilist[6], ilist[1], ilist[2],
                HttpContext.Current.Session["Year"], ilist[16], ilist[17],
                ilist[15], ilist[18], ilist[19], ilist[20], ilist[21]);

                strResult = operation.ExecuteScalar4Command(insertstatement);
            }
        }
        else    // UPDATE
        {
            string updatesatement = string.Format(@"
        UPDATE tblalumni
        SET 
        surname='{1}',
        name='{2}',
        fathername='{3}',
        passingyear='{4}',
        contactno='{5}',
        email='{6}',
        EmpName='{7}',
        Duration='{8}',
        office_adress='{9}',
        details='{10}',
        alternetemailid='{11}',
        AcadmicYear='{12}',
        admissiondate='{13}',
        landlineno='{14}',
        address='{15}',
        Mobileno='{16}',
        std='{17}',
        remarks='{18}',
        date='{19}'
        WHERE applicant_type='{0}'

        SELECT 200",
            ilist[0], ilist[8], ilist[9], ilist[10], ilist[1], ilist[12], ilist[14],
            ilist[3], ilist[4], ilist[5], ilist[6], ilist[2],
            HttpContext.Current.Session["Year"], ilist[16], ilist[17], ilist[15],
            ilist[18], ilist[19], ilist[20], ilist[21]);

            strResult = operation.ExecuteScalar4Command(updatesatement);
        }

        return strResult;
    }

    [WebMethod]
    public static string GetReportData(string startDate, string endDate)
    {
        OperationClass operation = new OperationClass();
        try
        {
            // Convert DD/MM/YYYY to SQL format MM/DD/YYYY
            DateTime start = DateTime.ParseExact(startDate, "dd/MM/yyyy", CultureInfo.InvariantCulture);
            DateTime end = DateTime.ParseExact(endDate, "dd/MM/yyyy", CultureInfo.InvariantCulture);

            string sql = string.Format(@"
            SELECT 
                ROW_NUMBER() OVER (ORDER BY AdmissionDate) as Sr,
                CONVERT(VARCHAR(10), AdmissionDate, 103) as Date,
                Applicant_type as StudentCode,
                (Surname + ' ' + Name) as StudentName,
                ContactNo as MobileNo,
                passingyear as PassingYear,
                EmpName as JobTitle,
                Duration as CompanyName,
                office_adress as office_adress
            FROM tblAlumni 
            WHERE AdmissionDate BETWEEN '{0:MM/dd/yyyy}' AND '{1:MM/dd/yyyy}'
            ORDER BY AdmissionDate", start, end);

            DataTable dt = operation.GetTable4Command(sql);
            return operation.ConvertDataTableTojSonString(dt);
        }
        catch
        {
            return "[]";
        }
    }


}


