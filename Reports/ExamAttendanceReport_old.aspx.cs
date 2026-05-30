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
public partial class Document_ExamAttendanceSheet : System.Web.UI.Page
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
    public static List<BusinessEntities> GetStudentDetailsSemesterWise(string ExamCode, int type, string semester, string batchcode, int ExamEnd, int ExamAttempt)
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
                    condition = condition + " and b.batch_ID in (select Batch_ID from tblbatchmaster where rtrim(ltrim(lower(BatchCode))) like '" + batchcode.ToLower().Trim() + "%' and Acadmic_Year=" + Convert.ToInt32(HttpContext.Current.Session["Year"]) + ")";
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

            //            DataTable dt = opration.GetTable4Command(
            //                                string.Format(@"select distinct BatchCode,
            //
            //a.Surname +' '+
            //a.Father_Name+' '+ a.name as 'Name', 
            //isnull(a.Roll_Number,0) RN,
            //convert(varchar,Applicant_type) as 'Student_Code',
            //
            //convert(varchar,c.Created_on,103) 'date',a.batch_id,c.class,division,subjectCode,b.stream,e.Self_Moblie_Number contact
            //
            //from tbladmissionfeemaster a	
            //inner join {0} c on Applicant_type=convert(varchar,studentcode)
            //inner join tblbatchmaster b on  a.batch_id = b.batch_id inner join  {1} d on c.id=d.reExamid ,tblstudentmaster e
            //where  a.acadmic_year=2 and Applicant_type=convert(varchar,e.student_code) and exam={3}  and isnull(iscancelled,0) = 0 {2} order by BatchCode asc,rn asc ", table, tablesub, condition, ExamEnd));
            DataTable dt = opration.GetTable4Command(string.Format(@"select distinct BatchCode,a.Surname +' '+a.Father_Name+' '+ a.name as 'Name',
isnull(a.Roll_Number,0) RN,convert(varchar,Applicant_type) as 'Student_Code',convert(varchar,c.Created_on,103) as
                        'date',b.batch_id,c.class,division,d.subjectCode,substring(d.Title,1,20) Title,b.stream,e.Self_Moblie_Number contact
from tbladmissionfeemaster a, tblbatchmaster b, {2} c, {3} d , tblstudentmaster e
where  b.batch_id=c.batch_id and a.applicant_Type=convert(varchar,c.studentcode) and c.id=d.reexamid  and c.studentcode=convert(varchar,e.student_code) 
          and  a.acadmic_year={0} and isnull(iscancelled,0) = 0 {1} order by RN", Convert.ToInt32(HttpContext.Current.Session["Year"]), condition, table, tablesub));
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
    //old page
    [WebMethod]
    public static List<BusinessEntities> GetStudentDetailsBatchwise(string ExamCode, int type, string semester, int ExamEnd, int ExamAttempt)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            string sql = "";
            //string sql = string.Format("select c.student_code,a.batch_id,BatchCode,upper(a.surname)  +' '+upper(a.name)+' '+upper(a.father_name) as'name',a.gr_number,a.roll_number,class,Divison,case when isnull(Father_Mobile_number,0) != 0   then convert(varchar,Self_Moblie_Number)+','+convert(varchar,Father_Mobile_number)     when ISNULL(Mother_Mobile_Number,0) !=0 then convert(varchar,Self_Moblie_Number)+','+convert(varchar,Father_Mobile_number)+','+convert(varchar,Mother_Mobile_Number) else convert(varchar,Self_Moblie_Number) end 'contact' from tbladmissionfeemaster a,tblbatchmaster b,tblstudentmaster c where applicant_type = convert(varchar,c.student_code) and a.batch_id=b.batch_id and a.batch_id in(select distinct Batch_ID from tblbatchmaster where lower(ltrim(rtrim(BatchCode)))=lower(ltrim(rtrim('{0}'))) and Acadmic_Year={1}) and c.student_code not in (select StudentCode from tblstudentMarksDetails where Acadmic_Year={1} and batch_id in(select distinct Batch_ID from tblbatchmaster where lower(ltrim(rtrim(BatchCode)))=lower(ltrim(rtrim('{0}'))))) order by c.student_code", BatchCode, Convert.ToInt32(HttpContext.Current.Session["Year"]));
            if (type == 1)
            {
                sql = string.Format(@"select b.stream,c.student_code,a.batch_id,BatchCode,upper(a.surname)  +' '+upper(a.name)+' '+upper(a.father_name) as'name',a.gr_number,a.roll_number,class,Divison,case when isnull(Father_Mobile_number,0) != 0   then convert(varchar,Self_Moblie_Number)+','+convert(varchar,Father_Mobile_number)     when ISNULL(Mother_Mobile_Number,0) !=0 then convert(varchar,Self_Moblie_Number)+','+convert(varchar,Father_Mobile_number)+','+convert(varchar,Mother_Mobile_Number) else convert(varchar,Self_Moblie_Number) end 'contact' from tbladmissionfeemaster a,tblbatchmaster b,tblstudentmaster c where applicant_type = convert(varchar,c.student_code) and a.batch_id=b.batch_id and a.batch_id = {0} and isnull(iscancelled,0)=0 order by a.roll_number asc", ExamCode, Convert.ToInt32(HttpContext.Current.Session["Year"]));
            }
            //student details for rexam student
            else if (type == 2)
            {
                sql = string.Format(@"select b.stream,c.student_code,a.batch_id,BatchCode,upper(a.surname)  +' '+upper(a.name)+' '+upper(a.father_name) as'name',
                a.gr_number,a.roll_number,class,Divison,case when isnull(Father_Mobile_number,0) != 0   then convert(varchar,Self_Moblie_Number)+','+convert(varchar,Father_Mobile_number)     when ISNULL(Mother_Mobile_Number,0) !=0 then convert(varchar,Self_Moblie_Number)+','+convert(varchar,Father_Mobile_number)+','+convert(varchar,Mother_Mobile_Number) else convert(varchar,Self_Moblie_Number) end 'contact' 
                from tbladmissionfeemaster a,tblbatchmaster b,tblstudentmaster c where applicant_type = convert(varchar,c.student_code) and a.batch_id=b.batch_id and isnull(iscancelled,0)=0 
                and c.student_code in (select distinct studentcode from tblreexamsubjectcode where subjectcode='{0}' and acadmic_year={1} and Semester={2} and Exam={3}) order by a.roll_number asc", ExamCode, Convert.ToInt32(HttpContext.Current.Session["Year"]), semester, ExamEnd);
            }
            //student details for atkt student
            else if (type == 3)
            {
                sql = string.Format(@"select b.stream,c.student_code,a.batch_id,BatchCode,upper(a.surname)  +' '+upper(a.name)+' '+upper(a.father_name) as'name',
                a.gr_number,a.roll_number,class,Divison,case when isnull(Father_Mobile_number,0) != 0   then convert(varchar,Self_Moblie_Number)+','+convert(varchar,Father_Mobile_number)     when ISNULL(Mother_Mobile_Number,0) !=0 then convert(varchar,Self_Moblie_Number)+','+convert(varchar,Father_Mobile_number)+','+convert(varchar,Mother_Mobile_Number) else convert(varchar,Self_Moblie_Number) end 'contact' 
                from tbladmissionfeemaster a,tblbatchmaster b,tblstudentmaster c where applicant_type = convert(varchar,c.student_code) and a.batch_id=b.batch_id and isnull(iscancelled,0)=0 
                and c.student_code in (select distinct studentcode from tblAtktexamsubjectcode where subjectcode='{0}')order by a.roll_number asc", ExamCode, Convert.ToInt32(HttpContext.Current.Session["Year"]));
            }


            DataTable dt = opration.GetTable4Command(sql);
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
                    bussiness.Division = Convert.ToString(row["Divison"]).ToUpper() == "NULL" ? "" : Convert.ToString(row["Divison"]).ToUpper();
                    bussiness.StudentCode = Convert.ToString(row["student_code"]);
                    bussiness.RollNumber = Convert.ToInt32(row["roll_number"]);
                    bussiness.GRNumber = Convert.ToString(row["gr_number"]);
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
    public static List<BusinessEntities> GetStudentDetailsCourseWise(string batchcode, string semester, int examType)
    {
        OperationClass operation = new OperationClass();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        try
        {
            string table = "", tablesub = "";
            if (examType == 1)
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
                    condition = condition + " and a.batch_ID in (select Batch_ID from tblbatchmaster where rtrim(ltrim(lower(BatchCode))) like '" + batchcode.ToLower().Trim() + "%' and Acadmic_Year=" + Convert.ToInt32(HttpContext.Current.Session["Year"]) + ")";
                }
                orderClause = " order by a.Roll_Number asc";
            }

            if (semester != "" && semester != "0")
            {
                condition += " and c.semester=" + semester;
            }

            DataTable dtadmission = operation.GetTable4Command(
                                string.Format(@"select distinct BatchCode,

a.Surname +' '+
a.Father_Name+' '+ a.name as 'Name',
isnull(a.Roll_Number,0) RN,
convert(varchar,Applicant_type) as 'Student_Code',

convert(varchar,c.Created_on,103) 'date',a.batch_id,c.class,division,subjectCode


from tbladmissionfeemaster a	
 inner join {0} c on Applicant_type=convert(varchar,studentcode)
inner join tblbatchmaster b on  a.batch_id = b.batch_id inner join  {1} d on c.id=d.reExamid 
where  a.acadmic_year=2 and Ispending=1 and isnull(iscancelled,0) = 0 {2} order by BatchCode asc ", table, tablesub, condition));
            if (dtadmission.Rows.Count > 0)
            {
                //save datatable for download
                HttpContext.Current.Session["dt"] = dtadmission;
                //operation.createhtml(dtadmission, "MisReceiptRegister", "Mis Receipt Register");
                foreach (DataRow row in dtadmission.Rows)
                {

                    BusinessEntities bussiness = new BusinessEntities();
                    // bussiness.ReceiptNo = Convert.ToInt32(row["Receipt No"]);
                    bussiness.BatchCode = Convert.ToString(row["BatchCode"]);
                    bussiness.Name = Convert.ToString(row["Name"]).ToUpper();
                    bussiness.RollNumber = Convert.ToInt32(row["RN"]);
                    bussiness.StudentCode = Convert.ToString(row["Student_Code"]).ToUpper();
                    bussiness.Date = Convert.ToString(row["Date"]);
                    bussiness.SubjectCode = Convert.ToString(row["subjectcode"]);
                    bussiness.Class = Convert.ToInt32(row["class"]);
                    bussiness.Division = Convert.ToString(row["division"]);
                    //string subjectTitle = operation.ExecuteScalar4Command("select title from tblcoursemaster where subjectcode='" + Convert.ToString(row["subjectcode"]) + "' and acadmic_year='" + Convert.ToInt32(HttpContext.Current.Session["Year"]) + "'");

                    // bussiness.Title = subjectTitle;
                    // bussiness.PaidFee = Convert.ToDecimal(row["Paid Fees"]);
                    // bussiness.BalanceFee = Convert.ToDecimal(row["Balance Fees"]);
                    //grandpaidfee += Convert.ToDecimal(Convert.ToString(row["Paid Fees"]) == "" ? "0.00" : row["Paid Fees"]);
                    // bussiness.GrandTotalPaidFee = grandpaidfee;

                    // bussiness.Particulars = Convert.ToString(row["Particulars"]);

                    // bussiness.Isselected = Convert.ToBoolean(row["IsFormSubmitted"]);

                    string sqlsmsquery = string.Format(@"select isnull(Self_Moblie_Number,'0') 'Self_Moblie_Number',isnull(Father_Mobile_number,'0') 'Father_Mobile_number',isnull(Mother_Mobile_Number,'0') 'Mother_Mobile_Number',Student_Email,Father_Email,Mother_Email
                                            from tblstudentmaster where Convert(varchar,student_code)='{0}'", Convert.ToString(row["subjectcode"]));
                    DataTable dt1 = operation.GetTable4Command(sqlsmsquery);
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
            return null;
        }
        return ilist;
    }

    //    [WebMethod]
    //    public static List<BusinessEntities> GetStudentDetailsBatchwiseOnUpdation(string BatchCode, string CourseCode, string ExamID, string semester)
    //    {
    //        List<BusinessEntities> ilist = new List<BusinessEntities>();
    //        OperationClass opration = new OperationClass();
    //        try
    //        {
    //            string condition = "";
    //            if (BatchCode != "")
    //            {
    //                if (BatchCode.ToLower() != "yyy")
    //                {
    //                    //condition = condition + " and  rtrim(ltrim(lower(batchcode)))='" + batchcode.ToLower().Trim() + "'";
    //                    condition = condition + " and a.batch_ID in (select Batch_ID from tblbatchmaster where rtrim(ltrim(lower(BatchCode)))='" + BatchCode.ToLower().Trim() + "' and Acadmic_Year=" + Convert.ToInt32(HttpContext.Current.Session["Year"]) + ")";
    //                }
    //                // orderClause = " order by a.created_on asc";
    //            }
    //            if (CourseCode != "")
    //            {
    //                if (CourseCode.ToLower() != "yyy")
    //                {
    //                    condition = condition + " and CourseCode='" + CourseCode + "'";
    //                }
    //                //orderClause = " order by a.created_on asc";
    //            }
    //            string sql = string.Format(@"select c.student_code,a.batch_id,BatchCode,upper(a.surname)  +' '+upper(a.name)+' '+upper(a.father_name) as'name',a.gr_number,a.roll_number,class,Divison,case when isnull(Father_Mobile_number,0) != 0   then convert(varchar,Self_Moblie_Number)+','+convert(varchar,Father_Mobile_number)     when ISNULL(Mother_Mobile_Number,0) !=0 then convert(varchar,Self_Moblie_Number)+','+convert(varchar,Father_Mobile_number)+','+convert(varchar,Mother_Mobile_Number) else convert(varchar,Self_Moblie_Number) end 'contact'
    //                                         from tbladmissionfeemaster a,tblbatchmaster b,tblstudentmaster c 
    //                                         where applicant_type = convert(varchar,c.student_code) and a.batch_id=b.batch_id 
    //                                          and   a.Acadmic_Year={1}
    //                                         and   c.student_code in (select distinct StudentCode from tblstudentMarksDetails where Acadmic_Year={1} and batch_id ={0} and upper(subjectcode)=upper('{4}'))  and isnull(iscancelled,0)=0
    //                                         order by a.roll_number asc", BatchCode, Convert.ToInt32(HttpContext.Current.Session["Year"]), ExamID, semester, CourseCode);
    //            DataTable dt = opration.GetTable4Command(sql);
    //            if (dt.Rows.Count > 0)
    //            {
    //                HttpContext.Current.Session["dt"] = dt;
    //                foreach (DataRow row in dt.Rows)
    //                {
    //                    BusinessEntities bussiness = new BusinessEntities();

    //                    bussiness.ID = Convert.ToInt32(row["Batch_ID"]);
    //                    bussiness.BatchCode = Convert.ToString(row["BatchCode"]);
    //                    bussiness.Name = Convert.ToString(row["name"]);
    //                    bussiness.Class = Convert.ToInt32(row["Class"]);
    //                    bussiness.Division = Convert.ToString(row["Divison"]).ToUpper() == "NULL" ? "" : Convert.ToString(row["Divison"]).ToUpper();
    //                    bussiness.StudentCode = Convert.ToString(row["student_code"]);
    //                    bussiness.RollNumber = Convert.ToInt32(row["roll_number"]);
    //                    bussiness.GRNumber = Convert.ToString(row["gr_number"]);
    //                    bussiness.SelfMobile = Convert.ToString(row["contact"]).ToUpper() == "" ? "-" : Convert.ToString(row["contact"]);
    //                    ilist.Add(bussiness);
    //                }
    //            }
    //        }
    //        catch (Exception ex)
    //        {
    //        }
    //        return ilist;
    //    }

    //    [WebMethod]
    //    public static List<BusinessEntities> Getgreetsheetdetails(string BatchId, string semester, string ExamID, string CourseCode)
    //    {
    //        OperationClass opration = new OperationClass();
    //        DataTable dtmain = new DataTable();
    //        List<BusinessEntities> ilist = new List<BusinessEntities>();
    //        try
    //        {
    //            if (CourseCode == "YYY" || CourseCode == "")
    //                CourseCode = "";
    //            else
    //                CourseCode = " and upper(a.subjectcode)=upper('" + CourseCode + "')";

    //            DataTable dtgreensheet = opration.GetTable4Command(
    //                            string.Format(@"SELECT c.divison,c.class,a.roll_number,a.batch_id,Student_Code,upper(BatchCode) BatchCode,upper(Batch_for) Batch_for,a.subjectcode,upper(Name)+' '+UPPER(FATHER_NAME)+' '+UPPER(SURNAME) as 'name',upper(a.Marks) Marks,a.exam,upper(title) title  FROM tblstudentMarksDetails A, tblstudentmaster B ,tblbatchmaster C,tblcoursemaster D WHERE a.batch_id=c.batch_id and a.studentcode=b.student_code and a.semester=d.semester and a.subjectcode = d.subjectcode and a.batch_id=d.batch_id and a.BATCH_ID ={0} AND a.SEMESTER={1} and  a.Acadmic_year ='{2}' {3} group by Student_Code,BatchCode ,Batch_for ,a.subjectcode,Name ,a.Marks,a.exam,title,FATHER_NAME,SURNAME,a.batch_id,c.divison,c.class,a.roll_number order by a.roll_number,a.subjectcode,a.exam", BatchId, semester, Convert.ToInt32(HttpContext.Current.Session["Year"]), CourseCode));

    //            if (dtgreensheet.Rows.Count > 0)
    //            {

    //                dtmain.Columns.AddRange(new DataColumn[]
    //                {
    //                    new DataColumn("Student_Code"),
    //                    new DataColumn("BatchCode"),
    //                    new DataColumn("Batch_for"),
    //                    new DataColumn("subjectcode"),
    //                    new DataColumn("Name"),
    //                    new DataColumn("IAMinMarks"),new DataColumn("IAMaxMarks"),
    //                    new DataColumn("SEMinMarks"),new DataColumn("SEMaxMarks"),
    //                    new DataColumn("PAMinMarks"),new DataColumn("PAMaxMarks"),
    //                    new DataColumn("IA"),new DataColumn("SE"),
    //                    new DataColumn("PA"),new DataColumn("CP"),
    //                   // new DataColumn("acadmicyear"),
    //                    new DataColumn("title"),//,new DataColumn("Path"),
    //                    new DataColumn("batch_id"),
    //                    new DataColumn("roll_number"),
    //                    new DataColumn("class"),
    //                    new DataColumn("divison"),

    //                });

    //                //add to temp database
    //                DataView dvfilter = new DataView(dtgreensheet);
    //                DataTable dt = dvfilter.ToTable(true, "student_code", "subjectcode");
    //                foreach (DataRow rows in dt.Rows)
    //                {
    //                    //IA Min & Max Marks
    //                    DataTable dtia = opration.GetTable4Command(string.Format(@"select minmarks,maxmarks from tblcoursemaster where exam=1 and semester={0} and batch_id={1} and subjectcode='{2}'", semester, BatchId, Convert.ToString(rows["subjectcode"])));
    //                    //SE Min & Max Marks
    //                    DataTable dtse = opration.GetTable4Command(string.Format(@"select minmarks,maxmarks from tblcoursemaster where exam=2 and semester={0} and batch_id={1} and subjectcode='{2}'", semester, BatchId, Convert.ToString(rows["subjectcode"])));
    //                    //PA  Min & Max Marks
    //                    DataTable dtpa = opration.GetTable4Command(string.Format(@"select minmarks,maxmarks from tblcoursemaster where exam=3 and semester={0} and batch_id={1} and subjectcode='{2}'", semester, BatchId, Convert.ToString(rows["subjectcode"])));


    //                    DataView dvstudentwise = new DataView(dtgreensheet, "Student_Code=" + Convert.ToString(rows["Student_Code"]) + " and subjectcode='" + Convert.ToString(rows["subjectcode"]) + "'", "exam", DataViewRowState.OriginalRows);
    //                    DataRow row = dtmain.NewRow();
    //                    foreach (DataRow rr in dvstudentwise.ToTable().Rows)
    //                    {
    //                        row[0] = rr["Student_Code"];
    //                        row[1] = rr["BatchCode"];
    //                        row[2] = rr["Batch_for"];
    //                        row[3] = rr["subjectcode"];
    //                        row[4] = rr["Name"];


    //                        row[5] = dtia.Rows[0]["MinMarks"];
    //                        row[6] = dtia.Rows[0]["MaxMarks"];

    //                        row[7] = dtse.Rows[0]["MinMarks"];
    //                        row[8] = dtse.Rows[0]["MaxMarks"];

    //                        row[9] = dtpa.Rows[0]["MinMarks"];
    //                        row[10] = dtpa.Rows[0]["MaxMarks"];


    //                        //creadit point
    //                        //row[14] = "0";
    //                        ////IA
    //                        //row[11] = "0";
    //                        ////SE
    //                        //row[12] = "0";
    //                        ////PA
    //                        //row[13] = "0";
    //                        if (Convert.ToString(rr["Exam"]) == "1")
    //                        {
    //                            row[11] = rr["Marks"];
    //                        }
    //                        else if (Convert.ToString(rr["Exam"]) == "2")
    //                        {
    //                            row[12] = rr["Marks"];
    //                        }
    //                        else if (Convert.ToString(rr["Exam"]) == "3")
    //                        {
    //                            row[13] = rr["Marks"];
    //                        }
    //                        else if (Convert.ToString(rr["Exam"]) == "4")
    //                        {
    //                            row[14] = rr["Marks"];
    //                        }

    //                        // row[15] = rr["acadmicyear"];
    //                        row[15] = rr["title"];
    //                        row[16] = rr["batch_id"];
    //                        row[17] = rr["roll_number"];
    //                        row[18] = rr["class"];
    //                        row[19] = rr["divison"];
    //                        // row[17] = opration.ExecuteScalar4Command(string.Format(@"select isnull(imagepath,'') from tbladmissionfeemaster where applicant_type='{0}' and acadmic_year={1}", Convert.ToString(rr["Student_Code"]), Convert.ToInt32(HttpContext.Current.Session["Year"])));
    //                        // break;
    //                        if (row[11].ToString() == "")
    //                        {
    //                            row[11] = 0;

    //                        }
    //                        if (row[12].ToString() == "")
    //                        {
    //                            row[12] = 0;

    //                        }
    //                        if (row[13].ToString() == "")
    //                        {
    //                            row[13] = 0;

    //                        }
    //                        if (row[14].ToString() == "")
    //                        {
    //                            row[14] = 0;

    //                        }
    //                        if (row[15].ToString() == "")
    //                        {
    //                            row[15] = 0;

    //                        }
    //                        if (row[16].ToString() == "")
    //                        {
    //                            row[16] = 0;

    //                        }
    //                    }
    //                    dtmain.Rows.Add(row);
    //                }
    //                foreach (DataRow row in dtmain.Rows)
    //                {
    //                    HttpContext.Current.Session["dt"] = dtmain;
    //                    BusinessEntities bussiness = new BusinessEntities();
    //                    bussiness.StudentCode = Convert.ToString(row["Student_Code"]);
    //                    bussiness.BatchCode = Convert.ToString(row["BatchCode"]);
    //                    bussiness.SubjectCode = Convert.ToString(row["subjectcode"]);
    //                    bussiness.Name = Convert.ToString(row["Name"]);
    //                    bussiness.Title = Convert.ToString(row["title"]);
    //                    bussiness.InternalMarks = Convert.ToString(row["IA"]);
    //                    bussiness.SemesterMarks = Convert.ToString(row["SE"]);
    //                    bussiness.PracticalMarks = Convert.ToString(row["PA"]).ToUpper();
    //                    bussiness.CreditPoint = Convert.ToString(row["CP"]);
    //                    // bussiness.Acadmicyear = Convert.ToString(row["acadmicyear"]);
    //                    // bussiness.BatchFor = Convert.ToString(row["Batch_for"]);
    //                    ilist.Add(bussiness);
    //                }
    //                //  
    //            }
    //        }
    //        catch (Exception ex)
    //        {
    //            return null;
    //        }
    //        return ilist;
    //    }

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


    [WebMethod]
    public static string addTOSession(string data)
    {
        string returnStr = "a";
        try
        {
            //data.TrimEnd(",","");
            //data = data.Replace(",", "");
            string data1 = data.Replace(" ", ",");
            // data1 = data1.Replace(",,", ",");
            //string[] array=data.Split();
            // char[] MyChar = { ',', ' ' };
            //  string NewString = data1.TrimEnd(MyChar);
            //data1 = data1.TrimEnd(",");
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
