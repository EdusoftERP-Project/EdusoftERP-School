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

public partial class Document_ResultNewPrimary : System.Web.UI.Page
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
            HttpContext.Current.Session["Access"] = Access;
        }
    }

    [WebMethod]
    public static List<BusinessEntities> GetResultDetailsPrimaryFinal(string BatchId, string studentCode, string standard, string division, string semester, string batchcode, Int32 stand, string reopen, string date)
    {
        OperationClass opration = new OperationClass();
        //DataRow rowb = new DataRow();
        DataTable dtmain = new DataTable(); string CalculatMarks = "0", TotalMarks = "", asem = "", bsem = "", bsem1 = "", StudMarks = "0", bsem2 = "", bsem3 = "", StudMarkss = "0"; ;
        asem = semester == "6" ? "1,2,3,4" : semester;
        bsem = "3";

        bsem1 = "1";
        bsem2 = "4";
        bsem3 = "2";


        string vs = "0", vs1 = "0", vs2 = "0", vs3 = "0";

        if (semester == "6")
        {
            vs = "3"; vs1 = "1"; vs2 = "4"; vs3 = "2";
        }

        DataTable dtgreensheet = new DataTable();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        DataTable dt99 = new DataTable();
        DataTable dtpending = new DataTable();
        DataTable dtfullpaidstudent = new DataTable();


        string sql99 = "";
        string sql = "", condition = "", condition1 = "";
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
            if (semester != "")
                condition += " and a.semester=" + semester;



            string NextAcadmic = opration.ExecuteScalar4Command(string.Format(@"select top 1 * from tblcompanymaster 
where CompanyCode > {0}", Convert.ToInt32(HttpContext.Current.Session["year"])));


            if (studentCode != "" && studentCode != "YYY")
            {
                sql99 = string.Format(@"select distinct Applicant_type ,'' Pending
from tbladmissionfeemaster a,tblclassmaster c
where a.Acadmic_Year={1} and  a.Acadmic_Year=c.Acadmic_year and 
a.Class_name=c.Class_Name and a.Class_name='{0}' and ISNULL(IsCancelled,0)=0 and a.Batch_Code='{2}' and a.Division='{4}' and a.Applicant_type={5}"
                    , standard, Convert.ToInt32(HttpContext.Current.Session["Year"]), BatchId, NextAcadmic, division, studentCode);

            }
            else
            {

                sql99 = string.Format(@"select distinct Applicant_type ,'' Pending
from tbladmissionfeemaster a,tblclassmaster c
where a.Acadmic_Year={1} and  a.Acadmic_Year=c.Acadmic_year and 
a.Class_name=c.Class_Name and a.Class_name='{0}' and ISNULL(IsCancelled,0)=0 and a.Batch_Code='{2}' and a.Division='{4}'", standard, Convert.ToInt32(HttpContext.Current.Session["Year"]), BatchId, NextAcadmic, division);
            }

            dt99 = opration.GetTable4Command(sql99);

            string sqlpending = "", sqlTotal = "";

            for (int yy = 0; yy < dt99.Rows.Count; yy++)
            {
                sqlpending = string.Format(@"select
(
select isnull(
(select (Total_fee-Discount_fee)from tbladmissionfeemaster where Applicant_type='{2}' 
and acadmic_year={1} ),0)
+
(select isnull((
select sum(Discount) from tblfeemaster where acadmic_year={1}
 and Applicant_no='{2}'),0))
+
((select isnull((
(select count(isbounced) from tblfeemaster where Applicant_no='{2}' 
and acadmic_year={1} and isbounced=1)),0)*500))
)
-
((((select isnull((
(select fee_paid from tbladmissionfeemaster where Applicant_type='{2}' 
and acadmic_year={1} and ISNULL(isbounced,0)=0)),0))
-(select isnull((
(select penalty_amount from tbladmissionfeemaster where Applicant_type='{2}' 
and acadmic_year={1} )),0) )
+
(select isnull((
select sum(Receipt_amount) from tblfeemaster where Applicant_no='{2}' and acadmic_year={1}
and isbounced!=1 and fee_type in (3,9)),0))
)
-(select isnull((
select sum(latefee) from tblfeemaster where Applicant_no='{2}' and acadmic_year={1}),0))))Balance"
                   , standard, Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToString(dt99.Rows[yy]["Applicant_type"]));


                dtpending = opration.GetTable4Command(sqlpending);

                dt99.Rows[yy]["Pending"] = 0.00;



            }

            dtfullpaidstudent.Columns.AddRange(new DataColumn[]
                {                                     
                    new DataColumn("studentcode"),                
                    new DataColumn("pending")   
                });

            //for (int yy = 0; yy < dt99.Rows.Count; yy++)
            //{
            //    foreach (DataRow dr in dt99.Rows)
            //    {
            //        if (Convert.ToString(dt99.Rows[yy]["Pending"]) == "0.00")
            //        {
            //            dtfullpaidstudent.Rows.Add(dr.ItemArray);
            //        }
            //    }
            //}

            foreach (DataRow dr in dt99.Rows)
            {
                string a ="";
                    a = Convert.ToString(dr["Pending"]);



                    if (Convert.ToString(dr["Pending"]) == "0.00" || a.Contains("-") == true || Convert.ToString(dr["Pending"]) == "0")
                 {
              
                    dtfullpaidstudent.Rows.Add(dr.ItemArray);
                }
            }



            string applicantTypes = "";
            foreach (DataRow rr in dtfullpaidstudent.Rows)
            {
                if (applicantTypes == "")
                    applicantTypes += rr["studentcode"].ToString();
                else
                    applicantTypes += "," + rr["studentcode"].ToString();
            }


            if (dtfullpaidstudent.Rows.Count > 0)
            {
                if (studentCode != "" && studentCode != "YYY")
                {
                    sql = string.Format(@"select distinct Student_Code,a.class_name Batch_for,uid,upper(c.SurName+' '+c.Name+' '+c.Father_Name+' '+c.Mother_Name) Name,ltrim(rtrim(UPPER(c.FATHER_NAME))) FATHER_NAME,
b.Batch_Code Batch,a.subjectcode,Title,acadmicyear,upper(e.address) address,f.gr_number,upper(CompanyName) CompanyName ,Roman_Keyword Std,b.Division,Res_Address,Self_Moblie_Number,Mother_Name,Mother_Tounge,Father_Occupation,
Mother_Occupation,Height,Weight,Email_Address,convert(varchar(12),Birth_date,103) Birth_date,b.roll_number RN
from tblcoursemaster a,tblstudentMarksDetails b,tblstudentmaster c,tblclassmaster d,tblcompanymaster e,tbladmissionfeemaster f  
where b.Semester={3} and a.class_name=b.Class_Id and b.Class_Id=d.Class_Name and b.Division=d.division and a.Acadmic_year=d.Acadmic_year and b.Acadmic_year={0} {2} and
b.StudentCode=c.Student_Code and a.subjectCode=b.subjectcode and a.Acadmic_year=e.CompanyCode and a.acadmic_year=b.Acadmic_year and a.Semester=b.Semester and a.Exam=b.Exam and convert(varchar,b.studentcode)=f.applicant_type
union 
select distinct Student_Code,a.Class_Id Batch_for,uid,upper(b.SurName+' '+b.Name+' '+b.Father_Name+' '+b.Mother_Name) Name,ltrim(rtrim(UPPER(b.FATHER_NAME))) FATHER_NAME,a.Batch_Code Batch,
a.subjectcode,Title,acadmicyear,upper(e.address) address,f.gr_number,upper(CompanyName) CompanyName ,Roman_Keyword Std,a.Division,Res_Address,Self_Moblie_Number,Mother_Name,Mother_Tounge,Father_Occupation,
Mother_Occupation,Height,Weight,Email_Address,convert(varchar(12),Birth_date,103) Birth_date,a.roll_number RN
from tblstudentMarksDetails a,tblcoursemaster c,tblstudentmaster b,tblclassmaster d,tblcompanymaster e,tbladmissionfeemaster f 
where a.Class_Id=d.Class_Name and c.class_name=d.Class_Name and a.Class_Id=c.class_name and a.Division=d.division and a.Acadmic_year=d.Acadmic_year and a.Acadmic_year=e.CompanyCode 
and a.Acadmic_year=c.acadmic_year and a.StudentCode=b.Student_Code  and a.Semester=c.Semester  and a.subjectcode=c.subjectCode and a.Exam=c.Exam and a.subjectCode=c.subjectcode and 
a.Semester={4}  and a.Acadmic_year={0} {1} and convert(varchar,a.studentcode)=f.applicant_type
group by Student_Code,a.Class_Id,uid,a.Exam,b.SurName,b.Name,b.Father_Name,a.Batch_Code,a.subjectcode,Title,acadmicyear,address,f.gr_number,CompanyName,Roman_Keyword,a.Division,Res_Address,
Self_Moblie_Number,Mother_Name,Mother_Tounge,Father_Occupation,Mother_Occupation,Height,Weight,Email_Address,Birth_date,MaxMarks,a.Roll_Number,a.Marks
order by RN ,Student_Code,a.subjectcode",
 Convert.ToInt32(HttpContext.Current.Session["Year"]), condition, condition1, vs1, vs);
                }
                else
                {
                    sql = string.Format(@"select distinct Student_Code,a.class_name Batch_for,uid,upper(c.SurName+' '+c.Name+' '+c.Father_Name+' '+c.Mother_Name) Name,ltrim(rtrim(UPPER(c.FATHER_NAME))) FATHER_NAME,
b.Batch_Code Batch,a.subjectcode,Title,acadmicyear,upper(e.address) address,f.gr_number,upper(CompanyName) CompanyName ,Roman_Keyword Std,b.Division,Res_Address,Self_Moblie_Number,Mother_Name,Mother_Tounge,Father_Occupation,
Mother_Occupation,Height,Weight,Email_Address,convert(varchar(12),Birth_date,103) Birth_date,b.roll_number RN
from tblcoursemaster a,tblstudentMarksDetails b,tblstudentmaster c,tblclassmaster d,tblcompanymaster e,tbladmissionfeemaster f  
where b.Semester={3} and a.class_name=b.Class_Id and b.Class_Id=d.Class_Name and b.Division=d.division and a.Acadmic_year=d.Acadmic_year and b.Acadmic_year={0} and student_code in({5}) {2} and
b.StudentCode=c.Student_Code and a.subjectCode=b.subjectcode and a.Acadmic_year=e.CompanyCode and a.acadmic_year=b.Acadmic_year and a.Semester=b.Semester and a.Exam=b.Exam and convert(varchar,b.studentcode)=f.applicant_type
union 
select distinct Student_Code,a.Class_Id Batch_for,uid,upper(b.SurName+' '+b.Name+' '+b.Father_Name+' '+b.Mother_Name) Name,ltrim(rtrim(UPPER(b.FATHER_NAME))) FATHER_NAME,a.Batch_Code Batch,
a.subjectcode,Title,acadmicyear,upper(e.address) address,f.gr_number,upper(CompanyName) CompanyName ,Roman_Keyword Std,a.Division,Res_Address,Self_Moblie_Number,Mother_Name,Mother_Tounge,Father_Occupation,
Mother_Occupation,Height,Weight,Email_Address,convert(varchar(12),Birth_date,103) Birth_date,a.roll_number RN
from tblstudentMarksDetails a,tblcoursemaster c,tblstudentmaster b,tblclassmaster d,tblcompanymaster e,tbladmissionfeemaster f 
where a.Class_Id=d.Class_Name and c.class_name=d.Class_Name and a.Class_Id=c.class_name and a.Division=d.division and a.Acadmic_year=d.Acadmic_year and a.Acadmic_year=e.CompanyCode 
and a.Acadmic_year=c.acadmic_year and a.StudentCode=b.Student_Code  and a.Semester=c.Semester  and a.subjectcode=c.subjectCode and a.Exam=c.Exam and a.subjectCode=c.subjectcode and 
a.Semester={4}  and a.Acadmic_year={0} and student_code in({5}) {1} and convert(varchar,a.studentcode)=f.applicant_type
group by Student_Code,a.Class_Id,uid,a.Exam,b.SurName,b.Name,b.Father_Name,a.Batch_Code,a.subjectcode,Title,acadmicyear,address,f.gr_number,CompanyName,Roman_Keyword,a.Division,Res_Address,
Self_Moblie_Number,Mother_Name,Mother_Tounge,Father_Occupation,Mother_Occupation,Height,Weight,Email_Address,Birth_date,MaxMarks,a.Roll_Number,a.Marks
order by RN ,Student_Code,a.subjectcode",
 Convert.ToInt32(HttpContext.Current.Session["Year"]), condition, condition1, vs1, vs,applicantTypes);

                }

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
                    new DataColumn("UID"),//48
                    new DataColumn("DDOMaxMarks1"),new DataColumn("OWMaxMarks1"),//50
                    new DataColumn("PEMaxMarks1"), new DataColumn("ACMaxMarks1"),//52
                    new DataColumn("PROMaxMarks1"), new DataColumn("TOBMaxMarks1"),//54
                    new DataColumn("HCWMaxMarks1"), new DataColumn("OTHMaxMarks1"),//56
                    new DataColumn("TotalMax11"),//57
                    new DataColumn("THEMaxMarks1"), new DataColumn("OPMaxMarks1"),    //59         
                    new DataColumn("PRAMaxMarks1"),new DataColumn("TotalMax21"),//61

                    new DataColumn("DDO1"),          new DataColumn("OW1"),//63
                    new DataColumn("PE1"),           new DataColumn("AC1"),//65
                    new DataColumn("PRO1"),          new DataColumn("TOB1"),//67
                    new DataColumn("HCW1"),          new DataColumn("OTH1"),//69
                    new DataColumn("TotalStud11"),//70
                    new DataColumn("THE1"),          new DataColumn("OP1"),   //72
                    new DataColumn("PRA1"),new DataColumn("TotalStud21"),//74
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
                        row[41] = 0; row[42] = 0; row[43] = 0; row[44] = 0; row[45] = 0; row[46] = 0;
                        row[48] = rr["uid"];

                        row[49] = 0; row[50] = 0; row[51] = 0; row[52] = 0; row[53] = 0; row[54] = 0; row[55] = 0; row[56] = 0; row[57] = 0;
                        row[58] = 0; row[59] = 0; row[60] = 0; row[61] = 0; row[62] = 0; row[63] = 0; row[64] = 0; row[65] = 0; row[66] = 0; row[67] = 0;
                        row[68] = 0; row[69] = 0; row[70] = 0; row[71] = 0; row[72] = 0; row[73] = 0; row[74] = 0;

                        if (dtMinMax != null && dtMinMax.Rows.Count > 0)
                        {
                            Int32 Total1 = 0, Total2 = 0, StudTotal1 = 0, StudTotal2 = 0;
                            Int32 Total11 = 0, Total21 = 0, StudTotal11 = 0, StudTotal21 = 0;
                            foreach (DataRow rowsa in dtMinMax.Rows)
                            {
                                #region
                                //                                string sqlminmax1 = opration.ExecuteScalar4Command(string.Format(@"select
                                //(select convert(int,replace(MaxMarks,'NA','')) from tblcoursemaster a where class_name='{2}' and a.acadmic_year={0} and Exam='{3}' and subjectCode={1} and Semester={4})
                                //+
                                //(select convert(int,replace(MaxMarks,'NA','')) from tblcoursemaster a where class_name='{2}' and a.acadmic_year={0} and Exam='{3}' and subjectCode={1} and Semester={5})",
                                //                                   Convert.ToInt32(HttpContext.Current.Session["year"]), Convert.ToString(rows["subjectcode"]), Convert.ToString(rr["batch_for"]), rowsa["Exam"], vs1, vs));
                                //                                StudMarks = opration.ExecuteScalar4Command(string.Format(@"select
                                //(select isnull(sum( convert(int,replace(Marks ,'NA',' '))),0) from tblstudentMarksDetails where class_id=ltrim(rtrim('{0}')) and division='{1}' and semester={6} and StudentCode={2} 
                                //and subjectcode={3}  and Acadmic_year={4} and Exam={5})
                                //+
                                //(select isnull(sum( convert(int,replace(Marks ,'NA',' '))),0) from tblstudentMarksDetails where class_id=ltrim(rtrim('{0}')) and division='{1}' and semester={7} and StudentCode={2} 
                                //and subjectcode={3}  and Acadmic_year={4} and Exam={5})",
                                //Convert.ToString(rr["batch_for"]), Convert.ToString(rr["division"]), Convert.ToString(rr["Student_Code"]), Convert.ToInt32(rr["subjectcode"]), Convert.ToInt32(HttpContext.Current.Session["year"]), Convert.ToInt32(rowsa["Exam"]), vs, vs1));
                                #endregion
                                string sqlminmax1 = opration.ExecuteScalar4Command(string.Format(@"
                                        select sum(isnull(convert(int,replace(MaxMarks,'NAA','')),0)) from tblcoursemaster a 
                                        where class_name='{2}' and a.acadmic_year={0} and Exam='{3}' and subjectCode={1} and Semester in({4},{5})",
   Convert.ToInt32(HttpContext.Current.Session["year"]), Convert.ToString(rows["subjectcode"]), Convert.ToString(rr["batch_for"]), rowsa["Exam"], vs1, vs));

                                string sqlminmax11 = opration.ExecuteScalar4Command(string.Format(@"
                                        select sum(isnull(convert(int,replace(MaxMarks,'NAA','')),0)) from tblcoursemaster a 
                                        where class_name='{2}' and a.acadmic_year={0} and Exam='{3}' and subjectCode={1} and Semester in({4},{5})",
  Convert.ToInt32(HttpContext.Current.Session["year"]), Convert.ToString(rows["subjectcode"]), Convert.ToString(rr["batch_for"]), rowsa["Exam"], vs2, vs3
));

                                StudMarks = opration.ExecuteScalar4Command(string.Format(@"
(select isnull(sum( convert(int,replace(Marks ,'NA',' '))),0) from tblstudentMarksDetails where class_id=ltrim(rtrim('{0}')) and division='{1}' and semester in({6},{7}) and StudentCode={2} 
and subjectcode={3}  and Acadmic_year={4} and Exam={5})",
                             Convert.ToString(rr["batch_for"]), Convert.ToString(rr["division"]), Convert.ToString(rr["Student_Code"]), Convert.ToInt32(rr["subjectcode"]), Convert.ToInt32(HttpContext.Current.Session["year"]), Convert.ToInt32(rowsa["Exam"]), vs, vs1));

                                StudMarkss = opration.ExecuteScalar4Command(string.Format(@"
(select isnull(sum( convert(int,replace(Marks ,'NA',' '))),0) from tblstudentMarksDetails where class_id=ltrim(rtrim('{0}')) and division='{1}' and semester in({6},{7}) and StudentCode={2} 
and subjectcode={3}  and Acadmic_year={4} and Exam={5})",
Convert.ToString(rr["batch_for"]), Convert.ToString(rr["division"]), Convert.ToString(rr["Student_Code"]), Convert.ToInt32(rr["subjectcode"]), Convert.ToInt32(HttpContext.Current.Session["year"]), Convert.ToInt32(rowsa["Exam"]), vs2, vs3));


                                switch (Convert.ToString(rowsa["Exam"]))
                                {
                                    case "8":

                                        row[22] = sqlminmax1 == "" ? "0" : sqlminmax1;
                                        row[49] = sqlminmax11 == "" ? "0" : sqlminmax11;

                                        Total1 += Convert.ToInt32(sqlminmax1 == "" ? "0" : sqlminmax1);
                                        Total11 += Convert.ToInt32(sqlminmax11 == "" ? "0" : sqlminmax11);
                                        if (Convert.ToString(StudMarks) != "" && Convert.ToString(StudMarks) != "null" && Convert.ToString(StudMarks).ToUpper() != "A" && Convert.ToString(StudMarks).ToLower() != "na")
                                            row[35] = StudMarks;
                                        else
                                            row[35] = "0";
                                        StudTotal1 += Convert.ToInt32(StudMarks == "" ? "0" : StudMarks);

                                        if (Convert.ToString(StudMarkss) != "" && Convert.ToString(StudMarkss) != "null" && Convert.ToString(StudMarkss).ToUpper() != "A" && Convert.ToString(StudMarkss).ToLower() != "na")
                                            row[62] = StudMarkss;
                                        else
                                            row[62] = "0";
                                        StudTotal11 += Convert.ToInt32(StudMarkss == "" ? "0" : StudMarkss);

                                        break;
                                    case "9":

                                        row[23] = sqlminmax1 == "" ? "0" : sqlminmax1;
                                        row[50] = sqlminmax11 == "" ? "0" : sqlminmax11;

                                        Total1 += Convert.ToInt32(sqlminmax1 == "" ? "0" : sqlminmax1);
                                        Total11 += Convert.ToInt32(sqlminmax11 == "" ? "0" : sqlminmax11);

                                        if (Convert.ToString(StudMarks) != "" && Convert.ToString(StudMarks) != "null" && Convert.ToString(StudMarks).ToUpper() != "A" && Convert.ToString(StudMarks).ToLower() != "na")
                                            row[36] = StudMarks;
                                        else
                                            row[36] = "0";
                                        StudTotal1 += Convert.ToInt32(StudMarks == "" ? "0" : StudMarks);

                                        if (Convert.ToString(StudMarkss) != "" && Convert.ToString(StudMarkss) != "null" && Convert.ToString(StudMarkss).ToUpper() != "A" && Convert.ToString(StudMarkss).ToLower() != "na")
                                            row[63] = StudMarkss;
                                        else
                                            row[63] = "0";
                                        StudTotal11 += Convert.ToInt32(StudMarkss == "" ? "0" : StudMarkss);


                                        break;
                                    case "10":

                                        row[24] = sqlminmax1 == "" ? "0" : sqlminmax1;
                                        row[51] = sqlminmax11 == "" ? "0" : sqlminmax11;

                                        Total1 += Convert.ToInt32(sqlminmax1 == "" ? "0" : sqlminmax1);
                                        Total11 += Convert.ToInt32(sqlminmax11 == "" ? "0" : sqlminmax11);

                                        if (Convert.ToString(StudMarks) != "" && Convert.ToString(StudMarks) != "null" && Convert.ToString(StudMarks).ToUpper() != "A" && Convert.ToString(StudMarks).ToLower() != "na")
                                            row[37] = StudMarks;
                                        else
                                            row[37] = "0";
                                        StudTotal1 += Convert.ToInt32(StudMarks == "" ? "0" : StudMarks);

                                        if (Convert.ToString(StudMarkss) != "" && Convert.ToString(StudMarkss) != "null" && Convert.ToString(StudMarkss).ToUpper() != "A" && Convert.ToString(StudMarkss).ToLower() != "na")
                                            row[64] = StudMarkss;
                                        else
                                            row[64] = "0";
                                        StudTotal11 += Convert.ToInt32(StudMarkss == "" ? "0" : StudMarkss);

                                        break;
                                    case "11":

                                        row[25] = sqlminmax1 == "" ? "0" : sqlminmax1;
                                        row[52] = sqlminmax11 == "" ? "0" : sqlminmax11;

                                        Total1 += Convert.ToInt32(sqlminmax1 == "" ? "0" : sqlminmax1);
                                        Total11 += Convert.ToInt32(sqlminmax11 == "" ? "0" : sqlminmax11);

                                        if (Convert.ToString(StudMarks) != "" && Convert.ToString(StudMarks) != "null" && Convert.ToString(StudMarks).ToUpper() != "A" && Convert.ToString(StudMarks).ToLower() != "na")
                                            row[38] = StudMarks;
                                        else
                                            row[38] = "0";
                                        StudTotal1 += Convert.ToInt32(StudMarks == "" ? "0" : StudMarks);

                                        if (Convert.ToString(StudMarkss) != "" && Convert.ToString(StudMarkss) != "null" && Convert.ToString(StudMarkss).ToUpper() != "A" && Convert.ToString(StudMarkss).ToLower() != "na")
                                            row[65] = StudMarkss;
                                        else
                                            row[65] = "0";
                                        StudTotal11 += Convert.ToInt32(StudMarkss == "" ? "0" : StudMarkss);

                                        break;
                                    case "12":

                                        row[26] = sqlminmax1 == "" ? "0" : sqlminmax1;
                                        row[53] = sqlminmax11 == "" ? "0" : sqlminmax11;

                                        Total1 += Convert.ToInt32(sqlminmax1 == "" ? "0" : sqlminmax1);
                                        Total11 += Convert.ToInt32(sqlminmax11 == "" ? "0" : sqlminmax11);

                                        if (Convert.ToString(StudMarks) != "" && Convert.ToString(StudMarks) != "null" && Convert.ToString(StudMarks).ToUpper() != "A" && Convert.ToString(StudMarks).ToLower() != "na")
                                            row[39] = StudMarks;
                                        else
                                            row[39] = "0";
                                        StudTotal1 += Convert.ToInt32(StudMarks == "" ? "0" : StudMarks);


                                        if (Convert.ToString(StudMarkss) != "" && Convert.ToString(StudMarkss) != "null" && Convert.ToString(StudMarks).ToUpper() != "A" && Convert.ToString(StudMarkss).ToLower() != "na")
                                            row[66] = StudMarkss;
                                        else
                                            row[66] = "0";
                                        StudTotal11 += Convert.ToInt32(StudMarkss == "" ? "0" : StudMarkss);

                                        break;
                                    case "13":

                                        row[27] = sqlminmax1 == "" ? "0" : sqlminmax1;
                                        row[54] = sqlminmax11 == "" ? "0" : sqlminmax11;

                                        Total1 += Convert.ToInt32(sqlminmax1 == "" ? "0" : sqlminmax1);
                                        Total11 += Convert.ToInt32(sqlminmax11 == "" ? "0" : sqlminmax11);
                                        if (Convert.ToString(StudMarks) != "" && Convert.ToString(StudMarks) != "null" && Convert.ToString(StudMarks).ToUpper() != "A" && Convert.ToString(StudMarks).ToLower() != "na")
                                            row[40] = StudMarks;
                                        else
                                            row[40] = "0";
                                        StudTotal1 += Convert.ToInt32(StudMarks == "" ? "0" : StudMarks);

                                        if (Convert.ToString(StudMarkss) != "" && Convert.ToString(StudMarkss) != "null" && Convert.ToString(StudMarkss).ToUpper() != "A" && Convert.ToString(StudMarkss).ToLower() != "na")
                                            row[67] = StudMarkss;
                                        else
                                            row[67] = "0";
                                        StudTotal11 += Convert.ToInt32(StudMarkss == "" ? "0" : StudMarkss);

                                        break;
                                    case "14":

                                        row[28] = sqlminmax1 == "" ? "0" : sqlminmax1;
                                        row[55] = sqlminmax11 == "" ? "0" : sqlminmax11;

                                        Total1 += Convert.ToInt32(sqlminmax1 == "" ? "0" : sqlminmax1);
                                        Total11 += Convert.ToInt32(sqlminmax11 == "" ? "0" : sqlminmax11);

                                        if (Convert.ToString(StudMarks) != "" && Convert.ToString(StudMarks) != "null" && Convert.ToString(StudMarks).ToUpper() != "A" && Convert.ToString(StudMarks).ToLower() != "na")
                                            row[41] = StudMarks;
                                        else
                                            row[41] = "0";
                                        StudTotal1 += Convert.ToInt32(StudMarks == "" ? "0" : StudMarks);

                                        if (Convert.ToString(StudMarkss) != "" && Convert.ToString(StudMarkss) != "null" && Convert.ToString(StudMarkss).ToUpper() != "A" && Convert.ToString(StudMarkss).ToLower() != "na")
                                            row[68] = StudMarkss;
                                        else
                                            row[68] = "0";
                                        StudTotal11 += Convert.ToInt32(StudMarkss == "" ? "0" : StudMarkss);

                                        break;
                                    case "15":

                                        row[29] = sqlminmax1 == "" ? "0" : sqlminmax1;
                                        row[56] = sqlminmax11 == "" ? "0" : sqlminmax11;

                                        Total1 += Convert.ToInt32(sqlminmax1 == "" ? "0" : sqlminmax1);
                                        Total11 += Convert.ToInt32(sqlminmax11 == "" ? "0" : sqlminmax11);

                                        if (Convert.ToString(StudMarks) != "" && Convert.ToString(StudMarks) != "null" && Convert.ToString(StudMarks).ToUpper() != "A" && Convert.ToString(StudMarks).ToLower() != "na")
                                            row[42] = StudMarks;
                                        else
                                            row[42] = "0";
                                        StudTotal1 += Convert.ToInt32(StudMarks == "" ? "0" : StudMarks);

                                        if (Convert.ToString(StudMarkss) != "" && Convert.ToString(StudMarkss) != "null" && Convert.ToString(StudMarkss).ToUpper() != "A" && Convert.ToString(StudMarkss).ToLower() != "na")
                                            row[69] = StudMarkss;
                                        else
                                            row[69] = "0";
                                        StudTotal11 += Convert.ToInt32(StudMarkss == "" ? "0" : StudMarkss);

                                        break;
                                    case "16":

                                        row[31] = sqlminmax1 == "" ? "0" : sqlminmax1;
                                        row[58] = sqlminmax11 == "" ? "0" : sqlminmax11;

                                        Total2 += Convert.ToInt32(sqlminmax1 == "" ? "0" : sqlminmax1);
                                        Total21 += Convert.ToInt32(sqlminmax11 == "" ? "0" : sqlminmax11);

                                        if (Convert.ToString(StudMarks) != "" && Convert.ToString(StudMarks) != "null" && Convert.ToString(StudMarks).ToUpper() != "A" && Convert.ToString(StudMarks).ToLower() != "na")
                                            row[44] = StudMarks;
                                        else
                                            row[44] = "0";
                                        StudTotal2 += Convert.ToInt32(StudMarks == "" ? "0" : StudMarks);

                                        if (Convert.ToString(StudMarkss) != "" && Convert.ToString(StudMarkss) != "null" && Convert.ToString(StudMarkss).ToUpper() != "A" && Convert.ToString(StudMarkss).ToLower() != "na")
                                            row[71] = StudMarkss;
                                        else
                                            row[71] = "0";
                                        StudTotal21 += Convert.ToInt32(StudMarkss == "" ? "0" : StudMarkss);

                                        break;
                                    case "17":

                                        row[32] = sqlminmax1 == "" ? "0" : sqlminmax1;
                                        row[59] = sqlminmax11 == "" ? "0" : sqlminmax11;

                                        Total2 += Convert.ToInt32(sqlminmax1 == "" ? "0" : sqlminmax1);
                                        Total21 += Convert.ToInt32(sqlminmax11 == "" ? "0" : sqlminmax11);

                                        if (Convert.ToString(StudMarks) != "" && Convert.ToString(StudMarks) != "null" && Convert.ToString(StudMarks).ToUpper() != "A" && Convert.ToString(StudMarks).ToLower() != "na")
                                            row[45] = StudMarks;
                                        else
                                            row[45] = "0";
                                        StudTotal2 += Convert.ToInt32(StudMarks == "" ? "0" : StudMarks);

                                        if (Convert.ToString(StudMarkss) != "" && Convert.ToString(StudMarkss) != "null" && Convert.ToString(StudMarkss).ToUpper() != "A" && Convert.ToString(StudMarkss).ToLower() != "na")
                                            row[72] = StudMarkss;
                                        else
                                            row[72] = "0";
                                        StudTotal21 += Convert.ToInt32(StudMarkss == "" ? "0" : StudMarkss);

                                        break;
                                    case "18":

                                        row[33] = sqlminmax1 == "" ? "0" : sqlminmax1;
                                        row[60] = sqlminmax11 == "" ? "0" : sqlminmax11;

                                        Total2 += Convert.ToInt32(sqlminmax1 == "" ? "0" : sqlminmax1);
                                        Total21 += Convert.ToInt32(sqlminmax11 == "" ? "0" : sqlminmax11);

                                        if (Convert.ToString(StudMarks) != "" && Convert.ToString(StudMarks) != "null" && Convert.ToString(StudMarks).ToUpper() != "A" && Convert.ToString(StudMarks).ToLower() != "na")
                                            row[46] = StudMarks;
                                        else
                                            row[46] = "0";
                                        StudTotal2 += Convert.ToInt32(StudMarks == "" ? "0" : StudMarks);

                                        if (Convert.ToString(StudMarkss) != "" && Convert.ToString(StudMarkss) != "null" && Convert.ToString(StudMarkss).ToUpper() != "A" && Convert.ToString(StudMarkss).ToLower() != "na")
                                            row[73] = StudMarkss;
                                        else
                                            row[73] = "0";
                                        StudTotal21 += Convert.ToInt32(StudMarkss == "" ? "0" : StudMarkss);

                                        break;
                                }
                            }
                            row[30] = Total1;
                            row[34] = Total2;
                            row[43] = StudTotal1;
                            row[47] = StudTotal2;

                            row[57] = Total11;
                            row[61] = Total21;
                            row[70] = StudTotal11;
                            row[74] = StudTotal21;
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
                    bussiness.THE = Convert.ToString(row["THE"]);
                    bussiness.ORAL = Convert.ToString(row["OP"]);
                    bussiness.PRA = Convert.ToString(row["PRA"]);

                    bussiness.DDO1 = Convert.ToString(row["DDO1"]);
                    bussiness.OW1 = Convert.ToString(row["OW1"]);
                    bussiness.PE1 = Convert.ToString(row["PE1"]);
                    bussiness.AC1 = Convert.ToString(row["AC1"]);
                    bussiness.PRO1 = Convert.ToString(row["PRO1"]);
                    bussiness.TOB1 = Convert.ToString(row["TOB1"]);
                    bussiness.HCW1 = Convert.ToString(row["HCW1"]);
                    bussiness.OTH1 = Convert.ToString(row["OTH1"]);
                    bussiness.THE1 = Convert.ToString(row["THE1"]);
                    bussiness.ORAL1 = Convert.ToString(row["OP1"]);
                    bussiness.PRA1 = Convert.ToString(row["PRA1"]);
                    Decimal Marks = 0, MaxMarks = 0;
                    Decimal Marks1 = 0, MaxMarks1 = 0;
                    Marks = Convert.ToDecimal(
                        Convert.ToDecimal(row["DDO"].ToString() == "-" ? "0" : row["DDO"].ToString() == "" ? "0" : row["DDO"].ToString() == "null" ? "0" : row["DDO"].ToString().ToUpper() == "NA" ? "0" : row["DDO"]) +
Convert.ToDecimal(row["OW"].ToString() == "-" ? "0" : row["OW"].ToString() == "" ? "0" : row["OW"].ToString() == "null" ? "0" : row["OW"].ToString().ToUpper() == "NA" ? "0" : row["OW"]) +
Convert.ToDecimal(row["PE"].ToString() == "-" ? "0" : row["PE"].ToString() == "" ? "0" : row["PE"].ToString() == "null" ? "0" : row["PE"].ToString().ToUpper() == "NA" ? "0" : row["PE"]) +
Convert.ToDecimal(row["AC"].ToString() == "-" ? "0" : row["AC"].ToString() == "" ? "0" : row["AC"].ToString() == "null" ? "0" : row["AC"].ToString().ToUpper() == "NA" ? "0" : row["AC"]) +
Convert.ToDecimal(row["PRO"].ToString() == "-" ? "0" : row["PRO"].ToString() == "" ? "0" : row["PRO"].ToString() == "null" ? "0" : row["PRO"].ToString().ToUpper() == "NA" ? "0" : row["PRO"]) +
Convert.ToDecimal(row["TOB"].ToString() == "-" ? "0" : row["TOB"].ToString() == "" ? "0" : row["TOB"].ToString() == "null" ? "0" : row["TOB"].ToString().ToUpper() == "NA" ? "0" : row["TOB"]) +
Convert.ToDecimal(row["HCW"].ToString() == "-" ? "0" : row["HCW"].ToString() == "" ? "0" : row["HCW"].ToString() == "null" ? "0" : row["HCW"].ToString().ToUpper() == "NA" ? "0" : row["HCW"]) +
Convert.ToDecimal(row["OTH"].ToString() == "-" ? "0" : row["OTH"].ToString() == "" ? "0" : row["OTH"].ToString() == "null" ? "0" : row["OTH"].ToString().ToUpper() == "NA" ? "0" : row["OTH"]) +
Convert.ToDecimal(row["THE"].ToString() == "-" ? "0" : row["THE"].ToString() == "" ? "0" : row["THE"].ToString() == "null" ? "0" : row["THE"].ToString().ToUpper() == "NA" ? "0" : row["THE"]) +
Convert.ToDecimal(row["OP"].ToString() == "-" ? "0" : row["OP"].ToString() == "" ? "0" : row["OP"].ToString() == "null" ? "0" : row["OP"].ToString().ToUpper() == "NA" ? "0" : row["OP"]) +
Convert.ToDecimal(row["PRA"].ToString() == "-" ? "0" : row["PRA"].ToString() == "" ? "0" : row["PRA"].ToString() == "null" ? "0" : row["PRA"].ToString().ToUpper() == "NA" ? "0" : row["PRA"])
);
                    MaxMarks = Convert.ToDecimal(
   Convert.ToDecimal(row["DDOMaxMarks"].ToString() == "" ? "0" : row["DDOMaxMarks"].ToString() == "null" ? "0" : row["DDOMaxMarks"].ToString().ToUpper() == "NA" ? "0" : row["DDOMaxMarks"]) +

   Convert.ToDecimal(row["OWMaxMarks"].ToString() == "" ? "0" : row["OWMaxMarks"].ToString() == "null" ? "0" : row["OWMaxMarks"].ToString().ToUpper() == "NA" ? "0" : row["OWMaxMarks"]) +

   Convert.ToDecimal(row["PEMaxMarks"].ToString() == "" ? "0" : row["PEMaxMarks"].ToString() == "null" ? "0" : row["PEMaxMarks"].ToString().ToUpper() == "NA" ? "0" : row["PEMaxMarks"]) +

   Convert.ToDecimal(row["ACMaxMarks"].ToString() == "" ? "0" : row["ACMaxMarks"].ToString() == "null" ? "0" : row["ACMaxMarks"].ToString().ToUpper() == "NA" ? "0" : row["ACMaxMarks"]) +
   Convert.ToDecimal(row["PROMaxMarks"].ToString() == "" ? "0" : row["PROMaxMarks"].ToString() == "null" ? "0" : row["PROMaxMarks"].ToString().ToUpper() == "NA" ? "0" : row["PROMaxMarks"]) +
   Convert.ToDecimal(row["TOBMaxMarks"].ToString() == "" ? "0" : row["TOBMaxMarks"].ToString() == "null" ? "0" : row["TOBMaxMarks"].ToString().ToUpper() == "NA" ? "0" : row["TOBMaxMarks"]) +
   Convert.ToDecimal(row["HCWMaxMarks"].ToString() == "" ? "0" : row["HCWMaxMarks"].ToString() == "null" ? "0" : row["HCWMaxMarks"].ToString().ToUpper() == "NA" ? "0" : row["HCWMaxMarks"]) +
   Convert.ToDecimal(row["OTHMaxMarks"].ToString() == "" ? "0" : row["OTHMaxMarks"].ToString() == "null" ? "0" : row["OTHMaxMarks"].ToString().ToUpper() == "NA" ? "0" : row["OTHMaxMarks"]) +
   Convert.ToDecimal(row["THEMaxMarks"].ToString() == "" ? "0" : row["THEMaxMarks"].ToString() == "null" ? "0" : row["THEMaxMarks"].ToString().ToUpper() == "NA" ? "0" : row["THEMaxMarks"]) +
   Convert.ToDecimal(row["OPMaxMarks"].ToString() == "" ? "0" : row["OPMaxMarks"].ToString() == "null" ? "0" : row["OPMaxMarks"].ToString().ToUpper() == "NA" ? "0" : row["OPMaxMarks"]) +
   Convert.ToDecimal(row["PRAMaxMarks"].ToString() == "" ? "0" : row["PRAMaxMarks"].ToString() == "null" ? "0" : row["PRAMaxMarks"].ToString().ToUpper() == "NA" ? "0" : row["PRAMaxMarks"])
   );

                    Marks1 = Convert.ToDecimal(
                       Convert.ToDecimal(row["DDO1"].ToString() == "-" ? "0" : row["DDO1"].ToString() == "" ? "0" : row["DDO1"].ToString() == "null" ? "0" : row["DDO1"].ToString().ToUpper() == "NA" ? "0" : row["DDO1"]) +
Convert.ToDecimal(row["OW1"].ToString() == "-" ? "0" : row["OW1"].ToString() == "" ? "0" : row["OW1"].ToString() == "null" ? "0" : row["OW1"].ToString().ToUpper() == "NA" ? "0" : row["OW1"]) +
Convert.ToDecimal(row["PE1"].ToString() == "-" ? "0" : row["PE1"].ToString() == "" ? "0" : row["PE1"].ToString() == "null" ? "0" : row["PE1"].ToString().ToUpper() == "NA" ? "0" : row["PE1"]) +
Convert.ToDecimal(row["AC1"].ToString() == "-" ? "0" : row["AC1"].ToString() == "" ? "0" : row["AC1"].ToString() == "null" ? "0" : row["AC1"].ToString().ToUpper() == "NA" ? "0" : row["AC1"]) +
Convert.ToDecimal(row["PRO1"].ToString() == "-" ? "0" : row["PRO1"].ToString() == "" ? "0" : row["PRO1"].ToString() == "null" ? "0" : row["PRO1"].ToString().ToUpper() == "NA" ? "0" : row["PRO1"]) +
Convert.ToDecimal(row["TOB1"].ToString() == "-" ? "0" : row["TOB1"].ToString() == "" ? "0" : row["TOB1"].ToString() == "null" ? "0" : row["TOB1"].ToString().ToUpper() == "NA" ? "0" : row["TOB1"]) +
Convert.ToDecimal(row["HCW1"].ToString() == "-" ? "0" : row["HCW1"].ToString() == "" ? "0" : row["HCW1"].ToString() == "null" ? "0" : row["HCW1"].ToString().ToUpper() == "NA" ? "0" : row["HCW1"]) +
Convert.ToDecimal(row["OTH1"].ToString() == "-" ? "0" : row["OTH1"].ToString() == "" ? "0" : row["OTH1"].ToString() == "null" ? "0" : row["OTH1"].ToString().ToUpper() == "NA" ? "0" : row["OTH1"]) +
Convert.ToDecimal(row["THE1"].ToString() == "-" ? "0" : row["THE1"].ToString() == "" ? "0" : row["THE1"].ToString() == "null" ? "0" : row["THE1"].ToString().ToUpper() == "NA" ? "0" : row["THE1"]) +
Convert.ToDecimal(row["OP1"].ToString() == "-" ? "0" : row["OP1"].ToString() == "" ? "0" : row["OP1"].ToString() == "null" ? "0" : row["OP1"].ToString().ToUpper() == "NA" ? "0" : row["OP1"]) +
Convert.ToDecimal(row["PRA1"].ToString() == "-" ? "0" : row["PRA1"].ToString() == "" ? "0" : row["PRA1"].ToString() == "null" ? "0" : row["PRA1"].ToString().ToUpper() == "NA" ? "0" : row["PRA1"])
);

                    MaxMarks1 = Convert.ToDecimal(
  Convert.ToDecimal(row["DDOMaxMarks1"].ToString() == "" ? "0" : row["DDOMaxMarks1"].ToString() == "null" ? "0" : row["DDOMaxMarks1"].ToString().ToUpper() == "NA" ? "0" : row["DDOMaxMarks1"]) +
  Convert.ToDecimal(row["OWMaxMarks1"].ToString() == "" ? "0" : row["OWMaxMarks1"].ToString() == "null" ? "0" : row["OWMaxMarks1"].ToString().ToUpper() == "NA" ? "0" : row["OWMaxMarks1"]) +
  Convert.ToDecimal(row["PEMaxMarks1"].ToString() == "" ? "0" : row["PEMaxMarks1"].ToString() == "null" ? "0" : row["PEMaxMarks1"].ToString().ToUpper() == "NA" ? "0" : row["PEMaxMarks1"]) +
  Convert.ToDecimal(row["ACMaxMarks1"].ToString() == "" ? "0" : row["ACMaxMarks1"].ToString() == "null" ? "0" : row["ACMaxMarks1"].ToString().ToUpper() == "NA" ? "0" : row["ACMaxMarks1"]) +
  Convert.ToDecimal(row["PROMaxMarks1"].ToString() == "" ? "0" : row["PROMaxMarks1"].ToString() == "null" ? "0" : row["PROMaxMarks1"].ToString().ToUpper() == "NA" ? "0" : row["PROMaxMarks1"]) +
  Convert.ToDecimal(row["TOBMaxMarks1"].ToString() == "" ? "0" : row["TOBMaxMarks1"].ToString() == "null" ? "0" : row["TOBMaxMarks1"].ToString().ToUpper() == "NA" ? "0" : row["TOBMaxMarks1"]) +
  Convert.ToDecimal(row["HCWMaxMarks1"].ToString() == "" ? "0" : row["HCWMaxMarks1"].ToString() == "null" ? "0" : row["HCWMaxMarks1"].ToString().ToUpper() == "NA" ? "0" : row["HCWMaxMarks1"]) +
  Convert.ToDecimal(row["OTHMaxMarks1"].ToString() == "" ? "0" : row["OTHMaxMarks1"].ToString() == "null" ? "0" : row["OTHMaxMarks1"].ToString().ToUpper() == "NA" ? "0" : row["OTHMaxMarks1"]) +
  Convert.ToDecimal(row["THEMaxMarks1"].ToString() == "" ? "0" : row["THEMaxMarks1"].ToString() == "null" ? "0" : row["THEMaxMarks1"].ToString().ToUpper() == "NA" ? "0" : row["THEMaxMarks1"]) +
  Convert.ToDecimal(row["OPMaxMarks1"].ToString() == "" ? "0" : row["OPMaxMarks1"].ToString() == "null" ? "0" : row["OPMaxMarks1"].ToString().ToUpper() == "NA" ? "0" : row["OPMaxMarks1"]) +
  Convert.ToDecimal(row["PRAMaxMarks1"].ToString() == "" ? "0" : row["PRAMaxMarks1"].ToString() == "null" ? "0" : row["PRAMaxMarks1"].ToString().ToUpper() == "NA" ? "0" : row["PRAMaxMarks1"])
  );
                    bussiness.Marks = Marks.ToString();
                    bussiness.grades = Getgradeandpoints(Marks, MaxMarks, 0); ;

                    bussiness.Marks1 = Marks1.ToString();
                    bussiness.grades1 = Getgradeandpointsfinal(Marks1, MaxMarks1, 0); ;
                    ilist.Add(bussiness);
                }


                string open = reopen == "" ? "-" : reopen;
                string currentdate = date == "" ? "-" : date;
                Document_ResultNewPrimary drrsss = new Document_ResultNewPrimary();
                CreateHTMLFilefinal(dtmain, semester, BatchId, Convert.ToString(dtgreensheet.Rows[0]["Address"]), Convert.ToString(dtgreensheet.Rows[0]["CompanyName"]), standard, division, "PrimaryResult", batchcode, stand, reopen, currentdate, Convert.ToString(dtgreensheet.Rows[0]["uid"]));
            }
        }
        catch (Exception m)
        {
            return null;
        }
        return ilist;
    }



    [WebMethod]
    public static List<BusinessEntities> GetResultDetailsPrimary(string BatchId, string studentCode, string standard, string division, string semester, string batchcode, string reopen, string date, Int32 stand)
    {
        OperationClass opration = new OperationClass();
        //DataRow rowb = new DataRow();
        DataTable dtmain = new DataTable(); string CalculatMarks = "0", TotalMarks = "", asem = "", bsem = "", StudMarks = "0";
        asem = semester == "1" ? "1,3" : semester == "2" ? "2,4" : semester;
        bsem = semester == "1" ? "3" : semester == "2" ? "4" : semester;
        DataTable dtgreensheet = new DataTable();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        string sql = "", condition = "", grcondition = "";
        try
        {
            DataTable dt99 = new DataTable();
            DataTable dtpending = new DataTable();
            DataTable dtfullpaidstudent = new DataTable();
            string sql99 = "";
            if (studentCode != "" && studentCode != "YYY")
                condition = " and student_code=" + studentCode;
            if (BatchId != "")
                condition += " and a.batch_Code='" + BatchId + "'";
            if (standard != "" && standard != "0")
                condition += " and a.class_id=ltrim(rtrim('" + standard + "'))";
            if (division != "")
                condition += " and a.division='" + division + "'";
            if (semester != "")
                condition += " and a.semester=" + semester;
           
            if (studentCode != "" && studentCode != "YYY")
                grcondition = " and batch_Code='" + BatchId + "' and class_name=ltrim(rtrim('" + standard + "')) and division='" + division + "'";
          
            if (semester == "2" || semester == "6")
            {

                string NextAcadmic = opration.ExecuteScalar4Command(string.Format(@"select top 1 * from tblcompanymaster 
where CompanyCode > {0}", Convert.ToInt32(HttpContext.Current.Session["year"])));


                if (studentCode != "" && studentCode != "YYY")
                {
                    sql99 = string.Format(@"select distinct Applicant_type ,'' Pending
from tbladmissionfeemaster a,tblclassmaster c
where a.Acadmic_Year={1} and  a.Acadmic_Year=c.Acadmic_year and 
a.Class_name=c.Class_Name and a.Class_name='{0}' and ISNULL(IsCancelled,0)=0 and a.Batch_Code='{2}' and a.Division='{4}' and a.Applicant_type='{5}'"
                        , standard, Convert.ToInt32(HttpContext.Current.Session["Year"]), BatchId, NextAcadmic, division, studentCode);

                }
                else
                {

                    sql99 = string.Format(@"select distinct Applicant_type ,'' Pending
from tbladmissionfeemaster a,tblclassmaster c
where a.Acadmic_Year={1} and  a.Acadmic_Year=c.Acadmic_year and 
a.Class_name=c.Class_Name and a.Class_name='{0}' and ISNULL(IsCancelled,0)=0 and a.Batch_Code='{2}' and a.Division='{4}'", standard, Convert.ToInt32(HttpContext.Current.Session["Year"]), BatchId, NextAcadmic, division);
                }

                dt99 = opration.GetTable4Command(sql99);

                string sqlpending = "", sqlTotal = "";

                for (int yy = 0; yy < dt99.Rows.Count; yy++)
                {
                    sqlpending = string.Format(@"select
(
select isnull(
(select (Total_fee-Discount_fee)from tbladmissionfeemaster where Applicant_type='{2}' 
and acadmic_year={1} ),0)
+
(select isnull((
select sum(Discount) from tblfeemaster where acadmic_year={1}
 and Applicant_no='{2}'),0))
+
((select isnull((
(select count(isbounced) from tblfeemaster where Applicant_no='{2}' 
and acadmic_year={1} and isbounced=1)),0)*500))
)
-
((((select isnull((
(select fee_paid from tbladmissionfeemaster where Applicant_type='{2}' 
and acadmic_year={1} and ISNULL(isbounced,0)=0)),0))
-(select isnull((
(select penalty_amount from tbladmissionfeemaster where Applicant_type='{2}' 
and acadmic_year={1} )),0) )
+
(select isnull((
select sum(Receipt_amount) from tblfeemaster where Applicant_no='{2}' and acadmic_year={1}
and isbounced!=1 and fee_type in (3,9)),0))
)
-(select isnull((
select sum(latefee) from tblfeemaster where Applicant_no='{2}' and acadmic_year={1}  and ISNULL(isbounced,0)=0),0))))Balance"
                       , standard, Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToString(dt99.Rows[yy]["Applicant_type"]));


                    dtpending = opration.GetTable4Command(sqlpending);

                    dt99.Rows[yy]["Pending"] = 0.00;
                


                }

                dtfullpaidstudent.Columns.AddRange(new DataColumn[]
                {                                     
                    new DataColumn("studentcode"),                
                    new DataColumn("pending")   
                });

                //for (int yy = 0; yy < dt99.Rows.Count; yy++)
                //{
                //    foreach (DataRow dr in dt99.Rows)
                //    {
                //        if (Convert.ToString(dt99.Rows[yy]["Pending"]) == "0.00")
                //        {
                //            dtfullpaidstudent.Rows.Add(dr.ItemArray);
                //        }
                //    }
                //}

                    foreach (DataRow dr in dt99.Rows)
                    {
                        string a = "";
                        a = Convert.ToString(dr["Pending"]);

                        if (Convert.ToString(dr["Pending"]) == "0.00" || a.Contains("-") == true || Convert.ToString(dr["Pending"]) == "0")
                      {
                            dtfullpaidstudent.Rows.Add(dr.ItemArray);
                        }
                    }
                


                string applicantTypes = "";
                foreach (DataRow rr in dtfullpaidstudent.Rows)
                {
                    if (applicantTypes == "")
                        applicantTypes += rr["studentcode"].ToString();
                    else
                        applicantTypes += "," + rr["studentcode"].ToString();
                }
                if (dtfullpaidstudent.Rows.Count > 0)
                {


                    if (studentCode != "" && studentCode != "YYY")
                    {
                        sql = string.Format(@"SELECT Student_Code,upper(Batch_for) Batch_for,upper(d.subjectcode) subjectcode,rtrim(ltrim(upper(SURNAME)))+' '+rtrim(ltrim(UPPER(Name)))+' '+rtrim(ltrim(UPPER(FATHER_NAME)))+' '+RTRIM(ltrim(UPPER(Mother_Name))) as 'name',
ltrim(rtrim(UPPER(FATHER_NAME))) FATHER_NAME,upper(a.Marks) Marks,a.exam,upper(d.title) title,acadmicyear,upper(e.address) address,
--(select Gr_number from tbladmissionfeemaster where acadmic_year={0}  {3})as   'gr_number',
b.gr_number,
upper(CompanyName) CompanyName ,Roman_Keyword Std,a.Division,Res_Address,Self_Moblie_Number,Mother_Name,Mother_Tounge,Father_Occupation,
Mother_Occupation,Height,Weight,Email_Address,convert(varchar(12),Birth_date,103) Birth_date,a.roll_number RN,isnull(B.Uid,0) Uid,'' pending
FROM tblstudentMarksDetails A, tblstudentmaster B ,tblbatchmaster C,tblcoursemaster D,tblcompanymaster E,tblclassmaster f 
WHERE a.class_id=f.class_name and a.batch_code=c.batchCode and a.studentcode=b.student_code and a.semester=d.semester and a.subjectcode = d.subjectCode  and a.acadmic_year=d.acadmic_year
and a.Acadmic_year = CompanyCode and a.batch_code=d.batchCode and ltrim(rtrim(batch_for))=ltrim(rtrim(f.class_name)) and a.roll_number!=0 and  a.acadmic_year={0}  {1} and batch_for=a.class_Id and batch_for=d.class_name
group by Student_Code,c.BatchCode ,Batch_for ,a.subjectcode,Name ,a.Marks,a.exam,d.title,acadmicyear ,e.Address,FATHER_NAME,SURNAME,CompanyName,
gr_number ,Roman_Keyword,a.division,Res_Address,Self_Moblie_Number,Mother_Name,Mother_Tounge,Father_Occupation,Mother_Occupation,Height,a.subjectcode ,
d.subjectcode ,Weight,Email_Address,Birth_date,a.roll_number,B.Uid order by RN ,Student_Code,a.subjectcode,convert(int,a.exam)",
    Convert.ToInt32(HttpContext.Current.Session["Year"]), condition, studentCode, grcondition);

                    }
                    else
                    {
                        sql = string.Format(@"SELECT Student_Code,upper(Batch_for) Batch_for,upper(d.subjectcode) subjectcode,rtrim(ltrim(upper(SURNAME)))+' '+rtrim(ltrim(UPPER(Name)))+' '+rtrim(ltrim(UPPER(FATHER_NAME)))+' '+RTRIM(ltrim(UPPER(Mother_Name))) as 'name',
ltrim(rtrim(UPPER(FATHER_NAME))) FATHER_NAME,upper(a.Marks) Marks,a.exam,upper(d.title) title,acadmicyear,upper(e.address) address,
--(select Gr_number from tbladmissionfeemaster where acadmic_year={0}  {3})as   'gr_number',
b.gr_number,
upper(CompanyName) CompanyName ,Roman_Keyword Std,a.Division,Res_Address,Self_Moblie_Number,Mother_Name,Mother_Tounge,Father_Occupation,
Mother_Occupation,Height,Weight,Email_Address,convert(varchar(12),Birth_date,103) Birth_date,a.roll_number RN,isnull(B.Uid,0) Uid,'' pending
FROM tblstudentMarksDetails A, tblstudentmaster B ,tblbatchmaster C,tblcoursemaster D,tblcompanymaster E,tblclassmaster f 
WHERE a.class_id=f.class_name and a.batch_code=c.batchCode and a.studentcode=b.student_code and a.semester=d.semester and a.subjectcode = d.subjectCode  and a.acadmic_year=d.acadmic_year
and a.Acadmic_year = CompanyCode and a.batch_code=d.batchCode and ltrim(rtrim(batch_for))=ltrim(rtrim(f.class_name)) and a.roll_number!=0 and  a.acadmic_year={0} and student_code in ({4}) {1} and batch_for=a.class_Id and batch_for=d.class_name
group by Student_Code,c.BatchCode ,Batch_for ,a.subjectcode,Name ,a.Marks,a.exam,d.title,acadmicyear ,e.Address,FATHER_NAME,SURNAME,CompanyName,
gr_number ,Roman_Keyword,a.division,Res_Address,Self_Moblie_Number,Mother_Name,Mother_Tounge,Father_Occupation,Mother_Occupation,Height,a.subjectcode ,
d.subjectcode ,Weight,Email_Address,Birth_date,a.roll_number,B.Uid order by RN ,Student_Code,a.subjectcode,convert(int,a.exam)",
    Convert.ToInt32(HttpContext.Current.Session["Year"]), condition, studentCode, grcondition, applicantTypes);

                    }

                }



                
 
            }
            else
            {
                sql = string.Format(@"SELECT Student_Code,upper(Batch_for) Batch_for,upper(d.subjectcode) subjectcode,rtrim(ltrim(upper(SURNAME)))+' '+rtrim(ltrim(UPPER(Name)))+' '+rtrim(ltrim(UPPER(FATHER_NAME)))+' '+RTRIM(ltrim(UPPER(Mother_Name))) as 'name',
ltrim(rtrim(UPPER(FATHER_NAME))) FATHER_NAME,upper(a.Marks) Marks,a.exam,upper(d.title) title,acadmicyear,upper(e.address) address,
--(select Gr_number from tbladmissionfeemaster where acadmic_year={0}  {3})as   'gr_number',
b.gr_number,
upper(CompanyName) CompanyName ,Roman_Keyword Std,a.Division,Res_Address,Self_Moblie_Number,Mother_Name,Mother_Tounge,Father_Occupation,
Mother_Occupation,Height,Weight,Email_Address,convert(varchar(12),Birth_date,103) Birth_date,a.roll_number RN,isnull(B.Uid,0) Uid,'' pending
FROM tblstudentMarksDetails A, tblstudentmaster B ,tblbatchmaster C,tblcoursemaster D,tblcompanymaster E,tblclassmaster f 
WHERE a.class_id=f.class_name and a.batch_code=c.batchCode and a.studentcode=b.student_code and a.semester=d.semester and a.subjectcode = d.subjectCode  and a.acadmic_year=d.acadmic_year
and a.Acadmic_year = CompanyCode and a.batch_code=d.batchCode and ltrim(rtrim(batch_for))=ltrim(rtrim(f.class_name)) and a.roll_number!=0 and  a.acadmic_year={0} {1} and batch_for=a.class_Id and batch_for=d.class_name
group by Student_Code,c.BatchCode ,Batch_for ,a.subjectcode,Name ,a.Marks,a.exam,d.title,acadmicyear ,e.Address,FATHER_NAME,SURNAME,CompanyName,
gr_number ,Roman_Keyword,a.division,Res_Address,Self_Moblie_Number,Mother_Name,Mother_Tounge,Father_Occupation,Mother_Occupation,Height,a.subjectcode ,
d.subjectcode ,Weight,Email_Address,Birth_date,a.roll_number,B.Uid order by RN ,Student_Code,a.subjectcode,convert(int,a.exam)",
Convert.ToInt32(HttpContext.Current.Session["Year"]), condition, studentCode, grcondition);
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
                    new DataColumn("DDOMinMarks"),  new DataColumn("DDOMaxMarks"),
                    new DataColumn("OWMinMarks"),   new DataColumn("OWMaxMarks"),
                    new DataColumn("PEMinMarks"),   new DataColumn("PEMaxMarks"),
                    new DataColumn("ACMinMarks"),   new DataColumn("ACMaxMarks"),
                    new DataColumn("PROMinMarks"),  new DataColumn("PROMaxMarks"),//30
                    new DataColumn("TOBMinMarks"),  new DataColumn("TOBMaxMarks"),
                    new DataColumn("HCWMinMarks"),  new DataColumn("HCWMaxMarks"),
                    new DataColumn("OTHMinMarks"),  new DataColumn("OTHMaxMarks"),
                    new DataColumn("THEMinMarks"),  new DataColumn("THEMaxMarks"),
                    new DataColumn("OPMinMarks"),   new DataColumn("OPMaxMarks"),    //40               
                    new DataColumn("DDO"),          new DataColumn("OW"),
                    new DataColumn("PE"),           new DataColumn("AC"),
                    new DataColumn("PRO"),          new DataColumn("TOB"),
                    new DataColumn("HCW"),          new DataColumn("OTH"),
                    new DataColumn("THE"),          new DataColumn("OP"),   //50
                    new DataColumn("RN"), new DataColumn("oralMinmarks"), new DataColumn("oralMaxmarks"), new DataColumn("oral") , new DataColumn("Uid")          
                });
                DataView dvfilter = new DataView(dtgreensheet);
                Int32 sem = 0;
                DataTable dt = dvfilter.ToTable(true, "student_code", "subjectcode");
                foreach (DataRow rows in dt.Rows)
                {
                    string sqlminmax = string.Format(@"select minmarks,maxmarks,exam from tblcoursemaster where 
semester in ({0}) and batchCode='{1}'  and subjectCode='{2}' and class_name=ltrim(rtrim('{3}')) and acadmic_year={4}", semester, BatchId, Convert.ToString(rows["subjectcode"]), standard, Convert.ToInt32(HttpContext.Current.Session["Year"]));
                    DataTable dtMinMax = opration.GetTable4Command(sqlminmax);

                    //                    string sqlminmax1 = string.Format(@"select minmarks,maxmarks,exam from tblcoursemaster where 
                    //semester in ({0}) and batchCode='{1}'  and subjectCode='{2}' and class_name=ltrim(rtrim('{3}'))", bsem, BatchId, Convert.ToString(rows["subjectcode"]), standard);
                    //                    DataTable dtMinMax1 = opration.GetTable4Command(sqlminmax1);

                    DataView dvstudentwise = new DataView(dtgreensheet, "Student_Code=" + Convert.ToString(rows["Student_Code"]) + " and subjectcode='" + Convert.ToString(rows["subjectcode"]) + "'", "exam", DataViewRowState.OriginalRows);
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
                        row[17] = rr["Weight"]; row[18] = rr["exam"];
                        row[19] = rr["subjectcode"]; row[20] = rr["title"];
                        row[31] = 0; row[32] = 0; row[33] = 0; row[34] = 0; row[35] = 0; row[36] = 0; row[37] = 0; row[38] = 0; row[39] = 0; row[40] = 0;
                        row[21] = 0; row[22] = 0; row[23] = 0; row[24] = 0; row[25] = 0; row[26] = 0; row[27] = 0; row[28] = 0; row[29] = 0; row[30] = 0; row[52] = 0; row[53] = 0;
                        row[51] = rr["RN"];
                        row[55] = rr["Uid"];


                        if (dtMinMax != null && dtMinMax.Rows.Count > 0)
                        {
                            foreach (DataRow rowsa in dtMinMax.Rows)
                            {
                                string sqlminmax1 = opration.ExecuteScalar4Command(string.Format(@"select distinct maxmarks from tblcoursemaster where semester in ({0}) and batchCode='{1}'  and 
                                        subjectCode='{2}' and exam={4} and class_name=ltrim(rtrim('{3}'))   and acadmic_year={5}", bsem, BatchId, Convert.ToString(rows["subjectcode"]), standard, rowsa["Exam"], Convert.ToInt32(HttpContext.Current.Session["Year"])));
                                if (Convert.ToString(rowsa["MaxMarks"]) == "NA" && sqlminmax1 == "NA" || Convert.ToString(rowsa["MaxMarks"]) == "NAA" && sqlminmax1 == "NAA")
                                    CalculatMarks = "NA";
                                else if (Convert.ToString(rowsa["MaxMarks"]) == "NA" && sqlminmax1 != "NA" || Convert.ToString(rowsa["MaxMarks"]) == "NAA" && sqlminmax1 != "NAA")
                                    CalculatMarks = Convert.ToString(sqlminmax1);
                                else if (Convert.ToString(rowsa["MaxMarks"]) != "NA" && sqlminmax1 == "NA" || Convert.ToString(rowsa["MaxMarks"]) != "NAA" && sqlminmax1 == "NAA")
                                    CalculatMarks = Convert.ToString(rowsa["MaxMarks"]);
                                else if (Convert.ToString(rowsa["MaxMarks"]) != "NA" && sqlminmax1 != "NA" || Convert.ToString(rowsa["MaxMarks"]) != "NAA" && sqlminmax1 != "NAA")
                                    CalculatMarks = Convert.ToInt32(Convert.ToInt32(rowsa["MaxMarks"]) + Convert.ToInt32(sqlminmax1)).ToString();


                                switch (Convert.ToString(rowsa["Exam"]))
                                {
                                    case "8":
                                        row[21] = rowsa["MinMarks"]; row[22] = CalculatMarks == "" ? "0" : CalculatMarks;
                                        break;
                                    case "9":
                                        row[23] = rowsa["MinMarks"];
                                        row[24] = CalculatMarks == "" ? "0" : CalculatMarks;
                                        break;
                                    case "10":
                                        row[25] = rowsa["MinMarks"]; row[26] = CalculatMarks == "" ? "0" : CalculatMarks;
                                        break;
                                    case "11":
                                        row[27] = rowsa["MinMarks"]; row[28] = CalculatMarks == "" ? "0" : CalculatMarks;
                                        break;
                                    case "12":
                                        row[29] = rowsa["MinMarks"]; row[30] = CalculatMarks == "" ? "0" : CalculatMarks;
                                        break;
                                    case "13":
                                        row[31] = rowsa["MinMarks"]; row[32] = CalculatMarks == "" ? "0" : CalculatMarks;
                                        break;
                                    case "14":
                                        row[33] = rowsa["MinMarks"]; row[34] = CalculatMarks == "" ? "0" : CalculatMarks;
                                        break;
                                    case "15":
                                        row[35] = rowsa["MinMarks"]; row[36] = CalculatMarks == "" ? "0" : CalculatMarks;
                                        break;
                                    case "16":
                                        row[37] = rowsa["MinMarks"]; row[38] = CalculatMarks == "" ? "0" : CalculatMarks;
                                        break;
                                    case "17":
                                        row[39] = rowsa["MinMarks"]; row[40] = CalculatMarks == "" ? "0" : CalculatMarks;
                                        break;
                                    case "18":
                                        row[52] = rowsa["MinMarks"]; row[53] = CalculatMarks == "" ? "0" : CalculatMarks;
                                        break;
                                }
                            }

                            row[51] = rr["RN"];
                            //foreach (DataRow rowsaa in dtMinMax.Rows)
                            for (int i = 8; i < 19; i++)
                            {
                                //                            StudMarks = opration.ExecuteScalar4Command(string.Format(@"select sum( convert(int,replace(Marks ,'NAA',' '))) from tblstudentMarksDetails 
                                //                                                    where class_id=ltrim(rtrim('{0}')) and division='{1}' and semester in({6}) and StudentCode={2} and subjectcode={3}  and Acadmic_year={4} and Exam={5}",
                                //                                                        standard, division, Convert.ToString(rr["Student_Code"]), Convert.ToInt32(rr["subjectcode"]), Convert.ToInt32(HttpContext.Current.Session["year"]), Convert.ToInt32(rr["Exam"]), asem, rowsa["Exam"]));
                                //if (semester == "1")
                                //{
                                //    if (i == 18 || i == 16 || i == 17)
                                //    {
                                //        sem = 1;
                                //    }
                                //    else { sem = 3; }
                                //}
                                //else
                                //{
                                //    if (i == 18 || i == 16 || i == 17)
                                //    {
                                //       // sem = 1;
                                //        sem = 2;
                                //    }
                                //    else { sem = 4; }
                                //}

                                if (semester == "2")
                                {
                                    if (i == 18 || i == 16 || i == 17)
                                    {
                                        sem = 2;
                                    }
                                    else { sem = 4; }
                                }
                                else
                                {
                                    if (i == 18 || i == 16 || i == 17)
                                    {
                                         sem = 1;
                                       // sem = 2;
                                    }
                                    else { sem = 3; }
                                }

                                StudMarks = opration.ExecuteScalar4Command(string.Format(@" select sum( convert(int,replace(Marks ,'NAA',' '))) from tblstudentMarksDetails 
 where class_id=ltrim(rtrim('{0}')) and division='{1}' and semester in({6}) 
 and StudentCode={2} and subjectcode={3}  and Acadmic_year={4} and Exam={7}",
                                standard, division, Convert.ToString(rr["Student_Code"]), Convert.ToInt32(rr["subjectcode"]),
                                Convert.ToInt32(HttpContext.Current.Session["year"]), Convert.ToInt32(rr["Exam"]), sem, i));

                                // switch (Convert.ToString(rr["Exam"]))
                                switch (i)
                                {
                                    case 8:
                                        if (Convert.ToString(StudMarks) != "" && Convert.ToString(StudMarks) != "null" && Convert.ToString(StudMarks).ToUpper() != "A" && Convert.ToString(StudMarks).ToLower() != "na" && Convert.ToString(StudMarks).ToLower() != "naa")
                                            row[41] = StudMarks;
                                        else
                                            row[41] = "0";

                                        break;
                                    case 9:
                                        if (Convert.ToString(StudMarks) != "" && Convert.ToString(StudMarks) != "null" && Convert.ToString(StudMarks).ToUpper() != "A" && Convert.ToString(StudMarks).ToLower() != "na" && Convert.ToString(StudMarks).ToLower() != "naa")
                                            row[42] = StudMarks;
                                        else
                                            row[42] = "0";

                                        break;
                                    case 10:
                                        if (Convert.ToString(StudMarks) != "" && Convert.ToString(StudMarks) != "null" && Convert.ToString(StudMarks).ToUpper() != "A" && Convert.ToString(StudMarks).ToLower() != "na" && Convert.ToString(StudMarks).ToLower() != "naa")
                                            row[43] = StudMarks;
                                        else
                                            row[43] = "0";
                                        break;
                                    case 11:
                                        if (Convert.ToString(StudMarks) != "" && Convert.ToString(StudMarks) != "null" && Convert.ToString(StudMarks).ToUpper() != "A" && Convert.ToString(StudMarks).ToLower() != "na" && Convert.ToString(StudMarks).ToLower() != "naa")
                                            row[44] = StudMarks;
                                        else
                                            row[44] = "0";

                                        break;
                                    case 12:
                                        if (Convert.ToString(StudMarks) != "" && Convert.ToString(StudMarks) != "null" && Convert.ToString(StudMarks).ToUpper() != "A" && Convert.ToString(StudMarks).ToLower() != "na" && Convert.ToString(StudMarks).ToLower() != "naa")
                                            row[45] = StudMarks;
                                        else
                                            row[45] = "0";

                                        break;
                                    case 13:
                                        if (Convert.ToString(StudMarks) != "" && Convert.ToString(StudMarks) != "null" && Convert.ToString(StudMarks).ToUpper() != "A" && Convert.ToString(StudMarks).ToLower() != "na" && Convert.ToString(StudMarks).ToLower() != "naa")
                                            row[46] = StudMarks;
                                        else
                                            row[46] = "0";

                                        break;
                                    case 14:
                                        if (Convert.ToString(StudMarks) != "" && Convert.ToString(StudMarks) != "null" && Convert.ToString(StudMarks).ToUpper() != "A" && Convert.ToString(StudMarks).ToLower() != "na" && Convert.ToString(StudMarks).ToLower() != "naa")
                                            row[47] = StudMarks;
                                        else
                                            row[47] = "0";

                                        break;
                                    case 15:
                                        if (Convert.ToString(StudMarks) != "" && Convert.ToString(StudMarks) != "null" && Convert.ToString(StudMarks).ToUpper() != "A" && Convert.ToString(StudMarks).ToLower() != "na" && Convert.ToString(StudMarks).ToLower() != "naa")
                                            row[48] = StudMarks;
                                        else
                                            row[48] = "0";

                                        break;
                                    case 16:
                                        if (Convert.ToString(StudMarks) != "" && Convert.ToString(StudMarks) != "null" && Convert.ToString(StudMarks).ToUpper() != "A" && Convert.ToString(StudMarks).ToLower() != "na" && Convert.ToString(StudMarks).ToLower() != "naa")
                                            row[49] = StudMarks;
                                        else
                                            row[49] = "0";

                                        break;
                                    case 17:
                                        if (Convert.ToString(StudMarks) != "" && Convert.ToString(StudMarks) != "null" && Convert.ToString(StudMarks).ToUpper() != "A" && Convert.ToString(StudMarks).ToLower() != "na" && Convert.ToString(StudMarks).ToLower() != "naa")
                                            row[50] = StudMarks;
                                        else
                                            row[50] = "0";

                                        break;
                                    case 18:
                                        if (Convert.ToString(StudMarks) != "" && Convert.ToString(StudMarks) != "null" && Convert.ToString(StudMarks).ToUpper() != "A" && Convert.ToString(StudMarks).ToLower() != "na" && Convert.ToString(StudMarks).ToLower() != "naa")
                                            row[54] = StudMarks;
                                        else
                                            row[54] = "0";

                                        break;
                                }
                            }
                        }
                    }
                    if (Convert.ToString(row[41]) == "")
                        row[41] = "0";
                    if (Convert.ToString(row[42]) == "")
                        row[42] = "0";
                    if (Convert.ToString(row[43]) == "")
                        row[43] = "0";
                    if (Convert.ToString(row[44]) == "")
                        row[44] = "0";
                    if (Convert.ToString(row[45]) == "")
                        row[45] = "0";
                    if (Convert.ToString(row[46]) == "")
                        row[46] = "0";
                    if (Convert.ToString(row[47]) == "")
                        row[47] = "0";
                    if (Convert.ToString(row[48]) == "")
                        row[48] = "0";
                    if (Convert.ToString(row[49]) == "")
                        row[49] = "0";
                    if (Convert.ToString(row[50]) == "")
                        row[50] = "0";
                    if (Convert.ToString(row[54]) == "")
                        row[54] = "0";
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
                    bussiness.THE = Convert.ToString(row["THE"]);
                    bussiness.ORAL = Convert.ToString(row["OP"]);
                    bussiness.ORAL = Convert.ToString(row["oral"]);
                    Decimal Marks = 0, MaxMarks = 0;
                    Marks = Convert.ToDecimal(
                        Convert.ToDecimal(row["DDO"].ToString() == "-" ? "0" : row["DDO"].ToString() == "" ? "0" : row["DDO"].ToString() == "null" ? "0" : row["DDO"].ToString().ToUpper() == "NA" ? "0" : row["DDO"].ToString().ToUpper() == "NAA" ? "0" : row["DDO"]) +
Convert.ToDecimal(row["OW"].ToString() == "-" ? "0" : row["OW"].ToString() == "" ? "0" : row["OW"].ToString() == "null" ? "0" : row["OW"].ToString().ToUpper() == "NA" ? "0" : row["OW"].ToString().ToUpper() == "NAA" ? "0" : row["OW"]) +
Convert.ToDecimal(row["PE"].ToString() == "-" ? "0" : row["PE"].ToString() == "" ? "0" : row["PE"].ToString() == "null" ? "0" : row["PE"].ToString().ToUpper() == "NA" ? "0" : row["PE"].ToString().ToUpper() == "NAA" ? "0" : row["PE"]) +
Convert.ToDecimal(row["AC"].ToString() == "-" ? "0" : row["AC"].ToString() == "" ? "0" : row["AC"].ToString() == "null" ? "0" : row["AC"].ToString().ToUpper() == "NA" ? "0" : row["AC"].ToString().ToUpper() == "NAA" ? "0" : row["AC"]) +
Convert.ToDecimal(row["PRO"].ToString() == "-" ? "0" : row["PRO"].ToString() == "" ? "0" : row["PRO"].ToString() == "null" ? "0" : row["PRO"].ToString().ToUpper() == "NA" ? "0" : row["PRO"].ToString().ToUpper() == "NAA" ? "0" : row["PRO"]) +
Convert.ToDecimal(row["TOB"].ToString() == "-" ? "0" : row["TOB"].ToString() == "" ? "0" : row["TOB"].ToString() == "null" ? "0" : row["TOB"].ToString().ToUpper() == "NA" ? "0" : row["TOB"].ToString().ToUpper() == "NAA" ? "0" : row["TOB"]) +
Convert.ToDecimal(row["HCW"].ToString() == "-" ? "0" : row["HCW"].ToString() == "" ? "0" : row["HCW"].ToString() == "null" ? "0" : row["HCW"].ToString().ToUpper() == "NA" ? "0" : row["HCW"].ToString().ToUpper() == "NAA" ? "0" : row["HCW"]) +
Convert.ToDecimal(row["OTH"].ToString() == "-" ? "0" : row["OTH"].ToString() == "" ? "0" : row["OTH"].ToString() == "null" ? "0" : row["OTH"].ToString().ToUpper() == "NA" ? "0" : row["OTH"].ToString().ToUpper() == "NAA" ? "0" : row["OTH"]) +
Convert.ToDecimal(row["THE"].ToString() == "-" ? "0" : row["THE"].ToString() == "" ? "0" : row["THE"].ToString() == "null" ? "0" : row["THE"].ToString().ToUpper() == "NA" ? "0" : row["THE"].ToString().ToUpper() == "NAA" ? "0" : row["THE"]) +
Convert.ToDecimal(row["oral"].ToString() == "-" ? "0" : row["oral"].ToString() == "" ? "0" : row["oral"].ToString() == "null" ? "0" : row["oral"].ToString().ToUpper() == "NA" ? "0" : row["oral"].ToString().ToUpper() == "NAA" ? "0" : row["oral"]) +
Convert.ToDecimal(row["OP"].ToString() == "-" ? "0" : row["OP"].ToString() == "" ? "0" : row["OP"].ToString() == "null" ? "0" : row["OP"].ToString().ToUpper() == "NA" ? "0" : row["OP"].ToString().ToUpper() == "NAA" ? "0" : row["OP"])
);
                    MaxMarks = Convert.ToDecimal(
   Convert.ToDecimal(row["DDOMaxMarks"].ToString() == "" ? "0" : row["DDOMaxMarks"].ToString() == "null" ? "0" : row["DDOMaxMarks"].ToString().ToUpper() == "NA" ? "0" : row["DDOMaxMarks"].ToString().ToUpper() == "NAA" ? "0" : row["DDOMaxMarks"]) +
   Convert.ToDecimal(row["OWMaxMarks"].ToString() == "" ? "0" : row["OWMaxMarks"].ToString() == "null" ? "0" : row["OWMaxMarks"].ToString().ToUpper() == "NA" ? "0" : row["OWMaxMarks"].ToString().ToUpper() == "NAA" ? "0" : row["OWMaxMarks"]) +
   Convert.ToDecimal(row["PEMaxMarks"].ToString() == "" ? "0" : row["PEMaxMarks"].ToString() == "null" ? "0" : row["PEMaxMarks"].ToString().ToUpper() == "NA" ? "0" : row["PEMaxMarks"].ToString().ToUpper() == "NAA" ? "0" : row["PEMaxMarks"]) +
   Convert.ToDecimal(row["ACMaxMarks"].ToString() == "" ? "0" : row["ACMaxMarks"].ToString() == "null" ? "0" : row["ACMaxMarks"].ToString().ToUpper() == "NA" ? "0" : row["ACMaxMarks"].ToString().ToUpper() == "NAA" ? "0" : row["ACMaxMarks"]) +
   Convert.ToDecimal(row["PROMaxMarks"].ToString() == "" ? "0" : row["PROMaxMarks"].ToString() == "null" ? "0" : row["PROMaxMarks"].ToString().ToUpper() == "NA" ? "0" : row["PROMaxMarks"].ToString().ToUpper() == "NAA" ? "0" : row["PROMaxMarks"]) +
   Convert.ToDecimal(row["TOBMaxMarks"].ToString() == "" ? "0" : row["TOBMaxMarks"].ToString() == "null" ? "0" : row["TOBMaxMarks"].ToString().ToUpper() == "NA" ? "0" : row["TOBMaxMarks"].ToString().ToUpper() == "NAA" ? "0" : row["TOBMaxMarks"]) +
   Convert.ToDecimal(row["HCWMaxMarks"].ToString() == "" ? "0" : row["HCWMaxMarks"].ToString() == "null" ? "0" : row["HCWMaxMarks"].ToString().ToUpper() == "NA" ? "0" : row["HCWMaxMarks"].ToString().ToUpper() == "NAA" ? "0" : row["HCWMaxMarks"]) +
   Convert.ToDecimal(row["OTHMaxMarks"].ToString() == "" ? "0" : row["OTHMaxMarks"].ToString() == "null" ? "0" : row["OTHMaxMarks"].ToString().ToUpper() == "NA" ? "0" : row["OTHMaxMarks"].ToString().ToUpper() == "NAA" ? "0" : row["OTHMaxMarks"]) +
   Convert.ToDecimal(row["THEMaxMarks"].ToString() == "" ? "0" : row["THEMaxMarks"].ToString() == "null" ? "0" : row["THEMaxMarks"].ToString().ToUpper() == "NA" ? "0" : row["THEMaxMarks"].ToString().ToUpper() == "NAA" ? "0" : row["THEMaxMarks"]) +
     Convert.ToDecimal(row["oralMaxmarks"].ToString() == "" ? "0" : row["oralMaxmarks"].ToString() == "null" ? "0" : row["oralMaxmarks"].ToString().ToUpper() == "NA" ? "0" : row["oralMaxmarks"].ToString().ToUpper() == "NAA" ? "0" : row["oralMaxmarks"]) +
   Convert.ToDecimal(row["OPMaxMarks"].ToString() == "" ? "0" : row["OPMaxMarks"].ToString() == "null" ? "0" : row["OPMaxMarks"].ToString().ToUpper() == "NA" ? "0" : row["OPMaxMarks"].ToString().ToUpper() == "NAA" ? "0" : row["OPMaxMarks"])
   );
                    bussiness.Marks = Marks.ToString();
                    bussiness.grades = Getgradeandpoints(Marks, MaxMarks, 0); ;
                    ilist.Add(bussiness);
                }
                CreateHTMLFile(dtmain, semester, BatchId, Convert.ToString(dtgreensheet.Rows[0]["Address"]), Convert.ToString(dtgreensheet.Rows[0]["CompanyName"]), standard, division, "PrimaryResult", batchcode, reopen, date, stand, Convert.ToString(dtgreensheet.Rows[0]["Uid"]));
            }
        }
      
        catch (Exception m)
        {
            return null;
        }
        return ilist;
    }

    public static string CreateHTMLFile(DataTable dt, string semester, string batchid, string Address, string SchoolName, string standard, string division, string FileName, string batchcode, string open, string declearon, Int32 stand, string Uid)
    {
        Int32 i = 0;
        OperationClass operation = new OperationClass();
        string datep = "";
        try
        {
           
            string dataLogo = "";
            string GetRemarks = "";
           
            DataTable DTRemakrs = new DataTable();
            string path = HttpContext.Current.Server.MapPath("../Images/Picture3.png");
            //using (FileStream fs = new FileStream(path, FileMode.Open))
            //{
            //    byte[] byt = new byte[fs.Length];
            //    fs.Read(byt, 0, (int)fs.Length);
            //    dataLogo = HexEncoding.ToString(byt);

            //}

            datep = System.DateTime.Today.ToString("dd-MM-yyyy");

            if (!Directory.Exists(HttpContext.Current.Server.MapPath("../reportfiles/")))
                Directory.CreateDirectory(HttpContext.Current.Server.MapPath("../reportfiles/"));
            FileInfo ff = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/" + FileName + datep + ".html"));
            if (ff.Exists)
                ff.Delete();
            string nextstd = string.Format(@"select distinct roman_keyword from  tblclassmaster
            where acadmic_year={0} and batchCode='{1}' and class_name=ltrim(rtrim('{2}'))",
            Convert.ToInt32(HttpContext.Current.Session["Year"]), batchid, standard);
            string clas_roman = operation.ExecuteScalar4Command(nextstd);
            string schoolName = string.Format(@"select companyname from tblcompanymaster where isselected=1");
            string name = operation.ExecuteScalar4Command(schoolName);
            string schoolAddress = string.Format(@"select address from tblcompanymaster where isselected=1");
            string address = operation.ExecuteScalar4Command(schoolAddress);
            StringBuilder sb = new StringBuilder();
            DataTable dtGetWorkingDay = new DataTable();

            DataView dvV = new DataView(dt);
            DataTable dtfiler = dvV.ToTable(true, "student_code", "name", "GRNumber");

           
            
            
            for (int y = 0; y < dtfiler.Rows.Count; y++)
            {
                DataView dvdetails = new DataView(dt, "student_Code=" + Convert.ToString(dtfiler.Rows[y][0]), "", DataViewRowState.CurrentRows);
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
                sb.Append("<table cellSpacing='0' cellPadding='0' style='font-size:30.0pt; font-family:Lucida Fax; width:100%;' class='righttopborder leftborder'>");
                //sb.Append("<tr>");
                //sb.Append("<td rowspan='5' style='text-align:left; width:18%;' >");
                //sb.Append("<img style='width:155px;height:93px;margin-bottom:6px;margin-bottom: 6px;margin-top:6px;margin-left:6px;' src=\"" + MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/Tulip.png")) + "\"/></td>");
                //sb.Append("<td style='font-family:Times New Roman; font-size:14pt; text-align:center;color:#17365D'><b>Smt.Shyampatidevi Mishra Educational Trust's&nbsp;&nbsp;&nbsp;</b></td>");
                //sb.Append("</tr>");
                #region
                //sb.Append("<tr>");
                //sb.Append("<td rowspan='5' style='text-align:left; width:18%;' >");
                //sb.Append("<img style='width:78px;height:80px;margin-bottom:6px;margin-bottom: 6px;margin-top:6px;margin-left:6px;' src=\"" + MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/Picture3.png")) + "\"/></td>");
                //sb.Append("<td style='font-family:Times New Roman; font-size:14pt; text-align:center;  padding-right: 53px;color:#17365D'><b>&nbsp;&nbsp;&nbsp;</b></td>");
                //sb.Append("</tr>");

                //sb.Append("<tr><td style='font-family:Cooper Black; font-size:25pt; text-align:left;   padding-left: 120px;'><b>" + name + "</b></td></tr>");
                //sb.Append("<tr><td style='font-family:Times New Roman;font-size:13pt; padding-left: 110px;text-align:left; color:#17365D;'><b>" + address + "</b> </td></tr>");
                //string moti = string.Format(@" https://barcode.tec-it.com/barcode.ashx?data=Name%3A{1}%0AStudent+Code%3A{0}%0AGR+Number%3A+{2}&code=QRCode&translate-esc=true&imagetype=Png&dmsize=Default&eclevel=L", dt.Rows[0]["student_code"], dt.Rows[0]["Name"], dt.Rows[0]["GRNumber"]);
                //sb.Append("<td align='left'><img style='width:85px;height:78px;margin-left: 746px;margin-top: -86px;' src=\"" + moti + "\"/></td></tr></div>");
                #endregion

                sb.Append("<tr>");

                sb.Append("<td rowspan='5' style='text-align:left;' >");
                sb.Append("<img style='width:78px;height:80px;margin-bottom:6px;margin-bottom: 6px;margin-top:6px;margin-left:6px;' src=\"" + MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/Picture3.png")) + "\"/></td>");
                sb.Append("<td style='font-family:Times New Roman; font-size:14pt; text-align:center;  padding-right: 53px;color:#17365D'><b>&nbsp;&nbsp;&nbsp;</b></td>");
                sb.Append("</tr>");

                sb.Append("<tr><td style='font-family:Cooper Black; font-size:25pt; text-align:left;   padding-left: 90px;'><b>" + name + "</b></td></tr>");
                sb.Append("<tr><td style='font-family:Times New Roman;font-size:13pt; padding-left: 110px;text-align:left; color:#17365D;'><b>" + address + "</b> </td></tr>");

                sb.Append("<tr>");
                string moti143 = string.Format(@" https://barcode.tec-it.com/barcode.ashx?data=Name%3A{1}%0AStudent+Code%3A{0}%0AGR+Number%3A+{2}&code=QRCode&translate-esc=true&imagetype=Png&dmsize=Default&eclevel=L", dt.Rows[0]["student_code"], dt.Rows[0]["Name"], dt.Rows[0]["GRNumber"]);
                sb.Append("<td rowspan='5' style='text-align:right;' >");
                sb.Append("<img style='width:92px;height:74px;margin-bottom:6px;margin-bottom: 6px;margin-top:-74px;margin-left:6px;' src=\"" + moti143 + "\"/></td>");
                sb.Append("<td style='font-family:Times New Roman; font-size:7pt; text-align:left;color:#17365D'><b>&nbsp;&nbsp;&nbsp;</b></td>");
                sb.Append("</tr>");
                //sb.Append("<tr><td style='font-family:Times New Roman; font-size:11pt; text-align:left;color:#17365D'><b>Email:-irisinternationalschool2014@gmail.com &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Recognition No.: "+ "शिउसं/माध्य-४/स्वयंअशाळा/१४-१५/८४६६-९०२९. दि.२७/०३/२०१४ " +"</b></td></tr>");
                sb.Append("<tr><td style='font-family:Times New Roman; font-size:10pt; text-align:left;color:#17365D'><b></b></td></tr>");
                sb.Append("<tr><td style='font-family:Times New Roman;font-size:10pt; text-align:left;color:#17365D''><b></td></tr>");


                #region remarks

                GetRemarks = string.Format(@"select specialprogress,interesthobbies,improvement from tblStudentsRemarksDetailsForResult where acadmic_year={0} and
studentcode='{1}'  and semester='{2}'", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToString(dtnew.Rows[0]["Student_code"]), semester);
                DTRemakrs = operation.GetTable4Command(GetRemarks);

                #endregion remarks


                sb.Append("</table>");

                sb.Append("<table style='width:100%;border: 1px solid;'>");
                sb.Append("<tr>");

                string nameeee = "";
                if (semester == "1")
                {
                    //sb.Append(" <td style='margin-top:-1px;text-align:center;font-size:4px;' colspan='3'>");
                    sb.Append(" <td style='margin-top:-1px;text-align:center;font-size:4px;' colspan='3'>");
                    //=-=nameeee = "<b style='font-size: 17px;font-family: initial;'>PROGRESS REPORT FOR THE FIRST SEMESTER EXAMINATION</b>";
                    sb.Append("<b style='font-size: 17px;font-family: initial;'>PROGRESS REPORT FOR THE FIRST TERM EXAMINATION</b>)");
                    sb.Append("</td>");
                    //sb.Append("PROGRESS REPORT FOR THE FIRST SEMESTER EXAMINATION");
                    //-==  sb.Append("</td>");
                }
                else if (semester == "3")
                {
                    //-==-  sb.Append("<center><font size='4 px'; family='calibri'>");
                    sb.Append(" <td style='margin-top:-1px;text-align:center;font-size:4px;' colspan='3'>");
                    //-=-nameeee = "<b style='font-size: 17px;font-family: initial;'>PROGRESS REPORT FOR THE FIRST UNIT TEST EXAMINATION</b>";
                    sb.Append("<b style='font-size: 17px;font-family: initial;'>PROGRESS REPORT FOR THE FIRST UNIT EXAMINATION</b>");
                    sb.Append("</td>");
                    //sb.Append("PROGRESS REPORT FOR THE FIRST UNIT TEST EXAMINATION");
                    //-==-=  sb.Append("</font></center>");
                }
                else if (semester == "4")
                {
                    //-=-=-  sb.Append("<center><font size='4 px'; family='calibri'>");
                    sb.Append(" <td style='margin-top:-1px;text-align:center;font-size:4px;' colspan='3'>");
                    //-=-= nameeee = "<b style='font-size: 17px;font-family: initial;'>PROGRESS REPORT FOR THE SECOND UNIT TEST EXAMINATION</b>";
                    sb.Append("<b style='font-size: 17px;font-family: initial;'>PROGRESS REPORT FOR THE SECOND UNIT  EXAMINATION</b>");
                    sb.Append("</td>");
                    //sb.Append("PROGRESS REPORT FOR THE SECOND UNIT TEST EXAMINATION");
                    //=--=  sb.Append("</font></center>");
                }

                else if (semester == "2")
                {
                    //-=--sb.Append("<center><font size='4 px'; family='calibri'>");
                    sb.Append(" <td style='margin-top:-1px;text-align:center;font-size:4px;' colspan='3'>");
                    //-== nameeee = "<b style='font-size: 17px;font-family: initial;'>PROGRESS REPORT FOR THE SECOND SEMESTER EXAMINATION</b>";
                    sb.Append("<b style='font-size: 17px;font-family: initial;'>PROGRESS REPORT FOR THE SECOND TERM EXAMINATION</b>");
                    sb.Append("</td>");
                    // sb.Append("PROGRESS REPORT FOR THE SECOND SEMESTER EXAMINATION");
                    //=-=-  sb.Append("</font></center>");
                }
                else
                {
                    //-== sb.Append("<center><font size='4 px'; family='calibri'>");
                    sb.Append(" <td style='margin-top:-1px;text-align:center;font-size:4px;' colspan='3'>");
                    //-=-=-nameeee = "<b style='font-size: 17px;font-family: initial;'>PROGRESS REPORT FOR THE SECOND SEMESTER EXAMINATION</b>";
                    sb.Append("<b style='font-size: 17px;font-family: initial;'>PROGRESS REPORT FOR THE SECOND TERM EXAMINATION</b>");
                    sb.Append("</td>");
                    // sb.Append("PROGRESS REPORT FOR THE SECOND SEMESTER EXAMINATION");
                    //-=-= sb.Append("</font></center>");
                }

                sb.Append("</tr>");
                sb.Append("</table>");
                //=--=- sb.Append("<tr><td style='font-family:Lucida Fax; font-size:10pt; text-align:center;'  >" + address + "<br /><b>" + nameeee + "</b></td></tr>");
                //sb.Append("<tr><td style='font-family:Lucida Fax; font-size:12pt; text-align:center;' >&nbsp;</td></tr>");
                // sb.Append("<br/>");
                //-=-sb.Append("</table>");

                sb.Append("<div>");
                sb.Append("<table cellSpacing='0' cellPadding='2' style='font-size:11.0pt; font-family:Calibri; width:100%;' class='rightborder leftborder'>");
                sb.Append("<tr>");
                sb.Append("<td style=' width:5%' class='rightborder leftborder'><b>STD.</b></td>");
                sb.Append("<td style=' width:5%' class='rightborder'><b>DIV.</b></td>");
                sb.Append("<td style=' width:7%' class='rightborder'><b>ROLL NO.</b></td>");
                sb.Append("<td style=' width:8%' class='rightborder' ><b>G.R. NO.</b></td>");
                //sb.Append("<td style=' width:7%' class='rightborder' ><b>STUDENT CODE</b></td>");
                sb.Append("<td style=' width:7%' class='rightborder' ><b>UID</b></td>");
               
                sb.Append("<td style=' width:25%' class='rightborder'><b>STUDENT'S NAME</b></td>");
                sb.Append("<td style=' width:13%' class='rightborder'><b>ACADEMIC YEAR</b></td>");
                sb.Append("<td style=' width:13%' class='rightborder'><b>SECTION</b></td>");
                sb.Append("<td style=' width:12%' class='rightborder'><b>DATE OF BIRTH</b></td>");
                sb.Append("</tr>");
                sb.Append("<tr>");
                sb.Append("<td style=' width:5%' class='righttopborder leftborder'>" + Convert.ToString(dtnew.Rows[0]["std"]).ToUpper() + "</td>");
                sb.Append("<td style=' width:5%' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["Division"]).ToUpper() + "</td>");
                sb.Append("<td style=' width:7%' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["RN"]).ToUpper() + "</td>");
                sb.Append("<td style=' width:8%' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["GRNumber"]==DBNull.Value?"" : dtnew.Rows[0]["GRNumber"]==""?"0":dtnew.Rows[0]["GRnumber"]).ToUpper() + "</td>");
                // sb.Append("<td style=' width:7%' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["Student_Code"]).ToUpper() + "</td>");
                sb.Append("<td style=' width:8%' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["UID"] == DBNull.Value ? "" : dtnew.Rows[0]["UID"]).ToUpper() + "</td>");
                sb.Append("<td style=' width:25%' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["Name"]).ToUpper() + "</td>");
                sb.Append("<td style=' width:13%' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["acadmicyear"]).ToUpper() + "</td>");
                sb.Append("<td style=' width:13%' class='righttopborder'>" + Convert.ToString(batchcode).ToUpper() + "</td>");
                sb.Append("<td style=' width:12%' class='topborder rightborder'>" + Convert.ToString(dtnew.Rows[0]["BirthDate"]) + "</td>");
                sb.Append("</tr>");
                sb.Append("</table>");
                sb.Append("</div>");
                //sb.Append("<br/>");
                //sb.Append("<div style='margin-top:3px;' >");

                sb.Append("<div>");
                sb.Append("<table cellSpacing='0' cellPadding='2' style='font-size:11.0pt; font-family:Calibri; width:100%;'>");
                sb.Append("<tr style='background-color: #D3D3D3;'>");

                //======= 1st Unit Test -==========
                if (semester == "3" || semester == "4")
                {
                    sb.Append("</tr>");
                    sb.Append("</table>");
                    sb.Append("</div>");
                   // sb.Append("<br/>");
                    //----sb.Append("<div style='margin-top:10px;' >");
                    sb.Append("<div>");
                    sb.Append("<table cellSpacing='0'cellPadding='2' style='font-size:11.0pt; font-family:Calibri; width:100%;' class='leftborder rightborder'>");
                    sb.Append("  <tr  style='background-color: #D3D3D3;'>");
                    sb.Append("  <td rowspan='2' style='width:20%;padding-bottom: 38px;'>   <b>       SUBJECT</b>       </td>");
                    sb.Append("  <td colspan='6' style='width:10%' class='leftborder'>  <b>      FORMATIVE <br/>EVALUATION</b></td>");
                    //sb.Append("  <td colspan='2' style='width:10%' class='leftborder'>  <b>         SUMMATIVE<br/> EVALUATION </b>       </td>");
                    //sb.Append("  <td colspan='2' style='width:10%' class='leftborder'>  <b>         TOTAL               </b>       </td>");
                    sb.Append("<td colspan='1' rowspan='2'  style='width:40%;padding-bottom: 0px; font-size: 16px;' class='leftborder' > <b>  DESCRIPTIVE REMARKS  </b>      </td>");
                    sb.Append("<td colspan='3' style='width:29%' class='leftborder'>    <b>         ATTENDANCE     </b>   </td>");
                    sb.Append("</tr>");
                    sb.Append("<tr  style='background-color: #D3D3D3;'>");
                    sb.Append("<td colspan='3' class='signborder' style='font-size:10.0pt'>     <b>     OUT OF   </b>    </td>");
                    sb.Append("<td colspan='3' class='signborder' style='font-size:10.0pt'>    <b>      GRADE   </b>     </td>");
                    //sb.Append("<td class='signborder' style='font-size:10.0pt'>   <b>       OUT OF  </b>     </td>");
                    //sb.Append("<td class='signborder' style='font-size:10.0pt'>   <b>       GRADE  </b>      </td>");
                    //sb.Append("<td class='signborder' style='font-size:10.0pt'>     <b>     OUT OF  </b>     </td>");
                    //sb.Append("<td class='signborder' style='font-size:10.0pt'>    <b>      GRADE   </b>     </td>");
                    sb.Append("<td class='signborder' style='width:6%;font-size:10.0pt'>   <b>       MONTH    </b>    </td>");
                    sb.Append("<td class='signborder' style='width:10%;font-size:10.0pt'>   <b>       WORKING DAYS   </b>    </td>");
                    sb.Append("<td class='signborder' style='width:8%;font-size:10.0pt'>  <b>        PRESENT DAYS   </b>   </td>");
                }
                //========= 1st Unit Test End ===============

                //===== 1st Semester -==========
                else
                {
                    //sb.Append("<td style=' width:5%' class='rightborder'><b>STD.</b></td>");
                    //sb.Append("<td style=' width:5%' class='rightborder'><b>DIV.</b></td>");
                    //sb.Append("<td style=' width:7%'  class='rightborder'><b>ROLL NO.</b></td>");
                    //sb.Append("<td style=' width:8%' class='rightborder' ><b>G.R. NO.</b></td>");
                    //sb.Append("<td style=' width:7%' class='rightborder' ><b>UID NO.</b></td>");
                    //// sb.Append("<td style=' width:7%' class='rightborder' ><b>CODE</b></td>");

                    //sb.Append("<td style=' width:25%' class='rightborder'><b>STUDENT'S NAME</b></td>");
                    //sb.Append("<td style=' width:13%' class='rightborder'><b>ACADEMIC YEAR</b></td>");
                    //sb.Append("<td style=' width:13%' class='rightborder'><b>SECTION</b></td>");
                    //sb.Append("<td style=' width:12%;text-align: center;'><b>BIRTH DATE</b></td>");
                    ////sb.Append("<td style=' width:12%'><b>D.O.B</b></td>");
                    //sb.Append("</tr>");
                    //sb.Append("<tr>");
                    //sb.Append("<td style=' width:5%' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["std"]).ToUpper() + "</td>");
                    //sb.Append("<td style=' width:5%' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["Division"]).ToUpper() + "</td>");
                    //sb.Append("<td style=' width:7%' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["RN"]).ToUpper() + "</td>");
                    //sb.Append("<td style=' width:8%' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["GRNumber"]).ToUpper() + "</td>");
                    //// sb.Append("<td style=' width:7%' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["Student_Code"]).ToUpper() + "</td>");

                    //sb.Append("<td style=' width:7%' class='righttopborder'>" + Convert.ToString(Uid) + "</td>");
                    //sb.Append("<td style=' width:25%' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["Name"]).ToUpper() + "</td>");
                    //sb.Append("<td style=' width:13%' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["acadmicyear"]).ToUpper() + "</td>");
                    //sb.Append("<td style=' width:13%' class='righttopborder'>" + Convert.ToString(batchcode).ToUpper() + "</td>");
                    //sb.Append("<td style=' width:12%' class='topborder'>" + Convert.ToString(dtnew.Rows[0]["BirthDate"]) + "</td>");
                    sb.Append("</tr>");
                    sb.Append("</table>");
                   // sb.Append("</div>");
                   // sb.Append("<br/>");
                    //----sb.Append("<div style='margin-top:10px;' >");
                  //  sb.Append("<div>");
                    sb.Append("<table cellSpacing='0'cellPadding='2' style='font-size:11.0pt; font-family:Calibri; width:100%;' class='rightborder leftborder'>");
                    sb.Append("  <tr  style='background-color: #D3D3D3;'>");
                    sb.Append("  <td rowspan='2' style='width:20%;padding-bottom: 38px;       text-align: center;   padding-bottom: 1px;'>   <b>       SUBJECT</b>       </td>");
                    sb.Append("  <td colspan='2' style='width:10%' class='leftborder'>  <b>      FORMATIVE <br/>EVALUATION</b></td>");
                    sb.Append("  <td colspan='2' style='width:10%' class='leftborder'>  <b>         SUMMATIVE<br/> EVALUATION </b>       </td>");
                    sb.Append("  <td colspan='2' style='width:10%' class='leftborder'>  <b>         TOTAL               </b>       </td>");
                    sb.Append("<td colspan='1' rowspan='2'  style='width:40%;padding-bottom: 0px; font-size: 16px;' class='leftborder' > <b>  DESCRIPTIVE REMARKS  </b>      </td>");
                    sb.Append("<td colspan='3' style='width:29%' class='leftborder'>    <b>         ATTENDANCE     </b>   </td>");
                    sb.Append("</tr>");
                    sb.Append("<tr  style='background-color: #D3D3D3;'>");
                    sb.Append("<td class='signborder' style='font-size:10.0pt'>     <b>     OUT OF   </b>    </td>");
                    sb.Append("<td class='signborder' style='font-size:10.0pt'>    <b>      GRADE   </b>     </td>");
                    sb.Append("<td class='signborder' style='font-size:10.0pt'>   <b>       OUT OF  </b>     </td>");
                    sb.Append("<td class='signborder' style='font-size:10.0pt'>   <b>       GRADE  </b>      </td>");
                    sb.Append("<td class='signborder' style='font-size:10.0pt'>     <b>     OUT OF  </b>     </td>");
                    sb.Append("<td class='signborder' style='font-size:10.0pt'>    <b>      GRADE   </b>     </td>");
                    sb.Append("<td class='signborder' style='width:6%;font-size:10.0pt'>   <b>       MONTH    </b>    </td>");
                    sb.Append("<td class='signborder' style='width:10%;font-size:10.0pt'>   <b>       WORKING DAYS   </b>    </td>");
                    sb.Append("<td class='signborder' style='width:8%;font-size:10.0pt'>  <b>        PRESENT DAYS   </b>   </td>");
                }
                sb.Append("</tr>");
                string sql = string.Format(@"select distinct CAST (subjectcode AS varchar) subjectcode,title from tblcoursemaster where 
semester={0} and batchCode='{1}' and class_Name='{2}' and acadmic_year={3} order by CAST (subjectcode AS varchar) ", semester, batchid, standard, Convert.ToInt32(HttpContext.Current.Session["Year"]));
                DataTable dtsubject = operation.GetTable4Command(sql);
                Int32 count = Convert.ToInt32(dtsubject.Rows.Count);
                DataView dvsubject = new DataView(dtsubject);
                Int32 totaldays = 0; Int32 TotalAttendence = 0;
                decimal totalsub = 0, totalstudentmarks = 0, totalgrandstudentmarks = 0, totalsummative = 0, totalstudentmarkssummative = 0, totalgrandsubmarks = 0,totalstudentoutof=0,totalstudentobt=0;
                string days = "";
                dtsubject = dvsubject.ToTable(true, "subjectcode", "title");

                //======= 1st & 2nd Unit Test -==========
                if (semester == "3" || semester == "4")
                {
                     DataTable dtsubwisemew = new DataTable();
                    DataView dvsubjectwise = new DataView();
                    for (var w = 0; w < 13; w++)
                    {
                        if (dtsubject.Rows.Count > w)
                        {
                            dvsubjectwise = new DataView(dtnew, "subjectcode='" + Convert.ToString(dtsubject.Rows[w][0]) + "'", "", DataViewRowState.CurrentRows);

                            dtsubwisemew = dvsubjectwise.ToTable();
                        }

                       
                        if (dtsubwisemew != null && dtsubwisemew.Rows.Count > 0)
                        {
                            for (var z = 0; z < dtsubwisemew.Rows.Count; z++)
                            {
                                sb.Append("<tr>");
                                decimal femarks = 0, semarks = 0, femaxmarks = 0, semaxmarks = 0, fesetotalmarks = 0, fesetotalmaxmarks = 0;

                                femarks = (Convert.ToDecimal(Convert.ToDecimal(dtsubwisemew.Rows[z]["DDO"].ToString() == "-" ? "0" : dtsubwisemew.Rows[z]["DDO"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["DDO"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["DDO"].ToString().ToUpper() == "NA" ? "0" : dtsubwisemew.Rows[z]["DDO"].ToString().ToUpper() == "NAA" ? "0" : dtsubwisemew.Rows[z]["DDO"]) +
                                Convert.ToDecimal(dtsubwisemew.Rows[z]["OW"].ToString() == "-" ? "0" : dtsubwisemew.Rows[z]["OW"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["OW"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["OW"].ToString().ToUpper() == "NA" ? "0" : dtsubwisemew.Rows[z]["OW"].ToString().ToUpper() == "NAA" ? "0" : dtsubwisemew.Rows[z]["OW"]) +
                                Convert.ToDecimal(dtsubwisemew.Rows[z]["PE"].ToString() == "-" ? "0" : dtsubwisemew.Rows[z]["PE"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["PE"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["PE"].ToString().ToUpper() == "NA" ? "0" : dtsubwisemew.Rows[z]["PE"].ToString().ToUpper() == "NAA" ? "0" : dtsubwisemew.Rows[z]["PE"]) +
                                Convert.ToDecimal(dtsubwisemew.Rows[z]["AC"].ToString() == "-" ? "0" : dtsubwisemew.Rows[z]["AC"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["AC"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["AC"].ToString().ToUpper() == "NA" ? "0" : dtsubwisemew.Rows[z]["AC"].ToString().ToUpper() == "NAA" ? "0" : dtsubwisemew.Rows[z]["AC"]) +
                                Convert.ToDecimal(dtsubwisemew.Rows[z]["PRO"].ToString() == "-" ? "0" : dtsubwisemew.Rows[z]["PRO"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["PRO"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["PRO"].ToString().ToUpper() == "NA" ? "0" : dtsubwisemew.Rows[z]["PRO"].ToString().ToUpper() == "NAA" ? "0" : dtsubwisemew.Rows[z]["PRO"]) +
                                Convert.ToDecimal(dtsubwisemew.Rows[z]["TOB"].ToString() == "-" ? "0" : dtsubwisemew.Rows[z]["TOB"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["TOB"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["TOB"].ToString().ToUpper() == "NA" ? "0" : dtsubwisemew.Rows[z]["TOB"].ToString().ToUpper() == "NAA" ? "0" : dtsubwisemew.Rows[z]["TOB"]) +
                                Convert.ToDecimal(dtsubwisemew.Rows[z]["HCW"].ToString() == "-" ? "0" : dtsubwisemew.Rows[z]["HCW"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["HCW"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["HCW"].ToString().ToUpper() == "NA" ? "0" : dtsubwisemew.Rows[z]["HCW"].ToString().ToUpper() == "NAA" ? "0" : dtsubwisemew.Rows[z]["HCW"]) +
                                Convert.ToDecimal(dtsubwisemew.Rows[z]["OTH"].ToString() == "-" ? "0" : dtsubwisemew.Rows[z]["OTH"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["OTH"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["OTH"].ToString().ToUpper() == "NA" ? "0" : dtsubwisemew.Rows[z]["OTH"].ToString().ToUpper() == "NAA" ? "0" : dtsubwisemew.Rows[z]["OTH"])
                                ));
                                //semarks = (Convert.ToDecimal(Convert.ToDecimal(dtsubwisemew.Rows[z]["THE"].ToString() == "-" ? "0" : dtsubwisemew.Rows[z]["THE"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["THE"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["THE"].ToString().ToUpper() == "NA" ? "0" : dtsubwisemew.Rows[z]["THE"].ToString().ToUpper() == "NAA" ? "0" : dtsubwisemew.Rows[z]["THE"]) +
                                //Convert.ToDecimal(dtsubwisemew.Rows[z]["OP"].ToString() == "-" ? "0" : dtsubwisemew.Rows[z]["OP"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["OP"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["OP"].ToString().ToUpper() == "NA" ? "0" : dtsubwisemew.Rows[z]["OP"].ToString().ToUpper() == "NAA" ? "0" : dtsubwisemew.Rows[z]["OP"]) +
                                // Convert.ToDecimal(dtsubwisemew.Rows[z]["oral"].ToString() == "-" ? "0" : dtsubwisemew.Rows[z]["oral"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["oral"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["oral"].ToString().ToUpper() == "NA" ? "0" : dtsubwisemew.Rows[z]["oral"].ToString().ToUpper() == "NAA" ? "0" : dtsubwisemew.Rows[z]["oral"])
                                //));
                                femaxmarks = (Convert.ToDecimal(Convert.ToDecimal(dtsubwisemew.Rows[z]["DDOMaxMarks"].ToString() == "-" ? "0" : dtsubwisemew.Rows[z]["DDOMaxMarks"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["DDOMaxMarks"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["DDOMaxMarks"].ToString().ToUpper() == "NA" ? "0" : dtsubwisemew.Rows[z]["DDOMaxMarks"].ToString().ToUpper() == "NAA" ? "0" : dtsubwisemew.Rows[z]["DDOMaxMarks"]) +
                                Convert.ToDecimal(dtsubwisemew.Rows[z]["OWMaxMarks"].ToString() == "-" ? "0" : dtsubwisemew.Rows[z]["OWMaxMarks"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["OWMaxMarks"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["OWMaxMarks"].ToString().ToUpper() == "NA" ? "0" : dtsubwisemew.Rows[z]["OWMaxMarks"].ToString().ToUpper() == "NAA" ? "0" : dtsubwisemew.Rows[z]["OWMaxMarks"]) +
                                Convert.ToDecimal(dtsubwisemew.Rows[z]["PEMaxMarks"].ToString() == "-" ? "0" : dtsubwisemew.Rows[z]["PEMaxMarks"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["PEMaxMarks"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["PEMaxMarks"].ToString().ToUpper() == "NA" ? "0" : dtsubwisemew.Rows[z]["PEMaxMarks"].ToString().ToUpper() == "NAA" ? "0" : dtsubwisemew.Rows[z]["PEMaxMarks"]) +
                                Convert.ToDecimal(dtsubwisemew.Rows[z]["ACMaxMarks"].ToString() == "-" ? "0" : dtsubwisemew.Rows[z]["ACMaxMarks"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["ACMaxMarks"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["ACMaxMarks"].ToString().ToUpper() == "NA" ? "0" : dtsubwisemew.Rows[z]["ACMaxMarks"].ToString().ToUpper() == "NAA" ? "0" : dtsubwisemew.Rows[z]["ACMaxMarks"]) +
                                Convert.ToDecimal(dtsubwisemew.Rows[z]["PROMaxMarks"].ToString() == "-" ? "0" : dtsubwisemew.Rows[z]["PROMaxMarks"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["PROMaxMarks"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["PROMaxMarks"].ToString().ToUpper() == "NA" ? "0" : dtsubwisemew.Rows[z]["PROMaxMarks"].ToString().ToUpper() == "NAA" ? "0" : dtsubwisemew.Rows[z]["PROMaxMarks"]) +
                                Convert.ToDecimal(dtsubwisemew.Rows[z]["TOBMaxMarks"].ToString() == "-" ? "0" : dtsubwisemew.Rows[z]["TOBMaxMarks"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["TOBMaxMarks"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["TOBMaxMarks"].ToString().ToUpper() == "NA" ? "0" : dtsubwisemew.Rows[z]["TOBMaxMarks"].ToString().ToUpper() == "NAA" ? "0" : dtsubwisemew.Rows[z]["TOBMaxMarks"]) +
                                Convert.ToDecimal(dtsubwisemew.Rows[z]["HCWMaxMarks"].ToString() == "-" ? "0" : dtsubwisemew.Rows[z]["HCWMaxMarks"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["HCWMaxMarks"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["HCWMaxMarks"].ToString().ToUpper() == "NA" ? "0" : dtsubwisemew.Rows[z]["HCWMaxMarks"].ToString().ToUpper() == "NAA" ? "0" : dtsubwisemew.Rows[z]["HCWMaxMarks"]) +
                                Convert.ToDecimal(dtsubwisemew.Rows[z]["OTHMaxMarks"].ToString() == "-" ? "0" : dtsubwisemew.Rows[z]["OTHMaxMarks"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["OTHMaxMarks"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["OTHMaxMarks"].ToString().ToUpper() == "NA" ? "0" : dtsubwisemew.Rows[z]["OTHMaxMarks"].ToString().ToUpper() == "NAA" ? "0" : dtsubwisemew.Rows[z]["OTHMaxMarks"])
                                ));
                                //semaxmarks = (Convert.ToDecimal(Convert.ToDecimal(dtsubwisemew.Rows[z]["THEMaxMarks"].ToString() == "-" ? "0" : dtsubwisemew.Rows[z]["THEMaxMarks"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["THEMaxMarks"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["THEMaxMarks"].ToString().ToUpper() == "NA" ? "0" : dtsubwisemew.Rows[z]["THEMaxMarks"].ToString().ToUpper() == "NAA" ? "0" : dtsubwisemew.Rows[z]["THEMaxMarks"]) +
                                //Convert.ToDecimal(dtsubwisemew.Rows[z]["OPMaxMarks"].ToString() == "-" ? "0" : dtsubwisemew.Rows[z]["OPMaxMarks"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["OPMaxMarks"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["OPMaxMarks"].ToString().ToUpper() == "NA" ? "0" : dtsubwisemew.Rows[z]["OPMaxMarks"].ToString().ToUpper() == "NAA" ? "0" : dtsubwisemew.Rows[z]["OPMaxMarks"]) +
                                // Convert.ToDecimal(dtsubwisemew.Rows[z]["oralMaxmarks"].ToString() == "-" ? "0" : dtsubwisemew.Rows[z]["oralMaxmarks"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["oralMaxmarks"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["oralMaxmarks"].ToString().ToUpper() == "NA" ? "0" : dtsubwisemew.Rows[z]["oralMaxmarks"].ToString().ToUpper() == "NAA" ? "0" : dtsubwisemew.Rows[z]["oralMaxmarks"])
                                //));
                                //-==- fesetotalmarks = femarks + semarks;
                                //-=- fesetotalmaxmarks = femaxmarks + semaxmarks;
                                fesetotalmarks = femarks;
                                fesetotalmaxmarks = femaxmarks;
                                
                                if(count > w)
                                {
                                     totalstudentoutof += femaxmarks;
                                     totalstudentobt += femarks;
                                }

                               

                                for (i = 1; i < 10; i++)
                                {
                                    switch (i)
                                    {
                                           case 1:
                                            if (dtsubject.Rows.Count > w)
                                            {
                                                sb.Append("<td style='text-align:left; ' class='startborder'>&nbsp;&nbsp;" + Convert.ToString(dtsubwisemew.Rows[z]["subjecttitle"]) + "</td>");
                                            }
                                            else if (w == 12)
                                            {
                                                sb.Append("<td style='text-align:left; ' class='startborder'>&nbsp;&nbsp; <b>GRAND TOTAL<b/> </td>");

                                            }
                                            else
                                                sb.Append("<td style='text-align:left; ' class='startborder'>&nbsp;&nbsp;</td>");
                                            break;
                                        case 2:
                                            if (dtsubject.Rows.Count > w)
                                            {
                                                if (femaxmarks == 0)
                                                    sb.Append("<td colspan='3' class='signborder'>-</td>");
                                                else
                                                    sb.Append("<td colspan='3' class='signborder'>" + Convert.ToString(femaxmarks / 2) + "</td>");
                                            }
                                            else if (w == 12)
                                            {
                                                sb.Append("<td colspan='3' class='signborder'><b>" + Convert.ToString(totalstudentoutof / 2) + "</b></td>");
                                            }
                                            else
                                                sb.Append("<td colspan='3' class='signborder'></td>");
                                            break;
                                        case 3:
                                            string moti1 = Getgradeandpoints(totalstudentobt, totalstudentoutof / 2, 0);
                                            if (dtsubject.Rows.Count > w)
                                            {
                                                if (femaxmarks == 0)
                                                    sb.Append("<td colspan='3' class='signborder'>-</td>");
                                                else
                                                {
                                                    string fegrade = Getgradeandpoints(femarks, femaxmarks / 2, 0);
                                                    sb.Append("<td colspan='3' class='signborder'>" + Convert.ToString(fegrade) + "</td>");
                                                }
                                            }
                                            else if (w == 12)
                                            {
                                                sb.Append("<td  colspan='3' class='signborder'><b>" + Convert.ToString(moti1) + "</b></td>");
                                            }
                                            else
                                                sb.Append("<td colspan='3' class='signborder'></td>");
                                            break;
                                        //case 4:
                                        //    if (semaxmarks == 0)
                                        //        sb.Append("<td class='signborder'>-</td>");
                                        //    else
                                        //        sb.Append("<td class='signborder'>" + Convert.ToString(semaxmarks) + "</td>");
                                        //    break;
                                        //case 5:
                                        //    if (semaxmarks == 0)
                                        //        sb.Append("<td class='signborder'>-</td>");
                                        //    else
                                        //    {
                                        //        string segrade = Getgradeandpoints(semarks, semaxmarks, 0);
                                        //        sb.Append("<td class='signborder'>" + Convert.ToString(segrade) + "</td>");

                                        //    }
                                        //    break;
                                        //case 6:
                                        //    sb.Append("<td class='signborder'>" + Convert.ToString(fesetotalmaxmarks) + "</td>");
                                        //    break;
                                        //case 7:
                                        //    string fesetotalgrade = Getgradeandpoints(fesetotalmarks, fesetotalmaxmarks, 0);
                                        //    sb.Append("<td class='signborder'>" + Convert.ToString(fesetotalgrade) + "</td>");
                                        //    break;

                                           

                                        case 4:
                                            if (w == 0)
                                            {
                                                sb.Append("<td class='signborder'><b style='    text-decoration: underline;'>SPECIAL PROGRESS</b></td>");
                                            }
                                            else if (w == 4)
                                            {
                                                sb.Append("<td class='signborder'> <b style='    text-decoration: underline;'>INTEREST/HOBBIES </b></td>");
                                            }
                                            else if (w == 8)
                                            {
                                                sb.Append("<td class='signborder'><b style='    text-decoration: underline;'>IMPROVEMENT NEEDED</b></td>");
                                            }
                                            else if (w == 1)
                                            {
                                                if (DTRemakrs.Rows.Count > 0)
                                                {
                                                    sb.Append("<td class='leftborder' >" + Convert.ToString(DTRemakrs.Rows[0]["specialprogress"].ToString().ToUpper() == "SELECT" ? "" : DTRemakrs.Rows[0]["specialprogress"]) + "</td>");
                                                }
                                                else {
                                                    sb.Append("<td class='leftborder' >&emsp;</td>");
                                                }
 }
                                            else if (w == 9)
                                            {


                                                if (DTRemakrs.Rows.Count > 0)
                                                {
                                                    sb.Append("<td class='leftborder'>" + Convert.ToString(DTRemakrs.Rows[0]["improvement"].ToString().ToUpper() == "SELECT" ? "" : DTRemakrs.Rows[0]["improvement"]) + "</td>");
                                                }
                                                else
                                                {
                                                    sb.Append("<td class='leftborder' >&emsp;</td>");
                                                }
                                            }
                                            else if (w == 5)
                                            {


                                                if (DTRemakrs.Rows.Count > 0)
                                                {
                                                    sb.Append("<td class='leftborder'>" + Convert.ToString(DTRemakrs.Rows[0]["interesthobbies"].ToString().ToUpper() == "SELECT" ? "" : DTRemakrs.Rows[0]["interesthobbies"]) + "</td>");
                                                }
                                                else
                                                {
                                                    sb.Append("<td class='leftborder' >&emsp;</td>");
                                                }
                                            }
                                            else
                                                sb.Append("<td class='leftborder'>&nbsp;</td>");
                                            break;
                                        case 5:
                                            string totalpresent = "";
                                            string attendance = "";
                                            #region
                                            if (semester == "4" || semester == "3")
                                            {
                                                if (semester == "3")
                                                {
                                                    if (w == 0)
                                                    {
                                                        sb.Append("<td style='width:5%; ' class='signborder'>JUN</td>");
                                                        string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetailsMonthly where acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
                                                        if (attendance_type != "10")
                                                        {
                                                            // totalpresent = string.Format(@"select count(present) from tblstudentattendencedetails where day_status=1 and attendencemonth='June' and acadmic_year={0} and studentcode={1} and Present='P'", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));
                                                            totalpresent = string.Format(@"select Present from tblstudentattendencedetailsMonthly where acadmic_year={0}  and AttendenceMonth='6' and StudentCode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);

                                                        }
                                                        else
                                                        {
                                                            totalpresent = string.Format(@"select present from tblstudentattendencedetails where  attendencemonth=6 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                                            //totalpresent = string.Format(@"select Present from tblstudentattendencedetailsMonthly where acadmic_year={0}  and AttendenceMonth='6' and StudentCode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                                        }
                                                        attendance = operation.ExecuteScalar4Command(totalpresent);
                                                        if (attendance == "" || attendance == null)
                                                        {
                                                            attendance = "0";
                                                        }


                                                        string sql1 = "";
                                                        if (attendance_type != "10")
                                                        {
                                                            // sql1 = string.Format(@"select count(distinct attendencedate) from tblstudentattendencedetails where attendencemonth='June' and day_status=1
                                                            //and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}'", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]));
                                                            sql1 = string.Format(@"select jun from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                                        }
                                                        else
                                                        {
                                                            sql1 = string.Format(@"select jun from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                                        }
                                                        days = operation.ExecuteScalar4Command(sql1);
                                                        if (days == "" || days == null)
                                                        {
                                                            days = "0";
                                                        }
                                                        totaldays = totaldays + (Convert.ToInt32(days));
                                                        sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
                                                        if (attendance.ToString().Length == 1)
                                                        {
                                                            sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                                        }
                                                        else
                                                        {
                                                            sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                                        }
                                                    }
                                                    else if (w == 1)
                                                    {
                                                        sb.Append("<td class='signborder'>JUL</td>");
                                                        string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails where acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
                                                        if (attendance_type != "10")
                                                        {
                                                           
                                                            totalpresent = string.Format(@"select Present from tblstudentattendencedetailsMonthly where acadmic_year={0}  and AttendenceMonth='7' and StudentCode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                                        }
                                                        else
                                                        {
                                                            totalpresent = string.Format(@"select present from tblstudentattendencedetails where  attendencemonth=7 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                                           
                                                        }
                                                        attendance = operation.ExecuteScalar4Command(totalpresent);
                                                        if (attendance == "" || attendance == null)
                                                        {
                                                            attendance = "0";
                                                        }

                                                        string sql1 = "";
                                                        if (attendance_type != "10")
                                                        {
                                                           
                                                            sql1 = string.Format(@"select july from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                                        }
                                                        else
                                                        {
                                                            sql1 = string.Format(@"select July from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                                        }
                                                        days = operation.ExecuteScalar4Command(sql1);
                                                        if (days == "" || days == null)
                                                        {
                                                            days = "0";
                                                        }
                                                        totaldays = totaldays + (Convert.ToInt32(days));
                                                        sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
                                                        if (attendance.ToString().Length == 1)
                                                        {
                                                            sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                                        }
                                                        else
                                                        {
                                                            sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                                        }
                                                    }
                                                    else if (w == 2)
                                                    {
                                                        sb.Append("<td class='signborder'>AUG</td>");
                                                        string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails where acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
                                                        string sql1 = "";
                                                        if (attendance_type != "10")
                                                        {
                                                           
                                                            totalpresent = string.Format(@"select Present from tblstudentattendencedetailsMonthly where acadmic_year={0}  and AttendenceMonth='8' and StudentCode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);

                                                        }
                                                        else
                                                        {
                                                            totalpresent = string.Format(@"select present from tblstudentattendencedetails where  attendencemonth=8 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                                           
                                                        }

                                                        attendance = operation.ExecuteScalar4Command(totalpresent);
                                                        if (attendance == "" || attendance == null)
                                                        {
                                                            attendance = "0";
                                                        }

                                                        if (attendance_type != "10")
                                                        {
                                                           
                                                            sql1 = string.Format(@"select aug from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                                        }
                                                        else
                                                        {
                                                            sql1 = string.Format(@"select aug from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                                        }
                                                        days = operation.ExecuteScalar4Command(sql1);
                                                        if (days == "" || days == null)
                                                        {
                                                            days = "0";
                                                        }
                                                        totaldays = totaldays + (Convert.ToInt32(days));
                                                        sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
                                                        if (attendance.ToString().Length == 1)
                                                        {
                                                            sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                                        }
                                                        else
                                                        {
                                                            sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                                        }
                                                    }
                                                    else if (w == 3 || w == 4 || w == 8)
                                                    {
                                                        sb.Append("<td style='width:6%;' class='signborder'>&nbsp;</td>");
                                                        sb.Append("<td style='width:10%;' class='signborder'>&nbsp;</td>");
                                                        sb.Append("<td  style='width:8%;'class='signborder'>&nbsp;</td>");
                                                    }
                                                    else if (w == 12)
                                                    {
                                                        totalpresent = string.Format(@"select SUM(convert(int,Present)) from tblstudentattendencedetailsMonthly where   acadmic_year={0} and studentcode={1}  and AttendenceMonth in(6,7,8)", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));
                                                        attendance = operation.ExecuteScalar4Command(totalpresent);
                                                        sb.Append("<td class='signborder'><b>TOTAL</b></td>");
                                                        sb.Append("<td class='signborder'>" + Convert.ToString(totaldays) + "</td>");
                                                        sb.Append("<td  style='width:5%;' class='signborder'>" + Convert.ToString(attendance) + "</td>");
                                                       
                                                    }
                                                    else 
                                                    {
                                                        sb.Append("<td style='width:6%;' class='signborder'>&nbsp;</td>");
                                                        sb.Append("<td style='width:10%;' class='signborder'>&nbsp;</td>");
                                                        sb.Append("<td  style='width:8%;'class='signborder'>&nbsp;</td>");
                                                    }

                                                }
                                                else if (semester == "4")
                                                {
                                                    if (w == 0)
                                                    {
                                                        sb.Append("<td style='width:5%; ' class='signborder'>JUN</td>");
                                                        string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetailsMonthly where acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
                                                        if (attendance_type != "10")
                                                        {
                                                            // totalpresent = string.Format(@"select count(present) from tblstudentattendencedetails where day_status=1 and attendencemonth='June' and acadmic_year={0} and studentcode={1} and Present='P'", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));
                                                            totalpresent = string.Format(@"select Present from tblstudentattendencedetailsMonthly where acadmic_year={0}  and AttendenceMonth='6' and StudentCode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);

                                                        }
                                                        else
                                                        {
                                                            totalpresent = string.Format(@"select present from tblstudentattendencedetails where  attendencemonth=6 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                                            //totalpresent = string.Format(@"select Present from tblstudentattendencedetailsMonthly where acadmic_year={0}  and AttendenceMonth='6' and StudentCode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                                        }
                                                        attendance = operation.ExecuteScalar4Command(totalpresent);
                                                        if (attendance == "" || attendance == null)
                                                        {
                                                            attendance = "0";
                                                        }


                                                        string sql1 = "";
                                                        if (attendance_type != "10")
                                                        {
                                                            // sql1 = string.Format(@"select count(distinct attendencedate) from tblstudentattendencedetails where attendencemonth='June' and day_status=1
                                                            //and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}'", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]));
                                                            sql1 = string.Format(@"select jun from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                                        }
                                                        else
                                                        {
                                                            sql1 = string.Format(@"select jun from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                                        }
                                                        days = operation.ExecuteScalar4Command(sql1);
                                                        if (days == "" || days == null)
                                                        {
                                                            days = "0";
                                                        }
                                                        totaldays = totaldays + (Convert.ToInt32(days));
                                                        sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
                                                        if (attendance.ToString().Length == 1)
                                                        {
                                                            sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                                        }
                                                        else
                                                        {
                                                            sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                                        }
                                                    }
                                                    else if (w == 1)
                                                    {
                                                        sb.Append("<td class='signborder'>JUL</td>");
                                                        string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails where acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
                                                        if (attendance_type != "10")
                                                        {

                                                            totalpresent = string.Format(@"select Present from tblstudentattendencedetailsMonthly where acadmic_year={0}  and AttendenceMonth='7' and StudentCode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                                        }
                                                        else
                                                        {
                                                            totalpresent = string.Format(@"select present from tblstudentattendencedetails where  attendencemonth=7 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);

                                                        }
                                                        attendance = operation.ExecuteScalar4Command(totalpresent);
                                                        if (attendance == "" || attendance == null)
                                                        {
                                                            attendance = "0";
                                                        }

                                                        string sql1 = "";
                                                        if (attendance_type != "10")
                                                        {

                                                            sql1 = string.Format(@"select july from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                                        }
                                                        else
                                                        {
                                                            sql1 = string.Format(@"select July from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                                        }
                                                        days = operation.ExecuteScalar4Command(sql1);
                                                        if (days == "" || days == null)
                                                        {
                                                            days = "0";
                                                        }
                                                        totaldays = totaldays + (Convert.ToInt32(days));
                                                        sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
                                                        if (attendance.ToString().Length == 1)
                                                        {
                                                            sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                                        }
                                                        else
                                                        {
                                                            sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                                        }
                                                    }
                                                    else if (w == 2)
                                                    {
                                                        sb.Append("<td class='signborder'>AUG</td>");
                                                        string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails where acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
                                                        string sql1 = "";
                                                        if (attendance_type != "10")
                                                        {

                                                            totalpresent = string.Format(@"select Present from tblstudentattendencedetailsMonthly where acadmic_year={0}  and AttendenceMonth='8' and StudentCode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);

                                                        }
                                                        else
                                                        {
                                                            totalpresent = string.Format(@"select present from tblstudentattendencedetails where  attendencemonth=8 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);

                                                        }

                                                        attendance = operation.ExecuteScalar4Command(totalpresent);
                                                        if (attendance == "" || attendance == null)
                                                        {
                                                            attendance = "0";
                                                        }

                                                        if (attendance_type != "10")
                                                        {

                                                            sql1 = string.Format(@"select aug from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                                        }
                                                        else
                                                        {
                                                            sql1 = string.Format(@"select aug from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                                        }
                                                        days = operation.ExecuteScalar4Command(sql1);
                                                        if (days == "" || days == null)
                                                        {
                                                            days = "0";
                                                        }
                                                        totaldays = totaldays + (Convert.ToInt32(days));
                                                        sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
                                                        if (attendance.ToString().Length == 1)
                                                        {
                                                            sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                                        }
                                                        else
                                                        {
                                                            sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                                        }
                                                    }
                                                    else if (w == 3)
                                                    {
                                                        sb.Append("<td class='signborder'>SEP</td>");
                                                        string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails where acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
                                                        if (attendance_type != "10")
                                                        {
                                                            // totalpresent = string.Format(@"select count(present) from tblstudentattendencedetails where day_status=1 and attendencemonth='September' and acadmic_year={0} and studentcode={1} and Present='P'", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));
                                                            totalpresent = string.Format(@"select Present from tblstudentattendencedetailsMonthly where acadmic_year={0}  and AttendenceMonth='9' and StudentCode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                                        }
                                                        else
                                                        {
                                                            totalpresent = string.Format(@"select present from tblstudentattendencedetails where  attendencemonth=9 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                                            //  totalpresent = string.Format(@"select Present from tblstudentattendencedetailsMonthly where acadmic_year={0}  and AttendenceMonth='9' and StudentCode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                                        }
                                                        attendance = operation.ExecuteScalar4Command(totalpresent);
                                                        if (attendance == "" || attendance == null)
                                                        {
                                                            attendance = "0";
                                                        }

                                                        string sql1 = "";
                                                        if (attendance_type != "10")
                                                        {
                                                            //                                                        sql1 = string.Format(@"select count(distinct attendencedate) from tblstudentattendencedetails where attendencemonth='September' and day_status=1
                                                            //and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}'", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]));
                                                            sql1 = string.Format(@"select sep from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                                        }
                                                        else
                                                        {
                                                            sql1 = string.Format(@"select sep from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                                        }
                                                        days = operation.ExecuteScalar4Command(sql1);
                                                        if (days == "" || days == null)
                                                        {
                                                            days = "0";
                                                        }
                                                        totaldays = totaldays + (Convert.ToInt32(days));
                                                        sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
                                                        if (attendance.ToString().Length == 1)
                                                        {
                                                            sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                                        }
                                                        else
                                                        {
                                                            sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                                        }
                                                    }
                                                    else if (w == 4)
                                                    {
                                                        sb.Append("<td class='signborder'>OCT</td>");
                                                        string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails where acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
                                                        if (attendance_type != "10")
                                                        {
                                                            //  totalpresent = string.Format(@"select count(present) from tblstudentattendencedetails where day_status=1 and attendencemonth='October' and acadmic_year={0} and studentcode={1} and Present='P'", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));
                                                            totalpresent = string.Format(@"select Present from tblstudentattendencedetailsMonthly where acadmic_year={0}  and AttendenceMonth='10' and StudentCode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                                        }
                                                        else
                                                        {
                                                            totalpresent = string.Format(@"select present from tblstudentattendencedetails where  attendencemonth=10 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                                           
                                                        }

                                                        attendance = operation.ExecuteScalar4Command(totalpresent);
                                                        if (attendance == "" || attendance == null)
                                                        {
                                                            attendance = "0";
                                                        }

                                                        string sql1 = "";
                                                        if (attendance_type != "10")
                                                        {
                                                            
                                                            sql1 = string.Format(@"select oct from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                                        }
                                                        else
                                                        {
                                                            sql1 = string.Format(@"select oct from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                                        }
                                                        days = operation.ExecuteScalar4Command(sql1);
                                                        if (days == "" || days == null)
                                                        {
                                                            days = "0";
                                                        }
                                                        totaldays = totaldays + (Convert.ToInt32(days));
                                                        sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
                                                        if (attendance.ToString().Length == 1)
                                                        {
                                                            sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                                        }
                                                        else
                                                        {
                                                            sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                                        }
                                                    }
                                                    else if (w == 5)
                                                    {
                                                        sb.Append("<td class='signborder'>NOV</td>");
                                                        string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails where acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
                                                        if (attendance_type != "10")
                                                        {
                                                            //  totalpresent = string.Format(@"select count(present) from tblstudentattendencedetails where day_status=1 and attendencemonth='October' and acadmic_year={0} and studentcode={1} and Present='P'", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));
                                                            totalpresent = string.Format(@"select Present from tblstudentattendencedetailsMonthly where acadmic_year={0}  and AttendenceMonth='11' and StudentCode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                                        }
                                                        else
                                                        {
                                                            totalpresent = string.Format(@"select present from tblstudentattendencedetails where  attendencemonth=11 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);

                                                        }

                                                        attendance = operation.ExecuteScalar4Command(totalpresent);
                                                        if (attendance == "" || attendance == null)
                                                        {
                                                            attendance = "0";
                                                        }

                                                        string sql1 = "";
                                                        if (attendance_type != "10")
                                                        {

                                                            sql1 = string.Format(@"select nov from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                                        }
                                                        else
                                                        {
                                                            sql1 = string.Format(@"select nov from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                                        }
                                                        days = operation.ExecuteScalar4Command(sql1);
                                                        if (days == "" || days == null)
                                                        {
                                                            days = "0";
                                                        }
                                                        totaldays = totaldays + (Convert.ToInt32(days));
                                                        sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
                                                        if (attendance.ToString().Length == 1)
                                                        {
                                                            sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                                        }
                                                        else
                                                        {
                                                            sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                                        }
                                                    }
                                                    else if (w == 6)
                                                    {
                                                        sb.Append("<td class='signborder'>DEC</td>");
                                                        string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails where acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
                                                        if (attendance_type != "10")
                                                        {
                                                            //  totalpresent = string.Format(@"select count(present) from tblstudentattendencedetails where day_status=1 and attendencemonth='October' and acadmic_year={0} and studentcode={1} and Present='P'", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));
                                                            totalpresent = string.Format(@"select Present from tblstudentattendencedetailsMonthly where acadmic_year={0}  and AttendenceMonth='12' and StudentCode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                                        }
                                                        else
                                                        {
                                                            totalpresent = string.Format(@"select present from tblstudentattendencedetails where  attendencemonth=12 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);

                                                        }

                                                        attendance = operation.ExecuteScalar4Command(totalpresent);
                                                        if (attendance == "" || attendance == null)
                                                        {
                                                            attendance = "0";
                                                        }

                                                        string sql1 = "";
                                                        if (attendance_type != "10")
                                                        {

                                                            sql1 = string.Format(@"select dec from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                                        }
                                                        else
                                                        {
                                                            sql1 = string.Format(@"select dec from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                                        }
                                                        days = operation.ExecuteScalar4Command(sql1);
                                                        if (days == "" || days == null)
                                                        {
                                                            days = "0";
                                                        }
                                                        totaldays = totaldays + (Convert.ToInt32(days));
                                                        sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
                                                        if (attendance.ToString().Length == 1)
                                                        {
                                                            sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                                        }
                                                        else
                                                        {
                                                            sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                                        }
                                                    }
                                                    else if (w == 7)
                                                    {
                                                        sb.Append("<td class='signborder'>JAN</td>");
                                                        string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails where acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
                                                        if (attendance_type != "10")
                                                        {
                                                            //  totalpresent = string.Format(@"select count(present) from tblstudentattendencedetails where day_status=1 and attendencemonth='October' and acadmic_year={0} and studentcode={1} and Present='P'", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));
                                                            totalpresent = string.Format(@"select Present from tblstudentattendencedetailsMonthly where acadmic_year={0}  and AttendenceMonth='1' and StudentCode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                                        }
                                                        else
                                                        {
                                                            totalpresent = string.Format(@"select present from tblstudentattendencedetails where  attendencemonth=1 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);

                                                        }

                                                        attendance = operation.ExecuteScalar4Command(totalpresent);
                                                        if (attendance == "" || attendance == null)
                                                        {
                                                            attendance = "0";
                                                        }

                                                        string sql1 = "";
                                                        if (attendance_type != "10")
                                                        {

                                                            sql1 = string.Format(@"select jan from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                                        }
                                                        else
                                                        {
                                                            sql1 = string.Format(@"select jan from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                                        }
                                                        days = operation.ExecuteScalar4Command(sql1);
                                                        if (days == "" || days == null)
                                                        {
                                                            days = "0";
                                                        }
                                                        totaldays = totaldays + (Convert.ToInt32(days));
                                                        sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
                                                        if (attendance.ToString().Length == 1)
                                                        {
                                                            sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                                        }
                                                        else
                                                        {
                                                            sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                                        }
                                                    }
                                                    else if (w == 8)
                                                    {
                                                        sb.Append("<td class='signborder'>FEB</td>");
                                                        string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails where acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
                                                        if (attendance_type != "10")
                                                        {
                                                            //  totalpresent = string.Format(@"select count(present) from tblstudentattendencedetails where day_status=1 and attendencemonth='October' and acadmic_year={0} and studentcode={1} and Present='P'", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));
                                                            totalpresent = string.Format(@"select Present from tblstudentattendencedetailsMonthly where acadmic_year={0}  and AttendenceMonth='2' and StudentCode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                                        }
                                                        else
                                                        {
                                                            totalpresent = string.Format(@"select present from tblstudentattendencedetails where  attendencemonth=2 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);

                                                        }

                                                        attendance = operation.ExecuteScalar4Command(totalpresent);
                                                        if (attendance == "" || attendance == null)
                                                        {
                                                            attendance = "0";
                                                        }

                                                        string sql1 = "";
                                                        if (attendance_type != "10")
                                                        {

                                                            sql1 = string.Format(@"select feb from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                                        }
                                                        else
                                                        {
                                                            sql1 = string.Format(@"select feb from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                                        }
                                                        days = operation.ExecuteScalar4Command(sql1);
                                                        if (days == "" || days == null)
                                                        {
                                                            days = "0";
                                                        }
                                                        totaldays = totaldays + (Convert.ToInt32(days));
                                                        sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
                                                        if (attendance.ToString().Length == 1)
                                                        {
                                                            sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                                        }
                                                        else
                                                        {
                                                            sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                                        }
                                                    }
                                                    else if (w == 12)
                                                    {
                                                        totalpresent = string.Format(@"select SUM(convert(int,Present)) from tblstudentattendencedetailsMonthly where   acadmic_year={0} and studentcode={1}  and AttendenceMonth in(6,7,8,9,10,11,12,1,2)", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));
                                                        attendance = operation.ExecuteScalar4Command(totalpresent);
                                                        sb.Append("<td class='signborder'><b>TOTAL</b></td>");
                                                        sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(totaldays) + "</td>");
                                                        sb.Append("<td class='signborder'>" + Convert.ToString(attendance) + "</td>");
                                                    }
                                                    else
                                                    {
                                                        sb.Append("<td class='signborder'></td>");
                                                        sb.Append("<td style='width:5%;' class='signborder'></td>");
                                                        sb.Append("<td style='width:5%;' class='signborder'></td>");
                                                    }
                                                }
                                                //-=- else if (w == 6)
                                                else if (w == 9)
                                                {
                                                    totalpresent = string.Format(@"select count(present) Attendance from tblstudentattendencedetails where acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));
                                                    attendance = operation.ExecuteScalar4Command(totalpresent);
                                                    sb.Append("<td class='signborder'><b>TOTAL</b></td>");
                                                    sb.Append("<td class='signborder'>" + Convert.ToString(attendance) + "</td>");
                                                    sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(totaldays) + "</td>");
                                                }
                                                else if (w == 7)
                                                {
                                                    //sb.Append("<td colspan='3' class='lefttopborder' style='text-align:right; width:20%'>Height in feet and inches:  " + Convert.ToString(dtnew.Rows[0]["height"]).ToUpper() + "</td>");
                                                    sb.Append("<td colspan='3' class='lefttopborder' style='text-align:right; width:20%'></td>");
                                                }
                                                else if (w == 8)
                                                {
                                                    // sb.Append("<td colspan='3' class='lefttopborder' style='text-align:right;'>Weight in kg : " + Convert.ToString(dtnew.Rows[0]["weight"]).ToUpper() + "</td>");
                                                    sb.Append("<td colspan='3' class='lefttopborder' style='text-align:right;'></td>");
                                                }
                                                //=-=else if (w == 9)
                                                //=-=-{
                                                //   -=- sb.Append("<td class='signborder' colspan='3'>&nbsp;</td>");
                                                //=-=-}
                                                else
                                                {
                                                    sb.Append("<td class='signborder'>&nbsp;</td>");
                                                    sb.Append("<td class='signborder'>&nbsp;</td>");
                                                    sb.Append("<td style='width:5%;' class='signborder'>-</td>");
                                                }
                                            }
                                            #endregion
                                            #region
                                            else if (semester == "2" || semester == "4")
                                            {
                                                if (w == 0)
                                                {
                                                    sb.Append("<td style='width:5%; ' class='signborder'>NOV</td>");
                                                    totalpresent = string.Format(@"select count(distinct attendencedate) from tblstudentattendencedetails where attendencemonth='November'  and day_status=1 -- and present in ('p','u','a')
and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}'", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]));
                                                    attendance = operation.ExecuteScalar4Command(totalpresent);
                                                    sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                                    string sql1 = string.Format(@"select count(present) from tblstudentattendencedetails where attendencemonth='November' and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));
                                                    days = operation.ExecuteScalar4Command(sql1);
                                                    totaldays = totaldays + (Convert.ToInt32(days));
                                                    sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
                                                }
                                                else if (w == 1)
                                                {
                                                    sb.Append("<td style='width:5%;' class='signborder'>DEC</td>");
                                                    totalpresent = string.Format(@"select count(distinct attendencedate) from tblstudentattendencedetails where attendencemonth='December'  and day_status=1 -- and present in ('p','u','a')
and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}'", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]));
                                                    attendance = operation.ExecuteScalar4Command(totalpresent);
                                                    sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                                    string sql1 = string.Format(@"select count(present) from tblstudentattendencedetails where attendencemonth='December' and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));
                                                    days = operation.ExecuteScalar4Command(sql1);
                                                    totaldays = totaldays + (Convert.ToInt32(days));
                                                    sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
                                                }
                                                else if (w == 2)
                                                {
                                                    sb.Append("<td style='width:5%;' class='signborder'>JAN</td>");
                                                    totalpresent = string.Format(@"select count(distinct attendencedate) from tblstudentattendencedetails where attendencemonth='January'  and day_status=1 -- and present in ('p','u','a')
and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}'", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]));
                                                    attendance = operation.ExecuteScalar4Command(totalpresent);
                                                    sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                                    string sql1 = string.Format(@"select count(present) from tblstudentattendencedetails where attendencemonth='January' and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));
                                                    days = operation.ExecuteScalar4Command(sql1);
                                                    totaldays = totaldays + (Convert.ToInt32(days));
                                                    sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
                                                }
                                                else if (w == 3)
                                                {
                                                    sb.Append("<td style='width:5%;' class='signborder'>FEB</td>");
                                                    totalpresent = string.Format(@"select count(distinct attendencedate) from tblstudentattendencedetails where attendencemonth='February'  and day_status=1 -- and present in ('p','u','a')
and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}'", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]));
                                                    attendance = operation.ExecuteScalar4Command(totalpresent);
                                                    sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                                    string sql1 = string.Format(@"select count(present) from tblstudentattendencedetails where attendencemonth='February' and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));
                                                    days = operation.ExecuteScalar4Command(sql1);
                                                    totaldays = totaldays + (Convert.ToInt32(days));
                                                    sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
                                                }
                                                else if (w == 4)
                                                {
                                                    sb.Append("<td style='width:5%; ' class='signborder'>MAR</td>");
                                                    totalpresent = string.Format(@"select count(distinct attendencedate) from tblstudentattendencedetails where attendencemonth='March'  and day_status=1 -- and present in ('p','u','a')
and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}'", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]));
                                                    attendance = operation.ExecuteScalar4Command(totalpresent);
                                                    sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                                    string sql1 = string.Format(@"select count(present) from tblstudentattendencedetails where attendencemonth='March' and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));
                                                    days = operation.ExecuteScalar4Command(sql1);
                                                    totaldays = totaldays + (Convert.ToInt32(days));
                                                    sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
                                                }
                                                else if (w == 5)
                                                {
                                                    sb.Append("<td style='width:5%; ' class='signborder'>APR</td>");
                                                    totalpresent = string.Format(@"select count(distinct attendencedate) from tblstudentattendencedetails where attendencemonth='April'  and day_status=1 -- and present in ('p','u','a')
and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}'", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]));
                                                    attendance = operation.ExecuteScalar4Command(totalpresent);
                                                    sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                                    string sql1 = string.Format(@"select count(present) from tblstudentattendencedetails where attendencemonth='April' and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));
                                                    days = operation.ExecuteScalar4Command(sql1);
                                                    totaldays = totaldays + (Convert.ToInt32(days));
                                                    sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
                                                }
                                                //else if (w == 6)
                                                else if (w == 9)
                                                {
                                                    totalpresent = string.Format(@"select count(present) Attendance from tblstudentattendencedetails where dracadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));
                                                    attendance = operation.ExecuteScalar4Command(totalpresent);
                                                    sb.Append("<td style='width:5%;' class='signborder'>TOTAL</td>");
                                                    sb.Append("<td class='lefttopborder'>" + Convert.ToString(attendance) + "</td>");
                                                    sb.Append("<td style='width:5%;' class='lefttopborder'>" + Convert.ToString(totaldays) + "</td>");
                                                }
                                                else if (w == 7)
                                                {
                                                    // sb.Append("<td colspan='3' class='lefttopborder' style='text-align:right; width:20%'>Height in feet and inches:  " + Convert.ToString(dtnew.Rows[0]["height"]).ToUpper() + "</td>");
                                                    //=-= sb.Append("<td colspan='3' class='lefttopborder' style='text-align:right; width:20%'></td>");
                                                    sb.Append("<td style='width:6%;' class='signborder'>&nbsp;</td>");
                                                    sb.Append("<td style='width:10%;' class='signborder'>&nbsp;</td>");
                                                    sb.Append("<td  style='width:8%;'class='signborder'>&nbsp;</td>");
                                                }
                                                else if (w == 8)
                                                {
                                                    //sb.Append("<td colspan='3' class='lefttopborder' style='text-align:right;'>Weight in kg : " + Convert.ToString(dtnew.Rows[0]["weight"]).ToUpper() + "</td>");
                                                    //=-=- sb.Append("<td colspan='3' class='lefttopborder' style='text-align:right;'></td>");
                                                    sb.Append("<td style='width:6%;' class='signborder'>&nbsp;</td>");
                                                    sb.Append("<td style='width:10%;' class='signborder'>&nbsp;</td>");
                                                    sb.Append("<td  style='width:8%;'class='signborder'>&nbsp;</td>");
                                                }
                                                else if (w == 9)
                                                {
                                                    sb.Append("<td class='signborder' colspan='3'>&nbsp;</td>");
                                                }
                                                else
                                                {
                                                    sb.Append("<td class='signborder'>&nbsp;</td>");
                                                    sb.Append("<td class='signborder'>&nbsp;</td>");
                                                    sb.Append("<td style='width:5%;' class='signborder'>-</td>");
                                                }
                                            }
                                            #endregion
                                            break;
                                    }//switch
                                }//for i
                                sb.Append("</tr>");
                            }//for z
                        }//dvsubjecf
                        else
                        {
                            sb.Append("<tr>");
                            if (w < dtsubject.Rows.Count)
                            {
                                sb.Append("<td style='text-align:left' class='startborder'>&nbsp;&nbsp;" + Convert.ToString(dtsubject.Rows[w][1]) + "</td>");
                            }
                            else
                            {
                                sb.Append("<td style='text-align:left' class='startborder'>&nbsp;&nbsp;</td>");
                            }
                            
                            
                            sb.Append("<td colspan='3' class='signborder'></td>");
                            sb.Append("<td colspan='3' class='signborder'></td>");
                            //sb.Append("<td class='signborder'>-</td>"); sb.Append("<td class='signborder'>-</td>");
                            //sb.Append("<td class='signborder'>-</td>"); sb.Append("<td class='signborder'>-</td>");
                            if (w == 0)
                            {
                                sb.Append("<td class='signborder'><b style='    text-decoration: underline;'>SPECIAL PROGRESS</b></td>");

                            }
                            else if (w == 4)
                            {
                                sb.Append("<td class='signborder'> <b style='    text-decoration: underline;'>INTEREST/HOBBIES </b></td>");
                            }
                            else if (w == 5)
                            {

                                if (DTRemakrs.Rows.Count > 0)
                                {
                                    sb.Append("<td class='leftborder'>" + Convert.ToString(DTRemakrs.Rows[0]["interesthobbies"]) + "</td>");
                                }
                                else
                                {
                                    sb.Append("<td class='leftborder' >&emsp;</td>");
                                }
                            }
                            else if (w == 8)
                            {
                                sb.Append("<td class='signborder'><b style='    text-decoration: underline;'>IMPROVEMENT NEEDED</b></td>");
                            }
                            else if (w == 9)
                            {

                                if (DTRemakrs.Rows.Count > 0)
                                {
                                    sb.Append("<td class='leftborder'>" + Convert.ToString(DTRemakrs.Rows[0]["improvement"]) + "</td>");
                                }
                                else
                                {
                                    sb.Append("<td class='leftborder' >&emsp;</td>");
                                }
                            }
                            else
                                sb.Append("<td class='signborder'>&nbsp;</td>");
                            string totalpresent = "";
                            string attendance = "";
                            if (semester == "4" || semester == "3")
                            {
                                if (w == 0)
                                {
                                    sb.Append("<td style='width:5%; ' class='signborder'>JUN</td>");
                                    totalpresent = string.Format(@"select count(distinct attendencedate) from tblstudentattendencedetails where attendencemonth='June'  and day_status=1 -- and present in ('p','u','a')
and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}'", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]));
                                    attendance = operation.ExecuteScalar4Command(totalpresent);
                                    sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                    string sql1 = string.Format(@"select count(present) from tblstudentattendencedetails where attendencemonth='June' and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));
                                    days = operation.ExecuteScalar4Command(sql1);
                                    totaldays = totaldays + (Convert.ToInt32(days == "" ? "0" : days));
                                    sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
                                }
                                else if (w == 1)
                                {
                                    sb.Append("<td class='signborder'>JUL</td>");
                                    totalpresent = string.Format(@"select count(distinct attendencedate) from tblstudentattendencedetails where attendencemonth='July'  and day_status=1 -- and present in ('p','u','a')
and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}'", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]));
                                    attendance = operation.ExecuteScalar4Command(totalpresent);
                                    sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                    string sql1 = string.Format(@"select count(present) from tblstudentattendencedetails where attendencemonth='July' and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));
                                    days = operation.ExecuteScalar4Command(sql1);
                                    totaldays = totaldays + (Convert.ToInt32(days == "" ? "0" : days));
                                    sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
                                }
                                else if (w == 2)
                                {
                                    sb.Append("<td class='signborder'>AUG</td>");
                                    totalpresent = string.Format(@"select count(distinct attendencedate) from tblstudentattendencedetails where attendencemonth='August'  and day_status=1 -- and present in ('p','u','a')
and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}'", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]));
                                    attendance = operation.ExecuteScalar4Command(totalpresent);
                                    sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                    string sql1 = string.Format(@"select count(present) from tblstudentattendencedetails where attendencemonth='August' and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));
                                    days = operation.ExecuteScalar4Command(sql1);
                                    totaldays = totaldays + (Convert.ToInt32(days == "" ? "0" : days));
                                    sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
                                }
                                else if (w == 3)
                                {
                                    sb.Append("<td class='signborder'>SEP</td>");
                                    totalpresent = string.Format(@"select count(distinct attendencedate) from tblstudentattendencedetails where attendencemonth='September'  and day_status=1 -- and present in ('p','u','a')
and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}' and studentcode={4}", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]), dt.Rows[0]["Student_Code"]);
                                    attendance = operation.ExecuteScalar4Command(totalpresent);
                                    sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                    string sql1 = string.Format(@"select count(present) from tblstudentattendencedetails where attendencemonth='September' and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));
                                    days = operation.ExecuteScalar4Command(sql1);
                                    totaldays = totaldays + (Convert.ToInt32(days == "" ? "0" : days));
                                    sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
                                }
                                else if (w == 4)
                                {
                                    sb.Append("<td class='signborder'>OCT</td>");
                                    totalpresent = string.Format(@"select count(distinct attendencedate) from tblstudentattendencedetails where attendencemonth='October'  and day_status=1 -- and present in ('p','u','a')
and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}' and studentcode={4}", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]), dt.Rows[0]["Student_Code"]);
                                    attendance = operation.ExecuteScalar4Command(totalpresent);
                                    sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                    string sql1 = string.Format(@"select count(present) from tblstudentattendencedetails where attendencemonth='October' and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));
                                    days = operation.ExecuteScalar4Command(sql1);
                                    totaldays = totaldays + (Convert.ToInt32(days == "" ? "0" : days));
                                    sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
                                }
                                else if (w == 5)
                                {
                                    if (semester == "4")
                                    {
                                        sb.Append("<td style='width:5%; ' class='signborder'>NOV</td>");
                                        totalpresent = string.Format(@"select count(distinct attendencedate) from tblstudentattendencedetails where day_status=1 and attendencemonth='November' 
and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}'", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]));
                                        attendance = operation.ExecuteScalar4Command(totalpresent);
                                        TotalAttendence = TotalAttendence + (Convert.ToInt32(attendance));
                                        sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                        string sql1 = string.Format(@"select count(present) from tblstudentattendencedetails where day_status=1 and  attendencemonth='November' and acadmic_year={0} and studentcode={1} and Present !='A' ", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));
                                        days = operation.ExecuteScalar4Command(sql1);
                                        totaldays = totaldays + (Convert.ToInt32(days));
                                        sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
                                    }
                                    else
                                    {
                                        sb.Append("<td style='width:5%; ' class='signborder'></td>");
                                        sb.Append("<td style='width:5%;' class='signborder'></td>");
                                        sb.Append("<td style='width:5%;' class='signborder'></td>");
                                    }
                                }
                                else if (w == 6)
                                {
                                    if (semester == "4")
                                    {
                                        sb.Append("<td style='width:5%; ' class='signborder'>DEC</td>");
                                        totalpresent = string.Format(@"select count(distinct attendencedate) from tblstudentattendencedetails where day_status=1 and attendencemonth='December' 
and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}'", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]));
                                        attendance = operation.ExecuteScalar4Command(totalpresent);
                                        TotalAttendence = TotalAttendence + (Convert.ToInt32(attendance));
                                        sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                        string sql1 = string.Format(@"select count(present) from tblstudentattendencedetails where day_status=1 and  attendencemonth='December' and acadmic_year={0} and studentcode={1} and Present !='A' ", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));
                                        days = operation.ExecuteScalar4Command(sql1);
                                        totaldays = totaldays + (Convert.ToInt32(days));
                                        sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
                                    }
                                    else
                                    {
                                        sb.Append("<td style='width:5%; ' class='signborder'></td>");
                                        sb.Append("<td style='width:5%;' class='signborder'></td>");
                                        sb.Append("<td style='width:5%;' class='signborder'></td>");
                                    }
                                }
                                else if (w == 7)
                                {
                                    if (semester == "4")
                                    {
                                        sb.Append("<td style='width:5%; ' class='signborder'>JAN</td>");
                                        totalpresent = string.Format(@"select count(distinct attendencedate) from tblstudentattendencedetails where day_status=1 and attendencemonth='January' 
and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}'", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]));
                                        attendance = operation.ExecuteScalar4Command(totalpresent);
                                        TotalAttendence = TotalAttendence + (Convert.ToInt32(attendance));
                                        sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                        string sql1 = string.Format(@"select count(present) from tblstudentattendencedetails where day_status=1 and  attendencemonth='January' and acadmic_year={0} and studentcode={1} and Present !='A' ", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));
                                        days = operation.ExecuteScalar4Command(sql1);
                                        totaldays = totaldays + (Convert.ToInt32(days));
                                        sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
                                    }
                                    else
                                    {
                                        sb.Append("<td style='width:5%; ' class='signborder'></td>");
                                        sb.Append("<td style='width:5%;' class='signborder'></td>");
                                        sb.Append("<td style='width:5%;' class='signborder'></td>");
                                    }
                                }
                                else if (w == 8)
                                {
                                    if (semester == "4")
                                    {
                                        sb.Append("<td style='width:5%; ' class='signborder'>FEB</td>");
                                        totalpresent = string.Format(@"select count(distinct attendencedate) from tblstudentattendencedetails where day_status=1 and attendencemonth='February' 
and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}'", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]));
                                        attendance = operation.ExecuteScalar4Command(totalpresent);
                                        TotalAttendence = TotalAttendence + (Convert.ToInt32(attendance));
                                        sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                        string sql1 = string.Format(@"select count(present) from tblstudentattendencedetails where day_status=1 and  attendencemonth='February' and acadmic_year={0} and studentcode={1} and Present !='A' ", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));
                                        days = operation.ExecuteScalar4Command(sql1);
                                        totaldays = totaldays + (Convert.ToInt32(days));
                                        sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
                                    }
                                    else
                                    {
                                        sb.Append("<td style='width:5%; ' class='signborder'></td>");
                                        sb.Append("<td style='width:5%;' class='signborder'></td>");
                                        sb.Append("<td style='width:5%;' class='signborder'></td>");
                                    }
                                }

                            //else if (w == 6)

                                else if (w == 12)
                                {
                                    if (semester == "3")
                                    {
                                        totalpresent = string.Format(@"select count(present) Attendance from tblstudentattendencedetails where acadmic_year={0} and studentcode={1}
and attendencemonth in ('June', 'July','August') and day_status=1 ", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));
                                        attendance = operation.ExecuteScalar4Command(totalpresent);
                                        sb.Append("<td class='signborder'><b>TOTAL</b></td>");
                                        sb.Append("<td class='signborder'>" + Convert.ToString(attendance) + "</td>");
                                        sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(totaldays) + "</td>");
                                    }
                                    if (semester == "4")
                                    {
                                        totalpresent = string.Format(@"select count(present) Attendance from tblstudentattendencedetails where acadmic_year={0} and studentcode={1}
and attendencemonth in ('June', 'July','August','September', 'October','November','December', 'January','February') and day_status=1 ", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));
                                        attendance = operation.ExecuteScalar4Command(totalpresent);
                                        sb.Append("<td class='signborder'><b>TOTAL</b></td>");
                                        sb.Append("<td class='signborder'>" + Convert.ToString(attendance) + "</td>");
                                        sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(totaldays) + "</td>");
                                    }
                                }
                                //else if (w == 7)
                                //{
                                //    // sb.Append("<td colspan='3' class='lefttopborder' style='text-align:right; width:20%'>Height in feet and inches:  " + Convert.ToString(dtnew.Rows[0]["height"]).ToUpper() + "</td>");
                                //    sb.Append("<td colspan='3' class='lefttopborder' style='text-align:right; width:20%'></td>");
                                //}
                                //else if (w == 8)
                                //{
                                //    // sb.Append("<td colspan='3' class='lefttopborder' style='text-align:right;'>Weight in kg : " + Convert.ToString(dtnew.Rows[0]["weight"]).ToUpper() + "</td>");
                                //    sb.Append("<td colspan='3' class='lefttopborder' style='text-align:right;'></td>");
                                //}
                                //else if (w == 9)
                                //{
                                //    sb.Append("<td class='signborder' colspan='3'>&nbsp;</td>");
                                //}
                                else
                                {
                                    sb.Append("<td class='signborder'>&nbsp;</td>");
                                    sb.Append("<td class='signborder'>&nbsp;</td>");
                                    sb.Append("<td style='width:5%;' class='signborder'>&nbsp;</td>");
                                }
                            }
                            else if (semester == "3" || semester == "4")
                            {

                                if (w == 0)
                                {
                                    sb.Append("<td style='width:5%;' class='signborder'>NOV</td>");
                                    totalpresent = string.Format(@"select count(distinct attendencedate) from tblstudentattendencedetails where attendencemonth='November'  and day_status=1 -- and present in ('p','u','a')
and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}' and studentcode={4}", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]), dt.Rows[0]["Student_Code"]);
                                    attendance = operation.ExecuteScalar4Command(totalpresent);
                                    sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                    string sql1 = string.Format(@"select count(present) from tblstudentattendencedetails where attendencemonth='November' and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));
                                    days = operation.ExecuteScalar4Command(sql1);
                                    totaldays = totaldays + (Convert.ToInt32(days == "" ? "0" : days));
                                    sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
                                }
                                else if (w == 1)
                                {
                                    sb.Append("<td style='width:5%;' class='signborder'>DEC</td>");
                                    totalpresent = string.Format(@"select count(distinct attendencedate) from tblstudentattendencedetails where attendencemonth='December'  and day_status=1 -- and present in ('p','u','a')
and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}' and studentcode={4}", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]), dt.Rows[0]["Student_Code"]);
                                    attendance = operation.ExecuteScalar4Command(totalpresent);
                                    sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                    string sql1 = string.Format(@"select count(present) from tblstudentattendencedetails where attendencemonth='December' and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));
                                    days = operation.ExecuteScalar4Command(sql1);
                                    totaldays = totaldays + (Convert.ToInt32(days));
                                    sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
                                }
                                else if (w == 2)
                                {
                                    sb.Append("<td style='width:5%;' class='signborder'>JAN</td>");
                                    totalpresent = string.Format(@"select count(distinct attendencedate) from tblstudentattendencedetails where attendencemonth='January'  and day_status=1 -- and present in ('p','u','a')
and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}' and studentcode={4}", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]), dt.Rows[0]["Student_Code"]);
                                    attendance = operation.ExecuteScalar4Command(totalpresent);
                                    sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                    string sql1 = string.Format(@"select count(present) from tblstudentattendencedetails where attendencemonth='January' and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));
                                    days = operation.ExecuteScalar4Command(sql1);
                                    totaldays = totaldays + (Convert.ToInt32(days));
                                    sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
                                }
                                else if (w == 3)
                                {
                                    sb.Append("<td style='width:5%;' class='signborder'>FEB</td>");
                                    totalpresent = string.Format(@"select count(distinct attendencedate) from tblstudentattendencedetails where attendencemonth='February'  and day_status=1 -- and present in ('p','u','a')
and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}' and studentcode={4}", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]), dt.Rows[0]["Student_Code"]);
                                    attendance = operation.ExecuteScalar4Command(totalpresent);
                                    sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                    string sql1 = string.Format(@"select count(present) from tblstudentattendencedetails where attendencemonth='February' and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));
                                    days = operation.ExecuteScalar4Command(sql1);
                                    totaldays = totaldays + (Convert.ToInt32(days));
                                    sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
                                }
                                else if (w == 4)
                                {
                                    sb.Append("<td style='width:5%; ' class='signborder'>MAR</td>");
                                    totalpresent = string.Format(@"select count(distinct attendencedate) from tblstudentattendencedetails where attendencemonth='March'  and day_status=1 -- and present in ('p','u','a')
and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}' and studentcode={4}", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]), dt.Rows[0]["Student_Code"]);
                                    attendance = operation.ExecuteScalar4Command(totalpresent);
                                    sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                    string sql1 = string.Format(@"select count(present) from tblstudentattendencedetails where attendencemonth='March' and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));
                                    days = operation.ExecuteScalar4Command(sql1);
                                    totaldays = totaldays + (Convert.ToInt32(days));
                                    sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
                                }
                                else if (w == 5)
                                {
                                    sb.Append("<td style='width:5%;' class='signborder'>APR</td>");
                                    totalpresent = string.Format(@"select count(distinct attendencedate) from tblstudentattendencedetails where attendencemonth='April'  and day_status=1 -- and present in ('p','u','a')
and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}' and studentcode={4}", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]), dt.Rows[0]["Student_Code"]);
                                    attendance = operation.ExecuteScalar4Command(totalpresent);
                                    sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                    string sql1 = string.Format(@"select count(present) from tblstudentattendencedetails where attendencemonth='April' and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));
                                    days = operation.ExecuteScalar4Command(sql1);
                                    totaldays = totaldays + (Convert.ToInt32(days));
                                    sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
                                }
                                // else if (w == 6)
                                else if (w == 9)
                                {
                                    totalpresent = string.Format(@"select count(present) Attendance from tblstudentattendencedetails where acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));
                                    attendance = operation.ExecuteScalar4Command(totalpresent);
                                    sb.Append("<td class='signborder'><b>TOTAL</b></td>");
                                    sb.Append("<td class='signborder'>" + Convert.ToString(attendance) + "</td>");
                                    sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(totaldays) + "</td>");
                                }
                                else if (w == 7)
                                {
                                    // sb.Append("<td colspan='3' class='lefttopborder' style='text-align:right; width:20%'>Height in feet and inches:  " + Convert.ToString(dtnew.Rows[0]["height"]).ToUpper() + "</td>");
                                    //sb.Append("<td colspan='3' class='lefttopborder' style='text-align:right; width:20%'></td>");
                                    sb.Append("<td style='width:6%;' class='signborder'>&nbsp;</td>");
                                    sb.Append("<td style='width:10%;' class='signborder'>&nbsp;</td>");
                                    sb.Append("<td  style='width:8%;'class='signborder'>&nbsp;</td>");
                                }
                                else if (w == 8)
                                {
                                    //sb.Append("<td colspan='3' class='lefttopborder' style='text-align:right;'>Weight in kg : " + Convert.ToString(dtnew.Rows[0]["weight"]).ToUpper() + "</td>");
                                    //sb.Append("<td colspan='3' class='lefttopborder' style='text-align:right;'></td>");
                                    sb.Append("<td style='width:6%;' class='signborder'>&nbsp;</td>");
                                    sb.Append("<td style='width:10%;' class='signborder'>&nbsp;</td>");
                                    sb.Append("<td  style='width:8%;'class='signborder'>&nbsp;</td>");
                                }
                                else if (w == 9)
                                {
                                    sb.Append("<td class='signborder' colspan='3'>&nbsp;</td>");
                                }
                                else
                                {
                                    sb.Append("<td class='signborder'>&nbsp;</td>");
                                    sb.Append("<td class='signborder'>&nbsp;</td>");
                                    sb.Append("<td style='width:5%;' class='signborder'>&nbsp;</td>");
                                }
                            }
                            sb.Append("</tr>");
                        }
                    }
                }
                else
                {

                    //for (var w = 0; w < dtsubject.Rows.Count; w++)
                    for (var w = 0; w < 13; w++)
                    {
                        DataTable dtsubwisemew = new DataTable();
                        if (dtsubject.Rows.Count > w)
                        {
                            DataView dvsubjectwise = new DataView(dtnew, "subjectcode='" + Convert.ToString(dtsubject.Rows[w][0]) + "'", "", DataViewRowState.CurrentRows);

                             dtsubwisemew = dvsubjectwise.ToTable();
                        }
                        if (dtsubwisemew != null && dtsubwisemew.Rows.Count > 0)
                        {
                            for (var z = 0; z < dtsubwisemew.Rows.Count; z++)
                            {
                                sb.Append("<tr>");
                              
                                decimal femarks = 0, semarks = 0, femaxmarks = 0, semaxmarks = 0, fesetotalmarks = 0, fesetotalmaxmarks = 0;

                                femarks = (Convert.ToDecimal(Convert.ToDecimal(dtsubwisemew.Rows[z]["DDO"].ToString() == "-" ? "0" : dtsubwisemew.Rows[z]["DDO"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["DDO"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["DDO"].ToString().ToUpper() == "NA" ? "0" : dtsubwisemew.Rows[z]["DDO"].ToString().ToUpper() == "NAA" ? "0" : dtsubwisemew.Rows[z]["DDO"]) +
                                Convert.ToDecimal(dtsubwisemew.Rows[z]["OW"].ToString() == "-" ? "0" : dtsubwisemew.Rows[z]["OW"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["OW"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["OW"].ToString().ToUpper() == "NA" ? "0" : dtsubwisemew.Rows[z]["OW"].ToString().ToUpper() == "NAA" ? "0" : dtsubwisemew.Rows[z]["OW"]) +
                                Convert.ToDecimal(dtsubwisemew.Rows[z]["PE"].ToString() == "-" ? "0" : dtsubwisemew.Rows[z]["PE"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["PE"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["PE"].ToString().ToUpper() == "NA" ? "0" : dtsubwisemew.Rows[z]["PE"].ToString().ToUpper() == "NAA" ? "0" : dtsubwisemew.Rows[z]["PE"]) +
                                Convert.ToDecimal(dtsubwisemew.Rows[z]["AC"].ToString() == "-" ? "0" : dtsubwisemew.Rows[z]["AC"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["AC"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["AC"].ToString().ToUpper() == "NA" ? "0" : dtsubwisemew.Rows[z]["AC"].ToString().ToUpper() == "NAA" ? "0" : dtsubwisemew.Rows[z]["AC"]) +
                                Convert.ToDecimal(dtsubwisemew.Rows[z]["PRO"].ToString() == "-" ? "0" : dtsubwisemew.Rows[z]["PRO"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["PRO"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["PRO"].ToString().ToUpper() == "NA" ? "0" : dtsubwisemew.Rows[z]["PRO"].ToString().ToUpper() == "NAA" ? "0" : dtsubwisemew.Rows[z]["PRO"]) +
                                Convert.ToDecimal(dtsubwisemew.Rows[z]["TOB"].ToString() == "-" ? "0" : dtsubwisemew.Rows[z]["TOB"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["TOB"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["TOB"].ToString().ToUpper() == "NA" ? "0" : dtsubwisemew.Rows[z]["TOB"].ToString().ToUpper() == "NAA" ? "0" : dtsubwisemew.Rows[z]["TOB"]) +
                                Convert.ToDecimal(dtsubwisemew.Rows[z]["HCW"].ToString() == "-" ? "0" : dtsubwisemew.Rows[z]["HCW"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["HCW"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["HCW"].ToString().ToUpper() == "NA" ? "0" : dtsubwisemew.Rows[z]["HCW"].ToString().ToUpper() == "NAA" ? "0" : dtsubwisemew.Rows[z]["HCW"]) +
                                Convert.ToDecimal(dtsubwisemew.Rows[z]["OTH"].ToString() == "-" ? "0" : dtsubwisemew.Rows[z]["OTH"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["OTH"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["OTH"].ToString().ToUpper() == "NA" ? "0" : dtsubwisemew.Rows[z]["OTH"].ToString().ToUpper() == "NAA" ? "0" : dtsubwisemew.Rows[z]["OTH"])
                                ));
                                semarks = (Convert.ToDecimal(Convert.ToDecimal(dtsubwisemew.Rows[z]["THE"].ToString() == "-" ? "0" : dtsubwisemew.Rows[z]["THE"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["THE"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["THE"].ToString().ToUpper() == "NA" ? "0" : dtsubwisemew.Rows[z]["THE"].ToString().ToUpper() == "NAA" ? "0" : dtsubwisemew.Rows[z]["THE"]) +
                                Convert.ToDecimal(dtsubwisemew.Rows[z]["OP"].ToString() == "-" ? "0" : dtsubwisemew.Rows[z]["OP"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["OP"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["OP"].ToString().ToUpper() == "NA" ? "0" : dtsubwisemew.Rows[z]["OP"].ToString().ToUpper() == "NAA" ? "0" : dtsubwisemew.Rows[z]["OP"]) +
                                 Convert.ToDecimal(dtsubwisemew.Rows[z]["oral"].ToString() == "-" ? "0" : dtsubwisemew.Rows[z]["oral"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["oral"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["oral"].ToString().ToUpper() == "NA" ? "0" : dtsubwisemew.Rows[z]["oral"].ToString().ToUpper() == "NAA" ? "0" : dtsubwisemew.Rows[z]["oral"])
                                ));
                                femaxmarks = (Convert.ToDecimal(Convert.ToDecimal(dtsubwisemew.Rows[z]["DDOMaxMarks"].ToString() == "-" ? "0" : dtsubwisemew.Rows[z]["DDOMaxMarks"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["DDOMaxMarks"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["DDOMaxMarks"].ToString().ToUpper() == "NA" ? "0" : dtsubwisemew.Rows[z]["DDOMaxMarks"].ToString().ToUpper() == "NAA" ? "0" : dtsubwisemew.Rows[z]["DDOMaxMarks"]) +
                                Convert.ToDecimal(dtsubwisemew.Rows[z]["OWMaxMarks"].ToString() == "-" ? "0" : dtsubwisemew.Rows[z]["OWMaxMarks"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["OWMaxMarks"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["OWMaxMarks"].ToString().ToUpper() == "NA" ? "0" : dtsubwisemew.Rows[z]["OWMaxMarks"].ToString().ToUpper() == "NAA" ? "0" : dtsubwisemew.Rows[z]["OWMaxMarks"]) +
                                Convert.ToDecimal(dtsubwisemew.Rows[z]["PEMaxMarks"].ToString() == "-" ? "0" : dtsubwisemew.Rows[z]["PEMaxMarks"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["PEMaxMarks"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["PEMaxMarks"].ToString().ToUpper() == "NA" ? "0" : dtsubwisemew.Rows[z]["PEMaxMarks"].ToString().ToUpper() == "NAA" ? "0" : dtsubwisemew.Rows[z]["PEMaxMarks"]) +
                                Convert.ToDecimal(dtsubwisemew.Rows[z]["ACMaxMarks"].ToString() == "-" ? "0" : dtsubwisemew.Rows[z]["ACMaxMarks"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["ACMaxMarks"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["ACMaxMarks"].ToString().ToUpper() == "NA" ? "0" : dtsubwisemew.Rows[z]["ACMaxMarks"].ToString().ToUpper() == "NAA" ? "0" : dtsubwisemew.Rows[z]["ACMaxMarks"]) +
                                Convert.ToDecimal(dtsubwisemew.Rows[z]["PROMaxMarks"].ToString() == "-" ? "0" : dtsubwisemew.Rows[z]["PROMaxMarks"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["PROMaxMarks"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["PROMaxMarks"].ToString().ToUpper() == "NA" ? "0" : dtsubwisemew.Rows[z]["PROMaxMarks"].ToString().ToUpper() == "NAA" ? "0" : dtsubwisemew.Rows[z]["PROMaxMarks"]) +
                                Convert.ToDecimal(dtsubwisemew.Rows[z]["TOBMaxMarks"].ToString() == "-" ? "0" : dtsubwisemew.Rows[z]["TOBMaxMarks"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["TOBMaxMarks"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["TOBMaxMarks"].ToString().ToUpper() == "NA" ? "0" : dtsubwisemew.Rows[z]["TOBMaxMarks"].ToString().ToUpper() == "NAA" ? "0" : dtsubwisemew.Rows[z]["TOBMaxMarks"]) +
                                Convert.ToDecimal(dtsubwisemew.Rows[z]["HCWMaxMarks"].ToString() == "-" ? "0" : dtsubwisemew.Rows[z]["HCWMaxMarks"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["HCWMaxMarks"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["HCWMaxMarks"].ToString().ToUpper() == "NA" ? "0" : dtsubwisemew.Rows[z]["HCWMaxMarks"].ToString().ToUpper() == "NAA" ? "0" : dtsubwisemew.Rows[z]["HCWMaxMarks"]) +
                                Convert.ToDecimal(dtsubwisemew.Rows[z]["OTHMaxMarks"].ToString() == "-" ? "0" : dtsubwisemew.Rows[z]["OTHMaxMarks"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["OTHMaxMarks"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["OTHMaxMarks"].ToString().ToUpper() == "NA" ? "0" : dtsubwisemew.Rows[z]["OTHMaxMarks"].ToString().ToUpper() == "NAA" ? "0" : dtsubwisemew.Rows[z]["OTHMaxMarks"])
                                ));
                                semaxmarks = (Convert.ToDecimal(Convert.ToDecimal(dtsubwisemew.Rows[z]["THEMaxMarks"].ToString() == "-" ? "0" : dtsubwisemew.Rows[z]["THEMaxMarks"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["THEMaxMarks"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["THEMaxMarks"].ToString().ToUpper() == "NA" ? "0" : dtsubwisemew.Rows[z]["THEMaxMarks"].ToString().ToUpper() == "NAA" ? "0" : dtsubwisemew.Rows[z]["THEMaxMarks"]) +
                                Convert.ToDecimal(dtsubwisemew.Rows[z]["OPMaxMarks"].ToString() == "-" ? "0" : dtsubwisemew.Rows[z]["OPMaxMarks"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["OPMaxMarks"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["OPMaxMarks"].ToString().ToUpper() == "NA" ? "0" : dtsubwisemew.Rows[z]["OPMaxMarks"].ToString().ToUpper() == "NAA" ? "0" : dtsubwisemew.Rows[z]["OPMaxMarks"]) +
                                 Convert.ToDecimal(dtsubwisemew.Rows[z]["oralMaxmarks"].ToString() == "-" ? "0" : dtsubwisemew.Rows[z]["oralMaxmarks"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["oralMaxmarks"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["oralMaxmarks"].ToString().ToUpper() == "NA" ? "0" : dtsubwisemew.Rows[z]["oralMaxmarks"].ToString().ToUpper() == "NAA" ? "0" : dtsubwisemew.Rows[z]["oralMaxmarks"])
                                ));
                                fesetotalmarks = femarks + semarks;
                                fesetotalmaxmarks = femaxmarks + semaxmarks;

                                for (i = 1; i < 11; i++)
                                {
                                    switch (i)
                                    {
                                        case 1:
                                            sb.Append("<td style='text-align:left; ' class='startborder'>&nbsp;&nbsp;" + Convert.ToString(dtsubwisemew.Rows[z]["subjecttitle"]) + "</td>");
                                            break;
                                        case 2:
                                            if (femaxmarks == 0)
                                                sb.Append("<td class='signborder'></td>");
                                            else
                                            {
                                                sb.Append("<td class='signborder'>" + Convert.ToString(femaxmarks) + "</td>");
                                                totalsub += femaxmarks;
                                            }
                                            break;
                                        case 3:
                                            if (femaxmarks == 0)
                                                sb.Append("<td class='signborder'></td>");
                                            else
                                            {
                                                string fegrade = Getgradeandpoints(femarks, femaxmarks, 0);
                                                sb.Append("<td class='signborder'>" + Convert.ToString(fegrade) + "</td>");
                                                totalstudentmarks += femarks;
                                            }
                                            break;
                                        case 4:
                                            if (semaxmarks == 0)
                                                sb.Append("<td class='signborder'></td>");
                                            else
                                            {
                                                sb.Append("<td class='signborder'>" + Convert.ToString(semaxmarks) + "</td>");
                                                totalsummative += semaxmarks;
                                            }
                                            break;
                                        case 5:
                                            if (semaxmarks == 0)
                                                sb.Append("<td class='signborder'></td>");
                                            else
                                            {
                                                string segrade = Getgradeandpoints(semarks, semaxmarks, 0);
                                                sb.Append("<td class='signborder'>" + Convert.ToString(segrade) + "</td>");
                                                totalstudentmarkssummative += semarks;

                                            }
                                            break;
                                        case 6:
                                            {
                                                sb.Append("<td class='signborder'>" + Convert.ToString(fesetotalmaxmarks) + "</td>");
                                                totalgrandsubmarks += fesetotalmaxmarks;
                                            }
                                            break;
                                        case 7:
                                            {
                                                string fesetotalgrade = Getgradeandpoints(fesetotalmarks, fesetotalmaxmarks, 0);
                                                sb.Append("<td class='signborder'>" + Convert.ToString(fesetotalgrade) + "</td>");
                                                totalgrandstudentmarks += fesetotalmarks;
                                            }
                                            break;
                                        case 8:
                                            if (w == 0)
                                                sb.Append("<td class='signborder'><b style='    text-decoration: underline;'>SPECIAL PROGRESS</b></td>");
                                            else if (w == 4)
                                                sb.Append("<td class='signborder'> <b style='    text-decoration: underline;'>INTEREST/HOBBIES </b></td>");
                                            else if (w == 8)
                                                sb.Append("<td class='signborder'><b style='    text-decoration: underline;'>IMPROVEMENT NEEDED</b></td>");
                                            else if (w == 1)
                                            {
                                                if (DTRemakrs.Rows.Count > 0)
                                                {
                                                    sb.Append("<td class='leftborder' >" + Convert.ToString(DTRemakrs.Rows[0]["specialprogress"]) + "</td>");
                                                }
                                                else
                                                {
                                                    sb.Append("<td class='leftborder' >&emsp;</td>");
                                                }
                                            }
                                            else if (w == 5)
                                            {
                                                if (DTRemakrs.Rows.Count > 0)
                                                {
                                                    sb.Append("<td class='leftborder'>" + Convert.ToString(DTRemakrs.Rows[0]["interesthobbies"]) + "</td>");
                                                }
                                                else
                                                {
                                                    sb.Append("<td class='leftborder' >&emsp;</td>");
                                                }
                                            }
                                            else if (w == 9)
                                            {
                                                if (DTRemakrs.Rows.Count > 0)
                                                {
                                                    sb.Append("<td class='leftborder'>" + Convert.ToString(DTRemakrs.Rows[0]["improvement"]) + "</td>");
                                                }
                                                else
                                                {
                                                    sb.Append("<td class='leftborder' >&emsp;</td>");
                                                }
                                            }
                                            else
                                            {
                                                sb.Append("<td class='leftborder'>&nbsp;</td>");
                                            }
                                            break;
                                        case 9:
                                            string totalpresent = "";
                                            string attendance = "";
                                            #region
                                            if (semester == "1" || semester == "3")
                                            {
                                                if (w == 0)
                                                {
                                                    sb.Append("<td style='width:5%; ' class='signborder'>JUN</td>");
                                                    string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetailsMonthly where acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
                                                    if (attendance_type != "10")
                                                    {
                                                       // totalpresent = string.Format(@"select count(present) from tblstudentattendencedetails where day_status=1 and attendencemonth='June' and acadmic_year={0} and studentcode={1} and Present='P'", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));
                                                        totalpresent = string.Format(@"select Present from tblstudentattendencedetailsMonthly where acadmic_year={0}  and AttendenceMonth='6' and StudentCode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);

                                                    }
                                                    else
                                                    {
                                                        totalpresent = string.Format(@"select present from tblstudentattendencedetails where  attendencemonth=6 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                                        //totalpresent = string.Format(@"select Present from tblstudentattendencedetailsMonthly where acadmic_year={0}  and AttendenceMonth='6' and StudentCode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                                    }
                                                    attendance = operation.ExecuteScalar4Command(totalpresent);
                                                    if (attendance == "" || attendance == null)
                                                    {
                                                        attendance = "0";
                                                    }


                                                    string sql1 = "";
                                                    if (attendance_type != "10")
                                                    {
                                                       // sql1 = string.Format(@"select count(distinct attendencedate) from tblstudentattendencedetails where attendencemonth='June' and day_status=1
//and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}'", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]));
                                                        sql1 = string.Format(@"select jun from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                                    }
                                                    else
                                                    {
                                                        sql1 = string.Format(@"select jun from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                                    }
                                                    days = operation.ExecuteScalar4Command(sql1);
                                                    if (days == "" || days == null)
                                                    {
                                                        days = "0";
                                                    }
                                                    totaldays = totaldays + (Convert.ToInt32(days));
                                                    sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
                                                    if (attendance.ToString().Length == 1)
                                                    {
                                                        sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                                    }
                                                    else
                                                    {
                                                        sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                                    }
                                                }
                                                else if (w == 1)
                                                {
                                                    sb.Append("<td class='signborder'>JUL</td>");
                                                    string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails where acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
                                                    if (attendance_type != "10")
                                                    {
                                                        //totalpresent = string.Format(@"select count(present) from tblstudentattendencedetails where day_status=1 and attendencemonth='July' and acadmic_year={0} and studentcode={1} and Present='P'", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));
                                                        totalpresent = string.Format(@"select Present from tblstudentattendencedetailsMonthly where acadmic_year={0}  and AttendenceMonth='7' and StudentCode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                                    }
                                                    else
                                                    {
                                                        totalpresent = string.Format(@"select present from tblstudentattendencedetails where  attendencemonth=7 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                                        //totalpresent = string.Format(@"select Present from tblstudentattendencedetailsMonthly where acadmic_year={0}  and AttendenceMonth='7' and StudentCode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                                    }
                                                    attendance = operation.ExecuteScalar4Command(totalpresent);
                                                    if (attendance == "" || attendance == null)
                                                    {
                                                        attendance = "0";
                                                    }

                                                    string sql1 = "";
                                                    if (attendance_type != "10")
                                                    {
//                                                        sql1 = string.Format(@"select count(distinct attendencedate) from tblstudentattendencedetails where attendencemonth='July' and day_status=1
//and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}'", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]));
                                                        sql1 = string.Format(@"select july from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                                    }
                                                    else
                                                    {
                                                        sql1 = string.Format(@"select July from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                                    }
                                                    days = operation.ExecuteScalar4Command(sql1);
                                                    if (days == "" || days == null)
                                                    {
                                                        days = "0";
                                                    }
                                                    totaldays = totaldays + (Convert.ToInt32(days));
                                                    sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
                                                    if (attendance.ToString().Length == 1) {
                                                        sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                                    }
                                                    else
                                                    {
                                                        sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                                    }
                                                }
                                                else if (w == 2)
                                                {
                                                    sb.Append("<td class='signborder'>AUG</td>");
                                                    string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails where acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
                                                    string sql1 = "";
                                                    if (attendance_type != "10")
                                                    {
                                                      //  totalpresent = string.Format(@"select count(present) from tblstudentattendencedetails where day_status=1 and attendencemonth='August' and acadmic_year={0} and studentcode={1} and Present='P'", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));
                                                        totalpresent = string.Format(@"select Present from tblstudentattendencedetailsMonthly where acadmic_year={0}  and AttendenceMonth='8' and StudentCode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);

                                                    }
                                                    else
                                                    {
                                                        totalpresent = string.Format(@"select present from tblstudentattendencedetails where  attendencemonth=8 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                                       // totalpresent = string.Format(@"select Present from tblstudentattendencedetailsMonthly where acadmic_year={0}  and AttendenceMonth='8' and StudentCode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                                    }

                                                    attendance = operation.ExecuteScalar4Command(totalpresent);
                                                    if (attendance == "" || attendance == null)
                                                    {
                                                        attendance = "0";
                                                    }

                                                    if (attendance_type != "10")
                                                    {
//                                                        sql1 = string.Format(@"select count(distinct attendencedate) from tblstudentattendencedetails where attendencemonth='August' and day_status=1
//and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}'", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]));
                                                        sql1 = string.Format(@"select aug from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                                    }
                                                    else
                                                    {
                                                        sql1 = string.Format(@"select aug from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                                    }
                                                    days = operation.ExecuteScalar4Command(sql1);
                                                    if (days == "" || days == null)
                                                    {
                                                        days = "0";
                                                    }
                                                    totaldays = totaldays + (Convert.ToInt32(days));
                                                    sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
                                                    if (attendance.ToString().Length == 1)
                                                    {
                                                        sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                                    }
                                                    else
                                                    {
                                                        sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                                    }
                                                }
                                                else if (w == 3)
                                                {
                                                    sb.Append("<td class='signborder'>SEP</td>");
                                                    string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails where acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
                                                    if (attendance_type != "10")
                                                    {
                                                       // totalpresent = string.Format(@"select count(present) from tblstudentattendencedetails where day_status=1 and attendencemonth='September' and acadmic_year={0} and studentcode={1} and Present='P'", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));
                                                        totalpresent = string.Format(@"select Present from tblstudentattendencedetailsMonthly where acadmic_year={0}  and AttendenceMonth='9' and StudentCode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                                    }
                                                    else
                                                    {
                                                        totalpresent = string.Format(@"select present from tblstudentattendencedetails where  attendencemonth=9 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                                      //  totalpresent = string.Format(@"select Present from tblstudentattendencedetailsMonthly where acadmic_year={0}  and AttendenceMonth='9' and StudentCode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                                    }
                                                    attendance = operation.ExecuteScalar4Command(totalpresent);
                                                    if (attendance == "" || attendance == null)
                                                    {
                                                        attendance = "0";
                                                    }

                                                    string sql1 = "";
                                                    if (attendance_type != "10")
                                                    {
//                                                        sql1 = string.Format(@"select count(distinct attendencedate) from tblstudentattendencedetails where attendencemonth='September' and day_status=1
//and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}'", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]));
                                                        sql1 = string.Format(@"select sep from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                                    }
                                                    else
                                                    {
                                                        sql1 = string.Format(@"select sep from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                                    }
                                                    days = operation.ExecuteScalar4Command(sql1);
                                                    if (days == "" || days == null)
                                                    {
                                                        days = "0";
                                                    }
                                                    totaldays = totaldays + (Convert.ToInt32(days));
                                                    sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
                                                    if (attendance.ToString().Length == 1)
                                                    {
                                                        sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                                    }
                                                    else
                                                    {
                                                        sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                                    }
                                                }
                                                else if (w == 4)
                                                {
                                                    sb.Append("<td class='signborder'>OCT</td>");
                                                    string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails where acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
                                                    if (attendance_type != "10")
                                                    {
                                                      //  totalpresent = string.Format(@"select count(present) from tblstudentattendencedetails where day_status=1 and attendencemonth='October' and acadmic_year={0} and studentcode={1} and Present='P'", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));
                                                        totalpresent = string.Format(@"select Present from tblstudentattendencedetailsMonthly where acadmic_year={0}  and AttendenceMonth='10' and StudentCode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                                    }
                                                    else
                                                    {
                                                        totalpresent = string.Format(@"select present from tblstudentattendencedetails where  attendencemonth=10 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                                       // totalpresent = string.Format(@"select Present from tblstudentattendencedetailsMonthly where acadmic_year={0}  and AttendenceMonth='10' and StudentCode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                                    }

                                                    attendance = operation.ExecuteScalar4Command(totalpresent);
                                                    if (attendance == "" || attendance == null)
                                                    {
                                                        attendance = "0";
                                                    }

                                                    string sql1 = "";
                                                    if (attendance_type != "10")
                                                    {
//                                                        sql1 = string.Format(@"select count(distinct attendencedate) from tblstudentattendencedetails where attendencemonth='October' and day_status=1
//and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}'", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]));
                                                        sql1 = string.Format(@"select oct from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                                    }
                                                    else
                                                    {
                                                        sql1 = string.Format(@"select oct from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                                    }
                                                    days = operation.ExecuteScalar4Command(sql1);
                                                    if (days == "" || days == null)
                                                    {
                                                        days = "0";
                                                    }
                                                    totaldays = totaldays + (Convert.ToInt32(days));
                                                    sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
                                                    if (attendance.ToString().Length == 1)
                                                    {
                                                        sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                                    }
                                                    else
                                                    {
                                                        sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                                    }
                                                }
//                                                else if (w == 5)
//                                                {
//                                                    sb.Append("<td class='signborder'>NOV</td>");
//                                                    string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails where acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
//                                                    if (attendance_type != "10")
//                                                    {
//                                                        totalpresent = string.Format(@"select count(present) from tblstudentattendencedetails where day_status=1 and attendencemonth='November' and acadmic_year={0} and studentcode={1} and Present='P'", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));

//                                                    }
//                                                    else
//                                                    {
//                                                        totalpresent = string.Format(@"select present from tblstudentattendencedetails where  attendencemonth=11 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
//                                                    }

//                                                    attendance = operation.ExecuteScalar4Command(totalpresent);
//                                                    if (attendance == "")
//                                                    {
//                                                        attendance = "0";
//                                                    }

//                                                    string sql1 = "";
//                                                    if (attendance_type != "10")
//                                                    {
//                                                        sql1 = string.Format(@"select count(distinct attendencedate) from tblstudentattendencedetails where attendencemonth='November' -- and present in ('p','u','a')  
//and day_status=1 and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}'", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]));

//                                                    }
//                                                    else
//                                                    {
//                                                        sql1 = string.Format(@"select oct from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
//                                                    }
//                                                    days = operation.ExecuteScalar4Command(sql1);
//                                                    totaldays = totaldays + (Convert.ToInt32(days));
//                                                    sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
//                                                    if (attendance.ToString().Length == 1)
//                                                    {
//                                                        sb.Append("<td style='width:5%;' class='signborder'>0" + Convert.ToString(attendance.ToUpper()) + "</td>");
//                                                    }
//                                                    else
//                                                    {
//                                                        sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
//                                                    }
//                                                }
                                                //else if (w == 6)
                                                //else if (w == 11)
                                                //{
//                                                    string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails where acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
//                                                    if (attendance_type != "10")
//                                                    {
//                                                        totalpresent = string.Format(@"select count(present) Attendance from tblstudentattendencedetails where day_status=1 and acadmic_year={0} and studentcode={1} and Present='P'", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));
//                                                    }
//                                                    else
//                                                    {
//                                                        totalpresent = string.Format(@"select sum(convert(int,present))present from tblstudentattendencedetails where acadmic_year={0} and 
//studentcode={1} and attendencemonth between 6 and 10 ", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);

//                                                    }
//                                                    attendance = operation.ExecuteScalar4Command(totalpresent);
//                                                    sb.Append("<td class='signborder'><b>TOTAL</b></td>");

//                                                    sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(totaldays) + "</td>");
//                                                    sb.Append("<td class='signborder'>" + Convert.ToString(attendance) + "</td>");
                                                 
                                                //}
                                                else if (w == 7)
                                                {
                                                    //sb.Append("<td colspan='3' class='lefttopborder' style='text-align:right; width:20%'>Height in feet and inches:  " + Convert.ToString(dtnew.Rows[0]["height"]).ToUpper() + "</td>");
                                                    //=-= sb.Append("<td colspan='3' class='lefttopborder' style='text-align:right; width:20%'></td>");
                                                    sb.Append("<td style='width:6%;' class='signborder'></td>");
                                                    sb.Append("<td style='width:10%;' class='signborder'></td>");
                                                    sb.Append("<td  style='width:8%;'class='signborder'></td>");
                                                }
                                                else if (w == 8)
                                                {
                                                    // sb.Append("<td colspan='3' class='lefttopborder' style='text-align:right;'>Weight in kg : " + Convert.ToString(dtnew.Rows[0]["weight"]).ToUpper() + "</td>");
                                                    //=-=-sb.Append("<td colspan='3' class='lefttopborder' style='text-align:right;'></td>");
                                                    sb.Append("<td style='width:6%;' class='signborder'></td>");
                                                    sb.Append("<td style='width:10%;' class='signborder'></td>");
                                                    sb.Append("<td  style='width:8%;'class='signborder'></td>");
                                                }
                                                else if (w == 9)
                                                {
                                                    sb.Append("<td class='signborder' colspan='1'></td>");
                                                    sb.Append("<td class='signborder' colspan='1'></td>");
                                                    sb.Append("<td class='signborder' colspan='1'></td>");
                                                }
                                                else if (w == 10)
                                                {
                                                    sb.Append("<td class='signborder' colspan='1'></td>");
                                                    sb.Append("<td class='signborder' colspan='1'></td>");
                                                    sb.Append("<td class='signborder' colspan='1'></td>");
                                                }
                                                else
                                                {
                                                    sb.Append("<td class='signborder'></td>");
                                                    sb.Append("<td class='signborder'></td>");
                                                    sb.Append("<td  class='signborder'></td>");
                                                }
                                            }
                                            #endregion
                                            #region
                                            else if (semester == "2" || semester == "4")
                                            {
                                                if (w == 0)
                                                {
                                                    sb.Append("<td style='width:5%; ' class='signborder'>JUN</td>");
                                                    string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetailsMonthly where acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
                                                    if (attendance_type != "10")
                                                    {
                                                        // totalpresent = string.Format(@"select count(present) from tblstudentattendencedetails where day_status=1 and attendencemonth='June' and acadmic_year={0} and studentcode={1} and Present='P'", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));
                                                        totalpresent = string.Format(@"select Present from tblstudentattendencedetailsMonthly where acadmic_year={0}  and AttendenceMonth='6' and StudentCode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);

                                                    }
                                                    else
                                                    {
                                                        totalpresent = string.Format(@"select present from tblstudentattendencedetails where  attendencemonth=6 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                                        //totalpresent = string.Format(@"select Present from tblstudentattendencedetailsMonthly where acadmic_year={0}  and AttendenceMonth='6' and StudentCode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                                    }
                                                    attendance = operation.ExecuteScalar4Command(totalpresent);
                                                    if (attendance == "" || attendance == null)
                                                    {
                                                        attendance = "0";
                                                    }


                                                    string sql1 = "";
                                                    if (attendance_type != "10")
                                                    {
                                                        // sql1 = string.Format(@"select count(distinct attendencedate) from tblstudentattendencedetails where attendencemonth='June' and day_status=1
                                                        //and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}'", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]));
                                                        sql1 = string.Format(@"select jun from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                                    }
                                                    else
                                                    {
                                                        sql1 = string.Format(@"select jun from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                                    }
                                                    days = operation.ExecuteScalar4Command(sql1);
                                                    if (days == "" || days == null)
                                                    {
                                                        days = "0";
                                                    }
                                                    totaldays = totaldays + (Convert.ToInt32(days));
                                                    sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
                                                    if (attendance.ToString().Length == 1)
                                                    {
                                                        sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                                    }
                                                    else
                                                    {
                                                        sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                                    }
                                                }
                                                else if (w == 1)
                                                {
                                                    sb.Append("<td style='width:5%;' class='signborder'>JUL</td>");
                                                    string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails where acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
                                                    if (attendance_type != "10")
                                                    {
                                                        totalpresent = string.Format(@"select count(present) from tblstudentattendencedetails where day_status=1 and attendencemonth='July' and acadmic_year={0} and studentcode={1} and Present='P'", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));

                                                    }
                                                    else
                                                    {
                                                        totalpresent = string.Format(@"select present from tblstudentattendencedetails where  attendencemonth=7 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                                    }
                                                    attendance = operation.ExecuteScalar4Command(totalpresent);
                                                    if (attendance == "")
                                                    {
                                                        attendance = "0";
                                                    }


                                                    string sql1 = "";
                                                    if (attendance_type != "10")
                                                    {
                                                        sql1 = string.Format(@"select count(distinct attendencedate) from tblstudentattendencedetails where attendencemonth='July' and day_status=1
and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}'", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]));
                                                    }
                                                    else
                                                    {
                                                        sql1 = string.Format(@"select JUL from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                                    }
                                                    days = operation.ExecuteScalar4Command(sql1);
                                                    totaldays = totaldays + (Convert.ToInt32(days));
                                                    sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
                                                    sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                                }
                                                else if (w == 2)
                                                {
                                                    sb.Append("<td style='width:5%;' class='signborder'>AUG</td>");
                                                    string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails where acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
                                                    if (attendance_type != "10")
                                                    {
                                                        totalpresent = string.Format(@"select count(present) from tblstudentattendencedetails where day_status=1 and attendencemonth='August' and acadmic_year={0} and studentcode={1} and Present='P'", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));


                                                    }
                                                    else
                                                    {
                                                        totalpresent = string.Format(@"select present from tblstudentattendencedetails where  attendencemonth=8 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                                    }
                                                    attendance = operation.ExecuteScalar4Command(totalpresent);
                                                    if (attendance == "")
                                                    {
                                                        attendance = "0";
                                                    }


                                                    string sql1 = "";
                                                    if (attendance_type != "10")
                                                    {
                                                        sql1 = string.Format(@"select count(distinct attendencedate) from tblstudentattendencedetails where attendencemonth='August' and day_status=1
and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}'", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]));

                                                    }
                                                    else
                                                    {
                                                        sql1 = string.Format(@"select AUG from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                                    }
                                                    days = operation.ExecuteScalar4Command(sql1);
                                                    totaldays = totaldays + (Convert.ToInt32(days));
                                                    sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
                                                    sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                                }
                                                else if (w == 3)
                                                {
                                                    sb.Append("<td style='width:5%;' class='signborder'>SEP</td>");
                                                    string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails where acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
                                                    if (attendance_type != "10")
                                                    {
                                                        totalpresent = string.Format(@"select count(present) from tblstudentattendencedetails where day_status=1 and attendencemonth='September' and acadmic_year={0} and studentcode={1} and Present='P'", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));


                                                    }
                                                    else
                                                    {
                                                        totalpresent = string.Format(@"select present from tblstudentattendencedetails where  attendencemonth=9 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                                    }
                                                    attendance = operation.ExecuteScalar4Command(totalpresent);
                                                    if (attendance == "")
                                                    {
                                                        attendance = "0";
                                                    }


                                                    string sql1 = "";
                                                    if (attendance_type != "10")
                                                    {
                                                        sql1 = string.Format(@"select count(distinct attendencedate) from tblstudentattendencedetails where attendencemonth='September' and day_status=1
and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}'", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]));

                                                    }
                                                    else
                                                    {
                                                        sql1 = string.Format(@"select SEP from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                                    }
                                                    days = operation.ExecuteScalar4Command(sql1);
                                                    totaldays = totaldays + (Convert.ToInt32(days));
                                                    sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
                                                    sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                                }
                                                else if (w == 4)
                                                {
                                                    sb.Append("<td style='width:5%; ' class='signborder'>OCT</td>");
                                                    string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails where acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
                                                    if (attendance_type != "10")
                                                    {
                                                        totalpresent = string.Format(@"select count(present) from tblstudentattendencedetails where day_status=1 and attendencemonth='October' and acadmic_year={0} and studentcode={1} and Present='P'", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));

                                                    }
                                                    else
                                                    {
                                                        totalpresent = string.Format(@"select present from tblstudentattendencedetails where  attendencemonth=10 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                                    }
                                                    attendance = operation.ExecuteScalar4Command(totalpresent);
                                                    if (attendance == "")
                                                    {
                                                        attendance = "0";
                                                    }


                                                    string sql1 = "";
                                                    if (attendance_type != "10")
                                                    {
                                                        sql1 = string.Format(@"select count(distinct attendencedate) from tblstudentattendencedetails where attendencemonth='October' and day_status=1
and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}'", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]));
                                                    }
                                                    else
                                                    {
                                                        sql1 = string.Format(@"select OCT from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                                    }
                                                    days = operation.ExecuteScalar4Command(sql1);
                                                    totaldays = totaldays + (Convert.ToInt32(days));
                                                    sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
                                                    sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                                }
                                               else if (w == 5)
                                                {
                                                    sb.Append("<td style='width:5%; ' class='signborder'>NOV</td>");
                                                    string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails where acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
                                                    if (attendance_type != "10")
                                                    {
                                                        totalpresent = string.Format(@"select count(present) from tblstudentattendencedetails where day_status=1 and attendencemonth='November' and acadmic_year={0} and studentcode={1} and Present='P'", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));

                                                    }
                                                    else
                                                    {
                                                        totalpresent = string.Format(@"select present from tblstudentattendencedetails where  attendencemonth=11 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                                    }
                                                    attendance = operation.ExecuteScalar4Command(totalpresent);
                                                    if (attendance == "")
                                                    {
                                                        attendance = "0";
                                                    }

                                                    string sql1 = "";
                                                    if (attendance_type != "10")
                                                    {
                                                        sql1 = string.Format(@"select count(distinct attendencedate) from tblstudentattendencedetails where attendencemonth='November' and day_status=1
and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}'", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]));

                                                    }
                                                    else
                                                    {
                                                        sql1 = string.Format(@"select nov from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                                    }
                                                    days = operation.ExecuteScalar4Command(sql1);
                                                    totaldays = totaldays + (Convert.ToInt32(days));
                                                    sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
                                                    sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                                }
                                                else if (w == 6)
                                                {
                                                    sb.Append("<td style='width:5%;' class='signborder'>DEC</td>");
                                                    string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails where acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
                                                    if (attendance_type != "10")
                                                    {
                                                        totalpresent = string.Format(@"select count(present) from tblstudentattendencedetails where day_status=1 and attendencemonth='December' and acadmic_year={0} and studentcode={1} and Present='P'", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));

                                                    }
                                                    else
                                                    {
                                                        totalpresent = string.Format(@"select present from tblstudentattendencedetails where  attendencemonth=12 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                                    }
                                                    attendance = operation.ExecuteScalar4Command(totalpresent);
                                                    if (attendance == "")
                                                    {
                                                        attendance = "0";
                                                    }


                                                    string sql1 = "";
                                                    if (attendance_type != "10")
                                                    {
                                                        sql1 = string.Format(@"select count(distinct attendencedate) from tblstudentattendencedetails where attendencemonth='December' and day_status=1
and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}'", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]));
                                                    }
                                                    else
                                                    {
                                                        sql1 = string.Format(@"select dec from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                                    }
                                                    days = operation.ExecuteScalar4Command(sql1);
                                                    totaldays = totaldays + (Convert.ToInt32(days));
                                                    sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
                                                    sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                                }
                                                else if (w == 7)
                                                {
                                                    sb.Append("<td style='width:5%;' class='signborder'>JAN</td>");
                                                    string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails where acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
                                                    if (attendance_type != "10")
                                                    {
                                                        totalpresent = string.Format(@"select count(present) from tblstudentattendencedetails where day_status=1 and attendencemonth='January' and acadmic_year={0} and studentcode={1} and Present='P'", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));

                                                    }
                                                    else
                                                    {
                                                        totalpresent = string.Format(@"select present from tblstudentattendencedetails where  attendencemonth=1 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                                    }
                                                    attendance = operation.ExecuteScalar4Command(totalpresent);
                                                    if (attendance == "")
                                                    {
                                                        attendance = "0";
                                                    }


                                                    string sql1 = "";
                                                    if (attendance_type != "10")
                                                    {
                                                        sql1 = string.Format(@"select count(distinct attendencedate) from tblstudentattendencedetails where attendencemonth='January' and day_status=1
and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}'", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]));
                                                    }
                                                    else
                                                    {
                                                        sql1 = string.Format(@"select jan from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                                    }
                                                    days = operation.ExecuteScalar4Command(sql1);
                                                    totaldays = totaldays + (Convert.ToInt32(days));
                                                    sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
                                                    sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                                }
                                                else if (w == 8)
                                                {
                                                    sb.Append("<td style='width:5%;' class='signborder'>FEB</td>");
                                                    string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails where acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
                                                    if (attendance_type != "10")
                                                    {
                                                        totalpresent = string.Format(@"select count(present) from tblstudentattendencedetails where day_status=1 and attendencemonth='February' and acadmic_year={0} and studentcode={1} and Present='P'", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));


                                                    }
                                                    else
                                                    {
                                                        totalpresent = string.Format(@"select present from tblstudentattendencedetails where  attendencemonth=2 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                                    }
                                                    attendance = operation.ExecuteScalar4Command(totalpresent);
                                                    if (attendance == "")
                                                    {
                                                        attendance = "0";
                                                    }


                                                    string sql1 = "";
                                                    if (attendance_type != "10")
                                                    {
                                                        sql1 = string.Format(@"select count(distinct attendencedate) from tblstudentattendencedetails where attendencemonth='February' and day_status=1
and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}'", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]));

                                                    }
                                                    else
                                                    {
                                                        sql1 = string.Format(@"select feb from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                                    }
                                                    days = operation.ExecuteScalar4Command(sql1);
                                                    totaldays = totaldays + (Convert.ToInt32(days));
                                                    sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
                                                    sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                                }
                                                else if (w == 9)
                                                {
                                                    sb.Append("<td style='width:5%; ' class='signborder'>MAR</td>");
                                                    string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails where acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
                                                    if (attendance_type != "10")
                                                    {
                                                        totalpresent = string.Format(@"select count(present) from tblstudentattendencedetails where day_status=1 and attendencemonth='March' and acadmic_year={0} and studentcode={1} and Present='P'", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));

                                                    }
                                                    else
                                                    {
                                                        totalpresent = string.Format(@"select present from tblstudentattendencedetails where  attendencemonth=3 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                                    }
                                                    attendance = operation.ExecuteScalar4Command(totalpresent);
                                                    if (attendance == "")
                                                    {
                                                        attendance = "0";
                                                    }


                                                    string sql1 = "";
                                                    if (attendance_type != "10")
                                                    {
                                                        sql1 = string.Format(@"select count(distinct attendencedate) from tblstudentattendencedetails where attendencemonth='March' and day_status=1
and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}'", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]));
                                                    }
                                                    else
                                                    {
                                                        sql1 = string.Format(@"select march from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                                    }
                                                    days = operation.ExecuteScalar4Command(sql1);
                                                    totaldays = totaldays + (Convert.ToInt32(days));
                                                    sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
                                                    sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                                }
                                                else if (w == 10)
                                                {
                                                    sb.Append("<td style='width:5%; ' class='signborder'>APR</td>");
                                                    string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails where acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
                                                    if (attendance_type != "10")
                                                    {
                                                        totalpresent = string.Format(@"select count(present) from tblstudentattendencedetails where day_status=1 and attendencemonth='April' and acadmic_year={0} and studentcode={1} and Present='P'", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));

                                                    }
                                                    else
                                                    {
                                                        totalpresent = string.Format(@"select present from tblstudentattendencedetails where  attendencemonth=4 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                                    }
                                                    attendance = operation.ExecuteScalar4Command(totalpresent);
                                                    if (attendance == "")
                                                    {
                                                        attendance = "0";
                                                    }

                                                    string sql1 = "";
                                                    if (attendance_type != "10")
                                                    {

                                                        sql1 = string.Format(@"select count(distinct attendencedate) from tblstudentattendencedetails where attendencemonth='April' and day_status=1
and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}'", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]));
                                                    }
                                                    else
                                                    {
                                                        sql1 = string.Format(@"select april from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                                    }
                                                    days = operation.ExecuteScalar4Command(sql1);
                                                    totaldays = totaldays + (Convert.ToInt32(days));
                                                    sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
                                                    sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                                }
                                                //else if (w == 6)
                                                else if (w == 11)
                                                {
                                                    sb.Append("<td style='width:5%; ' class='signborder'>MAY</td>");
                                                    string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails where acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
                                                    if (attendance_type != "10")
                                                    {
                                                        totalpresent = string.Format(@"select count(present) from tblstudentattendencedetails where day_status=1 and attendencemonth='May' and acadmic_year={0} and studentcode={1} and Present='P'", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));

                                                    }
                                                    else
                                                    {
                                                        totalpresent = string.Format(@"select present from tblstudentattendencedetails where  attendencemonth=5 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                                    }
                                                    attendance = operation.ExecuteScalar4Command(totalpresent);
                                                    if (attendance == "")
                                                    {
                                                        attendance = "0";
                                                    }

                                                    string sql1 = "";
                                                    if (attendance_type != "10")
                                                    {

                                                        sql1 = string.Format(@"select count(distinct attendencedate) from tblstudentattendencedetails where attendencemonth='May' and day_status=1
and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}'", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]));
                                                    }
                                                    else
                                                    {
                                                        sql1 = string.Format(@"select may from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                                    }
                                                    days = operation.ExecuteScalar4Command(sql1);
                                                    if (days == "" || days == null)
                                                    { days = "0"; }
                                                    totaldays = totaldays + (Convert.ToInt32(days));
                                                    sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
                                                    sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                                }
                                                else if (w == 12)
                                                {
                                                    string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails where acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
                                                    if (attendance_type != "10")
                                                    {
                                                        totalpresent = string.Format(@"select count(present) Attendance from tblstudentattendencedetails where day_status=1 and acadmic_year={0} and studentcode={1} and Present='P'", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));

                                                    }
                                                    else
                                                    {
                                                        totalpresent = string.Format(@"select sum(convert(int,present))present from tblstudentattendencedetails where acadmic_year={0} and 
studentcode={1} and attendencemonth in(11,12,1,2,3,4) ", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                                    }
                                                    attendance = operation.ExecuteScalar4Command(totalpresent);
                                                    if (attendance == "")
                                                    {
                                                        attendance = "0";
                                                    }
                                                    sb.Append("<td style='width:5%;' class='signborder'>TOTAL</td>");

                                                    sb.Append("<td style='width:5%;' class='lefttopborder'>" + Convert.ToString(totaldays) + "</td>");
                                                    sb.Append("<td class='lefttopborder'>" + Convert.ToString(attendance) + "</td>");

                                                }
                                                //else if (w == 7)
                                                //{
                                                //    // sb.Append("<td colspan='3' class='lefttopborder' style='text-align:right; width:20%'>Height in feet and inches:  " + Convert.ToString(dtnew.Rows[0]["height"]).ToUpper() + "</td>");
                                                //    sb.Append("<td colspan='1' class='signborder' >-</td>");
                                                //    sb.Append("<td colspan='1' class='signborder' >-</td>");
                                                //    sb.Append("<td colspan='1' class='signborder' >-</td>");
                                                //}
                                                //else if (w == 8)
                                                //{
                                                //    //sb.Append("<td colspan='3' class='lefttopborder' style='text-align:right;'>Weight in kg : " + Convert.ToString(dtnew.Rows[0]["weight"]).ToUpper() + "</td>");
                                                //    sb.Append("<td colspan='1' class='signborder' >-</td>");
                                                //    sb.Append("<td colspan='1' class='signborder' >-</td>");
                                                //    sb.Append("<td colspan='1' class='signborder' >-</td>");
                                                //}
                                                //else if (w == 9)
                                                //{
                                                //    sb.Append("<td class='signborder' colspan='1'>-</td>");
                                                //    sb.Append("<td class='signborder' colspan='1'>-</td>");
                                                //    sb.Append("<td class='signborder' colspan='1'>-</td>");
                                                //}
                                                //else if (w == 10)
                                                //{
                                                //    sb.Append("<td class='signborder' colspan='1'>-</td>");
                                                //    sb.Append("<td class='signborder' colspan='1'>-</td>");
                                                //    sb.Append("<td class='signborder' colspan='1'>-</td>");
                                                //}
                                                
                                                else
                                                {
                                                    sb.Append("<td class='signborder'></td>");
                                                    sb.Append("<td class='signborder'></td>");
                                                    sb.Append("<td style='width:5%;' class='signborder'></td>");
                                                }
                                            }
                                            #endregion
                                            break;
                                    }//switch
                                }//for i
                                sb.Append("</tr>");
                            }//for z
                        }//dvsubjecf
                        else
                        {
                            sb.Append("<tr>");
                            if (dtsubject.Rows.Count > w)
                            {
                                sb.Append("<td style='text-align:left' class='startborder'>&nbsp;&nbsp;" + Convert.ToString(dtsubject.Rows[w][1]) + "</td>");
                            }
                            else {
                                if (w == 12)
                                {
                                    sb.Append("<td style='text-align:left' class='startborder'>&nbsp;&nbsp;<b>GRAND TOTAL</b></td>");
                                }
                                else
                                {
                                    sb.Append("<td class='startborder'></td>");
                                }

                            }
                            //else {
                            //    sb.Append("<td class='startboder'>-</td>");
                            //}
                            if (w == 12)
                            {
                                sb.Append("<td class='signborder'><b>" + Convert.ToString(totalsub) + "</b></td>");
                                //  sb.Append("<td class='signborder'>" + Convert.ToString(totalstudentmarks) + "</td>");
                                string totalfegrade = Getgradeandpoints(totalstudentmarks, totalsub, 0);
                                sb.Append("<td class='signborder'><b>" + Convert.ToString(totalfegrade) + "</b></td>");

                                sb.Append("<td class='signborder'><b>" + Convert.ToString(totalsummative) + "</b></td>");
                                //  sb.Append("<td class='signborder'>" + Convert.ToString(totalstudentmarkssummative) + "</td>");
                                string totalfegrade1 = Getgradeandpoints(totalstudentmarkssummative, totalsummative, 0);

                                sb.Append("<td class='signborder'><b>" + Convert.ToString(totalfegrade1) + "</b></td>");

                                string totalfegrade2 = Getgradeandpoints(totalgrandstudentmarks, totalgrandsubmarks, 0);
                                sb.Append("<td class='signborder'><b>" + Convert.ToString(totalgrandsubmarks) + "</b></td>");
                                // sb.Append("<td class='signborder'>" + Convert.ToString(totalgrandstudentmarks) + "</td>");

                                sb.Append("<td class='signborder'><b>" + Convert.ToString(totalfegrade2) + "</b></td>");
                            }
                            else
                            {
                                sb.Append("<td class='signborder'></td>"); sb.Append("<td class='signborder'></td>");
                                sb.Append("<td class='signborder'></td>"); sb.Append("<td class='signborder'></td>");
                                sb.Append("<td class='signborder'></td>"); sb.Append("<td class='signborder'></td>");
                            }

                         //   if (w == 10 || w == 11 || w == 12)
                            //if (dtsubject.Rows.Count <= 10)
                            //{
                            //    if (w == 10 || w == 11 || w == 12||w == 8||w==9)
                            //        sb.Append("<td class='signborder'>-</td>");
                            //}
                            if (dtsubject.Rows.Count == 11)
                            {
                                if (w == 11 || w == 12)
                                    sb.Append("<td class='signborder'></td>");
                            }
                            if (dtsubject.Rows.Count == 12)
                            {
                                if (w == 12)
                                    sb.Append("<td class='signborder'></td>");
                            }
                            if (w == 0)
                                sb.Append("<td class='signborder'><b style='    text-decoration: underline;'>SPECIAL PROGRESS</b></td>");
                            else if (w == 4)
                                sb.Append("<td class='signborder'> <b style='    text-decoration: underline;'>INTEREST/HOBBIES </b></td>");
                           else if (w == 5)
                           {
                                                if (DTRemakrs.Rows.Count > 0)
                                                {
                                                    sb.Append("<td class='leftborder'>" + Convert.ToString(DTRemakrs.Rows[0]["interesthobbies"].ToString().ToUpper() == "SELECT" ? "" : DTRemakrs.Rows[0]["interesthobbies"]) + "</td>");
                                                }
                                                else
                                                {
                                                    sb.Append("<td class='leftborder' >&emsp;</td>");
                                                }
                           }
                            else if (w == 8)
                                sb.Append("<td class='signborder'><b style='    text-decoration: underline;'>IMPROVEMENT NEEDED</b></td>");
                            else if (w == 9)
                            {
                                if (DTRemakrs.Rows.Count > 0)
                                {
                                    sb.Append("<td class='leftborder'>" + Convert.ToString(DTRemakrs.Rows[0]["improvement"].ToString().ToUpper() == "SELECT" ? "" : DTRemakrs.Rows[0]["improvement"]) + "</td>");
                                }
                                else
                                {
                                    sb.Append("<td class='leftborder' >&emsp;</td>");
                                }
                            }
                            else
                                sb.Append("<td class='leftborder'>&nbsp;</td>");
                            
                            string totalpresent = "";
                            string attendance = "";
                            if (semester == "1" || semester == "3")
                            {
                                if (w == 0)
                                {
                                    sb.Append("<td style='width:5%; ' class='signborder'>JUN</td>");
                                    totalpresent = string.Format(@"select present from tblstudentattendencedetailsMonthly where attendencemonth='6' 
and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}' and studentcode={4}", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]), dt.Rows[0]["Student_Code"]);
                                    attendance = operation.ExecuteScalar4Command(totalpresent);

                                    string sql1 = string.Format(@"select Jun from tblWorkingDayMaster where  acadmic_year={0} and Class={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]),standard);
                                    days = operation.ExecuteScalar4Command(sql1);
                                    if (days == "" || days == null)
                                    { days = "0"; }
                                    totaldays = totaldays + (Convert.ToInt32(days == "" ? "0" : days));
                                    sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
                                    sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                }
                                else if (w == 1)
                                {
                                    sb.Append("<td class='signborder'>JUL</td>");
                                    totalpresent = string.Format(@"select present from tblstudentattendencedetailsMonthly where attendencemonth='7'
and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}' and studentcode={4}", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]), dt.Rows[0]["Student_Code"]);
                                    attendance = operation.ExecuteScalar4Command(totalpresent);

                                    string sql1 = string.Format(@"select July from tblWorkingDayMaster where  acadmic_year={0} and Class={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                    days = operation.ExecuteScalar4Command(sql1);
                                    if (days == "" || days == null)
                                    { days = "0"; }
                                    totaldays = totaldays + (Convert.ToInt32(days == "" ? "0" : days));
                                    sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
                                    sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                }
                                else if (w == 2)
                                {
                                    sb.Append("<td class='signborder'>AUG</td>");
                                    totalpresent = string.Format(@"select present from tblstudentattendencedetailsMonthly where attendencemonth='8'
and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}' and studentcode={4}", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]), dt.Rows[0]["Student_Code"]);
                                    attendance = operation.ExecuteScalar4Command(totalpresent);
                                    if (attendance == "")
                                    { attendance = "0"; }

                                    string sql1 = string.Format(@"select Aug from tblWorkingDayMaster where  acadmic_year={0} and Class={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                    days = operation.ExecuteScalar4Command(sql1);
                                    if (days == "" || days==null)
                                    { days = "0"; }
                                    totaldays = totaldays + (Convert.ToInt32(days == "" ? "0" : days));
                                    sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
                                    sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                }
                                else if (w == 3)
                                {
                                    sb.Append("<td class='signborder'>SEP</td>");
                                    totalpresent = string.Format(@"select present from tblstudentattendencedetailsMonthly where attendencemonth='9' 
and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}' and studentcode={4}", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]), dt.Rows[0]["Student_Code"]);
                                    attendance = operation.ExecuteScalar4Command(totalpresent);
                                    if (attendance == "")
                                    { attendance = "0"; }

                                    string sql1 = string.Format(@"select Sep from tblWorkingDayMaster where  acadmic_year={0} and Class={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                    days = operation.ExecuteScalar4Command(sql1);
                                    if (days == "" || days == null)
                                    { days = "0"; }
                                    totaldays = totaldays + (Convert.ToInt32(days == "" ? "0" : days));
                                    sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
                                    sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                }
                                else if (w == 4)
                                {
                                    sb.Append("<td class='signborder'>OCT</td>");
                                    totalpresent = string.Format(@"select present from tblstudentattendencedetailsMonthly where attendencemonth='10' 
and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}' and studentcode={4}", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]), dt.Rows[0]["Student_Code"]);
                                    attendance = operation.ExecuteScalar4Command(totalpresent);
                                    if (attendance == "")
                                    { attendance = "0"; }

                                    string sql1 = string.Format(@"select Oct from tblWorkingDayMaster where  acadmic_year={0} and Class={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                    days = operation.ExecuteScalar4Command(sql1);
                                    if (days == "" || days == null)
                                    { days = "0"; }
                                    totaldays = totaldays + (Convert.ToInt32(days == "" ? "0" : days));
                                    sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
                                    sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                }
                                if (w == 5)
                                        {
                                            sb.Append("<td style='width:5%; ' class='signborder'>NOV</td>");
                                            string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails where acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
                                            if (attendance_type == "9")
                                            {
                                                totalpresent = string.Format(@"select count(present) from tblstudentattendencedetails where day_status=1 and attendencemonth='November' and acadmic_year={0} and studentcode={1} and Present='P'", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));

                                            }
                                            else
                                            {
                                                totalpresent = string.Format(@"select present from tblstudentattendencedetailsMonthly where  attendencemonth=11 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                            }
                                            attendance = operation.ExecuteScalar4Command(totalpresent);
                                            if (attendance == "")
                                            {
                                                attendance = "0";
                                            }

                                            string sql1 = "";
                                            if (attendance_type == "9")
                                            {
                                                sql1 = string.Format(@"select count(distinct attendencedate) from tblstudentattendencedetails where attendencemonth='November' and day_status=1
and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}'", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]));

                                            }
                                            else
                                            {
                                                sql1 = string.Format(@"select nov from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                            }
                                            days = operation.ExecuteScalar4Command(sql1);
                                            totaldays = totaldays + (Convert.ToInt32(days == "" ? "0" : days));
                                            sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
                                            sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                        }


                                // else if (w == 6)
                                else if (w == 11)
                                {
                                    string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails where acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
                                    if (attendance_type != "10")
                                    {
                                        totalpresent = string.Format(@"select count(present) Attendance from tblstudentattendencedetails 
where  acadmic_year={0} and studentcode={1} and Present='P' and day_status=1  
and   AttendenceMonth in ('September','June','August','October','July')",
 Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));
                                    }
                                    else
                                    {
                                        totalpresent = string.Format(@"select sum(convert(int,present))present from tblstudentattendencedetails where acadmic_year={0} and 
studentcode={1} and attendencemonth between 6 and 10 ", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                    }
                                    attendance = operation.ExecuteScalar4Command(totalpresent);
                                    sb.Append("<td class='signborder'>&nbsp;</td>");
                                    sb.Append("<td class='signborder'>&nbsp;</td>");
                                    sb.Append("<td style='width:5%;' class='signborder'>&nbsp;</td>");

                                    //sb.Append("<td class='signborder'><b>TOTAL</b></td>");
                                    //sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(totaldays) + "</td>");
                                    //sb.Append("<td class='signborder'>" + Convert.ToString(attendance) + "</td>");

                                    /*sb.Append("<td class='signborder'></td>");
                                    sb.Append("<td style='width:5%;' class='signborder'></td>");
                                    sb.Append("<td class='signborder'></td>");*/
                                                 
                                }


//                                else if (w == 12)
//                                {
//                                    string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails where acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
//                                    if (attendance_type != "10")
//                                    {
//                                        totalpresent = string.Format(@"select count(present) Attendance from tblstudentattendencedetails 
//where  acadmic_year={0} and studentcode={1} and Present='P' and day_status=1  
//and   AttendenceMonth in ('June','July','August','September','October','November')",
// Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));
//                                    }
//                                    else
//                                    {
//                                        totalpresent = string.Format(@"select sum(convert(int,present))present from tblstudentattendencedetails where acadmic_year={0} and 
//studentcode={1} and attendencemonth between 6 and 10 ", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);

//                                    }
//                                    attendance = operation.ExecuteScalar4Command(totalpresent);
//                                    sb.Append("<td class='signborder'><b>TOTAL</b></td>");

//                                    sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(totaldays) + "</td>");
//                                    sb.Append("<td class='signborder'>" + Convert.ToString(attendance) + "</td>");

//                                }
                                else   if (w == 12)
                                {
                                    string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails where acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
                                    if (attendance_type != "10")
                                    {
                                        totalpresent = string.Format(@"select SUM(convert(int,Present)) from tblstudentattendencedetailsMonthly where   acadmic_year={0} and studentcode={1}  and AttendenceMonth in(6,7,8,9,10,11)", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));
                                    }
                                    else
                                    {
                                        totalpresent = string.Format(@"select sum(convert(int,present))present from tblstudentattendencedetailsMonthly where acadmic_year={0} and 
studentcode={1} and attendencemonth between 6 and 11 ", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);

                                    }
                                    attendance = operation.ExecuteScalar4Command(totalpresent);
                                    if (attendance == "")
                                    { attendance = "0"; }
                                    sb.Append("<td class='signborder'><b>TOTAL</b></td>");

                                    sb.Append("<td style='width:5%;' class='signborder'><b>" + Convert.ToString(totaldays) + "</b></td>");
                                    sb.Append("<td class='signborder'><b>" + Convert.ToString(attendance) + "</b></td>");
                                }




                                //else if (w == 7)
                                //{
                                //    // sb.Append("<td colspan='3' class='lefttopborder' style='text-align:right; width:20%'>Height in feet and inches:  " + Convert.ToString(dtnew.Rows[0]["height"]).ToUpper() + "</td>");
                                //    sb.Append("<td colspan='3' class='lefttopborder' style='text-align:right; width:20%'></td>");
                                //}
                                //else if (w == 8)
                                //{
                                //    // sb.Append("<td colspan='3' class='lefttopborder' style='text-align:right;'>Weight in kg : " + Convert.ToString(dtnew.Rows[0]["weight"]).ToUpper() + "</td>");
                                //    sb.Append("<td colspan='1' class='lefttopborder' style='text-align:right;'></td>");
                                //    sb.Append("<td colspan='1' class='lefttopborder' style='text-align:right;'></td>");
                                //    sb.Append("<td colspan='1' class='lefttopbottomborder' style='text-align:right;'></td>");
                                //}
                                //else if (w == 9)
                                //{
                                //    sb.Append("<td class='signborder' colspan='3'>&nbsp;</td>");
                                //}
                                //else if (w == 10 || w == 8 || w == 9 || w == 5 || w == 6 || w == 7||w == 11)
                                //{
                                //    sb.Append("<td class='signborder' colspan='1'></td>");
                                //    sb.Append("<td class='signborder' colspan='1'></td>");
                                //    sb.Append("<td class='signborder' colspan='1'></td>");
                                //}
                                else if (w != 2 && w != 3 && w != 4)
                                {
                                    sb.Append("<td class='signborder'>&nbsp;</td>");
                                    sb.Append("<td class='signborder'>&nbsp;</td>");
                                    sb.Append("<td style='width:5%;' class='signborder'>&nbsp;</td>");
                                }
                            }
                            else if (semester == "2" || semester == "4")
                            {

                                if (w == 0)
                                {
                                    sb.Append("<td style='width:5%; ' class='signborder'>JUN</td>");
                                    string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetailsMonthly where acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
                                    if (attendance_type != "10")
                                    {
                                        // totalpresent = string.Format(@"select count(present) from tblstudentattendencedetails where day_status=1 and attendencemonth='June' and acadmic_year={0} and studentcode={1} and Present='P'", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));
                                        totalpresent = string.Format(@"select Present from tblstudentattendencedetailsMonthly where acadmic_year={0}  and AttendenceMonth='6' and StudentCode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);

                                    }
                                    else
                                    {
                                        totalpresent = string.Format(@"select present from tblstudentattendencedetails where  attendencemonth=6 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                        //totalpresent = string.Format(@"select Present from tblstudentattendencedetailsMonthly where acadmic_year={0}  and AttendenceMonth='6' and StudentCode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                    }
                                    attendance = operation.ExecuteScalar4Command(totalpresent);
                                    if (attendance == "" || attendance == null)
                                    {
                                        attendance = "0";
                                    }


                                    string sql1 = "";
                                    if (attendance_type != "10")
                                    {
                                        // sql1 = string.Format(@"select count(distinct attendencedate) from tblstudentattendencedetails where attendencemonth='June' and day_status=1
                                        //and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}'", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]));
                                        sql1 = string.Format(@"select jun from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                    }
                                    else
                                    {
                                        sql1 = string.Format(@"select jun from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                    }
                                    days = operation.ExecuteScalar4Command(sql1);
                                    if (days == "" || days == null)
                                    {
                                        days = "0";
                                    }
                                    totaldays = totaldays + (Convert.ToInt32(days));
                                    sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
                                    if (attendance.ToString().Length == 1)
                                    {
                                        sb.Append("<td style='width:5%;' class='signborder'>0" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                    }
                                    else
                                    {
                                        sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                    }
                                }
                                else if (w == 1)
                                {
                                    sb.Append("<td class='signborder'>JUL</td>");
                                    string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails where acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
                                    if (attendance_type != "10")
                                    {

                                        totalpresent = string.Format(@"select Present from tblstudentattendencedetailsMonthly where acadmic_year={0}  and AttendenceMonth='7' and StudentCode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                    }
                                    else
                                    {
                                        totalpresent = string.Format(@"select present from tblstudentattendencedetails where  attendencemonth=7 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);

                                    }
                                    attendance = operation.ExecuteScalar4Command(totalpresent);
                                    if (attendance == "" || attendance == null)
                                    {
                                        attendance = "0";
                                    }

                                    string sql1 = "";
                                    if (attendance_type != "10")
                                    {

                                        sql1 = string.Format(@"select july from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                    }
                                    else
                                    {
                                        sql1 = string.Format(@"select July from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                    }
                                    days = operation.ExecuteScalar4Command(sql1);
                                    if (days == "" || days == null)
                                    {
                                        days = "0";
                                    }
                                    totaldays = totaldays + (Convert.ToInt32(days));
                                    sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
                                    if (attendance.ToString().Length == 1)
                                    {
                                        sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                    }
                                    else
                                    {
                                        sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                    }
                                }
                                else if (w == 2)
                                {
                                    sb.Append("<td class='signborder'>AUG</td>");
                                    string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails where acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
                                    string sql1 = "";
                                    if (attendance_type != "10")
                                    {

                                        totalpresent = string.Format(@"select Present from tblstudentattendencedetailsMonthly where acadmic_year={0}  and AttendenceMonth='8' and StudentCode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);

                                    }
                                    else
                                    {
                                        totalpresent = string.Format(@"select present from tblstudentattendencedetails where  attendencemonth=8 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);

                                    }

                                    attendance = operation.ExecuteScalar4Command(totalpresent);
                                    if (attendance == "" || attendance == null)
                                    {
                                        attendance = "0";
                                    }

                                    if (attendance_type != "10")
                                    {

                                        sql1 = string.Format(@"select aug from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                    }
                                    else
                                    {
                                        sql1 = string.Format(@"select aug from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                    }
                                    days = operation.ExecuteScalar4Command(sql1);
                                    if (days == "" || days == null)
                                    {
                                        days = "0";
                                    }
                                    totaldays = totaldays + (Convert.ToInt32(days));
                                    sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
                                    if (attendance.ToString().Length == 1)
                                    {
                                        sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                    }
                                    else
                                    {
                                        sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                    }
                                }
                                else if (w == 3)
                                {
                                    sb.Append("<td class='signborder'>SEP</td>");
                                    string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails where acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
                                    if (attendance_type != "10")
                                    {
                                        // totalpresent = string.Format(@"select count(present) from tblstudentattendencedetails where day_status=1 and attendencemonth='September' and acadmic_year={0} and studentcode={1} and Present='P'", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));
                                        totalpresent = string.Format(@"select Present from tblstudentattendencedetailsMonthly where acadmic_year={0}  and AttendenceMonth='9' and StudentCode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                    }
                                    else
                                    {
                                        totalpresent = string.Format(@"select present from tblstudentattendencedetails where  attendencemonth=9 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                        //  totalpresent = string.Format(@"select Present from tblstudentattendencedetailsMonthly where acadmic_year={0}  and AttendenceMonth='9' and StudentCode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                    }
                                    attendance = operation.ExecuteScalar4Command(totalpresent);
                                    if (attendance == "" || attendance == null)
                                    {
                                        attendance = "0";
                                    }

                                    string sql1 = "";
                                    if (attendance_type != "10")
                                    {
                                        //                                                        sql1 = string.Format(@"select count(distinct attendencedate) from tblstudentattendencedetails where attendencemonth='September' and day_status=1
                                        //and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}'", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]));
                                        sql1 = string.Format(@"select sep from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                    }
                                    else
                                    {
                                        sql1 = string.Format(@"select sep from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                    }
                                    days = operation.ExecuteScalar4Command(sql1);
                                    if (days == "" || days == null)
                                    {
                                        days = "0";
                                    }
                                    totaldays = totaldays + (Convert.ToInt32(days));
                                    sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
                                    if (attendance.ToString().Length == 1)
                                    {
                                        sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                    }
                                    else
                                    {
                                        sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                    }
                                }
                                else if (w == 4)
                                {
                                    sb.Append("<td class='signborder'>OCT</td>");
                                    string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails where acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
                                    if (attendance_type != "10")
                                    {
                                        //  totalpresent = string.Format(@"select count(present) from tblstudentattendencedetails where day_status=1 and attendencemonth='October' and acadmic_year={0} and studentcode={1} and Present='P'", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));
                                        totalpresent = string.Format(@"select Present from tblstudentattendencedetailsMonthly where acadmic_year={0}  and AttendenceMonth='10' and StudentCode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                    }
                                    else
                                    {
                                        totalpresent = string.Format(@"select present from tblstudentattendencedetails where  attendencemonth=10 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                       
                                    }

                                    attendance = operation.ExecuteScalar4Command(totalpresent);
                                    if (attendance == "" || attendance == null)
                                    {
                                        attendance = "0";
                                    }

                                    string sql1 = "";
                                    if (attendance_type != "10")
                                    {
                                        
                                        sql1 = string.Format(@"select oct from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                    }
                                    else
                                    {
                                        sql1 = string.Format(@"select oct from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                    }
                                    days = operation.ExecuteScalar4Command(sql1);
                                    if (days == "" || days == null)
                                    {
                                        days = "0";
                                    }
                                    totaldays = totaldays + (Convert.ToInt32(days));
                                    sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
                                    if (attendance.ToString().Length == 1)
                                    {
                                        sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                    }
                                    else
                                    {
                                        sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                    }
                                }
                                else if (w == 5)
                                {
                                    sb.Append("<td class='signborder'>NOV</td>");
                                    string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails where acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
                                    if (attendance_type != "10")
                                    {
                                        //  totalpresent = string.Format(@"select count(present) from tblstudentattendencedetails where day_status=1 and attendencemonth='October' and acadmic_year={0} and studentcode={1} and Present='P'", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));
                                        totalpresent = string.Format(@"select Present from tblstudentattendencedetailsMonthly where acadmic_year={0}  and AttendenceMonth='11' and StudentCode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                    }
                                    else
                                    {
                                        totalpresent = string.Format(@"select present from tblstudentattendencedetails where  attendencemonth=11 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);

                                    }

                                    attendance = operation.ExecuteScalar4Command(totalpresent);
                                    if (attendance == "" || attendance == null)
                                    {
                                        attendance = "0";
                                    }

                                    string sql1 = "";
                                    if (attendance_type != "10")
                                    {

                                        sql1 = string.Format(@"select nov from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                    }
                                    else
                                    {
                                        sql1 = string.Format(@"select nov from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                    }
                                    days = operation.ExecuteScalar4Command(sql1);
                                    if (days == "" || days == null)
                                    {
                                        days = "0";
                                    }
                                    totaldays = totaldays + (Convert.ToInt32(days));
                                    sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
                                    if (attendance.ToString().Length == 1)
                                    {
                                        sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                    }
                                    else
                                    {
                                        sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                    }
                                }
                                else if (w == 6)
                                {
                                    sb.Append("<td class='signborder'>DEC</td>");
                                    string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails where acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
                                    if (attendance_type != "10")
                                    {
                                        //  totalpresent = string.Format(@"select count(present) from tblstudentattendencedetails where day_status=1 and attendencemonth='October' and acadmic_year={0} and studentcode={1} and Present='P'", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));
                                        totalpresent = string.Format(@"select Present from tblstudentattendencedetailsMonthly where acadmic_year={0}  and AttendenceMonth='12' and StudentCode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                    }
                                    else
                                    {
                                        totalpresent = string.Format(@"select present from tblstudentattendencedetails where  attendencemonth=12 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);

                                    }

                                    attendance = operation.ExecuteScalar4Command(totalpresent);
                                    if (attendance == "" || attendance == null)
                                    {
                                        attendance = "0";
                                    }

                                    string sql1 = "";
                                    if (attendance_type != "10")
                                    {

                                        sql1 = string.Format(@"select dec from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                    }
                                    else
                                    {
                                        sql1 = string.Format(@"select dec from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                    }
                                    days = operation.ExecuteScalar4Command(sql1);
                                    if (days == "" || days == null)
                                    {
                                        days = "0";
                                    }
                                    totaldays = totaldays + (Convert.ToInt32(days));
                                    sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
                                    if (attendance.ToString().Length == 1)
                                    {
                                        sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                    }
                                    else
                                    {
                                        sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                    }
                                }
                                else if (w == 7)
                                {
                                    sb.Append("<td class='signborder'>JAN</td>");
                                    string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails where acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
                                    if (attendance_type != "10")
                                    {
                                        //  totalpresent = string.Format(@"select count(present) from tblstudentattendencedetails where day_status=1 and attendencemonth='October' and acadmic_year={0} and studentcode={1} and Present='P'", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));
                                        totalpresent = string.Format(@"select Present from tblstudentattendencedetailsMonthly where acadmic_year={0}  and AttendenceMonth='1' and StudentCode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                    }
                                    else
                                    {
                                        totalpresent = string.Format(@"select present from tblstudentattendencedetails where  attendencemonth=1 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);

                                    }

                                    attendance = operation.ExecuteScalar4Command(totalpresent);
                                    if (attendance == "" || attendance == null)
                                    {
                                        attendance = "0";
                                    }

                                    string sql1 = "";
                                    if (attendance_type != "10")
                                    {

                                        sql1 = string.Format(@"select jan from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                    }
                                    else
                                    {
                                        sql1 = string.Format(@"select jan from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                    }
                                    days = operation.ExecuteScalar4Command(sql1);
                                    if (days == "" || days == null)
                                    {
                                        days = "0";
                                    }
                                    totaldays = totaldays + (Convert.ToInt32(days));
                                    sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
                                    if (attendance.ToString().Length == 1)
                                    {
                                        sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                    }
                                    else
                                    {
                                        sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                    }
                                }
                                else if (w == 8)
                                {
                                    sb.Append("<td class='signborder'>FEB</td>");
                                    string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails where acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
                                    if (attendance_type != "10")
                                    {
                                        //  totalpresent = string.Format(@"select count(present) from tblstudentattendencedetails where day_status=1 and attendencemonth='October' and acadmic_year={0} and studentcode={1} and Present='P'", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));
                                        totalpresent = string.Format(@"select Present from tblstudentattendencedetailsMonthly where acadmic_year={0}  and AttendenceMonth='2' and StudentCode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                    }
                                    else
                                    {
                                        totalpresent = string.Format(@"select present from tblstudentattendencedetails where  attendencemonth=2 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);

                                    }

                                    attendance = operation.ExecuteScalar4Command(totalpresent);
                                    if (attendance == "" || attendance == null)
                                    {
                                        attendance = "0";
                                    }

                                    string sql1 = "";
                                    if (attendance_type != "10")
                                    {

                                        sql1 = string.Format(@"select feb from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                    }
                                    else
                                    {
                                        sql1 = string.Format(@"select feb from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                    }
                                    days = operation.ExecuteScalar4Command(sql1);
                                    if (days == "" || days == null)
                                    {
                                        days = "0";
                                    }
                                    totaldays = totaldays + (Convert.ToInt32(days));
                                    sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
                                    if (attendance.ToString().Length == 1)
                                    {
                                        sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                    }
                                    else
                                    {
                                        sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                    }
                                }
                                                    
                                
                                else if (w == 9)
                                {
                                    
                                        sb.Append("<td style='width:5%; ' class='signborder'>MAR</td>");
                                        string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetailsMonthly where acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
                                        if (attendance_type != "10")
                                        {
                                            // totalpresent = string.Format(@"select count(present) from tblstudentattendencedetails where day_status=1 and attendencemonth='June' and acadmic_year={0} and studentcode={1} and Present='P'", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));
                                            totalpresent = string.Format(@"select Present from tblstudentattendencedetailsMonthly where acadmic_year={0}  and AttendenceMonth='3' and StudentCode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);

                                        }
                                        else
                                        {
                                            totalpresent = string.Format(@"select present from tblstudentattendencedetails where  attendencemonth=3 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                            //totalpresent = string.Format(@"select Present from tblstudentattendencedetailsMonthly where acadmic_year={0}  and AttendenceMonth='6' and StudentCode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                        }
                                        attendance = operation.ExecuteScalar4Command(totalpresent);
                                        if (attendance == "" || attendance == null)
                                        {
                                            attendance = "0";
                                        }


                                        string sql1 = "";
                                        if (attendance_type != "10")
                                        {
                                            // sql1 = string.Format(@"select count(distinct attendencedate) from tblstudentattendencedetails where attendencemonth='June' and day_status=1
                                            //and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}'", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]));
                                            sql1 = string.Format(@"select march from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                        }
                                        else
                                        {
                                            sql1 = string.Format(@"select march from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                        }
                                        days = operation.ExecuteScalar4Command(sql1);
                                        if (days == "" || days == null)
                                        {
                                            days = "0";
                                        }
                                        totaldays = totaldays + (Convert.ToInt32(days));
                                        sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
                                        if (attendance.ToString().Length == 1)
                                        {
                                            sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                        }
                                        else
                                        {
                                            sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                        }
                                    
                                }
                                else if (w == 10)
                                {
                                   
                                        sb.Append("<td style='width:5%; ' class='signborder'>APR</td>");
                                        string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetailsMonthly where acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
                                        if (attendance_type != "10")
                                        {
                                            // totalpresent = string.Format(@"select count(present) from tblstudentattendencedetails where day_status=1 and attendencemonth='June' and acadmic_year={0} and studentcode={1} and Present='P'", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));
                                            totalpresent = string.Format(@"select Present from tblstudentattendencedetailsMonthly where acadmic_year={0}  and AttendenceMonth='4' and StudentCode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);

                                        }
                                        else
                                        {
                                            totalpresent = string.Format(@"select present from tblstudentattendencedetails where  attendencemonth=4 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                            //totalpresent = string.Format(@"select Present from tblstudentattendencedetailsMonthly where acadmic_year={0}  and AttendenceMonth='6' and StudentCode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                        }
                                        attendance = operation.ExecuteScalar4Command(totalpresent);
                                        if (attendance == "" || attendance == null)
                                        {
                                            attendance = "0";
                                        }


                                        string sql1 = "";
                                        if (attendance_type != "10")
                                        {
                                            // sql1 = string.Format(@"select count(distinct attendencedate) from tblstudentattendencedetails where attendencemonth='June' and day_status=1
                                            //and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}'", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]));
                                            sql1 = string.Format(@"select april from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                        }
                                        else
                                        {
                                            sql1 = string.Format(@"select april from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                        }
                                        days = operation.ExecuteScalar4Command(sql1);
                                        if (days == "" || days == null)
                                        {
                                            days = "0";
                                        }
                                        totaldays = totaldays + (Convert.ToInt32(days));
                                        sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
                                        if (attendance.ToString().Length == 1)
                                        {
                                            sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                        }
                                        else
                                        {
                                            sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                        }
                                   
                                }

                                else if (w == 11)
                                {
                                   
                                        sb.Append("<td style='width:5%; ' class='signborder'>MAY</td>");
                                        string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetailsMonthly where acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
                                        if (attendance_type != "10")
                                        {
                                            // totalpresent = string.Format(@"select count(present) from tblstudentattendencedetails where day_status=1 and attendencemonth='June' and acadmic_year={0} and studentcode={1} and Present='P'", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));
                                            totalpresent = string.Format(@"select Present from tblstudentattendencedetailsMonthly where acadmic_year={0}  and AttendenceMonth='5' and StudentCode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);

                                        }
                                        else
                                        {
                                            totalpresent = string.Format(@"select present from tblstudentattendencedetails where  attendencemonth=5 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                            //totalpresent = string.Format(@"select Present from tblstudentattendencedetailsMonthly where acadmic_year={0}  and AttendenceMonth='6' and StudentCode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                        }
                                        attendance = operation.ExecuteScalar4Command(totalpresent);
                                        if (attendance == "" || attendance == null)
                                        {
                                            attendance = "0";
                                        }


                                        string sql1 = "";
                                        if (attendance_type != "10")
                                        {
                                            // sql1 = string.Format(@"select count(distinct attendencedate) from tblstudentattendencedetails where attendencemonth='June' and day_status=1
                                            //and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}'", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]));
                                            sql1 = string.Format(@"select may from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                        }
                                        else
                                        {
                                            sql1 = string.Format(@"select may from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                        }
                                        days = operation.ExecuteScalar4Command(sql1);
                                        if (days == "" || days == null)
                                        {
                                            days = "0";
                                        }
                                        totaldays = totaldays + (Convert.ToInt32(days));
                                        sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
                                        if (attendance.ToString().Length == 1)
                                        {
                                            sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                        }
                                        else
                                        {
                                            sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                        }
                                  
                                }
                                 else if (w == 12)
                                {
                                    string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails where acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
                                    if (attendance_type != "10")
                                    {
                                        if (semester=="2")
                                        {
                                            totalpresent = string.Format(@"select SUM(convert(int,Present)) from tblstudentattendencedetailsMonthly where   acadmic_year={0} and studentcode={1} and Class_name='{2}' and Division='{3}' and batch_code='{4}' and AttendenceMonth in(6,7,8,9,10,11,12,1,2,3,4,5)", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]), standard, division, batchid);
                                            
                                        }
                                        else if (semester == "4")
                                        {
                                            totalpresent = string.Format(@"select SUM(convert(int,Present)) from tblstudentattendencedetailsMonthly where   acadmic_year={0} and studentcode={1} and Class_name='{2}' and Division='{3}' and batch_code='{4}' and AttendenceMonth in(6,7,8,9,10,11,12,1,2)", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]), standard, division, batchid);
                                        }
                                        
                                    }
                                    else
                                    {
                                        if (semester == "2")
                                        {
                                            totalpresent = string.Format(@"select SUM(convert(int,Present)) from tblstudentattendencedetailsMonthly where   acadmic_year={0} and studentcode={1} and Class_name='{2}' and Division='{3}' and batch_code='{4}' and AttendenceMonth in(6,7,8,9,10,11,12,1,2,3,4,5)", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]), standard, division, batchid);

                                        }
                                        else if (semester == "4")
                                        {
                                            totalpresent = string.Format(@"select SUM(convert(int,Present)) from tblstudentattendencedetailsMonthly where   acadmic_year={0} and studentcode={1} and Class_name='{2}' and Division='{3}' and batch_code='{4}' and AttendenceMonth in(6,7,8,9,10,11,12,1,2)", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]), standard, division, batchid);
                                        }
                                       /* totalpresent = string.Format(@"select sum(convert(int,present))present from tblstudentattendencedetails where acadmic_year={0} and 
studentcode={1} and Class_name='{2}' and Division='{3}' and batch_code='{4}'  and attendencemonth between 6 and 11 ", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"], standard, division, batchid);*/

                                    }
                                    attendance = operation.ExecuteScalar4Command(totalpresent);
                                    if (attendance == "")
                                    { attendance = "0"; }
                                    sb.Append("<td class='signborder'><b>TOTAL</b></td>");

                                    sb.Append("<td style='width:5%;' class='signborder'><b>" + Convert.ToString(totaldays) + "</b></td>");
                                    sb.Append("<td class='signborder'><b>" + Convert.ToString(attendance) + "</b></td>");
                                }
                                
                               
       
                                else
                                {
                                    sb.Append("<td class='signborder'></td>");
                                    sb.Append("<td class='signborder'></td>");
                                    sb.Append("<td class='signborder'></td>");
                                }
                            }
                            sb.Append("</tr>");
                        }
                    }

                }
                if (stand == 1)
                {
                    //sb.Append("<tr>");
                    //sb.Append("<td colspan='7' class='topborder'>&nbsp;</td>");
                    //sb.Append("<td class='lefttopborder'>&nbsp;</td>");
                    ////  sb.Append("<td colspan='3' class='lefttopborder' style='text-align:right; width:20%'>Height in feet and inches:  " + Convert.ToString(dtnew.Rows[0]["height"]).ToUpper() + "</td>");
                    //sb.Append("<td colspan='3' class='lefttopborder' style='text-align:right; width:20%'></td>");
                    //sb.Append("</tr>");

                    // sb.Append("<tr>");
                    // sb.Append("<td colspan='7' class='topborder'>&nbsp;</td>");
                    // sb.Append("<td class='lefttopborder'>&nbsp;</td>");
                    //// sb.Append("<td colspan='3' class='lefttopborder' style='text-align:right;'>Weight in kg : " + Convert.ToString(dtnew.Rows[0]["weight"]).ToUpper() + "</td>");
                    // sb.Append("<td colspan='3' class='lefttopborder' style='text-align:right;'></td>");
                    // sb.Append("</tr>");
                }

            


                sb.Append("</table>");
                sb.Append("</div>");
                sb.Append("<div style=' ' class='leftbottomrightborder'>");//margin-top:25px;
                sb.Append("<table cellSpacing='0' cellPadding='2' style='font-size:11.0pt; font-family:Calibri; width:100%; background:white;'>");
                #region grades
                string std = "";
                if (Convert.ToString(dtnew.Rows[0]["std"]).ToUpper() == "NR")
                { 
                    std = "JR";
                }
                else if (Convert.ToString(dtnew.Rows[0]["std"]).ToUpper() == "JR")
                {
                    std = "SR";
                }
                else if (Convert.ToString(dtnew.Rows[0]["std"]).ToUpper() == "SR")
                {
                    std = "I";
                }
                else if (Convert.ToString(dtnew.Rows[0]["std"]).ToUpper() == "I")
                {
                    std = "II";
                }
                else if (Convert.ToString(dtnew.Rows[0]["std"]).ToUpper() == "II")
                {
                    std = "III";
                }
                else if (Convert.ToString(dtnew.Rows[0]["std"]).ToUpper() == "III")
                {
                    std = "IV";
                }
                else if (Convert.ToString(dtnew.Rows[0]["std"]).ToUpper() == "IV")
                {
                    std = "V";
                }
                else if (Convert.ToString(dtnew.Rows[0]["std"]).ToUpper() == "V")
                {
                    std = "VI";
                }
                else if (Convert.ToString(dtnew.Rows[0]["std"]).ToUpper() == "VI")
                {
                    std = "VII";
                }
                else if (Convert.ToString(dtnew.Rows[0]["std"]).ToUpper() == "VII")
                {
                    std = "VIII";
                }

              

                //if (semester == "1" || semester == "2" || semester == "3" || semester == "4")
                //{
                //    sb.Append("<td colspan='6' style='width: 13%;text-align: center; height: 22px;' class='leftborder'></td>");
                //    sb.Append("<td colspan='2' style='width:18%;text-align: center; height: 22px;' class='leftborder'></td>");
                //    sb.Append("<td style='width:18%;text-align: center; height: 22px;' class='leftborder'></td>");
                //}
                if (semester == "6" || semester == "2")
                {
                    sb.Append("<tr style='font-weight: bold;'>");
                    sb.Append("<td colspan='6' style='width: 13%;text-align: center;' class='leftborder'>PASSED &amp; PROMOTED TO STANDARD:" + std + "</td>");
                    sb.Append("<td colspan='2' style='width:18%;text-align: center;' class='leftborder'>SCHOOL REOPENS ON: " + open + "</td>");
                    sb.Append("<td style='width:18%;text-align: center;' class='leftborder'>RESULT DECLARED ON: " + declearon + "</td>");
                    sb.Append("</tr>");
                 }

                if (semester == "1" || semester == "3" || semester == "4")
                {
                    if (declearon != "")
                    {
                        sb.Append("<tr><td colspan='10' style='width:100%;' align='left' ><b>RESULT DECLARED ON:-&nbsp;&nbsp;" + declearon + "</b></td></td>");
                    }
                    else
                    {
                        sb.Append("<tr><td colspan='10' style='width:100%;' align='left' ><b>RESULT DECLARED ON:-&nbsp;&nbsp;" + declearon + "</b></td></td>");
                    }
                }
          
              //  sb.Append("<tr>");
                sb.Append("<tr><td colspan='6' style='width:25%;' align='center' class='bottomtopborder topborder'><b>INTERPRETATION OF GRADES</b></td>");

                sb.Append("<td rowspan='4' style='vertical-align:bottom; width:15%;' align='center' class='lefttopborder'><b>Class Teacher's Signature</b></td>");
                sb.Append("<td rowspan='4' style='vertical-align:bottom; width:15%;' align='center' class='lefttopborder'><b>Headmistress's Sign</b></td>");
               
                //sb.Append("<td rowspan='4' style='vertical-align:bottom; width:15%;' align='center' class='lefttopborder'><b>H.M.Signature </b></td>");
                sb.Append("<td rowspan='4' style='vertical-align:bottom; width:15%;' align='center' class='lefttopborder'><b>Parent's Signature</b></td>");
                sb.Append("</tr>");
                sb.Append("<tr>");
                sb.Append("<td style='width:2%;' align='center' >A1</td>");
                sb.Append("<td style='width:8%;' class='leftborder'>91% - 100%</td>");
                sb.Append("<td style='width:2%;' class='leftborder'>B2</td>");
                sb.Append("<td style='width:8%;' class='leftborder'>61% - 70%</td>");
                sb.Append("<td style='width:2%;' class='leftborder'>D</td>");
                sb.Append("<td style='width:8%;' class='leftborder'>33% - 40%</td>");
                // sb.Append("<td style='width:18%; text-align:left;'  class='leftborder'>PASSED & PROMOTED TO STANDARD/DIVISION: " + std + "&nbsp;" + Convert.ToString(dtnew.Rows[0]["Division"]).ToUpper() + "</td>");
                sb.Append("</tr>");
                sb.Append("<tr>");
                sb.Append("<td style='width:2%;' class='topborder'>A2</td>");
                sb.Append("<td style='width:8%;' class='signborder'>81% - 90%</td>");
                sb.Append("<td style='width:2%;' class='signborder'>C1</td>");
                sb.Append("<td style='width:8%;' class='signborder'>51% - 60%</td>");
                sb.Append("<td style='width:2%;' class='signborder'>E1</td>");
                sb.Append("<td style='width:8%;' class='signborder'>21% - 32%</td>");
                //  sb.Append("<td style='width:18%; text-align:left;' class='signborder'>School Reopen On: 16th June 2014</td>");
                sb.Append("</tr>");
                sb.Append("<tr>");
                sb.Append("<td style='width:2%;' class='topborder'>B1</td>");
                sb.Append("<td style='width:8%;' class='signborder'>71% - 80%</td>");
                sb.Append("<td style='width:2%;' class='signborder'>C2</td>");
                sb.Append("<td style='width:8%;' class='signborder'>41% - 50%</td>");
                sb.Append("<td style='width:2%;' class='signborder'>E2</td>");
                sb.Append("<td style='width:8%;' class='signborder'>0% - 20%</td>");
                //  sb.Append("<td style='width:18%; text-align:left' class='signborder'>Date: 21st April 2014</td>");
                sb.Append("</tr>");
                #endregion
                sb.Append("</table>");
                sb.Append("</div>");
                sb.Append("</div>");
               // sb.Append("<p>Result Printing Date : " + DateTime.Today.ToString("dd/MM/yyyy") + "</p>");
                if (dtfiler.Rows.Count - 1 > y)
                    sb.Append("<p style='page-break-after:always'></p>");
          
           
            
            }
           // using (StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + FileName + datep + ".html", false))
            using (StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + FileName  + ".html", false))
            {
                sw.WriteLine(sb);
                sw.Close();
                sb = null;
            }
        }
        catch (Exception m)
        {

        }
        return FileName  + ".html";
    }

    public static string CreateHTMLFileFinal(DataTable dt, string semester, string batchid, string Address, string SchoolName, string standard, string division, string FileName)
    {
        Int32 i = 0;
        //Int32 width = 0;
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
            StringBuilder sb = new StringBuilder();
            //DataTable dtGetWorkingDay = new DataTable();
            //if (semester == "1")
            //    dtGetWorkingDay = operation.GetTable4Command(string.Format(@"select jun,july,aug,sep,oct from tblWorkingDayMaster where Batch_Id={0} and ACadmic_Year={1}", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"])));
            //else
            //    dtGetWorkingDay = operation.GetTable4Command(string.Format(@"select nov,dec,jan,feb,march,april from tblWorkingDayMaster where Batch_Id={0} and ACadmic_Year={1}", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"])));

            //Int32 totalworkingday = 0;
            //for (i = 0; i < dtGetWorkingDay.Columns.Count; i++)
            //{
            //    totalworkingday += Convert.ToInt32(dtGetWorkingDay.Rows[0][i]);
            //}
            DataView dvV = new DataView(dt);
            DataTable dtfiler = dvV.ToTable(true, "student_code", "name", "GRNumber");

            for (int y = 0; y < dtfiler.Rows.Count; y++)//First Loop
            {
                DataView dvdetails = new DataView(dt, "student_Code=" + Convert.ToString(dtfiler.Rows[y][0]), "", DataViewRowState.CurrentRows);
                DataTable dtnew = dvdetails.ToTable();
                sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
                sb.Append("<head>");
                sb.Append("<style type='text/css'>  .outertabletoptd  { text-align: center; border: solid 1px; border-color:#000000; border-left:0; } ");
                sb.Append(" .outertablebottomtd { text-align: center; border: solid 1px; border-color:#000000; border-top:0; border-left:0; }");
                sb.Append(" .signborder { border:solid 1px; text-align: center; border-bottom:0; border-right:0;}");
                sb.Append(" .rightborder  { border-right:solid 1px; text-align: center; }");
                sb.Append(" .bottomborder  { border-bottom:solid 1px; text-align: center; }");
                sb.Append(" .righttopborder  { border-top:solid 1px; border-right:solid 1px; text-align: center; }");
                sb.Append(" .startborder  { border-top:solid 1px; border-right:0; text-align: center; border-left:0 }");
                sb.Append(" .topborder  { border-top:solid 1px; text-align: center; }");
                sb.Append(" .rightzeroleftbottomborder  { border-left:0; border-bottom:0; border-right:solid 1px;; text-align: center; }");
                sb.Append("div { border-top: solid 1px; border-bottom: solid 1px;}");

                sb.Append("td { text-align: center; font-size:10.0pt;}");
                sb.Append("</style>");
                sb.Append("</head>");
                sb.Append("<div style='font-size: 15.0px; font-family:Calibri; border: solid 1px;'>");

                sb.Append("<BR><BR><BR><BR><BR><BR>");
                sb.Append("<div>");
                sb.Append("<table cellSpacing='0'cellPadding='2' style='font-size:10.0pt; font-family:Calibri; width:100%;'>");

                sb.Append("<tr>");
                sb.Append("<td style=' width:5%' class='rightborder'><b>STD.</b></td>");
                sb.Append("<td style=' width:5%' class='rightborder'><b>DIV.</b></td>");
                sb.Append("<td style=' width:7%'  class='rightborder'><b>ROLL NO.</b></td>");
                sb.Append("<td style=' width:5%' class='rightborder' ><b>G.R. NO.</b></td>");
                sb.Append("<td style=' width:8%' class='rightborder' ><b>STUDENT ID</b></td>");
                sb.Append("<td style=' width:25%' class='rightborder'><b>STUDENT'S NAME</b></td>");
                sb.Append("<td style=' width:15%' class='rightborder'><b>ACADEMIC YEAR</b></td>");
                sb.Append("<td style=' width:15%'><b>BIRTH DATE</b></td>");
                sb.Append("</tr>");
                sb.Append("<tr>");
                sb.Append("<td style=' width:5%' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["std"]).ToUpper() + "</td>");
                sb.Append("<td style=' width:5%' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["Division"]).ToUpper() + "</td>");
                sb.Append("<td style=' width:7%' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["RN"]).ToUpper() + "</td>");
                sb.Append("<td style=' width:5%' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["GRNumber"]).ToUpper() + "</td>");
                sb.Append("<td style=' width:8%' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["Student_Code"]).ToUpper() + "</td>");
                sb.Append("<td style=' width:25%' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["Name"]).ToUpper() + "</td>");
                sb.Append("<td style=' width:15%' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["acadmicyear"]).ToUpper() + "</td>");
                sb.Append("<td style=' width:15%' class='topborder'>" + Convert.ToString(dtnew.Rows[0]["BirthDate"]) + "</td>");
                sb.Append("</tr>");
                sb.Append("</table>");
                sb.Append("</div>");
                sb.Append("<br/>");
                #region div
                sb.Append("<div style='margin-top:0px; border-top:0' >");
                sb.Append("<table cellSpacing='0'cellPadding='2' style='font-size:10.0pt; font-family:Calibri; width:100%;'>");
                sb.Append("<tr>");
                sb.Append(" <td colspan='3' rowspan='3' style='width: 20%' class='startborder'>                 <b>SUBJECT   </b>          </td>");
                sb.Append(" <td  rowspan='3' style='width: 10%' class='signborder' style='width: 6%'>             <b>   MAX <br/>MARKS </b>           </td>");
                sb.Append(" <td colspan='3' class='signborder' style='width: 20%'>      <b>MARKS OBTAINED</b>           </td>");
                sb.Append(" <td  class='signborder' style='width:6%' >     <b>TOTAL</b>            </td>");
                sb.Append(" <td  rowspan='3' class='signborder' style='width: 10%'>   <b>AVERAGE </b>  </td>");
                sb.Append(" <td rowspan='3' class='signborder' style='width: 10%'>    <b>COND </b>            </td>");
                sb.Append(" <td rowspan='3' class='signborder' style='width: 20%'>    <b>CO CURRICULAR SUBJECTS </b> </td>");
                sb.Append(" <td  rowspan='3' class='signborder' style='width: 10%'>    <b>GRADE </b>            </td>");
                sb.Append(" </tr>");
                sb.Append(" <tr>");
                sb.Append(" <td class='signborder' style='width: 6%'>                                    <b>SEM I</b>            </td>");
                sb.Append(" <td colspan='2' class='signborder' style='width: 8%'>        <b>SEM II</b>            </td>");
                sb.Append(" <td rowspan='2' class='signborder' style='width: 15%'>        <b>SEM I AND II </b>            </td>");
                sb.Append(" </tr>");
                sb.Append(" <tr>");
                sb.Append(" <td class='signborder' style='width: 8%'>                <b>TOTAL </b>         </td>");
                sb.Append(" <td class='signborder' style='width: 6%'>                <b>THEORY </b>        </td>");
                sb.Append(" <td class='signborder' style='width: 8%'>                <b>ORAL/PRACTICAL</b> </td>");
                sb.Append(" </tr>");

                DataTable dtsubject = operation.GetTable4Command(string.Format(@"select distinct subjectcode,title,subject_id from tblcoursemaster where semester={0} and batch_id={1} and class_id={2} order by subject_id", semester, batchid, standard));
                DataView dvsubject = new DataView(dtsubject);

                dtsubject = dvsubject.ToTable(true, "subjectcode", "title");
                for (var w = 0; w < dtsubject.Rows.Count; w++)
                {
                    DataView dvsubjectwise = new DataView(dtnew, "subjectcode='" + Convert.ToString(dtsubject.Rows[w][0]) + "'", "", DataViewRowState.CurrentRows);
                    string days = "";
                    if (dvsubjectwise.Count > 0)
                    {
                        DataTable dtsubwisemew = dvsubjectwise.ToTable();
                        for (var z = 0; z < dtsubwisemew.Rows.Count; z++)
                        {
                            sb.Append("<tr>");
                            decimal femarks = 0, semarks = 0, femaxmarks = 0, semaxmarks = 0, fesetotalmarks = 0, fesetotalmaxmarks = 0;
                            days = "";
                            //fe            ddo ow pe ac pro tob hcw oth 
                            //se            the op
                            femarks = (Convert.ToDecimal(Convert.ToDecimal(dtsubwisemew.Rows[z]["DDO"].ToString() == "-" ? "0" : dtsubwisemew.Rows[z]["DDO"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["DDO"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["DDO"].ToString().ToUpper() == "NA" ? "0" : dtsubwisemew.Rows[z]["DDO"]) +
                            Convert.ToDecimal(dtsubwisemew.Rows[z]["OW"].ToString() == "-" ? "0" : dtsubwisemew.Rows[z]["OW"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["OW"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["OW"].ToString().ToUpper() == "NA" ? "0" : dtsubwisemew.Rows[z]["OW"]) +
                            Convert.ToDecimal(dtsubwisemew.Rows[z]["PE"].ToString() == "-" ? "0" : dtsubwisemew.Rows[z]["PE"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["PE"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["PE"].ToString().ToUpper() == "NA" ? "0" : dtsubwisemew.Rows[z]["PE"]) +
                            Convert.ToDecimal(dtsubwisemew.Rows[z]["AC"].ToString() == "-" ? "0" : dtsubwisemew.Rows[z]["AC"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["AC"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["AC"].ToString().ToUpper() == "NA" ? "0" : dtsubwisemew.Rows[z]["AC"]) +
                            Convert.ToDecimal(dtsubwisemew.Rows[z]["PRO"].ToString() == "-" ? "0" : dtsubwisemew.Rows[z]["PRO"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["PRO"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["PRO"].ToString().ToUpper() == "NA" ? "0" : dtsubwisemew.Rows[z]["PRO"]) +
                            Convert.ToDecimal(dtsubwisemew.Rows[z]["TOB"].ToString() == "-" ? "0" : dtsubwisemew.Rows[z]["TOB"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["TOB"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["TOB"].ToString().ToUpper() == "NA" ? "0" : dtsubwisemew.Rows[z]["TOB"]) +
                            Convert.ToDecimal(dtsubwisemew.Rows[z]["HCW"].ToString() == "-" ? "0" : dtsubwisemew.Rows[z]["HCW"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["HCW"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["HCW"].ToString().ToUpper() == "NA" ? "0" : dtsubwisemew.Rows[z]["HCW"]) +
                            Convert.ToDecimal(dtsubwisemew.Rows[z]["OTH"].ToString() == "-" ? "0" : dtsubwisemew.Rows[z]["OTH"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["OTH"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["OTH"].ToString().ToUpper() == "NA" ? "0" : dtsubwisemew.Rows[z]["OTH"])
                            ));
                            semarks = (Convert.ToDecimal(Convert.ToDecimal(dtsubwisemew.Rows[z]["THE"].ToString() == "-" ? "0" : dtsubwisemew.Rows[z]["THE"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["THE"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["THE"].ToString().ToUpper() == "NA" ? "0" : dtsubwisemew.Rows[z]["THE"]) +
                            Convert.ToDecimal(dtsubwisemew.Rows[z]["OP"].ToString() == "-" ? "0" : dtsubwisemew.Rows[z]["OP"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["OP"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["OP"].ToString().ToUpper() == "NA" ? "0" : dtsubwisemew.Rows[z]["OP"])
                            ));
                            femaxmarks = (Convert.ToDecimal(Convert.ToDecimal(dtsubwisemew.Rows[z]["DDOMaxMarks"].ToString() == "-" ? "0" : dtsubwisemew.Rows[z]["DDOMaxMarks"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["DDOMaxMarks"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["DDOMaxMarks"].ToString().ToUpper() == "NA" ? "0" : dtsubwisemew.Rows[z]["DDOMaxMarks"]) +
                            Convert.ToDecimal(dtsubwisemew.Rows[z]["OWMaxMarks"].ToString() == "-" ? "0" : dtsubwisemew.Rows[z]["OWMaxMarks"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["OWMaxMarks"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["OWMaxMarks"].ToString().ToUpper() == "NA" ? "0" : dtsubwisemew.Rows[z]["OWMaxMarks"]) +
                            Convert.ToDecimal(dtsubwisemew.Rows[z]["PEMaxMarks"].ToString() == "-" ? "0" : dtsubwisemew.Rows[z]["PEMaxMarks"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["PEMaxMarks"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["PEMaxMarks"].ToString().ToUpper() == "NA" ? "0" : dtsubwisemew.Rows[z]["PEMaxMarks"]) +
                            Convert.ToDecimal(dtsubwisemew.Rows[z]["ACMaxMarks"].ToString() == "-" ? "0" : dtsubwisemew.Rows[z]["ACMaxMarks"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["ACMaxMarks"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["ACMaxMarks"].ToString().ToUpper() == "NA" ? "0" : dtsubwisemew.Rows[z]["ACMaxMarks"]) +
                            Convert.ToDecimal(dtsubwisemew.Rows[z]["PROMaxMarks"].ToString() == "-" ? "0" : dtsubwisemew.Rows[z]["PROMaxMarks"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["PROMaxMarks"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["PROMaxMarks"].ToString().ToUpper() == "NA" ? "0" : dtsubwisemew.Rows[z]["PROMaxMarks"]) +
                            Convert.ToDecimal(dtsubwisemew.Rows[z]["TOBMaxMarks"].ToString() == "-" ? "0" : dtsubwisemew.Rows[z]["TOBMaxMarks"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["TOBMaxMarks"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["TOBMaxMarks"].ToString().ToUpper() == "NA" ? "0" : dtsubwisemew.Rows[z]["TOBMaxMarks"]) +
                            Convert.ToDecimal(dtsubwisemew.Rows[z]["HCWMaxMarks"].ToString() == "-" ? "0" : dtsubwisemew.Rows[z]["HCWMaxMarks"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["HCWMaxMarks"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["HCWMaxMarks"].ToString().ToUpper() == "NA" ? "0" : dtsubwisemew.Rows[z]["HCWMaxMarks"]) +
                            Convert.ToDecimal(dtsubwisemew.Rows[z]["OTHMaxMarks"].ToString() == "-" ? "0" : dtsubwisemew.Rows[z]["OTHMaxMarks"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["OTHMaxMarks"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["OTHMaxMarks"].ToString().ToUpper() == "NA" ? "0" : dtsubwisemew.Rows[z]["OTHMaxMarks"])
                            ));
                            semaxmarks = (Convert.ToDecimal(Convert.ToDecimal(dtsubwisemew.Rows[z]["THEMaxMarks"].ToString() == "-" ? "0" : dtsubwisemew.Rows[z]["THEMaxMarks"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["THEMaxMarks"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["THEMaxMarks"].ToString().ToUpper() == "NA" ? "0" : dtsubwisemew.Rows[z]["THEMaxMarks"]) +
                            Convert.ToDecimal(dtsubwisemew.Rows[z]["OPMaxMarks"].ToString() == "-" ? "0" : dtsubwisemew.Rows[z]["OPMaxMarks"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["OPMaxMarks"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["OPMaxMarks"].ToString().ToUpper() == "NA" ? "0" : dtsubwisemew.Rows[z]["OPMaxMarks"])
                            ));
                            fesetotalmarks = femarks + semarks;
                            fesetotalmaxmarks = femaxmarks + semaxmarks;


                            for (i = 1; i < 11; i++)//bind course & marks details
                            {
                                switch (i)
                                {
                                    case 1:
                                        sb.Append(" <td colspan='3' class='startborder' style='text-align:left'>&nbsp;&nbsp;" + Convert.ToString(dtsubwisemew.Rows[z]["subjecttitle"]) + "   </td>");
                                        break;
                                    case 2:
                                        sb.Append("  <td class='signborder' >     100.00            </td>");
                                        break;
                                    case 3:
                                        sb.Append(" <td class='signborder' >      56.00  </td>");
                                        break;
                                    case 4:
                                        sb.Append(" <td  class='signborder' >     41.00          </td>");
                                        break;
                                    case 5:
                                        sb.Append(" <td class='signborder'>       13.00         </td>");
                                        break;
                                    case 6:
                                        sb.Append(" <td class='signborder'>       110.00         </td>");
                                        break;
                                    case 7:
                                        sb.Append(" <td  class='signborder'>      55.00    </td>");
                                        break;
                                    case 8:
                                        sb.Append(" <td class='signborder'>       -        </td>");
                                        break;
                                    case 9:
                                        sb.Append(" <td class='signborder'>       music        </td>");
                                        break;
                                    case 10:
                                        sb.Append(" <td class='signborder'>       a     </td>");
                                        break;
                                }//switch
                            }//for i
                            sb.Append("</tr>");
                        }//for z
                    }//dvsubjecf
                    else
                    {
                        sb.Append("<tr>");
                        sb.Append(" <td  align='left' class='startborder' style='text-align:left'>     &nbsp;&nbsp;" + Convert.ToString(dtsubject.Rows[w][0]) + " </td>");
                        sb.Append("  <td  class='signborder' >                        100.00        </td>");
                        sb.Append("  <td  class='signborder' >                        56.00            </td>");
                        sb.Append("  <td  class='signborder' >                        41.00            </td>");
                        sb.Append("  <td class='signborder' >     13.00    </td>");
                        sb.Append("  <td class='signborder' >     110.00            </td>");
                        sb.Append(" <td class='signborder'>       55.00          </td>");
                        sb.Append(" <td class='signborder'>       -          </td>");
                        sb.Append(" <td  class='signborder'>      music    </td>");
                        sb.Append("  <td class='signborder' >     a       </td>");
                        sb.Append("</tr>");
                    }
                }//for 
                sb.Append("</table>");

                sb.Append("</div>");
                sb.Append("<br/>");
                sb.Append("<div class='rightzeroleftbottomborder'>");
                sb.Append("<table cellSpacing='0'cellPadding='2' style='font-size:10.0pt; font-family:Calibri; width:100%; background:white;'>");

                #region grades
                sb.Append("<tr>");
                sb.Append("<td colspan='8' style='text-align:left'> Remark:  </td>  ");
                sb.Append("</tr>");
                sb.Append("<tr>");
                sb.Append("<td colspan='3' style=' vertical-align:bottom; text-align:left' class='startborder'>Promoted To Std & Division:         </td>    ");
                sb.Append("<td colspan='3' style=' vertical-align:bottom; text-align:left' class='signborder'>School will reopen on:        </td>");
                sb.Append("<td  colspan='3' style='vertical-align:bottom; text-align:left' class='signborder'>           Date:        </td>");
                sb.Append(" </tr>");
                sb.Append("<tr>");
                sb.Append("<td colspan='3' class='startborder'>                                                          Grade Key            </td> ");
                sb.Append("<td colspan='4' rowspan='5'  style=' vertical-align:bottom'>              Class Teacher's Signature            </td>   ");
                sb.Append("<td colspan='4' rowspan='5'  style='vertical-align:bottom'>               Headmistress's Signature            </td>  ");
                sb.Append("</tr>");
                sb.Append("<tr>");
                sb.Append("<td style='width:5%' class='startborder'>                A            </td>");
                sb.Append("<td style='width:5%' >60 & Above                   </td>");
                sb.Append("</tr>");
                sb.Append("<tr>");
                sb.Append("<td  style='width:5%' class='startborder'>B            </td>");
                sb.Append("<td style='width:5%' >45-49                           </td> ");
                sb.Append("</tr>");
                sb.Append("<tr>");
                sb.Append("<td  style='width:5%' class='startborder'>C            </td>");
                sb.Append("<td style='width:5%' >35-44                           </td>");
                sb.Append("</tr>");
                sb.Append("<tr>");
                sb.Append("<td style='width:5%' class='startborder'>D            </td>");
                sb.Append("<td style='width:5%' >00-34            </td>");
                sb.Append("</tr>");
                #endregion

                sb.Append("</table>");
                sb.Append("</div>");
                #endregion
                sb.Append("</div>");
               // sb.Append("<p>Result Printing Date : " + DateTime.Today.ToString("dd/MM/yyyy") + "</p>");
                if (dtfiler.Rows.Count - 1 > y)
                    sb.Append("<p style='page-break-after:always'></p>");

            }//first loop
            using (StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + FileName + ".html", false))
            {
                sw.WriteLine(sb);
                sw.Close();
                sb = null;
            }
        }
        catch (Exception)
        {
        }
        return FileName + ".html";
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

    public static string GetPresentDays(Int32 month, Int32 studentcode)
    {
        OperationClass operation = new OperationClass();
        string days = "";
        string presentdays = "";
        try
        {
            string sql = string.Format(@"select Present from tblstudentattendencedetails where attendencemonth={0} and acadmic_year={2} and studentcode={1} ", month, studentcode, Convert.ToInt32(HttpContext.Current.Session["Year"]));
            days = operation.ExecuteScalar4Command(sql);
            presentdays = Convert.ToString(days) == "-" ? "0" : Convert.ToString(days) == "" ? "0" : Convert.ToString(days) == "null" ? "0" : Convert.ToString(days).ToUpper() == "NA" ? "0" : Convert.ToString(days);
        }
        catch (Exception)
        {
            return null;
        }
        return presentdays;
    }

    public static string MakeImageSrcData(string filename)
    {
        FileStream fs = new FileStream(filename, FileMode.Open, FileAccess.Read);
        byte[] filebytes = new byte[fs.Length];
        fs.Read(filebytes, 0, Convert.ToInt32(fs.Length));
        return "data:image/png;base64," +
          Convert.ToBase64String(filebytes, Base64FormattingOptions.None);
    }

    public static string CreateHTMLFilefinal(DataTable dt, string semester, string batchid, string Address, string SchoolName, string standard, string division, string FileName, string batchcode, Int32 stand, string open, string currentdate, string UID)
    {
        Int32 i = 0;
        //222222222222
        OperationClass operation = new OperationClass();
        try
        {
            string dataLogo = "";
            string path = HttpContext.Current.Server.MapPath("../Images/Picture3.png");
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
            string nextstd = string.Format(@"select distinct roman_keyword from  tblclassmaster
            where acadmic_year={0} and batchCode='{1}' and class_name=ltrim(rtrim('{2}'))", Convert.ToInt32(HttpContext.Current.Session["Year"]), batchid, standard);
            string clas_roman = operation.ExecuteScalar4Command(nextstd);
            string schoolName = string.Format(@"select companyname from tblcompanymaster where isselected=1");
            string name = operation.ExecuteScalar4Command(schoolName);
            string schoolAddress = string.Format(@"select address from tblcompanymaster where isselected=1");
            string address = operation.ExecuteScalar4Command(schoolAddress);
            StringBuilder sb = new StringBuilder();
            DataTable dtGetWorkingDay = new DataTable();

            DataView dvV = new DataView(dt);
            DataTable dtfiler = dvV.ToTable(true, "student_code", "name", "GRNumber");

            DataTable DTRemakrs = new DataTable();

            for (int y = 0; y < dtfiler.Rows.Count; y++)
            {
                DataView dvdetails = new DataView(dt, "student_Code=" + Convert.ToString(dtfiler.Rows[y][0]), "", DataViewRowState.CurrentRows);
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
                sb.Append("<table cellSpacing='0' cellPadding='0' style='font-size:30.0pt; font-family:Lucida Fax; width:100%;'>");
                //  sb.Append("<tr>");
                //  sb.Append("<td rowspan='2' style='text-align:left; width:15%;' ></td>");
                //sb.Append("<td colspan='3' style='font-family:Times New Roman; font-size:14pt; text-align:right;color:#17365D'><b>Smt.Shymapatidevi Mishra Educational Trust's&nbsp;&nbsp;&nbsp;</b></td>");
                // sb.Append("</tr>");
                sb.Append("<tr>");
                sb.Append("<td rowspan='5' style='text-align:left; width:18%;' >");
                sb.Append("<img style='width:155px;height:93px;margin-bottom:6px;margin-bottom: 6px;margin-top:6px;margin-left:6px;' src=\"" + MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/Tulip.png")) + "\"/></td>");
                sb.Append("<td style='font-family:Times New Roman; font-size:14pt; text-align:center;color:#17365D'><b>Khurmuri Anupa Education Trust's&nbsp;&nbsp;&nbsp;</b></td>");
                sb.Append("</tr>");
                sb.Append("<tr><td style='font-family:Cooper Black; font-size:15pt; text-align:center;color:#F51820'><i>ANUPA K. PUBLIC SCHOOL (ENGLISH MEDIUM)</i></td></tr>");
                sb.Append("<tr><td style='font-family:Times New Roman;font-size:12pt; text-align:left; color:#17365D;'><b>RAMKARAN COMPOUND , KRISHNA NAGAR, BEHRAM BAUG , JOGESHWARI (WEST), MUMBAI-400102  Tel:9867974333</b></td></tr>");
                //sb.Append("<tr><td style='font-family:Times New Roman; font-size:11pt; text-align:left;color:#17365D'><b>Email:-irisinternationalschool2014@gmail.com &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Recognition No.: "+ "शिउसं/माध्य-४/स्वयंअशाळा/१४-१५/८४६६-९०२९. दि.२७/०३/२०१४ " +"</b></td></tr>");
                // sb.Append("<tr><td style='font-family:Times New Roman; font-size:10pt; text-align:left;color:#17365D'><b>E-mail:-anupakpublicschool1@gmail.com &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Recognition No.:&#2358;&#2367;&#2313;&#2360;&#2306;&#47;&#2350;&#2366;&#2343;&#2381;&#2351;&#45;&#2410;&#47;&#2360;&#2381;&#2357;&#2351;&#2306;&#2309;&#2358;&#2366;&#2355;&#2366;&#47;&#2407;&#2410;&#45;&#2407;&#2411;&#47;&#2414;&#2410;&#2412;&#2412;&#45;&#2415;&#2406;&#2408;&#2415;&#46; &#2342;&#2367;&#46;&#2408;&#2413;&#47;&#2406;&#2409;&#47;&#2408;&#2406;&#2407;&#2410;</b></td></tr>");
                sb.Append("<tr><td style='font-family:Times New Roman; font-size:10pt; text-align:left;color:#17365D'><b>E-mail:-anupakpublicschool1@gmail.com &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Recognition No.MCGM VIDE ECR NO.: 188/Dt.26/12/2008 / 81/Dt.28/5/2017</b></td></tr>");
                sb.Append("<tr><td style='font-family:Times New Roman;font-size:10pt; text-align:left;color:#17365D''><b>U-Dise No.27220400454&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Index No.S.32.03.121 </b></td></tr>");
                //  sb.Append("<td rowspan='2' style='text-align:left; width:15%;' ></td>");
                //sb.Append("<tr>");
                //sb.Append("<tr><td style='font-family:Lucida Fax;font-size:10pt; text-align:left;'><b>DHANIV BAUG,NALASOPARA (EAST),PALGHAR-401209.</b></td></tr>");
                //sb.Append("</tr>");
               string GetRemarks = string.Format(@"select specialprogress,interesthobbies,improvement from tblStudentsRemarksDetailsForResult where acadmic_year={0} and
studentcode='{1}'   and semester in (1,2,3,4)", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToString(dtnew.Rows[0]["Student_code"]), semester);
                DTRemakrs = operation.GetTable4Command(GetRemarks);


                string UID1 = operation.ExecuteScalar4Command(string.Format(@"select Uid from tblstudentmaster where  Student_Code='{0}' ", Convert.ToString(dtnew.Rows[0]["Student_code"])));
    


                sb.Append("</table>");

                sb.Append("<div style='margin-top:-1px;'>");
                //sb.Append("<table cellSpacing='0' cellPadding='2' style='font-size:30.0pt; font-family:Lucida Fax; width:100%;'>");
                string nameeee = "";
                if (semester == "1")
                {
                    //  sb.Append("<center><font size='4 px'; family='calibri'>");
                    // nameeee = "<b style='font-size: 17px;font-family: initial;'>PROGRESS REPORT FOR THE FIRST SEMESTER EXAMINATION</b>";
                    sb.Append("<center><font size='4 px'; family='calibri'><b style='font-size: 17px;font-family: initial;'>PROGRESS REPORT FOR THE FIRST SEMESTER EXAMINATION</b></font></center>");
                    // sb.Append("</font></center>");
                }
                else if (semester == "3")
                {
                    sb.Append("<center><font size='4 px'; family='calibri'>");
                    // nameeee = "<b style='font-size: 17px;font-family: initial;'>PROGRESS REPORT FOR THE FIRST UNIT TEST EXAMINATION</b>";
                    sb.Append("<center><font size='4 px'; family='calibri'><b style='font-size: 17px;font-family: initial;'>PROGRESS REPORT FOR THE FIRST UNIT TEST EXAMINATION</b></font></center>");
                    //sb.Append("PROGRESS REPORT FOR THE FIRST UNIT TEST EXAMINATION");
                    sb.Append("</font></center>");
                }
                else if (semester == "4")
                {
                    sb.Append("<center><font size='4 px'; family='calibri'>");
                    // nameeee = "<b style='font-size: 17px;font-family: initial;'>PROGRESS REPORT FOR THE SECOND UNIT TEST EXAMINATION</b>";
                    sb.Append("<center><font size='4 px'; family='calibri'><b style='font-size: 17px;font-family: initial;'>PROGRESS REPORT FOR THE SECOND UNIT  EXAMINATION</b></font></center>");
                    //sb.Append("PROGRESS REPORT FOR THE SECOND UNIT TEST EXAMINATION");
                    sb.Append("</font></center>");
                }

                else if (semester == "2")
                {
                    sb.Append("<center><font size='4 px'; family='calibri'>");
                    //  nameeee = "<b style='font-size: 17px;font-family: initial;'>PROGRESS REPORT FOR THE SECOND SEMESTER EXAMINATION</b>";
                    sb.Append("<center><font size='4 px'; family='calibri'><b style='font-size: 17px;font-family: initial;'>PROGRESS REPORT FOR THE SECOND TERM EXAMINATION</b></font></center>");
                    // sb.Append("PROGRESS REPORT FOR THE SECOND SEMESTER EXAMINATION");
                    sb.Append("</font></center>");
                }
                else
                {
                    sb.Append("<center><font size='4 px'; family='calibri'>");
                    // nameeee = "<b style='font-size: 17px;font-family: initial;'>PROGRESS REPORT FOR THE SECOND SEMESTER EXAMINATION</b>";
                    sb.Append("<center><font size='4 px'; family='calibri'><b style='font-size: 17px;font-family: initial;'>ANNUAL PROGRESS REPORT</b></font></center>");
                    // sb.Append("PROGRESS REPORT FOR THE SECOND SEMESTER EXAMINATION");
                    sb.Append("</font></center>");
                }

                //  sb.Append("</table>");
                sb.Append("</div>");

                sb.Append("<div>");
                sb.Append("<table cellSpacing='0' cellPadding='2' style='font-size:11.0pt; font-family:Calibri; width:100%;'>");
                sb.Append("<tr>");
                sb.Append("<td style=' width:5%;background-color:grey;' class='rightborder'><b>STD.</b></td>");
                sb.Append("<td style=' width:5%;background-color:grey;' class='rightborder'><b>DIV.</b></td>");
                sb.Append("<td style=' width:7%;background-color:grey;'  class='rightborder'><b>ROLL NO.</b></td>");
                sb.Append("<td style=' width:8%;background-color:grey;' class='rightborder' ><b>G.R. NO.</b></td>");

                sb.Append("<td style=' width:8%;background-color:grey;' class='rightborder' ><b>STUDENT ID</b></td>");
                //sb.Append("<td style=' width:7%' class='rightborder' ><b>CODE</b></td>");
                sb.Append("<td style=' width:25%;background-color:grey;' class='rightborder'><b>STUDENT'S NAME</b></td>");
                sb.Append("<td style=' width:13%;background-color:grey;' class='rightborder'><b>ACADEMIC YEAR</b></td>");
                sb.Append("<td style=' width:13%;background-color:grey;' class='rightborder'><b>SECTION</b></td>");

                sb.Append("<td style=' width:12%;background-color:grey;' class='rightborder'><b>BIRTH DATE</b></td>");
                sb.Append("</tr>");
                sb.Append("<tr>");
                sb.Append("<td style=' width:5%' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["std"]).ToUpper() + "</td>");
                sb.Append("<td style=' width:5%' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["Division"]).ToUpper() + "</td>");
                sb.Append("<td style=' width:7%' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["RN"]).ToUpper() + "</td>");

                sb.Append("<td style=' width:8%' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["GRNumber"]).ToUpper() + "</td>");
                sb.Append("<td style=' width:8%' class='righttopborder'>" + Convert.ToString(UID1) + "</td>");
                //sb.Append("<td style=' width:7%' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["Student_Code"]).ToUpper() + "</td>");
                //sb.Append("<td style=' width:8%' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["UID"] == DBNull.Value ? "" : dtnew.Rows[0]["UID"]).ToUpper() + "</td>");
                sb.Append("<td style=' width:25%' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["Name"]).ToUpper() + "</td>");
                sb.Append("<td style=' width:13%' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["acadmicyear"]).ToUpper() + "</td>");
                sb.Append("<td style=' width:13%' class='righttopborder'>" + Convert.ToString(batchcode).ToUpper() + "</td>");
                sb.Append("<td style=' width:12%' class='topborder'>" + Convert.ToString(dtnew.Rows[0]["BirthDate"]) + "</td>");
                sb.Append("</tr>");
                sb.Append("</table>");
                sb.Append("</div>");
                sb.Append("<br/>");

                sb.Append("<div style='margin-top:0px;' >");
                sb.Append("<table cellSpacing='0'cellPadding='2' style='font-size:11.0pt; font-family:Calibri; width:100%;'>");

                sb.Append("<tr><td style='width:10%;background-color:grey;' align='center' class='topborder'>   </td><td style='width:10%;background-color:grey;' colspan='0' align='center' class='topborder'>      <b>   SEMESTER I  </b>     </td><td style='width:10%;;background-color:grey;' colspan='0' align='center' class='lefttopborder'>      <b>   SEMESTER II   </b>    </td><td style='width:45%;background-color:grey;' align='center' class='lefttopborder'>      <b>   DESCRIPTIVE REMARKS   </b>    </td><td style='width:10%;background-color:grey;' colspan='3' align='center' class='lefttopborder'>      <b>   ATTENDANCE   </b>    </td></tr>");
                //sb.Append("<tr>");
                //sb.Append("<td  style='width:10%;background-color:grey;'colspan='3' align='center' class='topborder'>      <b>   SEMESTER I  </b>     </td>");
                //sb.Append("<td  style='width:10%;;background-color:grey;'colspan='3' align='center' class='lefttopborder'>      <b>   SEMESTER II   </b>    </td>");
                //sb.Append("<td  style='width:10%;background-color:grey;'colspan='3' align='center' class='lefttopborder'>      <b>   ATTENDANCE   </b>    </td>");

                //sb.Append("</tr>");
                sb.Append("<tr>");
                sb.Append("<td class='topborder' style='width: 19%;font-size:10.0pt;background-color:grey;'>       <b>  SUBJECTS </b>    </td>");
                sb.Append("<td class='signborder' style='font-size:10.0pt;background-color:grey;'>     <b>  GRADES     </b> </td>");
                //sb.Append("<td class='signborder' style='font-size:10.0pt;background-color:grey;'> <b>   DESCRIPTIVE REMARKS   </b>  </td>");
                //sb.Append("<td class='signborder' style='font-size:10.0pt;background-color:grey;'>    <b>   SUBJECTS   </b>   </td>");
                sb.Append("<td class='signborder' style='font-size:10.0pt;background-color:grey;'>    <b>    GRADES  </b>   </td>");

                sb.Append("<td class='signborder' style='font-size:10.0pt;background-color:grey;'>  </td>");
                sb.Append("<td class='signborder' style='font-size:10.0pt;background-color:grey;'>   <b>  MONTH   </b>    </td>");
                sb.Append("<td class='signborder' style='font-size:10.0pt;background-color:grey;'>       <b> WORKING <BR/>DAYS  </b>    </td>");
                sb.Append("<td class='signborder' style='width:6%;font-size:10.0pt;background-color:grey;'>   <b>     PRESENT <BR/>DAYS      </b>   </td>");

                sb.Append("</tr>");

                string sql = string.Format(@"select distinct CAST (subjectcode AS varchar) subjectcode,title from tblcoursemaster where 
semester=4 and batchCode='{1}' and class_Name='{2}' order by CAST (subjectcode AS varchar) ", semester, batchid, standard);
                DataTable dtsubject = operation.GetTable4Command(sql);
                Int32 count = Convert.ToInt32(dtsubject.Rows.Count);
                DataView dvsubject = new DataView(dtsubject);
                Int32 totaldays = 0;
                DataView dvsubjectwise = new DataView();
                string days = "";
                string totalpresent = "";
                string attendance = "";
                Int32 countfemaxmarks = 0, countsemaxmarks = 0, countfesetotalmaxmarks = 0, countfemaxmarks1 = 0, countsemaxmarks1 = 0, countfesetotalmaxmarks1 = 0, counttotalfinal = 0;
                dtsubject = dvsubject.ToTable(true, "subjectcode", "title");
                for (var w = 0; w < 13; w++)
                {
                    if (count > w)
                        dvsubjectwise = new DataView(dtnew, "subjectcode='" + Convert.ToString(dtsubject.Rows[w][0]) + "'", "", DataViewRowState.CurrentRows);

                    DataTable dtsubwisemew = dvsubjectwise.ToTable();
                    if (dtsubwisemew != null && dtsubwisemew.Rows.Count > 0)
                    {
                        for (var z = 0; z < dtsubwisemew.Rows.Count; z++)
                        {
                            sb.Append("<tr>");
                            decimal femarks = 0, semarks = 0, femaxmarks = 0, semaxmarks = 0, fesetotalmarks = 0, fesetotalmaxmarks = 0;
                            decimal femarks1 = 0, semarks1 = 0, femaxmarks1 = 0, semaxmarks1 = 0, fesetotalmarks1 = 0, fesetotalmaxmarks1 = 0;
                            decimal totalfinal = 0, totalobtainfinal = 0;

                            femarks = (Convert.ToDecimal(Convert.ToDecimal(dtsubwisemew.Rows[z]["TotalStud1"].ToString() == "-" ? "0" : dtsubwisemew.Rows[z]["TotalStud1"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["TotalStud1"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["TotalStud1"])
                            ));
                            semarks = (Convert.ToDecimal(Convert.ToDecimal(dtsubwisemew.Rows[z]["TotalStud2"].ToString() == "-" ? "0" : dtsubwisemew.Rows[z]["TotalStud2"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["TotalStud2"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["TotalStud2"])
                            ));
                            femaxmarks = (Convert.ToDecimal(Convert.ToDecimal(dtsubwisemew.Rows[z]["TotalMax1"].ToString() == "-" ? "0" : dtsubwisemew.Rows[z]["TotalMax1"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["TotalMax1"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["TotalMax1"])
                                ));
                            semaxmarks = (Convert.ToDecimal(Convert.ToDecimal(dtsubwisemew.Rows[z]["TotalMax2"].ToString() == "-" ? "0" : dtsubwisemew.Rows[z]["TotalMax2"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["TotalMax2"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["TotalMax2"])
                            ));
                            femarks1 = (Convert.ToDecimal(Convert.ToDecimal(dtsubwisemew.Rows[z]["TotalStud11"].ToString() == "-" ? "0" : dtsubwisemew.Rows[z]["TotalStud11"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["TotalStud11"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["TotalStud11"])
                         ));
                            semarks1 = (Convert.ToDecimal(Convert.ToDecimal(dtsubwisemew.Rows[z]["TotalStud21"].ToString() == "-" ? "0" : dtsubwisemew.Rows[z]["TotalStud21"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["TotalStud21"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["TotalStud21"])
                       ));
                            femaxmarks1 = (Convert.ToDecimal(Convert.ToDecimal(dtsubwisemew.Rows[z]["TotalMax11"].ToString() == "-" ? "0" : dtsubwisemew.Rows[z]["TotalMax11"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["TotalMax11"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["TotalMax11"])
                              ));
                            semaxmarks1 = (Convert.ToDecimal(Convert.ToDecimal(dtsubwisemew.Rows[z]["TotalMax21"].ToString() == "-" ? "0" : dtsubwisemew.Rows[z]["TotalMax21"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["TotalMax21"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["TotalMax21"])
                     ));
                            fesetotalmarks = femarks + semarks;
                            fesetotalmaxmarks = femaxmarks + semaxmarks;
                            fesetotalmarks1 = femarks1 + semarks1;
                            fesetotalmaxmarks1 = femaxmarks1 + semaxmarks1;
                            totalfinal = Convert.ToDecimal((fesetotalmaxmarks + fesetotalmaxmarks1) / 2);
                            totalobtainfinal = Convert.ToDecimal((fesetotalmarks + fesetotalmarks1) / 2);

                            string presentday = "";

                            for (i = 1; i < 18; i++)
                            {
                                switch (i)
                                {
                                    case 7:
                                        #region
                                        if (w == 0)
                                        {
                                            sb.Append("<td style='width:5%; ' class='signborder'>JUN</td>");
                                            string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails where acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
                                            if (attendance_type == "9")
                                            {
                                                totalpresent = string.Format(@"select count(present) from tblstudentattendencedetails where day_status=1 and attendencemonth='June' and acadmic_year={0} and studentcode={1} and Present='P'", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));


                                            }
                                            else
                                            {
                                                totalpresent = string.Format(@"select present from tblstudentattendencedetailsMonthly where  attendencemonth=6 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                            }
                                            attendance = operation.ExecuteScalar4Command(totalpresent);
                                            if (attendance == "")
                                            {
                                                attendance = "0";
                                            }


                                            string sql1 = "";
                                            if (attendance_type == "9")
                                            {
                                                sql1 = string.Format(@"select count(distinct attendencedate) from tblstudentattendencedetails where attendencemonth='June' and day_status=1
and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}'", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]));
                                            }
                                            else
                                            {
                                                sql1 = string.Format(@"select jun from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                            }
                                            days = operation.ExecuteScalar4Command(sql1);
                                            totaldays = totaldays + (Convert.ToInt32(days));
                                            sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
                                            sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                        }
                                        else if (w == 1)
                                        {
                                            sb.Append("<td class='signborder'>JUL</td>");
                                            string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails where acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
                                            if (attendance_type == "9")
                                            {
                                                totalpresent = string.Format(@"select count(present) from tblstudentattendencedetails where day_status=1 and attendencemonth='July' and acadmic_year={0} and studentcode={1} and Present='P'", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));

                                            }
                                            else
                                            {
                                                totalpresent = string.Format(@"select present from tblstudentattendencedetailsMonthly where  attendencemonth=7 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                            }
                                            attendance = operation.ExecuteScalar4Command(totalpresent);
                                            if (attendance == "")
                                            {
                                                attendance = "0";
                                            }

                                            string sql1 = "";
                                            if (attendance_type == "9")
                                            {
                                                sql1 = string.Format(@"select count(distinct attendencedate) from tblstudentattendencedetails where attendencemonth='July' and day_status=1
and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}'", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]));
                                            }
                                            else
                                            {
                                                sql1 = string.Format(@"select July from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                            }
                                            days = operation.ExecuteScalar4Command(sql1);
                                            totaldays = totaldays + (Convert.ToInt32(days));
                                            sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
                                            sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                        }
                                        else if (w == 2)
                                        {
                                            sb.Append("<td class='signborder'>AUG</td>");
                                            string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails where acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
                                            string sql1 = "";
                                            if (attendance_type == "9")
                                            {
                                                totalpresent = string.Format(@"select count(present) from tblstudentattendencedetails where day_status=1 and attendencemonth='August' and acadmic_year={0} and studentcode={1} and Present='P'", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));


                                            }
                                            else
                                            {
                                                totalpresent = string.Format(@"select present from tblstudentattendencedetailsMonthly where  attendencemonth=8 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                            }

                                            attendance = operation.ExecuteScalar4Command(totalpresent);
                                            if (attendance == "")
                                            {
                                                attendance = "0";
                                            }

                                            if (attendance_type == "9")
                                            {
                                                sql1 = string.Format(@"select count(distinct attendencedate) from tblstudentattendencedetails where attendencemonth='August' and day_status=1
and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}'", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]));
                                            }
                                            else
                                            {
                                                sql1 = string.Format(@"select aug from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                            }
                                            days = operation.ExecuteScalar4Command(sql1);
                                            totaldays = totaldays + (Convert.ToInt32(days));
                                            sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
                                            sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                        }
                                        else if (w == 3)
                                        {
                                            sb.Append("<td class='signborder'>SEP</td>");
                                            string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails where acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
                                            if (attendance_type == "9")
                                            {
                                                totalpresent = string.Format(@"select count(present) from tblstudentattendencedetails where day_status=1 and attendencemonth='September' and acadmic_year={0} and studentcode={1} and Present='P'", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));

                                            }
                                            else
                                            {
                                                totalpresent = string.Format(@"select present from tblstudentattendencedetailsMonthly where  attendencemonth=9 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                            }
                                            attendance = operation.ExecuteScalar4Command(totalpresent);
                                            if (attendance == "")
                                            {
                                                attendance = "0";
                                            }

                                            string sql1 = "";
                                            if (attendance_type == "9")
                                            {
                                                sql1 = string.Format(@"select count(distinct attendencedate) from tblstudentattendencedetails where attendencemonth='September' and day_status=1
and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}'", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]));
                                            }
                                            else
                                            {
                                                sql1 = string.Format(@"select sep from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                            }
                                            days = operation.ExecuteScalar4Command(sql1);
                                            totaldays = totaldays + (Convert.ToInt32(days));
                                            sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
                                            sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                        }
                                        else if (w == 4)
                                        {
                                            sb.Append("<td class='signborder'>OCT</td>");
                                            string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails where acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
                                            if (attendance_type == "9")
                                            {
                                                totalpresent = string.Format(@"select count(present) from tblstudentattendencedetails where day_status=1 and attendencemonth='October' and acadmic_year={0} and studentcode={1} and Present='P'", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));

                                            }
                                            else
                                            {
                                                totalpresent = string.Format(@"select present from tblstudentattendencedetailsMonthly where  attendencemonth=10 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                            }

                                            attendance = operation.ExecuteScalar4Command(totalpresent);
                                            if (attendance == "")
                                            {
                                                attendance = "0";
                                            }

                                            string sql1 = "";
                                            if (attendance_type == "9")
                                            {
                                                sql1 = string.Format(@"select count(distinct attendencedate) from tblstudentattendencedetails where attendencemonth='October' and day_status=1
and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}'", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]));

                                            }
                                            else
                                            {
                                                sql1 = string.Format(@"select oct from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                            }
                                            days = operation.ExecuteScalar4Command(sql1);
                                            totaldays = totaldays + (Convert.ToInt32(days));
                                            sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
                                            sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                        }

                                        //                                         if (i == 6)
                                        //                                         {

                                        //                                             string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails"));
                                        //                                             if (attendance_type != "10")
                                        //                                             {
                                        //                                                 totalpresent = string.Format(@"select count(present) Attendance from tblstudentattendencedetails where dracadmic_year={0} and studentcode={1} and Present !='A'", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));

                                        //                                             }
                                        //                                             else
                                        //                                             {
                                        //                                                 totalpresent = string.Format(@"select sum(convert(int,present))present from tblstudentattendencedetails where acadmic_year={0} and 
                                        //studentcode={1} and attendencemonth between 6 and 10 ", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);

                                        //                                             }
                                        //                                             attendance = operation.ExecuteScalar4Command(totalpresent);
                                        //                                             //sb.Append("<td class='signborder'><b>TOTAL</b></td>");
                                        //                                             //sb.Append("<td class='signborder'>" + Convert.ToString(attendance) + "</td>");
                                        //                                             //sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(totaldays) + "</td>");

                                        //                                             //else if (w == 7)
                                        //                                             //{
                                        //                                             //    sb.Append("<td colspan='3' class='lefttopborder' style='text-align:left; width:20%'>Height in feet and inches:  " + Convert.ToString(dtnew.Rows[0]["height"]).ToUpper() + "</td>");
                                        //                                             //}
                                        //                                             //else if (w == 8)
                                        //                                             //{
                                        //                                             //    sb.Append("<td colspan='3' class='lefttopborder' style='text-align:left;'>Weight in kg : " + Convert.ToString(dtnew.Rows[0]["weight"]).ToUpper() + "</td>");
                                        //                                             //}
                                        //                                             //else if (w == 9)
                                        //                                             //{
                                        //                                             //    sb.Append("<td class='signborder' colspan='3'>&nbsp;</td>");
                                        //                                             //}
                                        //                                             //else
                                        //                                             //{
                                        //                                             //    sb.Append("<td class='signborder'>&nbsp;</td>");
                                        //                                             //    sb.Append("<td class='signborder'>&nbsp;</td>");
                                        //                                             //    sb.Append("<td style='width:5%;' class='signborder'>-</td>");
                                        //                                             //}

                                        //                                         }
                                        if (w == 5)
                                        {
                                            sb.Append("<td style='width:5%; ' class='signborder'>NOV</td>");
                                            string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails where acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
                                            if (attendance_type == "9")
                                            {
                                                totalpresent = string.Format(@"select count(present) from tblstudentattendencedetails where day_status=1 and attendencemonth='November' and acadmic_year={0} and studentcode={1} and Present='P'", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));

                                            }
                                            else
                                            {
                                                totalpresent = string.Format(@"select present from tblstudentattendencedetailsMonthly where  attendencemonth=11 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                            }
                                            attendance = operation.ExecuteScalar4Command(totalpresent);
                                            if (attendance == "")
                                            {
                                                attendance = "0";
                                            }

                                            string sql1 = "";
                                            if (attendance_type == "9")
                                            {
                                                sql1 = string.Format(@"select count(distinct attendencedate) from tblstudentattendencedetails where attendencemonth='November' and day_status=1
and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}'", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]));

                                            }
                                            else
                                            {
                                                sql1 = string.Format(@"select nov from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                            }
                                            days = operation.ExecuteScalar4Command(sql1);
                                            totaldays = totaldays + (Convert.ToInt32(days));
                                            sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
                                            sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                        }
                                        else if (w == 6)
                                        {
                                            sb.Append("<td style='width:5%;' class='signborder'>DEC</td>");
                                            string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails where acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
                                            if (attendance_type == "9")
                                            {
                                                totalpresent = string.Format(@"select count(present) from tblstudentattendencedetails where day_status=1 and attendencemonth='December' and acadmic_year={0} and studentcode={1} and Present='P'", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));

                                            }
                                            else
                                            {
                                                totalpresent = string.Format(@"select present from tblstudentattendencedetailsMonthly where  attendencemonth=12 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                            }
                                            attendance = operation.ExecuteScalar4Command(totalpresent);
                                            if (attendance == "")
                                            {
                                                attendance = "0";
                                            }


                                            string sql1 = "";
                                            if (attendance_type == "9")
                                            {
                                                sql1 = string.Format(@"select count(distinct attendencedate) from tblstudentattendencedetails where attendencemonth='December' and day_status=1
and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}'", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]));
                                            }
                                            else
                                            {
                                                sql1 = string.Format(@"select dec from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                            }
                                            days = operation.ExecuteScalar4Command(sql1);
                                            totaldays = totaldays + (Convert.ToInt32(days));
                                            sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
                                            sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                        }
                                        else if (w == 7)
                                        {
                                            sb.Append("<td style='width:5%;' class='signborder'>JAN</td>");
                                            string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails where acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
                                            if (attendance_type == "9")
                                            {
                                                totalpresent = string.Format(@"select count(present) from tblstudentattendencedetails where day_status=1 and attendencemonth='January' and acadmic_year={0} and studentcode={1} and Present='P'", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));

                                            }
                                            else
                                            {
                                                totalpresent = string.Format(@"select present from tblstudentattendencedetailsMonthly where  attendencemonth=1 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                            }
                                            attendance = operation.ExecuteScalar4Command(totalpresent);
                                            if (attendance == "")
                                            {
                                                attendance = "0";
                                            }


                                            string sql1 = "";
                                            if (attendance_type == "9")
                                            {
                                                sql1 = string.Format(@"select count(distinct attendencedate) from tblstudentattendencedetails where attendencemonth='January' and day_status=1
and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}'", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]));
                                            }
                                            else
                                            {
                                                sql1 = string.Format(@"select jan from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                            }
                                            days = operation.ExecuteScalar4Command(sql1);
                                            totaldays = totaldays + (Convert.ToInt32(days));
                                            sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
                                            sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                        }
                                        else if (w == 8)
                                        {
                                            sb.Append("<td style='width:5%;' class='signborder'>FEB</td>");
                                            string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails where acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
                                            if (attendance_type == "9")
                                            {
                                                totalpresent = string.Format(@"select count(present) from tblstudentattendencedetails where day_status=1 and attendencemonth='February' and acadmic_year={0} and studentcode={1} and Present='P'", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));


                                            }
                                            else
                                            {
                                                totalpresent = string.Format(@"select present from tblstudentattendencedetailsMonthly where  attendencemonth=2 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                            }
                                            attendance = operation.ExecuteScalar4Command(totalpresent);
                                            if (attendance == "")
                                            {
                                                attendance = "0";
                                            }


                                            string sql1 = "";
                                            if (attendance_type == "9")
                                            {
                                                sql1 = string.Format(@"select count(distinct attendencedate) from tblstudentattendencedetails where attendencemonth='February' and day_status=1
and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}'", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]));

                                            }
                                            else
                                            {
                                                sql1 = string.Format(@"select feb from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                            }
                                            days = operation.ExecuteScalar4Command(sql1);
                                            totaldays = totaldays + (Convert.ToInt32(days));
                                            sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
                                            sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                        }
                                        else if (w == 9)
                                        {
                                            sb.Append("<td style='width:5%; ' class='signborder'>MAR</td>");
                                            string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails where acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
                                            if (attendance_type == "9")
                                            {
                                                totalpresent = string.Format(@"select count(present) from tblstudentattendencedetails where day_status=1 and attendencemonth='March' and acadmic_year={0} and studentcode={1} and Present='P'", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));

                                            }
                                            else
                                            {
                                                totalpresent = string.Format(@"select present from tblstudentattendencedetailsMonthly where  attendencemonth=3 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                            }
                                            attendance = operation.ExecuteScalar4Command(totalpresent);
                                            if (attendance == "")
                                            {
                                                attendance = "0";
                                            }


                                            string sql1 = "";
                                            if (attendance_type == "9")
                                            {
                                                sql1 = string.Format(@"select count(distinct attendencedate) from tblstudentattendencedetails where attendencemonth='March' and day_status=1
and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}'", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]));
                                            }
                                            else
                                            {
                                                sql1 = string.Format(@"select march from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                            }
                                            days = operation.ExecuteScalar4Command(sql1);
                                            totaldays = totaldays + (Convert.ToInt32(days));
                                            sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
                                            sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                        }
                                        else if (w == 10)
                                        {
                                            sb.Append("<td style='width:5%; ' class='signborder'>APR</td>");
                                            string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails where acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
                                            if (attendance_type == "9")
                                            {
                                                totalpresent = string.Format(@"select count(present) from tblstudentattendencedetails where day_status=1 and attendencemonth='April' and acadmic_year={0} and studentcode={1} and Present='P'", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));

                                            }
                                            else
                                            {
                                                totalpresent = string.Format(@"select present from tblstudentattendencedetailsMonthly where  attendencemonth=4 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                            }
                                            attendance = operation.ExecuteScalar4Command(totalpresent);
                                            if (attendance == "")
                                            {
                                                attendance = "0";
                                            }

                                            string sql1 = "";
                                            if (attendance_type == "9")
                                            {

                                                sql1 = string.Format(@"select count(distinct attendencedate) from tblstudentattendencedetails where attendencemonth='April' and day_status=1
and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}'", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]));
                                            }
                                            else
                                            {
                                                sql1 = string.Format(@"select april from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                            }
                                            days = operation.ExecuteScalar4Command(sql1);
                                            totaldays = totaldays + (Convert.ToInt32(days));
                                            sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
                                            sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                        }


                                        if (w == 11)
                                        {
                                            sb.Append("<td style='width:5%;' class='signborder'></td>");
                                            sb.Append("<td style='width:5%;' class='signborder'></td>");
                                            sb.Append("<td style='width:5%;' class='signborder'></td>");

                                        }



                                        if (w == 12)
                                        {
                                            string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails where acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
                                            if (attendance_type == "9")
                                            {
                                                totalpresent = string.Format(@"select count(present) Attendance from tblstudentattendencedetails where day_status=1 and acadmic_year={0} and studentcode={1} and Present='P'", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));
                                            }
                                            else
                                            {
                                                totalpresent = string.Format(@"select sum(convert(int,present))present from tblstudentattendencedetailsMonthly where acadmic_year={0} and 
studentcode={1} ", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);

                                            }
                                            attendance = operation.ExecuteScalar4Command(totalpresent);
                                            sb.Append("<td class='signborder'><b>TOTAL</b></td>");

                                            sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(totaldays) + "</td>");
                                            sb.Append("<td class='signborder'>" + Convert.ToString(attendance) + "</td>");

                                        }

                                        //else if (w == 7)
                                        //{
                                        //    sb.Append("<td colspan='3' class='lefttopborder' style='text-align:right; width:20%'>Height in feet and inches:  " + Convert.ToString(dtnew.Rows[0]["height"]).ToUpper() + "</td>");
                                        //}
                                        //else if (w == 8)
                                        //{
                                        //    sb.Append("<td colspan='3' class='lefttopborder' style='text-align:right;'>Weight in kg : " + Convert.ToString(dtnew.Rows[0]["weight"]).ToUpper() + "</td>");
                                        //}
                                        //else if (w == 9)
                                        //{
                                        //    sb.Append("<td class='signborder' colspan='3'>&nbsp;</td>");
                                        //}
                                        //else
                                        //{
                                        //    sb.Append("<td class='signborder'>&nbsp;</td>");
                                        //    sb.Append("<td class='signborder'>&nbsp;</td>");
                                        //    sb.Append("<td style='width:5%;' class='signborder'>-</td>");
                                        //}

                                        #endregion

                                        break;
                                    case 1:
                                        if (count > w)
                                            sb.Append("<td style='text-align:left; ' class='signborder'>&nbsp;&nbsp;" + Convert.ToString(dtsubwisemew.Rows[z]["subjecttitle"]) + "</td>");
                                        //else if (w == 11)
                                        //{
                                        //    sb.Append("<td style='text-align:left; ' class='signborder'>&nbsp;TOTAL</td>");
                                        //}
                                        else
                                        {
                                            sb.Append("<td class='signborder'>-</td>");
                                        }
                                        break;


                                    case 2:
                                        string finalgradeobtain = "";
                                        string finalgradestotal = "";
                                        decimal finalgradeobtain1 = 0;
                                        decimal finalgradestotal1 = 0;
                                        if (count > w)
                                        {
                                            string fesetotalgrade = Getgradeandpoints(fesetotalmarks, fesetotalmaxmarks, 0);
                                            sb.Append("<td class='signborder'>" + Convert.ToString(fesetotalgrade) + "</td>");
                                        }
                                        else if (w == 11)
                                        {
                                            finalgradeobtain = operation.ExecuteScalar4Command(string.Format(@"select isnull(sum( convert(int,replace(Marks ,'NA',' '))),0)
from tblstudentMarksDetails where class_id=ltrim(rtrim('{0}'))  and division='{1}'  and StudentCode={2} and acadmic_year={3} and semester in(1,3)", dtnew.Rows[0]["Batch_for"], dtnew.Rows[0]["Division"], dtnew.Rows[0]["Student_Code"], Convert.ToInt32(HttpContext.Current.Session["Year"])));

                                            finalgradestotal = operation.ExecuteScalar4Command(string.Format(@" select sum(isnull(convert(int,replace(MaxMarks,'NA','')),0)) from tblcoursemaster 
    where class_name=ltrim(rtrim('{0}')) and acadmic_year={1} and semester in(1,3)", dtnew.Rows[0]["Batch_for"], Convert.ToInt32(HttpContext.Current.Session["Year"])));

                                            finalgradestotal1 = Convert.ToDecimal(finalgradestotal);
                                            finalgradeobtain1 = Convert.ToDecimal(finalgradeobtain);

                                            //string gradepointssem1 = Getgradeandpoints(finalgradestotal1, finalgradeobtain1,0);
                                            string gradepointssem1 = Getgradeandpoints(finalgradeobtain1, finalgradestotal1, 0);
                                            sb.Append("<td style='text-align:center; ' class='signborder'>" + Convert.ToString(gradepointssem1) + "</td>");
                                        }
                                        else
                                        {
                                            sb.Append("<td class='signborder'></td>");
                                        }
                                        break;
                                    case 3:
                                        if (w == 0)
                                        {
                                            // sb.Append("<td class='signborder'><b>REMARKABLE PROGRESS</b></td>");
                                        }
                                        else if (w == 4)
                                        {
                                            // sb.Append("<td class='signborder'> <b>INTEREST/HOBBIES </b></td>");
                                        }
                                        else if (w == 8)
                                        {
                                            // sb.Append("<td class='signborder'><b>IMPROVEMENT NEEDED</b></td>");
                                        }
                                        else
                                        {
                                            // sb.Append("<td class='signborder'></td>");
                                        }
                                        break;
                                    case 4:
                                        if (count > w) { }
                                        // sb.Append("<td style='text-align:left; ' class='signborder'>&nbsp;&nbsp;" + Convert.ToString(dtsubwisemew.Rows[z]["subjecttitle"]) + "</td>");
                                        else if (w == 11)
                                        {
                                            // sb.Append("<td style='text-align:left; ' class='signborder'>&nbsp;&nbsp; TOTAL</td>");
                                        }
                                        else
                                        {
                                            // sb.Append("<td class='signborder'></td>");
                                        }
                                        break;

                                    case 5:
                                        string finalgradeobtainsem2 = "";
                                        string finalgradestotalsem2 = "";
                                        decimal finalgradeobtain1sem2 = 0;
                                        decimal finalgradestotal1sem2 = 0;

                                        if (count > w)
                                        {
                                            if (fesetotalmarks1 == 0)
                                                sb.Append("<td class='signborder'></td>");
                                            else
                                            {
                                                string segrade1 = Getgradeandpoints(fesetotalmarks1, fesetotalmaxmarks1, 0);
                                                sb.Append("<td class='signborder'>" + Convert.ToString(segrade1) + "</td>");
                                            }
                                        }
                                        else if (w == 12)
                                        {
                                            finalgradeobtainsem2 = operation.ExecuteScalar4Command(string.Format(@"select isnull(sum( convert(int,replace(Marks ,'NA',' '))),0)
from tblstudentMarksDetails where class_id=ltrim(rtrim('{0}'))  and division='{1}'  and StudentCode={2} and acadmic_year={3} and semester in(2,4)", dtnew.Rows[0]["Batch_for"], dtnew.Rows[0]["Division"], dtnew.Rows[0]["Student_Code"], Convert.ToInt32(HttpContext.Current.Session["Year"])));

                                            finalgradestotalsem2 = operation.ExecuteScalar4Command(string.Format(@" select sum(isnull(convert(int,replace(MaxMarks,'NA','')),0)) from tblcoursemaster 
                                                 where class_name=ltrim(rtrim('{0}')) and acadmic_year={1} and semester in(2,4)", dtnew.Rows[0]["Batch_for"], Convert.ToInt32(HttpContext.Current.Session["Year"])));

                                            finalgradestotal1sem2 = Convert.ToDecimal(finalgradestotalsem2);
                                            finalgradeobtain1sem2 = Convert.ToDecimal(finalgradeobtainsem2);
                                            //string gradepointssem2 = Getgradeandpoints(finalgradestotal1sem2, finalgradeobtain1sem2, 0);
                                            string gradepointssem2 = Getgradeandpoints(finalgradeobtain1sem2, finalgradestotal1sem2, 0);
                                            sb.Append("<td style='text-align:center; ' class='signborder'>" + Convert.ToString(gradepointssem2) + "</td>");
                                        }
                                        else
                                        {
                                            sb.Append("<td class='signborder'></td>");
                                        }
                                        break;

                                    case 6:
                                        if (w == 0)
                                        {
                                            sb.Append("<td class='signborder'><b>SPECIAL PROGRESS</b></td>");
                                        }
                                        else if (w ==4 )
                                        {
                                            sb.Append("<td class='signborder'> <b>INTEREST/HOBBIES </b></td>");
                                        }
                                        else if (w == 8)
                                        {
                                            sb.Append("<td class='signborder'><b>IMPROVEMENT NEEDED</b></td>");
                                        }

                                        else if (w == 1)
                                        {
                                            if (DTRemakrs.Rows.Count > 0)
                                            {
                                                sb.Append("<td class='leftborder' >" + Convert.ToString(DTRemakrs.Rows[0]["specialprogress"]) + "</td>");
                                            }
                                            else
                                            {
                                                sb.Append("<td class='leftborder' >&emsp;</td>");
                                            }
                                        }

                                        else if (w == 9)
                                        {
                                            if (DTRemakrs.Rows.Count > 0)
                                            {
                                                sb.Append("<td class='leftborder' >" + Convert.ToString(DTRemakrs.Rows[0]["improvement"]) + "</td>");
                                            }
                                            else
                                            {
                                                sb.Append("<td class='leftborder' >&emsp;</td>");
                                            }
                                        }
                                        else if (w == 5)
                                        {


                                            if (DTRemakrs.Rows.Count > 0)
                                            {
                                                sb.Append("<td class='leftborder'>" + Convert.ToString(DTRemakrs.Rows[0]["interesthobbies"]) + "</td>");
                                            }
                                            else
                                            {
                                                sb.Append("<td class='leftborder' >&emsp;</td>");
                                            }
                                        }



                                        else
                                        {
                                            sb.Append("<td class='leftborder'></td>");
                                        }
                                        break;
                                }//switch

                            }//for i
                            sb.Append("</tr>");
                        }//for z
                    }//dvsubjecf
                    else
                    {
                        sb.Append("<tr>");
                        sb.Append("<td style='text-align:left' class='startborder'>&nbsp;&nbsp;" + Convert.ToString(dtsubject.Rows[w][1]) + "</td>");
                        sb.Append("<td class='signborder'>-</td>"); sb.Append("<td class='signborder'>-</td>");
                        sb.Append("<td class='signborder'>-</td>"); sb.Append("<td class='signborder'>-</td>");
                        sb.Append("<td class='signborder'>-</td>"); sb.Append("<td class='signborder'>-</td>");
                        if (w == 0)
                            sb.Append("<td class='signborder'><b>SPECIAL PROGRESS</b></td>");
                        else if (w == 3)
                            sb.Append("<td class='signborder'> <b>INTEREST/HOBBIES </b></td>");
                        else if (w == 6)
                            sb.Append("<td class='signborder'><b>IMPROVEMENT NEEDED</b></td>");
                        else
                            sb.Append("<td class='leftborder'>&nbsp;</td>");

                        if (semester == "1" || semester == "3")
                        {
                            if (w == 0)
                            {
                                sb.Append("<td style='width:5%; ' class='signborder'>JUN</td>");
                                string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails where acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
                                if (attendance_type != "10")
                                {
                                    totalpresent = string.Format(@"select count(present) from tblstudentattendencedetails where attendencemonth='June' and acadmic_year={0} and studentcode={1} and Present !='A'", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));

                                }
                                else
                                {
                                    totalpresent = string.Format(@"select present from tblstudentattendencedetails where  attendencemonth=6 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                }


                                attendance = operation.ExecuteScalar4Command(totalpresent);
                                if (attendance == "" || attendance == null)
                                {
                                    attendance = "0";
                                }
                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                string sql1 = "";
                                if (attendance_type != "10")
                                {
                                    sql1 = string.Format(@"select count(distinct attendencedate) from tblstudentattendencedetails where attendencemonth='June' 
and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}'", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]));
                                }
                                else
                                {
                                    sql1 = string.Format(@"select june from tblWorkingDayMaster where batch_code={0} and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                }
                                days = operation.ExecuteScalar4Command(sql1);
                                totaldays = totaldays + (Convert.ToInt32(days == "" ? "0" : days));
                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
                            }
                            else if (w == 1)
                            {
                                string sql1 = "";
                                sb.Append("<td class='signborder'>JUL</td>");
                                string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails where acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
                                if (attendance_type != "10")
                                {
                                    totalpresent = string.Format(@"select count(present) from tblstudentattendencedetails where attendencemonth='July' and acadmic_year={0} and studentcode={1} and Present !='A'", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));

                                }
                                else
                                {
                                    totalpresent = string.Format(@"select present from tblstudentattendencedetails where  attendencemonth=7 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                }


                                attendance = operation.ExecuteScalar4Command(totalpresent);
                                if (attendance == "" || attendance == null)
                                {
                                    attendance = "0";
                                }
                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                if (attendance_type != "10")
                                {
                                    sql1 = string.Format(@"select count(distinct attendencedate) from tblstudentattendencedetails where attendencemonth='July' 
and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}'", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]));
                                }
                                else
                                {
                                    sql1 = string.Format(@"select July from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                }
                                days = operation.ExecuteScalar4Command(sql1);
                                totaldays = totaldays + (Convert.ToInt32(days == "" ? "0" : days));
                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
                            }
                            else if (w == 2)
                            {
                                string sql1 = "";
                                sb.Append("<td class='signborder'>AUG</td>");
                                string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails where acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
                                if (attendance_type != "10")
                                {
                                    totalpresent = string.Format(@"select count(present) from tblstudentattendencedetails where attendencemonth='August' and acadmic_year={0} and studentcode={1} and Present !='A'", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));

                                }
                                else
                                {
                                    totalpresent = string.Format(@"select present from tblstudentattendencedetails where  attendencemonth=8 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                }


                                attendance = operation.ExecuteScalar4Command(totalpresent);
                                if (attendance == "" || attendance == null)
                                {
                                    attendance = "0";
                                }
                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                if (attendance_type != "10")
                                {
                                    sql1 = string.Format(@"select count(distinct attendencedate) from tblstudentattendencedetails where attendencemonth='August'
and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}'", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]));
                                }
                                else
                                {
                                    sql1 = string.Format(@"select aug from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                }
                                days = operation.ExecuteScalar4Command(sql1);
                                totaldays = totaldays + (Convert.ToInt32(days == "" ? "0" : days));
                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
                            }
                            else if (w == 3)
                            {
                                string sql1 = "";
                                sb.Append("<td class='signborder'>SEP</td>");
                                string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails where acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
                                if (attendance_type != "10")
                                {
                                    totalpresent = string.Format(@"select count(present) from tblstudentattendencedetails where attendencemonth='September' and acadmic_year={0} and studentcode={1} and Present !='A'", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));

                                }
                                else
                                {
                                    totalpresent = string.Format(@"select present from tblstudentattendencedetails where  attendencemonth=9 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                }


                                attendance = operation.ExecuteScalar4Command(totalpresent);
                                if (attendance == "" || attendance == null)
                                {
                                    attendance = "0";
                                }
                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                if (attendance_type != "10")
                                {
                                    sql1 = string.Format(@"select count(distinct attendencedate) from tblstudentattendencedetails where attendencemonth='September'
and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}'", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]));
                                }
                                else
                                {
                                    sql1 = string.Format(@"select sep from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                }
                                days = operation.ExecuteScalar4Command(sql1);
                                totaldays = totaldays + (Convert.ToInt32(days == "" ? "0" : days));
                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
                            }
                            else if (w == 4)
                            {
                                string sql1 = "";
                                sb.Append("<td class='signborder'>OCT</td>");
                                string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails where acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
                                if (attendance_type != "10")
                                {
                                    totalpresent = string.Format(@"select count(present) from tblstudentattendencedetails where attendencemonth='October' and acadmic_year={0} and studentcode={1} and Present !='A'", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));

                                }
                                else
                                {
                                    totalpresent = string.Format(@"select present from tblstudentattendencedetails where  attendencemonth=10 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                }


                                attendance = operation.ExecuteScalar4Command(totalpresent);
                                if (attendance == "" || attendance == null)
                                {
                                    attendance = "0";
                                }
                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                if (attendance_type != "10")
                                {
                                    sql1 = string.Format(@"select count(distinct attendencedate) from tblstudentattendencedetails where attendencemonth='October' 
and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}'", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]));
                                }
                                else
                                {
                                    sql1 = string.Format(@"select oct from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                }
                                days = operation.ExecuteScalar4Command(sql1);
                                totaldays = totaldays + (Convert.ToInt32(days == "" ? "0" : days));
                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
                            }
                            else if (w == 6)
                            {
                                string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails where acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
                                if (attendance_type != "10")
                                {
                                    totalpresent = string.Format(@"select count(present) Attendance from tblstudentattendencedetails where acadmic_year={0} and studentcode={1} and Present !='A'", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));

                                }
                                else
                                {
                                    totalpresent = string.Format(@"select sum(convert(int,present))present from tblstudentattendencedetails where acadmic_year={0} and 
studentcode={1} and attendencemonth between 6 and 10 ", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);

                                }
                                attendance = operation.ExecuteScalar4Command(totalpresent);
                                if (attendance == "" || attendance == null)
                                {
                                    attendance = "0";
                                }
                                //totalpresent = string.Format(@"select count(present) Attendance from tblstudentattendencedetails where dracadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));
                                //attendance = operation.ExecuteScalar4Command(totalpresent);
                                sb.Append("<td class='signborder'><b>TOTAL</b></td>");
                                sb.Append("<td class='signborder'>" + Convert.ToString(attendance) + "</td>");
                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(totaldays) + "</td>");
                            }
                            else if (w == 7)
                            {
                                // sb.Append("<td colspan='3' class='lefttopborder' style='text-align:right; width:20%'>Height in feet and inches:  </td>");
                                //sb.Append("<td colspan='3' class='lefttopborder' style='text-align:right; width:20%'>Height in feet and inches:  " + Convert.ToString(dtnew.Rows[0]["height"]).ToUpper() + "</td>");
                            }
                            else if (w == 8)
                            {
                                // sb.Append("<td colspan='3' class='lefttopborder' style='text-align:right;'>Weight in kg :</td>");
                                // sb.Append("<td colspan='3' class='lefttopborder' style='text-align:right;'>Weight in kg : " + Convert.ToString(dtnew.Rows[0]["weight"]).ToUpper() + "</td>");
                            }
                            else if (w == 9)
                            {
                                sb.Append("<td class='signborder' colspan='3'>&nbsp;</td>");
                            }
                            else
                            {
                                sb.Append("<td class='signborder'>&nbsp;</td>");
                                sb.Append("<td class='signborder'>&nbsp;</td>");
                                sb.Append("<td style='width:5%;' class='signborder'>&nbsp;</td>");
                            }
                        }
                        else if (semester == "2" || semester == "4")
                        {

                            if (w == 0)
                            {
                                sb.Append("<td style='width:5%;' class='signborder'>NOV</td>");
                                string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails where acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
                                if (attendance_type != "10")
                                {
                                    totalpresent = string.Format(@"select count(present) from tblstudentattendencedetails where attendencemonth='November' and acadmic_year={0} and studentcode={1} and Present !='A'", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));

                                }
                                else
                                {
                                    totalpresent = string.Format(@"select present from tblstudentattendencedetails where  attendencemonth=11 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                }

                                attendance = operation.ExecuteScalar4Command(totalpresent);
                                if (attendance == "" || attendance == null)
                                {
                                    attendance = "0";
                                }
                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                string sql1 = "";
                                if (attendance_type != "10")
                                {
                                    sql1 = string.Format(@"select count(distinct attendencedate) from tblstudentattendencedetails where attendencemonth='November' 
and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}'", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]));
                                }
                                else
                                {
                                    sql1 = string.Format(@"select nov from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                }
                                days = operation.ExecuteScalar4Command(sql1);
                                totaldays = totaldays + (Convert.ToInt32(days == "" ? "0" : days));
                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
                            }
                            else if (w == 1)
                            {
                                sb.Append("<td style='width:5%;' class='signborder'>DEC</td>");
                                string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails where acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
                                if (attendance_type != "10")
                                {
                                    totalpresent = string.Format(@"select count(present) from tblstudentattendencedetails where attendencemonth='December' and acadmic_year={0} and studentcode={1} and Present !='A'", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));

                                }
                                else
                                {
                                    totalpresent = string.Format(@"select present from tblstudentattendencedetails where  attendencemonth=12 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                }


                                attendance = operation.ExecuteScalar4Command(totalpresent);
                                if (attendance == "" || attendance == null)
                                {
                                    attendance = "0";
                                }
                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                string sql1 = "";
                                if (attendance_type != "10")
                                {
                                    sql1 = string.Format(@"select count(distinct attendencedate) from tblstudentattendencedetails where attendencemonth='December' 
and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}'", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]));
                                }
                                else
                                {
                                    sql1 = string.Format(@"select dec from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                }
                                days = operation.ExecuteScalar4Command(sql1);
                                totaldays = totaldays + (Convert.ToInt32(days == "" ? "0" : days));
                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
                            }
                            else if (w == 2)
                            {
                                sb.Append("<td style='width:5%;' class='signborder'>JAN</td>");
                                string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails where acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
                                if (attendance_type != "10")
                                {
                                    totalpresent = string.Format(@"select count(present) from tblstudentattendencedetails where attendencemonth='January' and acadmic_year={0} and studentcode={1} and Present !='A'", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));

                                }
                                else
                                {
                                    totalpresent = string.Format(@"select present from tblstudentattendencedetails where  attendencemonth=1 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                }


                                attendance = operation.ExecuteScalar4Command(totalpresent);
                                if (attendance == "" || attendance == null)
                                {
                                    attendance = "0";
                                }
                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                string sql1 = "";
                                if (attendance_type != "10")
                                {
                                    sql1 = string.Format(@"select count(distinct attendencedate) from tblstudentattendencedetails where attendencemonth='January' 
and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}'", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]));
                                }
                                else
                                {
                                    sql1 = string.Format(@"select jan from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                }
                                days = operation.ExecuteScalar4Command(sql1);
                                totaldays = totaldays + (Convert.ToInt32(days == "" ? "0" : days));
                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
                            }
                            else if (w == 3)
                            {
                                sb.Append("<td style='width:5%;' class='signborder'>FEB</td>");
                                string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails where acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
                                if (attendance_type != "10")
                                {
                                    totalpresent = string.Format(@"select count(present) from tblstudentattendencedetails where attendencemonth='February' and acadmic_year={0} and studentcode={1} and Present !='A'", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));

                                }
                                else
                                {
                                    totalpresent = string.Format(@"select present from tblstudentattendencedetails where  attendencemonth=2 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                }

                                attendance = operation.ExecuteScalar4Command(totalpresent);
                                if (attendance == "" || attendance == null)
                                {
                                    attendance = "0";
                                }
                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                string sql1 = "";
                                if (attendance_type != "10")
                                {
                                    sql1 = string.Format(@"select count(distinct attendencedate) from tblstudentattendencedetails where attendencemonth='February' 
and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}'", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]));
                                }
                                else
                                {
                                    sql1 = string.Format(@"select feb from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                }
                                days = operation.ExecuteScalar4Command(sql1);
                                totaldays = totaldays + (Convert.ToInt32(days == "" ? "0" : days));
                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
                            }
                            else if (w == 4)
                            {
                                sb.Append("<td style='width:5%; ' class='signborder'>MAR</td>");
                                string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails where acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
                                if (attendance_type != "10")
                                {
                                    totalpresent = string.Format(@"select count(present) from tblstudentattendencedetails where attendencemonth='March' and acadmic_year={0} and studentcode={1} and Present !='A'", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));

                                }
                                else
                                {
                                    totalpresent = string.Format(@"select present from tblstudentattendencedetails where  attendencemonth=3 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                }

                                attendance = operation.ExecuteScalar4Command(totalpresent);
                                if (attendance == "" || attendance == null)
                                {
                                    attendance = "0";
                                }
                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                string sql1 = "";
                                if (attendance_type != "10")
                                {
                                    sql1 = string.Format(@"select count(distinct attendencedate) from tblstudentattendencedetails where attendencemonth='March'
and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}'", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]));
                                }
                                else
                                {
                                    sql1 = string.Format(@"select march from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                }
                                days = operation.ExecuteScalar4Command(sql1);
                                totaldays = totaldays + (Convert.ToInt32(days == "" ? "0" : days));
                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
                            }
                            else if (w == 5)
                            {
                                sb.Append("<td style='width:5%;' class='signborder'>APR</td>");
                                string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails where acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
                                if (attendance_type != "10")
                                {
                                    totalpresent = string.Format(@"select count(present) from tblstudentattendencedetails where attendencemonth='April' and acadmic_year={0} and studentcode={1} and Present !='A'", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));

                                }
                                else
                                {
                                    totalpresent = string.Format(@"select present from tblstudentattendencedetails where  attendencemonth=4 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                }

                                attendance = operation.ExecuteScalar4Command(totalpresent);
                                if (attendance == "" || attendance == null)
                                {
                                    attendance = "0";
                                }
                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                string sql1 = "";
                                if (attendance_type != "10")
                                {
                                    sql1 = string.Format(@"select count(distinct attendencedate) from tblstudentattendencedetails where attendencemonth='April' 
and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}'", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]));
                                }
                                else
                                {
                                    sql1 = string.Format(@"select april from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                }
                                days = operation.ExecuteScalar4Command(sql1);
                                totaldays = totaldays + (Convert.ToInt32(days == "" ? "0" : days));
                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
                            }
                            else if (w == 6)
                            {
                                string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails where acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
                                if (attendance_type != "10")
                                {
                                    totalpresent = string.Format(@"select count(present) Attendance from tblstudentattendencedetails where dracadmic_year={0} and studentcode={1} and Present !='A'", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));

                                }
                                else
                                {
                                    totalpresent = string.Format(@"select sum(convert(int,present))present from tblstudentattendencedetails where acadmic_year={0} and 
studentcode={1}  and attendencemonth in(11,12,1,2,3,4) ", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);

                                }

                                attendance = operation.ExecuteScalar4Command(totalpresent);
                                sb.Append("<td class='signborder'><b>TOTAL</b></td>");
                                sb.Append("<td class='signborder'>" + Convert.ToString(attendance) + "</td>");
                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(totaldays) + "</td>");
                            }
                            else if (w == 7)
                            {
                                //sb.Append("<td colspan='3' class='lefttopborder' style='text-align:right; width:20%'>Height in feet and inches:  " + Convert.ToString(dtnew.Rows[0]["height"]).ToUpper() + "</td>");
                                //sb.Append("<td colspan='3' class='lefttopborder' style='text-align:right; width:20%'>Height in feet and inches:</td>");
                            }
                            else if (w == 8)
                            {
                                // sb.Append("<td colspan='3' class='lefttopborder' style='text-align:right;'>Weight in kg : </td>");
                                // sb.Append("<td colspan='3' class='lefttopborder' style='text-align:right;'>Weight in kg : " + Convert.ToString(dtnew.Rows[0]["weight"]).ToUpper() + "</td>");
                            }
                            else if (w == 9)
                            {
                                sb.Append("<td class='signborder' colspan='3'>&nbsp;</td>");
                            }
                            else
                            {
                                sb.Append("<td class='signborder'>&nbsp;</td>");
                                sb.Append("<td class='signborder'>&nbsp;</td>");
                                sb.Append("<td style='width:5%;' class='signborder'>&nbsp;</td>");
                            }
                        }
                        sb.Append("</tr>");


                    }//else
                }
                if (stand == 1)
                {
                    //    sb.Append("<tr>");
                    //    sb.Append("<td colspan='7' class='topborder'>&nbsp;</td>");
                    //    sb.Append("<td class='lefttopborder'>&nbsp;</td>");
                    //    sb.Append("<td colspan='3' class='lefttopborder' style='text-align:right; width:20%'>Height in feet and inches:  </td>");
                    // sb.Append("<td colspan='3' class='lefttopborder' style='text-align:right; width:20%'>Height in feet and inches:  " + Convert.ToString(dtnew.Rows[0]["height"]).ToUpper() + "</td>");
                    //     sb.Append("</tr>");
                    //     sb.Append("<tr>");
                    //     sb.Append("<td colspan='7' class='topborder'>&nbsp;</td>");
                    //     sb.Append("<td class='lefttopborder'>&nbsp;</td>");
                    //     sb.Append("<td colspan='3' class='lefttopborder' style='text-align:right;'>Weight in kg : </td>");
                    //sb.Append("<td colspan='3' class='lefttopborder' style='text-align:right;'>Weight in kg : " + Convert.ToString(dtnew.Rows[0]["weight"]).ToUpper() + "</td>");
                    //     sb.Append("</tr>");
                }
                //sb.Append("<tr><td colspan='6' class='topborder'></td><td style='text-align:right;' class='topborder'>Height in ft.In :" + Convert.ToString(dtnew.Rows[0]["height"]).ToUpper() + "</td><td colspan='2' style='text-align:center;' class='lefttopborder'>Weight in Kg:" + Convert.ToString(dtnew.Rows[0]["weight"]).ToUpper() + "</td></tr>");
              //  sb.Append("<tr><td style='text-align:left; ' class='signborder'>&nbsp;</td><td style='text-align:center; ' class='signborder'></td><td style='text-align:center; ' class='signborder'></td><td class='signborder'></td><td style='width:5%;' class='signborder'></td><td style='width:5%;' class='lefttopborder'></td><td class='lefttopborder'></td></tr>");
                sb.Append("</table>");
                sb.Append("</div>");
                sb.Append("<div class='leftbottomrightborder'>");
                sb.Append("<table border='0' cellSpacing='0' cellPadding='0'>");

                sb.Append("<tr>");
                string std = "";

                if (Convert.ToString(dtnew.Rows[0]["std"]).ToUpper() == "NR")
                {
                    std = "JR";
                }
                else if (Convert.ToString(dtnew.Rows[0]["std"]).ToUpper() == "JR")
                {
                    std = "SR";
                }
                else if (Convert.ToString(dtnew.Rows[0]["std"]).ToUpper() == "SR")
                {
                    std = "I";
                }
                else if (Convert.ToString(dtnew.Rows[0]["std"]).ToUpper() == "I")
                {
                    std = "II";
                }
                else if (Convert.ToString(dtnew.Rows[0]["std"]).ToUpper() == "II")
                {
                    std = "III";
                }
                else if (Convert.ToString(dtnew.Rows[0]["std"]).ToUpper() == "III")
                {
                    std = "IV";
                }
                else if (Convert.ToString(dtnew.Rows[0]["std"]).ToUpper() == "IV")
                {
                    std = "V";
                }
                else if (Convert.ToString(dtnew.Rows[0]["std"]).ToUpper() == "V")
                {
                    std = "VI";
                }
                else if (Convert.ToString(dtnew.Rows[0]["std"]).ToUpper() == "VI")
                {
                    std = "VII";
                }
                else if (Convert.ToString(dtnew.Rows[0]["std"]).ToUpper() == "VII")
                {
                    std = "VIII";
                }


                sb.Append("<td style='text-align:left;height:20px;width:450px;' class='rightborder'>&nbsp;PASSED & PROMOTED TO STANDARD&emsp;&emsp;: " + std + "</td>");


                sb.Append("<td style='text-align:left ;width:400px;'class='rightborder'>&nbsp;School Reopen On:" + open + "</td>");





                if (currentdate == "-")
                {
                    currentdate = "";
                }
                sb.Append("<td style='text-align:left ;width:300px;'>&nbsp;Result Declared On :" + currentdate + "</td>");


                sb.Append("</tr>");
                sb.Append("</table>");
                sb.Append("<table cellSpacing='0' cellPadding='2' style='font-size:11.0pt; font-family:Calibri; width:100%; background:white;'>");



                // sb.Append("<tr>");

                sb.Append("<tr><td colspan='7' style='width:25%;' align='center' class='bottomtopborder'>INTERPRETATION OF GRADES</td>");

                sb.Append("<td rowspan='4' style='vertical-align:bottom; width:15%;' align='center' class='lefttopborder'><b>Class Teacher's Signature </b></td>");
                sb.Append("<td rowspan='4' style='vertical-align:bottom; width:15%;' align='center' class='lefttopborder'><b>H.M.Signature </b></td>");
                //sb.Append("<td rowspan='4' style='vertical-align:bottom; width:15%;' align='center' class='lefttopborder'><b>Principal Signature </b></td>");
                sb.Append("<td rowspan='4' style='vertical-align:bottom; width:15%;' align='center' class='lefttopborder'><b>Parents Signature </b></td>");
                sb.Append("</tr>");
                sb.Append("<tr>");
                sb.Append("<td style='width:2%;'align='center' >A1</td>");
                sb.Append("<td style='width:8%;' class='leftborder'>91% - 100%</td>");
                sb.Append("<td style='width:2%;' class='leftborder'>B2</td>");
                sb.Append("<td style='width:8%;' class='leftborder'>61% - 70%</td>");
                sb.Append("<td style='width:2%;' class='leftborder'>D</td>");
                sb.Append("<td style='width:8%;' class='leftborder'>33% - 40%</td>");


                sb.Append("</tr>");
                sb.Append("<tr>");
                sb.Append("<td style='width:2%;' class='topborder'>A2</td>");
                sb.Append("<td style='width:8%;' class='signborder'>81% - 90%</td>");
                sb.Append("<td style='width:2%;' class='signborder'>C1</td>");
                sb.Append("<td style='width:8%;' class='signborder'>51% - 60%</td>");
                sb.Append("<td style='width:2%;' class='signborder'>E1</td>");
                sb.Append("<td style='width:8%;' class='signborder'>21% - 32%</td>");

                sb.Append("</tr>");
                sb.Append("<tr>");
                sb.Append("<td style='width:2%;' class='topborder'>B1</td>");
                sb.Append("<td style='width:8%;' class='signborder'>71% - 80%</td>");
                sb.Append("<td style='width:2%;' class='signborder'>C2</td>");
                sb.Append("<td style='width:8%;' class='signborder'>41% - 50%</td>");
                sb.Append("<td style='width:2%;' class='signborder'>E2</td>");
                sb.Append("<td style='width:8%;' class='signborder'>0% - 20%</td>");
                sb.Append("</tr>");

                sb.Append("</table>");


                sb.Append("</div>");




                sb.Append("</div>");
              //  sb.Append("<p>Result Printing Date : " + DateTime.Today.ToString("dd/MM/yyyy") + "</p>");
                if (dtfiler.Rows.Count - 1 > y)
                    sb.Append("<p style='page-break-after:always'></p>");
            }

            //StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + FileName + ".html", false);
            //StreamWriter sw1 = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + FileName + ".html", false);
            //sw.WriteLine(sb);
            //sw.Close();

            //sw1.WriteLine(sb);
            //sw1.Close();
            //sb = null;
            using (StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + FileName + ".html", false))
            {
                sw.WriteLine(sb);
                sw.Close();
                sb = null;
            }
            //using (StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + FileName + ".html", false))
            //{
            //    sw.WriteLine(sb);
            //    sw.Close();
            //    sb = null;
            //}
        }
        catch (Exception m)
        {

        }
        return FileName + ".html";
    }

    public static string Getgradeandpointsfinal(decimal total, decimal outofmarks, decimal percent)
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


}