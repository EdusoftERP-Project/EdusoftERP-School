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

public partial class Reports_ExamAttendanceReport : System.Web.UI.Page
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
    public static List<BusinessEntities> GetStudentDetailsSemesterWiseDegree(int type, string semester, int ExamEnd, string batchcode, string ExamCode, int ExamAttempt)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            string table = "", tablesub = "";
            if (type == 2)
            {
                table = "tblreexamstudentdetails";
                tablesub = "tblreexamsubjectcode";

            }
            else
            {
                table = "tblAtktexamstudentdetails";
                tablesub = "tblAtktexamsubjectcode";
            }
            string condition = "", orderClause = "";

            if (batchcode != "")
            {
                if (batchcode.ToLower() != "yyy")
                {
                    condition = condition + " and b.batch_ID in (select Batch_ID from tblbatchmaster where rtrim(ltrim(lower(BatchCode))) = '" + batchcode.ToLower().Trim() + "' and Acadmic_Year=" + Convert.ToInt32(HttpContext.Current.Session["Year"]) + ")";
                }
                orderClause = " order by a.Roll_Number asc";
            }

            if (semester != "" && semester != "0")
            {
                condition += " and c.semester=" + semester;
            }
            if (ExamCode != "YYY" && ExamCode != "0")
            {
                condition += " and d.subjectcode= '" + ExamCode + "' ";
            }
            if (ExamAttempt != 0)
            {
                condition += " and examattempt= " + ExamAttempt + " ";
            }
            if (ExamEnd != 0)
            {
                condition += " and d.exam= " + ExamEnd + " ";
            }
            if (ExamCode.ToUpper() == "YYY")
            {
                condition += @" and c.semester=d.Semester and c.Acadmic_year=d.Acadmic_Year and 
c.StudentCode=d.StudentCode and Convert(varchar,c.StudentCode)=a.Applicant_type
and c.batch_id=d.batch_id and d.batch_id=b.batch_id and d.batch_id=a.batch_id ";
            }

            DataTable dt = opration.GetTable4Command(string.Format(@"select distinct BatchCode,a.Surname +' '+a.Father_Name+' '+ a.name as 'Name',
isnull(a.Roll_Number,0) RN,convert(varchar,Applicant_type) as 'Student_Code',convert(varchar,c.Created_on,103) as
'date',b.batch_id,c.class,division,d.subjectCode,d.Title,b.stream,e.Self_Moblie_Number contact
from tbladmissionfeemaster a, tblbatchmaster b, {2} c, {3} d , tblstudentmaster e
where  b.batch_id=c.batch_id and a.applicant_Type=convert(varchar,c.studentcode) and c.id=d.reexamid  and c.studentcode=convert(varchar,e.student_code) 
and  a.acadmic_year={0} and isnull(iscancelled,0) = 0 {1} order by RN", 
Convert.ToInt32(HttpContext.Current.Session["Year"]), condition, table, tablesub));

            if (dt.Rows.Count > 0)
            {
                HttpContext.Current.Session["dt"] = dt;
                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();

                    bussiness.ID = Convert.ToInt32(row["Batch_ID"]);
                    bussiness.BatchCode = Convert.ToString(row["BatchCode"]);
                    bussiness.Name = Convert.ToString(row["name"]);
                    bussiness.Class = Convert.ToInt32(row["Class"]);
                    bussiness.Division = Convert.ToString(row["division"]).ToUpper() == "NULL" ? "" : Convert.ToString(row["division"]).ToUpper();
                    bussiness.StudentCode = Convert.ToString(row["student_code"]);
                    bussiness.RollNumber = Convert.ToInt32(row["RN"]);
                    //bussiness.SubjectCode = Convert.ToString(row["subjectcode"]);
                    bussiness.SubjectCode = Convert.ToString(row["Title"]);
                    bussiness.Date = Convert.ToString(row["Date"]);

                    string subject = opration.ExecuteScalar4Command(string.Format(@"select distinct title from tblcoursemaster 
                where  semester={0} and acadmic_year={1} and upper(subjectcode)='{2}'",
                semester, Convert.ToInt32(HttpContext.Current.Session["Year"]), ExamCode, batchcode));
                    bussiness.Subject = subject;
                    //bussiness.GRNumber = Convert.ToString(row["gr_number"]);
                    bussiness.SelfMobile = Convert.ToString(row["contact"]).ToUpper() == "" ? "-" : Convert.ToString(row["contact"]);

                    string sqlsmsquery = string.Format(@"select isnull(Self_Moblie_Number,'0') 'Self_Moblie_Number',isnull(Father_Mobile_number,'0') 'Father_Mobile_number',isnull(Mother_Mobile_Number,'0') 'Mother_Mobile_Number',Student_Email,Father_Email,Mother_Email
                                            from tblstudentmaster where Convert(varchar,student_code)='{0}'", Convert.ToString(row["student_code"]));
                    DataTable dt1 = opration.GetTable4Command(sqlsmsquery);
                    if (dt1.Rows.Count > 0)
                    {
                        string sm = "", fm = "", mm = "";
                        if (dt1.Rows[0]["Student_Email"] != null || dt1.Rows[0]["Student_Email"] != "0")
                            if (Convert.ToString(dt1.Rows[0]["Student_Email"]).Length > 5)
                                sm = Convert.ToString(dt1.Rows[0]["Student_Email"]);
                        if (dt1.Rows[0]["Father_Email"] != null || dt1.Rows[0]["Father_Email"] != "0")
                            if (Convert.ToString(dt1.Rows[0]["Father_Email"]).Length > 5)
                                fm = Convert.ToString(dt1.Rows[0]["Father_Email"]);
                        if (dt1.Rows[0]["Mother_Email"] != null || dt1.Rows[0]["Mother_Email"] != "0")
                            if (Convert.ToString(dt1.Rows[0]["Mother_Email"]).Length > 5)
                                mm = Convert.ToString(dt1.Rows[0]["Mother_Email"]);
                        bussiness.SelfMail = (sm + " " + fm + " " + mm).Trim();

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
                        bussiness.SelfMail = "";
                        bussiness.FatherMobile = "";
                    }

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
    public static List<BusinessEntities> GetStudentDetailsSemesterWiseJunior(int ExamAttempt,int ExamEnd ,string batchcode ,string ExamCode)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
                      
            string condition = "", orderClause = "";

            if (batchcode != "")
            {
                if (batchcode.ToLower() != "yyy")
                {
                    condition = condition + " and b.batch_ID in (select Batch_ID from tblbatchmaster where rtrim(ltrim(lower(BatchCode))) = '" + batchcode.ToLower().Trim() + "' and Acadmic_Year=" + Convert.ToInt32(HttpContext.Current.Session["Year"]) + ")";
                }
                orderClause = " order by a.Roll_Number asc";
            }

            
            if (ExamCode != "YYY" && ExamCode != "0")
            {
                condition += " and d.subjectcode= '" + ExamCode + "' ";
            }
            if (ExamAttempt != 0)
            {
                condition += " and examattempt= " + ExamAttempt + " ";
            }
            if (ExamEnd != 0)
            {
                condition += " and d.exam= " + ExamEnd + " ";
            }

            DataTable dt = opration.GetTable4Command(string.Format(@"select distinct BatchCode,a.Surname +' '+a.Father_Name+' '+ a.name as 'Name',
isnull(a.Roll_Number,0) RN,convert(varchar,Applicant_type) as 'Student_Code',convert(varchar,c.Created_on,103) as
'date',b.batch_id,c.class,division,d.subjectCode,d.Title,b.stream,e.Self_Moblie_Number contact
from tbladmissionfeemaster a, tblbatchmaster b, tblreexamstudentdetails c, tblreexamsubjectcode d , tblstudentmaster e
where  b.batch_id=c.batch_id and a.applicant_Type=convert(varchar,c.studentcode) and c.id=d.reexamid  and c.studentcode=convert(varchar,e.student_code) 
and  a.acadmic_year={0} and isnull(iscancelled,0) = 0 {1} order by RN",
Convert.ToInt32(HttpContext.Current.Session["Year"]), condition));

            if (dt.Rows.Count > 0)
            {
                HttpContext.Current.Session["dt"] = dt;
                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();

                    bussiness.ID = Convert.ToInt32(row["Batch_ID"]);
                    bussiness.BatchCode = Convert.ToString(row["BatchCode"]);
                    bussiness.Name = Convert.ToString(row["name"]);
                    bussiness.Class = Convert.ToInt32(row["Class"]);
                    bussiness.Division = Convert.ToString(row["division"]).ToUpper() == "NULL" ? "" : Convert.ToString(row["division"]).ToUpper();
                    bussiness.StudentCode = Convert.ToString(row["student_code"]);
                    bussiness.RollNumber = Convert.ToInt32(row["RN"]);
                    //bussiness.SubjectCode = Convert.ToString(row["subjectcode"]);
                    bussiness.SubjectCode = Convert.ToString(row["Title"]);
                    bussiness.Date = Convert.ToString(row["Date"]);

                    string subject = opration.ExecuteScalar4Command(string.Format(@"select distinct title from tblcoursemaster 
                where  acadmic_year={0} and upper(subjectcode)='{1}'",
                Convert.ToInt32(HttpContext.Current.Session["Year"]), ExamCode, batchcode));
                    bussiness.Subject = subject;
                    //bussiness.GRNumber = Convert.ToString(row["gr_number"]);
                    bussiness.SelfMobile = Convert.ToString(row["contact"]).ToUpper() == "" ? "-" : Convert.ToString(row["contact"]);

                    string sqlsmsquery = string.Format(@"select isnull(Self_Moblie_Number,'0') 'Self_Moblie_Number',isnull(Father_Mobile_number,'0') 'Father_Mobile_number',isnull(Mother_Mobile_Number,'0') 'Mother_Mobile_Number',Student_Email,Father_Email,Mother_Email
                                            from tblstudentmaster where Convert(varchar,student_code)='{0}'", Convert.ToString(row["student_code"]));
                    DataTable dt1 = opration.GetTable4Command(sqlsmsquery);
                    if (dt1.Rows.Count > 0)
                    {
                        string sm = "", fm = "", mm = "";
                        if (dt1.Rows[0]["Student_Email"] != null || dt1.Rows[0]["Student_Email"] != "0")
                            if (Convert.ToString(dt1.Rows[0]["Student_Email"]).Length > 5)
                                sm = Convert.ToString(dt1.Rows[0]["Student_Email"]);
                        if (dt1.Rows[0]["Father_Email"] != null || dt1.Rows[0]["Father_Email"] != "0")
                            if (Convert.ToString(dt1.Rows[0]["Father_Email"]).Length > 5)
                                fm = Convert.ToString(dt1.Rows[0]["Father_Email"]);
                        if (dt1.Rows[0]["Mother_Email"] != null || dt1.Rows[0]["Mother_Email"] != "0")
                            if (Convert.ToString(dt1.Rows[0]["Mother_Email"]).Length > 5)
                                mm = Convert.ToString(dt1.Rows[0]["Mother_Email"]);
                        bussiness.SelfMail = (sm + " " + fm + " " + mm).Trim();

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
                        bussiness.SelfMail = "";
                        bussiness.FatherMobile = "";
                    }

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
    public static string CreateMarksheet(int type, string examcode, string semester, string batchcode, string exam_type)
    {
        string strmsg = "Error";
        try
        {
            DataTable dt = (DataTable)HttpContext.Current.Session["dt"];
            CreateWordFile(dt, type, examcode, semester, batchcode, exam_type);
            strmsg = "Success";
        }
        catch (Exception ex)
        {
            strmsg = "Error";
        }
        return strmsg;
    }

    public static void CreateWordFile(DataTable dt, int type, string examcode, string semester, string batchcode, string exam_type)
    {
        OperationClass operation = new OperationClass();
        try
        {
            string exam = "";

            StringBuilder strmomreport = new StringBuilder();
            strmomreport.Append(@"{\rtf1");
            strmomreport.Append(@"{\fonttbl{\fswiss verdana;}}{\colortbl;\red0\green0\blue0;\red0\green0\blue255;");
            strmomreport.Append(@"\red0\green255\blue255;\red0\green255\blue0;");
            strmomreport.Append(@"\red255\green0\blue255;\red255\green0\blue0;");
            strmomreport.Append(@"\red255\green255\blue0;\red255\green255\blue255;}");
            strmomreport.Append(@"{\info{\title Sample RTF Document}{\author Microsoft Developer Support}}");
            //strmomreport.Append(@"{\pict\wmetafile8\picw170\pich30\picscalex50\picscaley25\picwgoal1979\pichgoal2399 " + data + " }");
            strmomreport.Append(@"{\footer\pard\qr\brdrt\brdrs\brdrw10\brsp100");
            strmomreport.Append(@"\fs18 Attendance List - Page ");
            strmomreport.Append(@"{\field{\*\fldinst PAGE}{\fldrslt 1}} ");
            strmomreport.Append(@"{\field{\*\fldinst}} \par}");

            string SendDate = String.Format(" {0:MMMM d, yyyy}", DateTime.Now);
            string CollegeName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");

            strmomreport.Append(@"\par\fs32 \b " + CollegeName + @"\b0\cf0\qc");

            strmomreport.Append(@"\par\fs20\cf0\qc");
            string examtype = "";
            if (type == 2)
            {
                examtype = "RE-";

            }
            else if (type == 3)
            { examtype = "ATKT-"; }
            if (semester == "0")
                semester = "  ----";

            string collegeYear = operation.ExecuteScalar4Command("select acadmicyear from tblcompanymaster where Isselected=1");
            strmomreport.Append(@"\par\fs22 \b " + examtype + @"EXAMINATION ATTENDANCE SHEET-" + collegeYear + @"\b0\b0 \ul0\cf0\qc");
            strmomreport.Append(@"\par\fs22 \b " + exam_type + @"\b0\b0 \ul0\cf0\qc");


            string subjectName = operation.ExecuteScalar4Command(string.Format("select Lower(title) from tblcoursemaster where subjectcode='{0}' and acadmic_year={1} and batch_id='{2}'", examcode, Convert.ToInt32(HttpContext.Current.Session["Year"]), batchcode));

            // strmomreport.Append("");
            //            strmomreport.Append(@"\par\par\fs20\cf0\ql Subject code: " + examcode + @" \tab\tab Stream: " + Convert.ToString(dt.Rows[0]["stream"]) + @" \tab Semester:" + semester + @"  \cf0\ql");
            strmomreport.Append(@"\par\par\fs20\cf0\ql Class: " + Convert.ToString(dt.Rows[0]["BatchCode"]) + @" \tab\tab Stream: " + Convert.ToString(dt.Rows[0]["stream"]) + @" \tab Semester:" + semester + @"  \cf0\ql");
            strmomreport.Append(@"\par\fs20 \cf0\ql Subject Name: " + subjectName.ToUpper() + @"\cf0\ql");
            strmomreport.Append(@"\par\fs20 \cf0\ql Subject code: " + examcode + @" \tab\tab Date:________________ \tab  Block No:_______\cf0\ql");
            // strmomreport.Append(@"\par\fs20 \cf0\ql Date:________________\tab\tab   Block No:_______\cf0\ql");

            strmomreport.Append("");
            //strmomreport.Append("");
            //strmomreport.Append(@"\par\fs26 Batch Code :\cf0");
            //strmomreport.Append("	");
            //strmomreport.Append(@"\par");
            //strmomreport.Append(@"\par");
            // strmomreport.Append(@"\par\fs26\ If has been decided to hold the following meetings of the Management Committe of the Board as per the date, time and venue herein mentioned below: \cf0");
            //strmomreport.Append("	");
            strmomreport.Append(@"\par");
            strmomreport.Append(@"\par");


            strmomreport.Append(@"{");

            strmomreport.Append(@"\trowd\intbl\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
            strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth700\clshdrawnil\trowd\trautofit1\cellx1\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
            strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth2000\clshdrawnil\trowd\cellx2\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
            strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth700\clshdrawnil\trowd\trautofit1\cellx3\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
            strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth4500\clshdrawnil\trowd\trautofit1\cellx4\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
            strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth1500\clshdrawnil\trowd\trautofit1\cellx5\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
            //string[] Array = ExamID.Split(',');
            //if (Array.Length > 0)
            //    for (int o = 0; o < Array.Length; o++)
            //    {
            //        strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth1000\clshdrawnil\trowd\trautofit1\cellx" + (3 + o) + @"\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
            //    }
            strmomreport.Append(@"}");
            strmomreport.Append(@"{");
            strmomreport.Append(@"\fs20 \b \insrsid12612071 \hich\af1\dbch\af31505\loch\f1  Sr\b0\cell\qc");
            strmomreport.Append(@"\fs20 \b \insrsid12612071 \hich\af1\dbch\af31505\loch\f1  Class \b0\cell\qc");
            strmomreport.Append(@"\fs20 \b \insrsid12612071 \hich\af1\dbch\af31505\loch\f1  RN \b0\cell\qc");
            strmomreport.Append(@"\fs20 \b \insrsid12612071 \hich\af1\dbch\af31505\loch\f1  Name  \b0\cell\qc");
            strmomreport.Append(@"\fs20 \b \insrsid12612071 \hich\af1\dbch\af31505\loch\f1  Sign \b0\cell\qc");

            //if (Array.Length > 0)
            //    for (int o = 0; o < Array.Length; o++)
            //    {
            //        string ExamName = operation.ExecuteScalar4Command(string.Format(@"select Exam from tblexammaster where exam_id={0}", Array[o]));
            //        strmomreport.Append(@"\fs26 \b \insrsid12612071 \hich\af1\dbch\af31505\loch\f1 " + ExamName.Substring(0, 8).Trim() + @" \b0\cell\qc");
            //    }
            strmomreport.Append(@"}");

            for (int k = 0; k < dt.Rows.Count; k++)
            {
                strmomreport.Append(@"{");
                strmomreport.Append(@"\trowd\intbl\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
                strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth700\clshdrawnil\cellx1\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
                strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth2000\clshdrawnil\cellx2\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
                strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth700\clshdrawnil\cellx3\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
                strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth4500\clshdrawnil\cellx4\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
                strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth1500\clshdrawnil\cellx5\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
                //Array = ExamID.Split(',');
                //if (Array.Length > 0)
                //    for (int o = 0; o < Array.Length; o++)
                //    {
                //        strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth700\clshdrawnil\cellx" + (3 + o) + @"\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
                //    }
                strmomreport.Append(@"\row }");

                strmomreport.Append(@"{");
                strmomreport.Append(@"\trowd\intbl\clvertalt\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
                strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth700\clshdrawnil\trowd\trautofit1\cellx1\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
                strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth2000\clshdrawnil\trowd\cellx2\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
                strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth700\clshdrawnil\trowd\trautofit1\cellx3\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
                strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth4500\clshdrawnil\trowd\trautofit1\cellx4\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
                strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth1500\clshdrawnil\trowd\trautofit1\cellx5\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
                //if (Array.Length > 0)
                //    for (int o = 0; o < Array.Length; o++)
                //    {
                //        strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth1000\clshdrawnil\trowd\trautofit1\cellx" + (3 + o) + @"\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
                //    }
                strmomreport.Append(@"{");
                for (int i = 0; i < 5; i++)
                    if (i == 0)
                        strmomreport.Append(@"\fs20 \insrsid12612071 \hich\af1\dbch\af31505\loch\f1    " + (k + 1) + @" \cell\qc");
                    else if (i == 1)
                        strmomreport.Append(@"\fs20  " + dt.Rows[k]["BatchCode"].ToString() + @"\cf0\ql \cell\qc");
                    else if (i == 2)
                        strmomreport.Append(@"\fs20  " + dt.Rows[k]["rn"].ToString() + @"\cf0\ql \cell\qc");
                    else if (i == 3)
                        strmomreport.Append(@"\fs20  " + dt.Rows[k]["Name"].ToString() + @"\cf0\ql \cell\qc");
                    else
                        strmomreport.Append(@"\fs20  \cf0\ql \cell\qc");


                strmomreport.Append(@"}");
                strmomreport.Append(@"}");
            }
            strmomreport.Append(@"{");
            strmomreport.Append(@"\trowd\intbl\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
            strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth700\clshdrawnil\cellx1\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
            strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth2000\clshdrawnil\cellx2\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
            strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth700\clshdrawnil\cellx3\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
            strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth4500\clshdrawnil\cellx4\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
            strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth1500\clshdrawnil\cellx5\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");

            //if (Array.Length > 0)
            //     for (int o = 0; o < Array.Length; o++)
            //     {
            //         strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth1000\clshdrawnil\cellx" + (3 + o) + @"\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
            //     }
            strmomreport.Append(@"\row }");

            strmomreport.Append(@"\par\fs20 Total No. of Student: " + dt.Rows.Count.ToString() + @" \cf0\ql    Present Students: ______     Absent Students: ______\cf0\ql");
            strmomreport.Append(@"\par\par\par\par\fs20 Supervisor Signature \tab\tab Exam Incharge Signature \tab\tab Principal's Signature\cf0\ql");

            strmomreport.Append(@"}");
            strmomreport.Append("}");


            using (StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/studentlist.doc"), false))
            {
                sw.Write(strmomreport);
                sw.Close();
                strmomreport = null;
            }

        }
        catch (Exception ex)
        {

        }
    }

    [WebMethod]
    public static List<string> GetBatchCodeOnKeyEnter(Int32 DegreeJunior, string BatchCode)
    {
        List<string> ilist = new List<string>();
        OperationClass opration = new OperationClass();
        try
        {
            string selectstatment = "";
            if(DegreeJunior==3)
            {
                 selectstatment = string.Format(@"SELECT distinct UPPER(BatchCode) BatchCode,UPPER(Batch_for) Batch_for,class,upper(Divison) 
Divison,Total_Fee,isnull(Current_Strength,0) Current_Strength,Max_student_Class,batch_Id,acadmic_year FROM tblbatchmaster where acadmic_year={0} 
and batchCode like '{1}%' and Class in (13,14,15) order by class", Convert.ToInt32(HttpContext.Current.Session["Year"]), BatchCode.Trim());
            }
            else
            {
                 selectstatment = string.Format(@"SELECT distinct UPPER(BatchCode) BatchCode,UPPER(Batch_for) Batch_for,class,upper(Divison) 
Divison,Total_Fee,isnull(Current_Strength,0) Current_Strength,Max_student_Class,batch_Id,acadmic_year FROM tblbatchmaster where acadmic_year={0} 
and batchCode like '{1}%' and Class in (11,12) order by class", Convert.ToInt32(HttpContext.Current.Session["Year"]), BatchCode.Trim());
            }
            

            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                    ilist.Add(Convert.ToString(rows["BatchCode"]) + "|" +
                        Convert.ToString(rows["Batch_for"]) + "|" +
                        Convert.ToString(rows["class"]) + "|" +
                        Convert.ToString(rows["divison"]) + "|" +
                        Convert.ToString(rows["total_fee"]) + "|" +
                        Convert.ToString(rows["Current_Strength"]) + "|" +
                        Convert.ToString(rows["Max_student_Class"]) + "|" +
                        Convert.ToString(rows["batch_id"]) + " | " +
                        Convert.ToString(rows["acadmic_year"]).ToUpper());

            }

        }
        catch (Exception ex)
        {
        }
        return ilist;
    }

    [WebMethod]
    public static List<string> GetSubjectCodewithbatchidsemesterdegree(Int32 DegreeJunior, Int32 type, string semester, Int32 ExamEnd, Int32 batchid, string SubjectCode)
    {
    List<string> ilist = new List<string>();
        OperationClass opration = new OperationClass();
        try
        {
            string selectstatment = "";

            if (type == 2)
            {
//                selectstatment = string.Format(@"select distinct SubjectCode,Title,Number=(select COUNT(*) from tblreexamsubjectcode b 
//where (subjectCode like '{3}%' or Title like '{3}%') and 
//Exam={1} and Semester='{0}' and Batch_ID={2} and a.SubjectCode=b.SubjectCode and acadmic_year={4})
//from tblreexamsubjectcode a
//where (subjectCode like '{3}%' or Title like '{3}%') and 
//Exam={1} and Semester='{0}' and Batch_ID={2} and acadmic_year={4}", semester, ExamEnd, batchid, SubjectCode, HttpContext.Current.Session["Year"]);

                selectstatment = string.Format(@"select distinct SubjectCode,Title,Number=(select COUNT(*) from tblreexamsubjectcode b 
where (subjectCode like '{3}%' or Title like '{3}%') and 
Exam={1} and Semester='{0}' and Batch_ID={2} and a.SubjectCode=b.SubjectCode and acadmic_year={4})
from tblreexamsubjectcode a,tbladmissionfeemaster b
where (subjectCode like '{3}%' or Title like '{3}%') and 
Exam={1} and Semester='{0}' and a.Batch_ID={2} and a.acadmic_year={4}
and a.Batch_ID=b.Batch_ID and convert(varchar,a.StudentCode)=Applicant_type", semester, ExamEnd, batchid, SubjectCode, HttpContext.Current.Session["Year"]);


            }
            else
            {
//                selectstatment = string.Format(@"select distinct SubjectCode,Title,Number=(select COUNT(*) from tblAtktexamsubjectcode b 
//where (subjectCode like '{3}%' or Title like '{3}%') and 
//Exam={1} and Semester='{0}' and Batch_ID={2} and a.SubjectCode=b.SubjectCode and acadmic_year={4})
//from tblAtktexamsubjectcode a
//where (subjectCode like '{3}%' or Title like '{3}%') and 
//Exam={1} and Semester='{0}' and Batch_ID={2} and acadmic_year={4}", semester, ExamEnd, batchid, SubjectCode, HttpContext.Current.Session["Year"]);

                selectstatment = string.Format(@"select distinct SubjectCode,Title,Number=(select COUNT(*) from tblAtktexamsubjectcode b 
where (subjectCode like '{3}%' or Title like '{3}%') and 
Exam={1} and Semester='{0}' and Batch_ID={2} and a.SubjectCode=b.SubjectCode and acadmic_year={4})
from tblAtktexamsubjectcode a,tbladmissionfeemaster b
where (subjectCode like '{3}%' or Title like '{3}%') and 
Exam={1} and Semester='{0}' and a.Batch_ID={2} and a.acadmic_year={4}
and a.Batch_ID=b.Batch_ID and convert(varchar,a.StudentCode)=Applicant_type ", semester, ExamEnd, batchid, SubjectCode, HttpContext.Current.Session["Year"]);
            }
       
                DataTable dt = opration.GetTable4Command(selectstatment);

            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                    ilist.Add(Convert.ToString(rows["SubjectCode"]) + " | " + Convert.ToString(rows["title"]) + "|" + Convert.ToString(rows["Number"]));

            }

        }
        catch (Exception ex)
        {
        }
        return ilist;
    }

    [WebMethod]
    public static List<string> GetSubjectCodewithbatchidsemesterjunior(int ExamAttempt, int ExamEnd, Int32 batchid, string SubjectCode)
    {
     List<string> ilist = new List<string>();
        OperationClass opration = new OperationClass();
        try
        {
            string selectstatment = "";

            selectstatment = string.Format(@"select distinct SubjectCode,Title,
Number=(select COUNT(*) from tblreexamsubjectcode b,tblreexamstudentdetails d
where (subjectCode like '{3}%' or Title like '{3}%') and Exam={1} and b.Batch_ID={2} 
and b.Acadmic_Year={4} and b.ReExamID=d.ID and ExamAttempt={0} and a.SubjectCode=b.SubjectCode)
from tblreexamsubjectcode a,tblreexamstudentdetails c
where (subjectCode like '{3}%' or Title like '{3}%') and 
Exam={1} and a.Batch_ID={2} and a.Acadmic_Year={4} and
a.ReExamID=c.ID and ExamAttempt={0}", ExamAttempt, ExamEnd, batchid, SubjectCode, HttpContext.Current.Session["Year"]);

            DataTable dt = opration.GetTable4Command(selectstatment);

            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                    ilist.Add(Convert.ToString(rows["SubjectCode"]) + " | " + Convert.ToString(rows["title"]) + "|" + Convert.ToString(rows["Number"]));

            }

        }
        catch (Exception ex)
        {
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
