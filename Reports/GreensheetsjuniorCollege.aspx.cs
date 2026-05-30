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

public partial class Reports_GreensheetsjuniorCollege : System.Web.UI.Page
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



    [WebMethod]
    public static List<BusinessEntities> Getgreetsheetdetails(string BatchCode, string semester, string standard, string division, string subjectcode)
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
            //if (semester == "1")
            //{
            //    condition += " and ltrim(rtrim(lower(a.semester))) in('3','1')";
            //}
            //else if (semester == "2")
            //{
            //    condition += " and ltrim(rtrim(lower(a.semester))) in('4','2')";
            //}
            //else
            //condition += " and ltrim(rtrim(lower(a.semester)))='" + semester.Trim().ToLower() + "'";

            if (subjectcode != "" && subjectcode != "0")

                condition += " and ltrim(rtrim(lower(a.subjectcode)))='" + subjectcode.Trim().ToLower() + "'";

            grensheet_jr = string.Format(@"
SELECT distinct Student_Code,upper(a.Batch_Code) as BatchCode,upper(Batch_for) Batch_for,upper(SURNAME)+' '+UPPER(Name) as 'Name',UPPER(FATHER_NAME) FatherName,
upper(a.Marks) Marks,a.exam,a.subjectcode,upper(title) title,acadmicyear,b.self_moblie_number,clsmst.class_name,clsmst.class_name class_name,a.division,
upper(CompanyName) CompanyName,c.BatchCode as  BatchCode,d.maxmarks,d.minmarks,B.gr_number gr_number, a.semester semester,a.roll_number roll_number,
B.mother_tounge Mother_Tongue,B.father_mobile_number father_mobile_number,
b.father_occupation,upper(b.res_address) ResidentialAddress,Convert(varchar,b.birth_date,103) BirthDate,d.subject_id subject_code,e.address SchoolAddress,
b.Mother_Name Mother_Name,roman_keyword
FROM tblJRstudentMarksDetails A, tblstudentmaster B ,tblbatchmaster C,tblJRcoursemaster D,tblcompanymaster E ,
tblclassmaster clsmst
WHERE d.section=c.BatchCode and a.studentcode=b.student_code  and a.subjectcode = d.subjectCode and  a.class_Id=d.batchcode 
and a.Acadmic_year = CompanyCode  and a.exam=d.exam and a.Batch_Code=d.section and batch_for=a.class_id  and a.class_Id=clsmst.class_name and e.companycode={0} {1}
group by Student_Code,a.Batch_Code ,Batch_for ,Name,a.Marks,a.exam,title,a.subjectcode,acadmicyear,B.mother_tounge ,B.gr_number ,B.father_mobile_number,
FATHER_NAME,SURNAME,gr_number,b.self_moblie_number,B.res_address,a.division,b.birth_date,clsmst.class_name,d.subject_id,e.address,b.Mother_Name,
CompanyName,c.BatchCode ,a.semester,d.maxmarks,d.minmarks, a.semester,a.roll_number,clsmst.class_name,b.father_occupation,roman_keyword order by a.roll_number,subjectcode,semester",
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
                    new DataColumn("GRNumber"),          new DataColumn("SelfMobileNumber"),       //8      
                    new DataColumn("ClassName"),         new DataColumn("Division"),                     
                    new DataColumn("SchoolName"),        new DataColumn("BatchID"),
                    new DataColumn("semester"),          new DataColumn("rollnumber"),   //14                
                    new DataColumn("fatheroccu"),        new DataColumn("ResidentialAddress"),          
                    new DataColumn("BirthDate"),         new DataColumn("Exam"),  
                    new DataColumn("Exam8DayObserv"),    new DataColumn("Exam9OralWork"), //20
                    new DataColumn("Exam10PractExeperience"), new DataColumn("Exam12Project"),
                    new DataColumn("Exam13TxtOpenBk"),   new DataColumn("Exam14HmClswrk"),
                    new DataColumn("Exam15Others"),      new DataColumn("Exam16Theory"),
                    new DataColumn("Exam17OralPrac"),   //27

                    new DataColumn("Exam8DayObservMin"),new DataColumn("Exam9OralWorkMin"),     new DataColumn("Exam10PractExeperienceMin"), //30
   new DataColumn("Exam12ProjectMin"),new DataColumn("Exam13TxtOpenBkMin"),
    new DataColumn("Exam14HmClswrkMin"),new DataColumn("Exam15OthersMin"),new DataColumn("Exam16TheoryMin"),new DataColumn("Exam17OralPracMin"), //36

      new DataColumn("Exam8DayObservMax"),new DataColumn("Exam9OralWorkMax"), new DataColumn("Exam10PractExeperienceMax"),
      new DataColumn("Exam12ProjectMax"),new DataColumn("Exam13TxtOpenBkMax"),  //41
      new DataColumn("Exam14HmClswrkMax"),new DataColumn("Exam15OthersMax"),new DataColumn("Exam16TheoryMax"),new DataColumn("Exam17OralPracMax") ,   //45
   
      new DataColumn("subjecttitle"), new DataColumn("SchoolAddress"),new DataColumn("MotherName"),new DataColumn("Mother_Tongue"),  //49
      new DataColumn("father_mobile_number"),new DataColumn("Exam11Activity"), new DataColumn("Exam11ActivityMin"),new DataColumn("Exam11ActivityMax"),
      new DataColumn("Roman"),new DataColumn("Exam17Prac"),new DataColumn("Exam17minPrac"),new DataColumn("Exam17maxPrac")  //57
                    }
                    );

                //add to temp database
                DataView dvfilter = new DataView(dtgreensheet);
                DataTable dt = dvfilter.ToTable(true, "student_code", "title");
                DataTable dt1 = new DataTable();
                DataView dvstudentwise = new DataView();
                foreach (DataRow rows in dt.Rows)
                {
                    // decimal MAX = 0, MIN = 0;
                    //if (semester == "1")
                    //{
                    //    dvstudentwise = new DataView(dtgreensheet, "Student_Code=" + Convert.ToString(rows["Student_Code"]) + " and title='" + Convert.ToString(rows["title"]) + "' and semester in('3','1')", "exam", DataViewRowState.OriginalRows);
                    //}
                    //else if (semester == "2")
                    //{
                    //    dvstudentwise = new DataView(dtgreensheet, "Student_Code=" + Convert.ToString(rows["Student_Code"]) + " and title='" + Convert.ToString(rows["title"]) + "' and semester in('4','2')", "exam", DataViewRowState.OriginalRows);
                    //}
                    //else if(semester=="3")
                    //    dvstudentwise = new DataView(dtgreensheet, "Student_Code=" + Convert.ToString(rows["Student_Code"]) + " and title='" + Convert.ToString(rows["title"]) + "' and semester='3'", "exam", DataViewRowState.OriginalRows);
                    //else if (semester == "4")
                    //    dvstudentwise = new DataView(dtgreensheet, "Student_Code=" + Convert.ToString(rows["Student_Code"]) + " and title='" + Convert.ToString(rows["title"]) + "' and semester='4'", "exam", DataViewRowState.OriginalRows);

                    dvstudentwise = new DataView(dtgreensheet, "Student_Code=" + Convert.ToString(rows["Student_Code"]) + " and title='" + Convert.ToString(rows["title"]) + "' ", "exam", DataViewRowState.OriginalRows);
                  
                    DataRow row = dtmain.NewRow();
                    //36 45 27                
                    row[19] = "0"; row[20] = "0"; row[21] = "0"; row[22] = "0"; row[23] = "0"; row[24] = "0";
                    row[25] = "0"; row[26] = "0"; row[27] = "0"; row[28] = "0"; row[29] = "0"; row[30] = "0"; row[31] = "0"; row[32] = "0";
                    row[33] = "0"; row[34] = "0"; row[35] = "0"; row[36] = "0"; row[37] = "0"; row[38] = "0"; row[39] = "0"; row[40] = "0";
                    row[41] = "0"; row[42] = "0"; row[43] = "0"; row[44] = "0"; row[45] = "0";
                    row[51] = "0"; row[52] = "0"; row[53] = "0"; row[55] = "0"; row[56] = "0"; row[57] = "0";
                    foreach (DataRow rr in dvstudentwise.ToTable().Rows)
                    {
                        row[0] = rr["Student_Code"]; row[1] = rr["BatchCode"]; row[2] = rr["Batch_for"]; row[3] = rr["subjectcode"];
                        row[4] = rr["Name"]; row[5] = rr["FatherName"]; row[6] = rr["acadmicyear"]; row[7] = rr["gr_number"];
                        row[8] = rr["self_moblie_number"]; row[9] = rr["class_name"]; row[10] = rr["division"]; row[11] = rr["CompanyName"];
                        row[12] = rr["BatchCode"]; row[13] = rr["semester"]; row[14] = rr["roll_number"]; row[15] = rr["father_occupation"];
                        row[16] = rr["ResidentialAddress"]; row[17] = rr["BirthDate"]; row[18] = rr["Exam"]; row[46] = rr["title"];
                        row[47] = rr["SchoolAddress"]; row[48] = rr["Mother_Name"]; row[49] = rr["Mother_Tongue"];
                        row[50] = rr["father_mobile_number"]; row[54] = rr["roman_keyword"];
                        for (Int32 g = 8; g < 19; g++)
                        {
//                            if (semester == "1" && g<=15)
//                            {
//                                dt1 = opration.GetTable4Command(string.Format(@"select minmarks,maxmarks from tblJRcoursemaster where exam={3} and 
//semester=3 and BatchCode='{1}' and title='{2}' and class_name='{4}'", semester, BatchCode.ToUpper(), Convert.ToString(rr["title"]), g, standard));
//                            }
//                            else if (semester == "1" && g > 15)
//                            {
//                                dt1 = opration.GetTable4Command(string.Format(@"select minmarks,maxmarks from tblJRcoursemaster where exam={3} and 
//semester=1 and BatchCode='{1}' and title='{2}' and class_name='{4}'", semester, BatchCode.ToUpper(), Convert.ToString(rr["title"]), g, standard));
//                            }
//                            else if (semester == "2" && g <= 15)
//                            {
//                                dt1 = opration.GetTable4Command(string.Format(@"select minmarks,maxmarks from tblJRcoursemaster where exam={3} and 
//semester=4 and BatchCode='{1}' and title='{2}' and class_name='{4}'", semester, BatchCode.ToUpper(), Convert.ToString(rr["title"]), g, standard));
//                            }
                                
//                            else if (semester == "2" && g > 15)
//                            {
//                                dt1 = opration.GetTable4Command(string.Format(@"select minmarks,maxmarks from tblJRcoursemaster where exam={3} and 
//semester=2 and BatchCode='{1}' and title='{2}' and class_name='{4}'", semester, BatchCode.ToUpper(), Convert.ToString(rr["title"]), g, standard));
//                            }
//                            else
//                                dt1 = opration.GetTable4Command(string.Format(@"select minmarks,maxmarks from tblJRcoursemaster where exam={3} and 
//semester={0} and BatchCode='{1}' and title='{2}' and class_name='{4}'", semester, BatchCode.ToUpper(), Convert.ToString(rr["title"]), g, standard));

                            if (g == 8)
                            {
                                dt1 = opration.GetTable4Command(string.Format(@"select minmarks,maxmarks from tblJRcoursemaster where exam=3 and 
                                section='{1}' and title='{2}' and BatchCode='{4}' and acadmic_year={5}", semester, BatchCode.ToUpper(), Convert.ToString(rr["title"]), g, standard, Convert.ToInt32(HttpContext.Current.Session["Year"])));
                            }
                            else if (g == 9)
                            {
                                dt1 = opration.GetTable4Command(string.Format(@"select minmarks,maxmarks from tblJRcoursemaster where exam=5 and 
                                section='{1}' and title='{2}' and BatchCode='{4}' and acadmic_year={5}", semester, BatchCode.ToUpper(), Convert.ToString(rr["title"]), g, standard, Convert.ToInt32(HttpContext.Current.Session["Year"])));
                            }
                            else if (g == 10)
                            {
                                dt1 = opration.GetTable4Command(string.Format(@"select minmarks,maxmarks from tblJRcoursemaster where exam=7 and 
                                section='{1}' and title='{2}' and BatchCode='{4}' and acadmic_year={5}", semester, BatchCode.ToUpper(), Convert.ToString(rr["title"]), g, standard, Convert.ToInt32(HttpContext.Current.Session["Year"])));
                            }
                            else if (g == 11)
                            {
                                dt1 = opration.GetTable4Command(string.Format(@"select minmarks,maxmarks from tblJRcoursemaster where exam=9 and 
                                section='{1}' and title='{2}' and BatchCode='{4}' and acadmic_year={5}", semester, BatchCode.ToUpper(), Convert.ToString(rr["title"]), g, standard, Convert.ToInt32(HttpContext.Current.Session["Year"])));
                            }
                            else if (g == 12)
                            {
                                dt1 = opration.GetTable4Command(string.Format(@"select minmarks,maxmarks from tblJRcoursemaster where exam=11 and 
                                section='{1}' and title='{2}' and BatchCode='{4}' and acadmic_year={5}", semester, BatchCode.ToUpper(), Convert.ToString(rr["title"]), g, standard, Convert.ToInt32(HttpContext.Current.Session["Year"])));
                            }
                            if (dt1 != null && dt1.Rows.Count > 0)
                            {
                                switch (g)
                                {
                                    case 8:
                                        row[28] = dt1.Rows[0]["MinMarks"].ToString() == "" ? "0" : dt1.Rows[0]["MinMarks"].ToString().ToLower() == "null" ? "0" : dt1.Rows[0]["MinMarks"].ToString().ToLower() == "naa" ? "0" : dt1.Rows[0]["MinMarks"].ToString();
                                        row[37] = dt1.Rows[0]["MaxMarks"].ToString() == "" ? "0" : dt1.Rows[0]["MaxMarks"].ToString().ToLower() == "null" ? "0" : dt1.Rows[0]["MaxMarks"].ToString().ToLower() == "naa" ? "0" : dt1.Rows[0]["MaxMarks"].ToString();
                                        break;
                                    case 9:
                                        row[29] = dt1.Rows[0]["MinMarks"].ToString() == "" ? "0" : dt1.Rows[0]["MinMarks"].ToString().ToLower() == "null" ? "0" : dt1.Rows[0]["MinMarks"].ToString().ToLower() == "naa" ? "0" : dt1.Rows[0]["MinMarks"].ToString();
                                        row[38] = dt1.Rows[0]["MaxMarks"].ToString() == "" ? "0" : dt1.Rows[0]["MaxMarks"].ToString().ToLower() == "null" ? "0" : dt1.Rows[0]["MaxMarks"].ToString().ToLower() == "naa" ? "0" : dt1.Rows[0]["MaxMarks"].ToString();
                                        break;
                                    case 10:
                                        row[30] = dt1.Rows[0]["MinMarks"].ToString() == "" ? "0" : dt1.Rows[0]["MinMarks"].ToString().ToLower() == "null" ? "0" : dt1.Rows[0]["MinMarks"].ToString().ToLower() == "naa" ? "0" : dt1.Rows[0]["MinMarks"].ToString();
                                        row[39] = dt1.Rows[0]["MaxMarks"].ToString() == "" ? "0" : dt1.Rows[0]["MaxMarks"].ToString().ToLower() == "null" ? "0" : dt1.Rows[0]["MaxMarks"].ToString().ToLower() == "naa" ? "0" : dt1.Rows[0]["MaxMarks"].ToString();
                                        break;
                                    case 11:
                                        row[52] = dt1.Rows[0]["MinMarks"].ToString() == "" ? "0" : dt1.Rows[0]["MinMarks"].ToString().ToLower() == "null" ? "0" : dt1.Rows[0]["MinMarks"].ToString().ToLower() == "naa" ? "0" : dt1.Rows[0]["MinMarks"].ToString();
                                        row[53] = dt1.Rows[0]["MaxMarks"].ToString() == "" ? "0" : dt1.Rows[0]["MaxMarks"].ToString().ToLower() == "null" ? "0" : dt1.Rows[0]["MaxMarks"].ToString().ToLower() == "naa" ? "0" : dt1.Rows[0]["MaxMarks"].ToString();
                                        break;
                                    case 12:
                                        row[31] = dt1.Rows[0]["MinMarks"].ToString() == "" ? "0" : dt1.Rows[0]["MinMarks"].ToString().ToLower() == "null" ? "0" : dt1.Rows[0]["MinMarks"].ToString().ToLower() == "naa" ? "0" : dt1.Rows[0]["MinMarks"].ToString();
                                        row[40] = dt1.Rows[0]["MaxMarks"].ToString() == "" ? "0" : dt1.Rows[0]["MaxMarks"].ToString().ToLower() == "null" ? "0" : dt1.Rows[0]["MaxMarks"].ToString().ToLower() == "naa" ? "0" : dt1.Rows[0]["MaxMarks"].ToString();
                                        break;
                                    case 13:
                                        row[32] = dt1.Rows[0]["MinMarks"].ToString() == "" ? "0" : dt1.Rows[0]["MinMarks"].ToString().ToLower() == "null" ? "0" : dt1.Rows[0]["MinMarks"].ToString().ToLower() == "naa" ? "0" : dt1.Rows[0]["MinMarks"].ToString();
                                        row[41] = dt1.Rows[0]["MaxMarks"].ToString() == "" ? "0" : dt1.Rows[0]["MaxMarks"].ToString().ToLower() == "null" ? "0" : dt1.Rows[0]["MaxMarks"].ToString().ToLower() == "naa" ? "0" : dt1.Rows[0]["MaxMarks"].ToString();
                                        break;
                                    case 14:
                                        row[33] = dt1.Rows[0]["MinMarks"].ToString() == "" ? "0" : dt1.Rows[0]["MinMarks"].ToString().ToLower() == "null" ? "0" : dt1.Rows[0]["MinMarks"].ToString().ToLower() == "naa" ? "0" : dt1.Rows[0]["MinMarks"].ToString();
                                        row[42] = dt1.Rows[0]["MaxMarks"].ToString() == "" ? "0" : dt1.Rows[0]["MaxMarks"].ToString().ToLower() == "null" ? "0" : dt1.Rows[0]["MaxMarks"].ToString().ToLower() == "naa" ? "0" : dt1.Rows[0]["MaxMarks"].ToString();
                                        break;
                                    case 15:
                                        row[34] = dt1.Rows[0]["MinMarks"].ToString() == "" ? "0" : dt1.Rows[0]["MinMarks"].ToString().ToLower() == "null" ? "0" : dt1.Rows[0]["MinMarks"].ToString().ToLower() == "naa" ? "0" : dt1.Rows[0]["MinMarks"].ToString();
                                        row[43] = dt1.Rows[0]["MaxMarks"].ToString() == "" ? "0" : dt1.Rows[0]["MaxMarks"].ToString().ToLower() == "null" ? "0" : dt1.Rows[0]["MaxMarks"].ToString().ToLower() == "naa" ? "0" : dt1.Rows[0]["MaxMarks"].ToString();
                                        break;
                                    case 16:
                                        row[35] = dt1.Rows[0]["MinMarks"].ToString() == "" ? "0" : dt1.Rows[0]["MinMarks"].ToString().ToLower() == "null" ? "0" : dt1.Rows[0]["MinMarks"].ToString().ToLower() == "naa" ? "0" : dt1.Rows[0]["MinMarks"].ToString();
                                        row[44] = dt1.Rows[0]["MaxMarks"].ToString() == "" ? "0" : dt1.Rows[0]["MaxMarks"].ToString().ToLower() == "null" ? "0" : dt1.Rows[0]["MaxMarks"].ToString().ToLower() == "naa" ? "0" : dt1.Rows[0]["MaxMarks"].ToString();
                                        break;
                                    case 17:
                                        row[36] = dt1.Rows[0]["MinMarks"].ToString() == "" ? "0" : dt1.Rows[0]["MinMarks"].ToString().ToLower() == "null" ? "0" : dt1.Rows[0]["MinMarks"].ToString().ToLower() == "naa" ? "0" : dt1.Rows[0]["MinMarks"].ToString();
                                        row[45] = dt1.Rows[0]["MaxMarks"].ToString() == "" ? "0" : dt1.Rows[0]["MaxMarks"].ToString().ToLower() == "null" ? "0" : dt1.Rows[0]["MaxMarks"].ToString().ToLower() == "naa" ? "0" : dt1.Rows[0]["MaxMarks"].ToString();
                                        break;
                                    case 18:
                                        row[56] = dt1.Rows[0]["MinMarks"].ToString() == "" ? "0" : dt1.Rows[0]["MinMarks"].ToString().ToLower() == "null" ? "0" : dt1.Rows[0]["MinMarks"].ToString().ToLower() == "naa" ? "0" : dt1.Rows[0]["MinMarks"].ToString();
                                        row[57] = dt1.Rows[0]["MaxMarks"].ToString() == "" ? "0" : dt1.Rows[0]["MaxMarks"].ToString().ToLower() == "null" ? "0" : dt1.Rows[0]["MaxMarks"].ToString().ToLower() == "naa" ? "0" : dt1.Rows[0]["MaxMarks"].ToString();
                                        break;
                                }
                            }
                        }

                        switch (Convert.ToString(rr["Exam"]))
                        {
                            case "3":
                                row[19] = rr["Marks"].ToString() == "" ? "0" : rr["Marks"].ToString().ToLower() == "null" ? "0" : rr["Marks"].ToString().ToUpper() == "A" ? "0" : rr["Marks"].ToString().ToLower() == "naa" ? "0" : rr["Marks"].ToString();
                                break;
                            case "5":
                                row[20] = rr["Marks"].ToString() == "" ? "0" : rr["Marks"].ToString().ToLower() == "null" ? "0" : rr["Marks"].ToString().ToUpper() == "A" ? "0" : rr["Marks"].ToString().ToLower() == "naa" ? "0" : rr["Marks"].ToString();
                                break;
                            case "7":
                                row[21] = rr["Marks"].ToString() == "" ? "0" : rr["Marks"].ToString().ToLower() == "null" ? "0" : rr["Marks"].ToString().ToUpper() == "A" ? "0" : rr["Marks"].ToString().ToLower() == "naa" ? "0" : rr["Marks"].ToString();
                                break;
                            case "9":
                                row[51] = rr["Marks"].ToString() == "" ? "0" : rr["Marks"].ToString().ToLower() == "null" ? "0" : rr["Marks"].ToString().ToUpper() == "A" ? "0" : rr["Marks"].ToString().ToLower() == "naa" ? "0" : rr["Marks"].ToString();
                                break;
                            case "11":
                                row[22] = rr["Marks"].ToString() == "" ? "0" : rr["Marks"].ToString().ToLower() == "null" ? "0" : rr["Marks"].ToString().ToUpper() == "A" ? "0" : rr["Marks"].ToString().ToLower() == "naa" ? "0" : rr["Marks"].ToString();
                                break;
                            case "13":
                                row[23] = rr["Marks"].ToString() == "" ? "0" : rr["Marks"].ToString().ToLower() == "null" ? "0" : rr["Marks"].ToString().ToUpper() == "A" ? "0" : rr["Marks"].ToString().ToLower() == "naa" ? "0" : rr["Marks"].ToString();
                                break;
                            case "14":
                                row[24] = rr["Marks"].ToString() == "" ? "0" : rr["Marks"].ToString().ToLower() == "null" ? "0" : rr["Marks"].ToString().ToUpper() == "A" ? "0" : rr["Marks"].ToString().ToLower() == "naa" ? "0" : rr["Marks"].ToString();
                                break;
                            case "15":
                                row[25] = rr["Marks"].ToString() == "" ? "0" : rr["Marks"].ToString().ToLower() == "null" ? "0" : rr["Marks"].ToString().ToUpper() == "A" ? "0" : rr["Marks"].ToString().ToLower() == "naa" ? "0" : rr["Marks"].ToString();
                                break;
                            case "16":
                                row[26] = rr["Marks"].ToString() == "" ? "0" : rr["Marks"].ToString().ToLower() == "null" ? "0" : rr["Marks"].ToString().ToUpper() == "A" ? "0" : rr["Marks"].ToString().ToLower() == "naa" ? "0" : rr["Marks"].ToString();
                                break;
                            case "17":
                                row[27] = rr["Marks"].ToString() == "" ? "0" : rr["Marks"].ToString().ToLower() == "null" ? "0" : rr["Marks"].ToString().ToUpper() == "A" ? "0" : rr["Marks"].ToString().ToLower() == "naa" ? "0" : rr["Marks"].ToString();
                                break;
                            case "18":
                                row[55] = rr["Marks"].ToString() == "" ? "0" : rr["Marks"].ToString().ToLower() == "null" ? "0" : rr["Marks"].ToString().ToUpper() == "A" ? "0" : rr["Marks"].ToString().ToLower() == "naa" ? "0" : rr["Marks"].ToString();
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
                    bussiness.DDO = Convert.ToString(row["Exam8DayObserv"].ToString() == "" ? "0" : row["Exam8DayObserv"].ToString() == "null" ? "0" : row["Exam8DayObserv"].ToString().ToUpper() == "NAA" ? "0" : row["Exam8DayObserv"].ToString().ToUpper() == "NA" ? "0" : row["Exam8DayObserv"]);
                    bussiness.OW = Convert.ToString(row["Exam9OralWork"].ToString() == "" ? "0" : row["Exam9OralWork"].ToString() == "null" ? "0" : row["Exam9OralWork"].ToString().ToUpper() == "NAA" ? "0" : row["Exam9OralWork"].ToString().ToUpper() == "NA" ? "0" : row["Exam9OralWork"]);
                    bussiness.PE = Convert.ToString(row["Exam10PractExeperience"].ToString() == "" ? "0" : row["Exam10PractExeperience"].ToString() == "null" ? "0" : row["Exam10PractExeperience"].ToString().ToUpper() == "NAA" ? "0" : row["Exam10PractExeperience"].ToString().ToUpper() == "NA" ? "0" : row["Exam10PractExeperience"]);
                    bussiness.PRO = Convert.ToString(row["Exam12Project"].ToString() == "" ? "0" : row["Exam12Project"].ToString() == "null" ? "0" : row["Exam12Project"].ToString().ToUpper() == "NAA" ? "0" : row["Exam12Project"].ToString().ToUpper() == "NA" ? "0" : row["Exam12Project"]);
                    bussiness.TOB = Convert.ToString(row["Exam13TxtOpenBk"].ToString() == "" ? "0" : row["Exam13TxtOpenBk"].ToString() == "null" ? "0" : row["Exam13TxtOpenBk"].ToString().ToUpper() == "NAA" ? "0" : row["Exam13TxtOpenBk"].ToString().ToUpper() == "NA" ? "0" : row["Exam13TxtOpenBk"]);
                    bussiness.HCW = Convert.ToString(row["Exam14HmClswrk"].ToString() == "" ? "0" : row["Exam14HmClswrk"].ToString() == "null" ? "0" : row["Exam14HmClswrk"].ToString().ToUpper() == "NAA" ? "0" : row["Exam14HmClswrk"].ToString().ToUpper() == "NA" ? "0" : row["Exam14HmClswrk"]);
                    bussiness.OTH = Convert.ToString(row["Exam15Others"].ToString() == "" ? "0" : row["Exam15Others"].ToString() == "null" ? "0" : row["Exam15Others"].ToString().ToUpper() == "NAA" ? "0" : row["Exam15Others"].ToString().ToUpper() == "NA" ? "0" : row["Exam15Others"]);
                    bussiness.THE = Convert.ToString(row["Exam16Theory"].ToString() == "" ? "0" : row["Exam16Theory"].ToString() == "null" ? "0" : row["Exam16Theory"].ToString().ToUpper() == "NAA" ? "0" : row["Exam16Theory"].ToString().ToUpper() == "NA" ? "0" : row["Exam16Theory"]);
                    bussiness.ORAL = Convert.ToString(row["Exam17OralPrac"].ToString() == "" ? "0" : row["Exam17OralPrac"].ToString() == "null" ? "0" : row["Exam17OralPrac"].ToString().ToUpper() == "NAA" ? "0" : row["Exam17OralPrac"].ToString().ToUpper() == "NA" ? "0" : row["Exam17OralPrac"]);
                    bussiness.PRACT = Convert.ToString(row["Exam17Prac"].ToString() == "" ? "0" : row["Exam17Prac"].ToString() == "null" ? "0" : row["Exam17Prac"].ToString().ToUpper() == "NAA" ? "0" : row["Exam17Prac"].ToString().ToUpper() == "NA" ? "0" : row["Exam17Prac"]);
                    bussiness.BirthDate = Convert.ToString(row["BirthDate"]);
                    bussiness.AC = Convert.ToString(row["Exam11Activity"].ToString() == "" ? "0" : row["Exam11Activity"].ToString() == "null" ? "0" : row["Exam11Activity"].ToString().ToUpper() == "NAA" ? "0" : row["Exam11Activity"].ToString().ToUpper() == "NA" ? "0" : row["Exam11Activity"]);
                    Decimal Marks = 0, MaxMarks = 0; string grd = "";

                    Marks = Convert.ToDecimal(
Convert.ToDecimal(row["Exam8DayObserv"].ToString() == "" ? "0" : row["Exam8DayObserv"].ToString() == "null" ? "0" : row["Exam8DayObserv"].ToString().ToUpper() == "NAA" ? "0" : row["Exam8DayObserv"].ToString().ToUpper() == "NA" ? "0" : row["Exam8DayObserv"]) +
Convert.ToDecimal(row["Exam9OralWork"].ToString() == "" ? "0" : row["Exam9OralWork"].ToString() == "null" ? "0" : row["Exam9OralWork"].ToString().ToUpper() == "NAA" ? "0" : row["Exam9OralWork"].ToString().ToUpper() == "NA" ? "0" : row["Exam9OralWork"]) +
Convert.ToDecimal(row["Exam10PractExeperience"].ToString() == "" ? "0" : row["Exam10PractExeperience"].ToString() == "null" ? "0" : row["Exam10PractExeperience"].ToString().ToUpper() == "NAA" ? "0" : row["Exam10PractExeperience"].ToString().ToUpper() == "NA" ? "0" : row["Exam10PractExeperience"]) +
Convert.ToDecimal(row["Exam11Activity"].ToString() == "" ? "0" : row["Exam11Activity"].ToString() == "null" ? "0" : row["Exam11Activity"].ToString().ToUpper() == "NAA" ? "0" : row["Exam11Activity"].ToString().ToUpper() == "NA" ? "0" : row["Exam11Activity"]) +
Convert.ToDecimal(row["Exam12Project"].ToString() == "" ? "0" : row["Exam12Project"].ToString() == "null" ? "0" : row["Exam12Project"].ToString().ToUpper() == "NAA" ? "0" : row["Exam12Project"].ToString().ToUpper() == "NA" ? "0" : row["Exam12Project"]) +
Convert.ToDecimal(row["Exam13TxtOpenBk"].ToString() == "" ? "0" : row["Exam13TxtOpenBk"].ToString() == "null" ? "0" : row["Exam13TxtOpenBk"].ToString().ToUpper() == "NAA" ? "0" : row["Exam13TxtOpenBk"].ToString().ToUpper() == "NA" ? "0" : row["Exam13TxtOpenBk"]) +
Convert.ToDecimal(row["Exam14HmClswrk"].ToString() == "" ? "0" : row["Exam14HmClswrk"].ToString() == "null" ? "0" : row["Exam14HmClswrk"].ToString().ToUpper() == "NAA" ? "0" : row["Exam14HmClswrk"].ToString().ToUpper() == "NA" ? "0" : row["Exam14HmClswrk"]) +
Convert.ToDecimal(row["Exam15Others"].ToString() == "" ? "0" : row["Exam15Others"].ToString() == "null" ? "0" : row["Exam15Others"].ToString().ToUpper() == "NAA" ? "0" : row["Exam15Others"].ToString().ToUpper() == "NA" ? "0" : row["Exam15Others"]) +
Convert.ToDecimal(row["Exam16Theory"].ToString() == "" ? "0" : row["Exam16Theory"].ToString() == "null" ? "0" : row["Exam16Theory"].ToString().ToUpper() == "NAA" ? "0" : row["Exam16Theory"].ToString().ToUpper() == "NA" ? "0" : row["Exam16Theory"]) +
Convert.ToDecimal(row["Exam17OralPrac"].ToString() == "" ? "0" : row["Exam17OralPrac"].ToString() == "null" ? "0" : row["Exam17OralPrac"].ToString().ToUpper() == "NAA" ? "0" : row["Exam17OralPrac"].ToString().ToUpper() == "NA" ? "0" : row["Exam17OralPrac"]) +
Convert.ToDecimal(row["Exam17Prac"].ToString() == "" ? "0" : row["Exam17Prac"].ToString() == "null" ? "0" : row["Exam17Prac"].ToString().ToUpper() == "NAA" ? "0" : row["Exam17Prac"].ToString().ToUpper() == "NA" ? "0" : row["Exam17Prac"]));
                    MaxMarks = Convert.ToDecimal(
   Convert.ToDecimal(row["Exam8DayObservMax"].ToString() == "" ? "0" : row["Exam8DayObservMax"].ToString() == "null" ? "0" : row["Exam8DayObservMax"].ToString().ToUpper() == "NAA" ? "0" : row["Exam8DayObservMax"].ToString().ToUpper() == "NA" ? "0" : row["Exam8DayObservMax"]) +
   Convert.ToDecimal(row["Exam9OralWorkMax"].ToString() == "" ? "0" : row["Exam9OralWorkMax"].ToString() == "null" ? "0" : row["Exam9OralWorkMax"].ToString().ToUpper() == "NAA" ? "0" : row["Exam9OralWorkMax"].ToString().ToUpper() == "NA" ? "0" : row["Exam9OralWorkMax"]) +
   Convert.ToDecimal(row["Exam10PractExeperienceMax"].ToString() == "" ? "0" : row["Exam10PractExeperienceMax"].ToString() == "null" ? "0" : row["Exam10PractExeperienceMax"].ToString().ToUpper() == "NAA" ? "0" : row["Exam10PractExeperienceMax"].ToString().ToUpper() == "NA" ? "0" : row["Exam10PractExeperienceMax"]) +
   Convert.ToDecimal(row["Exam11ActivityMax"].ToString() == "" ? "0" : row["Exam11ActivityMax"].ToString() == "null" ? "0" : row["Exam11ActivityMax"].ToString().ToUpper() == "NAA" ? "0" : row["Exam11ActivityMax"].ToString().ToUpper() == "NA" ? "0" : row["Exam11ActivityMax"]) +
   Convert.ToDecimal(row["Exam12ProjectMax"].ToString() == "" ? "0" : row["Exam12ProjectMax"].ToString() == "null" ? "0" : row["Exam12ProjectMax"].ToString().ToUpper() == "NAA" ? "0" : row["Exam12ProjectMax"].ToString().ToUpper() == "NA" ? "0" : row["Exam12ProjectMax"]) +
   Convert.ToDecimal(row["Exam13TxtOpenBkMax"].ToString() == "" ? "0" : row["Exam13TxtOpenBkMax"].ToString() == "null" ? "0" : row["Exam13TxtOpenBkMax"].ToString().ToUpper() == "NAA" ? "0" : row["Exam13TxtOpenBkMax"].ToString().ToUpper() == "NA" ? "0" : row["Exam13TxtOpenBkMax"]) +
   Convert.ToDecimal(row["Exam14HmClswrkMax"].ToString() == "" ? "0" : row["Exam14HmClswrkMax"].ToString() == "null" ? "0" : row["Exam14HmClswrkMax"].ToString().ToUpper() == "NAA" ? "0" : row["Exam14HmClswrkMax"].ToString().ToUpper() == "NA" ? "0" : row["Exam14HmClswrkMax"]) +
   Convert.ToDecimal(row["Exam15OthersMax"].ToString() == "" ? "0" : row["Exam15OthersMax"].ToString() == "null" ? "0" : row["Exam15OthersMax"].ToString().ToUpper() == "NAA" ? "0" : row["Exam15OthersMax"].ToString().ToUpper() == "NA" ? "0" : row["Exam15OthersMax"]) +
   Convert.ToDecimal(row["Exam16TheoryMax"].ToString() == "" ? "0" : row["Exam16TheoryMax"].ToString() == "null" ? "0" : row["Exam16TheoryMax"].ToString().ToUpper() == "NAA" ? "0" : row["Exam16TheoryMax"].ToString().ToUpper() == "NA" ? "0" : row["Exam16TheoryMax"]) +
   Convert.ToDecimal(row["Exam17OralPracMax"].ToString() == "" ? "0" : row["Exam17OralPracMax"].ToString() == "null" ? "0" : row["Exam17OralPracMax"].ToString().ToUpper() == "NAA" ? "0" : row["Exam17OralPracMax"].ToString().ToUpper() == "NA" ? "0" : row["Exam17OralPracMax"]) +
Convert.ToDecimal(row["Exam17maxPrac"].ToString() == "" ? "0" : row["Exam17maxPrac"].ToString() == "null" ? "0" : row["Exam17maxPrac"].ToString().ToUpper() == "NAA" ? "0" : row["Exam17maxPrac"].ToString().ToUpper() == "NA" ? "0" : row["Exam17maxPrac"]));
                    grd = Getgradeandpoints(Marks, MaxMarks, 0);
                    bussiness.Marks = Marks.ToString();
                    bussiness.grades = grd;
                    ilist.Add(bussiness);
                }
                HttpContext.Current.Session["dt"] = dtmain;

            }
        }
        catch (Exception b)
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
            Reports_GreensheetsjuniorCollege dr = new Reports_GreensheetsjuniorCollege();
            DataTable dtadmission = (DataTable)HttpContext.Current.Session["dt"];
            // operation.createhtml(dtadmission, "AdmissionReceiptRegister", "Admission Receipt Register");
            string address = operation.ExecuteScalar4Command(
            string.Format(@"select address from tblcompanymaster where Isselected=1"));
            //HttpContext.Current.Session["FileName"] = operation.createhtmlgreensheetprimary(dtadmission, "PrimaryGreensheet", "YEARLY MARKSHEET", BatchId, address, standard);
            HttpContext.Current.Session["FileName"] = dr.createhtmlgreensheetprimary_anj(dtadmission, "PrimaryGreensheet", "GREENSHEET(SUBJECT WISE)", semester, BatchId, address, standard, division, subjectcode);
        }
        catch (Exception)
        {
            throw;
        }

    }

    public string createhtmlgreensheetprimary_anj(DataTable dt, string FileName, string HearderName, string semester, string BatchId, string Address, string standard, string division, string subject)
    {
        Int32 i = 0;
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
                where acadmic_year={0} and batchCode='{1}' and class_name=ltrim(rtrim('{2}'))",
            Convert.ToInt32(HttpContext.Current.Session["Year"]), BatchId, Convert.ToString(dt.Rows[0]["batch_for"]));
            string clas_roman = operation.ExecuteScalar4Command(nextstd);
            string schoolName = string.Format(@"select companyname from tblcompanymaster where isselected=1");
            string name = operation.ExecuteScalar4Command(schoolName);
            string schoolAddress = string.Format(@"select address from tblcompanymaster where isselected=1");
            string address = operation.ExecuteScalar4Command(schoolAddress);
            StringBuilder sb = new StringBuilder();
            DataTable dtGetWorkingDay = new DataTable();

            DataView dvV = new DataView(dt);
            DataTable dtfiler = dvV.ToTable(true, "student_code", "name", "GRNumber");

            decimal GrandODOI = 0, GrandOOWI = 0, GrandOPEI = 0, GrandOACTI = 0, GrandOPROI = 0, GrandOTOBI = 0, GrandOHCWI = 0, GrandOOTHI = 0, GrandOTHEI = 0, GrandOOPI = 0, GrandOPRAI = 0, GrandOTotalI = 0;
            decimal GrandODOII = 0, GrandOOWII = 0, GrandOPEII = 0, GrandOACTII = 0, GrandOPROII = 0, GrandOTOBII = 0, GrandOHCWII = 0, GrandOOTHII = 0, GrandOTHEII = 0, GrandOOPII = 0, GrandOPRAII = 0, GrandOTotalII = 0;
            decimal GrTotal = 0, allmaxtotal=0;
            decimal GrandSDOI = 0, GrandSOWI = 0, GrandSPEI = 0, GrandSACTI = 0, GrandSPROI = 0, GrandSTOBI = 0, GrandSHCWI = 0, GrandSOTHI = 0, GrandSTHEI = 0, GrandSOPI = 0, GrandSPRAI = 0, GrandSTotalI = 0;
            decimal GrandSDOII = 0, GrandSOWII = 0, GrandSPEII = 0, GrandSACTII = 0, GrandSPROII = 0, GrandSTOBII = 0, GrandSHCWII = 0, GrandSOTHII = 0, GrandSTHEII = 0, GrandSOPII = 0, GrandSPRAII = 0, GrandSTotalII = 0;
            int countcount = 1;

            DataView dvdetails = new DataView(dt, "student_Code=" + Convert.ToString(dtfiler.Rows[0][0]), "", DataViewRowState.CurrentRows);

            DataTable dtnew = dvdetails.ToTable();
            sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            sb.Append("<head>");
            sb.Append("<style type='text/css'>  .outertabletoptd  { text-align: center; border: solid 1px; border-color:#000000; border-left:0; } ");
            sb.Append(" .signborder { border:solid 1px; text-align: center;}");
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
            sb.Append(" .toprightbottomborder  { border-right:solid 1px; border-bottom:solid 1px; border-top:solid 1px;  text-align: center; }");
            sb.Append(" .leftbottomrightborder  { border-left:solid 1px;border-right:solid 1px;border-bottom:solid 1px;  text-align: center; }");
            sb.Append(" .zerorightborder  { border:solid 1px; }");
            sb.Append(" .leftborders  { border-style: solid;border-width: 1px;text-align: center; }");
            sb.Append(" .Verticals  { font-size:8px;transform: rotate(270deg);transform-origin: left top 1%;border-style: solid;border-width: 1px;text-align: center; }");
            // sb.Append("div { border-top:solid 1px; border-bottom:solid 1px;  }");
            sb.Append("</style>");
            sb.Append("</head>");



            string sql = string.Format(@"select distinct CAST (subjectcode AS varchar) subjectcode,title from tblJRcoursemaster where 
     acadmic_year={3} and section='{1}' and batchCode='{2}' order by CAST (subjectcode AS varchar) ", semester, BatchId, Convert.ToString(dt.Rows[0]["batch_for"]), Convert.ToInt32(HttpContext.Current.Session["Year"]));
            DataTable dtsubject = operation.GetTable4Command(sql);
            Int32 count = Convert.ToInt32(dtsubject.Rows.Count);
            DataView dvsubject = new DataView(dtsubject);
            dtsubject = dvsubject.ToTable(true, "subjectcode", "title");

            Int32 count1 = count * 10;


            sb.Append("<table cellSpacing='0'cellPadding='0' style='font-size:11px; font-family:Calibri; width:100%;'>");
            // sb.Append("<table cellSpacing='0' cellPadding='0' style='font-size:30.0pt; font-family:Lucida Fax; width:auto;'>");
            sb.Append("<tr>");
            //   sb.Append("<td rowspan='3' style='text-align:left; width:15%;' >");
            // sb.Append("<img style='width:160px;height:115px;' src=\"" + MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/Picture3.png")) + "\"/></td>");
            sb.Append("<td colspan='" + count1 + "'><center><span style='display: inline-block;font-weight:bold;font-size:20px;padding-top:30px;'>" + name + "</span></center></td></TR>");
            sb.Append("<TR><td colspan='" + count1 + "'><center><span style='display: inline-block;font-weight:bold;font-size:14px;padding-top:10px;'>" + address + "</span></center></td></TR>");
          //  sb.Append("<TR><td colspan='" + count1 + "'><span style='display: inline-block;font-weight:bold;font-size:14px;;padding-top:10px;'>&emsp;&emsp;&emsp;&emsp;NAME OF THE SCHOOL:-" + name + "(PRIMARY SECTION)&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;WARD:-'L'WARD&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;MEDIUM:-ENGLISH</td></TR>");

            sb.Append("<TR><td colspan='" + count1 + "'><center><span style='display: inline-block;font-weight:bold;font-size:15px;padding-top:10px;'>GREEN SHEET</span></center></td></TR>");
         
           // sb.Append("<div align='center' style='width:100%;'><font style='font-size:14.0pt; font-family:arial;'>GREEN SHEET</font></div>");
            if (semester == "1")
                sb.Append("<TR><td colspan='" + count1 + "'><center><span style='display: inline-block;font-size:11px;'>FIRST SEMESTER EVALUATION</span></center></td></TR>");
            else if (semester == "2")
                sb.Append("<TR><td colspan='" + count1 + "'><center><span style='display: inline-block;font-size:11px;'>SECOND SEMESTER EVALUATION</span></center></td></TR>");


            sb.Append("<tr><td colspan='" + count1 + "' CLASS='signborder' style='text-align:center;font-weight:bold;font-size:11px;'>FOR THE STD " + standard + "</td></tr>");
            sb.Append("<tr>");
            sb.Append("<td rowspan='2' class='leftbottomborder'><span   style='text-align: center; '><b>SR.NO.</b></span></td>");
            sb.Append("<td  ROWSPAN='2' style='width:auto;' class='signborder'>  <b>NAME OF THE STUDENTS</td>");


            for (var a = 0; a < dtsubject.Rows.Count; a++)
            {
                DataView dvsubjectwise1 = new DataView(dtnew, "subjectcode='" + Convert.ToString(dtsubject.Rows[a][0]) + "'", "", DataViewRowState.CurrentRows);

                DataTable dtsubwisemew1 = dvsubjectwise1.ToTable();
                if (dtsubwisemew1 != null && dtsubwisemew1.Rows.Count > 0)
                {
                    for (var z = 0; z < dtsubwisemew1.Rows.Count; z++)
                    {
                        sb.Append("<td colspan='7' style='width:auto;text-align:center;' class='rightborder'><b>" + Convert.ToString(dtsubwisemew1.Rows[z]["subjecttitle"]) + "</b></td>");
                        // sb.Append("</tr>");
                    }
                }
            }
            //sb.Append("<td colspan='12' style='width:40%;TEXT-ALIGN:CENTER' class=''>  <b>II Term</td>");
            sb.Append("<td rowspan='2' class='leftbottomborder'><span   style='text-align: center; '><b>GRADE</b></span></td>");
            sb.Append("<td  ROWSPAN='2' style='width:auto;' class='signborder'>  <b>GR TOTAL</td>");
            sb.Append("<td rowspan='2' class='leftbottomborder'><span   style='text-align: center; '><b>PER (%)</b></span></td>");
            sb.Append("<td  ROWSPAN='2' style='width:auto;' class='signborder'>  <b>REMARK</td>");
            sb.Append("</tr>");

            //sb.Append("<tr>");
            //for (var b = 0; b < dtsubject.Rows.Count; b++)
            //{
            //    DataView dvsubjectwise2 = new DataView(dtnew, "subjectcode='" + Convert.ToString(dtsubject.Rows[b][0]) + "'", "", DataViewRowState.CurrentRows);
            //    DataTable dtsubwisemew2 = dvsubjectwise2.ToTable();
            //    if (dtsubwisemew2 != null && dtsubwisemew2.Rows.Count > 0)
            //    {
            //        for (var z = 0; z < dtsubwisemew2.Rows.Count; z++)
            //        {
            //            sb.Append("<td colspan='9' style='width:auto;' class='righttopborder'>  <b>Formative Evaluation(A) </b></td>");
            //            sb.Append("<td colspan='5' style='width:auto;' class='righttopborder'>  <b>Summative Evaluation(B) </b></td>");
            //            sb.Append("<td  style='width:auto;' class='righttopborder'>  </b></td>");
            //        }
            //    }
            //}
            //sb.Append("</tr>");

            sb.Append("<tr>");
            for (var c = 0; c < dtsubject.Rows.Count; c++)
            {
                DataView dvsubjectwise3 = new DataView(dtnew, "subjectcode='" + Convert.ToString(dtsubject.Rows[c][0]) + "'", "", DataViewRowState.CurrentRows);
                DataTable dtsubwisemew3 = dvsubjectwise3.ToTable();
                if (dtsubwisemew3 != null && dtsubwisemew3.Rows.Count > 0)
                {
                    for (var z = 0; z < dtsubwisemew3.Rows.Count; z++)
                    {
                        sb.Append("<td  class='toprightbottomborder'><span  style='text-align: center; '>  <b>I Unit </b></span></td>");
                        sb.Append("<td  class='toprightbottomborder'><span   style='text-align: center; '>  <b>I Sem </b></span></td>");
                        sb.Append("<td  class='toprightbottomborder'><span   style='text-align: center; '>   <b>II Unit </b></span></td>");
                        sb.Append("<td  class='toprightbottomborder'><span   style='text-align: center; '>   <b>II Sem </b></span></td>");
                        sb.Append("<td  class='toprightbottomborder'> <span   style='text-align: center; '>  <b>Pract </b></span></td>");
                        sb.Append("<td  class='toprightbottomborder'> <span   style='text-align: center; '>  <b>Total</b></span></td>");
                        sb.Append("<td  class='toprightbottomborder'> <span   style='text-align: center; '>  <b>AVG %</b></span></td>");
                    }
                }
            }
            sb.Append("</tr>");

            for (int y = 0; y < dtfiler.Rows.Count; y++)
            {
                string Remarks = "PASS";
                DataView dtfilter = new DataView(dt, "student_Code=" + Convert.ToString(dtfiler.Rows[y][0]), "", DataViewRowState.CurrentRows);
                DataTable dtnew1 = dtfilter.ToTable();
                sb.Append("<tr>");
                sb.Append("<td  class='leftbottomborder'>" + countcount + "</td>");
                sb.Append("<td  class='leftbottomborder'>" + Convert.ToString(dtnew1.Rows[0]["Name"]).ToUpper() + " </td>");


                for (var w = 0; w < dtsubject.Rows.Count; w++)
                {
                    
                    DataView dvsubjectwise = new DataView(dtnew1, "subjectcode='" + Convert.ToString(dtsubject.Rows[w][0]) + "'", "", DataViewRowState.CurrentRows);

                    DataTable dtsubwisemew = dvsubjectwise.ToTable();
                    if (dtsubwisemew != null && dtsubwisemew.Rows.Count > 0)
                    {
                        for (var z = 0; z < dtsubwisemew.Rows.Count; z++)
                        {
                            
                            GrandODOI = 0; GrandOOWI = 0; GrandOPEI = 0; GrandOTHEI = 0;
                            GrandOPEI = Convert.ToInt32(dtsubwisemew.Rows[z]["Exam8DayObservMax"] == "" ? "0" : dtsubwisemew.Rows[z]["Exam8DayObservMax"].ToString().ToUpper() == "NA" ? "0" : dtsubwisemew.Rows[z]["Exam8DayObservMax"]) +
                                Convert.ToInt32(dtsubwisemew.Rows[z]["Exam9OralWorkMax"] == "" ? "0" : dtsubwisemew.Rows[z]["Exam9OralWorkMax"].ToString().ToUpper() == "NA" ? "0" : dtsubwisemew.Rows[z]["Exam9OralWorkMax"]) +
                                 Convert.ToInt32(dtsubwisemew.Rows[z]["Exam10PractExeperienceMax"] == "" ? "0" : dtsubwisemew.Rows[z]["Exam10PractExeperienceMax"].ToString().ToUpper() == "NA" ? "0" : dtsubwisemew.Rows[z]["Exam10PractExeperienceMax"]) +
                                 Convert.ToInt32(dtsubwisemew.Rows[z]["Exam11ActivityMax"] == "" ? "0" : dtsubwisemew.Rows[z]["Exam11ActivityMax"].ToString().ToUpper() == "NA" ? "0" : dtsubwisemew.Rows[z]["Exam11ActivityMax"]) +
                                  Convert.ToInt32(dtsubwisemew.Rows[z]["Exam12ProjectMax"] == "" ? "0" : dtsubwisemew.Rows[z]["Exam12ProjectMax"].ToString().ToUpper() == "NA" ? "0" : dtsubwisemew.Rows[z]["Exam12ProjectMax"]);
                            allmaxtotal += GrandOPEI;
                            
                            int z1 = 0, z2 = 0;
                            for (int s = 1; s < 16; s++)
                            {
                                switch (s)
                                {
                                    case 1:
                                        sb.Append("<td class='leftbottomborder'><b>" + Convert.ToInt32(dtsubwisemew.Rows[z]["Exam8DayObserv"]) + "</b></td>");

                                        GrandODOI += Convert.ToInt32(dtsubwisemew.Rows[z]["Exam8DayObserv"] == "" ? "0" : dtsubwisemew.Rows[z]["Exam8DayObserv"] == "NA" ? "0" : dtsubwisemew.Rows[z]["Exam8DayObserv"]);
                                        break;
                                    case 2:
                                        sb.Append("<td class='leftbottomborder'><b>" + Convert.ToInt32(dtsubwisemew.Rows[z]["Exam9OralWork"]) + "</b></td>");

                                        GrandODOI += Convert.ToInt32(dtsubwisemew.Rows[z]["Exam9OralWork"] == "" ? "0" : dtsubwisemew.Rows[z]["Exam9OralWork"] == "NA" ? "0" : dtsubwisemew.Rows[z]["Exam9OralWork"]);
                                        break;
                                    case 3:
                                        sb.Append("<td class='leftbottomborder'><b>" + Convert.ToInt32(dtsubwisemew.Rows[z]["Exam10PractExeperience"]) + "</b></td>");

                                        GrandODOI += Convert.ToInt32(dtsubwisemew.Rows[z]["Exam10PractExeperience"] == "" ? "0" : dtsubwisemew.Rows[z]["Exam10PractExeperience"] == "NA" ? "0" : dtsubwisemew.Rows[z]["Exam10PractExeperience"]);
                                        break;
                                    case 4:
                                        sb.Append("<td class='leftbottomborder'><b>" + Convert.ToInt32(dtsubwisemew.Rows[z]["Exam11Activity"]) + "</b></td>");

                                        GrandODOI += Convert.ToInt32(dtsubwisemew.Rows[z]["Exam11Activity"] == "" ? "0" : dtsubwisemew.Rows[z]["Exam11Activity"] == "NA" ? "0" : dtsubwisemew.Rows[z]["Exam11Activity"]);
                                        break;
                                    case 5:
                                        sb.Append("<td class='leftbottomborder'><b>" + Convert.ToInt32(dtsubwisemew.Rows[z]["Exam12Project"]) + "</b></td>");

                                        GrandODOI += Convert.ToInt32(dtsubwisemew.Rows[z]["Exam12Project"] == "" ? "0" : dtsubwisemew.Rows[z]["Exam12Project"] == "NA" ? "0" : dtsubwisemew.Rows[z]["Exam12Project"]);
                                        break;
                                    case 6:
                                        sb.Append("<td class='leftbottomrightborder'><b>" + GrandODOI + "</b></td>");
                                        break;
                                    case 7:
                                        sb.Append("<td class='leftbottomrightborder'><b>" + (Math.Round((GrandODOI / GrandOPEI)*100,2)) + "</b></td>");
                                        GrTotal += Math.Round(GrandODOI / 2);
                                        break;
                                    
                                }
                            }

                        }
                    }

                }
                countcount++;

                 decimal finaltotal = 0;
                 decimal forgrade = 0;
                 decimal grandetotaltotal = 0;
                 forgrade = (Math.Round((GrTotal / (allmaxtotal / 2)) * 100, 2));
                 for (int t = 0; t < 4; t++)
                 {
                     sb.Append("<Td align='center' class='leftbottomrightborder'>");
                     //Get column headers  and make it as bold in excel columns 
                     sb.Append("<B>");
                     switch (t)
                     {
                         case 0:
                            // sb.Append(GrTotal);
                             if (forgrade >= 60)
                             {
                                 sb.Append("A");
                             }
                             if (forgrade < 60 && forgrade >= 45)
                             {
                                 sb.Append("B");
                             }
                             if (forgrade < 45 && forgrade >= 35)
                             {
                                 sb.Append("C");
                             }
                             if (forgrade < 35)
                             {
                                 sb.Append("D");
                             }

                             break;
                         case 1:
                             sb.Append(GrTotal);
                             break;
                         case 2:
                             //decimal percent1 = Convert.ToDecimal(GrandTotal / outofmarks) * 100;
                             
                             grandetotaltotal = GrTotal;
                             sb.Append(Math.Round((grandetotaltotal / (allmaxtotal / 2)) * 100, 2));

                             finaltotal = (Math.Round((grandetotaltotal / (allmaxtotal / 2)) * 100, 2));

                             break;

                         case 3:
                             if (finaltotal <= 35)
                                 Remarks = "FAIL";
                             else
                                 Remarks = "PASS";

                             sb.Append(Remarks);
                             break;

                     }
                     sb.Append("</B>");
                     sb.Append("</Td>");
                 }
                
                sb.Append("</tr>");
            }

            sb.Append("</table>");
            sb.Append("</div>");


            sb.Append("</div>");
            //sb.Append("</div>");
            //if (dtfiler.Rows.Count - 1 > y)
            //sb.Append("<p style='page-break-after:always'></p>");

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

    public string MakeImageSrcData(string filename)
    {
        FileStream fs = new FileStream(filename, FileMode.Open, FileAccess.Read);
        byte[] filebytes = new byte[fs.Length];
        fs.Read(filebytes, 0, Convert.ToInt32(fs.Length));
        return "data:image/png;base64," +
          Convert.ToBase64String(filebytes, Base64FormattingOptions.None);
    }

    public static string Getgradepoints(decimal total, decimal outofmarks, decimal percent)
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
    [WebMethod]
    public static List<string> GetBatchCodeOnKeyEnter(string BatchCode)
    {
        List<string> ilist = new List<string>();
        OperationClass opration = new OperationClass();
        try
        {
            string selectstatment = "";
           // string selectstatment = string.Format(@"select BatchId,batchCode from tblbatchcodemaster where ltrim(rtrim(batchcode)) like '{1}%' and acadmic_year={0} and ltrim(rtrim(batchcode)) not like 'pre%' and ltrim(rtrim(batchcode)) not like 'seco%'", Convert.ToInt32(HttpContext.Current.Session["Year"]), BatchCode.Trim());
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

    [WebMethod]
    public static List<BusinessEntities> GetSubjectType(string Semester, string BatchCode, string strclass)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            string selectstatment = string.Format(@"select distinct subjectCode,Title from tblJRcoursemaster 
where batchcode='{0}'  and acadmic_year={2} and section='{3}'", strclass.Trim(), Semester, Convert.ToInt32(HttpContext.Current.Session["Year"]), BatchCode.Trim());
            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                {
                    BusinessEntities business = new BusinessEntities();
                    business.Title = Convert.ToString(rows["Title"]).ToUpper();
                    business.Code = Convert.ToString(rows["subjectCode"]);
                    ilist.Add(business);
                }

            }

        }
        catch (Exception ec)
        {
            return null;
        }
        return ilist;
    }

}

