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
using System.Collections.Generic;
using System.IO;
using System.Text;

public partial class Document_PrePrimaryResultNew : System.Web.UI.Page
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
    public static List<BusinessEntities> GetResultDetailsJunior(string BatchId, string studentCode, string standard, string division, string semester, string batchcode, Int32 stand, string reopen, string curdate)
    {
        OperationClass opration = new OperationClass();
        DataTable dtmain = new DataTable();
        DataTable dtgreensheet = new DataTable();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        string sql = "", condition = "";
        try
        {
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
            sql = string.Format(@"SELECT Student_Code,upper(Batch_for) Batch_for,uid,upper(d.subjectcode) subjectcode,rtrim(ltrim(upper(SURNAME)))+' '+rtrim(ltrim(UPPER(Name)))+' '+rtrim(ltrim(UPPER(FATHER_NAME))) as 'name',
ltrim(rtrim(UPPER(FATHER_NAME))) FATHER_NAME,upper(a.Marks) Marks,a.exam,upper(d.title) title,acadmicyear,upper(e.address) address,gr_number,upper(CompanyName) CompanyName ,Roman_Keyword Std,a.Division,Res_Address,Self_Moblie_Number,Mother_Name,Mother_Tounge,Father_Occupation,
Mother_Occupation,Height,Weight,Email_Address,convert(varchar(12),Birth_date,103) Birth_date,a.roll_number RN 
FROM tblstudentMarksDetails A, tblstudentmaster B ,tblbatchmaster C,tblcoursemaster D,tblcompanymaster E,tblclassmaster f 
WHERE  a.Acadmic_Year=d.Acadmic_Year and a.class_id=f.class_name and a.batch_code=c.batchCode and a.studentcode=b.student_code and a.semester=d.semester and a.subjectcode = d.subjectCode 
and a.Acadmic_year = CompanyCode and a.batch_code=d.batchCode and ltrim(rtrim(batch_for))=ltrim(rtrim(f.class_name)) and a.roll_number!=0 and  a.acadmic_year={0} {1} and batch_for=a.class_Id and batch_for=d.class_name
group by Student_Code,c.BatchCode ,Batch_for ,uid,a.subjectcode,Name ,a.Marks,a.exam,d.title,acadmicyear ,e.Address,FATHER_NAME,SURNAME,CompanyName,
gr_number ,Roman_Keyword,a.division,Res_Address,Self_Moblie_Number,Mother_Name,Mother_Tounge,Father_Occupation,Mother_Occupation,Height,a.subjectcode ,
d.subjectcode ,Weight,Email_Address,Birth_date,a.roll_number order by RN ,Student_Code,a.subjectcode,convert(int,a.exam)",
 Convert.ToInt32(HttpContext.Current.Session["Year"]), condition);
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

                    new DataColumn("UNMMinMarks"),  new DataColumn("UNMMaxMarks"),
                    new DataColumn("BHRMinMarks"),   new DataColumn("BHRMaxMarks"),
                    new DataColumn("SBMMinMarks"),   new DataColumn("SBMMaxMarks"),
                    new DataColumn("ATDMinMarks"),   new DataColumn("ATDMaxMarks"),
                    new DataColumn("PRACMinMarks"),  new DataColumn("PRACMaxMarks"),
                    new DataColumn("WRTMinMarks"),  new DataColumn("WRTMaxMarks"),
                    new DataColumn("ORALMinMarks"),  new DataColumn("ORALMaxMarks"),//34
                                  
                    new DataColumn("UNM"),          new DataColumn("BHR"),
                    new DataColumn("SBM"),           new DataColumn("ATD"),
                    new DataColumn("PRAC"),          new DataColumn("WRT"),
                    new DataColumn("ORAL"),        //41
                    new DataColumn("RN"),
                    new DataColumn("UID"),
                });
                DataView dvfilter = new DataView(dtgreensheet);
                DataTable dt = dvfilter.ToTable(true, "student_code", "subjectcode");
                foreach (DataRow rows in dt.Rows)
                {
                    string sqlminmax = string.Format(@"select minmarks,maxmarks,exam from tblcoursemaster where 
semester={0} and batchCode='{1}'  and subjectCode='{2}' and class_name=ltrim(rtrim('{3}')) and acadmic_year={4}", semester, BatchId, Convert.ToString(rows["subjectcode"]), standard, Convert.ToInt32(HttpContext.Current.Session["Year"]));
                    DataTable dtMinMax = opration.GetTable4Command(sqlminmax);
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
                        row[31] = 0; row[32] = 0; row[33] = 0; row[34] = 0;
                        row[21] = 0; row[22] = 0; row[23] = 0; row[24] = 0; row[25] = 0; row[26] = 0; row[27] = 0; row[28] = 0; row[29] = 0; row[30] = 0;
                        row[43] = rr["uid"];

                        if (dtMinMax != null && dtMinMax.Rows.Count > 0)
                        {
                            foreach (DataRow rowsa in dtMinMax.Rows)
                            {

                                switch (Convert.ToString(rowsa["Exam"]))
                                {
                                    case "8":
                                        row[21] = rowsa["MinMarks"]; row[22] = rowsa["MaxMarks"];
                                        break;
                                    case "9":
                                        row[23] = rowsa["MinMarks"]; row[24] = rowsa["MaxMarks"];
                                        break;
                                    case "10":
                                        row[25] = rowsa["MinMarks"]; row[26] = rowsa["MaxMarks"];
                                        break;
                                    case "11":
                                        row[27] = rowsa["MinMarks"]; row[28] = rowsa["MaxMarks"];
                                        break;
                                    case "12":
                                        row[29] = rowsa["MinMarks"]; row[30] = rowsa["MaxMarks"];
                                        break;
                                    case "13":
                                        row[31] = rowsa["MinMarks"]; row[32] = rowsa["MaxMarks"];
                                        break;
                                    case "14":
                                        row[33] = rowsa["MinMarks"]; row[34] = rowsa["MaxMarks"];
                                        break;
                                }
                            }
                        }
                        row[42] = rr["RN"];
                        switch (Convert.ToString(rr["Exam"]))
                        {
                            case "8":
                                if (Convert.ToString(rr["Marks"]) != "" && Convert.ToString(rr["Marks"]) != "null" && Convert.ToString(rr["Marks"]).ToUpper() != "A" && Convert.ToString(rr["Marks"]).ToLower() != "na")
                                    row[35] = rr["Marks"];
                                else
                                    row[35] = "0";

                                break;
                            case "9":
                                if (Convert.ToString(rr["Marks"]) != "" && Convert.ToString(rr["Marks"]) != "null" && Convert.ToString(rr["Marks"]).ToUpper() != "A" && Convert.ToString(rr["Marks"]).ToLower() != "na")
                                    row[36] = rr["Marks"];
                                else
                                    row[36] = "0";

                                break;
                            case "10":
                                if (Convert.ToString(rr["Marks"]) != "" && Convert.ToString(rr["Marks"]) != "null" && Convert.ToString(rr["Marks"]).ToUpper() != "A" && Convert.ToString(rr["Marks"]).ToLower() != "na")
                                    row[37] = rr["Marks"];
                                else
                                    row[37] = "0";
                                break;
                            case "11":
                                if (Convert.ToString(rr["Marks"]) != "" && Convert.ToString(rr["Marks"]) != "null" && Convert.ToString(rr["Marks"]).ToUpper() != "A" && Convert.ToString(rr["Marks"]).ToUpper() != "A" && Convert.ToString(rr["Marks"]).ToLower() != "na")
                                    row[38] = rr["Marks"];
                                else
                                    row[38] = "0";

                                break;
                            case "12":
                                if (Convert.ToString(rr["Marks"]) != "" && Convert.ToString(rr["Marks"]) != "null" && Convert.ToString(rr["Marks"]).ToUpper() != "A" && Convert.ToString(rr["Marks"]).ToLower() != "na")
                                    row[39] = rr["Marks"];
                                else
                                    row[39] = "0";

                                break;
                            case "13":
                                if (Convert.ToString(rr["Marks"]) != "" && Convert.ToString(rr["Marks"]) != "null" && Convert.ToString(rr["Marks"]).ToUpper() != "A" && Convert.ToString(rr["Marks"]).ToLower() != "na")
                                    row[40] = rr["Marks"];
                                else
                                    row[40] = "0";

                                break;
                            case "14":
                                if (Convert.ToString(rr["Marks"]) != "" && Convert.ToString(rr["Marks"]) != "null" && Convert.ToString(rr["Marks"]).ToUpper() != "A" && Convert.ToString(rr["Marks"]).ToLower() != "na")
                                    row[41] = rr["Marks"];
                                else
                                    row[41] = "0";

                                break;
                        }
                    }
                    if (Convert.ToString(row[35]) == "")
                        row[35] = "0";
                    if (Convert.ToString(row[36]) == "")
                        row[36] = "0";
                    if (Convert.ToString(row[37]) == "")
                        row[37] = "0";
                    if (Convert.ToString(row[38]) == "")
                        row[38] = "0";
                    if (Convert.ToString(row[39]) == "")
                        row[39] = "0";
                    if (Convert.ToString(row[40]) == "")
                        row[40] = "0";
                    if (Convert.ToString(row[41]) == "")
                        row[41] = "0";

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
                    bussiness.UNM = Convert.ToString(row["UNM"]);
                    bussiness.BHR = Convert.ToString(row["BHR"]);
                    bussiness.SBM = Convert.ToString(row["SBM"]);
                    bussiness.ATD = Convert.ToString(row["ATD"]);
                    bussiness.PRACT = Convert.ToString(row["PRAC"]);
                    bussiness.WRT = Convert.ToString(row["WRT"]);
                    bussiness.ORAL = Convert.ToString(row["ORAL"]);

                    Decimal Marks = 0, MaxMarks = 0;
                    Marks = Convert.ToDecimal(
                        Convert.ToDecimal(row["UNM"].ToString() == "-" ? "0" : row["UNM"].ToString() == "" ? "0" : row["UNM"].ToString() == "null" ? "0" : row["UNM"].ToString().ToUpper() == "NA" ? "0" : row["UNM"].ToString().ToUpper() == "NAA" ? "0" : row["UNM"]) +
Convert.ToDecimal(row["BHR"].ToString() == "-" ? "0" : row["BHR"].ToString() == "" ? "0" : row["BHR"].ToString() == "null" ? "0" : row["BHR"].ToString().ToUpper() == "NA" ? "0" : row["BHR"].ToString().ToUpper() == "NAA" ? "0" : row["BHR"]) +
Convert.ToDecimal(row["SBM"].ToString() == "-" ? "0" : row["SBM"].ToString() == "" ? "0" : row["SBM"].ToString() == "null" ? "0" : row["SBM"].ToString().ToUpper() == "NA" ? "0" : row["SBM"].ToString().ToUpper() == "NAA" ? "0" : row["SBM"]) +
Convert.ToDecimal(row["ATD"].ToString() == "-" ? "0" : row["ATD"].ToString() == "" ? "0" : row["ATD"].ToString() == "null" ? "0" : row["ATD"].ToString().ToUpper() == "NA" ? "0" : row["ATD"].ToString().ToUpper() == "NAA" ? "0" : row["ATD"]) +
Convert.ToDecimal(row["PRAC"].ToString() == "-" ? "0" : row["PRAC"].ToString() == "" ? "0" : row["PRAC"].ToString() == "null" ? "0" : row["PRAC"].ToString().ToUpper() == "NA" ? "0" : row["PRAC"].ToString().ToUpper() == "NAA" ? "0" : row["PRAC"]) +
Convert.ToDecimal(row["WRT"].ToString() == "-" ? "0" : row["WRT"].ToString() == "" ? "0" : row["WRT"].ToString() == "null" ? "0" : row["WRT"].ToString().ToUpper() == "NA" ? "0" : row["WRT"].ToString().ToUpper() == "NAA" ? "0" : row["WRT"]) +
Convert.ToDecimal(row["ORAL"].ToString() == "-" ? "0" : row["ORAL"].ToString() == "" ? "0" : row["ORAL"].ToString() == "null" ? "0" : row["ORAL"].ToString().ToUpper() == "NA" ? "0" : row["ORAL"].ToString().ToUpper() == "NAA" ? "0" : row["ORAL"])
);
                    MaxMarks = Convert.ToDecimal(
   Convert.ToDecimal(row["UNMMaxMarks"].ToString() == "" ? "0" : row["UNMMaxMarks"].ToString() == "null" ? "0" : row["UNMMaxMarks"].ToString().ToUpper() == "NA" ? "0" : row["UNMMaxMarks"].ToString().ToUpper() == "NAA" ? "0" : row["UNMMaxMarks"]) +
   Convert.ToDecimal(row["BHRMaxMarks"].ToString() == "" ? "0" : row["BHRMaxMarks"].ToString() == "null" ? "0" : row["BHRMaxMarks"].ToString().ToUpper() == "NA" ? "0" : row["BHRMaxMarks"].ToString().ToUpper() == "NAA" ? "0" : row["BHRMaxMarks"]) +
   Convert.ToDecimal(row["SBMMaxMarks"].ToString() == "" ? "0" : row["SBMMaxMarks"].ToString() == "null" ? "0" : row["SBMMaxMarks"].ToString().ToUpper() == "NA" ? "0" : row["SBMMaxMarks"].ToString().ToUpper() == "NAA" ? "0" : row["SBMMaxMarks"]) +
   Convert.ToDecimal(row["ATDMaxMarks"].ToString() == "" ? "0" : row["ATDMaxMarks"].ToString() == "null" ? "0" : row["ATDMaxMarks"].ToString().ToUpper() == "NA" ? "0" : row["ATDMaxMarks"].ToString().ToUpper() == "NAA" ? "0" : row["ATDMaxMarks"]) +
   Convert.ToDecimal(row["PRACMaxMarks"].ToString() == "" ? "0" : row["PRACMaxMarks"].ToString() == "null" ? "0" : row["PRACMaxMarks"].ToString().ToUpper() == "NA" ? "0" : row["PRACMaxMarks"].ToString().ToUpper() == "NAA" ? "0" : row["PRACMaxMarks"]) +
   Convert.ToDecimal(row["WRTMaxMarks"].ToString() == "" ? "0" : row["WRTMaxMarks"].ToString() == "null" ? "0" : row["WRTMaxMarks"].ToString().ToUpper() == "NA" ? "0" : row["WRTMaxMarks"].ToString().ToUpper() == "NAA" ? "0" : row["WRTMaxMarks"]) +
   Convert.ToDecimal(row["ORALMaxMarks"].ToString() == "" ? "0" : row["ORALMaxMarks"].ToString() == "null" ? "0" : row["ORALMaxMarks"].ToString().ToUpper() == "NA" ? "0" : row["ORALMaxMarks"].ToString().ToUpper() == "NAA" ? "0" : row["ORALMaxMarks"])
   );
                    bussiness.Marks = Marks.ToString();
                    bussiness.grades = Getgradeandpoints(Marks, MaxMarks, 0); ;
                    ilist.Add(bussiness);
                }
                string open = reopen == "" ? "-" : reopen;
                string currentdate = curdate == "" ? "-" : curdate;
                CreateHTMLFile(dtmain, semester, BatchId, Convert.ToString(dtgreensheet.Rows[0]["Address"]), Convert.ToString(dtgreensheet.Rows[0]["CompanyName"]), standard, division, "PrePrimaryResult", batchcode, stand, reopen, curdate);
            }
        }
        catch (Exception m)
        {
            return null;
        }
        return ilist;
    }

    //    public static string CreateHTMLFile(DataTable dt, string semester, string batchid, string Address, string SchoolName, string standard, string division, string FileName, string batchcode, Int32 stand, string reopen,string curdate)
    //    {
    //        Int32 i = 0;
    //        OperationClass operation = new OperationClass();
    //        try
    //        {
    //            string dataLogo = "";
    //            string path = HttpContext.Current.Server.MapPath("../Images/Picture3.png");
    //            using (FileStream fs = new FileStream(path, FileMode.Open))
    //            {
    //                byte[] byt = new byte[fs.Length];
    //                fs.Read(byt, 0, (int)fs.Length);
    //                dataLogo = HexEncoding.ToString(byt);
    //            }
    //            if (!Directory.Exists(HttpContext.Current.Server.MapPath("../reportfiles/")))
    //                Directory.CreateDirectory(HttpContext.Current.Server.MapPath("../reportfiles/"));
    //            FileInfo ff = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/" + FileName + ".html"));
    //            if (ff.Exists)
    //                ff.Delete();
    //            string nextstd = string.Format(@"select distinct roman_keyword from  tblclassmaster  where acadmic_year={0} and 
    //batchCode='{1}' and class_name=ltrim(rtrim('{2}'))",
    //   Convert.ToInt32(HttpContext.Current.Session["Year"]), batchid, standard);
    //            string clas_roman = operation.ExecuteScalar4Command(nextstd);
    //            string schoolName = string.Format(@"select companyname from tblcompanymaster where isselected=1");
    //            string name = operation.ExecuteScalar4Command(schoolName);
    //            string schoolAddress = string.Format(@"select address from tblcompanymaster where isselected=1");
    //            string address = operation.ExecuteScalar4Command(schoolAddress);
    //            StringBuilder sb = new StringBuilder();
    //            DataTable dtGetWorkingDay = new DataTable();

    //            DataView dvV = new DataView(dt);
    //            DataTable dtfiler = dvV.ToTable(true, "student_code", "name", "GRNumber");
    //            for (int y = 0; y < dtfiler.Rows.Count; y++)
    //            {
    //                DataView dvdetails = new DataView(dt, "student_Code=" + Convert.ToString(dtfiler.Rows[y][0]), "", DataViewRowState.CurrentRows);
    //                DataTable dtnew = dvdetails.ToTable();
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
    //                sb.Append("<div style='font-size:8.0pt; font-family:Calibri; border: solid 1px;'>");
    //                sb.Append("<table cellSpacing='0' cellPadding='2' style='font-size:30.0pt; font-family:Lucida Fax; width:100%;'>");
    //                sb.Append("<tr>");
    //                sb.Append("<td rowspan='3' style='text-align:left; width:15%;' >");
    //                sb.Append("<img style='width:160px;height:115px;' src=\"" + MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/Picture3.png")) + "\"/></td>");
    //                sb.Append("<td style='font-family:Lucida Fax; font-size:23pt; text-align:center;'>" + name + "</td>");
    //                sb.Append("<td rowspan='3' style='text-align:left; width:15%;' ></td>");
    //                sb.Append("</tr>");
    //                sb.Append("<tr><td style='font-family:Lucida Fax; font-size:10pt; text-align:center;'  >" + address + "</td></tr>");
    //                sb.Append("<tr><td style='font-family:Lucida Fax; font-size:12pt; text-align:center;' >&nbsp;</td></tr>");
    //                sb.Append("<br/>");
    //                sb.Append("</table>");
    //                if (semester == "1")
    //                {
    //                    sb.Append("<center><font size='4 px'; family='calibri'>");
    //                    sb.Append("PROGRESS REPORT FOR THE FIRST SEMESTER EXAMINATION");
    //                    sb.Append("</font></center>");
    //                }
    //                else if (semester == "3")
    //                {
    //                    sb.Append("<center><font size='4 px'; family='calibri'>");
    //                    sb.Append("PROGRESS REPORT FOR THE FIRST UNIT TEST EXAMINATION");
    //                    sb.Append("</font></center>");
    //                }
    //                else if (semester == "4")
    //                {
    //                    sb.Append("<center><font size='4 px'; family='calibri'>");
    //                    sb.Append("PROGRESS REPORT FOR THE SECOND UNIT TEST EXAMINATION");
    //                    sb.Append("</font></center>");
    //                }
    //                else
    //                {
    //                    sb.Append("<center><font size='4 px'; family='calibri'>");
    //                    sb.Append("PROGRESS REPORT FOR THE SECOND SEMESTER EXAMINATION");
    //                    sb.Append("</font></center>");
    //                }
    //                sb.Append("<div>");
    //                sb.Append("<table cellSpacing='0' cellPadding='2' style='font-size:11.0pt; font-family:Calibri; width:100%;'>");
    //                sb.Append("<tr>");
    //                sb.Append("<td style=' width:5%' class='rightborder'><b>STD.</b></td>");
    //                sb.Append("<td style=' width:5%' class='rightborder'><b>DIV.</b></td>");
    //                sb.Append("<td style=' width:7%'  class='rightborder'><b>ROLL NO.</b></td>");
    //                sb.Append("<td style=' width:8%' class='rightborder' ><b>G.R. NO.</b></td>");
    //                //sb.Append("<td style=' width:7%' class='rightborder' ><b>CODE</b></td>");
    //                sb.Append("<td style=' width:7%' class='rightborder' ><b>UID No.</b></td>");
    //                sb.Append("<td style=' width:25%' class='rightborder'><b>STUDENT'S NAME</b></td>");
    //                sb.Append("<td style=' width:13%' class='rightborder'><b>ACADEMIC YEAR</b></td>");
    //                sb.Append("<td style=' width:13%' class='rightborder'><b>SECTION</b></td>");
    //                sb.Append("<td style=' width:12%'  class='rightborder'><b>D.O.B</b></td>");
    //                sb.Append("</tr>");
    //                sb.Append("<tr>");
    //                sb.Append("<td style=' width:5%' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["std"]).ToUpper() + "</td>");
    //                sb.Append("<td style=' width:5%' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["Division"]).ToUpper() + "</td>");
    //                sb.Append("<td style=' width:7%' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["RN"]).ToUpper() + "</td>");
    //                sb.Append("<td style=' width:8%' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["GRNumber"]).ToUpper() + "</td>");
    //                //sb.Append("<td style=' width:7%' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["Student_Code"]).ToUpper() + "</td>");
    //                sb.Append("<td style=' width:8%' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["UID"] == DBNull.Value ? "" : dtnew.Rows[0]["UID"]).ToUpper() + "</td>");
    //                sb.Append("<td style=' width:25%' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["Name"]).ToUpper() + "</td>");
    //                sb.Append("<td style=' width:13%' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["acadmicyear"]).ToUpper() + "</td>");
    //                sb.Append("<td style=' width:13%' class='righttopborder'>" + Convert.ToString(batchcode).ToUpper() + "</td>");
    //                sb.Append("<td style=' width:12%' class='topborder'>" + Convert.ToString(dtnew.Rows[0]["BirthDate"]) + "</td>");
    //                sb.Append("</tr>");
    //                sb.Append("</table>");
    //                sb.Append("</div>");
    //                sb.Append("<br/>");
    //                sb.Append("<div style='margin-top:10px;' >");
    //                sb.Append("<table cellSpacing='0'cellPadding='2' style='font-size:11.0pt; font-family:Calibri; width:100%;'>");
    //                sb.Append("  <tr>");
    //                sb.Append("  <td rowspan='2' style='width:20%' >   <b>       SUBJECT</b>       </td>");
    //                sb.Append("  <td colspan='2' style='width:10%' class='leftborder'>  <b>      FORMATIVE <br/>EVALUATION</b></td>");
    //                sb.Append("  <td colspan='2' style='width:10%' class='leftborder'>  <b>         SUMMATIVE<br/> EVALUATION </b>       </td>");
    //                sb.Append("  <td colspan='2' style='width:10%' class='leftborder'>  <b>         TOTAL               </b>       </td>");
    //                sb.Append("<td colspan='1' rowspan='2'  style='width:40%' class='leftborder'> <b>  DESCRIPTIVE REMARKS  </b>      </td>");
    //                sb.Append("<td colspan='3' style='width:29%' class='leftborder'>    <b>         ATTENDANCE     </b>   </td>");
    //                sb.Append("</tr>");
    //                sb.Append("<tr>");
    //                sb.Append("<td class='signborder' style='font-size:10.0pt'>     <b>     OUT OF   </b>    </td>");
    //                sb.Append("<td class='signborder' style='font-size:10.0pt'>    <b>      GRADE   </b>     </td>");
    //                sb.Append("<td class='signborder' style='font-size:10.0pt'>   <b>       OUT OF  </b>     </td>");
    //                sb.Append("<td class='signborder' style='font-size:10.0pt'>   <b>       GRADE  </b>      </td>");
    //                sb.Append("<td class='signborder' style='font-size:10.0pt'>     <b>     OUT OF  </b>     </td>");
    //                sb.Append("<td class='signborder' style='font-size:10.0pt'>    <b>      GRADE   </b>     </td>");
    //                sb.Append("<td class='signborder' style='width:6%;font-size:10.0pt'>   <b>       MONTH    </b>    </td>");
    //                sb.Append("<td class='signborder' style='width:10%;font-size:10.0pt'>   <b>     PRESENT     </b>    </td>");
    //                sb.Append("<td class='signborder' style='width:8%;font-size:10.0pt'>  <b>        OUT OF   </b>   </td>");
    //                sb.Append("</tr>");
    //                string sql = string.Format(@"select distinct CAST (subjectcode AS varchar) subjectcode,title from tblcoursemaster where 
    //semester={0} and batchCode='{1}' and class_Name='{2}' order by CAST (subjectcode AS varchar) ", semester, batchid, standard);
    //                DataTable dtsubject = operation.GetTable4Command(sql);
    //                Int32 count = Convert.ToInt32(dtsubject.Rows.Count);
    //                DataView dvsubject = new DataView(dtsubject);
    //                Int32 totaldays = 0;
    //                string days = "";
    //                dtsubject = dvsubject.ToTable(true, "subjectcode", "title");
    //                for (var w = 0; w < dtsubject.Rows.Count; w++)
    //                {
    //                    DataView dvsubjectwise = new DataView(dtnew, "subjectcode='" + Convert.ToString(dtsubject.Rows[w][0]) + "'", "", DataViewRowState.CurrentRows);

    //                    DataTable dtsubwisemew = dvsubjectwise.ToTable();
    //                    if (dtsubwisemew != null && dtsubwisemew.Rows.Count > 0)
    //                    {
    //                        for (var z = 0; z < dtsubwisemew.Rows.Count; z++)
    //                        {
    //                            sb.Append("<tr>");
    //                            decimal femarks = 0, semarks = 0, femaxmarks = 0, semaxmarks = 0, fesetotalmarks = 0, fesetotalmaxmarks = 0;

    //                            femarks = (Convert.ToDecimal(Convert.ToDecimal(dtsubwisemew.Rows[z]["UNM"].ToString() == "-" ? "0" : dtsubwisemew.Rows[z]["UNM"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["UNM"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["UNM"].ToString().ToUpper() == "NA" ? "0" : dtsubwisemew.Rows[z]["UNM"]) +
    //                            Convert.ToDecimal(dtsubwisemew.Rows[z]["BHR"].ToString() == "-" ? "0" : dtsubwisemew.Rows[z]["BHR"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["BHR"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["BHR"].ToString().ToUpper() == "NA" ? "0" : dtsubwisemew.Rows[z]["BHR"]) +
    //                            Convert.ToDecimal(dtsubwisemew.Rows[z]["SBM"].ToString() == "-" ? "0" : dtsubwisemew.Rows[z]["SBM"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["SBM"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["SBM"].ToString().ToUpper() == "NA" ? "0" : dtsubwisemew.Rows[z]["SBM"]) +
    //                            Convert.ToDecimal(dtsubwisemew.Rows[z]["ATD"].ToString() == "-" ? "0" : dtsubwisemew.Rows[z]["ATD"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["ATD"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["ATD"].ToString().ToUpper() == "NA" ? "0" : dtsubwisemew.Rows[z]["ATD"]) +
    //                            Convert.ToDecimal(dtsubwisemew.Rows[z]["PRAC"].ToString() == "-" ? "0" : dtsubwisemew.Rows[z]["PRAC"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["PRAC"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["PRAC"].ToString().ToUpper() == "NA" ? "0" : dtsubwisemew.Rows[z]["PRAC"]) +
    //                            Convert.ToDecimal(dtsubwisemew.Rows[z]["WRT"].ToString() == "-" ? "0" : dtsubwisemew.Rows[z]["WRT"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["WRT"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["WRT"].ToString().ToUpper() == "NA" ? "0" : dtsubwisemew.Rows[z]["WRT"]) +
    //                            Convert.ToDecimal(dtsubwisemew.Rows[z]["ORAL"].ToString() == "-" ? "0" : dtsubwisemew.Rows[z]["ORAL"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["ORAL"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["ORAL"].ToString().ToUpper() == "NA" ? "0" : dtsubwisemew.Rows[z]["ORAL"])
    //                            ));

    //                            femaxmarks = (Convert.ToDecimal(Convert.ToDecimal(dtsubwisemew.Rows[z]["UNMMaxMarks"].ToString() == "-" ? "0" : dtsubwisemew.Rows[z]["UNMMaxMarks"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["UNMMaxMarks"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["UNMMaxMarks"].ToString().ToUpper() == "NA" ? "0" : dtsubwisemew.Rows[z]["UNMMaxMarks"]) +
    //                            Convert.ToDecimal(dtsubwisemew.Rows[z]["BHRMaxMarks"].ToString() == "-" ? "0" : dtsubwisemew.Rows[z]["BHRMaxMarks"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["BHRMaxMarks"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["BHRMaxMarks"].ToString().ToUpper() == "NA" ? "0" : dtsubwisemew.Rows[z]["BHRMaxMarks"]) +
    //                            Convert.ToDecimal(dtsubwisemew.Rows[z]["SBMMaxMarks"].ToString() == "-" ? "0" : dtsubwisemew.Rows[z]["SBMMaxMarks"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["SBMMaxMarks"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["SBMMaxMarks"].ToString().ToUpper() == "NA" ? "0" : dtsubwisemew.Rows[z]["SBMMaxMarks"]) +
    //                            Convert.ToDecimal(dtsubwisemew.Rows[z]["ATDMaxMarks"].ToString() == "-" ? "0" : dtsubwisemew.Rows[z]["ATDMaxMarks"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["ATDMaxMarks"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["ATDMaxMarks"].ToString().ToUpper() == "NA" ? "0" : dtsubwisemew.Rows[z]["ATDMaxMarks"]) +
    //                            Convert.ToDecimal(dtsubwisemew.Rows[z]["PRACMaxMarks"].ToString() == "-" ? "0" : dtsubwisemew.Rows[z]["PRACMaxMarks"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["PRACMaxMarks"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["PRACMaxMarks"].ToString().ToUpper() == "NA" ? "0" : dtsubwisemew.Rows[z]["PRACMaxMarks"]) +
    //                            Convert.ToDecimal(dtsubwisemew.Rows[z]["WRTMaxMarks"].ToString() == "-" ? "0" : dtsubwisemew.Rows[z]["WRTMaxMarks"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["WRTMaxMarks"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["WRTMaxMarks"].ToString().ToUpper() == "NA" ? "0" : dtsubwisemew.Rows[z]["WRTMaxMarks"]) +
    //                            Convert.ToDecimal(dtsubwisemew.Rows[z]["ORALMaxMarks"].ToString() == "-" ? "0" : dtsubwisemew.Rows[z]["ORALMaxMarks"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["ORALMaxMarks"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["ORALMaxMarks"].ToString().ToUpper() == "NA" ? "0" : dtsubwisemew.Rows[z]["ORALMaxMarks"])
    //                            ));

    //                            fesetotalmarks = femarks;
    //                            fesetotalmaxmarks = femaxmarks;

    //                            for (i = 1; i < 10; i++)
    //                            {
    //                                switch (i)
    //                                {
    //                                    case 1:
    //                                        sb.Append("<td style='text-align:left; ' class='startborder'>&nbsp;&nbsp;" + Convert.ToString(dtsubwisemew.Rows[z]["subjecttitle"]) + "</td>");
    //                                        break;
    //                                    case 2:
    //                                        if (femaxmarks == 0)
    //                                            sb.Append("<td class='signborder'>-</td>");
    //                                        else
    //                                            sb.Append("<td class='signborder'>" + Convert.ToString(femaxmarks) + "</td>");
    //                                        break;
    //                                    case 3:
    //                                        if (femaxmarks == 0)
    //                                            sb.Append("<td class='signborder'>-</td>");
    //                                        else
    //                                        {
    //                                            string fegrade = Getgradeandpoints(femarks, femaxmarks, 0);
    //                                            sb.Append("<td class='signborder'>" + Convert.ToString(fegrade) + "</td>");
    //                                        }
    //                                        break;
    //                                    case 4:
    //                                        if (semaxmarks == 0)
    //                                            sb.Append("<td class='signborder'>-</td>");
    //                                        else
    //                                            sb.Append("<td class='signborder'>" + Convert.ToString(semaxmarks) + "</td>");
    //                                        break;
    //                                    case 5:
    //                                        if (semaxmarks == 0)
    //                                            sb.Append("<td class='signborder'>-</td>");
    //                                        else
    //                                        {
    //                                            string segrade = Getgradeandpoints(semarks, semaxmarks, 0);
    //                                            sb.Append("<td class='signborder'>" + Convert.ToString(segrade) + "</td>");
    //                                        }
    //                                        break;
    //                                    case 6:
    //                                        sb.Append("<td class='signborder'>" + Convert.ToString(fesetotalmaxmarks) + "</td>");
    //                                        break;
    //                                    case 7:
    //                                        string fesetotalgrade = Getgradeandpoints(fesetotalmarks, fesetotalmaxmarks, 0);
    //                                        sb.Append("<td class='signborder'>" + Convert.ToString(fesetotalgrade) + "</td>");
    //                                        break;
    //                                    case 8:
    //                                        if (w == 0)
    //                                            sb.Append("<td class='signborder'><b>PROGRESS</b></td>");
    //                                        else if (w == 3)
    //                                            sb.Append("<td class='signborder'> <b>INTEREST/HOBBIES </b></td>");
    //                                        else if (w == 6)
    //                                            sb.Append("<td class='signborder'><b>IMPROVEMENT NEEDED</b></td>");
    //                                        else
    //                                            sb.Append("<td class='signborder'>&nbsp;</td>");
    //                                        break;
    //                                    case 9:
    //                                        string totalpresent = "";
    //                                        string attendance = "";
    //                                        if (semester == "1" || semester == "3")
    //                                        {
    //                                            if (w == 0)
    //                                            {
    //                                                sb.Append("<td style='width:5%; ' class='signborder'>JUN</td>");
    //                                                    string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails"));
    //                                                    if (attendance_type != "10")
    //                                                    {
    //                                                        totalpresent = string.Format(@"select count(distinct attendencedate) from tblstudentattendencedetails where attendencemonth='June' and day_status=1
    //and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}'", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]));
    //                                                    }
    //                                                    else
    //                                                    {
    //                                                        totalpresent = string.Format(@"select present from tblstudentattendencedetails where  attendencemonth=6 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
    //                                                    }
    //                                                attendance = operation.ExecuteScalar4Command(totalpresent);
    //                                                if (attendance == "")
    //                                                {
    //                                                    attendance = "0";
    //                                                }

    //                                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
    //                                                string sql1 = "";
    //                                                if (attendance_type != "10")
    //                                                {
    //                                                    sql1 = string.Format(@"select count(Present) from tblstudentattendencedetails where day_status=1 and attendencemonth='June' and acadmic_year={0} and studentcode={1} and Present='P'", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));
    //                                                }
    //                                                else
    //                                                {
    //                                                    sql1 = string.Format(@"select jun from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]),standard);
    //                                                }
    //                                                        days = operation.ExecuteScalar4Command(Convert.ToString(sql1));
    //                                                totaldays = totaldays + (Convert.ToInt32(days == "" ? "0" : days));

    //                                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days == "" ? "0" : days) + "</td>");
    //                                            }
    //                                            else if (w == 1)
    //                                            {
    //                                                sb.Append("<td class='signborder'>JUL</td>");
    //                                                  string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails"));
    //                                                  if (attendance_type != "10")
    //                                                  {
    //                                                      totalpresent = string.Format(@"select count(distinct attendencedate) from tblstudentattendencedetails where attendencemonth='July' and day_status=1
    //and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}'", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]));
    //                                                  }
    //                                                  else
    //                                                  {
    //                                                      totalpresent = string.Format(@"select present from tblstudentattendencedetails where  attendencemonth=7 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
    //                                                  }
    //                                                attendance = operation.ExecuteScalar4Command(totalpresent);
    //                                                if (attendance == "")
    //                                                {
    //                                                    attendance = "0";
    //                                                }
    //                                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
    //                                                 string sql1="";
    //                                                 if (attendance_type != "10")
    //                                                 {
    //                                                     sql1 = string.Format(@"select count(Present) from tblstudentattendencedetails where day_status=1 and attendencemonth='July' and acadmic_year={0} and studentcode={1} and Present='P'", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));
    //                                                 }
    //                                                 else
    //                                                 {
    //                                                     sql1 = string.Format(@"select July from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]),standard);
    //                                                 }
    //                                                days = operation.ExecuteScalar4Command(sql1);

    //                                                totaldays = totaldays + (Convert.ToInt32(days == "" ? "0" : days));
    //                                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days == "" ? "0" : days) + "</td>");
    //                                            }
    //                                            else if (w == 2)
    //                                            {
    //                                                sb.Append("<td class='signborder'>AUG</td>");
    //                                                string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails"));
    //                                                 string sql1 = "";
    //                                                 if (attendance_type != "10")
    //                                                 {
    //                                                     totalpresent = string.Format(@"select count(distinct attendencedate) from tblstudentattendencedetails where attendencemonth='August' and day_status=1
    //and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}'", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]));
    //                                                 }
    //                                                 else
    //                                                 {
    //                                                     totalpresent = string.Format(@"select present from tblstudentattendencedetails where  attendencemonth=8 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
    //                                                 }
    //                                                attendance = operation.ExecuteScalar4Command(totalpresent);
    //                                                if (attendance == "")
    //                                                {
    //                                                    attendance = "0";
    //                                                }
    //                                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
    //                                                if (attendance_type != "10")
    //                                                {
    //                                                    sql1 = string.Format(@"select count(Present) from tblstudentattendencedetails where day_status=1 and attendencemonth='August' and acadmic_year={0} and studentcode={1} and Present='P'", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));

    //                                                }
    //                                                else
    //                                                {
    //                                                    sql1 = string.Format(@"select aug from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]),standard);
    //                                                }
    //                                                days = operation.ExecuteScalar4Command(sql1);

    //                                                totaldays = totaldays + (Convert.ToInt32(days == "" ? "0" : days));
    //                                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days == "" ? "0" : days) + "</td>");
    //                                            }
    //                                            else if (w == 3)
    //                                            {
    //                                                sb.Append("<td class='signborder'>SEP</td>");
    //                                                  string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails"));
    //                                                  if (attendance_type != "10")
    //                                                  {
    //                                                      totalpresent = string.Format(@"select count(distinct attendencedate) from tblstudentattendencedetails where attendencemonth='September' and day_status=1
    //and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}'", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]));
    //                                                  }
    //                                                  else
    //                                                  {
    //                                                      totalpresent = string.Format(@"select present from tblstudentattendencedetails where  attendencemonth=9 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
    //                                                  }
    //                                                attendance = operation.ExecuteScalar4Command(totalpresent);
    //                                                if (attendance == "")
    //                                                {
    //                                                    attendance = "0";
    //                                                }
    //                                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
    //                                                 string sql1 = "";
    //                                                 if (attendance_type != "10")
    //                                                 {
    //                                                     sql1 = string.Format(@"select count(Present) from tblstudentattendencedetails where day_status=1 and attendencemonth='September' and acadmic_year={0} and studentcode={1} and Present='P'", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));

    //                                                 }
    //                                                 else
    //                                                 {
    //                                                     sql1 = string.Format(@"select sep from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]),standard);
    //                                                 }
    //                                                days = operation.ExecuteScalar4Command(sql1);

    //                                                totaldays = totaldays + (Convert.ToInt32(days == "" ? "0" : days));
    //                                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days == "" ? "0" : days) + "</td>");
    //                                            }
    //                                            else if (w == 4)
    //                                            {string sql1="";
    //                                                sb.Append("<td class='signborder'>OCT</td>");
    //                                                 string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails"));
    //                                                 if (attendance_type != "10")
    //                                                 {
    //                                                     totalpresent = string.Format(@"select count(distinct attendencedate) from tblstudentattendencedetails where attendencemonth='October' and day_status=1
    //and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}'", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]));
    //                                                 }
    //                                                 else
    //                                                 {
    //                                                     totalpresent = string.Format(@"select present from tblstudentattendencedetails where  attendencemonth=10 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
    //                                                 }
    //                                                attendance = operation.ExecuteScalar4Command(totalpresent);
    //                                                if (attendance == "")
    //                                                {
    //                                                    attendance = "0";
    //                                                }
    //                                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
    //                                                if (attendance_type != "10")
    //                                                {

    //                                                    sql1 = string.Format(@"select count(Present) from tblstudentattendencedetails where day_status=1 and attendencemonth='October' and acadmic_year={0} and studentcode={1} and Present='P'", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));
    //                                                }
    //                                                else
    //                                                {
    //                                                    sql1 = string.Format(@"select oct from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]),standard);
    //                                                }
    //                                                days = operation.ExecuteScalar4Command(sql1);

    //                                                totaldays = totaldays + (Convert.ToInt32(days == "" ? "0" : days));
    //                                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days == "" ? "0" : days) + "</td>");
    //                                            }
    //                                            else if (w == 6)
    //                                            {

    //                                                string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails"));
    //                                                if (attendance_type != "10")
    //                                                {
    //                                                    totalpresent = string.Format(@"select count(present) Attendance from tblstudentattendencedetails where day_status=1 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));
    //                                                }
    //                                                else
    //                                                {
    //                                                    totalpresent = string.Format(@"select sum(convert(int,present))present from tblstudentattendencedetails where acadmic_year={0} and 
    //studentcode={1} and attendencemonth between 6 and 10 ", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
    //                                                }
    //                                                attendance = operation.ExecuteScalar4Command(totalpresent);
    //                                                sb.Append("<td class='signborder'><b>TOTAL</b></td>");
    //                                                sb.Append("<td class='signborder'>" + Convert.ToString(attendance) + "</td>");
    //                                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(totaldays) + "</td>");
    //                                            }
    //                                            else if (w == 7)
    //                                            {
    //                                                //sb.Append("<td colspan='3' class='lefttopborder' style='text-align:right; width:20%'>Height in feet and inches:  " + Convert.ToString(dtnew.Rows[0]["height"]).ToUpper() + "</td>");
    //                                                sb.Append("<td colspan='3' class='lefttopborder' style='text-align:right; width:20%'>Height in feet and inches:  </td>");
    //                                            }
    //                                            else if (w == 8)
    //                                            {
    //                                                //sb.Append("<td colspan='3' class='lefttopborder' style='text-align:right;'>Weight in kg : " + Convert.ToString(dtnew.Rows[0]["weight"]).ToUpper() + "</td>");
    //                                                sb.Append("<td colspan='3' class='lefttopborder' style='text-align:right;'>Weight in kg : </td>");
    //                                            }
    //                                            else if (w == 9)
    //                                            {
    //                                                sb.Append("<td class='signborder' colspan='3'>&nbsp;</td>");
    //                                            }
    //                                            else
    //                                            {
    //                                                sb.Append("<td class='signborder'>&nbsp;</td>");
    //                                                sb.Append("<td class='signborder'>&nbsp;</td>");
    //                                                sb.Append("<td style='width:5%;' class='signborder'>-</td>");
    //                                            }
    //                                        }
    //                                        else if (semester == "2" || semester == "4")
    //                                        {
    //                                            if (w == 0)
    //                                            {
    //                                                sb.Append("<td style='width:5%; ' class='signborder'>NOV</td>");
    //                                                 string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails"));
    //                                                 if (attendance_type != "10")
    //                                                 {
    //                                                     totalpresent = string.Format(@"select count(distinct attendencedate) from tblstudentattendencedetails where attendencemonth='November' and day_status=1
    //and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}'", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]));
    //                                                 }
    //                                                 else
    //                                                 {
    //                                                     totalpresent = string.Format(@"select present from tblstudentattendencedetails where  attendencemonth=11 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
    //                                                 }
    //                                                attendance = operation.ExecuteScalar4Command(totalpresent);
    //                                                if (attendance == "")
    //                                                {
    //                                                    attendance = "0";
    //                                                }
    //                                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
    //                                                 string sql1 = "";
    //                                                 if (attendance_type != "10")
    //                                                 {
    //                                                     sql1 = string.Format(@"select count(Present) from tblstudentattendencedetails where day_status=1 and attendencemonth='November' and acadmic_year={0} and studentcode={1} and Present='P'", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));
    //                                                 }
    //                                                 else
    //                                                 {
    //                                                     sql1 = string.Format(@"select nov from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]),standard);
    //                                                 }
    //                                                     days = operation.ExecuteScalar4Command(sql1);

    //                                                totaldays = totaldays + (Convert.ToInt32(days == "" ? "0" : days));
    //                                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days == "" ? "0" : days) + "</td>");
    //                                            }
    //                                            else if (w == 1)
    //                                            {
    //                                                sb.Append("<td style='width:5%;' class='signborder'>DEC</td>");
    //                                                  string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails"));
    //                                                  if (attendance_type != "10")
    //                                                  {
    //                                                      totalpresent = string.Format(@"select count(distinct attendencedate) from tblstudentattendencedetails where attendencemonth='December' and day_status=1
    //and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}'", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]));
    //                                                  }
    //                                                  else
    //                                                  {
    //                                                      totalpresent = string.Format(@"select present from tblstudentattendencedetails where  attendencemonth=12 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
    //                                                  }
    //                                                attendance = operation.ExecuteScalar4Command(totalpresent);
    //                                                if (attendance == "")
    //                                                {
    //                                                    attendance = "0";
    //                                                }
    //                                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
    //                                                 string sql1 = "";
    //                                                 if (attendance_type != "10")
    //                                                 {
    //                                                     sql1 = string.Format(@"select count(Present) from tblstudentattendencedetails where day_status=1 and attendencemonth='December' and acadmic_year={0} and studentcode={1} and Present='P'", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));

    //                                                 }
    //                                                 else
    //                                                 {
    //                                                     sql1 = string.Format(@"select dec from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]),standard);
    //                                                 }
    //                                                      days = operation.ExecuteScalar4Command(sql1);

    //                                                totaldays = totaldays + (Convert.ToInt32(days == "" ? "0" : days));
    //                                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days == "" ? "0" : days) + "</td>");
    //                                            }
    //                                            else if (w == 2)
    //                                            {
    //                                                sb.Append("<td style='width:5%;' class='signborder'>JAN</td>");
    //                                                  string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails"));
    //                                                  if (attendance_type != "10")
    //                                                  {
    //                                                      totalpresent = string.Format(@"select count(distinct attendencedate) from tblstudentattendencedetails where attendencemonth='January' and day_status=1
    //and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}'", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]));
    //                                                  }
    //                                                  else
    //                                                  {
    //                                                      totalpresent = string.Format(@"select present from tblstudentattendencedetails where  attendencemonth=1 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
    //                                                  }

    //                                                attendance = operation.ExecuteScalar4Command(totalpresent);
    //                                                if (attendance == "")
    //                                                {
    //                                                    attendance = "0";
    //                                                }
    //                                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
    //                                                 string sql1 = "";
    //                                                 if (attendance_type != "10")
    //                                                 {
    //                                                     sql1 = string.Format(@"select count(Present) from tblstudentattendencedetails where day_status=1 and attendencemonth='January' and acadmic_year={0} and studentcode={1} and Present='P'", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));

    //                                                 }
    //                                                 else
    //                                                 {
    //                                                     sql1 = string.Format(@"select jan from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]),standard);
    //                                                 }
    //                                                      days = operation.ExecuteScalar4Command(sql1);

    //                                                totaldays = totaldays + (Convert.ToInt32(days == "" ? "0" : days));
    //                                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days == "" ? "0" : days) + "</td>");
    //                                            }
    //                                            else if (w == 3)
    //                                            {
    //                                                sb.Append("<td style='width:5%;' class='signborder'>FEB</td>");
    //                                                string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails"));
    //                                                if (attendance_type != "10")
    //                                                {
    //                                                    totalpresent = string.Format(@"select count(distinct attendencedate) from tblstudentattendencedetails where attendencemonth='February' and day_status=1
    //and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}'", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]));
    //                                                }
    //                                                else
    //                                                {
    //                                                    totalpresent = string.Format(@"select present from tblstudentattendencedetails where  attendencemonth=2 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
    //                                                }
    //                                                attendance = operation.ExecuteScalar4Command(totalpresent);
    //                                                if (attendance == "")
    //                                                {
    //                                                    attendance = "0";
    //                                                }
    //                                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
    //                                                  string sql1 = "";
    //                                                  if (attendance_type != "10")
    //                                                  {
    //                                                      sql1 = string.Format(@"select Present from tblstudentattendencedetails where day_status=1 and attendencemonth='February' and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));
    //                                                  }
    //                                                  else
    //                                                  {
    //                                                      sql1 = string.Format(@"select feb from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]),standard);
    //                                                  }
    //                                                     days = operation.ExecuteScalar4Command(sql1);

    //                                                totaldays = totaldays + (Convert.ToInt32(days == "" ? "0" : days));
    //                                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days == "" ? "0" : days) + "</td>");
    //                                            }
    //                                            else if (w == 4)
    //                                            {
    //                                                string sql1 = "";
    //                                                sb.Append("<td style='width:5%; ' class='signborder'>MAR</td>");
    //                                                 string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails"));
    //                                                 if (attendance_type != "10")
    //                                                 {
    //                                                     totalpresent = string.Format(@"select count(distinct attendencedate) from tblstudentattendencedetails where attendencemonth='March' and day_status=1
    //and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}'", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]));
    //                                                 }
    //                                                 else
    //                                                 {
    //                                                     totalpresent = string.Format(@"select present from tblstudentattendencedetails where  attendencemonth=3 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
    //                                                 }
    //                                                attendance = operation.ExecuteScalar4Command(totalpresent);
    //                                                if (attendance == "")
    //                                                {
    //                                                    attendance = "0";
    //                                                }
    //                                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
    //                                                if (attendance_type != "10")
    //                                                {
    //                                                    sql1 = string.Format(@"select Present from tblstudentattendencedetails where day_status=1 and attendencemonth='March' and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));
    //                                                }
    //                                                else
    //                                                {
    //                                                    sql1 = string.Format(@"select march from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]),standard);
    //                                                }
    //                                                     days = operation.ExecuteScalar4Command(sql1);

    //                                                totaldays = totaldays + (Convert.ToInt32(days == "" ? "0" : days));
    //                                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days == "" ? "0" : days) + "</td>");
    //                                            }
    //                                            else if (w == 5)
    //                                            {
    //                                                sb.Append("<td style='width:5%; ' class='signborder'>APR</td>");
    //                                                 string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails"));
    //                                                 if (attendance_type != "10")
    //                                                 {
    //                                                     totalpresent = string.Format(@"select count(distinct attendencedate) from tblstudentattendencedetails where attendencemonth='April' and day_status=1
    //and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}'", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]));
    //                                                 }
    //                                                 else
    //                                                 {
    //                                                     totalpresent = string.Format(@"select present from tblstudentattendencedetails where  attendencemonth=4 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
    //                                                 }
    //                                                attendance = operation.ExecuteScalar4Command(totalpresent);
    //                                                if (attendance == "")
    //                                                {
    //                                                    attendance = "0";
    //                                                }
    //                                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
    //                                                  string sql1 = "";
    //                                                  if (attendance_type != "10")
    //                                                  {
    //                                                      sql1 = string.Format(@"select Present from tblstudentattendencedetails where day_status=1 and attendencemonth='April' and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));
    //                                                  }
    //                                                  else
    //                                                  {
    //                                                      sql1 = string.Format(@"select april from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]),standard);
    //                                                  }
    //                                                      days = operation.ExecuteScalar4Command(sql1);

    //                                                totaldays = totaldays + (Convert.ToInt32(days == "" ? "0" : days));
    //                                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days == "" ? "0" : days) + "</td>");
    //                                            }
    //                                            else if (w == 6)
    //                                            {
    //                                                 string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails"));
    //                                                 if (attendance_type != "10")
    //                                                 {
    //                                                     totalpresent = string.Format(@"select count(present) Attendance from tblstudentattendencedetails where day_status=1 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));

    //                                                 }
    //                                                 else
    //                                                 {
    //                                                     totalpresent = string.Format(@"select sum(convert(int,present))present from tblstudentattendencedetails where acadmic_year={0} and 
    //studentcode={1}  and attendencemonth in(11,12,1,2,3,4) ", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
    //                                                 }

    //                                                attendance = operation.ExecuteScalar4Command(totalpresent);
    //                                                if (attendance == "")
    //                                                {
    //                                                    attendance = "0";
    //                                                }
    //                                                sb.Append("<td style='width:5%;' class='signborder'>TOTAL</td>");
    //                                                sb.Append("<td class='lefttopborder'>" + Convert.ToString(attendance) + "</td>");
    //                                                sb.Append("<td style='width:5%;' class='lefttopborder'>" + Convert.ToString(totaldays) + "</td>");
    //                                            }
    //                                            else if (w == 7)
    //                                            {
    //                                                sb.Append("<td colspan='3' class='lefttopborder' style='text-align:right; width:20%'>Height in feet and inches: </td>");
    //                                                //sb.Append("<td colspan='3' class='lefttopborder' style='text-align:right; width:20%'>Height in feet and inches:  " + Convert.ToString(dtnew.Rows[0]["height"]).ToUpper() + "</td>");
    //                                            }
    //                                            else if (w == 8)
    //                                            {
    //                                                sb.Append("<td colspan='3' class='lefttopborder' style='text-align:right;'>Weight in kg : </td>");
    //                                               // sb.Append("<td colspan='3' class='lefttopborder' style='text-align:right;'>Weight in kg : " + Convert.ToString(dtnew.Rows[0]["weight"]).ToUpper() + "</td>");
    //                                            }
    //                                            else if (w == 9)
    //                                            {
    //                                                sb.Append("<td class='signborder' colspan='3'>&nbsp;</td>");
    //                                            }
    //                                            else
    //                                            {
    //                                                sb.Append("<td class='signborder'>&nbsp;</td>");
    //                                                sb.Append("<td class='signborder'>&nbsp;</td>");
    //                                                sb.Append("<td style='width:5%;' class='signborder'>-</td>");
    //                                            }
    //                                        }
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
    //                        sb.Append("<td class='signborder'>-</td>"); sb.Append("<td class='signborder'>-</td>");
    //                        sb.Append("<td class='signborder'>-</td>"); sb.Append("<td class='signborder'>-</td>");
    //                        sb.Append("<td class='signborder'>-</td>"); sb.Append("<td class='signborder'>-</td>");
    //                        if (w == 0)
    //                            sb.Append("<td class='signborder'><b>SPECIAL PROGRESS</b></td>");
    //                        else if (w == 3)
    //                            sb.Append("<td class='signborder'> <b>INTEREST/HOBBIES </b></td>");
    //                        else if (w == 6)
    //                            sb.Append("<td class='signborder'><b>IMPROVEMENT NEEDED</b></td>");
    //                        else
    //                            sb.Append("<td class='signborder'>&nbsp;</td>");
    //                        string totalpresent = "";
    //                        string attendance = "";
    //                        if (semester == "1" || semester == "3")
    //                        {
    //                            if (w == 0)
    //                            {
    //                                sb.Append("<td style='width:5%; ' class='signborder'>JUN</td>");
    //                                  string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails"));
    //                                  if (attendance_type != "10")
    //                                  {
    //                                      totalpresent = string.Format(@"select count(distinct attendencedate) from tblstudentattendencedetails where attendencemonth='June' and day_status=1
    //and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}'", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]));
    //                                  }
    //                                  else
    //                                  {
    //                                      totalpresent = string.Format(@"select present from tblstudentattendencedetails where  attendencemonth=6 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
    //                                  }
    //                                attendance = operation.ExecuteScalar4Command(totalpresent);
    //                                if (attendance == "")
    //                                {
    //                                    attendance = "0";
    //                                }
    //                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
    //                                  string sql1 = "";
    //                                  if (attendance_type != "10")
    //                                  {
    //                                      sql1 = string.Format(@"select count(Present) from tblstudentattendencedetails where day_status=1 and attendencemonth='June' and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));
    //                                  }
    //                                  else
    //                                  {
    //                                      sql1 = string.Format(@"select june from tblWorkingDayMaster where batch_code={0} and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]),standard);
    //                                  }
    //                                    days = operation.ExecuteScalar4Command(sql1);

    //                                totaldays = totaldays + (Convert.ToInt32(days == "" ? "0" : days));
    //                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days == "" ? "0" : days) + "</td>");
    //                            }
    //                            else if (w == 1)
    //                            {
    //                                sb.Append("<td class='signborder'>JUL</td>");
    //                                string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails"));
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
    //                                string sql1 = "";
    //                                if (attendance_type != "10")
    //                                {
    //                                    sql1 = string.Format(@"select count(Present) from tblstudentattendencedetails where day_status=1 and attendencemonth='July' and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));

    //                                }
    //                                else
    //                                {
    //                                    sql1 = string.Format(@"select July from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]),standard);
    //                                }
    //                                days = operation.ExecuteScalar4Command(sql1);

    //                                totaldays = totaldays + (Convert.ToInt32(days == "" ? "0" : days));
    //                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days == "" ? "0" : days) + "</td>");
    //                            }
    //                            else if (w == 2)
    //                            {string sql1="";
    //                                sb.Append("<td class='signborder'>AUG</td>");
    //                                 string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails"));
    //                                 if (attendance_type != "10")
    //                                 {
    //                                     totalpresent = string.Format(@"select count(distinct attendencedate) from tblstudentattendencedetails where attendencemonth='August' and day_status=1
    //and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}'", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]));
    //                                 }
    //                                 else
    //                                 {
    //                                     totalpresent = string.Format(@"select present from tblstudentattendencedetails where  attendencemonth=8 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
    //                                 }
    //                                attendance = operation.ExecuteScalar4Command(totalpresent);
    //                                if (attendance == "")
    //                                {
    //                                    attendance = "0";
    //                                }
    //                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
    //                                if (attendance_type != "10")
    //                                {
    //                                    sql1 = string.Format(@"select Present from tblstudentattendencedetails where day_status=1 and attendencemonth='August' and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));

    //                                }
    //                                else
    //                                {
    //                                    sql1 = string.Format(@"select aug from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]),standard);
    //                                }
    //                                days = operation.ExecuteScalar4Command(sql1);

    //                                totaldays = totaldays + (Convert.ToInt32(days == "" ? "0" : days));
    //                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days == "" ? "0" : days) + "</td>");
    //                            }
    //                            else if (w == 3)
    //                            {
    //                                string sql1 = "";
    //                                sb.Append("<td class='signborder'>SEP</td>");
    //                                  string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails"));
    //                                  if (attendance_type != "10")
    //                                  {
    //                                      totalpresent = string.Format(@"select count(distinct attendencedate) from tblstudentattendencedetails where attendencemonth='September' and day_status=1
    //and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}'", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]));
    //                                  }
    //                                  else
    //                                  {
    //                                      totalpresent = string.Format(@"select present from tblstudentattendencedetails where  attendencemonth=9 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
    //                                  }
    //                                attendance = operation.ExecuteScalar4Command(totalpresent);
    //                                if (attendance == "")
    //                                {
    //                                    attendance = "0";
    //                                }
    //                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
    //                                if (attendance_type != "10")
    //                                {
    //                                    sql1 = string.Format(@"select Present from tblstudentattendencedetails where day_status=1 and attendencemonth='September' and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));

    //                                }
    //                                else
    //                                {
    //                                    sql1 = string.Format(@"select sep from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]),standard);
    //                                }
    //                                days = operation.ExecuteScalar4Command(sql1);

    //                                totaldays = totaldays + (Convert.ToInt32(days == "" ? "0" : days));
    //                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days == "" ? "0" : days) + "</td>");
    //                            }
    //                            else if (w == 4)
    //                            {
    //                                string sql1 = "";
    //                                sb.Append("<td class='signborder'>OCT</td>");
    //                                  string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails"));
    //                                  if (attendance_type != "10")
    //                                  {
    //                                      totalpresent = string.Format(@"select count(distinct attendencedate) from tblstudentattendencedetails where attendencemonth='October' and day_status=1
    //and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}'", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]));
    //                                  }
    //                                  else
    //                                  {
    //                                      totalpresent = string.Format(@"select present from tblstudentattendencedetails where  attendencemonth=10 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
    //                                  }
    //                                attendance = operation.ExecuteScalar4Command(totalpresent);
    //                                if (attendance == "")
    //                                {
    //                                    attendance = "0";
    //                                }
    //                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
    //                                if (attendance_type != "10")
    //                                {
    //                                    sql1 = string.Format(@"select Present from tblstudentattendencedetails where day_status=1 and attendencemonth='October' and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));
    //                                }
    //                                else
    //                                {
    //                                    sql1 = string.Format(@"select oct from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]),standard);
    //                                }
    //                                      days = operation.ExecuteScalar4Command(sql1);

    //                                totaldays = totaldays + (Convert.ToInt32(days == "" ? "0" : days));
    //                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days == "" ? "0" : days) + "</td>");
    //                            }
    //                            else if (w == 6)
    //                            {
    //                                 string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails"));
    //                                 if (attendance_type != "10")
    //                                 {
    //                                     totalpresent = string.Format(@"select count(present) Attendance from tblstudentattendencedetails where day_status=1 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));

    //                                 }
    //                                 else
    //                                 {
    //                                     totalpresent = string.Format(@"select sum(convert(int,present))present from tblstudentattendencedetails where acadmic_year={0} and 
    //studentcode={1} and attendencemonth between 6 and 10 ", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);

    //                                 }
    //                                attendance = operation.ExecuteScalar4Command(totalpresent);
    //                                if (attendance == "")
    //                                {
    //                                    attendance = "0";
    //                                }
    //                                sb.Append("<td class='signborder'><b>TOTAL</b></td>");
    //                                sb.Append("<td class='signborder'>" + Convert.ToString(attendance) + "</td>");
    //                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(totaldays) + "</td>");
    //                            }
    //                            else if (w == 7)
    //                            {
    //                                sb.Append("<td colspan='3' class='lefttopborder' style='text-align:right; width:20%'>Height in feet and inches:  </td>");
    //                                // sb.Append("<td colspan='3' class='lefttopborder' style='text-align:right; width:20%'>Height in feet and inches:  " + Convert.ToString(dtnew.Rows[0]["height"]).ToUpper() + "</td>");
    //                            }
    //                            else if (w == 8)
    //                            {
    //                                sb.Append("<td colspan='3' class='lefttopborder' style='text-align:right;'>Weight in kg : </td>");
    //                               // sb.Append("<td colspan='3' class='lefttopborder' style='text-align:right;'>Weight in kg : " + Convert.ToString(dtnew.Rows[0]["weight"]).ToUpper() + "</td>");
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
    //                        else if (semester == "2" || semester == "4")
    //                        {

    //                            if (w == 0)
    //                            {
    //                                sb.Append("<td style='width:5%;' class='signborder'>NOV</td>");
    //                                  string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails"));
    //                                  if (attendance_type != "10")
    //                                  {
    //                                      totalpresent = string.Format(@"select count(distinct attendencedate) from tblstudentattendencedetails where attendencemonth='November' and day_status=1
    //and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}'", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]));

    //                                  }
    //                                  else
    //                                  {
    //                                      totalpresent = string.Format(@"select present from tblstudentattendencedetails where  attendencemonth=11 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
    //                                  }
    //                                attendance = operation.ExecuteScalar4Command(totalpresent);
    //                                if (attendance == "")
    //                                {
    //                                    attendance = "0";
    //                                }
    //                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
    //                                 string sql1 = "";
    //                                 if (attendance_type != "10")
    //                                 {
    //                                     sql1 = string.Format(@"select Present from tblstudentattendencedetails where day_status=1 and attendencemonth='November' and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));

    //                                 }
    //                                 else
    //                                 {
    //                                     sql1 = string.Format(@"select nov from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]),standard);
    //                                 }
    //                                days = operation.ExecuteScalar4Command(sql1);

    //                                totaldays = totaldays + (Convert.ToInt32(days == "" ? "0" : days));
    //                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days == "" ? "0" : days) + "</td>");
    //                            }
    //                            else if (w == 1)
    //                            {
    //                                sb.Append("<td style='width:5%;' class='signborder'>DEC</td>");
    //                                  string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails"));
    //                                  if (attendance_type != "10")
    //                                  {
    //                                      totalpresent = string.Format(@"select count(distinct attendencedate) from tblstudentattendencedetails where attendencemonth='December' and day_status=1
    //and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}'", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]));
    //                                  }
    //                                  else
    //                                  {
    //                                      totalpresent = string.Format(@"select present from tblstudentattendencedetails where  attendencemonth=12 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
    //                                  }
    //                                attendance = operation.ExecuteScalar4Command(totalpresent);
    //                                if (attendance == "")
    //                                {
    //                                    attendance = "0";
    //                                }
    //                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
    //                                  string sql1 = "";
    //                                  if (attendance_type != "10")
    //                                  {
    //                                      sql1 = string.Format(@"select Present from tblstudentattendencedetails where day_status=1 and attendencemonth='December' and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));
    //                                  }
    //                                  else
    //                                  {
    //                                      sql1 = string.Format(@"select dec from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]),standard);
    //                                  }
    //                                    days = operation.ExecuteScalar4Command(sql1);

    //                                totaldays = totaldays + (Convert.ToInt32(days == "" ? "0" : days));
    //                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days == "" ? "0" : days) + "</td>");
    //                            }
    //                            else if (w == 2)
    //                            {
    //                                sb.Append("<td style='width:5%;' class='signborder'>JAN</td>");
    //                                string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails"));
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
    //                                  string sql1 = "";
    //                                  if (attendance_type != "10")
    //                                  {
    //                                      sql1 = string.Format(@"select Present from tblstudentattendencedetails where day_status=1 and attendencemonth='January' and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));
    //                                  }
    //                                  else
    //                                  {
    //                                      sql1 = string.Format(@"select jan from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]),standard);
    //                                  }
    //                                      days = operation.ExecuteScalar4Command(sql1);

    //                                totaldays = totaldays + (Convert.ToInt32(days == "" ? "0" : days));
    //                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days == "" ? "0" : days) + "</td>");
    //                            }
    //                            else if (w == 3)
    //                            {
    //                                sb.Append("<td style='width:5%;' class='signborder'>FEB</td>");
    //                                 string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails"));
    //                                 if (attendance_type != "10")
    //                                 {
    //                                     totalpresent = string.Format(@"select count(distinct attendencedate) from tblstudentattendencedetails where attendencemonth='july' and day_status=1
    //and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}'", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]));
    //                                 }
    //                                 else
    //                                 {
    //                                     totalpresent = string.Format(@"select present from tblstudentattendencedetails where  attendencemonth=2 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
    //                                 }
    //                                attendance = operation.ExecuteScalar4Command(totalpresent);
    //                                if (attendance == "")
    //                                {
    //                                    attendance = "0";
    //                                }
    //                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
    //                                 string sql1 = "";
    //                                 if (attendance_type != "10")
    //                                 {
    //                                     sql1 = string.Format(@"select Present from tblstudentattendencedetails where day_status=1 and attendencemonth='February' and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));
    //                                 }
    //                                 else
    //                                 {
    //                                     sql1 = string.Format(@"select feb from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]),standard);
    //                                 }
    //                                      days = operation.ExecuteScalar4Command(sql1);

    //                                totaldays = totaldays + (Convert.ToInt32(days == "" ? "0" : days));
    //                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days == "" ? "0" : days) + "</td>");
    //                            }
    //                            else if (w == 4)
    //                            {
    //                                sb.Append("<td style='width:5%; ' class='signborder'>MAR</td>");
    //                                 string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails"));
    //                                 if (attendance_type != "10")
    //                                 {
    //                                     totalpresent = string.Format(@"select count(distinct attendencedate) from tblstudentattendencedetails where attendencemonth='july' and day_status=1
    //and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}'", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]));
    //                                 }
    //                                 else
    //                                 {
    //                                     totalpresent = string.Format(@"select present from tblstudentattendencedetails where  attendencemonth=3 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
    //                                 }
    //                                attendance = operation.ExecuteScalar4Command(totalpresent);
    //                                if (attendance == "")
    //                                {
    //                                    attendance = "0";
    //                                }
    //                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
    //                                 string sql1 = "";
    //                                 if (attendance_type != "10")
    //                                 {
    //                                     sql1 = string.Format(@"select count(Present) from tblstudentattendencedetails where day_status=1 and attendencemonth='March' and acadmic_year={0} and studentcode={1} and Present='P'", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));

    //                                 }
    //                                 else
    //                                 {
    //                                     sql1 = string.Format(@"select march from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]),standard);
    //                                 }
    //                                days = operation.ExecuteScalar4Command(sql1);

    //                                totaldays = totaldays + (Convert.ToInt32(days == "" ? "0" : days));
    //                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days == "" ? "0" : days) + "</td>");
    //                            }
    //                            else if (w == 5)
    //                            {
    //                                sb.Append("<td style='width:5%;' class='signborder'>APR</td>");
    //                                  string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails"));
    //                                  if (attendance_type != "10")
    //                                  {
    //                                      totalpresent = string.Format(@"select count(distinct attendencedate) from tblstudentattendencedetails where attendencemonth='july' and day_status=1
    //and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}'", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]));
    //                                  }
    //                                  else
    //                                  {
    //                                      totalpresent = string.Format(@"select present from tblstudentattendencedetails where  attendencemonth=4 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
    //                                  }
    //                                attendance = operation.ExecuteScalar4Command(totalpresent);
    //                                if (attendance == "")
    //                                {
    //                                    attendance = "0";
    //                                }
    //                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
    //                                string sql1 = "";
    //                                if (attendance_type != "10")
    //                                {
    //                                    sql1 = string.Format(@"select count(Present) from tblstudentattendencedetails where day_status=1 and attendencemonth='April' and acadmic_year={0} and studentcode={1} and Present='P'", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));
    //                                }
    //                                else
    //                                {
    //                                    sql1 = string.Format(@"select april from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]),standard);
    //                                }
    //                                      days = operation.ExecuteScalar4Command(sql1);

    //                                totaldays = totaldays + (Convert.ToInt32(days == "" ? "0" : days));
    //                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days == "" ? "0" : days) + "</td>");
    //                            }
    //                            else if (w == 6)
    //                            {
    //                                 string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails"));
    //                                 if (attendance_type != "10")
    //                                 {
    //                                     totalpresent = string.Format(@"select count(present) Attendance from tblstudentattendencedetails where day_status=1 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));
    //                                 }
    //                                 else
    //                                 {
    //                                     totalpresent = string.Format(@"select sum(convert(int,present))present from tblstudentattendencedetails where acadmic_year={0} and 
    //studentcode={1}  and attendencemonth in(11,12,1,2,3,4) ", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);

    //                                 }
    //                                    attendance = operation.ExecuteScalar4Command(totalpresent);
    //                                sb.Append("<td class='signborder'><b>TOTAL</b></td>");
    //                                sb.Append("<td class='signborder'>" + Convert.ToString(attendance) + "</td>");
    //                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(totaldays) + "</td>");
    //                            }
    //                            else if (w == 7)
    //                            {
    //                                sb.Append("<td colspan='3' class='lefttopborder' style='text-align:left; width:20%'>Height in feet and inches:  </td>");
    //                                // sb.Append("<td colspan='3' class='lefttopborder' style='text-align:left; width:20%'>Height in feet and inches:  " + Convert.ToString(dtnew.Rows[0]["height"]).ToUpper() + "</td>");
    //                            }
    //                            else if (w == 8)
    //                            {
    //                                sb.Append("<td colspan='3' class='lefttopborder' style='text-align:left;'>Weight in kg : </td>");
    //                               // sb.Append("<td colspan='3' class='lefttopborder' style='text-align:left;'>Weight in kg : " + Convert.ToString(dtnew.Rows[0]["weight"]).ToUpper() + "</td>");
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
    //                if (stand == 1)
    //                {
    //                    sb.Append("<tr>");
    //                    sb.Append("<td colspan='7' class='topborder'>&nbsp;</td>");
    //                    sb.Append("<td class='lefttopborder'>&nbsp;</td>");
    //                    sb.Append("<td colspan='3' class='lefttopborder' style='text-align:right; width:20%'>Height in feet and inches: </td>");
    //                   // sb.Append("<td colspan='3' class='lefttopborder' style='text-align:right; width:20%'>Height in feet and inches:  " + Convert.ToString(dtnew.Rows[0]["height"]).ToUpper() + "</td>");
    //                    sb.Append("</tr>");
    //                    sb.Append("<tr>");
    //                    sb.Append("<td colspan='7' class='topborder'>&nbsp;</td>");
    //                    sb.Append("<td class='lefttopborder'>&nbsp;</td>");
    //                    sb.Append("<td colspan='3' class='lefttopborder' style='text-align:right;'>Weight in kg :</td>");
    //                    //sb.Append("<td colspan='3' class='lefttopborder' style='text-align:right;'>Weight in kg : " + Convert.ToString(dtnew.Rows[0]["weight"]).ToUpper() + "</td>");
    //                    sb.Append("</tr>");
    //                }
    //                sb.Append("</table>");
    //                sb.Append("</div>");
    //                sb.Append("<div style='margin-top:25px; ' class='leftbottomrightborder'>");
    //                sb.Append("<table cellSpacing='0' cellPadding='2' style='font-size:11.0pt; font-family:Calibri; width:100%; background:white;'>");
    //                #region grades
    //                sb.Append("<tr>");
    //                sb.Append("<tr><td colspan='6' style='width:25%;' align='center' class='bottomtopborder'>INTERPRETATION OF GRADES</td>");
    //                sb.Append("<td class='leftbottomtopborder'></td>");
    //                sb.Append("<td rowspan='4' style='vertical-align:bottom; width:15%;' align='center' class='lefttopborder'><b>Class Teacher's<br/> Signature </b></td>");
    //                sb.Append("<td rowspan='4' style='vertical-align:bottom; width:15%;' align='center' class='lefttopborder'><b>Head Master<br/>Signature </b></td>");
    //                sb.Append("<td rowspan='4' style='vertical-align:bottom; width:15%;' align='center' class='lefttopborder'><b>Parents <br/>Signature </b></td>");
    //                sb.Append("</tr>");
    //                sb.Append("<tr>");
    //                sb.Append("<td style='width:2%;' >A1</td>");
    //                sb.Append("<td style='width:8%;' class='leftborder'>91% - 100%</td>");
    //                sb.Append("<td style='width:2%;' class='leftborder'>B2</td>");
    //                sb.Append("<td style='width:8%;' class='leftborder'>61% - 70%</td>");
    //                sb.Append("<td style='width:2%;' class='leftborder'>D</td>");
    //                sb.Append("<td style='width:8%;' class='leftborder'>33% - 40%</td>");
    //                if (semester != "1" || semester != "4" || semester != "3")
    //                {
    //                    sb.Append("<td style='width:30%; text-align:left;' class='leftborder'> </td>");
    //                }
    //                else
    //                {
    //                    sb.Append("<td style='width:18%; text-align:left;'  class='leftborder'>PASSED & PROMOTED TO STANDARD&emsp;&emsp;" + clas_roman + "&nbsp;" + Convert.ToString(dtnew.Rows[0]["Division"]).ToUpper() + "</td>");
    //                }
    //                    sb.Append("</tr>");
    //                sb.Append("<tr>");
    //                sb.Append("<td style='width:2%;' class='topborder'>A2</td>");
    //                sb.Append("<td style='width:8%;' class='signborder'>81% - 90%</td>");
    //                sb.Append("<td style='width:2%;' class='signborder'>C1</td>");
    //                sb.Append("<td style='width:8%;' class='signborder'>51% - 60%</td>");
    //                sb.Append("<td style='width:2%;' class='signborder'>E1</td>");
    //                sb.Append("<td style='width:8%;' class='signborder'>21% - 32%</td>");
    //                if (reopen != "" && reopen != "-")
    //                {
    //                    sb.Append("<td style='width:18%; text-align:left;' class='signborder'>School Reopen On:" + reopen + "</td>");
    //                }
    //                else
    //                {
    //                    sb.Append("<td style='width:18%; text-align:left;' class='signborder'></td>");
    //                }
    //                sb.Append("</tr>");
    //                sb.Append("<tr>");
    //                sb.Append("<td style='width:2%;' class='topborder'>B1</td>");
    //                sb.Append("<td style='width:8%;' class='signborder'>71% - 80%</td>");
    //                sb.Append("<td style='width:2%;' class='signborder'>C2</td>");
    //                sb.Append("<td style='width:8%;' class='signborder'>41% - 50%</td>");
    //                sb.Append("<td style='width:2%;' class='signborder'>E2</td>");
    //                sb.Append("<td style='width:8%;' class='signborder'>0% - 20%</td>");
    //                if (curdate != "" || curdate != "-")
    //                {
    //                    sb.Append("<td style='width:18%; text-align:left' class='signborder'>Result Declared On :" + curdate + "</td>");
    //                }
    //                else
    //                {
    //                    sb.Append("<td style='width:18%; text-align:left' class='signborder'></td>");
    //                }
    //                sb.Append("</tr>");
    //                #endregion
    //                sb.Append("</table>");
    //                sb.Append("</div>");
    //                sb.Append("</div>");
    //                if (dtfiler.Rows.Count - 1 > y)
    //                    sb.Append("<p style='page-break-after:always'></p>");
    //            }
    //            using (StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + FileName + ".html", false))
    //            {
    //                sw.WriteLine(sb);
    //                sw.Close();
    //                sb = null;
    //            }
    //        }
    //        catch (Exception m)
    //        {

    //        }
    //        return FileName + ".html";
    //    }

    public static string Getgradeandpoints(decimal total, decimal outofmarks, decimal percent)
    {
        OperationClass operation = new OperationClass();
        string Grade = "";
        try
        {
            //DataTable dtgrade = operation.GetTable4Command("select * from tblGradePREPRIMARY");

            DataTable dtgrade = operation.GetTable4Command("select * from tblGrade");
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

    [WebMethod]
    public static List<string> GetBatchCodeOnKeyEnter(string BatchCode)
    {
        List<string> ilist = new List<string>();
        OperationClass opration = new OperationClass();
        try
        {
            string selectstatment = string.Format(@"select BatchId,batchCode from tblbatchcodemaster where ltrim(rtrim(batchcode)) like '{1}%' and acadmic_year={0} and ltrim(rtrim(batchcode)) not like 'prim%' and ltrim(rtrim(batchcode)) not like 'seco%'", Convert.ToInt32(HttpContext.Current.Session["Year"]), BatchCode.Trim());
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

    public static string CreateHTMLFile(DataTable dt, string semester, string batchid, string Address, string SchoolName, string standard, string division, string FileName, string batchcode, Int32 stand, string reopen, string curdate)
    {
        Int32 i = 0;
        OperationClass operation = new OperationClass();
        try
        {
            string dataLogo = "";
            string path = HttpContext.Current.Server.MapPath("../Images/Picture3.png");
            string GetRemarks = "";
            DataTable DTRemakrs = new DataTable();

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
            string nextstd = string.Format(@"select distinct roman_keyword from  tblclassmaster  where acadmic_year={0} and 
batchCode='{1}' and class_name=ltrim(rtrim('{2}'))",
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
                sb.Append("<style type='text/css'>  .outertabletoptd  { text-align: center; border: solid 2px; border-color:#000000; border-left:0; } ");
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
                sb.Append("div { border-top:solid 1px; border-bottom:solid 2px;  }");
                sb.Append("</style>");
                sb.Append("</head>");
                sb.Append("<div style='font-size:8.0pt; font-family:Calibri; border: solid 2px;'>");
                sb.Append("<table cellSpacing='0' cellPadding='2' style='font-size:30.0pt; font-family:Lucida Fax; width:100%;'>");
                sb.Append("<tr>");
                //sb.Append("<tr>");
                //sb.Append("<td rowspan='5' style='text-align:left; width:18%;' >");
                //sb.Append("<img style='width:83px;height:80px;margin-bottom:6px;margin-bottom: 6px;margin-top:6px;margin-left:6px;' src=\"" + MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/Picture3.png")) + "\"/></td>");
                //sb.Append("<td style='font-family:Times New Roman; font-size:14pt; text-align:center;  padding-right: 53px;color:#17365D'><b>&nbsp;&nbsp;&nbsp;</b></td>");
                //sb.Append("</tr>");
                //sb.Append("<tr><td style='font-family:Cooper Black; font-size:25pt; text-align:left;   padding-left: 160px;'><b>" + name + "</b></td></tr>");
                //sb.Append("<tr><td style='font-family:Times New Roman;font-size:13pt; padding-left: 100px;text-align:left; color:#17365D;'><b>" + address + "</b> </td></tr>");                
                //string moti = string.Format(@" https://barcode.tec-it.com/barcode.ashx?data=Name%3A{1}%0AStudent+Code%3A{0}%0AGR+Number%3A+{2}&code=QRCode&translate-esc=true&imagetype=Png&dmsize=Default&eclevel=L", dt.Rows[0]["student_code"], dt.Rows[0]["Name"], dt.Rows[0]["GRNumber"]);
                //sb.Append("<td align='left'><img style='width:85px;height:78px;margin-left: 746px;margin-top: -78px;' src=\"" + moti + "\"/></td></tr></div>");
                //sb.Append("<tr><td  >");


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
                //sb.Append("</tr>");
                #region remarks

                GetRemarks = string.Format(@"select specialprogress,interesthobbies,improvement from tblStudentsRemarksDetailsForResult where acadmic_year={0} and
                studentcode='{1}'  and semester='{2}'", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToString(dtnew.Rows[0]["Student_code"]), semester);
                DTRemakrs = operation.GetTable4Command(GetRemarks);

                #endregion remarks

            
                if (semester == "1")
                {
                    sb.Append("<center><font size='4 px'; family='calibri'>");
                    sb.Append("PROGRESS REPORT FOR THE SECOND TERM EXAMINATION");
                    sb.Append("</font></center>");
                }
                else if (semester == "3")
                {
                    sb.Append("<center><font size='4 px'; family='calibri' style='margin-right: 150px;'>");
                    sb.Append("PROGRESS REPORT FOR THE FIRST TERM  EXAMINATION");
                    sb.Append("</font></center>");
                }
                else if (semester == "4")
                {
                    sb.Append("<center><font size='4 px'; family='calibri'>");
                    sb.Append("PROGRESS REPORT FOR THE SECOND UNIT TEST EXAMINATION");
                    sb.Append("</font></center>");
                }
                else
                {
                    sb.Append("<center><font size='4 px'; family='calibri'>");
                    sb.Append("PROGRESS REPORT FOR THE SECOND SEMESTER EXAMINATION");
                    sb.Append("</font></center>");
                }




                sb.Append("</td></tr>");

                sb.Append("</table>");










                sb.Append("<div>");
                sb.Append("<table cellSpacing='0' cellPadding='2' style='font-size:11.0pt; font-family:Calibri; width:100%;'>");
                sb.Append("<tr>");
                sb.Append("<td style=' width:5%;background:grey;' class='rightborder'><b>STD.</b></td>");
                sb.Append("<td style=' width:5%;background:grey;' class='rightborder'><b>DIV.</b></td>");
                sb.Append("<td style=' width:7%;background:grey;'  class='rightborder'><b>ROLL NO.</b></td>");
                //sb.Append("<td style=' width:8%;background:grey;' class='rightborder' ><b>G.R. NO.</b></td>");
                //sb.Append("<td style=' width:7%' class='rightborder' ><b>CODE</b></td>");
                //sb.Append("<td style=' width:7%;background:grey;' class='rightborder' ><b>UID No.</b></td>");
                sb.Append("<td style=' width:25%;background:grey;' class='rightborder'><b>STUDENT'S NAME</b></td>");
                sb.Append("<td style=' width:13%;background:grey;' class='rightborder'><b>ACADEMIC YEAR</b></td>");
                sb.Append("<td style=' width:13%;background:grey;' class='rightborder'><b>SECTION</b></td>");
                sb.Append("<td style=' width:12%;background:grey;'  class='rightborder'><b>DATE OF BIRTH</b></td>");
                sb.Append("</tr>");
                sb.Append("<tr>");
                sb.Append("<td style=' width:5%' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["std"]).ToUpper() + "</td>");
                sb.Append("<td style=' width:5%' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["Division"]).ToUpper() + "</td>");
                sb.Append("<td style=' width:7%' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["RN"]==DBNull.Value  ? "0" :dtnew.Rows[0]["RN"]).ToUpper() + "</td>");
                //sb.Append("<td style=' width:8%' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["GRNumber"]).ToUpper() + "</td>");
                //sb.Append("<td style=' width:7%' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["Student_Code"]).ToUpper() + "</td>");
                //sb.Append("<td style=' width:8%' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["UID"] == DBNull.Value ? "" : dtnew.Rows[0]["UID"]).ToUpper() + "</td>");
                sb.Append("<td style=' width:25%' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["Name"]).ToUpper() + "</td>");
                sb.Append("<td style=' width:13%' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["acadmicyear"]).ToUpper() + "</td>");
                sb.Append("<td style=' width:13%' class='righttopborder'>" + Convert.ToString(batchcode).ToUpper() + "</td>");
                sb.Append("<td style=' width:12%' class='topborder'>" + Convert.ToString(dtnew.Rows[0]["BirthDate"] == DBNull.Value ? "0" : dtnew.Rows[0]["BirthDate"]) + "</td>");
                sb.Append("</tr>");
                sb.Append("</table>");
                sb.Append("</div>");
                //sb.Append("<br/>");
                sb.Append("<div style='margin-top:-2px;' >");
                sb.Append("<table cellSpacing='0'cellPadding='2' style='font-size:11.0pt; font-family:Calibri; width:100%;'>");
                sb.Append("  <tr>");
                sb.Append("  <td rowspan='2' style='width:20%;background:grey;'class='topborder' >   <b>       SUBJECTS</b>       </td>");

                sb.Append("  <td rowspan='2' style='width:10%;background:grey;'class='lefttopborder' >   <b>       OUT OF</b>       </td>");

                sb.Append("<td  style='width:10%;background:grey;' rowspan='2' class='lefttopborder'>    <b>      GRADES   </b>     </td>");
                sb.Append("<td colspan='1' rowspan='2'  style='width:40%;background:grey;' class='lefttopborder'> <b>  TEACHERS REMARKS  </b>      </td>");
                sb.Append("<td colspan='3' style='width:29%;background:grey;' class='lefttopborder'>    <b>         ATTENDANCE     </b>   </td>");
                sb.Append("</tr>");
                sb.Append("<tr>");

                sb.Append("<td class='signborder' style='width:6%;font-size:10.0pt;background:grey;'>   <b>       MONTH    </b>    </td>");
                sb.Append("<td class='signborder' style='width:10%;font-size:10.0pt;background:grey;'>   <b>    WORKING <br/>DAYS    </b>    </td>");
                sb.Append("<td class='signborder' style='width:8%;font-size:10.0pt;background:grey;'>  <b>        PRESENT <br/>DAYS   </b>   </td>");
                sb.Append("</tr>");
                string sql = string.Format(@"select distinct CAST (subjectcode AS varchar) subjectcode,title from tblcoursemaster where 
semester={0} and batchCode='{1}' and class_Name='{2}' and acadmic_year={3} order by CAST (subjectcode AS varchar) ", semester, batchid, standard, Convert.ToInt32(HttpContext.Current.Session["Year"]));
                DataTable dtsubject = operation.GetTable4Command(sql);
                Int32 count = Convert.ToInt32(dtsubject.Rows.Count);
                DataView dvsubject = new DataView(dtsubject);
                Int32 totaldays = 0;
                DataView dvsubjectwise = new DataView();
                DataTable dtsubwisemew = new DataTable();
               
                string days = "";
                dtsubject = dvsubject.ToTable(true, "subjectcode", "title");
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
                            decimal femarks = 0, semarks = 0, femaxmarks = 0, semaxmarks = 0, fesetotalmarks = 0, fesetotalmaxmarks = 0, totalstudentobt = 0, totalstudentoutof=0;

                            femarks = (Convert.ToDecimal(Convert.ToDecimal(dtsubwisemew.Rows[z]["UNM"].ToString() == "-" ? "0" : dtsubwisemew.Rows[z]["UNM"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["UNM"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["UNM"].ToString().ToUpper() == "NA" ? "0" : dtsubwisemew.Rows[z]["UNM"].ToString().ToUpper() == "NAA" ? "0" : dtsubwisemew.Rows[z]["UNM"]) +
                            Convert.ToDecimal(dtsubwisemew.Rows[z]["BHR"].ToString() == "-" ? "0" : dtsubwisemew.Rows[z]["BHR"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["BHR"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["BHR"].ToString().ToUpper() == "NA" ? "0" : dtsubwisemew.Rows[z]["BHR"].ToString().ToUpper() == "NAA" ? "0" : dtsubwisemew.Rows[z]["BHR"]) +
                            Convert.ToDecimal(dtsubwisemew.Rows[z]["SBM"].ToString() == "-" ? "0" : dtsubwisemew.Rows[z]["SBM"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["SBM"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["SBM"].ToString().ToUpper() == "NA" ? "0" : dtsubwisemew.Rows[z]["SBM"].ToString().ToUpper() == "NAA" ? "0" : dtsubwisemew.Rows[z]["SBM"]) +
                            Convert.ToDecimal(dtsubwisemew.Rows[z]["ATD"].ToString() == "-" ? "0" : dtsubwisemew.Rows[z]["ATD"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["ATD"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["ATD"].ToString().ToUpper() == "NA" ? "0" : dtsubwisemew.Rows[z]["ATD"].ToString().ToUpper() == "NAA" ? "0" : dtsubwisemew.Rows[z]["ATD"]) +
                            Convert.ToDecimal(dtsubwisemew.Rows[z]["PRAC"].ToString() == "-" ? "0" : dtsubwisemew.Rows[z]["PRAC"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["PRAC"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["PRAC"].ToString().ToUpper() == "NA" ? "0" : dtsubwisemew.Rows[z]["PRAC"].ToString().ToUpper() == "NAA" ? "0" : dtsubwisemew.Rows[z]["PRAC"]) +
                            Convert.ToDecimal(dtsubwisemew.Rows[z]["WRT"].ToString() == "-" ? "0" : dtsubwisemew.Rows[z]["WRT"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["WRT"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["WRT"].ToString().ToUpper() == "NA" ? "0" : dtsubwisemew.Rows[z]["WRT"].ToString().ToUpper() == "NAA" ? "0" : dtsubwisemew.Rows[z]["WRT"]) +
                            Convert.ToDecimal(dtsubwisemew.Rows[z]["ORAL"].ToString() == "-" ? "0" : dtsubwisemew.Rows[z]["ORAL"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["ORAL"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["ORAL"].ToString().ToUpper() == "NA" ? "0" : dtsubwisemew.Rows[z]["ORAL"].ToString().ToUpper() == "NAA" ? "0" : dtsubwisemew.Rows[z]["ORAL"])
                            ));

                            femaxmarks = (Convert.ToDecimal(Convert.ToDecimal(dtsubwisemew.Rows[z]["UNMMaxMarks"].ToString() == "-" ? "0" : dtsubwisemew.Rows[z]["UNMMaxMarks"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["UNMMaxMarks"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["UNMMaxMarks"].ToString().ToUpper() == "NA" ? "0" : dtsubwisemew.Rows[z]["UNMMaxMarks"].ToString().ToUpper() == "NAA" ? "0" : dtsubwisemew.Rows[z]["UNMMaxMarks"]) +
                            Convert.ToDecimal(dtsubwisemew.Rows[z]["BHRMaxMarks"].ToString() == "-" ? "0" : dtsubwisemew.Rows[z]["BHRMaxMarks"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["BHRMaxMarks"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["BHRMaxMarks"].ToString().ToUpper() == "NA" ? "0" : dtsubwisemew.Rows[z]["BHRMaxMarks"].ToString().ToUpper() == "NAA" ? "0" : dtsubwisemew.Rows[z]["BHRMaxMarks"]) +
                            Convert.ToDecimal(dtsubwisemew.Rows[z]["SBMMaxMarks"].ToString() == "-" ? "0" : dtsubwisemew.Rows[z]["SBMMaxMarks"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["SBMMaxMarks"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["SBMMaxMarks"].ToString().ToUpper() == "NA" ? "0" : dtsubwisemew.Rows[z]["SBMMaxMarks"].ToString().ToUpper() == "NAA" ? "0" : dtsubwisemew.Rows[z]["SBMMaxMarks"]) +
                            Convert.ToDecimal(dtsubwisemew.Rows[z]["ATDMaxMarks"].ToString() == "-" ? "0" : dtsubwisemew.Rows[z]["ATDMaxMarks"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["ATDMaxMarks"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["ATDMaxMarks"].ToString().ToUpper() == "NA" ? "0" : dtsubwisemew.Rows[z]["ATDMaxMarks"].ToString().ToUpper() == "NAA" ? "0" : dtsubwisemew.Rows[z]["ATDMaxMarks"]) +
                            Convert.ToDecimal(dtsubwisemew.Rows[z]["PRACMaxMarks"].ToString() == "-" ? "0" : dtsubwisemew.Rows[z]["PRACMaxMarks"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["PRACMaxMarks"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["PRACMaxMarks"].ToString().ToUpper() == "NA" ? "0" : dtsubwisemew.Rows[z]["PRACMaxMarks"].ToString().ToUpper() == "NAA" ? "0" : dtsubwisemew.Rows[z]["PRACMaxMarks"]) +
                            Convert.ToDecimal(dtsubwisemew.Rows[z]["WRTMaxMarks"].ToString() == "-" ? "0" : dtsubwisemew.Rows[z]["WRTMaxMarks"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["WRTMaxMarks"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["WRTMaxMarks"].ToString().ToUpper() == "NA" ? "0" : dtsubwisemew.Rows[z]["WRTMaxMarks"].ToString().ToUpper() == "NAA" ? "0" : dtsubwisemew.Rows[z]["WRTMaxMarks"]) +
                            Convert.ToDecimal(dtsubwisemew.Rows[z]["ORALMaxMarks"].ToString() == "-" ? "0" : dtsubwisemew.Rows[z]["ORALMaxMarks"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["ORALMaxMarks"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["ORALMaxMarks"].ToString().ToUpper() == "NA" ? "0" : dtsubwisemew.Rows[z]["ORALMaxMarks"].ToString().ToUpper() == "NAA" ? "0" : dtsubwisemew.Rows[z]["ORALMaxMarks"])
                            ));

                            fesetotalmarks = femarks;
                            fesetotalmaxmarks = femaxmarks;
                            totalstudentobt += femarks;
                            totalstudentoutof += femaxmarks;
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
                                        {
                                            sb.Append("<td style='text-align:left; ' class='startborder'>&nbsp;</td>");
                                        }
                                        break;

                                    case 2:
                                        if (dtsubject.Rows.Count > w)
                                        {
                                            sb.Append("<td class='signborder'>" + Convert.ToString(fesetotalmaxmarks) + "</td>");
                                        }
                                        else if (w == 12)
                                        {
                                            sb.Append("<td class='signborder'><b>" + Convert.ToString(totalstudentoutof) + "</b></td>");
                                        }
                                        else
                                        {
                                            sb.Append("<td class='signborder'></td>");
                                        }
                                        break;

                                    case 7:

                                        string moti1 = Getgradeandpoints(totalstudentobt, totalstudentoutof, 0);
                                        string fesetotalgrade = Getgradeandpoints(fesetotalmarks, fesetotalmaxmarks, 0);
                                        if (dtsubject.Rows.Count > w)
                                        {
                                            sb.Append("<td class='signborder'>" + Convert.ToString(fesetotalgrade) + "</td>");
                                        }
                                            
                                        else if (w == 12)
                                        {
                                            sb.Append("<td class='signborder'><b>" + Convert.ToString(moti1) + "</b></td>");
                                        }
                                        else
                                            sb.Append("<td class='signborder'></td>");
                                        break;
                                    case 8:
                                        
                                        if (w == 0)
                                            sb.Append("<td class='signborder'><b><u>SPECIAL PROGRESS</b><u/></td>");
                                        else if (w == 4)
                                            sb.Append("<td class='signborder'><b><u>INTEREST/HOBBIES</b><u/></td>");
                                        else if (w == 8)
                                            sb.Append("<td class='signborder'><b><u>IMPROVEMENT NEEDED</b><u/></td>");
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
                                            sb.Append("<td class='leftborder'>&nbsp;</td>");
                                        break;
                                    case 9:
                                        string totalpresent = "";
                                        string attendance = "";
                                        if (semester == "3")
                                        {
                                            if (w == 0)
                                            {
                                                sb.Append("<td style='width:5%; ' class='signborder'>JUN</td>");
                                                //string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails where acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
                                                string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetailsMonthly where acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
                                                if (attendance_type == "9")
                                                {
                                                    totalpresent = string.Format(@"select count(present) from tblstudentattendencedetails where day_status=1 and attendencemonth='June' and acadmic_year={0} and studentcode={1} and Present='P'", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));

                                                }
                                                    else if (attendance_type == "10")
                                                {
                                                    totalpresent = string.Format(@"select present from tblstudentattendencedetails where  attendencemonth=6 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                                }
                                                else
                                                {
                                                    totalpresent = string.Format(@"select present from tblstudentattendencedetailsmonthly where  attendencemonth=6 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                                }
                                                attendance = operation.ExecuteScalar4Command(totalpresent);
                                                if (attendance == "" || attendance==null)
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
                                                if (days == "")
                                                { days = "0"; }
                                                totaldays = totaldays + (Convert.ToInt32(days));

                                                if (days == "0")
                                                {
                                                    days = "";
                                                }
                                                if (attendance == "0")
                                                {
                                                    attendance = "";
                                                }

                                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
                                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                            }
                                            else if (w == 1)
                                            {
                                                sb.Append("<td class='signborder'>JUL</td>");
                                                //string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails where acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
                                                string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetailsmonthly where acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
                                                if (attendance_type == "9")
                                                {
                                                    totalpresent = string.Format(@"select count(present) from tblstudentattendencedetails where day_status=1 and attendencemonth='July' and acadmic_year={0} and studentcode={1} and Present='P'", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));

                                                }
                                                else if (attendance_type == "10")
                                                {
                                                    totalpresent = string.Format(@"select present from tblstudentattendencedetails where  attendencemonth=7 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                                }
                                                else
                                                {
                                                    totalpresent = string.Format(@"select present from tblstudentattendencedetailsmonthly where  attendencemonth=7 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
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
                                                if (days == "")
                                                { days = "0"; }
                                                totaldays = totaldays + (Convert.ToInt32(days));

                                                if (days == "0")
                                                {
                                                    days = "";
                                                }
                                                if (attendance == "0")
                                                {
                                                    attendance = "";
                                                }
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
                                                else if (attendance_type == "10")
                                                {
                                                    totalpresent = string.Format(@"select present from tblstudentattendencedetails where  attendencemonth=8 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                                }
                                                else
                                                {
                                                    totalpresent = string.Format(@"select present from tblstudentattendencedetailsmonthly where  attendencemonth=8 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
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
                                                if (days == "")
                                                { days = "0"; }
                                                totaldays = totaldays + (Convert.ToInt32(days));


                                                if (days == "0")
                                                {
                                                    days = "";
                                                }
                                                if (attendance == "0")
                                                {
                                                    attendance = "";
                                                }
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
                                                    else if (attendance_type == "10")
                                                {
                                                    totalpresent = string.Format(@"select present from tblstudentattendencedetails where  attendencemonth=9 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                                }
                                                else
                                                {
                                                    totalpresent = string.Format(@"select present from tblstudentattendencedetailsmonthly where  attendencemonth=9 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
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
                                                if (days == "")
                                                { days = "0"; }
                                                totaldays = totaldays + (Convert.ToInt32(days));

                                                if (days == "0")
                                                {
                                                    days = "";
                                                }
                                                if (attendance == "0")
                                                {
                                                    attendance = "";
                                                }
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
                                                else if (attendance_type == "10")
                                                {
                                                    totalpresent = string.Format(@"select present from tblstudentattendencedetails where  attendencemonth=10 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                                }
                                                else
                                                {
                                                    totalpresent = string.Format(@"select present from tblstudentattendencedetailsmonthly where  attendencemonth=10 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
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
                                                if (days == "")
                                                { days = "0"; }
                                                totaldays = totaldays + (Convert.ToInt32(days));

                                                if (days == "0")
                                                {
                                                    days = "";
                                                }
                                                if (attendance == "0")
                                                {
                                                    attendance = "";
                                                }
                                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
                                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                            }
                                            else if (w == 5)
                                            {
                                                sb.Append("<td style='width:5%; ' class='signborder'>NOV</td>");
                                                string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails where acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
                                                if (attendance_type == "9")
                                                {
                                                    totalpresent = string.Format(@"select count(present) from tblstudentattendencedetails where day_status=1 and attendencemonth='November' and acadmic_year={0} and studentcode={1} and Present='P'", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));

                                                }
                                                else if (attendance_type == "10")
                                                {
                                                    totalpresent = string.Format(@"select present from tblstudentattendencedetails where  attendencemonth=11 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                                }
                                                else
                                                {
                                                    totalpresent = string.Format(@"select present from tblstudentattendencedetailsmonthly where  attendencemonth=11 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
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
                                                if (days == "")
                                                { days = "0"; }
                                                totaldays = totaldays + (Convert.ToInt32(days));

                                                if (days == "0")
                                                {
                                                    days = "";
                                                }
                                                if (attendance == "0")
                                                {
                                                    attendance = "";
                                                }

                                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
                                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                            }
                                            else if (w == 7 || w == 8 || w == 9)
                                            {
                                                sb.Append("<td class='signborder'></td>");
                                                sb.Append("<td style='width:5%;' class='signborder'></td>");
                                                sb.Append("<td style='width:5%;' class='signborder'></td>");
                                            }
                                            else if (w == 12)
                                            {

                                                string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails where acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
                                                if (attendance_type == "9")
                                                {
                                                    totalpresent = string.Format(@"select count(present) Attendance from tblstudentattendencedetails where day_status=1 and acadmic_year={0} and studentcode={1} and Present='P'", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));
                                                }
                                                else if (attendance_type == "10")
                                                {
                                                    totalpresent = string.Format(@"select sum(convert(int,present))present from tblstudentattendencedetails where acadmic_year={0} and 
studentcode={1} and attendencemonth between 6 and 10 ", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);

                                                }
                                                else
                                                {
                                                    totalpresent = string.Format(@"select sum(convert(int,present))present from tblstudentattendencedetailsmonthly where acadmic_year={0} and 
studentcode={1} and attendencemonth between 6 and 10 ", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);

                                                }
                                                attendance = operation.ExecuteScalar4Command(totalpresent);
                                                sb.Append("<td class='signborder'><b>TOTAL</b></td>");

                                                if (Convert.ToString(totaldays) == "0")
                                                {
                                                    sb.Append("<td style='width:5%;' class='signborder'></td>");
                                                    sb.Append("<td class='signborder'></td>");
                                                }
                                                else
                                                {
                                                    sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(totaldays) + "</td>");
                                                    sb.Append("<td class='signborder'>" + Convert.ToString(attendance) + "</td>");
                                                }
                                            }
                                            //else if (w == 7)
                                            //{
                                            //    //sb.Append("<td colspan='3' class='lefttopborder' style='text-align:right; width:20%'>Height in feet and inches:  " + Convert.ToString(dtnew.Rows[0]["height"]).ToUpper() + "</td>");
                                            //    sb.Append("<td colspan='3' class='lefttopborder' style='text-align:right; width:20%'>Height in feet and inches:  </td>");
                                            //}
                                            //else if (w == 8)
                                            //{
                                            //    //sb.Append("<td colspan='3' class='lefttopborder' style='text-align:right;'>Weight in kg : " + Convert.ToString(dtnew.Rows[0]["weight"]).ToUpper() + "</td>");
                                            //    sb.Append("<td colspan='3' class='lefttopborder' style='text-align:right;'>Weight in kg : </td>");
                                            //}
                                            //else if (w == 9)
                                            //{
                                            //    sb.Append("<td class='signborder' colspan='3'>&nbsp;</td>");
                                            //}
                                            else
                                            {
                                                sb.Append("<td class='signborder'>&nbsp;</td>");
                                                sb.Append("<td class='signborder'>&nbsp;</td>");
                                                sb.Append("<td style='width:5%;' class='signborder'></td>");
                                            }
                                        }
                                        else if (semester == "1")
                                        {
//                                            if (w == 0)
//                                            {
//                                                sb.Append("<td style='width:5%; ' class='signborder'>NOV</td>");
//                                                string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails where acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
//                                                if (attendance_type == "9")
//                                                {
//                                                    totalpresent = string.Format(@"select count(present) from tblstudentattendencedetails where day_status=1 and attendencemonth='November' and acadmic_year={0} and studentcode={1} and Present='P'", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));

//                                                }
//                                                else if (attendance_type == "10")
//                                                {
//                                                    totalpresent = string.Format(@"select present from tblstudentattendencedetails where  attendencemonth=11 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
//                                                }
//                                                else
//                                                {
//                                                    totalpresent = string.Format(@"select present from tblstudentattendencedetailsmonthly where  attendencemonth=11 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
//                                                }
//                                                attendance = operation.ExecuteScalar4Command(totalpresent);
//                                                if (attendance == "")
//                                                {
//                                                    attendance = "0";
//                                                }

//                                                string sql1 = "";
//                                                if (attendance_type == "9")
//                                                {
//                                                    sql1 = string.Format(@"select count(distinct attendencedate) from tblstudentattendencedetails where attendencemonth='November' and day_status=1
//and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}'", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]));

//                                                }
//                                                else
//                                                {
//                                                    sql1 = string.Format(@"select nov from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
//                                                }
//                                                days = operation.ExecuteScalar4Command(sql1);
//                                                if (days == "")
//                                                { days = "0"; }
//                                                totaldays = totaldays + (Convert.ToInt32(days));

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
                                             if (w == 0)
                                            {
                                                sb.Append("<td style='width:5%;' class='signborder'>DEC</td>");
                                                string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails where acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
                                                if (attendance_type == "9")
                                                {
                                                    totalpresent = string.Format(@"select count(present) from tblstudentattendencedetails where day_status=1 and attendencemonth='December' and acadmic_year={0} and studentcode={1} and Present='P'", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));

                                                }
                                                else if (attendance_type == "10")
                                                {
                                                    totalpresent = string.Format(@"select present from tblstudentattendencedetails where  attendencemonth=12 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                                }
                                                else
                                                {
                                                    totalpresent = string.Format(@"select present from tblstudentattendencedetailsmonthly where  attendencemonth=12 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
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
                                                if (days == "")
                                                { days = "0"; }
                                                totaldays = totaldays + (Convert.ToInt32(days));

                                                if (days == "0")
                                                {
                                                    days = "";
                                                }
                                                if (attendance == "0")
                                                {
                                                    attendance = "";
                                                }

                                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
                                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                            }
                                            else if (w == 1)
                                            {
                                                sb.Append("<td style='width:5%;' class='signborder'>JAN</td>");
                                                string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails where acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
                                                if (attendance_type == "9")
                                                {
                                                    totalpresent = string.Format(@"select count(present) from tblstudentattendencedetails where day_status=1 and attendencemonth='January' and acadmic_year={0} and studentcode={1} and Present='P'", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));

                                                }
                                                else if (attendance_type == "10")
                                                {
                                                    totalpresent = string.Format(@"select present from tblstudentattendencedetails where  attendencemonth=1 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                                }
                                                else
                                                {
                                                    totalpresent = string.Format(@"select present from tblstudentattendencedetailsmonthly where  attendencemonth=1 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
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
                                                if (days == "")
                                                { days = "0"; }
                                                totaldays = totaldays + (Convert.ToInt32(days));

                                                if (days == "0")
                                                {
                                                    days = "";
                                                }
                                                if (attendance == "0")
                                                {
                                                    attendance = "";
                                                }

                                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
                                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                            }
                                            else if (w == 2)
                                            {
                                                sb.Append("<td style='width:5%;' class='signborder'>FEB</td>");
                                                string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails where acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
                                                if (attendance_type == "9")
                                                {
                                                    totalpresent = string.Format(@"select count(present) from tblstudentattendencedetails where day_status=1 and attendencemonth='February' and acadmic_year={0} and studentcode={1} and Present='P'", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));
                                                }
                                                else if (attendance_type == "10")
                                                {
                                                    totalpresent = string.Format(@"select present from tblstudentattendencedetails where  attendencemonth=2 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                                }
                                                else
                                                {
                                                    totalpresent = string.Format(@"select present from tblstudentattendencedetailsmonthly where  attendencemonth=2 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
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
                                                if (days == "")
                                                { days = "0"; }
                                                totaldays = totaldays + (Convert.ToInt32(days));

                                                if (days == "0")
                                                {
                                                    days = "";
                                                }
                                                if (attendance == "0")
                                                {
                                                    attendance = "";
                                                }

                                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
                                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                            }
                                            else if (w == 3)
                                            {
                                                sb.Append("<td style='width:5%; ' class='signborder'>MAR</td>");
                                                string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails where acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
                                                if (attendance_type == "9")
                                                {
                                                    totalpresent = string.Format(@"select count(present) from tblstudentattendencedetails where day_status=1 and attendencemonth='March' and acadmic_year={0} and studentcode={1} and Present='P'", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));

                                                }
                                                else if (attendance_type == "10")
                                                {
                                                    totalpresent = string.Format(@"select present from tblstudentattendencedetails where  attendencemonth=3 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                                }
                                                else
                                                {
                                                    totalpresent = string.Format(@"select present from tblstudentattendencedetailsmonthly where  attendencemonth=3 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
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
                                                if (days == "")
                                                { days = "0"; }
                                                totaldays = totaldays + (Convert.ToInt32(days));

                                                if (days == "0")
                                                {
                                                    days = "";
                                                }
                                                if (attendance == "0")
                                                {
                                                    attendance = "";
                                                }

                                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
                                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                            }
                                            else if (w == 4)
                                            {
                                                sb.Append("<td style='width:5%; ' class='signborder'>APR</td>");
                                                string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails where acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
                                                if (attendance_type == "9")
                                                {
                                                    totalpresent = string.Format(@"select count(present) from tblstudentattendencedetails where day_status=1 and attendencemonth='April' and acadmic_year={0} and studentcode={1} and Present='P'", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));

                                                }
                                                else if (attendance_type == "10")
                                                {
                                                    totalpresent = string.Format(@"select present from tblstudentattendencedetails where  attendencemonth=4 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                                }
                                                else
                                                {
                                                    totalpresent = string.Format(@"select present from tblstudentattendencedetailsmonthly where  attendencemonth=4 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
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
                                                if (days == "")
                                                { days = "0"; }
                                                totaldays = totaldays + (Convert.ToInt32(days));

                                                if (days == "0")
                                                {
                                                    days = "";
                                                }
                                                if (attendance == "0")
                                                {
                                                    attendance = "";
                                                }

                                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
                                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                            }
                                            else if (w == 5)
                                            {
                                                sb.Append("<td style='width:5%; ' class='signborder'>MAY</td>");
                                                string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails where acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
                                                if (attendance_type == "9")
                                                {
                                                    totalpresent = string.Format(@"select count(present) from tblstudentattendencedetails where day_status=1 and attendencemonth='May' and acadmic_year={0} and studentcode={1} and Present='P'", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));

                                                }
                                                else if (attendance_type == "10")
                                                {
                                                    totalpresent = string.Format(@"select present from tblstudentattendencedetails where  attendencemonth=5 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                                }
                                                else
                                                {
                                                    totalpresent = string.Format(@"select present from tblstudentattendencedetailsmonthly where  attendencemonth=5 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                                }
                                                attendance = operation.ExecuteScalar4Command(totalpresent);
                                                if (attendance == "")
                                                {
                                                    attendance = "0";
                                                }

                                                string sql1 = "";
                                                if (attendance_type == "9")
                                                {

                                                    sql1 = string.Format(@"select count(distinct attendencedate) from tblstudentattendencedetails where attendencemonth='May' and day_status=1
and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}'", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]));
                                                }
                                                else
                                                {
                                                    sql1 = string.Format(@"select may from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                                }
                                                days = operation.ExecuteScalar4Command(sql1);
                                                if (days == "")
                                                { days = "0"; }
                                                totaldays = totaldays + (Convert.ToInt32(days));

                                                if (days == "0")
                                                {
                                                    days = "";
                                                }
                                                if (attendance == "0")
                                                {
                                                    attendance = "";
                                                }

                                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
                                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                            }
                                             else if (w == 6 || w == 7 || w == 8 || w == 9)
                                            {
                                                sb.Append("<td class='signborder'></td>");
                                                sb.Append("<td style='width:5%;' class='signborder'></td>");
                                                sb.Append("<td style='width:5%;' class='signborder'></td>");
                                            }
                                            else if (w == 12)
                                            {
                                                string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails where acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
                                                if (attendance_type == "9")
                                                {
                                                    totalpresent = string.Format(@"select count(present) Attendance from tblstudentattendencedetails where day_status=1 and acadmic_year={0} and studentcode={1} and Present='P'", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));

                                                }
                                                else if (attendance_type == "10")
                                                {
                                                    totalpresent = string.Format(@"select sum(convert(int,present))present from tblstudentattendencedetails where acadmic_year={0} and 
studentcode={1} and attendencemonth in(11,12,1,2,3,4,5) ", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                                }
                                                else
                                                {
                                                    totalpresent = string.Format(@"select sum(convert(int,present))present from tblstudentattendencedetailsmonthly where acadmic_year={0} and 
studentcode={1} and attendencemonth in(11,12,1,2,3,4,5) ", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                                }
                                                attendance = operation.ExecuteScalar4Command(totalpresent);
                                                if (attendance == "")
                                                {
                                                    attendance = "0";
                                                }
                                                sb.Append("<td style='width:5%;' class='signborder'><b>TOTAL</b></td>");

                                                if (Convert.ToString(totaldays) == "0")
                                                {
                                                    sb.Append("<td style='width:5%;' class='lefttopborder'></td>");
                                                    sb.Append("<td class='lefttopborder'></td>");
                                                }
                                                else
                                                {
                                                    sb.Append("<td style='width:5%;' class='lefttopborder'><b>" + Convert.ToString(totaldays) + "</b></td>");
                                                    sb.Append("<td class='lefttopborder'><b>" + Convert.ToString(attendance) + "</b></td>");
                                                }
                                            }
                                            //else if (w == 7)
                                            //{
                                            //    sb.Append("<td colspan='3' class='lefttopborder' style='text-align:right; width:20%'>Height in feet and inches: </td>");
                                            //    //sb.Append("<td colspan='3' class='lefttopborder' style='text-align:right; width:20%'>Height in feet and inches:  " + Convert.ToString(dtnew.Rows[0]["height"]).ToUpper() + "</td>");
                                            //}
                                            //else if (w == 8)
                                            //{
                                            //    sb.Append("<td colspan='3' class='lefttopborder' style='text-align:right;'>Weight in kg : </td>");
                                            //    // sb.Append("<td colspan='3' class='lefttopborder' style='text-align:right;'>Weight in kg : " + Convert.ToString(dtnew.Rows[0]["weight"]).ToUpper() + "</td>");
                                            //}
                                            //else if (w == 9)
                                            //{
                                            //    sb.Append("<td class='signborder' colspan='3'>&nbsp;</td>");
                                            //}
                                            else
                                            {
                                                sb.Append("<td class='signborder'>&nbsp;</td>");
                                                sb.Append("<td class='signborder'>&nbsp;</td>");
                                                sb.Append("<td style='width:5%;' class='signborder'></td>");
                                            }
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
                            sb.Append("<td class='signborder'>&nbsp;</td>");
                        string totalpresent = "";
                        string attendance = "";                                              
                        if (semester == "1" || semester == "3")
                        {
                            if (w == 0)
                            {
                                sb.Append("<td style='width:5%; ' class='signborder'>JUN</td>");
                                string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails"));
                                if (attendance_type == "9")
                                {
                                    totalpresent = string.Format(@"select count(distinct attendencedate) from tblstudentattendencedetails where attendencemonth='June' and day_status=1
and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}'", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]));
                                }
                                else if (attendance_type == "10")
                                {
                                    totalpresent = string.Format(@"select present from tblstudentattendencedetails where  attendencemonth=6 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                }
                                else
                                {
                                    totalpresent = string.Format(@"select present from tblstudentattendencedetailsmonthly where  attendencemonth=6 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                }
                                attendance = operation.ExecuteScalar4Command(totalpresent);
                                if (attendance == "")
                                {
                                    attendance = "0";
                                }

                                string sql1 = "";
                                if (attendance_type == "9")
                                {
                                    sql1 = string.Format(@"select count(Present) from tblstudentattendencedetails where day_status=1 and attendencemonth='June' and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));
                                }
                                else
                                {
                                    sql1 = string.Format(@"select june from tblWorkingDayMaster where batch_code={0} and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                }
                                days = operation.ExecuteScalar4Command(sql1);

                                totaldays = totaldays + (Convert.ToInt32(days == "" ? "0" : days));
                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days == "" ? "0" : days) + "</td>");
                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                            }
                            else if (w == 1)
                            {
                                sb.Append("<td class='signborder'>JUL</td>");
                                string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails"));
                                if (attendance_type == "9")
                                {
                                    totalpresent = string.Format(@"select count(distinct attendencedate) from tblstudentattendencedetails where attendencemonth='July' and day_status=1
and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}'", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]));
                                }
                                else if (attendance_type == "10")
                                {
                                    totalpresent = string.Format(@"select present from tblstudentattendencedetails where  attendencemonth=7 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                }
                                else
                                {
                                    totalpresent = string.Format(@"select present from tblstudentattendencedetailsmonthly where  attendencemonth=7 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                }
                                attendance = operation.ExecuteScalar4Command(totalpresent);
                                if (attendance == "")
                                {
                                    attendance = "0";
                                }

                                string sql1 = "";
                                if (attendance_type == "9")
                                {
                                    sql1 = string.Format(@"select count(Present) from tblstudentattendencedetails where day_status=1 and attendencemonth='July' and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));

                                }
                                else
                                {
                                    sql1 = string.Format(@"select July from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                }
                                days = operation.ExecuteScalar4Command(sql1);

                                totaldays = totaldays + (Convert.ToInt32(days == "" ? "0" : days));
                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days == "" ? "0" : days) + "</td>");
                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                            }
                            else if (w == 2)
                            {
                                string sql1 = "";
                                sb.Append("<td class='signborder'>AUG</td>");
                                string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails"));
                                if (attendance_type == "9")
                                {
                                    totalpresent = string.Format(@"select count(distinct attendencedate) from tblstudentattendencedetails where attendencemonth='August' and day_status=1
and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}'", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]));
                                }
                                else if (attendance_type == "10")
                                {
                                    totalpresent = string.Format(@"select present from tblstudentattendencedetails where  attendencemonth=8 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                }
                                else
                                {
                                    totalpresent = string.Format(@"select present from tblstudentattendencedetailsmonthly where  attendencemonth=8 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                }
                                attendance = operation.ExecuteScalar4Command(totalpresent);
                                if (attendance == "")
                                {
                                    attendance = "0";
                                }

                                if (attendance_type == "9")
                                {
                                    sql1 = string.Format(@"select Present from tblstudentattendencedetails where day_status=1 and attendencemonth='August' and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));

                                }
                                else
                                {
                                    sql1 = string.Format(@"select aug from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                }
                                days = operation.ExecuteScalar4Command(sql1);

                                totaldays = totaldays + (Convert.ToInt32(days == "" ? "0" : days));
                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days == "" ? "0" : days) + "</td>");
                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                            }
                            else if (w == 3)
                            {
                                string sql1 = "";
                                sb.Append("<td class='signborder'>SEP</td>");
                                string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails"));
                                if (attendance_type == "9")
                                {
                                    totalpresent = string.Format(@"select count(distinct attendencedate) from tblstudentattendencedetails where attendencemonth='September' and day_status=1
and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}'", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]));
                                }
                                else if (attendance_type == "10")
                                {
                                    totalpresent = string.Format(@"select present from tblstudentattendencedetails where  attendencemonth=9 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                }
                                else
                                {
                                    totalpresent = string.Format(@"select present from tblstudentattendencedetailsmonthly where  attendencemonth=9 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                }
                                attendance = operation.ExecuteScalar4Command(totalpresent);
                                if (attendance == "")
                                {
                                    attendance = "0";
                                }

                                if (attendance_type == "9")
                                {
                                    sql1 = string.Format(@"select Present from tblstudentattendencedetails where day_status=1 and attendencemonth='September' and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));

                                }
                                else
                                {
                                    sql1 = string.Format(@"select sep from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                }
                                days = operation.ExecuteScalar4Command(sql1);

                                totaldays = totaldays + (Convert.ToInt32(days == "" ? "0" : days));
                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days == "" ? "0" : days) + "</td>");
                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                            }
                            else if (w == 4)
                            {
                                string sql1 = "";
                                sb.Append("<td class='signborder'>OCT</td>");
                                string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails"));
                                if (attendance_type == "9")
                                {
                                    totalpresent = string.Format(@"select count(distinct attendencedate) from tblstudentattendencedetails where attendencemonth='October' and day_status=1
and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}'", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]));
                                }
                                else if (attendance_type == "10")
                                {
                                    totalpresent = string.Format(@"select present from tblstudentattendencedetails where  attendencemonth=10 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                }
                                else
                                {
                                    totalpresent = string.Format(@"select present from tblstudentattendencedetailsmonthly where  attendencemonth=10 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                }
                                attendance = operation.ExecuteScalar4Command(totalpresent);
                                if (attendance == "")
                                {
                                    attendance = "0";
                                }

                                if (attendance_type == "9")
                                {
                                    sql1 = string.Format(@"select Present from tblstudentattendencedetails where day_status=1 and attendencemonth='October' and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));
                                }
                                else
                                {
                                    sql1 = string.Format(@"select oct from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                }
                                days = operation.ExecuteScalar4Command(sql1);

                                totaldays = totaldays + (Convert.ToInt32(days == "" ? "0" : days));
                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days == "" ? "0" : days) + "</td>");
                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                            }
                            else if (w == 6)
                            {
                                string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails"));
                                if (attendance_type == "9")
                                {
                                    totalpresent = string.Format(@"select count(present) Attendance from tblstudentattendencedetails where day_status=1 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));

                                }
                                else if (attendance_type == "10")
                                {
                                    totalpresent = string.Format(@"select sum(convert(int,present))present from tblstudentattendencedetails where acadmic_year={0} and 
studentcode={1} and attendencemonth between 6 and 10 ", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);

                                }
                                else
                                {
                                    totalpresent = string.Format(@"select sum(convert(int,present))present from tblstudentattendencedetailsmonthly where acadmic_year={0} and 
studentcode={1} and attendencemonth between 6 and 10 ", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);

                                }
                                attendance = operation.ExecuteScalar4Command(totalpresent);
                                if (attendance == "")
                                {
                                    attendance = "0";
                                }
                                sb.Append("<td class='signborder'><b>TOTAL</b></td>");

                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(totaldays) + "</td>");
                                sb.Append("<td class='signborder'>" + Convert.ToString(attendance) + "</td>");
                            }

                            else if (w == 7)
                            {
                                sb.Append("<td colspan='3' class='lefttopborder' style='text-align:right; width:20%'>Height in feet and inches:  </td>");
                                // sb.Append("<td colspan='3' class='lefttopborder' style='text-align:right; width:20%'>Height in feet and inches:  " + Convert.ToString(dtnew.Rows[0]["height"]).ToUpper() + "</td>");
                            }
                            else if (w == 8)
                            {
                                sb.Append("<td colspan='3' class='lefttopborder' style='text-align:right;'>Weight in kg : </td>");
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
                                string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails"));
                                if (attendance_type == "9")
                                {
                                    totalpresent = string.Format(@"select count(distinct attendencedate) from tblstudentattendencedetails where attendencemonth='November' and day_status=1
and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}'", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]));

                                }
                                else if (attendance_type == "10")
                                {
                                    totalpresent = string.Format(@"select present from tblstudentattendencedetails where  attendencemonth=11 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                }
                                else
                                {
                                    totalpresent = string.Format(@"select present from tblstudentattendencedetailsmonthly where  attendencemonth=11 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                }
                                attendance = operation.ExecuteScalar4Command(totalpresent);
                                if (attendance == "")
                                {
                                    attendance = "0";
                                }

                                string sql1 = "";
                                if (attendance_type == "9")
                                {
                                    sql1 = string.Format(@"select Present from tblstudentattendencedetails where day_status=1 and attendencemonth='November' and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));

                                }
                                else
                                {
                                    sql1 = string.Format(@"select nov from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                }
                                days = operation.ExecuteScalar4Command(sql1);

                                totaldays = totaldays + (Convert.ToInt32(days == "" ? "0" : days));
                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days == "" ? "0" : days) + "</td>");
                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                            }
                            else if (w == 1)
                            {
                                sb.Append("<td style='width:5%;' class='signborder'>DEC</td>");
                                string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails"));
                                if (attendance_type == "9")
                                {
                                    totalpresent = string.Format(@"select count(distinct attendencedate) from tblstudentattendencedetails where attendencemonth='December' and day_status=1
and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}'", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]));
                                }
                                else if (attendance_type == "10")
                                {
                                    totalpresent = string.Format(@"select present from tblstudentattendencedetails where  attendencemonth=12 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                }
                                else
                                {
                                    totalpresent = string.Format(@"select present from tblstudentattendencedetailsmonthly where  attendencemonth=12 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                }
                                attendance = operation.ExecuteScalar4Command(totalpresent);
                                if (attendance == "")
                                {
                                    attendance = "0";
                                }

                                string sql1 = "";
                                if (attendance_type == "9")
                                {
                                    sql1 = string.Format(@"select Present from tblstudentattendencedetails where day_status=1 and attendencemonth='December' and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));
                                }
                                else
                                {
                                    sql1 = string.Format(@"select dec from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                }
                                days = operation.ExecuteScalar4Command(sql1);

                                totaldays = totaldays + (Convert.ToInt32(days == "" ? "0" : days));
                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days == "" ? "0" : days) + "</td>");
                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                            }
                            else if (w == 2)
                            {
                                sb.Append("<td style='width:5%;' class='signborder'>JAN</td>");
                                string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails"));
                                if (attendance_type == "9")
                                {
                                    totalpresent = string.Format(@"select count(distinct attendencedate) from tblstudentattendencedetails where attendencemonth='January' and day_status=1
and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}'", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]));
                                }
                                else if (attendance_type == "10")
                                {
                                    totalpresent = string.Format(@"select present from tblstudentattendencedetails where  attendencemonth=1 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                }
                                else
                                {
                                    totalpresent = string.Format(@"select present from tblstudentattendencedetailsmonthly where  attendencemonth=1 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                }
                                attendance = operation.ExecuteScalar4Command(totalpresent);
                                if (attendance == "")
                                {
                                    attendance = "0";
                                }

                                string sql1 = "";
                                if (attendance_type == "9")
                                {
                                    sql1 = string.Format(@"select Present from tblstudentattendencedetails where day_status=1 and attendencemonth='January' and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));
                                }
                                else
                                {
                                    sql1 = string.Format(@"select jan from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                }
                                days = operation.ExecuteScalar4Command(sql1);

                                totaldays = totaldays + (Convert.ToInt32(days == "" ? "0" : days));
                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days == "" ? "0" : days) + "</td>");
                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                            }
                            else if (w == 3)
                            {
                                sb.Append("<td style='width:5%;' class='signborder'>FEB</td>");
                                string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails"));
                                if (attendance_type == "9")
                                {
                                    totalpresent = string.Format(@"select count(distinct attendencedate) from tblstudentattendencedetails where attendencemonth='july' and day_status=1
and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}'", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]));
                                }
                                else if (attendance_type == "10")
                                {
                                    totalpresent = string.Format(@"select present from tblstudentattendencedetails where  attendencemonth=2 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                }
                                else
                                {
                                    totalpresent = string.Format(@"select present from tblstudentattendencedetailsmonthly where  attendencemonth=2 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                }
                                attendance = operation.ExecuteScalar4Command(totalpresent);
                                if (attendance == "")
                                {
                                    attendance = "0";
                                }

                                string sql1 = "";
                                if (attendance_type == "9")
                                {
                                    sql1 = string.Format(@"select Present from tblstudentattendencedetails where day_status=1 and attendencemonth='February' and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));
                                }
                                else
                                {
                                    sql1 = string.Format(@"select feb from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                }
                                days = operation.ExecuteScalar4Command(sql1);

                                totaldays = totaldays + (Convert.ToInt32(days == "" ? "0" : days));
                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days == "" ? "0" : days) + "</td>");
                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                            }
                            else if (w == 4)
                            {
                                sb.Append("<td style='width:5%; ' class='signborder'>MAR</td>");
                                string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails"));
                                if (attendance_type == "9")
                                {
                                    totalpresent = string.Format(@"select count(distinct attendencedate) from tblstudentattendencedetails where attendencemonth='july' and day_status=1
and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}'", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]));
                                }
                                else if (attendance_type == "10")
                                {
                                    totalpresent = string.Format(@"select present from tblstudentattendencedetails where  attendencemonth=3 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                }
                                else
                                {
                                    totalpresent = string.Format(@"select present from tblstudentattendencedetailsmonthly where  attendencemonth=3 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                }
                                attendance = operation.ExecuteScalar4Command(totalpresent);
                                if (attendance == "")
                                {
                                    attendance = "0";
                                }

                                string sql1 = "";
                                if (attendance_type == "9")
                                {
                                    sql1 = string.Format(@"select count(Present) from tblstudentattendencedetails where day_status=1 and attendencemonth='March' and acadmic_year={0} and studentcode={1} and Present='P'", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));

                                }
                                else
                                {
                                    sql1 = string.Format(@"select march from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                }
                                days = operation.ExecuteScalar4Command(sql1);

                                totaldays = totaldays + (Convert.ToInt32(days == "" ? "0" : days));
                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days == "" ? "0" : days) + "</td>");
                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                            }
                            else if (w == 5)
                            {
                                sb.Append("<td style='width:5%;' class='signborder'>APR</td>");
                                string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails"));
                                if (attendance_type == "9")
                                {
                                    totalpresent = string.Format(@"select count(distinct attendencedate) from tblstudentattendencedetails where attendencemonth='july' and day_status=1
and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}'", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]));
                                }
                                else if (attendance_type == "10")
                                {
                                    totalpresent = string.Format(@"select present from tblstudentattendencedetails where  attendencemonth=4 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                }
                                else
                                {
                                    totalpresent = string.Format(@"select present from tblstudentattendencedetailsmonthly where  attendencemonth=4 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                }
                                attendance = operation.ExecuteScalar4Command(totalpresent);
                                if (attendance == "")
                                {
                                    attendance = "0";
                                }

                                string sql1 = "";
                                if (attendance_type == "9")
                                {
                                    sql1 = string.Format(@"select count(Present) from tblstudentattendencedetails where day_status=1 and attendencemonth='April' and acadmic_year={0} and studentcode={1} and Present='P'", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));
                                }
                                else
                                {
                                    sql1 = string.Format(@"select april from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                }
                                days = operation.ExecuteScalar4Command(sql1);

                                totaldays = totaldays + (Convert.ToInt32(days == "" ? "0" : days));
                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days == "" ? "0" : days) + "</td>");
                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                            }
                            else if (w == 6)
                            {
                                string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails"));
                                if (attendance_type == "9")
                                {
                                    totalpresent = string.Format(@"select count(present) Attendance from tblstudentattendencedetails where day_status=1 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));
                                }
                                else if (attendance_type == "10")
                                {
                                    totalpresent = string.Format(@"select sum(convert(int,present))present from tblstudentattendencedetails where acadmic_year={0} and 
studentcode={1}  and attendencemonth in(11,12,1,2,3,4) ", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);

                                }
                                else
                                {
                                    totalpresent = string.Format(@"select sum(convert(int,present))present from tblstudentattendencedetailsmonthly where acadmic_year={0} and 
studentcode={1}  and attendencemonth in(11,12,1,2,3,4) ", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);

                                }
                                attendance = operation.ExecuteScalar4Command(totalpresent);
                                sb.Append("<td class='signborder'><b>TOTAL</b></td>");

                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(totaldays) + "</td>");
                                sb.Append("<td class='signborder'>" + Convert.ToString(attendance) + "</td>");
                            }
                            else if (w == 7)
                            {
                                sb.Append("<td colspan='3' class='lefttopborder' style='text-align:left; width:20%'>Height in feet and inches:  </td>");
                                // sb.Append("<td colspan='3' class='lefttopborder' style='text-align:left; width:20%'>Height in feet and inches:  " + Convert.ToString(dtnew.Rows[0]["height"]).ToUpper() + "</td>");
                            }
                            else if (w == 8)
                            {
                                sb.Append("<td colspan='3' class='lefttopborder' style='text-align:left;'>Weight in kg : </td>");
                                // sb.Append("<td colspan='3' class='lefttopborder' style='text-align:left;'>Weight in kg : " + Convert.ToString(dtnew.Rows[0]["weight"]).ToUpper() + "</td>");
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
                if (stand == 1)
                {
                    sb.Append("<tr>");
                    sb.Append("<td colspan='7' class='topborder'>&nbsp;</td>");
                    sb.Append("<td class='lefttopborder'>&nbsp;</td>");
                    sb.Append("<td colspan='3' class='lefttopborder' style='text-align:right; width:20%'>Height in feet and inches: </td>");
                    // sb.Append("<td colspan='3' class='lefttopborder' style='text-align:right; width:20%'>Height in feet and inches:  " + Convert.ToString(dtnew.Rows[0]["height"]).ToUpper() + "</td>");
                    sb.Append("</tr>");
                    sb.Append("<tr>");
                    sb.Append("<td colspan='7' class='topborder'>&nbsp;</td>");
                    sb.Append("<td class='lefttopborder'>&nbsp;</td>");
                    sb.Append("<td colspan='3' class='lefttopborder' style='text-align:right;'>Weight in kg :</td>");
                    //sb.Append("<td colspan='3' class='lefttopborder' style='text-align:right;'>Weight in kg : " + Convert.ToString(dtnew.Rows[0]["weight"]).ToUpper() + "</td>");
                    sb.Append("</tr>");
                }
                sb.Append("</table>");
                sb.Append("</div>");
                sb.Append("<div class=''>");
                sb.Append("<table cellSpacing='0' cellPadding='2' style='font-size:11.0pt; font-family:Calibri; width:100%; background:white;'>");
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

                if (semester == "3")
                {
                  //  sb.Append("<td style='text-align:left;height:20px;width:450px;' class='rightborder'></td>");
                }
                else
                {
                    sb.Append("<td style='text-align:left;height:20px;width:450px;' class='rightborder'>&nbsp;<b>PASSED & PROMOTED TO STANDARD&emsp;:&emsp;" + std + "/" + Convert.ToString(dtnew.Rows[0]["Division"]).ToUpper() + "</b></td>");
                }
                if (reopen != "" && reopen != "-")
                {
                    if (semester == "1")
                        sb.Append("<td style='text-align:left ;width:400px;'class='rightborder'>&nbsp;<b>SCHOOL REOPEN ON:" + reopen + "</b></td>");
                    //else

                    //    sb.Append("<td style='text-align:left ;width:400px;'class='rightborder'></td>");
                }
                else
                {
                    if (semester == "1")
                        sb.Append("<td style='text-align:left ;width:400px;'class='rightborder'>&nbsp;<b>SCHOOL REOPEN ON:" + reopen + "</b></td>");
                  //  else
                     //   sb.Append("<td style='text-align:left ;width:400px;'class='rightborder'></td>");

                }

                if (curdate != "" && curdate != "-")
                {
                    if (semester == "3")                    
                    sb.Append("<tr style='font-weight: bold;'>");
                    sb.Append("<td style='text-align:left;width:300px;'><b>RESULT DECLARED ON: " + curdate + "</b></td>");
                    sb.Append("</tr>");
                    //else
                    //    sb.Append("<td style='text-align:left;width:300px;' ></td>");
                }
                else
                {
                    if (curdate == "-")
                    {
                        curdate = "";
                    }
                    if (semester == "1")
                        sb.Append("<td style='text-align:left;width:300px;'>&nbsp;<b>RESULT DECLARED ON: " + curdate + "</b></td>");
                    //else
                    //    sb.Append("<td style='text-align:left;width:300px;' ></td>");
                }
                sb.Append("</tr>");
                sb.Append("</table>");
                sb.Append("</div>");
                sb.Append("<table cellSpacing='0' cellPadding='2' style='font-size:11.0pt; font-family:Calibri; width:100%; background:white;'>");



                // sb.Append("<tr>");

                sb.Append("<tr><td colspan='7' style='width:25%;' align='center' class='bottomborder'>INTERPRETATION OF GRADES</td>");
                sb.Append("<td rowspan='4' style='vertical-align:bottom; width:15%;' align='center' class='leftborder'><b>Parent's Signature </b></td>");
                sb.Append("<td rowspan='4' style='vertical-align:bottom; width:15%;' align='center' class='leftborder'><b>Class Teacher's Signature </b></td>");
                sb.Append("<td rowspan='4' style='vertical-align:bottom; width:15%;' align='center' class='leftborder'><b>Principal's Signature </b></td>");
                
                sb.Append("</tr>");
                sb.Append("<tr>");
                sb.Append("<td style='width:2%;' align='CENTER'>A1</td>");
                sb.Append("<td style='width:8%;' class='leftborder' align='left'>91% - 100%</td>");
                sb.Append("<td style='width:2%;' class='leftborder'>B</td>");
                sb.Append("<td style='width:8%;' class='leftborder'>61% - 70%</td>");
                sb.Append("<td style='width:2%;' class='leftborder'>D1</td>");
                sb.Append("<td style='width:8%;' class='leftborder'>33% - 40%</td>");


                sb.Append("</tr>");
                sb.Append("<tr>");
                sb.Append("<td style='width:2%;' class='topborder'>A</td>");
                sb.Append("<td style='width:8%;' class='signborder'>81% - 90%</td>");
                sb.Append("<td style='width:2%;' class='signborder'>C1</td>");
                sb.Append("<td style='width:8%;' class='signborder'>51% - 60%</td>");
                sb.Append("<td style='width:2%;' class='signborder'>D</td>");
                sb.Append("<td style='width:8%;' class='signborder'>21% - 32%</td>");

                sb.Append("</tr>");
                sb.Append("<tr>");
                sb.Append("<td style='width:2%;' class='topborder'>B1</td>");
                sb.Append("<td style='width:8%;' class='signborder'>71% - 80%	</td>");
                sb.Append("<td style='width:2%;' class='signborder'>C</td>");
                sb.Append("<td style='width:8%;' class='signborder'>41% - 50%</td>");
                sb.Append("<td style='width:2%;' class='signborder'>E</td>");
                sb.Append("<td style='width:8%;' class='signborder'>0% - 20%</td>");

                sb.Append("</tr>");

                sb.Append("</table>");


               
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
        catch (Exception m)
        {

        }
        return FileName + ".html";
    }

    [WebMethod]
    public static List<BusinessEntities> GetResultDetailsJuniorfinal(string BatchId, string studentCode, string standard, string division, string semester, string batchcode, Int32 stand, string reopen, string curdate)
    {
        OperationClass opration = new OperationClass();
        DataTable dtmain = new DataTable();
        DataTable dtgreensheet = new DataTable();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        string sql = "", condition = "";
        try
        {
            if (studentCode != "" && studentCode != "YYY")
                condition = " and student_code=" + studentCode;
            if (BatchId != "")
                condition += " and a.batch_Code='" + BatchId + "'";
            if (standard != "" && standard != "0")
                condition += " and a.class_id=ltrim(rtrim('" + standard + "'))";
            if (division != "")
                condition += " and a.division='" + division + "'";
            if (semester != "")
                //  condition += " and a.semester=" + semester;
                condition += " and a.semester in(1,3)";
            sql = string.Format(@"SELECT Student_Code,upper(Batch_for) Batch_for,uid,upper(d.subjectcode) subjectcode,rtrim(ltrim(upper(SURNAME)))+' '+rtrim(ltrim(UPPER(Name)))+' '+rtrim(ltrim(UPPER(FATHER_NAME))) as 'name',
ltrim(rtrim(UPPER(FATHER_NAME))) FATHER_NAME,upper(a.Marks) Marks,a.exam,upper(d.title) title,acadmicyear,upper(e.address) address,gr_number,upper(CompanyName) CompanyName ,Roman_Keyword Std,a.Division,Res_Address,Self_Moblie_Number,Mother_Name,Mother_Tounge,Father_Occupation,
Mother_Occupation,Height,Weight,Email_Address,convert(varchar(12),Birth_date,103) Birth_date,a.roll_number RN 
FROM tblstudentMarksDetails A, tblstudentmaster B ,tblbatchmaster C,tblcoursemaster D,tblcompanymaster E,tblclassmaster f 
WHERE a.class_id=f.class_name and a.batch_code=c.batchCode and a.studentcode=b.student_code and a.semester=d.semester and a.subjectcode = d.subjectCode 
and a.Acadmic_year = CompanyCode and a.batch_code=d.batchCode and ltrim(rtrim(batch_for))=ltrim(rtrim(f.class_name)) and a.roll_number!=0 and  a.acadmic_year={0} {1} and batch_for=a.class_Id and batch_for=d.class_name
group by Student_Code,c.BatchCode ,Batch_for ,uid,a.subjectcode,Name ,a.Marks,a.exam,d.title,acadmicyear ,e.Address,FATHER_NAME,SURNAME,CompanyName,
gr_number ,Roman_Keyword,a.division,Res_Address,Self_Moblie_Number,Mother_Name,Mother_Tounge,Father_Occupation,Mother_Occupation,Height,a.subjectcode ,
d.subjectcode ,Weight,Email_Address,Birth_date,a.roll_number order by RN ,Student_Code,a.subjectcode,convert(int,a.exam)",
 Convert.ToInt32(HttpContext.Current.Session["Year"]), condition);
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

                    new DataColumn("UNMMinMarks"),  new DataColumn("UNMMaxMarks"),
                    new DataColumn("BHRMinMarks"),   new DataColumn("BHRMaxMarks"),
                    new DataColumn("SBMMinMarks"),   new DataColumn("SBMMaxMarks"),
                    new DataColumn("ATDMinMarks"),   new DataColumn("ATDMaxMarks"),
                    new DataColumn("PRACMinMarks"),  new DataColumn("PRACMaxMarks"),
                    new DataColumn("WRTMinMarks"),  new DataColumn("WRTMaxMarks"),
                    new DataColumn("ORALMinMarks"),  new DataColumn("ORALMaxMarks"),//34
                                  
                    new DataColumn("UNM"),          new DataColumn("BHR"),
                    new DataColumn("SBM"),           new DataColumn("ATD"),
                    new DataColumn("PRAC"),          new DataColumn("WRT"),
                    new DataColumn("ORAL"),        //41
                    new DataColumn("RN"),
                    new DataColumn("UID"),//43

                    new DataColumn("UNMMinMarks1"),   new DataColumn("UNMMaxMarks1"),//45
                    new DataColumn("BHRMinMarks1"),   new DataColumn("BHRMaxMarks1"),//47
                    new DataColumn("SBMMinMarks1"),   new DataColumn("SBMMaxMarks1"),//49
                    new DataColumn("ATDMinMarks1"),   new DataColumn("ATDMaxMarks1"),//51
                    new DataColumn("PRACMinMarks1"),  new DataColumn("PRACMaxMarks1"),//53
                    new DataColumn("WRTMinMarks1"),  new DataColumn("WRTMaxMarks1"),//55
                    new DataColumn("ORALMinMarks1"),  new DataColumn("ORALMaxMarks1"),//57
                                  
                    new DataColumn("UNM1"),          new DataColumn("BHR1"),//59
                    new DataColumn("SBM1"),           new DataColumn("ATD1"),//61
                    new DataColumn("PRAC1"),          new DataColumn("WRT1"),//63
                    new DataColumn("ORAL1"),     //64
                });
                DataView dvfilter = new DataView(dtgreensheet);
                DataTable dt = dvfilter.ToTable(true, "student_code", "subjectcode");
                foreach (DataRow rows in dt.Rows)
                {
                    string sqlminmax = string.Format(@"select minmarks,maxmarks,exam from tblcoursemaster where 
semester=1 and batchCode='{1}'  and subjectCode='{2}' and class_name=ltrim(rtrim('{3}'))", semester, BatchId, Convert.ToString(rows["subjectcode"]), standard);
                    DataTable dtMinMax = opration.GetTable4Command(sqlminmax);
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
                        row[31] = 0; row[32] = 0; row[33] = 0; row[34] = 0;
                        row[21] = 0; row[22] = 0; row[23] = 0; row[24] = 0; row[25] = 0; row[26] = 0; row[27] = 0; row[28] = 0; row[29] = 0; row[30] = 0;
                        row[43] = rr["uid"];
                        row[44] = 0; row[45] = 0; row[46] = 0; row[47] = 0; row[48] = 0; row[49] = 0; row[50] = 0; row[51] = 0; row[52] = 0; row[53] = 0;
                        row[54] = 0;
                        row[55] = 0; row[56] = 0; row[57] = 0; row[58] = 0; row[59] = 0;
                        row[60] = 0; row[61] = 0; row[62] = 0; row[63] = 0; row[64] = 0;
                        if (dtMinMax != null && dtMinMax.Rows.Count > 0)
                        {
                            foreach (DataRow rowsa in dtMinMax.Rows)
                            {
                                string sqlmax3 = opration.ExecuteScalar4Command(string.Format(@"select  sum(isnull(convert(int,replace(MaxMarks,'NAA','')),0)) from tblcoursemaster where 
semester=3 and batchCode='{1}'  and subjectCode='{2}' and class_name=ltrim(rtrim('{3}')) and acadmic_year={4} and Exam='{5}'", semester, BatchId, Convert.ToString(rows["subjectcode"]), standard, Convert.ToInt32(HttpContext.Current.Session["Year"]), rowsa["Exam"]));

                                string sqlmin3 = opration.ExecuteScalar4Command(string.Format(@"select  sum(isnull(convert(int,replace(MinMarks,'NAA','')),0)) from tblcoursemaster where 
semester=3 and batchCode='{1}'  and subjectCode='{2}' and class_name=ltrim(rtrim('{3}')) and acadmic_year={4} and Exam='{5}'", semester, BatchId, Convert.ToString(rows["subjectcode"]), standard, Convert.ToInt32(HttpContext.Current.Session["Year"]), rowsa["Exam"]));

                                string sqlmax1 = opration.ExecuteScalar4Command(string.Format(@"select  sum(isnull(convert(int,replace(MaxMarks,'NAA','')),0)) from tblcoursemaster where 
semester=1 and batchCode='{1}'  and subjectCode='{2}' and class_name=ltrim(rtrim('{3}')) and acadmic_year={4} and Exam='{5}'", semester, BatchId, Convert.ToString(rows["subjectcode"]), standard, Convert.ToInt32(HttpContext.Current.Session["Year"]), rowsa["Exam"]));

                                string sqlmin1 = opration.ExecuteScalar4Command(string.Format(@"select  sum(isnull(convert(int,replace(MinMarks,'NAA','')),0)) from tblcoursemaster where 
semester=1 and batchCode='{1}'  and subjectCode='{2}' and class_name=ltrim(rtrim('{3}')) and acadmic_year={4} and Exam='{5}'", semester, BatchId, Convert.ToString(rows["subjectcode"]), standard, Convert.ToInt32(HttpContext.Current.Session["Year"]), rowsa["Exam"]));

                                string StudMark3 = opration.ExecuteScalar4Command(string.Format(@"
(select isnull(sum( convert(int,replace(Marks ,'NAA',' '))),0) from tblstudentMarksDetails where class_id=ltrim(rtrim('{0}')) and division='{1}' and semester=3 and StudentCode={2} 
and subjectcode={3}  and Acadmic_year={4} and Exam={5})",
 Convert.ToString(rr["batch_for"]), Convert.ToString(rr["division"]), Convert.ToString(rr["Student_Code"]), Convert.ToInt32(rr["subjectcode"]), Convert.ToInt32(HttpContext.Current.Session["year"]), Convert.ToInt32(rowsa["Exam"])));


                                string StudMark1 = opration.ExecuteScalar4Command(string.Format(@"
(select isnull(sum( convert(int,replace(Marks ,'NAA',' '))),0) from tblstudentMarksDetails where class_id=ltrim(rtrim('{0}')) and division='{1}' and semester=1 and StudentCode={2} 
and subjectcode={3}  and Acadmic_year={4} and Exam={5})",
 Convert.ToString(rr["batch_for"]), Convert.ToString(rr["division"]), Convert.ToString(rr["Student_Code"]), Convert.ToInt32(rr["subjectcode"]), Convert.ToInt32(HttpContext.Current.Session["year"]), Convert.ToInt32(rowsa["Exam"])));

                                switch (Convert.ToString(rowsa["Exam"]))
                                {
                                    case "8":
                                        row[21] = sqlmin3; row[22] = sqlmax3; row[35] = StudMark3;
                                        row[44] = sqlmin1; row[45] = sqlmax1; row[58] = StudMark1;
                                        break;
                                    case "9":
                                        row[23] = sqlmin3; row[24] = sqlmax3; row[36] = StudMark3;
                                        row[46] = sqlmin1; row[47] = sqlmax1; row[59] = StudMark1;
                                        break;
                                    case "10":
                                        row[25] = sqlmin3; row[26] = sqlmax3; row[37] = StudMark3;
                                        row[48] = sqlmin1; row[49] = sqlmax1; row[60] = StudMark1;
                                        break;
                                    case "11":
                                        row[27] = sqlmin3; row[28] = sqlmax3; row[38] = StudMark3;
                                        row[50] = sqlmin1; row[51] = sqlmax1; row[61] = StudMark1;
                                        break;
                                    case "12":
                                        row[29] = sqlmin3; row[30] = sqlmax3; row[39] = StudMark3;
                                        row[52] = sqlmin1; row[53] = sqlmax1; row[62] = StudMark1;
                                        break;
                                    case "13":
                                        row[31] = sqlmin3; row[32] = sqlmax3; row[40] = StudMark3;
                                        row[54] = sqlmin1; row[55] = sqlmax1; row[63] = StudMark1;
                                        break;
                                    case "14":
                                        row[33] = sqlmin3; row[34] = sqlmax3; row[41] = StudMark3;
                                        row[56] = sqlmin1; row[57] = sqlmax1; row[64] = StudMark1;
                                        break;
                                }
                            }
                        }
                        row[42] = rr["RN"];
                        //switch (Convert.ToString(rr["Exam"]))
                        //{
                        //    case "8":
                        //        if (Convert.ToString(rr["Marks"]) != "" && Convert.ToString(rr["Marks"]) != "null" && Convert.ToString(rr["Marks"]).ToUpper() != "A" && Convert.ToString(rr["Marks"]).ToLower() != "na")
                        //            row[35] = rr["Marks"];
                        //        else
                        //            row[35] = "0";

                        //        break;
                        //    case "9":
                        //        if (Convert.ToString(rr["Marks"]) != "" && Convert.ToString(rr["Marks"]) != "null" && Convert.ToString(rr["Marks"]).ToUpper() != "A" && Convert.ToString(rr["Marks"]).ToLower() != "na")
                        //            row[36] = rr["Marks"];
                        //        else
                        //            row[36] = "0";

                        //        break;
                        //    case "10":
                        //        if (Convert.ToString(rr["Marks"]) != "" && Convert.ToString(rr["Marks"]) != "null" && Convert.ToString(rr["Marks"]).ToUpper() != "A" && Convert.ToString(rr["Marks"]).ToLower() != "na")
                        //            row[37] = rr["Marks"];
                        //        else
                        //            row[37] = "0";
                        //        break;
                        //    case "11":
                        //        if (Convert.ToString(rr["Marks"]) != "" && Convert.ToString(rr["Marks"]) != "null" && Convert.ToString(rr["Marks"]).ToUpper() != "A" && Convert.ToString(rr["Marks"]).ToUpper() != "A" && Convert.ToString(rr["Marks"]).ToLower() != "na")
                        //            row[38] = rr["Marks"];
                        //        else
                        //            row[38] = "0";

                        //        break;
                        //    case "12":
                        //        if (Convert.ToString(rr["Marks"]) != "" && Convert.ToString(rr["Marks"]) != "null" && Convert.ToString(rr["Marks"]).ToUpper() != "A" && Convert.ToString(rr["Marks"]).ToLower() != "na")
                        //            row[39] = rr["Marks"];
                        //        else
                        //            row[39] = "0";

                        //        break;
                        //    case "13":
                        //        if (Convert.ToString(rr["Marks"]) != "" && Convert.ToString(rr["Marks"]) != "null" && Convert.ToString(rr["Marks"]).ToUpper() != "A" && Convert.ToString(rr["Marks"]).ToLower() != "na")
                        //            row[40] = rr["Marks"];
                        //        else
                        //            row[40] = "0";

                        //        break;
                        //    case "14":
                        //        if (Convert.ToString(rr["Marks"]) != "" && Convert.ToString(rr["Marks"]) != "null" && Convert.ToString(rr["Marks"]).ToUpper() != "A" && Convert.ToString(rr["Marks"]).ToLower() != "na")
                        //            row[41] = rr["Marks"];
                        //        else
                        //            row[41] = "0";

                        //        break;
                        //}
                    }
                    //if (Convert.ToString(row[35]) == "")
                    //    row[35] = "0";
                    //if (Convert.ToString(row[36]) == "")
                    //    row[36] = "0";
                    //if (Convert.ToString(row[37]) == "")
                    //    row[37] = "0";
                    //if (Convert.ToString(row[38]) == "")
                    //    row[38] = "0";
                    //if (Convert.ToString(row[39]) == "")
                    //    row[39] = "0";
                    //if (Convert.ToString(row[40]) == "")
                    //    row[40] = "0";
                    //if (Convert.ToString(row[41]) == "")
                    //    row[41] = "0";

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
                    bussiness.UNM = Convert.ToString(row["UNM"]);
                    bussiness.BHR = Convert.ToString(row["BHR"]);
                    bussiness.SBM = Convert.ToString(row["SBM"]);
                    bussiness.ATD = Convert.ToString(row["ATD"]);
                    bussiness.PRACT = Convert.ToString(row["PRAC"]);
                    bussiness.WRT = Convert.ToString(row["WRT"]);
                    bussiness.ORAL = Convert.ToString(row["ORAL"]);

                    bussiness.DDO = Convert.ToString(row["UNM"]);
                    bussiness.OW = Convert.ToString(row["BHR"]);
                    bussiness.PE = Convert.ToString(row["SBM"]);
                    bussiness.AC = Convert.ToString(row["ATD"]);
                    bussiness.PRA = Convert.ToString(row["PRAC"]);
                    bussiness.THE = Convert.ToString(row["WRT"]);
                    bussiness.OTH = Convert.ToString(row["ORAL"]);

                    Decimal Marks = 0, MaxMarks = 0;
                    Decimal Marks1 = 0, MaxMarks1 = 0;
                    Marks = Convert.ToDecimal(
                        Convert.ToDecimal(row["UNM"].ToString() == "-" ? "0" : row["UNM"].ToString() == "" ? "0" : row["UNM"].ToString() == "null" ? "0" : row["UNM"].ToString().ToUpper() == "NAA" ? "0" : row["UNM"]) +
Convert.ToDecimal(row["BHR"].ToString() == "-" ? "0" : row["BHR"].ToString() == "" ? "0" : row["BHR"].ToString() == "null" ? "0" : row["BHR"].ToString().ToUpper() == "NAA" ? "0" : row["BHR"]) +
Convert.ToDecimal(row["SBM"].ToString() == "-" ? "0" : row["SBM"].ToString() == "" ? "0" : row["SBM"].ToString() == "null" ? "0" : row["SBM"].ToString().ToUpper() == "NAA" ? "0" : row["SBM"]) +
Convert.ToDecimal(row["ATD"].ToString() == "-" ? "0" : row["ATD"].ToString() == "" ? "0" : row["ATD"].ToString() == "null" ? "0" : row["ATD"].ToString().ToUpper() == "NAA" ? "0" : row["ATD"]) +
Convert.ToDecimal(row["PRAC"].ToString() == "-" ? "0" : row["PRAC"].ToString() == "" ? "0" : row["PRAC"].ToString() == "null" ? "0" : row["PRAC"].ToString().ToUpper() == "NAA" ? "0" : row["PRAC"]) +
Convert.ToDecimal(row["WRT"].ToString() == "-" ? "0" : row["WRT"].ToString() == "" ? "0" : row["WRT"].ToString() == "null" ? "0" : row["WRT"].ToString().ToUpper() == "NAA" ? "0" : row["WRT"]) +
Convert.ToDecimal(row["ORAL"].ToString() == "-" ? "0" : row["ORAL"].ToString() == "" ? "0" : row["ORAL"].ToString() == "null" ? "0" : row["ORAL"].ToString().ToUpper() == "NAA" ? "0" : row["ORAL"])
);
                    MaxMarks = Convert.ToDecimal(
   Convert.ToDecimal(row["UNMMaxMarks"].ToString() == "" ? "0" : row["UNMMaxMarks"].ToString() == "null" ? "0" : row["UNMMaxMarks"].ToString().ToUpper() == "NAA" ? "0" : row["UNMMaxMarks"]) +
   Convert.ToDecimal(row["BHRMaxMarks"].ToString() == "" ? "0" : row["BHRMaxMarks"].ToString() == "null" ? "0" : row["BHRMaxMarks"].ToString().ToUpper() == "NAA" ? "0" : row["BHRMaxMarks"]) +
   Convert.ToDecimal(row["SBMMaxMarks"].ToString() == "" ? "0" : row["SBMMaxMarks"].ToString() == "null" ? "0" : row["SBMMaxMarks"].ToString().ToUpper() == "NAA" ? "0" : row["SBMMaxMarks"]) +
   Convert.ToDecimal(row["ATDMaxMarks"].ToString() == "" ? "0" : row["ATDMaxMarks"].ToString() == "null" ? "0" : row["ATDMaxMarks"].ToString().ToUpper() == "NAA" ? "0" : row["ATDMaxMarks"]) +
   Convert.ToDecimal(row["PRACMaxMarks"].ToString() == "" ? "0" : row["PRACMaxMarks"].ToString() == "null" ? "0" : row["PRACMaxMarks"].ToString().ToUpper() == "NAA" ? "0" : row["PRACMaxMarks"]) +
   Convert.ToDecimal(row["WRTMaxMarks"].ToString() == "" ? "0" : row["WRTMaxMarks"].ToString() == "null" ? "0" : row["WRTMaxMarks"].ToString().ToUpper() == "NAA" ? "0" : row["WRTMaxMarks"]) +
   Convert.ToDecimal(row["ORALMaxMarks"].ToString() == "" ? "0" : row["ORALMaxMarks"].ToString() == "null" ? "0" : row["ORALMaxMarks"].ToString().ToUpper() == "NAA" ? "0" : row["ORALMaxMarks"])
   );
                    Marks1 = Convert.ToDecimal(
                       Convert.ToDecimal(row["UNM1"].ToString() == "-" ? "0" : row["UNM1"].ToString() == "" ? "0" : row["UNM1"].ToString() == "null" ? "0" : row["UNM1"].ToString().ToUpper() == "NAA" ? "0" : row["UNM1"]) +
Convert.ToDecimal(row["BHR1"].ToString() == "-" ? "0" : row["BHR1"].ToString() == "" ? "0" : row["BHR1"].ToString() == "null" ? "0" : row["BHR1"].ToString().ToUpper() == "NAA" ? "0" : row["BHR1"]) +
Convert.ToDecimal(row["SBM1"].ToString() == "-" ? "0" : row["SBM1"].ToString() == "" ? "0" : row["SBM1"].ToString() == "null" ? "0" : row["SBM1"].ToString().ToUpper() == "NAA" ? "0" : row["SBM1"]) +
Convert.ToDecimal(row["ATD1"].ToString() == "-" ? "0" : row["ATD1"].ToString() == "" ? "0" : row["ATD1"].ToString() == "null" ? "0" : row["ATD1"].ToString().ToUpper() == "NAA" ? "0" : row["ATD1"]) +
Convert.ToDecimal(row["PRAC1"].ToString() == "-" ? "0" : row["PRAC1"].ToString() == "" ? "0" : row["PRAC1"].ToString() == "null" ? "0" : row["PRAC1"].ToString().ToUpper() == "NAA" ? "0" : row["PRAC1"]) +
Convert.ToDecimal(row["WRT1"].ToString() == "-" ? "0" : row["WRT1"].ToString() == "" ? "0" : row["WRT1"].ToString() == "null" ? "0" : row["WRT1"].ToString().ToUpper() == "NAA" ? "0" : row["WRT1"]) +
Convert.ToDecimal(row["ORAL1"].ToString() == "-" ? "0" : row["ORAL1"].ToString() == "" ? "0" : row["ORAL1"].ToString() == "null" ? "0" : row["ORAL1"].ToString().ToUpper() == "NAA" ? "0" : row["ORAL1"])
);

                    MaxMarks1 = Convert.ToDecimal(
  Convert.ToDecimal(row["UNMMaxMarks1"].ToString() == "" ? "0" : row["UNMMaxMarks1"].ToString() == "null" ? "0" : row["UNMMaxMarks1"].ToString().ToUpper() == "NAA" ? "0" : row["UNMMaxMarks1"]) +
  Convert.ToDecimal(row["BHRMaxMarks1"].ToString() == "" ? "0" : row["BHRMaxMarks1"].ToString() == "null" ? "0" : row["BHRMaxMarks1"].ToString().ToUpper() == "NAA" ? "0" : row["BHRMaxMarks1"]) +
  Convert.ToDecimal(row["SBMMaxMarks1"].ToString() == "" ? "0" : row["SBMMaxMarks1"].ToString() == "null" ? "0" : row["SBMMaxMarks1"].ToString().ToUpper() == "NAA" ? "0" : row["SBMMaxMarks1"]) +
  Convert.ToDecimal(row["ATDMaxMarks1"].ToString() == "" ? "0" : row["ATDMaxMarks1"].ToString() == "null" ? "0" : row["ATDMaxMarks1"].ToString().ToUpper() == "NAA" ? "0" : row["ATDMaxMarks1"]) +
  Convert.ToDecimal(row["PRACMaxMarks1"].ToString() == "" ? "0" : row["PRACMaxMarks1"].ToString() == "null" ? "0" : row["PRACMaxMarks1"].ToString().ToUpper() == "NAA" ? "0" : row["PRACMaxMarks1"]) +
  Convert.ToDecimal(row["WRTMaxMarks1"].ToString() == "" ? "0" : row["WRTMaxMarks1"].ToString() == "null" ? "0" : row["WRTMaxMarks1"].ToString().ToUpper() == "NAA" ? "0" : row["WRTMaxMarks1"]) +
  Convert.ToDecimal(row["ORALMaxMarks1"].ToString() == "" ? "0" : row["ORALMaxMarks1"].ToString() == "null" ? "0" : row["ORALMaxMarks1"].ToString().ToUpper() == "NAA" ? "0" : row["ORALMaxMarks1"])
  );
                    bussiness.Marks = Marks.ToString();
                    bussiness.grades = Getgradeandpoints(Marks, MaxMarks, 0);

                    bussiness.Marks1 = Marks.ToString();
                    bussiness.grades1 = Getgradeandpoints(Marks1, MaxMarks1, 0);
                    ilist.Add(bussiness);
                }
                string open = reopen == "" ? "-" : reopen;
                string currentdate = curdate == "" ? "-" : curdate;
                CreateHTMLFilefinal(dtmain, semester, BatchId, Convert.ToString(dtgreensheet.Rows[0]["Address"]), Convert.ToString(dtgreensheet.Rows[0]["CompanyName"]), standard, division, "PrePrimaryResult", batchcode, stand, reopen, curdate);
            }
        }
        catch (Exception m)
        {
            return null;
        }
        return ilist;
    }

    public static string CreateHTMLFilefinal(DataTable dt, string semester, string batchid, string Address, string SchoolName, string standard, string division, string FileName, string batchcode, Int32 stand, string reopen, string curdate)
    {
        Int32 i = 0;
        OperationClass operation = new OperationClass();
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
            if (!Directory.Exists(HttpContext.Current.Server.MapPath("../reportfiles/")))
                Directory.CreateDirectory(HttpContext.Current.Server.MapPath("../reportfiles/"));
            FileInfo ff = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/" + FileName + ".html"));
            if (ff.Exists)
                ff.Delete();
            string nextstd = string.Format(@"select distinct roman_keyword from  tblclassmaster  where acadmic_year={0} and 
batchCode='{1}' and class_name=ltrim(rtrim('{2}'))",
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
                sb.Append("<table cellSpacing='0' cellPadding='2' style='font-size:30.0pt; font-family:Lucida Fax; width:100%;'>");
                sb.Append("<tr>");
                sb.Append("<td rowspan='3' style='text-align:left; width:15%;' >");
                sb.Append("<img style='width:160px;height:115px;' src=\"" + MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/Picture3.png")) + "\"/></td>");
                sb.Append("<td style='font-family:Lucida Fax; font-size:23pt; text-align:center;'>" + name + "</td>");
                sb.Append("<td rowspan='3' style='text-align:left; width:15%;' ></td>");
                sb.Append("</tr>");
                sb.Append("<tr><td style='font-family:Lucida Fax; font-size:10pt; text-align:center;'  >" + address + "</td></tr>");
                sb.Append("<tr><td style='font-family:Lucida Fax; font-size:12pt; text-align:center;' >&nbsp;</td></tr>");
                sb.Append("<br/>");
                sb.Append("</table>");

                #region remarks

                GetRemarks = string.Format(@"select specialprogress,interesthobbies,improvement from tblStudentsRemarksDetailsForResult where acadmic_year={0} and
studentcode='{1}'  and semester=2", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToString(dtnew.Rows[0]["Student_code"]), semester);
                DTRemakrs = operation.GetTable4Command(GetRemarks);

                #endregion remarks

                    sb.Append("<center><font size='4 px'; family='calibri'>");
                    sb.Append("PROGRESS REPORT");
                    sb.Append("</font></center>");
               
                sb.Append("<div>");
                sb.Append("<table cellSpacing='0' cellPadding='2' style='font-size:11.0pt; font-family:Calibri; width:100%;'>");
                sb.Append("<tr>");
                sb.Append("<td style=' width:5%;background:grey;' class='rightborder'><b>STD.</b></td>");
                sb.Append("<td style=' width:5%;background:grey;' class='rightborder'><b>DIV.</b></td>");
                sb.Append("<td style=' width:7%;background:grey;'  class='rightborder'><b>ROLL NO.</b></td>");
                //sb.Append("<td style=' width:8%;background:grey;' class='rightborder' ><b>G.R. NO.</b></td>");
                //sb.Append("<td style=' width:7%' class='rightborder' ><b>CODE</b></td>");
                //sb.Append("<td style=' width:7%;background:grey;' class='rightborder' ><b>UID No.</b></td>");
                sb.Append("<td style=' width:25%;background:grey;' class='rightborder'><b>STUDENT'S NAME</b></td>");
                sb.Append("<td style=' width:13%;background:grey;' class='rightborder'><b>ACADEMIC YEAR</b></td>");
                sb.Append("<td style=' width:13%;background:grey;' class='rightborder'><b>SECTION</b></td>");
                sb.Append("<td style=' width:12%;background:grey;'  class='rightborder'><b>D.O.B</b></td>");
                sb.Append("</tr>");
                sb.Append("<tr>");
                sb.Append("<td style=' width:5%' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["std"]).ToUpper() + "</td>");
                sb.Append("<td style=' width:5%' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["Division"]).ToUpper() + "</td>");
                sb.Append("<td style=' width:7%' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["RN"]).ToUpper() + "</td>");
                //sb.Append("<td style=' width:8%' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["GRNumber"]).ToUpper() + "</td>");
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
                sb.Append("  <tr>");
                sb.Append("  <td rowspan='2' style='width:20%;background:grey;'class='topborder' >   <b>       SUBJECTS</b>       </td>");


                sb.Append("<td  style='width:10%;background:grey;'  class='lefttopborder'>    <b>      IST TERM<BR/>(A)   </b>     </td>");
                sb.Append("<td colspan='1'   style='width:10%;background:grey;' class='lefttopborder'> <b>  2ND TERM<BR/>(B)  </b>      </td>");
                sb.Append("<td colspan='1' style='width:10%;background:grey;' class='lefttopborder'>    <b>   (A)+(B)  </b>   </td>");



                sb.Append("<td class='signborder' style='width:40%;font-size:10.0pt;background:grey;' colspan='2'>   <b>       TEACHERS REMARKS    </b>    </td>");
                sb.Append("<td class='signborder' style='width:10%;font-size:10.0pt;background:grey;' colspan='3'>   <b>    ATTENDANCE  </b>    </td>");
                sb.Append("</tr>");
                sb.Append("<tr>");
                sb.Append("<td class='signborder' style='width:8%;font-size:10.0pt;background:grey;'>  <b>        GRADES  </b>   </td>");
                sb.Append("<td class='signborder' style='width:8%;font-size:10.0pt;background:grey;'>  <b>        GRADES  </b>   </td>");
                sb.Append("<td class='signborder' style='width:8%;font-size:10.0pt;background:grey;'>  <b>        GRADES  </b>   </td>");
                sb.Append("<td class='signborder' style='width:20%;font-size:10.0pt;background:grey;'>  <b>        IST TERM  </b>   </td>");
                sb.Append("<td class='signborder' style='width:20%;font-size:10.0pt;background:grey;'>  <b>        2ND TERM  </b>   </td>");
                sb.Append("<td class='signborder' style='width:8%;font-size:10.0pt;background:grey;'>  <b>        MONTH  </b>   </td>");
                sb.Append("<td class='signborder' style='width:8%;font-size:10.0pt;background:grey;'>  <b>        WORKING<BR/>DAYS  </b>   </td>");
                sb.Append("<td class='signborder' style='width:8%;font-size:10.0pt;background:grey;'>  <b>        PRESENT<BR/>DAYS  </b>   </td>");
                sb.Append("</tr>");
                string sql = string.Format(@"select distinct CAST (subjectcode AS varchar) subjectcode,title from tblcoursemaster where 
 batchCode='{1}' and class_Name='{2}' order by CAST (subjectcode AS varchar) ", semester, batchid, standard);
                DataTable dtsubject = operation.GetTable4Command(sql);
                Int32 count = Convert.ToInt32(dtsubject.Rows.Count);
                DataView dvsubject = new DataView(dtsubject);
                Int32 totaldays = 0;
                DataView dvsubjectwise = new DataView();
                DataTable dtsubwisemew = new DataTable();
                string days = "";
                dtsubject = dvsubject.ToTable(true, "subjectcode", "title");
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
                            decimal femarks1 = 0, femaxmarks1 = 0, fesetotalmarks1 = 0, fesetotalmaxmarks1 = 0;
                            femarks = (Convert.ToDecimal(Convert.ToDecimal(dtsubwisemew.Rows[z]["UNM"].ToString() == "-" ? "0" : dtsubwisemew.Rows[z]["UNM"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["UNM"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["UNM"].ToString().ToUpper() == "NA" ? "0" : dtsubwisemew.Rows[z]["UNM"].ToString().ToUpper() == "NAA" ? "0" : dtsubwisemew.Rows[z]["UNM"]) +
                            Convert.ToDecimal(dtsubwisemew.Rows[z]["BHR"].ToString() == "-" ? "0" : dtsubwisemew.Rows[z]["BHR"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["BHR"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["BHR"].ToString().ToUpper() == "NA" ? "0" : dtsubwisemew.Rows[z]["BHR"].ToString().ToUpper() == "NAA" ? "0" : dtsubwisemew.Rows[z]["BHR"]) +
                            Convert.ToDecimal(dtsubwisemew.Rows[z]["SBM"].ToString() == "-" ? "0" : dtsubwisemew.Rows[z]["SBM"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["SBM"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["SBM"].ToString().ToUpper() == "NA" ? "0" : dtsubwisemew.Rows[z]["SBM"].ToString().ToUpper() == "NAA" ? "0" : dtsubwisemew.Rows[z]["SBM"]) +
                            Convert.ToDecimal(dtsubwisemew.Rows[z]["ATD"].ToString() == "-" ? "0" : dtsubwisemew.Rows[z]["ATD"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["ATD"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["ATD"].ToString().ToUpper() == "NA" ? "0" : dtsubwisemew.Rows[z]["ATD"].ToString().ToUpper() == "NAA" ? "0" : dtsubwisemew.Rows[z]["ATD"]) +
                            Convert.ToDecimal(dtsubwisemew.Rows[z]["PRAC"].ToString() == "-" ? "0" : dtsubwisemew.Rows[z]["PRAC"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["PRAC"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["PRAC"].ToString().ToUpper() == "NA" ? "0" : dtsubwisemew.Rows[z]["PRAC"].ToString().ToUpper() == "NAA" ? "0" : dtsubwisemew.Rows[z]["PRAC"]) +
                            Convert.ToDecimal(dtsubwisemew.Rows[z]["WRT"].ToString() == "-" ? "0" : dtsubwisemew.Rows[z]["WRT"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["WRT"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["WRT"].ToString().ToUpper() == "NA" ? "0" : dtsubwisemew.Rows[z]["WRT"].ToString().ToUpper() == "NAA" ? "0" : dtsubwisemew.Rows[z]["WRT"]) +
                            Convert.ToDecimal(dtsubwisemew.Rows[z]["ORAL"].ToString() == "-" ? "0" : dtsubwisemew.Rows[z]["ORAL"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["ORAL"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["ORAL"].ToString().ToUpper() == "NA" ? "0" : dtsubwisemew.Rows[z]["ORAL"].ToString().ToUpper() == "NAA" ? "0" : dtsubwisemew.Rows[z]["ORAL"])
                            ));

                            femaxmarks = (Convert.ToDecimal(Convert.ToDecimal(dtsubwisemew.Rows[z]["UNMMaxMarks"].ToString() == "-" ? "0" : dtsubwisemew.Rows[z]["UNMMaxMarks"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["UNMMaxMarks"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["UNMMaxMarks"].ToString().ToUpper() == "NA" ? "0" : dtsubwisemew.Rows[z]["UNMMaxMarks"].ToString().ToUpper() == "NAA" ? "0" : dtsubwisemew.Rows[z]["UNMMaxMarks"]) +
                            Convert.ToDecimal(dtsubwisemew.Rows[z]["BHRMaxMarks"].ToString() == "-" ? "0" : dtsubwisemew.Rows[z]["BHRMaxMarks"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["BHRMaxMarks"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["BHRMaxMarks"].ToString().ToUpper() == "NA" ? "0" : dtsubwisemew.Rows[z]["BHRMaxMarks"].ToString().ToUpper() == "NAA" ? "0" : dtsubwisemew.Rows[z]["BHRMaxMarks"]) +
                            Convert.ToDecimal(dtsubwisemew.Rows[z]["SBMMaxMarks"].ToString() == "-" ? "0" : dtsubwisemew.Rows[z]["SBMMaxMarks"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["SBMMaxMarks"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["SBMMaxMarks"].ToString().ToUpper() == "NA" ? "0" : dtsubwisemew.Rows[z]["SBMMaxMarks"].ToString().ToUpper() == "NAA" ? "0" : dtsubwisemew.Rows[z]["SBMMaxMarks"]) +
                            Convert.ToDecimal(dtsubwisemew.Rows[z]["ATDMaxMarks"].ToString() == "-" ? "0" : dtsubwisemew.Rows[z]["ATDMaxMarks"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["ATDMaxMarks"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["ATDMaxMarks"].ToString().ToUpper() == "NA" ? "0" : dtsubwisemew.Rows[z]["ATDMaxMarks"].ToString().ToUpper() == "NAA" ? "0" : dtsubwisemew.Rows[z]["ATDMaxMarks"]) +
                            Convert.ToDecimal(dtsubwisemew.Rows[z]["PRACMaxMarks"].ToString() == "-" ? "0" : dtsubwisemew.Rows[z]["PRACMaxMarks"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["PRACMaxMarks"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["PRACMaxMarks"].ToString().ToUpper() == "NA" ? "0" : dtsubwisemew.Rows[z]["PRACMaxMarks"].ToString().ToUpper() == "NAA" ? "0" : dtsubwisemew.Rows[z]["PRACMaxMarks"]) +
                            Convert.ToDecimal(dtsubwisemew.Rows[z]["WRTMaxMarks"].ToString() == "-" ? "0" : dtsubwisemew.Rows[z]["WRTMaxMarks"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["WRTMaxMarks"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["WRTMaxMarks"].ToString().ToUpper() == "NA" ? "0" : dtsubwisemew.Rows[z]["WRTMaxMarks"].ToString().ToUpper() == "NAA" ? "0" : dtsubwisemew.Rows[z]["WRTMaxMarks"]) +
                            Convert.ToDecimal(dtsubwisemew.Rows[z]["ORALMaxMarks"].ToString() == "-" ? "0" : dtsubwisemew.Rows[z]["ORALMaxMarks"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["ORALMaxMarks"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["ORALMaxMarks"].ToString().ToUpper() == "NA" ? "0" : dtsubwisemew.Rows[z]["ORALMaxMarks"].ToString().ToUpper() == "NAA" ? "0" : dtsubwisemew.Rows[z]["ORALMaxMarks"])
                            ));


                            femarks1 = (Convert.ToDecimal(Convert.ToDecimal(dtsubwisemew.Rows[z]["UNM1"].ToString() == "-" ? "0" : dtsubwisemew.Rows[z]["UNM1"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["UNM1"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["UNM1"].ToString().ToUpper() == "NA" ? "0" : dtsubwisemew.Rows[z]["UNM1"].ToString().ToUpper() == "NAA" ? "0" : dtsubwisemew.Rows[z]["UNM1"]) +
                            Convert.ToDecimal(dtsubwisemew.Rows[z]["BHR1"].ToString() == "-" ? "0" : dtsubwisemew.Rows[z]["BHR1"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["BHR1"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["BHR1"].ToString().ToUpper() == "NA" ? "0" : dtsubwisemew.Rows[z]["BHR1"].ToString().ToUpper() == "NAA" ? "0" : dtsubwisemew.Rows[z]["BHR1"]) +
                            Convert.ToDecimal(dtsubwisemew.Rows[z]["SBM1"].ToString() == "-" ? "0" : dtsubwisemew.Rows[z]["SBM1"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["SBM1"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["SBM1"].ToString().ToUpper() == "NA" ? "0" : dtsubwisemew.Rows[z]["SBM1"].ToString().ToUpper() == "NAA" ? "0" : dtsubwisemew.Rows[z]["SBM1"]) +
                            Convert.ToDecimal(dtsubwisemew.Rows[z]["ATD1"].ToString() == "-" ? "0" : dtsubwisemew.Rows[z]["ATD1"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["ATD1"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["ATD1"].ToString().ToUpper() == "NA" ? "0" : dtsubwisemew.Rows[z]["ATD1"].ToString().ToUpper() == "NAA" ? "0" : dtsubwisemew.Rows[z]["ATD1"]) +
                            Convert.ToDecimal(dtsubwisemew.Rows[z]["PRAC1"].ToString() == "-" ? "0" : dtsubwisemew.Rows[z]["PRAC1"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["PRAC1"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["PRAC1"].ToString().ToUpper() == "NA" ? "0" : dtsubwisemew.Rows[z]["PRAC1"].ToString().ToUpper() == "NAA" ? "0" : dtsubwisemew.Rows[z]["PRAC1"]) +
                            Convert.ToDecimal(dtsubwisemew.Rows[z]["WRT1"].ToString() == "-" ? "0" : dtsubwisemew.Rows[z]["WRT1"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["WRT1"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["WRT1"].ToString().ToUpper() == "NA" ? "0" : dtsubwisemew.Rows[z]["WRT1"].ToString().ToUpper() == "NAA" ? "0" : dtsubwisemew.Rows[z]["WRT1"]) +
                            Convert.ToDecimal(dtsubwisemew.Rows[z]["ORAL1"].ToString() == "-" ? "0" : dtsubwisemew.Rows[z]["ORAL1"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["ORAL1"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["ORAL1"].ToString().ToUpper() == "NA" ? "0" : dtsubwisemew.Rows[z]["ORAL1"].ToString().ToUpper() == "NAA" ? "0" : dtsubwisemew.Rows[z]["ORAL1"])
                            ));

                            femaxmarks1 = (Convert.ToDecimal(Convert.ToDecimal(dtsubwisemew.Rows[z]["UNMMaxMarks1"].ToString() == "-" ? "0" : dtsubwisemew.Rows[z]["UNMMaxMarks1"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["UNMMaxMarks1"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["UNMMaxMarks1"].ToString().ToUpper() == "NA" ? "0" : dtsubwisemew.Rows[z]["UNMMaxMarks1"].ToString().ToUpper() == "NAA" ? "0" : dtsubwisemew.Rows[z]["UNMMaxMarks1"]) +
                           Convert.ToDecimal(dtsubwisemew.Rows[z]["BHRMaxMarks1"].ToString() == "-" ? "0" : dtsubwisemew.Rows[z]["BHRMaxMarks1"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["BHRMaxMarks1"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["BHRMaxMarks1"].ToString().ToUpper() == "NA" ? "0" : dtsubwisemew.Rows[z]["BHRMaxMarks1"].ToString().ToUpper() == "NAA" ? "0" : dtsubwisemew.Rows[z]["BHRMaxMarks1"]) +
                           Convert.ToDecimal(dtsubwisemew.Rows[z]["SBMMaxMarks1"].ToString() == "-" ? "0" : dtsubwisemew.Rows[z]["SBMMaxMarks1"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["SBMMaxMarks1"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["SBMMaxMarks1"].ToString().ToUpper() == "NA" ? "0" : dtsubwisemew.Rows[z]["SBMMaxMarks1"].ToString().ToUpper() == "NAA" ? "0" : dtsubwisemew.Rows[z]["SBMMaxMarks1"]) +
                           Convert.ToDecimal(dtsubwisemew.Rows[z]["ATDMaxMarks1"].ToString() == "-" ? "0" : dtsubwisemew.Rows[z]["ATDMaxMarks1"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["ATDMaxMarks1"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["ATDMaxMarks1"].ToString().ToUpper() == "NA" ? "0" : dtsubwisemew.Rows[z]["ATDMaxMarks1"].ToString().ToUpper() == "NAA" ? "0" : dtsubwisemew.Rows[z]["ATDMaxMarks1"]) +
                           Convert.ToDecimal(dtsubwisemew.Rows[z]["PRACMaxMarks1"].ToString() == "-" ? "0" : dtsubwisemew.Rows[z]["PRACMaxMarks1"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["PRACMaxMarks1"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["PRACMaxMarks1"].ToString().ToUpper() == "NA" ? "0" : dtsubwisemew.Rows[z]["PRACMaxMarks1"].ToString().ToUpper() == "NAA" ? "0" : dtsubwisemew.Rows[z]["PRACMaxMarks1"]) +
                           Convert.ToDecimal(dtsubwisemew.Rows[z]["WRTMaxMarks1"].ToString() == "-" ? "0" : dtsubwisemew.Rows[z]["WRTMaxMarks1"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["WRTMaxMarks1"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["WRTMaxMarks1"].ToString().ToUpper() == "NA" ? "0" : dtsubwisemew.Rows[z]["WRTMaxMarks1"].ToString().ToUpper() == "NAA" ? "0" : dtsubwisemew.Rows[z]["WRTMaxMarks1"]) +
                           Convert.ToDecimal(dtsubwisemew.Rows[z]["ORALMaxMarks1"].ToString() == "-" ? "0" : dtsubwisemew.Rows[z]["ORALMaxMarks1"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["ORALMaxMarks1"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["ORALMaxMarks1"].ToString().ToUpper() == "NA" ? "0" : dtsubwisemew.Rows[z]["ORALMaxMarks1"].ToString().ToUpper() == "NAA" ? "0" : dtsubwisemew.Rows[z]["ORALMaxMarks1"])
                           ));

                            fesetotalmarks = femarks;
                            fesetotalmaxmarks = femaxmarks;


                            fesetotalmarks1 = femarks1;
                            fesetotalmaxmarks1 = femaxmarks1;

                            decimal totaltermmin = 0, totaltermmax = 0;
                            totaltermmin = fesetotalmarks + fesetotalmarks1;
                            totaltermmax = fesetotalmaxmarks + fesetotalmaxmarks1;
                            for (i = 1; i < 10; i++)
                            {
                                switch (i)
                                {
                                    case 1:
                                        if (dtsubject.Rows.Count > w)
                                        {
                                            sb.Append("<td style='text-align:left; ' class='startborder'>&nbsp;&nbsp;" + Convert.ToString(dtsubwisemew.Rows[z]["subjecttitle"]) + "</td>");
                                        }
                                        else
                                            sb.Append("<td style='text-align:left; ' class='startborder'></td>");
                                        break;

                                    case 2:
                                        string fesetotalgrade = Getgradeandpoints(fesetotalmarks, fesetotalmaxmarks, 0);
                                        if (dtsubject.Rows.Count > w)
                                        {
                                            sb.Append("<td class='signborder'>" + Convert.ToString(fesetotalgrade) + "</td>");
                                        }
                                        else
                                            sb.Append("<td class='signborder'></td>");
                                        break;

                                    case 3:
                                        string fesetotalgrade1 = Getgradeandpoints(fesetotalmarks1, fesetotalmaxmarks1, 0);
                                        if (dtsubject.Rows.Count > w)
                                        {
                                            sb.Append("<td class='signborder'>" + Convert.ToString(fesetotalgrade1) + "</td>");
                                        }
                                        else
                                            sb.Append("<td class='signborder'></td>");
                                        break;

                                    case 4:
                                        string fesetotalgradetotal = Getgradeandpoints(totaltermmin, totaltermmax, 0);
                                        if (dtsubject.Rows.Count > w)
                                        {
                                            sb.Append("<td class='signborder'>" + Convert.ToString(fesetotalgradetotal) + "</td>");
                                        }
                                        else
                                            sb.Append("<td class='signborder'></td>");
                                        break;
                                    case 8:
                                  
                                            sb.Append("<td class='signborder'></td>");
                                   
                                            sb.Append("<td class='signborder'></td>");
                                      
                                        break;
                                    case 9:
                                        string totalpresent = "";
                                        string attendance = "";
                                    
                                            if (w == 0)
                                            {
                                                sb.Append("<td style='width:5%; ' class='signborder'>JUN</td>");
                                                string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails"));
                                                if (attendance_type == "9")
                                                {
                                                    totalpresent = string.Format(@"select count(distinct attendencedate) from tblstudentattendencedetails where attendencemonth='June' and day_status=1
and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}'", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]));
                                                }
                                                else if (attendance_type == "10")
                                                {
                                                    totalpresent = string.Format(@"select present from tblstudentattendencedetails where  attendencemonth=6 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                                }
                                                else
                                                {
                                                    totalpresent = string.Format(@"select present from tblstudentattendencedetailsmonthly where  attendencemonth=6 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                                }
                                                attendance = operation.ExecuteScalar4Command(totalpresent);
                                                if (attendance == "")
                                                {
                                                    attendance = "0";
                                                }


                                                string sql1 = "";
                                                if (attendance_type == "9")
                                                {
                                                    sql1 = string.Format(@"select count(Present) from tblstudentattendencedetails where day_status=1 and attendencemonth='June' and acadmic_year={0} and studentcode={1} and Present='P'", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));
                                                }
                                                else
                                                {
                                                    sql1 = string.Format(@"select jun from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                                }
                                                days = operation.ExecuteScalar4Command(Convert.ToString(sql1));
                                                totaldays = totaldays + (Convert.ToInt32(days == "" ? "0" : days));


                                                if (days == "0")
                                                {
                                                    days = "";
                                                }
                                                if (attendance == "0")
                                                {
                                                    attendance = "";
                                                }
                                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days == "" ? "" : days) + "</td>");
                                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                            }
                                            else if (w == 1)
                                            {
                                                sb.Append("<td class='signborder'>JUL</td>");
                                                string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails"));
                                                if (attendance_type == "9")
                                                {
                                                    totalpresent = string.Format(@"select count(distinct attendencedate) from tblstudentattendencedetails where attendencemonth='July' and day_status=1
and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}'", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]));
                                                }
                                                else if (attendance_type == "10")
                                                {
                                                    totalpresent = string.Format(@"select present from tblstudentattendencedetails where  attendencemonth=7 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                                }
                                                else
                                                {
                                                    totalpresent = string.Format(@"select present from tblstudentattendencedetailsmonthly where  attendencemonth=7 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                                }
                                                attendance = operation.ExecuteScalar4Command(totalpresent);
                                                if (attendance == "")
                                                {
                                                    attendance = "0";
                                                }

                                                string sql1 = "";
                                                if (attendance_type == "9")
                                                {
                                                    sql1 = string.Format(@"select count(Present) from tblstudentattendencedetails where day_status=1 and attendencemonth='July' and acadmic_year={0} and studentcode={1} and Present='P'", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));
                                                }
                                                else
                                                {
                                                    sql1 = string.Format(@"select July from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                                }
                                                days = operation.ExecuteScalar4Command(sql1);

                                                totaldays = totaldays + (Convert.ToInt32(days == "" ? "0" : days));
                                                if (days == "0")
                                                {
                                                    days = "";
                                                }
                                                if (attendance == "0")
                                                {
                                                    attendance = "";
                                                }
                                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days == "" ? "" : days) + "</td>");
                                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                            }
                                            else if (w == 2)
                                            {
                                                sb.Append("<td class='signborder'>AUG</td>");
                                                string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails"));
                                                string sql1 = "";
                                                if (attendance_type == "9")
                                                {
                                                    totalpresent = string.Format(@"select count(distinct attendencedate) from tblstudentattendencedetails where attendencemonth='August' and day_status=1
and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}'", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]));
                                                }
                                                else if (attendance_type == "10")
                                                {
                                                    totalpresent = string.Format(@"select present from tblstudentattendencedetails where  attendencemonth=8 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                                }
                                                else
                                                {
                                                    totalpresent = string.Format(@"select present from tblstudentattendencedetailsmonthly where  attendencemonth=8 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                                }
                                                attendance = operation.ExecuteScalar4Command(totalpresent);
                                                if (attendance == "")
                                                {
                                                    attendance = "0";
                                                }

                                                if (attendance_type == "9")
                                                {
                                                    sql1 = string.Format(@"select count(Present) from tblstudentattendencedetails where day_status=1 and attendencemonth='August' and acadmic_year={0} and studentcode={1} and Present='P'", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));

                                                }
                                                else
                                                {
                                                    sql1 = string.Format(@"select aug from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                                }
                                                days = operation.ExecuteScalar4Command(sql1);

                                                totaldays = totaldays + (Convert.ToInt32(days == "" ? "0" : days));
                                                if (days == "0")
                                                {
                                                    days = "";
                                                }
                                                if (attendance == "0")
                                                {
                                                    attendance = "";
                                                }
                                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days == "" ? "" : days) + "</td>");
                                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                            }
                                            else if (w == 3)
                                            {
                                                sb.Append("<td class='signborder'>SEP</td>");
                                                string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails"));
                                                if (attendance_type == "9")
                                                {
                                                    totalpresent = string.Format(@"select count(distinct attendencedate) from tblstudentattendencedetails where attendencemonth='September' and day_status=1
and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}'", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]));
                                                }
                                                else if (attendance_type == "10")
                                                {
                                                    totalpresent = string.Format(@"select present from tblstudentattendencedetails where  attendencemonth=9 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                                }
                                                else
                                                {
                                                    totalpresent = string.Format(@"select present from tblstudentattendencedetailsmonthly where  attendencemonth=9 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                                }
                                                attendance = operation.ExecuteScalar4Command(totalpresent);
                                                if (attendance == "")
                                                {
                                                    attendance = "0";
                                                }

                                                string sql1 = "";
                                                if (attendance_type == "9")
                                                {
                                                    sql1 = string.Format(@"select count(Present) from tblstudentattendencedetails where day_status=1 and attendencemonth='September' and acadmic_year={0} and studentcode={1} and Present='P'", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));

                                                }
                                                else
                                                {
                                                    sql1 = string.Format(@"select sep from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                                }
                                                days = operation.ExecuteScalar4Command(sql1);

                                                totaldays = totaldays + (Convert.ToInt32(days == "" ? "0" : days));
                                                if (days == "0")
                                                {
                                                    days = "";
                                                }
                                                if (attendance == "0")
                                                {
                                                    attendance = "";
                                                }
                                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days == "" ? "" : days) + "</td>");
                                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                            }
                                            else if (w == 4)
                                            {
                                                string sql1 = "";
                                                sb.Append("<td class='signborder'>OCT</td>");
                                                string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails"));
                                                if (attendance_type == "9")
                                                {
                                                    totalpresent = string.Format(@"select count(distinct attendencedate) from tblstudentattendencedetails where attendencemonth='October' and day_status=1
and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}'", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]));
                                                }
                                                else if (attendance_type == "10")
                                                {
                                                    totalpresent = string.Format(@"select present from tblstudentattendencedetails where  attendencemonth=10 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                                }
                                                else
                                                {
                                                    totalpresent = string.Format(@"select present from tblstudentattendencedetailsmonthly where  attendencemonth=10 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                                }
                                                attendance = operation.ExecuteScalar4Command(totalpresent);
                                                if (attendance == "")
                                                {
                                                    attendance = "0";
                                                }

                                                if (attendance_type == "9")
                                                {

                                                    sql1 = string.Format(@"select count(Present) from tblstudentattendencedetails where day_status=1 and attendencemonth='October' and acadmic_year={0} and studentcode={1} and Present='P'", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));
                                                }
                                                else
                                                {
                                                    sql1 = string.Format(@"select oct from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                                }
                                                days = operation.ExecuteScalar4Command(sql1);

                                                totaldays = totaldays + (Convert.ToInt32(days == "" ? "0" : days));
                                                if (days == "0")
                                                {
                                                    days = "";
                                                }
                                                if (attendance == "0")
                                                {
                                                    attendance = "";
                                                }
                                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days == "" ? "" : days) + "</td>");
                                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                            }

                                            else if (w == 5)
                                            {
                                                sb.Append("<td style='width:5%;' class='signborder'>NOV</td>");
                                                string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails"));
                                                if (attendance_type == "9")
                                                {
                                                    totalpresent = string.Format(@"select count(distinct attendencedate) from tblstudentattendencedetails where attendencemonth='November' and day_status=1
and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}'", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]));

                                                }
                                                else if (attendance_type == "10")
                                                {
                                                    totalpresent = string.Format(@"select present from tblstudentattendencedetails where  attendencemonth=11 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                                }
                                                else
                                                {
                                                    totalpresent = string.Format(@"select present from tblstudentattendencedetailsmonthly where  attendencemonth=11 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                                }
                                                attendance = operation.ExecuteScalar4Command(totalpresent);
                                                if (attendance == "")
                                                {
                                                    attendance = "0";
                                                }

                                                string sql1 = "";
                                                if (attendance_type == "9")
                                                {
                                                    sql1 = string.Format(@"select Present from tblstudentattendencedetails where day_status=1 and attendencemonth='November' and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));

                                                }
                                                else
                                                {
                                                    sql1 = string.Format(@"select nov from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                                }
                                                days = operation.ExecuteScalar4Command(sql1);

                                                totaldays = totaldays + (Convert.ToInt32(days == "" ? "0" : days));
                                                if (days == "0")
                                                {
                                                    days = "";
                                                }
                                                if (attendance == "0")
                                                {
                                                    attendance = "";
                                                }
                                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days == "" ? "" : days) + "</td>");
                                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                            }

                                            else if (w == 6)
                                            {
                                                sb.Append("<td style='width:5%;' class='signborder'>DEC</td>");
                                                string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails"));
                                                if (attendance_type == "9")
                                                {
                                                    totalpresent = string.Format(@"select count(distinct attendencedate) from tblstudentattendencedetails where attendencemonth='December' and day_status=1
and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}'", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]));
                                                }
                                                else if (attendance_type == "10")
                                                {
                                                    totalpresent = string.Format(@"select present from tblstudentattendencedetails where  attendencemonth=12 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                                }
                                                else
                                                {
                                                    totalpresent = string.Format(@"select present from tblstudentattendencedetailsmonthly where  attendencemonth=12 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                                }
                                                attendance = operation.ExecuteScalar4Command(totalpresent);
                                                if (attendance == "")
                                                {
                                                    attendance = "0";
                                                }

                                                string sql1 = "";
                                                if (attendance_type == "9")
                                                {
                                                    sql1 = string.Format(@"select Present from tblstudentattendencedetails where day_status=1 and attendencemonth='December' and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));
                                                }
                                                else
                                                {
                                                    sql1 = string.Format(@"select dec from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                                }
                                                days = operation.ExecuteScalar4Command(sql1);

                                                totaldays = totaldays + (Convert.ToInt32(days == "" ? "0" : days));
                                                if (days == "0")
                                                {
                                                    days = "";
                                                }
                                                if (attendance == "0")
                                                {
                                                    attendance = "";
                                                }
                                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days == "" ? "" : days) + "</td>");
                                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                            }
                                            else if (w == 7)
                                            {
                                                sb.Append("<td style='width:5%;' class='signborder'>JAN</td>");
                                                string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails"));
                                                if (attendance_type == "9")
                                                {
                                                    totalpresent = string.Format(@"select count(distinct attendencedate) from tblstudentattendencedetails where attendencemonth='January' and day_status=1
and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}'", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]));
                                                }
                                                else if (attendance_type == "10")
                                                {
                                                    totalpresent = string.Format(@"select present from tblstudentattendencedetails where  attendencemonth=1 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                                }
                                                else
                                                {
                                                    totalpresent = string.Format(@"select present from tblstudentattendencedetailsmonthly where  attendencemonth=1 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                                }
                                                attendance = operation.ExecuteScalar4Command(totalpresent);
                                                if (attendance == "")
                                                {
                                                    attendance = "0";
                                                }

                                                string sql1 = "";
                                                if (attendance_type == "9")
                                                {
                                                    sql1 = string.Format(@"select Present from tblstudentattendencedetails where day_status=1 and attendencemonth='January' and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));
                                                }
                                                else
                                                {
                                                    sql1 = string.Format(@"select jan from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                                }
                                                days = operation.ExecuteScalar4Command(sql1);

                                                totaldays = totaldays + (Convert.ToInt32(days == "" ? "0" : days));
                                                if (days == "0")
                                                {
                                                    days = "";
                                                }
                                                if (attendance == "0")
                                                {
                                                    attendance = "";
                                                }
                                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days == "" ? "" : days) + "</td>");
                                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                            }

                                            else if (w == 8)
                                            {
                                                sb.Append("<td style='width:5%;' class='signborder'>FEB</td>");
                                                string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails"));
                                                if (attendance_type == "9")
                                                {
                                                    totalpresent = string.Format(@"select count(distinct attendencedate) from tblstudentattendencedetails where attendencemonth='july' and day_status=1
and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}'", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]));
                                                }
                                                else if (attendance_type == "10")
                                                {
                                                    totalpresent = string.Format(@"select present from tblstudentattendencedetails where  attendencemonth=2 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                                }
                                                else
                                                {
                                                    totalpresent = string.Format(@"select present from tblstudentattendencedetailsmonthly where  attendencemonth=2 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                                }
                                                attendance = operation.ExecuteScalar4Command(totalpresent);
                                                if (attendance == "")
                                                {
                                                    attendance = "0";
                                                }

                                                string sql1 = "";
                                                if (attendance_type == "9")
                                                {
                                                    sql1 = string.Format(@"select Present from tblstudentattendencedetails where day_status=1 and attendencemonth='February' and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));
                                                }
                                                else
                                                {
                                                    sql1 = string.Format(@"select feb from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                                }
                                                days = operation.ExecuteScalar4Command(sql1);

                                                totaldays = totaldays + (Convert.ToInt32(days == "" ? "0" : days));
                                                if (days == "0")
                                                {
                                                    days = "";
                                                }
                                                if (attendance == "0")
                                                {
                                                    attendance = "";
                                                }
                                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days == "" ? "" : days) + "</td>");
                                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                            }
                                            else if (w == 9)
                                            {
                                                sb.Append("<td style='width:5%; ' class='signborder'>MAR</td>");
                                                string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails"));
                                                if (attendance_type == "9")
                                                {
                                                    totalpresent = string.Format(@"select count(distinct attendencedate) from tblstudentattendencedetails where attendencemonth='july' and day_status=1
and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}'", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]));
                                                }
                                                else if (attendance_type == "10")
                                                {
                                                    totalpresent = string.Format(@"select present from tblstudentattendencedetails where  attendencemonth=3 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                                }
                                                else
                                                {
                                                    totalpresent = string.Format(@"select present from tblstudentattendencedetailsmonthly where  attendencemonth=3 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                                }
                                                attendance = operation.ExecuteScalar4Command(totalpresent);
                                                if (attendance == "")
                                                {
                                                    attendance = "0";
                                                }

                                                string sql1 = "";
                                                if (attendance_type == "9")
                                                {
                                                    sql1 = string.Format(@"select count(Present) from tblstudentattendencedetails where day_status=1 and attendencemonth='March' and acadmic_year={0} and studentcode={1} and Present='P'", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));

                                                }
                                                else
                                                {
                                                    sql1 = string.Format(@"select march from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                                }
                                                days = operation.ExecuteScalar4Command(sql1);

                                                totaldays = totaldays + (Convert.ToInt32(days == "" ? "0" : days));

                                                if (days == "0")
                                                {
                                                    days = "";
                                                }
                                                if (attendance == "0")
                                                {
                                                    attendance = "";
                                                }
                                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days == "" ? "" : days) + "</td>");
                                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                            }
                                            else if (w == 10)
                                            {
                                                sb.Append("<td style='width:5%;' class='signborder'>APR</td>");
                                                string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails"));
                                                if (attendance_type == "9")
                                                {
                                                    totalpresent = string.Format(@"select count(distinct attendencedate) from tblstudentattendencedetails where attendencemonth='july' and day_status=1
and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}'", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]));
                                                }
                                                else if (attendance_type == "10")
                                                {
                                                    totalpresent = string.Format(@"select present from tblstudentattendencedetails where  attendencemonth=4 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                                }
                                                else
                                                {
                                                    totalpresent = string.Format(@"select present from tblstudentattendencedetailsmonthly where  attendencemonth=4 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                                }
                                                attendance = operation.ExecuteScalar4Command(totalpresent);
                                                if (attendance == "")
                                                {
                                                    attendance = "0";
                                                }

                                                string sql1 = "";
                                                if (attendance_type == "9")
                                                {
                                                    sql1 = string.Format(@"select count(Present) from tblstudentattendencedetails where day_status=1 and attendencemonth='April' and acadmic_year={0} and studentcode={1} and Present='P'", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));
                                                }
                                                else
                                                {
                                                    sql1 = string.Format(@"select april from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                                }
                                                days = operation.ExecuteScalar4Command(sql1);

                                                totaldays = totaldays + (Convert.ToInt32(days == "" ? "0" : days));

                                                if (days == "0")
                                                {
                                                    days = "";
                                                }
                                                if (attendance == "0")
                                                {
                                                    attendance = "";
                                                }
                                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days == "" ? "" : days) + "</td>");
                                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                            }

                                            else if (w == 11)
                                            {
                                                sb.Append("<td style='width:5%;' class='signborder'>MAY</td>");
                                                string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails"));
                                                if (attendance_type == "9")
                                                {
                                                    totalpresent = string.Format(@"select count(distinct attendencedate) from tblstudentattendencedetails where attendencemonth='may' and day_status=1
and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}'", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]));
                                                }
                                                else if (attendance_type == "10")
                                                {
                                                    totalpresent = string.Format(@"select present from tblstudentattendencedetails where  attendencemonth=5 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                                }
                                                else
                                                {
                                                    totalpresent = string.Format(@"select present from tblstudentattendencedetailsmonthly where  attendencemonth=5 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                                }
                                                attendance = operation.ExecuteScalar4Command(totalpresent);
                                                if (attendance == "")
                                                {
                                                    attendance = "0";
                                                }

                                                string sql1 = "";
                                                if (attendance_type == "9")
                                                {
                                                    sql1 = string.Format(@"select count(Present) from tblstudentattendencedetails where day_status=1 and attendencemonth='May' and acadmic_year={0} and studentcode={1} and Present='P'", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));
                                                }
                                                else
                                                {
                                                    sql1 = string.Format(@"select may from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                                }
                                                days = operation.ExecuteScalar4Command(sql1);

                                                totaldays = totaldays + (Convert.ToInt32(days == "" ? "0" : days));

                                                if (days == "0")
                                                {
                                                    days = "";
                                                }
                                                if (attendance == "0")
                                                {
                                                    attendance = "";
                                                }
                                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days == "" ? "" : days) + "</td>");
                                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                            }

                                            else if (w == 12)
                                            {

                                                string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails"));
                                                if (attendance_type == "9")
                                                {
                                                    totalpresent = string.Format(@"select count(present) Attendance from tblstudentattendencedetails where day_status=1 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));
                                                }
                                                else if (attendance_type == "10")
                                                {
                                                    totalpresent = string.Format(@"select sum(convert(int,present))present from tblstudentattendencedetails where acadmic_year={0} and 
studentcode={1} and  attendencemonth in(11,12,1,2,3,4,5,6,7,8,9,10)", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                                }
                                                else
                                                {
                                                    totalpresent = string.Format(@"select sum(convert(int,present))present from tblstudentattendencedetailsmonthly where acadmic_year={0} and 
studentcode={1} and  attendencemonth in(11,12,1,2,3,4,5,6,7,8,9,10)", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                                }
                                                attendance = operation.ExecuteScalar4Command(totalpresent);
                                                sb.Append("<td class='signborder'><b>TOTAL</b></td>");


                                                if (Convert.ToString(totaldays) == "0")
                                                {
                                                    sb.Append("<td style='width:5%;' class='signborder'></td>");
                                                    sb.Append("<td class='signborder'></td>");
                                                }
                                                else
                                                {
                                                    sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(totaldays) + "</td>");
                                                    sb.Append("<td class='signborder'>" + Convert.ToString(attendance) + "</td>");
                                                }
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
                            sb.Append("<td class='signborder'>&nbsp;</td>");
                        string totalpresent = "";
                        string attendance = "";
                        if (semester == "1" || semester == "3")
                        {
                            if (w == 0)
                            {
                                sb.Append("<td style='width:5%; ' class='signborder'>JUN</td>");
                                string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails"));
                                if (attendance_type != "9")
                                {
                                    totalpresent = string.Format(@"select count(distinct attendencedate) from tblstudentattendencedetails where attendencemonth='June' and day_status=1
and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}'", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]));
                                }
                                else
                                {
                                    totalpresent = string.Format(@"select present from tblstudentattendencedetails where  attendencemonth=6 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                }
                                attendance = operation.ExecuteScalar4Command(totalpresent);
                                if (attendance == "")
                                {
                                    attendance = "0";
                                }

                                string sql1 = "";
                                if (attendance_type != "9")
                                {
                                    sql1 = string.Format(@"select count(Present) from tblstudentattendencedetails where day_status=1 and attendencemonth='June' and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));
                                }
                                else
                                {
                                    sql1 = string.Format(@"select june from tblWorkingDayMaster where batch_code={0} and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                }
                                days = operation.ExecuteScalar4Command(sql1);

                                totaldays = totaldays + (Convert.ToInt32(days == "" ? "0" : days));
                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days == "" ? "0" : days) + "</td>");
                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                            }
                            else if (w == 1)
                            {
                                sb.Append("<td class='signborder'>JUL</td>");
                                string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails"));
                                if (attendance_type != "9")
                                {
                                    totalpresent = string.Format(@"select count(distinct attendencedate) from tblstudentattendencedetails where attendencemonth='July' and day_status=1
and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}'", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]));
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
                                if (attendance_type != "9")
                                {
                                    sql1 = string.Format(@"select count(Present) from tblstudentattendencedetails where day_status=1 and attendencemonth='July' and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));

                                }
                                else
                                {
                                    sql1 = string.Format(@"select July from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                }
                                days = operation.ExecuteScalar4Command(sql1);

                                totaldays = totaldays + (Convert.ToInt32(days == "" ? "0" : days));
                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days == "" ? "0" : days) + "</td>");
                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                            }
                            else if (w == 2)
                            {
                                string sql1 = "";
                                sb.Append("<td class='signborder'>AUG</td>");
                                string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails"));
                                if (attendance_type != "9")
                                {
                                    totalpresent = string.Format(@"select count(distinct attendencedate) from tblstudentattendencedetails where attendencemonth='August' and day_status=1
and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}'", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]));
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

                                if (attendance_type != "9")
                                {
                                    sql1 = string.Format(@"select Present from tblstudentattendencedetails where day_status=1 and attendencemonth='August' and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));

                                }
                                else
                                {
                                    sql1 = string.Format(@"select aug from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                }
                                days = operation.ExecuteScalar4Command(sql1);

                                totaldays = totaldays + (Convert.ToInt32(days == "" ? "0" : days));
                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days == "" ? "0" : days) + "</td>");
                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                            }
                            else if (w == 3)
                            {
                                string sql1 = "";
                                sb.Append("<td class='signborder'>SEP</td>");
                                string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails"));
                                if (attendance_type != "9")
                                {
                                    totalpresent = string.Format(@"select count(distinct attendencedate) from tblstudentattendencedetails where attendencemonth='September' and day_status=1
and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}'", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]));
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

                                if (attendance_type != "9")
                                {
                                    sql1 = string.Format(@"select Present from tblstudentattendencedetails where day_status=1 and attendencemonth='September' and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));

                                }
                                else
                                {
                                    sql1 = string.Format(@"select sep from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                }
                                days = operation.ExecuteScalar4Command(sql1);

                                totaldays = totaldays + (Convert.ToInt32(days == "" ? "0" : days));
                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days == "" ? "0" : days) + "</td>");
                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                            }
                            else if (w == 4)
                            {
                                string sql1 = "";
                                sb.Append("<td class='signborder'>OCT</td>");
                                string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails"));
                                if (attendance_type != "9")
                                {
                                    totalpresent = string.Format(@"select count(distinct attendencedate) from tblstudentattendencedetails where attendencemonth='October' and day_status=1
and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}'", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]));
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

                                if (attendance_type != "9")
                                {
                                    sql1 = string.Format(@"select Present from tblstudentattendencedetails where day_status=1 and attendencemonth='October' and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));
                                }
                                else
                                {
                                    sql1 = string.Format(@"select oct from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                }
                                days = operation.ExecuteScalar4Command(sql1);

                                totaldays = totaldays + (Convert.ToInt32(days == "" ? "0" : days));
                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days == "" ? "0" : days) + "</td>");
                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                            }
                            else if (w == 6)
                            {
                                string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails"));
                                if (attendance_type != "9")
                                {
                                    totalpresent = string.Format(@"select count(present) Attendance from tblstudentattendencedetails where day_status=1 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));

                                }
                                else
                                {
                                    totalpresent = string.Format(@"select sum(convert(int,present))present from tblstudentattendencedetails where acadmic_year={0} and 
studentcode={1} and attendencemonth between 6 and 10 ", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);

                                }
                                attendance = operation.ExecuteScalar4Command(totalpresent);
                                if (attendance == "")
                                {
                                    attendance = "0";
                                }
                                sb.Append("<td class='signborder'><b>TOTAL</b></td>");

                                sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(totaldays) + "</td>");
                                sb.Append("<td class='signborder'>" + Convert.ToString(attendance) + "</td>");
                            }
                            else if (w == 7)
                            {
                                sb.Append("<td colspan='3' class='lefttopborder' style='text-align:right; width:20%'>Height in feet and inches:  </td>");
                                // sb.Append("<td colspan='3' class='lefttopborder' style='text-align:right; width:20%'>Height in feet and inches:  " + Convert.ToString(dtnew.Rows[0]["height"]).ToUpper() + "</td>");
                            }
                            else if (w == 8)
                            {
                                sb.Append("<td colspan='3' class='lefttopborder' style='text-align:right;'>Weight in kg : </td>");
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
                    }
                }
                if (stand == 1)
                {
                    sb.Append("<tr>");
                    sb.Append("<td colspan='7' class='topborder'>&nbsp;</td>");
                    sb.Append("<td class='lefttopborder'>&nbsp;</td>");
                    sb.Append("<td colspan='3' class='lefttopborder' style='text-align:right; width:20%'>Height in feet and inches: </td>");
                    // sb.Append("<td colspan='3' class='lefttopborder' style='text-align:right; width:20%'>Height in feet and inches:  " + Convert.ToString(dtnew.Rows[0]["height"]).ToUpper() + "</td>");
                    sb.Append("</tr>");
                    sb.Append("<tr>");
                    sb.Append("<td colspan='7' class='topborder'>&nbsp;</td>");
                    sb.Append("<td class='lefttopborder'>&nbsp;</td>");
                    sb.Append("<td colspan='3' class='lefttopborder' style='text-align:right;'>Weight in kg :</td>");
                    //sb.Append("<td colspan='3' class='lefttopborder' style='text-align:right;'>Weight in kg : " + Convert.ToString(dtnew.Rows[0]["weight"]).ToUpper() + "</td>");
                    sb.Append("</tr>");
                }
                sb.Append("</table>");
                sb.Append("</div>");
                sb.Append("<div style='margin-top:0px; ' class='leftbottomrightborder'>");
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


                sb.Append("<td style='text-align:left;height:20px;width:450px;' class='rightborder'>&nbsp;PASSED & PROMOTED TO STANDARD&emsp;:&emsp;" + std + "/" + Convert.ToString(dtnew.Rows[0]["Division"]).ToUpper() + "</td>");
           
                if (reopen != "" && reopen != "-")
                {
                  
                        sb.Append("<td style='text-align:left ;width:400px;'class='rightborder'>&nbsp;School Reopen On:" + reopen + "</td>");
                  
                }
                else
                {
                  
                        sb.Append("<td style='text-align:left ;width:400px;'class='rightborder'>&nbsp;School Reopen On:" + reopen + "</td>");
                

                }

                if (curdate != "" && curdate != "-")
                {

                    sb.Append("<td style='text-align:left;width:300px;'>&nbsp;Result Declared On :" + curdate + "</td>");
                
                }
                else
                {
                    if (curdate == "-")
                    {
                        curdate = "";
                    }

                    sb.Append("<td style='text-align:left;width:300px;'>&nbsp;Result Declared On :" + curdate + "</td>");
                    
                }
                sb.Append("</tr>");
                sb.Append("</table>");
                sb.Append("<table cellSpacing='0' cellPadding='2' style='font-size:11.0pt; font-family:Calibri; width:100%; background:white;'>");



                // sb.Append("<tr>");

                sb.Append("<tr><td colspan='7' style='width:25%;' align='center' class='bottomtopborder'>INTERPRETATION OF GRADES</td>");

                sb.Append("<td rowspan='4' style='vertical-align:bottom; width:15%;' align='center' class='lefttopborder'><b>Parent's Signature </b></td>");
                sb.Append("<td rowspan='4' style='vertical-align:bottom; width:15%;' align='center' class='lefttopborder'><b>Class Teacher's Signature </b></td>");
                sb.Append("<td rowspan='4' style='vertical-align:bottom; width:15%;' align='center' class='lefttopborder'><b>Principal's Signature </b></td>");
                
                sb.Append("</tr>");
                sb.Append("<tr>");
                sb.Append("<td style='width:2%;' align='CENTER'>A+</td>");
                sb.Append("<td style='width:8%;' class='leftborder' align='left'>90% & Above</td>");
                sb.Append("<td style='width:2%;' class='leftborder'>B</td>");
                sb.Append("<td style='width:8%;' class='leftborder'>60% - 69%</td>");
                sb.Append("<td style='width:2%;' class='leftborder'>D</td>");
                sb.Append("<td style='width:8%;' class='leftborder'>Below 35%</td>");


                sb.Append("</tr>");
                sb.Append("<tr>");
                sb.Append("<td style='width:2%;' class='topborder'>A</td>");
                sb.Append("<td style='width:8%;' class='signborder'>80% - 89%</td>");
                sb.Append("<td style='width:2%;' class='signborder'>C+</td>");
                sb.Append("<td style='width:8%;' class='signborder'>50% - 59%</td>");
                sb.Append("<td style='width:2%;' class='signborder'></td>");
                sb.Append("<td style='width:8%;' class='signborder'></td>");

                sb.Append("</tr>");
                sb.Append("<tr>");
                sb.Append("<td style='width:2%;' class='topborder'>B+</td>");
                sb.Append("<td style='width:8%;' class='signborder'>70% - 79%</td>");
                sb.Append("<td style='width:2%;' class='signborder'>C</td>");
                sb.Append("<td style='width:8%;' class='signborder'>35% - 49%</td>");
                sb.Append("<td style='width:2%;' class='signborder'></td>");
                sb.Append("<td style='width:8%;' class='signborder'></td>");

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
        catch (Exception m)
        {

        }
        return FileName + ".html";
    }
}