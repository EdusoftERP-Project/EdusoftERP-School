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
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;
using System.Web.Services;
using System.IO;
using System.Text;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Text;
//using CrystalDecisions;
//using CrystalDecisions.CrystalReports.Engine;
using System.Data.SqlClient;
using System.Globalization;
//using CrystalDecisions.CrystalReports.Engine;

public partial class IDCard_IDCARD_NewSmart : System.Web.UI.Page
{
    static DataTable IdTable;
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

        if (!IsPostBack)
            HttpContext.Current.Session["Icard"] = null;
    }
    [WebMethod]
    public static List<BusinessEntities> GetIDCardDate(string BatchId, string ClassId, string Division, string Studentcode, string startdate, string enddate, string StudentCheck)
    {
        OperationClass opration = new OperationClass();
        DataTable dtmain = new DataTable();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        IdTable = null;

        string condition = "";
        string getstudstatement;

        DateTime datestart = new DateTime();
        DateTime dateend = new DateTime();

        if (startdate != "" && enddate != "")
        {
            datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
            startdate = datestart.ToString("MM/dd/yyyy");

            dateend = DateTime.ParseExact(enddate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
            enddate = dateend.ToString("MM/dd/yyyy");

            condition = condition + " and  DATEDIFF(d,convert(varchar,a.Admission_Date,101),'" + startdate + "')<=0 and DATEDIFF(d,convert(varchar,a.Admission_Date,101),'" + enddate + "')>=0";
        }

        if (StudentCheck == "1")
        {
            condition += " and a.admission_type not like 'N%'";
        }
        else if (StudentCheck == "2")
        {
            condition += " and a.admission_type like 'N%'";
        }
        else
        {
            condition += "";
        }

        if (Studentcode.ToUpper() != "YYY")
        {
            condition += " and a.applicant_type='" + Studentcode + "'";
        }
        else
        {
            condition += "";
        }

        if (BatchId == "0" || BatchId == "Select")
        {
            condition += "";
        }
        else
        {
            condition += " and a.batch_Code = '" + BatchId + "' ";
        }

        if (ClassId != "" && ClassId != "Select")
        {
            condition += " and a.class_name='" + ClassId + "'";
        }
        if (Division != "" && Division != "Select")
        {
            condition += " and a.division='" + Division + "'";
        }
        try
        {

//            string selectstatement = string.Format(@"select ROW_NUMBER() OVER(ORDER BY a.Roll_Number) AS 'Sr No',
//a.Roll_Number RN,upper(a.Division) [Division],case when a.Applicant_type ='NEW' then a.Applicant_type else Convert(varchar,c.Student_Code) end code,
//upper(a.Name) +' '+upper(substring(a.Father_Name,1,1)) + ' '+upper(a.Surname) as 
//'Name' ,Receipt_No,c.Gr_number,upper(BatchCode) BatchCode,upper(Batch_for) Batch_for,a.Batch_code 'BatchId',upper(a.Class_name) Stream,convert(varchar(12),Birth_date,103) date,
//acadmicyear,replace(imagepath,'null','') imagepath,convert(varchar,a.Admission_Date,103) Admission_Date,
//convert(varchar,Self_Moblie_Number) as 'Contact'
//from tblbatchmaster b,tblcompanymaster d,tbladmissionfeemaster a left join tblstudentmaster c 
//on a.Applicant_Type = convert(varchar,c.Student_Code) 
//where a.batch_code=b.batchcode and b.batch_for=a.class_name and b.acadmic_year=a.Acadmic_Year and a.Acadmic_Year ={1} and applicant_type!='New' and a.Acadmic_Year=d.CompanyCode and isnull(IsCancelled,0)=0 {2}
//order by BatchCode,a.Roll_Number",
//BatchId, Convert.ToInt32(HttpContext.Current.Session["Year"]), condition);

            string selectstatement = string.Format(@"select ROW_NUMBER() OVER(ORDER BY a.Roll_Number) AS 'Sr No',
a.Roll_Number RN,upper(a.Division) [Division],case when a.Applicant_type ='NEW' then a.Applicant_type else Convert(varchar,c.Student_Code) end code,
upper(a.Name) +' '+ upper(a.Father_Name) + ' '+upper(a.Surname) as 
'Name' ,Receipt_No,c.Gr_number,upper(BatchCode) BatchCode,upper(Batch_for) Batch_for,a.Batch_code 'BatchId',upper(a.Class_name) Stream,convert(varchar(12),Birth_date,103) date,
acadmicyear,replace(imagepath,'null','') imagepath,convert(varchar,a.Admission_Date,103) Admission_Date,
convert(varchar,Self_Moblie_Number) as 'Contact'
from tblbatchmaster b,tblcompanymaster d,tbladmissionfeemaster a left join tblstudentmaster c 
on a.Applicant_Type = convert(varchar,c.Student_Code) 
where a.batch_code=b.batchcode and b.batch_for=a.class_name and b.acadmic_year=a.Acadmic_Year and a.Acadmic_Year ={1} and applicant_type!='New' and a.Acadmic_Year=d.CompanyCode and isnull(IsCancelled,0)=0 {2}
order by BatchCode,a.Roll_Number",
BatchId, Convert.ToInt32(HttpContext.Current.Session["Year"]), condition);

            DataTable dtidcardDate = opration.GetTable4Command(selectstatement);

            dtidcardDate.Columns.Add("ImageByte", System.Type.GetType("System.Byte[]"));

            if (dtidcardDate.Rows.Count > 0)
            {
                for (int i = 0; i < dtidcardDate.Rows.Count; i++)
                {
                    if (IdTable == null || IdTable.Rows.Count == 0)
                    {
                        IdTable = new DataTable();
                        IdTable.Columns.Add("SrNo", typeof(string));
                        IdTable.Columns.Add("DateofAdmission", typeof(string));
                        IdTable.Columns.Add("Batch", typeof(string));
                        IdTable.Columns.Add("Batchfor", typeof(string));
                        IdTable.Columns.Add("Roll No", typeof(string));
                        IdTable.Columns.Add("Name", typeof(string));
                        IdTable.Columns.Add("Code", typeof(string));
                        IdTable.Columns.Add("ReceiptNo", typeof(string));
                        IdTable.Columns.Add("Photo", typeof(string));
                        IdTable.Columns.Add("DOB", typeof(string));
                        IdTable.Columns.Add("Contact", typeof(string));
                        IdTable.Columns.Add("BatchId", typeof(string));
                    }
                    IdTable.Rows.Add(Convert.ToString(dtidcardDate.Rows[i]["Sr No"]),
                            Convert.ToString(dtidcardDate.Rows[i]["Admission_Date"]),
                            Convert.ToString(dtidcardDate.Rows[i]["BatchCode"]),
                            Convert.ToString(dtidcardDate.Rows[i]["Batch_for"]),
                            Convert.ToString(dtidcardDate.Rows[i]["RN"]),
                            Convert.ToString(dtidcardDate.Rows[i]["Name"]),
                            Convert.ToString(dtidcardDate.Rows[i]["code"]),
                            Convert.ToString(dtidcardDate.Rows[i]["Receipt_No"]),
                            Convert.ToString(dtidcardDate.Rows[i]["imagepath"]),
                            Convert.ToString(dtidcardDate.Rows[i]["date"]),
                            Convert.ToString(dtidcardDate.Rows[i]["Contact"]),
                            Convert.ToString(dtidcardDate.Rows[i]["BatchId"]));
                }
            }

            HttpContext.Current.Session["IcardDetails"] = IdTable;

            if (dtidcardDate.Rows.Count > 0)
            {
                foreach (DataRow row in dtidcardDate.Rows)
                {

                    string getStudent = string.Format(@"if exists(select * from tblIDCard where student_code={0} and acadmic_year={1} and Batch_Id='{2}')
begin select 200 end else begin select 100 end", Convert.ToString(row["Code"]), HttpContext.Current.Session["Year"], Convert.ToString(row["BatchId"]));

                    string queryResult = opration.ExecuteScalar4Command(getStudent);

                    if (queryResult == "100")
                    {
                        BusinessEntities bussiness = new BusinessEntities();
                        bussiness.StudentCode = Convert.ToString(row["Code"]);
                        bussiness.Division = Convert.ToString(row["division"]);
                        bussiness.Name = Convert.ToString(row["Name"]);
                        bussiness.Date = Convert.ToString(row["date"]);
                        bussiness.ReceiptNo = Convert.ToInt32(row["Receipt_No"]);

                        bussiness.Title = Convert.ToString(row["Admission_date"]);
                        bussiness.Semster = Convert.ToString(row["BatchCode"]);
                        bussiness.RollNumber = Convert.ToInt32(row["RN"]);
                        bussiness.MaxMarks = Convert.ToString(row["Contact"]);

                        // bussiness.SrNo = Convert.ToInt32(row["BatchId"]);
                        bussiness.BatchCode = Convert.ToString(row["BatchId"]);
                        if (Convert.ToString(row["imagepath"]) == "" || Convert.ToString(row["imagepath"]) == "../Images/Student/NoPhoto.jpg" || Convert.ToString(row["imagepath"]) == "../Images/Student/boy_100x100.jpg")
                        {
                            bussiness.ID = 0;
                        }
                        else
                        {
                            if (System.IO.File.Exists(HttpContext.Current.Server.MapPath(Convert.ToString(row["imagepath"]))))
                            {
                                bussiness.ID = 1;
                            }
                            else
                            {
                                bussiness.ID = 0;
                            }
                        }

                        bussiness.Status = "0";
                        //bussiness.Status = Convert.ToString(row["Print_Status"]);
                        //bussiness.BatchID = Convert.ToInt32(row["duplicate_status"]);

                        ilist.Add(bussiness);
                    }
                    else
                    {


                        string getStudent1 = string.Format(@"if exists(select * from tblIDCard where student_code={0} and acadmic_year={1} 
and Batch_id='{2}' and download_status=1)
begin select 100 end else begin select 50 end", Convert.ToString(row["Code"]), HttpContext.Current.Session["Year"], Convert.ToString(row["BatchId"]));

                        string queryResult1 = opration.ExecuteScalar4Command(getStudent1);

                        if (queryResult1 == "50")
                        {

                            BusinessEntities bussiness = new BusinessEntities();
                            bussiness.StudentCode = Convert.ToString(row["Code"]);
                            bussiness.Division = Convert.ToString(row["division"]);
                            bussiness.Name = Convert.ToString(row["Name"]);
                            bussiness.Date = Convert.ToString(row["date"]);
                            bussiness.ReceiptNo = Convert.ToInt32(row["Receipt_No"]);

                            bussiness.Title = Convert.ToString(row["Admission_date"]);
                            bussiness.Semster = Convert.ToString(row["BatchCode"]);
                            bussiness.RollNumber = Convert.ToInt32(row["RN"]);
                            bussiness.MaxMarks = Convert.ToString(row["Contact"]);

                            //   bussiness.SrNo = Convert.ToInt32(row["BatchId"]);
                            bussiness.BatchCode = Convert.ToString(row["BatchId"]);
                            if (Convert.ToString(row["imagepath"]) == "" || Convert.ToString(row["imagepath"]) == "../Images/Student/NoPhoto.jpg" || Convert.ToString(row["imagepath"]) == "../Images/Student/boy_100x100.jpg")
                            {
                                bussiness.ID = 0;
                            }
                            else
                            {
                                if (System.IO.File.Exists(HttpContext.Current.Server.MapPath(Convert.ToString(row["imagepath"]))))
                                {
                                    bussiness.ID = 1;
                                }
                                else
                                {
                                    bussiness.ID = 0;
                                }

                            }

                            bussiness.Status = "1";
                            bussiness.status1 = "0";

                            //bussiness.Status = Convert.ToString(row["Print_Status"]);
                            //bussiness.BatchID = Convert.ToInt32(row["duplicate_status"]);

                            ilist.Add(bussiness);
                        }
                        else
                        {

                            BusinessEntities bussiness = new BusinessEntities();
                            bussiness.StudentCode = Convert.ToString(row["Code"]);
                            bussiness.Division = Convert.ToString(row["division"]);
                            bussiness.Name = Convert.ToString(row["Name"]);
                            bussiness.Date = Convert.ToString(row["date"]);
                            bussiness.ReceiptNo = Convert.ToInt32(row["Receipt_No"]);

                            bussiness.Title = Convert.ToString(row["Admission_date"]);
                            bussiness.Semster = Convert.ToString(row["BatchCode"]);
                            bussiness.RollNumber = Convert.ToInt32(row["RN"]);
                            bussiness.MaxMarks = Convert.ToString(row["Contact"]);

                            //bussiness.SrNo = Convert.ToInt32(row["BatchId"]);
                            bussiness.BatchCode = Convert.ToString(row["BatchId"]);

                            if (Convert.ToString(row["imagepath"]) == "" || Convert.ToString(row["imagepath"]) == "../Images/Student/NoPhoto.jpg" || Convert.ToString(row["imagepath"]) == "../Images/Student/boy_100x100.jpg")
                            {
                                bussiness.ID = 0;
                            }
                            else
                            {
                                if (System.IO.File.Exists(HttpContext.Current.Server.MapPath(Convert.ToString(row["imagepath"]))))
                                {
                                    bussiness.ID = 1;
                                }
                                else
                                {
                                    bussiness.ID = 0;
                                }
                            }

                            bussiness.Status = "1";
                            bussiness.status1 = "1";
                            //bussiness.Status = Convert.ToString(row["Print_Status"]);
                            //bussiness.BatchID = Convert.ToInt32(row["duplicate_status"]);

                            ilist.Add(bussiness);
                        }

                    }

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
    public static List<BusinessEntities> GetPendingIDCardDate(string BatchId, string Studentcode, string startdate, string enddate, string StudentCheck, string Class_Name, string Division)
    {
        OperationClass opration = new OperationClass();
        DataTable dtmain = new DataTable();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        IdTable = null;

        string condition = "";
        string getstudstatement;

        DateTime datestart = new DateTime();
        DateTime dateend = new DateTime();

        if (startdate != "" && enddate != "")
        {
            datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
            startdate = datestart.ToString("MM/dd/yyyy");

            dateend = DateTime.ParseExact(enddate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
            enddate = dateend.ToString("MM/dd/yyyy");

            condition = condition + " and  DATEDIFF(d,convert(varchar,a.Admission_Date,101),'" + startdate + "')<=0 and DATEDIFF(d,convert(varchar,a.Admission_Date,101),'" + enddate + "')>=0";
        }

        if (StudentCheck == "1")
        {
            condition += " and a.admission_type not like 'N%'";
        }
        else if (StudentCheck == "2")
        {
            condition += " and a.admission_type like 'N%'";
        }
        else
        {
            condition += "";
        }

        if (Studentcode.ToUpper() != "YYY")
        {
            condition += " and a.applicant_type='" + Studentcode + "'";
        }
        else
        {
            condition += "";
        }

        if (BatchId == "0")
        {
            condition += "";
        }
        else
        {
            condition += " and a.batch_code = '" + BatchId + "' ";
        }
        if (Class_Name != "Select" && Class_Name.ToLower() != "selected")
        {
            condition += " and a.class_name='" + Class_Name + "'";
        }
        if (Division != "Select" && Division.ToLower() != "select")
        {
            condition += " and a.Division='" + Division + "'";
        }
        try
        {
            string selectstatement = string.Format(@"select distinct
a.Roll_Number RN,upper(a.Division)+ ' - ' +case when len(a.Roll_Number)=1 then '0'+
convert(varchar,a.Roll_Number) 
else  convert(varchar,a.Roll_Number) end division,case when a.Applicant_type ='NEW' then a.Applicant_type else 
Convert(varchar,c.Student_Code) end code,
upper(a.Name) +' '+upper(substring(a.Father_Name,1,1)) + ' '+upper(a.Surname) as 
'Name' ,Receipt_No,c.Gr_number,upper(BatchCode) BatchCode,upper(Batch_for) Batch_for,a.Batch_code 'BatchId',
upper(b.batch_for) Stream,convert(varchar(12),Birth_date,103) date,
acadmicyear,replace(imagepath,'null','') imagepath,convert(varchar,Admission_Date,103) Admission_Date,
convert(varchar,Self_Moblie_Number) as 'Contact',download_status
from tblbatchmaster b,tblcompanymaster d,tbladmissionfeemaster a,tblstudentmaster c,tblIdCard e
where a.batch_code=b.batchcode and a.class_name=b.batch_for  and a.Acadmic_Year ={1} and a.Acadmic_Year=d.CompanyCode and isnull(IsCancelled,0)=0  and 
a.applicant_type=convert(varchar,c.student_code)   {2} and e.student_code=a.Applicant_type and
a.batch_code=e.batch_id  and a.batch_code=b.batchcode and a.class_name=b.batch_for and Print_Status=1 and isnull(download_status,0)=0
order by BatchCode,a.Roll_Number", BatchId, HttpContext.Current.Session["Year"], condition);

            DataTable dtidcardDate = opration.GetTable4Command(selectstatement);

            dtidcardDate.Columns.Add("ImageByte", System.Type.GetType("System.Byte[]"));

            if (dtidcardDate.Rows.Count > 0)
            {
                for (int i = 0; i < dtidcardDate.Rows.Count; i++)
                {
                    if (IdTable == null || IdTable.Rows.Count == 0)
                    {
                        IdTable = new DataTable();
                        IdTable.Columns.Add("SrNo", typeof(string));
                        IdTable.Columns.Add("DateofAdmission", typeof(string));
                        IdTable.Columns.Add("Batch", typeof(string));
                        IdTable.Columns.Add("Batchfor", typeof(string));
                        IdTable.Columns.Add("Roll No", typeof(string));
                        IdTable.Columns.Add("Name", typeof(string));
                        IdTable.Columns.Add("Code", typeof(string));
                        IdTable.Columns.Add("ReceiptNo", typeof(string));
                        IdTable.Columns.Add("Photo", typeof(string));
                        IdTable.Columns.Add("DOB", typeof(string));
                        IdTable.Columns.Add("Contact", typeof(string));
                        IdTable.Columns.Add("BatchId", typeof(string));
                    }
                    // IdTable.Rows.Add(Convert.ToString(dtidcardDate.Rows[i]["SrNo"]),
                    IdTable.Rows.Add(
                             Convert.ToString(dtidcardDate.Rows[i]["Admission_Date"]),
                             Convert.ToString(dtidcardDate.Rows[i]["BatchCode"]),
                             Convert.ToString(dtidcardDate.Rows[i]["Batch_for"]),
                             Convert.ToString(dtidcardDate.Rows[i]["RN"]),
                             Convert.ToString(dtidcardDate.Rows[i]["Name"]),
                             Convert.ToString(dtidcardDate.Rows[i]["code"]),
                             Convert.ToString(dtidcardDate.Rows[i]["Receipt_No"]),
                             Convert.ToString(dtidcardDate.Rows[i]["imagepath"]),
                             Convert.ToString(dtidcardDate.Rows[i]["date"]),
                             Convert.ToString(dtidcardDate.Rows[i]["Contact"]),
                             Convert.ToString(dtidcardDate.Rows[i]["BatchId"]));
                }
            }

            HttpContext.Current.Session["IcardDetails"] = IdTable;

            if (dtidcardDate.Rows.Count > 0)
            {
                foreach (DataRow row in dtidcardDate.Rows)
                {
                    #region New

                    BusinessEntities bussiness = new BusinessEntities();
                    bussiness.StudentCode = Convert.ToString(row["Code"]);
                    bussiness.Division = Convert.ToString(row["division"]);
                    bussiness.Name = Convert.ToString(row["Name"]);
                    bussiness.Date = Convert.ToString(row["date"]);
                    bussiness.ReceiptNo = Convert.ToInt32(row["Receipt_No"]);

                    bussiness.Title = Convert.ToString(row["Admission_date"]);
                    bussiness.Semster = Convert.ToString(row["BatchCode"]);
                    bussiness.RollNumber = Convert.ToInt32(row["RN"]);
                    bussiness.MaxMarks = Convert.ToString(row["Contact"]);

                    bussiness.AtktExamAttempt = Convert.ToString(row["BatchId"]);

                    if (Convert.ToString(row["imagepath"]) == "" || Convert.ToString(row["imagepath"]) == "../Images/Student/NoPhoto.jpg" || Convert.ToString(row["imagepath"]) == "../Images/Student/boy_100x100.jpg")
                    {
                        bussiness.ID = 0;
                    }
                    else
                    {
                        if (System.IO.File.Exists(HttpContext.Current.Server.MapPath(Convert.ToString(row["imagepath"]))))
                        {
                            bussiness.ID = 1;
                        }
                        else
                        {
                            bussiness.ID = 0;
                        }

                    }

                    //bussiness.Status = "1";
                    //bussiness.status1 = "0";
                    ilist.Add(bussiness);

                    #endregion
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
    public static List<BusinessEntities> GetDuplicateIDCardDate(string BatchId, string Studentcode, string startdate, string enddate, string StudentCheck)
    {
        OperationClass opration = new OperationClass();
        DataTable dtmain = new DataTable();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        IdTable = null;

        string condition = "";
        string getstudstatement;

        DateTime datestart = new DateTime();
        DateTime dateend = new DateTime();

        if (startdate != "" && enddate != "")
        {
            datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
            startdate = datestart.ToString("MM/dd/yyyy");

            dateend = DateTime.ParseExact(enddate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
            enddate = dateend.ToString("MM/dd/yyyy");

            condition = condition + " and  DATEDIFF(d,convert(varchar,a.Admission_Date,101),'" + startdate + "')<=0 and DATEDIFF(d,convert(varchar,a.Admission_Date,101),'" + enddate + "')>=0";
        }

        if (StudentCheck == "1")
        {
            condition += " and a.admission_type not like 'N%'";
        }
        else if (StudentCheck == "2")
        {
            condition += " and a.admission_type like 'N%'";
        }
        else
        {
            condition += "";
        }

        if (Studentcode.ToUpper() != "YYY")
        {
            condition += " and a.applicant_type='" + Studentcode + "'";
        }
        else
        {
            condition += "";
        }

        if (BatchId == "0")
        {
            condition += "";
        }
        else
        {
            condition += " and a.batch_id = " + BatchId + " ";
        }
        try
        {
            string selectstatement = string.Format(@"select ROW_NUMBER() OVER(ORDER BY a.Roll_Number desc) AS 'Sr No',
a.Roll_Number RN,upper(Divison)+ ' - ' +case when len(a.Roll_Number)=1 then '0'+
convert(varchar,a.Roll_Number) 
else  convert(varchar,a.Roll_Number) end division,case when a.Applicant_type ='NEW' then a.Applicant_type else 
Convert(varchar,c.Student_Code) end code,
upper(a.Name) +' '+upper(substring(a.Father_Name,1,1)) + ' '+upper(a.Surname) as 
'Name' ,Receipt_No,c.Gr_number,upper(BatchCode) BatchCode,upper(Batch_for) Batch_for,a.Batch_ID 'BatchId',
upper(b.Stream) Stream,convert(varchar(12),Birth_date,103) date,
acadmicyear,replace(imagepath,'null','') imagepath,convert(varchar,Admission_Date,103) Admission_Date,
convert(varchar,Self_Moblie_Number) as 'Contact',download_status
from tblbatchmaster b,tblcompanymaster d,tbladmissionfeemaster a,tblstudentmaster c,tblIdCard e
where a.batch_id=b.batch_id and a.Acadmic_Year ={1} and a.Acadmic_Year=d.CompanyCode and isnull(IsCancelled,0)=0  and 
a.applicant_type=convert(varchar,c.student_code) and 
a.batch_id=e.batch_id and a.Applicant_Type = convert(varchar,e.Student_Code) {2} and 
a.batch_id ={0} and a.batch_id=b.batch_id and Print_Status=1 and isnull(download_status,0)=1
order by BatchCode,a.Roll_Number", BatchId, HttpContext.Current.Session["Year"], condition);

            DataTable dtidcardDate = opration.GetTable4Command(selectstatement);

            dtidcardDate.Columns.Add("ImageByte", System.Type.GetType("System.Byte[]"));

            if (dtidcardDate.Rows.Count > 0)
            {
                for (int i = 0; i < dtidcardDate.Rows.Count; i++)
                {
                    if (IdTable == null || IdTable.Rows.Count == 0)
                    {
                        IdTable = new DataTable();
                        IdTable.Columns.Add("SrNo", typeof(string));
                        IdTable.Columns.Add("DateofAdmission", typeof(string));
                        IdTable.Columns.Add("Batch", typeof(string));
                        IdTable.Columns.Add("Batchfor", typeof(string));
                        IdTable.Columns.Add("Roll No", typeof(string));
                        IdTable.Columns.Add("Name", typeof(string));
                        IdTable.Columns.Add("Code", typeof(string));
                        IdTable.Columns.Add("ReceiptNo", typeof(string));
                        IdTable.Columns.Add("Photo", typeof(string));
                        IdTable.Columns.Add("DOB", typeof(string));
                        IdTable.Columns.Add("Contact", typeof(string));
                        IdTable.Columns.Add("BatchId", typeof(string));
                    }
                    IdTable.Rows.Add(Convert.ToString(dtidcardDate.Rows[i]["Sr No"]),
                            Convert.ToString(dtidcardDate.Rows[i]["Admission_Date"]),
                            Convert.ToString(dtidcardDate.Rows[i]["BatchCode"]),
                            Convert.ToString(dtidcardDate.Rows[i]["Batch_for"]),
                            Convert.ToString(dtidcardDate.Rows[i]["RN"]),
                            Convert.ToString(dtidcardDate.Rows[i]["Name"]),
                            Convert.ToString(dtidcardDate.Rows[i]["code"]),
                            Convert.ToString(dtidcardDate.Rows[i]["Receipt_No"]),
                            Convert.ToString(dtidcardDate.Rows[i]["imagepath"]),
                            Convert.ToString(dtidcardDate.Rows[i]["date"]),
                            Convert.ToString(dtidcardDate.Rows[i]["Contact"]),
                            Convert.ToString(dtidcardDate.Rows[i]["BatchId"]));
                }
            }

            HttpContext.Current.Session["IcardDetails"] = IdTable;

            if (dtidcardDate.Rows.Count > 0)
            {
                foreach (DataRow row in dtidcardDate.Rows)
                {
                    #region New

                    BusinessEntities bussiness = new BusinessEntities();
                    bussiness.StudentCode = Convert.ToString(row["Code"]);
                    bussiness.Division = Convert.ToString(row["division"]);
                    bussiness.Name = Convert.ToString(row["Name"]);
                    bussiness.Date = Convert.ToString(row["date"]);
                    bussiness.ReceiptNo = Convert.ToInt32(row["Receipt_No"]);

                    bussiness.Title = Convert.ToString(row["Admission_date"]);
                    bussiness.Semster = Convert.ToString(row["BatchCode"]);
                    bussiness.RollNumber = Convert.ToInt32(row["RN"]);
                    bussiness.MaxMarks = Convert.ToString(row["Contact"]);

                    bussiness.SrNo = Convert.ToInt32(row["BatchId"]);

                    if (Convert.ToString(row["imagepath"]) == "")
                    {
                        bussiness.ID = 0;
                    }
                    else
                    {
                        if (System.IO.File.Exists(HttpContext.Current.Server.MapPath(Convert.ToString(row["imagepath"]))))
                        {
                            bussiness.ID = 1;
                        }
                        else
                        {
                            bussiness.ID = 0;
                        }

                    }

                    bussiness.Status = "1";
                    //bussiness.status1 = "0";
                    ilist.Add(bussiness);

                    #endregion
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
    public static List<string> GetstudentCodeByClass(string surname, string Class)
    {
        List<string> ilist = new List<string>();
        OperationClass opration = new OperationClass();
        try
        {
            string selectstatment = string.Format(@"select distinct Applicant_type, a.SurName,a.Name,a.Father_Name,batchCode,a.batch_code,
Batch_for,class_name,Division,Roll_Number,GR_Number from tbladmissionfeemaster a,tblbatchmaster c where a.batch_code=c.batchcode and a.class_name=c.batch_for and a.acadmic_year={0} 
and rtrim(ltrim(lower(a.applicant_type)))!='new' and (lower(a.surname) like '%{1}%' or lower(a.name) like '%{1}%' or rtrim(ltrim(lower(a.applicant_type))) like'%{1}%') order by batchCode",
Convert.ToInt32(HttpContext.Current.Session["Year"]), surname, Class);

            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                {
                    ilist.Add(Convert.ToString(rows["Applicant_type"]) + "  |  " +
                        Convert.ToString(rows["SurName"]).ToUpper() + "  |  " +
                        Convert.ToString(rows["Name"]).ToUpper() + "  |  " + Convert.ToString(rows["Father_Name"]).ToUpper() + "  |  " +
                        Convert.ToString(rows["batchCode"]).ToUpper() + "  |  " + Convert.ToString(rows["batch_code"]).ToUpper() + "  |  " +
                        Convert.ToString(rows["Batch_for"]).ToUpper() + "  |  " + Convert.ToString(rows["class_name"]).ToUpper() + "  |  " +
                        Convert.ToString(rows["division"]).ToUpper() + "|" +
                        Convert.ToString(rows["Roll_Number"]).ToUpper() + "  |  " + Convert.ToString(rows["GR_Number"]).ToUpper() + "  |  ");
                }
            }
        }
        catch (Exception ex)
        {
        }
        return ilist;
    }

    [WebMethod]
    public static List<BusinessEntities> GetstudentCodeByClassOnEnter(string surname, string Class)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            string selectstatment = string.Format(@"select distinct Applicant_type, a.SurName,a.Name,a.Father_Name,batchCode,a.batch_id,Batch_for,
Divison,class from tbladmissionfeemaster a,tblbatchmaster c where a.batch_id=c.batch_id and a.acadmic_year={0} and 
rtrim(ltrim(lower(a.applicant_type)))!='new' and (lower(a.Applicant_type) like '{1}') and class  in ({2}) order by batchCode",
Convert.ToInt32(HttpContext.Current.Session["Year"]), surname, Class);

            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                {
                    BusinessEntities business = new BusinessEntities();
                    business.StudentCode = Convert.ToString(rows["Applicant_type"]);
                    business.SurName = Convert.ToString(rows["SurName"]).ToUpper();
                    business.Name = Convert.ToString(rows["Name"]).ToUpper();
                    business.FatherName = Convert.ToString(rows["Father_Name"]).ToUpper();
                    business.BatchCode = Convert.ToString(rows["batchCode"]).ToUpper();
                    business.BatchID = Convert.ToInt32(rows["batch_id"]);
                    business.BatchFor = Convert.ToString(rows["Batch_for"]).ToUpper();
                    business.Division = Convert.ToString(rows["Divison"]).ToUpper();
                    business.Class = Convert.ToInt32(rows["class"]);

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
    public static string ViewFile(string batch)
    {
        string strmsg = "Error";
        bool batchceck = true;

        if (batch == "1")
            batchceck = true;
        else
            batchceck = false;

        try
        {
            OperationClass operation = new OperationClass();
            DataTable dtadmission = (DataTable)HttpContext.Current.Session["IcardDetails"];
            //    operation.createhtml(dtadmission, "PaidExamFeeRegister", "Paid Exam Fee Register", 3);
            //createhtml(dtadmission, "EnrollmentFeeReport", "ID Card Report", 0, batchceck);
            CreateHTMLFileStudent(dtadmission, "ID_Card_Report");

        }
        catch (Exception ex)
        {

            throw;
        }

        return strmsg;

    }

    public static void createhtml(DataTable dt, string FileName, string HearderName, Int32 MinusColumn, bool batchceck)
    {

        try
        {
            StringBuilder sb = new StringBuilder();

            sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            sb.Append("<font style='font-size:10.0pt; font-family:Calibri;'>");
            sb.Append("<BR><BR><BR>");

            string batchcode = "";
            if (!batchceck)
            {
                if (dt.Columns.Contains("Batch"))
                {
                    batchcode = Convert.ToString(dt.Rows[0]["Batch"]);
                    dt.Columns.Remove("Batch");
                }
            }

            sb.Append("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; background:white;'> <TR style='border:1px solid black;'>");

            Int32 columncount = dt.Columns.Count - MinusColumn;
            if (dt.Rows.Count <= 65536)
            {
                sb.Append("<TD style='border:1px solid black;' colspan='" + columncount + "'>");
                OperationClass operation = new OperationClass();
                string CollegeName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");
                // sb.Append("<table><tr><td align='center' style='colour:#ffffff; border:1px solid black;'><img style=' width:80px; height:80px;' src=\"" + operation.MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/BaratMata_hs1.png")) + "\"/></td><td><font size='5px'>" + CollegeName + "</font></td></tr></table>");
                sb.Append("<div align='center' style='width:100%; color:black; border:1px solid black;'><font size='5px'>" + HearderName + "</font></div>");
                sb.Append("</td></TR>");
                if (!batchceck)
                {
                    sb.Append(@"<tr><td align='center' colspan='" + columncount + "'> <div align='center' style='width:100%; color:black; border:1px solid black;'><font size='5px'> Batch Code:" + batchcode + "</font>&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;<font size='5px'>Acadmic Year:" + HttpContext.Current.Session["acadmicyear"] + "</font></div></td></tr>");
                }



                sb.Append("<tr style='border:1px solid black;'>");
                for (Int32 z = 0; z < columncount; z++)
                {
                    sb.Append("<Td style='border:1px solid black;'>");
                    sb.Append("<B>");
                    sb.Append(dt.Columns[z].ColumnName);
                    sb.Append("</B>");
                    sb.Append("</Td>");
                }
                sb.Append("</TR>");

                int y;
                int os = 26;


                #region foreach
                foreach (DataRow row in dt.Rows)
                {
                    sb.Append("<TR style='border:1px solid black;'>");
                    for (int i = 0; i <= columncount - 1; i++)
                    {
                        if (!batchceck)
                        {
                            if (i != 7)
                            {
                                sb.Append("<Td style='border:1px solid black;'>");
                                sb.Append(row[i].ToString());
                                sb.Append("</Td>");
                            }
                            else
                            {
                                if (Convert.ToString(row[i].ToString()) != null && Convert.ToString(row[i].ToString()) != "")
                                {
                                    if (System.IO.File.Exists(HttpContext.Current.Server.MapPath(Convert.ToString(row[i].ToString()))))
                                    {
                                        //  sb.Append("<Td style='border:1px solid black;'><img style=' width:80px; height:80px;' src=\"" + operation.MakeImageSrcData(HttpContext.Current.Server.MapPath(row[i].ToString())) + "\"/></Td>");
                                    }
                                    else
                                    {
                                        sb.Append("<Td style='border:1px solid black;'><img style=' width:80px; height:80px;'/></Td>");
                                    }
                                }
                                else
                                {
                                    sb.Append("<Td style='border:1px solid black;'><img style=' width:80px; height:80px;'/></Td>");
                                }
                            }
                        }
                        else
                        {
                            if (i != 8)
                            {
                                sb.Append("<Td style='border:1px solid black;'>");
                                sb.Append(row[i].ToString());
                                sb.Append("</Td>");
                            }
                            else
                            {
                                if (Convert.ToString(row[i].ToString()) != null && Convert.ToString(row[i].ToString()) != "")
                                {
                                    if (System.IO.File.Exists(HttpContext.Current.Server.MapPath(Convert.ToString(row[i].ToString()))))
                                    {
                                        // sb.Append("<Td style='border:1px solid black;'><img style=' width:80px; height:80px;' src=\"" + operation.MakeImageSrcData(HttpContext.Current.Server.MapPath(row[i].ToString())) + "\"/></Td>");
                                    }
                                    else
                                    {
                                        sb.Append("<Td style='border:1px solid black;'><img style=' width:80px; height:80px;'/></Td>");
                                    }
                                }
                                else
                                {
                                    sb.Append("<Td style='border:1px solid black;'><img style=' width:80px; height:80px;'/></Td>");
                                }
                            }
                        }
                    }
                    sb.Append("</TR>");
                }
                #endregion

            }
            sb.Append("</Table>");
            sb.Append("</font>");

            if (!Directory.Exists(HttpContext.Current.Server.MapPath("../reportfiles/Admin/")))
                Directory.CreateDirectory(HttpContext.Current.Server.MapPath("../reportfiles/Admin/"));

            FileInfo ff1 = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/Admin/") + FileName + ".html");
            if (ff1.Exists)
                ff1.Delete();
            StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/Admin/") + FileName + ".html", false);
            sw.WriteLine(sb);
            sw.Close();
            sb = null;


        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    public static string CreateHTMLFileStudent(DataTable dt, string FileName)
    {
        Int32 i = 0;
        OperationClass operation = new OperationClass();
        try
        {
            string dataLogo = "";
            if (!Directory.Exists(HttpContext.Current.Server.MapPath("../reportfiles/")))
                Directory.CreateDirectory(HttpContext.Current.Server.MapPath("../reportfiles/"));
            FileInfo ff = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/" + FileName + ".html"));
            if (ff.Exists)
                ff.Delete();

            string schoolName = string.Format(@"select upper(companyname) companyname from tblcompanymaster where isselected=1");
            string name = operation.ExecuteScalar4Command(schoolName);
            string schoolAddress = string.Format(@"select address from tblcompanymaster where isselected=1");
            string address = operation.ExecuteScalar4Command(schoolAddress);
            StringBuilder sb = new StringBuilder();
            DataTable dtGetWorkingDay = new DataTable();

            DataView dvV = new DataView(dt);
            //DataTable dtfiler = dvV.ToTable(true, "Code", "Name", "Roll No");
            DataTable dtfiler = dvV.ToTable(true, "Code", "Name", "Roll No", "BatchId");



            sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            sb.Append("<head>");
            sb.Append("<style type='text/css'>  .outertabletoptd  { text-align: center; border: solid 1px; border-color:#000000; border-left:0; } ");
            sb.Append(" .signborder { border:solid 1px; text-align: center; border-bottom:0; border-right:0;}");
            sb.Append(" .rightborder  { border-right:solid 1px; text-align: center; }");
            sb.Append(" .bottomborder  { border-bottom:solid 1px; text-align: center; }");
            sb.Append(" .bottomtopborder  { border-bottom:solid 1px; border-top:solid 1px; text-align: center; }");
            sb.Append(" .righttopborder  { border-top:solid 1px; border-right:solid 1px; text-align: center; }");
            sb.Append(" .startborder  { border-top:solid 1px; border-right:0; text-align: center; border-left: }");
            sb.Append(" .topborder  { border-top:solid 1px; text-align: center; }");
            sb.Append(" .leftborder  { border-left:solid 1px; text-align: center; }");
            sb.Append(" .lefttopborder  { border-left:solid 1px; border-top:solid 1px; text-align: center; }");
            sb.Append(" .leftbottomborder  { border-left:solid 1px; border-bottom:solid 1px;  text-align: center; }");
            sb.Append(" .leftbottomtopborder  { border-left:solid 1px; border-bottom:solid 1px; border-top:solid 1px;  text-align: center; }");
            sb.Append(" .leftbottomrightborder  { border-left:solid 1px;border-right:solid 1px;border-top:solid 1px;  text-align: center; }");
            sb.Append(" .zerorightborder  { border:solid 1px; }");
            sb.Append("div { border-top:solid 1px; border-bottom:solid 1px;  }");

            sb.Append("</style>");
            sb.Append("</head>");
            sb.Append("<div style='font-size:8.0pt; font-family:Calibri; border: solid 1px;'>");
            sb.Append("<table cellSpacing='0' cellPadding='2' style='font-size:30.0pt; font-family:Lucida Fax; width:100%;'>");
            sb.Append("<tr>");
            sb.Append("<td rowspan='3' style='text-align:left; width:15%;' >");
            sb.Append("<img style='width:90px;height:95px;' src=\"" + operation.MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/Picture3.png")) + "\"/></td>");
            sb.Append("<td style='font-family:Lucida Fax; font-size:14pt; text-align:center;'>" + name + "</td>");
            sb.Append("</tr>");
            sb.Append("<tr><td style='font-family:Lucida Fax; font-size:10pt; text-align:center;'  >" + address + "</td></tr>");
            sb.Append("</table>");
            sb.Append("<center><font size='5px';family='calibri'>ID CARD LIST</font></center>");
            sb.Append("<div>");
            sb.Append("<table cellSpacing='0' cellPadding='2' style='font-size:11.0pt; font-family:Calibri; width:100%;'>");
            sb.Append("<tr>");
            sb.Append("<td style=' width:5%' class='rightborder'><b>Sr No.</b></td>");
            sb.Append("<td style=' width:5%' class='rightborder' ><b>Date Of Admission</b></td>");
            sb.Append("<td style=' width:10%' class='rightborder'><b>Batch</b></td>");
            sb.Append("<td style=' width:5%'  class='rightborder'><b>Roll No</b></td>");
            sb.Append("<td style=' width:25%' class='rightborder' ><b>Name</b></td>");
            sb.Append("<td style=' width:5%' class='rightborder'><b>Code</b></td>");
            sb.Append("<td style=' width:5%' class='rightborder'><b>Receipt No</b></td>");
            sb.Append("<td style=' width:10%' class='rightborder'><b>Photo</b></td>");
            sb.Append("<td style=' width:10%' class='rightborder'><b>DOB</b></td>");
            sb.Append("<td style=' width:20%' class='rightborder'><b>Contact</b></td>");
            sb.Append("</tr>");

            int y, m = 10;
            int os = 9;

            for (y = 0; y < dtfiler.Rows.Count; y++)
            {

                //DataView dvdetails = new DataView(dt, "Code=" + Convert.ToString(dtfiler.Rows[y][0])+" ","", DataViewRowState.CurrentRows);
                DataView dvdetails = new DataView(dt, "[Roll No]=" + Convert.ToString(dtfiler.Rows[y][2]) + " and Batch='" + Convert.ToString(dtfiler.Rows[y][3]) + "'", "", DataViewRowState.CurrentRows);
                DataTable dtnew = dvdetails.ToTable();

                if (y >= os)
                {
                    if (y == os)
                    {
                        sb.Append("<div style='font-size:8.0pt; font-family:Calibri; border: solid 1px;'>");
                        sb.Append("<table cellSpacing='0' cellPadding='2' style='font-size:30.0pt; font-family:Lucida Fax; width:100%;'>");
                        sb.Append("<tr>");
                        sb.Append("<td rowspan='3' style='text-align:left; width:15%;'>");
                        sb.Append("<img style='width:90px;height:95px;' src=\"" + operation.MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/Picture3.png")) + "\"/></td>");
                        sb.Append("<td style='font-family:Lucida Fax; font-size:14pt; text-align:center;'>" + name + "</td>");
                        sb.Append("</tr>");
                        sb.Append("<tr><td style='font-family:Lucida Fax; font-size:10pt; text-align:center;'  >" + address + "</td></tr>");
                        sb.Append("</table>");
                        sb.Append("<center><font size='5px';family='calibri'>ID CARD LIST</font></center>");
                        sb.Append("<div>");

                        sb.Append("<table cellSpacing='0' cellPadding='2' style='font-size:11.0pt; font-family:Calibri; width:100%;'>");

                        os = os + 9;
                        sb.Append("<tr>");
                        sb.Append("<td style=' width:5%' class='rightborder'><b>Sr No.</b></td>");
                        sb.Append("<td style=' width:5%' class='rightborder' ><b>Date Of Admission</b></td>");
                        sb.Append("<td style=' width:10%' class='rightborder'><b>Batch</b></td>");
                        sb.Append("<td style=' width:5%'  class='rightborder'><b>Roll No</b></td>");
                        sb.Append("<td style=' width:25%' class='rightborder' ><b>Name</b></td>");
                        sb.Append("<td style=' width:5%' class='rightborder'><b>Code</b></td>");
                        sb.Append("<td style=' width:5%' class='rightborder'><b>Receipt No</b></td>");
                        sb.Append("<td style=' width:10%' class='rightborder'><b>Photo</b></td>");
                        sb.Append("<td style=' width:10%' class='rightborder'><b>DOB</b></td>");
                        sb.Append("<td style=' width:20%' class='rightborder'><b>Contact</b></td>");
                        sb.Append("</tr>");

                        sb.Append("<tr>");
                        sb.Append("<td style=' width:5%;text-align:center;' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["SrNo"]).ToUpper() + "</td>");
                        sb.Append("<td style=' width:5%;text-align:center;' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["DateofAdmission"]).ToUpper() + "</td>");
                        sb.Append("<td style=' width:10%;text-align:center;' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["Batch"]).ToUpper() + "</td>");
                        sb.Append("<td style=' width:5%;text-align:center;' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["Roll No"]).ToUpper() + "</td>");
                        sb.Append("<td style=' width:25%;text-align:left;' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["Name"]).ToUpper() + "</td>");
                        sb.Append("<td style=' width:5%;text-align:left;' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["Code"]).ToUpper() + "</td>");
                        sb.Append("<td style=' width:5%;text-align:left;' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["ReceiptNo"]).ToUpper() + "</td>");
                        if (System.IO.File.Exists(HttpContext.Current.Server.MapPath(Convert.ToString(dtnew.Rows[0]["Photo"]))))
                        {
                            sb.Append("<td style='width:10%; border:1px solid black;'><img style=' width:80px; height:80px;' src=\"" + operation.MakeImageSrcData(HttpContext.Current.Server.MapPath(Convert.ToString(dtnew.Rows[0]["Photo"]))) + "\"/></td>");
                        }
                        else
                        {
                            sb.Append("<td style='width:10%; border:1px solid black;'><img style=' width:80px; height:80px;'/></td>");
                        }

                        sb.Append("<td style=' width:10%;text-align:left;' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["DOB"]).ToUpper() + "</td>");
                        sb.Append("<td style=' width:20%;text-align:left;' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["Contact"]) + "</td>");
                        sb.Append("</tr>");
                    }
                    if ((y + 1) == dtfiler.Rows.Count)
                    {
                        sb.Append("<tr>");
                        sb.Append("<td style=' width:5%;text-align:center;' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["SrNo"]).ToUpper() + "</td>");
                        sb.Append("<td style=' width:5%;text-align:center;' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["DateofAdmission"]).ToUpper() + "</td>");
                        sb.Append("<td style=' width:10%;text-align:center;' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["Batch"]).ToUpper() + "</td>");
                        sb.Append("<td style=' width:5%;text-align:center;' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["Roll No"]).ToUpper() + "</td>");
                        sb.Append("<td style=' width:25%;text-align:left;' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["Name"]).ToUpper() + "</td>");
                        sb.Append("<td style=' width:5%;text-align:left;' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["Code"]).ToUpper() + "</td>");
                        sb.Append("<td style=' width:5%;text-align:left;' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["ReceiptNo"]).ToUpper() + "</td>");
                        if (System.IO.File.Exists(HttpContext.Current.Server.MapPath(Convert.ToString(dtnew.Rows[0]["Photo"]))))
                        {
                            sb.Append("<td style='width:10%;border:1px solid black;'><img style=' width:80px; height:80px;' src=\"" + operation.MakeImageSrcData(HttpContext.Current.Server.MapPath(Convert.ToString(dtnew.Rows[0]["Photo"]))) + "\"/></td>");
                        }
                        else
                        {
                            sb.Append("<td style='width:10%;border:1px solid black;'><img style=' width:80px; height:80px;'/></td>");
                        }

                        sb.Append("<td style=' width:10%;text-align:left;' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["DOB"]).ToUpper() + "</td>");
                        sb.Append("<td style=' width:20%;text-align:left;' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["Contact"]) + "</td>");
                        sb.Append("</tr>");


                    }
                }
                else
                {
                    sb.Append("<tr>");
                    sb.Append("<td style=' width:5%;text-align:center;' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["SrNo"]).ToUpper() + "</td>");
                    sb.Append("<td style=' width:5%;text-align:center;' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["DateofAdmission"]).ToUpper() + "</td>");
                    sb.Append("<td style=' width:10%;text-align:center;' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["Batch"]).ToUpper() + "</td>");
                    sb.Append("<td style=' width:5%;text-align:center;' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["Roll No"]).ToUpper() + "</td>");
                    sb.Append("<td style=' width:25%;text-align:left;' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["Name"]).ToUpper() + "</td>");
                    sb.Append("<td style=' width:5%;text-align:left;' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["Code"]).ToUpper() + "</td>");
                    sb.Append("<td style=' width:5%;text-align:left;' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["ReceiptNo"]).ToUpper() + "</td>");
                    if (System.IO.File.Exists(HttpContext.Current.Server.MapPath(Convert.ToString(dtnew.Rows[0]["Photo"]))))
                    {
                        sb.Append("<td style='width:10%;border:1px solid black;'><img style=' width:80px; height:80px;' src=\"" + operation.MakeImageSrcData(HttpContext.Current.Server.MapPath(Convert.ToString(dtnew.Rows[0]["Photo"]))) + "\"/></td>");
                    }
                    else
                    {
                        sb.Append("<td style='width:10%;border:1px solid black;'><img style=' width:80px; height:80px;'/></td>");
                    }
                    sb.Append("<td style=' width:10%;text-align:left;' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["DOB"]).ToUpper() + "</td>");
                    sb.Append("<td style=' width:20%;text-align:left;' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["Contact"]) + "</td>");
                    sb.Append("</tr>");
                    if (os - (y + 1) == 0)
                    {
                        sb.Append("</table>");
                        sb.Append("</div>");
                        sb.Append("</div>");
                        if (dtfiler.Rows.Count > m)
                            sb.Append("<p style='page-break-after:always'></p>");

                    }
                }
            }

            if (os - (y + 1) != 0)
            {
                sb.Append("</table>");
                sb.Append("</div>");
                sb.Append("</div>");
            }
            using (StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + FileName + ".html", false))
            {
                sw.WriteLine(sb);
                sw.Close();
                sb = null;
            }
        }
        catch (Exception m)
        {

        }
        return FileName + ".html";
    }

    [WebMethod]
    public static string getIDCard(List<string> ilist)
    {
        string str = "a";
        string condition = "";
        string getstudstatement = "";
        DataTable dt_f;
        OperationClass operation = new OperationClass();

        try
        {
            //string[] stud1 = ilist[3].Split('/');
            //string[] stud2 = ilist[4].Split('/');

            string[] stud2 = ilist[3].Split('/');
            string[] stud1 = ilist[4].Split('/');

            int Print_Status = 0;
            int duplicate_status = 0;
            int download_status = 0;

            if (stud1.Length > 0)
            {
                if (stud1[0] != "")
                {
                    if (stud1.Length == 1)
                    {
                        condition = string.Format("and Convert(varchar,a.applicant_type)='{0}'", Convert.ToString(stud1[0]));
                    }
                    else
                    {
                        condition = string.Format("and a.applicant_type in ('{0}')", string.Join("','", stud1));

                    }
                    Print_Status = 1;
                }
            }

            if (stud2.Length > 0 )
            {
                if (stud2[0] != "")
                {
                    duplicate_status = 1;
                }
            }


            if (stud1.Length > 0 && stud1[0] != "")
            {
                for (int i = 0; i < stud1.Length; i++)
                {
                    string selectstatement = string.Format(@"
                    if not exists(select * from tblIDCard where student_code={0} and acadmic_year={4} and batch_id='{1}' and class_Name='{6}'and Division='{7}')
                    begin insert into tblIDCard(student_code,batch_id,Print_Status,duplicate_status,acadmic_year,created_on,created_by,class_Name, Division,type) 
                    values({0},'{1}',{2},{3},{4},getdate(),{5},'{6}','{7}',{8})
                    select 100
                    end else begin select 10
                    end", stud1[i], ilist[1], Print_Status, duplicate_status, HttpContext.Current.Session["Year"], HttpContext.Current.Session["UserID"], ilist[7], ilist[8],ilist[9]);

                    string str1 = operation.ExecuteScalar4Command(selectstatement);
                }
            }

            getstudstatement = string.Format(@"select ROW_NUMBER() OVER(ORDER BY a.Roll_Number) AS SrNo,
a.Roll_Number 'Roll No',upper(a.Division)+ ' - ' +case when len(a.Roll_Number)=1 then '0'+
convert(varchar,a.Roll_Number) 
else  convert(varchar,a.Roll_Number) end division,case when a.Applicant_type ='NEW' then a.Applicant_type else 
Convert(varchar,c.Student_Code) end code,
upper(a.Name) +' '+upper(substring(a.Father_Name,1,1)) + ' '+upper(a.Surname) as 
'Name' ,Receipt_No ReceiptNo,c.Gr_number,upper(BatchCode) BatchCode,upper(Batch_for) Batch_for,a.Batch_Code 'BatchId',
upper(b.batch_for) Stream,
convert(varchar(12),Birth_date,103) DOB,acadmicyear,replace(imagepath,'null','') Photo,
convert(varchar,Admission_Date,103) DateofAdmission,
convert(varchar,Self_Moblie_Number) as 'Contact',Print_Status,duplicate_status
from tbladmissionfeemaster a,tblbatchmaster b,tblstudentmaster c,tblIDCard e,tblcompanymaster d
where 
isnull(a.iscancelled,0)=0 and a.batch_code=b.batchcode and a.class_name=b.batch_for  {2} and a.acadmic_year={1} and 
a.applicant_type=convert(varchar,c.student_code)
and a.Acadmic_Year=d.CompanyCode
and a.batch_code=e.batch_id and a.Applicant_Type = convert(varchar,e.Student_Code) 
order by a.roll_number asc",
string.Join(", ", stud1), Convert.ToInt32(HttpContext.Current.Session["Year"]), condition);

            dt_f = operation.GetTable4Command(getstudstatement);

             HttpContext.Current.Session["PrintForIDCard"] = dt_f;

            DataTable dtadmission = (DataTable)HttpContext.Current.Session["PrintForIDCard"];
            CreateHTMLFileForIDCardPrint(dtadmission, "ID_Card_Report");


        }
        catch (Exception ex)
        {

        }

        return str;
    }

    public static string CreateHTMLFileForIDCardPrint(DataTable dt, string FileName)
    {
        Int32 i = 0;
        OperationClass operation = new OperationClass();
        try
        {
            string dataLogo = "";
            if (!Directory.Exists(HttpContext.Current.Server.MapPath("../reportfiles/")))
                Directory.CreateDirectory(HttpContext.Current.Server.MapPath("../reportfiles/"));
            FileInfo ff = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/" + FileName + ".html"));
            if (ff.Exists)
                ff.Delete();

            string schoolName = string.Format(@"select upper(companyname) companyname from tblcompanymaster where isselected=1");
            string name = operation.ExecuteScalar4Command(schoolName);
            string schoolAddress = string.Format(@"select address from tblcompanymaster where isselected=1");
            string address = operation.ExecuteScalar4Command(schoolAddress);
            StringBuilder sb = new StringBuilder();
            DataTable dtGetWorkingDay = new DataTable();

            DataView dvV = new DataView(dt);
            //DataTable dtfiler = dvV.ToTable(true, "Code", "Name", "Roll No");
            DataTable dtfiler = dvV.ToTable(true, "Code", "Name", "Roll No", "BatchId");

            sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            sb.Append("<head>");
            sb.Append("<style type='text/css'>  .outertabletoptd  { text-align: center; border: solid 1px; border-color:#000000; border-left:0; } ");
            sb.Append(" .signborder { border:solid 1px; text-align: center; border-bottom:0; border-right:0;}");
            sb.Append(" .rightborder  { border-right:solid 1px; text-align: center; }");
            sb.Append(" .bottomborder  { border-bottom:solid 1px; text-align: center; }");
            sb.Append(" .bottomtopborder  { border-bottom:solid 1px; border-top:solid 1px; text-align: center; }");
            sb.Append(" .righttopborder  { border-top:solid 1px; border-right:solid 1px; text-align: center; }");
            sb.Append(" .startborder  { border-top:solid 1px; border-right:0; text-align: center; border-left: }");
            sb.Append(" .topborder  { border-top:solid 1px; text-align: center; }");
            sb.Append(" .leftborder  { border-left:solid 1px; text-align: center; }");
            sb.Append(" .lefttopborder  { border-left:solid 1px; border-top:solid 1px; text-align: center; }");
            sb.Append(" .leftbottomborder  { border-left:solid 1px; border-bottom:solid 1px;  text-align: center; }");
            sb.Append(" .leftbottomtopborder  { border-left:solid 1px; border-bottom:solid 1px; border-top:solid 1px;  text-align: center; }");
            sb.Append(" .leftbottomrightborder  { border-left:solid 1px;border-right:solid 1px;border-top:solid 1px;  text-align: center; }");
            sb.Append(" .zerorightborder  { border:solid 1px; }");
            sb.Append("div { border-top:solid 1px; border-bottom:solid 1px;  }");

            sb.Append("</style>");
            sb.Append("</head>");
            sb.Append("<div style='font-size:8.0pt; font-family:Calibri; border: solid 1px;'>");
            sb.Append("<table cellSpacing='0' cellPadding='2' style='font-size:30.0pt; font-family:Lucida Fax; width:100%;'>");
            sb.Append("<tr>");
            //sb.Append("<td rowspan='3' style='text-align:left; width:15%; display: table-header-group;' >");
            sb.Append("<td rowspan='3' style='text-align:left; width:15%;' >");
            //  sb.Append("<img style='width:90px;height:95px;' src=\"" + operation.MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/BaratMata_hs1.png")) + "\"/></td>");
            sb.Append("<td style='font-family:Lucida Fax; font-size:14pt; text-align:center;'>" + name + "</td>");
            //sb.Append("<td rowspan='3' style='text-align:left; width:15%;'></td>");
            sb.Append("</tr>");
            sb.Append("<tr><td style='font-family:Lucida Fax; font-size:10pt; text-align:center;'  >" + address + "</td></tr>");
            //sb.Append("<tr><td style='font-family:Lucida Fax; font-size:12pt; text-align:center;' >&nbsp;</td></tr>");
            sb.Append("</table>");
            sb.Append("<center><font size='5px';family='calibri'>ID CARD LIST</font></center>");
            sb.Append("<div>");
            sb.Append("<table cellSpacing='0' cellPadding='2' style='font-size:11.0pt; font-family:Calibri; width:100%;'>");
            sb.Append("<tr>");
            sb.Append("<td style=' width:5%' class='rightborder'><b>Sr No.</b></td>");
            sb.Append("<td style=' width:5%' class='rightborder' ><b>Date Of Admission</b></td>");
            sb.Append("<td style=' width:10%' class='rightborder'><b>Batch</b></td>");
            sb.Append("<td style=' width:5%'  class='rightborder'><b>Roll No</b></td>");
            sb.Append("<td style=' width:25%' class='rightborder' ><b>Name</b></td>");
            sb.Append("<td style=' width:5%' class='rightborder'><b>Code</b></td>");
            sb.Append("<td style=' width:5%' class='rightborder'><b>Receipt No</b></td>");
            sb.Append("<td style=' width:10%' class='rightborder'><b>Photo</b></td>");
            sb.Append("<td style=' width:10%' class='rightborder'><b>DOB</b></td>");
            sb.Append("<td style=' width:20%' class='rightborder'><b>Contact</b></td>");
            sb.Append("</tr>");

            int y, m = 10;
            int os = 9;

            for (y = 0; y < dtfiler.Rows.Count; y++)
            {
                //DataView dvdetails = new DataView(dt, "Code=" + Convert.ToString(dtfiler.Rows[y][0]), "", DataViewRowState.CurrentRows);
                DataView dvdetails = new DataView(dt, "[Roll No]=" + Convert.ToString(dtfiler.Rows[y][2]) + " and BatchId='" + Convert.ToString(dtfiler.Rows[y][3]) + "'", "", DataViewRowState.CurrentRows);
                DataTable dtnew = dvdetails.ToTable();
                if (y >= os)
                {
                    if (y == os)
                    {
                        sb.Append("<div style='font-size:8.0pt; font-family:Calibri; border: solid 1px;'>");
                        sb.Append("<table cellSpacing='0' cellPadding='2' style='font-size:30.0pt; font-family:Lucida Fax; width:100%;'>");
                        sb.Append("<tr>");
                        sb.Append("<td rowspan='3' style='text-align:left; width:15%;>");
                        //   sb.Append("<img style='width:90px;height:95px;' src=\"" + operation.MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/BaratMata_hs1.png")) + "\"/></td>");
                        sb.Append("<td style='font-family:Lucida Fax; font-size:14pt; text-align:center;'>" + name + "</td>");
                        sb.Append("</tr>");
                        sb.Append("<tr><td style='font-family:Lucida Fax; font-size:10pt; text-align:center;'  >" + address + "</td></tr>");
                        sb.Append("</table>");
                        sb.Append("<center><font size='5px';family='calibri'>ID CARD LIST</font></center>");
                        sb.Append("<div>");

                        sb.Append("<table cellSpacing='0' cellPadding='2' style='font-size:11.0pt; font-family:Calibri; width:100%;'>");

                        os = os + 9;
                        sb.Append("<tr>");
                        sb.Append("<td style=' width:5%' class='rightborder'><b>Sr No.</b></td>");
                        sb.Append("<td style=' width:5%' class='rightborder' ><b>Date Of Admission</b></td>");
                        sb.Append("<td style=' width:10%' class='rightborder'><b>Batch</b></td>");
                        sb.Append("<td style=' width:5%'  class='rightborder'><b>Roll No</b></td>");
                        sb.Append("<td style=' width:25%' class='rightborder' ><b>Name</b></td>");
                        sb.Append("<td style=' width:5%' class='rightborder'><b>Code</b></td>");
                        sb.Append("<td style=' width:5%' class='rightborder'><b>Receipt No</b></td>");
                        sb.Append("<td style=' width:10%' class='rightborder'><b>Photo</b></td>");
                        sb.Append("<td style=' width:10%' class='rightborder'><b>DOB</b></td>");
                        sb.Append("<td style=' width:20%' class='rightborder'><b>Contact</b></td>");
                        sb.Append("</tr>");

                        sb.Append("<tr>");
                        sb.Append("<td style=' width:5%;text-align:center;' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["SrNo"]).ToUpper() + "</td>");
                        sb.Append("<td style=' width:5%;text-align:center;' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["DateofAdmission"]).ToUpper() + "</td>");
                        sb.Append("<td style=' width:10%;text-align:center;' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["BatchCode"]).ToUpper() + "</td>");
                        sb.Append("<td style=' width:5%;text-align:center;' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["Roll No"]).ToUpper() + "</td>");
                        sb.Append("<td style=' width:25%;text-align:left;' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["Name"]).ToUpper() + "</td>");
                        sb.Append("<td style=' width:5%;text-align:left;' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["Code"]).ToUpper() + "</td>");
                        sb.Append("<td style=' width:5%;text-align:left;' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["ReceiptNo"]).ToUpper() + "</td>");
                        if (System.IO.File.Exists(HttpContext.Current.Server.MapPath(Convert.ToString(dtnew.Rows[0]["Photo"]))))
                        {
                            sb.Append("<td style='width:10%; border:1px solid black;'><img style=' width:80px; height:80px;' src=\"" + operation.MakeImageSrcData(HttpContext.Current.Server.MapPath(Convert.ToString(dtnew.Rows[0]["Photo"]))) + "\"/></td>");
                        }
                        else
                        {
                            sb.Append("<td style='width:10%; border:1px solid black;'><img style=' width:80px; height:80px;'/></td>");
                        }

                        sb.Append("<td style=' width:10%;text-align:left;' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["DOB"]).ToUpper() + "</td>");
                        sb.Append("<td style=' width:20%;text-align:left;' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["Contact"]) + "</td>");
                        sb.Append("</tr>");
                    }
                    if ((y + 1) == dtfiler.Rows.Count)
                    {
                        sb.Append("<tr>");
                        sb.Append("<td style=' width:5%;text-align:center;' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["SrNo"]).ToUpper() + "</td>");
                        sb.Append("<td style=' width:5%;text-align:center;' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["DateofAdmission"]).ToUpper() + "</td>");
                        sb.Append("<td style=' width:10%;text-align:center;' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["BatchCode"]).ToUpper() + "</td>");
                        sb.Append("<td style=' width:5%;text-align:center;' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["Roll No"]).ToUpper() + "</td>");
                        sb.Append("<td style=' width:25%;text-align:left;' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["Name"]).ToUpper() + "</td>");
                        sb.Append("<td style=' width:5%;text-align:left;' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["Code"]).ToUpper() + "</td>");
                        sb.Append("<td style=' width:5%;text-align:left;' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["ReceiptNo"]).ToUpper() + "</td>");
                        if (System.IO.File.Exists(HttpContext.Current.Server.MapPath(Convert.ToString(dtnew.Rows[0]["Photo"]))))
                        {
                            sb.Append("<td style='width:10%;border:1px solid black;'><img style=' width:80px; height:80px;' src=\"" + operation.MakeImageSrcData(HttpContext.Current.Server.MapPath(Convert.ToString(dtnew.Rows[0]["Photo"]))) + "\"/></td>");
                        }
                        else
                        {
                            sb.Append("<td style='width:10%;border:1px solid black;'><img style=' width:80px; height:80px;'/></td>");
                        }

                        sb.Append("<td style=' width:10%;text-align:left;' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["DOB"]).ToUpper() + "</td>");
                        sb.Append("<td style=' width:20%;text-align:left;' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["Contact"]) + "</td>");
                        sb.Append("</tr>");


                    }
                }
                else
                {
                    sb.Append("<tr>");
                    sb.Append("<td style=' width:5%;text-align:center;' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["SrNo"]).ToUpper() + "</td>");
                    sb.Append("<td style=' width:5%;text-align:center;' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["DateofAdmission"]).ToUpper() + "</td>");
                    sb.Append("<td style=' width:10%;text-align:center;' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["BatchCode"]).ToUpper() + "</td>");
                    sb.Append("<td style=' width:5%;text-align:center;' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["Roll No"]).ToUpper() + "</td>");
                    sb.Append("<td style=' width:25%;text-align:left;' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["Name"]).ToUpper() + "</td>");
                    sb.Append("<td style=' width:5%;text-align:left;' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["Code"]).ToUpper() + "</td>");
                    sb.Append("<td style=' width:5%;text-align:left;' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["ReceiptNo"]).ToUpper() + "</td>");
                    if (System.IO.File.Exists(HttpContext.Current.Server.MapPath(Convert.ToString(dtnew.Rows[0]["Photo"]))))
                    {
                        sb.Append("<td style='width:10%;border:1px solid black;'><img style=' width:80px; height:80px;' src=\"" + operation.MakeImageSrcData(HttpContext.Current.Server.MapPath(Convert.ToString(dtnew.Rows[0]["Photo"]))) + "\"/></td>");
                    }
                    else
                    {
                        sb.Append("<td style='width:10%;border:1px solid black;'><img style=' width:80px; height:80px;'/></td>");
                    }
                    sb.Append("<td style=' width:10%;text-align:left;' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["DOB"]).ToUpper() + "</td>");
                    sb.Append("<td style=' width:20%;text-align:left;' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["Contact"]) + "</td>");
                    sb.Append("</tr>");
                    if (os - (y + 1) == 0)
                    {
                        sb.Append("</table>");
                        sb.Append("</div>");
                        sb.Append("</div>");
                        if (dtfiler.Rows.Count > m)
                            sb.Append("<p style='page-break-after:always'></p>");
                    }
                }
            }

            if (os - (y + 1) != 0)
            {
                sb.Append("</table>");
                sb.Append("</div>");
                sb.Append("</div>");
            }
            using (StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + FileName + ".html", false))
            {
                sw.WriteLine(sb);
                sw.Close();
                sb = null;
            }
        }
        catch (Exception m)
        {

        }
        return FileName + ".html";
    }

    [WebMethod]
    public static string printIDCard(List<string> ilist)
    {
        string str = "a";
        string condition = "";
        string getstudstatement = "";
        DataTable dt_f;
        OperationClass operation = new OperationClass();

        try
        {
            string[] stud1 = ilist[3].Split('/');
            string[] stud2 = ilist[4].Split('/');
            int Print_Status = 0;
            int duplicate_status = 0;
            int download_status = 0;

            if (stud1.Length > 0)
            {
                if (stud1[0] != "")
                {
                    if (stud1.Length == 1)
                    {
                        condition = string.Format("Convert(varchar,a.applicant_type)='{0}'", Convert.ToString(stud1[0]));
                    }
                    else
                    {
                        condition = string.Format("a.applicant_type in ('{0}')", string.Join("','", stud1));

                    }
                    download_status = 1;
                }
            }

            if (stud1.Length > 0)
            {
                for (int i = 0; i < stud1.Length; i++)
                {
                    string selectstatement = string.Format(@"
                    if exists(select * from tblIDCard where student_code={0} and acadmic_year={4} and batch_id='{1}' and class_name='{7}' and Division='{8}')
                    begin
                    update tblIDCard
                    set download_status=1 where student_code={0}
                    select 100
                    end else begin select 10
                    end", Convert.ToString(stud1[0]), ilist[1], Print_Status, duplicate_status, HttpContext.Current.Session["Year"], HttpContext.Current.Session["UserID"], download_status, ilist[7], ilist[8]);

                    str = operation.ExecuteScalar4Command(selectstatement);
                }
            }

            /*
            getstudstatement = string.Format(@"select ROW_NUMBER() OVER(ORDER BY a.Roll_Number) AS SrNo,
a.Roll_Number 'Roll No',upper(Divison)+ ' - ' +case when len(a.Roll_Number)=1 then '0'+
convert(varchar,a.Roll_Number) 
else  convert(varchar,a.Roll_Number) end division,case when a.Applicant_type ='NEW' then a.Applicant_type else 
Convert(varchar,c.Student_Code) end code,
upper(a.Name) +' '+upper(substring(a.Father_Name,1,1)) + ' '+upper(a.Surname) as 
'Name' ,Receipt_No,c.Gr_number,upper(BatchCode) BatchCode,upper(Batch_for) Batch_for,a.Batch_ID 'BatchId',
upper(b.Stream) Stream,
convert(varchar(12),Birth_date,103) date,acadmicyear,replace(imagepath,'null','') imagepath,
convert(varchar,Admission_Date,103) DateofAdmission,
convert(varchar,Self_Moblie_Number) as 'Contact',Print_Status,duplicate_status
from tbladmissionfeemaster a,tblbatchmaster b,tblstudentmaster c,tblIDCard e,tblcompanymaster d
where 
isnull(a.iscancelled,0)=0 and a.batch_id=b.batch_id and {2} and a.acadmic_year={1} and 
a.applicant_type=convert(varchar,c.student_code)
and a.Acadmic_Year=d.CompanyCode
and a.batch_id=e.batch_id and a.Applicant_Type = convert(varchar,e.Student_Code) and a.applicant_type !='NEW' 
order by a.roll_number asc",
string.Join(", ", stud1), Convert.ToInt32(HttpContext.Current.Session["Year"]), condition);
             */

//            getstudstatement = string.Format(@"select ROW_NUMBER() OVER(ORDER BY a.Roll_Number) AS SrNo,
//a.Roll_Number 'Roll No',upper(a.Division) division,case when a.Applicant_type ='NEW' then a.Applicant_type else 
//Convert(varchar,c.Student_Code) end code,
//upper(a.Surname) +' '+ upper(a.name) + ' '+ upper(substring(a.Father_Name,1,1)) as 
//'Name' ,Receipt_No,c.Gr_number,upper(b.BatchCode) BatchCode,
//--upper(Batch_for) Batch_for,
//CASE 
//WHEN (RIGHT(UPPER(b.BatchCode),3) = 'VIL')
//THEN
//upper(Batch_for) + 'VIL'
//ELSE
//upper(Batch_for)
//END Batch_for,
//a.Batch_code 'BatchId',
//upper(b.batch_for) Stream,g.roman_Keyword,
//convert(varchar(12),Birth_date,103) birthdate,acadmicyear,replace(imagepath,'null','') imagepath,
//convert(varchar,a.Admission_Date,103) DateofAdmission,
//convert(varchar,Self_Moblie_Number) as 'Contact',Print_Status,duplicate_status,c.Per_Address [Address],c.AadharCard
//from tbladmissionfeemaster a,tblbatchmaster b,tblstudentmaster c,tblIDCard e,tblcompanymaster d, tblclassmaster g
//where 
//isnull(a.iscancelled,0)=0 and a.batch_code=b.batchcode and {2} and a.acadmic_year={1} and 
//a.applicant_type=convert(varchar,c.student_code)
//and a.Acadmic_Year=d.CompanyCode and b.BatchCode=g.BatchCode and b.acadmic_year=a.acadmic_year and b.Batch_for=g.Class_Name and b.acadmic_year=g.acadmic_year and a.Division=g.division
//and a.batch_code=e.batch_id and a.Class_name=b.Batch_for and a.Applicant_Type = convert(varchar,e.Student_Code) and a.applicant_type !='NEW' 
//order by a.roll_number asc",
//            string.Join(", ", stud1), Convert.ToInt32(HttpContext.Current.Session["Year"]), condition);

            getstudstatement = string.Format(@"select ROW_NUMBER() OVER(ORDER BY a.Roll_Number) AS SrNo,
a.Roll_Number 'Roll No',upper(a.Division) division,case when a.Applicant_type ='NEW' then a.Applicant_type else 
Convert(varchar,c.Student_Code) end code,
upper(a.Surname) +' '+ upper(a.name) + ' '+ upper(a.Father_Name) as 
'Name' ,Receipt_No,c.Gr_number,upper(b.BatchCode) BatchCode,
--upper(Batch_for) Batch_for,
CASE 
WHEN (RIGHT(UPPER(b.BatchCode),3) = 'VIL')
THEN
upper(Batch_for) + 'VIL'
ELSE
upper(Batch_for)
END Batch_for,
a.Batch_code 'BatchId',
upper(b.batch_for) Stream,g.roman_Keyword,
convert(varchar(12),Birth_date,103) birthdate,acadmicyear,replace(imagepath,'null','') imagepath,
convert(varchar,a.Admission_Date,103) DateofAdmission,
convert(varchar,Self_Moblie_Number) as 'Contact',Print_Status,duplicate_status,c.Per_Address [Address],c.AadharCard
from tbladmissionfeemaster a,tblbatchmaster b,tblstudentmaster c,tblIDCard e,tblcompanymaster d, tblclassmaster g
where 
isnull(a.iscancelled,0)=0 and a.batch_code=b.batchcode and {2} and a.acadmic_year={1} and 
a.applicant_type=convert(varchar,c.student_code)
and a.Acadmic_Year=d.CompanyCode and b.BatchCode=g.BatchCode and b.acadmic_year=a.acadmic_year and b.Batch_for=g.Class_Name and b.acadmic_year=g.acadmic_year and a.Division=g.division
and a.batch_code=e.batch_id and a.Class_name=b.Batch_for and a.Applicant_Type = convert(varchar,e.Student_Code) and a.applicant_type !='NEW' 
order by a.roll_number asc",
         string.Join(", ", stud1), Convert.ToInt32(HttpContext.Current.Session["Year"]), condition);

            dt_f = operation.GetTable4Command(getstudstatement);

            dt_f.Columns.Add("ImageByte", System.Type.GetType("System.Byte[]"));

            HttpContext.Current.Session["PrintForIDCard"] = dt_f;

            DataTable dt = (DataTable)HttpContext.Current.Session["PrintForIDCard"];
            if (dt_f.Rows.Count > 0)
            {
                CreateStudentIDinHtml_New(dt, "IDCard", 3);
            }
        }
        catch (Exception ex)
        {

        }
        return str;
    }

    [WebMethod]
    public static string printPendingIDCard(List<string> ilist)
    {
        string str = "a";
        string condition = "";
        string getstudstatement = "";
        DataTable dt_f;
        OperationClass operation = new OperationClass();

        try
        {
            string[] stud1 = ilist[3].Split('/');
            string[] stud2 = ilist[4].Split('/');
            int Print_Status = 0;
            int duplicate_status = 0;
            int download_status = 0;

            if (stud1.Length > 0)
            {
                if (stud1[0] != "")
                {
                    if (stud1.Length == 1)
                    {
                        condition = string.Format("Convert(varchar,a.applicant_type)='{0}'", Convert.ToString(stud1[0]));
                    }
                    else
                    {
                        condition = string.Format("a.applicant_type in ('{0}')", string.Join("','", stud1));

                    }
                    download_status = 1;
                }
            }

            if (stud1.Length > 0)
            {
                for (int i = 0; i < stud1.Length; i++)
                {
                    string selectstatement = string.Format(@"
                    if exists(select * from tblIDCard where student_code={0} and acadmic_year={4} and batch_id={1})
                    begin
                    update tblIDCard
                    set download_status=1 where student_code={0}
                    select 100
                    end else begin select 10
                    end", Convert.ToString(stud1[0]), ilist[1], Print_Status, duplicate_status, HttpContext.Current.Session["Year"], HttpContext.Current.Session["UserID"], download_status);

                    str = operation.ExecuteScalar4Command(selectstatement);
                }
            }

            getstudstatement = string.Format(@"select ROW_NUMBER() OVER(ORDER BY a.Roll_Number) AS SrNo,
a.Roll_Number 'Roll No',upper(Divison)+ ' - ' +case when len(a.Roll_Number)=1 then '0'+
convert(varchar,a.Roll_Number) 
else  convert(varchar,a.Roll_Number) end division,case when a.Applicant_type ='NEW' then a.Applicant_type else 
Convert(varchar,c.Student_Code) end code,
upper(a.Name) +' '+upper(substring(a.Father_Name,1,1)) + ' '+upper(a.Surname) as 
'Name' ,Receipt_No,c.Gr_number,upper(BatchCode) BatchCode,upper(Batch_for) Batch_for,a.Batch_ID 'BatchId',
upper(b.Stream) Stream,
convert(varchar(12),Birth_date,103) date,acadmicyear,replace(imagepath,'null','') imagepath,
convert(varchar,Admission_Date,103) DateofAdmission,
convert(varchar,Self_Moblie_Number) as 'Contact',Print_Status,duplicate_status
from tbladmissionfeemaster a,tblbatchmaster b,tblstudentmaster c,tblIDCard e,tblcompanymaster d
where 
isnull(a.iscancelled,0)=0 and a.batch_id=b.batch_id and {2} and a.acadmic_year={1} and 
a.applicant_type=convert(varchar,c.student_code)
and a.Acadmic_Year=d.CompanyCode
and a.batch_id=e.batch_id and a.Applicant_Type = convert(varchar,e.Student_Code) and a.applicant_type !='NEW' 
order by a.roll_number asc",
string.Join(", ", stud1), Convert.ToInt32(HttpContext.Current.Session["Year"]), condition);

            dt_f = operation.GetTable4Command(getstudstatement);

            dt_f.Columns.Add("ImageByte", System.Type.GetType("System.Byte[]"));

            HttpContext.Current.Session["PrintForIDCard"] = dt_f;

            DataTable dt = (DataTable)HttpContext.Current.Session["PrintForIDCard"];


        }
        catch (Exception ex)
        {

        }
        return str;
    }

    [WebMethod]
    public static string printDuplicateIDCard(List<string> ilist)
    {
        string str = "a";
        string condition = "";
        string getstudstatement = "";
        DataTable dt_f;
        OperationClass operation = new OperationClass();

        try
        {
            string[] stud1 = ilist[3].Split('/');
            string[] stud2 = ilist[4].Split('/');
            int Print_Status = 0;
            int duplicate_status = 0;
            int download_status = 0;

            if (stud1.Length > 0)
            {
                if (stud1[0] != "")
                {
                    if (stud1.Length == 1)
                    {
                        condition = string.Format("Convert(varchar,a.applicant_type)='{0}'", Convert.ToString(stud1[0]));
                    }
                    else
                    {
                        condition = string.Format("a.applicant_type in ('{0}')", string.Join("','", stud1));

                    }
                    download_status = 1;
                }
            }

            if (stud1.Length > 0)
            {
                for (int i = 0; i < stud1.Length; i++)
                {
                    string selectstatement = string.Format(@"
                    if exists(select * from tblIDCard where student_code={0} and acadmic_year={4} and batch_id={1})
                    begin
                    update tblIDCard
                    set download_status=1 where student_code={0}
                    select 100
                    end else begin select 10
                    end", Convert.ToString(stud1[0]), ilist[1], Print_Status, duplicate_status, HttpContext.Current.Session["Year"], HttpContext.Current.Session["UserID"], download_status);

                    str = operation.ExecuteScalar4Command(selectstatement);
                }
            }

            getstudstatement = string.Format(@"select ROW_NUMBER() OVER(ORDER BY a.Roll_Number) AS SrNo,
a.Roll_Number 'Roll No',upper(Divison)+ ' - ' +case when len(a.Roll_Number)=1 then '0'+
convert(varchar,a.Roll_Number) 
else  convert(varchar,a.Roll_Number) end division,case when a.Applicant_type ='NEW' then a.Applicant_type else 
Convert(varchar,c.Student_Code) end code,
upper(a.Name) +' '+upper(substring(a.Father_Name,1,1)) + ' '+upper(a.Surname) as 
'Name' ,Receipt_No,c.Gr_number,upper(BatchCode) BatchCode,upper(Batch_for) Batch_for,a.Batch_ID 'BatchId',
upper(b.Stream) Stream,
convert(varchar(12),Birth_date,103) date,acadmicyear,replace(imagepath,'null','') imagepath,
convert(varchar,Admission_Date,103) DateofAdmission,
convert(varchar,Self_Moblie_Number) as 'Contact',Print_Status,duplicate_status
from tbladmissionfeemaster a,tblbatchmaster b,tblstudentmaster c,tblIDCard e,tblcompanymaster d
where 
isnull(a.iscancelled,0)=0 and a.batch_id=b.batch_id and {2} and a.acadmic_year={1} and 
a.applicant_type=convert(varchar,c.student_code)
and a.Acadmic_Year=d.CompanyCode
and a.batch_id=e.batch_id and a.Applicant_Type = convert(varchar,e.Student_Code) and a.applicant_type !='NEW' 
order by a.roll_number asc",
string.Join(", ", stud1), Convert.ToInt32(HttpContext.Current.Session["Year"]), condition);

            dt_f = operation.GetTable4Command(getstudstatement);

            dt_f.Columns.Add("ImageByte", System.Type.GetType("System.Byte[]"));

            HttpContext.Current.Session["PrintForIDCard"] = dt_f;

            DataTable dt = (DataTable)HttpContext.Current.Session["PrintForIDCard"];


        }
        catch (Exception ex)
        {

        }
        return str;
    }

    protected void Button1_Click(object sender, ImageClickEventArgs e)
    {
        OperationClass opration = new OperationClass();
        try
        {
            DataTable dt = (DataTable)HttpContext.Current.Session["IcardDetails"];

            string strNo = "";
            string batchcode = Convert.ToString(dt.Rows[0]["BatchCode"]);
            strNo = opration.ExecuteScalar4Command(string.Format(@"select class from tblbatchmaster where batchcode='{1}' and acadmic_year={0}", HttpContext.Current.Session["year"], batchcode));
            if (strNo != "" && strNo != null && strNo != "null")
            {
                if (Convert.ToInt32(strNo) == 11)
                {

                    foreach (DataRow row in dt.Rows)
                    {
                        if (Convert.ToString(row["imagepath"]) != null && Convert.ToString(row["imagepath"]) != "")
                        {
                            if (System.IO.File.Exists(HttpContext.Current.Server.MapPath(Convert.ToString(row["imagepath"]))))
                            {
                                System.Drawing.Image image = System.Drawing.Image.FromFile(HttpContext.Current.Server.MapPath(Convert.ToString(row["imagepath"])));
                                byte[] imageByte = ImageToByteArraybyMemoryStream(image);
                                row["ImageByte"] = imageByte;
                            }
                        }

                    }

                    //ReportDocument CReport = new ReportDocument();
                    //CReport.Load(Server.MapPath("~/C_Report/rahil_p.rpt"));
                    //CReport.SetDataSource(dt);
                    //CrystalReportViewer1.ReportSource = CReport;
                    //CrystalReportViewer1.DataBind();
                    //CReport.ExportToHttpResponse
                    //(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat, Response, true, "STUDENT_ICARD_" + DateTime.Now.ToString("ddMMyyyyHHmmss"));
                }

                else if (Convert.ToInt32(strNo) == 12)
                {

                    foreach (DataRow row in dt.Rows)
                    {
                        if (Convert.ToString(row["imagepath"]) != null && Convert.ToString(row["imagepath"]) != "")
                        {
                            if (System.IO.File.Exists(HttpContext.Current.Server.MapPath(Convert.ToString(row["imagepath"]))))
                            {
                                System.Drawing.Image image = System.Drawing.Image.FromFile(HttpContext.Current.Server.MapPath(Convert.ToString(row["imagepath"])));
                                byte[] imageByte = ImageToByteArraybyMemoryStream(image);
                                row["ImageByte"] = imageByte;
                            }
                        }

                    }

                    // ReportDocument CReport = new ReportDocument();
                    //CReport.Load(Server.MapPath("~/C_Report/rahil1_p.rpt"));
                    //CReport.SetDataSource(dt);
                    //CrystalReportViewer1.ReportSource = CReport;
                    //CrystalReportViewer1.DataBind();
                    //CReport.ExportToHttpResponse
                    //(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat, Response, true, "STUDENT_ICARD_" + DateTime.Now.ToString("ddMMyyyyHHmmss"));
                }
                else
                {
                    foreach (DataRow row in dt.Rows)
                    {
                        if (Convert.ToString(row["imagepath"]) != null && Convert.ToString(row["imagepath"]) != "")
                        {
                            if (System.IO.File.Exists(HttpContext.Current.Server.MapPath(Convert.ToString(row["imagepath"]))))
                            {
                                System.Drawing.Image image = System.Drawing.Image.FromFile(HttpContext.Current.Server.MapPath(Convert.ToString(row["imagepath"])));
                                byte[] imageByte = ImageToByteArraybyMemoryStream(image);
                                row["ImageByte"] = imageByte;
                            }
                        }
                    }
                    // ReportDocument CReport = new ReportDocument();
                    //                    CReport.Load(Server.MapPath("~/C_Report/id_degree_p.rpt"));
                    //                    CReport.SetDataSource(dt);
                    //                    CrystalReportViewer1.ReportSource = CReport;
                    //                    CrystalReportViewer1.DataBind();
                    //                    CReport.ExportToHttpResponse
                    //(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat, Response, true, "STUDENT_ICARD_" + DateTime.Now.ToString("ddMMyyyyHHmmss"));

                }
            }
        }

        catch (Exception ex)
        {
        }

    }

    private static byte[] ImageToByteArraybyMemoryStream(Image image)
    {
        MemoryStream ms = new MemoryStream();
        image.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
        return ms.ToArray();
    }

    [WebMethod]
    public static List<BusinessEntities> GetIDCardStudentWise(string studentID, Int32 Isupdate)
    {
        OperationClass opration = new OperationClass();
        DataTable dtidcardDate = new DataTable();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        try
        {
            string selectstatement = string.Format(@"select distinct
a.Roll_Number RN,upper(a.Division) division,case when a.Applicant_type ='NEW' then a.Applicant_type else 
Convert(varchar,c.Student_Code) end code,
upper(a.Name) +' '+upper(substring(a.Father_Name,1,1)) + ' '+upper(a.Surname) as 
'Name' ,Receipt_No,c.Gr_number,upper(b.BatchCode) BatchCode,upper(Batch_for) Batch_for,a.Batch_code 'BatchId',
upper(b.batch_for) Stream,convert(varchar(12),Birth_date,103) date,g.Roman_Keyword [Roman_Keyword],c.Per_Address [Address]
,acadmicyear,replace(imagepath,'null','') imagepath,convert(varchar,Admission_Date,103) Admission_Date,Convert(varchar,c.birth_date,103) [birthdate],
convert(varchar,Self_Moblie_Number) as 'Contact',download_status
from tblbatchmaster b,tblcompanymaster d,tbladmissionfeemaster a,tblstudentmaster c,tblIdCard e, tblclassmaster g
where a.batch_Code=b.batchcode and a.Acadmic_Year ={0} and a.Acadmic_Year=d.CompanyCode and isnull(IsCancelled,0)=0  and isnull(imagepath,'') !='' and
a.applicant_type=convert(varchar,c.student_code) and b.batchcode=g.batchcode and b.batch_for=g.class_name and a.division=g.division and 
a.batch_code=e.batch_id and a.class_name=b.Batch_for and a.Applicant_Type = convert(varchar,e.Student_Code) and e.student_code='{1}' and
a.batch_code=b.batchcode and Print_Status=1 and isnull(download_status,0)=1
order by BatchCode,a.Roll_Number", HttpContext.Current.Session["Year"], studentID);

            dtidcardDate = opration.GetTable4Command(selectstatement);

            dtidcardDate.Columns.Add("ImageByte", System.Type.GetType("System.Byte[]"));

            if (dtidcardDate.Rows.Count > 0)
            {
                IdTable = (DataTable)HttpContext.Current.Session["Icard"];
                for (int i = 0; i < dtidcardDate.Rows.Count; i++)
                {
                    if (IdTable == null || IdTable.Rows.Count == 0)
                    {
                        IdTable = new DataTable();
                        IdTable.Columns.Add("division", typeof(string));
                        IdTable.Columns.Add("code", typeof(string));
                        IdTable.Columns.Add("Name", typeof(string));
                        IdTable.Columns.Add("GR_Number", typeof(string));
                        IdTable.Columns.Add("BatchCode", typeof(string));
                        IdTable.Columns.Add("Batch_for", typeof(string));
                        IdTable.Columns.Add("Stream", typeof(string));
                        IdTable.Columns.Add("date", typeof(string));
                        IdTable.Columns.Add("acadmicyear", typeof(string));
                        IdTable.Columns.Add("imagepath", typeof(string));
                        IdTable.Columns.Add("ImageByte", System.Type.GetType("System.Byte[]"));
                    }
                    else
                    {
                        IdTable.Rows.Add(Convert.ToString(dtidcardDate.Rows[0]["RN"]),
                                Convert.ToString(dtidcardDate.Rows[0]["division"]),
                                Convert.ToString(dtidcardDate.Rows[0]["code"]),
                                Convert.ToString(dtidcardDate.Rows[0]["Name"]),
                                Convert.ToString(dtidcardDate.Rows[0]["Receipt_No"]),
                                Convert.ToString(dtidcardDate.Rows[0]["Gr_number"]),
                                Convert.ToString(dtidcardDate.Rows[0]["BatchCode"]),
                                Convert.ToString(dtidcardDate.Rows[0]["Batch_for"]),
                                Convert.ToString(dtidcardDate.Rows[0]["BatchId"]),
                                Convert.ToString(dtidcardDate.Rows[0]["Stream"]),
                                Convert.ToString(dtidcardDate.Rows[0]["date"]),
                                Convert.ToString(dtidcardDate.Rows[0]["Roman_Keyword"]),
                                Convert.ToString(dtidcardDate.Rows[0]["Address"]),
                                Convert.ToString(dtidcardDate.Rows[0]["acadmicyear"]),
                                Convert.ToString(dtidcardDate.Rows[0]["imagepath"]),
                                Convert.ToString(dtidcardDate.Rows[0]["Admission_Date"]),
                                Convert.ToString(dtidcardDate.Rows[0]["birthdate"]),
                                Convert.ToString(dtidcardDate.Rows[0]["Contact"]),
                                Convert.ToString(dtidcardDate.Rows[0]["download_status"])
                            //Convert.ToString(dtidcardDate.Rows[0]["ImageByte"])

                                );
                        //bussiness.Status = "1";
                    }
                }
            }
            else
            {
                BusinessEntities business = new BusinessEntities();
                business.Status = "2";
                ilist.Add(business);
            }

            if (IdTable == null || IdTable.Rows.Count == 0)
            {
                HttpContext.Current.Session["PrintForIDCard"] = dtidcardDate;
                HttpContext.Current.Session["Icard"] = dtidcardDate;
            }
            else
            {
                HttpContext.Current.Session["PrintForIDCard"] = IdTable;
                HttpContext.Current.Session["Icard"] = IdTable;
            }

            if (dtidcardDate.Rows.Count > 0)
            {
                foreach (DataRow row in dtidcardDate.Rows)
                {
                    #region New

                    BusinessEntities bussiness = new BusinessEntities();
                    bussiness.StudentCode = Convert.ToString(row["Code"]);
                    bussiness.Division = Convert.ToString(row["division"]);
                    bussiness.Name = Convert.ToString(row["Name"]);
                    bussiness.Date = Convert.ToString(row["date"]);
                    bussiness.ReceiptNo = Convert.ToInt32(row["Receipt_No"]);

                    bussiness.Title = Convert.ToString(row["Admission_date"]);
                    bussiness.Semster = Convert.ToString(row["BatchCode"]);
                    bussiness.RollNumber = Convert.ToInt32(row["RN"]);
                    bussiness.MaxMarks = Convert.ToString(row["Contact"]);

                    bussiness.AtktExamAttempt = Convert.ToString(row["BatchCode"]);

                    if (Convert.ToString(row["imagepath"]) == "")
                    {
                        bussiness.ID = 0;
                    }
                    else
                    {
                        if (System.IO.File.Exists(HttpContext.Current.Server.MapPath(Convert.ToString(row["imagepath"]))))
                        {
                            bussiness.ID = 1;
                        }
                        else
                        {
                            bussiness.ID = 0;
                        }

                    }

                    bussiness.Status = "1";
                    //bussiness.status1 = "0";
                    ilist.Add(bussiness);

                    #endregion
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
    public static string printDuplicateIDCardNew()
    {
        string str = "a";
        DataTable dt = (DataTable)HttpContext.Current.Session["PrintForIDCard"];
        return str;
    }

    [WebMethod]
    public static string printDuplicateIDCardNew1()
    {
        string str = "a";
        DataTable dt = (DataTable)HttpContext.Current.Session["PrintForIDCard"];
        CreateStudentIDinHtml_New(dt, "ID_Card_Report", 0);
        return str;
    }

    [WebMethod]
    public static void ClearSession()
    {
        HttpContext.Current.Session["Icard"] = null;

    }

    [WebMethod]
    public static string CreateParentsIDCard()
    {
        string strmsg = "Error", insertdetails = "", condition = "";
        OperationClass operation = new OperationClass();
        try
        {
            DataTable dt = (DataTable)HttpContext.Current.Session["PrintForIDCard"];
            CreateStudentIDinHtml(dt, "ID_Card_Report", 0);
            strmsg = "Success";
        }
        catch (Exception)
        {
            strmsg = "Error";
        }
        return strmsg;
    }

    public static string CreateStudentIDinHtml(DataTable dt, string FileName, Int32 Radio)
    {
        Int32 i = 0;
        OperationClass operation = new OperationClass();
        try
        {
            StringBuilder sb = new StringBuilder();
            string dataLogo = "", Relation = "";
            string semesters = "";
            //string path = HttpContext.Current.Server.MapPath("../Images/BaratMata_hs1.png");
            //using (FileStream fs = new FileStream(path, FileMode.Open))
            //{
            //    byte[] byt = new byte[fs.Length];
            //    fs.Read(byt, 0, (int)fs.Length);
            //    dataLogo = HexEncoding.ToString(byt);
            //}
            if (!Directory.Exists(HttpContext.Current.Server.MapPath("../reportfiles/")))
                Directory.CreateDirectory(HttpContext.Current.Server.MapPath("../reportfiles/"));
            FileInfo ff = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/" + FileName + ".html"));
            if (ff.Exists)
                ff.Delete();
            DataTable dtmain = operation.GetTable4Command(string.Format(@"select distinct CompanyCode,CompanyName,Address,acadmicyear from tblcompanymaster  
	            where CompanyCode={0}", Convert.ToInt32(HttpContext.Current.Session["year"])));
            DataView dvV = new DataView(dt);
            DataTable dtfiler = dvV.ToTable(true, "Code", "Name", "date");
            string school = Convert.ToString(dtmain.Rows[0]["CompanyName"]);
            //string date = System.DateTime.Today.ToString("dd/MM/yyyy");
            //string address = Convert.ToString(dtmain.Rows[0]["Address"]);
            //var str = address.Split(','); string a = "", b = "";
            //for (int ie = 0; ie < str.Length; ie++)
            //{
            //    if (ie > 2)
            //        b = b + " " + str[ie];
            //    else if (ie < 3)
            //        a = a + " " + str[ie];
            //}
            string address = "";
            int rt = 4, rx = 0, rp = 0, vs = 10;
            for (int xy = 0; xy < dtfiler.Rows.Count; xy++)
            {
                DataView dvdetails = new DataView(dt, "Code=" + Convert.ToString(dtfiler.Rows[xy][0]), "", DataViewRowState.CurrentRows);
                DataTable dtnew = dvdetails.ToTable();
                if (xy == rp)
                {
                    sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
                    sb.Append("<head>");
                    sb.Append("<style type='text/css'>");
                    sb.Append(".divs {background-color: white;margin:0px auto;width:100%; border: 1px solid navy; }");
                    sb.Append(".tdclass {text-align:left;font-family:verdana;font-size:11px;font-weight:bold; }");
                    sb.Append("</style>");
                    sb.Append("</head>");
                    sb.Append("<div class='divs' style='font-size:8.0pt; font-family:Calibri; border: solid 1px;'>");
                    sb.Append("<Table border='0' cellspacing='3' cellpadding='0' style='font-size:10.5pt; font-family:calibri; width:100%; background:white; margin:0px auto;'>");
                    rp = rp + 10;
                }
                if (xy == rx)
                {
                    sb.Append("<tr>");
                    rx = rx + 5;
                }
                sb.Append("<td style='width:20%;'>");
                string Addrss = Convert.ToString(dtmain.Rows[0]["Address"]);
                string sub = "", sub1 = "", sub2 = "";
                string a1 = "0";

                if (Addrss.Length >= 22)
                {
                    if (Addrss.Length < 23)
                    {
                        sub = Addrss.Substring(0, 22);
                    }
                    else if (Addrss.Length > 22 && Addrss.Length < 45)
                    {
                        sub = Addrss.Substring(0, 22);
                        sub1 = Addrss.Substring(23);
                    }
                    else if (Addrss.Length > 22 && Addrss.Length < 75)
                    {
                        sub = Addrss.Substring(0, 22);
                        sub1 = Addrss.Substring(23, 22);
                        sub2 = Addrss.Substring(45);
                    }
                }
                else
                {
                    sub = Addrss;
                }

                //string[] Addr = Addrss.Split(new Char[] { ' ' });
                //string Addr1 = "", Addr2 = "";
                //for (int v = 22; v < Addrss.Length; v++)
                //{
                //    //Addr2=
                //}

                //               string subAddr = sub != "" && sub1 == "" && sub2 == "" ? sub : sub != "" && sub1 != "" && sub2 == "" ? sub + "<br/>" + sub1 :
                //sub != "" && sub1 != "" && sub2 != "" ? sub + "<br/>" + sub1 + "<br/>" + sub2 : sub;



                sb.AppendFormat(@"<table style='width:221px;border: 1px dashed black;padding:1px auto;' border='0'>
				<tr>
					<td colspan='1'>
						<img style='width:60px;height:40px;' src='{0}'/>
					</td>
					<td colspan='2' style='text-align:left;text-transform: capitalize;font-family:verdana;font-size:10px;font-weight:bold;'>
                        <img style='width:150;height:40px;' src='{10}'/>					
					</td>
				</tr>
				<tr>
					<td colspan='3' style='text-align:center;text-transform: capitalize;font-family:verdana;font-size:11px;font-weight:bold;color:#3339FF;'>{11} {12}</td>
				</tr>
				<tr>
					<td align='center' colspan='3' style=''>
						<img style='width:95px;height:90px;border:1px solid;' src='{1}'/>
					</td>
				</tr>
				<tr>
					<td colspan='3' class='tdclass' style='height: 0px; vertical-align: middle; text-align: center;'>
						{2}
					</td>
				</tr>
                <tr>
					<td colspan='1' class='tdclass'>DOB</td>
					<td colspan='2' class='tdclass'>: {6}</td>
				</tr>
				<tr>
					<td colspan='1' class='tdclass'>Code</td>
					<td colspan='2' class='tdclass'>: {3}</td>
				</tr>
				<tr>
					<td colspan='1' class='tdclass'>Gr No</td>
					<td colspan='2' class='tdclass'>: {13}</td>
				</tr>	
				<tr>
					<td colspan='2' class='tdclass'>
                    <svg height='50' width='105'>
                    <ellipse cx='52' cy='25' rx='50' ry='20' style='fill:yellow;stroke:purple;stroke-width:2' />
                    <text x='30' y='30' fill='red'>{5}</text> 
                    </svg>
                    </td>
                    <td colspan='1'><img style='width:60px;height:40px;' src='{9}'/><br/><font style='text-align:left;text-transform: capitalize;font-family:verdana;font-size:10px;font-weight:bold;color:red;'>Authorised Sign</font></td>
				</tr>
				<tr>
					<td colspan='3' style='text-align:center;font-family:Arial;font-size:11px;font-weight:bold;color:#3339FF;'>{14}</td>
				</tr>				
			</table>
", operation.MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/Picture3.png")),
                     operation.MakeImageSrcData(HttpContext.Current.Server.MapPath(Convert.ToString(dtnew.Rows[0]["imagepath"]))),
 Convert.ToString(dtnew.Rows[0]["Name"]),
 Convert.ToInt32(dtnew.Rows[0]["Code"]),
 Convert.ToString(dtnew.Rows[0]["Batchcode"]),
 Convert.ToString(dtnew.Rows[0]["division"]),
 Convert.ToString(dtnew.Rows[0]["date"]), address,
 Convert.ToString(dtnew.Rows[0]["Contact"]),
                    operation.MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/Stamp.png")),
                    operation.MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/Picture3.png")),
 Convert.ToString(dtnew.Rows[0]["Batch_for"]),
 Convert.ToString(dtnew.Rows[0]["Stream"]),
 Convert.ToString(dtnew.Rows[0]["Gr_number"]),
 HttpContext.Current.Session["acadmicyear"]);
                sb.Append("</td>");

                if (xy == rt)
                {
                    sb.Append("</tr>");
                    rt = rt + 5;
                }
                if ((rp - 1) == xy)
                {
                    sb.Append("</Table>");
                    sb.Append("</div>");
                    if (Convert.ToInt32(dtfiler.Rows.Count) > vs)
                    {
                        sb.Append("<p style='page-break-after:always'></p>");
                        vs += 10;
                    }
                }
            }
            using (StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + FileName + ".html", false))
            {
                sw.WriteLine(sb);
                sw.Close();
                sb = null;
            }
        }
        catch (Exception e)
        {

        }
        return FileName + ".html";
    }


    public static string CreateStudentIDinHtml1(DataTable dt, string FileName, Int32 Radio)
    {
        Int32 i = 0;
        OperationClass operation = new OperationClass();
        try
        {
            StringBuilder sb = new StringBuilder();
            string dataLogo = "", Relation = "";
            string semesters = "";
            //string path = HttpContext.Current.Server.MapPath("../Images/BaratMata_hs1.png");
            //using (FileStream fs = new FileStream(path, FileMode.Open))
            //{
            //    byte[] byt = new byte[fs.Length];
            //    fs.Read(byt, 0, (int)fs.Length);
            //    dataLogo = HexEncoding.ToString(byt);
            //}
            if (!Directory.Exists(HttpContext.Current.Server.MapPath("../reportfiles/")))
                Directory.CreateDirectory(HttpContext.Current.Server.MapPath("../reportfiles/"));
            FileInfo ff = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/" + FileName + ".html"));
            if (ff.Exists)
                ff.Delete();
            DataTable dtmain = operation.GetTable4Command(string.Format(@"select distinct CompanyCode,CompanyName,Address,acadmicyear from tblcompanymaster  
	            where CompanyCode={0}", Convert.ToInt32(HttpContext.Current.Session["year"])));
            DataView dvV = new DataView(dt);
            DataTable dtfiler = dvV.ToTable(true, "Code", "Name", "date");
            string school = Convert.ToString(dtmain.Rows[0]["CompanyName"]);
            //string date = System.DateTime.Today.ToString("dd/MM/yyyy");
            //string address = Convert.ToString(dtmain.Rows[0]["Address"]);
            //var str = address.Split(','); string a = "", b = "";
            //for (int ie = 0; ie < str.Length; ie++)
            //{
            //    if (ie > 2)
            //        b = b + " " + str[ie];
            //    else if (ie < 3)
            //        a = a + " " + str[ie];
            //}
            string address = "";
            int rt = 4, rx = 0, rp = 0, vs = 10;
            for (int xy = 0; xy < dtfiler.Rows.Count; xy++)
            {
                DataView dvdetails = new DataView(dt, "Code=" + Convert.ToString(dtfiler.Rows[xy][0]), "", DataViewRowState.CurrentRows);
                DataTable dtnew = dvdetails.ToTable();
                if (xy == rp)
                {
                    sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
                    sb.Append("<head>");
                    sb.Append("<style type='text/css'>");
                    sb.Append(".divs {background-color: white;margin:0px auto;width:100%; border: 1px solid navy; }");
                    sb.Append(".tdclass {text-align:left;font-family:verdana;font-size:11px;font-weight:bold; }");
                    sb.Append("</style>");
                    sb.Append("</head>");
                    sb.Append("<div class='divs' style='font-size:8.0pt; font-family:Calibri; border: solid 1px;'>");
                    sb.Append("<Table border='0' cellspacing='3' cellpadding='0' style='font-size:10.5pt; font-family:calibri; width:100%; background:white; margin:0px auto;'>");
                    rp = rp + 10;
                }
                if (xy == rx)
                {
                    sb.Append("<tr>");
                    rx = rx + 5;
                }
                sb.Append("<td style='width:20%;'>");
                string Addrss = Convert.ToString(dtmain.Rows[0]["Address"]);
                string sub = "", sub1 = "", sub2 = "";
                string a1 = "0";

                if (Addrss.Length >= 22)
                {
                    if (Addrss.Length < 23)
                    {
                        sub = Addrss.Substring(0, 22);
                    }
                    else if (Addrss.Length > 22 && Addrss.Length < 45)
                    {
                        sub = Addrss.Substring(0, 22);
                        sub1 = Addrss.Substring(23);
                    }
                    else if (Addrss.Length > 22 && Addrss.Length < 75)
                    {
                        sub = Addrss.Substring(0, 22);
                        sub1 = Addrss.Substring(23, 22);
                        sub2 = Addrss.Substring(45);
                    }
                }
                else
                {
                    sub = Addrss;
                }

                sb.AppendFormat(@"<table style='width:221px;border: 1px dashed black;padding:1px auto;' border='0'>
				<tr>
					<td colspan='1'>
						<img style='width:60px;height:40px;' src='{0}'/>
					</td>
					<td colspan='2' style='text-align:left;text-transform: capitalize;font-family:verdana;font-size:10px;font-weight:bold;'>
                        <img style='width:150;height:40px;' src='{10}'/>					
					</td>
				</tr>
				<tr>
					<td colspan='3' style='text-align:center;text-transform: capitalize;font-family:verdana;font-size:11px;font-weight:bold;color:#3339FF;'>{11} {12}</td>
				</tr>
				<tr>
					<td align='center' colspan='3' style=''>
						<img style='width:95px;height:90px;border:1px solid;' src='{1}'/>
					</td>
				</tr>
				<tr>
					<td colspan='3' class='tdclass' style='height: 0px; vertical-align: middle; text-align: center;'>
						{2}
					</td>
				</tr>
                <tr>
					<td colspan='1' class='tdclass'>DOB</td>
					<td colspan='2' class='tdclass'>: {6}</td>
				</tr>
				<tr>
					<td colspan='1' class='tdclass'>Code</td>
					<td colspan='2' class='tdclass'>: {3}</td>
				</tr>
				<tr>
					<td colspan='1' class='tdclass'>Gr No</td>
					<td colspan='2' class='tdclass'>: {13}</td>
				</tr>	
				<tr>
					<td colspan='2' class='tdclass'>
                    <svg height='50' width='105'>
                    <ellipse cx='52' cy='25' rx='50' ry='20' style='fill:yellow;stroke:purple;stroke-width:2' />
                    <text x='30' y='30' fill='red'>{5}</text> 
                    </svg>
                    </td>
                    <td colspan='1'><img style='width:60px;height:40px;' src='{9}'/><br/><font style='text-align:left;text-transform: capitalize;font-family:verdana;font-size:10px;font-weight:bold;color:red;'>Authorised Sign</font></td>
				</tr>
				<tr>
					<td colspan='3' style='text-align:center;font-family:Arial;font-size:11px;font-weight:bold;color:#3339FF;'>{14}</td>
				</tr>				
			</table>
", operation.MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/Picture3.png")),
                     operation.MakeImageSrcData(HttpContext.Current.Server.MapPath(Convert.ToString(dtnew.Rows[0]["imagepath"]))),
 Convert.ToString(dtnew.Rows[0]["Name"]),
 Convert.ToInt32(dtnew.Rows[0]["Code"]),
 Convert.ToString(dtnew.Rows[0]["Batchcode"]),
 Convert.ToString(dtnew.Rows[0]["division"]),
 Convert.ToString(dtnew.Rows[0]["date"]), Convert.ToString(dtnew.Rows[0]["Address"]),
 HttpContext.Current.Session["Year"],
                   operation.MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/Stamp.png")),
                   operation.MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/Picture11.png")),
 Convert.ToString(dtnew.Rows[0]["Batch_for"]),
 Convert.ToString(dtnew.Rows[0]["Batch_for"]),
 Convert.ToString(dtnew.Rows[0]["Gr_number"]),
 HttpContext.Current.Session["acadmicyear"]);
                sb.Append("</td>");

                if (xy == rt)
                {
                    sb.Append("</tr>");
                    rt = rt + 5;
                }
                if ((rp - 1) == xy)
                {
                    sb.Append("</Table>");
                    sb.Append("</div>");
                    if (Convert.ToInt32(dtfiler.Rows.Count) > vs)
                    {
                        sb.Append("<p style='page-break-after:always'></p>");
                        vs += 10;
                    }
                }
            }
            using (StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + FileName + ".html", false))
            {
                sw.WriteLine(sb);
                sw.Close();
                sb = null;
            }
        }
        catch (Exception e)
        {

        }
        return FileName + ".html";
    }


//old...Smart id card code
//    public static string CreateStudentIDinHtml_New(DataTable dt, string FileName, Int32 Radio)
//    {
//        Int32 i = 0;
//        //2238
//        OperationClass operation = new OperationClass();
//        try
//        {
//            StringBuilder sb = new StringBuilder();
//            string dataLogo = "", Relation = "";
//            string semesters = "";
//            string path = HttpContext.Current.Server.MapPath("../Images/1.png");
//            using (FileStream fs = new FileStream(path, FileMode.Open))
//            {
//                byte[] byt = new byte[fs.Length];
//                fs.Read(byt, 0, (int)fs.Length);
//                dataLogo = HexEncoding.ToString(byt);
//            }
//            if (!Directory.Exists(HttpContext.Current.Server.MapPath("../reportfiles/")))
//                Directory.CreateDirectory(HttpContext.Current.Server.MapPath("../reportfiles/"));
//            FileInfo ff = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/" + FileName + ".html"));
//            if (ff.Exists)
//                ff.Delete();
//            DataTable dtmain = operation.GetTable4Command(string.Format(@"select distinct CompanyCode,CompanyName,Address,acadmicyear from tblcompanymaster  
//	            where CompanyCode={0}", Convert.ToInt32(HttpContext.Current.Session["year"])));
//            DataView dvV = new DataView(dt);
//            DataTable dtfiler = dvV.ToTable(true, "Code", "Name", "birthdate");
//            string acadmicyear = operation.ExecuteScalar4Command(@"select acadmicyear from tblcompanymaster where Isselected=1");
//            string school = Convert.ToString(dtmain.Rows[0]["CompanyName"]);
//            string date = System.DateTime.Today.ToString("dd/MM/yyyy");
//            string address = Convert.ToString(dtmain.Rows[0]["Address"]);
//            var str = address.Split(','); string a = "", b = "";
//            for (int ie = 0; ie < str.Length; ie++)
//            {
//                if (ie > 2)
//                    b = b + " " + str[ie];
//                else if (ie < 3)
//                    a = a + " " + str[ie];
//            }
//            int rt = 4, rx = 0, rp = 0, vs = 10;
//            for (int xy = 0; xy < dtfiler.Rows.Count; xy++)
//            {
//                DataView dvdetails = new DataView(dt, "Code=" + Convert.ToString(dtfiler.Rows[xy][0]), "", DataViewRowState.CurrentRows);
//                DataTable dtnew = dvdetails.ToTable();
//                if (xy == rp)
//                {
//                    sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
//                    sb.Append("<head>");
//                    sb.Append("<style type='text/css'>");
//                    sb.Append(".divs {background-color: white;width:100%; border: 1px solid navy; }");
//                    sb.Append(".tdclass {text-align:left;font-family:verdana;font-size:11px;font-weight:bold; }");
//                    sb.Append("</style>");
//                    sb.Append("</head>");
//                    sb.Append("<div style='vertical-align: middle; display:inline-block; margin: 0 auto;'>");
//                    //sb.Append("<div class='' style='border: solid 1px;'>");
//                    sb.Append("<Table border='0' cellspacing='1' cellpadding='0' style='padding-left:0px; background:white;'>");
//                    rp = rp + 10;
//                }
//                if (xy == rx)
//                {
//                    sb.Append("<tr>");
//                    rx = rx + 5;
//                }
//                sb.Append("<td style='width:226px; padding:0.1em; padding-top:10px;'>");

//                string Addrss = Convert.ToString(dtnew.Rows[0]["Address"]);
//                string sub = "", sub1 = "", sub2 = "";
//                string a1 = "0";
    

//                if (Addrss.Length >= 22)
//                {
//                    if (Addrss.Length < 23)
//                    {
//                        sub = Addrss.Substring(0, 22);
//                    }
//                    else if (Addrss.Length > 22 && Addrss.Length < 45)
//                    {
//                        sub = Addrss.Substring(0, 22);
//                        sub1 = Addrss.Substring(23);
//                    }
//                    else if (Addrss.Length > 22 && Addrss.Length < 75)
//                    {
//                        sub = Addrss.Substring(0, 22);
//                        sub1 = Addrss.Substring(23, 22);
//                        sub2 = Addrss.Substring(45);
//                    }
//                }
//                else
//                {
//                    sub = Addrss;
//                }

//                string[] Addr = Addrss.Split(new Char[] { ' ' });
//                string Addr1 = "", Addr2 = "";
//                for (int v = 22; v < Addrss.Length; v++)
//                {
//                    //Addr2=
//                }

//                string subAddr = sub != "" && sub1 == "" && sub2 == "" ? sub : sub != "" && sub1 != "" && sub2 == "" ? sub + "<br/>" + sub1 :
// sub != "" && sub1 != "" && sub2 != "" ? sub + "<br/>" + sub1 + "<br/>" + sub2 : sub;

//                sb.AppendFormat(@"<table style='width:900px;height:1300px; border: 1px dotted black;padding:1px; margin:0px auto;' border='0'>
//				<tr>
//					<td colspan='1'>
//						<img style='width:150px;height:150px;' src='{0}'/>
//					</td>
//					<td colspan='2' style='text-align:left;'>
//<span style='font-size:46px;font-family:arial; font-weight:bolder; text-transform:uppercase'><b>IRIS INTERNATIONAL SCHOOL & JR.COLLEGE</b> 
//</span><br/>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
//
//<span style='display: inline-block;font-size:1.30em; font-family:arial; font-weight:bold;text-align:center;'>
//DHANIV BAUG, NALLASOPARA EAST, PALGHAR</span>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
//&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
//&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
//&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
//&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
//&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
//<span style='display: inline-block;font-size:1.30em; font-family:arial; font-weight:bold;'>
//&#9742;&nbsp;:&nbsp;8087015008</span>
//					</td>
//				</tr>
//				<tr>
//					<td colspan='3' style='text-align:center;font-family:verdana;font-size:3.00em;font-weight:bold;'>2017-2018</td>
//				</tr>
//				<tr>
//					<td align='center' colspan='3'>
//						<img style='width:400px;height:400px;' src='{1}'/>
//				    </td>
//				</tr>
//				<tr>
//					<td colspan='3' class='tdclass' style='height: 5px;font-size:35px;vertical-align: middle; text-align: center;'>
//						{2}
//					</td>
//				</tr>
//				<tr>
//					<td colspan='1' style='height:0px;font-size:45px;'><span style='font-weight:bold'>&nbsp;&nbsp;Code</span></td>
//					<td colspan='2'  style='height:0px;font-size:45px;'>: {3}</td>
//				</tr>
//				<tr>
//					<td colspan='1' style='height:0px;font-size:45px;'><span style='font-weight:bold'>&nbsp;&nbsp;Std</span> </td>
//					<td colspan='2' style='height:0px;font-size:45px;'>: {4} &emsp;&emsp;&emsp;&emsp;&emsp;<span style='font-weight:bold'>&nbsp;&nbsp;Div</span> &nbsp;: {5}</td>
//				</tr>
//
//                      
//				<tr>
//					<td colspan='1' style='height:0px;font-size:45px;'><span style='font-weight:bold'>&nbsp;&nbsp;DOB</span></td>
//					<td colspan='1' style='height:0px;font-size:45px;'>: {6}</td>
//				</tr>
//                <tr>
//  
//                <td colspan='1'  style='height:0px;font-size:45px;'><span style='font-weight:bold'>&nbsp;&nbsp;Ph No</span></td>
//                <td colspan='1' style='height:0px;font-size:45px;'>: {8}</td>
//                </tr>
//				
//				<tr>
//					<td  colspan='3' style='height:44px;'>
//						<table style='width: 100%;' border='0' cellspacing='0' cellpadding='0'>
//							<tr>
//								<td valign='top' style='text-align: left; font-family: Arial; text-transform:uppercase; font-size: 2.65em; font-weight: bold; padding-left:10px; height: auto;'>
//									<span style='font-weight:bold'>&nbsp;Address :</span><br/>{7}<br/>&nbsp;
//								</td>
//							</tr>
//						</table>
//					</td>
//				</tr>
//				
//			</table>
//", operation.MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/Picture3.png")),
// MakeImageSrcData1(HttpContext.Current.Server.MapPath(Convert.ToString(dtnew.Rows[0]["imagepath"]))),
// Convert.ToString(dtnew.Rows[0]["Name"]),
// Convert.ToInt32(dtnew.Rows[0]["Code"]),
// Convert.ToString(dtnew.Rows[0]["roman_keyword"]),
// Convert.ToString(dtnew.Rows[0]["division"]),
// Convert.ToString(dtnew.Rows[0]["birthdate"]), Convert.ToString(dtnew.Rows[0]["Address"]).ToUpper(),
// Convert.ToString(dtnew.Rows[0]["Contact"]), acadmicyear);
//                sb.Append("</td>");
//                ////								<td>
//                ////									<img style='width:auto;height:55px;width:60px;top:8cm;margin-bottom:-2px;padding-left:20px;' src='{9}' alt='Stamp'/>
//                ////								</td>
//                if (xy == rt)
//                {
//                    sb.Append("</tr>");
//                    rt = rt + 5;
//                }
//                if ((rp - 1) == xy)
//                {
//                    sb.Append("</Table>");
//                    sb.Append("</div>");
//                    //     sb.Append("</div>");
//                    if (Convert.ToInt32(dtfiler.Rows.Count) > vs)
//                    {
//                        sb.Append("<p style='page-break-after:always; font-size: 0em;'></p>");
//                        vs += 10;
//                    }
//                }
//            }
//            using (StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + FileName + ".html", false))
//            {
//                sw.WriteLine(sb);
//                sw.Close();
//                sb = null;
//            }
//        }
//        catch (Exception e)
//        {

//        }
//        return FileName + ".html";
//    }



        public static string CreateStudentIDinHtml_New(DataTable dt, string FileName, Int32 Radio)
        {
            Int32 i = 0;
            //2238
            OperationClass operation = new OperationClass();
            try
            {
                StringBuilder sb = new StringBuilder();
                string dataLogo = "", Relation = "";
                string semesters = "";
                string path = HttpContext.Current.Server.MapPath("../Images/1.png");
                using (FileStream fs = new FileStream(path, FileMode.Open))
                {
                    byte[] byt = new byte[fs.Length];
                    fs.Read(byt, 0, (int)fs.Length);
                    dataLogo = HexEncoding.ToString(byt);
                }
                if (!Directory.Exists(HttpContext.Current.Server.MapPath("../reportfiles/")))
                    Directory.CreateDirectory(HttpContext.Current.Server.MapPath("../reportfiles/"));
                FileInfo ff = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/" + FileName + ".html"));
                if (ff.Exists)
                    ff.Delete();
                DataTable dtmain = operation.GetTable4Command(string.Format(@"select distinct CompanyCode,CompanyName,Address,acadmicyear from tblcompanymaster  
    	            where CompanyCode={0}", Convert.ToInt32(HttpContext.Current.Session["year"])));
                DataView dvV = new DataView(dt);
                DataTable dtfiler = dvV.ToTable(true, "Code", "Name", "birthdate");
                string acadmicyear = operation.ExecuteScalar4Command(@"select acadmicyear from tblcompanymaster where Isselected=1");
                string school = Convert.ToString(dtmain.Rows[0]["CompanyName"]);
                string date = System.DateTime.Today.ToString("dd/MM/yyyy");
                string address = Convert.ToString(dtmain.Rows[0]["Address"]);
                var str = address.Split(','); string a = "", b = "";
                for (int ie = 0; ie < str.Length; ie++)
                {
                    if (ie > 2)
                        b = b + " " + str[ie];
                    else if (ie < 3)
                        a = a + " " + str[ie];
                }
                int rt = 3, rx = 0, rp = 0, vs = 10;
                for (int xy = 0; xy < dtfiler.Rows.Count; xy++)
                {
                    DataView dvdetails = new DataView(dt, "Code=" + Convert.ToString(dtfiler.Rows[xy][0]), "", DataViewRowState.CurrentRows);
                    DataTable dtnew = dvdetails.ToTable();
                    //  if (xy == rp)
                    // {
                    sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
                    sb.Append("<head>");
                    sb.Append("<style type='text/css'>");
                    sb.Append(".divs {background-color: white;width:100%; border: 1px solid navy; }");
                    sb.Append(".tdclass {text-align:left;font-family:verdana;font-size:9px;font-weight:bold; }");
                    sb.Append("</style>");
                    sb.Append("</head>");
                    sb.Append("<div style='vertical-align: middle; display:inline-block; margin: 3px auto;'>");
                    //sb.Append("<div class='' style='border: solid 1px;'>");
                    sb.Append("<Table border='0' cellspacing='1' cellpadding='0' style='padding-left:0px; background:white;'>");
                    // rp = rp + 10;
                    // }
                    //  if (xy == rx)
                    //{
                    sb.Append("<tr>");
                    //  rx = rx + 4;
                    //}
                    sb.Append("<td style='width:226px;padding:0.3em;padding-top: 0px;padding-right: 7px;padding-left: 0px;'>");
                    // sb.Append("<td style='width:200px; padding:0em; padding-top:0px;'>");
                    string Addrss = Convert.ToString(dtnew.Rows[0]["Address"]);
                    string sub = "", sub1 = "", sub2 = "";
                    string a1 = "0";
                    int ac = 0, rt1 = 0;

                    for (int v = 1; v <= Convert.ToInt32(Addrss.Length / 22); v++)
                    {
                        rt1 = Convert.ToInt32(Addrss.Length) - ac;
                        if (rt1 >= 22 && v == 1)
                            sub = Addrss.Substring(Convert.ToInt32(a1), 22);

                        if (v == 1)
                            a1 = "23";
                        else
                            a1 = "22";
                        ac += Convert.ToInt32(a1);
                    }

                    string[] Addr = Addrss.Split(new Char[] { ' ' });
                    string Addr1 = "", Addr2 = "";
                    //for (int v = 22; v < Addrss.Length; v++)
                    //{
                    //    //Addr2=
                    //}
                    string college = ""; string style = "";

                    string subAddr = sub != "" && sub1 == "" && sub2 == "" ? sub : sub != "" && sub1 != "" && sub2 == "" ? sub + "<br/>" + sub1 :
        sub != "" && sub1 != "" && sub2 != "" ? sub + "<br/>" + sub1 + "<br/>" + sub2 : sub;

                    sb.AppendFormat(@"<table style='width:236px;height:353px; border: 1px dotted black;padding:1px;' border='0'>
                                <tr> <td colspan='4'>&nbsp;&nbsp;<img style='width:212px;height: 85px;' src='{0}'/></td> </tr>
<tr><td colspan='4' style='text-align:center;font-family:verdana;font-size:0.7em;font-weight:bold;'>{10}</td></tr>
<tr><td align='center' colspan='4'><img style='width:75px;height:71px;' src='{1}'/></td></tr>

<tr><td colspan='4' class='tdclass' style='vertical-align: middle;text-align: center;'>{2}</td></tr>

<tr><td class='tdclass' colspan='1' style='width: 79px;'>&emsp;Student Code</td> <td class='tdclass' colspan='' style=' width: 50px;'>: {3}</td>
<td class='tdclass' style='width: 39px;'>Roll No</td> <td class='tdclass'>: {11}</td></tr>

<tr><td colspan='' class='tdclass'>&emsp;Standard </td>
<td colspan='' class='tdclass' style='width: 51px;'>: {4}</td><td colspan='' class='tdclass' style='width: 33px;'>Division</td><td colspan='' class='tdclass'>: {5}</td></tr>
<tr><td></td><td></td> </tr>

<tr><td class='tdclass' colspan='1'>&emsp;D.O.B&emsp;&emsp;&emsp;&nbsp;&nbsp;:</td> <td class='tdclass' colspan='1'>{6}</td>
 <td colspan='3' rowspan='3' style=''> <img style='width: 68px;height: 30px;padding-left:0px;margin-top: 17px;' src='{12}'/> </td> </tr>
<tr> <td rowspan='1' class='tdclass' style=''>&emsp;Aadhaar No&nbsp;:</td>
<td colspan='1' class='tdclass' style='width: 61px;'>{9}</td></tr>
<tr> <td rowspan='1' class='tdclass'>&emsp;Contact&emsp;&emsp;&nbsp;:</td><td rowspan='1' class='tdclass' style='width: 64px;'>{8}</td></tr>
<tr><td class='tdclass' style='text-align:  right;padding-right: 17px;'colspan='4'>Principal</td></tr>
<tr><td colspan='4' style='height: 37px;text-align: center;'>
<table style='width: 100%;' border='0' cellspacing='0' cellpadding='0'>
  <table><tr><td valign='top' style='text-align: center;font-family: Arial;text-transform:uppercase;font-size: 0.55em;font-weight: bold;/* padding-left: 3px; */height: auto;width: 231px;'>
<b style='color:  red;'>{7}</b></td></tr>

  </table></table>
", operation.MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/IRISHEADERICARD.jpg")),
     MakeImageSrcData1(HttpContext.Current.Server.MapPath(Convert.ToString(dtnew.Rows[0]["imagepath"]))),
     Convert.ToString(dtnew.Rows[0]["Name"]),
     Convert.ToInt32(dtnew.Rows[0]["Code"]),
     Convert.ToString(dtnew.Rows[0]["roman_keyword"]),
     Convert.ToString(dtnew.Rows[0]["division"]),
     Convert.ToString(dtnew.Rows[0]["birthdate"]), Addrss.ToUpper(),
     Convert.ToString(dtnew.Rows[0]["Contact"]), Convert.ToString(dtnew.Rows[0]["AadharCard"].ToString() == "NULL" ? "" : dtnew.Rows[0]["AadharCard"].ToString()),
     Convert.ToString(dtnew.Rows[0]["acadmicyear"]),
     Convert.ToString(dtnew.Rows[0]["Roll No"]), operation.MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/Principal.jpg")));
                    sb.Append("</td>");
                    sb.Append("</tr>");

                    //                                                                <td>
                    //                                                                        <img style='width:auto;height:55px;width:60px;top:8cm;margin-bottom:-2px;padding-left:20px;' src='{9}' alt='Stamp'/>
                    //                                                                </td> 

                    //<tr>   AadharCard  Convert.ToString(dtnew.Rows[0]["Address"]).ToUpper()
                    //                     <td colspan='1' class='tdclass'>&emsp;Code</td>
                    //                     <td colspan='2' class='tdclass'>: {3}</td>
                    //                     <td colspan='3' class='tdclass'>Roll No</td>
                    //                     <td colspan='4' class='tdclass'>: {11}</td>
                    //             </tr>
                    if (xy == rt)
                    {
                        // sb.Append("</tr>");
                        rt = rt + 4;
                    }
                    //if ((rp - 1) == xy)
                    // {
                    sb.Append("</Table>");
                    sb.Append("</div>");
                    sb.Append("<p style='page-break-after:always; font-size: 0em;'></p>");
                    //     sb.Append("</div>");
                    // if (Convert.ToInt32(dtfiler.Rows.Count) > vs)
                    // {
                    //  sb.Append("<p style='page-break-after:always; font-size: 0em;'></p>");
                    //  vs += 10;
                    // }
                    // }
                }
                using (StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + FileName + ".html", false))
                {
                    sw.WriteLine(sb);
                    sw.Close();
                    sb = null;
                }
            }
            catch (Exception e)
            {

            }
            return FileName + ".html";
        }



//    public static string CreateStudentIDinHtml_New(DataTable dt, string FileName, Int32 Radio)
//    {
//        Int32 i = 0;
//        //2238
//        OperationClass operation = new OperationClass();
//        try
//        {
//            StringBuilder sb = new StringBuilder();
//            string dataLogo = "", Relation = "";
//            string semesters = "";
//            //string path = HttpContext.Current.Server.MapPath("../Images/Picture3.png");
//            //using (FileStream fs = new FileStream(path, FileMode.Open))
//            //{
//            //    byte[] byt = new byte[fs.Length];
//            //    fs.Read(byt, 0, (int)fs.Length);
//            //    dataLogo = HexEncoding.ToString(byt);
//            //}
//            string path = HttpContext.Current.Server.MapPath("../Images/1.png");
//            using (FileStream fs = new FileStream(path, FileMode.Open))
//            {
//                byte[] byt = new byte[fs.Length];
//                fs.Read(byt, 0, (int)fs.Length);
//                dataLogo = HexEncoding.ToString(byt);
//            }
//            if (!Directory.Exists(HttpContext.Current.Server.MapPath("../reportfiles/")))
//                Directory.CreateDirectory(HttpContext.Current.Server.MapPath("../reportfiles/"));
//            FileInfo ff = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/" + FileName + ".html"));
//            if (ff.Exists)
//                ff.Delete();
//            DataTable dtmain = operation.GetTable4Command(string.Format(@"select distinct CompanyCode,CompanyName,Address,acadmicyear from tblcompanymaster  
//                    where CompanyCode={0}", Convert.ToInt32(HttpContext.Current.Session["year"])));
//            DataView dvV = new DataView(dt);
//            DataTable dtfiler = dvV.ToTable(true, "Code", "Name", "birthdate");
//            // string school = Convert.ToString(dtmain.Rows[0]["CompanyName"]);
//            //string date = System.DateTime.Today.ToString("dd/MM/yyyy");
//            //string address = Convert.ToString(dtmain.Rows[0]["Address"]);
//            //var str = address.Split(','); string a = "", b = "";
//            //for (int ie = 0; ie < str.Length; ie++)
//            //{
//            //    if (ie > 2)
//            //        b = b + " " + str[ie];
//            //    else if (ie < 3)
//            //        a = a + " " + str[ie];
//            //}
//            int rt = 3, rx = 0, rp = 0, vs = 10;
//            for (int xy = 0; xy < dtfiler.Rows.Count; xy++)
//            {
//                DataView dvdetails = new DataView(dt, "Code=" + Convert.ToString(dtfiler.Rows[xy][0]), "", DataViewRowState.CurrentRows);
//                DataTable dtnew = dvdetails.ToTable();
//                //  if (xy == rp)
//                // {
//                sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
//                sb.Append("<head>");
//                sb.Append("<style type='text/css'>");
//                sb.Append(".divs {background-color: white;width:100%; border: 1px solid navy; }");
//                sb.Append(".tdclass {text-align:left;font-family:verdana;font-size:9px;font-weight:bold; }");
//                sb.Append("</style>");
//                sb.Append("</head>");
//                sb.Append("<div style='vertical-align: middle; display:inline-block; margin: 3px auto;'>");
//                //sb.Append("<div class='' style='border: solid 1px;'>");
//                sb.Append("<Table border='0' cellspacing='1' cellpadding='0' style='padding-left:0px; background:white;'>");
//                // rp = rp + 10;
//                // }
//                //  if (xy == rx)
//                //{
//                sb.Append("<tr>");
//                //  rx = rx + 4;
//                //}
//                sb.Append("<td style='width:226px;padding:0.3em;padding-top: 0px;padding-right: 7px;padding-left: 0px;'>");
//                // sb.Append("<td style='width:200px; padding:0em; padding-top:0px;'>");
//                string Addrss = Convert.ToString(dtnew.Rows[0]["Address"]);
//                string sub = "", sub1 = "", sub2 = "";
//                string a1 = "0";
//                int ac = 0, rt1 = 0;

//                for (int v = 1; v <= Convert.ToInt32(Addrss.Length / 22); v++)
//                {
//                    rt1 = Convert.ToInt32(Addrss.Length) - ac;
//                    if (rt1 >= 22 && v == 1)
//                        sub = Addrss.Substring(Convert.ToInt32(a1), 22);

//                    if (v == 1)
//                        a1 = "23";
//                    else
//                        a1 = "22";
//                    ac += Convert.ToInt32(a1);
//                }

//                string[] Addr = Addrss.Split(new Char[] { ' ' });
//                string Addr1 = "", Addr2 = "";
//                //for (int v = 22; v < Addrss.Length; v++)
//                //{
//                //    //Addr2=
//                //}
//                string college = ""; string style = "";

//                string subAddr = sub != "" && sub1 == "" && sub2 == "" ? sub : sub != "" && sub1 != "" && sub2 == "" ? sub + "<br/>" + sub1 :
//    sub != "" && sub1 != "" && sub2 != "" ? sub + "<br/>" + sub1 + "<br/>" + sub2 : sub;

//                sb.AppendFormat(@"<table style='width:236px;height:353px; border: 1px dotted black;padding:1px;' border='0'>
//                                <tr> <td colspan='4'>&nbsp;&nbsp;<img style='width:212px;height: 85px;' src='{0}'/></td> </tr>
//<tr><td colspan='4' style='text-align:center;font-family:verdana;font-size:0.7em;font-weight:bold;'>{10}</td></tr>
//<tr><td align='center' colspan='4'><img style='width:75px;height:71px;' src='{1}'/></td></tr>
//
//<tr><td colspan='4' class='tdclass' style='vertical-align: middle;text-align: center;'>{2}</td></tr>
//
//<tr><td class='tdclass' colspan='1' style='width: 79px;'>&emsp;Student Code</td> <td class='tdclass' colspan='' style=' width: 50px;'>: {3}</td>
//<td class='tdclass' style='width: 39px;'>Roll No</td> <td class='tdclass'>: {11}</td></tr>
//
//<tr><td colspan='' class='tdclass'>&emsp;Standard </td>
//<td colspan='' class='tdclass' style='width: 51px;'>: {4}</td><td colspan='' class='tdclass' style='width: 33px;'>Division</td><td colspan='' class='tdclass'>: {5}</td></tr>
//<tr><td></td><td></td> </tr>
//
//<tr><td class='tdclass' colspan='1'>&emsp;D.O.B&emsp;&emsp;&emsp;&nbsp;&nbsp;:</td> <td class='tdclass' colspan='1'>{6}</td>
// <td colspan='3' rowspan='3' style=''> <img style='width: 68px;height: 30px;padding-left:0px;margin-top: 17px;' src='{12}'/> </td> </tr>
//<tr> <td rowspan='1' class='tdclass' style=''>&emsp;Aadhaar No&nbsp;:</td>
//<td colspan='1' class='tdclass' style='width: 61px;'>{9}</td></tr>
//<tr> <td rowspan='1' class='tdclass'>&emsp;Contact&emsp;&emsp;&nbsp;:</td><td rowspan='1' class='tdclass' style='width: 64px;'>{8}</td></tr>
//<tr><td class='tdclass' style='text-align:  right;padding-right: 17px;'colspan='4'>Principal</td></tr>
//<tr><td colspan='4' style='height: 37px;text-align: center;'>
//<table style='width: 100%;' border='0' cellspacing='0' cellpadding='0'>
//  <table><tr><td valign='top' style='text-align: center;font-family: Arial;text-transform:uppercase;font-size: 0.55em;font-weight: bold;/* padding-left: 3px; */height: auto;width: 231px;'>
//<b style='color:  red;'>{7}</b></td></tr>
//
//  </table></table>
//", operation.MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/IRISHEADERICARD.jpg")),
// MakeImageSrcData1(HttpContext.Current.Server.MapPath(Convert.ToString(dtnew.Rows[0]["imagepath"]))),
// Convert.ToString(dtnew.Rows[0]["Name"]),
// Convert.ToInt32(dtnew.Rows[0]["Code"]),
// Convert.ToString(dtnew.Rows[0]["roman_keyword"]),
// Convert.ToString(dtnew.Rows[0]["division"]),
// Convert.ToString(dtnew.Rows[0]["birthdate"]), Addrss.ToUpper(),
// Convert.ToString(dtnew.Rows[0]["Contact"]), Convert.ToString(dtnew.Rows[0]["AadharCard"].ToString() == "NULL" ? "" : dtnew.Rows[0]["AadharCard"].ToString()),
// Convert.ToString(dtnew.Rows[0]["acadmicyear"]),
// Convert.ToString(dtnew.Rows[0]["Roll No"]), operation.MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/Principal.jpg")));
//                sb.Append("</td>");
//                sb.Append("</tr>");

//                //                                                                <td>
//                //                                                                        <img style='width:auto;height:55px;width:60px;top:8cm;margin-bottom:-2px;padding-left:20px;' src='{9}' alt='Stamp'/>
//                //                                                                </td> 

//                //<tr>   AadharCard  Convert.ToString(dtnew.Rows[0]["Address"]).ToUpper()
//                //                     <td colspan='1' class='tdclass'>&emsp;Code</td>
//                //                     <td colspan='2' class='tdclass'>: {3}</td>
//                //                     <td colspan='3' class='tdclass'>Roll No</td>
//                //                     <td colspan='4' class='tdclass'>: {11}</td>
//                //             </tr>
//                if (xy == rt)
//                {
//                    // sb.Append("</tr>");
//                    rt = rt + 4;
//                }
//                //if ((rp - 1) == xy)
//                // {
//                sb.Append("</Table>");
//                sb.Append("</div>");
//                sb.Append("<p style='page-break-after:always; font-size: 0em;'></p>");
//                //     sb.Append("</div>");
//                // if (Convert.ToInt32(dtfiler.Rows.Count) > vs)
//                // {
//                //  sb.Append("<p style='page-break-after:always; font-size: 0em;'></p>");
//                //  vs += 10;
//                // }
//                // }
//            }
//            using (StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + FileName + ".html", false))
//            {
//                sw.WriteLine(sb);
//                sw.Close();
//                sb = null;
//            }
//        }
//        catch (Exception e)
//        {

//        }
//        return FileName + ".html";
//    }


    public static string MakeImageSrcData1(string filename)
    {
        if (Path.GetExtension(filename) != "")
        {
            FileStream fs = new FileStream(filename, FileMode.Open, FileAccess.Read);
            byte[] filebytes = new byte[fs.Length];
            fs.Read(filebytes, 0, Convert.ToInt32(fs.Length));//Path.GetExtension(filename).Split('.')[1] 
            return "data:image/jpg;base64," +
              Convert.ToBase64String(filebytes, Base64FormattingOptions.None);
        }
        else
        {
            return "";
        }
    }
}