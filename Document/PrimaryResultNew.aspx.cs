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
using System.Text;
using System.Globalization;
using System.IO;

public partial class Document_PrimaryResultNew : System.Web.UI.Page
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
            string Access = myCookie["Access"].ToString();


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
            HttpContext.Current.Session["Access"] = Access;
        }
    }

    [WebMethod]
    public static List<BusinessEntities> GetResultDetailsJunior(string BatchId, string studentCode, string standard, string division, string semester, string batchcode, Int32 stand)
    {
        OperationClass opration = new OperationClass();
        DataTable dtmain = new DataTable(); string CalculatMarks = "0", TotalMarks = "", asem = "", bsem = "", StudMarks1 = "0", StudMarks2 = "0";
        asem = semester == "1" ? "1,3" : semester == "2" ? "2,4" : semester;
        bsem = semester == "1" ? "3" : semester == "2" ? "4" : semester;
        DataTable dtgreensheet = new DataTable();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        string sql = "", sqlsem = "", condition = "", condition1 = "";
        try
        {
            if (studentCode != "" && studentCode != "YYY")
            {
                condition = " and student_code=" + studentCode;
                condition1 += " and b.StudentCode='" + studentCode + "'";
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
            //if (semester != "")
            //    condition += " and a.semester=" + semester;

            string semt = semester == "1" ? "3" : semester == "2" ? "4" : semester;

            if (semester == "1" || semester == "2")
            {
                sqlsem = opration.ExecuteScalar4Command(string.Format(@"select distinct a.subjectcode from tblstudentMarksDetails a,tblcoursemaster b
where a.Acadmic_year=b.acadmic_year and a.subjectcode=b.subjectCode and class_name='{0}' and Division='{1}'
and a.Semester={2} and a.Semester=b.Semester and a.acadmic_year={3}", standard, division, semt, Convert.ToInt32(HttpContext.Current.Session["year"])));
                if (sqlsem == "" || sqlsem == "null" || sqlsem == null)
                    return null;
            }

            sql = string.Format(@"select distinct Student_Code,a.class_name Batch_for,upper(c.SurName+' '+c.Name+' '+c.Father_Name) Name,ltrim(rtrim(UPPER(FATHER_NAME))) FATHER_NAME,
Batch_Code Batch,a.subjectcode,Title,acadmicyear,upper(e.address) address,gr_number,upper(CompanyName) CompanyName ,Roman_Keyword Std,b.Division,Res_Address,Self_Moblie_Number,Mother_Name,Mother_Tounge,Father_Occupation,
Mother_Occupation,Height,Weight,Email_Address,convert(varchar(12),Birth_date,103) Birth_date,b.roll_number RN
from tblcoursemaster a,tblstudentMarksDetails b,tblstudentmaster c,tblclassmaster d,tblcompanymaster e  
where b.Semester=3 and b.Class_Id=d.Class_Name and b.Division=d.division and a.Acadmic_year=d.Acadmic_year and b.Acadmic_year={1} {4} and
b.StudentCode=c.Student_Code and a.subjectCode=b.subjectcode and a.Acadmic_year=e.CompanyCode and a.acadmic_year=b.Acadmic_year and a.Semester=b.Semester and a.Exam=b.Exam and a.class_name=b.Class_Id and a.class_name=d.Class_Name
union 
select distinct Student_Code,a.Class_Id Batch_for,upper(b.SurName+' '+b.Name+' '+b.Father_Name) Name,ltrim(rtrim(UPPER(FATHER_NAME))) FATHER_NAME,Batch_Code Batch,
a.subjectcode,Title,acadmicyear,upper(e.address) address,gr_number,upper(CompanyName) CompanyName ,Roman_Keyword Std,a.Division,Res_Address,Self_Moblie_Number,Mother_Name,Mother_Tounge,Father_Occupation,
Mother_Occupation,Height,Weight,Email_Address,convert(varchar(12),Birth_date,103) Birth_date,a.roll_number RN
from tblstudentMarksDetails a,tblcoursemaster c,tblstudentmaster b,tblclassmaster d,tblcompanymaster e 
where a.Class_Id=d.Class_Name and c.class_name=d.Class_Name and a.Class_Id=c.class_name and a.Division=d.division and a.Acadmic_year=d.Acadmic_year and a.Acadmic_year=e.CompanyCode 
and a.Acadmic_year=c.acadmic_year and a.StudentCode=b.Student_Code  and a.Semester=c.Semester and a.subjectcode=c.subjectCode and a.Exam=c.Exam and a.subjectCode=c.subjectcode and a.Semester=1 
{3} and a.Acadmic_year={1} 
group by Student_Code,a.Class_Id,a.Exam,SurName,Name,Father_Name,Batch_Code,a.subjectcode,Title,acadmicyear,address,gr_number,CompanyName,Roman_Keyword,a.Division,Res_Address,
Self_Moblie_Number,Mother_Name,Mother_Tounge,Father_Occupation,Mother_Occupation,Height,Weight,Email_Address,Birth_date,MaxMarks,a.Roll_Number
order by RN ,Student_Code,a.subjectcode", standard, Convert.ToInt32(HttpContext.Current.Session["Year"]), division, condition, condition1);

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

                    new DataColumn("DDOMaxSem2"),  new DataColumn("DDOMaxSem1"),
                    new DataColumn("OWMaxSem2"),   new DataColumn("OWMaxSem1"),//24
                    new DataColumn("PEMaxSem2"),   new DataColumn("PEMaxSem1"),
                    new DataColumn("ACMaxSem2"),   new DataColumn("ACMaxSem1"),//28
                    new DataColumn("PROMaxSem2"),  new DataColumn("PROMaxSem1"),
                    new DataColumn("TOBMaxSem2"),  new DataColumn("TOBMaxSem1"),//32
                    new DataColumn("HCWMaxSem2"),  new DataColumn("HCWMaxSem1"),
                    new DataColumn("OTHMaxSem2"),  new DataColumn("OTHMaxSem1"),//36
                    new DataColumn("THEMaxSem2"),  new DataColumn("THEMaxSem1"),
                    new DataColumn("OPMaxSem2"),   new DataColumn("OPMaxSem1"),    //40       
                    new DataColumn("PraMaxSem2"),   new DataColumn("PraMaxSem1"),//42

                    new DataColumn("DDOSem1"),          new DataColumn("OWSem1"),//44
                    new DataColumn("PESem1"),           new DataColumn("ACSem1"),
                    new DataColumn("PROSem1"),          new DataColumn("TOBSem1"),//48
                    new DataColumn("HCWSem1"),          new DataColumn("OTHSem1"),
                    new DataColumn("THESem1"),          new DataColumn("OPSem1"),   //52
                    new DataColumn("PRASem1"),//53

                    new DataColumn("DDOSem2"),          new DataColumn("OWSem2"),//55
                    new DataColumn("PESem2"),           new DataColumn("ACSem2"),//57
                    new DataColumn("PROSem2"),          new DataColumn("TOBSem2"),//59
                    new DataColumn("HCWSem2"),          new DataColumn("OTHSem2"),//61
                    new DataColumn("THESem2"),          new DataColumn("OPSem2"),   //63
                    new DataColumn("PRASem2"),
                     
                     new DataColumn("RN"),
                });
                DataView dvfilter = new DataView(dtgreensheet);
                DataTable dt = dvfilter.ToTable(true, "student_code", "subjectcode");
                foreach (DataRow rows in dt.Rows)
                {
                    string sqlminmax = string.Format(@"select distinct convert(int,exam) exam from tblcoursemaster where 
semester=1 and batchCode='{1}'  and subjectCode='{2}' and class_name=ltrim(rtrim('{3}')) order by convert(int,exam) asc", semester, Convert.ToString(dtgreensheet.Rows[0]["Batch"]), Convert.ToString(rows["subjectcode"]), Convert.ToString(dtgreensheet.Rows[0]["batch_for"]));
                    DataTable dtMinMax = opration.GetTable4Command(sqlminmax);

                    DataView dvstudentwise = new DataView(dtgreensheet, "Student_Code=" + Convert.ToString(rows["Student_Code"]) + " and subjectcode='" + Convert.ToString(rows["subjectcode"]) + "'", "", DataViewRowState.OriginalRows);
                    DataRow row = dtmain.NewRow();

                    foreach (DataRow rr in dvstudentwise.ToTable().Rows)
                    {
                        #region 0-20 && 65
                        row[0] = rr["Batch_for"];
                        row[1] = rr["Name"]; row[2] = rr["acadmicyear"];
                        row[3] = rr["std"]; row[4] = rr["division"];
                        row[5] = rr["Student_Code"]; row[6] = rr["gr_number"];
                        row[7] = rr["Father_Name"]; row[8] = rr["father_occupation"];
                        row[9] = rr["Mother_Name"]; row[10] = rr["Mother_Occupation"];
                        row[11] = rr["Mother_Tounge"]; row[12] = rr["Birth_date"];
                        row[13] = rr["Self_Moblie_Number"]; row[14] = rr["Res_Address"];
                        row[15] = rr["Email_Address"]; row[16] = rr["Height"];
                        row[17] = rr["Weight"]; row[18] = 0;
                        row[19] = rr["subjectcode"]; row[20] = rr["title"];
                        row[65] = rr["RN"];
                        row[21] = 0; row[22] = 0; row[23] = 0; row[24] = 0; row[25] = 0; row[26] = 0; row[27] = 0; row[28] = 0; row[29] = 0; row[30] = 0;
                        row[31] = 0; row[32] = 0; row[33] = 0; row[34] = 0; row[35] = 0; row[36] = 0; row[37] = 0; row[38] = 0; row[39] = 0; row[40] = 0;
                        row[41] = 0; row[42] = 0;
                        #endregion

                        #region dtMinMax
                        if (dtMinMax != null && dtMinMax.Rows.Count > 0)
                        {
                            foreach (DataRow rowsa in dtMinMax.Rows)
                            {
                                #region TotalMks
                                string sqlminmax1 = opration.ExecuteScalar4Command(string.Format(@"select
(select convert(int,replace(MaxMarks,'NA','')) from tblcoursemaster a where class_name='{2}' and a.acadmic_year={0} and Exam='{3}' and subjectCode={1} and Semester=1)
+
(select convert(int,replace(MaxMarks,'NA','')) from tblcoursemaster a where class_name='{2}' and a.acadmic_year={0} and Exam='{3}' and subjectCode={1} and Semester=3)",
                                Convert.ToInt32(HttpContext.Current.Session["year"]), Convert.ToString(rows["subjectcode"]), Convert.ToString(rr["batch_for"]), rowsa["Exam"]));

                                string sqlminmax2 = opration.ExecuteScalar4Command(string.Format(@"select
(select convert(int,replace(MaxMarks,'NA','')) from tblcoursemaster a where class_name='{2}' and a.acadmic_year={0} and Exam='{3}' and subjectCode={1} and Semester=2)
+
(select convert(int,replace(MaxMarks,'NA','')) from tblcoursemaster a where class_name='{2}' and a.acadmic_year={0} and Exam='{3}' and subjectCode={1} and Semester=4)",
                                Convert.ToInt32(HttpContext.Current.Session["year"]), Convert.ToString(rows["subjectcode"]), Convert.ToString(rr["batch_for"]), rowsa["Exam"]));
                                #endregion
                                #region Student Mks
                                StudMarks1 = opration.ExecuteScalar4Command(string.Format(@"select
(select isnull(sum( convert(int,replace(Marks ,'NA',' '))),0) from tblstudentMarksDetails where class_id=ltrim(rtrim('{0}')) and division='{1}' and semester=1 and StudentCode={2} 
and subjectcode={3}  and Acadmic_year={4} and Exam={5})
+
(select isnull(sum( convert(int,replace(Marks ,'NA',' '))),0) from tblstudentMarksDetails where class_id=ltrim(rtrim('{0}')) and division='{1}' and semester=3 and StudentCode={2} 
and subjectcode={3}  and Acadmic_year={4} and Exam={5})",
                                                            Convert.ToString(rr["batch_for"]), Convert.ToString(rr["division"]), Convert.ToString(rr["Student_Code"]), Convert.ToInt32(rr["subjectcode"]), Convert.ToInt32(HttpContext.Current.Session["year"]), Convert.ToInt32(rowsa["Exam"])));

                                StudMarks2 = opration.ExecuteScalar4Command(string.Format(@"select
(select isnull(sum( convert(int,replace(Marks ,'NA',' '))),0) from tblstudentMarksDetails where class_id=ltrim(rtrim('{0}')) and division='{1}' and semester=2 and StudentCode={2} 
and subjectcode={3}  and Acadmic_year={4} and Exam={5})
+
(select isnull(sum( convert(int,replace(Marks ,'NA',' '))),0) from tblstudentMarksDetails where class_id=ltrim(rtrim('{0}')) and division='{1}' and semester=4 and StudentCode={2} 
and subjectcode={3}  and Acadmic_year={4} and Exam={5})",
                                                            Convert.ToString(rr["batch_for"]), Convert.ToString(rr["division"]), Convert.ToString(rr["Student_Code"]), Convert.ToInt32(rr["subjectcode"]), Convert.ToInt32(HttpContext.Current.Session["year"]), Convert.ToInt32(rowsa["Exam"])));

                                #endregion
                                switch (Convert.ToString(rowsa["Exam"]))
                                {
                                    case "8":
                                        row[21] = sqlminmax2 == "" ? "0" : sqlminmax2; row[22] = sqlminmax1 == "" ? "0" : sqlminmax1;
                                        //1
                                        if (Convert.ToString(StudMarks1) != "" && Convert.ToString(StudMarks1) != "null" && Convert.ToString(StudMarks1).ToUpper() != "A" && Convert.ToString(StudMarks1).ToLower() != "na")
                                            row[43] = StudMarks1;
                                        else
                                            row[43] = "0";
                                        //2
                                        if (Convert.ToString(StudMarks2) != "" && Convert.ToString(StudMarks2) != "null" && Convert.ToString(StudMarks2).ToUpper() != "A" && Convert.ToString(StudMarks2).ToLower() != "na")
                                            row[54] = StudMarks2;
                                        else
                                            row[54] = "0";
                                        break;
                                    case "9":
                                        row[23] = sqlminmax2 == "" ? "0" : sqlminmax2; row[24] = sqlminmax1 == "" ? "0" : sqlminmax1;
                                        //1
                                        if (Convert.ToString(StudMarks1) != "" && Convert.ToString(StudMarks1) != "null" && Convert.ToString(StudMarks1).ToUpper() != "A" && Convert.ToString(StudMarks1).ToLower() != "na")
                                            row[44] = StudMarks1;
                                        else
                                            row[44] = "0";
                                        //2
                                        if (Convert.ToString(StudMarks2) != "" && Convert.ToString(StudMarks2) != "null" && Convert.ToString(StudMarks2).ToUpper() != "A" && Convert.ToString(StudMarks2).ToLower() != "na")
                                            row[55] = StudMarks2;
                                        else
                                            row[55] = "0";
                                        break;
                                    case "10":
                                        row[25] = sqlminmax2 == "" ? "0" : sqlminmax2; row[26] = sqlminmax1 == "" ? "0" : sqlminmax1;
                                        //1
                                        if (Convert.ToString(StudMarks1) != "" && Convert.ToString(StudMarks1) != "null" && Convert.ToString(StudMarks1).ToUpper() != "A" && Convert.ToString(StudMarks1).ToLower() != "na")
                                            row[45] = StudMarks1;
                                        else
                                            row[45] = "0";
                                        //2
                                        if (Convert.ToString(StudMarks2) != "" && Convert.ToString(StudMarks2) != "null" && Convert.ToString(StudMarks2).ToUpper() != "A" && Convert.ToString(StudMarks2).ToLower() != "na")
                                            row[56] = StudMarks2;
                                        else
                                            row[56] = "0";
                                        break;
                                    case "11":
                                        row[27] = sqlminmax2 == "" ? "0" : sqlminmax2; row[28] = sqlminmax1 == "" ? "0" : sqlminmax1;
                                        //1
                                        if (Convert.ToString(StudMarks1) != "" && Convert.ToString(StudMarks1) != "null" && Convert.ToString(StudMarks1).ToUpper() != "A" && Convert.ToString(StudMarks1).ToLower() != "na")
                                            row[46] = StudMarks1;
                                        else
                                            row[46] = "0";
                                        //2
                                        if (Convert.ToString(StudMarks2) != "" && Convert.ToString(StudMarks2) != "null" && Convert.ToString(StudMarks2).ToUpper() != "A" && Convert.ToString(StudMarks2).ToLower() != "na")
                                            row[57] = StudMarks2;
                                        else
                                            row[57] = "0";
                                        break;
                                    case "12":
                                        row[29] = sqlminmax2 == "" ? "0" : sqlminmax2; row[30] = sqlminmax1 == "" ? "0" : sqlminmax1;
                                        if (Convert.ToString(StudMarks1) != "" && Convert.ToString(StudMarks1) != "null" && Convert.ToString(StudMarks1).ToUpper() != "A" && Convert.ToString(StudMarks1).ToLower() != "na")
                                            row[47] = StudMarks1;
                                        else
                                            row[47] = "0";
                                        //2
                                        if (Convert.ToString(StudMarks2) != "" && Convert.ToString(StudMarks2) != "null" && Convert.ToString(StudMarks2).ToUpper() != "A" && Convert.ToString(StudMarks2).ToLower() != "na")
                                            row[58] = StudMarks2;
                                        else
                                            row[58] = "0";
                                        break;
                                    case "13":
                                        row[31] = sqlminmax2 == "" ? "0" : sqlminmax2; row[32] = sqlminmax1 == "" ? "0" : sqlminmax1;
                                        //1
                                        if (Convert.ToString(StudMarks1) != "" && Convert.ToString(StudMarks1) != "null" && Convert.ToString(StudMarks1).ToUpper() != "A" && Convert.ToString(StudMarks1).ToLower() != "na")
                                            row[48] = StudMarks1;
                                        else
                                            row[48] = "0";
                                        //2
                                        if (Convert.ToString(StudMarks2) != "" && Convert.ToString(StudMarks2) != "null" && Convert.ToString(StudMarks2).ToUpper() != "A" && Convert.ToString(StudMarks2).ToLower() != "na")
                                            row[59] = StudMarks2;
                                        else
                                            row[59] = "0";
                                        break;
                                    case "14":
                                        row[33] = sqlminmax2 == "" ? "0" : sqlminmax2; row[34] = sqlminmax1 == "" ? "0" : sqlminmax1;
                                        //1
                                        if (Convert.ToString(StudMarks1) != "" && Convert.ToString(StudMarks1) != "null" && Convert.ToString(StudMarks1).ToUpper() != "A" && Convert.ToString(StudMarks1).ToLower() != "na")
                                            row[49] = StudMarks1;
                                        else
                                            row[49] = "0";
                                        //2
                                        if (Convert.ToString(StudMarks2) != "" && Convert.ToString(StudMarks2) != "null" && Convert.ToString(StudMarks2).ToUpper() != "A" && Convert.ToString(StudMarks2).ToLower() != "na")
                                            row[60] = StudMarks2;
                                        else
                                            row[60] = "0";
                                        break;
                                    case "15":
                                        row[35] = sqlminmax2 == "" ? "0" : sqlminmax2; row[36] = sqlminmax1 == "" ? "0" : sqlminmax1;
                                        //1
                                        if (Convert.ToString(StudMarks1) != "" && Convert.ToString(StudMarks1) != "null" && Convert.ToString(StudMarks1).ToUpper() != "A" && Convert.ToString(StudMarks1).ToLower() != "na")
                                            row[50] = StudMarks1;
                                        else
                                            row[50] = "0";
                                        //2
                                        if (Convert.ToString(StudMarks2) != "" && Convert.ToString(StudMarks2) != "null" && Convert.ToString(StudMarks2).ToUpper() != "A" && Convert.ToString(StudMarks2).ToLower() != "na")
                                            row[61] = StudMarks2;
                                        else
                                            row[61] = "0";
                                        break;
                                    case "16":
                                        row[37] = sqlminmax2 == "" ? "0" : sqlminmax2; row[38] = sqlminmax1 == "" ? "0" : sqlminmax1;
                                        //1
                                        if (Convert.ToString(StudMarks1) != "" && Convert.ToString(StudMarks1) != "null" && Convert.ToString(StudMarks1).ToUpper() != "A" && Convert.ToString(StudMarks1).ToLower() != "na")
                                            row[51] = StudMarks1;
                                        else
                                            row[51] = "0";
                                        //2
                                        if (Convert.ToString(StudMarks2) != "" && Convert.ToString(StudMarks2) != "null" && Convert.ToString(StudMarks2).ToUpper() != "A" && Convert.ToString(StudMarks2).ToLower() != "na")
                                            row[62] = StudMarks2;
                                        else
                                            row[62] = "0";
                                        break;
                                    case "17":
                                        row[39] = sqlminmax2 == "" ? "0" : sqlminmax2; row[40] = sqlminmax1 == "" ? "0" : sqlminmax1;
                                        //1
                                        if (Convert.ToString(StudMarks1) != "" && Convert.ToString(StudMarks1) != "null" && Convert.ToString(StudMarks1).ToUpper() != "A" && Convert.ToString(StudMarks1).ToLower() != "na")
                                            row[52] = StudMarks1;
                                        else
                                            row[52] = "0";
                                        //2
                                        if (Convert.ToString(StudMarks2) != "" && Convert.ToString(StudMarks2) != "null" && Convert.ToString(StudMarks2).ToUpper() != "A" && Convert.ToString(StudMarks2).ToLower() != "na")
                                            row[63] = StudMarks2;
                                        else
                                            row[63] = "0";
                                        break;
                                    case "18":
                                        row[41] = sqlminmax2 == "" ? "0" : sqlminmax2; row[42] = sqlminmax1 == "" ? "0" : sqlminmax1;
                                        //1
                                        if (Convert.ToString(StudMarks1) != "" && Convert.ToString(StudMarks1) != "null" && Convert.ToString(StudMarks1).ToUpper() != "A" && Convert.ToString(StudMarks1).ToLower() != "na")
                                            row[53] = StudMarks1;
                                        else
                                            row[53] = "0";
                                        //2
                                        if (Convert.ToString(StudMarks2) != "" && Convert.ToString(StudMarks2) != "null" && Convert.ToString(StudMarks2).ToUpper() != "A" && Convert.ToString(StudMarks2).ToLower() != "na")
                                            row[64] = StudMarks2;
                                        else
                                            row[64] = "0";
                                        break;
                                }
                            }
                        }
                        #endregion
                    }
                    dtmain.Rows.Add(row);
                }
                #region BusinessEntities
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
                    bussiness.DDO = Convert.ToString(row["DDOSem1"]);
                    bussiness.OW = Convert.ToString(row["OWSem1"]);
                    bussiness.PE = Convert.ToString(row["PESem1"]);
                    bussiness.AC = Convert.ToString(row["ACSem1"]);
                    bussiness.PRO = Convert.ToString(row["PROSem1"]);
                    bussiness.TOB = Convert.ToString(row["TOBSem1"]);
                    bussiness.HCW = Convert.ToString(row["HCWSem1"]);
                    bussiness.OTH = Convert.ToString(row["OTHSem1"]);
                    bussiness.THE = Convert.ToString(row["THESem2"]);
                    bussiness.ORAL = Convert.ToString(row["OPSem1"]);
                    bussiness.PRA = Convert.ToString(row["PRASem1"]);

                    Decimal Marks = 0, MaxMarks = 0;
                    Marks = Convert.ToDecimal(
                        Convert.ToDecimal(row["DDOSem1"].ToString() == "-" ? "0" : row["DDOSem1"].ToString() == "" ? "0" : row["DDOSem1"].ToString() == "null" ? "0" : row["DDOSem1"].ToString().ToUpper() == "NA" ? "0" : row["DDOSem1"]) +
Convert.ToDecimal(row["OWSem1"].ToString() == "-" ? "0" : row["OWSem1"].ToString() == "" ? "0" : row["OWSem1"].ToString() == "null" ? "0" : row["OWSem1"].ToString().ToUpper() == "NA" ? "0" : row["OWSem1"]) +
Convert.ToDecimal(row["PESem1"].ToString() == "-" ? "0" : row["PESem1"].ToString() == "" ? "0" : row["PESem1"].ToString() == "null" ? "0" : row["PESem1"].ToString().ToUpper() == "NA" ? "0" : row["PESem1"]) +
Convert.ToDecimal(row["ACSem1"].ToString() == "-" ? "0" : row["ACSem1"].ToString() == "" ? "0" : row["ACSem1"].ToString() == "null" ? "0" : row["ACSem1"].ToString().ToUpper() == "NA" ? "0" : row["ACSem1"]) +
Convert.ToDecimal(row["PROSem1"].ToString() == "-" ? "0" : row["PROSem1"].ToString() == "" ? "0" : row["PROSem1"].ToString() == "null" ? "0" : row["PROSem1"].ToString().ToUpper() == "NA" ? "0" : row["PROSem1"]) +
Convert.ToDecimal(row["TOBSem1"].ToString() == "-" ? "0" : row["TOBSem1"].ToString() == "" ? "0" : row["TOBSem1"].ToString() == "null" ? "0" : row["TOBSem1"].ToString().ToUpper() == "NA" ? "0" : row["TOBSem1"]) +
Convert.ToDecimal(row["HCWSem1"].ToString() == "-" ? "0" : row["HCWSem1"].ToString() == "" ? "0" : row["HCWSem1"].ToString() == "null" ? "0" : row["HCWSem1"].ToString().ToUpper() == "NA" ? "0" : row["HCWSem1"]) +
Convert.ToDecimal(row["OTHSem1"].ToString() == "-" ? "0" : row["OTHSem1"].ToString() == "" ? "0" : row["OTHSem1"].ToString() == "null" ? "0" : row["OTHSem1"].ToString().ToUpper() == "NA" ? "0" : row["OTHSem1"]) +
Convert.ToDecimal(row["THESem2"].ToString() == "-" ? "0" : row["THESem2"].ToString() == "" ? "0" : row["THESem2"].ToString() == "null" ? "0" : row["THESem2"].ToString().ToUpper() == "NA" ? "0" : row["THESem2"]) +
Convert.ToDecimal(row["OPSem1"].ToString() == "-" ? "0" : row["OPSem1"].ToString() == "" ? "0" : row["OPSem1"].ToString() == "null" ? "0" : row["OPSem1"].ToString().ToUpper() == "NA" ? "0" : row["OPSem1"]) +
Convert.ToDecimal(row["PRASem1"].ToString() == "-" ? "0" : row["PRASem1"].ToString() == "" ? "0" : row["PRASem1"].ToString() == "null" ? "0" : row["PRASem1"].ToString().ToUpper() == "NA" ? "0" : row["PRASem1"])
);
                    MaxMarks = Convert.ToDecimal(
   Convert.ToDecimal(row["DDOMaxSem1"].ToString() == "" ? "0" : row["DDOMaxSem1"].ToString() == "null" ? "0" : row["DDOMaxSem1"].ToString().ToUpper() == "NA" ? "0" : row["DDOMaxSem1"]) +
   Convert.ToDecimal(row["OWMaxSem1"].ToString() == "" ? "0" : row["OWMaxSem1"].ToString() == "null" ? "0" : row["OWMaxSem1"].ToString().ToUpper() == "NA" ? "0" : row["OWMaxSem1"]) +
   Convert.ToDecimal(row["PEMaxSem1"].ToString() == "" ? "0" : row["PEMaxSem1"].ToString() == "null" ? "0" : row["PEMaxSem1"].ToString().ToUpper() == "NA" ? "0" : row["PEMaxSem1"]) +
   Convert.ToDecimal(row["ACMaxSem1"].ToString() == "" ? "0" : row["ACMaxSem1"].ToString() == "null" ? "0" : row["ACMaxSem1"].ToString().ToUpper() == "NA" ? "0" : row["ACMaxSem1"]) +
   Convert.ToDecimal(row["PROMaxSem1"].ToString() == "" ? "0" : row["PROMaxSem1"].ToString() == "null" ? "0" : row["PROMaxSem1"].ToString().ToUpper() == "NA" ? "0" : row["PROMaxSem1"]) +
   Convert.ToDecimal(row["TOBMaxSem1"].ToString() == "" ? "0" : row["TOBMaxSem1"].ToString() == "null" ? "0" : row["TOBMaxSem1"].ToString().ToUpper() == "NA" ? "0" : row["TOBMaxSem1"]) +
   Convert.ToDecimal(row["HCWMaxSem1"].ToString() == "" ? "0" : row["HCWMaxSem1"].ToString() == "null" ? "0" : row["HCWMaxSem1"].ToString().ToUpper() == "NA" ? "0" : row["HCWMaxSem1"]) +
   Convert.ToDecimal(row["OTHMaxSem1"].ToString() == "" ? "0" : row["OTHMaxSem1"].ToString() == "null" ? "0" : row["OTHMaxSem1"].ToString().ToUpper() == "NA" ? "0" : row["OTHMaxSem1"]) +
   Convert.ToDecimal(row["THEMaxSem1"].ToString() == "" ? "0" : row["THEMaxSem1"].ToString() == "null" ? "0" : row["THEMaxSem1"].ToString().ToUpper() == "NA" ? "0" : row["THEMaxSem1"]) +
   Convert.ToDecimal(row["OPMaxSem1"].ToString() == "" ? "0" : row["OPMaxSem1"].ToString() == "null" ? "0" : row["OPMaxSem1"].ToString().ToUpper() == "NA" ? "0" : row["OPMaxSem1"]) +
    Convert.ToDecimal(row["PraMaxSem1"].ToString() == "" ? "0" : row["PraMaxSem1"].ToString() == "null" ? "0" : row["PraMaxSem1"].ToString().ToUpper() == "NA" ? "0" : row["PraMaxSem1"])
   );
                    bussiness.Marks = Marks.ToString();
                    bussiness.grades = Getgradeandpoints(Marks, MaxMarks, 0); ;
                    ilist.Add(bussiness);
                }
                #endregion
                CreateHTMLFile(dtmain, semester, BatchId, Convert.ToString(dtgreensheet.Rows[0]["Address"]), Convert.ToString(dtgreensheet.Rows[0]["CompanyName"]), standard, division, "FinalPrimaryResult", batchcode, stand);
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

    public static string CreateHTMLFile(DataTable dt, string semester, string batchid, string Address, string SchoolName, string standard, string division, string FileName, string batchcode, Int32 stand)
    {
        Int32 i = 0;
        OperationClass operation = new OperationClass();
        try
        {
            string dataLogo = "";
            string path = HttpContext.Current.Server.MapPath("../Images/Picture3.png");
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
            string nextstd = string.Format(@"select distinct roman_keyword from  tblclassmaster
            where acadmic_year={0} and batchCode='{1}' and class_name=ltrim(rtrim('{2}'))",
            Convert.ToInt32(HttpContext.Current.Session["Year"]), batchid, Convert.ToString(dt.Rows[0]["batch_for"]));
            string clas_roman = operation.ExecuteScalar4Command(nextstd);
            string schoolName = string.Format(@"select companyname from tblcompanymaster where isselected=1");
            string name = operation.ExecuteScalar4Command(schoolName);
            string schoolAddress = string.Format(@"select address from tblcompanymaster where isselected=1");
            string address = operation.ExecuteScalar4Command(schoolAddress);
            StringBuilder sb = new StringBuilder();
            DataTable dtGetWorkingDay = new DataTable();

            DataView dvV = new DataView(dt);
            DataTable dtfiler = dvV.ToTable(true, "student_code", "name", "GRNumber");

            Int32 GrandODOI = 0, GrandOOWI = 0, GrandOPEI = 0, GrandOACTI = 0, GrandOPROI = 0, GrandOTOBI = 0, GrandOHCWI = 0, GrandOOTHI = 0, GrandOTHEI = 0, GrandOOPI = 0, GrandOPRAI = 0, GrandOTotalI = 0;
            Int32 GrandODOII = 0, GrandOOWII = 0, GrandOPEII = 0, GrandOACTII = 0, GrandOPROII = 0, GrandOTOBII = 0, GrandOHCWII = 0, GrandOOTHII = 0, GrandOTHEII = 0, GrandOOPII = 0, GrandOPRAII = 0, GrandOTotalII = 0;

            Int32 GrandSDOI = 0, GrandSOWI = 0, GrandSPEI = 0, GrandSACTI = 0, GrandSPROI = 0, GrandSTOBI = 0, GrandSHCWI = 0, GrandSOTHI = 0, GrandSTHEI = 0, GrandSOPI = 0, GrandSPRAI = 0, GrandSTotalI = 0;
            Int32 GrandSDOII = 0, GrandSOWII = 0, GrandSPEII = 0, GrandSACTII = 0, GrandSPROII = 0, GrandSTOBII = 0, GrandSHCWII = 0, GrandSOTHII = 0, GrandSTHEII = 0, GrandSOPII = 0, GrandSPRAII = 0, GrandSTotalII = 0;

            for (int y = 0; y < dtfiler.Rows.Count; y++)
            {
                 GrandODOI = 0; GrandOOWI = 0; GrandOPEI = 0; GrandOACTI = 0; GrandOPROI = 0; GrandOTOBI = 0; GrandOHCWI = 0; GrandOOTHI = 0; GrandOTHEI = 0; GrandOOPI = 0; GrandOPRAI = 0; GrandOTotalI = 0;
                 GrandODOII = 0; GrandOOWII = 0; GrandOPEII = 0; GrandOACTII = 0; GrandOPROII = 0; GrandOTOBII = 0; GrandOHCWII = 0; GrandOOTHII = 0; GrandOTHEII = 0; GrandOOPII = 0; GrandOPRAII = 0; GrandOTotalII = 0;

                 GrandSDOI = 0; GrandSOWI = 0; GrandSPEI = 0; GrandSACTI = 0; GrandSPROI = 0; GrandSTOBI = 0; GrandSHCWI = 0; GrandSOTHI = 0; GrandSTHEI = 0; GrandSOPI = 0; GrandSPRAI = 0; GrandSTotalI = 0;
                 GrandSDOII = 0; GrandSOWII = 0; GrandSPEII = 0; GrandSACTII = 0; GrandSPROII = 0; GrandSTOBII = 0; GrandSHCWII = 0; GrandSOTHII = 0; GrandSTHEII = 0; GrandSOPII = 0; GrandSPRAII = 0; GrandSTotalII = 0;

                DataView dvdetails = new DataView(dt, "student_Code=" + Convert.ToString(dtfiler.Rows[y][0]), "", DataViewRowState.CurrentRows);
                DataTable dtnew = dvdetails.ToTable();
                sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
                sb.Append("<head>");
                sb.Append("<style type='text/css'>  .outertabletoptd  { text-align: center; border: solid 1px; border-color:#000000; border-left:0; } ");
                sb.Append(" .signborder { border:solid 1px; text-align: center; border-bottom:0; border-right:0;}");
                sb.Append(" .rightborder  { border-right:solid 1px; text-align: center; } ");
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
                sb.Append(" .leftborders  { border-style: solid;border-width: 1px;text-align: center; }");
                sb.Append(" .Verticals  { font-size:8px;transform: rotate(270deg);transform-origin: left top 1%;border-style: solid;border-width: 1px;text-align: center; }");
                sb.Append("div { border-top:solid 1px; border-bottom:solid 1px;  }");
                sb.Append("</style>");
                sb.Append("</head>");
                sb.Append("<div style='font-size:8.0pt; font-family:Calibri; border: solid 1px;'>");
                sb.Append("<table cellSpacing='0' cellPadding='0' style='font-size:30.0pt; font-family:Lucida Fax; width:100%;'>");
                sb.Append("<tr>");
                sb.Append("<td rowspan='3' style='text-align:left; width:15%;' >");
                sb.Append("<img style='width:160px;height:115px;' src=\"" + MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/Picture3.png")) + "\"/></td>");
                sb.Append("<td style='font-family:Lucida Fax; font-size:20pt; text-align:center;'><span>" + name + "<span style='display: inline-block;font-size:13px;'>" + address + "</span><span style='display: inline-block;font-weight:bold;font-size:14.5px;'>Continues Comprehensive Evaluation(Formative & Summative)</span></span></td>");
                sb.Append("<td rowspan='3' style='text-align:left; width:15%;' ></td>");
                sb.Append("</tr>");
                //sb.Append("<tr><td style='font-family:Lucida Fax; font-size:10pt; text-align:center;'  >" + address + "</td></tr>");
                //sb.Append("<tr><td style='font-family:Lucida Fax; font-size:12pt; text-align:center;' >&nbsp;</td></tr>");
                sb.Append("<br/>");
                sb.Append("</table>");

                #region 1st Div
                sb.Append("<div>");
                sb.Append("<table cellSpacing='0' cellPadding='2' style='font-size:11.0pt; font-family:Calibri; width:100%;'>");
                sb.Append("<tr>");
                sb.Append("<td style=' width:7%' class='rightborder' ><b>CODE</b></td>");
                sb.Append("<td style=' width:25%' class='rightborder'><b>STUDENT'S NAME</b></td>");
                sb.Append("<td style=' width:7%'  class='rightborder'><b>ROLL NO.</b></td>");
                sb.Append("<td style=' width:8%' class='rightborder'><b>STD & DIV</b></td>");
                sb.Append("<td style=' width:8%' class='rightborder' ><b>G.R. NO.</b></td>");
                //sb.Append("<td style=' width:5%' class='rightborder'><b>DIV.</b></td>");
                sb.Append("<td style=' width:13%' class='rightborder'><b>ACADEMIC YEAR</b></td>");
                sb.Append("<td style=' width:13%' class='rightborder'><b>SECTION</b></td>");
                sb.Append("<td style=' width:12%'><b>BIRTH DATE</b></td>");
                sb.Append("</tr>");

                sb.Append("<tr>");
                sb.Append("<td style=' width:7%' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["Student_Code"]).ToUpper() + "</td>");
                sb.Append("<td style=' width:25%' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["Name"]).ToUpper() + "</td>");
                sb.Append("<td style=' width:7%' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["RN"]).ToUpper() + "</td>");
                sb.Append("<td style=' width:8%' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["std"]).ToUpper() + "/" + Convert.ToString(dtnew.Rows[0]["Division"]).ToUpper() + "</td>");
                sb.Append("<td style=' width:8%' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["GRNumber"]).ToUpper() + "</td>");
                //sb.Append("<td style=' width:5%' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["Division"]).ToUpper() + "</td>");
                sb.Append("<td style=' width:13%' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["acadmicyear"]).ToUpper() + "</td>");
                sb.Append("<td style=' width:13%' class='righttopborder'>" + Convert.ToString(batchcode).ToUpper() + "</td>");
                sb.Append("<td style=' width:12%' class='topborder'>" + Convert.ToString(dtnew.Rows[0]["BirthDate"]) + "</td>");
                sb.Append("</tr>");
                sb.Append("</table>");
                sb.Append("</div>");
                #endregion
                sb.Append("<br/>");
                sb.Append("<div style='margin-top:10px;' >");
                sb.Append("<table cellSpacing='0'cellPadding='0' style='font-size:11px; font-family:Calibri; width:100%;display:block;'>");

                #region Main1
                sb.Append("<tr>");
                sb.Append("<td rowspan='4' colspan='2' style='width:9%' class='rightborder'><b>SUBJECT</b></td>");
                sb.Append("<td colspan='15' style='width:40%;' class='rightborder'>  <b>I Term</td>");
                sb.Append("<td rowspan='26' style='width:1%' class='rightborder'></td>");
                sb.Append("<td colspan='15' style='width:40%;TEXT-ALIGN:CENTER' class=''>  <b>II Term</td>");
                sb.Append("</tr>");

                sb.Append("<tr>");
                sb.Append("<td colspan='9' style='width:60%;' class='righttopborder'>  <b>Formative Evaluation (A)</b></td>");
                sb.Append("<td colspan='4' style='width:20%;' class='righttopborder'>  <b>Summative Evaluation (B)</b></td>");
                sb.Append("<td rowspan='3' style='width:3%;' class='righttopborder'>  <b>Total<br/>(A+B)</b></td>");
                sb.Append("<td rowspan='3' style='width:2%;' class='righttopborder'>  <b>Grade</b></td>");

                sb.Append("<td colspan='9' style='width:60%;' class='righttopborder'>  <b>Formative Evaluation (A)</b></td>");
                sb.Append("<td colspan='4' style='width:30%;' class='righttopborder'>  <b>Summative Evaluation (B)</b></td>");
                sb.Append("<td rowspan='3' style='width:3%;' class='righttopborder'>  <b>Total<br/>(A+B)</b></td>");
                sb.Append("<td rowspan='3' style='width:2%;' class='topborder'>  <b>Grade</b></td>");
                sb.Append("</tr>");

                sb.Append("<tr>");
                sb.Append("<td style='width:3%;' class='righttopborder'>  <b>DO</b></td>");
                sb.Append("<td style='width:3%;' class='righttopborder'>  <b>OW</b></td>");
                sb.Append("<td style='width:3%;' class='righttopborder'>  <b>P/E</b></td>");
                sb.Append("<td style='width:3%;' class='righttopborder'>  <b>ACT</b></td>");
                sb.Append("<td style='width:3%;' class='righttopborder'>  <b>PRO</b></td>");
                sb.Append("<td style='width:3%;' class='righttopborder'>  <b>TEST</b></td>");
                sb.Append("<td style='width:3%;' class='righttopborder'>  <b>HCW</b></td>");
                sb.Append("<td style='width:3%;' class='righttopborder'>  <b>OTHR</b></td>");
                sb.Append("<td rowspan='2' style='width:3%' class='righttopborder'>  <b>Total</b></td>");
                sb.Append("<td rowspan='2' style='width:3%' class='righttopborder'>  <b>O W</b></td>");
                sb.Append("<td rowspan='2' style='width:3%' class='righttopborder'>  <b>Prac</b></td>");
                sb.Append("<td rowspan='2' style='width:3%' class='righttopborder'>  <b>WRTN</b></td>");
                sb.Append("<td rowspan='2' style='width:3%' class='righttopborder'>  <b>Total</b></td>");

                sb.Append("<td style='width:3%;' class='righttopborder'>  <b>DO</b></td>");
                sb.Append("<td style='width:3%;' class='righttopborder'>  <b>OW</b></td>");
                sb.Append("<td style='width:3%;' class='righttopborder'>  <b>P/E</b></td>");
                sb.Append("<td style='width:3%;' class='righttopborder'>  <b>ACT</b></td>");
                sb.Append("<td style='width:3%;' class='righttopborder'>  <b>PRO</b></td>");
                sb.Append("<td style='width:3%;' class='righttopborder'>  <b>TEST</b></td>");
                sb.Append("<td style='width:3%;' class='righttopborder'>  <b>HCW</b></td>");
                sb.Append("<td style='width:3%;' class='righttopborder'>  <b>OTHR</b></td>");
                sb.Append("<td rowspan='2' style='width:3%' class='righttopborder'>  <b>Total</b></td>");
                sb.Append("<td rowspan='2' style='width:3%' class='righttopborder'>  <b>O W</b></td>");
                sb.Append("<td rowspan='2' style='width:3%' class='righttopborder'>  <b>Prac</b></td>");
                sb.Append("<td rowspan='2' style='width:3%' class='righttopborder'>  <b>WRTN</b></td>");
                sb.Append("<td rowspan='2' style='width:3%' class='righttopborder'>  <b>Total</b></td>");
                sb.Append("</tr>");

                sb.Append("<tr>");
                sb.Append("<td style='width:3%' class='righttopborder'>  <b>1</b></td>");
                sb.Append("<td style='width:3%' class='righttopborder'>  <b>2</b></td>");
                sb.Append("<td style='width:3%' class='righttopborder'>  <b>3</b></td>");
                sb.Append("<td style='width:3%' class='righttopborder'>  <b>4</b></td>");
                sb.Append("<td style='width:3%' class='righttopborder'>  <b>5</b></td>");
                sb.Append("<td style='width:3%' class='righttopborder'>  <b>6</b></td>");
                sb.Append("<td style='width:3%' class='righttopborder'>  <b>7</b></td>");
                sb.Append("<td style='width:3%' class='righttopborder'>  <b>8</b></td>");

                sb.Append("<td style='width:3%' class='righttopborder'>  <b>1</b></td>");
                sb.Append("<td style='width:3%' class='righttopborder'>  <b>2</b></td>");
                sb.Append("<td style='width:3%' class='righttopborder'>  <b>3</b></td>");
                sb.Append("<td style='width:3%' class='righttopborder'>  <b>4</b></td>");
                sb.Append("<td style='width:3%' class='righttopborder'>  <b>5</b></td>");
                sb.Append("<td style='width:3%' class='righttopborder'>  <b>6</b></td>");
                sb.Append("<td style='width:3%' class='righttopborder'>  <b>7</b></td>");
                sb.Append("<td style='width:3%' class='righttopborder'>  <b>8</b></td>");
                sb.Append("</tr>");

                #endregion

                string sql = string.Format(@"select distinct CAST (subjectcode AS varchar) subjectcode,title from tblcoursemaster where 
semester=1 and batchCode='{1}' and class_Name='{2}' order by CAST (subjectcode AS varchar) ", semester, batchid, Convert.ToString(dt.Rows[0]["batch_for"]));
                DataTable dtsubject = operation.GetTable4Command(sql);
                Int32 count = Convert.ToInt32(dtsubject.Rows.Count);
                DataView dvsubject = new DataView(dtsubject);
                dtsubject = dvsubject.ToTable(true, "subjectcode", "title");
                for (var w = 0; w < dtsubject.Rows.Count; w++)
                {
                    DataView dvsubjectwise = new DataView(dtnew, "subjectcode='" + Convert.ToString(dtsubject.Rows[w][0]) + "'", "", DataViewRowState.CurrentRows);

                    DataTable dtsubwisemew = dvsubjectwise.ToTable();
                    if (dtsubwisemew != null && dtsubwisemew.Rows.Count > 0)
                    {
                        for (var z = 0; z < dtsubwisemew.Rows.Count; z++)
                        {

                            #region Term-I
                            sb.Append("<tr>");
                            sb.Append("<td rowspan='2' style='width:5%;text-align:left;' class='righttopborder'><b>" + Convert.ToString(dtsubwisemew.Rows[z]["subjecttitle"]) + "</b></td>");
                            sb.Append("<td style='text-align:left;' class='righttopborder'><b>Total</b></td>");
                            //for (int d = 1; d < 4; d++)
                            //{
                            int z1 = 0, z2 = 0;
                            for (int s = 1; s < 16; s++)
                            {
                                switch (s)
                                {
                                    case 1:
                                        sb.Append("<td class='righttopborder'><b>" + Convert.ToInt32(dtsubwisemew.Rows[z]["DDOMaxSem1"]) + "</b></td>");
                                        z1 += Convert.ToInt32(dtsubwisemew.Rows[z]["DDOMaxSem1"] == "" ? "0" : dtsubwisemew.Rows[z]["DDOMaxSem1"]);
                                        GrandODOI += Convert.ToInt32(dtsubwisemew.Rows[z]["DDOMaxSem1"] == "" ? "0" : dtsubwisemew.Rows[z]["DDOMaxSem1"]);
                                        break;
                                    case 2:
                                        sb.Append("<td class='righttopborder'><b>" + Convert.ToInt32(dtsubwisemew.Rows[z]["OWMaxSem1"]) + "</b></td>");
                                        z1 += Convert.ToInt32(dtsubwisemew.Rows[z]["OWMaxSem1"] == "" ? "0" : dtsubwisemew.Rows[z]["OWMaxSem1"]);
                                        GrandOOWI += Convert.ToInt32(dtsubwisemew.Rows[z]["OWMaxSem1"] == "" ? "0" : dtsubwisemew.Rows[z]["OWMaxSem1"]);
                                        break;
                                    case 3:
                                        sb.Append("<td class='righttopborder'><b>" + Convert.ToInt32(dtsubwisemew.Rows[z]["PEMaxSem1"]) + "</b></td>");
                                        z1 += Convert.ToInt32(dtsubwisemew.Rows[z]["PEMaxSem1"] == "" ? "0" : dtsubwisemew.Rows[z]["PEMaxSem1"]);
                                        GrandOPEI += Convert.ToInt32(dtsubwisemew.Rows[z]["PEMaxSem1"] == "" ? "0" : dtsubwisemew.Rows[z]["PEMaxSem1"]);
                                        break;
                                    case 4:
                                        sb.Append("<td class='righttopborder'><b>" + Convert.ToInt32(dtsubwisemew.Rows[z]["ACMaxSem1"]) + "</b></td>");
                                        z1 += Convert.ToInt32(dtsubwisemew.Rows[z]["ACMaxSem1"] == "" ? "0" : dtsubwisemew.Rows[z]["ACMaxSem1"]);
                                        GrandOACTI += Convert.ToInt32(dtsubwisemew.Rows[z]["ACMaxSem1"] == "" ? "0" : dtsubwisemew.Rows[z]["ACMaxSem1"]);
                                        break;
                                    case 5:
                                        sb.Append("<td class='righttopborder'><b>" + Convert.ToInt32(dtsubwisemew.Rows[z]["PROMaxSem1"]) + "</b></td>");
                                        z1 += Convert.ToInt32(dtsubwisemew.Rows[z]["PROMaxSem1"] == "" ? "0" : dtsubwisemew.Rows[z]["PROMaxSem1"]);
                                        GrandOPROI += Convert.ToInt32(dtsubwisemew.Rows[z]["PROMaxSem1"] == "" ? "0" : dtsubwisemew.Rows[z]["PROMaxSem1"]);
                                        break;
                                    case 6:
                                        sb.Append("<td class='righttopborder'><b>" + Convert.ToInt32(dtsubwisemew.Rows[z]["TOBMaxSem1"]) + "</b></td>");
                                        z1 += Convert.ToInt32(dtsubwisemew.Rows[z]["TOBMaxSem1"] == "" ? "0" : dtsubwisemew.Rows[z]["TOBMaxSem1"]);
                                        GrandOTOBI += Convert.ToInt32(dtsubwisemew.Rows[z]["TOBMaxSem1"] == "" ? "0" : dtsubwisemew.Rows[z]["TOBMaxSem1"]);
                                        break;
                                    case 7:
                                        sb.Append("<td class='righttopborder'><b>" + Convert.ToInt32(dtsubwisemew.Rows[z]["HCWMaxSem1"]) + "</b></td>");
                                        z1 += Convert.ToInt32(dtsubwisemew.Rows[z]["HCWMaxSem1"] == "" ? "0" : dtsubwisemew.Rows[z]["HCWMaxSem1"]);
                                        GrandOHCWI += Convert.ToInt32(dtsubwisemew.Rows[z]["HCWMaxSem1"] == "" ? "0" : dtsubwisemew.Rows[z]["HCWMaxSem1"]);
                                        break;
                                    case 8:
                                        sb.Append("<td class='righttopborder'><b>" + Convert.ToInt32(dtsubwisemew.Rows[z]["OTHMaxSem1"]) + "</b></td>");
                                        z1 += Convert.ToInt32(dtsubwisemew.Rows[z]["OTHMaxSem1"] == "" ? "0" : dtsubwisemew.Rows[z]["OTHMaxSem1"]);
                                        GrandOOTHI += Convert.ToInt32(dtsubwisemew.Rows[z]["OTHMaxSem1"] == "" ? "0" : dtsubwisemew.Rows[z]["OTHMaxSem1"]);
                                        break;
                                    case 9:
                                        sb.Append("<td class='righttopborder'><b>" + Convert.ToInt32(z1) + "</b></td>");
                                        break;
                                    case 10:
                                        //if (w == 6 || w == 7 || w == 8)
                                        //{
                                        //    if (w == 6)
                                        //    {
                                        //        sb.Append("<td class='righttopborder' style='border-bottom:0px;' rowspan='6' colspan='4'></td>");
                                        //    }

                                        //}
                                        //else
                                            sb.Append("<td class='righttopborder'><b>" + Convert.ToInt32(dtsubwisemew.Rows[z]["THEMaxSem1"]) + "</b></td>");
                                        z2 += Convert.ToInt32(dtsubwisemew.Rows[z]["THEMaxSem1"] == "" ? "0" : dtsubwisemew.Rows[z]["THEMaxSem1"]);
                                        GrandOTHEI += Convert.ToInt32(dtsubwisemew.Rows[z]["THEMaxSem1"] == "" ? "0" : dtsubwisemew.Rows[z]["THEMaxSem1"]);

                                        break;
                                    case 11:
                                        //if (w != 6 && w != 7 && w != 8)
                                        sb.Append("<td class='righttopborder'><b>" + Convert.ToInt32(dtsubwisemew.Rows[z]["OPMaxSem1"]) + "</b></td>");
                                        z2 += Convert.ToInt32(dtsubwisemew.Rows[z]["OPMaxSem1"] == "" ? "0" : dtsubwisemew.Rows[z]["OPMaxSem1"]);
                                        GrandOOPI += Convert.ToInt32(dtsubwisemew.Rows[z]["OPMaxSem1"] == "" ? "0" : dtsubwisemew.Rows[z]["OPMaxSem1"]);
                                        break;
                                    case 12:
                                        //if (w != 6 && w != 7 && w != 8)
                                        sb.Append("<td class='righttopborder'><b>" + Convert.ToInt32(dtsubwisemew.Rows[z]["PraMaxSem1"]) + "</b></td>");
                                        z2 += Convert.ToInt32(dtsubwisemew.Rows[z]["PraMaxSem1"] == "" ? "0" : dtsubwisemew.Rows[z]["PraMaxSem1"]);
                                        GrandOPRAI += Convert.ToInt32(dtsubwisemew.Rows[z]["PraMaxSem1"] == "" ? "0" : dtsubwisemew.Rows[z]["PraMaxSem1"]);
                                        break;
                                    case 13:
                                        //if (w != 6 && w != 7 && w != 8)
                                        sb.Append("<td class='righttopborder'><b>" + Convert.ToInt32(z2) + "</b></td>");
                                        break;
                                    case 14:
                                        sb.Append("<td class='righttopborder'><b>" + Convert.ToInt32(z1 + z2) + "</b></td>");
                                        break;
                                    case 15:
                                        sb.Append("<td class='righttopborder'><b>" + "" + "</b></td>");
                                        break;
                                }
                            }
                            #endregion

                            #region Term-II
                            int z11 = 0, z22 = 0;
                            for (int s = 1; s < 16; s++)
                            {
                                switch (s)
                                {
                                    case 1:
                                        sb.Append("<td class='righttopborder'><b>" + Convert.ToInt32(dtsubwisemew.Rows[z]["DDOMaxSem2"]) + "</b></td>");
                                        z11 += Convert.ToInt32(dtsubwisemew.Rows[z]["DDOMaxSem2"] == "" ? "0" : dtsubwisemew.Rows[z]["DDOMaxSem2"]);
                                        GrandODOII += Convert.ToInt32(dtsubwisemew.Rows[z]["DDOMaxSem2"] == "" ? "0" : dtsubwisemew.Rows[z]["DDOMaxSem2"]);
                                        break;
                                    case 2:
                                        sb.Append("<td class='righttopborder'><b>" + Convert.ToInt32(dtsubwisemew.Rows[z]["OWMaxSem2"]) + "</b></td>");
                                        z11 += Convert.ToInt32(dtsubwisemew.Rows[z]["OWMaxSem2"] == "" ? "0" : dtsubwisemew.Rows[z]["OWMaxSem2"]);
                                        GrandOOWII += Convert.ToInt32(dtsubwisemew.Rows[z]["OWMaxSem2"] == "" ? "0" : dtsubwisemew.Rows[z]["OWMaxSem2"]);
                                        break;
                                    case 3:
                                        sb.Append("<td class='righttopborder'><b>" + Convert.ToInt32(dtsubwisemew.Rows[z]["PEMaxSem2"]) + "</b></td>");
                                        z11 += Convert.ToInt32(dtsubwisemew.Rows[z]["PEMaxSem2"] == "" ? "0" : dtsubwisemew.Rows[z]["PEMaxSem2"]);
                                        GrandOPEII += Convert.ToInt32(dtsubwisemew.Rows[z]["PEMaxSem2"] == "" ? "0" : dtsubwisemew.Rows[z]["PEMaxSem2"]);
                                        break;
                                    case 4:
                                        sb.Append("<td class='righttopborder'><b>" + Convert.ToInt32(dtsubwisemew.Rows[z]["ACMaxSem2"]) + "</b></td>");
                                        z11 += Convert.ToInt32(dtsubwisemew.Rows[z]["ACMaxSem2"] == "" ? "0" : dtsubwisemew.Rows[z]["ACMaxSem2"]);
                                        GrandOACTII += Convert.ToInt32(dtsubwisemew.Rows[z]["ACMaxSem2"] == "" ? "0" : dtsubwisemew.Rows[z]["ACMaxSem2"]);
                                        break;
                                    case 5:
                                        sb.Append("<td class='righttopborder'><b>" + Convert.ToInt32(dtsubwisemew.Rows[z]["PROMaxSem2"]) + "</b></td>");
                                        z11 += Convert.ToInt32(dtsubwisemew.Rows[z]["PROMaxSem2"] == "" ? "0" : dtsubwisemew.Rows[z]["PROMaxSem2"]);
                                        GrandOPROII += Convert.ToInt32(dtsubwisemew.Rows[z]["PROMaxSem2"] == "" ? "0" : dtsubwisemew.Rows[z]["PROMaxSem2"]);
                                        break;
                                    case 6:
                                        sb.Append("<td class='righttopborder'><b>" + Convert.ToInt32(dtsubwisemew.Rows[z]["TOBMaxSem2"]) + "</b></td>");
                                        z11 += Convert.ToInt32(dtsubwisemew.Rows[z]["TOBMaxSem2"] == "" ? "0" : dtsubwisemew.Rows[z]["TOBMaxSem2"]);
                                        GrandOTOBII += Convert.ToInt32(dtsubwisemew.Rows[z]["TOBMaxSem2"] == "" ? "0" : dtsubwisemew.Rows[z]["TOBMaxSem2"]);
                                        break;
                                    case 7:
                                        sb.Append("<td class='righttopborder'><b>" + Convert.ToInt32(dtsubwisemew.Rows[z]["HCWMaxSem2"]) + "</b></td>");
                                        z11 += Convert.ToInt32(dtsubwisemew.Rows[z]["HCWMaxSem2"] == "" ? "0" : dtsubwisemew.Rows[z]["HCWMaxSem2"]);
                                        GrandOHCWII += Convert.ToInt32(dtsubwisemew.Rows[z]["HCWMaxSem2"] == "" ? "0" : dtsubwisemew.Rows[z]["HCWMaxSem2"]);
                                        break;
                                    case 8:
                                        sb.Append("<td class='righttopborder'><b>" + Convert.ToInt32(dtsubwisemew.Rows[z]["OTHMaxSem2"]) + "</b></td>");
                                        z11 += Convert.ToInt32(dtsubwisemew.Rows[z]["OTHMaxSem2"] == "" ? "0" : dtsubwisemew.Rows[z]["OTHMaxSem2"]);
                                        GrandOOTHII += Convert.ToInt32(dtsubwisemew.Rows[z]["OTHMaxSem2"] == "" ? "0" : dtsubwisemew.Rows[z]["OTHMaxSem2"]);
                                        break;
                                    case 9:
                                        sb.Append("<td class='righttopborder'><b>" + Convert.ToInt32(z11) + "</b></td>");
                                        break;
                                    case 10:
                                        //if (w == 6 || w == 7 || w == 8)
                                        //{
                                        //    if (w == 6)
                                        //    {
                                        //        sb.Append("<td class='righttopborder' style='border-bottom:0px;' rowspan='6' colspan='4'></td>");
                                        //    }

                                        //}
                                        //else
                                            sb.Append("<td class='righttopborder'><b>" + Convert.ToInt32(dtsubwisemew.Rows[z]["THEMaxSem2"]) + "</b></td>");
                                        z22 += Convert.ToInt32(dtsubwisemew.Rows[z]["THEMaxSem2"] == "" ? "0" : dtsubwisemew.Rows[z]["THEMaxSem2"]);
                                        GrandOTHEII += Convert.ToInt32(dtsubwisemew.Rows[z]["THEMaxSem2"] == "" ? "0" : dtsubwisemew.Rows[z]["THEMaxSem2"]);
                                        break;
                                    case 11:
                                        //if (w != 6 && w != 7 && w != 8)
                                            sb.Append("<td class='righttopborder'><b>" + Convert.ToInt32(dtsubwisemew.Rows[z]["OPMaxSem2"]) + "</b></td>");
                                        z22 += Convert.ToInt32(dtsubwisemew.Rows[z]["OPMaxSem2"] == "" ? "0" : dtsubwisemew.Rows[z]["OPMaxSem2"]);
                                        GrandOOPII += Convert.ToInt32(dtsubwisemew.Rows[z]["OPMaxSem2"] == "" ? "0" : dtsubwisemew.Rows[z]["OPMaxSem2"]);
                                        break;
                                    case 12:
                                        //if (w != 6 && w != 7 && w != 8)
                                            sb.Append("<td class='righttopborder'><b>" + Convert.ToInt32(dtsubwisemew.Rows[z]["PraMaxSem2"]) + "</b></td>");
                                        z22 += Convert.ToInt32(dtsubwisemew.Rows[z]["PraMaxSem2"] == "" ? "0" : dtsubwisemew.Rows[z]["PraMaxSem2"]);
                                        GrandOPRAII += Convert.ToInt32(dtsubwisemew.Rows[z]["PraMaxSem2"] == "" ? "0" : dtsubwisemew.Rows[z]["PraMaxSem2"]);
                                        break;
                                    case 13:
                                        //if (w != 6 && w != 7 && w != 8)
                                            sb.Append("<td class='righttopborder'><b>" + Convert.ToInt32(z22) + "</b></td>");
                                        break;
                                    case 14:
                                        sb.Append("<td class='righttopborder'><b>" + Convert.ToInt32(z11 + z22) + "</b></td>");
                                        break;
                                    case 15:
                                        sb.Append("<td class='topborder'><b>" + "" + "</b></td>");
                                        break;
                                }
                            }
                            sb.Append("</tr>");
                            #endregion

                            #region StudentMarks -I
                            sb.Append("<tr>");
                            sb.Append("<td style='width:5%;text-align:left;' class='righttopborder'><b>Mks Obt.</b></td>");

                            for (int v = 1; v < 16; v++)
                            {
                                Int32 k1 = 0, k2 = 0, ks1 = 0, TotalTermI1 = 0;
                                k1 = Convert.ToInt32(dtsubwisemew.Rows[z]["DDOSem1"] == DBNull.Value ? "0" : dtsubwisemew.Rows[z]["DDOSem1"] == "" ? "0" : dtsubwisemew.Rows[z]["DDOSem1"]) +
                                    Convert.ToInt32(dtsubwisemew.Rows[z]["OWSem1"] == DBNull.Value ? "0" : dtsubwisemew.Rows[z]["OWSem1"] == "" ? "0" : dtsubwisemew.Rows[z]["OWSem1"]) +
                                    Convert.ToInt32(dtsubwisemew.Rows[z]["PESem1"] == DBNull.Value ? "0" : dtsubwisemew.Rows[z]["PESem1"] == "" ? "0" : dtsubwisemew.Rows[z]["PESem1"]) +
                                    Convert.ToInt32(dtsubwisemew.Rows[z]["ACSem1"] == DBNull.Value ? "0" : dtsubwisemew.Rows[z]["ACSem1"] == "" ? "0" : dtsubwisemew.Rows[z]["ACSem1"]) +
                                    Convert.ToInt32(dtsubwisemew.Rows[z]["PROSem1"] == DBNull.Value ? "0" : dtsubwisemew.Rows[z]["PROSem1"] == "" ? "0" : dtsubwisemew.Rows[z]["PROSem1"]) +
                                    Convert.ToInt32(dtsubwisemew.Rows[z]["TOBSem1"] == DBNull.Value ? "0" : dtsubwisemew.Rows[z]["TOBSem1"] == "" ? "0" : dtsubwisemew.Rows[z]["TOBSem1"]) +
                                    Convert.ToInt32(dtsubwisemew.Rows[z]["HCWSem1"] == DBNull.Value ? "0" : dtsubwisemew.Rows[z]["HCWSem1"] == "" ? "0" : dtsubwisemew.Rows[z]["HCWSem1"]) +
                                    Convert.ToInt32(dtsubwisemew.Rows[z]["OTHSem1"] == DBNull.Value ? "0" : dtsubwisemew.Rows[z]["OTHSem1"] == "" ? "0" : dtsubwisemew.Rows[z]["OTHSem1"]);

                                k2 = Convert.ToInt32(dtsubwisemew.Rows[z]["THESem1"] == DBNull.Value ? "0" : dtsubwisemew.Rows[z]["THESem1"] == "" ? "0" : dtsubwisemew.Rows[z]["THESem1"]) +
                                     Convert.ToInt32(dtsubwisemew.Rows[z]["OPSem1"] == DBNull.Value ? "0" : dtsubwisemew.Rows[z]["OPSem1"] == "" ? "0" : dtsubwisemew.Rows[z]["OPSem1"]) +
                                     Convert.ToInt32(dtsubwisemew.Rows[z]["PRASem1"] == DBNull.Value ? "0" : dtsubwisemew.Rows[z]["PRASem1"] == "" ? "0" : dtsubwisemew.Rows[z]["PRASem1"]);
                                TotalTermI1 = Convert.ToInt32(k1 + k2);

                                ks1 = Convert.ToInt32(
   Convert.ToInt32(dtsubwisemew.Rows[z]["DDOMaxSem1"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["DDOMaxSem1"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["DDOMaxSem1"]) +
   Convert.ToInt32(dtsubwisemew.Rows[z]["OWMaxSem1"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["OWMaxSem1"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["OWMaxSem1"]) +
   Convert.ToInt32(dtsubwisemew.Rows[z]["PEMaxSem1"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["PEMaxSem1"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["PEMaxSem1"]) +
   Convert.ToInt32(dtsubwisemew.Rows[z]["ACMaxSem1"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["ACMaxSem1"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["ACMaxSem1"]) +
   Convert.ToInt32(dtsubwisemew.Rows[z]["PROMaxSem1"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["PROMaxSem1"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["PROMaxSem1"]) +
   Convert.ToInt32(dtsubwisemew.Rows[z]["TOBMaxSem1"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["TOBMaxSem1"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["TOBMaxSem1"]) +
   Convert.ToInt32(dtsubwisemew.Rows[z]["HCWMaxSem1"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["HCWMaxSem1"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["HCWMaxSem1"]) +
   Convert.ToInt32(dtsubwisemew.Rows[z]["OTHMaxSem1"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["OTHMaxSem1"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["OTHMaxSem1"]) +
  Convert.ToInt32(dtsubwisemew.Rows[z]["THEMaxSem1"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["THEMaxSem1"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["THEMaxSem1"]) +
   Convert.ToInt32(dtsubwisemew.Rows[z]["OPMaxSem1"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["OPMaxSem1"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["OPMaxSem1"]) +
    Convert.ToInt32(dtsubwisemew.Rows[z]["PraMaxSem1"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["PraMaxSem1"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["PraMaxSem1"]));

                                switch (v)
                                {
                                    case 1:
                                        sb.Append("<td class='righttopborder'><b>" + Convert.ToString(dtsubwisemew.Rows[z]["DDOSem1"] == DBNull.Value ? "-" : dtsubwisemew.Rows[z]["DDOSem1"]) + "</b></td>");
                                        GrandSDOI += Convert.ToInt32(dtsubwisemew.Rows[z]["DDOSem1"] == DBNull.Value ? "0" : dtsubwisemew.Rows[z]["DDOSem1"]);
                                        break;
                                    case 2:
                                        sb.Append("<td class='righttopborder'><b>" + Convert.ToString(dtsubwisemew.Rows[z]["OWSem1"] == DBNull.Value ? "-" : dtsubwisemew.Rows[z]["OWSem1"]) + "</b></td>");
                                        GrandSOWI += Convert.ToInt32(dtsubwisemew.Rows[z]["OWSem1"] == DBNull.Value ? "0" : dtsubwisemew.Rows[z]["OWSem1"]);
                                        break;
                                    case 3:
                                        sb.Append("<td class='righttopborder'><b>" + Convert.ToString(dtsubwisemew.Rows[z]["PESem1"] == DBNull.Value ? "-" : dtsubwisemew.Rows[z]["PESem1"]) + "</b></td>");
                                        GrandSPEI += Convert.ToInt32(dtsubwisemew.Rows[z]["PESem1"] == DBNull.Value ? "0" : dtsubwisemew.Rows[z]["PESem1"]);
                                        break;
                                    case 4:
                                        sb.Append("<td class='righttopborder'><b>" + Convert.ToString(dtsubwisemew.Rows[z]["ACSem1"] == DBNull.Value ? "-" : dtsubwisemew.Rows[z]["ACSem1"]) + "</b></td>");
                                        GrandSACTI += Convert.ToInt32(dtsubwisemew.Rows[z]["ACSem1"] == DBNull.Value ? "0" : dtsubwisemew.Rows[z]["ACSem1"]);
                                        break;
                                    case 5:
                                        sb.Append("<td class='righttopborder'><b>" + Convert.ToString(dtsubwisemew.Rows[z]["PROSem1"] == DBNull.Value ? "-" : dtsubwisemew.Rows[z]["PROSem1"]) + "</b></td>");
                                        GrandSPROI += Convert.ToInt32(dtsubwisemew.Rows[z]["PROSem1"] == DBNull.Value ? "0" : dtsubwisemew.Rows[z]["PROSem1"]);
                                        break;
                                    case 6:
                                        sb.Append("<td class='righttopborder'><b>" + Convert.ToString(dtsubwisemew.Rows[z]["TOBSem1"] == DBNull.Value ? "-" : dtsubwisemew.Rows[z]["TOBSem1"]) + "</b></td>");
                                        GrandSTOBI += Convert.ToInt32(dtsubwisemew.Rows[z]["TOBSem1"] == DBNull.Value ? "0" : dtsubwisemew.Rows[z]["TOBSem1"]);
                                        break;
                                    case 7:
                                        sb.Append("<td class='righttopborder'><b>" + Convert.ToString(dtsubwisemew.Rows[z]["HCWSem1"] == DBNull.Value ? "-" : dtsubwisemew.Rows[z]["HCWSem1"]) + "</b></td>");
                                        GrandSHCWI += Convert.ToInt32(dtsubwisemew.Rows[z]["HCWSem1"] == DBNull.Value ? "0" : dtsubwisemew.Rows[z]["HCWSem1"]);
                                        break;
                                    case 8:
                                        sb.Append("<td class='righttopborder'><b>" + Convert.ToString(dtsubwisemew.Rows[z]["OTHSem1"] == DBNull.Value ? "-" : dtsubwisemew.Rows[z]["OTHSem1"]) + "</b></td>");
                                        GrandSOTHI += Convert.ToInt32(dtsubwisemew.Rows[z]["OTHSem1"] == DBNull.Value ? "0" : dtsubwisemew.Rows[z]["OTHSem1"]);
                                        break;
                                    case 9:
                                        sb.Append("<td class='righttopborder'><b>" + Convert.ToInt32(k1) + "</b></td>");
                                        break;
                                    case 10:
                                        //if (w != 6 && w != 7 && w != 8)
                                        //{
                                            sb.Append("<td class='righttopborder'><b>" + Convert.ToString(dtsubwisemew.Rows[z]["THESem1"] == DBNull.Value ? "-" : dtsubwisemew.Rows[z]["THESem1"]) + "</b></td>");
                                            GrandSTHEI += Convert.ToInt32(dtsubwisemew.Rows[z]["THESem1"] == DBNull.Value ? "0" : dtsubwisemew.Rows[z]["THESem1"]);
                                        //}
                                        break;
                                    case 11:
                                        //if (w != 6 && w != 7 && w != 8)
                                        //{
                                            sb.Append("<td class='righttopborder'><b>" + Convert.ToString(dtsubwisemew.Rows[z]["OPSem1"] == DBNull.Value ? "-" : dtsubwisemew.Rows[z]["OPSem1"]) + "</b></td>");
                                            GrandSOPI += Convert.ToInt32(dtsubwisemew.Rows[z]["OPSem1"] == DBNull.Value ? "0" : dtsubwisemew.Rows[z]["OPSem1"]);
                                        //}
                                        break;
                                    case 12:
                                        //if (w != 6 && w != 7 && w != 8)
                                        //{
                                            sb.Append("<td class='righttopborder'><b>" + Convert.ToString(dtsubwisemew.Rows[z]["PRASem1"] == DBNull.Value ? "-" : dtsubwisemew.Rows[z]["PRASem1"]) + "</b></td>");
                                            GrandSPRAI += Convert.ToInt32(dtsubwisemew.Rows[z]["PRASem1"] == DBNull.Value ? "0" : dtsubwisemew.Rows[z]["PRASem1"]);
                                        //}
                                        break;
                                    case 13:
                                        //if (w != 6 && w != 7 && w != 8)
                                            sb.Append("<td class='righttopborder'><b>" + Convert.ToInt32(k2) + "</b></td>");
                                        break;
                                    case 14:
                                        sb.Append("<td class='righttopborder'><b>" + Convert.ToInt32(TotalTermI1) + "</b></td>");
                                        break;
                                    case 15:
                                        sb.Append("<td class='righttopborder'><b>" + Getgradeandpoints(TotalTermI1, ks1, 0) + "</b></td>");
                                        break;
                                }
                            }
                            #endregion

                            #region StudentMarks -II

                            for (int vs = 1; vs < 16; vs++)
                            {
                                Int32 k11 = 0, k22 = 0, ks11 = 0, TotalTermII1 = 0;
                                k11 = Convert.ToInt32(dtsubwisemew.Rows[z]["DDOSem2"] == DBNull.Value ? "0" : dtsubwisemew.Rows[z]["DDOSem2"] == "" ? "0" : dtsubwisemew.Rows[z]["DDOSem2"]) +
                                    Convert.ToInt32(dtsubwisemew.Rows[z]["OWSem2"] == DBNull.Value ? "0" : dtsubwisemew.Rows[z]["OWSem2"] == "" ? "0" : dtsubwisemew.Rows[z]["OWSem2"]) +
                                    Convert.ToInt32(dtsubwisemew.Rows[z]["PESem2"] == DBNull.Value ? "0" : dtsubwisemew.Rows[z]["PESem2"] == "" ? "0" : dtsubwisemew.Rows[z]["PESem2"]) +
                                    Convert.ToInt32(dtsubwisemew.Rows[z]["ACSem2"] == DBNull.Value ? "0" : dtsubwisemew.Rows[z]["ACSem2"] == "" ? "0" : dtsubwisemew.Rows[z]["ACSem2"]) +
                                    Convert.ToInt32(dtsubwisemew.Rows[z]["PROSem2"] == DBNull.Value ? "0" : dtsubwisemew.Rows[z]["PROSem2"] == "" ? "0" : dtsubwisemew.Rows[z]["PROSem2"]) +
                                    Convert.ToInt32(dtsubwisemew.Rows[z]["TOBSem2"] == DBNull.Value ? "0" : dtsubwisemew.Rows[z]["TOBSem2"] == "" ? "0" : dtsubwisemew.Rows[z]["TOBSem2"]) +
                                    Convert.ToInt32(dtsubwisemew.Rows[z]["HCWSem2"] == DBNull.Value ? "0" : dtsubwisemew.Rows[z]["HCWSem2"] == "" ? "0" : dtsubwisemew.Rows[z]["HCWSem2"]) +
                                    Convert.ToInt32(dtsubwisemew.Rows[z]["TOBSem2"] == DBNull.Value ? "0" : dtsubwisemew.Rows[z]["TOBSem2"] == "" ? "0" : dtsubwisemew.Rows[z]["TOBSem2"]);

                                k22 = Convert.ToInt32(dtsubwisemew.Rows[z]["THESem2"] == DBNull.Value ? "0" : dtsubwisemew.Rows[z]["THESem2"] == "" ? "0" : dtsubwisemew.Rows[z]["THESem2"]) +
                                     Convert.ToInt32(dtsubwisemew.Rows[z]["OPSem2"] == DBNull.Value ? "0" : dtsubwisemew.Rows[z]["OPSem2"] == "" ? "0" : dtsubwisemew.Rows[z]["OPSem2"]) +
                                     Convert.ToInt32(dtsubwisemew.Rows[z]["PRASem2"] == DBNull.Value ? "0" : dtsubwisemew.Rows[z]["PRASem2"] == "" ? "0" : dtsubwisemew.Rows[z]["PRASem2"]);
                                TotalTermII1 = Convert.ToInt32(k11 + k22);

                                ks11 = Convert.ToInt32(
   Convert.ToInt32(dtsubwisemew.Rows[z]["DDOMaxSem2"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["DDOMaxSem2"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["DDOMaxSem2"]) +
   Convert.ToInt32(dtsubwisemew.Rows[z]["OWMaxSem2"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["OWMaxSem2"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["OWMaxSem2"]) +
   Convert.ToInt32(dtsubwisemew.Rows[z]["PEMaxSem2"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["PEMaxSem2"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["PEMaxSem2"]) +
   Convert.ToInt32(dtsubwisemew.Rows[z]["ACMaxSem2"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["ACMaxSem2"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["ACMaxSem2"]) +
   Convert.ToInt32(dtsubwisemew.Rows[z]["PROMaxSem2"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["PROMaxSem2"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["PROMaxSem2"]) +
   Convert.ToInt32(dtsubwisemew.Rows[z]["TOBMaxSem2"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["TOBMaxSem2"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["TOBMaxSem2"]) +
   Convert.ToInt32(dtsubwisemew.Rows[z]["HCWMaxSem2"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["HCWMaxSem2"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["HCWMaxSem2"]) +
   Convert.ToInt32(dtsubwisemew.Rows[z]["OTHMaxSem2"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["OTHMaxSem2"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["OTHMaxSem2"]) +
  Convert.ToInt32(dtsubwisemew.Rows[z]["THEMaxSem2"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["THEMaxSem2"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["THEMaxSem2"]) +
   Convert.ToInt32(dtsubwisemew.Rows[z]["OPMaxSem2"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["OPMaxSem2"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["OPMaxSem2"]) +
    Convert.ToInt32(dtsubwisemew.Rows[z]["PraMaxSem2"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["PraMaxSem2"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["PraMaxSem2"]));

                                switch (vs)
                                {
                                    case 1:
                                        sb.Append("<td class='righttopborder'><b>" + Convert.ToString(dtsubwisemew.Rows[z]["DDOSem2"] == DBNull.Value ? "-" : dtsubwisemew.Rows[z]["DDOSem2"]) + "</b></td>");
                                        GrandSDOII += Convert.ToInt32(dtsubwisemew.Rows[z]["DDOSem2"] == DBNull.Value ? "0" : dtsubwisemew.Rows[z]["DDOSem2"]);
                                        break;
                                    case 2:
                                        sb.Append("<td class='righttopborder'><b>" + Convert.ToString(dtsubwisemew.Rows[z]["OWSem2"] == DBNull.Value ? "-" : dtsubwisemew.Rows[z]["OWSem2"]) + "</b></td>");
                                        GrandSOWII += Convert.ToInt32(dtsubwisemew.Rows[z]["OWSem2"] == DBNull.Value ? "0" : dtsubwisemew.Rows[z]["OWSem2"]);
                                        break;
                                    case 3:
                                        sb.Append("<td class='righttopborder'><b>" + Convert.ToString(dtsubwisemew.Rows[z]["PESem2"] == DBNull.Value ? "-" : dtsubwisemew.Rows[z]["PESem2"]) + "</b></td>");
                                        GrandSPEII += Convert.ToInt32(dtsubwisemew.Rows[z]["PESem2"] == DBNull.Value ? "0" : dtsubwisemew.Rows[z]["PESem2"]);
                                        break;
                                    case 4:
                                        sb.Append("<td class='righttopborder'><b>" + Convert.ToString(dtsubwisemew.Rows[z]["ACSem2"] == DBNull.Value ? "-" : dtsubwisemew.Rows[z]["ACSem2"]) + "</b></td>");
                                        GrandSACTII += Convert.ToInt32(dtsubwisemew.Rows[z]["ACSem2"] == DBNull.Value ? "0" : dtsubwisemew.Rows[z]["ACSem2"]);
                                        break;
                                    case 5:
                                        sb.Append("<td class='righttopborder'><b>" + Convert.ToString(dtsubwisemew.Rows[z]["PROSem2"] == DBNull.Value ? "-" : dtsubwisemew.Rows[z]["PROSem2"]) + "</b></td>");
                                        GrandSPROII += Convert.ToInt32(dtsubwisemew.Rows[z]["PROSem2"] == DBNull.Value ? "0" : dtsubwisemew.Rows[z]["PROSem2"]);
                                        break;
                                    case 6:
                                        sb.Append("<td class='righttopborder'><b>" + Convert.ToString(dtsubwisemew.Rows[z]["TOBSem2"] == DBNull.Value ? "-" : dtsubwisemew.Rows[z]["TOBSem2"]) + "</b></td>");
                                        GrandSTOBII += Convert.ToInt32(dtsubwisemew.Rows[z]["TOBSem2"] == DBNull.Value ? "0" : dtsubwisemew.Rows[z]["TOBSem2"]);
                                        break;
                                    case 7:
                                        sb.Append("<td class='righttopborder'><b>" + Convert.ToString(dtsubwisemew.Rows[z]["HCWSem2"] == DBNull.Value ? "-" : dtsubwisemew.Rows[z]["HCWSem2"]) + "</b></td>");
                                        GrandSHCWII += Convert.ToInt32(dtsubwisemew.Rows[z]["HCWSem2"] == DBNull.Value ? "0" : dtsubwisemew.Rows[z]["HCWSem2"]);
                                        break;
                                    case 8:
                                        sb.Append("<td class='righttopborder'><b>" + Convert.ToString(dtsubwisemew.Rows[z]["OTHSem2"] == DBNull.Value ? "-" : dtsubwisemew.Rows[z]["OTHSem2"]) + "</b></td>");
                                        GrandSOTHII += Convert.ToInt32(dtsubwisemew.Rows[z]["OTHSem2"] == DBNull.Value ? "0" : dtsubwisemew.Rows[z]["OTHSem2"]);
                                        break;
                                    case 9:
                                        sb.Append("<td class='righttopborder'><b>" + Convert.ToInt32(k11) + "</b></td>");
                                        break;
                                    case 10:
                                        //if (w != 6 && w != 7 && w != 8)
                                            sb.Append("<td class='righttopborder'><b>" + Convert.ToString(dtsubwisemew.Rows[z]["THESem2"] == DBNull.Value ? "-" : dtsubwisemew.Rows[z]["THESem2"]) + "</b></td>");
                                        GrandSOTHII += Convert.ToInt32(dtsubwisemew.Rows[z]["THESem2"] == DBNull.Value ? "0" : dtsubwisemew.Rows[z]["THESem2"]);
                                        break;
                                    case 11:
                                        //if (w != 6 && w != 7 && w != 8)
                                            sb.Append("<td class='righttopborder'><b>" + Convert.ToString(dtsubwisemew.Rows[z]["OPSem2"] == DBNull.Value ? "-" : dtsubwisemew.Rows[z]["OPSem2"]) + "</b></td>");
                                        GrandSOPII += Convert.ToInt32(dtsubwisemew.Rows[z]["OPSem2"] == DBNull.Value ? "0" : dtsubwisemew.Rows[z]["OPSem2"]);
                                        break;
                                    case 12:
                                        //if (w != 6 && w != 7 && w != 8)
                                            sb.Append("<td class='righttopborder'><b>" + Convert.ToString(dtsubwisemew.Rows[z]["PRASem2"] == DBNull.Value ? "-" : dtsubwisemew.Rows[z]["PRASem2"]) + "</b></td>");
                                        GrandSPRAII += Convert.ToInt32(dtsubwisemew.Rows[z]["PRASem2"] == DBNull.Value ? "0" : dtsubwisemew.Rows[z]["PRASem2"]);
                                        break;
                                    case 13:
                                        //if (w != 6 && w != 7 && w != 8)
                                            sb.Append("<td class='righttopborder'><b>" + Convert.ToInt32(k22) + "</b></td>");
                                        break;
                                    case 14:
                                        sb.Append("<td class='righttopborder'><b>" + Convert.ToInt32(TotalTermII1) + "</b></td>");
                                        break;
                                    case 15:
                                        sb.Append("<td class='topborder'><b>" + Getgradeandpoints(TotalTermII1, ks11, 0) + "</b></td>");
                                        break;
                                }
                            }
                            sb.Append("</tr>");
                            #endregion
                            //}
                        }
                    }
                }
                #region Term-I
                sb.Append("<tr>");
                sb.Append("<td rowspan='2' style='width:5%;text-align:left;' class='righttopborder'><b>" + "" + "</b></td>");
                sb.Append("<td style='text-align:left;' class='righttopborder'><b>Total</b></td>");
                Int32 zr1 = 0, zr2 = 0, TotalOI = 0;
                for (int s = 1; s < 16; s++)
                {
                    switch (s)
                    {
                        case 1:
                            sb.Append("<td class='righttopborder'><b>" + Convert.ToInt32(GrandODOI) + "</b></td>");
                            zr1 += Convert.ToInt32(GrandODOI);
                            break;
                        case 2:
                            sb.Append("<td class='righttopborder'><b>" + Convert.ToInt32(GrandOOWI) + "</b></td>");
                            zr1 += Convert.ToInt32(GrandOOWI);
                            break;
                        case 3:
                            sb.Append("<td class='righttopborder'><b>" + Convert.ToInt32(GrandOPEI) + "</b></td>");
                            zr1 += Convert.ToInt32(GrandOPEI);
                            break;
                        case 4:
                            sb.Append("<td class='righttopborder'><b>" + Convert.ToInt32(GrandOACTI) + "</b></td>");
                            zr1 += Convert.ToInt32(GrandOACTI);
                            break;
                        case 5:
                            sb.Append("<td class='righttopborder'><b>" + Convert.ToInt32(GrandOPROI) + "</b></td>");
                            zr1 += Convert.ToInt32(GrandOPROI);
                            break;
                        case 6:
                            sb.Append("<td class='righttopborder'><b>" + Convert.ToInt32(GrandOTOBI) + "</b></td>");
                            zr1 += Convert.ToInt32(GrandOTOBI);
                            break;
                        case 7:
                            sb.Append("<td class='righttopborder'><b>" + Convert.ToInt32(GrandOHCWI) + "</b></td>");
                            zr1 += Convert.ToInt32(GrandOHCWI);
                            break;
                        case 8:
                            sb.Append("<td class='righttopborder'><b>" + Convert.ToInt32(GrandOOTHI) + "</b></td>");
                            zr1 += Convert.ToInt32(GrandOOTHI);
                            break;
                        case 9:
                            sb.Append("<td class='righttopborder'><b>" + Convert.ToInt32(zr1) + "</b></td>");
                            break;
                        case 10:
                            sb.Append("<td class='righttopborder'><b>" + Convert.ToInt32(GrandOTHEI) + "</b></td>");
                            zr2 += Convert.ToInt32(GrandOTHEI);
                            break;
                        case 11:
                            sb.Append("<td class='righttopborder'><b>" + Convert.ToInt32(GrandOOPI) + "</b></td>");
                            zr2 += Convert.ToInt32(GrandOOPI);
                            break;
                        case 12:
                            sb.Append("<td class='righttopborder'><b>" + Convert.ToInt32(GrandOPRAI) + "</b></td>");
                            zr2 += Convert.ToInt32(GrandOPRAI);
                            break;
                        case 13:
                            sb.Append("<td class='righttopborder'><b>" + Convert.ToInt32(zr2) + "</b></td>");
                            break;
                        case 14:
                            sb.Append("<td class='righttopborder'><b>" + Convert.ToInt32(zr1 + zr2) + "</b></td>");
                            TotalOI = Convert.ToInt32(zr1 + zr2);
                            break;
                        case 15:
                            sb.Append("<td class='righttopborder'><b>" + "" + "</b></td>");
                            break;
                    }
                }
                #endregion

                #region Term-II
                int zr11 = 0, zr22 = 0, TotalOII = 0;
                for (int s = 1; s < 16; s++)
                {
                    switch (s)
                    {
                        case 1:
                            sb.Append("<td class='righttopborder'><b>" + Convert.ToInt32(GrandODOII) + "</b></td>");
                            zr11 += Convert.ToInt32(GrandODOII);
                            break;
                        case 2:
                            sb.Append("<td class='righttopborder'><b>" + Convert.ToInt32(GrandOOWII) + "</b></td>");
                            zr11 += Convert.ToInt32(GrandOOWII);
                            break;
                        case 3:
                            sb.Append("<td class='righttopborder'><b>" + Convert.ToInt32(GrandOPEII) + "</b></td>");
                            zr11 += Convert.ToInt32(GrandOPEII);
                            break;
                        case 4:
                            sb.Append("<td class='righttopborder'><b>" + Convert.ToInt32(GrandOACTII) + "</b></td>");
                            zr11 += Convert.ToInt32(GrandOACTII);
                            break;
                        case 5:
                            sb.Append("<td class='righttopborder'><b>" + Convert.ToInt32(GrandOPROII) + "</b></td>");
                            zr11 += Convert.ToInt32(GrandOPROII);
                            break;
                        case 6:
                            sb.Append("<td class='righttopborder'><b>" + Convert.ToInt32(GrandOTOBII) + "</b></td>");
                            zr11 += Convert.ToInt32(GrandOTOBII);
                            break;
                        case 7:
                            sb.Append("<td class='righttopborder'><b>" + Convert.ToInt32(GrandOHCWII) + "</b></td>");
                            zr11 += Convert.ToInt32(GrandOHCWII);
                            break;
                        case 8:
                            sb.Append("<td class='righttopborder'><b>" + Convert.ToInt32(GrandOOTHII) + "</b></td>");
                            zr11 += Convert.ToInt32(GrandOOTHII);
                            break;
                        case 9:
                            sb.Append("<td class='righttopborder'><b>" + Convert.ToInt32(zr1) + "</b></td>");
                            break;
                        case 10:
                            sb.Append("<td class='righttopborder'><b>" + Convert.ToInt32(GrandOTHEII) + "</b></td>");
                            zr22 += Convert.ToInt32(GrandOTHEII);
                            break;
                        case 11:
                            sb.Append("<td class='righttopborder'><b>" + Convert.ToInt32(GrandOOPII) + "</b></td>");
                            zr22 += Convert.ToInt32(GrandOOPII);
                            break;
                        case 12:
                            sb.Append("<td class='righttopborder'><b>" + Convert.ToInt32(GrandOPRAII) + "</b></td>");
                            zr22 += Convert.ToInt32(GrandOPRAII);
                            break;
                        case 13:
                            sb.Append("<td class='righttopborder'><b>" + Convert.ToInt32(zr22) + "</b></td>");
                            break;
                        case 14:
                            sb.Append("<td class='righttopborder'><b>" + Convert.ToInt32(zr11 + zr22) + "</b></td>");
                            TotalOII = Convert.ToInt32(zr11 + zr22);
                            break;
                        case 15:
                            sb.Append("<td class='topborder'><b>" + "" + "</b></td>");
                            break;
                    }
                }
                sb.Append("</tr>");
                #endregion

                #region StudentMarks -I
                int zx1 = 0, zx2 = 0, TotalSI = 0;
                sb.Append("<tr>");
                sb.Append("<td style='width:5%;text-align:left;' class='righttopborder'><b>Mks Obt.</b></td>");

                for (int v = 1; v < 16; v++)
                {
                    switch (v)
                    {
                        case 1:
                            sb.Append("<td class='righttopborder'><b>" + Convert.ToInt32(GrandSDOI) + "</b></td>");
                            zx1 += Convert.ToInt32(GrandSDOI);
                            break;
                        case 2:
                            sb.Append("<td class='righttopborder'><b>" + Convert.ToInt32(GrandSOWI) + "</b></td>");
                            zx1 += Convert.ToInt32(GrandSOWI);
                            break;
                        case 3:
                            sb.Append("<td class='righttopborder'><b>" + Convert.ToInt32(GrandSPEI) + "</b></td>");
                            zx1 += Convert.ToInt32(GrandSPEI);
                            break;
                        case 4:
                            sb.Append("<td class='righttopborder'><b>" + Convert.ToInt32(GrandSACTI) + "</b></td>");
                            zx1 += Convert.ToInt32(GrandSACTI);
                            break;
                        case 5:
                            sb.Append("<td class='righttopborder'><b>" + Convert.ToInt32(GrandSPROI) + "</b></td>");
                            zx1 += Convert.ToInt32(GrandSPROI);
                            break;
                        case 6:
                            sb.Append("<td class='righttopborder'><b>" + Convert.ToInt32(GrandSTOBI) + "</b></td>");
                            zx1 += Convert.ToInt32(GrandSTOBI);
                            break;
                        case 7:
                            sb.Append("<td class='righttopborder'><b>" + Convert.ToInt32(GrandSHCWI) + "</b></td>");
                            zx1 += Convert.ToInt32(GrandSHCWI);
                            break;
                        case 8:
                            sb.Append("<td class='righttopborder'><b>" + Convert.ToInt32(GrandSOTHI) + "</b></td>");
                            zx1 += Convert.ToInt32(GrandSOTHI);
                            break;
                        case 9:
                            sb.Append("<td class='righttopborder'><b>" + Convert.ToInt32(zx1) + "</b></td>");
                            break;
                        case 10:
                            sb.Append("<td class='righttopborder'><b>" + Convert.ToInt32(GrandSTHEI) + "</b></td>");
                            zx2 += Convert.ToInt32(GrandSTHEI);
                            break;
                        case 11:
                            sb.Append("<td class='righttopborder'><b>" + Convert.ToInt32(GrandSOPI) + "</b></td>");
                            zx2 += Convert.ToInt32(GrandSOPI);
                            break;
                        case 12:
                            sb.Append("<td class='righttopborder'><b>" + Convert.ToInt32(GrandSPRAI) + "</b></td>");
                            zx2 += Convert.ToInt32(GrandSPRAI);
                            break;
                        case 13:
                            sb.Append("<td class='righttopborder'><b>" + Convert.ToInt32(zx2) + "</b></td>");
                            break;
                        case 14:
                            sb.Append("<td class='righttopborder'><b>" + Convert.ToInt32(zx1 + zx2) + "</b></td>");
                            TotalSI = Convert.ToInt32(zx1 + zx2);
                            break;
                        case 15:
                            sb.Append("<td class='righttopborder'><b>" + Getgradeandpoints(TotalSI, TotalOI, 0) + "</b></td>");
                            break;
                    }
                }
                #endregion

                #region StudentMarks -II
                Int32 zx11 = 0, zx22 = 0, TotalSII = 0;
                for (int vs = 1; vs < 16; vs++)
                {
                    switch (vs)
                    {
                        case 1:
                            sb.Append("<td class='righttopborder'><b>" + Convert.ToInt32(GrandSDOII) + "</b></td>");
                            zx11 += Convert.ToInt32(GrandSDOII);
                            break;
                        case 2:
                            sb.Append("<td class='righttopborder'><b>" + Convert.ToInt32(GrandSOWII) + "</b></td>");
                            zx11 += Convert.ToInt32(GrandSOWII);
                            break;
                        case 3:
                            sb.Append("<td class='righttopborder'><b>" + Convert.ToInt32(GrandSPEII) + "</b></td>");
                            zx11 += Convert.ToInt32(GrandSPEII);
                            break;
                        case 4:
                            sb.Append("<td class='righttopborder'><b>" + Convert.ToInt32(GrandSACTII) + "</b></td>");
                            zx11 += Convert.ToInt32(GrandSACTII);
                            break;
                        case 5:
                            sb.Append("<td class='righttopborder'><b>" + Convert.ToInt32(GrandSPROII) + "</b></td>");
                            zx11 += Convert.ToInt32(GrandSPROII);
                            break;
                        case 6:
                            sb.Append("<td class='righttopborder'><b>" + Convert.ToInt32(GrandSTOBII) + "</b></td>");
                            zx11 += Convert.ToInt32(GrandSTOBII);
                            break;
                        case 7:
                            sb.Append("<td class='righttopborder'><b>" + Convert.ToInt32(GrandSHCWII) + "</b></td>");
                            zx11 += Convert.ToInt32(GrandSHCWII);
                            break;
                        case 8:
                            sb.Append("<td class='righttopborder'><b>" + Convert.ToInt32(GrandSOTHII) + "</b></td>");
                            zx11 += Convert.ToInt32(GrandSOTHII);
                            break;
                        case 9:
                            sb.Append("<td class='righttopborder'><b>" + Convert.ToInt32(zx11) + "</b></td>");
                            break;
                        case 10:
                            sb.Append("<td class='righttopborder'><b>" + Convert.ToInt32(GrandSTHEII) + "</b></td>");
                            zx22 += Convert.ToInt32(GrandSTHEII);
                            break;
                        case 11:
                            sb.Append("<td class='righttopborder'><b>" + Convert.ToInt32(GrandSOPII) + "</b></td>");
                            zx22 += Convert.ToInt32(GrandSOPII);
                            break;
                        case 12:
                            sb.Append("<td class='righttopborder'><b>" + Convert.ToInt32(GrandSPRAII) + "</b></td>");
                            zx22 += Convert.ToInt32(GrandSPRAII);
                            break;
                        case 13:
                            sb.Append("<td class='righttopborder'><b>" + Convert.ToInt32(zx22) + "</b></td>");
                            break;
                        case 14:
                            sb.Append("<td class='righttopborder'><b>" + Convert.ToInt32(zx11 + zx22) + "</b></td>");
                            TotalSII = Convert.ToInt32(zx11 + zx22);
                            break;
                        case 15:
                            sb.Append("<td class='topborder'><b>" + Getgradeandpoints(TotalSII, TotalOII, 0) + "</b></td>");
                            break;
                    }
                }
                sb.Append("</tr>");
                #endregion

                sb.Append("</table>");
                sb.Append("</div>");

                sb.Append("<div style='margin-top:25px; ' class='leftbottomrightborder'>");
                sb.Append("<table cellSpacing='0' cellPadding='2' style='font-size:11.0pt; font-family:Calibri; width:100%; background:white;'>");
                sb.Append("<tr>");
                sb.Append("<td rowspan='3' class='rightborder' style='width:10%;height:20px;'></td>");
                sb.Append("<td rowspan='3' colspan='15' style='width:42.7%;height: 45px;vertical-align: bottom;text-align:center;' class='rightborder'>Class Teacher Teacher's Signature&emsp;&emsp;Head Master's Signature</td>");
                sb.Append("<td rowspan='3'  style='width:1%;'  class='rightborder'></td>");
                sb.Append("<td rowspan='3' colspan='15' style='width:43.7%;height: 45px;vertical-align: bottom;text-align:center;' class='rightborder'>Class Teacher Teacher's Signature&emsp;&emsp;Head Master's Signature</td>");
                sb.Append("</tr>");

                sb.Append("</table>");
                sb.Append("</div>");
                sb.Append("</div>");
                if (dtfiler.Rows.Count - 1 > y)
                    sb.Append("<p style='page-break-after:always'></p>");
            }
            using (StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + FileName + ".html", false))
            {
                sw.WriteLine(sb);
                sw.Close();
                sb = null;
            }
        }
        catch (Exception ex)
        {

        }
        return FileName + ".html";
    }

    public static string MakeImageSrcData(string filename)
    {
        FileStream fs = new FileStream(filename, FileMode.Open, FileAccess.Read);
        byte[] filebytes = new byte[fs.Length];
        fs.Read(filebytes, 0, Convert.ToInt32(fs.Length));
        return "data:image/png;base64," +
          Convert.ToBase64String(filebytes, Base64FormattingOptions.None);
    }

}