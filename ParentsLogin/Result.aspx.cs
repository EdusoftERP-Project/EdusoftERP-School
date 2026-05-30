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
        //if (Session["StudentCode"] == null)
        //{
        //    Response.Redirect("~/frmlogin.aspx", false);
        //    return;
        //}
        //if (Session["Acadmicyear"] == null)
        //{
        //    Response.Redirect("~/frmlogin.aspx", false);
        //    return;
        //}
        HttpCookie motiCookie = Request.Cookies["myCookie"];
        if (motiCookie == null)
        {
            Response.Redirect("~/frmlogin.aspx", false);
        }
        else
        {
            string motiName = motiCookie["Studentname"].ToString();
            string AC = motiCookie["AC"].ToString();

            string moticode = motiCookie["StudentCode"].ToString();
            string moticlass = motiCookie["class"].ToString();
            string motibatch = motiCookie["batch"].ToString();
            string Year = motiCookie["Year"].ToString();
            string Sname = motiCookie["Sname"].ToString();
            string trust = motiCookie["trust"].ToString();

            //Yes userId is found. Mission accomplished.
            HttpContext.Current.Session["Studentname"] = motiName;
            HttpContext.Current.Session["acadmicyear"] = AC;

            HttpContext.Current.Session["StudentCode"] = moticode;
            HttpContext.Current.Session["class"] = moticlass;
            HttpContext.Current.Session["batch"] = motibatch;
            HttpContext.Current.Session["Year"] = Year;
            HttpContext.Current.Session["Sname"] = Sname;
            HttpContext.Current.Session["trust"] = trust;
        }
    }
    #region gradecard
    [WebMethod]
    public static List<BusinessEntities> fngetsem_(string StudentCode, string Year)
    {
        OperationClass opration = new OperationClass();
        //DataRow rowb = new DataRow();

        DataTable StdBatch = opration.GetTable4Command(string.Format(@" select distinct Class_Name,Batch_Code from tbladmissionfeemaster where Acadmic_Year={0} and Applicant_type='{1}'", Convert.ToInt32(Year), StudentCode));
        string BatchCode = StdBatch.Rows[0][1].ToString(), strclass = StdBatch.Rows[0][0].ToString();

        List<BusinessEntities> ilist = new List<BusinessEntities>();
        string select = string.Format(@"select A.EXAM_ID,A.EXAM_NAME,A.ID from (select * from  TBL_EXAM_MASTER WHERE EXAM_ID IN (1,3,4,2,6,8,10)) A
JOIN
(select Semester from tblcoursemaster where Acadmic_year={0} and BatchCode='{1}' and Class_Name='{2}' ) B
on A.EXAM_ID=B.Semester GROUP BY A.EXAM_ID,A.EXAM_NAME,A.ID ORDER BY A.ID", Convert.ToInt32(HttpContext.Current.Session["Year"]), BatchCode, strclass);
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
            BusinessEntities bussiness1 = new BusinessEntities();

            bussiness1.ID = 11;

            bussiness1.Exam = "Anual Report";



            ilist.Add(bussiness1);
        }
        return ilist;
    }


    [WebMethod]
    public static string GetResultDetailsJunior(string studentCode, string AcadmicCode, string semester, string semesterName)
    {
        OperationClass operation = new OperationClass();
        string Formate = "1";
        int sem = 0; int unit = 0;
        if (semester == "1" || semester == "3")
        {
            sem = 1; unit = 3;
        }
        else if (semester == "2" || semester == "4")
        {
            sem = 2; unit = 4;
        }
        string std = operation.ExecuteScalar4Command(string.Format(@" select distinct Class_Name from tbladmissionfeemaster where Acadmic_Year={0} and Applicant_type='{1}'", Convert.ToInt32(AcadmicCode), studentCode));
        string Div = operation.ExecuteScalar4Command(string.Format(@" select distinct division from tbladmissionfeemaster where Acadmic_Year={0} and Applicant_type='{1}'", Convert.ToInt32(AcadmicCode), studentCode));
        string html = "";

        if (semester == "11")
        {
            for (int i = 1; i < 3; i++)
            {
                if (i == 1)
                {
                    sem = 1; unit = 3;
                }
                else if (i == 2)
                {
                    sem = 2; unit = 4;
                }
                html += CreateHTMLFile_I_X(std, studentCode, sem, unit, AcadmicCode);
                if (html != "")
                    html += "<BR><BR>";


            }

            if (std == "X" || std == "IX") { Formate = "2"; }
            if (html != "")
                html += string.Format(@"
    <div style='text-align:center; margin-top:15px;'></div>");
        }
        else
        {
            if (semester == "3" || semester == "4")
                html += CreateHTMLFile_I_Xunit(std, studentCode, sem, unit, AcadmicCode, semesterName);
            else
                html += CreateHTMLFile_I_X(std, studentCode, sem, unit, AcadmicCode);

            if (html != "")
                html += string.Format(@"
    <div style='text-align:center; margin-top:15px;'></div>");

        }



        return html;
    }



    public static string CreateHTMLFile_I_X(string std, string studentcode, int sem, int unit, string AcadmicCode)
    {
        StringBuilder strresult = new StringBuilder();
        StringBuilder str = new StringBuilder();

        OperationClass operation = new OperationClass();

        bool is_procedure = true;
        DataSet DS = new DataSet();
        Hashtable ht = new Hashtable();

        ht.Add("@std", std);
        ht.Add("@STUDENT_CODE", studentcode);
        ht.Add("@acadmic_year", Convert.ToInt32(AcadmicCode));
        ht.Add("@unit", unit);
        ht.Add("@sem", sem);

        DataTable dt_marks = operation.FetchDatatable("sp_Green_Shet", ht, is_procedure);

        if (dt_marks.Rows.Count > 0)
        {
            // ============================
            //  CSS STYLING ADDED HERE
            // ============================
            strresult.Append(
                "<style>" +
                "table{border-collapse:collapse;width:100%;font-family:Segoe UI,Calibri,Arial;font-size:11pt;color:#333;}" +
                "th,td{border:1px solid #cfd8dc;padding:6px;}" +
                ".leftborder{border-left:1px solid #90a4ae;}" +
                ".topborder{border-top:1px solid #90a4ae;}" +
                ".lefttopborder{border-left:1px solid #90a4ae;border-top:1px solid #90a4ae;}" +
                "tr:nth-child(even){background:#f8f9fa;}" +
                "tr:hover{background:#e3f2fd;}" +
                "th{background:#455a64;color:white;font-weight:bold;font-size:10pt;text-align:center;}" +
                ".sectionheader{background:#607d8b;color:white;font-weight:bold;text-align:center;font-size:11pt;padding:8px;}" +
                "</style>"
            );

            int ColumnNo = dt_marks.Columns.Count;

            // Convert empty to "0"
            for (int l = 0; l < dt_marks.Rows.Count; l++)
            {
                DataRow paid = dt_marks.Rows[l];
                for (int k = 0; k < dt_marks.Columns.Count; k++)
                {
                    if (String.IsNullOrEmpty(Convert.ToString(paid[k])))
                    {
                        paid[k] = "0";
                    }
                }
            }

            List<int> TotalIndex = new List<int>();
            List<string> Total_marks = new List<string>();

            // Build COLUMN HEADER CELLS
            for (int columnIndex = 4; columnIndex < ColumnNo; columnIndex++)
            {
                string ColumName = Convert.ToString(
                    HttpUtility.HtmlEncode(dt_marks.Columns[columnIndex].ColumnName.ToUpper())
                );

                if (ColumName == "TOTAL(A)" || ColumName == "TOTAL(B)" ||
                    ColumName == "TOTAL(A+B)" || ColumName == "GRADE")
                {
                    TotalIndex.Add(columnIndex);
                }

                str.Append("<th class='lefttopborder'>" + ColumName + "</th>");
            }


            strresult.Append("<table>");

            int colspanMainHeader =
                (TotalIndex[0] - 3) +
                (TotalIndex[2] + 1 - TotalIndex[0] +
                ((std.ToUpper() == "X" || std.ToUpper() == "IX") ? 0 : 1));


            strresult.Append("<tr><td colspan='" +
                colspanMainHeader +
                "' class='sectionheader'>" +
                (sem == 1 ? "FIRST SEMESTER" : "SECOND SEMESTER") +
                "</td></tr>");


            strresult.Append("<tr><td colspan='" +
                (TotalIndex[2] + ((std.ToUpper() == "X" || std.ToUpper() == "IX") ? 1 : 2)) +
                "' style='border:0;height:5px;'>&nbsp;</td></tr>");


            strresult.Append("<tr>");
            strresult.Append("<td rowspan='2' class='sectionheader'>" +
                (sem == 1 ? "FIRST SEMESTER" : "SECOND SEMESTER") +
                "</td>");

            strresult.Append("<td colspan='" +
                (TotalIndex[0] - 3) +
                "' class='sectionheader'>FORMATIVE EVALUATION (A)</td>");

            strresult.Append("<td colspan='" +
                (TotalIndex[2] - TotalIndex[0] +
                ((std.ToUpper() == "X" || std.ToUpper() == "IX") ? 0 : 1)) +
                "' class='sectionheader'>SUMMATIVE EVALUATION (B)</td>");

            strresult.Append("</tr>");

            strresult.Append("<tr>");
            strresult.Append(str.ToString());
            strresult.Append("</tr>");

            int PriviusGroup = 0;

            // ------------- DATA ROWS -----------------
            foreach (DataRow row in dt_marks.Rows)
            {
                strresult.Append("<tr>");

                if (Convert.ToInt32(row[1]) > 0)
                {
                    if (PriviusGroup != Convert.ToInt32(row[1]))
                    {
                        string[] paramName1 =
                        { "@sem", "@unit", "@Acadmicyear", "@StudentCode", "@group_id", "@Class_name" };

                        object[] paramVal1 =
                        { sem, unit, AcadmicCode, studentcode, row[1], std };

                        DataTable TotalMarks =
                            operation.GetTable("Sp_totalMarks", paramName1, paramVal1);

                        // SAME FUNCTIONALITY PRESERVED
                        if (Convert.ToInt32(row[2]) == 1)
                        {
                            if (TotalMarks.Rows.Count > 0)
                            {
                                Total_marks.Clear();
                                Total_marks.Add(Convert.ToString(TotalMarks.Rows[1][3]));
                                Total_marks.Add(Convert.ToString(TotalMarks.Rows[0][3]));

                                string grade = Getgradeandpoints(
                                    Convert.ToDecimal(Convert.ToInt32(TotalMarks.Rows[0][2]) +
                                                      Convert.ToInt32(TotalMarks.Rows[1][2])),
                                    Convert.ToDecimal(Convert.ToInt32(TotalMarks.Rows[0][1]) +
                                                      Convert.ToInt32(TotalMarks.Rows[1][1])),
                                    0);

                                Total_marks.Add(grade);
                                Total_marks.Add(grade);
                            }
                        }
                        else
                        {
                            if (TotalMarks.Rows.Count > 0)
                            {
                                Total_marks.Clear();
                                Total_marks.Add(Convert.ToString(TotalMarks.Rows[1][2]));
                                Total_marks.Add(Convert.ToString(TotalMarks.Rows[0][2]));
                                Total_marks.Add(Convert.ToString(
                                    Convert.ToInt32(TotalMarks.Rows[0][2]) +
                                    Convert.ToInt32(TotalMarks.Rows[1][2])
                                ));

                                string grade = Getgradeandpoints(
                                    Convert.ToDecimal(Convert.ToInt32(TotalMarks.Rows[0][2]) +
                                                      Convert.ToInt32(TotalMarks.Rows[1][2])),
                                    Convert.ToDecimal(Convert.ToInt32(TotalMarks.Rows[0][1]) +
                                                      Convert.ToInt32(TotalMarks.Rows[1][1])),
                                    0);

                                Total_marks.Add(grade);
                            }
                        }
                    }
                }

                int zz = 0;
                int Valueindex = 0;

                // Data cells
                for (int i = 3; i < dt_marks.Columns.Count; i++)
                {
                    for (int t = 0; t < TotalIndex.Count; t++)
                    {
                        if (i == TotalIndex[t])
                        {
                            zz = TotalIndex[t];
                            Valueindex = t;
                            break;
                        }
                    }

                    // SUBJECT NAME COLUMN
                    if (i == 3)
                    {
                        strresult.Append("<td class='lefttopborder' style='font-weight:bold;'>" +
                                         row[i].ToString().ToUpper() + "</td>");
                    }
                    else if (i == zz)
                    {
                        if (Convert.ToInt32(row[1]) == 0)
                        {
                            string val = row[i].ToString();
                            if (val.Contains("*"))
                                val = val.Replace("*", "") + "<span style='color:red;font-weight:bold;'>*</span>";

                            strresult.Append("<td class='lefttopborder' style='text-align:center;font-weight:bold;color:#37474f;'>" +
                                             val + "</td>");
                        }
                        else
                        {
                            if (PriviusGroup != Convert.ToInt32(row[1]))
                            {
                                string query =
                                    "select count(distinct subjectCode) from tblcoursemaster where acadmic_year=" +
                                    AcadmicCode + " and class_name='" + std +
                                    "' and group_id=" + Convert.ToInt32(row[1]);

                                string group_count = operation.ExecuteScalar4Command(query);

                                strresult.Append("<td rowspan='" + group_count +
                                                 "' class='lefttopborder' style='text-align:center;background:#eceff1;font-weight:bold;color:#1e88e5;'>" +
                                                 Total_marks[Valueindex] +
                                                 "</td>");
                            }
                        }
                    }
                    else
                    {
                        string val = row[i].ToString();
                        if (val.Contains("*"))
                            val = val.Replace("*", "") + "<span style='color:red;font-weight:bold;'>*</span>";

                        strresult.Append("<td style='text-align:center;'>" + val + "</td>");
                    }
                }

                strresult.Append("</tr>");
                PriviusGroup = Convert.ToInt32(row[1]);
            }

            strresult.Append("</table>");
        }

        return strresult.ToString();
    }

    public static string CreateHTMLFile_I_Xunit(string std, string studentcode, int sem, int unit, string AcadmicCode, string semesterName)
    {
        StringBuilder strresult = new StringBuilder();
        StringBuilder str = new StringBuilder();

        OperationClass operation = new OperationClass();

        bool is_procedure = true;
        DataSet DS = new DataSet();
        Hashtable ht = new Hashtable();

        ht.Add("@std", std);
        ht.Add("@STUDENT_CODE", studentcode);
        ht.Add("@acadmic_year", Convert.ToInt32(AcadmicCode));
        ht.Add("@unit", unit);
        ht.Add("@sem", sem);

        DataTable dt_marks = operation.FetchDatatable("sp_Green_Shet", ht, is_procedure);

        if (dt_marks.Rows.Count > 0)
        {

            strresult.Append(
                "<style>" +
                "table{border-collapse:collapse;width:100%;font-family:Segoe UI,Calibri,Arial;font-size:11pt;color:#333;}" +
                "th,td{border:1px solid #cfd8dc;padding:6px;}" +
                ".leftborder{border-left:1px solid #90a4ae;}" +
                ".topborder{border-top:1px solid #90a4ae;}" +
                ".lefttopborder{border-left:1px solid #90a4ae;border-top:1px solid #90a4ae;}" +
                "tr:nth-child(even){background:#f8f9fa;}" +
                "tr:hover{background:#e3f2fd;}" +
                "th{background:#455a64;color:white;font-weight:bold;font-size:10pt;text-align:center;}" +
                ".sectionheader{background:#607d8b;color:white;font-weight:bold;text-align:center;font-size:11pt;padding:8px;}" +
                "</style>"
            );

            int ColumnNo = dt_marks.Columns.Count;

            // Convert empty to "0"
            for (int l = 0; l < dt_marks.Rows.Count; l++)
            {
                DataRow paid = dt_marks.Rows[l];
                for (int k = 0; k < dt_marks.Columns.Count; k++)
                {
                    if (String.IsNullOrEmpty(Convert.ToString(paid[k])))
                    {
                        paid[k] = "0";
                    }
                }
            }

            List<int> TotalIndex = new List<int>();
            List<string> Total_marks = new List<string>();


            strresult.Append("<table>");
            str.Append("<tr>");

            str.Append("<th class='lefttopborder'>SUBJECT</th>");
            int unitcounty = 0, newcount = 0;
            for (int columnIndex = 4; columnIndex < ColumnNo; columnIndex++)
            {
                string ColumName = Convert.ToString(
                    HttpUtility.HtmlEncode(dt_marks.Columns[columnIndex].ColumnName.ToUpper())
                );

                if (ColumName == "TOTAL(A)" || ColumName == "TOTAL(B)" ||
                    ColumName == "TOTAL(A+B)" || ColumName == "GRADE")
                {
                    TotalIndex.Add(columnIndex);
                    if (newcount == 0)
                    {
                        unitcounty = columnIndex;
                        newcount++;
                    }


                }

                if (unitcounty == 0 || unitcounty == columnIndex)
                {
                    str.Append("<th class='lefttopborder'>" + ColumName + "</th>");
                }
            }
            str.Append("</tr>");
            strresult.Append("<tr><th colspan='" +
                (unitcounty - 2) +
                "'class='lefttopborder'>" + semesterName + "</th></tr><br><br>");
            strresult.Append(str.ToString());

            int PriviusGroup = 0;

            // ------------- DATA ROWS -----------------
            foreach (DataRow row in dt_marks.Rows)
            {
                strresult.Append("<tr>");

                if (Convert.ToInt32(row[1]) > 0)
                {
                    if (PriviusGroup != Convert.ToInt32(row[1]))
                    {
                        string[] paramName1 =
                        { "@sem", "@unit", "@Acadmicyear", "@StudentCode", "@group_id", "@Class_name" };

                        object[] paramVal1 =
                        { sem, unit, AcadmicCode, studentcode, row[1], std };

                        DataTable TotalMarks =
                            operation.GetTable("Sp_totalMarks", paramName1, paramVal1);


                        if (Convert.ToInt32(row[2]) == 1)
                        {
                            if (TotalMarks.Rows.Count > 0)
                            {
                                Total_marks.Clear();
                                Total_marks.Add(Convert.ToString(TotalMarks.Rows[1][3]));
                                Total_marks.Add(Convert.ToString(TotalMarks.Rows[0][3]));

                                string grade = Getgradeandpoints(
                                    Convert.ToDecimal(Convert.ToInt32(TotalMarks.Rows[0][2]) +
                                                      Convert.ToInt32(TotalMarks.Rows[1][2])),
                                    Convert.ToDecimal(Convert.ToInt32(TotalMarks.Rows[0][1]) +
                                                      Convert.ToInt32(TotalMarks.Rows[1][1])),
                                    0);

                                Total_marks.Add(grade);
                                Total_marks.Add(grade);
                            }
                        }
                        else
                        {
                            if (TotalMarks.Rows.Count > 0)
                            {
                                Total_marks.Clear();
                                Total_marks.Add(Convert.ToString(TotalMarks.Rows[1][2]));
                                Total_marks.Add(Convert.ToString(TotalMarks.Rows[0][2]));
                                Total_marks.Add(Convert.ToString(
                                    Convert.ToInt32(TotalMarks.Rows[0][2]) +
                                    Convert.ToInt32(TotalMarks.Rows[1][2])
                                ));

                                string grade = Getgradeandpoints(
                                    Convert.ToDecimal(Convert.ToInt32(TotalMarks.Rows[0][2]) +
                                                      Convert.ToInt32(TotalMarks.Rows[1][2])),
                                    Convert.ToDecimal(Convert.ToInt32(TotalMarks.Rows[0][1]) +
                                                      Convert.ToInt32(TotalMarks.Rows[1][1])),
                                    0);

                                Total_marks.Add(grade);
                            }
                        }
                    }
                }

                int zz = 0;
                int Valueindex = 0;


                for (int i = 3; (unitcounty + 1) > i; i++)
                {
                    for (int t = 0; t < TotalIndex.Count; t++)
                    {
                        if (i == TotalIndex[t])
                        {
                            zz = TotalIndex[t];
                            Valueindex = t;
                            break;
                        }
                    }


                    if (i == 3)
                    {
                        strresult.Append("<td class='lefttopborder' style='font-weight:bold;'>" +
                                         row[i].ToString().ToUpper() + "</td>");
                    }
                    else if (i == zz)
                    {
                        if (Convert.ToInt32(row[1]) == 0)
                        {
                            string val = row[i].ToString();
                            if (val.Contains("*"))
                                val = val.Replace("*", "") + "<span style='color:red;font-weight:bold;'>*</span>";

                            strresult.Append("<td class='lefttopborder' style='text-align:center;font-weight:bold;color:#37474f;'>" +
                                             val + "</td>");
                        }
                        else
                        {
                            if (PriviusGroup != Convert.ToInt32(row[1]))
                            {
                                string query =
                                    "select count(distinct subjectCode) from tblcoursemaster where acadmic_year=" +
                                    AcadmicCode + " and class_name='" + std +
                                    "' and group_id=" + Convert.ToInt32(row[1]);

                                string group_count = operation.ExecuteScalar4Command(query);

                                strresult.Append("<td rowspan='" + group_count +
                                                 "' class='lefttopborder' style='text-align:center;background:#eceff1;font-weight:bold;color:#1e88e5;'>" +
                                                 Total_marks[Valueindex] +
                                                 "</td>");
                            }
                        }
                    }
                    else
                    {
                        string val = row[i].ToString();
                        if (val.Contains("*"))
                            val = val.Replace("*", "") + "<span style='color:red;font-weight:bold;'>*</span>";

                        strresult.Append("<td style='text-align:center;'>" + val + "</td>");
                    }
                }

                strresult.Append("</tr>");
                PriviusGroup = Convert.ToInt32(row[1]);
            }

            strresult.Append("</table>");
        }

        return strresult.ToString();
    }

    public static string MakeImageSrcData(string filename)
    {
        FileStream fs = new FileStream(filename, FileMode.Open, FileAccess.Read);
        byte[] filebytes = new byte[fs.Length];
        fs.Read(filebytes, 0, Convert.ToInt32(fs.Length));
        return "data:image/png;base64," +
          Convert.ToBase64String(filebytes, Base64FormattingOptions.None);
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

    #endregion gradecard
}