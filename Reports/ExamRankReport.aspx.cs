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
using System.Globalization;
using System.IO;
using System.Text;




public partial class Document_ExamRankReport : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        //if (Session["UserName"] == null)
        //{
        //    Response.Redirect("~/frmlogin.aspx", false);
        //    return;
        //}
        //HttpContext.Current.Session["UserName"] = Session["UserName"];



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
    public static List<BusinessEntities> GetBatchcodemaster()
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();
        try
        {
            //  string sql = string.Format("select distinct batchcode from tblbatchcodemaster where acadmic_year={0} order by batchcode asc", Convert.ToInt32(HttpContext.Current.Session["Year"]));

            string sql = string.Format("select distinct batchcode,BatchId from tblbatchcodemaster where acadmic_year={0} order by BatchId asc", Convert.ToInt32(HttpContext.Current.Session["Year"]));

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
    public static List<BusinessEntities> GetDivision(string batchcode, string classname)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            string selectstatment = string.Format(@"select distinct batchcode,Class_Name,division,class_id from tblclassmaster where batchcode='{0}' and Class_Name='{1}' and acadmic_year={2}", batchcode, classname, Convert.ToInt32(HttpContext.Current.Session["Year"]));

            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                {
                    BusinessEntities business = new BusinessEntities();

                    business.strClass = Convert.ToString(rows["Class_Name"]).ToUpper();
                    business.Class = Convert.ToInt32(rows["class_id"]);
                    business.Division = Convert.ToString(rows["division"]).ToUpper();
                    business.BatchCode = Convert.ToString(rows["batchcode"]).ToUpper();
                    ilist.Add(business);
                }
            }
        }
        catch (Exception)
        {
        }
        return ilist;
    }


    public static string MakeImageSrcData(string filename)
    {
        FileStream fs = new FileStream(filename, FileMode.Open, FileAccess.Read);
        byte[] filebytes = new byte[fs.Length];
        fs.Read(filebytes, 0, Convert.ToInt32(fs.Length));
        return "data:image/png;base64," +
          Convert.ToBase64String(filebytes, Base64FormattingOptions.None);
    }

    [WebMethod]
    public static List<BusinessEntities> GetResultDetailsPrimary(string BatchId,  string standard, string division, string semester, string batchcode,string radio)
    {
        OperationClass opration = new OperationClass();
        //DataRow rowb = new DataRow();
        DataTable dtmain = new DataTable();
        DataTable Totalstudents = new DataTable();
        
         string CalculatMarks = "0", TotalStudentcount="",TotalMarks = "", asem = "", bsem = "", bsem1 = "", grac1 = "", grac2 = "", StudMarks = "0";
        asem = semester == "1" ? "1,3" : semester == "2" ? "2,4" : semester;
        bsem = semester == "1" ? "3" : semester == "2" ? "4" : semester;

        if (semester == "4")
        {
            bsem1 = semester == "3" ? "3" : semester == "4" ? "4" : semester;
        }
        else
        {
            bsem1 = semester == "3" ? "1" : semester == "4" ? "2" : semester;
        }


        string vs = "0", vs1 = "0";
        if (semester == "1")
        {
            vs = "1"; vs1 = "3";
        }
        else if (semester == "3")
        {
            vs = "0"; vs1 = "3";
        }
        else if (semester == "4")
        {
            vs = "0"; vs1 = "4";
        }
        else if (semester == "2")
        {
            vs = "2"; vs1 = "4";
        }

        DataTable dtgreensheet = new DataTable();

    
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        string sql = "", condition = "", condition1 = "";
        string semnew = "";
        try
        {

            if (semester == "1" || semester == "2")
            {
                # region semester


                if (semester == "1")
                {
                    semnew = "1,3";
                }
                else if (semester == "2")
                {
                    semnew = "2,4";
                }
                else if (semester == "3")
                {
                    semnew = "3";
                }
                else if (semester == "4")
                {
                    semnew = "4";
                }






                if (BatchId != "0" && BatchId.ToLower() != "select")
                {
                    condition += " and a.batch_Code='" + BatchId + "'";
                    condition1 += " and a.batchCode='" + BatchId + "'";
                }
                if (standard != "" && standard != "0" && standard.ToLower() != "select")
                {
                    condition += " and a.class_id=ltrim(rtrim('" + standard + "'))";
                    condition1 += " and a.class_name='" + standard + "'";
                }
                if (division != "0" && division.ToLower() != "select")
                {
                    condition += " and a.division='" + division + "'";
                    condition1 += " and b.division='" + division + "'";
                }


                if (semester == "1" || semester == "2")
                {
                    if (semester != "")
                        condition += " and a.semester in (" + semnew + ")";

                }
                else
                {
                    if (semester != "")
                        condition += " and a.semester=" + semester;
                }





                //student count



                if (semester == "1" || semester == "2")
                {
                    TotalStudentcount = string.Format(@"select count( distinct Student_Code) from tblcoursemaster a,tblstudentMarksDetails b,tblstudentmaster c,tblclassmaster d,tblcompanymaster e,tbladmissionfeemaster f  
where b.Semester in ({5}) and a.class_name=b.Class_Id and b.Class_Id=d.Class_Name and b.Division=d.division and a.Acadmic_year=d.Acadmic_year and b.Acadmic_year={0} {2} and
b.StudentCode=c.Student_Code and a.subjectCode=b.subjectcode and a.Acadmic_year=e.CompanyCode and a.acadmic_year=b.Acadmic_year and a.Semester=b.Semester and a.Exam=b.Exam and convert(varchar,b.studentcode)=f.applicant_type
and f.gr_number=c.gr_number 
union 
select count( distinct Student_Code) from tblstudentMarksDetails a,tblcoursemaster c,tblstudentmaster b,tblclassmaster d,tblcompanymaster e,tbladmissionfeemaster f 
where a.Class_Id=d.Class_Name and c.class_name=d.Class_Name and a.Class_Id=c.class_name and a.Division=d.division and a.Acadmic_year=d.Acadmic_year and a.Acadmic_year=e.CompanyCode 
and a.Acadmic_year=c.acadmic_year and a.StudentCode=b.Student_Code  and a.Semester=c.Semester  and a.subjectcode=c.subjectCode and a.Exam=c.Exam and a.subjectCode=c.subjectcode and 
 a.Acadmic_year={0} {1} and convert(varchar,a.studentcode)=f.applicant_type and f.gr_number=b.gr_number 

", Convert.ToInt32(HttpContext.Current.Session["Year"]), condition, condition1, vs1, vs, semnew);
                }
                else
                {
                    TotalStudentcount = string.Format(@"select count( distinct Student_Code) from tblcoursemaster a,tblstudentMarksDetails b,tblstudentmaster c,tblclassmaster d,tblcompanymaster e,tbladmissionfeemaster f  
where b.Semester={3} and a.class_name=b.Class_Id and b.Class_Id=d.Class_Name and b.Division=d.division and a.Acadmic_year=d.Acadmic_year and b.Acadmic_year={0} {2} and
b.StudentCode=c.Student_Code and a.subjectCode=b.subjectcode and a.Acadmic_year=e.CompanyCode and a.acadmic_year=b.Acadmic_year and a.Semester=b.Semester and a.Exam=b.Exam and convert(varchar,b.studentcode)=f.applicant_type
and f.gr_number=c.gr_number 
union 
select count( distinct Student_Code) from tblstudentMarksDetails a,tblcoursemaster c,tblstudentmaster b,tblclassmaster d,tblcompanymaster e,tbladmissionfeemaster f 
where a.Class_Id=d.Class_Name and c.class_name=d.Class_Name and a.Class_Id=c.class_name and a.Division=d.division and a.Acadmic_year=d.Acadmic_year and a.Acadmic_year=e.CompanyCode 
and a.Acadmic_year=c.acadmic_year and a.StudentCode=b.Student_Code  and a.Semester=c.Semester  and a.subjectcode=c.subjectCode and a.Exam=c.Exam and a.subjectCode=c.subjectcode and 
a.Semester={4}  and a.Acadmic_year={0} {1} and convert(varchar,a.studentcode)=f.applicant_type and f.gr_number=b.gr_number 

group by Student_Code,a.Class_Id,uid,a.Exam,b.SurName,b.Name,b.Father_Name,a.Batch_Code,a.subjectcode,Title,acadmicyear,address,f.gr_number,CompanyName,Roman_Keyword,a.Division,Res_Address,
Self_Moblie_Number,Mother_Name,Mother_Tounge,Father_Occupation,Mother_Occupation,Height,Weight,Email_Address,Birth_date,MaxMarks,a.Roll_Number,a.Marks,c.subject_ID
", Convert.ToInt32(HttpContext.Current.Session["Year"]), condition, condition1, vs1, vs, semnew);
                }
                Totalstudents = opration.GetTable4Command(TotalStudentcount);


                HttpContext.Current.Session["studentcount"] = Totalstudents.Rows[0][0];


                // total details 

                if (semester == "1" || semester == "2")
                {
                    sql = string.Format(@"select distinct Student_Code,a.subject_ID,a.class_name Batch_for,uid,upper(c.SurName+' '+c.Name+' '+c.Father_Name +' '+c.Mother_Name) Name,ltrim(rtrim(UPPER(c.FATHER_NAME))) FATHER_NAME,
b.Batch_Code Batch,a.subjectcode,Title,acadmicyear,upper(e.address) address,f.gr_number,upper(CompanyName) CompanyName ,Roman_Keyword Std,b.Division,Res_Address,Self_Moblie_Number,Mother_Name,Mother_Tounge,Father_Occupation,
Mother_Occupation,Height,Weight,Email_Address,convert(varchar(12),Birth_date,103) Birth_date,b.roll_number RN
from tblcoursemaster a,tblstudentMarksDetails b,tblstudentmaster c,tblclassmaster d,tblcompanymaster e,tbladmissionfeemaster f  
where b.Semester in ({5}) and a.class_name=b.Class_Id and b.Class_Id=d.Class_Name and b.Division=d.division and a.Acadmic_year=d.Acadmic_year and b.Acadmic_year={0} {2} and
b.StudentCode=c.Student_Code and a.subjectCode=b.subjectcode and a.Acadmic_year=e.CompanyCode and a.acadmic_year=b.Acadmic_year and a.Semester=b.Semester and a.Exam=b.Exam and convert(varchar,b.studentcode)=f.applicant_type
and f.gr_number=c.gr_number  
union 
select distinct Student_Code,c.subject_ID,a.Class_Id Batch_for,uid,upper(b.SurName+' '+b.Name+' '+b.Father_Name +' '+b.Mother_Name) Name,ltrim(rtrim(UPPER(b.FATHER_NAME))) FATHER_NAME,a.Batch_Code Batch,
a.subjectcode,Title,acadmicyear,upper(e.address) address,f.gr_number,upper(CompanyName) CompanyName ,Roman_Keyword Std,a.Division,Res_Address,Self_Moblie_Number,Mother_Name,Mother_Tounge,Father_Occupation,
Mother_Occupation,Height,Weight,Email_Address,convert(varchar(12),Birth_date,103) Birth_date,a.roll_number RN
from tblstudentMarksDetails a,tblcoursemaster c,tblstudentmaster b,tblclassmaster d,tblcompanymaster e,tbladmissionfeemaster f 
where a.Class_Id=d.Class_Name and c.class_name=d.Class_Name and a.Class_Id=c.class_name and a.Division=d.division and a.Acadmic_year=d.Acadmic_year and a.Acadmic_year=e.CompanyCode 
and a.Acadmic_year=c.acadmic_year and a.StudentCode=b.Student_Code  and a.Semester=c.Semester  and a.subjectcode=c.subjectCode and a.Exam=c.Exam and a.subjectCode=c.subjectcode and 
 a.Acadmic_year={0} {1} and convert(varchar,a.studentcode)=f.applicant_type and f.gr_number=b.gr_number 

group by Student_Code,a.Class_Id,uid,a.Exam,b.SurName,b.Name,b.Father_Name,a.Batch_Code,a.subjectcode,Title,acadmicyear,address,f.gr_number,CompanyName,Roman_Keyword,a.Division,Res_Address,
Self_Moblie_Number,Mother_Name,Mother_Tounge,Father_Occupation,Mother_Occupation,Height,Weight,Email_Address,Birth_date,MaxMarks,a.Roll_Number,a.Marks,c.subject_ID
order by RN
", Convert.ToInt32(HttpContext.Current.Session["Year"]), condition, condition1, vs1, vs, semnew);
                }

                else
                {
                    sql = string.Format(@"select distinct Student_Code,a.subject_ID,a.class_name Batch_for,uid,upper(c.SurName+' '+c.Name+' '+c.Father_Name +' '+c.Mother_Name) Name,ltrim(rtrim(UPPER(c.FATHER_NAME))) FATHER_NAME,
b.Batch_Code Batch,a.subjectcode,Title,acadmicyear,upper(e.address) address,f.gr_number,upper(CompanyName) CompanyName ,Roman_Keyword Std,b.Division,Res_Address,Self_Moblie_Number,Mother_Name,Mother_Tounge,Father_Occupation,
Mother_Occupation,Height,Weight,Email_Address,convert(varchar(12),Birth_date,103) Birth_date,b.roll_number RN
from tblcoursemaster a,tblstudentMarksDetails b,tblstudentmaster c,tblclassmaster d,tblcompanymaster e,tbladmissionfeemaster f  
where b.Semester={3} and a.class_name=b.Class_Id and b.Class_Id=d.Class_Name and b.Division=d.division and a.Acadmic_year=d.Acadmic_year and b.Acadmic_year={0} {2} and
b.StudentCode=c.Student_Code and a.subjectCode=b.subjectcode and a.Acadmic_year=e.CompanyCode and a.acadmic_year=b.Acadmic_year and a.Semester=b.Semester and a.Exam=b.Exam and convert(varchar,b.studentcode)=f.applicant_type
and f.gr_number=c.gr_number  
union 
select distinct Student_Code,c.subject_ID,a.Class_Id Batch_for,uid,upper(b.SurName+' '+b.Name+' '+b.Father_Name +' '+b.Mother_Name) Name,ltrim(rtrim(UPPER(b.FATHER_NAME))) FATHER_NAME,a.Batch_Code Batch,
a.subjectcode,Title,acadmicyear,upper(e.address) address,f.gr_number,upper(CompanyName) CompanyName ,Roman_Keyword Std,a.Division,Res_Address,Self_Moblie_Number,Mother_Name,Mother_Tounge,Father_Occupation,
Mother_Occupation,Height,Weight,Email_Address,convert(varchar(12),Birth_date,103) Birth_date,a.roll_number RN
from tblstudentMarksDetails a,tblcoursemaster c,tblstudentmaster b,tblclassmaster d,tblcompanymaster e,tbladmissionfeemaster f 
where a.Class_Id=d.Class_Name and c.class_name=d.Class_Name and a.Class_Id=c.class_name and a.Division=d.division and a.Acadmic_year=d.Acadmic_year and a.Acadmic_year=e.CompanyCode 
and a.Acadmic_year=c.acadmic_year and a.StudentCode=b.Student_Code  and a.Semester=c.Semester  and a.subjectcode=c.subjectCode and a.Exam=c.Exam and a.subjectCode=c.subjectcode and 
a.Semester={4}  and a.Acadmic_year={0} {1} and convert(varchar,a.studentcode)=f.applicant_type and f.gr_number=b.gr_number 

group by Student_Code,a.Class_Id,uid,a.Exam,b.SurName,b.Name,b.Father_Name,a.Batch_Code,a.subjectcode,Title,acadmicyear,address,f.gr_number,CompanyName,Roman_Keyword,a.Division,Res_Address,
Self_Moblie_Number,Mother_Name,Mother_Tounge,Father_Occupation,Mother_Occupation,Height,Weight,Email_Address,Birth_date,MaxMarks,a.Roll_Number,a.Marks,c.subject_ID
order by RN
", Convert.ToInt32(HttpContext.Current.Session["Year"]), condition, condition1, vs1, vs);
                }
                dtgreensheet = opration.GetTable4Command(sql);
                if (dtgreensheet.Rows.Count > 0)
                {
                    dtmain.Columns.AddRange(new DataColumn[]
                {                                     
                    new DataColumn("Batch_for"),                
                    new DataColumn("Name"),             new DataColumn("acadmicyear"),
                    new DataColumn("std"),              new DataColumn("Division"),
                    new DataColumn("Student_Code"),     new DataColumn("GRNumber"),
                    new DataColumn("FatherName"),       new DataColumn("fatheroccu"),
                    new DataColumn("MotherName"),       new DataColumn("motheroccu"),//10
                    new DataColumn("Mother_Tongue"),    new DataColumn("BirthDate"),                    
                    new DataColumn("SelfMobileNumber"), new DataColumn("ResidentialAddress"),            
                    new DataColumn("email"),            new DataColumn("height"),
                    new DataColumn("weight"),           new DataColumn("Exam"),
                    new DataColumn("subjectcode"),      new DataColumn("subjecttitle"),//20
                    new DataColumn("RN"), //21
                    new DataColumn("DDOMaxMarks"),new DataColumn("OWMaxMarks"),//23
                    new DataColumn("PEMaxMarks"), new DataColumn("ACMaxMarks"),//25
                    new DataColumn("PROMaxMarks"), new DataColumn("TOBMaxMarks"),//27
                    new DataColumn("HCWMaxMarks"), new DataColumn("OTHMaxMarks"),//29
                    new DataColumn("TotalMax1"),
                    new DataColumn("THEMaxMarks"), new DataColumn("OPMaxMarks"),    //32         
                    new DataColumn("PRAMaxMarks"),new DataColumn("TotalMax2"),//34

                    new DataColumn("DDO"),          new DataColumn("OW"),//36
                    new DataColumn("PE"),           new DataColumn("AC"),//38
                    new DataColumn("PRO"),          new DataColumn("TOB"),//40
                    new DataColumn("HCW"),          new DataColumn("OTH"),//42
                    new DataColumn("TotalStud1"),
                    new DataColumn("THE"),          new DataColumn("OP"),   //45
                    new DataColumn("PRA"),new DataColumn("TotalStud2"),//47
                    new DataColumn("UID"), new DataColumn("Grc1"), new DataColumn("Grc2"),//48
                });
                    DataView dvfilter = new DataView(dtgreensheet);
                    DataTable dt = dvfilter.ToTable(true, "student_code", "subjectcode");
                    foreach (DataRow rows in dt.Rows)
                    {
                        string sqlminmax = "";
                        if (semester == "1" || semester == "2")
                        {
                            sqlminmax = string.Format(@"select distinct convert(int,Exam) Exam from tblcoursemaster where 
semester in ({4}) and batchCode='{1}'  and subjectCode='{2}' and class_name=ltrim(rtrim('{3}')) order by convert(int,Exam) asc", bsem1, BatchId, Convert.ToString(rows["subjectcode"]), standard, semnew);
                        }
                        else
                        {
                            sqlminmax = string.Format(@"select distinct convert(int,Exam) Exam from tblcoursemaster where 
semester in ({0}) and batchCode='{1}'  and subjectCode='{2}' and class_name=ltrim(rtrim('{3}')) order by convert(int,Exam) asc", bsem1, BatchId, Convert.ToString(rows["subjectcode"]), standard);

                        }
                        DataTable dtMinMax = opration.GetTable4Command(sqlminmax);

                        DataView dvstudentwise = new DataView(dtgreensheet, "Student_Code=" + Convert.ToString(rows["Student_Code"]) + " and subjectcode='" + Convert.ToString(rows["subjectcode"]) + "'", "", DataViewRowState.OriginalRows);
                        DataRow row = dtmain.NewRow();

                        foreach (DataRow rr in dvstudentwise.ToTable().Rows)
                        {
                            row[0] = rr["Batch_for"];
                            row[1] = rr["Name"]; row[2] = rr["acadmicyear"];
                            row[3] = rr["std"]; row[4] = rr["division"];
                            row[5] = rr["Student_Code"]; row[6] = rr["gr_number"];
                            row[7] = rr["Father_Name"]; row[8] = rr["father_occupation"];
                            row[9] = rr["Mother_Name"]; row[10] = rr["Mother_Occupation"];
                            row[11] = rr["Mother_Tounge"]; row[12] = rr["Birth_date"];
                            row[13] = rr["Self_Moblie_Number"]; row[14] = rr["Res_Address"];
                            row[15] = rr["Email_Address"]; row[16] = rr["Height"];
                            row[17] = rr["Weight"]; row[18] = 0; //row[18] = rr["exam"];
                            row[19] = rr["subjectcode"]; row[20] = rr["title"];
                            row[21] = rr["RN"];
                            row[22] = 0; row[23] = 0; row[24] = 0; row[25] = 0; row[26] = 0; row[27] = 0; row[28] = 0; row[29] = 0; row[30] = 0;
                            row[31] = 0; row[32] = 0; row[33] = 0; row[34] = 0; row[35] = 0; row[36] = 0; row[37] = 0; row[38] = 0; row[39] = 0; row[40] = 0;
                            row[41] = 0; row[42] = 0; row[43] = 0; row[44] = 0; row[45] = 0; row[46] = 0; row[49] = 0; row[50] = 0;
                            row[48] = rr["uid"];

                            if (dtMinMax != null && dtMinMax.Rows.Count > 0)
                            {
                                Int32 Total1 = 0, Total2 = 0, StudTotal1 = 0, StudTotal2 = 0;
                                string StudTotal2ninth = "";
                                string sqlminmax1 = "";
                                foreach (DataRow rowsa in dtMinMax.Rows)
                                {


                                    if (BatchId.ToString().ToUpper() == "PRIMARY")
                                    {
                                        sqlminmax1 = opration.ExecuteScalar4Command(string.Format(@"
                                        select sum(isnull(convert(int,replace(MaxMarks,'NA','')),0)) from tblcoursemaster a 
                                        where class_name='{2}' and a.acadmic_year={0} and Exam='{3}' and subjectCode='{1}' and Semester in({4},{5})",
          Convert.ToInt32(HttpContext.Current.Session["year"]), Convert.ToString(rows["subjectcode"]), Convert.ToString(rr["batch_for"]), rowsa["Exam"], vs1, vs));
                                    }
                                    else
                                    {
                                        sqlminmax1 = opration.ExecuteScalar4Command(string.Format(@"
                                        select sum(isnull(convert(int,replace(MaxMarks,'NAA','')),0)) from tblcoursemaster a 
                                        where class_name='{2}' and a.acadmic_year={0} and Exam='{3}' and subjectCode='{1}' and Semester in({4},{5})",
           Convert.ToInt32(HttpContext.Current.Session["year"]), Convert.ToString(rows["subjectcode"]), Convert.ToString(rr["batch_for"]), rowsa["Exam"], vs1, vs));
                                    }


                                    if (Convert.ToInt32(rr["subjectcode"]) > 12)
                                    {
                                        StudMarks = opration.ExecuteScalar4Command(string.Format(@"
(select marks from tblstudentMarksDetails where class_id=ltrim(rtrim('{0}')) and division='{1}' and semester in({6},{7}) and StudentCode={2} 
and subjectcode={3}  and Acadmic_year={4} and Exam={5})",
                               Convert.ToString(rr["batch_for"]), Convert.ToString(rr["division"]), Convert.ToString(rr["Student_Code"]), Convert.ToInt32(rr["subjectcode"]), Convert.ToInt32(HttpContext.Current.Session["year"]), Convert.ToInt32(rowsa["Exam"]), vs, vs1));
                                    }
                                    else
                                    {
                                        if (dtgreensheet.Rows[0]["Batch_for"].ToString() == "IX" || dtgreensheet.Rows[0]["Batch_for"].ToString() == "X")
                                        {
                                            StudMarks = opration.ExecuteScalar4Command(string.Format(@"(select isnull(sum( convert(int,replace(Marks ,'A',' '))),0) +
(select isnull(sum( convert(int,replace(Grace ,'NAA',' '))),0) from tblstudentGraceDetails where class_id=ltrim(rtrim('{0}')) and division='{1}' and semester  in({6},{7}) and StudentCode={2} 
and subjectcode={3}  and Acadmic_year={4} and Exam={5}) from tblstudentMarksDetails where class_id=ltrim(rtrim('{0}')) and division='{1}' and semester  in({6},{7}) and StudentCode={2} 
and subjectcode={3}  and Acadmic_year={4} and Exam={5})",
                                         Convert.ToString(rr["batch_for"]), Convert.ToString(rr["division"]), Convert.ToString(rr["Student_Code"]), Convert.ToInt32(rr["subjectcode"]), Convert.ToInt32(HttpContext.Current.Session["year"]), Convert.ToInt32(rowsa["Exam"]), vs, vs1));
                                            //fro grace semestere
                                            grac1 = opration.ExecuteScalar4Command(string.Format(@"select sum(isnull(convert(int,replace(Grace,'A',0)),0)) from tblstudentGraceDetails 
where class_id=ltrim(rtrim('{0}')) and division='{1}' and semester in({7}) 
and subjectcode={3}  and Acadmic_year={4} and StudentCode={2} ", Convert.ToString(rr["batch_for"]), Convert.ToString(rr["division"]), Convert.ToString(rr["Student_Code"]), Convert.ToInt32(rr["subjectcode"]), Convert.ToInt32(HttpContext.Current.Session["year"]), Convert.ToInt32(rowsa["Exam"]), vs, vs1));
                                            //fro grace unit
                                            grac2 = opration.ExecuteScalar4Command(string.Format(@"select sum(isnull(convert(int,replace(Grace,'A',0)),0)) from tblstudentGraceDetails 
where class_id=ltrim(rtrim('{0}')) and division='{1}' and semester in({6}) 
and subjectcode={3}  and Acadmic_year={4} and StudentCode={2} ", Convert.ToString(rr["batch_for"]), Convert.ToString(rr["division"]), Convert.ToString(rr["Student_Code"]), Convert.ToInt32(rr["subjectcode"]), Convert.ToInt32(HttpContext.Current.Session["year"]), Convert.ToInt32(rowsa["Exam"]), vs, vs1));

                                        }
                                        else
                                        {
                                            StudMarks = opration.ExecuteScalar4Command(string.Format(@"
(select isnull(sum( convert(int,replace(Marks ,'A',' '))),0) from tblstudentMarksDetails where class_id=ltrim(rtrim('{0}')) and division='{1}' and semester in({6},{7}) and StudentCode={2} 
and subjectcode={3}  and Acadmic_year={4} and Exam={5})",
                                         Convert.ToString(rr["batch_for"]), Convert.ToString(rr["division"]), Convert.ToString(rr["Student_Code"]), Convert.ToInt32(rr["subjectcode"]), Convert.ToInt32(HttpContext.Current.Session["year"]), Convert.ToInt32(rowsa["Exam"]), vs, vs1));
                                        }
                                    }
                                    switch (Convert.ToString(rowsa["Exam"]))
                                    {
                                        case "8":

                                            row[22] = sqlminmax1 == "" ? "0" : sqlminmax1;
                                            Total1 += Convert.ToInt32(sqlminmax1 == "" ? "0" : sqlminmax1);
                                            if (Convert.ToString(StudMarks) != "" && Convert.ToString(StudMarks) != "0" && Convert.ToString(StudMarks) != "null" && Convert.ToString(StudMarks).ToUpper() != "A" && Convert.ToString(StudMarks).ToLower() != "naa")
                                            {
                                                row[35] = StudMarks;
                                            }
                                            else
                                            {
                                                row[35] = "0";
                                            }
                                            //for semester grace
                                            // row[49] = grac1 == "" ? "0" : grac1;
                                            if (Convert.ToString(grac1) != "" && Convert.ToString(grac1) != "0" && Convert.ToString(grac1) != "null" && Convert.ToString(grac1).ToUpper() != "A" && Convert.ToString(grac1).ToLower() != "naa")
                                            {
                                                row[49] = grac1;
                                            }
                                            else
                                            {
                                                row[49] = "0";
                                            }
                                            //for unit grace

                                            // row[50] = grac2 == "" ? "0" : grac2;

                                            if (Convert.ToString(grac2) != "" && Convert.ToString(grac2) != "0" && Convert.ToString(grac2) != "null" && Convert.ToString(grac2).ToUpper() != "A" && Convert.ToString(grac2).ToLower() != "naa")
                                            {
                                                row[50] = grac2;
                                            }
                                            else
                                            {
                                                row[50] = "0";
                                            }
                                            //end grace
                                            StudTotal1 += Convert.ToInt32(StudMarks == "" ? "0" : StudMarks);

                                            break;
                                        case "9":

                                            row[23] = sqlminmax1 == "" ? "0" : sqlminmax1;
                                            Total1 += Convert.ToInt32(sqlminmax1 == "" ? "0" : sqlminmax1);
                                            if (Convert.ToString(StudMarks) != "" && Convert.ToString(StudMarks) != "null" && Convert.ToString(StudMarks).ToUpper() != "A" && Convert.ToString(StudMarks).ToLower() != "naa")
                                                row[36] = StudMarks;
                                            else
                                                row[36] = "0";
                                            StudTotal1 += Convert.ToInt32(StudMarks == "" ? "0" : StudMarks);

                                            break;
                                        case "10":

                                            row[24] = sqlminmax1 == "" ? "0" : sqlminmax1;
                                            Total1 += Convert.ToInt32(sqlminmax1 == "" ? "0" : sqlminmax1);
                                            if (Convert.ToString(StudMarks) != "" && Convert.ToString(StudMarks) != "null" && Convert.ToString(StudMarks).ToUpper() != "A" && Convert.ToString(StudMarks).ToLower() != "naa")
                                                row[37] = StudMarks;
                                            else
                                                row[37] = "0";
                                            StudTotal1 += Convert.ToInt32(StudMarks == "" ? "0" : StudMarks);

                                            break;
                                        case "11":

                                            row[25] = sqlminmax1 == "" ? "0" : sqlminmax1;
                                            Total1 += Convert.ToInt32(sqlminmax1 == "" ? "0" : sqlminmax1);
                                            if (Convert.ToString(StudMarks) != "" && Convert.ToString(StudMarks) != "null" && Convert.ToString(StudMarks).ToUpper() != "A" && Convert.ToString(StudMarks).ToLower() != "naa")
                                                row[38] = StudMarks;
                                            else
                                                row[38] = "0";
                                            StudTotal1 += Convert.ToInt32(StudMarks == "" ? "0" : StudMarks);

                                            break;
                                        case "12":

                                            row[26] = sqlminmax1 == "" ? "0" : sqlminmax1;
                                            Total1 += Convert.ToInt32(sqlminmax1 == "" ? "0" : sqlminmax1);
                                            if (Convert.ToString(StudMarks) != "" && Convert.ToString(StudMarks) != "null" && Convert.ToString(StudMarks).ToUpper() != "A" && Convert.ToString(StudMarks).ToLower() != "naa")
                                                row[39] = StudMarks;
                                            else
                                                row[39] = "0";
                                            StudTotal1 += Convert.ToInt32(StudMarks == "" ? "0" : StudMarks);

                                            break;
                                        case "13":

                                            row[27] = sqlminmax1 == "" ? "0" : sqlminmax1;
                                            Total1 += Convert.ToInt32(sqlminmax1 == "" ? "0" : sqlminmax1);
                                            if (Convert.ToString(StudMarks) != "" && Convert.ToString(StudMarks) != "null" && Convert.ToString(StudMarks).ToUpper() != "A" && Convert.ToString(StudMarks).ToLower() != "naa")
                                                row[40] = StudMarks;
                                            else
                                                row[40] = "0";
                                            StudTotal1 += Convert.ToInt32(StudMarks == "" ? "0" : StudMarks);

                                            break;
                                        case "14":

                                            row[28] = sqlminmax1 == "" ? "0" : sqlminmax1;
                                            Total1 += Convert.ToInt32(sqlminmax1 == "" ? "0" : sqlminmax1);
                                            if (Convert.ToString(StudMarks) != "" && Convert.ToString(StudMarks) != "null" && Convert.ToString(StudMarks).ToUpper() != "A" && Convert.ToString(StudMarks).ToLower() != "naa")
                                                row[41] = StudMarks;
                                            else
                                                row[41] = "0";
                                            StudTotal1 += Convert.ToInt32(StudMarks == "" ? "0" : StudMarks);

                                            break;
                                        case "15":

                                            row[29] = sqlminmax1 == "" ? "0" : sqlminmax1;
                                            Total1 += Convert.ToInt32(sqlminmax1 == "" ? "0" : sqlminmax1);
                                            if (Convert.ToString(StudMarks) != "" && Convert.ToString(StudMarks) != "null" && Convert.ToString(StudMarks).ToUpper() != "A" && Convert.ToString(StudMarks).ToLower() != "naa")
                                                row[42] = StudMarks;
                                            else
                                                row[42] = "0";
                                            StudTotal1 += Convert.ToInt32(StudMarks == "" ? "0" : StudMarks);

                                            break;
                                        case "16":

                                            row[31] = sqlminmax1 == "" ? "0" : sqlminmax1;
                                            Total2 += Convert.ToInt32(sqlminmax1 == "" ? "0" : sqlminmax1);
                                            if (StudMarks != null)
                                            {
                                                if (Convert.ToString(StudMarks) != "" && Convert.ToString(StudMarks) != "null" && Convert.ToString(StudMarks).ToLower() != "naa" && StudMarks != null)
                                                    row[44] = StudMarks;
                                            }
                                            else
                                                row[44] = "0";

                                            if (Convert.ToInt32(rr["subjectcode"]) > 12)

                                                StudTotal2ninth = Convert.ToString(StudMarks == "" ? "0" : StudMarks);

                                            else
                                                StudTotal2 += Convert.ToInt32(StudMarks == "" ? "0" : StudMarks);

                                            break;
                                        case "17":

                                            row[32] = sqlminmax1 == "" ? "0" : sqlminmax1;
                                            Total2 += Convert.ToInt32(sqlminmax1 == "" ? "0" : sqlminmax1);
                                            if (Convert.ToString(StudMarks) != "" && Convert.ToString(StudMarks) != "null" && Convert.ToString(StudMarks).ToUpper() != "A" && Convert.ToString(StudMarks).ToLower() != "naa")
                                                row[45] = StudMarks;
                                            else
                                                row[45] = "0";
                                            StudTotal2 += Convert.ToInt32(StudMarks == "" ? "0" : StudMarks);

                                            break;
                                        case "18":

                                            row[33] = sqlminmax1 == "" ? "0" : sqlminmax1;
                                            Total2 += Convert.ToInt32(sqlminmax1 == "" ? "0" : sqlminmax1);
                                            if (Convert.ToString(StudMarks) != "" && Convert.ToString(StudMarks) != "null" && Convert.ToString(StudMarks).ToUpper() != "A" && Convert.ToString(StudMarks).ToLower() != "naa")
                                                row[46] = StudMarks;
                                            else
                                                row[46] = "0";
                                            StudTotal2 += Convert.ToInt32(StudMarks == "" ? "0" : StudMarks);

                                            break;
                                    }
                                }
                                row[30] = Total1;
                                row[34] = Total2;
                                row[43] = StudTotal1 + StudTotal2;

                                if (Convert.ToInt32(rr["subjectcode"]) > 12)
                                    row[47] = StudTotal2ninth;

                                else
                                    row[47] = StudTotal2;
                            }
                        }
                        dtmain.Rows.Add(row);
                    }
                    foreach (DataRow row in dtmain.Rows)
                    {
                        BusinessEntities bussiness = new BusinessEntities();
                        bussiness.StudentCode = Convert.ToString(row["Student_Code"]);
                        bussiness.Name = Convert.ToString(row["Name"]);
                        bussiness.FatherName = Convert.ToString(row["FatherName"]);
                        bussiness.RollNumber = Convert.ToInt32(row["RN"]);
                        bussiness.SubjectCode = Convert.ToString(row["subjectcode"]);
                        bussiness.Title = Convert.ToString(row["subjecttitle"]);
                        bussiness.GRNumber = Convert.ToString(row["GRNumber"]);
                        bussiness.strClass = Convert.ToString(row["division"]) == "" ? Convert.ToString(row["std"]) : Convert.ToString(row["std"]) + "/" + Convert.ToString(row["division"]);
                        bussiness.DDO = Convert.ToString(row["DDO"]);
                        bussiness.OW = Convert.ToString(row["OW"]);
                        bussiness.PE = Convert.ToString(row["PE"]);
                        bussiness.AC = Convert.ToString(row["AC"]);
                        bussiness.PRO = Convert.ToString(row["PRO"]);
                        bussiness.TOB = Convert.ToString(row["TOB"]);
                        bussiness.HCW = Convert.ToString(row["HCW"]);
                        bussiness.OTH = Convert.ToString(row["OTH"]);

                        if (Convert.ToInt32(row["subjectcode"]) >= 12)
                            bussiness.THE = Convert.ToString(row["THE"]).ToUpper();

                        else
                        {
                            bussiness.THE = Convert.ToString(row["THE"]);
                        }
                        bussiness.ORAL = Convert.ToString(row["OP"]);
                        bussiness.PRA = Convert.ToString(row["PRA"]);
                        Decimal Marks = 0, MaxMarks = 0;

                        if (Convert.ToInt32(row["subjectcode"]) <= 12)
                        {
                            Marks = Convert.ToDecimal(
                                Convert.ToDecimal(row["DDO"].ToString() == "-" ? "0" : row["DDO"].ToString() == "" ? "0" : row["DDO"].ToString() == "null" ? "0" : row["DDO"].ToString().ToUpper() == "NAA" ? "0" : row["DDO"]) +
        Convert.ToDecimal(row["OW"].ToString() == "-" ? "0" : row["OW"].ToString() == "" ? "0" : row["OW"].ToString() == "null" ? "0" : row["OW"].ToString().ToUpper() == "NAA" ? "0" : row["OW"]) +
        Convert.ToDecimal(row["PE"].ToString() == "-" ? "0" : row["PE"].ToString() == "" ? "0" : row["PE"].ToString() == "null" ? "0" : row["PE"].ToString().ToUpper() == "NAA" ? "0" : row["PE"]) +
        Convert.ToDecimal(row["AC"].ToString() == "-" ? "0" : row["AC"].ToString() == "" ? "0" : row["AC"].ToString() == "null" ? "0" : row["AC"].ToString().ToUpper() == "NAA" ? "0" : row["AC"]) +
        Convert.ToDecimal(row["PRO"].ToString() == "-" ? "0" : row["PRO"].ToString() == "" ? "0" : row["PRO"].ToString() == "null" ? "0" : row["PRO"].ToString().ToUpper() == "NAA" ? "0" : row["PRO"]) +
        Convert.ToDecimal(row["TOB"].ToString() == "-" ? "0" : row["TOB"].ToString() == "" ? "0" : row["TOB"].ToString() == "null" ? "0" : row["TOB"].ToString().ToUpper() == "NAA" ? "0" : row["TOB"]) +
        Convert.ToDecimal(row["HCW"].ToString() == "-" ? "0" : row["HCW"].ToString() == "" ? "0" : row["HCW"].ToString() == "null" ? "0" : row["HCW"].ToString().ToUpper() == "NAA" ? "0" : row["HCW"]) +
        Convert.ToDecimal(row["OTH"].ToString() == "-" ? "0" : row["OTH"].ToString() == "" ? "0" : row["OTH"].ToString() == "null" ? "0" : row["OTH"].ToString().ToUpper() == "NAA" ? "0" : row["OTH"]) +
        Convert.ToDecimal(row["THE"].ToString() == "-" ? "0" : row["THE"].ToString() == "" ? "0" : row["THE"].ToString() == "null" ? "0" : row["THE"].ToString().ToUpper() == "NAA" ? "0" : row["THE"]) +
        Convert.ToDecimal(row["OP"].ToString() == "-" ? "0" : row["OP"].ToString() == "" ? "0" : row["OP"].ToString() == "null" ? "0" : row["OP"].ToString().ToUpper() == "NAA" ? "0" : row["OP"]) +
        Convert.ToDecimal(row["PRA"].ToString() == "-" ? "0" : row["PRA"].ToString() == "" ? "0" : row["PRA"].ToString() == "null" ? "0" : row["PRA"].ToString().ToUpper() == "NAA" ? "0" : row["PRA"])
        );
                            MaxMarks = Convert.ToDecimal(
           Convert.ToDecimal(row["DDOMaxMarks"].ToString() == "" ? "0" : row["DDOMaxMarks"].ToString() == "null" ? "0" : row["DDOMaxMarks"].ToString().ToUpper() == "NAA" ? "0" : row["DDOMaxMarks"]) +
           Convert.ToDecimal(row["OWMaxMarks"].ToString() == "" ? "0" : row["OWMaxMarks"].ToString() == "null" ? "0" : row["OWMaxMarks"].ToString().ToUpper() == "NAA" ? "0" : row["OWMaxMarks"]) +
           Convert.ToDecimal(row["PEMaxMarks"].ToString() == "" ? "0" : row["PEMaxMarks"].ToString() == "null" ? "0" : row["PEMaxMarks"].ToString().ToUpper() == "NAA" ? "0" : row["PEMaxMarks"]) +
           Convert.ToDecimal(row["ACMaxMarks"].ToString() == "" ? "0" : row["ACMaxMarks"].ToString() == "null" ? "0" : row["ACMaxMarks"].ToString().ToUpper() == "NAA" ? "0" : row["ACMaxMarks"]) +
           Convert.ToDecimal(row["PROMaxMarks"].ToString() == "" ? "0" : row["PROMaxMarks"].ToString() == "null" ? "0" : row["PROMaxMarks"].ToString().ToUpper() == "NAA" ? "0" : row["PROMaxMarks"]) +
           Convert.ToDecimal(row["TOBMaxMarks"].ToString() == "" ? "0" : row["TOBMaxMarks"].ToString() == "null" ? "0" : row["TOBMaxMarks"].ToString().ToUpper() == "NAA" ? "0" : row["TOBMaxMarks"]) +
           Convert.ToDecimal(row["HCWMaxMarks"].ToString() == "" ? "0" : row["HCWMaxMarks"].ToString() == "null" ? "0" : row["HCWMaxMarks"].ToString().ToUpper() == "NAA" ? "0" : row["HCWMaxMarks"]) +
           Convert.ToDecimal(row["OTHMaxMarks"].ToString() == "" ? "0" : row["OTHMaxMarks"].ToString() == "null" ? "0" : row["OTHMaxMarks"].ToString().ToUpper() == "NAA" ? "0" : row["OTHMaxMarks"]) +
           Convert.ToDecimal(row["THEMaxMarks"].ToString() == "" ? "0" : row["THEMaxMarks"].ToString() == "null" ? "0" : row["THEMaxMarks"].ToString().ToUpper() == "NAA" ? "0" : row["THEMaxMarks"]) +
           Convert.ToDecimal(row["OPMaxMarks"].ToString() == "" ? "0" : row["OPMaxMarks"].ToString() == "null" ? "0" : row["OPMaxMarks"].ToString().ToUpper() == "NAA" ? "0" : row["OPMaxMarks"]) +
           Convert.ToDecimal(row["PRAMaxMarks"].ToString() == "" ? "0" : row["PRAMaxMarks"].ToString() == "null" ? "0" : row["PRAMaxMarks"].ToString().ToUpper() == "NAA" ? "0" : row["PRAMaxMarks"])
           );
                        }

                        if (Convert.ToInt32(row["subjectcode"]) >= 12)
                        {
                            bussiness.Marks = Convert.ToString(row["THE"]).ToUpper();
                        }
                        else
                            bussiness.Marks = Marks.ToString();

                        if (Convert.ToInt32(row["subjectcode"]) >= 12)
                        {

                            bussiness.grades = Convert.ToString(row["THE"]).ToUpper();
                        }
                        else
                            bussiness.grades = Getgradeandpoints(Marks, MaxMarks, 0);
                        ilist.Add(bussiness);
                    }
                    //string open = reopen == "" ? "-" : reopen;
                    //string currentdate = curdate == "" ? "-" : curdate;

                    if (radio == "1")
                    {
                        CreateHTMLFilesem(dtmain, semester, BatchId, Convert.ToString(dtgreensheet.Rows[0]["Address"]), Convert.ToString(dtgreensheet.Rows[0]["CompanyName"]), standard, division, "SecondaryResult", batchcode);
                    }
                    else
                    {
                        CreateHTMLFileRanksem(dtmain, semester, BatchId, Convert.ToString(dtgreensheet.Rows[0]["Address"]), Convert.ToString(dtgreensheet.Rows[0]["CompanyName"]), standard, division, "SecondaryResult", batchcode);
                    }
                }

                #endregion semester
            }
            else {
                # region Unittest


                if (BatchId != "0" && BatchId.ToLower() != "select")
                {
                    condition += " and a.batch_Code='" + BatchId + "'";
                    condition1 += " and a.batchCode='" + BatchId + "'";
                }
                if (standard != "" && standard != "0" && standard.ToLower() != "select")
                {
                    condition += " and a.class_id=ltrim(rtrim('" + standard + "'))";
                    condition1 += " and a.class_name='" + standard + "'";
                }
                if (division != "0" && division.ToLower() != "select")
                {
                    condition += " and a.division='" + division + "'";
                    condition1 += " and b.division='" + division + "'";
                }
                if (semester != "")
                    condition += " and a.semester=" + semester;
                //student count

                TotalStudentcount = string.Format(@"select count( distinct Student_Code) from tblcoursemaster a,tblstudentMarksDetails b,tblstudentmaster c,tblclassmaster d,tblcompanymaster e,tbladmissionfeemaster f  
where b.Semester={3} and a.class_name=b.Class_Id and b.Class_Id=d.Class_Name and b.Division=d.division and a.Acadmic_year=d.Acadmic_year and b.Acadmic_year={0} {2} and
b.StudentCode=c.Student_Code and a.subjectCode=b.subjectcode and a.Acadmic_year=e.CompanyCode and a.acadmic_year=b.Acadmic_year and a.Semester=b.Semester and a.Exam=b.Exam and convert(varchar,b.studentcode)=f.applicant_type
and f.gr_number=c.gr_number and Student_code in (
583,
651,
2611,
563,
637)
union 
select count( distinct Student_Code) from tblstudentMarksDetails a,tblcoursemaster c,tblstudentmaster b,tblclassmaster d,tblcompanymaster e,tbladmissionfeemaster f 
where a.Class_Id=d.Class_Name and c.class_name=d.Class_Name and a.Class_Id=c.class_name and a.Division=d.division and a.Acadmic_year=d.Acadmic_year and a.Acadmic_year=e.CompanyCode 
and a.Acadmic_year=c.acadmic_year and a.StudentCode=b.Student_Code  and a.Semester=c.Semester  and a.subjectcode=c.subjectCode and a.Exam=c.Exam and a.subjectCode=c.subjectcode and 
a.Semester={4}  and a.Acadmic_year={0} {1} and convert(varchar,a.studentcode)=f.applicant_type and f.gr_number=b.gr_number 
and Student_code in (
583,
651,
2611,
563,
637)
group by Student_Code,a.Class_Id,uid,a.Exam,b.SurName,b.Name,b.Father_Name,a.Batch_Code,a.subjectcode,Title,acadmicyear,address,f.gr_number,CompanyName,Roman_Keyword,a.Division,Res_Address,
Self_Moblie_Number,Mother_Name,Mother_Tounge,Father_Occupation,Mother_Occupation,Height,Weight,Email_Address,Birth_date,MaxMarks,a.Roll_Number,a.Marks,c.subject_ID
", Convert.ToInt32(HttpContext.Current.Session["Year"]), condition, condition1, vs1, vs);

                Totalstudents = opration.GetTable4Command(TotalStudentcount);


                HttpContext.Current.Session["studentcount"] = Totalstudents.Rows[0][0];


                // total details 
                sql = string.Format(@"select distinct Student_Code,a.subject_ID,a.class_name Batch_for,uid,upper(c.SurName+' '+c.Name+' '+c.Father_Name +' '+c.Mother_Name) Name,ltrim(rtrim(UPPER(c.FATHER_NAME))) FATHER_NAME,
b.Batch_Code Batch,a.subjectcode,Title,acadmicyear,upper(e.address) address,f.gr_number,upper(CompanyName) CompanyName ,Roman_Keyword Std,b.Division,Res_Address,Self_Moblie_Number,Mother_Name,Mother_Tounge,Father_Occupation,
Mother_Occupation,Height,Weight,Email_Address,convert(varchar(12),Birth_date,103) Birth_date,b.roll_number RN
from tblcoursemaster a,tblstudentMarksDetails b,tblstudentmaster c,tblclassmaster d,tblcompanymaster e,tbladmissionfeemaster f  
where b.Semester={3} and a.class_name=b.Class_Id and b.Class_Id=d.Class_Name and b.Division=d.division and a.Acadmic_year=d.Acadmic_year and b.Acadmic_year={0} {2} and
b.StudentCode=c.Student_Code and a.subjectCode=b.subjectcode and a.Acadmic_year=e.CompanyCode and a.acadmic_year=b.Acadmic_year and a.Semester=b.Semester and a.Exam=b.Exam and convert(varchar,b.studentcode)=f.applicant_type
and f.gr_number=c.gr_number   and Student_code in (
583,
651,
2611,
563,
637)
union 
select distinct Student_Code,c.subject_ID,a.Class_Id Batch_for,uid,upper(b.SurName+' '+b.Name+' '+b.Father_Name +' '+b.Mother_Name) Name,ltrim(rtrim(UPPER(b.FATHER_NAME))) FATHER_NAME,a.Batch_Code Batch,
a.subjectcode,Title,acadmicyear,upper(e.address) address,f.gr_number,upper(CompanyName) CompanyName ,Roman_Keyword Std,a.Division,Res_Address,Self_Moblie_Number,Mother_Name,Mother_Tounge,Father_Occupation,
Mother_Occupation,Height,Weight,Email_Address,convert(varchar(12),Birth_date,103) Birth_date,a.roll_number RN
from tblstudentMarksDetails a,tblcoursemaster c,tblstudentmaster b,tblclassmaster d,tblcompanymaster e,tbladmissionfeemaster f 
where a.Class_Id=d.Class_Name and c.class_name=d.Class_Name and a.Class_Id=c.class_name and a.Division=d.division and a.Acadmic_year=d.Acadmic_year and a.Acadmic_year=e.CompanyCode 
and a.Acadmic_year=c.acadmic_year and a.StudentCode=b.Student_Code  and a.Semester=c.Semester  and a.subjectcode=c.subjectCode and a.Exam=c.Exam and a.subjectCode=c.subjectcode and 
a.Semester={4}  and a.Acadmic_year={0} {1} and convert(varchar,a.studentcode)=f.applicant_type and f.gr_number=b.gr_number 
and Student_code in (
583,
651,
2611,
563,
637)
group by Student_Code,a.Class_Id,uid,a.Exam,b.SurName,b.Name,b.Father_Name,a.Batch_Code,a.subjectcode,Title,acadmicyear,address,f.gr_number,CompanyName,Roman_Keyword,a.Division,Res_Address,
Self_Moblie_Number,Mother_Name,Mother_Tounge,Father_Occupation,Mother_Occupation,Height,Weight,Email_Address,Birth_date,MaxMarks,a.Roll_Number,a.Marks,c.subject_ID
order by RN
", Convert.ToInt32(HttpContext.Current.Session["Year"]), condition, condition1, vs1, vs);

                dtgreensheet = opration.GetTable4Command(sql);
                if (dtgreensheet.Rows.Count > 0)
                {
                    dtmain.Columns.AddRange(new DataColumn[]
                {                                     
                    new DataColumn("Batch_for"),                
                    new DataColumn("Name"),             new DataColumn("acadmicyear"),
                    new DataColumn("std"),              new DataColumn("Division"),
                    new DataColumn("Student_Code"),     new DataColumn("GRNumber"),
                    new DataColumn("FatherName"),       new DataColumn("fatheroccu"),
                    new DataColumn("MotherName"),       new DataColumn("motheroccu"),//10
                    new DataColumn("Mother_Tongue"),    new DataColumn("BirthDate"),                    
                    new DataColumn("SelfMobileNumber"), new DataColumn("ResidentialAddress"),            
                    new DataColumn("email"),            new DataColumn("height"),
                    new DataColumn("weight"),           new DataColumn("Exam"),
                    new DataColumn("subjectcode"),      new DataColumn("subjecttitle"),//20
                    new DataColumn("RN"), //21
                    new DataColumn("DDOMaxMarks"),new DataColumn("OWMaxMarks"),//23
                    new DataColumn("PEMaxMarks"), new DataColumn("ACMaxMarks"),//25
                    new DataColumn("PROMaxMarks"), new DataColumn("TOBMaxMarks"),//27
                    new DataColumn("HCWMaxMarks"), new DataColumn("OTHMaxMarks"),//29
                    new DataColumn("TotalMax1"),
                    new DataColumn("THEMaxMarks"), new DataColumn("OPMaxMarks"),    //32         
                    new DataColumn("PRAMaxMarks"),new DataColumn("TotalMax2"),//34

                    new DataColumn("DDO"),          new DataColumn("OW"),//36
                    new DataColumn("PE"),           new DataColumn("AC"),//38
                    new DataColumn("PRO"),          new DataColumn("TOB"),//40
                    new DataColumn("HCW"),          new DataColumn("OTH"),//42
                    new DataColumn("TotalStud1"),
                    new DataColumn("THE"),          new DataColumn("OP"),   //45
                    new DataColumn("PRA"),new DataColumn("TotalStud2"),//47
                    new DataColumn("UID"), new DataColumn("Grc1"), new DataColumn("Grc2"),//48
                });
                    DataView dvfilter = new DataView(dtgreensheet);
                    DataTable dt = dvfilter.ToTable(true, "student_code", "subjectcode");
                    foreach (DataRow rows in dt.Rows)
                    {
                        string sqlminmax = string.Format(@"select distinct convert(int,Exam) Exam from tblcoursemaster where 
semester in ({0}) and batchCode='{1}'  and subjectCode='{2}' and class_name=ltrim(rtrim('{3}')) order by convert(int,Exam) asc", bsem1, BatchId, Convert.ToString(rows["subjectcode"]), standard);
                        DataTable dtMinMax = opration.GetTable4Command(sqlminmax);

                        DataView dvstudentwise = new DataView(dtgreensheet, "Student_Code=" + Convert.ToString(rows["Student_Code"]) + " and subjectcode='" + Convert.ToString(rows["subjectcode"]) + "'", "", DataViewRowState.OriginalRows);
                        DataRow row = dtmain.NewRow();

                        foreach (DataRow rr in dvstudentwise.ToTable().Rows)
                        {
                            row[0] = rr["Batch_for"];
                            row[1] = rr["Name"]; row[2] = rr["acadmicyear"];
                            row[3] = rr["std"]; row[4] = rr["division"];
                            row[5] = rr["Student_Code"]; row[6] = rr["gr_number"];
                            row[7] = rr["Father_Name"]; row[8] = rr["father_occupation"];
                            row[9] = rr["Mother_Name"]; row[10] = rr["Mother_Occupation"];
                            row[11] = rr["Mother_Tounge"]; row[12] = rr["Birth_date"];
                            row[13] = rr["Self_Moblie_Number"]; row[14] = rr["Res_Address"];
                            row[15] = rr["Email_Address"]; row[16] = rr["Height"];
                            row[17] = rr["Weight"]; row[18] = 0; //row[18] = rr["exam"];
                            row[19] = rr["subjectcode"]; row[20] = rr["title"];
                            row[21] = rr["RN"];
                            row[22] = 0; row[23] = 0; row[24] = 0; row[25] = 0; row[26] = 0; row[27] = 0; row[28] = 0; row[29] = 0; row[30] = 0;
                            row[31] = 0; row[32] = 0; row[33] = 0; row[34] = 0; row[35] = 0; row[36] = 0; row[37] = 0; row[38] = 0; row[39] = 0; row[40] = 0;
                            row[41] = 0; row[42] = 0; row[43] = 0; row[44] = 0; row[45] = 0; row[46] = 0; row[49] = 0; row[50] = 0;
                            row[48] = rr["uid"];

                            if (dtMinMax != null && dtMinMax.Rows.Count > 0)
                            {
                                Int32 Total1 = 0, Total2 = 0, StudTotal1 = 0, StudTotal2 = 0;
                                string StudTotal2ninth = "";
                                string sqlminmax1 = "";
                                foreach (DataRow rowsa in dtMinMax.Rows)
                                {


                                    if (BatchId.ToString().ToUpper() == "PRIMARY")
                                    {
                                        sqlminmax1 = opration.ExecuteScalar4Command(string.Format(@"
                                        select sum(isnull(convert(int,replace(MaxMarks,'NA','')),0)) from tblcoursemaster a 
                                        where class_name='{2}' and a.acadmic_year={0} and Exam='{3}' and subjectCode='{1}' and Semester in({4},{5})",
          Convert.ToInt32(HttpContext.Current.Session["year"]), Convert.ToString(rows["subjectcode"]), Convert.ToString(rr["batch_for"]), rowsa["Exam"], vs1, vs));
                                    }
                                    else
                                    {
                                        sqlminmax1 = opration.ExecuteScalar4Command(string.Format(@"
                                        select sum(isnull(convert(int,replace(MaxMarks,'NAA','')),0)) from tblcoursemaster a 
                                        where class_name='{2}' and a.acadmic_year={0} and Exam='{3}' and subjectCode='{1}' and Semester in({4},{5})",
           Convert.ToInt32(HttpContext.Current.Session["year"]), Convert.ToString(rows["subjectcode"]), Convert.ToString(rr["batch_for"]), rowsa["Exam"], vs1, vs));
                                    }


                                    if (Convert.ToInt32(rr["subjectcode"]) > 12)
                                    {
                                        StudMarks = opration.ExecuteScalar4Command(string.Format(@"
(select marks from tblstudentMarksDetails where class_id=ltrim(rtrim('{0}')) and division='{1}' and semester in({6},{7}) and StudentCode={2} 
and subjectcode={3}  and Acadmic_year={4} and Exam={5})",
                               Convert.ToString(rr["batch_for"]), Convert.ToString(rr["division"]), Convert.ToString(rr["Student_Code"]), Convert.ToInt32(rr["subjectcode"]), Convert.ToInt32(HttpContext.Current.Session["year"]), Convert.ToInt32(rowsa["Exam"]), vs, vs1));
                                    }
                                    else
                                    {
                                        if (dtgreensheet.Rows[0]["Batch_for"].ToString() == "IX" || dtgreensheet.Rows[0]["Batch_for"].ToString() == "X")
                                        {
                                            StudMarks = opration.ExecuteScalar4Command(string.Format(@"(select isnull(sum( convert(int,replace(Marks ,'A',' '))),0) +
(select isnull(sum( convert(int,replace(Grace ,'NAA',' '))),0) from tblstudentGraceDetails where class_id=ltrim(rtrim('{0}')) and division='{1}' and semester  in({6},{7}) and StudentCode={2} 
and subjectcode={3}  and Acadmic_year={4} and Exam={5}) from tblstudentMarksDetails where class_id=ltrim(rtrim('{0}')) and division='{1}' and semester  in({6},{7}) and StudentCode={2} 
and subjectcode={3}  and Acadmic_year={4} and Exam={5})",
                                         Convert.ToString(rr["batch_for"]), Convert.ToString(rr["division"]), Convert.ToString(rr["Student_Code"]), Convert.ToInt32(rr["subjectcode"]), Convert.ToInt32(HttpContext.Current.Session["year"]), Convert.ToInt32(rowsa["Exam"]), vs, vs1));
                                            //fro grace semestere
                                            grac1 = opration.ExecuteScalar4Command(string.Format(@"select sum(isnull(convert(int,replace(Grace,'A',0)),0)) from tblstudentGraceDetails 
where class_id=ltrim(rtrim('{0}')) and division='{1}' and semester in({7}) 
and subjectcode={3}  and Acadmic_year={4} and StudentCode={2} ", Convert.ToString(rr["batch_for"]), Convert.ToString(rr["division"]), Convert.ToString(rr["Student_Code"]), Convert.ToInt32(rr["subjectcode"]), Convert.ToInt32(HttpContext.Current.Session["year"]), Convert.ToInt32(rowsa["Exam"]), vs, vs1));
                                            //fro grace unit
                                            grac2 = opration.ExecuteScalar4Command(string.Format(@"select sum(isnull(convert(int,replace(Grace,'A',0)),0)) from tblstudentGraceDetails 
where class_id=ltrim(rtrim('{0}')) and division='{1}' and semester in({6}) 
and subjectcode={3}  and Acadmic_year={4} and StudentCode={2} ", Convert.ToString(rr["batch_for"]), Convert.ToString(rr["division"]), Convert.ToString(rr["Student_Code"]), Convert.ToInt32(rr["subjectcode"]), Convert.ToInt32(HttpContext.Current.Session["year"]), Convert.ToInt32(rowsa["Exam"]), vs, vs1));

                                        }
                                        else
                                        {
                                            StudMarks = opration.ExecuteScalar4Command(string.Format(@"
(select isnull(sum( convert(int,replace(Marks ,'A',' '))),0) from tblstudentMarksDetails where class_id=ltrim(rtrim('{0}')) and division='{1}' and semester in({6},{7}) and StudentCode={2} 
and subjectcode={3}  and Acadmic_year={4} and Exam={5})",
                                         Convert.ToString(rr["batch_for"]), Convert.ToString(rr["division"]), Convert.ToString(rr["Student_Code"]), Convert.ToInt32(rr["subjectcode"]), Convert.ToInt32(HttpContext.Current.Session["year"]), Convert.ToInt32(rowsa["Exam"]), vs, vs1));
                                        }
                                    }
                                    switch (Convert.ToString(rowsa["Exam"]))
                                    {
                                        case "8":

                                            row[22] = sqlminmax1 == "" ? "0" : sqlminmax1;
                                            Total1 += Convert.ToInt32(sqlminmax1 == "" ? "0" : sqlminmax1);
                                            if (Convert.ToString(StudMarks) != "" && Convert.ToString(StudMarks) != "0" && Convert.ToString(StudMarks) != "null" && Convert.ToString(StudMarks).ToUpper() != "A" && Convert.ToString(StudMarks).ToLower() != "naa")
                                            {
                                                row[35] = StudMarks;
                                            }
                                            else
                                            {
                                                row[35] = "0";
                                            }
                                            //for semester grace
                                            // row[49] = grac1 == "" ? "0" : grac1;
                                            if (Convert.ToString(grac1) != "" && Convert.ToString(grac1) != "0" && Convert.ToString(grac1) != "null" && Convert.ToString(grac1).ToUpper() != "A" && Convert.ToString(grac1).ToLower() != "naa")
                                            {
                                                row[49] = grac1;
                                            }
                                            else
                                            {
                                                row[49] = "0";
                                            }
                                            //for unit grace

                                            // row[50] = grac2 == "" ? "0" : grac2;

                                            if (Convert.ToString(grac2) != "" && Convert.ToString(grac2) != "0" && Convert.ToString(grac2) != "null" && Convert.ToString(grac2).ToUpper() != "A" && Convert.ToString(grac2).ToLower() != "naa")
                                            {
                                                row[50] = grac2;
                                            }
                                            else
                                            {
                                                row[50] = "0";
                                            }
                                            //end grace
                                            StudTotal1 += Convert.ToInt32(StudMarks == "" ? "0" : StudMarks);

                                            break;
                                        case "9":

                                            row[23] = sqlminmax1 == "" ? "0" : sqlminmax1;
                                            Total1 += Convert.ToInt32(sqlminmax1 == "" ? "0" : sqlminmax1);
                                            if (Convert.ToString(StudMarks) != "" && Convert.ToString(StudMarks) != "null" && Convert.ToString(StudMarks).ToUpper() != "A" && Convert.ToString(StudMarks).ToLower() != "naa")
                                                row[36] = StudMarks;
                                            else
                                                row[36] = "0";
                                            StudTotal1 += Convert.ToInt32(StudMarks == "" ? "0" : StudMarks);

                                            break;
                                        case "10":

                                            row[24] = sqlminmax1 == "" ? "0" : sqlminmax1;
                                            Total1 += Convert.ToInt32(sqlminmax1 == "" ? "0" : sqlminmax1);
                                            if (Convert.ToString(StudMarks) != "" && Convert.ToString(StudMarks) != "null" && Convert.ToString(StudMarks).ToUpper() != "A" && Convert.ToString(StudMarks).ToLower() != "naa")
                                                row[37] = StudMarks;
                                            else
                                                row[37] = "0";
                                            StudTotal1 += Convert.ToInt32(StudMarks == "" ? "0" : StudMarks);

                                            break;
                                        case "11":

                                            row[25] = sqlminmax1 == "" ? "0" : sqlminmax1;
                                            Total1 += Convert.ToInt32(sqlminmax1 == "" ? "0" : sqlminmax1);
                                            if (Convert.ToString(StudMarks) != "" && Convert.ToString(StudMarks) != "null" && Convert.ToString(StudMarks).ToUpper() != "A" && Convert.ToString(StudMarks).ToLower() != "naa")
                                                row[38] = StudMarks;
                                            else
                                                row[38] = "0";
                                            StudTotal1 += Convert.ToInt32(StudMarks == "" ? "0" : StudMarks);

                                            break;
                                        case "12":

                                            row[26] = sqlminmax1 == "" ? "0" : sqlminmax1;
                                            Total1 += Convert.ToInt32(sqlminmax1 == "" ? "0" : sqlminmax1);
                                            if (Convert.ToString(StudMarks) != "" && Convert.ToString(StudMarks) != "null" && Convert.ToString(StudMarks).ToUpper() != "A" && Convert.ToString(StudMarks).ToLower() != "naa")
                                                row[39] = StudMarks;
                                            else
                                                row[39] = "0";
                                            StudTotal1 += Convert.ToInt32(StudMarks == "" ? "0" : StudMarks);

                                            break;
                                        case "13":

                                            row[27] = sqlminmax1 == "" ? "0" : sqlminmax1;
                                            Total1 += Convert.ToInt32(sqlminmax1 == "" ? "0" : sqlminmax1);
                                            if (Convert.ToString(StudMarks) != "" && Convert.ToString(StudMarks) != "null" && Convert.ToString(StudMarks).ToUpper() != "A" && Convert.ToString(StudMarks).ToLower() != "naa")
                                                row[40] = StudMarks;
                                            else
                                                row[40] = "0";
                                            StudTotal1 += Convert.ToInt32(StudMarks == "" ? "0" : StudMarks);

                                            break;
                                        case "14":

                                            row[28] = sqlminmax1 == "" ? "0" : sqlminmax1;
                                            Total1 += Convert.ToInt32(sqlminmax1 == "" ? "0" : sqlminmax1);
                                            if (Convert.ToString(StudMarks) != "" && Convert.ToString(StudMarks) != "null" && Convert.ToString(StudMarks).ToUpper() != "A" && Convert.ToString(StudMarks).ToLower() != "naa")
                                                row[41] = StudMarks;
                                            else
                                                row[41] = "0";
                                            StudTotal1 += Convert.ToInt32(StudMarks == "" ? "0" : StudMarks);

                                            break;
                                        case "15":

                                            row[29] = sqlminmax1 == "" ? "0" : sqlminmax1;
                                            Total1 += Convert.ToInt32(sqlminmax1 == "" ? "0" : sqlminmax1);
                                            if (Convert.ToString(StudMarks) != "" && Convert.ToString(StudMarks) != "null" && Convert.ToString(StudMarks).ToUpper() != "A" && Convert.ToString(StudMarks).ToLower() != "naa")
                                                row[42] = StudMarks;
                                            else
                                                row[42] = "0";
                                            StudTotal1 += Convert.ToInt32(StudMarks == "" ? "0" : StudMarks);

                                            break;
                                        case "16":

                                            row[31] = sqlminmax1 == "" ? "0" : sqlminmax1;
                                            Total2 += Convert.ToInt32(sqlminmax1 == "" ? "0" : sqlminmax1);
                                            if (StudMarks != null)
                                            {
                                                if (Convert.ToString(StudMarks) != "" && Convert.ToString(StudMarks) != "null" && Convert.ToString(StudMarks).ToLower() != "naa" && StudMarks != null)
                                                    row[44] = StudMarks;
                                            }
                                            else
                                                row[44] = "0";

                                            if (Convert.ToInt32(rr["subjectcode"]) > 12)

                                                StudTotal2ninth = Convert.ToString(StudMarks == "" ? "0" : StudMarks);

                                            else
                                                StudTotal2 += Convert.ToInt32(StudMarks == "" ? "0" : StudMarks);

                                            break;
                                        case "17":

                                            row[32] = sqlminmax1 == "" ? "0" : sqlminmax1;
                                            Total2 += Convert.ToInt32(sqlminmax1 == "" ? "0" : sqlminmax1);
                                            if (Convert.ToString(StudMarks) != "" && Convert.ToString(StudMarks) != "null" && Convert.ToString(StudMarks).ToUpper() != "A" && Convert.ToString(StudMarks).ToLower() != "naa")
                                                row[45] = StudMarks;
                                            else
                                                row[45] = "0";
                                            StudTotal2 += Convert.ToInt32(StudMarks == "" ? "0" : StudMarks);

                                            break;
                                        case "18":

                                            row[33] = sqlminmax1 == "" ? "0" : sqlminmax1;
                                            Total2 += Convert.ToInt32(sqlminmax1 == "" ? "0" : sqlminmax1);
                                            if (Convert.ToString(StudMarks) != "" && Convert.ToString(StudMarks) != "null" && Convert.ToString(StudMarks).ToUpper() != "A" && Convert.ToString(StudMarks).ToLower() != "naa")
                                                row[46] = StudMarks;
                                            else
                                                row[46] = "0";
                                            StudTotal2 += Convert.ToInt32(StudMarks == "" ? "0" : StudMarks);

                                            break;
                                    }
                                }
                                row[30] = Total1;
                                row[34] = Total2;
                                row[43] = StudTotal1;

                                if (Convert.ToInt32(rr["subjectcode"]) > 12)
                                    row[47] = StudTotal2ninth;

                                else
                                    row[47] = StudTotal2;
                            }
                        }
                        dtmain.Rows.Add(row);
                    }
                    foreach (DataRow row in dtmain.Rows)
                    {
                        BusinessEntities bussiness = new BusinessEntities();
                        bussiness.StudentCode = Convert.ToString(row["Student_Code"]);
                        bussiness.Name = Convert.ToString(row["Name"]);
                        bussiness.FatherName = Convert.ToString(row["FatherName"]);
                        bussiness.RollNumber = Convert.ToInt32(row["RN"]);
                        bussiness.SubjectCode = Convert.ToString(row["subjectcode"]);
                        bussiness.Title = Convert.ToString(row["subjecttitle"]);
                        bussiness.GRNumber = Convert.ToString(row["GRNumber"]);
                        bussiness.strClass = Convert.ToString(row["division"]) == "" ? Convert.ToString(row["std"]) : Convert.ToString(row["std"]) + "/" + Convert.ToString(row["division"]);
                        bussiness.DDO = Convert.ToString(row["DDO"]);
                        bussiness.OW = Convert.ToString(row["OW"]);
                        bussiness.PE = Convert.ToString(row["PE"]);
                        bussiness.AC = Convert.ToString(row["AC"]);
                        bussiness.PRO = Convert.ToString(row["PRO"]);
                        bussiness.TOB = Convert.ToString(row["TOB"]);
                        bussiness.HCW = Convert.ToString(row["HCW"]);
                        bussiness.OTH = Convert.ToString(row["OTH"]);

                        if (Convert.ToInt32(row["subjectcode"]) >= 12)
                            bussiness.THE = Convert.ToString(row["THE"]).ToUpper();

                        else
                        {
                            bussiness.THE = Convert.ToString(row["THE"]);
                        }
                        bussiness.ORAL = Convert.ToString(row["OP"]);
                        bussiness.PRA = Convert.ToString(row["PRA"]);
                        Decimal Marks = 0, MaxMarks = 0;

                        if (Convert.ToInt32(row["subjectcode"]) <= 12)
                        {
                            Marks = Convert.ToDecimal(
                                Convert.ToDecimal(row["DDO"].ToString() == "-" ? "0" : row["DDO"].ToString() == "" ? "0" : row["DDO"].ToString() == "null" ? "0" : row["DDO"].ToString().ToUpper() == "NAA" ? "0" : row["DDO"]) +
        Convert.ToDecimal(row["OW"].ToString() == "-" ? "0" : row["OW"].ToString() == "" ? "0" : row["OW"].ToString() == "null" ? "0" : row["OW"].ToString().ToUpper() == "NAA" ? "0" : row["OW"]) +
        Convert.ToDecimal(row["PE"].ToString() == "-" ? "0" : row["PE"].ToString() == "" ? "0" : row["PE"].ToString() == "null" ? "0" : row["PE"].ToString().ToUpper() == "NAA" ? "0" : row["PE"]) +
        Convert.ToDecimal(row["AC"].ToString() == "-" ? "0" : row["AC"].ToString() == "" ? "0" : row["AC"].ToString() == "null" ? "0" : row["AC"].ToString().ToUpper() == "NAA" ? "0" : row["AC"]) +
        Convert.ToDecimal(row["PRO"].ToString() == "-" ? "0" : row["PRO"].ToString() == "" ? "0" : row["PRO"].ToString() == "null" ? "0" : row["PRO"].ToString().ToUpper() == "NAA" ? "0" : row["PRO"]) +
        Convert.ToDecimal(row["TOB"].ToString() == "-" ? "0" : row["TOB"].ToString() == "" ? "0" : row["TOB"].ToString() == "null" ? "0" : row["TOB"].ToString().ToUpper() == "NAA" ? "0" : row["TOB"]) +
        Convert.ToDecimal(row["HCW"].ToString() == "-" ? "0" : row["HCW"].ToString() == "" ? "0" : row["HCW"].ToString() == "null" ? "0" : row["HCW"].ToString().ToUpper() == "NAA" ? "0" : row["HCW"]) +
        Convert.ToDecimal(row["OTH"].ToString() == "-" ? "0" : row["OTH"].ToString() == "" ? "0" : row["OTH"].ToString() == "null" ? "0" : row["OTH"].ToString().ToUpper() == "NAA" ? "0" : row["OTH"]) +
        Convert.ToDecimal(row["THE"].ToString() == "-" ? "0" : row["THE"].ToString() == "" ? "0" : row["THE"].ToString() == "null" ? "0" : row["THE"].ToString().ToUpper() == "NAA" ? "0" : row["THE"]) +
        Convert.ToDecimal(row["OP"].ToString() == "-" ? "0" : row["OP"].ToString() == "" ? "0" : row["OP"].ToString() == "null" ? "0" : row["OP"].ToString().ToUpper() == "NAA" ? "0" : row["OP"]) +
        Convert.ToDecimal(row["PRA"].ToString() == "-" ? "0" : row["PRA"].ToString() == "" ? "0" : row["PRA"].ToString() == "null" ? "0" : row["PRA"].ToString().ToUpper() == "NAA" ? "0" : row["PRA"])
        );
                            MaxMarks = Convert.ToDecimal(
           Convert.ToDecimal(row["DDOMaxMarks"].ToString() == "" ? "0" : row["DDOMaxMarks"].ToString() == "null" ? "0" : row["DDOMaxMarks"].ToString().ToUpper() == "NAA" ? "0" : row["DDOMaxMarks"]) +
           Convert.ToDecimal(row["OWMaxMarks"].ToString() == "" ? "0" : row["OWMaxMarks"].ToString() == "null" ? "0" : row["OWMaxMarks"].ToString().ToUpper() == "NAA" ? "0" : row["OWMaxMarks"]) +
           Convert.ToDecimal(row["PEMaxMarks"].ToString() == "" ? "0" : row["PEMaxMarks"].ToString() == "null" ? "0" : row["PEMaxMarks"].ToString().ToUpper() == "NAA" ? "0" : row["PEMaxMarks"]) +
           Convert.ToDecimal(row["ACMaxMarks"].ToString() == "" ? "0" : row["ACMaxMarks"].ToString() == "null" ? "0" : row["ACMaxMarks"].ToString().ToUpper() == "NAA" ? "0" : row["ACMaxMarks"]) +
           Convert.ToDecimal(row["PROMaxMarks"].ToString() == "" ? "0" : row["PROMaxMarks"].ToString() == "null" ? "0" : row["PROMaxMarks"].ToString().ToUpper() == "NAA" ? "0" : row["PROMaxMarks"]) +
           Convert.ToDecimal(row["TOBMaxMarks"].ToString() == "" ? "0" : row["TOBMaxMarks"].ToString() == "null" ? "0" : row["TOBMaxMarks"].ToString().ToUpper() == "NAA" ? "0" : row["TOBMaxMarks"]) +
           Convert.ToDecimal(row["HCWMaxMarks"].ToString() == "" ? "0" : row["HCWMaxMarks"].ToString() == "null" ? "0" : row["HCWMaxMarks"].ToString().ToUpper() == "NAA" ? "0" : row["HCWMaxMarks"]) +
           Convert.ToDecimal(row["OTHMaxMarks"].ToString() == "" ? "0" : row["OTHMaxMarks"].ToString() == "null" ? "0" : row["OTHMaxMarks"].ToString().ToUpper() == "NAA" ? "0" : row["OTHMaxMarks"]) +
           Convert.ToDecimal(row["THEMaxMarks"].ToString() == "" ? "0" : row["THEMaxMarks"].ToString() == "null" ? "0" : row["THEMaxMarks"].ToString().ToUpper() == "NAA" ? "0" : row["THEMaxMarks"]) +
           Convert.ToDecimal(row["OPMaxMarks"].ToString() == "" ? "0" : row["OPMaxMarks"].ToString() == "null" ? "0" : row["OPMaxMarks"].ToString().ToUpper() == "NAA" ? "0" : row["OPMaxMarks"]) +
           Convert.ToDecimal(row["PRAMaxMarks"].ToString() == "" ? "0" : row["PRAMaxMarks"].ToString() == "null" ? "0" : row["PRAMaxMarks"].ToString().ToUpper() == "NAA" ? "0" : row["PRAMaxMarks"])
           );
                        }

                        if (Convert.ToInt32(row["subjectcode"]) >= 12)
                        {
                            bussiness.Marks = Convert.ToString(row["THE"]).ToUpper();
                        }
                        else
                            bussiness.Marks = Marks.ToString();

                        if (Convert.ToInt32(row["subjectcode"]) >= 12)
                        {

                            bussiness.grades = Convert.ToString(row["THE"]).ToUpper();
                        }
                        else
                            bussiness.grades = Getgradeandpoints(Marks, MaxMarks, 0);
                        ilist.Add(bussiness);
                    }
                    //string open = reopen == "" ? "-" : reopen;
                    //string currentdate = curdate == "" ? "-" : curdate;

                    if (radio == "1")
                    {
                        CreateHTMLFile(dtmain, semester, BatchId, Convert.ToString(dtgreensheet.Rows[0]["Address"]), Convert.ToString(dtgreensheet.Rows[0]["CompanyName"]), standard, division, "SecondaryResult", batchcode);
                    }
                    else
                    {
                        CreateHTMLFileRank(dtmain, semester, BatchId, Convert.ToString(dtgreensheet.Rows[0]["Address"]), Convert.ToString(dtgreensheet.Rows[0]["CompanyName"]), standard, division, "SecondaryResult", batchcode);
                    }
                }

                #endregion Unittest
            }
        }

        catch (Exception m)
        {
            return null;
        }
        return ilist;
    }


    public static string Getgradeandpoints(decimal total, decimal outofmarks, decimal percent)
    {
        OperationClass operation = new OperationClass();
        string Grade = "";
        try
        {
            DataTable dtgrade = operation.GetTable4Command("select * from tblgrade");
            if (percent == 0)
            {
                if (outofmarks != 0)
                    percent = Convert.ToDecimal(total / outofmarks) * 100;
                else
                    percent = -1;
            }
            if (outofmarks != 0)
            {
                foreach (DataRow rgrade in dtgrade.Rows)
                {
                    bool isgrade = false;
                    string[] splititem = Convert.ToString(rgrade["marks"]).Split('-');
                    if (splititem.Length > 1)
                    {
                        foreach (string ss in splititem)
                            if (Convert.ToDecimal(ss) <= percent)
                            {
                                Grade = Convert.ToString(rgrade["Grades"]);
                                isgrade = true;
                                break;
                            }
                            else
                                Grade = "F";
                    }
                    else
                    {
                        if (Convert.ToDecimal(rgrade["marks"]) <= percent)
                        {
                            Grade = Convert.ToString(rgrade["Grades"]);
                            isgrade = true;
                            break;
                        }
                        else
                            Grade = "F";
                    }
                    if (isgrade)
                        break;
                }
            }
            else
                Grade = "";
        }
        catch (Exception)
        {
            return null;
        }
        return Grade;
    }



    public static string CreateHTMLFilesem(DataTable dt, string semester, string batchid, string Address, string SchoolName, string standard, string division, string FileName, string batchcode)
    {
        Int32 i = 0;
        OperationClass operation = new OperationClass();
        try
        {

            if (!Directory.Exists(HttpContext.Current.Server.MapPath("../reportfiles/")))
                Directory.CreateDirectory(HttpContext.Current.Server.MapPath("../reportfiles/"));
            FileInfo ff = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/" + FileName + ".html"));
            if (ff.Exists)
                ff.Delete();


            int c = 0;
            string nextstd = string.Format(@"select distinct roman_keyword from  tblclassmaster
            where acadmic_year={0} and batchCode='{1}' and class_name=ltrim(rtrim('{2}'))", Convert.ToInt32(HttpContext.Current.Session["Year"]), batchid, standard);
            string clas_roman = operation.ExecuteScalar4Command(nextstd);
            string schoolName = string.Format(@"select companyname from tblcompanymaster where isselected=1");
            string name = operation.ExecuteScalar4Command(schoolName);
            string schoolAddress = string.Format(@"select address from tblcompanymaster where isselected=1");
            string address = operation.ExecuteScalar4Command(schoolAddress);

            string YEAR = string.Format(@"SELECT ACADMICYEAR FROM TBLCOMPANYMASTER WHERE ISSELECTED=1");

            string YEAR2 = operation.ExecuteScalar4Command(YEAR);
            StringBuilder sb = new StringBuilder();
            DataTable dtGetWorkingDay = new DataTable();
            string classsubjects = "";
            DataTable dtsubjects = new DataTable();
            string semnew = "";
            if (semester == "1" )
            {
                semnew = "1,3";
            }
            else   if ( semester == "2")
            {
                semnew = "2,4";
            }


            if (semester == "1" || semester == "2")
            {
                if (batchid.ToString().ToUpper() == "PRIMARY")
                {


                    classsubjects = string.Format(@"select  subjectcode,title, sum(cast (maxmarks as int)) maxmarks
                                                   FROM tblcoursemaster
                                                  where acadmic_year={0}  and class_name='{1}' and semester in ({3}) 
                                                  and maxmarks!='na' group by subjectcode,title
                                                   order by subjectcode"
                       , Convert.ToInt32(HttpContext.Current.Session["year"]), standard, semester, semnew);
                }
                else
                {

                    classsubjects = string.Format(@"select  subjectcode,title, sum(cast (maxmarks as int)) maxmarks
                                                   FROM tblcoursemaster
                                                  where acadmic_year={0}  and class_name='{1}' and semester in ({3}) 
                                                  and maxmarks!='naa' group by subjectcode,title
                                                   order by subjectcode"
                       , Convert.ToInt32(HttpContext.Current.Session["year"]), standard, semester, semnew);
                }
            }
            else {

                if (batchid.ToString().ToUpper() == "PRIMARY")
                {


                    classsubjects = string.Format(@"select  subjectcode,title, sum(cast (maxmarks as int)) maxmarks
                                                   FROM tblcoursemaster
                                                  where acadmic_year={0}  and class_name='{1}' and semester in ({3}) 
                                                  and maxmarks!='na' group by subjectcode,title
                                                   order by subjectcode"
                       , Convert.ToInt32(HttpContext.Current.Session["year"]), standard, semester, semnew);
                }
                else
                {

                    classsubjects = string.Format(@"select  subjectcode,title, sum(cast (maxmarks as int)) maxmarks
                                                   FROM tblcoursemaster
                                                  where acadmic_year={0}  and class_name='{1}' and semester in ({3}) 
                                                  and maxmarks!='naa' group by subjectcode,title
                                                   order by subjectcode"
                       , Convert.ToInt32(HttpContext.Current.Session["year"]), standard, semester, semnew);
                }
            
            }

            dtsubjects = operation.GetTable4Command(classsubjects);

            DataView dvV = new DataView(dt);
            DataTable dtfiler = dvV.ToTable(true, "name");

            DataView dvdetails = new DataView(dt, "", "", DataViewRowState.CurrentRows);
            DataTable dtnew = dvdetails.ToTable();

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
            sb.Append("<img style='width:120px;height:95px;' src=\"" + MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/Picture3.png")) + "\"/></td>");
            sb.Append("<td style='font-family:Lucida Fax; font-size:16pt; text-align:center;  font-weight: 600;'> <b>IRIS INTERNATIONAL SCHOOL AND JUNIOR COLLEGE OF SCIENCE & COMMERCE<b></td>");

            sb.Append("<td rowspan='2' style='text-align:left; width:15%;' ></td>");
            sb.Append("</tr>");
            sb.Append("<tr><td  style='font-family:Lucida Fax; font-size:14pt; text-align:center;'>(COMMITTED TO EXCELLENCE IN EDUCATION)</td></tr>");
            string nameeee = "";

            sb.Append("<tr><td style='font-family:Lucida Fax; font-size:11pt; text-align:center;'  >" + address + "</td></tr>");

            sb.Append("</table>");


            sb.Append("<div>");
            sb.Append("<table cellSpacing='0' cellPadding='3' style='font-size:11.0pt; font-family:Calibri; width:100%;'>");
            sb.Append("<tr>");
            sb.Append("<td style=' width:5%' class='rightborder'><b>STD : " + standard + "</b>");
            sb.Append("&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;<b>DIV : " + division + "</b>");

            if (semester == "1")
            {

                sb.Append("&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;<b><span style='font-size=13pt;'>EXAM REPORT: FIRST SEMESTER</span></b>");

            }
            if (semester == "2")
            {

                sb.Append("&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;<b>EXAM REPORT: SECOND SEMESTER</b>");

            }
            if (semester == "3")
            {

                sb.Append("&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;<b><span style='font-size=13pt;'>EXAM REPORT: FIRST UNIT TEST</span></b>");

            }
            if (semester == "4")
            {

                sb.Append("&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;<b>EXAM REPORT: SECOND UNIT TEST</b>");

            }



            sb.Append("&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;<b> ACADMIC YEAR: " + YEAR2 + "</b></td>");

            sb.Append("</tr>");

            sb.Append("</table>");
            sb.Append("</div><br/><br/>");





            #region
            sb.Append("<div style='margin-top:10px;' >");
            sb.Append("<table cellSpacing='0'cellPadding='2' style='font-size:11.0pt; font-family:Calibri; width:100%;'>");
            sb.Append("  <tr>");
            sb.Append("  <td rowspan='2' style='width:10%' >   &nbsp;<b>  ROLL NO                         </b>   </td>");
            sb.Append("  <td rowspan='2' style='width:25%' class='leftborder'>  <b>     STUDENT'S NAME      </b>  </td>");



            for (int z = 1; z <= dtsubjects.Rows.Count; z++)
            {

                sb.Append("  <td colspan='1' style='width:10%' class='leftborder'>  <b>  " + dtsubjects.Rows[c]["title"] + "   </b>  </td>");


                c++;
            }


            sb.Append("  <td colspan='1' style='width:10%' class='leftborder'>  <b>         TOTAL         </b>   </td>");
            sb.Append("  <td colspan='1' style='width:10%' class='leftborder'>  <b>         PERCENTAGE    </b>  </td>");
            sb.Append("  <td colspan='1' style='width:10%' class='leftborder'>  <b>         RANK          </b>  </td>");

            sb.Append("</tr>");

            sb.Append("<tr>");
            c = 0;
            for (int z = 1; z <= dtsubjects.Rows.Count; z++)
            {

                sb.Append("<td class='signborder' style='font-size:10.0pt'>   <b>   " + dtsubjects.Rows[c]["maxmarks"] + " </b>     </td>");
                c++;
            }


            sb.Append("<td class='signborder' style='font-size:10.0pt'>   <b>    &emsp;       </b>      </td>");
            sb.Append("<td class='leftborder' style='font-size:10.0pt'>     <b>  %      </b>     </td>");
            sb.Append("<td class='leftborder' style='font-size:10.0pt'>    <b>      </b>     </td>");

            sb.Append("</tr>");


            sb.Append("</tr>");
            sb.Append("<tr>");
            sb.Append("<td class='leftborder' style='font-size:10.0pt'>     <b>  &emsp;      </b>    </td>");
            sb.Append("<td class='leftborder' style='font-size:10.0pt'>    <b>    &emsp;     </b>     </td>");


            char letter = 'A';
            string word = "";
            int rowscount = dtsubjects.Rows.Count;

            for (int z = 1; z <= dtsubjects.Rows.Count; z++)
            {
                //char a = 'A';


                //letter += (char)2; //offset

                sb.Append("<td class='signborder' style='font-size:10.0pt'>   <b>  " + letter + " </b>     </td>");
                if (rowscount == z)
                {
                    word += letter;
                }
                else
                {
                    word += letter + "+";
                }
                letter++; //increment
            }


            sb.Append("<td class='signborder' style='font-size:10.0pt'>   <b>   (" + word + ")      </b>      </td>");


            sb.Append("<td class='leftborder' style='font-size:10.0pt'>     <b>     </b>     </td>");
            sb.Append("<td class='leftborder' style='font-size:10.0pt'>    <b>        </b>     </td>");

            sb.Append("</tr>");



            Int32 count = Convert.ToInt32(dtsubjects.Rows.Count);
            DataView dvsubject = new DataView(dtsubjects);
            DataView dvsubjectwise = new DataView();
            DataTable dtsubwisemew = new DataTable();


            dtsubwisemew = dvsubject.ToTable(true, "subjectcode", "title");
            int studentcount = Convert.ToInt32(HttpContext.Current.Session["studentcount"]);
            int p = 0; int k = dtsubwisemew.Rows.Count;
            int p1 = 0; int k1 = dtsubwisemew.Rows.Count;

            DataTable dtmain = new DataTable();
            int srno = 1;
            int srno1 = 1;

            dtmain.Columns.AddRange(new DataColumn[]
                {                                     
                    new DataColumn("sr"),new DataColumn("rn"),new DataColumn("maxmarks"),
                });


            int[] RankArray = new int[studentcount];
            ArrayList rank = new ArrayList();
            
           

            #region cal

            for (var w = 0; w < studentcount; w++)
            {
                decimal percentage = 0;
                decimal total = 0;
                int sumGetmarks = 0;
                DataRow row = dtmain.NewRow();
                for (i = 1; i < 7; i++)
                {
                    switch (i)
                    {
                        case 1:

                            if (w == 0)
                            {
                                // sb.Append("<td style='text-align:left; ' class='startborder'>&nbsp;&nbsp;" + Convert.ToString(dt.Rows[1-(w * count) ]["RN"]) + "</td>");
                            }
                            else
                            {
                                //sb.Append("<td style='text-align:left; ' class='startborder'>&nbsp;&nbsp;" + Convert.ToString(dt.Rows[ (w * count)+1 ]["RN"]) + "</td>");
                            }


                            break;

                        case 2:
                            if (w == 0)
                            {
                                //sb.Append("<td style='text-align:left; ' class='signborder'>&nbsp;&nbsp;" + Convert.ToString(dt.Rows[1-(w * count) ]["Name"]) + "</td>");
                            }
                            else
                            {
                                // sb.Append("<td style='text-align:left; ' class='signborder'>&nbsp;&nbsp;" + Convert.ToString(dt.Rows[ (w * count)+1]["Name"]) + "</td>");
                            }

                            break;
                        case 3:
                            for (int z = p; z < k; z++)
                            {

                                // sb.Append("<td style='text-align:left; ' class='signborder'>&nbsp;&nbsp;" + Convert.ToString(dt.Rows[z]["TotalStud1"]) + "</td>");
                                sumGetmarks += (Convert.ToInt32(dt.Rows[z]["TotalStud1"]));


                            }
                            p += dtsubwisemew.Rows.Count;
                            k += dtsubwisemew.Rows.Count;



                            row[0] = srno;
                            if (w == 0)
                            {
                                row[1] = Convert.ToInt32(dt.Rows[1 - (w * count)]["RN"]);
                            }
                            else
                            {
                                row[1] = Convert.ToInt32(dt.Rows[(w * count) + 1]["RN"]);
                            }
                            row[2] = sumGetmarks;

                            dtmain.Rows.Add(row);







                            break;

                        case 4:
                            //sb.Append("<td style='text-align:left; ' class='signborder'>&nbsp;&nbsp;" + sumGetmarks + "</td>");

                            for (int s = 0; s < count; s++)
                            {
                                total += Convert.ToInt32(dt.Rows[s]["TotalMax1"]) + Convert.ToInt32(dt.Rows[s]["TotalMax2"]);

                            }

                            percentage = System.Math.Round((sumGetmarks / total) * Convert.ToDecimal(100), 2);

                            break;

                        case 5:
                            // sb.Append("<td style='text-align:left; ' class='signborder'>"+percentage+"</td>");
                            break;
                    }
                   
                }
                srno++;
               
            }
               
                // sb.Append("<tr>");

               
                    
                       

                  
                   
           
            #endregion endcal


            #region sort&clone
            DataView dv = dtmain.DefaultView;
            dv.Sort = "maxmarks desc";
            DataTable sortedDT = dv.ToTable();
            //  DataTable sortedDT1 = new DataTable();



            sortedDT.Columns.AddRange(new DataColumn[]
                {                                     
                    new DataColumn("rank"),
                });

            int x = 0;

            foreach (DataRow dr in sortedDT.Rows)
            {

                dr["rank"] = x + 1;
                x++;


            }

                DataTable dtCloned = sortedDT.Clone();
                dtCloned.Columns[1].DataType = typeof(Int32);
                foreach (DataRow row in sortedDT.Rows)
                {
                    dtCloned.ImportRow(row);
                }



                DataView dv1 = dtCloned.DefaultView;
                dv1.Sort = "rn ASC";
                DataTable sortedDT2 = dv1.ToTable();


            #endregion sort&clone

                #region print
                for (var w1 = 0; w1 < studentcount; w1++)
                {
                    decimal percentage1 = 0;
                    decimal total1 = 0;
                    int sumGetmarks1 = 0;
                    sb.Append("<tr>");

                    for (i = 1; i < 7; i++)
                    {
                        switch (i)
                        {

                            case 1:

                                if (w1 == 0)
                                {
                                    sb.Append("<td style='text-align:left; ' class='startborder'>&nbsp;&nbsp;" + Convert.ToString(dt.Rows[1 - (w1 * count)]["RN"]) + "</td>");
                                }
                                else
                                {
                                    sb.Append("<td style='text-align:left; ' class='startborder'>&nbsp;&nbsp;" + Convert.ToString(dt.Rows[(w1 * count) + 1]["RN"]) + "</td>");
                                }


                                break;

                            case 2:
                                if (w1 == 0)
                                {
                                    sb.Append("<td style='text-align:left; ' class='signborder'>&nbsp;&nbsp;" + Convert.ToString(dt.Rows[1 - (w1 * count)]["Name"]) + "</td>");
                                }
                                else
                                {
                                    sb.Append("<td style='text-align:left; ' class='signborder'>&nbsp;&nbsp;" + Convert.ToString(dt.Rows[(w1 * count) + 1]["Name"]) + "</td>");
                                }

                                break;
                            case 3:
                                for (int z1 = p1; z1 < k1; z1++)
                                {

                                    sb.Append("<td style='text-align:left; ' class='signborder'>&nbsp;&nbsp;" + Convert.ToString(dt.Rows[z1]["TotalStud1"]) + "</td>");
                                    sumGetmarks1 += (Convert.ToInt32(dt.Rows[z1]["TotalStud1"]));


                                }
                                p1 += dtsubwisemew.Rows.Count;
                                k1 += dtsubwisemew.Rows.Count;



                                //row[0] = srno;
                                //if (w1 == 0)
                                //{
                                //    row[1] = Convert.ToString(dt.Rows[1 - (w1 * count)]["RN"]);
                                //}
                                //else
                                //{
                                //    row[1] = Convert.ToString(dt.Rows[(w1 * count) + 1]["RN"]);
                                //}
                                //row[2] = sumGetmarks;

                              //  dtmain.Rows.Add(row);







                                break;

                            case 4:
                                sb.Append("<td style='text-align:left; ' class='signborder'>&nbsp;&nbsp;" + sumGetmarks1 + "</td>");

                                for (int s1 = 0; s1 < count; s1++)
                                {
                                    total1 += Convert.ToInt32(dt.Rows[s1]["TotalMax1"]) + Convert.ToInt32(dt.Rows[s1]["TotalMax2"]);

                                }

                                percentage1 = System.Math.Round((sumGetmarks1 / total1) * Convert.ToDecimal(100), 2);

                                break;

                            case 5:
                                sb.Append("<td style='text-align:left; ' class='signborder'>" + percentage1 + "</td>");
                                break;

                            case 6:



                                //for (int l = 0; l <= sortedDT.Rows.Count-1; l++)
                                //{
                                sb.Append("<td style='text-align:left; ' class='signborder'>" + sortedDT2.Rows[w1][3] + "</td>");
                                //}
                                break;
                        }
                    }
                    srno1++;


                }


                    
                        
                            

                               

                 
                #endregion print

                #region marks

                sb.Append("</table>");
                sb.Append("</div>");
                #endregion

                sb.Append("</div>");
            #endregion


                sb.Append("</div>");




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



    public static string CreateHTMLFileRanksem(DataTable dt, string semester, string batchid, string Address, string SchoolName, string standard, string division, string FileName, string batchcode)
    {
        Int32 i = 0;
        OperationClass operation = new OperationClass();
        try
        {

            if (!Directory.Exists(HttpContext.Current.Server.MapPath("../reportfiles/")))
                Directory.CreateDirectory(HttpContext.Current.Server.MapPath("../reportfiles/"));
            FileInfo ff = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/" + FileName + ".html"));
            if (ff.Exists)
                ff.Delete();


            int c = 0;
            string nextstd = string.Format(@"select distinct roman_keyword from  tblclassmaster
            where acadmic_year={0} and batchCode='{1}' and class_name=ltrim(rtrim('{2}'))", Convert.ToInt32(HttpContext.Current.Session["Year"]), batchid, standard);
            string clas_roman = operation.ExecuteScalar4Command(nextstd);
            string schoolName = string.Format(@"select companyname from tblcompanymaster where isselected=1");
            string name = operation.ExecuteScalar4Command(schoolName);
            string schoolAddress = string.Format(@"select address from tblcompanymaster where isselected=1");
            string address = operation.ExecuteScalar4Command(schoolAddress);
            StringBuilder sb = new StringBuilder();
            DataTable dtGetWorkingDay = new DataTable();
            string classsubjects = "";

            string YEAR=string.Format(@"SELECT ACADMICYEAR FROM TBLCOMPANYMASTER WHERE ISSELECTED=1");

            string YEAR2 = operation.ExecuteScalar4Command(YEAR);
            string newsem = "";


            DataTable dtsubjects = new DataTable();

            if (semester == "1")
            {
                newsem = "1,3";
            }
            else if (semester == "2")
            {
                newsem = "2,4";
            }
            if (batchid.ToString().ToUpper() == "PRIMARY")
            {
                 classsubjects = string.Format(@"select  subjectcode,title, sum(cast (maxmarks as int)) maxmarks
                                                   FROM tblcoursemaster
                                                  where acadmic_year={0}  and class_name='{1}' and semester in ({3}) 
                                                  and maxmarks!='na' group by subjectcode,title
                                                   order by subjectcode"
                    , Convert.ToInt32(HttpContext.Current.Session["year"]), standard, semester, newsem);
            }
            else {
                 classsubjects = string.Format(@"select  subjectcode,title, sum(cast (maxmarks as int)) maxmarks
                                                   FROM tblcoursemaster
                                                  where acadmic_year={0}  and class_name='{1}' and semester in ({3})
                                                  and maxmarks!='naa' group by subjectcode,title
                                                   order by subjectcode"
                    , Convert.ToInt32(HttpContext.Current.Session["year"]), standard, semester, newsem);
            
            }
            dtsubjects = operation.GetTable4Command(classsubjects);

            DataView dvV = new DataView(dt);
            DataTable dtfiler = dvV.ToTable(true, "name");

            DataView dvdetails = new DataView(dt, "", "", DataViewRowState.CurrentRows);
            DataTable dtnew = dvdetails.ToTable();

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
            sb.Append("<img style='width:120px;height:95px;' src=\"" + MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/Picture3.png")) + "\"/></td>");
            sb.Append("<td style='font-family:Lucida Fax; font-size:16pt; text-align:center;  font-weight: 600;'> <b>IRIS INTERNATIONAL SCHOOL AND JUNIOR COLLEGE OF SCIENCE & COMMERCE<b></td>");

            sb.Append("<td rowspan='2' style='text-align:left; width:15%;' ></td>");
            sb.Append("</tr>");
            sb.Append("<tr><td  style='font-family:Lucida Fax; font-size:14pt; text-align:center;'>(COMMITTED TO EXCELLENCE IN EDUCATION)</td></tr>");
            string nameeee = "";

            sb.Append("<tr><td style='font-family:Lucida Fax; font-size:11pt; text-align:center;'  >" + address + "</td></tr>");

            sb.Append("</table>");


            sb.Append("<div>");
            sb.Append("<table cellSpacing='0' cellPadding='3' style='font-size:11.0pt; font-family:Calibri; width:100%;'>");
            sb.Append("<tr>");
            sb.Append("<td style=' width:5%' class='rightborder'><b>STD : " + standard + "</b>");
            sb.Append("&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;<b>DIV : " + division + "</b>");

            if (semester == "1")
            {

                sb.Append("&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;<b><span style='font-size=13pt;'>EXAM REPORT: FIRST SEMESTER</span></b>");
                
            }
            if (semester == "2")
            {

                sb.Append("&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;<b>EXAM REPORT: SECOND SEMESTER</b>");

            }
            if (semester == "3")
            {

                sb.Append("&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;<b><span style='font-size=13pt;'>EXAM REPORT: FIRST UNIT TEST</span></b>");

            }
            if (semester == "4")
            {

                sb.Append("&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;<b>EXAM REPORT: SECOND UNIT TEST</b>");

            }



            sb.Append("&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;<b> ACADMIC YEAR: " + YEAR2 + "</b></td>");

            sb.Append("</tr>");

            sb.Append("</table>");
            sb.Append("</div><br/><br/>");





            #region
            sb.Append("<div style='margin-top:10px;' >");
            sb.Append("<table cellSpacing='0'cellPadding='2' style='font-size:11.0pt; font-family:Calibri; width:100%;'>");
            sb.Append("  <tr>");
            sb.Append("  <td rowspan='2' style='width:5%' >   <b>  ROLL<br/> NO                         </b>   </td>");
            sb.Append("  <td rowspan='2' style='width:25%' class='leftborder'>  <b>     STUDENT'S NAME      </b>  </td>");



            for (int z = 1; z <= dtsubjects.Rows.Count; z++)
            {

                sb.Append("  <td colspan='1' style='width:10%' class='leftborder'>  <b>  " + dtsubjects.Rows[c]["title"] + "   </b>  </td>");


                c++;
            }


            sb.Append("  <td colspan='1' style='width:10%' class='leftborder'>  <b>         TOTAL         </b>   </td>");
            sb.Append("  <td colspan='1' style='width:10%' class='leftborder'>  <b>         PERCENTAGE    </b>  </td>");
            sb.Append("  <td colspan='1' style='width:10%' class='leftborder'>  <b>         RANK          </b>  </td>");

            sb.Append("</tr>");

            sb.Append("<tr>");
            c = 0;
            for (int z = 1; z <= dtsubjects.Rows.Count; z++)
            {

                sb.Append("<td class='signborder' style='font-size:10.0pt'>   <b>   " + dtsubjects.Rows[c]["maxmarks"] + " </b>     </td>");
                c++;
            }


            sb.Append("<td class='signborder' style='font-size:10.0pt'>   <b>    &emsp;       </b>      </td>");
            sb.Append("<td class='leftborder' style='font-size:10.0pt'>     <b>  %      </b>     </td>");
            sb.Append("<td class='leftborder' style='font-size:10.0pt'>    <b>      </b>     </td>");

            sb.Append("</tr>");


            sb.Append("</tr>");
            sb.Append("<tr>");
            sb.Append("<td class='leftborder' style='font-size:10.0pt'>     <b>  &emsp;      </b>    </td>");
            sb.Append("<td class='leftborder' style='font-size:10.0pt'>    <b>    &emsp;     </b>     </td>");


            char letter = 'A';
            string word = "";
            int rowscount = dtsubjects.Rows.Count;

            for (int z = 1; z <= dtsubjects.Rows.Count; z++)
            {
                //char a = 'A';


                //letter += (char)2; //offset

                sb.Append("<td class='signborder' style='font-size:10.0pt'>   <b>  " + letter + " </b>     </td>");
                if (rowscount == z)
                {
                    word += letter;
                }
                else
                {
                    word += letter + "+";
                }
                letter++; //increment
            }


            sb.Append("<td class='signborder' style='font-size:10.0pt'>   <b>   (" + word + ")      </b>      </td>");


            sb.Append("<td class='leftborder' style='font-size:10.0pt'>     <b>     </b>     </td>");
            sb.Append("<td class='leftborder' style='font-size:10.0pt'>    <b>        </b>     </td>");

            sb.Append("</tr>");



            Int32 count = Convert.ToInt32(dtsubjects.Rows.Count);
            DataView dvsubject = new DataView(dtsubjects);
            DataView dvsubjectwise = new DataView();
            DataTable dtsubwisemew = new DataTable();


            dtsubwisemew = dvsubject.ToTable(true, "subjectcode", "title");
            int studentcount = Convert.ToInt32(HttpContext.Current.Session["studentcount"]);
            int p = 0; int k = dtsubwisemew.Rows.Count;
            int p1 = 0; int k1 = dtsubwisemew.Rows.Count;
            int r = dtsubwisemew.Rows.Count + 2;



            DataTable dtmain = new DataTable();
            int srno = 1;
            int srno1 = 1;

            int[] mxx = new int[400];


            dtmain.Columns.AddRange(new DataColumn[]
                {                                     
                    new DataColumn("rn"),new DataColumn("name"),
                });


            for (int y = 1; y <= dtsubwisemew.Rows.Count; y++)
            {
                dtmain.Columns.AddRange(new DataColumn[]
                {                                     
                    new DataColumn("subject"+y+""),
                });

            }

            dtmain.Columns.AddRange(new DataColumn[]
                {                                     
                    new DataColumn("total"),new DataColumn("percantage"),
                });





            #region cal

            for (var w = 0; w < studentcount; w++)
            {

                decimal percentage = 0;
                decimal total = 0;
                int sumGetmarks = 0;
                DataRow row = dtmain.NewRow();
                for (i = 1; i < 7; i++)
                {
                    switch (i)
                    {
                        case 1:

                            if (w == 0)
                            {
                                // sb.Append("<td style='text-align:left; ' class='startborder'>&nbsp;&nbsp;" + Convert.ToString(dt.Rows[1-(w * count) ]["RN"]) + "</td>");
                                row[0] = Convert.ToString(dt.Rows[1 - (w * count)]["RN"]);
                            }
                            else
                            {
                                //sb.Append("<td style='text-align:left; ' class='startborder'>&nbsp;&nbsp;" + Convert.ToString(dt.Rows[ (w * count)+1 ]["RN"]) + "</td>");
                                row[0] = Convert.ToString(dt.Rows[(w * count) + 1]["RN"]);
                            }


                            break;

                        case 2:
                            if (w == 0)
                            {
                                //sb.Append("<td style='text-align:left; ' class='signborder'>&nbsp;&nbsp;" + Convert.ToString(dt.Rows[1-(w * count) ]["Name"]) + "</td>");
                                row[1] = Convert.ToString(dt.Rows[1 - (w * count)]["Name"]);
                            }
                            else
                            {
                                // sb.Append("<td style='text-align:left; ' class='signborder'>&nbsp;&nbsp;" + Convert.ToString(dt.Rows[ (w * count)+1]["Name"]) + "</td>");
                                row[1] = Convert.ToString(dt.Rows[(w * count) + 1]["Name"]);
                            }

                            break;
                        case 3:



                            for (int z = p, q = 2; z < k && q < dtsubwisemew.Rows.Count + 2; z++, q++)
                            {

                                // sb.Append("<td style='text-align:left; ' class='signborder'>&nbsp;&nbsp;" + Convert.ToString(dt.Rows[z]["TotalStud1"]) + "</td>");

                                sumGetmarks += (Convert.ToInt32(dt.Rows[z]["TotalStud1"]));
                                row[q] = Convert.ToString(dt.Rows[z]["TotalStud1"]);

                            }



                            p += dtsubwisemew.Rows.Count;
                            k += dtsubwisemew.Rows.Count;






                            break;

                        case 4:
                            //sb.Append("<td style='text-align:left; ' class='signborder'>&nbsp;&nbsp;" + sumGetmarks + "</td>");

                            row[r] = sumGetmarks;

                            for (int s = 0; s < count; s++)
                            {
                                total += Convert.ToInt32(dt.Rows[s]["TotalMax1"]) + Convert.ToInt32(dt.Rows[s]["TotalMax2"]);

                            }

                            percentage = System.Math.Round((sumGetmarks / total) * Convert.ToDecimal(100), 2);

                            break;

                        case 5:
                            int ss = r + 1;
                            row[ss] = percentage;
                            dtmain.Rows.Add(row);
                            // sb.Append("<td style='text-align:left; ' class='signborder'>"+percentage+"</td>");
                            break;
                    }

                }
                srno++;

            }

            // sb.Append("<tr>");








            #endregion endcal


            #region sort&clone
            DataView dv = dtmain.DefaultView;
            dv.Sort = "total desc";
            DataTable sortedDT = dv.ToTable();
            //  DataTable sortedDT1 = new DataTable();

            sortedDT.Columns.AddRange(new DataColumn[]
                {                                     
                    new DataColumn("rank"),
                });

            int x = 0;
            int lastMark = 0;
            int currentRank = 0;
            int atSameRank = 1;

            foreach (DataRow dr in sortedDT.Rows)
            {
                int currentMark = Convert.ToInt32(dr["total"]);

                if (currentMark != lastMark)
                {

                    dr["rank"] = currentRank + 1;
                    lastMark = currentMark;
                    currentRank++;
                }
                else {
                    atSameRank++;
                    dr["rank"] = currentRank;
                  
                }

            }










            #endregion sort&clone

            #region print


            //for (int pp = 0; pp < sortedDT.Rows.Count;pp++ )
            //{
                foreach (DataRow dr in sortedDT.Rows)
                {
                    sb.Append("<tr>");
                    sb.Append("<td  class='signborder' style='font-size:10.0pt'>" + Convert.ToString(dr["rn"]) + " </td>");
                    sb.Append("<td class='signborder' style='font-size:10.0pt;text-align:left;'>" + Convert.ToString(dr["name"]) + " </td>");

                    for (int  q = 1;   q < dtsubwisemew.Rows.Count + 1;  q++)
                    {



                        sb.Append("<td class='signborder' style='font-size:10.0pt'>" + Convert.ToString(dr["subject" + q + ""]) + " </td>");

                    }



                    sb.Append("<td class='signborder' style='font-size:10.0pt'>" + Convert.ToString(dr["total"]) + " </td>");
                    sb.Append("<td  class='signborder' style='font-size:10.0pt'>" + Convert.ToString(dr["percantage"]) + " </td>");
                    sb.Append("<td class='signborder' style='font-size:10.0pt'>" + Convert.ToString(dr["rank"]) + " </td>");

                    sb.Append("</tr>");
                }
            //}




            #endregion print


                #region marks

                sb.Append("</table>");
                sb.Append("</div>");
                #endregion

                sb.Append("</div>");
            #endregion

                sb.Append("</div>");

                sb.Append("<br/>");
                 sb.Append("<br/>");


                 #region page break
                 sb.Append("<p style='page-break-after: always;'></p>"); 

                 #endregion 


                 #region Highest in subject

                 string t = "";
                int n = 0;


       


                sb.Append("<div >");
                sb.Append("<table cellspacing='0'     cellpadding='2' style='font-size:11.0pt;  border: ridge; font-family:Calibri; width:100%;>");
                sb.Append("<tr><td style='font-size=10pt;' colspan='4' class='signborder' ><center><b>HIGHEST ACCORDIGING TO SUBJECT</b></center></td></tr>");




                sb.Append("<tr>");
                sb.Append("<td class='signborder'>Subject</td>");
                sb.Append("<td class='signborder'>Student's Name</td>");
                sb.Append("<td class='signborder'>Roll No</td>");
                sb.Append("<td class='signborder'>Marks</td>");
                sb.Append("</tr>");

                for (int z = 1; z <= dtsubjects.Rows.Count; z++)
                {
                    sb.Append("<tr>");
                    sb.Append("  <td colspan='1' style='width:10%' class='signborder'>    " + dtsubjects.Rows[n]["title"] + "    </td>");

                    DataView dv1 = dtmain.DefaultView;
                    dv1.Sort = "subject" + z + " desc";
                    DataTable sortedDT1 = dv1.ToTable();

                    t = "sortedDT1";

                    sb.Append("<td class='signborder'>" + sortedDT1.Rows[0][1] + "</td>");

                    sb.Append("<td class='signborder'>" + sortedDT1.Rows[0][0] + "</td>");

                    sb.Append("<td class='signborder'>" + sortedDT1.Rows[0][z + 1] + "</td>");



                    sb.Append("</tr>");

                    string sqlTrunc1 = string.Format(@"drop table {0}", t);
                    string sqlTrunc = operation.ExecuteScalar4Command(sqlTrunc1);


                    n++;
                }



                sb.Append("</table>");
                sb.Append("</div>");
             
                #endregion

         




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

    public static string CreateHTMLFile(DataTable dt, string semester, string batchid, string Address, string SchoolName, string standard, string division, string FileName, string batchcode)
    {
        Int32 i = 0;
        OperationClass operation = new OperationClass();
        try
        {

            if (!Directory.Exists(HttpContext.Current.Server.MapPath("../reportfiles/")))
                Directory.CreateDirectory(HttpContext.Current.Server.MapPath("../reportfiles/"));
            FileInfo ff = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/" + FileName + ".html"));
            if (ff.Exists)
                ff.Delete();


            int c = 0;
            string nextstd = string.Format(@"select distinct roman_keyword from  tblclassmaster
            where acadmic_year={0} and batchCode='{1}' and class_name=ltrim(rtrim('{2}'))", Convert.ToInt32(HttpContext.Current.Session["Year"]), batchid, standard);
            string clas_roman = operation.ExecuteScalar4Command(nextstd);
            string schoolName = string.Format(@"select companyname from tblcompanymaster where isselected=1");
            string name = operation.ExecuteScalar4Command(schoolName);
            string schoolAddress = string.Format(@"select address from tblcompanymaster where isselected=1");
            string address = operation.ExecuteScalar4Command(schoolAddress);

            string YEAR = string.Format(@"SELECT ACADMICYEAR FROM TBLCOMPANYMASTER WHERE ISSELECTED=1");

            string YEAR2 = operation.ExecuteScalar4Command(YEAR);
            StringBuilder sb = new StringBuilder();
            DataTable dtGetWorkingDay = new DataTable();
            string classsubjects = "";
            DataTable dtsubjects = new DataTable();

            if (batchid.ToString().ToUpper() == "PRIMARY")
            {


                classsubjects = string.Format(@"select  subjectcode,title, sum(cast (maxmarks as int)) maxmarks
                                                   FROM tblcoursemaster
                                                  where acadmic_year={0}  and class_name='{1}' and semester={2} 
                                                  and maxmarks!='na' group by subjectcode,title
                                                   order by subjectcode"
                   , Convert.ToInt32(HttpContext.Current.Session["year"]), standard, semester);
            }
            else
            {

                classsubjects = string.Format(@"select  subjectcode,title, sum(cast (maxmarks as int)) maxmarks
                                                   FROM tblcoursemaster
                                                  where acadmic_year={0}  and class_name='{1}' and semester={2} 
                                                  and maxmarks!='naa' group by subjectcode,title
                                                   order by subjectcode"
                   , Convert.ToInt32(HttpContext.Current.Session["year"]), standard, semester);
            }


            dtsubjects = operation.GetTable4Command(classsubjects);

            DataView dvV = new DataView(dt);
            DataTable dtfiler = dvV.ToTable(true, "name");

            DataView dvdetails = new DataView(dt, "", "", DataViewRowState.CurrentRows);
            DataTable dtnew = dvdetails.ToTable();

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
            sb.Append("<img style='width:120px;height:95px;' src=\"" + MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/Picture3.png")) + "\"/></td>");
            sb.Append("<td style='font-family:Lucida Fax; font-size:16pt; text-align:center;  font-weight: 600;'> <b>IRIS INTERNATIONAL SCHOOL AND JUNIOR COLLEGE OF SCIENCE & COMMERCE<b></td>");

            sb.Append("<td rowspan='2' style='text-align:left; width:15%;' ></td>");
            sb.Append("</tr>");
            sb.Append("<tr><td  style='font-family:Lucida Fax; font-size:14pt; text-align:center;'>(COMMITTED TO EXCELLENCE IN EDUCATION)</td></tr>");
            string nameeee = "";

            sb.Append("<tr><td style='font-family:Lucida Fax; font-size:11pt; text-align:center;'  >" + address + "</td></tr>");

            sb.Append("</table>");


            sb.Append("<div>");
            sb.Append("<table cellSpacing='0' cellPadding='3' style='font-size:11.0pt; font-family:Calibri; width:100%;'>");
            sb.Append("<tr>");
            sb.Append("<td style=' width:5%' class='rightborder'><b>STD : " + standard + "</b>");
            sb.Append("&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;<b>DIV : " + division + "</b>");

            if (semester == "1")
            {

                sb.Append("&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;<b><span style='font-size=13pt;'>EXAM REPORT: FIRST SEMESTER</span></b>");

            }
            if (semester == "2")
            {

                sb.Append("&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;<b>EXAM REPORT: SECOND SEMESTER</b>");

            }
            if (semester == "3")
            {

                sb.Append("&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;<b><span style='font-size=13pt;'>EXAM REPORT: FIRST UNIT TEST</span></b>");

            }
            if (semester == "4")
            {

                sb.Append("&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;<b>EXAM REPORT: SECOND UNIT TEST</b>");

            }



            sb.Append("&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;<b> ACADMIC YEAR: " + YEAR2 + "</b></td>");

            sb.Append("</tr>");

            sb.Append("</table>");
            sb.Append("</div><br/><br/>");





            #region
            sb.Append("<div style='margin-top:10px;' >");
            sb.Append("<table cellSpacing='0'cellPadding='2' style='font-size:11.0pt; font-family:Calibri; width:100%;'>");
            sb.Append("  <tr>");
            sb.Append("  <td rowspan='2' style='width:10%' >   &nbsp;<b>  ROLL NO                         </b>   </td>");
            sb.Append("  <td rowspan='2' style='width:25%' class='leftborder'>  <b>     STUDENT'S NAME      </b>  </td>");



            for (int z = 1; z <= dtsubjects.Rows.Count; z++)
            {

                sb.Append("  <td colspan='1' style='width:10%' class='leftborder'>  <b>  " + dtsubjects.Rows[c]["title"] + "   </b>  </td>");


                c++;
            }


            sb.Append("  <td colspan='1' style='width:10%' class='leftborder'>  <b>         TOTAL         </b>   </td>");
            sb.Append("  <td colspan='1' style='width:10%' class='leftborder'>  <b>         PERCENTAGE    </b>  </td>");
            sb.Append("  <td colspan='1' style='width:10%' class='leftborder'>  <b>         RANK          </b>  </td>");

            sb.Append("</tr>");

            sb.Append("<tr>");
            c = 0;
            for (int z = 1; z <= dtsubjects.Rows.Count; z++)
            {

                sb.Append("<td class='signborder' style='font-size:10.0pt'>   <b>   " + dtsubjects.Rows[c]["maxmarks"] + " </b>     </td>");
                c++;
            }


            sb.Append("<td class='signborder' style='font-size:10.0pt'>   <b>    &emsp;       </b>      </td>");
            sb.Append("<td class='leftborder' style='font-size:10.0pt'>     <b>  %      </b>     </td>");
            sb.Append("<td class='leftborder' style='font-size:10.0pt'>    <b>      </b>     </td>");

            sb.Append("</tr>");


            sb.Append("</tr>");
            sb.Append("<tr>");
            sb.Append("<td class='leftborder' style='font-size:10.0pt'>     <b>  &emsp;      </b>    </td>");
            sb.Append("<td class='leftborder' style='font-size:10.0pt'>    <b>    &emsp;     </b>     </td>");


            char letter = 'A';
            string word = "";
            int rowscount = dtsubjects.Rows.Count;

            for (int z = 1; z <= dtsubjects.Rows.Count; z++)
            {
                //char a = 'A';


                //letter += (char)2; //offset

                sb.Append("<td class='signborder' style='font-size:10.0pt'>   <b>  " + letter + " </b>     </td>");
                if (rowscount == z)
                {
                    word += letter;
                }
                else
                {
                    word += letter + "+";
                }
                letter++; //increment
            }


            sb.Append("<td class='signborder' style='font-size:10.0pt'>   <b>   (" + word + ")      </b>      </td>");


            sb.Append("<td class='leftborder' style='font-size:10.0pt'>     <b>     </b>     </td>");
            sb.Append("<td class='leftborder' style='font-size:10.0pt'>    <b>        </b>     </td>");

            sb.Append("</tr>");



            Int32 count = Convert.ToInt32(dtsubjects.Rows.Count);
            DataView dvsubject = new DataView(dtsubjects);
            DataView dvsubjectwise = new DataView();
            DataTable dtsubwisemew = new DataTable();


            dtsubwisemew = dvsubject.ToTable(true, "subjectcode", "title");
            int studentcount = Convert.ToInt32(HttpContext.Current.Session["studentcount"]);
            int p = 0; int k = dtsubwisemew.Rows.Count;
            int p1 = 0; int k1 = dtsubwisemew.Rows.Count;

            DataTable dtmain = new DataTable();
            int srno = 1;
            int srno1 = 1;

            dtmain.Columns.AddRange(new DataColumn[]
                {                                     
                    new DataColumn("sr"),new DataColumn("rn"),new DataColumn("maxmarks"),
                });


            int[] RankArray = new int[studentcount];
            ArrayList rank = new ArrayList();



            #region cal

            for (var w = 0; w < studentcount; w++)
            {
                decimal percentage = 0;
                decimal total = 0;
                int sumGetmarks = 0;
                DataRow row = dtmain.NewRow();
                for (i = 1; i < 7; i++)
                {
                    switch (i)
                    {
                        case 1:

                            if (w == 0)
                            {
                                // sb.Append("<td style='text-align:left; ' class='startborder'>&nbsp;&nbsp;" + Convert.ToString(dt.Rows[1-(w * count) ]["RN"]) + "</td>");
                            }
                            else
                            {
                                //sb.Append("<td style='text-align:left; ' class='startborder'>&nbsp;&nbsp;" + Convert.ToString(dt.Rows[ (w * count)+1 ]["RN"]) + "</td>");
                            }


                            break;

                        case 2:
                            if (w == 0)
                            {
                                //sb.Append("<td style='text-align:left; ' class='signborder'>&nbsp;&nbsp;" + Convert.ToString(dt.Rows[1-(w * count) ]["Name"]) + "</td>");
                            }
                            else
                            {
                                // sb.Append("<td style='text-align:left; ' class='signborder'>&nbsp;&nbsp;" + Convert.ToString(dt.Rows[ (w * count)+1]["Name"]) + "</td>");
                            }

                            break;
                        case 3:
                            for (int z = p; z < k; z++)
                            {

                                // sb.Append("<td style='text-align:left; ' class='signborder'>&nbsp;&nbsp;" + Convert.ToString(dt.Rows[z]["TotalStud1"]) + "</td>");
                                sumGetmarks += (Convert.ToInt32(dt.Rows[z]["TotalStud1"]));


                            }
                            p += dtsubwisemew.Rows.Count;
                            k += dtsubwisemew.Rows.Count;



                            row[0] = srno;
                            if (w == 0)
                            {
                                row[1] = Convert.ToInt32(dt.Rows[1 - (w * count)]["RN"]);
                            }
                            else
                            {
                                row[1] = Convert.ToInt32(dt.Rows[(w * count) + 1]["RN"]);
                            }
                            row[2] = sumGetmarks;

                            dtmain.Rows.Add(row);







                            break;

                        case 4:
                            //sb.Append("<td style='text-align:left; ' class='signborder'>&nbsp;&nbsp;" + sumGetmarks + "</td>");

                            for (int s = 0; s < count; s++)
                            {
                                total += Convert.ToInt32(dt.Rows[s]["TotalMax1"]);

                            }

                            percentage = System.Math.Round((sumGetmarks / total) * Convert.ToDecimal(100), 2);

                            break;

                        case 5:
                            // sb.Append("<td style='text-align:left; ' class='signborder'>"+percentage+"</td>");
                            break;
                    }

                }
                srno++;

            }

            // sb.Append("<tr>");








            #endregion endcal


            #region sort&clone
            DataView dv = dtmain.DefaultView;
            dv.Sort = "maxmarks desc";
            DataTable sortedDT = dv.ToTable();
            //  DataTable sortedDT1 = new DataTable();



            sortedDT.Columns.AddRange(new DataColumn[]
                {                                     
                    new DataColumn("rank"),
                });

            int x = 0;

            foreach (DataRow dr in sortedDT.Rows)
            {

                dr["rank"] = x + 1;
                x++;


            }

            DataTable dtCloned = sortedDT.Clone();
            dtCloned.Columns[1].DataType = typeof(Int32);
            foreach (DataRow row in sortedDT.Rows)
            {
                dtCloned.ImportRow(row);
            }



            DataView dv1 = dtCloned.DefaultView;
            dv1.Sort = "rn ASC";
            DataTable sortedDT2 = dv1.ToTable();


            #endregion sort&clone

            #region print
            for (var w1 = 0; w1 < studentcount; w1++)
            {
                decimal percentage1 = 0;
                decimal total1 = 0;
                int sumGetmarks1 = 0;
                sb.Append("<tr>");

                for (i = 1; i < 7; i++)
                {
                    switch (i)
                    {

                        case 1:

                            if (w1 == 0)
                            {
                                sb.Append("<td style='text-align:left; ' class='startborder'>&nbsp;&nbsp;" + Convert.ToString(dt.Rows[1 - (w1 * count)]["RN"]) + "</td>");
                            }
                            else
                            {
                                sb.Append("<td style='text-align:left; ' class='startborder'>&nbsp;&nbsp;" + Convert.ToString(dt.Rows[(w1 * count) + 1]["RN"]) + "</td>");
                            }


                            break;

                        case 2:
                            if (w1 == 0)
                            {
                                sb.Append("<td style='text-align:left; ' class='signborder'>&nbsp;&nbsp;" + Convert.ToString(dt.Rows[1 - (w1 * count)]["Name"]) + "</td>");
                            }
                            else
                            {
                                sb.Append("<td style='text-align:left; ' class='signborder'>&nbsp;&nbsp;" + Convert.ToString(dt.Rows[(w1 * count) + 1]["Name"]) + "</td>");
                            }

                            break;
                        case 3:
                            for (int z1 = p1; z1 < k1; z1++)
                            {

                                sb.Append("<td style='text-align:left; ' class='signborder'>&nbsp;&nbsp;" + Convert.ToString(dt.Rows[z1]["TotalStud1"]) + "</td>");
                                sumGetmarks1 += (Convert.ToInt32(dt.Rows[z1]["TotalStud1"]));


                            }
                            p1 += dtsubwisemew.Rows.Count;
                            k1 += dtsubwisemew.Rows.Count;



                            //row[0] = srno;
                            //if (w1 == 0)
                            //{
                            //    row[1] = Convert.ToString(dt.Rows[1 - (w1 * count)]["RN"]);
                            //}
                            //else
                            //{
                            //    row[1] = Convert.ToString(dt.Rows[(w1 * count) + 1]["RN"]);
                            //}
                            //row[2] = sumGetmarks;

                            //  dtmain.Rows.Add(row);







                            break;

                        case 4:
                            sb.Append("<td style='text-align:left; ' class='signborder'>&nbsp;&nbsp;" + sumGetmarks1 + "</td>");

                            for (int s1 = 0; s1 < count; s1++)
                            {
                                total1 += Convert.ToInt32(dt.Rows[s1]["TotalMax1"]);

                            }

                            percentage1 = System.Math.Round((sumGetmarks1 / total1) * Convert.ToDecimal(100), 2);

                            break;

                        case 5:
                            sb.Append("<td style='text-align:left; ' class='signborder'>" + percentage1 + "</td>");
                            break;

                        case 6:



                            //for (int l = 0; l <= sortedDT.Rows.Count-1; l++)
                            //{
                            sb.Append("<td style='text-align:left; ' class='signborder'>" + sortedDT2.Rows[w1][3] + "</td>");
                            //}
                            break;
                    }
                }
                srno1++;


            }









            #endregion print

            #region marks

            sb.Append("</table>");
            sb.Append("</div>");
            #endregion

            sb.Append("</div>");
            #endregion


            sb.Append("</div>");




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



    public static string CreateHTMLFileRank(DataTable dt, string semester, string batchid, string Address, string SchoolName, string standard, string division, string FileName, string batchcode)
    {
        Int32 i = 0;
        OperationClass operation = new OperationClass();
        try
        {

            if (!Directory.Exists(HttpContext.Current.Server.MapPath("../reportfiles/")))
                Directory.CreateDirectory(HttpContext.Current.Server.MapPath("../reportfiles/"));
            FileInfo ff = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/" + FileName + ".html"));
            if (ff.Exists)
                ff.Delete();


            int c = 0;
            string nextstd = string.Format(@"select distinct roman_keyword from  tblclassmaster
            where acadmic_year={0} and batchCode='{1}' and class_name=ltrim(rtrim('{2}'))", Convert.ToInt32(HttpContext.Current.Session["Year"]), batchid, standard);
            string clas_roman = operation.ExecuteScalar4Command(nextstd);
            string schoolName = string.Format(@"select companyname from tblcompanymaster where isselected=1");
            string name = operation.ExecuteScalar4Command(schoolName);
            string schoolAddress = string.Format(@"select address from tblcompanymaster where isselected=1");
            string address = operation.ExecuteScalar4Command(schoolAddress);
            StringBuilder sb = new StringBuilder();
            DataTable dtGetWorkingDay = new DataTable();
            string classsubjects = "";

            string YEAR = string.Format(@"SELECT ACADMICYEAR FROM TBLCOMPANYMASTER WHERE ISSELECTED=1");

            string YEAR2 = operation.ExecuteScalar4Command(YEAR);



            DataTable dtsubjects = new DataTable();

            if (batchid.ToString().ToUpper() == "PRIMARY")
            {
                classsubjects = string.Format(@"select  subjectcode,title, sum(cast (maxmarks as int)) maxmarks
                                                   FROM tblcoursemaster
                                                  where acadmic_year={0}  and class_name='{1}' and semester={2} 
                                                  and maxmarks!='na' group by subjectcode,title
                                                   order by subjectcode"
                   , Convert.ToInt32(HttpContext.Current.Session["year"]), standard, semester);
            }
            else
            {
                classsubjects = string.Format(@"select  subjectcode,title, sum(cast (maxmarks as int)) maxmarks
                                                   FROM tblcoursemaster
                                                  where acadmic_year={0}  and class_name='{1}' and semester={2} 
                                                  and maxmarks!='naa' group by subjectcode,title
                                                   order by subjectcode"
                   , Convert.ToInt32(HttpContext.Current.Session["year"]), standard, semester);

            }
            dtsubjects = operation.GetTable4Command(classsubjects);

            DataView dvV = new DataView(dt);
            DataTable dtfiler = dvV.ToTable(true, "name");

            DataView dvdetails = new DataView(dt, "", "", DataViewRowState.CurrentRows);
            DataTable dtnew = dvdetails.ToTable();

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
            sb.Append("<img style='width:120px;height:95px;' src=\"" + MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/Picture3.png")) + "\"/></td>");
            sb.Append("<td style='font-family:Lucida Fax; font-size:16pt; text-align:center;  font-weight: 600;'> <b>IRIS INTERNATIONAL SCHOOL AND JUNIOR COLLEGE OF SCIENCE & COMMERCE<b></td>");

            sb.Append("<td rowspan='2' style='text-align:left; width:15%;' ></td>");
            sb.Append("</tr>");
            sb.Append("<tr><td  style='font-family:Lucida Fax; font-size:14pt; text-align:center;'>(COMMITTED TO EXCELLENCE IN EDUCATION)</td></tr>");
            string nameeee = "";

            sb.Append("<tr><td style='font-family:Lucida Fax; font-size:11pt; text-align:center;'  >" + address + "</td></tr>");

            sb.Append("</table>");


            sb.Append("<div>");
            sb.Append("<table cellSpacing='0' cellPadding='3' style='font-size:11.0pt; font-family:Calibri; width:100%;'>");
            sb.Append("<tr>");
            sb.Append("<td style=' width:5%' class='rightborder'><b>STD : " + standard + "</b>");
            sb.Append("&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;<b>DIV : " + division + "</b>");

            if (semester == "1")
            {

                sb.Append("&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;<b><span style='font-size=13pt;'>EXAM REPORT: FIRST SEMESTER</span></b>");

            }
            if (semester == "2")
            {

                sb.Append("&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;<b>EXAM REPORT: SECOND SEMESTER</b>");

            }
            if (semester == "3")
            {

                sb.Append("&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;<b><span style='font-size=13pt;'>EXAM REPORT: FIRST UNIT TEST</span></b>");

            }
            if (semester == "4")
            {

                sb.Append("&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;<b>EXAM REPORT: SECOND UNIT TEST</b>");

            }



            sb.Append("&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;<b> ACADMIC YEAR: " + YEAR2 + "</b></td>");

            sb.Append("</tr>");

            sb.Append("</table>");
            sb.Append("</div><br/><br/>");





            #region
            sb.Append("<div style='margin-top:10px;' >");
            sb.Append("<table cellSpacing='0'cellPadding='2' style='font-size:11.0pt; font-family:Calibri; width:100%;'>");
            sb.Append("  <tr>");
            sb.Append("  <td rowspan='2' style='width:5%' >   <b>  ROLL<br/> NO                         </b>   </td>");
            sb.Append("  <td rowspan='2' style='width:25%' class='leftborder'>  <b>     STUDENT'S NAME      </b>  </td>");



            for (int z = 1; z <= dtsubjects.Rows.Count; z++)
            {

                sb.Append("  <td colspan='1' style='width:10%' class='leftborder'>  <b>  " + dtsubjects.Rows[c]["title"] + "   </b>  </td>");


                c++;
            }


            sb.Append("  <td colspan='1' style='width:10%' class='leftborder'>  <b>         TOTAL         </b>   </td>");
            sb.Append("  <td colspan='1' style='width:10%' class='leftborder'>  <b>         PERCENTAGE    </b>  </td>");
            sb.Append("  <td colspan='1' style='width:10%' class='leftborder'>  <b>         RANK          </b>  </td>");

            sb.Append("</tr>");

            sb.Append("<tr>");
            c = 0;
            for (int z = 1; z <= dtsubjects.Rows.Count; z++)
            {

                sb.Append("<td class='signborder' style='font-size:10.0pt'>   <b>   " + dtsubjects.Rows[c]["maxmarks"] + " </b>     </td>");
                c++;
            }


            sb.Append("<td class='signborder' style='font-size:10.0pt'>   <b>    &emsp;       </b>      </td>");
            sb.Append("<td class='leftborder' style='font-size:10.0pt'>     <b>  %      </b>     </td>");
            sb.Append("<td class='leftborder' style='font-size:10.0pt'>    <b>      </b>     </td>");

            sb.Append("</tr>");


            sb.Append("</tr>");
            sb.Append("<tr>");
            sb.Append("<td class='leftborder' style='font-size:10.0pt'>     <b>  &emsp;      </b>    </td>");
            sb.Append("<td class='leftborder' style='font-size:10.0pt'>    <b>    &emsp;     </b>     </td>");


            char letter = 'A';
            string word = "";
            int rowscount = dtsubjects.Rows.Count;

            for (int z = 1; z <= dtsubjects.Rows.Count; z++)
            {
                //char a = 'A';


                //letter += (char)2; //offset

                sb.Append("<td class='signborder' style='font-size:10.0pt'>   <b>  " + letter + " </b>     </td>");
                if (rowscount == z)
                {
                    word += letter;
                }
                else
                {
                    word += letter + "+";
                }
                letter++; //increment
            }


            sb.Append("<td class='signborder' style='font-size:10.0pt'>   <b>   (" + word + ")      </b>      </td>");


            sb.Append("<td class='leftborder' style='font-size:10.0pt'>     <b>     </b>     </td>");
            sb.Append("<td class='leftborder' style='font-size:10.0pt'>    <b>        </b>     </td>");

            sb.Append("</tr>");



            Int32 count = Convert.ToInt32(dtsubjects.Rows.Count);
            DataView dvsubject = new DataView(dtsubjects);
            DataView dvsubjectwise = new DataView();
            DataTable dtsubwisemew = new DataTable();


            dtsubwisemew = dvsubject.ToTable(true, "subjectcode", "title");
            int studentcount = Convert.ToInt32(HttpContext.Current.Session["studentcount"]);
            int p = 0; int k = dtsubwisemew.Rows.Count;
            int p1 = 0; int k1 = dtsubwisemew.Rows.Count;
            int r = dtsubwisemew.Rows.Count + 2;



            DataTable dtmain = new DataTable();
            int srno = 1;
            int srno1 = 1;

            int[] mxx = new int[400];


            dtmain.Columns.AddRange(new DataColumn[]
                {                                     
                    new DataColumn("rn"),new DataColumn("name"),
                });


            for (int y = 1; y <= dtsubwisemew.Rows.Count; y++)
            {
                dtmain.Columns.AddRange(new DataColumn[]
                {                                     
                    new DataColumn("subject"+y+""),
                });

            }

            dtmain.Columns.AddRange(new DataColumn[]
                {                                     
                    new DataColumn("total"),new DataColumn("percantage"),
                });





            #region cal

            for (var w = 0; w < studentcount; w++)
            {

                decimal percentage = 0;
                decimal total = 0;
                int sumGetmarks = 0;
                DataRow row = dtmain.NewRow();
                for (i = 1; i < 7; i++)
                {
                    switch (i)
                    {
                        case 1:

                            if (w == 0)
                            {
                                // sb.Append("<td style='text-align:left; ' class='startborder'>&nbsp;&nbsp;" + Convert.ToString(dt.Rows[1-(w * count) ]["RN"]) + "</td>");
                                row[0] = Convert.ToString(dt.Rows[1 - (w * count)]["RN"]);
                            }
                            else
                            {
                                //sb.Append("<td style='text-align:left; ' class='startborder'>&nbsp;&nbsp;" + Convert.ToString(dt.Rows[ (w * count)+1 ]["RN"]) + "</td>");
                                row[0] = Convert.ToString(dt.Rows[(w * count) + 1]["RN"]);
                            }


                            break;

                        case 2:
                            if (w == 0)
                            {
                                //sb.Append("<td style='text-align:left; ' class='signborder'>&nbsp;&nbsp;" + Convert.ToString(dt.Rows[1-(w * count) ]["Name"]) + "</td>");
                                row[1] = Convert.ToString(dt.Rows[1 - (w * count)]["Name"]);
                            }
                            else
                            {
                                // sb.Append("<td style='text-align:left; ' class='signborder'>&nbsp;&nbsp;" + Convert.ToString(dt.Rows[ (w * count)+1]["Name"]) + "</td>");
                                row[1] = Convert.ToString(dt.Rows[(w * count) + 1]["Name"]);
                            }

                            break;
                        case 3:



                            for (int z = p, q = 2; z < k && q < dtsubwisemew.Rows.Count + 2; z++, q++)
                            {

                                // sb.Append("<td style='text-align:left; ' class='signborder'>&nbsp;&nbsp;" + Convert.ToString(dt.Rows[z]["TotalStud1"]) + "</td>");

                                sumGetmarks += (Convert.ToInt32(dt.Rows[z]["TotalStud1"]));
                                row[q] = Convert.ToString(dt.Rows[z]["TotalStud1"]);

                            }



                            p += dtsubwisemew.Rows.Count;
                            k += dtsubwisemew.Rows.Count;






                            break;

                        case 4:
                            //sb.Append("<td style='text-align:left; ' class='signborder'>&nbsp;&nbsp;" + sumGetmarks + "</td>");

                            row[r] = sumGetmarks;

                            for (int s = 0; s < count; s++)
                            {
                                total += Convert.ToInt32(dt.Rows[s]["TotalMax1"]);

                            }

                            percentage = System.Math.Round((sumGetmarks / total) * Convert.ToDecimal(100), 2);

                            break;

                        case 5:
                            int ss = r + 1;
                            row[ss] = percentage;
                            dtmain.Rows.Add(row);
                            // sb.Append("<td style='text-align:left; ' class='signborder'>"+percentage+"</td>");
                            break;
                    }

                }
                srno++;

            }

            // sb.Append("<tr>");








            #endregion endcal


            #region sort&clone
            DataView dv = dtmain.DefaultView;
            dv.Sort = "total desc";
            DataTable sortedDT = dv.ToTable();
            //  DataTable sortedDT1 = new DataTable();

            sortedDT.Columns.AddRange(new DataColumn[]
                {                                     
                    new DataColumn("rank"),
                });

            int x = 0;
            int lastMark = 0;
            int currentRank = 0;
            int atSameRank = 1;

            foreach (DataRow dr in sortedDT.Rows)
            {
                int currentMark = Convert.ToInt32(dr["total"]);

                if (currentMark != lastMark)
                {

                    dr["rank"] = currentRank + 1;
                    lastMark = currentMark;
                    currentRank++;
                }
                else
                {
                    atSameRank++;
                    dr["rank"] = currentRank;

                }

            }










            #endregion sort&clone

            #region print


            //for (int pp = 0; pp < sortedDT.Rows.Count;pp++ )
            //{
            foreach (DataRow dr in sortedDT.Rows)
            {
                sb.Append("<tr>");
                sb.Append("<td  class='signborder' style='font-size:10.0pt'>" + Convert.ToString(dr["rn"]) + " </td>");
                sb.Append("<td class='signborder' style='font-size:10.0pt;text-align:left;'>" + Convert.ToString(dr["name"]) + " </td>");

                for (int q = 1; q < dtsubwisemew.Rows.Count + 1; q++)
                {



                    sb.Append("<td class='signborder' style='font-size:10.0pt'>" + Convert.ToString(dr["subject" + q + ""]) + " </td>");

                }



                sb.Append("<td class='signborder' style='font-size:10.0pt'>" + Convert.ToString(dr["total"]) + " </td>");
                sb.Append("<td  class='signborder' style='font-size:10.0pt'>" + Convert.ToString(dr["percantage"]) + " </td>");
                sb.Append("<td class='signborder' style='font-size:10.0pt'>" + Convert.ToString(dr["rank"]) + " </td>");

                sb.Append("</tr>");
            }
            //}




            #endregion print


            #region marks

            sb.Append("</table>");
            sb.Append("</div>");
            #endregion

            sb.Append("</div>");
            #endregion

            sb.Append("</div>");

            sb.Append("<br/>");
            sb.Append("<br/>");


            #region page break
            sb.Append("<p style='page-break-after: always;'></p>");

            #endregion


            #region Highest in subject

            string t = "";
            int n = 0;





            sb.Append("<div >");
            sb.Append("<table cellspacing='0' cellpadding='2' style='font-size:11.0pt;  border: ridge; font-family:Calibri; width:100%;>");
            sb.Append("<tr><td style='font-size=10pt;' colspan='4' class='signborder' ><center><b>HIGHEST ACCORDIGING TO SUBJECT</b></center></td></tr>");




            sb.Append("<tr>");
            sb.Append("<td class='signborder'>Subject</td>");
            sb.Append("<td class='signborder'>Student's Name</td>");
            sb.Append("<td class='signborder'>Roll No</td>");
            sb.Append("<td class='signborder'>Marks</td>");
            sb.Append("</tr>");

            for (int z = 1; z <= dtsubjects.Rows.Count; z++)
            {
                sb.Append("<tr>");
                sb.Append("  <td colspan='1' style='width:10%' class='signborder'>    " + dtsubjects.Rows[n]["title"] + "    </td>");

                DataView dv1 = dtmain.DefaultView;
                dv1.Sort = "subject" + z + " desc";
                DataTable sortedDT1 = dv1.ToTable();

                t = "sortedDT1";

                sb.Append("<td class='signborder'>" + sortedDT1.Rows[0][1] + "</td>");

                sb.Append("<td class='signborder'>" + sortedDT1.Rows[0][0] + "</td>");

                sb.Append("<td class='signborder'>" + sortedDT1.Rows[0][z + 1] + "</td>");



                sb.Append("</tr>");

                string sqlTrunc1 = string.Format(@"drop table {0}", t);
                string sqlTrunc = operation.ExecuteScalar4Command(sqlTrunc1);


                n++;
            }



            sb.Append("</table>");
            sb.Append("</div>");

            #endregion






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


}