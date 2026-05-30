using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.Services;
using System.Data;
using System;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.Web;
using System.Net.Mail;
using System.Configuration;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.IO;
using System.Globalization;
using System.Text;
using System.Reflection;
//using Microsoft.Office.Interop.Word;

using PdfToImage;

public partial class Document_TeacherMarksSheet : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

    }

    [WebMethod]
    public static List<BusinessEntities> GetSubjectType(string Semester, string BatchCode, string strclass)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            string selectstatment = "";
            if (BatchCode == "JR.COLLEGE")
            {
                selectstatment = string.Format(@"select distinct subjectCode,Title from tblJRcoursemaster 
where Section='{3}' and BatchCode='{0}' and acadmic_year={2}", strclass.Trim(), Semester, Convert.ToInt32(HttpContext.Current.Session["Year"]), BatchCode.Trim());
            }
            else
            {
                selectstatment = string.Format(@"select distinct subjectCode,Title from tblcoursemasterLD 
where class_name='{0}' and semester={1}  and BatchCode='{3}' and acadmic_year={2}", strclass.Trim(), Semester, Convert.ToInt32(HttpContext.Current.Session["Year"]), BatchCode.Trim());
            }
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

    [WebMethod]
    public static List<BusinessEntities> GetMaxMarks(string BatchCode, string SubjectCode, Int32 Semester, string ExamID, string strclass)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            opration.AcadmicYear();
        DataTable dtmarks = new DataTable();
        DataTable dtmarks1 = new DataTable();
        DataTable dtmarks2 = new DataTable();
        if (Semester == 1)
        {
            if (BatchCode == "JR.COLLEGE")
            {
                dtmarks = opration.GetTable4Command(string.Format(@"select exam,maxmarks from tblJRcoursemaster where  upper(Section)='{1}' and 
acadmic_year={3} and subjectcode='{2}' and exam<=18 and BatchCode='{5}' ", Semester, BatchCode.ToUpper(), SubjectCode, Convert.ToInt32(HttpContext.Current.Session["Year"]),
                                                                       ExamID, strclass));
            }
            else
            {
                dtmarks = opration.GetTable4Command(string.Format(@"select exam,maxmarks from tblcoursemasterLD where semester=3 and upper(BatchCode)='{1}' and 
acadmic_year={3} and subjectcode='{2}' and exam<=15 and class_name='{5}' ", Semester, BatchCode.ToUpper(), SubjectCode, Convert.ToInt32(HttpContext.Current.Session["Year"]),
                                                                        ExamID, strclass));
            }
        }
        else if (Semester == 2)
        {
            if (BatchCode == "JR.COLLEGE")
            {
                dtmarks = opration.GetTable4Command(string.Format(@"select exam,maxmarks from tblcoursemasterLD where upper(Section)='{1}' and 
acadmic_year={3} and subjectcode='{2}' and exam<=18 and BatchCode='{5}' ", Semester, BatchCode.ToUpper(), SubjectCode, Convert.ToInt32(HttpContext.Current.Session["Year"]),
                                                                       ExamID, strclass));
            }
            else
            {
                dtmarks = opration.GetTable4Command(string.Format(@"select exam,maxmarks from tblcoursemasterLD where semester=4 and upper(BatchCode)='{1}' and 
acadmic_year={3} and subjectcode='{2}' and exam<=15 and class_name='{5}' ", Semester, BatchCode.ToUpper(), SubjectCode, Convert.ToInt32(HttpContext.Current.Session["Year"]),
                                                                        ExamID, strclass));
            }
        }

        if (Semester == 1)
        {
            if (BatchCode == "JR.COLLEGE")
            {
                dtmarks1 = opration.GetTable4Command(string.Format(@"select exam,maxmarks from tblcoursemasterLD where upper(Section)='{1}' and 
            acadmic_year={3} and subjectcode='{2}' and exam<=18 and BatchCode='{5}'", Semester, BatchCode.ToUpper(), SubjectCode, Convert.ToInt32(HttpContext.Current.Session["Year"]),
                                                                           ExamID, strclass));

            }
            else
            {
                dtmarks1 = opration.GetTable4Command(string.Format(@"select exam,maxmarks from tblcoursemasterLD where semester=1 and upper(BatchCode)='{1}' and 
            acadmic_year={3} and subjectcode='{2}' and exam>15 and class_name='{5}'", Semester, BatchCode.ToUpper(), SubjectCode, Convert.ToInt32(HttpContext.Current.Session["Year"]),
                                                                           ExamID, strclass));
            }

        }
        else if (Semester == 2)
        {
            if (BatchCode == "JR.COLLEGE")
            {
                dtmarks1 = opration.GetTable4Command(string.Format(@"select exam,maxmarks from tblcoursemasterLD where  upper(Section)='{1}' and 
            acadmic_year={3} and subjectcode='{2}' and exam<=18 and BatchCode='{5}'", Semester, BatchCode.ToUpper(), SubjectCode, Convert.ToInt32(HttpContext.Current.Session["Year"]),
                                                                      ExamID, strclass));
            }
            else
            {
                dtmarks1 = opration.GetTable4Command(string.Format(@"select exam,maxmarks from tblcoursemasterLD where semester=2 and upper(BatchCode)='{1}' and 
            acadmic_year={3} and subjectcode='{2}' and exam>15 and class_name='{5}'", Semester, BatchCode.ToUpper(), SubjectCode, Convert.ToInt32(HttpContext.Current.Session["Year"]),
                                                                          ExamID, strclass));
            }
        }
        else
        {
            if (BatchCode == "JR.COLLEGE")
            {
                dtmarks = opration.GetTable4Command(string.Format(@"select exam,maxmarks from tblJRcoursemaster where upper(Section)='{1}' and 
            acadmic_year={3} and subjectcode='{2}' and exam<=18 and BatchCode='{5}'", Semester, BatchCode.ToUpper(), SubjectCode, Convert.ToInt32(HttpContext.Current.Session["Year"]),
                                                                           ExamID, strclass));
            }
            else
            {
                dtmarks = opration.GetTable4Command(string.Format(@"select exam,maxmarks from tblcoursemasterLD where semester={0} and upper(BatchCode)='{1}' and 
            acadmic_year={3} and subjectcode='{2}' and exam in ({4}) and class_name='{5}'", Semester, BatchCode.ToUpper(), SubjectCode, Convert.ToInt32(HttpContext.Current.Session["Year"]),
                                                                           ExamID, strclass));
            }
        }
        dtmarks.Merge(dtmarks1);

        if (dtmarks.Rows.Count > 0)
        {


            HttpContext.Current.Session["dtsubjetmin"] = dtmarks;
            for (int i = 0; i < dtmarks.Rows.Count; i++)
            {
                 
                BusinessEntities bussinesss = new BusinessEntities();

                bussinesss.Exam = Convert.ToString(dtmarks.Rows[i]["exam"]);
                bussinesss.MaxMarks = Convert.ToString(dtmarks.Rows[i]["maxmarks"]).ToUpper(); ;
                ilist.Add(bussinesss);

            }
        }
        return ilist;
    }

    [WebMethod] 
    public static string GetStudentDetails(string BatchCode, string SubjectCode, Int32 Semester, Int32 Isupdate, string ExamID, string ClassID, string Division)
    {

        Document_TeacherMarksSheet obj = new Document_TeacherMarksSheet();
        string strresult = obj.GetStudentDetails1(BatchCode, SubjectCode, Semester, Isupdate, "0", ClassID, Division);

        return strresult;
    }





    public string GetStudentDetails1(string BatchCode, string SubjectCode, Int32 Semester, Int32 Isupdate, string ExamID, string ClassID, string Division)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();

        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            opration.AcadmicYear();
        string strresult = "";
        string sem1 = "2,4";
        if (Semester == 1)
            sem1 = "1,3";
        try
        {
            DataTable dtmain = opration.GetTable4Command(string.Format(@"select Applicant_type [Student Code],Roll_Number[Roll No],Surname+' '+Name+' '+Father_Name NAME  from tbladmissionfeemaster 
where Acadmic_Year={0} and Class_Name='{1}' and isnull(isselected,0)!=1 and Applicant_type!='NEW' and Division='{2}' order by Roll_Number,Applicant_type", HttpContext.Current.Session["Year"], ClassID, Division));

            DataTable dtextname = opration.GetTable4Command(string.Format(@"select b.test_name+' ( '+convert(varchar,a.MaxMarks)+' )' text,a.Semester,a.MaxMarks from 
(select * from tblcoursemasterLD where acadmic_year ={0} and Semester in({1}) and MaxMarks!='NAA' and subjectCode={3} and class_name='{2}') a
join
(select * from tbl_test_type where acadmic_year ={0} and Semester in({1}) and  class_id='{2}') b
ON a.Exam=b.id  order by  b.id", HttpContext.Current.Session["Year"], sem1, ClassID, SubjectCode));

            if (dtmain.Rows.Count > 0 && dtextname.Rows.Count > 0)
            {
                int total = 0, formative_count = 0, summetive_count = 0;
                foreach (DataRow row in dtextname.Rows)
                {
                    dtmain.Columns.Add(row["text"].ToString(), typeof(string));
                    total += Convert.ToInt32(row["MaxMarks"]);
                    int sem = Convert.ToInt32(row["Semester"]);
                    if (sem == 1 || sem == 2 || sem == 6) { summetive_count += 1; }
                    if (sem == 3 || sem == 4 || sem == 5) { formative_count += 1; }
                }
                dtmain.Columns.Add(" ( " + total.ToString() + " ) ", typeof(string));

                int srno = 0;
                strresult += "<TR style='background: #6dd3cd;'>";
                for (int i = 0; i < dtmain.Columns.Count; i++)
                {

                    dtmain.Columns[i].ColumnName.ToString();
                    if (i == 3)
                    {
                        if(formative_count>0)
                        strresult += "<TD class='righttopborder' align='center' colspan='" + formative_count + "' style='text-align: center; BACKGROUND-COLOR: #7EDFA8;' > FORMATIVE </TD>";
                        if (summetive_count > 0)
                            strresult += "<TD class='righttopborder'  align='center' colspan='" + summetive_count + "' style='text-align: center; BACKGROUND-COLOR: #7EA8DF;' > SUMMETIVE  </TD>";
                        strresult += "<TD class='righttopborder'  align='center'  style='text-align: center; BACKGROUND-COLOR: GREY;' > TOTAL  </TD>";
                        strresult += "</TR><TR><TD class='righttopborder'  >" + dtmain.Columns[i].ColumnName.ToString() + " </TD>";
                    }
                    else
                    {
                        if (i == 0)
                        {
                            strresult += "<TD rowspan='2' class='righttopborder' >SR NO </TD>";
                            strresult += "<TD rowspan='2' class='righttopborder' >" + dtmain.Columns[i].ColumnName.ToString() + " </TD>";
                        }
                        else if (i < 3)
                        {
                            strresult += "<TD rowspan='2'class='righttopborder' >" + dtmain.Columns[i].ColumnName.ToString() + " </TD>";
                        }
                        else if (i == (formative_count + summetive_count + 3))
                        {
                            strresult += "<TD class='righttopborder'  align='center'  style='text-align: center; BACKGROUND-COLOR: GREY;border-top: solid gray;'>" + dtmain.Columns[i].ColumnName.ToString() + " </TD>";
                        }
                        else
                        {
                            strresult += "<TD class='righttopborder' >" + dtmain.Columns[i].ColumnName.ToString() + " </TD>";
                        }

                    }

                }

                strresult += "</TR>";

                foreach (DataRow rr in dtmain.Rows)
                {
                    srno++;
                    strresult += "<TR><TD class='righttopborder' >" + srno + " </TD>";
                    for (int i = 0; i <= dtmain.Columns.Count - 1; i++)
                    {
                        strresult += "<TD class='righttopborder' >" + rr[i].ToString() + " </TD>";
                    }
                    strresult += "</TR>";
                }

            }



        }
        catch (Exception ex)
        {

        }
        return strresult;
    }
   
    
    
    [WebMethod]
    public static string CreatesheetinHtml(string SubjectCode, Int32 Semester, Int32 Isupdate, string ClassID, string Division, string Title, string BatchCode)
    {
        string strmsg = "Error";
        try
        {
            OperationClass operation = new OperationClass();
            DataTable dta = (DataTable)HttpContext.Current.Session["dt"];
            Document_TeacherMarksSheet dsss = new Document_TeacherMarksSheet();
            dsss.CreateHTMLFileTeacherMarksSheet(dta, "TeacherMarksSheet", SubjectCode, Semester, Isupdate, ClassID, Division, Title, BatchCode);
        }
        catch (Exception es)
        {

        }
        return strmsg;
    }

    public string MakeImageSrcData(string filename)
    {
        FileStream fs = new FileStream(filename, FileMode.Open, FileAccess.Read);
        byte[] filebytes = new byte[fs.Length];
        fs.Read(filebytes, 0, Convert.ToInt32(fs.Length));
        return "data:image/png;base64," +
          Convert.ToBase64String(filebytes, Base64FormattingOptions.None);
    }
    public string CreateHTMLFileTeacherMarksSheet(DataTable dt, string FileName, string SubjectCode, Int32 Semester, Int32 Isupdate, string ClassID, string Division, string Title, string BatchCode)
    {
        Int32 i = 0; string Marks = "";
        OperationClass operation = new OperationClass();
        try
        {
            string dataLogo = "";
            string path = HttpContext.Current.Server.MapPath("../Images/Picture3.png");
            DataTable dtExam = operation.GetTable4Command(string.Format(@"select exam,ISNULL(MaxMarks,0) MaxMarks  from tblcoursemasterLD a
where a.class_name='{0}' and a.acadmic_year={1} and a.subjectCode={2} and a.Semester={3} and 
upper(isnull(MaxMarks,''))!='NAA'", ClassID, Convert.ToInt32(HttpContext.Current.Session["year"]), SubjectCode, Semester));

            string Semestr = (Semester == 1 ? "FIRST SEMESTER" : Semester == 2 ? "SECOND SEMESTER" : Semester == 3 ? "FIRST UNIT" : Semester.ToString() == "4" ? "SECOND UNIT" : Semester.ToString());

            if (!Directory.Exists(HttpContext.Current.Server.MapPath("../reportfiles/")))
                Directory.CreateDirectory(HttpContext.Current.Server.MapPath("../reportfiles/"));
            FileInfo ff = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/" + FileName + ".html"));
            if (ff.Exists)
                ff.Delete();

            string schoolName = string.Format(@"select companyname from tblcompanymaster where isselected=1");
            string name = operation.ExecuteScalar4Command(schoolName);

             string yeara = string.Format(@"select acadmicyear from tblcompanymaster where isselected=1");
            string YEAR = operation.ExecuteScalar4Command(yeara);
            string todddate = DateTime.Now.ToString("dd/MM/yyyy");

            string schoolAddress = string.Format(@"select address from tblcompanymaster where isselected=1");
            string address = operation.ExecuteScalar4Command(schoolAddress);
            StringBuilder sb = new StringBuilder();
            DataTable dtGetWorkingDay = new DataTable();

            sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            sb.Append("<head>");
            sb.Append("<style type='text/css'>  .outertabletoptd  { text-align: center; border: solid 1px; border-color:#000000; border-left:0; } ");
            sb.Append(" .signborder { border:solid 1px; text-align: center; border-bottom:0; border-right:0;}");
            sb.Append(".data-table{ margin: 0px auto;width: 90 %;margin - bottom: 10px;border: 1px solid #bfcfd8;}");
            sb.Append(".td {  border-top:solid 1px; border-right:solid 1px; text-align: center;}");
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
            sb.Append("<td rowspan='3' style='text-align:left; width:15%; display: table-header-group;' >");
            sb.Append("<img style='width:110px;height:85px;' src=\"" + MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/Picture3.png")) + "\"/></td>");
            sb.Append(@"<td style='font-family:Lucida Fax; font-size:14pt; text-align:center;'>
<span style='font-size:15.5pt;font-weight:bold;'>" + name + "<span style='list-style-type:none;display: list-item;font-family:Times New Roman;font-size:11pt;font-weight:bold;'>" + address + "</span></span></td>");
            sb.Append("<td rowspan='3' style='text-align:left; width:15%;' ></td>");
            sb.Append("</tr>");
           // sb.Append("<br/>");
            sb.Append("</table>");
            sb.Append("<center><font size='4px';family='calibri'><u>TEACHER MARKS SHEET</u></font></center>");
            sb.Append("<center><font size='3.5px';family='arial'>DATE : " + todddate + "&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;SEMESTER:" + Semestr + "</font></center>");
            sb.Append("<center><font size='3.5px';family='arial'>STANDARD : " + ClassID + "&emsp;&emsp;&emsp;DIVISION:" + Division + "&emsp;&emsp;&emsp;YEAR:" + YEAR + "&emsp;&emsp;&emsp;SUBJECT : " + Title + "</font></center>");

            sb.Append("<div style='border-top:saddlebrown;border-left:solid 0px;border-bottom:solid 0px;'> ");


            sb.Append("<table  cellSpacing='0' cellPadding='2' style='font-size:11.0pt; font-family:Calibri; width:100%;'>");


            Document_TeacherMarksSheet obj = new Document_TeacherMarksSheet();
            string av = obj.GetStudentDetails1(BatchCode, SubjectCode, Semester, Isupdate, "0", ClassID, Division);

            sb.Append(av);
            sb.Append("</table>");
                sb.Append("</div>");
                sb.Append("</div>");
            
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
    public static string GetMarkDetails(string SubjectCode, Int32 studentcode, Int32 RollNumber, Int32 Exam, Int32 Semester, string BatchCode, string strclass, string Division)
    {
        OperationClass opration = new OperationClass();
        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            opration.AcadmicYear();

        string Marks = "0";
        try
        {
            if (Semester == 1 && Exam<=15)
                Marks = opration.ExecuteScalar4Command(string.Format(@"select marks from tblstudentMarksDetailsLD where subjectcode='{0}' and studentcode={1} 
and exam={3} and semester=3 and class_id='{5}' and division='{6}'", SubjectCode, studentcode, RollNumber, Exam, Semester, strclass, Division));
            else if (Semester == 1 && Exam>15)
            {
                Marks = opration.ExecuteScalar4Command(string.Format(@"select marks from tblstudentMarksDetailsLD where subjectcode='{0}' and studentcode={1} 
and exam={3} and semester in(1,3) and class_id='{5}' and division='{6}'", SubjectCode, studentcode, RollNumber, Exam, Semester, strclass, Division));
            }
            else if (Semester == 2 && Exam <= 15)
            {
                Marks = opration.ExecuteScalar4Command(string.Format(@"select marks from tblstudentMarksDetailsLD where subjectcode='{0}' and studentcode={1} 
and exam={3} and semester=4 and class_id='{5}' and division='{6}'", SubjectCode, studentcode, RollNumber, Exam, Semester, strclass, Division));
            }
            else if (Semester == 2 && Exam > 15)
            {
                Marks = opration.ExecuteScalar4Command(string.Format(@"select marks from tblstudentMarksDetailsLD where subjectcode='{0}' and studentcode={1} 
and exam={3} and semester in(4,2) and class_id='{5}' and division='{6}'", SubjectCode, studentcode, RollNumber, Exam, Semester, strclass, Division));
            }
            else
            {
                Marks = opration.ExecuteScalar4Command(string.Format(@"select marks from tblstudentMarksDetailsLD where subjectcode='{0}' and studentcode={1} 
and exam={3} and semester={4} and class_id='{5}' and division='{6}'", SubjectCode, studentcode, RollNumber, Exam, Semester, strclass, Division));
            }
            if (Marks == "")
                Marks = "0";
        }
        catch (Exception)
        {
            return "0";
        }
        return Marks;
    }
    

}