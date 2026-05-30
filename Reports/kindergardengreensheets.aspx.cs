using System;
using System.Collections;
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
using System.Data;
using System.Collections.Generic;
public partial class Reports_kindergardengreensheets : System.Web.UI.Page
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
    public static List<BusinessEntities> Getgreetsheetdetails(string BatchCode, string semester, string standard, string subjectcode, string division)
    {
        OperationClass opration = new OperationClass();
        DataTable dtmain = new DataTable();
        DataTable dtgreensheet = new DataTable();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        string grensheet_jr = "", condition = "";
        try
        {
            if (BatchCode != "")

                condition += " and c.BatchCode='" + BatchCode + "'";

            if (standard != "")

                condition += " and clsmst.class_name='" + standard + "'";

            if (division != "")

                condition += " and ltrim(rtrim(lower(a.division)))='" + division.Trim().ToLower() + "'";

            condition += " and ltrim(rtrim(lower(a.semester)))='" + semester.Trim().ToLower() + "'";

            if (subjectcode != "")

                condition += " and ltrim(rtrim(lower(a.subjectcode)))='" + subjectcode.Trim().ToLower() + "'";

            grensheet_jr = string.Format(@"
SELECT distinct Student_Code,upper(a.Batch_Code) as BatchCode,upper(Batch_for) Batch_for,upper(SURNAME)+' '+UPPER(Name) as 'Name',UPPER(FATHER_NAME) FatherName,
upper(a.Marks) Marks,a.exam,a.subjectcode,upper(title) title,acadmicyear,b.self_moblie_number,clsmst.class_name,clsmst.class_name class_name,a.division,
upper(CompanyName) CompanyName,c.BatchCode as  BatchCode,d.maxmarks,d.minmarks,B.gr_number gr_number, a.semester semester,a.roll_number roll_number,
B.mother_tounge Mother_Tongue,B.father_mobile_number father_mobile_number,
b.father_occupation,upper(b.res_address) ResidentialAddress,Convert(varchar,b.birth_date,103) BirthDate,d.subject_id subject_code,e.address SchoolAddress,
b.Mother_Name Mother_Name,roman_keyword
FROM tblstudentMarksDetails A, tblstudentmaster B ,tblbatchmaster C,tblcoursemaster D,tblcompanymaster E ,
tblclassmaster clsmst
WHERE d.BatchCode=c.BatchCode and a.studentcode=b.student_code and a.semester=d.semester and a.subjectcode = d.subjectCode and  a.class_Id=d.class_name 
and a.Acadmic_year = CompanyCode  and a.exam=d.exam and a.Batch_Code=d.BatchCode and batch_for=a.class_id and a.acadmic_year=b.acadmic_year and a.class_Id=clsmst.class_name and e.companycode={0} {1}
group by Student_Code,a.Batch_Code ,Batch_for ,Name,a.Marks,a.exam,title,a.subjectcode,acadmicyear,B.mother_tounge ,B.gr_number ,B.father_mobile_number,
FATHER_NAME,SURNAME,gr_number,b.self_moblie_number,B.res_address,a.division,b.birth_date,clsmst.class_name,d.subject_id,e.address,b.Mother_Name,
CompanyName,c.BatchCode ,a.semester,d.maxmarks,d.minmarks, a.semester,a.roll_number,clsmst.class_name,b.father_occupation,roman_keyword order by a.roll_number,semester",
Convert.ToInt32(HttpContext.Current.Session["Year"]), condition);

            dtgreensheet = opration.GetTable4Command(grensheet_jr);
            if (dtgreensheet.Rows.Count > 0)
            {
                dtmain.Columns.AddRange(new DataColumn[]
                    {
                    new DataColumn("Student_Code"),      new DataColumn("BatchCode"),
                    new DataColumn("Batch_for"),                
                    new DataColumn("subjectcode"),       new DataColumn("Name"),
                    new DataColumn("FatherName"),        new DataColumn("acadmicyear"),                    
                    new DataColumn("GRNumber"),          new DataColumn("SelfMobileNumber"),             
                    new DataColumn("ClassName"),         new DataColumn("Division"),                     
                    new DataColumn("SchoolName"),        new DataColumn("BatchID"),
                    new DataColumn("semester"),          new DataColumn("rollnumber"),                   
                    new DataColumn("fatheroccu"),        new DataColumn("ResidentialAddress"),          
                    new DataColumn("BirthDate"),         new DataColumn("Exam"),  //18

                    new DataColumn("ExamUniform"),       new DataColumn("ExamBehaviour"), //19-25
                    new DataColumn("ExamSubmision"),     new DataColumn("ExamAttendence"),
                    new DataColumn("ExamPractical"),     new DataColumn("ExamWritten"),     new DataColumn("ExamOral"),      

                    new DataColumn("ExamUniformMin"),    new DataColumn("ExamBehaviourMin"),    //26-32
                    new DataColumn("ExamSubmisionMin"),  new DataColumn("ExamAttendenceMin"),
                    new DataColumn("ExamPracticalMin"),  new DataColumn("ExamWrittenMin"),  new DataColumn("ExamOralMin"),

                    new DataColumn("ExamUniformMax"),    new DataColumn("ExamBehaviourMax"), //33-39
                    new DataColumn("ExamSubmisionMax"),  new DataColumn("ExamAttendenceMax"),
                    new DataColumn("ExamPracticalMax"),  new DataColumn("ExamWrittenMax"),  new DataColumn("ExamOralMax"),  
   
      new DataColumn("subjecttitle"), new DataColumn("SchoolAddress"),new DataColumn("MotherName"),new DataColumn("Mother_Tongue"),
      new DataColumn("father_mobile_number"),new DataColumn("Roman") //40-45
                    }
                    );

                //add to temp database
                DataView dvfilter = new DataView(dtgreensheet);
                DataTable dt = dvfilter.ToTable(true, "student_code", "title", "semester");
                foreach (DataRow rows in dt.Rows)
                {
                    // decimal MAX = 0, MIN = 0;
                    DataView dvstudentwise = new DataView(dtgreensheet, "Student_Code=" + Convert.ToString(rows["Student_Code"]) + " and title='" + Convert.ToString(rows["title"]) + "' and semester='" + Convert.ToString(rows["semester"]) + "'", "exam", DataViewRowState.OriginalRows);
                    DataRow row = dtmain.NewRow();
                    //36 45 27                
                    row[19] = "0"; row[20] = "0"; row[21] = "0"; row[22] = "0"; row[23] = "0"; row[24] = "0";
                    row[25] = "0"; row[26] = "0"; row[27] = "0"; row[28] = "0"; row[29] = "0"; row[30] = "0";
                    row[31] = "0"; row[32] = "0"; row[33] = "0"; row[34] = "0"; row[35] = "0"; row[36] = "0";
                    row[37] = "0"; row[38] = "0"; row[39] = "0";

                    foreach (DataRow rr in dvstudentwise.ToTable().Rows)
                    {
                        row[0] = rr["Student_Code"]; row[1] = rr["BatchCode"]; row[2] = rr["Batch_for"]; row[3] = rr["subject_code"];
                        row[4] = rr["Name"]; row[5] = rr["FatherName"]; row[6] = rr["acadmicyear"]; row[7] = rr["gr_number"];
                        row[8] = rr["self_moblie_number"]; row[9] = rr["class_name"]; row[10] = rr["division"]; row[11] = rr["CompanyName"];
                        row[12] = rr["BatchCode"]; row[13] = rr["semester"]; row[14] = rr["roll_number"]; row[15] = rr["father_occupation"];
                        row[16] = rr["ResidentialAddress"]; row[17] = rr["BirthDate"]; row[18] = rr["Exam"]; row[40] = rr["title"];
                        row[41] = rr["SchoolAddress"]; row[42] = rr["Mother_Name"]; row[43] = rr["Mother_Tongue"];
                        row[44] = rr["father_mobile_number"]; row[45] = rr["roman_keyword"];

                        for (Int32 g = 8; g < 15; g++)
                        {
                            DataTable dt1 = opration.GetTable4Command(string.Format(@"select minmarks,maxmarks from tblcoursemaster where exam={3} and 
semester={0} and BatchCode='{1}' and title='{2}' and class_name='{4}'", semester, BatchCode.ToUpper(), Convert.ToString(rr["title"]), g, standard));
                            if (dt1 != null && dt1.Rows.Count > 0)
                            {
                                switch (g)
                                {
                                    case 8:
                                        row[26] = dt1.Rows[0]["MinMarks"].ToString() == "" ? "0" : dt1.Rows[0]["MinMarks"].ToString().ToLower() == "null" ? "0" : dt1.Rows[0]["MinMarks"].ToString().ToLower() == "na" ? "0" : dt1.Rows[0]["MinMarks"].ToString();
                                        row[33] = dt1.Rows[0]["MaxMarks"].ToString() == "" ? "0" : dt1.Rows[0]["MaxMarks"].ToString().ToLower() == "null" ? "0" : dt1.Rows[0]["MaxMarks"].ToString().ToLower() == "na" ? "0" : dt1.Rows[0]["MaxMarks"].ToString();
                                        break;
                                    case 9:
                                        row[27] = dt1.Rows[0]["MinMarks"].ToString() == "" ? "0" : dt1.Rows[0]["MinMarks"].ToString().ToLower() == "null" ? "0" : dt1.Rows[0]["MinMarks"].ToString().ToLower() == "na" ? "0" : dt1.Rows[0]["MinMarks"].ToString();
                                        row[34] = dt1.Rows[0]["MaxMarks"].ToString() == "" ? "0" : dt1.Rows[0]["MaxMarks"].ToString().ToLower() == "null" ? "0" : dt1.Rows[0]["MaxMarks"].ToString().ToLower() == "na" ? "0" : dt1.Rows[0]["MaxMarks"].ToString();
                                        break;
                                    case 10:
                                        row[28] = dt1.Rows[0]["MinMarks"].ToString() == "" ? "0" : dt1.Rows[0]["MinMarks"].ToString().ToLower() == "null" ? "0" : dt1.Rows[0]["MinMarks"].ToString().ToLower() == "na" ? "0" : dt1.Rows[0]["MinMarks"].ToString();
                                        row[35] = dt1.Rows[0]["MaxMarks"].ToString() == "" ? "0" : dt1.Rows[0]["MaxMarks"].ToString().ToLower() == "null" ? "0" : dt1.Rows[0]["MaxMarks"].ToString().ToLower() == "na" ? "0" : dt1.Rows[0]["MaxMarks"].ToString();
                                        break;
                                    case 11:
                                        row[29] = dt1.Rows[0]["MinMarks"].ToString() == "" ? "0" : dt1.Rows[0]["MinMarks"].ToString().ToLower() == "null" ? "0" : dt1.Rows[0]["MinMarks"].ToString().ToLower() == "na" ? "0" : dt1.Rows[0]["MinMarks"].ToString();
                                        row[36] = dt1.Rows[0]["MaxMarks"].ToString() == "" ? "0" : dt1.Rows[0]["MaxMarks"].ToString().ToLower() == "null" ? "0" : dt1.Rows[0]["MaxMarks"].ToString().ToLower() == "na" ? "0" : dt1.Rows[0]["MaxMarks"].ToString();
                                        break;
                                    case 12:
                                        row[30] = dt1.Rows[0]["MinMarks"].ToString() == "" ? "0" : dt1.Rows[0]["MinMarks"].ToString().ToLower() == "null" ? "0" : dt1.Rows[0]["MinMarks"].ToString().ToLower() == "na" ? "0" : dt1.Rows[0]["MinMarks"].ToString();
                                        row[37] = dt1.Rows[0]["MaxMarks"].ToString() == "" ? "0" : dt1.Rows[0]["MaxMarks"].ToString().ToLower() == "null" ? "0" : dt1.Rows[0]["MaxMarks"].ToString().ToLower() == "na" ? "0" : dt1.Rows[0]["MaxMarks"].ToString();
                                        break;
                                    case 13:
                                        row[31] = dt1.Rows[0]["MinMarks"].ToString() == "" ? "0" : dt1.Rows[0]["MinMarks"].ToString().ToLower() == "null" ? "0" : dt1.Rows[0]["MinMarks"].ToString().ToLower() == "na" ? "0" : dt1.Rows[0]["MinMarks"].ToString();
                                        row[38] = dt1.Rows[0]["MaxMarks"].ToString() == "" ? "0" : dt1.Rows[0]["MaxMarks"].ToString().ToLower() == "null" ? "0" : dt1.Rows[0]["MaxMarks"].ToString().ToLower() == "na" ? "0" : dt1.Rows[0]["MaxMarks"].ToString();
                                        break;
                                    case 14:
                                        row[32] = dt1.Rows[0]["MinMarks"].ToString() == "" ? "0" : dt1.Rows[0]["MinMarks"].ToString().ToLower() == "null" ? "0" : dt1.Rows[0]["MinMarks"].ToString().ToLower() == "na" ? "0" : dt1.Rows[0]["MinMarks"].ToString();
                                        row[39] = dt1.Rows[0]["MaxMarks"].ToString() == "" ? "0" : dt1.Rows[0]["MaxMarks"].ToString().ToLower() == "null" ? "0" : dt1.Rows[0]["MaxMarks"].ToString().ToLower() == "na" ? "0" : dt1.Rows[0]["MaxMarks"].ToString();
                                        break;
                                }
                            }
                        }

                        switch (Convert.ToString(rr["Exam"]))
                        {
                            case "8":
                                row[19] = rr["Marks"].ToString() == "" ? "0" : rr["Marks"].ToString().ToLower() == "null" ? "0" : rr["Marks"].ToString().ToUpper() == "A" ? "0" : rr["Marks"].ToString().ToLower() == "na" ? "0" : rr["Marks"].ToString();
                                break;
                            case "9":
                                row[20] = rr["Marks"].ToString() == "" ? "0" : rr["Marks"].ToString().ToLower() == "null" ? "0" : rr["Marks"].ToString().ToUpper() == "A" ? "0" : rr["Marks"].ToString().ToLower() == "na" ? "0" : rr["Marks"].ToString();
                                break;
                            case "10":
                                row[21] = rr["Marks"].ToString() == "" ? "0" : rr["Marks"].ToString().ToLower() == "null" ? "0" : rr["Marks"].ToString().ToUpper() == "A" ? "0" : rr["Marks"].ToString().ToLower() == "na" ? "0" : rr["Marks"].ToString();
                                break;
                            case "11":
                                row[22] = rr["Marks"].ToString() == "" ? "0" : rr["Marks"].ToString().ToLower() == "null" ? "0" : rr["Marks"].ToString().ToUpper() == "A" ? "0" : rr["Marks"].ToString().ToLower() == "na" ? "0" : rr["Marks"].ToString();
                                break;
                            case "12":
                                row[23] = rr["Marks"].ToString() == "" ? "0" : rr["Marks"].ToString().ToLower() == "null" ? "0" : rr["Marks"].ToString().ToUpper() == "A" ? "0" : rr["Marks"].ToString().ToLower() == "na" ? "0" : rr["Marks"].ToString();
                                break;
                            case "13":
                                row[24] = rr["Marks"].ToString() == "" ? "0" : rr["Marks"].ToString().ToLower() == "null" ? "0" : rr["Marks"].ToString().ToUpper() == "A" ? "0" : rr["Marks"].ToString().ToLower() == "na" ? "0" : rr["Marks"].ToString();
                                break;
                            case "14":
                                row[25] = rr["Marks"].ToString() == "" ? "0" : rr["Marks"].ToString().ToLower() == "null" ? "0" : rr["Marks"].ToString().ToUpper() == "A" ? "0" : rr["Marks"].ToString().ToLower() == "na" ? "0" : rr["Marks"].ToString();
                                break;
                        }
                    }
                    dtmain.Rows.Add(row);
                }
                foreach (DataRow row in dtmain.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();
                    bussiness.StudentCode = Convert.ToString(row["Student_Code"]);
                    bussiness.Name = Convert.ToString(row["Name"]) + " " + Convert.ToString(row["FatherName"]);
                    bussiness.RollNumber = Convert.ToInt32(row["rollnumber"]);
                    bussiness.BatchFor = Convert.ToString(row["ClassName"]);
                    bussiness.SubjectCode = Convert.ToString(row["subjectcode"]);
                    bussiness.Title = Convert.ToString(row["subjecttitle"]);
                    bussiness.GRNumber = Convert.ToString(row["GRNumber"]);
                    bussiness.Semster = Convert.ToString(row["semester"]);
                    bussiness.UNM = Convert.ToString(row["ExamUniform"].ToString() == "" ? "0" : row["ExamUniform"].ToString() == "null" ? "0" : row["ExamUniform"].ToString().ToUpper() == "NA" ? "0" : row["ExamUniform"]);
                    bussiness.BHR = Convert.ToString(row["ExamBehaviour"].ToString() == "" ? "0" : row["ExamBehaviour"].ToString() == "null" ? "0" : row["ExamBehaviour"].ToString().ToUpper() == "NA" ? "0" : row["ExamBehaviour"]);
                    bussiness.SBM = Convert.ToString(row["ExamSubmision"].ToString() == "" ? "0" : row["ExamSubmision"].ToString() == "null" ? "0" : row["ExamSubmision"].ToString().ToUpper() == "NA" ? "0" : row["ExamSubmision"]);
                    bussiness.ATD = Convert.ToString(row["ExamAttendence"].ToString() == "" ? "0" : row["ExamAttendence"].ToString() == "null" ? "0" : row["ExamAttendence"].ToString().ToUpper() == "NA" ? "0" : row["ExamAttendence"]);
                    bussiness.PRACT = Convert.ToString(row["ExamPractical"].ToString() == "" ? "0" : row["ExamPractical"].ToString() == "null" ? "0" : row["ExamPractical"].ToString().ToUpper() == "NA" ? "0" : row["ExamPractical"]);
                    bussiness.WRT = Convert.ToString(row["ExamWritten"].ToString() == "" ? "0" : row["ExamWritten"].ToString() == "null" ? "0" : row["ExamWritten"].ToString().ToUpper() == "NA" ? "0" : row["ExamWritten"]);
                    bussiness.ORAL = Convert.ToString(row["ExamOral"].ToString() == "" ? "0" : row["ExamOral"].ToString() == "null" ? "0" : row["ExamOral"].ToString().ToUpper() == "NA" ? "0" : row["ExamOral"]);
                    bussiness.BirthDate = Convert.ToString(row["BirthDate"]);

                    Decimal Marks = 0, MaxMarks = 0; string grd = "";

                    Marks = Convert.ToDecimal(
Convert.ToDecimal(row["ExamUniform"].ToString() == "" ? "0" : row["ExamUniform"].ToString() == "null" ? "0" : row["ExamUniform"].ToString().ToUpper() == "NA" ? "0" : row["ExamUniform"]) +
Convert.ToDecimal(row["ExamBehaviour"].ToString() == "" ? "0" : row["ExamBehaviour"].ToString() == "null" ? "0" : row["ExamBehaviour"].ToString().ToUpper() == "NA" ? "0" : row["ExamBehaviour"]) +
Convert.ToDecimal(row["ExamSubmision"].ToString() == "" ? "0" : row["ExamSubmision"].ToString() == "null" ? "0" : row["ExamSubmision"].ToString().ToUpper() == "NA" ? "0" : row["ExamSubmision"]) +
Convert.ToDecimal(row["ExamAttendence"].ToString() == "" ? "0" : row["ExamAttendence"].ToString() == "null" ? "0" : row["ExamAttendence"].ToString().ToUpper() == "NA" ? "0" : row["ExamAttendence"]) +
Convert.ToDecimal(row["ExamPractical"].ToString() == "" ? "0" : row["ExamPractical"].ToString() == "null" ? "0" : row["ExamPractical"].ToString().ToUpper() == "NA" ? "0" : row["ExamPractical"]) +
Convert.ToDecimal(row["ExamWritten"].ToString() == "" ? "0" : row["ExamWritten"].ToString() == "null" ? "0" : row["ExamWritten"].ToString().ToUpper() == "NA" ? "0" : row["ExamWritten"]) +
Convert.ToDecimal(row["ExamOral"].ToString() == "" ? "0" : row["ExamOral"].ToString() == "null" ? "0" : row["ExamOral"].ToString().ToUpper() == "NA" ? "0" : row["ExamOral"]));

                    MaxMarks = Convert.ToDecimal(
   Convert.ToDecimal(row["ExamUniformMax"].ToString() == "" ? "0" : row["ExamUniformMax"].ToString() == "null" ? "0" : row["ExamUniformMax"].ToString().ToUpper() == "NA" ? "0" : row["ExamUniformMax"]) +
   Convert.ToDecimal(row["ExamBehaviourMax"].ToString() == "" ? "0" : row["ExamBehaviourMax"].ToString() == "null" ? "0" : row["ExamBehaviourMax"].ToString().ToUpper() == "NA" ? "0" : row["ExamBehaviourMax"]) +
   Convert.ToDecimal(row["ExamSubmisionMax"].ToString() == "" ? "0" : row["ExamSubmisionMax"].ToString() == "null" ? "0" : row["ExamSubmisionMax"].ToString().ToUpper() == "NA" ? "0" : row["ExamSubmisionMax"]) +
   Convert.ToDecimal(row["ExamAttendenceMax"].ToString() == "" ? "0" : row["ExamAttendenceMax"].ToString() == "null" ? "0" : row["ExamAttendenceMax"].ToString().ToUpper() == "NA" ? "0" : row["ExamAttendenceMax"]) +
   Convert.ToDecimal(row["ExamPracticalMax"].ToString() == "" ? "0" : row["ExamPracticalMax"].ToString() == "null" ? "0" : row["ExamPracticalMax"].ToString().ToUpper() == "NA" ? "0" : row["ExamPracticalMax"]) +
   Convert.ToDecimal(row["ExamWrittenMax"].ToString() == "" ? "0" : row["ExamWrittenMax"].ToString() == "null" ? "0" : row["ExamWrittenMax"].ToString().ToUpper() == "NA" ? "0" : row["ExamWrittenMax"]) +
   Convert.ToDecimal(row["ExamOralMax"].ToString() == "" ? "0" : row["ExamOralMax"].ToString() == "null" ? "0" : row["ExamOralMax"].ToString().ToUpper() == "NA" ? "0" : row["ExamOralMax"]));

                    grd = Getgradeandpoints(Marks, MaxMarks, 0);
                    bussiness.Marks = Marks.ToString();
                    bussiness.grades = grd;
                    ilist.Add(bussiness);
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
    public static void ViewFile(string BatchId, string standard, string semester, string division, string subjectcode)
    {
        try
        {
            string subject = "";
            OperationClass operation = new OperationClass();
            DataTable dtadmission = (DataTable)HttpContext.Current.Session["dt"];
            // operation.createhtml(dtadmission, "AdmissionReceiptRegister", "Admission Receipt Register");
            string address = operation.ExecuteScalar4Command(
            string.Format(@"select address from tblcompanymaster where Isselected=1"));
            HttpContext.Current.Session["FileName"] = operation.createhtmlgreensheetpreprimary(dtadmission, "KinderGardenGreensheet", "GREENSHEET(SUBJECT WISE)", semester, BatchId, address, standard, division, subjectcode);
        }
        catch (Exception)
        {
            throw;
        }

    }

    [WebMethod]
    public static void DownloadFile(string BatchId, string semester, string standard, string division, string subject)
    {
        try
        {
            OperationClass operation = new OperationClass();
            DataTable dtadmission = (DataTable)HttpContext.Current.Session["dt"];
            string address = operation.ExecuteScalar4Command(string.Format(@"select address from tblcompanymaster where Isselected=1"));
            //HttpContext.Current.Session["FileName"] = operation.createhtmlgreensheetdegree(dtadmission, "Greensheet_" +semester, "MARK-SHEET", semester, BatchId, address);
            HttpContext.Current.Session["FileName"] = operation.createhtmlgreensheetpreprimary(dtadmission, "PrePrimaryGreensheet" + semester, "MARK-SHEET", semester, BatchId, address, standard, division, subject);
        }
        catch (Exception ex)
        {
            throw;
        }
    }

    public static string Getgradeandpoints(decimal total, decimal outofmarks, decimal percent)
    {
        OperationClass operation = new OperationClass();
        string Grade = "", grd = ""; decimal GP = 0;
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
                                //GP = Convert.ToDecimal(rgrade["gradepoint"]);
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
                            //GP = Convert.ToDecimal(rgrade["gradepoint"]);
                            isgrade = true;
                            break;
                        }
                        else
                        {
                            Grade = "F";
                        }
                    }

                    if (isgrade)
                        break;
                }
            }
            else
                Grade = "";
        }
        catch (Exception ex)
        {
            return null;
        }
        return Grade;
    }

    [WebMethod]
    public static List<string> GetBatchCodeOnKeyEnter(string BatchCode)
    {
        List<string> ilist = new List<string>();
        OperationClass opration = new OperationClass();
        try
        {
            string selectstatment = string.Format(@"select BatchId,batchCode from tblbatchcodemaster where ltrim(rtrim(batchcode)) like '{1}%' and acadmic_year={0} and ltrim(rtrim(batchcode)) not like 'seco%' and ltrim(rtrim(batchcode)) not like 'pri%'", Convert.ToInt32(HttpContext.Current.Session["Year"]), BatchCode.Trim());
            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                    ilist.Add(Convert.ToString(rows["batchCode"]));

            }

        }
        catch (Exception ec)
        {
            return null;
        }
        return ilist;
    }
}