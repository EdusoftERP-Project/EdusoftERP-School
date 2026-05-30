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
public partial class Document_TecherMarkList : System.Web.UI.Page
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
    public static List<BusinessEntities> GetStudentDetailsBatchwise(string BatchCode, string ClassID, string Division)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            string condition = "";
            if (ClassID != "" && ClassID != "0")
            {
                condition += " and a.class_name='" + ClassID+"'";
            }

            if (Division != "" && Division != "0" && Division != "null")
            {
                condition += " and lower(a.division)='" + Division + "'";
            }
            string sql = string.Format(@"select distinct c.student_code,b.BatchCode,upper(a.surname) +' '+upper(a.name)+' '+upper(a.father_name) as'name',a.gr_number,a.roll_number,Roman_Keyword class,a.Division Division,case when isnull(Father_Mobile_number,0) != 0   then convert(varchar,Self_Moblie_Number)+','+convert(varchar,Father_Mobile_number)     when ISNULL(Mother_Mobile_Number,0) !=0 then convert(varchar,Self_Moblie_Number)+','+convert(varchar,Father_Mobile_number)+','+convert(varchar,Mother_Mobile_Number) else convert(varchar,Self_Moblie_Number) end 'contact' from tbladmissionfeemaster a,tblbatchmaster b,tblstudentmaster c,tblclassmaster d where a.class_name=d.class_name and applicant_type = convert(varchar,c.student_code) and a.batch_code=b.batchcode and a.batch_code = '{0}' and
b.batch_for=d.class_name and a.acadmic_year=d.acadmic_year and a.acadmic_year={1} and isnull(iscancelled,0)=0 {2} order by a.roll_number asc", BatchCode, Convert.ToInt32(HttpContext.Current.Session["Year"]), condition);

            DataTable dt = opration.GetTable4Command(sql);
            if (dt.Rows.Count > 0)
            {
                HttpContext.Current.Session["dt"] = dt;
                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();

                    //bussiness.ID = Convert.ToInt32(row["Batch_ID"]);
                    bussiness.BatchCode = Convert.ToString(row["BatchCode"]);
                    bussiness.Name = Convert.ToString(row["name"]);
                    bussiness.strClass = Convert.ToString(row["Class"]);
                    bussiness.Division = Convert.ToString(row["Division"]).ToUpper() == "NULL" ? "" : Convert.ToString(row["Division"]).ToUpper();
                    bussiness.StudentCode = Convert.ToString(row["student_code"]);
                    bussiness.RollNumber = Convert.ToInt32(row["roll_number"]);
                    bussiness.GRNumber = Convert.ToString(row["gr_number"]);
                    bussiness.SelfMobile = Convert.ToString(row["contact"]).ToUpper() == "" ? "-" : Convert.ToString(row["contact"]);
                    ilist.Add(bussiness);

                }
            }
        }
        catch (Exception)
        {
        }
        return ilist;
    }

    [WebMethod]
    public static List<BusinessEntities> GetStudentDetailsBatchwiseOnUpdation(string BatchCode, string ClassID, string Division, string CourseCode, string ExamID, string semester)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            string condition = "";
            if (ClassID != "" && ClassID != "0")
            {
                condition += " and a.class_ID='" + ClassID+"'";
            }

            if (Division != "" && Division != "0" && Division != "null")
            {
                condition += " and lower(division)='" + Division + "'";
            }
            string sql = string.Format(@"select c.student_code,b.BatchCode,upper(a.surname) +' '+upper(a.name)+' '+upper(a.father_name) as'name',a.gr_number,a.roll_number,class_name,Roman_Keyword class,division Division,case when isnull(Father_Mobile_number,0) != 0   then convert(varchar,Self_Moblie_Number)+','+convert(varchar,Father_Mobile_number)     when ISNULL(Mother_Mobile_Number,0) !=0 then convert(varchar,Self_Moblie_Number)+','+convert(varchar,Father_Mobile_number)+','+convert(varchar,Mother_Mobile_Number) else convert(varchar,Self_Moblie_Number) end 'contact'
                                         from tbladmissionfeemaster a,tblbatchmaster b,tblstudentmaster c ,tblclassmaster d
                                         where a.class_name=d.class_name and applicant_type = convert(varchar,c.student_code) and a.batch_id=b.batch_id 
                                         and   a.batch_id = '{0}' 
                                         and   a.Acadmic_Year={1}
                                         and   c.student_code in (select distinct StudentCode from tblstudentMarksDetails where Acadmic_Year={1} and batch_id ='{0}' and upper(subjectcode)=upper('{4}') {5})  and isnull(iscancelled,0)=0 {5}
                                         order by a.roll_number asc", BatchCode, Convert.ToInt32(HttpContext.Current.Session["Year"]), ExamID, semester, CourseCode, condition);
            DataTable dt = opration.GetTable4Command(sql);
            if (dt.Rows.Count > 0)
            {
                HttpContext.Current.Session["dt"] = dt;
                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();

                    bussiness.BatchCode = Convert.ToString(row["BatchCode"]);
                    bussiness.Name = Convert.ToString(row["name"]);
                    bussiness.strClass = Convert.ToString(row["Class"]);
                    bussiness.Division = Convert.ToString(row["Division"]).ToUpper() == "NULL" ? "" : Convert.ToString(row["Division"]).ToUpper();
                    bussiness.StudentCode = Convert.ToString(row["student_code"]);
                    bussiness.RollNumber = Convert.ToInt32(row["roll_number"]);
                    bussiness.GRNumber = Convert.ToString(row["gr_number"]);
                    bussiness.SelfMobile = Convert.ToString(row["contact"]).ToUpper() == "" ? "-" : Convert.ToString(row["contact"]);
                    ilist.Add(bussiness);
                }
            }
        }
        catch (Exception)
        {
        }
        return ilist;
    }

    public static void CreateWordFile(DataTable dt, string CourseCode, string Title, string ExamID, Int32 AddUpdate, Int32 column, string semester, string ClassID)
    {
        OperationClass operation = new OperationClass();
        try
        {
            DataTable dtmarks = new DataTable();
            string dataLogo = "";
            string path = HttpContext.Current.Server.MapPath("../Images/Picture3.png");
            using (FileStream fs = new FileStream(path, FileMode.Open))
            {
                byte[] byt = new byte[fs.Length];
                fs.Read(byt, 0, (int)fs.Length);
                dataLogo = HexEncoding.ToString(byt);
            }
            StringBuilder strmomreport = new StringBuilder();
            strmomreport.Append(@"{\rtf1");
            strmomreport.Append(@"{\fonttbl{\fswiss verdana;}}{\colortbl;\red0\green0\blue0;\red0\green0\blue255;");
            strmomreport.Append(@"\red0\green255\blue255;\red0\green255\blue0;");
            strmomreport.Append(@"\red255\green0\blue255;\red255\green0\blue0;");
            strmomreport.Append(@"\red255\green255\blue0;\red255\green255\blue255;}");
            strmomreport.Append(@"{\info{\title Sample RTF Document}{\author Microsoft Developer Support}}");
            string SendDate = String.Format(" {0:MMMM d, yyyy}", DateTime.Now);
            string SchoolName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");
            //strmomreport.Append(@"\par\fs26 \b");
            strmomreport.Append(@"{\pict\wmetafile8\picw170\pich60\picscalex60\picscaley40\picwgoal1979\pichgoal2399 " + dataLogo + @" }\tab"); strmomreport.Append(@"\fs28  \b " + SchoolName.ToUpper() + @"\b0 \cf0\qj");
            string Address = operation.ExecuteScalar4Command("select upper(address) from tblcompanymaster where Isselected=1");
            strmomreport.Append(@"\par \fs20 \b " + Address + @"\b0 \cf0\qc");
            strmomreport.Append(@"\par \fs20 \b ENGLISH MEDIUM \b0 \cf0\qc");
            strmomreport.Append(@"\par \fs20 \b _________________________________________________________________\cf0\ql");

            strmomreport.Append(@"\par");
            string[] Array = ExamID.Split(',');
            if (Array.Length > 0)
                if (AddUpdate == 1)
                {
                    if (Array.Length > 1)
                    {
                        string ExamName1 = operation.ExecuteScalar4Command(string.Format(@"select Exam from tblexammaster where exam_id={0}", Array[0]));
                        strmomreport.Append(@"\par\fs20\ul \b " + ExamName1.ToUpper() + @": " + CourseCode + @" MARKLIST \b0 \ul0\cf0\qc");
                    }
                    else
                    {
                        strmomreport.Append(@"\par\fs20\ul \b " + CourseCode + @" MARKLIST \b0 \ul0\cf0\qc");
                    }
                }
                else
                {
                    strmomreport.Append(@"\par\fs20\ul \b " + CourseCode + @" MARKLIST \b0 \ul0\cf0\qc");
                }
            // strmomreport.Append("");
            strmomreport.Append(@"\par\par\fs20 Section: " + Convert.ToString(dt.Rows[0]["BatchCode"]) + @"\b0 \cf0\ql\tab\tab\tab Class: " + Convert.ToString(dt.Rows[0]["Class"]) + @"\tab\tab Division: " + Convert.ToString(dt.Rows[0]["Division"]).ToUpper());
            strmomreport.Append("");
            string TeacherName = operation.ExecuteScalar4Command(string.Format(@"select teacher_name
from tblteachermaster a,tblteachersubjectentry b
where a.teacher_code=b.teachercode and b.acadamic_year={0} and 
batchcode='{1}' and class_name='{2}' and division='{3}' and subjectcode='{4}'", 
               Convert.ToInt32(HttpContext.Current.Session["year"]), Convert.ToString(dt.Rows[0]["BatchCode"]), ClassID, Convert.ToString(dt.Rows[0]["Division"]).ToUpper(),CourseCode));
            
            strmomreport.Append(@"\par\fs20 " + "Subject: " + Title + @"\b0 \cf0\ql\tab\tab\tab Teacher Name: " + Convert.ToString(TeacherName).ToUpper());
            strmomreport.Append("");

            if (Array.Length > 0)
                if (AddUpdate == 1)
                {
                    if (Array.Length > 1)
                    {
                        dtmarks = operation.GetTable4Command(string.Format(@"select MinMarks,MaxMarks from tblcoursemaster where exam={0} and ltrim(rtrim(lower(subjectCode)))='{1}' and semester={2} and batchCode='{3}' and class_name='{4}'", Array[0], CourseCode, semester, Convert.ToString(dt.Rows[0]["BatchCode"]), ClassID));
                        if (dtmarks.Rows.Count > 0)
                        {
                            strmomreport.Append(@"\par\par\fs20\b Maximum Marks: \b0 " + Convert.ToString(dtmarks.Rows[0]["MaxMarks"]) + @"\tab\tab \b Minimum Marks: \b0 " + Convert.ToString(dtmarks.Rows[0]["MinMarks"]) + @"\tab\tab \b F: \b0 FAIL \cf0\ql");
                        }
                    }
                }
            strmomreport.Append(@"\par");
            strmomreport.Append(@"\par");


            strmomreport.Append(@"{");

            strmomreport.Append(@"\trowd\intbl\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
            strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth600\clshdrawnil\trowd\trautofit1\cellx1\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
            strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth3500\clshdrawnil\trowd\cellx2\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
            //strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth2000\clshdrawnil\trowd\trautofit1\cellx3\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");

            if (Array.Length > 0)
                if (AddUpdate == 1)
                {
                    if (Array.Length == 1)
                    {
                        for (int o = 0; o < (column + 1); o++)
                        {
                            if (o == column)
                                strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth1000\clshdrawnil\trowd\trautofit1\cellx" + (3 + o) + @"\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
                            else
                                strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth500\clshdrawnil\trowd\trautofit1\cellx" + (3 + o) + @"\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
                        }
                    }
                    else
                        for (int o = 0; o < Array.Length; o++)
                        {
                            strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth600\clshdrawnil\trowd\trautofit1\cellx" + (3 + o) + @"\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
                        }
                }
                else
                {
                    for (int o = 0; o < Array.Length; o++)
                    {
                        strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth600\clshdrawnil\trowd\trautofit1\cellx" + (3 + o) + @"\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
                    }
                }

            strmomreport.Append(@"}");
            strmomreport.Append(@"{");
            strmomreport.Append(@"\fs18 \b \insrsid12612071 \hich\af1\dbch\af31505\loch\f1   RN \b0\cell\qc");
            strmomreport.Append(@"\fs18 \b Name \b0\cell\qc");
            //strmomreport.Append(@"\fs26 \b \insrsid12612071 \hich\af1\dbch\af31505\loch\f1   Marks  \b0\cell\qc");

            if (Array.Length > 0)
                if (AddUpdate == 1)
                {
                    if (Array.Length == 1)
                    {
                        for (int o = 0; o < (column + 1); o++)
                        {
                            if (o == column)
                                strmomreport.Append(@"\fs20 \b \insrsid12612071 \hich\af1\dbch\af31505\loch\f1 Total \b0\cell\qc");
                            else
                                strmomreport.Append(@"\fs20 \b   \b0\cell\qc");
                        }
                    }
                    else
                        for (int o = 0; o < Array.Length; o++)
                        {
                            string ExamName = operation.ExecuteScalar4Command(string.Format(@"select keyword from tblexammaster where exam_id={0}", Array[o]));
                            //if(ExamName.Length<9)
                            dtmarks = operation.GetTable4Command(string.Format(@"select MinMarks,MaxMarks from tblcoursemaster where exam={0} and ltrim(rtrim(lower(subjectCode)))='{1}' and semester={2} and batchcode='{3}' and class_name='{4}'", Array[o], CourseCode, semester, Convert.ToString(dt.Rows[0]["BatchCode"]), ClassID));
                            if (dtmarks.Rows.Count > 0)
                                strmomreport.Append(@"\fs18 \b " + ExamName.Trim() + @" (" + Convert.ToString(dtmarks.Rows[0]["MaxMarks"]) + @") \b0\cell\qc");
                            // else
                            //strmomreport.Append(@"\fs20 \b " + ExamName.Substring(0, 8).Trim() + @" \b0\cell\qc");
                        }
                }
                else
                    for (int o = 0; o < Array.Length; o++)
                    {
                        dtmarks = operation.GetTable4Command(string.Format(@"select MinMarks,MaxMarks from tblcoursemaster where exam={0} and ltrim(rtrim(lower(subjectCode)))='{1}' and semester={2} and batchcode='{3}'", Array[o], CourseCode, semester, Convert.ToString(dt.Rows[0]["BatchCode"])));

                        string ExamName = operation.ExecuteScalar4Command(string.Format(@"select keyword from tblexammaster where exam_id={0}", Array[o]));
                        strmomreport.Append(@"\fs20 \b " + ExamName + @" (" + Convert.ToString(dtmarks.Rows[0]["MaxMarks"]) + @") \b0\cell\qc");
                    }
            strmomreport.Append(@"}");

            for (int k = 0; k < dt.Rows.Count; k++)
            {
                strmomreport.Append(@"{");
                strmomreport.Append(@"\trowd\intbl\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
                strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth600\clshdrawnil\cellx1\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
                strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth3500\clshdrawnil\cellx2\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");

                if (Array.Length > 0)
                    if (AddUpdate == 1)
                    {
                        if (Array.Length == 1)
                        {
                            for (int o = 0; o < (column + 1); o++)
                            {
                                if (o == column)
                                    strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth1000\clshdrawnil\cellx" + (3 + o) + @"\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
                                else
                                    strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth500\clshdrawnil\cellx" + (3 + o) + @"\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
                            }
                        }
                        else
                            for (int o = 0; o < Array.Length; o++)
                            {
                                strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth500\clshdrawnil\cellx" + (3 + o) + @"\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
                            }
                    }
                    else
                        for (int o = 0; o < Array.Length; o++)
                        {
                            strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth500\clshdrawnil\cellx" + (3 + o) + @"\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
                        }
                strmomreport.Append(@"\row }");

                strmomreport.Append(@"{");
                strmomreport.Append(@"\trowd\intbl\clvertalt\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
                strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth600\clshdrawnil\trowd\trautofit1\cellx1\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
                strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth3500\clshdrawnil\trowd\cellx2\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
                if (Array.Length > 0)
                    if (AddUpdate == 1)
                    {
                        if (Array.Length == 1)
                        {
                            for (int o = 0; o < (column + 1); o++)
                            {
                                if (o == column)
                                    strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth1000\clshdrawnil\trowd\trautofit1\cellx" + (3 + o) + @"\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
                                else
                                    strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth600\clshdrawnil\trowd\trautofit1\cellx" + (3 + o) + @"\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
                            }
                        }
                        else
                            for (int o = 0; o < Array.Length; o++)
                            {
                                strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth600\clshdrawnil\trowd\trautofit1\cellx" + (3 + o) + @"\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
                            }
                    }
                    else
                        for (int o = 0; o < Array.Length; o++)
                        {
                            strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth600\clshdrawnil\trowd\trautofit1\cellx" + (3 + o) + @"\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
                        }
                strmomreport.Append(@"{");
                int loopcount = 3;
                for (int i = 0; i < loopcount; i++)
                    if (i == 0)
                        strmomreport.Append(@"\fs20 \insrsid12612071 \hich\af1\dbch\af31505\loch\f1    " + dt.Rows[k]["roll_number"].ToString() + @" \cell\qc");
                    else if (i == 1)
                        strmomreport.Append(@"\fs20  " + dt.Rows[k]["Name"].ToString() + @"\cf0\ql \cell\qc");
                    else if (i == 2)
                    {
                        if (AddUpdate != 1)
                        {
                            if (Array.Length > 0)
                                if (Array.Length == 1)
                                {
                                    for (int o = 0; o < (column + 1); o++)
                                    {
                                        strmomreport.Append(@"\fs20 \cell\qc");
                                    }
                                }
                                else
                                    for (int o = 0; o < Array.Length; o++)
                                    {
                                        strmomreport.Append(@"\fs20 \cell\qc");
                                    }
                        }
                        else
                        {
                            if (Array.Length > 0)
                                for (int o = 0; o < Array.Length; o++)
                                {
                                    string Marks = operation.ExecuteScalar4Command(string.Format(@"select Marks from tblstudentMarksDetails where exam={0} and subjectcode='{1}' and StudentCode={2} and batch_Code='{3}' and class_id='{4}' and acadmic_year={5} and semester={6}", Array[o], CourseCode, Convert.ToString(dt.Rows[k]["student_code"]), Convert.ToString(dt.Rows[k]["Batchcode"]), ClassID, Convert.ToInt32(HttpContext.Current.Session["Year"]), semester));
                                    if (Marks != "")
                                    {

                                        strmomreport.Append(@"\pard\fs20   " + Marks.ToUpper() + @" \cell\ql");

                                    }
                                    else
                                        strmomreport.Append(@"\fs20 \cell\qc");
                                }
                        }
                    }
                    else
                        strmomreport.Append(@"\fs20 \cell\qc");

                strmomreport.Append(@"}");
                strmomreport.Append(@"}");
            }
            strmomreport.Append(@"{");
            strmomreport.Append(@"\trowd\intbl\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
            strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth600\clshdrawnil\cellx1\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
            strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth3500\clshdrawnil\cellx2\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");

            if (Array.Length > 0)
                if (AddUpdate == 1)
                {
                    if (Array.Length == 1)
                    {
                        for (int o = 0; o < (column + 1); o++)
                        {
                            if (o == column)
                                strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth1000\clshdrawnil\cellx" + (3 + o) + @"\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
                            else
                                strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth600\clshdrawnil\cellx" + (3 + o) + @"\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
                        }
                    }
                    else
                        for (int o = 0; o < Array.Length; o++)
                        {
                            strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth600\clshdrawnil\cellx" + (3 + o) + @"\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
                        }
                }
                else
                    for (int o = 0; o < Array.Length; o++)
                    {
                        strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth600\clshdrawnil\cellx" + (3 + o) + @"\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
                    }
            strmomreport.Append(@"\row }");
            strmomreport.Append(@"{\rtf1\ansi\deff0 {\footer\qr{ Page {\field{\*\fldinst {PAGE}}{\fldrslt {Refresh >F9<}}} of {\field{\*\fldinst {SECTIONPAGES}}{\fldrslt {Refresh >F9<}}}}\par}} ");
            strmomreport.Append(@"\par\par\par\fs20 \b TEACHER NAME \tab\tab\tab\tab\tab\tab\tab\tab SIGN & DATE\b0 \cf0\qc");

            strmomreport.Append(@"}");
            strmomreport.Append("}");

            using (StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/teachermarklist.doc"), false))
            {
                sw.Write(strmomreport);
                sw.Close();
                strmomreport = null;
            }

        }
        catch (Exception)
        {

        }
    }

    [WebMethod]
    public static string CreateMarksheet(string CourseCode, string Title, string ExamID, string semester, Int32 AddUpdate, Int32 column, string ClassID)
    {
        string strmsg = "Error";
        try
        {
            DataTable dt = (DataTable)HttpContext.Current.Session["dt"];
            CreateWordFile(dt, CourseCode, Title, ExamID, AddUpdate, column, semester, ClassID);
            strmsg = "Success";
        }
        catch (Exception)
        {
            strmsg = "Error";
        }
        return strmsg;
    }

}
