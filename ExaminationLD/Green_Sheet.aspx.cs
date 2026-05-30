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
using System.Threading;



public partial class Document_Green_Sheet : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

        if (!IsPostBack)
        {
            OperationClass opration = new OperationClass();
            HttpContext.Current.Session["Year"] = null;
            HttpContext.Current.Session["UserID"] = null;
            HttpContext.Current.Session["Name"] = null;            
            if (Request.QueryString["Section"] != null && Request.QueryString["StudentCode"] != null && Request.QueryString["Standard"] != null && Request.QueryString["Division"] != null &&
                Request.QueryString["Semester"] != null && Request.QueryString["ReopenDate"] != null && Request.QueryString["DeclaredDate"] != null && Request.QueryString["Year"] != null && Request.QueryString["UserID"] != null)
            {
                Session["Section"] = Request.QueryString["Section"].ToString();
                Session["StudentCode"] = Request.QueryString["StudentCode"].ToString();
                Session["Standard"] = Request.QueryString["Standard"].ToString();
                Session["Division"] = Request.QueryString["Division"].ToString();
                Session["Semester"] = Request.QueryString["Semester"].ToString();
                Session["ReopenDate"] = Request.QueryString["ReopenDate"].ToString();
                Session["DeclaredDate"] = Request.QueryString["DeclaredDate"].ToString();                
                HttpContext.Current.Session["Year"] = Request.QueryString["Year"].ToString();

                string Userid = string.Format(@"select distinct Staff_ID,name from tbl_hrstaffnew where staffuser='{0}' and acadmic_year={1}",
Request.QueryString["UserID"].ToString(), Request.QueryString["Year"].ToString());
                DataTable dt1 = opration.GetTable4Command(Userid);
                HttpContext.Current.Session["UserID"] = dt1.Rows[0]["Staff_ID"];
                HttpContext.Current.Session["Name"] = dt1.Rows[0]["name"];                
            }
            else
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
        }
        
    }




    [WebMethod]
    public static List<BusinessEntities> fngetsem_()
    {
        OperationClass opration = new OperationClass();
        //DataRow rowb = new DataRow();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        string select = string.Format(@"select * from  TBL_EXAM_MASTER order by id", Convert.ToInt32(HttpContext.Current.Session["Year"]));
        DataTable dt25 = opration.GetTable4Command(select);
        if (dt25.Rows.Count > 0)
        {
            foreach (DataRow row in dt25.Rows)
            {
                BusinessEntities bussiness = new BusinessEntities();

                bussiness.ID = Convert.ToInt32(row["EXAM_ID"]);

                bussiness.Exam = Convert.ToString(row["EXAM_NAME"]);



                ilist.Add(bussiness);

            }
        }
        return ilist;
    }
    [WebMethod]
    public static List<BusinessEntities> fngetbatchcodes()
    {
        OperationClass opration = new OperationClass();
        //DataRow rowb = new DataRow();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        string select = string.Format(@"select BatchId,BatchCode from tblbatchcodeMaster where BatchCode in(select Batch_Code from tblstudentMarksDetailsLD where Acadmic_year={0} group by Batch_Code )
and  Acadmic_year={0} and isnull(isactive,0)=1
order by seqence_no", Convert.ToInt32(HttpContext.Current.Session["Year"]));
        DataTable dt25 = opration.GetTable4Command(select);
        if (dt25.Rows.Count > 0)
        {
            foreach (DataRow row in dt25.Rows)
            {
                BusinessEntities bussiness = new BusinessEntities();

                bussiness.ID = Convert.ToInt32(row["BatchId"]);

                bussiness.BatchCode = Convert.ToString(row["BatchCode"]);



                ilist.Add(bussiness);

            }
        }
        return ilist;
    }
    [WebMethod]
    public static List<BusinessEntities> fngetStandard_forresult(string batchcode)
    {
        OperationClass opration = new OperationClass();
        //DataRow rowb = new DataRow();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        string select = string.Format(@"select Batch_for,Batch_ID from tblbatchmaster  where acadmic_year={0}  and BatchCode='{1}'
order by Batch_ID
", Convert.ToInt32(HttpContext.Current.Session["Year"]), batchcode);
        DataTable dt25 = opration.GetTable4Command(select);
        if (dt25.Rows.Count > 0)
        {
            foreach (DataRow row in dt25.Rows)
            {
                BusinessEntities bussiness = new BusinessEntities();

                bussiness.ID = Convert.ToInt32(row["Batch_ID"]);

                bussiness.strClass = Convert.ToString(row["Batch_for"]);



                ilist.Add(bussiness);

            }
        }
        return ilist;
    }
    [WebMethod]
    public static List<BusinessEntities> fngetdivision_forresult(string std)
    {
        OperationClass opration = new OperationClass();
        //DataRow rowb = new DataRow();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        string select = string.Format(@"select distinct division  from tbladmissionfeemaster where acadmic_year={0} and Class_name='{1}''
order by Batch_ID
", Convert.ToInt32(HttpContext.Current.Session["Year"]), std);
        DataTable dt25 = opration.GetTable4Command(select);
        if (dt25.Rows.Count > 0)
        {
            foreach (DataRow row in dt25.Rows)
            {
                BusinessEntities bussiness = new BusinessEntities();



                bussiness.Division = Convert.ToString(row["division"]);



                ilist.Add(bussiness);

            }
        }
        return ilist;
    }
    [WebMethod]
    public static List<BusinessEntities> GetResultDetailsPrimary(string BatchId, string studentCode, string standard, string division, string batchcode, string reopen, string curdate,string Format)
    {
        string semester = "11";
        OperationClass opration = new OperationClass();
        //DataRow rowb = new DataRow();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        string condition_for_filter = "";
        string filename = "";
        if (studentCode != "")
        {
            if (studentCode.ToLower() != "yyy")
            {
                condition_for_filter += " and applicant_type=" + studentCode.ToLower().Trim();
                //filename += standard + "-" + studentCode;
            }
        }

        filename = "Green_Sheet";
        //filename = "Annual_Report_card";
        //filename = "marksheet";


        if (division != "" && division != "0" && division != "null" && division != "Select")
        {
            condition_for_filter += " and lower(division)='" + division + "'";
        }
        string select = string.Format(@"SELECT Applicant_type  FROM tbladmissionfeemaster where acadmic_year={0} and class_name='{1}' and 
upper(Applicant_type) !='NEW' --and   isnull(IsCancelled,0)!=1

and division='{2}'{3}  order by Roll_Number ", Convert.ToInt32(HttpContext.Current.Session["Year"]), standard, division, condition_for_filter); //
        DataTable dt25 = opration.GetTable4Command(select);

        //if (semester == "3" || semester == "4")
        //{

        //    CreateHTMLFile_forUT(dt25, standard, curdate, filename, semester, reopen, curdate);

        //}
        //if (semester == "1" || semester == "2")
        //{
        //    if (standard.ToUpper() == "IX" || standard.ToUpper() == "X")
        //    {
        //        //CreateHTMLFile_forSem(dt25, standard, curdate, filename, semester, reopen, curdate);
        //       CreateHTMLFile_IX_X(dt25, standard, curdate, filename, semester, reopen, curdate);
        //    }
        //    else
        //    {

        //        CreateHTMLFile_forSem(dt25, standard, curdate, filename, semester, reopen, curdate);
        //    }


        //}

        if (Format == "2")
        {

            // CreateHTMLFile_IX_X(dt25, standard, curdate, filename, semester, reopen, curdate);
            CreateHTMLFile_I_VIII(dt25, standard, curdate, filename, semester, reopen, curdate);
        }
        else
        {
            CreateHTMLFile_I_VIII(dt25, standard, curdate, filename, semester, reopen, curdate);
        }







        try
        {
            
            BusinessEntities bussiness = new BusinessEntities();
            bussiness.num = Convert.ToInt32(HttpContext.Current.Session["No"]);
            ilist.Add(bussiness);
        }




        //    }
        //}
        catch (Exception m)
        {
            return null;
        }
        return ilist;
    }

    public static string CreateHTMLFile_forUT(DataTable dt, string std, string startdate, string FileName, string semester, string reopen, string curdate)
    {
        Int32 i = 0;
        string batchid = "";
        string student_code_for_catch = "";

        string row_for_catch = "";
        OperationClass operation = new OperationClass();
        try
        {
            string dataLogo = "";
            string path = HttpContext.Current.Server.MapPath("../Images/Picture3.png");

            if (!Directory.Exists(HttpContext.Current.Server.MapPath("../reportfiles/")))
                Directory.CreateDirectory(HttpContext.Current.Server.MapPath("../reportfiles/"));
            FileInfo ff = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/" + FileName + ".html"));
            if (ff.Exists)
                ff.Delete();
            string nextstd = "";
            nextstd = string.Format(@"select distinct roman_keyword from  tblclassmaster
            where acadmic_year={0}   and class_name=ltrim(rtrim('{2}'))", Convert.ToInt32(HttpContext.Current.Session["Year"]), batchid, std);

            string clas_roman = operation.ExecuteScalar4Command(nextstd);
            string schoolName = string.Format(@"select companyname from tblcompanymaster where isselected=1");
            string name = operation.ExecuteScalar4Command(schoolName);
            string schoolAddress = string.Format(@"select address from tblcompanymaster where isselected=1");
            string address = operation.ExecuteScalar4Command(schoolAddress);
            StringBuilder sb = new StringBuilder();
            DataTable dtGetWorkingDay = new DataTable();
            string GetRemarks = "";
            DataTable DTRemakrs = new DataTable();
            DataTable dtmain = new DataTable();


            int subject_count = 0;
            foreach (DataRow ro in dt.Rows)
            {
                string studentcode = "";
                studentcode = Convert.ToString(ro["Applicant_type"]);
                student_code_for_catch = studentcode;
                string select = string.Format(@"select b.Gr_Number,a.SurName+' '+ a.name +' '+ a.Father_Name as name,   
CONVERT(VARCHAR(10),Birth_date,103)Birth_date, 
b.Class_name,b.Division,b.Batch_Code,c.acadmicyear ,b.Roll_Number,a.Uid
from tblstudentmaster a,tbladmissionfeemaster b ,tblcompanymaster c 
where a.Student_Code=b.Applicant_type
and c.CompanyCode=b.Acadmic_Year
and b.Acadmic_Year={0} 
and b.Applicant_type!='new'
and b.Applicant_type='{1}'", Convert.ToInt32(HttpContext.Current.Session["Year"]), studentcode);

                DataTable dt_student_data = operation.GetTable4Command(select);

                string marksdata = string.Format(@"select [title] sub_code,title1[title],maxmarks,isnull (Marks,0)Marks,only_For_grade,for_only_display,group_id  from (
select * from (
select title[title1],subjectCode[title],sum(convert(int,isnull (maxmarks,0))) maxmarks, only_For_grade,for_only_display,group_id  from tblcoursemasterLD where acadmic_year={0} and  class_name='{3}' and maxmarks!='naa'  --and only_For_grade=0   
and semester={2}
group by subjectCode,title ,only_For_grade,for_only_display ,group_id
) as A
left join  

(
 select subjectcode[subjectcode1],sum(convert(int,isnull (Marks,0))) Marks from tblstudentMarksDetailsLD where StudentCode={1} and Acadmic_year={0} and Marks!='A'
 and semester={2}
 group by subjectcode
 )
 as B
 on a.[title]=b.[subjectcode1] 


left join  

(
select distinct(MinMarks)MinMarks_,subjectCode from tblcoursemasterLD where acadmic_year={0} and class_name='{3}' and maxmarks!='naa'
--and only_For_grade=0 
 )
 as C
 on a.[title]=C.subjectCode 
 ) as xx order by sub_code ", Convert.ToInt32(HttpContext.Current.Session["Year"]), studentcode, semester, std);





                bool is_procedure = true;
                DataSet DS = new DataSet();
                Hashtable ht = new Hashtable();
                ht.Add("@std", std);
                ht.Add("@STUDENT_CODE", studentcode);
                ht.Add("@acadmic_year", Convert.ToInt32(HttpContext.Current.Session["Year"]));
                if (semester == "3")
                {
                    ht.Add("@unit", 3);
                    ht.Add("@sem", 1);
                }
                if (semester == "4")
                {
                    ht.Add("@unit", 4);
                    ht.Add("@sem", 2);
                }
                DataTable dt_marks_data = operation.GetTable4Command(marksdata);
                dt_marks_data = operation.FetchDatatable("SP_SEM_MARKS_ld", ht, is_procedure);


             
                
                for (int l = 0; l < dt_marks_data.Rows.Count; l++)
                {
                    DataRow paid = dt_marks_data.NewRow();
                    paid = dt_marks_data.Rows[l];

                    for (int k = 0; k < dt_marks_data.Columns.Count; k++)
                    {
                        if (paid[k].ToString() == null || paid[k].ToString() == "")
                        {
                            paid[k] = Convert.ToString("0");
                        }
                    }

                }
                int sum_Marks_unit = 0;
                int sum_Marks_sem = 0;
                int sum_max_Marks_unit = 0;
                int sum_max_Marks_sem = 0;


                foreach (DataRow dr in dt_marks_data.Rows)
                {
                    if (Convert.ToString(dr["for_only_display"]) == "0" && Convert.ToString(dr["only_For_grade"]) == "0")
                    {
                        sum_Marks_unit += Convert.ToInt32(dr["Marks_unit"]);

                        sum_max_Marks_unit += Convert.ToInt32(dr["maxmarks_unit"]);
                    }
                }



               

                subject_count = dt_marks_data.Rows.Count;

                select = string.Format(@"SELECT * FROM   TBLLOGO_HEADER", Convert.ToInt32(HttpContext.Current.Session["Year"]), studentcode);
                DataTable dt_is_logo_header = operation.GetTable4Command(select);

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

                sb.Append("<br>");


                sb.Append("<div style='font-size:8.0pt; font-family:Calibri; border: solid 2px;'>");



                sb.Append("<table cellSpacing='0' cellPadding='0' style='font-size:30.0pt; font-family:Lucida Fax; width:100%; height: 150px;' >");


                sb.Append("<tr>");
            
                    sb.Append("<tr><td style='font-family:Cooper Black; font-size:25pt; '><b>" + name + "</b></td>");
                    sb.Append("<tr><td style='font-family:Times New Roman; font-size:13pt; padding-left: 395px;text-align:left;'><b>SECTION-" + Convert.ToString(dt_student_data.Rows[0]["Batch_Code"]).ToUpper() + "</b></td>");
   


                sb.Append("</table>");

                sb.Append("<div style='margin-top:-1px;'>");
                string exam_header = "";
                exam_header = string.Format(@"IF EXISTS  (select *  from DISPLAY_EXAM_NAME where acadmic_year={0}  and exam_id={1})
begin 
select isnull (EXAM_NAME,'UPDATE EXAM NAME ') from DISPLAY_EXAM_NAME where acadmic_year={0}  and exam_id={1}
end 
else 
select 'UPDATE EXAM NAME ' ", Convert.ToInt32(HttpContext.Current.Session["Year"]), semester);
                exam_header = operation.ExecuteScalar4Command(exam_header);

                sb.Append("<center><font size='4 px'; family='calibri'><b style='font-size: 17px;font-family: initial;'>" + exam_header + "</b></font></center>");


                sb.Append("</div>");

                sb.Append("<div>");
                sb.Append("<table cellSpacing='0' cellPadding='2' style='font-size:15.0pt; font-family:Calibri; width:100%; height: 70px;'>");
                sb.Append("<tr>");
                sb.Append("<td style=' width:5%;background:lightgrey;' class='rightborder'><b>STD.</b></td>");
                sb.Append("<td style=' width:5%;background:lightgrey;' class='rightborder'><b>DIV.</b></td>");
                sb.Append("<td style=' width:7%;background:lightgrey;'  class='rightborder'><b>ROLL NO.</b></td>");
                sb.Append("<td style=' width:8%;background:lightgrey;' class='rightborder' ><b>G.R. NO.</b></td>");

                sb.Append("<td style=' width:25%;background:lightgrey;' class='rightborder'><b>STUDENT'S NAME</b></td>");
                sb.Append("<td style=' width:13%;background:lightgrey;' class='rightborder'><b>ACADEMIC YEAR</b></td>");
                sb.Append("<td style=' width:13%;background:lightgrey;' class='rightborder'><b>STUDENT'S ID</b></td>");
                sb.Append("<td style=' width:12%;background:lightgrey;' class='rightborder'><b>DATE OF BIRTH </b></td>");
                sb.Append("</tr>");
                sb.Append("<tr>");
                sb.Append("<td style=' width:5%' class='righttopborder'>" + Convert.ToString(dt_student_data.Rows[0]["Class_name"]).ToUpper() + "</td>");
                sb.Append("<td style=' width:5%' class='righttopborder'>" + Convert.ToString(dt_student_data.Rows[0]["Division"]).ToUpper() + "</td>");
                sb.Append("<td style=' width:7%' class='righttopborder'>" + Convert.ToString(dt_student_data.Rows[0]["Roll_Number"]).ToUpper() + "</td>");
                sb.Append("<td style=' width:8%' class='righttopborder'>" + Convert.ToString(dt_student_data.Rows[0]["Gr_Number"]).ToUpper() + "</td>");
                sb.Append("<td style=' width:25%' class='righttopborder'>" + Convert.ToString(dt_student_data.Rows[0]["name"]).ToUpper() + "</td>");
                sb.Append("<td style=' width:13%' class='righttopborder'>" + Convert.ToString(dt_student_data.Rows[0]["acadmicyear"]).ToUpper() + "</td>");
                sb.Append("<td style=' width:13%' class='righttopborder'>" + Convert.ToString(dt_student_data.Rows[0]["Uid"]).ToUpper() + "</td>");
                sb.Append("<td style=' width:12%' class='topborder'>" + Convert.ToString(dt_student_data.Rows[0]["Birth_date"]) + "</td>");
                sb.Append("</tr>");
                sb.Append("</table>");
                sb.Append("</div>");
                sb.Append("<br/>");
                sb.Append("<div style='margin-top:3px;' >");
                sb.Append("<table cellSpacing='0'cellPadding='2' style='font-size:16.0pt; font-family:Calibri; width:100%;'>");
                sb.Append(" <tr>");
                sb.Append(" <td rowspan='2' style='width:20%;background:lightgrey;' class='topborder'>  &nbsp; <b>       SUBJECTS</b>       </td>");
                sb.Append("<td colspan='2' style='width:10%;background:lightgrey;' class='lefttopborder'>    <b> FROMATIVE EVALUATION  </b>     </td>");
                sb.Append("<td colspan='1' rowspan='2'  style='width:35%;background:lightgrey;' class='lefttopborder bottomborder'> <b>   REMARKS  </b>      </td>");
                sb.Append("<td colspan='3' style='width:29%;background:lightgrey;' class='lefttopborder'>    <b>         ATTENDANCE     </b>   </td>");
                sb.Append("</tr>");
                sb.Append("<tr>");
                sb.Append("<td class='signborder' style='font-size:10.0pt;width:6%;background:lightgrey;'>     <b>     OUT OF   </b>    </td>");
                sb.Append("<td class='signborder' style='font-size:10.0pt;width:6%;background:lightgrey;'>    <b>      GRADE   </b>     </td>");
                sb.Append("<td class='signborder' style='width:6%;font-size:10.0pt;background:lightgrey;'>   <b>       MONTH    </b>    </td>");
                sb.Append("<td class='signborder' style='width:7%;font-size:10.0pt;background:lightgrey;'>   <b>    WORKING <br/>DAYS    </b>    </td>");
                sb.Append("<td class='signborder' style='width:10%;font-size:10.0pt;background:lightgrey;'>  <b>        PRESENT <br/>DAYS   </b>   </td>");
                sb.Append("</tr>");
                int row = 0;
                string workingdays = "0";
                string presentdays = "0";
                int total_working_days = 0;
                int total_present_days = 0;
                select = string.Format(@"select A.*,isnull(SpecialProgress,'-')SpecialProgress,isnull(InterestHobbies,'-')InterestHobbies,isnull(Improvement,'-')Improvement from (
select Applicant_type from tbladmissionfeemaster where  acadmic_year={0}  AND Applicant_type !='NEW' AND Applicant_type ='{1}'
) as A
left join  

(
select Studentcode,isnull(SpecialProgress,'-')SpecialProgress,isnull(InterestHobbies,'-')InterestHobbies,isnull(Improvement,'-')Improvement 
 from tblStudentsRemarksDetailsForResult where acadmic_year={0} and Studentcode={1} and semester='{2}'
 )
 as B
 on a.Applicant_type=b.Studentcode", Convert.ToInt32(HttpContext.Current.Session["Year"]), studentcode,semester);
                DataTable dt_remark_data = operation.GetTable4Command(select);


                string selection_month = string.Format(@" select month_count from tbl_exam_selection_month where sem ={2} and acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"]), studentcode, semester);
                selection_month = operation.ExecuteScalar4Command(selection_month);
                #region old_code
                int priv_grp_id = 0;
                string absent = "#Ab";
                foreach (DataRow ro_marks_data in dt_marks_data.Rows)
                {
                
                    decimal obtainmarks_unit = 0;
                    decimal outof_unit = 0;
                    int unit_entrycount = 0, sem_entrycount = 0, unit_abcount = 0, sem_abcount = 0;

                    row++;
                    row_for_catch = Convert.ToString(row);
                    string group_count = string.Format(@" select   count ( distinct subjectCode)  from 
tblcoursemasterLD where acadmic_year={0} and class_name='{1}'
and group_id={2} ", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToString(dt_student_data.Rows[0]["Class_name"]).ToUpper(), Convert.ToInt32(ro_marks_data["group_id"]));
                    group_count = operation.ExecuteScalar4Command(group_count);
                    sb.Append("<tr>");
                    sb.Append("<td class='topborder' colspan='1' align='left'  style='text-align: left;'>" + Convert.ToString(ro_marks_data["title"]) + "</td>");
                    sb.Append("<td class='signborder'>" + Convert.ToString(ro_marks_data["maxmarks_unit"]) + "</td>");
                    string grade = "";
                    if (Convert.ToInt32(ro_marks_data["group_id"]) == 0)
                    {

                        if (Convert.ToInt32(ro_marks_data["unit_entrycount"]) == Convert.ToInt32(ro_marks_data["unit_absentcount"]))
                        {
                            sb.Append("<td class='signborder'>" + (Convert.ToInt32(ro_marks_data["maxmarks_unit"]) > 0 ? absent : "-") + "</td>");
                        }
                        else
                        {
                            grade = Getgradeandpoints(Convert.ToDecimal(ro_marks_data["Marks_unit"]), Convert.ToDecimal(ro_marks_data["maxmarks_unit"]), 0);
                            sb.Append("<td class='signborder'>" + grade + "</td>");
                        }
                        
                    }
                    else
                    {
                        if (priv_grp_id == Convert.ToInt32(ro_marks_data["group_id"]))
                        {
                           
                        }
                        else
                        {
                            priv_grp_id = Convert.ToInt32(ro_marks_data["group_id"]);
                            obtainmarks_unit = 0;
                            outof_unit = 0;
                           

                            foreach (DataRow dr in dt_marks_data.Rows)
                            {
                                if (Convert.ToString(dr["group_id"]) == Convert.ToString(priv_grp_id))
                                {
                                    obtainmarks_unit += Convert.ToInt32(dr["Marks_unit"]);
                                    outof_unit += Convert.ToInt32(dr["maxmarks_unit"]);
                                    unit_entrycount += Convert.ToInt32(dr["unit_entrycount"]);
                                    unit_abcount += Convert.ToInt32(dr["unit_absentcount"]);
                                }

                            }
                            if (unit_entrycount == unit_abcount)
                            {

                                sb.Append("<td class='signborder' rowspan='" + group_count + "'>" + (outof_unit > 0 ? absent : "-") + "</td>");
                            }
                            else
                            {
                                grade = Getgradeandpoints(Convert.ToDecimal(obtainmarks_unit), Convert.ToDecimal(outof_unit), 0);
                                sb.Append("<td class='signborder' rowspan='" + group_count + "'>" + grade + "</td>");
                            }
                          
                      

                        }

                    }
                  
                    decimal percentage = 0;

                    if (Convert.ToDecimal(ro_marks_data["maxmarks_unit"]) > 0)
                    {
                        percentage = Convert.ToDecimal(ro_marks_data["Marks_unit"]) * 100 / Convert.ToDecimal(ro_marks_data["maxmarks_unit"]);
                    }
                    

                  
     


                    if (row == 1)
                    {
                        sb.Append("<td class='signborder'><u><b>SPECIAL PROGRESS</b></u></td>");

                    }
                    else if (row == 2)
                    {
                        sb.Append("<td rowspan='3'  class='signborder'>" + Convert.ToString(dt_remark_data.Rows[0]["SpecialProgress"]).ToUpper() + "</td>");

                    }
                    else if (row == 5)
                    {
                        sb.Append("<td class='signborder'><u><b>INTEREST/HOBBIES</b></u></td>");

                    }
                    else if (row == 6)
                    {
                        sb.Append("<td rowspan='3'  class='signborder'>" + Convert.ToString(dt_remark_data.Rows[0]["InterestHobbies"]).ToUpper() + "</td>");

                    }
                    else if (row == 9)
                    {
                        sb.Append("<td class='signborder'><u><b>IMPROVEMENT NEEDED</b></u></td>");

                    }
                    else if (row == 10)
                    {
                        sb.Append("<td rowspan='3'  class='signborder'>" + Convert.ToString(dt_remark_data.Rows[0]["Improvement"]).ToUpper() + "</td>");

                    }


                    else if (row > 12)
                    {
                        sb.Append("<td class='signborder'></td>");
                    }
                    else
                    {
                        ///  sb.Append("<td class='signborder'><b>-</b></td>");
                    }

                    string sql1 = "0";

                    sql1 = string.Format(@" 
select a.[Month],isnull (b.workingdaycount,0)workingdaycount,isnull(c.Present,0) Present from (
select xx.[Month],xx.MonthID,xx.month_no from [GetMonth] xx
) as A
left join  
(
 select isnull (workingdaycount,0)workingdaycount,class_id,acadmic_year,month_id from tbl_working_day_examination  where class_id='{2}' and acadmic_year={0}
 )
 as B
 on a.MonthID=b.month_id 
 and b.class_id='{2}' 
 left join  
(
 select isnull (Present,0)Present,AttendenceMonth  from tblstudentattendencedetailsmonthly  where Class_Name='{2}'  and StudentCode={1} and Acadmic_year={0}
 )
 as c

on a.month_no =c.AttendenceMonth

where MonthID={3}", Convert.ToInt32(HttpContext.Current.Session["Year"]), studentcode, std, row);

                    DataTable dt_for_attendance = operation.GetTable4Command(sql1);

                    if (row > 12)
                    {
                        sb.Append("<td style=' width:5%' class='signborder'>-</td>");
                        sb.Append("<td style=' width:5%' class='signborder'>-</td>");
                        sb.Append("<td style=' width:5%' class='signborder'>-</td>");
                    }
                    else
                    {

                        if (Convert.ToInt32(selection_month) >= row)
                        {
                            sb.Append("<td style=' width:5%' class='signborder'>" + Convert.ToString(dt_for_attendance.Rows[0]["Month"]).ToUpper() + "</td>");
                            sb.Append("<td style=' width:5%' class='signborder'>" + Convert.ToString(dt_for_attendance.Rows[0]["workingdaycount"]).ToUpper() + "</td>");
                            sb.Append("<td style=' width:5%' class='signborder'>" + Convert.ToString(dt_for_attendance.Rows[0]["Present"]).ToUpper() + "</td>");
                            total_present_days += Convert.ToInt32(dt_for_attendance.Rows[0]["Present"]);
                            total_working_days += Convert.ToInt32(dt_for_attendance.Rows[0]["workingdaycount"]);
                        }
                        else
                        {
                            sb.Append("<td style=' width:5%' class='signborder'>-</td>");
                            sb.Append("<td style=' width:5%' class='signborder'>-</td>");
                            sb.Append("<td style=' width:5%' class='signborder'>-</td>");


                        }


                    }




                }


                sb.Append("</tr>");


                if (subject_count < 12)
                {
                    row++;
                    for (int s = row; s <= 12; s++)
                    {

                        sb.Append("<tr>");
                        sb.Append("<td class='topborder'>-</td>");
                        sb.Append("<td class='signborder'>-</td>");

                        sb.Append("<td class='signborder'>-</td>");


                        if (s == 1)
                        {
                            sb.Append("<td class='signborder'><u><b>SPECIAL PROGRESS</b></u></td>");

                        }
                        else if (s == 2)
                        {
                            sb.Append("<td rowspan='3'  class='signborder'>" + Convert.ToString(dt_remark_data.Rows[0]["SpecialProgress"]).ToUpper() + "</td>");

                        }
                        else if (s == 5)
                        {
                            sb.Append("<td class='signborder'><u><b>INTEREST HOBBIES</b></u></td>");

                        }
                        else if (s == 6)
                        {
                            sb.Append("<td rowspan='3'  class='signborder'>" + Convert.ToString(dt_remark_data.Rows[0]["InterestHobbies"]).ToUpper() + "</td>");

                        }
                        else if (s == 9)
                        {
                            sb.Append("<td class='signborder'><u><b>IMPROVEMENT NEEDED</b></u></td>");

                        }
                        else if (s == 10)
                        {
                            sb.Append("<td rowspan='3'  class='signborder'>" + Convert.ToString(dt_remark_data.Rows[0]["Improvement"]).ToUpper() + "</td>");

                        }









                        string sql1 = "0";

                        sql1 = string.Format(@" 
select a.[Month],isnull (b.workingdaycount,0)workingdaycount,isnull(c.Present,0) Present from (
select xx.[Month],xx.MonthID,xx.month_no from [GetMonth] xx
) as A
left join  
(
 select isnull (workingdaycount,0)workingdaycount,class_id,acadmic_year,month_id from tbl_working_day_examination  where class_id='{2}' and acadmic_year={0}
 )
 as B
 on a.MonthID=b.month_id 
 and b.class_id='{2}' 
 left join  
(
 select isnull (Present,0)Present,AttendenceMonth  from tblstudentattendencedetailsmonthly  where Class_Name='{2}'  and StudentCode={1} and Acadmic_year={0}
 )
 as c

on a.month_no=c.AttendenceMonth

where MonthID={3}", Convert.ToInt32(HttpContext.Current.Session["Year"]), studentcode, std, s);

                        DataTable dt_for_attendance = operation.GetTable4Command(sql1);
                        if (Convert.ToInt32(selection_month) >= row)
                        {
                            sb.Append("<td style=' width:5%' class='signborder'>" + Convert.ToString(dt_for_attendance.Rows[0]["Month"]).ToUpper() + "</td>");
                            sb.Append("<td style=' width:5%' class='signborder'>" + Convert.ToString(dt_for_attendance.Rows[0]["workingdaycount"]).ToUpper() + "</td>");
                            sb.Append("<td style=' width:5%' class='signborder'>" + Convert.ToString(dt_for_attendance.Rows[0]["Present"]).ToUpper() + "</td>");
                            total_present_days += Convert.ToInt32(dt_for_attendance.Rows[0]["Present"]);
                            total_working_days += Convert.ToInt32(dt_for_attendance.Rows[0]["workingdaycount"]);
                        }
                        else
                        {
                            sb.Append("<td style=' width:5%' class='signborder'>-</td>");
                            sb.Append("<td style=' width:5%' class='signborder'>-</td>");
                            sb.Append("<td style=' width:5%' class='signborder'>-</td>");
                        }

                        sb.Append("</tr>");
                        row++;
                    }



                }

                #endregion old_code

                sb.Append("<tr>");
                string total_max_mark = "0";
                string total_obtain_mark = "0";
                decimal gross_percentage = 0;
                sb.Append("<td class='topborder'><b>GRAND TOTAL</b></td>");
                sb.Append("<td class='signborder'><b>" + sum_max_Marks_unit + "</b></td>");

                total_obtain_mark = operation.ExecuteScalar4Command(total_obtain_mark);








                string grossgrade = "";
                grossgrade = Getgradeandpoints(Convert.ToDecimal(sum_Marks_unit), Convert.ToDecimal(sum_max_Marks_unit), 0);

                sb.Append("<td class='signborder'><b>" + Convert.ToString(grossgrade) + "</b></td>");
                sb.Append("<td class='signborder'><b></b></td>");
                sb.Append("<td class='signborder'><b>TOTAL</b></td>");
                sb.Append("<td class='signborder'><b>" + Convert.ToString(total_working_days) + "</b></td>");
                sb.Append("<td class='signborder'><b>" + Convert.ToString(total_present_days) + "</b></td>");
                sb.Append("</tr>");


                sb.Append("<tr>");
                sb.Append("</tr>");
                sb.Append("</table>");
                sb.Append("</div>");
                sb.Append("<div>");

         

                sb.Append("<table cellspacing='0' cellpadding='2' style='font-size:13.0pt; font-family:Calibri; width:100%; background:white;margin-top:10px;'><tr>");
                if (curdate != "" && curdate != "-")
                {
                    sb.Append("<td colspan='2' style='width:25%; text-align: left;' align='left' ><b>RESULT DECLARED ON : " + curdate + "</b></td>");
                }
                else
                {
                    sb.Append("<td colspan='2' style='width:25%; text-align: left;' align='left' ><b></b></td>");
                }
                if (reopen != "" && reopen != "-")
                {

                    sb.Append("<td colspan='4' style='width:25%; text-align: right;' align='right' class=''><b>SCHOOL REOPEN  : " + reopen + "</b></td></tr>");
                }
                else
                {
                    sb.Append("<td colspan='2' style='width:25%; text-align: right;' align='right' ><b></b></td>");
                }

                 sb.Append("</tr>");
                sb.Append("<tr><td colspan='2' style='width:31%;' align='center' class='bottomtopborder'><b>Grade Key</b></td>");
                string signature = string.Format(@"select * from  (
 select A.*,ISNULL (B.FIRST_HEADER_NAME,'')FIRST_HEADER_NAME,
 ISNULL (B.SECOND_HEADER_NAME,'')SECOND_HEADER_NAME,
 ISNULL (B.THIRD_HEADER_NAME,'')THIRD_HEADER_NAME from (
select BatchId,BatchCode from tblbatchcodeMaster WHERE Acadmic_year={0} 
) as A
left join  

(
 SELECT *
  FROM  DISPLAY_signature_header_NAME WHERE acadmic_year={0} 
 )
 as B
 on a.BatchId=b.BatchId
 ) as final where 
BatchCode='{1}'", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToString(dt_student_data.Rows[0]["Batch_Code"]).ToUpper());

                DataTable dt_for_signature_head = operation.GetTable4Command(signature);
                sb.Append("<td rowspan='6' style='vertical-align:bottom; width:20%;' align='center' class='lefttopborder'><b>" + Convert.ToString(dt_for_signature_head.Rows[0]["FIRST_HEADER_NAME"]).ToUpper() + "</b></td>");
                sb.Append("<td rowspan='6' style='vertical-align:bottom; width:19%;' align='center' class='lefttopborder'><b>" + Convert.ToString(dt_for_signature_head.Rows[0]["SECOND_HEADER_NAME"]).ToUpper() + " </b></td>");
                sb.Append("<td rowspan='6' style='vertical-align:bottom; width:21%;' align='center' class='lefttopborder'><b>" + Convert.ToString(dt_for_signature_head.Rows[0]["THIRD_HEADER_NAME"]).ToUpper() + "</b></td>");
                sb.Append("</tr>");
                sb.Append("<tr>");
                sb.Append("<td style='width:10%;text-align:left;'>A-EXCELLENT</td>");
                sb.Append("<td style='width:19%; text-align:left' class='leftborder'>75% & Above</td>");

                sb.Append("</tr>");
                sb.Append("<tr>");
                sb.Append("<td style='width:10%; text-align:left' class='topborder'>B-VERY GOOD</td>");
                sb.Append("<td style='width:19%; text-align:left' class='signborder'>60% - 74%</td>");
                sb.Append("</tr>");
                sb.Append("<tr>");
                sb.Append("<td style='width:10%; text-align:left' class='topborder'>C-GOOD</td>");
                sb.Append("<td style='width:19%; text-align:left'  class='signborder'>50% - 59%</td>");
                sb.Append("</tr>");
                sb.Append("<tr>");
                sb.Append("<td style='width:10%; text-align:left' class='topborder'>D-SATISFACTORY</td>");
                sb.Append("<td style='width:19%; text-align:left' class='signborder'>35% - 49%</td>");
                sb.Append("</tr>");
                sb.Append("</tr>");
                sb.Append("<tr>");
                sb.Append("<td style='width:10%; text-align:left' class='topborder'>E-NOT SATISFACTORY</td>");
                sb.Append("<td style='width:19%; text-align:left' class='signborder'>0% - 34%</td>");
                sb.Append("</tr>");
                sb.Append("</table>");


                sb.Append("</div>");
                sb.Append("</div>");

                sb.Append("<p style='page-break-after:always'></p>");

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
            string s = student_code_for_catch + "/" + row_for_catch;
        }
        return FileName + ".html";
    }

    public static string CreateHTMLFile_forSem(DataTable dt, string std, string startdate, string FileName, string semester, string reopen, string curdate)
    {
        Int32 i = 0;
        string batchid = "";
        string student_code_for_catch = "";
        

        string row_for_catch = "";
        OperationClass operation = new OperationClass();
        try
        {
            string dataLogo = "";
            string path = HttpContext.Current.Server.MapPath("../Images/Picture3.png");

            if (!Directory.Exists(HttpContext.Current.Server.MapPath("../reportfiles/")))
                Directory.CreateDirectory(HttpContext.Current.Server.MapPath("../reportfiles/"));
            FileInfo ff = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/" + FileName + ".html"));
            if (ff.Exists)
                ff.Delete();
            string nextstd = "";
            nextstd = string.Format(@"select distinct roman_keyword from  tblclassmaster
            where acadmic_year={0}   and class_name=ltrim(rtrim('{2}'))", Convert.ToInt32(HttpContext.Current.Session["Year"]), batchid, std);

            string clas_roman = operation.ExecuteScalar4Command(nextstd);
            string schoolName = string.Format(@"select companyname from tblcompanymaster where isselected=1");
            string name = operation.ExecuteScalar4Command(schoolName);
            string schoolAddress = string.Format(@"select address from tblcompanymaster where isselected=1");
            string address = operation.ExecuteScalar4Command(schoolAddress);
            StringBuilder sb = new StringBuilder();
            DataTable dtGetWorkingDay = new DataTable();
            string GetRemarks = "";
            DataTable DTRemakrs = new DataTable();
            DataTable dtmain = new DataTable();


            int subject_count = 0;
            foreach (DataRow ro in dt.Rows)
            {
                string studentcode = "";
                studentcode = Convert.ToString(ro["Applicant_type"]);
                student_code_for_catch = studentcode;
                string select = string.Format(@"select b.Gr_Number,a.SurName+' '+ a.name +' '+ a.Father_Name as name,   
CONVERT(VARCHAR(10),Birth_date,103)Birth_date, 
b.Class_name,b.Division,b.Batch_Code,c.acadmicyear ,b.Roll_Number,a.Uid
from tblstudentmaster a,tbladmissionfeemaster b ,tblcompanymaster c 
where a.Student_Code=b.Applicant_type
and c.CompanyCode=b.Acadmic_Year
and b.Acadmic_Year={0} 
and b.Applicant_type!='new'
and b.Applicant_type='{1}'", Convert.ToInt32(HttpContext.Current.Session["Year"]), studentcode);

                DataTable dt_student_data = operation.GetTable4Command(select);

                string marksdata = string.Format(@"select [title] sub_code,title1[title],maxmarks,isnull (Marks,0)Marks from (
select * from (
select title[title1],subjectCode[title],sum(convert(int,isnull (maxmarks,0))) maxmarks from tblcoursemasterLD where acadmic_year={0} and  class_name='{3}' and maxmarks!='naa'  --and only_For_grade=0   
and semester={2}
group by subjectCode,title 
) as A
left join  

(
 select subjectcode[subjectcode1],sum(convert(int,isnull (Marks,0))) Marks from tblstudentMarksDetailsLD where StudentCode={1} and Acadmic_year={0} and Marks!='A'
 and semester={2}
 group by subjectcode
 )
 as B
 on a.[title]=b.[subjectcode1] 


left join  

(
select distinct(MinMarks)MinMarks_,subjectCode from tblcoursemasterLD where acadmic_year={0} and class_name='{3}' and maxmarks!='naa'
--and only_For_grade=0 
 )
 as C
 on a.[title]=C.subjectCode 
 ) as xx order by sub_code ", Convert.ToInt32(HttpContext.Current.Session["Year"]), studentcode, semester, std);





                DataTable dt_marks_data = operation.GetTable4Command(marksdata);
                bool is_procedure = true;
                DataSet DS = new DataSet();
                Hashtable ht = new Hashtable();
                ht.Add("@std", std);
                ht.Add("@STUDENT_CODE", studentcode);
                ht.Add("@acadmic_year", Convert.ToInt32(HttpContext.Current.Session["Year"]));
               
                ht.Add("@unit1", 3);
                ht.Add("@sem1", 1);
                ht.Add("@unit2", 4);
                ht.Add("@sem2", 2);
                dt_marks_data = operation.FetchDatatable("SP_ANNUAL_MARKS_ld", ht, is_procedure);


                for (int l = 0; l < dt_marks_data.Rows.Count; l++)
                {
                    DataRow paid = dt_marks_data.NewRow();
                    paid = dt_marks_data.Rows[l];

                    for (int k = 0; k < dt_marks_data.Columns.Count; k++)
                    {
                        if (paid[k].ToString() == null || paid[k].ToString() == "")
                        {
                            paid[k] = Convert.ToString("0");
                        }
                    }

                }
                int sum_Marks_unit1 = 0;
                int sum_Marks_sem1 = 0;
                int sum_max_Marks_unit1 = 0;
                int sum_max_Marks_sem1 = 0;
                int sum_Marks_unit2 = 0;
                int sum_Marks_sem2 = 0;
                int sum_max_Marks_unit2 = 0;
                int sum_max_Marks_sem2 = 0;


                foreach (DataRow dr in dt_marks_data.Rows)
                {
                    if (Convert.ToString(dr["for_only_display"]) == "0" && Convert.ToString(dr["only_For_grade"]) == "0")
                    {
                        sum_Marks_unit1 += Convert.ToInt32(dr["Marks_unit1"]);
                        sum_Marks_sem1 += Convert.ToInt32(dr["Marks_sem1"]);
                        sum_max_Marks_unit1 += Convert.ToInt32(dr["maxmarks_unit1"]);
                        sum_max_Marks_sem1 += Convert.ToInt32(dr["maxmarks_sem1"]);
                        sum_Marks_unit2 += Convert.ToInt32(dr["Marks_unit2"]);
                        sum_Marks_sem2 += Convert.ToInt32(dr["Marks_sem2"]);
                        sum_max_Marks_unit2 += Convert.ToInt32(dr["maxmarks_unit2"]);
                        sum_max_Marks_sem2 += Convert.ToInt32(dr["maxmarks_sem2"]);
                    }

                }
                int grand_marks1 = sum_Marks_unit1 + sum_Marks_sem1;
                int grand_maxmarks1 = sum_max_Marks_unit1 + sum_max_Marks_sem1;

                





                subject_count = dt_marks_data.Rows.Count;

                select = string.Format(@"SELECT * FROM   TBLLOGO_HEADER", Convert.ToInt32(HttpContext.Current.Session["Year"]), studentcode);
                DataTable dt_is_logo_header = operation.GetTable4Command(select);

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

                sb.Append("<br>");


                sb.Append("<div style='font-size:8.0pt; font-family:Calibri; border: solid 2px;'>");



                sb.Append("<table cellSpacing='0' cellPadding='0' style='font-size:30.0pt; font-family:Lucida Fax; width:100%; height: 150px;' >");


                sb.Append("<tr>");
                if (Convert.ToBoolean(dt_is_logo_header.Rows[0]["ISLOGO"]) == true)
                {
                    sb.Append("<td rowspan='5' style='text-align:left; width:18%;' >");
                    sb.Append("<img style='width: 129px;height: 111px;margin-bottom:6px;margin-bottom: 6px;margin-top:6px;margin-left: 36px;' src=\"" + MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/Picture3.png")) + "\"/></td>");
                    sb.Append("<td style='font-family:Times New Roman; font-size:14pt; text-align:center; padding-left: 300px;color:#17365D'><b>  &nbsp;&nbsp;&nbsp;</b></td>");
                }
                else
                {
                    sb.Append("<td rowspan='5' style='text-align:left; width:18%;' >");
                    sb.Append("</td>");
                    sb.Append("<td style='font-family:Times New Roman; font-size:14pt; text-align:center; padding-left: 300px;color:#17365D'><b>  &nbsp;&nbsp;&nbsp;</b></td>");
                }
                sb.Append("</tr>");
                string barcode = string.Format(@" https://barcode.tec-it.com/barcode.ashx?data=Name%3A{1}%0AStudent+Code%3A{0}%0AGR+Number%3A+{2}&code=QRCode&translate-esc=true&imagetype=Png&dmsize=Default&eclevel=L", studentcode, dt_student_data.Rows[0]["name"], dt_student_data.Rows[0]["GR_Number"]);
                if (Convert.ToBoolean(dt_is_logo_header.Rows[0]["ISHEADER"]) == true)
                {
                    sb.Append("<tr><td style='font-family:Cooper Black; font-size:25pt;'><b>" + name + "</b></td>");
                    sb.Append("<tr><td style='font-family:Times New Roman; font-size:13pt; padding-left: 395px;text-align:left;'><b>SECTION-" + Convert.ToString(dt_student_data.Rows[0]["Batch_Code"]).ToUpper() + "</b></td>");
                    if (Convert.ToBoolean(dt_is_logo_header.Rows[0]["ISBARCODE"]) == true)
                    {
                        sb.Append("<td><img style='width:92px;height:74px;margin-bottom:6px;margin-bottom: 6px;margin-top:0px;margin-left:6px;' src=\"" + barcode + "\"/></td></tr>");
                    }
                    else
                    {
                        sb.Append("<td></td></tr>");
                    }


                }
                else
                {
                    sb.Append("<tr><td style='font-family:Cooper Black; font-size:25pt; text-align:left;   ALIIGN: CENTER;ALIGN-CONTENT: CENTER;'><b></b></td>");
                    if (Convert.ToBoolean(dt_is_logo_header.Rows[0]["ISBARCODE"]) == true)
                    {
                        sb.Append("<td><img style='width:92px;height:74px;margin-bottom:6px;margin-bottom: 6px;margin-top:0px;margin-left:6px;' src=\"" + barcode + "\"/></td></tr>");
                    }
                    else
                    {
                        sb.Append("<td></td></tr>");
                    }
                }
                if (Convert.ToBoolean(dt_is_logo_header.Rows[0]["ISADRESS"]) == true)
                {
                    sb.Append("<tr> <td style='font-family:Times New Roman;font-size:13pt; padding-left: 230px;text-align:left; color:#17365D;'><b>" + address + "</b></td></tr>");
                }
                else
                {
                    sb.Append("<tr> <td style='font-family:Times New Roman;font-size:13pt; padding-left: 230px;text-align:left; color:#17365D;'><b></b></td></tr>");
                }





                sb.Append("<tr><td style='font-family:Times New Roman; font-size:10pt; text-align:left;color:#17365D'></b></td></tr>");
                sb.Append("<tr><td style='font-family:Times New Roman;font-size:10pt; text-align:left;color:#17365D''></b></td></tr>");





                sb.Append("</table>");

                sb.Append("<div style='margin-top:-1px;'>");
                string exam_header = "";
                exam_header = string.Format(@"IF EXISTS  (select *  from DISPLAY_EXAM_NAME where acadmic_year={0}  and exam_id={1})
begin 
select isnull (EXAM_NAME,'UPDATE EXAM NAME ') from DISPLAY_EXAM_NAME where acadmic_year={0}  and exam_id={1}
end 
else 
select 'UPDATE EXAM NAME ' ", Convert.ToInt32(HttpContext.Current.Session["Year"]), semester);
                exam_header = operation.ExecuteScalar4Command(exam_header);

                sb.Append("<center><font size='4 px'; family='calibri'><b style='font-size: 17px;font-family: initial;'>" + exam_header + "</b></font></center>");


                sb.Append("</div>");

                sb.Append("<div>");
                sb.Append("<table cellSpacing='0' cellPadding='2' style='font-size:15.0pt; font-family:Calibri; width:100%; height: 70px;'>");
                sb.Append("<tr>");
                sb.Append("<td style=' width:5%;background:lightgrey;' class='rightborder'><b>STD.</b></td>");
                sb.Append("<td style=' width:5%;background:lightgrey;' class='rightborder'><b>DIV.</b></td>");
                sb.Append("<td style=' width:7%;background:lightgrey;'  class='rightborder'><b>ROLL NO.</b></td>");
                sb.Append("<td style=' width:8%;background:lightgrey;' class='rightborder' ><b>G.R. NO.</b></td>");

                sb.Append("<td style=' width:25%;background:lightgrey;' class='rightborder'><b>STUDENT'S NAME</b></td>");
                sb.Append("<td style=' width:13%;background:lightgrey;' class='rightborder'><b>ACADEMIC YEAR</b></td>");
                sb.Append("<td style=' width:13%;background:lightgrey;' class='rightborder'><b>STUDENT'S ID</b></td>");
                sb.Append("<td style=' width:12%;background:lightgrey;' class='rightborder'><b>DATE OF BIRTH </b></td>");
                sb.Append("</tr>");
                sb.Append("<tr>");
                sb.Append("<td style=' width:5%' class='righttopborder'>" + Convert.ToString(dt_student_data.Rows[0]["Class_name"]).ToUpper() + "</td>");
                sb.Append("<td style=' width:5%' class='righttopborder'>" + Convert.ToString(dt_student_data.Rows[0]["Division"]).ToUpper() + "</td>");
                sb.Append("<td style=' width:7%' class='righttopborder'>" + Convert.ToString(dt_student_data.Rows[0]["Roll_Number"]).ToUpper() + "</td>");
                sb.Append("<td style=' width:8%' class='righttopborder'>" + Convert.ToString(dt_student_data.Rows[0]["Gr_Number"]).ToUpper() + "</td>");
                sb.Append("<td style=' width:25%' class='righttopborder'>" + Convert.ToString(dt_student_data.Rows[0]["name"]).ToUpper() + "</td>");
                sb.Append("<td style=' width:13%' class='righttopborder'>" + Convert.ToString(dt_student_data.Rows[0]["acadmicyear"]).ToUpper() + "</td>");
                sb.Append("<td style=' width:13%' class='righttopborder'>" + Convert.ToString(dt_student_data.Rows[0]["Uid"]).ToUpper() + "</td>");
                sb.Append("<td style=' width:12%' class='topborder'>" + Convert.ToString(dt_student_data.Rows[0]["Birth_date"]) + "</td>");
                sb.Append("</tr>");
                sb.Append("</table>");
                sb.Append("</div>");
                sb.Append("<br/>");
                sb.Append("<div style='margin-top:3px;' >");
                sb.Append("<table cellSpacing='0'cellPadding='2' style='font-size:16.0pt; font-family:Calibri; width:100%;'>");
                sb.Append(" <tr>");
                sb.Append(" <td rowspan='2' style='width:20%;background:lightgrey;' class='topborder'>  &nbsp; <b>       SUBJECTS</b>       </td>");
                sb.Append("<td colspan='2' style='width:10%;background:lightgrey;' class='lefttopborder'>    <b> FROMATIVE EVALUATION  </b>     </td>");
                sb.Append("<td colspan='2' style='width:10%;background:lightgrey;' class='lefttopborder'>    <b> SUMMATIVE EVALUATION  </b>     </td>");
                sb.Append("<td colspan='2' style='width:10%;background:lightgrey;' class='lefttopborder'>    <b> TOTAL   </b>     </td>");
                sb.Append("<td colspan='1' rowspan='2'  style='width:35%;background:lightgrey;' class='lefttopborder bottomborder'> <b> DESCRIPTIVE  REMARKS  </b>      </td>");
                sb.Append("<td colspan='3' style='width:29%;background:lightgrey;' class='lefttopborder'>    <b>         ATTENDANCE     </b>   </td>");
                sb.Append("</tr>");
                sb.Append("<tr>");
                sb.Append("<td class='signborder' style='font-size:13.0pt;width:6%;background:lightgrey;'>     <b>     OUT OF   </b>    </td>");
                sb.Append("<td class='signborder' style='font-size:13.0pt;width:6%;background:lightgrey;'>    <b>      GRADE   </b>     </td>");
                sb.Append("<td class='signborder' style='font-size:13.0pt;width:6%;background:lightgrey;'>     <b>     OUT OF   </b>    </td>");
                sb.Append("<td class='signborder' style='font-size:13.0pt;width:6%;background:lightgrey;'>    <b>      GRADE   </b>     </td>");
                sb.Append("<td class='signborder' style='font-size:13.0pt;width:6%;background:lightgrey;'>     <b>     OUT OF   </b>    </td>");
                sb.Append("<td class='signborder' style='font-size:13.0pt;width:6%;background:lightgrey;'>    <b>      GRADE   </b>     </td>");
                sb.Append("<td class='signborder' style='width:6%;font-size:13.0pt;background:lightgrey;'>   <b>       MONTH    </b>    </td>");
                sb.Append("<td class='signborder' style='width:7%;font-size:13.0pt;background:lightgrey;'>   <b>    WORKING <br/>DAYS    </b>    </td>");
                sb.Append("<td class='signborder' style='width:10%;font-size:13.0pt;background:lightgrey;'>  <b>        PRESENT <br/>DAYS   </b>   </td>");
                sb.Append("</tr>");
                int row = 0;
                string workingdays = "0";
                string presentdays = "0";
                int total_working_days = 0;
                int total_present_days = 0;
                select = string.Format(@"select A.*,isnull(SpecialProgress,'-')SpecialProgress,isnull(InterestHobbies,'-')InterestHobbies,isnull(Improvement,'-')Improvement from (
select Applicant_type from tbladmissionfeemaster where  acadmic_year={0}  AND Applicant_type !='NEW' AND Applicant_type ='{1}'
) as A
left join  

(
select Studentcode,isnull(SpecialProgress,'-')SpecialProgress,isnull(InterestHobbies,'-')InterestHobbies,isnull(Improvement,'-')Improvement 
 from tblStudentsRemarksDetailsForResult where acadmic_year={0} and Studentcode={1} and semester='{2}'
 )
 as B
 on a.Applicant_type=b.Studentcode", Convert.ToInt32(HttpContext.Current.Session["Year"]), studentcode, semester);
                DataTable dt_remark_data = operation.GetTable4Command(select);


                string selection_month = string.Format(@" select month_count from tbl_exam_selection_month where sem ={2} and acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"]), studentcode, semester);
                selection_month = operation.ExecuteScalar4Command(selection_month);
                #region old_code
                int priv_grp_id = 0;
                string absent = string.Format(@" select absents from tbl_absentmark", Convert.ToInt32(HttpContext.Current.Session["Year"]), studentcode, semester);
                absent = operation.ExecuteScalar4Command(absent);
                foreach (DataRow ro_marks_data in dt_marks_data.Rows)
                {
                    row++;
                    row_for_catch = Convert.ToString(row);
                    decimal obtainmarks_unit = 0;
                    decimal outof_unit = 0;
                    decimal obtainmarks_sem = 0;
                    decimal outof_sem = 0;
                    int unit_entrycount = 0, sem_entrycount = 0, unit_abcount = 0, sem_abcount = 0;
                    string group_count = string.Format(@" select   count ( distinct subjectCode)  from 
tblcoursemasterLD where acadmic_year={0} and class_name='{1}'
and group_id={2} ", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToString(dt_student_data.Rows[0]["Class_name"]).ToUpper(), Convert.ToInt32(ro_marks_data["group_id"]));
                    group_count = operation.ExecuteScalar4Command(group_count);
                    sb.Append("<tr>");
                   

                    sb.Append("<td class='startborder' colspan='1' align='left'  style='text-align: left;'>" + Convert.ToString(ro_marks_data["title"]) + "</td>");

                   
                    sb.Append("<td class='signborder'>" + (Convert.ToInt32(ro_marks_data["maxmarks_unit"]) > 0?Convert.ToString(ro_marks_data["maxmarks_unit"]) : "-") + "</td>");
          
                   
                    string grade = "";


                    if (Convert.ToInt32(ro_marks_data["group_id"]) == 0)
                    {
                        if (Convert.ToInt32(ro_marks_data["unit_entrycount"]) == Convert.ToInt32(ro_marks_data["unit_absentcount"]))
                        {
                            sb.Append("<td class='signborder'>" + (Convert.ToInt32(ro_marks_data["maxmarks_unit"]) > 0 ? absent : "-") + "</td>");
                        }
                        else {
                            grade = Getgradeandpoints(Convert.ToDecimal(ro_marks_data["Marks_unit"]), Convert.ToDecimal(ro_marks_data["maxmarks_unit"]), 0);
                            sb.Append("<td class='signborder'>" + (Convert.ToInt32(ro_marks_data["maxmarks_unit"]) > 0 ? grade : "-") + "</td>");
                        }
                           
                        
                        

                        sb.Append("<td class='signborder'>" + (Convert.ToInt32(ro_marks_data["maxmarks_sem"]) > 0 ? Convert.ToString(ro_marks_data["maxmarks_sem"]) : "-") + "</td>");

                        if (Convert.ToInt32(ro_marks_data["sem_entrycount"]) == Convert.ToInt32(ro_marks_data["sem_absentcount"]))
                        {
                            sb.Append("<td class='signborder'>" + (Convert.ToInt32(ro_marks_data["maxmarks_sem"]) > 0 ? absent : "-") + "</td>");
                        }
                        else
                        {
                            grade = Getgradeandpoints(Convert.ToDecimal(ro_marks_data["Marks_sem"]), Convert.ToDecimal(ro_marks_data["maxmarks_sem"]), 0);
                            sb.Append("<td class='signborder'>" + (Convert.ToInt32(ro_marks_data["maxmarks_sem"]) > 0 ? grade : "-") + "</td>");
                        }
                       
                        sb.Append("<td class='signborder'>" + Convert.ToString(Convert.ToInt32(ro_marks_data["maxmarks_unit"]) + Convert.ToInt32(ro_marks_data["maxmarks_sem"])) + "</td>");
                        grade = Getgradeandpoints(Convert.ToDecimal(ro_marks_data["Marks_unit"]) + Convert.ToDecimal(ro_marks_data["Marks_sem"]), Convert.ToDecimal(ro_marks_data["maxmarks_unit"]) + Convert.ToDecimal(ro_marks_data["maxmarks_sem"]), 0);
                        sb.Append("<td class='signborder'>" + grade + "</td>");
                    }
                    else
                    {
                        if (priv_grp_id == Convert.ToInt32(ro_marks_data["group_id"]))
                        {
                            sb.Append("<td class='signborder'>" + (Convert.ToInt32(ro_marks_data["maxmarks_sem"]) > 0 ? Convert.ToString(ro_marks_data["maxmarks_sem"]) : "-") + "</td>");
                            sb.Append("<td class='signborder'>" + (Convert.ToInt32(Convert.ToInt32(ro_marks_data["maxmarks_unit"]) + Convert.ToInt32(ro_marks_data["maxmarks_sem"])) > 0 ? Convert.ToString(Convert.ToInt32(ro_marks_data["maxmarks_unit"]) + Convert.ToInt32(ro_marks_data["maxmarks_sem"])) : "-") + "</td>");
                        }
                        else
                        {
                            priv_grp_id = Convert.ToInt32(ro_marks_data["group_id"]);
                            obtainmarks_unit = 0;
                            outof_unit = 0;
                            obtainmarks_sem = 0;
                            outof_sem = 0;
                            priv_grp_id = Convert.ToInt32(ro_marks_data["group_id"]);
                           
                            foreach (DataRow dr in dt_marks_data.Rows)
                            {
                                if (Convert.ToString(dr["group_id"]) == Convert.ToString(priv_grp_id))
                                {
                                    obtainmarks_unit += Convert.ToInt32(dr["Marks_unit"]);
                                    outof_unit += Convert.ToInt32(dr["maxmarks_unit"]);
                                    obtainmarks_sem += Convert.ToInt32(dr["Marks_sem"]);
                                    outof_sem += Convert.ToInt32(dr["maxmarks_sem"]);
                                    unit_entrycount += Convert.ToInt32(dr["unit_entrycount"]);
                                    unit_abcount += Convert.ToInt32(dr["unit_absentcount"]);
                                    sem_entrycount += Convert.ToInt32(dr["unit_entrycount"]);
                                    sem_abcount += Convert.ToInt32(dr["sem_absentcount"]);
                                }

                            }
                            if (unit_entrycount== unit_abcount)
                            {
                                sb.Append("<td class='signborder' rowspan='" + group_count + "'>" + (outof_unit > 0 ? absent : "-") + "</td>");
                            }
                            else{
                                grade = Getgradeandpoints(Convert.ToDecimal(obtainmarks_unit), Convert.ToDecimal(outof_unit), 0);
                                sb.Append("<td class='signborder' rowspan='" + group_count + "'>" + (outof_unit > 0 ? grade : "-") + "</td>");
                            } 
             
                            sb.Append("<td class='signborder'>" + (Convert.ToInt32(ro_marks_data["maxmarks_sem"]) > 0 ? Convert.ToString(ro_marks_data["maxmarks_sem"]) : "-") + "</td>");

                            if (sem_entrycount == sem_abcount)
                            {
                                sb.Append("<td class='signborder' rowspan='" + group_count + "'>" + (outof_sem > 0 ? absent : "-") + "</td>");
                            }
                            else {
                                grade = Getgradeandpoints(Convert.ToDecimal(obtainmarks_sem), Convert.ToDecimal(outof_sem), 0);

                                sb.Append("<td class='signborder' rowspan='" + group_count + "'>" + (outof_sem > 0 ? grade : "-") + "</td>");
                            }
                                




                            sb.Append("<td class='signborder'>" + Convert.ToString(Convert.ToInt32(ro_marks_data["maxmarks_unit"]) + Convert.ToInt32(ro_marks_data["maxmarks_sem"])) + "</td>");
                            grade = Getgradeandpoints(Convert.ToDecimal(ro_marks_data["Marks_unit"]) + Convert.ToDecimal(ro_marks_data["Marks_sem"]), Convert.ToDecimal(ro_marks_data["maxmarks_unit"]) + Convert.ToDecimal(ro_marks_data["maxmarks_sem"]), 0);
                            sb.Append("<td class='signborder' rowspan='" + group_count + "'>" + grade + "</td>");
                        
                        }
                    
                    }
                  
                    

                    if (row == 1)
                    {
                        sb.Append("<td class='signborder'><u><b>SPECIAL PROGRESS</b></u></td>");

                    }
                    else if (row == 2)
                    {
                        sb.Append("<td rowspan='3'  class='signborder'>" + Convert.ToString(dt_remark_data.Rows[0]["SpecialProgress"]).ToUpper() + "</td>");

                    }
                    else if (row == 5)
                    {
                        sb.Append("<td class='signborder'><u><b>INTEREST HOBBIES</b></u></td>");

                    }
                    else if (row == 6)
                    {
                        sb.Append("<td rowspan='3'  class='signborder'>" + Convert.ToString(dt_remark_data.Rows[0]["InterestHobbies"]).ToUpper() + "</td>");

                    }
                    else if (row == 9)
                    {
                        sb.Append("<td class='signborder'><u><b>IMPROVEMENT</b></u></td>");

                    }
                    else if (row == 10)
                    {
                        sb.Append("<td rowspan='3'  class='signborder'>" + Convert.ToString(dt_remark_data.Rows[0]["Improvement"]).ToUpper() + "</td>");

                    }


                    else if (row > 12)
                    {
                        sb.Append("<td class='signborder'></td>");
                    }
                    else
                    {
                        ///  sb.Append("<td class='signborder'><b>-</b></td>");
                    }

                    string sql1 = "0";

                    sql1 = string.Format(@" 
select a.[Month],isnull (b.workingdaycount,0)workingdaycount,isnull(c.Present,0) Present from (
select xx.[Month],xx.MonthID,xx.month_no from [GetMonth] xx
) as A
left join  
(
 select isnull (workingdaycount,0)workingdaycount,class_id,acadmic_year,month_id from tbl_working_day_examination  where class_id='{2}' and acadmic_year={0}
 )
 as B
 on a.MonthID=b.month_id 
 and b.class_id='{2}' 
 left join  
(
 select isnull (Present,0)Present,AttendenceMonth  from tblstudentattendencedetailsmonthly  where Class_Name='{2}'  and StudentCode={1} and Acadmic_year={0}
 )
 as c

on a.month_no =c.AttendenceMonth

where MonthID={3}", Convert.ToInt32(HttpContext.Current.Session["Year"]), studentcode, std, row);

                    DataTable dt_for_attendance = operation.GetTable4Command(sql1);

                    if (row > 12)
                    {
                        sb.Append("<td style=' width:5%' class='signborder'>-</td>");
                        sb.Append("<td style=' width:5%' class='signborder'>-</td>");
                        sb.Append("<td style=' width:5%' class='signborder'>-</td>");
                    }
                    else
                    {

                        if (Convert.ToInt32(selection_month) >= row)
                        {
                            sb.Append("<td style=' width:5%' class='signborder'>" + Convert.ToString(dt_for_attendance.Rows[0]["Month"]).ToUpper() + "</td>");
                            sb.Append("<td style=' width:5%' class='signborder'>" + Convert.ToString(dt_for_attendance.Rows[0]["workingdaycount"]).ToUpper() + "</td>");
                            sb.Append("<td style=' width:5%' class='signborder'>" + Convert.ToString(dt_for_attendance.Rows[0]["Present"]).ToUpper() + "</td>");
                            total_present_days += Convert.ToInt32(dt_for_attendance.Rows[0]["Present"]);
                            total_working_days += Convert.ToInt32(dt_for_attendance.Rows[0]["workingdaycount"]);
                        }
                        else
                        {
                            sb.Append("<td style=' width:5%' class='signborder'>-</td>");
                            sb.Append("<td style=' width:5%' class='signborder'>-</td>");
                            sb.Append("<td style=' width:5%' class='signborder'>-</td>");


                        }
                    }
                    sb.Append("</tr>");
                }


                //sb.Append("</tr>");


                if (subject_count < 12)
                {
                    row++;
                    for (int s = row; s <= 12; s++)
                    {


                        sb.Append("<tr>");
                        sb.Append("<td class='startborder'>-</td>");
                        sb.Append("<td class='signborder'>-</td>");
                        sb.Append("<td class='signborder'>-</td>");
                        sb.Append("<td class='signborder'>-</td>");
                        sb.Append("<td class='signborder'>-</td>");
                        sb.Append("<td class='signborder'>-</td>");
                        sb.Append("<td class='signborder'>-</td>");


                        if (s == 1)
                        {
                            sb.Append("<td class='signborder'><u><b>SpecialProgress</b></u></td>");

                        }
                        else if (s == 2)
                        {
                            sb.Append("<td rowspan='3'  class='signborder'>" + Convert.ToString(dt_remark_data.Rows[0]["SpecialProgress"]).ToUpper() + "</td>");

                        }
                        else if (s == 5)
                        {
                            sb.Append("<td class='signborder'><u><b>INTEREST HOBBIES</b></u></td>");

                        }
                        else if (s == 6)
                        {
                            sb.Append("<td rowspan='3'  class='signborder'>" + Convert.ToString(dt_remark_data.Rows[0]["InterestHobbies"]).ToUpper() + "</td>");

                        }
                        else if (s == 9)
                        {
                            sb.Append("<td class='signborder'><u><b>IMPROVEMENT</b></u></td>");

                        }
                        else if (s == 10)
                        {
                            sb.Append("<td rowspan='3'  class='signborder'>" + Convert.ToString(dt_remark_data.Rows[0]["Improvement"]).ToUpper() + "</td>");

                        }
                        string sql1 = "0";

                        sql1 = string.Format(@" 
select a.[Month],isnull (b.workingdaycount,0)workingdaycount,isnull(c.Present,0) Present from (
select xx.[Month],xx.MonthID,xx.month_no from [GetMonth] xx
) as A
left join  
(
 select isnull (workingdaycount,0)workingdaycount,class_id,acadmic_year,month_id from tbl_working_day_examination  where class_id='{2}' and acadmic_year={0}
 )
 as B
 on a.MonthID=b.month_id 
 and b.class_id='{2}' 
 left join  
(
 select isnull (Present,0)Present,AttendenceMonth  from tblstudentattendencedetailsmonthly  where Class_Name='{2}'  and StudentCode={1} and Acadmic_year={0}
 )
 as c

on a.month_no=c.AttendenceMonth

where MonthID={3}", Convert.ToInt32(HttpContext.Current.Session["Year"]), studentcode, std, s);

                        DataTable dt_for_attendance = operation.GetTable4Command(sql1);
                        if (Convert.ToInt32(selection_month) >= row)
                        {
                            sb.Append("<td style=' width:5%' class='signborder'>" + Convert.ToString(dt_for_attendance.Rows[0]["Month"]).ToUpper() + "</td>");
                            sb.Append("<td style=' width:5%' class='signborder'>" + Convert.ToString(dt_for_attendance.Rows[0]["workingdaycount"]).ToUpper() + "</td>");
                            sb.Append("<td style=' width:5%' class='signborder'>" + Convert.ToString(dt_for_attendance.Rows[0]["Present"]).ToUpper() + "</td>");
                            total_present_days += Convert.ToInt32(dt_for_attendance.Rows[0]["Present"]);
                            total_working_days += Convert.ToInt32(dt_for_attendance.Rows[0]["workingdaycount"]);
                        }
                        else
                        {
                            sb.Append("<td style=' width:5%' class='signborder'>-</td>");
                            sb.Append("<td style=' width:5%' class='signborder'>-</td>");
                            sb.Append("<td style=' width:5%' class='signborder'>-</td>");
                        }

                        sb.Append("</tr>");
                        row++;
                    }



                }

                #endregion old_code

                sb.Append("<tr>");
                string grossgrade = "";

                sb.Append("<td class='signborder'><b>GRAND TOTAL</b></td>");
                sb.Append("<td class='signborder'><b>" + sum_max_Marks_unit1 + "</b></td>");
                grossgrade = Getgradeandpoints(Convert.ToDecimal(sum_Marks_unit1), Convert.ToDecimal(sum_max_Marks_unit1), 0);
                sb.Append("<td class='signborder'><b>" + Convert.ToString(grossgrade) + "</b></td>");




                sb.Append("<td class='signborder'><b>" + sum_max_Marks_sem1 + "</b></td>");
                grossgrade = Getgradeandpoints(Convert.ToDecimal(sum_Marks_sem1), Convert.ToDecimal(sum_max_Marks_sem1), 0);
                sb.Append("<td class='signborder'><b>" + Convert.ToString(grossgrade) + "</b></td>");




                sb.Append("<td class='signborder'><b>" + grand_maxmarks1 + "</b></td>");
                grossgrade = Getgradeandpoints(Convert.ToDecimal(grand_marks1), Convert.ToDecimal(grand_maxmarks1), 0);
                sb.Append("<td class='signborder'><b>" + Convert.ToString(grossgrade) + "</b></td>");




                sb.Append("<td class='signborder'><b></b></td>");
                sb.Append("<td class='signborder'><b>TOTAL</b></td>");
                sb.Append("<td class='signborder'><b>" + Convert.ToString(total_working_days) + "</b></td>");
                sb.Append("<td class='signborder'><b>" + Convert.ToString(total_present_days) + "</b></td>");
                sb.Append("</tr>");


                sb.Append("<tr>");
                sb.Append("</tr>");
                sb.Append("</table>");
                sb.Append("</div>");
                sb.Append("<div>");




                sb.Append("<table cellspacing='0' cellpadding='2' style='font-size:13.0pt; font-family:Calibri; width:100%; background:white;margin-top:10px;'><tr>");
                //if (curdate != "" && curdate != "-")
                //{
                //    sb.Append("<td colspan='2' style='width:25%; text-align: left;' align='left' ><b>RESULT DECLARED ON : " + curdate + "</b></td></tr>");
                //}
                //else if (curdate == "-")
                //{
                //    curdate = "";
                //    sb.Append("<td colspan='2' style='width:25%; text-align: left;' align='left' class='leftborder'><b>RESULT DECLARED ON: " + curdate + "</b></td></tr>");
                //}



                if (curdate != "" && curdate != "-")
                {
                    sb.Append("<td colspan='2' style='width:25%; text-align: left;' align='left' ><b>RESULT DECLARED ON : " + curdate + "</b></td>");
                    ///sb.Append("<td colspan='4' style='width:25%; text-align: left;' align='right' class='leftborder'><b>SCHOOL REOPEN  : " + reopen + "</b></td></tr>");
                }
                else
                {
                    sb.Append("<td colspan='2' style='width:25%; text-align: left;' align='left' ><b></b></td>");
                }
                if (reopen != "" && reopen != "-")
                {

                    sb.Append("<td colspan='4' style='width:25%; text-align: right;' align='right' class=''><b>SCHOOL REOPEN  : " + reopen + "</b></td></tr>");
                }
                else
                {
                    sb.Append("<td colspan='2' style='width:25%; text-align: right;' align='right' ><b></b></td>");
                }

                sb.Append("</tr>");

                sb.Append("<tr><td colspan='2' style='width:31%;' align='center' class='bottomtopborder'><b>Grade Key</b></td>");



                string signature = string.Format(@"select * from  (
 select A.*,ISNULL (B.FIRST_HEADER_NAME,'')FIRST_HEADER_NAME,
 ISNULL (B.SECOND_HEADER_NAME,'')SECOND_HEADER_NAME,
 ISNULL (B.THIRD_HEADER_NAME,'')THIRD_HEADER_NAME from (
select BatchId,BatchCode from tblbatchcodeMaster WHERE Acadmic_year={0} 
) as A
left join  

(
 SELECT *
  FROM  DISPLAY_signature_header_NAME WHERE acadmic_year={0} 
 )
 as B
 on a.BatchId=b.BatchId
 ) as final where 
BatchCode='{1}'", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToString(dt_student_data.Rows[0]["Batch_Code"]).ToUpper());

                DataTable dt_for_signature_head = operation.GetTable4Command(signature);
                sb.Append("<td rowspan='6' style='vertical-align:bottom; width:20%;' align='center' class='lefttopborder'><b>" + Convert.ToString(dt_for_signature_head.Rows[0]["FIRST_HEADER_NAME"]).ToUpper() + "</b></td>");
                sb.Append("<td rowspan='6' style='vertical-align:bottom; width:19%;' align='center' class='lefttopborder'><b>" + Convert.ToString(dt_for_signature_head.Rows[0]["SECOND_HEADER_NAME"]).ToUpper() + " </b></td>");
                sb.Append("<td rowspan='6' style='vertical-align:bottom; width:21%;' align='center' class='lefttopborder'><b>" + Convert.ToString(dt_for_signature_head.Rows[0]["THIRD_HEADER_NAME"]).ToUpper() + "</b></td>");
                sb.Append("</tr>");
                sb.Append("<tr>");
                sb.Append("<td style='width:10%;text-align:left;'>A-EXCELLENT</td>");
                sb.Append("<td style='width:19%; text-align:left' class='leftborder'>75% & Above</td>");

                sb.Append("</tr>");
                sb.Append("<tr>");
                sb.Append("<td style='width:10%; text-align:left' class='topborder'>B-VERY GOOD</td>");
                sb.Append("<td style='width:19%; text-align:left' class='signborder'>60% - 74%</td>");
                sb.Append("</tr>");
                sb.Append("<tr>");
                sb.Append("<td style='width:10%; text-align:left' class='topborder'>C-GOOD</td>");
                sb.Append("<td style='width:19%; text-align:left'  class='signborder'>50% - 59%</td>");
                sb.Append("</tr>");
                sb.Append("<tr>");
                sb.Append("<td style='width:10%; text-align:left' class='topborder'>D-SATISFACTORY</td>");
                sb.Append("<td style='width:19%; text-align:left' class='signborder'>35% - 49%</td>");
                sb.Append("</tr>");
                sb.Append("</tr>");
                sb.Append("<tr>");
                sb.Append("<td style='width:10%; text-align:left' class='topborder'>E-NOT SATISFACTORY</td>");
                sb.Append("<td style='width:19%; text-align:left' class='signborder'>0% - 34%</td>");
                sb.Append("</tr>");
                sb.Append("</table>");


                sb.Append("</div>");
                sb.Append("</div>");

                sb.Append("<p style='page-break-after:always'></p>");

            }










            #region old_html
            //                for (var w = 0; w < 10; w++)
            //                {
            //                    if (dtsubject.Rows.Count > w)
            //                    {
            //                        dvsubjectwise = new DataView(dtnew, "subjectcode='" + Convert.ToString(dtsubject.Rows[w][0]) + "'", "", DataViewRowState.CurrentRows);

            //                        dtsubwisemew = dvsubjectwise.ToTable();
            //                    }

            //                    if (dtsubwisemew != null && dtsubwisemew.Rows.Count > 0)
            //                    {
            //                        for (var z = 0; z < dtsubwisemew.Rows.Count; z++)
            //                        {
            //                            sb.Append("<tr>");
            //                            decimal femarks = 0, semarks = 0, femaxmarks = 0, semaxmarks = 0, fesetotalmarks = 0, fesetotalmaxmarks = 0;

            //                            femarks = (Convert.ToDecimal(Convert.ToDecimal(dtsubwisemew.Rows[z]["TotalStud1"].ToString() == "-" ? "0" : dtsubwisemew.Rows[z]["TotalStud1"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["TotalStud1"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["TotalStud1"])
            //                            ));
            //                            semarks = (Convert.ToDecimal(Convert.ToDecimal(dtsubwisemew.Rows[z]["TotalStud2"].ToString() == "-" ? "0" : dtsubwisemew.Rows[z]["TotalStud2"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["TotalStud2"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["TotalStud2"])
            //                            ));
            //                            femaxmarks = (Convert.ToDecimal(Convert.ToDecimal(dtsubwisemew.Rows[z]["TotalMax1"].ToString() == "-" ? "0" : dtsubwisemew.Rows[z]["TotalMax1"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["TotalMax1"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["TotalMax1"])
            //                                ));
            //                            semaxmarks = (Convert.ToDecimal(Convert.ToDecimal(dtsubwisemew.Rows[z]["TotalMax2"].ToString() == "-" ? "0" : dtsubwisemew.Rows[z]["TotalMax2"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["TotalMax2"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["TotalMax2"])
            //                            ));

            //                            fesetotalmarks = semarks;

            //                            fesetotalmaxmarks = semaxmarks;
            //                            string attendance = "";
            //                            string presentday = "";

            //                            if (dtsubject.Rows.Count > w)
            //                            {
            //                                Totalfemaxmarks += femaxmarks;
            //                                Totalfesetotalmarks += fesetotalmarks;

            //                                totalperp = ((Totalfesetotalmarks / Totalfemaxmarks) * 100);
            //                                fesetotalgrade3 = Getgradeandpoints(Totalfesetotalmarks, Totalfemaxmarks, 0);
            //                            }


            //                            for (i = 1; i < 10; i++)
            //                            {
            //                                switch (i)
            //                                {
            //                                    case 1:
            //                                        if (dtsubject.Rows.Count > w)
            //                                        {
            //                                            sb.Append("<td style='text-align:left; ' class='startborder'>&nbsp;&nbsp;" + Convert.ToString(dtsubwisemew.Rows[z]["subjecttitle"]) + "</td>");
            //                                        }
            //                                        else if (w == 9)
            //                                        {
            //                                            sb.Append("<td style='text-align:left; ' class='startborder'><b>&nbsp;&nbsp;GRAND TOTAL<b></td>");
            //                                        }
            //                                        else
            //                                            sb.Append("<td style='text-align:left; ' class='startborder'>&nbsp;&nbsp;</td>");
            //                                        break;
            //                                    case 2:
            //                                        if (femaxmarks == 0)
            //                                            sb.Append("<td class='signborder'>-</td>");
            //                                        else if (w == 11)
            //                                            sb.Append("<td class='signborder'>&nbsp;</td>");
            //                                        else if (w == 9)
            //                                            sb.Append("<td class='signborder'>" + Convert.ToString(Totalfemaxmarks) + "</td>");
            //                                        else
            //                                            sb.Append("<td class='signborder'>" + Convert.ToString(femaxmarks) + "</td>");
            //                                        break;
            //                                    case 3:
            //                                        if (femaxmarks == 0)
            //                                            sb.Append("<td class='signborder'>-</td>");
            //                                        else if (w == 11)
            //                                            sb.Append("<td class='signborder'>&nbsp;</td>");
            //                                        else if (w == 9)
            //                                            sb.Append("<td class='signborder'>" + Convert.ToString(Totalfesetotalmarks) + "</td>");
            //                                        else
            //                                            sb.Append("<td class='signborder'>" + Convert.ToString(fesetotalmarks) + "</td>");
            //                                        break;
            //                                    case 4:
            //                                        if (femaxmarks == 0)
            //                                            sb.Append("<td class='signborder'>-</td>");
            //                                        else if (w == 11)
            //                                            sb.Append("<td class='signborder'>&nbsp;</td>");
            //                                        else if (w == 9)
            //                                            sb.Append("<td class='signborder'>" + Convert.ToString(decimal.Round(totalperp, 0, MidpointRounding.AwayFromZero)) + "</td>");
            //                                        else
            //                                        {
            //                                            decimal totalperp2 = 0;
            //                                            sb.Append("<td class='signborder'>" + Convert.ToString(decimal.Round(totalperp2 = (fesetotalmarks / fesetotalmaxmarks) * 100, 0, MidpointRounding.AwayFromZero)) + "</td>");
            //                                        }
            //                                        break;

            //                                    case 7:
            //                                        string fesetotalgrade = Getgradeandpoints(fesetotalmarks, fesetotalmaxmarks, 0);



            //                                        if (w == 9)
            //                                            sb.Append("<td class='signborder'>" + Convert.ToString(fesetotalgrade3) + "</td>");
            //                                        else if (dtsubject.Rows.Count > w)
            //                                        {
            //                                            //sb.Append("<td class='signborder'>" + Convert.ToString(fesetotalgrade) + "</td>");
            //                                            sb.Append("<td class='signborder'>" + Convert.ToString(fesetotalgrade) + "</td>");

            //                                        }
            //                                        else
            //                                        {
            //                                            sb.Append("<td class='signborder'></td>");
            //                                        }
            //                                        break;
            //                                    case 8:

            //                                        if (w == 5)
            //                                        {
            //                                            sb.Append("<td style='text-align:center;' class='leftborder bottomborder topborder'><b>Conduct</b></td>");
            //                                        }

            //                                       /* else   if (w == 9)
            //                                        {
            //                                      //   string   totalperpstring = string.Format("{0:0}", totalperp);

            //                                            sb.Append("<td class='signborder'><b>" + decimal.Round(Convert.ToDecimal(totalperp), 2, MidpointRounding.AwayFromZero) + " </b></td>");
            //                                        }*/


            //                                        else if (w == 6)
            //                                        {
            //                                            //sb.Append("<td style='text-align:center;  ' class='leftborder bottomborder topborder'><b>PERCENTAGE</b></td>");
            //                                            if (DTRemakrs.Rows.Count > 0)
            //                                            {
            //                                                sb.Append("<td class='leftborder'  colspan='1' >" + Convert.ToString(DTRemakrs.Rows[0]["interesthobbies"]) + "</td>");
            //                                            }
            //                                            else
            //                                            {
            //                                                //sb.Append("<td class='leftborder' colspan='4' >&emsp;</td>");
            //                                                sb.Append("<td style='text-align:center;  ' class='leftborder'></td>");

            //                                            }
            //                                            //  sb.Append("<td style='text-align:center;  ' class='leftborder bottomborder topborder'><b>Conduct</b></td>");
            //                                        }
            //                                        else if (w == 0)
            //                                        {
            //                                            //sb.Append("<td style='text-align:center;  ' class='leftborder bottomborder topborder'><b>PERCENTAGE</b></td>");
            //                                            if (DTRemakrs.Rows.Count > 0)
            //                                            {
            //                                                sb.Append("<td class='leftborder'  colspan='1' >" + Convert.ToString(DTRemakrs.Rows[0]["specialprogress"]) + "</td>");
            //                                            }
            //                                            else
            //                                            {
            //                                                //sb.Append("<td class='leftborder' colspan='4' >&emsp;</td>");
            //                                                sb.Append("<td style='text-align:center;  ' class='leftborder'></td>");

            //                                            }
            //                                            //  sb.Append("<td style='text-align:center;  ' class='leftborder bottomborder topborder'><b>Conduct</b></td>");
            //                                        }
            //                                        else
            //                                        {
            //                                            sb.Append("<td class='leftborder'>&nbsp;</td>");
            //                                        }
            //                                        break;
            //                                    case 9:
            //                                        string totalpresent = "";
            //                                        // string totp = "0";
            //                                        //string attendance = "";
            //                                        #region
            //                                        if (semester == "1" || semester == "3" || semester == "2" || semester == "4")
            //                                        {
            //                                            if (w == 0)
            //                                            {
            //                                                sb.Append("<td class='signborder'>Jun</td>");


            //                                                totalpresent = string.Format(@"  select present from  tblstudentattendencedetailsmonthly  where acadmic_year={0} 
            //and StudentCode={1} and AttendenceMonth='6' 
            //", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));
            //                                                attendance = operation.ExecuteScalar4Command(totalpresent);
            //                                                string sql1 = "";
            //                                                sql1 = string.Format(@"select Jun from tblworkingdaymaster where  acadmic_year={1}  and class='{0}'", standard, Convert.ToInt32(HttpContext.Current.Session["Year"]));
            //                                                days = operation.ExecuteScalar4Command(sql1);

            //                                                totaldays = totaldays + (Convert.ToInt32(attendance == "" ? "0" : attendance));

            //                                                if (days == "0")
            //                                                {
            //                                                    days = "";
            //                                                }
            //                                                if (attendance == "0")
            //                                                {
            //                                                    attendance = "";
            //                                                }

            //                                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
            //                                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
            //                                            }
            //                                            else if (w == 1)
            //                                            {
            //                                                sb.Append("<td class='signborder'>July</td>");


            //                                                totalpresent = string.Format(@"  select present from  tblstudentattendencedetailsmonthly  where acadmic_year={0} 
            //and StudentCode={1} and AttendenceMonth='7' 
            //", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));
            //                                                attendance = operation.ExecuteScalar4Command(totalpresent);
            //                                                string sql1 = "";
            //                                                sql1 = string.Format(@"select July from tblworkingdaymaster where  acadmic_year={1}  and class='{0}'", standard, Convert.ToInt32(HttpContext.Current.Session["Year"]));
            //                                                days = operation.ExecuteScalar4Command(sql1);

            //                                                totaldays = totaldays + (Convert.ToInt32(attendance == "" ? "0" : attendance));

            //                                                if (days == "0")
            //                                                {
            //                                                    days = "";
            //                                                }
            //                                                if (attendance == "0")
            //                                                {
            //                                                    attendance = "";
            //                                                }

            //                                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
            //                                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
            //                                            }
            //                                            else if (w == 2)
            //                                            {
            //                                                sb.Append("<td class='signborder'>Aug</td>");


            //                                                totalpresent = string.Format(@"  select present from  tblstudentattendencedetailsmonthly  where acadmic_year={0} 
            //and StudentCode={1} and AttendenceMonth='8' 
            //", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));
            //                                                attendance = operation.ExecuteScalar4Command(totalpresent);
            //                                                string sql1 = "";
            //                                                sql1 = string.Format(@"select Aug from tblworkingdaymaster where  acadmic_year={1}  and class='{0}'", standard, Convert.ToInt32(HttpContext.Current.Session["Year"]));
            //                                                days = operation.ExecuteScalar4Command(sql1);

            //                                                totaldays = totaldays + (Convert.ToInt32(attendance == "" ? "0" : attendance));

            //                                                if (days == "0")
            //                                                {
            //                                                    days = "";
            //                                                }
            //                                                if (attendance == "0")
            //                                                {
            //                                                    attendance = "";
            //                                                }

            //                                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
            //                                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
            //                                            }
            //                                            else if (w == 3)
            //                                            {
            //                                                sb.Append("<td class='signborder'>Sep</td>");


            //                                                totalpresent = string.Format(@"  select present from  tblstudentattendencedetailsmonthly  where acadmic_year={0} 
            //and StudentCode={1} and AttendenceMonth='9' 
            //", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));
            //                                                attendance = operation.ExecuteScalar4Command(totalpresent);
            //                                                string sql1 = "";
            //                                                sql1 = string.Format(@"select sep from tblworkingdaymaster where  acadmic_year={1}  and class='{0}'", standard, Convert.ToInt32(HttpContext.Current.Session["Year"]));
            //                                                days = operation.ExecuteScalar4Command(sql1);

            //                                                totaldays = totaldays + (Convert.ToInt32(attendance == "" ? "0" : attendance));

            //                                                if (days == "0")
            //                                                {
            //                                                    days = "";
            //                                                }
            //                                                if (attendance == "0")
            //                                                {
            //                                                    attendance = "";
            //                                                }

            //                                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
            //                                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
            //                                            }
            //                                            else if (w == 4)
            //                                            {
            //                                                sb.Append("<td class='signborder'>Oct</td>");


            //                                                totalpresent = string.Format(@"  select present from  tblstudentattendencedetailsmonthly  where acadmic_year={0} 
            //and StudentCode={1} and AttendenceMonth='10' 
            //", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));
            //                                                attendance = operation.ExecuteScalar4Command(totalpresent);
            //                                                string sql1 = "";
            //                                                sql1 = string.Format(@"select oct from tblworkingdaymaster where  acadmic_year={1}  and class='{0}'", standard, Convert.ToInt32(HttpContext.Current.Session["Year"]));
            //                                                days = operation.ExecuteScalar4Command(sql1);

            //                                                totaldays = totaldays + (Convert.ToInt32(attendance == "" ? "0" : attendance));

            //                                                if (days == "0")
            //                                                {
            //                                                    days = "";
            //                                                }
            //                                                if (attendance == "0")
            //                                                {
            //                                                    attendance = "";
            //                                                }

            //                                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
            //                                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
            //                                            }

            //                                            else if (w == 5)
            //                                            {
            //                                                sb.Append("<td class='signborder'>Nov</td>");


            //                                                totalpresent = string.Format(@"  select present from  tblstudentattendencedetailsmonthly  where acadmic_year={0} 
            //and StudentCode={1} and AttendenceMonth='11' 
            //", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));
            //                                                attendance = operation.ExecuteScalar4Command(totalpresent);
            //                                                string sql1 = "";
            //                                                sql1 = string.Format(@"select Nov from tblworkingdaymaster where  acadmic_year={1}  and class='{0}'", standard, Convert.ToInt32(HttpContext.Current.Session["Year"]));
            //                                                days = operation.ExecuteScalar4Command(sql1);

            //                                                totaldays = totaldays + (Convert.ToInt32(attendance == "" ? "0" : attendance));

            //                                                if (days == "0")
            //                                                {
            //                                                    days = "";
            //                                                }
            //                                                if (attendance == "0")
            //                                                {
            //                                                    attendance = "";
            //                                                }

            //                                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
            //                                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
            //                                            }

            //                                            else if (w == 6)
            //                                            {
            //                                                sb.Append("<td class='signborder'>Dec</td>");


            //                                                totalpresent = string.Format(@"  select present from  tblstudentattendencedetailsmonthly  where acadmic_year={0} 
            //and StudentCode={1} and AttendenceMonth='12' 
            //", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));
            //                                                attendance = operation.ExecuteScalar4Command(totalpresent);
            //                                                string sql1 = "";
            //                                                sql1 = string.Format(@"select Dec from tblworkingdaymaster where  acadmic_year={1}  and class='{0}'", standard, Convert.ToInt32(HttpContext.Current.Session["Year"]));
            //                                                days = operation.ExecuteScalar4Command(sql1);

            //                                                totaldays = totaldays + (Convert.ToInt32(attendance == "" ? "0" : attendance));

            //                                                if (days == "0")
            //                                                {
            //                                                    days = "";
            //                                                }
            //                                                if (attendance == "0")
            //                                                {
            //                                                    attendance = "";
            //                                                }

            //                                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
            //                                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
            //                                            }

            //                                            else if (w == 7)
            //                                            {
            //                                                sb.Append("<td class='signborder'>Jan</td>");


            //                                                totalpresent = string.Format(@"  select present from  tblstudentattendencedetailsmonthly  where acadmic_year={0} 
            //and StudentCode={1} and AttendenceMonth='1' 
            //", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));
            //                                                attendance = operation.ExecuteScalar4Command(totalpresent);
            //                                                string sql1 = "";
            //                                                sql1 = string.Format(@"select Jan from tblworkingdaymaster where  acadmic_year={1}  and class='{0}'", standard, Convert.ToInt32(HttpContext.Current.Session["Year"]));
            //                                                days = operation.ExecuteScalar4Command(sql1);

            //                                                totaldays = totaldays + (Convert.ToInt32(attendance == "" ? "0" : attendance));

            //                                                if (days == "0")
            //                                                {
            //                                                    days = "";
            //                                                }
            //                                                if (attendance == "0")
            //                                                {
            //                                                    attendance = "";
            //                                                }

            //                                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
            //                                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
            //                                            }

            //                                            else if (w == 8)
            //                                            {
            //                                                sb.Append("<td class='signborder'></td>");
            //                                                sb.Append("<td style='width:5%;' class='signborder'></td>");
            //                                                sb.Append("<td style='width:5%;' class='signborder'></td>");
            //                                            }
            //                                            else if (w == 9)
            //                                            {
            //                                                string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails where acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
            //                                                if (attendance_type != "9")
            //                                                {
            //                                                    totalpresent = string.Format(@"select count(present) Attendance from tblstudentattendencedetails where day_status=1 and acadmic_year={0} and studentcode={1} and Present='P'", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));
            //                                                }
            //                                                else
            //                                                {
            //                                                    totalpresent = string.Format(@"select sum(convert(int,present))present from tblstudentattendencedetails where acadmic_year={0} and 
            //                                        studentcode={1} and attendencemonth between 6 and 10 ", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);

            //                                                }
            //                                                attendance = operation.ExecuteScalar4Command(totalpresent);
            //                                                sb.Append("<td class='signborder'><b>TOTAL</b></td>");

            //                                                if (Convert.ToString(totaldays) == "0")
            //                                                {
            //                                                    sb.Append("<td style='width:5%;' class='signborder'></td>");
            //                                                    sb.Append("<td class='signborder'></td>");
            //                                                }
            //                                                else
            //                                                {


            //                                                    string totalworkingpp = operation.ExecuteScalar4Command(string.Format(@"select Jun+July+Aug+Sep+Oct+Nov+dec+jan from tblworkingdaymaster where  acadmic_year={1}  and class='{0}'"
            //                                           , standard, Convert.ToInt32(HttpContext.Current.Session["Year"])));





            //                                                    sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(totalworkingpp) + "</td>");
            //                                                    sb.Append("<td class='signborder'>" + Convert.ToString(totaldays) + "</td>");
            //                                                }
            //                                            }
            //                                            //else if (w == 7)
            //                                            //{
            //                                            //    sb.Append("<td colspan='3' class='lefttopborder' style='text-align:right; width:20%'>Height in feet and inches: </td>");
            //                                            //    sb.Append("<td colspan='3' class='lefttopborder' style='text-align:right; width:20%'>Height in feet and inches:  " + Convert.ToString(dtnew.Rows[0]["height"]).ToUpper() + "</td>");
            //                                            //}
            //                                            //else if (w == 8)
            //                                            //{
            //                                            //    sb.Append("<td colspan='3' class='lefttopborder' style='text-align:right;'>Weight in kg : " + Convert.ToString(dtnew.Rows[0]["weight"]).ToUpper() + "</td>");
            //                                            //    sb.Append("<td colspan='3' class='lefttopborder' style='text-align:right;'>Weight in kg : </td>");
            //                                            //}
            //                                            //else if (w == 9)
            //                                            //{
            //                                            //    sb.Append("<td class='signborder' colspan='3'>&nbsp;</td>");
            //                                            //}
            //                                            else
            //                                            {
            //                                                sb.Append("<td class='signborder'>&nbsp;</td>");
            //                                                sb.Append("<td class='signborder'>&nbsp;</td>");
            //                                                sb.Append("<td style='width:5%;' class='signborder'></td>");
            //                                            }
            //                                        }
            //                                        #endregion

            //                                        break;

            //                                }//switch

            //                            }//for i
            //                            sb.Append("</tr>");
            //                        }//for z
            //                    }//dvsubjecf
            //                    else
            //                    {
            //                        sb.Append("<tr>");
            //                        sb.Append("<td style='text-align:left' class='startborder'>&nbsp;&nbsp;" + Convert.ToString(dtsubject.Rows[w][1]) + "</td>");
            //                        sb.Append("<td class='signborder'>-</td>");
            //                        sb.Append("<td class='signborder'>-</td>");
            //                        //sb.Append("<td class='signborder'>-</td>");
            //                        //sb.Append("<td class='signborder'>-</td>");
            //                        //  sb.Append("<td class='signborder'>-</td>"); sb.Append("<td class='signborder'>-</td>");
            //                        if (w == 0)
            //                            sb.Append("<td class='signborder'><b>REMARKABLE PROGRESS</b></td>");
            //                        else if (w == 3)
            //                            sb.Append("<td class='signborder'> <b>INTEREST/HOBBIES </b></td>");
            //                        else if (w == 8)
            //                        {
            //                            sb.Append("<td class='signborder'><b>IMPROVEMENT NEEDED</b></td>");
            //                            sb.Append("<td style='width:6%;' class='signborder'>&nbsp;</td>");
            //                            sb.Append("<td style='width:10%;' class='signborder'>&nbsp;</td>");
            //                            sb.Append("<td  style='width:8%;'class='signborder'>&nbsp;</td>");
            //                        }
            //                        else if (w == 7)
            //                        {
            //                            sb.Append("<td class='signborder'>&nbsp;</td>");
            //                            sb.Append("<td style='width:6%;' class='signborder'>&nbsp;</td>");
            //                            sb.Append("<td style='width:10%;' class='signborder'>&nbsp;</td>");
            //                            sb.Append("<td  style='width:8%;'class='signborder'>&nbsp;</td>");
            //                        }
            //                        else if (w == 9)
            //                        {


            //                            if (DTRemakrs.Rows.Count > 0)
            //                            {
            //                                sb.Append("<td class='leftborder'>" + Convert.ToString(DTRemakrs.Rows[0]["improvement"]) + "</td>");
            //                            }
            //                            else
            //                            {
            //                                sb.Append("<td class='leftborder' >&emsp;</td>");
            //                            }
            //                        }
            //                        else
            //                            sb.Append("<td class='signborder'>&nbsp;</td>");
            //                        string totalpresent = "";
            //                        string attendance = "";
            //                        if (semester == "1" || semester == "3")
            //                        {
            //                            if (w == 0)
            //                            {
            //                                sb.Append("<td style='width:5%; ' class='signborder'>JUN</td>");
            //                                string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails where acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
            //                                if (attendance_type != "10")
            //                                {
            //                                    totalpresent = string.Format(@"select count(distinct attendencedate) from tblstudentattendencedetails where attendencemonth='June' and day_status=1
            //and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}'", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]));
            //                                }
            //                                else
            //                                {
            //                                    totalpresent = string.Format(@"select present from tblstudentattendencedetails where  attendencemonth=6 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
            //                                }


            //                                attendance = operation.ExecuteScalar4Command(totalpresent);
            //                                if (attendance == "")
            //                                {
            //                                    attendance = "0";
            //                                }
            //                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
            //                                string sql1 = "";
            //                                if (attendance_type != "10")
            //                                {
            //                                    sql1 = string.Format(@"select count(present) from tblstudentattendencedetails where day_status=1 and attendencemonth='June' and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));
            //                                }
            //                                else
            //                                {
            //                                    sql1 = string.Format(@"select june from tblWorkingDayMaster where batch_code={0} and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
            //                                }
            //                                days = operation.ExecuteScalar4Command(sql1);
            //                                totaldays = totaldays + (Convert.ToInt32(days));
            //                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
            //                            }
            //                            else if (w == 1)
            //                            {
            //                                string sql1 = "";
            //                                sb.Append("<td class='signborder'>JUL</td>");
            //                                string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails where acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
            //                                if (attendance_type != "10")
            //                                {
            //                                    totalpresent = string.Format(@"select count(distinct attendencedate) from tblstudentattendencedetails where attendencemonth='July' and day_status=1
            //and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}'", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]));
            //                                }
            //                                else
            //                                {
            //                                    totalpresent = string.Format(@"select present from tblstudentattendencedetails where  attendencemonth=7 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
            //                                }


            //                                attendance = operation.ExecuteScalar4Command(totalpresent);
            //                                if (attendance == "")
            //                                {
            //                                    attendance = "0";
            //                                }
            //                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
            //                                if (attendance_type != "10")
            //                                {
            //                                    sql1 = string.Format(@"select count(present) from tblstudentattendencedetails where day_status=1 and attendencemonth='July' and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));
            //                                }
            //                                else
            //                                {
            //                                    sql1 = string.Format(@"select July from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
            //                                }
            //                                days = operation.ExecuteScalar4Command(sql1);
            //                                totaldays = totaldays + (Convert.ToInt32(days));
            //                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
            //                            }
            //                            else if (w == 2)
            //                            {
            //                                string sql1 = "";
            //                                sb.Append("<td class='signborder'>AUG</td>");
            //                                string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails where acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
            //                                if (attendance_type != "10")
            //                                {
            //                                    totalpresent = string.Format(@"select count(distinct attendencedate) from tblstudentattendencedetails where attendencemonth='August' and day_status=1
            //and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}'", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]));
            //                                }
            //                                else
            //                                {
            //                                    totalpresent = string.Format(@"select present from tblstudentattendencedetails where  attendencemonth=8 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
            //                                }


            //                                attendance = operation.ExecuteScalar4Command(totalpresent);
            //                                if (attendance == "")
            //                                {
            //                                    attendance = "0";
            //                                }
            //                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
            //                                if (attendance_type != "10")
            //                                {
            //                                    sql1 = string.Format(@"select count(present) from tblstudentattendencedetails where day_status=1 and attendencemonth='August' and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));
            //                                }
            //                                else
            //                                {
            //                                    sql1 = string.Format(@"select aug from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
            //                                }
            //                                days = operation.ExecuteScalar4Command(sql1);
            //                                totaldays = totaldays + (Convert.ToInt32(days));
            //                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
            //                            }
            //                            else if (w == 3)
            //                            {
            //                                string sql1 = "";
            //                                sb.Append("<td class='signborder'>SEP</td>");
            //                                string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails where acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
            //                                if (attendance_type != "10")
            //                                {
            //                                    totalpresent = string.Format(@"select count(distinct attendencedate) from tblstudentattendencedetails where attendencemonth='September' and day_status=1
            //and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}'", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]));
            //                                }
            //                                else
            //                                {
            //                                    totalpresent = string.Format(@"select present from tblstudentattendencedetails where  attendencemonth=9 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
            //                                }


            //                                attendance = operation.ExecuteScalar4Command(totalpresent);
            //                                if (attendance == "")
            //                                {
            //                                    attendance = "0";
            //                                }
            //                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
            //                                if (attendance_type != "10")
            //                                {
            //                                    sql1 = string.Format(@"select count(present) from tblstudentattendencedetails where day_status=1 and attendencemonth='September' and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));
            //                                }
            //                                else
            //                                {
            //                                    sql1 = string.Format(@"select sep from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
            //                                }
            //                                days = operation.ExecuteScalar4Command(sql1);
            //                                totaldays = totaldays + (Convert.ToInt32(days));
            //                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
            //                            }
            //                            else if (w == 4)
            //                            {
            //                                string sql1 = "";
            //                                sb.Append("<td class='signborder'>OCT</td>");
            //                                string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails where acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
            //                                if (attendance_type != "10")
            //                                {
            //                                    totalpresent = string.Format(@"select count(distinct attendencedate) from tblstudentattendencedetails where attendencemonth='October' and day_status=1
            //and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}'", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]));
            //                                }
            //                                else
            //                                {
            //                                    totalpresent = string.Format(@"select present from tblstudentattendencedetails where  attendencemonth=10 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
            //                                }


            //                                attendance = operation.ExecuteScalar4Command(totalpresent);
            //                                if (attendance == "")
            //                                {
            //                                    attendance = "0";
            //                                }
            //                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
            //                                if (attendance_type != "10")
            //                                {
            //                                    sql1 = string.Format(@"select count(present) from tblstudentattendencedetails where day_status=1 and attendencemonth='October' and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));
            //                                }
            //                                else
            //                                {
            //                                    sql1 = string.Format(@"select oct from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
            //                                }
            //                                days = operation.ExecuteScalar4Command(sql1);
            //                                totaldays = totaldays + (Convert.ToInt32(days));
            //                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
            //                            }
            //                            else if (w == 6)
            //                            {
            //                                string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails where acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
            //                                if (attendance_type != "10")
            //                                {
            //                                    totalpresent = string.Format(@"select count(present) Attendance from tblstudentattendencedetails where day_status=1 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));

            //                                }
            //                                else
            //                                {
            //                                    totalpresent = string.Format(@"select sum(convert(int,present))present from tblstudentattendencedetails where acadmic_year={0} and 
            //studentcode={1} and attendencemonth between 6 and 10 ", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);

            //                                }
            //                                attendance = operation.ExecuteScalar4Command(totalpresent);
            //                                if (attendance == "")
            //                                {
            //                                    attendance = "0";
            //                                }
            //                                //totalpresent = string.Format(@"select count(present) Attendance from tblstudentattendencedetails where day_status=1 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));
            //                                //attendance = operation.ExecuteScalar4Command(totalpresent);
            //                                sb.Append("<td class='signborder'><b>TOTAL</b></td>");
            //                                sb.Append("<td class='signborder'>" + Convert.ToString(attendance) + "</td>");
            //                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(totaldays) + "</td>");
            //                            }
            //                            else if (w == 7)
            //                            {
            //                                // sb.Append("<td colspan='3' class='lefttopborder' style='text-align:right; width:20%'>Height in feet and inches:</td>");
            //                                //sb.Append("<td colspan='3' class='lefttopborder' style='text-align:right; width:20%'>Height in feet and inches:  " + Convert.ToString(dtnew.Rows[0]["height"]).ToUpper() + "</td>");
            //                            }
            //                            else if (w == 8)
            //                            {
            //                                // sb.Append("<td colspan='3' class='lefttopborder' style='text-align:right;'>Weight in kg : </td>");
            //                                //sb.Append("<td colspan='3' class='lefttopborder' style='text-align:right;'>Weight in kg : " + Convert.ToString(dtnew.Rows[0]["weight"]).ToUpper() + "</td>");
            //                            }
            //                            else if (w == 9)
            //                            {
            //                                sb.Append("<td style='width:6%;' class='signborder'>&nbsp;</td>");
            //                                sb.Append("<td style='width:10%;' class='signborder'>&nbsp;</td>");
            //                                sb.Append("<td  style='width:8%;'class='signborder'>&nbsp;</td>");
            //                            }
            //                            else
            //                            {
            //                                sb.Append("<td class='signborder'>&nbsp;</td>");
            //                                sb.Append("<td class='signborder'>&nbsp;</td>");
            //                                sb.Append("<td style='width:5%;' class='signborder'>&nbsp;</td>");
            //                            }
            //                        }
            //                        else if (semester == "2" || semester == "4")
            //                        {

            //                            if (w == 0)
            //                            {
            //                                sb.Append("<td style='width:5%;' class='signborder'>NOV</td>");
            //                                string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails where acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
            //                                if (attendance_type != "10")
            //                                {
            //                                    totalpresent = string.Format(@"select count(distinct attendencedate) from tblstudentattendencedetails where attendencemonth='November' and day_status=1
            //and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}'", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]));
            //                                }
            //                                else
            //                                {
            //                                    totalpresent = string.Format(@"select present from tblstudentattendencedetails where  attendencemonth=11 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
            //                                }

            //                                attendance = operation.ExecuteScalar4Command(totalpresent);
            //                                if (attendance == "")
            //                                {
            //                                    attendance = "0";
            //                                }
            //                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
            //                                string sql1 = "";
            //                                if (attendance_type != "10")
            //                                {
            //                                    sql1 = string.Format(@"select count(present) from tblstudentattendencedetails where day_status=1 and attendencemonth='November' and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));
            //                                }
            //                                else
            //                                {
            //                                    sql1 = string.Format(@"select nov from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
            //                                }
            //                                days = operation.ExecuteScalar4Command(sql1);
            //                                totaldays = totaldays + (Convert.ToInt32(days));
            //                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
            //                            }
            //                            else if (w == 1)
            //                            {
            //                                sb.Append("<td style='width:5%;' class='signborder'>DEC</td>");
            //                                string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails where acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
            //                                if (attendance_type != "10")
            //                                {
            //                                    totalpresent = string.Format(@"select count(distinct attendencedate) from tblstudentattendencedetails where attendencemonth='December' and day_status=1
            //and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}'", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]));
            //                                }
            //                                else
            //                                {
            //                                    totalpresent = string.Format(@"select present from tblstudentattendencedetails where  attendencemonth=12 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
            //                                }


            //                                attendance = operation.ExecuteScalar4Command(totalpresent);
            //                                if (attendance == "")
            //                                {
            //                                    attendance = "0";
            //                                }
            //                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
            //                                string sql1 = "";
            //                                if (attendance_type != "10")
            //                                {
            //                                    sql1 = string.Format(@"select count(present) from tblstudentattendencedetails where day_status=1 and attendencemonth='December' and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));
            //                                }
            //                                else
            //                                {
            //                                    sql1 = string.Format(@"select dec from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
            //                                }
            //                                days = operation.ExecuteScalar4Command(sql1);
            //                                totaldays = totaldays + (Convert.ToInt32(days));
            //                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
            //                            }
            //                            else if (w == 2)
            //                            {
            //                                sb.Append("<td style='width:5%;' class='signborder'>JAN</td>");
            //                                string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails where acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
            //                                if (attendance_type != "10")
            //                                {
            //                                    totalpresent = string.Format(@"select count(distinct attendencedate) from tblstudentattendencedetails where attendencemonth='January' and day_status=1
            //and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}'", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]));
            //                                }
            //                                else
            //                                {
            //                                    totalpresent = string.Format(@"select present from tblstudentattendencedetails where  attendencemonth=1 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
            //                                }


            //                                attendance = operation.ExecuteScalar4Command(totalpresent);
            //                                if (attendance == "")
            //                                {
            //                                    attendance = "0";
            //                                }
            //                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
            //                                string sql1 = "";
            //                                if (attendance_type != "10")
            //                                {
            //                                    sql1 = string.Format(@"select count(present) from tblstudentattendencedetails where day_status=1 and attendencemonth='January' and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));
            //                                }
            //                                else
            //                                {
            //                                    sql1 = string.Format(@"select jan from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
            //                                }
            //                                days = operation.ExecuteScalar4Command(sql1);
            //                                totaldays = totaldays + (Convert.ToInt32(days));
            //                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
            //                            }
            //                            else if (w == 3)
            //                            {
            //                                sb.Append("<td style='width:5%;' class='signborder'>FEB</td>");
            //                                string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails where acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
            //                                if (attendance_type != "10")
            //                                {
            //                                    totalpresent = string.Format(@"select count(distinct attendencedate) from tblstudentattendencedetails where attendencemonth='February' and day_status=1
            //and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}'", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]));
            //                                }
            //                                else
            //                                {
            //                                    totalpresent = string.Format(@"select present from tblstudentattendencedetails where  attendencemonth=2 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
            //                                }

            //                                attendance = operation.ExecuteScalar4Command(totalpresent);
            //                                if (attendance == "")
            //                                {
            //                                    attendance = "0";
            //                                }
            //                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
            //                                string sql1 = "";
            //                                if (attendance_type != "10")
            //                                {
            //                                    sql1 = string.Format(@"select count(present) from tblstudentattendencedetails where day_status=1 and attendencemonth='February' and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));
            //                                }
            //                                else
            //                                {
            //                                    sql1 = string.Format(@"select feb from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
            //                                }
            //                                days = operation.ExecuteScalar4Command(sql1);
            //                                totaldays = totaldays + (Convert.ToInt32(days));
            //                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
            //                            }
            //                            else if (w == 4)
            //                            {
            //                                sb.Append("<td style='width:5%; ' class='signborder'>MAR</td>");
            //                                string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails where acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
            //                                if (attendance_type != "10")
            //                                {
            //                                    totalpresent = string.Format(@"select count(distinct attendencedate) from tblstudentattendencedetails where attendencemonth='March' and day_status=1
            //and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}'", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]));
            //                                }
            //                                else
            //                                {
            //                                    totalpresent = string.Format(@"select present from tblstudentattendencedetails where  attendencemonth=3 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
            //                                }

            //                                attendance = operation.ExecuteScalar4Command(totalpresent);
            //                                if (attendance == "")
            //                                {
            //                                    attendance = "0";
            //                                }
            //                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
            //                                string sql1 = "";
            //                                if (attendance_type != "10")
            //                                {
            //                                    sql1 = string.Format(@"select count(present) from tblstudentattendencedetails where day_status=1 and attendencemonth='March' and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));
            //                                }
            //                                else
            //                                {
            //                                    sql1 = string.Format(@"select march from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
            //                                }
            //                                days = operation.ExecuteScalar4Command(sql1);
            //                                totaldays = totaldays + (Convert.ToInt32(days));
            //                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
            //                            }
            //                            else if (w == 5)
            //                            {
            //                                sb.Append("<td style='width:5%;' class='signborder'>APR</td>");
            //                                string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails where acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
            //                                if (attendance_type != "10")
            //                                {
            //                                    totalpresent = string.Format(@"select count(distinct attendencedate) from tblstudentattendencedetails where attendencemonth='April' and day_status=1
            //and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}'", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]));
            //                                }
            //                                else
            //                                {
            //                                    totalpresent = string.Format(@"select present from tblstudentattendencedetails where  attendencemonth=4 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
            //                                }

            //                                attendance = operation.ExecuteScalar4Command(totalpresent);
            //                                if (attendance == "")
            //                                {
            //                                    attendance = "0";
            //                                }
            //                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
            //                                string sql1 = "";
            //                                if (attendance_type != "10")
            //                                {
            //                                    sql1 = string.Format(@"select count(present) from tblstudentattendencedetails where day_status=1 and attendencemonth='April' and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));
            //                                }
            //                                else
            //                                {
            //                                    sql1 = string.Format(@"select april from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
            //                                }
            //                                days = operation.ExecuteScalar4Command(sql1);
            //                                totaldays = totaldays + (Convert.ToInt32(days));
            //                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
            //                            }
            //                            else if (w == 6)
            //                            {
            //                                string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails where acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
            //                                if (attendance_type != "10")
            //                                {
            //                                    totalpresent = string.Format(@"select count(present) Attendance from tblstudentattendencedetails where day_status=1 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));

            //                                }
            //                                else
            //                                {
            //                                    totalpresent = string.Format(@"select sum(convert(int,present))present from tblstudentattendencedetails where acadmic_year={0} and 
            //studentcode={1}  and attendencemonth in(11,12,1,2,3,4) ", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);

            //                                }

            //                                attendance = operation.ExecuteScalar4Command(totalpresent);
            //                                sb.Append("<td class='signborder'><b>TOTAL</b></td>");
            //                                sb.Append("<td class='signborder'>" + Convert.ToString(attendance) + "</td>");
            //                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(totaldays) + "</td>");
            //                            }
            //                            else if (w == 7)
            //                            {
            //                                //sb.Append("<td colspan='3' class='lefttopborder' style='text-align:right; width:20%'>Height in feet and inches:  " + Convert.ToString(dtnew.Rows[0]["height"]).ToUpper() + "</td>");
            //                                // sb.Append("<td colspan='3' class='lefttopborder' style='text-align:right; width:20%'>Height in feet and inches:  </td>");
            //                            }
            //                            else if (w == 8)
            //                            {
            //                                // sb.Append("<td colspan='3' class='lefttopborder' style='text-align:right;'>Weight in kg : </td>");
            //                                // sb.Append("<td colspan='3' class='lefttopborder' style='text-align:right;'>Weight in kg : " + Convert.ToString(dtnew.Rows[0]["weight"]).ToUpper() + "</td>");
            //                            }
            //                            else if (w == 9)
            //                            {
            //                                sb.Append("<td class='signborder' colspan='3'>&nbsp;</td>");
            //                            }
            //                            else
            //                            {
            //                                sb.Append("<td class='signborder'>&nbsp;</td>");
            //                                sb.Append("<td class='signborder'>&nbsp;</td>");
            //                                sb.Append("<td style='width:5%;' class='signborder'>&nbsp;</td>");
            //                            }
            //                        }
            //                        sb.Append("</tr>");
            //                    }
            //                }

            #endregion old_html

            using (StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + FileName + ".html", false))
            {
                sw.WriteLine(sb);
                sw.Close();
                sb = null;
            }
        }
        catch (Exception m)
        {
            string s = student_code_for_catch + "/" + row_for_catch;
        }
        return FileName + ".html";
    }

    //    public static string CreateHTMLFile_I_VIII(DataTable dt, string std, string startdate, string FileName, string semester, string reopen, string curdate)
    //    {
    //        Int32 i = 0;
    //        string batchid = "";
    //        string student_code_for_catch = "";

    //        string row_for_catch = "";
    //        OperationClass operation = new OperationClass();
    //        try
    //        {
    //            string dataLogo = "";
    //            string path = HttpContext.Current.Server.MapPath("../Images/Picture3.png");

    //            if (!Directory.Exists(HttpContext.Current.Server.MapPath("../reportfiles/")))
    //                Directory.CreateDirectory(HttpContext.Current.Server.MapPath("../reportfiles/"));
    //            FileInfo ff = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/" + FileName + ".html"));
    //            if (ff.Exists)
    //                ff.Delete();
    //            string nextstd = "";
    //            nextstd = string.Format(@"select distinct roman_keyword from  tblclassmaster
    //            where acadmic_year={0}   and class_name=ltrim(rtrim('{2}'))", Convert.ToInt32(HttpContext.Current.Session["Year"]), batchid, std);

    //            string clas_roman = operation.ExecuteScalar4Command(nextstd);
    //            string schoolName = string.Format(@"select companyname from tblcompanymaster where isselected=1");
    //            string name = operation.ExecuteScalar4Command(schoolName);
    //            string schoolAddress = string.Format(@"select address from tblcompanymaster where isselected=1");
    //            string address = operation.ExecuteScalar4Command(schoolAddress);
    //            StringBuilder sb = new StringBuilder();
    //            DataTable dtGetWorkingDay = new DataTable();
    //            string GetRemarks = "";
    //            DataTable DTRemakrs = new DataTable();
    //            DataTable dtmain = new DataTable();


    //            int subject_count = 0;
    //            foreach (DataRow ro in dt.Rows)
    //            {
    //                string studentcode = "";
    //                studentcode = Convert.ToString(ro["Applicant_type"]);
    //                student_code_for_catch = studentcode;
    //                string select = string.Format(@"select b.Gr_Number,a.SurName+' '+ a.name +' '+ a.Father_Name as name,   
    //CONVERT(VARCHAR(10),Birth_date,103)Birth_date, 
    //b.Class_name,b.Division,b.Batch_Code,c.acadmicyear ,b.Roll_Number,a.Uid,b.Applicant_type code
    //from tblstudentmaster a,tbladmissionfeemaster b ,tblcompanymaster c 
    //where a.Student_Code=b.Applicant_type
    //and c.CompanyCode=b.Acadmic_Year
    //and b.Acadmic_Year={0} 
    //and b.Applicant_type!='new'
    //and b.Applicant_type='{1}'", Convert.ToInt32(HttpContext.Current.Session["Year"]), studentcode);

    //                DataTable dt_student_data = operation.GetTable4Command(select);

    //                string marksdata = string.Format(@"select [title] sub_code,title1[title],maxmarks,isnull (Marks,0)Marks from (
    //select * from (
    //select title[title1],subjectCode[title],sum(convert(int,isnull (maxmarks,0))) maxmarks from tblcoursemasterLD where acadmic_year={0} and  class_name='{3}' and maxmarks!='naa'  --and only_For_grade=0   
    //and semester={2}
    //group by subjectCode,title 
    //) as A
    //left join  
    //
    //(
    // select subjectcode[subjectcode1],sum(convert(int,isnull (Marks,0))) Marks from tblstudentMarksDetailsLD where StudentCode={1} and Acadmic_year={0} and Marks!='A'
    // and semester={2}
    // group by subjectcode
    // )
    // as B
    // on a.[title]=b.[subjectcode1] 
    //
    //
    //left join  
    //
    //(
    //select distinct(MinMarks)MinMarks_,subjectCode from tblcoursemasterLD where acadmic_year={0} and class_name='{3}' and maxmarks!='naa'
    //--and only_For_grade=0 
    // )
    // as C
    // on a.[title]=C.subjectCode 
    // ) as xx order by sub_code ", Convert.ToInt32(HttpContext.Current.Session["Year"]), studentcode, semester, std);





    //                DataTable dt_marks_data = operation.GetTable4Command(marksdata);
    //                bool is_procedure = true;
    //                DataSet DS = new DataSet();
    //                Hashtable ht = new Hashtable();
    //                ht.Add("@std", std);
    //                ht.Add("@STUDENT_CODE", studentcode);
    //                ht.Add("@acadmic_year", Convert.ToInt32(HttpContext.Current.Session["Year"]));

    //                ht.Add("@unit1", 3);
    //                ht.Add("@sem1", 1);
    //                ht.Add("@unit2", 4);
    //                ht.Add("@sem2", 2);
    //                dt_marks_data = operation.FetchDatatable("SP_ANNUAL_MARKS", ht, is_procedure);



    //                for (int l = 0; l < dt_marks_data.Rows.Count; l++)
    //                {
    //                    DataRow paid = dt_marks_data.NewRow();
    //                    paid = dt_marks_data.Rows[l];

    //                    for (int k = 0; k < dt_marks_data.Columns.Count; k++)
    //                    {
    //                        if (paid[k].ToString() == null || paid[k].ToString() == "")
    //                        {
    //                            paid[k] = Convert.ToString("0");
    //                        }
    //                    }

    //                }
    //                int sum_Marks_unit1 = 0;
    //                int sum_Marks_sem1 = 0;
    //                int sum_max_Marks_unit1 = 0;
    //                int sum_max_Marks_sem1 = 0;
    //                int sum_Marks_unit2 = 0;
    //                int sum_Marks_sem2 = 0;
    //                int sum_max_Marks_unit2 = 0;
    //                int sum_max_Marks_sem2 = 0;


    //                foreach (DataRow dr in dt_marks_data.Rows)
    //                {
    //                    if (Convert.ToString(dr["for_only_display"]) == "0" && Convert.ToString(dr["only_For_grade"]) == "0")
    //                    {
    //                        sum_Marks_unit1 += Convert.ToInt32(dr["Marks_unit1"]);
    //                        sum_Marks_sem1 += Convert.ToInt32(dr["Marks_sem1"]);
    //                        sum_max_Marks_unit1 += Convert.ToInt32(dr["maxmarks_unit1"]);
    //                        sum_max_Marks_sem1 += Convert.ToInt32(dr["maxmarks_sem1"]);
    //                        sum_Marks_unit2 += Convert.ToInt32(dr["Marks_unit2"]);
    //                        sum_Marks_sem2 += Convert.ToInt32(dr["Marks_sem2"]);
    //                        sum_max_Marks_unit2 += Convert.ToInt32(dr["maxmarks_unit2"]);
    //                        sum_max_Marks_sem2 += Convert.ToInt32(dr["maxmarks_sem2"]);
    //                    }

    //                }
    //                int grand_marks1 = sum_Marks_unit1 + sum_Marks_sem1;
    //                int grand_maxmarks1 = sum_max_Marks_unit1 + sum_max_Marks_sem1;
    //                int grand_marks2 = sum_Marks_unit1 + sum_Marks_sem1;
    //                int grand_maxmarks2 = sum_max_Marks_unit1 + sum_max_Marks_sem1;







    //                subject_count = dt_marks_data.Rows.Count;

    //                select = string.Format(@"SELECT * FROM   TBLLOGO_HEADER", Convert.ToInt32(HttpContext.Current.Session["Year"]), studentcode);
    //                DataTable dt_is_logo_header = operation.GetTable4Command(select);

    //                sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
    //                sb.Append("<head>");
    //                sb.Append("<style type='text/css'>  .outertabletoptd  { text-align: center; border: solid 1px; border-color:#000000; border-left:0; } ");
    //                sb.Append(" .signborder { border:solid 1px; text-align: center; border-bottom:0; border-right:0;}");
    //                sb.Append(" .rightborder  { border-right:solid 1px; text-align: center; }");
    //                sb.Append(" .bottomborder  { border-bottom:solid 1px; text-align: center; }");
    //                sb.Append(" .bottomtopborder  { border-bottom:solid 1px; border-top:solid 1px; text-align: center; }");
    //                sb.Append(" .righttopborder  { border-top:solid 1px; border-right:solid 1px; text-align: center; }");
    //                sb.Append(" .startborder  { border-top:solid 1px; border-right:0; text-align: center; border-left: }");
    //                sb.Append(" .topborder  { border-top:solid 1px; text-align: center; }");
    //                sb.Append(" .leftborder  { border-left:solid 1px; text-align: center; }");
    //                sb.Append(" .lefttopborder  { border-left:solid 1px; border-top:solid 1px; text-align: center; }");
    //                sb.Append(" .leftbottomborder  { border-left:solid 1px; border-bottom:solid 1px;  text-align: center; }");
    //                sb.Append(" .leftbottomtopborder  { border-left:solid 1px; border-bottom:solid 1px; border-top:solid 1px;  text-align: center; }");
    //                sb.Append(" .leftbottomrightborder  { border-left:solid 1px;border-right:solid 1px;border-top:solid 1px;  text-align: center; }");
    //                sb.Append(" .zerorightborder  { border:solid 1px; }");
    //                sb.Append("div { border-top:solid 1px; border-bottom:solid 1px;  }");
    //                sb.Append("</style>");
    //                sb.Append("</head>");

    //                sb.Append("<br>");


    //                sb.Append("<div style='font-size:8.0pt; font-family:Calibri; border: solid 2px;'>");



    //                sb.Append("<table cellSpacing='0' cellPadding='0' style='font-size:30.0pt; font-family:Lucida Fax; width:100%; height: 150px;' >");


    //                sb.Append("<tr>");
    //                if (Convert.ToBoolean(dt_is_logo_header.Rows[0]["ISLOGO"]) == true)
    //                {
    //                    sb.Append("<td rowspan='5' style='text-align:left; width:18%;' >");
    //                    sb.Append("<img style='width: 129px;height: 111px;margin-bottom:6px;margin-bottom: 6px;margin-top:6px;margin-left: 36px;' src=\"" + MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/Picture3.png")) + "\"/></td>");
    //                    sb.Append("<td style='font-family:Times New Roman; font-size:14pt; text-align:center; padding-left: 300px;color:#17365D'><b>  &nbsp;&nbsp;&nbsp;</b></td>");
    //                }
    //                else
    //                {
    //                    sb.Append("<td rowspan='5' style='text-align:left; width:18%;' >");
    //                    sb.Append("</td>");
    //                    sb.Append("<td style='font-family:Times New Roman; font-size:14pt; text-align:center; padding-left: 300px;color:#17365D'><b>  &nbsp;&nbsp;&nbsp;</b></td>");
    //                }
    //                sb.Append("</tr>");
    //                string barcode = string.Format(@" https://barcode.tec-it.com/barcode.ashx?data=Name%3A{1}%0AStudent+Code%3A{0}%0AGR+Number%3A+{2}&code=QRCode&translate-esc=true&imagetype=Png&dmsize=Default&eclevel=L", studentcode, dt_student_data.Rows[0]["name"], dt_student_data.Rows[0]["GR_Number"]);
    //                if (Convert.ToBoolean(dt_is_logo_header.Rows[0]["ISHEADER"]) == true)
    //                {
    //                    sb.Append("<tr><td style='font-family:Cooper Black; font-size:25pt; text-align:center;'><b>" + name + "</b></td>");

    //                    sb.Append("<tr><td style='font-family:Times New Roman; font-size:13pt; padding-left: 395px;text-align:left;'><b>SECTION-" + Convert.ToString(dt_student_data.Rows[0]["Batch_Code"]).ToUpper() + "</b></td>");
    //                    if (Convert.ToBoolean(dt_is_logo_header.Rows[0]["ISBARCODE"]) == true)
    //                    {
    //                        sb.Append("<td><img style='width:92px;height:74px;margin-bottom:6px;margin-bottom: 6px;margin-top:0px;margin-left:6px;' src=\"" + barcode + "\"/></td></tr>");
    //                    }
    //                    else
    //                    {
    //                        sb.Append("<td></td></tr>");
    //                    }


    //                }
    //                else
    //                {
    //                    sb.Append("<tr><td style='font-family:Cooper Black; font-size:34pt; text-align:left;   padding-left: 160px;'><b></b></td>");
    //                    if (Convert.ToBoolean(dt_is_logo_header.Rows[0]["ISBARCODE"]) == true)
    //                    {
    //                        sb.Append("<td><img style='width:92px;height:74px;margin-bottom:6px;margin-bottom: 6px;margin-top:0px;margin-left:6px;' src=\"" + barcode + "\"/></td></tr>");
    //                    }
    //                    else
    //                    {
    //                        sb.Append("<td></td></tr>");
    //                    }
    //                }
    //                if (Convert.ToBoolean(dt_is_logo_header.Rows[0]["ISADRESS"]) == true)
    //                {
    //                    sb.Append("<tr> <td style='font-family:Times New Roman;font-size:13pt; padding-left: 230px;text-align:left; color:#17365D;'><b>" + address + "</b></td></tr>");
    //                }
    //                else
    //                {
    //                    sb.Append("<tr> <td style='font-family:Times New Roman;font-size:13pt; padding-left: 230px;text-align:left; color:#17365D;'><b></b></td></tr>");
    //                }





    //                sb.Append("<tr><td style='font-family:Times New Roman; font-size:10pt; text-align:left;color:#17365D'></b></td></tr>");
    //                sb.Append("<tr><td style='font-family:Times New Roman;font-size:10pt; text-align:left;color:#17365D''></b></td></tr>");





    //                sb.Append("</table>");

    //                sb.Append("<div style='margin-top:-1px;'>");
    //                string exam_header = "";
    //                exam_header = string.Format(@"IF EXISTS  (select *  from DISPLAY_EXAM_NAME where acadmic_year={0}  and exam_id={1})
    //begin 
    //select isnull (EXAM_NAME,'UPDATE EXAM NAME ') from DISPLAY_EXAM_NAME where acadmic_year={0}  and exam_id={1}
    //end 
    //else 
    //select 'UPDATE EXAM NAME ' ", Convert.ToInt32(HttpContext.Current.Session["Year"]), semester);
    //                exam_header = operation.ExecuteScalar4Command(exam_header);

    //                sb.Append("<center><font size='4 px'; family='calibri'><b style='font-size: 17px;font-family: initial;'>" + exam_header + "</b></font></center>");


    //                sb.Append("</div>");

    //                sb.Append("<div>");
    //                sb.Append("<table cellSpacing='0' cellPadding='2' style='font-size:15.0pt; font-family:Calibri; width:100%; height: 70px;'>");
    //                sb.Append("<tr>");
    //                sb.Append("<td style=' width:5%;background:lightgrey;' class='rightborder'><b>STD.</b></td>");
    //                sb.Append("<td style=' width:5%;background:lightgrey;' class='rightborder'><b>DIV.</b></td>");
    //                sb.Append("<td style=' width:7%;background:lightgrey;'  class='rightborder'><b>ROLL NO.</b></td>");
    //                sb.Append("<td style=' width:8%;background:lightgrey;' class='rightborder' ><b>G.R. NO.</b></td>");
    //                sb.Append("<td style=' width:8%;background:lightgrey;' class='rightborder' ><b>CODE</b></td>");
    //                sb.Append("<td style=' width:25%;background:lightgrey;' class='rightborder'><b>STUDENT'S NAME</b></td>");
    //                sb.Append("<td style=' width:13%;background:lightgrey;' class='rightborder'><b>ACADEMIC YEAR</b></td>");
    //                sb.Append("<td style=' width:13%;background:lightgrey;' class='rightborder'><b>STUDENT'S ID</b></td>");
    //                sb.Append("<td style=' width:12%;background:lightgrey;' class='rightborder'><b>DATE OF BIRTH </b></td>");
    //                sb.Append("</tr>");
    //                sb.Append("<tr>");
    //                sb.Append("<td style=' width:5%' class='righttopborder'>" + Convert.ToString(dt_student_data.Rows[0]["Class_name"]).ToUpper() + "</td>");
    //                sb.Append("<td style=' width:5%' class='righttopborder'>" + Convert.ToString(dt_student_data.Rows[0]["Division"]).ToUpper() + "</td>");
    //                sb.Append("<td style=' width:7%' class='righttopborder'>" + Convert.ToString(dt_student_data.Rows[0]["Roll_Number"]).ToUpper() + "</td>");
    //                sb.Append("<td style=' width:8%' class='righttopborder'>" + Convert.ToString(dt_student_data.Rows[0]["Gr_Number"]).ToUpper() + "</td>");
    //                sb.Append("<td style=' width:8%' class='righttopborder'>" + Convert.ToString(dt_student_data.Rows[0]["code"]).ToUpper() + "</td>");
    //                sb.Append("<td style=' width:25%' class='righttopborder'>" + Convert.ToString(dt_student_data.Rows[0]["name"]).ToUpper() + "</td>");
    //                sb.Append("<td style=' width:13%' class='righttopborder'>" + Convert.ToString(dt_student_data.Rows[0]["acadmicyear"]).ToUpper() + "</td>");
    //                sb.Append("<td style=' width:13%' class='righttopborder'>" + Convert.ToString(dt_student_data.Rows[0]["Uid"]).ToUpper() + "</td>");
    //                sb.Append("<td style=' width:12%' class='topborder'>" + Convert.ToString(dt_student_data.Rows[0]["Birth_date"]) + "</td>");
    //                sb.Append("</tr>");
    //                sb.Append("</table>");
    //                sb.Append("</div>");
    //                sb.Append("<br/>");
    //                sb.Append("<div style='margin-top:3px;' >");
    //                sb.Append("<table cellSpacing='0'cellPadding='2' style='font-size:16.0pt; font-family:Calibri; width:100%;'>");
    //                sb.Append(" <tr>");
    //                sb.Append(" <td rowspan='2' style='width:20%;background:lightgrey;' class='topborder'>  &nbsp; <b>       SUBJECTS</b>       </td>");
    //                sb.Append("<td colspan='1'  rowspan='2' style='width:10%;background:lightgrey;' class='lefttopborder'>    <b> MAX MARKS  </b>     </td>");
    //                sb.Append("<td colspan='3' style='width:10%;background:lightgrey;' class='lefttopborder'>    <b> FIRST SEMESTER A </b>     </td>");

    //                sb.Append("<td colspan='1'  rowspan='2' style='width:10%;background:lightgrey;' class='lefttopborder'>    <b> MAX MARKS  </b>     </td>");

    //                sb.Append("<td colspan='3' style='width:10%;background:lightgrey;' class='lefttopborder'>    <b> FIRST SEMESTER B </b>     </td>");

    //                sb.Append("<td colspan='1' style='width:10%;background:lightgrey;' class='lefttopborder'>    <b> GRAND TOTAL </b>     </td>");
    //                sb.Append("<td colspan='2' style='width:10%;background:lightgrey;' class='lefttopborder'>    <b> AVERAGE</b>     </td>");



    //                sb.Append("</tr>");
    //                sb.Append("<tr>");
    //                sb.Append("<td class='signborder' style='font-size:13.0pt;width:6%;background:lightgrey;'>     <b>    WRITTEN   </b>    </td>");
    //                sb.Append("<td class='signborder' style='font-size:13.0pt;width:6%;background:lightgrey;'>    <b>     INTERNAL/</BR>PRAC </b>     </td>");
    //                sb.Append("<td class='signborder' style='font-size:13.0pt;width:6%;background:lightgrey;'>     <b>   TOTAL   </b>    </td>");
    //                sb.Append("<td class='signborder' style='font-size:13.0pt;width:6%;background:lightgrey;'>     <b>    WRITTEN   </b>    </td>");
    //                sb.Append("<td class='signborder' style='font-size:13.0pt;width:6%;background:lightgrey;'>    <b>     INTERNAL/</BR>PRAC </b>     </td>");
    //                sb.Append("<td class='signborder' style='font-size:13.0pt;width:6%;background:lightgrey;'>     <b>   TOTAL   </b>    </td>");
    //                sb.Append("<td class='signborder' style='font-size:13.0pt;width:6%;background:lightgrey;'>     <b>   A+B   </b>    </td>");
    //                sb.Append("<td colspan='2' class='signborder' style='font-size:13.0pt;width:6%;background:lightgrey;'>     <b>   OUT OF   </b>    </td>");
    //                sb.Append("</tr>");
    //                int row = 0;
    //                string workingdays = "0";
    //                string presentdays = "0";
    //                int total_working_days = 0;
    //                int total_present_days = 0;
    //                select = string.Format(@"select A.*,isnull(SpecialProgress,'-')SpecialProgress,isnull(InterestHobbies,'-')InterestHobbies,isnull(Improvement,'-')Improvement from (
    //select Applicant_type from tbladmissionfeemaster where  acadmic_year={0}  AND Applicant_type !='NEW' AND Applicant_type ='{1}'
    //) as A
    //left join  
    //
    //(
    //select Studentcode,isnull(SpecialProgress,'-')SpecialProgress,isnull(InterestHobbies,'-')InterestHobbies,isnull(Improvement,'-')Improvement 
    // from tblStudentsRemarksDetailsForResult where acadmic_year={0} and Studentcode={1} and semester='{2}'
    // )
    // as B
    // on a.Applicant_type=b.Studentcode", Convert.ToInt32(HttpContext.Current.Session["Year"]), studentcode, semester);
    //                DataTable dt_remark_data = operation.GetTable4Command(select);


    //                string selection_month = string.Format(@" select month_count from tbl_exam_selection_month where sem ={2} and acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"]), studentcode, semester);
    //                selection_month = operation.ExecuteScalar4Command(selection_month);
    //                #region old_code
    //                int priv_grp_id = 0;
    //                string absent = string.Format(@" select absents from tbl_absentmark", Convert.ToInt32(HttpContext.Current.Session["Year"]), studentcode, semester);
    //                absent = operation.ExecuteScalar4Command(absent);
    //                foreach (DataRow ro_marks_data in dt_marks_data.Rows)
    //                {
    //                    row++;
    //                    row_for_catch = Convert.ToString(row);
    //                    decimal obtainmarks_unit1 = 0;
    //                    decimal outof_unit1 = 0;
    //                    decimal obtainmarks_sem1 = 0;
    //                    decimal outof_sem1 = 0;
    //                    int unit_entrycount1 = 0, sem_entrycount1 = 0, unit_abcount1 = 0, sem_abcount1 = 0;
    //                    decimal obtainmarks_unit2 = 0;
    //                    decimal outof_unit2 = 0;
    //                    decimal obtainmarks_sem2 = 0;
    //                    decimal outof_sem2 = 0;
    //                    int unit_entrycount2 = 0, sem_entrycount2 = 0, unit_abcount2 = 0, sem_abcount2 = 0;
    //                    string group_count = string.Format(@" select   count ( distinct subjectCode)  from 
    //tblcoursemasterLD where acadmic_year={0} and class_name='{1}'
    //and group_id={2} ", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToString(dt_student_data.Rows[0]["Class_name"]).ToUpper(), Convert.ToInt32(ro_marks_data["group_id"]));
    //                    group_count = operation.ExecuteScalar4Command(group_count);
    //                    sb.Append("<tr>");


    //                    sb.Append("<td class='startborder' colspan='1' align='left'  style='text-align: left;'>" + Convert.ToString(ro_marks_data["title"]) + "</td>");


    //                    //sb.Append("<td class='signborder'>" + (Convert.ToInt32(ro_marks_data["maxmarks_unit"]) > 0 ? Convert.ToString(ro_marks_data["maxmarks_unit"]) : "-") + "</td>");


    //                    string grade = "";


    //                    if (Convert.ToInt32(ro_marks_data["group_id"]) == 0)
    //                    {



    //                        sb.Append("<td class='signborder'>" + Convert.ToString(Convert.ToInt32(ro_marks_data["maxmarks_unit1"]) + Convert.ToInt32(ro_marks_data["maxmarks_sem1"])) + "</td>");

    //                        if (Convert.ToInt32(ro_marks_data["only_For_grade"]) == 0)
    //                        {
    //                            if (Convert.ToInt32(ro_marks_data["unit_entrycount1"]) == Convert.ToInt32(ro_marks_data["unit_absentcount1"]))
    //                            {
    //                                sb.Append("<td class='signborder'>" + (Convert.ToInt32(ro_marks_data["maxmarks_unit1"]) > 0 ? absent : "-") + "</td>");
    //                            }
    //                            else
    //                            {
    //                                sb.Append("<td class='signborder'>" + (Convert.ToInt32(ro_marks_data["maxmarks_unit1"]) > 0 ? Convert.ToString(ro_marks_data["Marks_unit1"]) : "-") + "</td>");
    //                            }

    //                        }
    //                        else {
    //                            sb.Append("<td class='signborder'>-</td>");

    //                        }
    //                        //sb.Append("<td class='signborder'>" + (Convert.ToInt32(ro_marks_data["maxmarks_unit"]) > 0 ? Convert.ToString(ro_marks_data["Marks_unit"]) : "-") + "</td>");
    //                        if (Convert.ToInt32(ro_marks_data["only_For_grade"]) == 0)
    //                        {
    //                            if (Convert.ToInt32(ro_marks_data["sem_entrycount1"]) == Convert.ToInt32(ro_marks_data["sem_absentcount1"]))
    //                            {
    //                                sb.Append("<td class='signborder'>" + (Convert.ToInt32(ro_marks_data["maxmarks_sem1"]) > 0 ? absent : "-") + "</td>");
    //                            }
    //                            else
    //                            {
    //                                sb.Append("<td class='signborder'>" + (Convert.ToInt32(ro_marks_data["maxmarks_sem1"]) > 0 ? Convert.ToString(ro_marks_data["Marks_sem1"]) : "-") + "</td>");
    //                            }

    //                        }
    //                        else
    //                        {
    //                            sb.Append("<td class='signborder'>-</td>");

    //                        }
    //                        //sb.Append("<td class='signborder'>" + (Convert.ToInt32(ro_marks_data["maxmarks_sem"]) > 0 ? Convert.ToString(ro_marks_data["Marks_sem"]) : "-") + "</td>");

    //                        if (Convert.ToInt32(ro_marks_data["only_For_grade"]) == 0)
    //                        {
    //                            sb.Append("<td class='signborder'>" + (Convert.ToInt32(ro_marks_data["maxmarks_unit1"]) + Convert.ToDecimal(ro_marks_data["maxmarks_sem1"]) > 0 ? Convert.ToString(Convert.ToInt32(ro_marks_data["Marks_unit1"]) + Convert.ToDecimal(ro_marks_data["Marks_sem1"])) : "-") + "</td>");
    //                        }
    //                        else {
    //                            if (Convert.ToInt32(ro_marks_data["maxmarks_unit1"]) + Convert.ToDecimal(ro_marks_data["maxmarks_sem1"]) > 0)
    //                            {

    //                                Decimal percentage_per_sub =( Convert.ToDecimal(ro_marks_data["Marks_unit1"]) + Convert.ToDecimal(ro_marks_data["Marks_sem1"])) * 100 / (Convert.ToDecimal(ro_marks_data["maxmarks_unit1"]) + Convert.ToDecimal(ro_marks_data["maxmarks_sem1"]));

    //                                grade = Getgradeandpoints_new(Convert.ToString(dt_student_data.Rows[0]["Class_name"]), percentage_per_sub);
    //                            }
    //                            else {

    //                                grade = "-";
    //                            }

    //                            sb.Append("<td class='signborder'>" +grade + "</td>");
    //                        }

    //                        //////////////////////////////////////////////------------------for sem 2------------------------------------------------------------------////////////////

    //                        sb.Append("<td class='signborder'>" + Convert.ToString(Convert.ToInt32(ro_marks_data["maxmarks_unit2"]) + Convert.ToInt32(ro_marks_data["maxmarks_sem2"])) + "</td>");

    //                        if (Convert.ToInt32(ro_marks_data["only_For_grade"]) == 0)
    //                        {
    //                            if (Convert.ToInt32(ro_marks_data["unit_entrycount2"]) == Convert.ToInt32(ro_marks_data["unit_absentcount2"]))
    //                            {
    //                                sb.Append("<td class='signborder'>" + (Convert.ToInt32(ro_marks_data["maxmarks_unit2"]) > 0 ? absent : "-") + "</td>");
    //                            }
    //                            else
    //                            {
    //                                sb.Append("<td class='signborder'>" + (Convert.ToInt32(ro_marks_data["maxmarks_unit2"]) > 0 ? Convert.ToString(ro_marks_data["Marks_unit2"]) : "-") + "</td>");
    //                            }

    //                        }
    //                        else
    //                        {
    //                            sb.Append("<td class='signborder'>-</td>");

    //                        }
    //                        //sb.Append("<td class='signborder'>" + (Convert.ToInt32(ro_marks_data["maxmarks_unit"]) > 0 ? Convert.ToString(ro_marks_data["Marks_unit"]) : "-") + "</td>");
    //                        if (Convert.ToInt32(ro_marks_data["only_For_grade"]) == 0)
    //                        {
    //                            if (Convert.ToInt32(ro_marks_data["sem_entrycount2"]) == Convert.ToInt32(ro_marks_data["sem_absentcount2"]))
    //                            {
    //                                sb.Append("<td class='signborder'>" + (Convert.ToInt32(ro_marks_data["maxmarks_sem2"]) > 0 ? absent : "-") + "</td>");
    //                            }
    //                            else
    //                            {
    //                                sb.Append("<td class='signborder'>" + (Convert.ToInt32(ro_marks_data["maxmarks_sem2"]) > 0 ? Convert.ToString(ro_marks_data["Marks_sem2"]) : "-") + "</td>");
    //                            }

    //                        }
    //                        else
    //                        {
    //                            sb.Append("<td class='signborder'>-</td>");

    //                        }
    //                        //sb.Append("<td class='signborder'>" + (Convert.ToInt32(ro_marks_data["maxmarks_sem"]) > 0 ? Convert.ToString(ro_marks_data["Marks_sem"]) : "-") + "</td>");

    //                        if (Convert.ToInt32(ro_marks_data["only_For_grade"]) == 0)
    //                        {
    //                            sb.Append("<td class='signborder'>" + (Convert.ToInt32(ro_marks_data["maxmarks_unit2"]) + Convert.ToDecimal(ro_marks_data["maxmarks_sem2"]) > 0 ? Convert.ToString(Convert.ToInt32(ro_marks_data["Marks_unit2"]) + Convert.ToDecimal(ro_marks_data["Marks_sem2"])) : "-") + "</td>");
    //                        }
    //                        else
    //                        {
    //                            if (Convert.ToInt32(ro_marks_data["maxmarks_unit2"]) + Convert.ToDecimal(ro_marks_data["maxmarks_sem2"]) > 0)
    //                            {

    //                                Decimal percentage_per_sub = (Convert.ToDecimal(ro_marks_data["Marks_unit2"]) + Convert.ToDecimal(ro_marks_data["Marks_sem2"])) * 100 / (Convert.ToDecimal(ro_marks_data["maxmarks_unit2"]) + Convert.ToDecimal(ro_marks_data["maxmarks_sem2"]));

    //                                grade = Getgradeandpoints_new(Convert.ToString(dt_student_data.Rows[0]["Class_name"]), percentage_per_sub);
    //                            }
    //                            else
    //                            {

    //                                grade = "-";
    //                            }

    //                            sb.Append("<td class='signborder'>" + grade + "</td>");
    //                        }

    //                        sb.Append("<td class='signborder'>" + Convert.ToDecimal(Convert.ToDecimal(ro_marks_data["Marks_unit1"]) + Convert.ToDecimal(ro_marks_data["Marks_sem1"]) + Convert.ToDecimal(ro_marks_data["Marks_unit2"]) + Convert.ToDecimal(ro_marks_data["Marks_sem2"])) + "</td>");

    //                        sb.Append("<td class='signborder'>"+ Convert.ToInt32(Convert.ToInt32(ro_marks_data["maxmarks_unit1"])+ Convert.ToInt32(ro_marks_data["maxmarks_sem1"])+ Convert.ToInt32(ro_marks_data["maxmarks_unit2"])+ Convert.ToInt32(ro_marks_data["maxmarks_sem2"]))/1 +"</td>");
    //                        sb.Append("<td class='signborder'>dfkjgjdfgkjdf</td>");
    //                    }
    //                    else
    //                    {
    //                        if (priv_grp_id == Convert.ToInt32(ro_marks_data["group_id"]))
    //                        {

    //                            sb.Append("<td class='signborder'>" + Convert.ToString(Convert.ToInt32(ro_marks_data["maxmarks_unit1"]) + Convert.ToInt32(ro_marks_data["maxmarks_sem1"])) + "</td>");
    //                            if (Convert.ToInt32(ro_marks_data["unit_entrycount1"]) == Convert.ToInt32(ro_marks_data["unit_absentcount1"]))
    //                            {
    //                                sb.Append("<td class='signborder'>" + (Convert.ToInt32(ro_marks_data["maxmarks_unit1"]) > 0 ? absent : "-") + "</td>");
    //                            }
    //                            else
    //                            {
    //                                sb.Append("<td class='signborder'>" + (Convert.ToInt32(ro_marks_data["maxmarks_unit1"]) > 0 ? Convert.ToString(ro_marks_data["Marks_unit1"]) : "-") + "</td>");
    //                            }
    //                            if (Convert.ToInt32(ro_marks_data["sem_entrycount1"]) == Convert.ToInt32(ro_marks_data["sem_absentcount1"]))
    //                            {
    //                                sb.Append("<td class='signborder'>" + (Convert.ToInt32(ro_marks_data["maxmarks_sem1"]) > 0 ? absent : "-") + "</td>");
    //                            }
    //                            else
    //                            {
    //                                sb.Append("<td class='signborder'>" + (Convert.ToInt32(ro_marks_data["maxmarks_sem1"]) > 0 ? Convert.ToString(ro_marks_data["Marks_sem1"]) : "-") + "</td>");
    //                            }
    //                            ///====================================================================================================
    //                            ///
    //                            sb.Append("<td class='signborder'>" + Convert.ToString(Convert.ToInt32(ro_marks_data["maxmarks_unit2"]) + Convert.ToInt32(ro_marks_data["maxmarks_sem2"])) + "</td>");
    //                            if (Convert.ToInt32(ro_marks_data["unit_entrycount1"]) == Convert.ToInt32(ro_marks_data["unit_absentcount1"]))
    //                            {
    //                                sb.Append("<td class='signborder'>" + (Convert.ToInt32(ro_marks_data["maxmarks_unit2"]) > 0 ? absent : "-") + "</td>");
    //                            }
    //                            else
    //                            {
    //                                sb.Append("<td class='signborder'>" + (Convert.ToInt32(ro_marks_data["maxmarks_unit2"]) > 0 ? Convert.ToString(ro_marks_data["Marks_unit2"]) : "-") + "</td>");
    //                            }
    //                            if (Convert.ToInt32(ro_marks_data["sem_entrycount2"]) == Convert.ToInt32(ro_marks_data["sem_absentcount2"]))
    //                            {
    //                                sb.Append("<td class='signborder'>" + (Convert.ToInt32(ro_marks_data["maxmarks_sem2"]) > 0 ? absent : "-") + "</td>");
    //                            }
    //                            else
    //                            {
    //                                sb.Append("<td class='signborder'>" + (Convert.ToInt32(ro_marks_data["maxmarks_sem2"]) > 0 ? Convert.ToString(ro_marks_data["Marks_sem2"]) : "-") + "</td>");
    //                            }

    //                        }
    //                        else
    //                        {



    //                            sb.Append("<td class='signborder'>" + Convert.ToString(Convert.ToInt32(ro_marks_data["maxmarks_unit1"]) + Convert.ToInt32(ro_marks_data["maxmarks_sem1"])) + "</td>");


    //                            if (Convert.ToInt32(ro_marks_data["unit_entrycount1"]) == Convert.ToInt32(ro_marks_data["unit_absentcount1"]))
    //                            {
    //                                sb.Append("<td class='signborder'>" + (Convert.ToInt32(ro_marks_data["maxmarks_unit1"]) > 0 ? absent : "-") + "</td>");
    //                            }
    //                            else
    //                            {
    //                                sb.Append("<td class='signborder'>" + (Convert.ToInt32(ro_marks_data["maxmarks_unit1"]) > 0 ? Convert.ToString(ro_marks_data["Marks_unit1"]) : "-") + "</td>");
    //                            }
    //                            if (Convert.ToInt32(ro_marks_data["sem_entrycount1"]) == Convert.ToInt32(ro_marks_data["sem_absentcount1"]))
    //                            {
    //                                sb.Append("<td class='signborder'>" + (Convert.ToInt32(ro_marks_data["maxmarks_sem1"]) > 0 ? absent : "-") + "</td>");
    //                            }
    //                            else
    //                            {
    //                                sb.Append("<td class='signborder'>" + (Convert.ToInt32(ro_marks_data["maxmarks_sem1"]) > 0 ? Convert.ToString(ro_marks_data["Marks_sem1"]) : "-") + "</td>");
    //                            }



    //                            priv_grp_id = Convert.ToInt32(ro_marks_data["group_id"]);
    //                            obtainmarks_unit1 = 0;
    //                            outof_unit1 = 0;
    //                            obtainmarks_sem1= 0;
    //                            outof_sem1 = 0;
    //                            priv_grp_id = Convert.ToInt32(ro_marks_data["group_id"]);

    //                            foreach (DataRow dr in dt_marks_data.Rows)
    //                            {
    //                                if (Convert.ToString(dr["group_id"]) == Convert.ToString(priv_grp_id))
    //                                {
    //                                    obtainmarks_unit1 += Convert.ToInt32(dr["Marks_unit1"]);
    //                                    outof_unit1 += Convert.ToInt32(dr["maxmarks_unit1"]);
    //                                    obtainmarks_sem1 += Convert.ToInt32(dr["Marks_sem1"]);
    //                                    outof_sem1 += Convert.ToInt32(dr["maxmarks_sem1"]);
    //                                    unit_entrycount1 += Convert.ToInt32(dr["unit_entrycount1"]);
    //                                    unit_abcount1 += Convert.ToInt32(dr["unit_absentcount1"]);
    //                                    sem_entrycount1 += Convert.ToInt32(dr["unit_entrycount1"]);
    //                                    sem_abcount1 += Convert.ToInt32(dr["sem_absentcount1"]);
    //                                }

    //                            }


    //                            if (Convert.ToInt32(ro_marks_data["only_For_grade"]) == 0)
    //                            {


    //                                sb.Append("<td class='signborder' rowspan='" + group_count + "'>" + ((Convert.ToInt32(outof_unit1) + Convert.ToDecimal(outof_sem1)) > 0 ? Convert.ToString(Convert.ToInt32(obtainmarks_unit1) + Convert.ToDecimal(obtainmarks_sem1)) : "-") + "</td>");
    //                                //if (unit_entrycount1 == unit_abcount1 && sem_entrycount1 == sem_abcount1)
    //                                //{
    //                                //    sb.Append("<td class='signborder' rowspan='" + group_count + "'>" + ((Convert.ToInt32(outof_unit1) + Convert.ToDecimal(outof_sem1)) > 0 ? absent : "-") + "</td>");
    //                                //}
    //                                //else
    //                                //{
    //                                //    sb.Append("<td class='signborder' rowspan='" + group_count + "'>" + ((Convert.ToInt32(outof_unit1) + Convert.ToDecimal(outof_sem1)) > 0 ? Convert.ToString(Convert.ToInt32(obtainmarks_unit1) + Convert.ToDecimal(obtainmarks_sem1)) : "-") + "</td>");
    //                                //}



    //                            }
    //                            else
    //                            {
    //                                if (unit_entrycount1 == unit_abcount1 && sem_entrycount1 == sem_abcount1)
    //                                {
    //                                    sb.Append("<td class='signborder' rowspan='" + group_count + "'>" + ((Convert.ToInt32(outof_unit1) + Convert.ToDecimal(outof_sem1)) > 0 ? absent : "-") + "</td>");
    //                                }
    //                                else { 
    //                                    if ((Convert.ToInt32(outof_unit1) + Convert.ToDecimal(outof_sem1) )> 0)
    //                                {
    //                                    Decimal percentage_per_sub = Convert.ToDecimal(obtainmarks_unit1) + Convert.ToDecimal(obtainmarks_sem1) * 100 / Convert.ToDecimal(outof_unit1) + Convert.ToDecimal(outof_sem1);

    //                                    grade = Getgradeandpoints_new(Convert.ToString(dt_student_data.Rows[0]["Class_name"]), percentage_per_sub);
    //                                }
    //                                else
    //                                {

    //                                    grade = "-";
    //                                }

    //                                sb.Append("<td class='signborder'>" + grade + "</td>");

    //                                }

    //                            }

    //                            /////////////////////////////////last///////////////////////////
    //                            sb.Append("<td class='signborder'>" + Convert.ToString(Convert.ToInt32(ro_marks_data["maxmarks_unit2"]) + Convert.ToInt32(ro_marks_data["maxmarks_sem2"])) + "</td>");


    //                            if (Convert.ToInt32(ro_marks_data["unit_entrycount2"]) == Convert.ToInt32(ro_marks_data["unit_absentcount2"]))
    //                            {
    //                                sb.Append("<td class='signborder'>" + (Convert.ToInt32(ro_marks_data["maxmarks_unit2"]) > 0 ? absent : "-") + "</td>");
    //                            }
    //                            else
    //                            {
    //                                sb.Append("<td class='signborder'>" + (Convert.ToInt32(ro_marks_data["maxmarks_unit2"]) > 0 ? Convert.ToString(ro_marks_data["Marks_unit2"]) : "-") + "</td>");
    //                            }
    //                            if (Convert.ToInt32(ro_marks_data["sem_entrycount2"]) == Convert.ToInt32(ro_marks_data["sem_absentcount2"]))
    //                            {
    //                                sb.Append("<td class='signborder'>" + (Convert.ToInt32(ro_marks_data["maxmarks_sem2"]) > 0 ? absent : "-") + "</td>");
    //                            }
    //                            else
    //                            {
    //                                sb.Append("<td class='signborder'>" + (Convert.ToInt32(ro_marks_data["maxmarks_sem2"]) > 0 ? Convert.ToString(ro_marks_data["Marks_sem2"]) : "-") + "</td>");
    //                            }



    //                            priv_grp_id = Convert.ToInt32(ro_marks_data["group_id"]);
    //                            obtainmarks_unit2 = 0;
    //                            outof_unit2 = 0;
    //                            obtainmarks_sem2 = 0;
    //                            outof_sem2 = 0;
    //                            priv_grp_id= Convert.ToInt32(ro_marks_data["group_id"]);

    //                            foreach (DataRow dr in dt_marks_data.Rows)
    //                            {
    //                                if (Convert.ToString(dr["group_id"]) == Convert.ToString(priv_grp_id))
    //                                {
    //                                    obtainmarks_unit2 += Convert.ToInt32(dr["Marks_unit2"]);
    //                                    outof_unit2 += Convert.ToInt32(dr["maxmarks_unit2"]);
    //                                    obtainmarks_sem2 += Convert.ToInt32(dr["Marks_sem2"]);
    //                                    outof_sem2 += Convert.ToInt32(dr["maxmarks_sem2"]);
    //                                    unit_entrycount2 += Convert.ToInt32(dr["unit_entrycount2"]);
    //                                    unit_abcount2 += Convert.ToInt32(dr["unit_absentcount2"]);
    //                                    sem_entrycount2 += Convert.ToInt32(dr["unit_entrycount2"]);
    //                                    sem_abcount2 += Convert.ToInt32(dr["sem_absentcount2"]);
    //                                }

    //                            }


    //                            if (Convert.ToInt32(ro_marks_data["only_For_grade"]) == 0)
    //                            {
    //                                sb.Append("<td class='signborder' rowspan='" + group_count + "'>" + ((Convert.ToInt32(outof_unit2) + Convert.ToDecimal(outof_sem2)) > 0 ? Convert.ToString(Convert.ToInt32(obtainmarks_unit2) + Convert.ToDecimal(obtainmarks_sem2)) : "-") + "</td>");
    //                                sb.Append("<td class='signborder' rowspan='" + group_count + "'>" + Convert.ToDecimal((obtainmarks_unit1 + obtainmarks_sem1+ obtainmarks_unit2 + obtainmarks_sem2)) + "</td>");
    //                                //sb.Append("<td class='signborder' rowspan='" + group_count + "'>" + Convert.ToDecimal(Convert.ToDecimal((outof_unit1 + outof_sem1 + outof_unit2 + outof_sem2))/2) + "</td>");
    //                                sb.Append("<td class='signborder' rowspan='" + group_count + "'>" + Convert.ToDecimal(Convert.ToDecimal((outof_unit1 + outof_sem1 + outof_unit2 + outof_sem2)) / 1) + "/2</td>");
    //                                //if (unit_entrycount2 == unit_abcount2 && sem_entrycount2 == sem_abcount2)
    //                                //{
    //                                //    sb.Append("<td class='signborder' rowspan='" + group_count + "'>" + ((Convert.ToInt32(outof_unit2) + Convert.ToDecimal(outof_sem2)) > 0 ? absent : "-") + "</td>");
    //                                //}
    //                                //else
    //                                //{

    //                                //    sb.Append("<td class='signborder' rowspan='" + group_count + "'>" + ((Convert.ToInt32(outof_unit2) + Convert.ToDecimal(outof_sem2)) > 0 ? Convert.ToString(Convert.ToInt32(obtainmarks_unit2) + Convert.ToDecimal(obtainmarks_sem2)) : "-") + "</td>");
    //                                //}



    //                            }
    //                            else
    //                            {
    //                                if (unit_entrycount2 == unit_abcount2 && sem_entrycount2 == sem_abcount2)
    //                                {
    //                                    sb.Append("<td class='signborder' rowspan='" + group_count + "'>" + ((Convert.ToInt32(outof_unit2) + Convert.ToDecimal(outof_sem2)) > 0 ? absent : "-") + "</td>");
    //                                }
    //                                else
    //                                {
    //                                    if ((Convert.ToInt32(outof_unit2) + Convert.ToDecimal(outof_sem2)) > 0)
    //                                    {
    //                                        Decimal percentage_per_sub = Convert.ToDecimal(obtainmarks_unit2) + Convert.ToDecimal(obtainmarks_sem2) * 100 / Convert.ToDecimal(outof_unit2) + Convert.ToDecimal(outof_sem2);

    //                                        grade = Getgradeandpoints_new(Convert.ToString(dt_student_data.Rows[0]["Class_name"]), percentage_per_sub);
    //                                    }
    //                                    else
    //                                    {

    //                                        grade = "-";
    //                                    }

    //                                    sb.Append("<td class='signborder'>" + grade + "</td>");

    //                                }

    //                            }
    //                        }

    //                    }   



    //                    //if (row == 1)
    //                    //{
    //                    //    //sb.Append("<td class='signborder'><u><b>REMARKS</b></u></td>");
    //                    //    sb.Append("<td rowspan='4' class='signborder'><u></u></td>");


    //                    //}
    //                    //else if (row == 2)
    //                    //{
    //                    //    //sb.Append("<td rowspan=''  class='signborder'>" + Convert.ToString(dt_remark_data.Rows[0]["SpecialProgress"]).ToUpper() + "</td>");

    //                    //}
    //                    //else if (row == 5)
    //                    //{
    //                    //    sb.Append("<td class='signborder'><u><b>PERCENTAGE</b></u></td>");

    //                    //}
    //                    //else if (row == 6)
    //                    //{
    //                    //    //sb.Append("<td rowspan='3'  class='signborder'>" + Convert.ToString(dt_remark_data.Rows[0]["InterestHobbies"]).ToUpper() + "</td>");
    //                    //    Decimal percent = (Convert.ToDecimal(sum_Marks_unit) + Convert.ToDecimal(sum_Marks_sem)) * 100 /Convert.ToDecimal(grand_maxmarks) ;
    //                    //    sb.Append("<td rowspan='3'  class='signborder'>" + decimal.Round(percent,2, MidpointRounding.AwayFromZero) + "%</td>");


    //                    //}
    //                    //else if (row == 9)
    //                    //{
    //                    //    sb.Append("<td class='signborder'><u><b>RANK</b></u></td>");

    //                    //}
    //                    //else if (row == 10)
    //                    //{
    //                    //    sb.Append("<td rowspan='3'  class='signborder'>" + Convert.ToString(dt_remark_data.Rows[0]["Improvement"]).ToUpper() + "</td>");

    //                    //}


    //                    //else if (row > 12)
    //                    //{
    //                    //    sb.Append("<td class='signborder'></td>");
    //                    //}
    //                    //else
    //                    //{
    //                    //    ///  sb.Append("<td class='signborder'><b>-</b></td>");
    //                    //}



    //                    //if (row > 12)
    //                    //{
    //                    //    sb.Append("<td style=' width:5%' class='signborder'>-</td>");
    //                    //    sb.Append("<td style=' width:5%' class='signborder'>-</td>");
    //                    //    sb.Append("<td style=' width:5%' class='signborder'>-</td>");
    //                    //}
    //                    //else
    //                    //{

    //                    //    if (Convert.ToInt32(selection_month) >= row)
    //                    //    {
    //                    //        sb.Append("<td style=' width:5%' class='signborder'>" + Convert.ToString(dt_for_attendance.Rows[0]["Month"]).ToUpper() + "</td>");
    //                    //        sb.Append("<td style=' width:5%' class='signborder'>" + Convert.ToString(dt_for_attendance.Rows[0]["workingdaycount"]).ToUpper() + "</td>");
    //                    //        sb.Append("<td style=' width:5%' class='signborder'>" + Convert.ToString(dt_for_attendance.Rows[0]["Present"]).ToUpper() + "</td>");
    //                    //        total_present_days += Convert.ToInt32(dt_for_attendance.Rows[0]["Present"]);
    //                    //        total_working_days += Convert.ToInt32(dt_for_attendance.Rows[0]["workingdaycount"]);
    //                    //    }
    //                    //    else
    //                    //    {
    //                    //        sb.Append("<td style=' width:5%' class='signborder'>-</td>");
    //                    //        sb.Append("<td style=' width:5%' class='signborder'>-</td>");
    //                    //        sb.Append("<td style=' width:5%' class='signborder'>-</td>");


    //                    //    }
    //                    //}
    //                    sb.Append("</tr>");
    //                }



    //                if (subject_count < 12)
    //                {
    //                    //                    row++;
    //                    //                    for (int s = row; s <= 12; s++)
    //                    //                    {


    //                    //                        sb.Append("<tr>");
    //                    //                        sb.Append("<td class='startborder'>-</td>");
    //                    //                        sb.Append("<td class='signborder'>-</td>");
    //                    //                        sb.Append("<td class='signborder'>-</td>");
    //                    //                        sb.Append("<td class='signborder'>-</td>");
    //                    //                        sb.Append("<td class='signborder'>-</td>");
    //                    //                        //sb.Append("<td class='signborder'>-</td>");
    //                    //                        //sb.Append("<td class='signborder'>-</td>");


    //                    //                        if (s == 1)
    //                    //                        {
    //                    //                            sb.Append("<td class='signborder'><u><b>SpecialProgress</b></u></td>");

    //                    //                        }
    //                    //                        else if (s == 2)
    //                    //                        {
    //                    //                            sb.Append("<td rowspan='3'  class='signborder'>" + Convert.ToString(dt_remark_data.Rows[0]["SpecialProgress"]).ToUpper() + "</td>");

    //                    //                        }
    //                    //                        else if (s == 5)
    //                    //                        {
    //                    //                            sb.Append("<td class='signborder'><u><b>INTEREST HOBBIES</b></u></td>");

    //                    //                        }
    //                    //                        else if (s == 6)
    //                    //                        {
    //                    //                            sb.Append("<td rowspan='3'  class='signborder'>" + Convert.ToString(dt_remark_data.Rows[0]["InterestHobbies"]).ToUpper() + "</td>");

    //                    //                        }
    //                    //                        else if (s == 9)
    //                    //                        {
    //                    //                            sb.Append("<td class='signborder'><u><b>IMPROVEMENT</b></u></td>");

    //                    //                        }
    //                    //                        else if (s == 10)
    //                    //                        {
    //                    //                            sb.Append("<td rowspan='3'  class='signborder'>" + Convert.ToString(dt_remark_data.Rows[0]["Improvement"]).ToUpper() + "</td>");

    //                    //                        }
    //                    //                        string sql1 = "0";

    //                    //                        sql1 = string.Format(@" 
    //                    //select a.[Month],isnull (b.workingdaycount,0)workingdaycount,isnull(c.Present,0) Present from (
    //                    //select xx.[Month],xx.MonthID,xx.month_no from [GetMonth] xx
    //                    //) as A
    //                    //left join  
    //                    //(
    //                    // select isnull (workingdaycount,0)workingdaycount,class_id,acadmic_year,month_id from tbl_working_day_examination  where class_id='{2}' and acadmic_year={0}
    //                    // )
    //                    // as B
    //                    // on a.MonthID=b.month_id 
    //                    // and b.class_id='{2}' 
    //                    // left join  
    //                    //(
    //                    // select isnull (Present,0)Present,AttendenceMonth  from tblstudentattendencedetailsmonthly  where Class_Name='{2}'  and StudentCode={1} and Acadmic_year={0}
    //                    // )
    //                    // as c

    //                    //on a.month_no=c.AttendenceMonth

    //                    //where MonthID={3}", Convert.ToInt32(HttpContext.Current.Session["Year"]), studentcode, std, s);

    //                    //                        DataTable dt_for_attendance = operation.GetTable4Command(sql1);
    //                    //                        if (Convert.ToInt32(selection_month) >= row)
    //                    //                        {
    //                    //                            sb.Append("<td style=' width:5%' class='signborder'>" + Convert.ToString(dt_for_attendance.Rows[0]["Month"]).ToUpper() + "</td>");
    //                    //                            sb.Append("<td style=' width:5%' class='signborder'>" + Convert.ToString(dt_for_attendance.Rows[0]["workingdaycount"]).ToUpper() + "</td>");
    //                    //                            sb.Append("<td style=' width:5%' class='signborder'>" + Convert.ToString(dt_for_attendance.Rows[0]["Present"]).ToUpper() + "</td>");
    //                    //                            total_present_days += Convert.ToInt32(dt_for_attendance.Rows[0]["Present"]);
    //                    //                            total_working_days += Convert.ToInt32(dt_for_attendance.Rows[0]["workingdaycount"]);
    //                    //                        }
    //                    //                        else
    //                    //                        {
    //                    //                            sb.Append("<td style=' width:5%' class='signborder'>-</td>");
    //                    //                            sb.Append("<td style=' width:5%' class='signborder'>-</td>");
    //                    //                            sb.Append("<td style=' width:5%' class='signborder'>-</td>");
    //                    //                        }

    //                    //    sb.Append("</tr>");
    //                    //    row++;
    //                    //}




    //                }

    //                #endregion old_code

    //                //sb.Append("<tr>");
    //                //string grossgrade = "";

    //                //sb.Append("<td class='signborder'><b>GRAND TOTAL</b></td>");
    //                //sb.Append("<td class='signborder'><b>" + grand_maxmarks + "</b></td>");

    //                //sb.Append("<td class='signborder'><b></b></td>");
    //                //sb.Append("<td class='signborder'><b></b></td>");
    //                //sb.Append("<td class='signborder'><b>" + (sum_Marks_unit + sum_Marks_sem) + "</b></td>");














    //                //sb.Append("<td class='signborder'><b></b></td>");
    //                //sb.Append("<td class='signborder'><b>TOTAL</b></td>");
    //                //sb.Append("<td class='signborder'><b>" + Convert.ToString(total_working_days) + "</b></td>");
    //                //sb.Append("<td class='signborder'><b>" + Convert.ToString(total_present_days) + "</b></td>");
    //                //sb.Append("</tr>");


    //                //sb.Append("<tr>");
    //                //sb.Append("<td colspan='6'  class='signborder'></td>");
    //                //Decimal attendacepercent = Convert.ToDecimal(total_present_days) * 100 / Convert.ToDecimal(total_working_days);
    //                //sb.Append("<td colspan='3'  class='signborder'>Percentage of Attendance:" + decimal.Round(attendacepercent, 2, MidpointRounding.AwayFromZero) + "%</td>");
    //                //sb.Append("</tr>");

    //                sb.Append("<tr>");
    //                //sb.Append("<td class='signborder'><b></b></td>");
    //                sb.Append("<td class='signborder'><b>TOTAL</b></td>");
    //                sb.Append("<td  class='signborder'><b>" + Convert.ToInt32(sum_max_Marks_unit1 + sum_max_Marks_sem1 )+ "</b></td>");
    //                ////
    //                sb.Append("<td  class='signborder'><b>" + Convert.ToInt32(sum_Marks_unit1) + "</b></td>"); //////sum_Marks_unit1

    //                sb.Append("<td  class='signborder'><b>" + Convert.ToInt32(sum_Marks_sem1) + "</b></td>");//sum_Marks_sem1
    //                sb.Append("<td  class='signborder'><b>" + Convert.ToInt32(sum_Marks_unit1+ sum_Marks_sem1) + "</b></td>"); //sum_Marks_unit1+sum_Marks_sem1


    //                sb.Append("<td  class='signborder'><b>" + Convert.ToInt32(sum_max_Marks_unit2 + sum_max_Marks_sem2) + "</b></td>");////sum_max_Marks_unit2+sum_max_Marks_sem2
    //                 sb.Append("<td  class='signborder'><b>" + Convert.ToInt32(sum_Marks_unit2) + "</b></td>");//////sum_Marks_unit2
    //                sb.Append("<td  class='signborder'><b>" + Convert.ToInt32(sum_Marks_sem2) + "</b></td>");//sum_Marks_sem2
    //                sb.Append("<td  class='signborder'><b>" + Convert.ToInt32(sum_Marks_unit2 + sum_Marks_sem2) + "</b></td>"); //sum_Marks_unit2+sum_Marks_sem2


    //                sb.Append("<td  class='signborder'><b>" + Convert.ToInt32(sum_Marks_unit1 + sum_Marks_sem1 + sum_Marks_unit2 + sum_Marks_sem2) + "</b></td>");//sum_Marks_unit1+sum_Marks_sem1+sum_Marks_unit2+sum_Marks_sem2
    //                sb.Append("<td  class='signborder'><b>" + Convert.ToInt32(sum_max_Marks_unit1 + sum_max_Marks_sem1 + sum_max_Marks_unit2 + sum_max_Marks_sem2) + "</b></td>");////sum_max_Marks_unit1+sum_max_Marks_sem1+sum_max_Marks_unit2+sum_max_Marks_sem2
    //                sb.Append("</tr>");
    //                sb.Append("</table>");
    //                sb.Append("</div>");
    //                sb.Append("<div>");




    //                sb.Append("<table cellspacing='0' cellpadding='2' style='font-size:13.0pt; font-family:Calibri; width:100%; background:white;margin-top:10px;'><tr>");


    //                string sql1 = "0";

    //                sql1 = string.Format(@" 
    //select a.[Month],isnull (b.workingdaycount,0)workingdaycount,convert(int,isnull (c.Present,0)) Present --- isnull(c.Present,0) Present
    //from (
    //select xx.[Month],xx.MonthID,xx.month_no from [GetMonth] xx
    //) as A
    //left join  
    //(
    // select isnull (workingdaycount,0)workingdaycount,class_id,acadmic_year,month_id from tbl_working_day_examination  where class_id='{2}' and acadmic_year={0}
    // )
    // as B
    // on a.MonthID=b.month_id 
    // and b.class_id='{2}' 
    // left join  
    //(
    // select isnull (Present,0)Present,AttendenceMonth  from tblstudentattendencedetailsmonthly  where Class_Name='{2}'  and StudentCode={1} and Acadmic_year={0}
    // )
    // as c
    //
    //on a.month_no =c.AttendenceMonth
    //
    //---where MonthID={3}", Convert.ToInt32(HttpContext.Current.Session["Year"]), studentcode, std, row);

    //                DataTable dt_for_attendance = operation.GetTable4Command(sql1);
    //                string sum_workingdaycount = dt_for_attendance.Compute("Sum(workingdaycount)", "").ToString();
    //                string sum_Present = dt_for_attendance.Compute("Sum(Present)", "").ToString();
    //                sb.Append("<tr>");
    //                sb.Append("<td style=' width:5%' class='signborder'><b>Month</b></td>");
    //                foreach (DataRow dr in dt_for_attendance.Rows)
    //                {
    //                    sb.Append("<td style=' width:5%' class='signborder'>" + Convert.ToString(dr["Month"]) + "</td>");

    //                }
    //                sb.Append("<td style=' width:5%' class='signborder'><b>TOTAL</b></td>");
    //                sb.Append("</tr>");
    //                sb.Append("<tr>");
    //                sb.Append("<td style=' width:5%' class='signborder'><b>Working Days</b></td>");

    //                foreach (DataRow dr in dt_for_attendance.Rows)
    //                {
    //                    sb.Append("<td style=' width:5%' class='signborder'>" + Convert.ToString(dr["workingdaycount"]) + "</td>");
    //                }
    //                sb.Append("<td style=' width:5%' class='signborder'><b>"+ sum_workingdaycount + "</b></td>");
    //                sb.Append("</tr>");
    //                sb.Append("<tr>");
    //                sb.Append("<td style=' width:5%' class='signborder'><b>Present Days</b></td>");
    //                foreach (DataRow dr in dt_for_attendance.Rows)
    //                {
    //                    sb.Append("<td style=' width:5%' class='signborder'>" + Convert.ToString(dr["Present"]) + "</td>");
    //                }
    //                sb.Append("<td style=' width:5%' class='signborder'><b>" + sum_Present + "</b></td>");
    //                sb.Append("</tr>");
    //                sb.Append("</table>");
    //                sb.Append("</div>");
    //                sb.Append("<div>");




    //                sb.Append("<table cellspacing='0' cellpadding='2' style='font-size:13.0pt; font-family:Calibri; width:100%; background:white;margin-top:10px;'><tr>");




    //                if (curdate != "" && curdate != "-")
    //                {
    //                    sb.Append("<td colspan='2' style='width:25%; text-align: left;' align='left' ><b>RESULT DECLARED ON : " + curdate + "</b></td>");
    //                }
    //                else
    //                {
    //                    sb.Append("<td colspan='2' style='width:25%; text-align: left;' align='left' ><b></b></td>");
    //                }
    //                if (reopen != "" && reopen != "-")
    //                {

    //                    sb.Append("<td colspan='4' style='width:25%; text-align: right;' align='right' class=''><b>SCHOOL REOPEN  : " + reopen + "</b></td></tr>");
    //                }
    //                else
    //                {
    //                    sb.Append("<td colspan='2' style='width:25%; text-align: right;' align='right' ><b></b></td>");
    //                }

    //                sb.Append("</tr>");

    //                sb.Append("<tr><td colspan='2' style='width:31%;' align='center' class='bottomtopborder'><b>Grade Key</b></td>");



    //                string signature = string.Format(@"select * from  (
    // select A.*,ISNULL (B.FIRST_HEADER_NAME,'')FIRST_HEADER_NAME,
    // ISNULL (B.SECOND_HEADER_NAME,'')SECOND_HEADER_NAME,
    // ISNULL (B.THIRD_HEADER_NAME,'')THIRD_HEADER_NAME from (
    //select BatchId,BatchCode from tblbatchcodeMaster WHERE Acadmic_year={0} 
    //) as A
    //left join  
    //
    //(
    // SELECT *
    //  FROM  DISPLAY_signature_header_NAME WHERE acadmic_year={0} 
    // )
    // as B
    // on a.BatchId=b.BatchId
    // ) as final where 
    //BatchCode='{1}'", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToString(dt_student_data.Rows[0]["Batch_Code"]).ToUpper());

    //                DataTable dt_for_signature_head = operation.GetTable4Command(signature);
    //                sb.Append("<td rowspan='6' style='vertical-align:bottom; width:20%;' align='center' class='lefttopborder'><b>" + Convert.ToString(dt_for_signature_head.Rows[0]["FIRST_HEADER_NAME"]).ToUpper() + "</b></td>");
    //                sb.Append("<td rowspan='6' style='vertical-align:bottom; width:19%;' align='center' class='lefttopborder'><b>" + Convert.ToString(dt_for_signature_head.Rows[0]["SECOND_HEADER_NAME"]).ToUpper() + " </b></td>");
    //                sb.Append("<td rowspan='6' style='vertical-align:bottom; width:21%;' align='center' class='lefttopborder'><b>" + Convert.ToString(dt_for_signature_head.Rows[0]["THIRD_HEADER_NAME"]).ToUpper() + "</b></td>");
    //                sb.Append("</tr>");
    //                sb.Append("<tr>");
    //                sb.Append("<td style='width:10%;text-align:left;'>A-EXCELLENT</td>");
    //                sb.Append("<td style='width:19%; text-align:left' class='leftborder'>75% & Above</td>");

    //                sb.Append("</tr>");
    //                sb.Append("<tr>");
    //                sb.Append("<td style='width:10%; text-align:left' class='topborder'>B-VERY GOOD</td>");
    //                sb.Append("<td style='width:19%; text-align:left' class='signborder'>60% - 74%</td>");
    //                sb.Append("</tr>");
    //                sb.Append("<tr>");
    //                sb.Append("<td style='width:10%; text-align:left' class='topborder'>C-GOOD</td>");
    //                sb.Append("<td style='width:19%; text-align:left'  class='signborder'>50% - 59%</td>");
    //                sb.Append("</tr>");
    //                sb.Append("<tr>");
    //                sb.Append("<td style='width:10%; text-align:left' class='topborder'>D-SATISFACTORY</td>");
    //                sb.Append("<td style='width:19%; text-align:left' class='signborder'>Below 35%</td>");
    //                sb.Append("</tr>");
    //                sb.Append("</tr>");
    //                sb.Append("<tr>");
    //                sb.Append("<td style='width:10%; text-align:left' class='topborder'>E-NOT SATISFACTORY</td>");
    //                sb.Append("<td style='width:19%; text-align:left' class='signborder'>0% - 34%</td>");
    //                sb.Append("</tr>");
    //                sb.Append("</table>");


    //                sb.Append("</div>");
    //                sb.Append("</div>");

    //                sb.Append("<p style='page-break-after:always'></p>");

    //            }










    //            #region old_html
    //            //                for (var w = 0; w < 10; w++)
    //            //                {
    //            //                    if (dtsubject.Rows.Count > w)
    //            //                    {
    //            //                        dvsubjectwise = new DataView(dtnew, "subjectcode='" + Convert.ToString(dtsubject.Rows[w][0]) + "'", "", DataViewRowState.CurrentRows);

    //            //                        dtsubwisemew = dvsubjectwise.ToTable();
    //            //                    }

    //            //                    if (dtsubwisemew != null && dtsubwisemew.Rows.Count > 0)
    //            //                    {
    //            //                        for (var z = 0; z < dtsubwisemew.Rows.Count; z++)
    //            //                        {
    //            //                            sb.Append("<tr>");
    //            //                            decimal femarks = 0, semarks = 0, femaxmarks = 0, semaxmarks = 0, fesetotalmarks = 0, fesetotalmaxmarks = 0;

    //            //                            femarks = (Convert.ToDecimal(Convert.ToDecimal(dtsubwisemew.Rows[z]["TotalStud1"].ToString() == "-" ? "0" : dtsubwisemew.Rows[z]["TotalStud1"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["TotalStud1"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["TotalStud1"])
    //            //                            ));
    //            //                            semarks = (Convert.ToDecimal(Convert.ToDecimal(dtsubwisemew.Rows[z]["TotalStud2"].ToString() == "-" ? "0" : dtsubwisemew.Rows[z]["TotalStud2"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["TotalStud2"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["TotalStud2"])
    //            //                            ));
    //            //                            femaxmarks = (Convert.ToDecimal(Convert.ToDecimal(dtsubwisemew.Rows[z]["TotalMax1"].ToString() == "-" ? "0" : dtsubwisemew.Rows[z]["TotalMax1"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["TotalMax1"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["TotalMax1"])
    //            //                                ));
    //            //                            semaxmarks = (Convert.ToDecimal(Convert.ToDecimal(dtsubwisemew.Rows[z]["TotalMax2"].ToString() == "-" ? "0" : dtsubwisemew.Rows[z]["TotalMax2"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["TotalMax2"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["TotalMax2"])
    //            //                            ));

    //            //                            fesetotalmarks = semarks;

    //            //                            fesetotalmaxmarks = semaxmarks;
    //            //                            string attendance = "";
    //            //                            string presentday = "";

    //            //                            if (dtsubject.Rows.Count > w)
    //            //                            {
    //            //                                Totalfemaxmarks += femaxmarks;
    //            //                                Totalfesetotalmarks += fesetotalmarks;

    //            //                                totalperp = ((Totalfesetotalmarks / Totalfemaxmarks) * 100);
    //            //                                fesetotalgrade3 = Getgradeandpoints(Totalfesetotalmarks, Totalfemaxmarks, 0);
    //            //                            }


    //            //                            for (i = 1; i < 10; i++)
    //            //                            {
    //            //                                switch (i)
    //            //                                {
    //            //                                    case 1:
    //            //                                        if (dtsubject.Rows.Count > w)
    //            //                                        {
    //            //                                            sb.Append("<td style='text-align:left; ' class='startborder'>&nbsp;&nbsp;" + Convert.ToString(dtsubwisemew.Rows[z]["subjecttitle"]) + "</td>");
    //            //                                        }
    //            //                                        else if (w == 9)
    //            //                                        {
    //            //                                            sb.Append("<td style='text-align:left; ' class='startborder'><b>&nbsp;&nbsp;GRAND TOTAL<b></td>");
    //            //                                        }
    //            //                                        else
    //            //                                            sb.Append("<td style='text-align:left; ' class='startborder'>&nbsp;&nbsp;</td>");
    //            //                                        break;
    //            //                                    case 2:
    //            //                                        if (femaxmarks == 0)
    //            //                                            sb.Append("<td class='signborder'>-</td>");
    //            //                                        else if (w == 11)
    //            //                                            sb.Append("<td class='signborder'>&nbsp;</td>");
    //            //                                        else if (w == 9)
    //            //                                            sb.Append("<td class='signborder'>" + Convert.ToString(Totalfemaxmarks) + "</td>");
    //            //                                        else
    //            //                                            sb.Append("<td class='signborder'>" + Convert.ToString(femaxmarks) + "</td>");
    //            //                                        break;
    //            //                                    case 3:
    //            //                                        if (femaxmarks == 0)
    //            //                                            sb.Append("<td class='signborder'>-</td>");
    //            //                                        else if (w == 11)
    //            //                                            sb.Append("<td class='signborder'>&nbsp;</td>");
    //            //                                        else if (w == 9)
    //            //                                            sb.Append("<td class='signborder'>" + Convert.ToString(Totalfesetotalmarks) + "</td>");
    //            //                                        else
    //            //                                            sb.Append("<td class='signborder'>" + Convert.ToString(fesetotalmarks) + "</td>");
    //            //                                        break;
    //            //                                    case 4:
    //            //                                        if (femaxmarks == 0)
    //            //                                            sb.Append("<td class='signborder'>-</td>");
    //            //                                        else if (w == 11)
    //            //                                            sb.Append("<td class='signborder'>&nbsp;</td>");
    //            //                                        else if (w == 9)
    //            //                                            sb.Append("<td class='signborder'>" + Convert.ToString(decimal.Round(totalperp, 0, MidpointRounding.AwayFromZero)) + "</td>");
    //            //                                        else
    //            //                                        {
    //            //                                            decimal totalperp2 = 0;
    //            //                                            sb.Append("<td class='signborder'>" + Convert.ToString(decimal.Round(totalperp2 = (fesetotalmarks / fesetotalmaxmarks) * 100, 0, MidpointRounding.AwayFromZero)) + "</td>");
    //            //                                        }
    //            //                                        break;

    //            //                                    case 7:
    //            //                                        string fesetotalgrade = Getgradeandpoints(fesetotalmarks, fesetotalmaxmarks, 0);



    //            //                                        if (w == 9)
    //            //                                            sb.Append("<td class='signborder'>" + Convert.ToString(fesetotalgrade3) + "</td>");
    //            //                                        else if (dtsubject.Rows.Count > w)
    //            //                                        {
    //            //                                            //sb.Append("<td class='signborder'>" + Convert.ToString(fesetotalgrade) + "</td>");
    //            //                                            sb.Append("<td class='signborder'>" + Convert.ToString(fesetotalgrade) + "</td>");

    //            //                                        }
    //            //                                        else
    //            //                                        {
    //            //                                            sb.Append("<td class='signborder'></td>");
    //            //                                        }
    //            //                                        break;
    //            //                                    case 8:

    //            //                                        if (w == 5)
    //            //                                        {
    //            //                                            sb.Append("<td style='text-align:center;' class='leftborder bottomborder topborder'><b>Conduct</b></td>");
    //            //                                        }

    //            //                                       /* else   if (w == 9)
    //            //                                        {
    //            //                                      //   string   totalperpstring = string.Format("{0:0}", totalperp);

    //            //                                            sb.Append("<td class='signborder'><b>" + decimal.Round(Convert.ToDecimal(totalperp), 2, MidpointRounding.AwayFromZero) + " </b></td>");
    //            //                                        }*/


    //            //                                        else if (w == 6)
    //            //                                        {
    //            //                                            //sb.Append("<td style='text-align:center;  ' class='leftborder bottomborder topborder'><b>PERCENTAGE</b></td>");
    //            //                                            if (DTRemakrs.Rows.Count > 0)
    //            //                                            {
    //            //                                                sb.Append("<td class='leftborder'  colspan='1' >" + Convert.ToString(DTRemakrs.Rows[0]["interesthobbies"]) + "</td>");
    //            //                                            }
    //            //                                            else
    //            //                                            {
    //            //                                                //sb.Append("<td class='leftborder' colspan='4' >&emsp;</td>");
    //            //                                                sb.Append("<td style='text-align:center;  ' class='leftborder'></td>");

    //            //                                            }
    //            //                                            //  sb.Append("<td style='text-align:center;  ' class='leftborder bottomborder topborder'><b>Conduct</b></td>");
    //            //                                        }
    //            //                                        else if (w == 0)
    //            //                                        {
    //            //                                            //sb.Append("<td style='text-align:center;  ' class='leftborder bottomborder topborder'><b>PERCENTAGE</b></td>");
    //            //                                            if (DTRemakrs.Rows.Count > 0)
    //            //                                            {
    //            //                                                sb.Append("<td class='leftborder'  colspan='1' >" + Convert.ToString(DTRemakrs.Rows[0]["specialprogress"]) + "</td>");
    //            //                                            }
    //            //                                            else
    //            //                                            {
    //            //                                                //sb.Append("<td class='leftborder' colspan='4' >&emsp;</td>");
    //            //                                                sb.Append("<td style='text-align:center;  ' class='leftborder'></td>");

    //            //                                            }
    //            //                                            //  sb.Append("<td style='text-align:center;  ' class='leftborder bottomborder topborder'><b>Conduct</b></td>");
    //            //                                        }
    //            //                                        else
    //            //                                        {
    //            //                                            sb.Append("<td class='leftborder'>&nbsp;</td>");
    //            //                                        }
    //            //                                        break;
    //            //                                    case 9:
    //            //                                        string totalpresent = "";
    //            //                                        // string totp = "0";
    //            //                                        //string attendance = "";
    //            //                                        #region
    //            //                                        if (semester == "1" || semester == "3" || semester == "2" || semester == "4")
    //            //                                        {
    //            //                                            if (w == 0)
    //            //                                            {
    //            //                                                sb.Append("<td class='signborder'>Jun</td>");


    //            //                                                totalpresent = string.Format(@"  select present from  tblstudentattendencedetailsmonthly  where acadmic_year={0} 
    //            //and StudentCode={1} and AttendenceMonth='6' 
    //            //", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));
    //            //                                                attendance = operation.ExecuteScalar4Command(totalpresent);
    //            //                                                string sql1 = "";
    //            //                                                sql1 = string.Format(@"select Jun from tblworkingdaymaster where  acadmic_year={1}  and class='{0}'", standard, Convert.ToInt32(HttpContext.Current.Session["Year"]));
    //            //                                                days = operation.ExecuteScalar4Command(sql1);

    //            //                                                totaldays = totaldays + (Convert.ToInt32(attendance == "" ? "0" : attendance));

    //            //                                                if (days == "0")
    //            //                                                {
    //            //                                                    days = "";
    //            //                                                }
    //            //                                                if (attendance == "0")
    //            //                                                {
    //            //                                                    attendance = "";
    //            //                                                }

    //            //                                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
    //            //                                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
    //            //                                            }
    //            //                                            else if (w == 1)
    //            //                                            {
    //            //                                                sb.Append("<td class='signborder'>July</td>");


    //            //                                                totalpresent = string.Format(@"  select present from  tblstudentattendencedetailsmonthly  where acadmic_year={0} 
    //            //and StudentCode={1} and AttendenceMonth='7' 
    //            //", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));
    //            //                                                attendance = operation.ExecuteScalar4Command(totalpresent);
    //            //                                                string sql1 = "";
    //            //                                                sql1 = string.Format(@"select July from tblworkingdaymaster where  acadmic_year={1}  and class='{0}'", standard, Convert.ToInt32(HttpContext.Current.Session["Year"]));
    //            //                                                days = operation.ExecuteScalar4Command(sql1);

    //            //                                                totaldays = totaldays + (Convert.ToInt32(attendance == "" ? "0" : attendance));

    //            //                                                if (days == "0")
    //            //                                                {
    //            //                                                    days = "";
    //            //                                                }
    //            //                                                if (attendance == "0")
    //            //                                                {
    //            //                                                    attendance = "";
    //            //                                                }

    //            //                                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
    //            //                                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
    //            //                                            }
    //            //                                            else if (w == 2)
    //            //                                            {
    //            //                                                sb.Append("<td class='signborder'>Aug</td>");


    //            //                                                totalpresent = string.Format(@"  select present from  tblstudentattendencedetailsmonthly  where acadmic_year={0} 
    //            //and StudentCode={1} and AttendenceMonth='8' 
    //            //", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));
    //            //                                                attendance = operation.ExecuteScalar4Command(totalpresent);
    //            //                                                string sql1 = "";
    //            //                                                sql1 = string.Format(@"select Aug from tblworkingdaymaster where  acadmic_year={1}  and class='{0}'", standard, Convert.ToInt32(HttpContext.Current.Session["Year"]));
    //            //                                                days = operation.ExecuteScalar4Command(sql1);

    //            //                                                totaldays = totaldays + (Convert.ToInt32(attendance == "" ? "0" : attendance));

    //            //                                                if (days == "0")
    //            //                                                {
    //            //                                                    days = "";
    //            //                                                }
    //            //                                                if (attendance == "0")
    //            //                                                {
    //            //                                                    attendance = "";
    //            //                                                }

    //            //                                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
    //            //                                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
    //            //                                            }
    //            //                                            else if (w == 3)
    //            //                                            {
    //            //                                                sb.Append("<td class='signborder'>Sep</td>");


    //            //                                                totalpresent = string.Format(@"  select present from  tblstudentattendencedetailsmonthly  where acadmic_year={0} 
    //            //and StudentCode={1} and AttendenceMonth='9' 
    //            //", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));
    //            //                                                attendance = operation.ExecuteScalar4Command(totalpresent);
    //            //                                                string sql1 = "";
    //            //                                                sql1 = string.Format(@"select sep from tblworkingdaymaster where  acadmic_year={1}  and class='{0}'", standard, Convert.ToInt32(HttpContext.Current.Session["Year"]));
    //            //                                                days = operation.ExecuteScalar4Command(sql1);

    //            //                                                totaldays = totaldays + (Convert.ToInt32(attendance == "" ? "0" : attendance));

    //            //                                                if (days == "0")
    //            //                                                {
    //            //                                                    days = "";
    //            //                                                }
    //            //                                                if (attendance == "0")
    //            //                                                {
    //            //                                                    attendance = "";
    //            //                                                }

    //            //                                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
    //            //                                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
    //            //                                            }
    //            //                                            else if (w == 4)
    //            //                                            {
    //            //                                                sb.Append("<td class='signborder'>Oct</td>");


    //            //                                                totalpresent = string.Format(@"  select present from  tblstudentattendencedetailsmonthly  where acadmic_year={0} 
    //            //and StudentCode={1} and AttendenceMonth='10' 
    //            //", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));
    //            //                                                attendance = operation.ExecuteScalar4Command(totalpresent);
    //            //                                                string sql1 = "";
    //            //                                                sql1 = string.Format(@"select oct from tblworkingdaymaster where  acadmic_year={1}  and class='{0}'", standard, Convert.ToInt32(HttpContext.Current.Session["Year"]));
    //            //                                                days = operation.ExecuteScalar4Command(sql1);

    //            //                                                totaldays = totaldays + (Convert.ToInt32(attendance == "" ? "0" : attendance));

    //            //                                                if (days == "0")
    //            //                                                {
    //            //                                                    days = "";
    //            //                                                }
    //            //                                                if (attendance == "0")
    //            //                                                {
    //            //                                                    attendance = "";
    //            //                                                }

    //            //                                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
    //            //                                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
    //            //                                            }

    //            //                                            else if (w == 5)
    //            //                                            {
    //            //                                                sb.Append("<td class='signborder'>Nov</td>");


    //            //                                                totalpresent = string.Format(@"  select present from  tblstudentattendencedetailsmonthly  where acadmic_year={0} 
    //            //and StudentCode={1} and AttendenceMonth='11' 
    //            //", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));
    //            //                                                attendance = operation.ExecuteScalar4Command(totalpresent);
    //            //                                                string sql1 = "";
    //            //                                                sql1 = string.Format(@"select Nov from tblworkingdaymaster where  acadmic_year={1}  and class='{0}'", standard, Convert.ToInt32(HttpContext.Current.Session["Year"]));
    //            //                                                days = operation.ExecuteScalar4Command(sql1);

    //            //                                                totaldays = totaldays + (Convert.ToInt32(attendance == "" ? "0" : attendance));

    //            //                                                if (days == "0")
    //            //                                                {
    //            //                                                    days = "";
    //            //                                                }
    //            //                                                if (attendance == "0")
    //            //                                                {
    //            //                                                    attendance = "";
    //            //                                                }

    //            //                                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
    //            //                                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
    //            //                                            }

    //            //                                            else if (w == 6)
    //            //                                            {
    //            //                                                sb.Append("<td class='signborder'>Dec</td>");


    //            //                                                totalpresent = string.Format(@"  select present from  tblstudentattendencedetailsmonthly  where acadmic_year={0} 
    //            //and StudentCode={1} and AttendenceMonth='12' 
    //            //", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));
    //            //                                                attendance = operation.ExecuteScalar4Command(totalpresent);
    //            //                                                string sql1 = "";
    //            //                                                sql1 = string.Format(@"select Dec from tblworkingdaymaster where  acadmic_year={1}  and class='{0}'", standard, Convert.ToInt32(HttpContext.Current.Session["Year"]));
    //            //                                                days = operation.ExecuteScalar4Command(sql1);

    //            //                                                totaldays = totaldays + (Convert.ToInt32(attendance == "" ? "0" : attendance));

    //            //                                                if (days == "0")
    //            //                                                {
    //            //                                                    days = "";
    //            //                                                }
    //            //                                                if (attendance == "0")
    //            //                                                {
    //            //                                                    attendance = "";
    //            //                                                }

    //            //                                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
    //            //                                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
    //            //                                            }

    //            //                                            else if (w == 7)
    //            //                                            {
    //            //                                                sb.Append("<td class='signborder'>Jan</td>");


    //            //                                                totalpresent = string.Format(@"  select present from  tblstudentattendencedetailsmonthly  where acadmic_year={0} 
    //            //and StudentCode={1} and AttendenceMonth='1' 
    //            //", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));
    //            //                                                attendance = operation.ExecuteScalar4Command(totalpresent);
    //            //                                                string sql1 = "";
    //            //                                                sql1 = string.Format(@"select Jan from tblworkingdaymaster where  acadmic_year={1}  and class='{0}'", standard, Convert.ToInt32(HttpContext.Current.Session["Year"]));
    //            //                                                days = operation.ExecuteScalar4Command(sql1);

    //            //                                                totaldays = totaldays + (Convert.ToInt32(attendance == "" ? "0" : attendance));

    //            //                                                if (days == "0")
    //            //                                                {
    //            //                                                    days = "";
    //            //                                                }
    //            //                                                if (attendance == "0")
    //            //                                                {
    //            //                                                    attendance = "";
    //            //                                                }

    //            //                                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
    //            //                                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
    //            //                                            }

    //            //                                            else if (w == 8)
    //            //                                            {
    //            //                                                sb.Append("<td class='signborder'></td>");
    //            //                                                sb.Append("<td style='width:5%;' class='signborder'></td>");
    //            //                                                sb.Append("<td style='width:5%;' class='signborder'></td>");
    //            //                                            }
    //            //                                            else if (w == 9)
    //            //                                            {
    //            //                                                string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails where acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
    //            //                                                if (attendance_type != "9")
    //            //                                                {
    //            //                                                    totalpresent = string.Format(@"select count(present) Attendance from tblstudentattendencedetails where day_status=1 and acadmic_year={0} and studentcode={1} and Present='P'", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));
    //            //                                                }
    //            //                                                else
    //            //                                                {
    //            //                                                    totalpresent = string.Format(@"select sum(convert(int,present))present from tblstudentattendencedetails where acadmic_year={0} and 
    //            //                                        studentcode={1} and attendencemonth between 6 and 10 ", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);

    //            //                                                }
    //            //                                                attendance = operation.ExecuteScalar4Command(totalpresent);
    //            //                                                sb.Append("<td class='signborder'><b>TOTAL</b></td>");

    //            //                                                if (Convert.ToString(totaldays) == "0")
    //            //                                                {
    //            //                                                    sb.Append("<td style='width:5%;' class='signborder'></td>");
    //            //                                                    sb.Append("<td class='signborder'></td>");
    //            //                                                }
    //            //                                                else
    //            //                                                {


    //            //                                                    string totalworkingpp = operation.ExecuteScalar4Command(string.Format(@"select Jun+July+Aug+Sep+Oct+Nov+dec+jan from tblworkingdaymaster where  acadmic_year={1}  and class='{0}'"
    //            //                                           , standard, Convert.ToInt32(HttpContext.Current.Session["Year"])));





    //            //                                                    sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(totalworkingpp) + "</td>");
    //            //                                                    sb.Append("<td class='signborder'>" + Convert.ToString(totaldays) + "</td>");
    //            //                                                }
    //            //                                            }
    //            //                                            //else if (w == 7)
    //            //                                            //{
    //            //                                            //    sb.Append("<td colspan='3' class='lefttopborder' style='text-align:right; width:20%'>Height in feet and inches: </td>");
    //            //                                            //    sb.Append("<td colspan='3' class='lefttopborder' style='text-align:right; width:20%'>Height in feet and inches:  " + Convert.ToString(dtnew.Rows[0]["height"]).ToUpper() + "</td>");
    //            //                                            //}
    //            //                                            //else if (w == 8)
    //            //                                            //{
    //            //                                            //    sb.Append("<td colspan='3' class='lefttopborder' style='text-align:right;'>Weight in kg : " + Convert.ToString(dtnew.Rows[0]["weight"]).ToUpper() + "</td>");
    //            //                                            //    sb.Append("<td colspan='3' class='lefttopborder' style='text-align:right;'>Weight in kg : </td>");
    //            //                                            //}
    //            //                                            //else if (w == 9)
    //            //                                            //{
    //            //                                            //    sb.Append("<td class='signborder' colspan='3'>&nbsp;</td>");
    //            //                                            //}
    //            //                                            else
    //            //                                            {
    //            //                                                sb.Append("<td class='signborder'>&nbsp;</td>");
    //            //                                                sb.Append("<td class='signborder'>&nbsp;</td>");
    //            //                                                sb.Append("<td style='width:5%;' class='signborder'></td>");
    //            //                                            }
    //            //                                        }
    //            //                                        #endregion

    //            //                                        break;

    //            //                                }//switch

    //            //                            }//for i
    //            //                            sb.Append("</tr>");
    //            //                        }//for z
    //            //                    }//dvsubjecf
    //            //                    else
    //            //                    {
    //            //                        sb.Append("<tr>");
    //            //                        sb.Append("<td style='text-align:left' class='startborder'>&nbsp;&nbsp;" + Convert.ToString(dtsubject.Rows[w][1]) + "</td>");
    //            //                        sb.Append("<td class='signborder'>-</td>");
    //            //                        sb.Append("<td class='signborder'>-</td>");
    //            //                        //sb.Append("<td class='signborder'>-</td>");
    //            //                        //sb.Append("<td class='signborder'>-</td>");
    //            //                        //  sb.Append("<td class='signborder'>-</td>"); sb.Append("<td class='signborder'>-</td>");
    //            //                        if (w == 0)
    //            //                            sb.Append("<td class='signborder'><b>REMARKABLE PROGRESS</b></td>");
    //            //                        else if (w == 3)
    //            //                            sb.Append("<td class='signborder'> <b>INTEREST/HOBBIES </b></td>");
    //            //                        else if (w == 8)
    //            //                        {
    //            //                            sb.Append("<td class='signborder'><b>IMPROVEMENT NEEDED</b></td>");
    //            //                            sb.Append("<td style='width:6%;' class='signborder'>&nbsp;</td>");
    //            //                            sb.Append("<td style='width:10%;' class='signborder'>&nbsp;</td>");
    //            //                            sb.Append("<td  style='width:8%;'class='signborder'>&nbsp;</td>");
    //            //                        }
    //            //                        else if (w == 7)
    //            //                        {
    //            //                            sb.Append("<td class='signborder'>&nbsp;</td>");
    //            //                            sb.Append("<td style='width:6%;' class='signborder'>&nbsp;</td>");
    //            //                            sb.Append("<td style='width:10%;' class='signborder'>&nbsp;</td>");
    //            //                            sb.Append("<td  style='width:8%;'class='signborder'>&nbsp;</td>");
    //            //                        }
    //            //                        else if (w == 9)
    //            //                        {


    //            //                            if (DTRemakrs.Rows.Count > 0)
    //            //                            {
    //            //                                sb.Append("<td class='leftborder'>" + Convert.ToString(DTRemakrs.Rows[0]["improvement"]) + "</td>");
    //            //                            }
    //            //                            else
    //            //                            {
    //            //                                sb.Append("<td class='leftborder' >&emsp;</td>");
    //            //                            }
    //            //                        }
    //            //                        else
    //            //                            sb.Append("<td class='signborder'>&nbsp;</td>");
    //            //                        string totalpresent = "";
    //            //                        string attendance = "";
    //            //                        if (semester == "1" || semester == "3")
    //            //                        {
    //            //                            if (w == 0)
    //            //                            {
    //            //                                sb.Append("<td style='width:5%; ' class='signborder'>JUN</td>");
    //            //                                string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails where acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
    //            //                                if (attendance_type != "10")
    //            //                                {
    //            //                                    totalpresent = string.Format(@"select count(distinct attendencedate) from tblstudentattendencedetails where attendencemonth='June' and day_status=1
    //            //and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}'", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]));
    //            //                                }
    //            //                                else
    //            //                                {
    //            //                                    totalpresent = string.Format(@"select present from tblstudentattendencedetails where  attendencemonth=6 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
    //            //                                }


    //            //                                attendance = operation.ExecuteScalar4Command(totalpresent);
    //            //                                if (attendance == "")
    //            //                                {
    //            //                                    attendance = "0";
    //            //                                }
    //            //                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
    //            //                                string sql1 = "";
    //            //                                if (attendance_type != "10")
    //            //                                {
    //            //                                    sql1 = string.Format(@"select count(present) from tblstudentattendencedetails where day_status=1 and attendencemonth='June' and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));
    //            //                                }
    //            //                                else
    //            //                                {
    //            //                                    sql1 = string.Format(@"select june from tblWorkingDayMaster where batch_code={0} and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
    //            //                                }
    //            //                                days = operation.ExecuteScalar4Command(sql1);
    //            //                                totaldays = totaldays + (Convert.ToInt32(days));
    //            //                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
    //            //                            }
    //            //                            else if (w == 1)
    //            //                            {
    //            //                                string sql1 = "";
    //            //                                sb.Append("<td class='signborder'>JUL</td>");
    //            //                                string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails where acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
    //            //                                if (attendance_type != "10")
    //            //                                {
    //            //                                    totalpresent = string.Format(@"select count(distinct attendencedate) from tblstudentattendencedetails where attendencemonth='July' and day_status=1
    //            //and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}'", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]));
    //            //                                }
    //            //                                else
    //            //                                {
    //            //                                    totalpresent = string.Format(@"select present from tblstudentattendencedetails where  attendencemonth=7 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
    //            //                                }


    //            //                                attendance = operation.ExecuteScalar4Command(totalpresent);
    //            //                                if (attendance == "")
    //            //                                {
    //            //                                    attendance = "0";
    //            //                                }
    //            //                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
    //            //                                if (attendance_type != "10")
    //            //                                {
    //            //                                    sql1 = string.Format(@"select count(present) from tblstudentattendencedetails where day_status=1 and attendencemonth='July' and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));
    //            //                                }
    //            //                                else
    //            //                                {
    //            //                                    sql1 = string.Format(@"select July from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
    //            //                                }
    //            //                                days = operation.ExecuteScalar4Command(sql1);
    //            //                                totaldays = totaldays + (Convert.ToInt32(days));
    //            //                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
    //            //                            }
    //            //                            else if (w == 2)
    //            //                            {
    //            //                                string sql1 = "";
    //            //                                sb.Append("<td class='signborder'>AUG</td>");
    //            //                                string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails where acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
    //            //                                if (attendance_type != "10")
    //            //                                {
    //            //                                    totalpresent = string.Format(@"select count(distinct attendencedate) from tblstudentattendencedetails where attendencemonth='August' and day_status=1
    //            //and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}'", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]));
    //            //                                }
    //            //                                else
    //            //                                {
    //            //                                    totalpresent = string.Format(@"select present from tblstudentattendencedetails where  attendencemonth=8 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
    //            //                                }


    //            //                                attendance = operation.ExecuteScalar4Command(totalpresent);
    //            //                                if (attendance == "")
    //            //                                {
    //            //                                    attendance = "0";
    //            //                                }
    //            //                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
    //            //                                if (attendance_type != "10")
    //            //                                {
    //            //                                    sql1 = string.Format(@"select count(present) from tblstudentattendencedetails where day_status=1 and attendencemonth='August' and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));
    //            //                                }
    //            //                                else
    //            //                                {
    //            //                                    sql1 = string.Format(@"select aug from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
    //            //                                }
    //            //                                days = operation.ExecuteScalar4Command(sql1);
    //            //                                totaldays = totaldays + (Convert.ToInt32(days));
    //            //                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
    //            //                            }
    //            //                            else if (w == 3)
    //            //                            {
    //            //                                string sql1 = "";
    //            //                                sb.Append("<td class='signborder'>SEP</td>");
    //            //                                string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails where acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
    //            //                                if (attendance_type != "10")
    //            //                                {
    //            //                                    totalpresent = string.Format(@"select count(distinct attendencedate) from tblstudentattendencedetails where attendencemonth='September' and day_status=1
    //            //and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}'", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]));
    //            //                                }
    //            //                                else
    //            //                                {
    //            //                                    totalpresent = string.Format(@"select present from tblstudentattendencedetails where  attendencemonth=9 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
    //            //                                }


    //            //                                attendance = operation.ExecuteScalar4Command(totalpresent);
    //            //                                if (attendance == "")
    //            //                                {
    //            //                                    attendance = "0";
    //            //                                }
    //            //                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
    //            //                                if (attendance_type != "10")
    //            //                                {
    //            //                                    sql1 = string.Format(@"select count(present) from tblstudentattendencedetails where day_status=1 and attendencemonth='September' and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));
    //            //                                }
    //            //                                else
    //            //                                {
    //            //                                    sql1 = string.Format(@"select sep from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
    //            //                                }
    //            //                                days = operation.ExecuteScalar4Command(sql1);
    //            //                                totaldays = totaldays + (Convert.ToInt32(days));
    //            //                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
    //            //                            }
    //            //                            else if (w == 4)
    //            //                            {
    //            //                                string sql1 = "";
    //            //                                sb.Append("<td class='signborder'>OCT</td>");
    //            //                                string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails where acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
    //            //                                if (attendance_type != "10")
    //            //                                {
    //            //                                    totalpresent = string.Format(@"select count(distinct attendencedate) from tblstudentattendencedetails where attendencemonth='October' and day_status=1
    //            //and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}'", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]));
    //            //                                }
    //            //                                else
    //            //                                {
    //            //                                    totalpresent = string.Format(@"select present from tblstudentattendencedetails where  attendencemonth=10 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
    //            //                                }


    //            //                                attendance = operation.ExecuteScalar4Command(totalpresent);
    //            //                                if (attendance == "")
    //            //                                {
    //            //                                    attendance = "0";
    //            //                                }
    //            //                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
    //            //                                if (attendance_type != "10")
    //            //                                {
    //            //                                    sql1 = string.Format(@"select count(present) from tblstudentattendencedetails where day_status=1 and attendencemonth='October' and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));
    //            //                                }
    //            //                                else
    //            //                                {
    //            //                                    sql1 = string.Format(@"select oct from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
    //            //                                }
    //            //                                days = operation.ExecuteScalar4Command(sql1);
    //            //                                totaldays = totaldays + (Convert.ToInt32(days));
    //            //                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
    //            //                            }
    //            //                            else if (w == 6)
    //            //                            {
    //            //                                string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails where acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
    //            //                                if (attendance_type != "10")
    //            //                                {
    //            //                                    totalpresent = string.Format(@"select count(present) Attendance from tblstudentattendencedetails where day_status=1 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));

    //            //                                }
    //            //                                else
    //            //                                {
    //            //                                    totalpresent = string.Format(@"select sum(convert(int,present))present from tblstudentattendencedetails where acadmic_year={0} and 
    //            //studentcode={1} and attendencemonth between 6 and 10 ", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);

    //            //                                }
    //            //                                attendance = operation.ExecuteScalar4Command(totalpresent);
    //            //                                if (attendance == "")
    //            //                                {
    //            //                                    attendance = "0";
    //            //                                }
    //            //                                //totalpresent = string.Format(@"select count(present) Attendance from tblstudentattendencedetails where day_status=1 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));
    //            //                                //attendance = operation.ExecuteScalar4Command(totalpresent);
    //            //                                sb.Append("<td class='signborder'><b>TOTAL</b></td>");
    //            //                                sb.Append("<td class='signborder'>" + Convert.ToString(attendance) + "</td>");
    //            //                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(totaldays) + "</td>");
    //            //                            }
    //            //                            else if (w == 7)
    //            //                            {
    //            //                                // sb.Append("<td colspan='3' class='lefttopborder' style='text-align:right; width:20%'>Height in feet and inches:</td>");
    //            //                                //sb.Append("<td colspan='3' class='lefttopborder' style='text-align:right; width:20%'>Height in feet and inches:  " + Convert.ToString(dtnew.Rows[0]["height"]).ToUpper() + "</td>");
    //            //                            }
    //            //                            else if (w == 8)
    //            //                            {
    //            //                                // sb.Append("<td colspan='3' class='lefttopborder' style='text-align:right;'>Weight in kg : </td>");
    //            //                                //sb.Append("<td colspan='3' class='lefttopborder' style='text-align:right;'>Weight in kg : " + Convert.ToString(dtnew.Rows[0]["weight"]).ToUpper() + "</td>");
    //            //                            }
    //            //                            else if (w == 9)
    //            //                            {
    //            //                                sb.Append("<td style='width:6%;' class='signborder'>&nbsp;</td>");
    //            //                                sb.Append("<td style='width:10%;' class='signborder'>&nbsp;</td>");
    //            //                                sb.Append("<td  style='width:8%;'class='signborder'>&nbsp;</td>");
    //            //                            }
    //            //                            else
    //            //                            {
    //            //                                sb.Append("<td class='signborder'>&nbsp;</td>");
    //            //                                sb.Append("<td class='signborder'>&nbsp;</td>");
    //            //                                sb.Append("<td style='width:5%;' class='signborder'>&nbsp;</td>");
    //            //                            }
    //            //                        }
    //            //                        else if (semester == "2" || semester == "4")
    //            //                        {

    //            //                            if (w == 0)
    //            //                            {
    //            //                                sb.Append("<td style='width:5%;' class='signborder'>NOV</td>");
    //            //                                string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails where acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
    //            //                                if (attendance_type != "10")
    //            //                                {
    //            //                                    totalpresent = string.Format(@"select count(distinct attendencedate) from tblstudentattendencedetails where attendencemonth='November' and day_status=1
    //            //and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}'", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]));
    //            //                                }
    //            //                                else
    //            //                                {
    //            //                                    totalpresent = string.Format(@"select present from tblstudentattendencedetails where  attendencemonth=11 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
    //            //                                }

    //            //                                attendance = operation.ExecuteScalar4Command(totalpresent);
    //            //                                if (attendance == "")
    //            //                                {
    //            //                                    attendance = "0";
    //            //                                }
    //            //                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
    //            //                                string sql1 = "";
    //            //                                if (attendance_type != "10")
    //            //                                {
    //            //                                    sql1 = string.Format(@"select count(present) from tblstudentattendencedetails where day_status=1 and attendencemonth='November' and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));
    //            //                                }
    //            //                                else
    //            //                                {
    //            //                                    sql1 = string.Format(@"select nov from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
    //            //                                }
    //            //                                days = operation.ExecuteScalar4Command(sql1);
    //            //                                totaldays = totaldays + (Convert.ToInt32(days));
    //            //                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
    //            //                            }
    //            //                            else if (w == 1)
    //            //                            {
    //            //                                sb.Append("<td style='width:5%;' class='signborder'>DEC</td>");
    //            //                                string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails where acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
    //            //                                if (attendance_type != "10")
    //            //                                {
    //            //                                    totalpresent = string.Format(@"select count(distinct attendencedate) from tblstudentattendencedetails where attendencemonth='December' and day_status=1
    //            //and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}'", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]));
    //            //                                }
    //            //                                else
    //            //                                {
    //            //                                    totalpresent = string.Format(@"select present from tblstudentattendencedetails where  attendencemonth=12 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
    //            //                                }


    //            //                                attendance = operation.ExecuteScalar4Command(totalpresent);
    //            //                                if (attendance == "")
    //            //                                {
    //            //                                    attendance = "0";
    //            //                                }
    //            //                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
    //            //                                string sql1 = "";
    //            //                                if (attendance_type != "10")
    //            //                                {
    //            //                                    sql1 = string.Format(@"select count(present) from tblstudentattendencedetails where day_status=1 and attendencemonth='December' and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));
    //            //                                }
    //            //                                else
    //            //                                {
    //            //                                    sql1 = string.Format(@"select dec from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
    //            //                                }
    //            //                                days = operation.ExecuteScalar4Command(sql1);
    //            //                                totaldays = totaldays + (Convert.ToInt32(days));
    //            //                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
    //            //                            }
    //            //                            else if (w == 2)
    //            //                            {
    //            //                                sb.Append("<td style='width:5%;' class='signborder'>JAN</td>");
    //            //                                string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails where acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
    //            //                                if (attendance_type != "10")
    //            //                                {
    //            //                                    totalpresent = string.Format(@"select count(distinct attendencedate) from tblstudentattendencedetails where attendencemonth='January' and day_status=1
    //            //and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}'", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]));
    //            //                                }
    //            //                                else
    //            //                                {
    //            //                                    totalpresent = string.Format(@"select present from tblstudentattendencedetails where  attendencemonth=1 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
    //            //                                }


    //            //                                attendance = operation.ExecuteScalar4Command(totalpresent);
    //            //                                if (attendance == "")
    //            //                                {
    //            //                                    attendance = "0";
    //            //                                }
    //            //                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
    //            //                                string sql1 = "";
    //            //                                if (attendance_type != "10")
    //            //                                {
    //            //                                    sql1 = string.Format(@"select count(present) from tblstudentattendencedetails where day_status=1 and attendencemonth='January' and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));
    //            //                                }
    //            //                                else
    //            //                                {
    //            //                                    sql1 = string.Format(@"select jan from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
    //            //                                }
    //            //                                days = operation.ExecuteScalar4Command(sql1);
    //            //                                totaldays = totaldays + (Convert.ToInt32(days));
    //            //                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
    //            //                            }
    //            //                            else if (w == 3)
    //            //                            {
    //            //                                sb.Append("<td style='width:5%;' class='signborder'>FEB</td>");
    //            //                                string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails where acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
    //            //                                if (attendance_type != "10")
    //            //                                {
    //            //                                    totalpresent = string.Format(@"select count(distinct attendencedate) from tblstudentattendencedetails where attendencemonth='February' and day_status=1
    //            //and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}'", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]));
    //            //                                }
    //            //                                else
    //            //                                {
    //            //                                    totalpresent = string.Format(@"select present from tblstudentattendencedetails where  attendencemonth=2 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
    //            //                                }

    //            //                                attendance = operation.ExecuteScalar4Command(totalpresent);
    //            //                                if (attendance == "")
    //            //                                {
    //            //                                    attendance = "0";
    //            //                                }
    //            //                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
    //            //                                string sql1 = "";
    //            //                                if (attendance_type != "10")
    //            //                                {
    //            //                                    sql1 = string.Format(@"select count(present) from tblstudentattendencedetails where day_status=1 and attendencemonth='February' and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));
    //            //                                }
    //            //                                else
    //            //                                {
    //            //                                    sql1 = string.Format(@"select feb from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
    //            //                                }
    //            //                                days = operation.ExecuteScalar4Command(sql1);
    //            //                                totaldays = totaldays + (Convert.ToInt32(days));
    //            //                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
    //            //                            }
    //            //                            else if (w == 4)
    //            //                            {
    //            //                                sb.Append("<td style='width:5%; ' class='signborder'>MAR</td>");
    //            //                                string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails where acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
    //            //                                if (attendance_type != "10")
    //            //                                {
    //            //                                    totalpresent = string.Format(@"select count(distinct attendencedate) from tblstudentattendencedetails where attendencemonth='March' and day_status=1
    //            //and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}'", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]));
    //            //                                }
    //            //                                else
    //            //                                {
    //            //                                    totalpresent = string.Format(@"select present from tblstudentattendencedetails where  attendencemonth=3 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
    //            //                                }

    //            //                                attendance = operation.ExecuteScalar4Command(totalpresent);
    //            //                                if (attendance == "")
    //            //                                {
    //            //                                    attendance = "0";
    //            //                                }
    //            //                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
    //            //                                string sql1 = "";
    //            //                                if (attendance_type != "10")
    //            //                                {
    //            //                                    sql1 = string.Format(@"select count(present) from tblstudentattendencedetails where day_status=1 and attendencemonth='March' and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));
    //            //                                }
    //            //                                else
    //            //                                {
    //            //                                    sql1 = string.Format(@"select march from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
    //            //                                }
    //            //                                days = operation.ExecuteScalar4Command(sql1);
    //            //                                totaldays = totaldays + (Convert.ToInt32(days));
    //            //                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
    //            //                            }
    //            //                            else if (w == 5)
    //            //                            {
    //            //                                sb.Append("<td style='width:5%;' class='signborder'>APR</td>");
    //            //                                string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails where acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
    //            //                                if (attendance_type != "10")
    //            //                                {
    //            //                                    totalpresent = string.Format(@"select count(distinct attendencedate) from tblstudentattendencedetails where attendencemonth='April' and day_status=1
    //            //and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}'", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]));
    //            //                                }
    //            //                                else
    //            //                                {
    //            //                                    totalpresent = string.Format(@"select present from tblstudentattendencedetails where  attendencemonth=4 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
    //            //                                }

    //            //                                attendance = operation.ExecuteScalar4Command(totalpresent);
    //            //                                if (attendance == "")
    //            //                                {
    //            //                                    attendance = "0";
    //            //                                }
    //            //                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
    //            //                                string sql1 = "";
    //            //                                if (attendance_type != "10")
    //            //                                {
    //            //                                    sql1 = string.Format(@"select count(present) from tblstudentattendencedetails where day_status=1 and attendencemonth='April' and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));
    //            //                                }
    //            //                                else
    //            //                                {
    //            //                                    sql1 = string.Format(@"select april from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
    //            //                                }
    //            //                                days = operation.ExecuteScalar4Command(sql1);
    //            //                                totaldays = totaldays + (Convert.ToInt32(days));
    //            //                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
    //            //                            }
    //            //                            else if (w == 6)
    //            //                            {
    //            //                                string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails where acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
    //            //                                if (attendance_type != "10")
    //            //                                {
    //            //                                    totalpresent = string.Format(@"select count(present) Attendance from tblstudentattendencedetails where day_status=1 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));

    //            //                                }
    //            //                                else
    //            //                                {
    //            //                                    totalpresent = string.Format(@"select sum(convert(int,present))present from tblstudentattendencedetails where acadmic_year={0} and 
    //            //studentcode={1}  and attendencemonth in(11,12,1,2,3,4) ", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);

    //            //                                }

    //            //                                attendance = operation.ExecuteScalar4Command(totalpresent);
    //            //                                sb.Append("<td class='signborder'><b>TOTAL</b></td>");
    //            //                                sb.Append("<td class='signborder'>" + Convert.ToString(attendance) + "</td>");
    //            //                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(totaldays) + "</td>");
    //            //                            }
    //            //                            else if (w == 7)
    //            //                            {
    //            //                                //sb.Append("<td colspan='3' class='lefttopborder' style='text-align:right; width:20%'>Height in feet and inches:  " + Convert.ToString(dtnew.Rows[0]["height"]).ToUpper() + "</td>");
    //            //                                // sb.Append("<td colspan='3' class='lefttopborder' style='text-align:right; width:20%'>Height in feet and inches:  </td>");
    //            //                            }
    //            //                            else if (w == 8)
    //            //                            {
    //            //                                // sb.Append("<td colspan='3' class='lefttopborder' style='text-align:right;'>Weight in kg : </td>");
    //            //                                // sb.Append("<td colspan='3' class='lefttopborder' style='text-align:right;'>Weight in kg : " + Convert.ToString(dtnew.Rows[0]["weight"]).ToUpper() + "</td>");
    //            //                            }
    //            //                            else if (w == 9)
    //            //                            {
    //            //                                sb.Append("<td class='signborder' colspan='3'>&nbsp;</td>");
    //            //                            }
    //            //                            else
    //            //                            {
    //            //                                sb.Append("<td class='signborder'>&nbsp;</td>");
    //            //                                sb.Append("<td class='signborder'>&nbsp;</td>");
    //            //                                sb.Append("<td style='width:5%;' class='signborder'>&nbsp;</td>");
    //            //                            }
    //            //                        }
    //            //                        sb.Append("</tr>");
    //            //                    }
    //            //                }

    //            #endregion old_html

    //            using (StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + FileName + ".html", false))
    //            {
    //                sw.WriteLine(sb);
    //                sw.Close();
    //                sb = null;
    //            }
    //        }
    //        catch (Exception m)
    //        {
    //            string s = student_code_for_catch + "/" + row_for_catch;
    //        }
    //        return FileName + ".html";
    //    }


    //from avnish
    public  string CreateHTMLFile_I_X(string std, string studentcode,int sem ,int unit)
    {
        string strresult = "", str = "";
        OperationClass operation = new OperationClass();
        bool is_procedure = true;
        DataSet DS = new DataSet();
        Hashtable ht = new Hashtable();
        ht.Add("@std", std);
        ht.Add("@STUDENT_CODE", studentcode);
        ht.Add("@acadmic_year", Convert.ToInt32(HttpContext.Current.Session["Year"]));

        ht.Add("@unit", unit);
        ht.Add("@sem", sem);
        DataTable dt_marks = operation.FetchDatatable("sp_Green_Shet_ld", ht, is_procedure);
        if (dt_marks.Rows.Count > 0)
        {
            int ColumnNo = dt_marks.Columns.Count;
            int RowNo = dt_marks.Rows.Count;

            for (int l = 0; l < dt_marks.Rows.Count; l++)
            {
                DataRow paid = dt_marks.NewRow();
                paid = dt_marks.Rows[l];

                for (int k = 0; k < dt_marks.Columns.Count; k++)
                {
                    if (paid[k].ToString() == null || paid[k].ToString() == "")
                    {
                        paid[k] = Convert.ToString("0");
                    }
                }

            }

            
            string[] paramName = { "@Applicant_type", "@acadmic_year" };
            object[] paramVal = { studentcode, HttpContext.Current.Session["Year"] };
            DataTable dt_remark_data = operation.GetTable("sp_RemarksDetails", paramName, paramVal);

          

            List<int> TotalIndex =new List<int>();
            List<string> Total_marks = new List<string>();

            for (int columnIndex = 4; columnIndex < ColumnNo; columnIndex++)
            {
                string ColumName = Convert.ToString(HttpUtility.HtmlEncode(dt_marks.Columns[columnIndex].ColumnName.ToUpper()));
                if (ColumName == "TOTAL(A)" || ColumName == "TOTAL(B)" || ColumName == "TOTAL(A+B)" || ColumName == "GRADE")
                {
                    TotalIndex.Add(columnIndex);
                }

                    str +=string.Format(@"<td class='lefttopborder'  style='text-align: center;font-size: 10pt;background:lightgrey;'><b>");
               
                    str += ColumName;
               
                str += "</b></td>";
            }

           
            strresult += "<table cellSpacing='0'cellPadding='2' style='font-size:16.0pt; font-family:Calibri; width:100%;'>";
            strresult += " <Td colspan='" + (TotalIndex[2]+(std.ToUpper()=="X" || std.ToUpper() == "IX" ? 1:2)) + "'class='leftborder topborder ' style='text-align: center;font-size: 1pt;border-bottom: solid 1px;    border-left: solid 0px;' >&nbsp;&nbsp;&nbsp;</td>";
           
            
            strresult += " <tr>";
            strresult += " <td rowspan='2' style='width:6%;background:lightgrey; font-size: 10pt; border-left: solid 0px;' class='leftborder'>  &nbsp; <b>"+(sem==1? "FIRST SEMESTER": "SECOND SEMESTER") +" </b>       </td>";
            strresult += "<td colspan='"+(TotalIndex[0]-3)+"'   style='width:37%;background:lightgrey;font-size: 10pt;' class='leftborder'>    <b> FORMATIVE EVALUTION (A) </b>     </td>";
            strresult += "<td colspan='"+ (TotalIndex[2]-TotalIndex[0] + (std.ToUpper() == "X" || std.ToUpper() == "IX" ? 0 : 1)) + "' style='width:30%;background:lightgrey;font-size: 10pt;' class='leftborder'>    <b> SUMMATIVE EVALUTION (B)</b>     </td>";
            strresult += "<td colspan='"+ (std.ToUpper() == "X" || std.ToUpper() == "IX" ? 0 : 3) + "' style='width:"+ (std.ToUpper() == "X" || std.ToUpper() == "IX" ? 10 : 27) + "%;background:lightgrey;font-size: 10pt;' class='leftborder'>    <b> DESCRIPTION REMARKS </b>     </td>";

            strresult += "</tr>";

            strresult += "<tr>"+ str + "";
            if(std.ToUpper() == "X" || std.ToUpper() == "IX")
            {
                strresult += "<td class='lefttopborder' style='font-size: 10pt;background:lightgrey;text-transform: uppercase;'><b>Special Progress</b></td>";
            }
            else
            {
                strresult += "<td class='lefttopborder' style='font-size: 10pt;background:lightgrey;text-transform: uppercase;'><b>Special Progress</b></td>";
                strresult += "<td class='lefttopborder'  style='font-size: 10pt;background:lightgrey;text-transform: uppercase;'><b>Interest/hobbies</b></td>";
                strresult += "<td class='lefttopborder' style='font-size: 10pt;background:lightgrey;text-transform: uppercase;'><b>Improvemnt Needed</b></td>";
            }
            
            strresult += "</tr>";

            int rowno = 0, PriviusGroup = 0;
            foreach (DataRow row in dt_marks.Rows)
            {
                strresult += "<TR>";

                if (Convert.ToInt32(row[1]) > 0)
                {
                    if(PriviusGroup!= Convert.ToInt32(row[1]))
                    {
                        string[] paramName1 = { "@sem", "@unit", "@Acadmicyear", "@StudentCode", "@group_id", "@Class_name" };
                        object[] paramVal1 = { sem, unit, HttpContext.Current.Session["Year"], studentcode, row[1], std };
                        DataTable TotalMarks = operation.GetTable("Sp_totalMarks_ld", paramName1, paramVal1);
                        if (Convert.ToInt32(row[2]) == 1 && Convert.ToInt32(row[1]) > 0)
                        {
                         
                            if (TotalMarks.Rows.Count > 0)
                            {
                                Total_marks.Clear();
                                Total_marks.Add(Convert.ToString(TotalMarks.Rows[1][3]));
                                Total_marks.Add(Convert.ToString(TotalMarks.Rows[0][3]));
                                string grade = Getgradeandpoints(Convert.ToDecimal(Convert.ToInt32(TotalMarks.Rows[0][2]) + Convert.ToInt32(TotalMarks.Rows[1][2])), Convert.ToDecimal(Convert.ToInt32(TotalMarks.Rows[0][1]) + Convert.ToInt32(TotalMarks.Rows[1][1])), 0);
                                Total_marks.Add(grade);
                                Total_marks.Add(grade);
                                
                            }

                        }
                        if (Convert.ToInt32(row[2]) == 0 && Convert.ToInt32(row[1]) > 0)
                        {

                            if (TotalMarks.Rows.Count > 0)
                            {
                                Total_marks.Clear();
                                Total_marks.Add(Convert.ToString(TotalMarks.Rows[1][2]));
                                Total_marks.Add(Convert.ToString(TotalMarks.Rows[0][2]));
                                Total_marks.Add(Convert.ToString(Convert.ToInt32(TotalMarks.Rows[0][2]) + Convert.ToInt32(TotalMarks.Rows[1][2])));
                                string grade = Getgradeandpoints(Convert.ToDecimal(Convert.ToInt32(TotalMarks.Rows[0][2]) + Convert.ToInt32(TotalMarks.Rows[1][2])), Convert.ToDecimal(Convert.ToInt32(TotalMarks.Rows[0][1]) + Convert.ToInt32(TotalMarks.Rows[1][1])), 0);
                                Total_marks.Add(grade);
                               
                            }

                        }
                    }
                }
                int zz = 0, Valueindex = 0;
                for (int i = 3; i < dt_marks.Columns.Count; i++)
                {
                    for (int l = 0; l < TotalIndex.Count; l++)
                    {
                        if(i== TotalIndex[l])
                        {
                            zz = TotalIndex[l];
                            Valueindex = l;
                            break;
                        }

                    }
                   
                   
                    if (i == 3)
                    {
                        strresult += "<td   style='width:6%; font-size: 10pt;text-align: left; border-left: solid 0px;' class='lefttopborder'>" + row[i].ToString().ToUpper() + "</td>";
                    }
                    else if (i == zz)
                    {
                        if (0== Convert.ToInt32(row[1]))
                        {
                            strresult += "<td   style='width:6%; font-size: 10pt;text-align: center;' class='lefttopborder'>" + (row[i].ToString().Contains("*") ? row[i].ToString().Replace("*", "") + "<span style='color:red; '>*</span>" : row[i]) + "</td>";
                        }   
                        else
                        {
                            if (PriviusGroup != Convert.ToInt32(row[1]))
                            {
                                string group_count = string.Format(@" select   count ( distinct subjectCode)  from 
                                tblcoursemasterLD where acadmic_year={0} and class_name='{1}'
                             and group_id={2} ", Convert.ToInt32(HttpContext.Current.Session["Year"]), std, Convert.ToInt32(row[1]));
                                group_count = operation.ExecuteScalar4Command(group_count);
                                strresult += "<td  rowspan='" + group_count + "' style='width:6%; font-size: 10pt;text-align: center;' class='lefttopborder'>" + Total_marks[Valueindex] + "</td>";
                            }
                        }
                          
                    }
                    else
                    {
                        strresult += "<td   style='width:6%; font-size: 10pt;text-align: center;' class='lefttopborder'>" + (row[i].ToString().Contains("*") ? row[i].ToString().Replace("*", "") + "<span style='color:red; '>*</span>" : row[i]) + "</td>";
                    }
                       

                   
                   

                }
               

                if (rowno == 0)
                {
                    if (std.ToUpper() == "X" || std.ToUpper() == "IX")
                    {
                        strresult += "<td rowspan='" + dt_marks.Rows.Count + "'  class='lefttopborder'   style='font-size: 10pt;'>" + Convert.ToString(dt_remark_data.Rows[0]["SpecialProgress"]).ToUpper() + "</td>";
                    }
                    else
                    {
                        strresult += "<td rowspan='" + dt_marks.Rows.Count + "'  class='lefttopborder'   style='font-size: 10pt;'>" + Convert.ToString(dt_remark_data.Rows[0]["SpecialProgress"]).ToUpper() + "</td>";
                        strresult += "<td rowspan='" + dt_marks.Rows.Count + "'  class='lefttopborder'   style='font-size: 10pt;'>" + Convert.ToString(dt_remark_data.Rows[0]["InterestHobbies"]).ToUpper() + "</td>";
                        strresult += "<td rowspan='" + dt_marks.Rows.Count + "'  class='lefttopborder'   style='font-size: 10pt;'>" + Convert.ToString(dt_remark_data.Rows[0]["Improvement"]).ToUpper() + "</td>";
                    }
                   
                }

                strresult += "</TR>";
                PriviusGroup = Convert.ToInt32(row[1]);
                rowno++;

            }
            strresult += "</table>";
     
        }


        return strresult;

    }

    public static string CreateHTMLFile_I_VIII(DataTable dt, string std, string startdate, string FileName, string semester, string reopen, string curdate)
    {
        Int32 i = 0;
        int countResult = 0;
        string batchid = "";
        string student_code_for_catch = "";

        string row_for_catch = "";
        Document_Green_Sheet html = new Document_Green_Sheet();
        OperationClass operation = new OperationClass();
        try
        {
            string dataLogo = "";
            string path = HttpContext.Current.Server.MapPath("../Images/Picture3.png");

            if (!Directory.Exists(HttpContext.Current.Server.MapPath("../reportfiles/")))
                Directory.CreateDirectory(HttpContext.Current.Server.MapPath("../reportfiles/"));
            FileInfo ff = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/" + FileName + ".html"));
            if (ff.Exists)
                ff.Delete();
            string nextstd = "";
            nextstd = string.Format(@"select distinct roman_keyword from  tblclassmaster
            where acadmic_year={0}   and class_name=ltrim(rtrim('{2}'))", Convert.ToInt32(HttpContext.Current.Session["Year"]), batchid, std);

            string clas_roman = operation.ExecuteScalar4Command(nextstd);
            string schoolName = string.Format(@"select companyname from tblcompanymaster where isselected=1");
            string name = operation.ExecuteScalar4Command(schoolName);
            string schoolAddress = string.Format(@"select address from tblcompanymaster where isselected=1");
            string address = operation.ExecuteScalar4Command(schoolAddress);
            StringBuilder sb = new StringBuilder();
          
            
            foreach (DataRow ro in dt.Rows)
            {
                countResult++;
                string studentcode = "";
                studentcode = Convert.ToString(ro["Applicant_type"]);
                student_code_for_catch = studentcode;
                string select = string.Format(@"select b.Gr_Number,a.SurName+' '+ a.name +' '+ a.Father_Name as name,   
CONVERT(VARCHAR(10),Birth_date,103)Birth_date, 
b.Class_name,b.Division,b.Batch_Code,c.acadmicyear ,b.Roll_Number,a.Uid,b.Applicant_type code
from tblstudentmaster a,tbladmissionfeemaster b ,tblcompanymaster c 
where a.Student_Code=b.Applicant_type
and c.CompanyCode=b.Acadmic_Year
and b.Acadmic_Year={0} 
and b.Applicant_type!='new'
and b.Applicant_type='{1}'", Convert.ToInt32(HttpContext.Current.Session["Year"]), studentcode);

                DataTable dt_student_data = operation.GetTable4Command(select);
                string st = html.CreateHTMLFile_I_X(std, studentcode,1,3);
                string st1 = html.CreateHTMLFile_I_X(std, studentcode,2,4);

                select = string.Format(@"SELECT * FROM   TBLLOGO_HEADER", Convert.ToInt32(HttpContext.Current.Session["Year"]), studentcode);
                DataTable dt_is_logo_header = operation.GetTable4Command(select);
        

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
                sb.Append(" .border1  {  text-align: center; }");
                sb.Append(" .leftborder  { border-left:solid 1px; text-align: center; }");
                sb.Append(" .lefttopborder  { border-left:solid 1px; border-top:solid 1px; text-align: center; }");
                sb.Append(" .leftbottomborder  { border-left:solid 1px; border-bottom:solid 1px;  text-align: center; }");
                sb.Append(" .leftbottomtopborder  { border-left:solid 1px; border-bottom:solid 1px; border-top:solid 1px;  text-align: center; }");
                sb.Append(" .bottomtopborder  {  border-bottom:solid 1px; border-top:solid 1px;  text-align: center; }");
                sb.Append(" .leftbottomrightborder  { border-left:solid 1px;border-top:solid 1px;  text-align: center; }");
                sb.Append(" .zerorightborder  { border:solid 1px; }");
                sb.Append("div { border-top:solid 1px; border-bottom:solid 1px;  }");
                sb.Append(".container {position: relative;}");
                sb.Append(".container::before {content: '';position: absolute;top: 50%;left: 50%;transform: translate(-50%, -50%);width: 300px;height: 300px;  background-image: url(\"" + MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/Picture3.png")) + "\");no-repeat center center;background-size: contain;opacity: 0.2; pointer-events: none;}");

                sb.Append("</style>");
                sb.Append("</head>");

                sb.Append("<br>");
               // sb.Append("<div " + (Convert.ToBoolean(dt_is_logo_header.Rows[0]["WATERMARK"]) == true ? "class='container'" : "") + ">");
                sb.Append("<div " + (Convert.ToBoolean(dt_is_logo_header.Rows[0]["WATERMARK"]) == true ? "class='container'" : "") + " style='font-size:8.0pt; font-family:Calibri; border-left: solid;border-right: solid;border-top: solid;border-bottom:solid 2px;'>");


               
                sb.Append("<table cellSpacing='0' cellPadding='0' style='font-size:30.0pt; font-family:Lucida Fax; width:100%; height: 150px;' >");


                sb.Append("<tr>");
                if (Convert.ToBoolean(dt_is_logo_header.Rows[0]["ISLOGO"]) == true)
                {
                    sb.Append("<td rowspan='6' style='text-align:center; width:15%; vertical-align:middle;'>");
                    sb.Append("<img style='width: 128px; height: 128px;' src=\"" + MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/Picture3.png")) + "\"/></td>");

                    sb.Append("<td style='font-family:Times New Roman; font-size:14pt; text-align:center;color:#17365D'><b>  &nbsp;&nbsp;</b></td>");
                }
                else
                {
                    sb.Append("<td rowspan='6' style='text-align:left; width:15%;' >");
                    sb.Append("</td>");
                    sb.Append("<td style='font-family:Times New Roman; font-size:14pt; text-align:center;color:#17365D'><b>  &nbsp;&nbsp;&nbsp;</b></td>");
                }
                string barcode = string.Format(@" https://barcode.tec-it.com/barcode.ashx?data=Name%3A{1}%0AStudent+Code%3A{0}%0AGR+Number%3A+{2}&code=QRCode&translate-esc=true&imagetype=Png&dmsize=Default&eclevel=L", studentcode, dt_student_data.Rows[0]["name"], dt_student_data.Rows[0]["GR_Number"]);
                if (Convert.ToBoolean(dt_is_logo_header.Rows[0]["ISBARCODE"]) == true)
                {
                    sb.Append("<td rowspan='6' style='text-align:center; width:15%; vertical-align:middle;'>");
                    sb.Append("<img style='width: 129px; height: 111px;' src=\"" + barcode + "\"/></td>");

                }
                else
                {
                    sb.Append("<td rowspan='6' style='text-align:left; width:15%;'></td>");
                }

                sb.Append("</tr>");

                if (Convert.ToBoolean(dt_is_logo_header.Rows[0]["ISHEADER"]) == true)
                {
                    sb.Append("<tr><td style='font-family:book antiqua; font-size:25pt;text-align:center;color:#89190e'><b>" + name + "</b></td>");
                    sb.Append("<tr><td style='font-family:Times New Roman; font-size:13pt;text-align:center; '><b>SECTION-" + Convert.ToString(dt_student_data.Rows[0]["Batch_Code"]).ToUpper() + "</b></td>");





                }
                else
                {
                    sb.Append("<tr><td style='font-family:Cooper Black; font-size:34pt;text-align:center;'><b></b></td></tr>");

                }

                if (Convert.ToBoolean(dt_is_logo_header.Rows[0]["ISADRESS"]) == true)
                {
                    sb.Append("<tr> <td style='font-family:Times New Roman;font-size:13pt;text-align:center; color:#17365D;'><b>" + address + "</b></td></tr>");
                }
                else
                {
                    sb.Append("<tr> <td style='font-family:Times New Roman;font-size:13pt;text-align:center; color:#17365D;'><b></b></td></tr>");
                }





                sb.Append("<tr><td style='font-family:Times New Roman; font-size:13pt; text-align:center;color:#17365D'><u>Consolidated Report</u></td></tr>");
                sb.Append("<tr><td style='font-family:Times New Roman;font-size:12pt; text-align:center;'><b>Academic Year:-" + Convert.ToString(dt_student_data.Rows[0]["acadmicyear"]).ToUpper() + "</b></td></tr>");
               

                sb.Append("</table>");

                sb.Append("<table cellSpacing='0' cellPadding='2' style='font-size:12.0pt; font-family:Calibri; width:100%; height: 26px;'>");
                
                sb.Append("<tr>");
                sb.Append("<td style=' width:12%;background:lightgrey;' class='topborder'>SECTION:" + Convert.ToString(dt_student_data.Rows[0]["Batch_Code"]).ToUpper() + "</td>");
                sb.Append("<td style=' width:10%;background:lightgrey;' class='topborder'>STANDARD:" + Convert.ToString(dt_student_data.Rows[0]["Class_name"]).ToUpper() + "</td>");
                sb.Append("<td style=' width:7%;background:lightgrey;'  class='topborder'>DIV:" + Convert.ToString(dt_student_data.Rows[0]["Division"]).ToUpper() + "</td>");
                sb.Append("<td style=' width:8%;background:lightgrey;' class='topborder' >ROLL NO:" + Convert.ToString(dt_student_data.Rows[0]["Roll_Number"]).ToUpper() + "</td>");
                sb.Append("<td style=' width:10%;background:lightgrey;' class='topborder' >G.R. NO:" + Convert.ToString(dt_student_data.Rows[0]["Gr_Number"]).ToUpper() + "</td>");
                sb.Append("<td style=' width:25%;background:lightgrey;' class='topborder'>STUDENT'S NAME:" + Convert.ToString(dt_student_data.Rows[0]["name"]).ToUpper() + "</td>");
                sb.Append("<td style=' width:13%;background:lightgrey;' class='topborder'>DOB:" + Convert.ToString(dt_student_data.Rows[0]["Birth_date"]) + "</b></td>");
                sb.Append("</tr>");
                sb.Append("</table>");
                sb.Append(st);
                sb.Append(st1);

                sb.Append("<table cellSpacing='0' cellPadding='0' style='font-size:30.0pt; font-family:Lucida Fax; width:100%; height: 50px;' >");
                sb.Append(" <Td colspan='7'class='leftborder topborder ' style='text-align:    border-left: solid 0px; center;font-size: 2pt;border-bottom: solid 1px; border-left: solid 0px;' >&nbsp;&nbsp;&nbsp;</td>");
                sb.Append(" <tr>");
            sb.Append(" <td rowspan='2'  style='font-size: 10pt;background:lightgrey;border-left: solid 0px;' class='leftborder'>  &nbsp; <b> GRAND TOTAL </b></td>");
            sb.Append(" <td    style='font-size: 10pt;background:lightgrey;' class='leftborder'>  &nbsp; <b> FIRST SEMESTER(A) </b></td>");
            sb.Append(" <td    style='font-size: 10pt;background:lightgrey;' class='leftborder'>  &nbsp; <b> SECOND SEMESTER(B)  </b></td>");
            sb.Append(" <td    style='font-size: 10pt;background:lightgrey;' class='leftborder'>  &nbsp; <b> TOTAL(A+B)    </b></td>");
            sb.Append(" <td    style='font-size: 10pt;background:lightgrey;' class='leftborder'>  &nbsp; <b> PERCENTAGE  </b></td>");
            sb.Append(" <td    style='font-size: 10pt;background:lightgrey;' class='leftborder'>  &nbsp; <b> GRADE </b> </td>");
            sb.Append(" <td    style='font-size: 10pt;background:lightgrey;' class='leftborder'>  &nbsp; <b> ATTENDENCE </b> </td>");
            sb.Append(" </tr>");
            sb.Append(" <tr>");

                string[] paramName1 = {  "@Acadmicyear", "@StudentCode", "@Class_name" };
                object[] paramVal1 = {  HttpContext.Current.Session["Year"], studentcode, std };
                DataTable TotalMarks = operation.GetTable("Sp_totalMarksdetails_ld", paramName1, paramVal1);

                sb.Append(" <td  style='font-size: 10pt;' class='lefttopborder'>"+ (Convert.ToInt32(TotalMarks.Rows[0]["Marks"])+ Convert.ToInt32(TotalMarks.Rows[2]["Marks"])) + "</td>");
            sb.Append(" <td  style='font-size: 10pt;' class='lefttopborder'> "+ (Convert.ToInt32(TotalMarks.Rows[1]["Marks"]) + Convert.ToInt32(TotalMarks.Rows[3]["Marks"])) + " </td>");
            sb.Append(" <td  style='font-size: 10pt;' class='lefttopborder'> "+(Convert.ToInt32(TotalMarks.Rows[0]["Marks"]) + Convert.ToInt32(TotalMarks.Rows[2]["Marks"])+ Convert.ToInt32(TotalMarks.Rows[1]["Marks"]) + Convert.ToInt32(TotalMarks.Rows[3]["Marks"])) +" </td>");
            decimal percent_sem = 0;
            percent_sem = Convert.ToDecimal(Convert.ToInt32(TotalMarks.Rows[0]["Marks"]) + Convert.ToInt32(TotalMarks.Rows[2]["Marks"]) + Convert.ToInt32(TotalMarks.Rows[1]["Marks"]) + Convert.ToInt32(TotalMarks.Rows[3]["Marks"])) * 100 / Convert.ToDecimal(Convert.ToInt32(TotalMarks.Rows[0]["MaxMarks"]) + Convert.ToInt32(TotalMarks.Rows[2]["MaxMarks"]) + Convert.ToInt32(TotalMarks.Rows[1]["MaxMarks"]) + Convert.ToInt32(TotalMarks.Rows[3]["MaxMarks"]));
            percent_sem = Math.Round(percent_sem, 2, MidpointRounding.AwayFromZero);
            sb.Append(" <td  style='font-size: 10pt;' class='lefttopborder'> "+ percent_sem + " %</td>");
               string  grade = Getgradeandpoints(Convert.ToDecimal(Convert.ToInt32(TotalMarks.Rows[0]["Marks"]) + Convert.ToInt32(TotalMarks.Rows[2]["Marks"]) + Convert.ToInt32(TotalMarks.Rows[1]["Marks"]) + Convert.ToInt32(TotalMarks.Rows[3]["Marks"])), Convert.ToDecimal(Convert.ToInt32(TotalMarks.Rows[0]["MaxMarks"]) + Convert.ToInt32(TotalMarks.Rows[2]["MaxMarks"]) + Convert.ToInt32(TotalMarks.Rows[1]["MaxMarks"]) + Convert.ToInt32(TotalMarks.Rows[3]["MaxMarks"])), 0);
                sb.Append(" <td  style='font-size: 10pt;' class='lefttopborder'> "+ grade + "</td>");
            string sql = string.Format(@"select a.MonthID,a.Month,b.AttendenceMonth,isnull(b.Present,0)Present,isnull(c.workingdaycount,0)workingdaycount from GetMonth a left join tblstudentattendencedetailsmonthly b on  a.month_no=b.AttendenceMonth 
                 left join tbl_working_day_examination c on b.Acadmic_Year=c.acadmic_year and a.MonthID=c.month_id and  b.CLASS_NAME=c.class_id
                  where b.Acadmic_Year={0} and  b.StudentCode={1} AND  b.CLASS_NAME='{2}' 
                  and a.MonthID   between 1 and (SELECT month_count FROM  tbl_exam_selection_month WHERE acadmic_year={0} and sem=2)order by a.MonthID", Convert.ToInt32(HttpContext.Current.Session["Year"]), studentcode, std);
               DataTable dt_daily_attandence = operation.GetTable4Command(sql);
                string Present_month = ""; string Present_student = "", Working_Days="";
                int total_Present = 0, total_working = 0;
                foreach (DataRow row1 in dt_daily_attandence.Rows)
                {
                    total_Present += Convert.ToInt32(row1["Present"]);
                    total_working += Convert.ToInt32(row1["workingdaycount"]);
                    Present_month += string.Format("<Td class='leftborder  ' style='text-align:center;background:lightgrey;font-size: 10pt;' ><b>" + row1["Month"] + "</b></td>");
                    Present_student += string.Format("<Td class='leftborder topborder ' style='text-align: center;font-size: 10pt;' ><b>" + row1["Present"] + "</b></td>");
                    Working_Days+= string.Format("<Td class='leftborder topborder ' style='text-align: center;font-size: 10pt;' ><b>" + row1["workingdaycount"] + "</b></td>");


                }
                sb.Append(" <td  style='font-size: 10pt;' class='lefttopborder'>" + total_Present + "/"+total_working+"</td>");
                sb.Append(" </tr>");
                sb.Append(" <Td colspan='7'class='leftborder topborder ' style='text-align:center;font-size: 2pt;border-bottom: solid 1px; border-left: solid 0px;' >&nbsp;&nbsp;&nbsp;</td>");
                sb.Append("</table>");
  
                sb.Append("<table cellSpacing='0' cellPadding='0' style='font-size:30.0pt; font-family:Lucida Fax; width:100%; height: 50px;' >");
                sb.Append("<tr><Td class='leftborder  ' style='text-align:center;background:lightgrey;font-size: 10pt;    border-left: solid 0px;' ><b>Month</b></td>" + Present_month + "</tr>");
                sb.Append("<tr><Td class='leftbottomrightborder  ' style='text-align:center;background:lightgrey;font-size: 10pt;    border-left: solid 0px;' ><b>Working Days</b></td>" + Working_Days + "</tr>");
                sb.Append("<tr><Td class='leftbottomrightborder  ' style='text-align:center;background:lightgrey;font-size: 10pt;    border-left: solid 0px;' ><b>Present Days</b></td>" + Present_student + "</tr>");
                sb.Append("</table>");
                
                sb.Append("</div>");
                sb.Append("<p style='page-break-after:always'></p>");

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
            string s = student_code_for_catch + "/" + row_for_catch;
        }
        HttpContext.Current.Session["No"] = countResult;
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
                percent = decimal.Round(percent, 0, MidpointRounding.AwayFromZero);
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
                                Grade = "E";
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

    public static string Getgradeandpoints1(decimal total, decimal outofmarks, decimal percent)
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
                percent = decimal.Round(percent, 0, MidpointRounding.AwayFromZero);
                foreach (DataRow rgrade in dtgrade.Rows)
                {
                    bool isgrade = false;
                    string[] splititem = Convert.ToString(rgrade["marks1"]).Split('-');
                    if (splititem.Length > 1)
                    {
                        foreach (string ss in splititem)
                            if (Convert.ToDecimal(ss) <= percent)
                            {
                                Grade = Convert.ToString(rgrade["Grades1"]);
                                isgrade = true;
                                break;
                            }
                            else
                                Grade = "E";
                    }
                    else
                    {
                        if (Convert.ToDecimal(rgrade["marks1"]) <= percent)
                        {
                            Grade = Convert.ToString(rgrade["Grades1"]);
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



    public static string Getgradeandpoints_new(string std, decimal percent_sub)
    {
        OperationClass operation = new OperationClass();
        string Grade = "";
        try
        {
            DataTable dtgrade = operation.GetTable4Command("select * from tblGrade_range where std='" + std + "' and acadmic_year='" + Convert.ToInt32(HttpContext.Current.Session["Year"]) + "'");


            percent_sub = decimal.Round(percent_sub, 0, MidpointRounding.AwayFromZero);
            foreach (DataRow rgrade in dtgrade.Rows)
            {
                bool isgrade = false;
                string[] splititem = Convert.ToString(rgrade["marks"]).Split('-');
                if (splititem.Length > 1)
                {
                    foreach (string ss in splititem)
                        if (Convert.ToDecimal(ss) <= percent_sub)
                        {
                            Grade = Convert.ToString(rgrade["Grades"]);
                            isgrade = true;
                            break;
                        }
                        else
                            Grade = "E";
                }
                else
                {
                    if (Convert.ToDecimal(rgrade["marks"]) <= percent_sub)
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
            presentdays = Convert.ToString(days) == "-" ? "0" : Convert.ToString(days) == "" ? "0" : Convert.ToString(days) == "null" ? "0" : Convert.ToString(days).ToUpper() == "NAA" ? "0" : Convert.ToString(days);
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

  


}
