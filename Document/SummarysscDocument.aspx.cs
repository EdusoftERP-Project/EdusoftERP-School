using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.Services;
using System.Data;
using System.IO;
using System.Text;

public partial class Document_SummarysscDocument : System.Web.UI.Page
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
    public static List<BusinessEntities> GetSSCDetails(string Standard)
    {
        OperationClass operation = new OperationClass(); DataTable dtaclo = new DataTable();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        try
        {
            string Statement = "", Condition1 = "", Condition = "";
            DataTable dtadmin = new DataTable(); DataTable data = new DataTable();
            DataTable ddt1 = new DataTable();
            DataTable dtmain = new DataTable();
            DataView dvstudentwise = new DataView();
            DataView dvcategorywise = new DataView();
            if (Standard.ToLower() != "select" && Standard != "0")
            {
                Condition += " and a.class_name='" + Standard + "'";
                Condition1 += " and f.class_name='" + Standard + "'";
            }

//            select distinct a.student_code, cnt=(convert(float,Total)/convert(float,outof))*100 ,
//case when Upper(Gender)='MALE' then 1 when Upper(Gender)='FEMALE' then 2 end 'gender'
//from tblsscmarksentry a,tblstudentmaster b,tbladmissionfeemaster c where a.Acadmic_year=6  
//and a.class_name='TENTH' and a.student_code=b.Student_Code and CONVERT(varchar,a.student_code)=Applicant_type 
//and a.Acadmic_year=c.Acadmic_Year   
//group by a.student_code,Total,outof,Gender order by cnt asc


            Statement = string.Format(@"select distinct a.student_code, cnt=(convert(float,Total)/convert(float,outof))*100 ,b.category,
case when Upper(Gender)='MALE' then 1 when Upper(Gender)='FEMALE' then 2 end 'gender'
from tblsscmarksentry a,tblstudentmaster b,tbladmissionfeemaster c where a.Acadmic_year={0} {1} and
a.student_code=b.Student_Code and CONVERT(varchar,a.student_code)=Applicant_type 
and a.Acadmic_year=c.Acadmic_Year  group by a.student_code,Total,outof,b.category,Gender order by cnt asc",
                              Convert.ToInt32(HttpContext.Current.Session["year"]), Condition);


//            Statement = string.Format(@"select distinct a.Applicant_no, cnt=(convert(float,StudentTotalMrks)/convert(float,TotalMarks))*100 ,Upper(Category) Category,
//case when Upper(Gender)='MALE' then 1 when Upper(Gender)='FEMALE' then 2 end 'gender'
//from tblssctopper a,tblstudentmaster b,tbladmissionfeemaster c where a.Acadmic_year={0} {1} and a.Applicant_no=b.Student_Code and CONVERT(varchar,Applicant_no)=Applicant_type 
//and a.Acadmic_year=c.Acadmic_Year and ISNULL(Category,'')!='' and class=class_name  group by Category,Applicant_no,StudentTotalMrks,TotalMarks,Gender order by Category,cnt asc",
//                               Convert.ToInt32(HttpContext.Current.Session["year"]), Condition);
            DataTable dta = operation.GetTable4Command(Statement);

            if (dta.Rows.Count > 0)
            {
                dtadmin.Columns.AddRange(new DataColumn[]
                {
                   new DataColumn("Range of Marks"), new DataColumn("TotalPassOutB"),//1
                    new DataColumn("TotalPassOutG"),//2
                    new DataColumn("Total"),
                });
                DataView dvfilter = new DataView(dta);
                int counts = 1, vp = 3, a = 0, b = 40;
                DataTable dt = dvfilter.ToTable(true, "student_code", "cnt");
                DataTable dtCategory = dvfilter.ToTable(true, "Category");
                int dts = Convert.ToInt32(dtCategory.Rows.Count);

                string[] Caste = new string[dts];
                String newColumnName = "";
                for (int i = 0; i < dtCategory.Rows.Count; i++)
                {
                    Caste[i] = "";
                    newColumnName = String.Format("{0}", Convert.ToString(dtCategory.Rows[i][0]));
                    dtadmin.Columns.Add(newColumnName);
                    newColumnName = String.Format("Boys{0}", i);
                    dtadmin.Columns.Add(newColumnName);
                    newColumnName = String.Format("Girls{0}", i);
                    dtadmin.Columns.Add(newColumnName);
                }
                Int32 By = 0, Gl = 0;
                int CatCount = Convert.ToInt32(Convert.ToInt32(dtCategory.Rows.Count) * 3);
                int CategoryCnt = Convert.ToInt32(dtCategory.Rows.Count);
                int ColumnCnt = Convert.ToInt32(Convert.ToInt32(dtadmin.Columns.Count) - 4);
                for (int x = 0; x < 7; x++)
                {
                    bool hasRun = true;
                    Int32 TotalpassB = 0, TotalpassG = 0, TotalpassBG = 0;
                    DataRow row1 = dtadmin.NewRow();
                    int ax = 0, bx = 0, tx = 0;
                    ax = 5; bx = 6; tx = 4;
                    //if (x == 0)
                    //{
                    for (int w = 4; w <= ColumnCnt; w++)
                    {
                        //if (w < (CategoryCnt + w))
                        switch (x)
                        {
                            case 0:
                                if ((ax - 3) <= ColumnCnt)
                                {
                                    row1[tx] = "-";
                                    row1[ax] = "-";
                                    row1[bx] = "-";
                                    ax += 3; bx += 3; tx += 3;
                                }
                                break;
                            case 1:
                                if ((ax - 3) <= ColumnCnt)
                                {
                                    row1[tx] = "-";
                                    row1[ax] = "-";
                                    row1[bx] = "-";
                                    ax += 3; bx += 3; tx += 3;
                                }
                                break;
                            case 2:
                                if ((ax - 3) <= ColumnCnt)
                                {
                                    row1[tx] = "-";
                                    row1[ax] = "-";
                                    row1[bx] = "-";
                                    ax += 3; bx += 3; tx += 3;
                                }
                                break;
                            case 3:
                                if ((ax - 3) <= ColumnCnt)
                                {
                                    row1[tx] = "-";
                                    row1[ax] = "-";
                                    row1[bx] = "-";
                                    ax += 3; bx += 3; tx += 3;
                                }
                                break;
                            case 4:
                                if ((ax - 3) <= ColumnCnt)
                                {
                                    row1[tx] = "-";
                                    row1[ax] = "-";
                                    row1[bx] = "-";
                                    ax += 3; bx += 3; tx += 3;
                                }
                                break;

                            case 5:
                                if ((ax - 3) <= ColumnCnt)
                                {
                                    row1[tx] = "-";
                                    row1[ax] = "-";
                                    row1[bx] = "-";
                                    ax += 3; bx += 3; tx += 3;
                                }
                                break;
                            case 6:
                                if ((ax - 3) <= ColumnCnt)
                                {
                                    row1[tx] = "-";
                                    row1[ax] = "-";
                                    row1[bx] = "-";
                                    ax += 3; bx += 3; tx += 3;
                                }
                                break;
                        }
                    }
                    //}
                    By = 5; Gl = 6;
                    row1[1] = ""; row1[2] = ""; row1[3] = "";
                    row1[3] = 0;


                    foreach (DataRow rowq in dtCategory.Rows)
                    {
                        Int32 Pass = 0, Pass1 = 0;
                        //dvcategorywise = new DataView(dtCategory, " Category='" + Convert.ToString(rowq["Category"]) + "' ", "", DataViewRowState.OriginalRows);

                        foreach (DataRow rows in dt.Rows)
                        {
                            dvstudentwise = new DataView(dta, " student_code='" + Convert.ToString(rows["student_code"]) + "' and Category='" + Convert.ToString(rowq["Category"]) + "' ", "cnt", DataViewRowState.OriginalRows);

                            DataTable dtmks = operation.GetTable4Command(string.Format(@"select distinct Student_Code from tblSSSCStudentEntry 
                                where (Remark='f' or Remark='A') and Student_Code={0} and acadmic_year={1}",
                                                                 Convert.ToString(rows["student_code"]), Convert.ToInt32(HttpContext.Current.Session["year"])));

                            if (dtmks.Rows.Count == 0 && dvstudentwise.Count != 0)
                            {
                                foreach (DataRow rr in dvstudentwise.ToTable().Rows)
                                {
                                    double percnt = Convert.ToDouble(rr["Cnt"].ToString());

                                    switch (x)
                                    {
                                        case 0:
                                            if (percnt >= 35 && percnt <= 40)
                                            {
                                                TotalpassBG += 1;
                                                if (Convert.ToString(rr["gender"]) == "1")
                                                {
                                                    Pass += 1; row1[By] = Pass; TotalpassB += 1;
                                                }
                                                else if (Convert.ToString(rr["gender"]) == "2")
                                                {
                                                    Pass1 += 1; row1[Gl] = Pass1; TotalpassG += 1;
                                                }
                                                row1[1] = TotalpassB; row1[2] = TotalpassG; row1[3] = TotalpassBG;
                                            }
                                            break;
                                        case 1:
                                            if (percnt >= 41 && percnt <= 50)
                                            {
                                                TotalpassBG += 1;
                                                if (Convert.ToString(rr["gender"]) == "1")
                                                {
                                                    Pass += 1; row1[By] = Pass; TotalpassB += 1;
                                                }
                                                else if (Convert.ToString(rr["gender"]) == "2")
                                                {
                                                    Pass1 += 1; row1[Gl] = Pass1; TotalpassG += 1;
                                                }
                                                row1[1] = TotalpassB; row1[2] = TotalpassG; row1[3] = TotalpassBG;
                                            }
                                            break;
                                        case 2:
                                            if (percnt >= 51 && percnt <= 60)
                                            {
                                                TotalpassBG += 1;
                                                if (Convert.ToString(rr["gender"]) == "1")
                                                {
                                                    Pass += 1; row1[By] = Pass; TotalpassB += 1;
                                                }
                                                else if (Convert.ToString(rr["gender"]) == "2")
                                                {
                                                    Pass1 += 1; row1[Gl] = Pass1; TotalpassG += 1;
                                                }
                                                row1[1] = TotalpassB; row1[2] = TotalpassG; row1[3] = TotalpassBG;
                                            }
                                            break;
                                        case 3:
                                            if (percnt >= 61 && percnt <= 70)
                                            {
                                                TotalpassBG += 1;
                                                if (Convert.ToString(rr["gender"]) == "1")
                                                {
                                                    Pass += 1; row1[By] = Pass; TotalpassB += 1;
                                                }
                                                else if (Convert.ToString(rr["gender"]) == "2")
                                                {
                                                    Pass1 += 1; row1[Gl] = Pass1; TotalpassG += 1;
                                                }
                                                row1[1] = TotalpassB; row1[2] = TotalpassG; row1[3] = TotalpassBG;
                                            }
                                            break;
                                        case 4:
                                            if (percnt >= 71 && percnt <= 80)
                                            {
                                                TotalpassBG += 1;
                                                if (Convert.ToString(rr["gender"]) == "1")
                                                {
                                                    Pass += 1; row1[By] = Pass; TotalpassB += 1;
                                                }
                                                else if (Convert.ToString(rr["gender"]) == "2")
                                                {
                                                    Pass1 += 1; row1[Gl] = Pass1; TotalpassG += 1;
                                                }
                                                row1[1] = TotalpassB; row1[2] = TotalpassG; row1[3] = TotalpassBG;
                                            }
                                            break;
                                        case 5:
                                            if (percnt >= 81 && percnt <= 90)
                                            {
                                                TotalpassBG += 1;
                                                if (Convert.ToString(rr["gender"]) == "1")
                                                {
                                                    Pass += 1; row1[By] = Pass; TotalpassB += 1;
                                                }
                                                else if (Convert.ToString(rr["gender"]) == "2")
                                                {
                                                    Pass1 += 1; row1[Gl] = Pass1; TotalpassG += 1;
                                                }
                                                row1[1] = TotalpassB; row1[2] = TotalpassG; row1[3] = TotalpassBG;
                                            }
                                            break;
                                        case 6:
                                            if (percnt >= 91 && percnt <= 100)
                                            {
                                                TotalpassBG += 1;
                                                if (Convert.ToString(rr["gender"]) == "1")
                                                {
                                                    Pass += 1; row1[By] = Pass; TotalpassB += 1;
                                                }
                                                else if (Convert.ToString(rr["gender"]) == "2")
                                                {
                                                    Pass1 += 1; row1[Gl] = Pass1; TotalpassG += 1;
                                                }
                                                row1[1] = TotalpassB; row1[2] = TotalpassG; row1[3] = TotalpassBG;
                                            }
                                            break;
                                    }
                                }
                            }
                        }
                        if (x == 0)
                            row1[0] = " UpTo " + b + " %";
                        else
                            row1[0] = a + " To " + b + " %";
                        vp += 1; Gl += 3; By += 3;
                        //if ()
                        //if (hasRun)
                        //{
                        //    
                        //    hasRun = false;
                        //}
                    }
                    if (row1[1] == "")
                        row1[1] = "-";
                    if (row1[2] == "")
                        row1[2] = "-";
                    if (row1[3] == "0")
                        row1[3] = "-";
                    dtadmin.Rows.Add(row1);
                    if (x == 0)
                    {
                        a += (b + 1); b += 10;
                    }
                    else
                    {
                        a += 10; b += 10;
                    }
                }
                HttpContext.Current.Session["dt"] = dtadmin;
                foreach (DataRow row in dtadmin.Rows)
                {
                    BusinessEntities business = new BusinessEntities();

                    business.Source = Convert.ToString(row["Range of Marks"]);
                    business.BoyCategory1 = Convert.ToInt32(row["TotalPassOutB"] == "" ? "0" : row["TotalPassOutB"] == "-" ? "0" : row["TotalPassOutB"]);
                    business.GirlCategory1 = Convert.ToInt32(row["TotalPassOutG"] == "" ? "0" : row["TotalPassOutG"] == "-" ? "0" : row["TotalPassOutG"]);
                    business.GrandTotal = Convert.ToInt32(row["Total"] == "" ? "0" : row["Total"] == "-" ? "0" : row["Total"]);
                    //business.StudentCode = Convert.ToString(row["Applicant_no"]);
                    //business.Division = Convert.ToString(row["Division"]);
                    //business.Name = Convert.ToString(row["Name"]);
                    //business.Total1 = Convert.ToInt32(row["TotalMarks"]);
                    //business.Total2 = Convert.ToInt32(row["StudentTotalMrks"]);
                    //business.LateFee = decimal.Round(Convert.ToDecimal(row["cnt"]), 2, MidpointRounding.AwayFromZero);
                    //business.Address = Convert.ToString(row["res_address"]);

                    ilist.Add(business);
                }
            }
        }
        catch (Exception es)
        {

        }
        return ilist;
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
    public static string CreateCategorywiseinHtml()
    {
        string strmsg = "Error";
        try
        {
            OperationClass operation = new OperationClass();
            DataTable dta = (DataTable)HttpContext.Current.Session["dt"];
             CreateHTMLByRank(dta, "SSCSummaryReportByRank", dta);
        }
        catch (Exception es)
        {

        }
        return strmsg;
    }

    public static string CreateHTMLByRank(DataTable dtdetails, string FileName, DataTable dtdetails1)
    {
        int i = 0;
        int j = 0;
        int k = 0;
        int totalMark = 0;
        int catCounter = 0;
        bool addStatus = false;

        //DataTable dtr = new DataTable();
        //dtr = dtdetails1;

        //for (int h = 3; h >= 0; h--)
        //{
        //    dtr.Columns.Remove(dtr.Columns[h]);
        //}
        string categoryName, categoryName1;
        OperationClass operation = new OperationClass();
        string qry = string.Empty;
        DataTable dtCategory = new DataTable();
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

            qry = string.Format(@"SELECT DISTINCT Category FROM tblstudentmaster WHERE ISNULL(Category, '') != ''");
            dtCategory = operation.GetTable4Command(qry);

            if (!Directory.Exists(HttpContext.Current.Server.MapPath("../reportfiles/")))
                Directory.CreateDirectory(HttpContext.Current.Server.MapPath("../reportfiles/"));
            FileInfo ff = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/" + FileName + ".html"));
            if (ff.Exists)
                ff.Delete();
            string schoolName = string.Format(@"select companyname from tblcompanymaster where isselected=1");
            string name = operation.ExecuteScalar4Command(schoolName);
            string schoolAddress = string.Format(@"select address from tblcompanymaster where isselected=1");
            string address = operation.ExecuteScalar4Command(schoolAddress);
            StringBuilder sb = new StringBuilder();
            string[] arrYear = HttpContext.Current.Session["acadmicyear"].ToString().Split('-');

            /*Create Variable for last row Total*/
            int CategoryCnt = Convert.ToInt32(dtCategory.Rows.Count);
            int ColumnCnt = Convert.ToInt32(CategoryCnt-Convert.ToInt32(dtdetails.Columns.Count) - 3 );

            string[] arr = new string[ColumnCnt];
            for (int iq = 0; iq < ColumnCnt; iq++)
            {
                arr[iq] = "0";
            }

            /*End of variable*/

            sb.Append("<!DOCTYPE html>");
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
            //sb.Append("<script src='../js/jquery-1.9.0.min.js'></script>");
            //sb.Append("<script type='text/javascript'>$(document).ready(function(){ alert('Hello World!'); });</script>");
            sb.Append("</head>");
            sb.Append("<body>");
            sb.AppendFormat(@"<div style='font-size:10.0pt; font-family:Calibri; border: solid 1px;'>
            <table cellspacing='0' cellpadding='2' style='font-size:30.0pt; font-family:Lucida Fax; width:100%;'>
            <tr>
            <td rowspan='3' style='text-align:left; width:15%; display: table-header-group;'><img style='width:160px;height:115px;' src='{0}'></td>
            <td style='font-family:Lucida Fax; font-size:14pt; text-align:center;'>
            <span style='font-size:15.5pt;font-weight:bold;'>IRIS INTERNATIONAL SCHOOL & JR.COLLEGE 
            <span style='list-style-type:none;display: list-item;font-family:Times New Roman;font-size:11pt;font-weight:bold;'>DHANIV BAUG, NALLASOPARA EAST, PALGHAR
            <span style='list-style-type:none;display: list-item;font-family:Times New Roman;line-space:8px;font-size:16pt;font-weight:bold;'><u>Exam Passed By Range Of Marks</u></span>
            </span></span>
            </td>
            </tr>
            </table>", MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/Picture3.png")));
            sb.Append("<table style='width: 100%;' border='1' cellspacing='0' cellpadding='0'>");
            sb.Append("<tr>");
            sb.Append("<th colspan='2'>");
            sb.Append("Range of Marks");
            sb.Append("</th>");
            sb.Append("<th colspan='2'>");
            sb.Append("Total Passout");
            sb.Append("</th>");

            /* Dynamic Content */

            foreach (DataRow dr in dtCategory.Rows)
            {
                sb.Append("<th colspan='2'>");
                sb.Append("" + dr["Category"].ToString().ToUpper() + "");
                sb.Append("</th>");
            }

            /* End Dynamic Content */

            sb.Append("<th colspan='2'>");
            sb.Append("Total");
            sb.Append("</th>");
            sb.Append("</tr>");

            sb.Append("<tr>");
            sb.Append("<td colspan='2'>&nbsp;</td>");

            sb.Append("<td style='font-weight:bold;text-align:center;'>Boys</td>");
            sb.Append("<td style='font-weight:bold;text-align:center;'>Girls</td>");

            /* Dynaimc appends */

            foreach (DataRow dr in dtCategory.Rows)
            {
                sb.Append("<td style='font-weight:bold;text-align:center;'>Boys</td>");
                sb.Append("<td style='font-weight:bold;text-align:center;'>Girls</td>");
            }

            /* End Dynaimc appends */

            sb.Append("<td colspan='2'>&nbsp;</td>");
            sb.Append("</tr>");
            int B = 0, G = 0, GrandTotal = 0, Tot1 = 0, Tot2 = 0;

            for (int y = 0; y < dtdetails.Rows.Count; y++)
            {
                B = 0; G = 0; B = 5; G = 6;

                i = 0;
                sb.Append("<tr>");
                sb.Append("<td colspan='2' style='text-transform: capitalize;font-weight:bold;text-align:left;'>" + dtdetails.Rows[y]["Range of Marks"].ToString().ToUpper() + "</td>");
                sb.Append("<td style='font-weight:bold;text-align:center;'>" + dtdetails.Rows[y]["TotalPassOutB"] + "</td>");
                sb.Append("<td style='font-weight:bold;text-align:center;'>" + dtdetails.Rows[y]["TotalPassOutG"] + "</td>");

                Tot1 += Convert.ToInt32(dtdetails.Rows[y]["TotalPassOutB"] == "" ? "0" : dtdetails.Rows[y]["TotalPassOutB"] == "-" ? "0" : dtdetails.Rows[y]["TotalPassOutB"]);
                Tot2 += Convert.ToInt32(dtdetails.Rows[y]["TotalPassOutG"] == "" ? "0" : dtdetails.Rows[y]["TotalPassOutG"] == "-" ? "0" : dtdetails.Rows[y]["TotalPassOutG"]);

                foreach (DataRow dr1 in dtCategory.Rows)
                {
                    sb.Append("<td style='font-weight:bold;text-align:center;'>" + dtdetails.Rows[y][B] + "</td>");
                    sb.Append("<td style='font-weight:bold;text-align:center;'>" + dtdetails.Rows[y][G] + "</td>");
                    B += 3; G += 3;
                }
                GrandTotal += Convert.ToInt32(dtdetails.Rows[y]["Total"] == "" ? "0" : dtdetails.Rows[y]["Total"] == "-" ? "0" : dtdetails.Rows[y]["Total"]);
                sb.Append("<td colspan='2' style='font-weight:bold;text-align:center;'>" + Convert.ToInt32(dtdetails.Rows[y]["Total"] == "" ? "0" : dtdetails.Rows[y]["Total"] == "-" ? "0" : dtdetails.Rows[y]["Total"]) + "</td>");
                sb.Append("</tr>");
            }
            sb.Append("<tr>");
            sb.Append("<td colspan='2' style='font-weight:bold;text-align:center;'>Total</td>");
            sb.Append("<td  style='font-weight:bold;text-align:center;'>" + Tot1 + "</td>");
            sb.Append("<td  style='font-weight:bold;text-align:center;'>" + Tot2 + "</td>");
            int zx = 1, zc = 1, TotalB = 0, TotalG = 0; B = 5; G = 6;

            for (int f = 0; f < dtCategory.Rows.Count; f++)
            {
                TotalB = 0; TotalG = 0;
                //for (int p = 0; p < Convert.ToInt32(dtCategory.Rows.Count * 2); p++)
                foreach (DataRow dtf in dtdetails.Rows)
                {
                    TotalB += Convert.ToInt32(dtf[B] == "" ? "0" : dtf[B] == "-" ? "0" : dtf[B]);
                    TotalG += Convert.ToInt32(dtf[G] == "" ? "0" : dtf[G] == "-" ? "0" : dtf[G]);
                }
                sb.Append("<td style='font-weight:bold;text-align:center;'>" + TotalB + "</td>");
                sb.Append("<td style='font-weight:bold;text-align:center;'>" + TotalG + "</td>");
                B += 3; G += 3;
            }
            sb.Append("<td style='font-weight:bold;text-align:center;'>" + GrandTotal + "</td>");
            //for (int p = 0; p < dtdetails.Rows.Count; p++)
            //{
            //    B = 5; G = 6;
            //    TotalB += Convert.ToInt32(dtdetails.Rows[B][0] == "" ? "0" : dtdetails.Rows[B][0] == "-" ? "0" : dtdetails.Rows[B][0]);
            //    TotalG += Convert.ToInt32(dtdetails.Rows[G][0] == "" ? "0" : dtdetails.Rows[G][0] == "-" ? "0" : dtdetails.Rows[G][0]);
            //    B += 3; G += 3;
            //}
            /*
             * Dynamic appends for Total
             */
            //foreach (DataRow dr in dtCategory.Rows)
            //{
            //    sb.Append("<td style='font-weight:bold;text-align:center;'>Boys</td>");
            //    sb.Append("<td style='font-weight:bold;text-align:center;'>Girls</td>");
            //}
            //for (int y = 0; y < dtdetails.Rows.Count; y++)
            //{
            //    i = 0;
            //    categoryName = dtdetails.Columns[i].ToString();
            //    foreach (DataRow dr1 in dtCategory.Rows)
            //    {
            //        i = 0;
            //        while (dr1[0].ToString() != categoryName)
            //        {
            //            categoryName = dtdetails.Columns[(i+1)].ToString();
            //            i++;
            //        }
            //        foreach (DataColumn col1 in dtdetails.Columns)
            //        {
            //            foreach (DataRow dr3 in dtCategory.Rows)
            //            {
            //                if (dr3[0].ToString() == col1.ToString())
            //                {
            //                    k = 0;
            //                    int counter = dtdetails.Rows.Count;
            //                    while (counter != 0)
            //                    {
            //                        if (addStatus == false)
            //                        {
            //                            totalMark += Convert.ToInt32(dtdetails.Rows[k][(i + 1)].ToString() == "-" ? "0" : dtdetails.Rows[k][(i + 1)].ToString() == "" ? "0" : dtdetails.Rows[k][(i + 1)].ToString());
            //                        }
            //                        else if (addStatus == true)
            //                        {
            //                            totalMark += Convert.ToInt32(dtdetails.Rows[k][(i + 2)].ToString() == "-" ? "0" : dtdetails.Rows[k][(i + 2)].ToString() == "" ? "0" : dtdetails.Rows[k][(i + 2)].ToString());
            //                        }
            //                        k = k + 1;
            //                        counter--;
            //                    }
            //                    if (counter == 0)
            //                    {
            //                        if (addStatus == false)
            //                        {
            //                            sb.Append("<td style='font-weight:bold;text-align:center;'>" + totalMark + "</td>");
            //                            addStatus = true;
            //                            totalMark = 0;
            //                        }
            //                        else if (addStatus == true)
            //                        {
            //                            sb.Append("<td style='font-weight:bold;text-align:center;'>" + totalMark + "</td>");
            //                            addStatus = false;
            //                            totalMark = 0;
            //                            break;
            //                        }
            //                    }
            //                }
            //            }
            //        }
            //    }
            //}
            /* 
             * End Dynamic appends for total
             */

            sb.Append("</tr>");
            sb.Append("</table>");
            sb.Append("</div>");
            sb.Append("</body>");
            sb.Append("</html>");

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