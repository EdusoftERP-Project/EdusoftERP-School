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

public partial class Reports_Greensheetsjunior : System.Web.UI.Page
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

        if (Request.QueryString["Name"] == "DownloadSecondaryGreensheets")
        {
            DownloadSecondaryGreensheet_original(Convert.ToString(Request.QueryString["Heading"]));
        }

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
            if (semester == "1")
            {
                condition += " and ltrim(rtrim(lower(a.semester))) in('3','1')";
            }
            else if (semester == "2")
            {
                condition += " and ltrim(rtrim(lower(a.semester))) in('4','2')";
            }
            else
                condition += " and ltrim(rtrim(lower(a.semester)))='" + semester.Trim().ToLower() + "'";

            if (subjectcode != "")

                condition += " and ltrim(rtrim(lower(a.subjectcode)))='" + subjectcode.Trim().ToLower() + "'";

            grensheet_jr = string.Format(@"
SELECT distinct Student_Code,upper(a.Batch_Code) as BatchCode,upper(Batch_for) Batch_for,upper(SURNAME)+' '+UPPER(Name)+' '+UPPER(FATHER_NAME) as 'Name',UPPER(FATHER_NAME) FatherName,
upper(a.Marks) Marks,a.exam,a.subjectcode,upper(title) title,acadmicyear,b.self_moblie_number,clsmst.class_name,clsmst.class_name class_name,a.division,
upper(CompanyName) CompanyName,c.BatchCode as  BatchCode,d.maxmarks,d.minmarks,B.gr_number gr_number, a.semester semester,a.roll_number roll_number,
B.mother_tounge Mother_Tongue,B.father_mobile_number father_mobile_number,
b.father_occupation,upper(b.res_address) ResidentialAddress,Convert(varchar,b.birth_date,103) BirthDate,d.subject_id subject_code,e.address SchoolAddress,
b.Mother_Name Mother_Name,roman_keyword
FROM tblstudentMarksDetails A, tblstudentmaster B ,tblbatchmaster C,tblcoursemaster D,tblcompanymaster E ,
tblclassmaster clsmst
WHERE d.BatchCode=c.BatchCode and a.studentcode=b.student_code and a.semester=d.semester and a.subjectcode = d.subjectCode and  a.class_Id=d.class_name 
and a.Acadmic_year = CompanyCode  and a.exam=d.exam and a.Batch_Code=d.BatchCode and batch_for=a.class_id  and a.class_Id=clsmst.class_name and e.companycode={0} {1}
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
                    new DataColumn("BirthDate"),         new DataColumn("Exam"),  
                    new DataColumn("Exam8DayObserv"),    new DataColumn("Exam9OralWork"), 
                    new DataColumn("Exam10PractExeperience"), new DataColumn("Exam12Project"),
                    new DataColumn("Exam13TxtOpenBk"),   new DataColumn("Exam14HmClswrk"),
                    new DataColumn("Exam15Others"),      new DataColumn("Exam16Theory"),
                    new DataColumn("Exam17OralPrac"),   

                    new DataColumn("Exam8DayObservMin"),new DataColumn("Exam9OralWorkMin"),     new DataColumn("Exam10PractExeperienceMin"),
   new DataColumn("Exam12ProjectMin"),new DataColumn("Exam13TxtOpenBkMin"),
    new DataColumn("Exam14HmClswrkMin"),new DataColumn("Exam15OthersMin"),new DataColumn("Exam16TheoryMin"),new DataColumn("Exam17OralPracMin"),

      new DataColumn("Exam8DayObservMax"),new DataColumn("Exam9OralWorkMax"), new DataColumn("Exam10PractExeperienceMax"),
      new DataColumn("Exam12ProjectMax"),new DataColumn("Exam13TxtOpenBkMax"),
      new DataColumn("Exam14HmClswrkMax"),new DataColumn("Exam15OthersMax"),new DataColumn("Exam16TheoryMax"),new DataColumn("Exam17OralPracMax") ,   
   
      new DataColumn("subjecttitle"), new DataColumn("SchoolAddress"),new DataColumn("MotherName"),new DataColumn("Mother_Tongue"),
      new DataColumn("father_mobile_number"),new DataColumn("Exam11Activity"), new DataColumn("Exam11ActivityMin"),new DataColumn("Exam11ActivityMax"),new DataColumn("Roman"),new DataColumn("Exam17Prac"),new DataColumn("Exam17minPrac"),new DataColumn("Exam17maxPrac")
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
                    if (semester == "1")
                    {
                        dvstudentwise = new DataView(dtgreensheet, "Student_Code=" + Convert.ToString(rows["Student_Code"]) + " and title='" + Convert.ToString(rows["title"]) + "' and semester in('3','1')", "exam", DataViewRowState.OriginalRows);
                    }
                    else if (semester == "2")
                    {
                        dvstudentwise = new DataView(dtgreensheet, "Student_Code=" + Convert.ToString(rows["Student_Code"]) + " and title='" + Convert.ToString(rows["title"]) + "' and semester in('4','2')", "exam", DataViewRowState.OriginalRows);
                    }
                    else if (semester == "3")
                        dvstudentwise = new DataView(dtgreensheet, "Student_Code=" + Convert.ToString(rows["Student_Code"]) + " and title='" + Convert.ToString(rows["title"]) + "' and semester='3'", "exam", DataViewRowState.OriginalRows);
                    else if (semester == "4")
                        dvstudentwise = new DataView(dtgreensheet, "Student_Code=" + Convert.ToString(rows["Student_Code"]) + " and title='" + Convert.ToString(rows["title"]) + "' and semester='4'", "exam", DataViewRowState.OriginalRows);

                    DataRow row = dtmain.NewRow();
                    //36 45 27                
                    row[19] = "0"; row[20] = "0"; row[21] = "0"; row[22] = "0"; row[23] = "0"; row[24] = "0";
                    row[25] = "0"; row[26] = "0"; row[27] = "0"; row[28] = "0"; row[29] = "0"; row[30] = "0"; row[31] = "0"; row[32] = "0";
                    row[33] = "0"; row[34] = "0"; row[35] = "0"; row[36] = "0"; row[37] = "0"; row[38] = "0"; row[39] = "0"; row[40] = "0";
                    row[41] = "0"; row[42] = "0"; row[43] = "0"; row[44] = "0"; row[45] = "0";
                    row[51] = "0"; row[52] = "0"; row[53] = "0"; row[55] = "0"; row[56] = "0"; row[57] = "0";
                    foreach (DataRow rr in dvstudentwise.ToTable().Rows)
                    {
                        row[0] = rr["Student_Code"]; row[1] = rr["BatchCode"]; row[2] = rr["Batch_for"]; row[3] = rr["subject_code"];
                        row[4] = rr["Name"]; row[5] = rr["FatherName"]; row[6] = rr["acadmicyear"]; row[7] = rr["gr_number"];
                        row[8] = rr["self_moblie_number"]; row[9] = rr["class_name"]; row[10] = rr["division"]; row[11] = rr["CompanyName"];
                        row[12] = rr["BatchCode"]; row[13] = rr["semester"]; row[14] = rr["roll_number"]; row[15] = rr["father_occupation"];
                        row[16] = rr["ResidentialAddress"]; row[17] = rr["BirthDate"]; row[18] = rr["Exam"]; row[46] = rr["title"];
                        row[47] = rr["SchoolAddress"]; row[48] = rr["Mother_Name"]; row[49] = rr["Mother_Tongue"];
                        row[50] = rr["father_mobile_number"]; row[54] = rr["roman_keyword"];
                        for (Int32 g = 8; g < 19; g++)
                        {
                            if (semester == "1" && g <= 15)
                            {
                                dt1 = opration.GetTable4Command(string.Format(@"select minmarks,maxmarks from tblcoursemaster where exam={3} and 
semester=3 and BatchCode='{1}' and title='{2}' and class_name='{4}'", semester, BatchCode.ToUpper(), Convert.ToString(rr["title"]), g, standard));
                            }
                            else if (semester == "1" && g > 15)
                            {
                                dt1 = opration.GetTable4Command(string.Format(@"select minmarks,maxmarks from tblcoursemaster where exam={3} and 
semester=1 and BatchCode='{1}' and title='{2}' and class_name='{4}'", semester, BatchCode.ToUpper(), Convert.ToString(rr["title"]), g, standard));
                            }
                            else if (semester == "2" && g <= 15)
                            {
                                dt1 = opration.GetTable4Command(string.Format(@"select minmarks,maxmarks from tblcoursemaster where exam={3} and 
semester=4 and BatchCode='{1}' and title='{2}' and class_name='{4}'", semester, BatchCode.ToUpper(), Convert.ToString(rr["title"]), g, standard));
                            }

                            else if (semester == "2" && g > 15)
                            {
                                dt1 = opration.GetTable4Command(string.Format(@"select minmarks,maxmarks from tblcoursemaster where exam={3} and 
semester=2 and BatchCode='{1}' and title='{2}' and class_name='{4}'", semester, BatchCode.ToUpper(), Convert.ToString(rr["title"]), g, standard));
                            }
                            else
                                dt1 = opration.GetTable4Command(string.Format(@"select minmarks,maxmarks from tblcoursemaster where exam={3} and 
semester={0} and BatchCode='{1}' and title='{2}' and class_name='{4}'", semester, BatchCode.ToUpper(), Convert.ToString(rr["title"]), g, standard));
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
                            case "8":
                                row[19] = rr["Marks"].ToString() == "" ? "0" : rr["Marks"].ToString().ToLower() == "null" ? "0" : rr["Marks"].ToString().ToUpper() == "A" ? "0" : rr["Marks"].ToString().ToLower() == "naa" ? "0" : rr["Marks"].ToString();
                                break;
                            case "9":
                                row[20] = rr["Marks"].ToString() == "" ? "0" : rr["Marks"].ToString().ToLower() == "null" ? "0" : rr["Marks"].ToString().ToUpper() == "A" ? "0" : rr["Marks"].ToString().ToLower() == "naa" ? "0" : rr["Marks"].ToString();
                                break;
                            case "10":
                                row[21] = rr["Marks"].ToString() == "" ? "0" : rr["Marks"].ToString().ToLower() == "null" ? "0" : rr["Marks"].ToString().ToUpper() == "A" ? "0" : rr["Marks"].ToString().ToLower() == "naa" ? "0" : rr["Marks"].ToString();
                                break;
                            case "11":
                                row[51] = rr["Marks"].ToString() == "" ? "0" : rr["Marks"].ToString().ToLower() == "null" ? "0" : rr["Marks"].ToString().ToUpper() == "A" ? "0" : rr["Marks"].ToString().ToLower() == "naa" ? "0" : rr["Marks"].ToString();
                                break;
                            case "12":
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
                    bussiness.Name = Convert.ToString(row["Name"]);
                    bussiness.RollNumber = Convert.ToInt32(row["rollnumber"]);
                    bussiness.BatchFor = Convert.ToString(row["ClassName"]);
                    bussiness.SubjectCode = Convert.ToString(row["subjectcode"]);
                    bussiness.Title = Convert.ToString(row["subjecttitle"]);
                    bussiness.GRNumber = Convert.ToString(row["GRNumber"]);
                    bussiness.Semster = Convert.ToString(row["semester"]);
                    bussiness.DDO = Convert.ToString(row["Exam8DayObserv"].ToString() == "" ? "0" : row["Exam8DayObserv"].ToString() == "null" ? "0" : row["Exam8DayObserv"].ToString().ToUpper() == "NAA" ? "0" : row["Exam8DayObserv"]);
                    bussiness.OW = Convert.ToString(row["Exam9OralWork"].ToString() == "" ? "0" : row["Exam9OralWork"].ToString() == "null" ? "0" : row["Exam9OralWork"].ToString().ToUpper() == "NAA" ? "0" : row["Exam9OralWork"]);
                    bussiness.PE = Convert.ToString(row["Exam10PractExeperience"].ToString() == "" ? "0" : row["Exam10PractExeperience"].ToString() == "null" ? "0" : row["Exam10PractExeperience"].ToString().ToUpper() == "NAA" ? "0" : row["Exam10PractExeperience"]);
                    bussiness.PRO = Convert.ToString(row["Exam12Project"].ToString() == "" ? "0" : row["Exam12Project"].ToString() == "null" ? "0" : row["Exam12Project"].ToString().ToUpper() == "NAA" ? "0" : row["Exam12Project"]);
                    bussiness.TOB = Convert.ToString(row["Exam13TxtOpenBk"].ToString() == "" ? "0" : row["Exam13TxtOpenBk"].ToString() == "null" ? "0" : row["Exam13TxtOpenBk"].ToString().ToUpper() == "NAA" ? "0" : row["Exam13TxtOpenBk"]);
                    bussiness.HCW = Convert.ToString(row["Exam14HmClswrk"].ToString() == "" ? "0" : row["Exam14HmClswrk"].ToString() == "null" ? "0" : row["Exam14HmClswrk"].ToString().ToUpper() == "NAA" ? "0" : row["Exam14HmClswrk"]);
                    bussiness.OTH = Convert.ToString(row["Exam15Others"].ToString() == "" ? "0" : row["Exam15Others"].ToString() == "null" ? "0" : row["Exam15Others"].ToString().ToUpper() == "NAA" ? "0" : row["Exam15Others"]);
                    bussiness.THE = Convert.ToString(row["Exam16Theory"].ToString() == "" ? "0" : row["Exam16Theory"].ToString() == "null" ? "0" : row["Exam16Theory"].ToString().ToUpper() == "NAA" ? "0" : row["Exam16Theory"]);
                    bussiness.ORAL = Convert.ToString(row["Exam17OralPrac"].ToString() == "" ? "0" : row["Exam17OralPrac"].ToString() == "null" ? "0" : row["Exam17OralPrac"].ToString().ToUpper() == "NAA" ? "0" : row["Exam17OralPrac"]);
                    bussiness.PRACT = Convert.ToString(row["Exam17Prac"].ToString() == "" ? "0" : row["Exam17Prac"].ToString() == "null" ? "0" : row["Exam17Prac"].ToString().ToUpper() == "NAA" ? "0" : row["Exam17Prac"]);
                    bussiness.BirthDate = Convert.ToString(row["BirthDate"]);
                    bussiness.AC = Convert.ToString(row["Exam11Activity"].ToString() == "" ? "0" : row["Exam11Activity"].ToString() == "null" ? "0" : row["Exam11Activity"].ToString().ToUpper() == "NAA" ? "0" : row["Exam11Activity"]);
                    Decimal Marks = 0, MaxMarks = 0; string grd = "";

                    Marks = Convert.ToDecimal(
Convert.ToDecimal(row["Exam8DayObserv"].ToString() == "" ? "0" : row["Exam8DayObserv"].ToString() == "null" ? "0" : row["Exam8DayObserv"].ToString().ToUpper() == "NAA" ? "0" : row["Exam8DayObserv"]) +
Convert.ToDecimal(row["Exam9OralWork"].ToString() == "" ? "0" : row["Exam9OralWork"].ToString() == "null" ? "0" : row["Exam9OralWork"].ToString().ToUpper() == "NAA" ? "0" : row["Exam9OralWork"]) +
Convert.ToDecimal(row["Exam10PractExeperience"].ToString() == "" ? "0" : row["Exam10PractExeperience"].ToString() == "null" ? "0" : row["Exam10PractExeperience"].ToString().ToUpper() == "NAA" ? "0" : row["Exam10PractExeperience"]) +
Convert.ToDecimal(row["Exam11Activity"].ToString() == "" ? "0" : row["Exam11Activity"].ToString() == "null" ? "0" : row["Exam11Activity"].ToString().ToUpper() == "NAA" ? "0" : row["Exam11Activity"]) +
Convert.ToDecimal(row["Exam12Project"].ToString() == "" ? "0" : row["Exam12Project"].ToString() == "null" ? "0" : row["Exam12Project"].ToString().ToUpper() == "NAA" ? "0" : row["Exam12Project"]) +
Convert.ToDecimal(row["Exam13TxtOpenBk"].ToString() == "" ? "0" : row["Exam13TxtOpenBk"].ToString() == "null" ? "0" : row["Exam13TxtOpenBk"].ToString().ToUpper() == "NAA" ? "0" : row["Exam13TxtOpenBk"]) +
Convert.ToDecimal(row["Exam14HmClswrk"].ToString() == "" ? "0" : row["Exam14HmClswrk"].ToString() == "null" ? "0" : row["Exam14HmClswrk"].ToString().ToUpper() == "NAA" ? "0" : row["Exam14HmClswrk"]) +
Convert.ToDecimal(row["Exam15Others"].ToString() == "" ? "0" : row["Exam15Others"].ToString() == "null" ? "0" : row["Exam15Others"].ToString().ToUpper() == "NAA" ? "0" : row["Exam15Others"]) +
Convert.ToDecimal(row["Exam16Theory"].ToString() == "" ? "0" : row["Exam16Theory"].ToString() == "null" ? "0" : row["Exam16Theory"].ToString().ToUpper() == "NAA" ? "0" : row["Exam16Theory"]) +
Convert.ToDecimal(row["Exam17OralPrac"].ToString() == "" ? "0" : row["Exam17OralPrac"].ToString() == "null" ? "0" : row["Exam17OralPrac"].ToString().ToUpper() == "NAA" ? "0" : row["Exam17OralPrac"]) +
Convert.ToDecimal(row["Exam17Prac"].ToString() == "" ? "0" : row["Exam17Prac"].ToString() == "null" ? "0" : row["Exam17Prac"].ToString().ToUpper() == "NAA" ? "0" : row["Exam17Prac"]));
                    MaxMarks = Convert.ToDecimal(
   Convert.ToDecimal(row["Exam8DayObservMax"].ToString() == "" ? "0" : row["Exam8DayObservMax"].ToString() == "null" ? "0" : row["Exam8DayObservMax"].ToString().ToUpper() == "NAA" ? "0" : row["Exam8DayObservMax"]) +
   Convert.ToDecimal(row["Exam9OralWorkMax"].ToString() == "" ? "0" : row["Exam9OralWorkMax"].ToString() == "null" ? "0" : row["Exam9OralWorkMax"].ToString().ToUpper() == "NAA" ? "0" : row["Exam9OralWorkMax"]) +
   Convert.ToDecimal(row["Exam10PractExeperienceMax"].ToString() == "" ? "0" : row["Exam10PractExeperienceMax"].ToString() == "null" ? "0" : row["Exam10PractExeperienceMax"].ToString().ToUpper() == "NAA" ? "0" : row["Exam10PractExeperienceMax"]) +
   Convert.ToDecimal(row["Exam11ActivityMax"].ToString() == "" ? "0" : row["Exam11ActivityMax"].ToString() == "null" ? "0" : row["Exam11ActivityMax"].ToString().ToUpper() == "NAA" ? "0" : row["Exam11ActivityMax"]) +
   Convert.ToDecimal(row["Exam12ProjectMax"].ToString() == "" ? "0" : row["Exam12ProjectMax"].ToString() == "null" ? "0" : row["Exam12ProjectMax"].ToString().ToUpper() == "NAA" ? "0" : row["Exam12ProjectMax"]) +
   Convert.ToDecimal(row["Exam13TxtOpenBkMax"].ToString() == "" ? "0" : row["Exam13TxtOpenBkMax"].ToString() == "null" ? "0" : row["Exam13TxtOpenBkMax"].ToString().ToUpper() == "NAA" ? "0" : row["Exam13TxtOpenBkMax"]) +
   Convert.ToDecimal(row["Exam14HmClswrkMax"].ToString() == "" ? "0" : row["Exam14HmClswrkMax"].ToString() == "null" ? "0" : row["Exam14HmClswrkMax"].ToString().ToUpper() == "NAA" ? "0" : row["Exam14HmClswrkMax"]) +
   Convert.ToDecimal(row["Exam15OthersMax"].ToString() == "" ? "0" : row["Exam15OthersMax"].ToString() == "null" ? "0" : row["Exam15OthersMax"].ToString().ToUpper() == "NAA" ? "0" : row["Exam15OthersMax"]) +
   Convert.ToDecimal(row["Exam16TheoryMax"].ToString() == "" ? "0" : row["Exam16TheoryMax"].ToString() == "null" ? "0" : row["Exam16TheoryMax"].ToString().ToUpper() == "NAA" ? "0" : row["Exam16TheoryMax"]) +
   Convert.ToDecimal(row["Exam17OralPracMax"].ToString() == "" ? "0" : row["Exam17OralPracMax"].ToString() == "null" ? "0" : row["Exam17OralPracMax"].ToString().ToUpper() == "NAA" ? "0" : row["Exam17OralPracMax"]) +
Convert.ToDecimal(row["Exam17maxPrac"].ToString() == "" ? "0" : row["Exam17maxPrac"].ToString() == "null" ? "0" : row["Exam17maxPrac"].ToString().ToUpper() == "NAA" ? "0" : row["Exam17maxPrac"]));
                    grd = Getgradeandpoints(Marks, MaxMarks, 0);
                    bussiness.Marks = Marks.ToString();
                    bussiness.grades = grd;
                    ilist.Add(bussiness);
                }
                HttpContext.Current.Session["dtgreensheetsub"] = dtmain;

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
            Reports_Greensheetsjunior dr = new Reports_Greensheetsjunior();
            DataTable dtadmission = (DataTable)HttpContext.Current.Session["dtgreensheetsub"];
            // operation.createhtml(dtadmission, "AdmissionReceiptRegister", "Admission Receipt Register");
            string address = operation.ExecuteScalar4Command(
            string.Format(@"select address from tblcompanymaster where Isselected=1"));
            //HttpContext.Current.Session["FileName"] = operation.createhtmlgreensheetprimary(dtadmission, "PrimaryGreensheet", "YEARLY MARKSHEET", BatchId, address, standard);
            HttpContext.Current.Session["FileName"] = dr.createhtmlgreensheetprimary_anj(dtadmission, "SecondaryGreensheet", "GREENSHEET(SUBJECT WISE)", semester, BatchId, address, standard, division, subjectcode);
        }
        catch (Exception)
        {
            throw;
        }

    }

    public string createhtmlgreensheetprimary_anj(DataTable dt, string FileName, string HearderName, string semester, string BatchId, string Address, string standard, string division, string subject)
    {
        if (!Directory.Exists(HttpContext.Current.Server.MapPath("../reportfiles/")))
            Directory.CreateDirectory(HttpContext.Current.Server.MapPath("../reportfiles/"));
        FileInfo ff = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/" + FileName));
        OperationClass operation = new OperationClass();
        StringBuilder sb = new StringBuilder();
        DataTable dtsubject = new DataTable();
        string sqlsubject1 = ""; string sqlsubject2 = ""; string sqlsubject = "";

        string schoolName = string.Format(@"select companyname from tblcompanymaster where isselected=1");
        string name = operation.ExecuteScalar4Command(schoolName);

        string yeara = string.Format(@"select acadmicyear from tblcompanymaster where isselected=1");
        string YEAR = operation.ExecuteScalar4Command(yeara);
        string todddate = DateTime.Now.ToString("dd/MM/yyyy");

        string schoolAddress = string.Format(@"select address from tblcompanymaster where isselected=1");
        string address = operation.ExecuteScalar4Command(schoolAddress);
        if (subject == "")
        {
            if (semester == "1")
            {

                sqlsubject = string.Format(@"select distinct subjectcode,title,sum( convert(int,replace(Maxmarks ,'NAA',' '))) from tblcoursemaster where semester in(1,3) and batchcode='{1}' and
class_name='{2}' and acadmic_year={3} group by subjectcode,title order by subjectcode", semester, BatchId, standard, Convert.ToInt32(HttpContext.Current.Session["Year"]));

            }
            else if (semester == "2")
            {

                sqlsubject = string.Format(@"select distinct subjectcode,title,sum( convert(int,replace(Maxmarks ,'NAA',' '))) from tblcoursemaster where semester in(4,2) and batchcode='{1}' and
class_name='{2}' and acadmic_year={3} group by subjectcode,title order by subjectcode", semester, BatchId, standard, Convert.ToInt32(HttpContext.Current.Session["Year"]));

            }
            else
            {
                sqlsubject = string.Format(@"select distinct subjectcode,title,sum( convert(int,replace(Maxmarks ,'NAA',' '))) from tblcoursemaster where semester={0} and batchcode='{1}' and
class_name='{2}' and acadmic_year={3} group by subjectcode,title order by subjectcode", semester, BatchId, standard, Convert.ToInt32(HttpContext.Current.Session["Year"]));

            }
        }
        else
        {
            if (semester == "1")
            {
                sqlsubject = string.Format(@"select distinct subjectcode,title,sum( convert(int,replace(Maxmarks ,'NAA',' '))) from tblcoursemaster where semester in(1,3) and batchcode='{1}' and 
class_name='{2}' and subjectcode like '%{3}%' and acadmic_year={4} group by subjectcode,title order by subjectcode", semester, BatchId, standard, subject, Convert.ToInt32(HttpContext.Current.Session["Year"]));

            }
            else if (semester == "2")
            {
                sqlsubject = string.Format(@"select distinct subjectcode,title,sum( convert(int,replace(Maxmarks ,'NAA',' '))) from tblcoursemaster where semester in(2,4) and batchcode='{1}' and 
class_name='{2}' and subjectcode like '%{3}%' and acadmic_year={4} group by subjectcode,title order by subjectcode", semester, BatchId, standard, subject, Convert.ToInt32(HttpContext.Current.Session["Year"]));

            }
            else
            {
                sqlsubject = string.Format(@"select distinct subjectcode,title,sum( convert(int,replace(Maxmarks ,'NAA',' '))) from tblcoursemaster where semester={0} and batchcode='{1}' and 
class_name='{2}' and subjectcode like '%{3}%' and acadmic_year={4} group by subjectcode,title order by subjectcode", semester, BatchId, standard, subject, Convert.ToInt32(HttpContext.Current.Session["Year"]));
            }
        }
        dtsubject = operation.GetTable4Command(sqlsubject);
        try
        {
            sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            if (dt.Rows.Count <= 65536)
            {
                //sb.Append("<div align='center' style='width:70%;'><table><tr><td colspan='6'>");
                //sb.Append("<img style='width:85px;height:85px;' src=\"" + MakeImageSrcData(HttpContext.Current.Server.MapPath("../images/Picture3.png")) + "\"/></td><td>");
                //sb.Append("<font style='font-size:15.0pt; font-family:algerian;'>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;" + Convert.ToString(dt.Rows[0]["SchoolName"]).ToUpper() + "</font></td></tr></table></div>");
                //sb.Append("<div align='center' style='width:105%;'><font style='font-size:9.0pt; font-family:arial;'>" + Convert.ToString(dt.Rows[0]["SchoolAddress"]).ToUpper() + "</font></div>");
                //sb.Append("<div align='center' style='width:100%;'><font style='font-size:14.0pt; font-family:arial;'><u>" + HearderName + "</u></font></div>");
                //if (subject == "")
                //    sb.Append("<div align='center' style='width:70%;'><font size='4px'>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; Std/Div.: " + Convert.ToString(dt.Rows[0]["Roman"]) + "/" + Convert.ToString(dt.Rows[0]["Division"]).ToUpper() + "\t\t YEAR: " + Convert.ToString(dt.Rows[0]["acadmicyear"]) + "\t\t</font></div>");
                //else
                //    sb.Append("<div align='center' style='width:70%;'><font size='4px'>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; Std/Div.: " + Convert.ToString(dt.Rows[0]["Roman"]) + "/" + Convert.ToString(dt.Rows[0]["Division"]).ToUpper() + "\t\t YEAR: " + Convert.ToString(dt.Rows[0]["acadmicyear"]) + "\t\t  Sub.: " + Convert.ToString(dtsubject.Rows[0]["title"]).ToUpper() + "</font></div>");

                sb.Append("<table cellSpacing='0' cellPadding='2' style='font-size:30.0pt; font-family:Lucida Fax; width:100%;'>");
                sb.Append("<tr>");
                sb.Append("<td rowspan='3' style='text-align:left; width:15%; display: table-header-group;' >");
                sb.Append("<img style='width:110px;height:85px;' src=\"" + MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/Picture3.png")) + "\"/></td>");
                sb.Append(@"<td style='font-family:Lucida Fax; font-size:14pt; text-align:center;'>
<span style='font-size:15.5pt;font-weight:bold;'>" + name + "<span style='list-style-type:none;display: list-item;font-family:Times New Roman;font-size:11pt;font-weight:bold;'>" + address + "</span></span></td>");
                sb.Append("<td rowspan='3' style='text-align:left; width:15%;' ></td>");
                sb.Append("</tr>");
                // sb.Append("<br/>");


                sb.Append("</table>");

                sb.Append("<center><font size='4px';family='calibri'><u>" + HearderName + "</u></font></center>");

                sb.Append("<center><font size='3.5px';family='arial'>STANDARD : " + Convert.ToString(dt.Rows[0]["Roman"]) + "&emsp;&emsp;&emsp;DIVISION:" + Convert.ToString(dt.Rows[0]["Division"]).ToUpper() + "&emsp;&emsp;&emsp;YEAR:" + YEAR + "&emsp;&emsp;&emsp;SUBJECT : " + Convert.ToString(dtsubject.Rows[0]["title"]).ToUpper() + "</font></center>");
                sb.Append("<font style='font-size:9.0pt; font-family:Calibri;'>");
                sb.Append("<Table border='1px' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:9.0pt; font-family:Calibri; background:white;'>");
                sb.Append("<tr>");
                sb.Append("<td rowspan='3' align='center' style='width:2%;'>SN</td><td rowspan='3' align='center' style='width:10%;'>NAME</td><td rowspan='3' align='center' style='width:10%;'>SUBJECT</td>");
                int termTotal1 = 0, termTotal2 = 0, ss2 = 0, prac2 = 0, unit2 = 0, total2 = 0, prj2 = 0, oral2 = 0, written2 = 0, ddo2 = 0, maxtotalb = 0, maxallsubject = 0, ss1 = 0, prac1 = 0, unit1 = 0, total1 = 0, prj1 = 0, oral1 = 0, written1 = 0, ddo1 = 0, maxtotal = 0, maxtotala = 0;
                decimal total = 0;
                int ddo11 = 0, ow11 = 0, pe11 = 0, ac11 = 0, pro11 = 0, tob11 = 0, hcw11 = 0, oth11 = 0, the11 = 0, op11 = 0, ddo22 = 0, ow22 = 0, pe22 = 0, ac22 = 0, pro22 = 0, tob22 = 0, hcw22 = 0, oth22 = 0, the22 = 0, op22 = 0;
                DataView dvV = null;
                int maxsem1 = 0;
                dvV = new DataView(dt, "Exam8DayObserv<>'' and Exam9OralWork<>'' and Exam10PractExeperience<>'' and Exam11Activity<>'' and Exam12Project<>'' and Exam13TxtOpenBk<>'' and Exam14HmClswrk<>'' and Exam15Others<>'' and Exam16Theory<>'' and Exam17OralPrac<>''", "", DataViewRowState.CurrentRows);
                if (semester == "1")
                    sb.Append("<tr><td  align='center' colspan='15' style='font-weight:bold;'>FIRST TERM</td>");
                else if (semester == "2")
                    sb.Append("<tr><td  align='center' colspan='15' style='font-weight:bold;'>SECOND TERM</td>");
                else if (semester == "3")
                    sb.Append("<tr><td  align='center' colspan='15' style='font-weight:bold;'>FIRST UNIT </td>");
                else if (semester == "4")
                    sb.Append("<tr><td  align='center' colspan='15' style='font-weight:bold;'>SECOND UNIT </td>");
                //sb.Append("<td rowspan='2'>Total</td><td rowspan='2'>Average</td><td rowspan='2'>Grade</td></tr>");
                sb.Append("<td rowspan='2'>Total</td><td rowspan='2'>Average</td></tr>");
                //sb.Append("<tr>");
                //sb.Append("<td align='center'>OW</td><td align='center' >PE</td><td align='center' >AC</td><td align='center' >PRO</td><td align='center' >TOB</td><td align='center' >HCW</td><td align='center' >UT</td><td align='center' >OTH</td><td align='center' >WRITTEN</td><td align='center' >ORAL</td><td align='center' >PRAC</td>");
                //sb.Append("<td>TOTAL(A)</td><td>TOTAL(B)</td><td>TOTAL(A+B)</td><td>GRADE</td>");
                //sb.Append("</tr>");

                sb.Append("<tr>");
                sb.Append("<td align='center'>DDO</td><td align='center' >OW</td><td align='center' >AP</td><td align='center' >PE</td><td align='center' >OBT</td><td align='center' >HCW</td><td align='center' >UT</td><td align='center' >EXAM</td><td align='center' >WRITTEN</td><td align='center' >ORAL</td><td align='center' >PRAC</td>");
                sb.Append("<td>TOTAL(A)</td><td>TOTAL(B)</td><td>TOTAL(A+B)</td><td>GRADE</td>");
                sb.Append("</tr>");


                DataTable dtfiler = dvV.ToTable(true, "Student_Code", "Name", "RollNumber");
                for (int y = 0; y < dtfiler.Rows.Count; y++)
                {
                    DataView dvdetails = new DataView(dt, "student_Code=" + Convert.ToString(dtfiler.Rows[y][0]), "", DataViewRowState.CurrentRows);
                    decimal maxTotal = 0, average = 0;
                    total = 0;
                    DataTable dtnew = dvdetails.ToTable(true);
                    if (dtnew != null && dtnew.Rows.Count > 0)
                    {
                        DataTable dtmaxMarks = new DataTable();
                        string sqlminmax = "";
                        maxallsubject = 0;
                        DataTable dtsubwisemew = new DataTable();

                        #region 1st marks
                        if (dtsubject != null && dtsubject.Rows.Count > 0)
                        {
                            for (int x = 0; x < dtsubject.Rows.Count; x++)
                            {
                                total = 0; total1 = 0; total2 = 0;
                                DataView dvsubjectwise = new DataView(dtnew, "subjecttitle='" + Convert.ToString(dtsubject.Rows[x][1]) + "'", "", DataViewRowState.CurrentRows);
                                sb.Append("<TR><Td align='center' style='width:2%;'>" + (y + 1).ToString() + "</Td>");
                                sb.Append("<Td align='left' style='width:4%;'>" + dtfiler.Rows[y]["Name"].ToString() + "</Td>");
                                sb.Append("<Td align='left' style='width:4%;'>" + Convert.ToString(dtsubject.Rows[x][1]) + "</Td>");
                                dtsubwisemew = dvsubjectwise.ToTable();
                                if (dtsubwisemew != null && dtsubwisemew.Rows.Count > 0)
                                {
                                    for (var m = 0; m < dtsubwisemew.Rows.Count; m++)
                                    {
                                        for (int i = 0; i <= 14; i++)
                                        {
                                            switch (i)
                                            {
                                                case 0:
                                                    sb.Append("<td align='center' style='width:2%;'>" + dtsubwisemew.Rows[m]["Exam8DayObserv"].ToString().ToUpper() + "</td> ");
                                                    total1 += Convert.ToInt32(dtsubwisemew.Rows[m]["Exam8DayObserv"].ToString() == "" ? "0" : dtsubwisemew.Rows[m]["Exam8DayObserv"].ToString() == "null" ? "0" : dtsubwisemew.Rows[m]["Exam8DayObserv"].ToString().ToLower() == "a" ? "0" : dtsubwisemew.Rows[m]["Exam8DayObserv"].ToString().ToLower() == "naa" ? "0" : dtsubwisemew.Rows[m]["Exam8DayObserv"].ToString());
                                                    total += Convert.ToDecimal(dtsubwisemew.Rows[m]["Exam8DayObserv"].ToString() == "" ? "0" : dtsubwisemew.Rows[m]["Exam8DayObserv"].ToString() == "null" ? "0" : dtsubwisemew.Rows[m]["Exam8DayObserv"].ToString().ToLower() == "a" ? "0" : dtsubwisemew.Rows[m]["Exam8DayObserv"].ToString().ToLower() == "naa" ? "0" : dtsubwisemew.Rows[m]["Exam8DayObserv"].ToString());
                                                    break;
                                                case 1:
                                                    sb.Append("<td align='center' style='width:2%;'>" + dtsubwisemew.Rows[m]["Exam9OralWork"].ToString().ToUpper() + "</td> ");
                                                    total += Convert.ToDecimal(dtsubwisemew.Rows[m]["Exam9OralWork"].ToString() == "" ? "0" : dtsubwisemew.Rows[m]["Exam9OralWork"].ToString() == "null" ? "0" : dtsubwisemew.Rows[m]["Exam9OralWork"].ToString().ToLower() == "a" ? "0" : dtsubwisemew.Rows[m]["Exam9OralWork"].ToString().ToLower() == "naa" ? "0" : dtsubwisemew.Rows[m]["Exam9OralWork"].ToString());
                                                    total1 += Convert.ToInt32(dtsubwisemew.Rows[m]["Exam9OralWork"].ToString() == "" ? "0" : dtsubwisemew.Rows[m]["Exam9OralWork"].ToString() == "null" ? "0" : dtsubwisemew.Rows[m]["Exam9OralWork"].ToString().ToLower() == "a" ? "0" : dtsubwisemew.Rows[m]["Exam9OralWork"].ToString().ToLower() == "naa" ? "0" : dtsubwisemew.Rows[m]["Exam9OralWork"].ToString());
                                                    break;
                                                case 2:
                                                    sb.Append("<td align='center' style='width:2%;'>" + dtsubwisemew.Rows[m]["Exam10PractExeperience"].ToString().ToUpper() + "</td> ");
                                                    total += Convert.ToDecimal(dtsubwisemew.Rows[m]["Exam10PractExeperience"].ToString() == "" ? "0" : dtsubwisemew.Rows[m]["Exam10PractExeperience"].ToString() == "null" ? "0" : dtsubwisemew.Rows[m]["Exam10PractExeperience"].ToString().ToLower() == "a" ? "0" : dtsubwisemew.Rows[m]["Exam10PractExeperience"].ToString().ToLower() == "naa" ? "0" : dtsubwisemew.Rows[m]["Exam10PractExeperience"].ToString());
                                                    total1 += Convert.ToInt32(dtsubwisemew.Rows[m]["Exam10PractExeperience"].ToString() == "" ? "0" : dtsubwisemew.Rows[m]["Exam10PractExeperience"].ToString() == "null" ? "0" : dtsubwisemew.Rows[m]["Exam10PractExeperience"].ToString().ToLower() == "a" ? "0" : dtsubwisemew.Rows[m]["Exam10PractExeperience"].ToString().ToLower() == "naa" ? "0" : dtsubwisemew.Rows[m]["Exam10PractExeperience"].ToString());
                                                    break;
                                                case 3:
                                                    sb.Append("<td align='center' style='width:2%;'>" + dtsubwisemew.Rows[m]["Exam11Activity"].ToString().ToUpper() + "</td> ");
                                                    total += Convert.ToDecimal(dtsubwisemew.Rows[m]["Exam11Activity"].ToString() == "" ? "0" : dtsubwisemew.Rows[m]["Exam11Activity"].ToString() == "null" ? "0" : dtsubwisemew.Rows[m]["Exam11Activity"].ToString().ToLower() == "a" ? "0" : dtsubwisemew.Rows[m]["Exam11Activity"].ToString().ToLower() == "naa" ? "0" : dtsubwisemew.Rows[m]["Exam11Activity"].ToString());
                                                    total1 += Convert.ToInt32(dtsubwisemew.Rows[m]["Exam11Activity"].ToString() == "" ? "0" : dtsubwisemew.Rows[m]["Exam11Activity"].ToString() == "null" ? "0" : dtsubwisemew.Rows[m]["Exam11Activity"].ToString().ToLower() == "a" ? "0" : dtsubwisemew.Rows[m]["Exam11Activity"].ToString().ToLower() == "naa" ? "0" : dtsubwisemew.Rows[m]["Exam11Activity"].ToString());
                                                    break;
                                                case 4:
                                                    sb.Append("<td align='center' style='width:2%;'>" + dtsubwisemew.Rows[m]["Exam12Project"].ToString().ToUpper() + "</td> ");
                                                    total += Convert.ToDecimal(dtsubwisemew.Rows[m]["Exam12Project"].ToString() == "" ? "0" : dtsubwisemew.Rows[m]["Exam12Project"].ToString() == "null" ? "0" : dtsubwisemew.Rows[m]["Exam12Project"].ToString().ToLower() == "a" ? "0" : dtsubwisemew.Rows[m]["Exam12Project"].ToString().ToLower() == "naa" ? "0" : dtsubwisemew.Rows[m]["Exam12Project"].ToString());
                                                    total1 += Convert.ToInt32(dtsubwisemew.Rows[m]["Exam12Project"].ToString() == "" ? "0" : dtsubwisemew.Rows[m]["Exam12Project"].ToString() == "null" ? "0" : dtsubwisemew.Rows[m]["Exam12Project"].ToString().ToLower() == "a" ? "0" : dtsubwisemew.Rows[m]["Exam12Project"].ToString().ToLower() == "naa" ? "0" : dtsubwisemew.Rows[m]["Exam12Project"].ToString());
                                                    break;
                                                case 5:
                                                    sb.Append("<td align='center' style='width:2%;'>" + dtsubwisemew.Rows[m]["Exam13TxtOpenBk"].ToString().ToUpper() + "</td> ");
                                                    total += Convert.ToDecimal(dtsubwisemew.Rows[m]["Exam13TxtOpenBk"].ToString() == "" ? "0" : dtsubwisemew.Rows[m]["Exam13TxtOpenBk"].ToString() == "null" ? "0" : dtsubwisemew.Rows[m]["Exam13TxtOpenBk"].ToString().ToLower() == "a" ? "0" : dtsubwisemew.Rows[m]["Exam13TxtOpenBk"].ToString().ToLower() == "naa" ? "0" : dtsubwisemew.Rows[m]["Exam13TxtOpenBk"].ToString());
                                                    total1 += Convert.ToInt32(dtsubwisemew.Rows[m]["Exam13TxtOpenBk"].ToString() == "" ? "0" : dtsubwisemew.Rows[m]["Exam13TxtOpenBk"].ToString() == "null" ? "0" : dtsubwisemew.Rows[m]["Exam13TxtOpenBk"].ToString().ToLower() == "a" ? "0" : dtsubwisemew.Rows[m]["Exam13TxtOpenBk"].ToString().ToLower() == "naa" ? "0" : dtsubwisemew.Rows[m]["Exam13TxtOpenBk"].ToString());
                                                    break;
                                                case 6:
                                                    sb.Append("<td align='center' style='width:2%;'>" + dtsubwisemew.Rows[m]["Exam14HmClswrk"].ToString().ToUpper() + "</td> ");
                                                    total1 += Convert.ToInt32(dtsubwisemew.Rows[m]["Exam14HmClswrk"].ToString() == "" ? "0" : dtsubwisemew.Rows[m]["Exam14HmClswrk"].ToString() == "null" ? "0" : dtsubwisemew.Rows[m]["Exam14HmClswrk"].ToString().ToLower() == "a" ? "0" : dtsubwisemew.Rows[m]["Exam14HmClswrk"].ToString().ToLower() == "naa" ? "0" : dtsubwisemew.Rows[m]["Exam14HmClswrk"].ToString());
                                                    total += Convert.ToDecimal(dtsubwisemew.Rows[m]["Exam14HmClswrk"].ToString() == "" ? "0" : dtsubwisemew.Rows[m]["Exam14HmClswrk"].ToString() == "null" ? "0" : dtsubwisemew.Rows[m]["Exam14HmClswrk"].ToString().ToLower() == "a" ? "0" : dtsubwisemew.Rows[m]["Exam14HmClswrk"].ToString().ToLower() == "naa" ? "0" : dtsubwisemew.Rows[m]["Exam14HmClswrk"].ToString());
                                                    break;
                                                case 7:
                                                    sb.Append("<td align='center' style='width:2%;'>" + dtsubwisemew.Rows[m]["Exam15Others"].ToString().ToUpper() + "</td> ");
                                                    total += Convert.ToDecimal(dtsubwisemew.Rows[m]["Exam15Others"].ToString() == "" ? "0" : dtsubwisemew.Rows[m]["Exam15Others"].ToString() == "null" ? "0" : dtsubwisemew.Rows[m]["Exam15Others"].ToString().ToLower() == "a" ? "0" : dtsubwisemew.Rows[m]["Exam15Others"].ToString().ToLower() == "naa" ? "0" : dtsubwisemew.Rows[m]["Exam15Others"].ToString());
                                                    total1 += Convert.ToInt32(dtsubwisemew.Rows[m]["Exam15Others"].ToString() == "" ? "0" : dtsubwisemew.Rows[m]["Exam15Others"].ToString() == "null" ? "0" : dtsubwisemew.Rows[m]["Exam15Others"].ToString().ToLower() == "a" ? "0" : dtsubwisemew.Rows[m]["Exam15Others"].ToString().ToLower() == "naa" ? "0" : dtsubwisemew.Rows[m]["Exam15Others"].ToString());
                                                    break;
                                                case 8:
                                                    sb.Append("<td align='center' style='width:2%;'>" + dtsubwisemew.Rows[m]["Exam16Theory"].ToString().ToUpper() + "</td> ");
                                                    total += Convert.ToDecimal(dtsubwisemew.Rows[m]["Exam16Theory"].ToString() == "" ? "0" : dtsubwisemew.Rows[m]["Exam16Theory"].ToString() == "null" ? "0" : dtsubwisemew.Rows[m]["Exam16Theory"].ToString().ToLower() == "a" ? "0" : dtsubwisemew.Rows[m]["Exam16Theory"].ToString().ToLower() == "naa" ? "0" : dtsubwisemew.Rows[m]["Exam16Theory"].ToString());
                                                    total2 += Convert.ToInt32(dtsubwisemew.Rows[m]["Exam16Theory"].ToString() == "" ? "0" : dtsubwisemew.Rows[m]["Exam16Theory"].ToString() == "null" ? "0" : dtsubwisemew.Rows[m]["Exam16Theory"].ToString().ToLower() == "a" ? "0" : dtsubwisemew.Rows[m]["Exam16Theory"].ToString().ToLower() == "naa" ? "0" : dtsubwisemew.Rows[m]["Exam16Theory"].ToString());
                                                    break;
                                                case 9:
                                                    sb.Append("<td align='center' style='width:2%;'>" + dtsubwisemew.Rows[m]["Exam17OralPrac"].ToString().ToUpper() + "</td> ");
                                                    total2 += Convert.ToInt32(dtsubwisemew.Rows[m]["Exam17OralPrac"].ToString() == "" ? "0" : dtsubwisemew.Rows[m]["Exam17OralPrac"].ToString() == "null" ? "0" : dtsubwisemew.Rows[m]["Exam17OralPrac"].ToString().ToLower() == "a" ? "0" : dtsubwisemew.Rows[m]["Exam17OralPrac"].ToString().ToLower() == "naa" ? "0" : dtsubwisemew.Rows[m]["Exam17OralPrac"].ToString());
                                                    total += Convert.ToDecimal(dtsubwisemew.Rows[m]["Exam17OralPrac"].ToString() == "" ? "0" : dtsubwisemew.Rows[m]["Exam17OralPrac"].ToString() == "null" ? "0" : dtsubwisemew.Rows[m]["Exam17OralPrac"].ToString().ToLower() == "a" ? "0" : dtsubwisemew.Rows[m]["Exam17OralPrac"].ToString().ToLower() == "naa" ? "0" : dtsubwisemew.Rows[m]["Exam17OralPrac"].ToString());
                                                    break;
                                                case 10:
                                                    sb.Append("<td align='center' style='width:2%;'>" + dtsubwisemew.Rows[m]["Exam17Prac"].ToString().ToUpper() + "</td> ");
                                                    total2 += Convert.ToInt32(dtsubwisemew.Rows[m]["Exam17Prac"].ToString() == "" ? "0" : dtsubwisemew.Rows[m]["Exam17Prac"].ToString() == "null" ? "0" : dtsubwisemew.Rows[m]["Exam17Prac"].ToString().ToLower() == "a" ? "0" : dtsubwisemew.Rows[m]["Exam17Prac"].ToString().ToLower() == "naa" ? "0" : dtsubwisemew.Rows[m]["Exam17Prac"].ToString());
                                                    total += Convert.ToDecimal(dtsubwisemew.Rows[m]["Exam17Prac"].ToString() == "" ? "0" : dtsubwisemew.Rows[m]["Exam17Prac"].ToString() == "null" ? "0" : dtsubwisemew.Rows[m]["Exam17Prac"].ToString().ToLower() == "a" ? "0" : dtsubwisemew.Rows[m]["Exam17Prac"].ToString().ToLower() == "naa" ? "0" : dtsubwisemew.Rows[m]["Exam17Prac"].ToString());
                                                    break;
                                                case 11:
                                                    if (total1.ToString() != "")
                                                        sb.Append("<td align='center' style='width:2%;'>" + total1 + "</td> ");
                                                    else
                                                        sb.Append("<td align='center' style='width:2%;'>-</td> ");
                                                    break;
                                                case 12:
                                                    if (total2.ToString() != "")
                                                        sb.Append("<td align='center' style='width:2%;'>" + total2 + "</td> ");
                                                    else
                                                        sb.Append("<td align='center' style='width:2%;'>-</td> ");
                                                    break;
                                                case 13:
                                                    maxallsubject += Convert.ToInt32(total);
                                                    if (total.ToString() != "")
                                                        sb.Append("<td align='center' style='width:2%;'>" + total + "</td> ");
                                                    else
                                                        sb.Append("<td align='center' style='width:2%;'>-</td> ");
                                                    break;
                                                case 14:
                                                    maxtotal = Convert.ToInt32(dtsubject.Rows[x][2]);
                                                    string grd = Getgradepoints(total, maxtotal, 0);
                                                    if (grd != "")
                                                        sb.Append("<td align='center' style='width:2%;'>" + grd + "</td> ");
                                                    else
                                                        sb.Append("<td align='center' style='width:2%;'>&nbsp;</td> ");
                                                    break;
                                                //case 15:
                                                //    sb.Append("<td align='center' style='width:2%;'>" + total+ "</td> ");
                                                //    break;
                                            }//switch
                                        }//for i
                                    }//for dtsubwisemew 
                                }//if dtsubwisemew null
                                else
                                {
                                    for (int i = 0; i <= 14; i++)
                                        sb.Append("<td align='center' style='width:2%;'>-</td>");
                                    sb.Append("</tr>");
                                }
                                sb.Append("<Td align='center' style='width:2%;'>" + maxallsubject + "</Td>");
                                average = maxallsubject / 2;
                                sb.Append("<Td align='center' style='width:2%;'>" + average + "</Td>");
                                maxsem1 = Convert.ToInt32(dtsubject.Rows[x][2]);
                                //string grdD = Getgradepoints(maxallsubject, maxsem1, 0);
                                //if (grdD != "")
                                //    sb.Append("<Td align='center' style='width:2%;'>" + grdD + "</Td>");
                                //else
                                //    sb.Append("<Td align='center' style='width:2%;'>&nbsp;</Td>");
                                sb.Append("</tr>");
                            }//for
                        }//if    
                        #endregion
                    }// if dtnew null
                }// for (int y = 0; y < dtfiler.Rows.Count; y++)
            }// if (dt.Rows.Count <= 65536)
            sb.Append("</Table>");
            sb.Append("</font>");
            StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + FileName + ".html", false);
            sw.WriteLine(sb);
            //StreamWriter sw1 = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + FileName + ".xls", false);
            //sw1.WriteLine(sb);
            sw.Close();
            sb = null;
        }
        catch (Exception e)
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
            string selectstatment = string.Format(@"select BatchId,batchCode from tblbatchcodemaster where ltrim(rtrim(batchcode)) like '{1}%' and acadmic_year={0} and ltrim(rtrim(batchcode)) not like 'pre%' and ltrim(rtrim(batchcode)) not like 'seco%'", Convert.ToInt32(HttpContext.Current.Session["Year"]), BatchCode.Trim());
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
    public string DownloadSecondaryGreensheet_original(string HeaderName)
    {
        string id0 = Request.QueryString[0];
        string id1 = Request.QueryString[1];
        string semester = Request.QueryString[2];
        string BatchId = Request.QueryString[3];
        string standard = Request.QueryString[4];
        string division = Request.QueryString[5];
        string subject = "";
        DataTable dtsubject = new DataTable();
        if (Request.QueryString[6] == "")
            subject = "";
        else
            subject = Request.QueryString[6];
        
        OperationClass operation = new OperationClass();
        string address = operation.ExecuteScalar4Command(string.Format(@"select address from tblcompanymaster where Isselected=1"));
        DataTable dt = (DataTable)HttpContext.Current.Session["dtgreensheetsub"];
        HttpContext context = HttpContext.Current;
        context.Response.Clear();
        context.Response.ClearContent();
        context.Response.ClearHeaders();
        context.Response.Buffer = true;
        context.Response.ContentType = "application/vnd.ms-excel";
        context.Response.Write("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
        context.Response.AddHeader("content-disposition", "attachment;filename=SecondaryGreensheet.xls");
        context.Response.ContentEncoding = Encoding.UTF8;
        context.Response.Charset = "";
        context.Response.Write("<BR>");
        DataTable dtsubjecSem1 = new DataTable();
        string sqlsubject = "";
        if (subject == "")
            sqlsubject = string.Format(@"select distinct subjectcode,title,sum(convert(int,replace(maxmarks,'NAA',''))) from tblcoursemaster where semester={0} and upper(Batchcode)='{1}' and 
class_name='{2}' and acadmic_year={3} group by subjectcode,title order by subjectcode", semester, BatchId.ToUpper(), standard, Convert.ToInt32(HttpContext.Current.Session["Year"]));
        else
            sqlsubject = string.Format(@"select distinct subjectcode,title,sum(convert(int,replace(maxmarks,'NAA',''))) from tblcoursemaster where semester={0} and upper(Batchcode)='{1}' and 
class_name='{2}' and title like '%{3}%' and acadmic_year={4} group by subjectcode,title order by subjectcode", semester, BatchId.ToUpper(), standard, subject, Convert.ToInt32(HttpContext.Current.Session["Year"]));
        dtsubjecSem1 = operation.GetTable4Command(sqlsubject);
        dtsubject = operation.GetTable4Command(sqlsubject);

        try
        {
            context.Response.Write("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            if (dt.Rows.Count <= 65536)
            {
                string dataLogo = "";
                context.Response.Write("<div align='center' style='width:100%;'><table border='1'><tr>");
                string path = HttpContext.Current.Server.MapPath("../Images/Picture3.png");
                //using (FileStream fs = new FileStream(path, FileMode.Open))
                //{
                //    byte[] byt = new byte[fs.Length];
                //    fs.Read(byt, 0, (int)fs.Length);
                //    dataLogo = HexEncoding.ToString(byt);
                //}
              //  context.Response.Write("<img style='width:100px;height:100px;' src=\"" + operation.MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/Picture3.png")) + "\"/>");
                //context.Response.Write("<img style='width:50px;height:50px;' src='../images/ht.jpg' />");
                context.Response.Write("<td colspan='20' align='center'><font style='color:blue;font-size:15.0pt;  font-family:algerian;'><b>");
                context.Response.Write(Convert.ToString(dt.Rows[0]["SchoolName"]).ToUpper() + "</b></font></td></tr></table></div>");
                context.Response.Write("<div align='center' style='width:100%;'><font style='font-size:9.0pt; font-family:arial;'>" + Convert.ToString(dt.Rows[0]["SchoolAddress"]).ToUpper() + "</font></div>");
                context.Response.Write("<div align='center' style='color:red;width:100%;'><font style='font-size:14.0pt; font-family:arial;'><u>" + HeaderName + "</u></font></div>");
                if (subject == "")
                    context.Response.Write("<div align='center' style='width:100%;'><font size='4px'> Std/Div.: " + Convert.ToString(dt.Rows[0]["Roman"]) + "/" + Convert.ToString(dt.Rows[0]["Division"]).ToUpper() + "\t\t YEAR: " + Convert.ToString(dt.Rows[0]["acadmicyear"]) + "\t\t</font></div>");
                else
                    context.Response.Write("<div align='center' style='width:100%;'><font size='4px'> Std/Div.: " + Convert.ToString(dt.Rows[0]["Roman"]) + "/" + Convert.ToString(dt.Rows[0]["Division"]).ToUpper() + "\t\t YEAR: " + Convert.ToString(dt.Rows[0]["acadmicyear"]) + "\t\t  Sub.: " + Convert.ToString(dt.Rows[0]["subjecttitle"]).ToUpper() + "</font></div>");
                context.Response.Write("<font style='font-size:9.0pt; font-family:Calibri;'>");
                context.Response.Write("<Table border='1px' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:11.0pt; font-family:Calibri; background:white;'>");
                context.Response.Write("<tr>");
                context.Response.Write("<td rowspan='3' align='center' style='width:2%;'>SN</td><td rowspan='3' align='center' style='width:10%;'>NAME</td><td rowspan='3' align='center' style='width:10%;'>SUBJECT</td>");
                int termTotal1 = 0, termTotal2 = 0, ss2 = 0, prac2 = 0, unit2 = 0, total2 = 0, prj2 = 0, oral2 = 0, written2 = 0, ddo2 = 0, maxtotalb = 0, maxallsubject = 0, ss1 = 0, prac1 = 0, unit1 = 0, total1 = 0, prj1 = 0, oral1 = 0, written1 = 0, ddo1 = 0, maxtotal = 0, maxtotala = 0;
                decimal total = 0;
                int ddo11 = 0, ow11 = 0, pe11 = 0, ac11 = 0, pro11 = 0, tob11 = 0, hcw11 = 0, oth11 = 0, the11 = 0, op11 = 0, ddo22 = 0, ow22 = 0, pe22 = 0, ac22 = 0, pro22 = 0, tob22 = 0, hcw22 = 0, oth22 = 0, the22 = 0, op22 = 0;
                DataView dvV = null;
                int maxsem1 = 0;
                dvV = new DataView(dt, "Exam8DayObserv<>'' and Exam9OralWork<>'' and Exam10PractExeperience<>'' and Exam11Activity<>'' and Exam12Project<>'' and Exam13TxtOpenBk<>'' and Exam14HmClswrk<>'' and Exam15Others<>'' and Exam16Theory<>'' and Exam17OralPrac<>''", "", DataViewRowState.CurrentRows);
                if (semester == "1")
                    context.Response.Write("<tr><td  align='center' colspan='15' style='font-weight:bold;'>FIRST SEMESTER</td>");
                else if (semester == "2")
                    context.Response.Write("<tr><td  align='center' colspan='15' style='font-weight:bold;'>SECOND SEMESTER</td>");
                else if (semester == "3")
                    context.Response.Write("<tr><td  align='center' colspan='15' style='font-weight:bold;'>FIRST UNIT TEST</td>");
                else if (semester == "4")
                    context.Response.Write("<tr><td  align='center' colspan='15' style='font-weight:bold;'>SECOND UNIT TEST</td>");
                //sb.Append("<td rowspan='2'>Total</td><td rowspan='2'>Average</td><td rowspan='2'>Grade</td></tr>");
                context.Response.Write("<td rowspan='2'>Total</td><td rowspan='2'>Average</td></tr>");
                //sb.Append("<tr>");
                //sb.Append("<td align='center'>OW</td><td align='center' >PE</td><td align='center' >AC</td><td align='center' >PRO</td><td align='center' >TOB</td><td align='center' >HCW</td><td align='center' >UT</td><td align='center' >OTH</td><td align='center' >WRITTEN</td><td align='center' >ORAL</td><td align='center' >PRAC</td>");
                //sb.Append("<td>TOTAL(A)</td><td>TOTAL(B)</td><td>TOTAL(A+B)</td><td>GRADE</td>");
                //sb.Append("</tr>");

                context.Response.Write("<tr>");
                context.Response.Write("<td align='center'>DDO</td><td align='center' >OW</td><td align='center' >AP</td><td align='center' >PE</td><td align='center' >OBT</td><td align='center' >HCW</td><td align='center' >UT</td><td align='center' >EXAM</td><td align='center' >WRITTEN</td><td align='center' >ORAL</td><td align='center' >PRAC</td>");
                context.Response.Write("<td>TOTAL(A)</td><td>TOTAL(B)</td><td>TOTAL(A+B)</td><td>GRADE</td>");
                context.Response.Write("</tr>");


                DataTable dtfiler = dvV.ToTable(true, "Student_Code", "Name", "RollNumber");
                for (int y = 0; y < dtfiler.Rows.Count; y++)
                {
                    DataView dvdetails = new DataView(dt, "student_Code=" + Convert.ToString(dtfiler.Rows[y][0]), "", DataViewRowState.CurrentRows);
                    decimal maxTotal = 0, average = 0;
                    total = 0;
                    DataTable dtnew = dvdetails.ToTable(true);
                    if (dtnew != null && dtnew.Rows.Count > 0)
                    {
                        DataTable dtmaxMarks = new DataTable();
                        string sqlminmax = "";
                        maxallsubject = 0;
                        DataTable dtsubwisemew = new DataTable();

                        #region 1st marks
                        if (dtsubject != null && dtsubject.Rows.Count > 0)
                        {
                            for (int x = 0; x < dtsubject.Rows.Count; x++)
                            {
                                total = 0; total1 = 0; total2 = 0;
                                DataView dvsubjectwise = new DataView(dtnew, "subjecttitle='" + Convert.ToString(dtsubject.Rows[x][1]) + "'", "", DataViewRowState.CurrentRows);
                                context.Response.Write("<TR><Td align='center' style='width:2%;'>" + (y + 1).ToString() + "</Td>");
                                context.Response.Write("<Td align='left' style='width:4%;'>" + dtfiler.Rows[y]["Name"].ToString() + "</Td>");
                                context.Response.Write("<Td align='left' style='width:4%;'>" + Convert.ToString(dtsubject.Rows[x][1]) + "</Td>");
                                dtsubwisemew = dvsubjectwise.ToTable();
                                if (dtsubwisemew != null && dtsubwisemew.Rows.Count > 0)
                                {
                                    for (var m = 0; m < dtsubwisemew.Rows.Count; m++)
                                    {
                                        for (int i = 0; i <= 14; i++)
                                        {
                                            switch (i)
                                            {
                                                case 0:
                                                    context.Response.Write("<td align='center' style='width:2%;'>" + dtsubwisemew.Rows[m]["Exam8DayObserv"].ToString().ToUpper() + "</td> ");
                                                    total1 += Convert.ToInt32(dtsubwisemew.Rows[m]["Exam8DayObserv"].ToString() == "" ? "0" : dtsubwisemew.Rows[m]["Exam8DayObserv"].ToString() == "null" ? "0" : dtsubwisemew.Rows[m]["Exam8DayObserv"].ToString().ToLower() == "a" ? "0" : dtsubwisemew.Rows[m]["Exam8DayObserv"].ToString().ToLower() == "naa" ? "0" : dtsubwisemew.Rows[m]["Exam8DayObserv"].ToString());
                                                    total += Convert.ToDecimal(dtsubwisemew.Rows[m]["Exam8DayObserv"].ToString() == "" ? "0" : dtsubwisemew.Rows[m]["Exam8DayObserv"].ToString() == "null" ? "0" : dtsubwisemew.Rows[m]["Exam8DayObserv"].ToString().ToLower() == "a" ? "0" : dtsubwisemew.Rows[m]["Exam8DayObserv"].ToString().ToLower() == "naa" ? "0" : dtsubwisemew.Rows[m]["Exam8DayObserv"].ToString());
                                                    break;
                                                case 1:
                                                    context.Response.Write("<td align='center' style='width:2%;'>" + dtsubwisemew.Rows[m]["Exam9OralWork"].ToString().ToUpper() + "</td> ");
                                                    total += Convert.ToDecimal(dtsubwisemew.Rows[m]["Exam9OralWork"].ToString() == "" ? "0" : dtsubwisemew.Rows[m]["Exam9OralWork"].ToString() == "null" ? "0" : dtsubwisemew.Rows[m]["Exam9OralWork"].ToString().ToLower() == "a" ? "0" : dtsubwisemew.Rows[m]["Exam9OralWork"].ToString().ToLower() == "naa" ? "0" : dtsubwisemew.Rows[m]["Exam9OralWork"].ToString());
                                                    total1 += Convert.ToInt32(dtsubwisemew.Rows[m]["Exam9OralWork"].ToString() == "" ? "0" : dtsubwisemew.Rows[m]["Exam9OralWork"].ToString() == "null" ? "0" : dtsubwisemew.Rows[m]["Exam9OralWork"].ToString().ToLower() == "a" ? "0" : dtsubwisemew.Rows[m]["Exam9OralWork"].ToString().ToLower() == "naa" ? "0" : dtsubwisemew.Rows[m]["Exam9OralWork"].ToString());
                                                    break;
                                                case 2:
                                                    context.Response.Write("<td align='center' style='width:2%;'>" + dtsubwisemew.Rows[m]["Exam10PractExeperience"].ToString().ToUpper() + "</td> ");
                                                    total += Convert.ToDecimal(dtsubwisemew.Rows[m]["Exam10PractExeperience"].ToString() == "" ? "0" : dtsubwisemew.Rows[m]["Exam10PractExeperience"].ToString() == "null" ? "0" : dtsubwisemew.Rows[m]["Exam10PractExeperience"].ToString().ToLower() == "a" ? "0" : dtsubwisemew.Rows[m]["Exam10PractExeperience"].ToString().ToLower() == "naa" ? "0" : dtsubwisemew.Rows[m]["Exam10PractExeperience"].ToString());
                                                    total1 += Convert.ToInt32(dtsubwisemew.Rows[m]["Exam10PractExeperience"].ToString() == "" ? "0" : dtsubwisemew.Rows[m]["Exam10PractExeperience"].ToString() == "null" ? "0" : dtsubwisemew.Rows[m]["Exam10PractExeperience"].ToString().ToLower() == "a" ? "0" : dtsubwisemew.Rows[m]["Exam10PractExeperience"].ToString().ToLower() == "naa" ? "0" : dtsubwisemew.Rows[m]["Exam10PractExeperience"].ToString());
                                                    break;
                                                case 3:
                                                    context.Response.Write("<td align='center' style='width:2%;'>" + dtsubwisemew.Rows[m]["Exam11Activity"].ToString().ToUpper() + "</td> ");
                                                    total += Convert.ToDecimal(dtsubwisemew.Rows[m]["Exam11Activity"].ToString() == "" ? "0" : dtsubwisemew.Rows[m]["Exam11Activity"].ToString() == "null" ? "0" : dtsubwisemew.Rows[m]["Exam11Activity"].ToString().ToLower() == "a" ? "0" : dtsubwisemew.Rows[m]["Exam11Activity"].ToString().ToLower() == "naa" ? "0" : dtsubwisemew.Rows[m]["Exam11Activity"].ToString());
                                                    total1 += Convert.ToInt32(dtsubwisemew.Rows[m]["Exam11Activity"].ToString() == "" ? "0" : dtsubwisemew.Rows[m]["Exam11Activity"].ToString() == "null" ? "0" : dtsubwisemew.Rows[m]["Exam11Activity"].ToString().ToLower() == "a" ? "0" : dtsubwisemew.Rows[m]["Exam11Activity"].ToString().ToLower() == "naa" ? "0" : dtsubwisemew.Rows[m]["Exam11Activity"].ToString());
                                                    break;
                                                case 4:
                                                    context.Response.Write("<td align='center' style='width:2%;'>" + dtsubwisemew.Rows[m]["Exam12Project"].ToString().ToUpper() + "</td> ");
                                                    total += Convert.ToDecimal(dtsubwisemew.Rows[m]["Exam12Project"].ToString() == "" ? "0" : dtsubwisemew.Rows[m]["Exam12Project"].ToString() == "null" ? "0" : dtsubwisemew.Rows[m]["Exam12Project"].ToString().ToLower() == "a" ? "0" : dtsubwisemew.Rows[m]["Exam12Project"].ToString().ToLower() == "naa" ? "0" : dtsubwisemew.Rows[m]["Exam12Project"].ToString());
                                                    total1 += Convert.ToInt32(dtsubwisemew.Rows[m]["Exam12Project"].ToString() == "" ? "0" : dtsubwisemew.Rows[m]["Exam12Project"].ToString() == "null" ? "0" : dtsubwisemew.Rows[m]["Exam12Project"].ToString().ToLower() == "a" ? "0" : dtsubwisemew.Rows[m]["Exam12Project"].ToString().ToLower() == "naa" ? "0" : dtsubwisemew.Rows[m]["Exam12Project"].ToString());
                                                    break;
                                                case 5:
                                                    context.Response.Write("<td align='center' style='width:2%;'>" + dtsubwisemew.Rows[m]["Exam13TxtOpenBk"].ToString().ToUpper() + "</td> ");
                                                    total += Convert.ToDecimal(dtsubwisemew.Rows[m]["Exam13TxtOpenBk"].ToString() == "" ? "0" : dtsubwisemew.Rows[m]["Exam13TxtOpenBk"].ToString() == "null" ? "0" : dtsubwisemew.Rows[m]["Exam13TxtOpenBk"].ToString().ToLower() == "a" ? "0" : dtsubwisemew.Rows[m]["Exam13TxtOpenBk"].ToString().ToLower() == "naa" ? "0" : dtsubwisemew.Rows[m]["Exam13TxtOpenBk"].ToString());
                                                    total1 += Convert.ToInt32(dtsubwisemew.Rows[m]["Exam13TxtOpenBk"].ToString() == "" ? "0" : dtsubwisemew.Rows[m]["Exam13TxtOpenBk"].ToString() == "null" ? "0" : dtsubwisemew.Rows[m]["Exam13TxtOpenBk"].ToString().ToLower() == "a" ? "0" : dtsubwisemew.Rows[m]["Exam13TxtOpenBk"].ToString().ToLower() == "naa" ? "0" : dtsubwisemew.Rows[m]["Exam13TxtOpenBk"].ToString());
                                                    break;
                                                case 6:
                                                    context.Response.Write("<td align='center' style='width:2%;'>" + dtsubwisemew.Rows[m]["Exam14HmClswrk"].ToString().ToUpper() + "</td> ");
                                                    total1 += Convert.ToInt32(dtsubwisemew.Rows[m]["Exam14HmClswrk"].ToString() == "" ? "0" : dtsubwisemew.Rows[m]["Exam14HmClswrk"].ToString() == "null" ? "0" : dtsubwisemew.Rows[m]["Exam14HmClswrk"].ToString().ToLower() == "a" ? "0" : dtsubwisemew.Rows[m]["Exam14HmClswrk"].ToString().ToLower() == "naa" ? "0" : dtsubwisemew.Rows[m]["Exam14HmClswrk"].ToString());
                                                    total += Convert.ToDecimal(dtsubwisemew.Rows[m]["Exam14HmClswrk"].ToString() == "" ? "0" : dtsubwisemew.Rows[m]["Exam14HmClswrk"].ToString() == "null" ? "0" : dtsubwisemew.Rows[m]["Exam14HmClswrk"].ToString().ToLower() == "a" ? "0" : dtsubwisemew.Rows[m]["Exam14HmClswrk"].ToString().ToLower() == "naa" ? "0" : dtsubwisemew.Rows[m]["Exam14HmClswrk"].ToString());
                                                    break;
                                                case 7:
                                                    context.Response.Write("<td align='center' style='width:2%;'>" + dtsubwisemew.Rows[m]["Exam15Others"].ToString().ToUpper() + "</td> ");
                                                    total += Convert.ToDecimal(dtsubwisemew.Rows[m]["Exam15Others"].ToString() == "" ? "0" : dtsubwisemew.Rows[m]["Exam15Others"].ToString() == "null" ? "0" : dtsubwisemew.Rows[m]["Exam15Others"].ToString().ToLower() == "a" ? "0" : dtsubwisemew.Rows[m]["Exam15Others"].ToString().ToLower() == "naa" ? "0" : dtsubwisemew.Rows[m]["Exam15Others"].ToString());
                                                    total1 += Convert.ToInt32(dtsubwisemew.Rows[m]["Exam15Others"].ToString() == "" ? "0" : dtsubwisemew.Rows[m]["Exam15Others"].ToString() == "null" ? "0" : dtsubwisemew.Rows[m]["Exam15Others"].ToString().ToLower() == "a" ? "0" : dtsubwisemew.Rows[m]["Exam15Others"].ToString().ToLower() == "naa" ? "0" : dtsubwisemew.Rows[m]["Exam15Others"].ToString());
                                                    break;
                                                case 8:
                                                    context.Response.Write("<td align='center' style='width:2%;'>" + dtsubwisemew.Rows[m]["Exam16Theory"].ToString().ToUpper() + "</td> ");
                                                    total += Convert.ToDecimal(dtsubwisemew.Rows[m]["Exam16Theory"].ToString() == "" ? "0" : dtsubwisemew.Rows[m]["Exam16Theory"].ToString() == "null" ? "0" : dtsubwisemew.Rows[m]["Exam16Theory"].ToString().ToLower() == "a" ? "0" : dtsubwisemew.Rows[m]["Exam16Theory"].ToString().ToLower() == "naa" ? "0" : dtsubwisemew.Rows[m]["Exam16Theory"].ToString());
                                                    total2 += Convert.ToInt32(dtsubwisemew.Rows[m]["Exam16Theory"].ToString() == "" ? "0" : dtsubwisemew.Rows[m]["Exam16Theory"].ToString() == "null" ? "0" : dtsubwisemew.Rows[m]["Exam16Theory"].ToString().ToLower() == "a" ? "0" : dtsubwisemew.Rows[m]["Exam16Theory"].ToString().ToLower() == "naa" ? "0" : dtsubwisemew.Rows[m]["Exam16Theory"].ToString());
                                                    break;
                                                case 9:
                                                    context.Response.Write("<td align='center' style='width:2%;'>" + dtsubwisemew.Rows[m]["Exam17OralPrac"].ToString().ToUpper() + "</td> ");
                                                    total2 += Convert.ToInt32(dtsubwisemew.Rows[m]["Exam17OralPrac"].ToString() == "" ? "0" : dtsubwisemew.Rows[m]["Exam17OralPrac"].ToString() == "null" ? "0" : dtsubwisemew.Rows[m]["Exam17OralPrac"].ToString().ToLower() == "a" ? "0" : dtsubwisemew.Rows[m]["Exam17OralPrac"].ToString().ToLower() == "naa" ? "0" : dtsubwisemew.Rows[m]["Exam17OralPrac"].ToString());
                                                    total += Convert.ToDecimal(dtsubwisemew.Rows[m]["Exam17OralPrac"].ToString() == "" ? "0" : dtsubwisemew.Rows[m]["Exam17OralPrac"].ToString() == "null" ? "0" : dtsubwisemew.Rows[m]["Exam17OralPrac"].ToString().ToLower() == "a" ? "0" : dtsubwisemew.Rows[m]["Exam17OralPrac"].ToString().ToLower() == "naa" ? "0" : dtsubwisemew.Rows[m]["Exam17OralPrac"].ToString());
                                                    break;
                                                case 10:
                                                    context.Response.Write("<td align='center' style='width:2%;'>" + dtsubwisemew.Rows[m]["Exam17Prac"].ToString().ToUpper() + "</td> ");
                                                    total2 += Convert.ToInt32(dtsubwisemew.Rows[m]["Exam17Prac"].ToString() == "" ? "0" : dtsubwisemew.Rows[m]["Exam17Prac"].ToString() == "null" ? "0" : dtsubwisemew.Rows[m]["Exam17Prac"].ToString().ToLower() == "a" ? "0" : dtsubwisemew.Rows[m]["Exam17Prac"].ToString().ToLower() == "naa" ? "0" : dtsubwisemew.Rows[m]["Exam17Prac"].ToString());
                                                    total += Convert.ToDecimal(dtsubwisemew.Rows[m]["Exam17Prac"].ToString() == "" ? "0" : dtsubwisemew.Rows[m]["Exam17Prac"].ToString() == "null" ? "0" : dtsubwisemew.Rows[m]["Exam17Prac"].ToString().ToLower() == "a" ? "0" : dtsubwisemew.Rows[m]["Exam17Prac"].ToString().ToLower() == "naa" ? "0" : dtsubwisemew.Rows[m]["Exam17Prac"].ToString());
                                                    break;
                                                case 11:
                                                    if (total1.ToString() != "")
                                                        context.Response.Write("<td align='center' style='width:2%;'>" + total1 + "</td> ");
                                                    else
                                                        context.Response.Write("<td align='center' style='width:2%;'>-</td> ");
                                                    break;
                                                case 12:
                                                    if (total2.ToString() != "")
                                                        context.Response.Write("<td align='center' style='width:2%;'>" + total2 + "</td> ");
                                                    else
                                                        context.Response.Write("<td align='center' style='width:2%;'>-</td> ");
                                                    break;
                                                case 13:
                                                    maxallsubject += Convert.ToInt32(total);
                                                    if (total.ToString() != "")
                                                        context.Response.Write("<td align='center' style='width:2%;'>" + total + "</td> ");
                                                    else
                                                        context.Response.Write("<td align='center' style='width:2%;'>-</td> ");
                                                    break;
                                                case 14:
                                                    maxtotal = Convert.ToInt32(dtsubject.Rows[x][2]);
                                                    string grd = Getgradepoints(total, maxtotal, 0);
                                                    if (grd != "")
                                                        context.Response.Write("<td align='center' style='width:2%;'>" + grd + "</td> ");
                                                    else
                                                        context.Response.Write("<td align='center' style='width:2%;'>&nbsp;</td> ");
                                                    break;
                                                //case 15:
                                                //    sb.Append("<td align='center' style='width:2%;'>" + total+ "</td> ");
                                                //    break;
                                            }//switch
                                        }//for i
                                    }//for dtsubwisemew 
                                }//if dtsubwisemew null
                                else
                                {
                                    for (int i = 0; i <= 14; i++)
                                        context.Response.Write("<td align='center' style='width:2%;'>-</td>");
                                    context.Response.Write("</tr>");
                                }
                                context.Response.Write("<Td align='center' style='width:2%;'>" + maxallsubject + "</Td>");
                                average = maxallsubject / 2;
                                context.Response.Write("<Td align='center' style='width:2%;'>" + average + "</Td>");
                                maxsem1 = Convert.ToInt32(dtsubject.Rows[x][2]);
                                //string grdD = Getgradepoints(maxallsubject, maxsem1, 0);
                                //if (grdD != "")
                                //    sb.Append("<Td align='center' style='width:2%;'>" + grdD + "</Td>");
                                //else
                                //    sb.Append("<Td align='center' style='width:2%;'>&nbsp;</Td>");
                                context.Response.Write("</tr>");
                            }//for
                        }//if    
                        #endregion
                    }// if dtnew null
                }// for (int y = 0; y < dtfiler.Rows.Count; y++)
            }
        }// 
        catch (Exception e)
        {
        }
        context.Response.Write("</Table>");
        context.Response.Write("</font>");
        context.Response.Flush();
        context.Response.End();
        return "SecondaryGreensheet.xls";
    }

}

