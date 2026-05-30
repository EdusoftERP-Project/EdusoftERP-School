using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;
using System.Globalization;
using Microsoft.Office.Interop.Word;
using System.IO;
using System.Text;

public partial class HR_VistingAppointmentLetter : System.Web.UI.Page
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
    public static string CreateAppointmentLetter(string Id)
    {

        string strmsg = "Error";
        try
        {
            OperationClass operation = new OperationClass();
//            DataTable dt = operation.GetTable4Command(string.Format(@"select distinct a.Id,a.Name,a.Post,c.acadmic_year ,d.Day,c.SubjectCode as Course,
//convert(varchar,a.Interview_Date,103)as Date,c.Semester,c.SubjectCode+c.Title as subject 
//from tbl_HRInterviewMaster a,tblcompanymaster b,tblcoursemaster c,tbltimetabledetails d
// where a.Id={0} and day=1", Id));
//            System.Data.DataTable  dt = operation.GetTable4Command(string.Format(@"select distinct a.Id,b.acadmicyear,d.Professername,c.acadmic_year,CAST(Day(GETDATE()) AS VARCHAR(2)) + ' ' + DATENAME(MM,
//GETDATE()) + ' , ' + CAST(YEAR(GETDATE()) AS VARCHAR(4)) AS DD_Month_YYYY,a.Post
//,datename(dD,e.Joining_Date)+' '+datename(m,e.Joining_Date)+' '+cast(datepart(yyyy,e.Joining_Date) as varchar) as 'Joining_Date'
//, e.Package,f.Batch_for as Course,
//d.batchcode as YEAR,d.Professersubject as subject,datename(dw,d.AssignmentStart) as Day,
//CONVERT(VARCHAR(8),d.AssignmentStart,108)+'  To  '+CONVERT(VARCHAR(8),d.AssignmentEnd,108) as Time, d.Semester
// from tbl_HRInterviewMaster a,tblcompanymaster b,tblcoursemaster c,daily d,tbl_HROfferLatter e,tblbatchmaster_new f
// where a.Id=e.Candidate_Id and c.Batch_Id=f.Batch_ID and b.companyCode=c.acadmic_year and d.isCancelled=0 and a.id={0}", Id));

            System.Data.DataTable dt = operation.GetTable4Command(string.Format(@"select distinct a.Id,b.acadmicyear,e.C_Name,c.acadmic_year,CAST(Day(GETDATE()) AS VARCHAR(2)) + ' ' + DATENAME(MM,
GETDATE()) + ' , ' + CAST(YEAR(GETDATE()) AS VARCHAR(4)) AS DD_Month_YYYY,a.Post
,datename(dD,e.Joining_Date)+' '+datename(m,e.Joining_Date)+' '+cast(datepart(yyyy,e.Joining_Date) as varchar) as 'Joining_Date'
, e.Package,
e.AcademicYear as YEAR
--,d.Professersubject as subject,datename(dw,d.AssignmentStart) as Day,
--CONVERT(VARCHAR(8),d.AssignmentStart,108)+'  To  '+CONVERT(VARCHAR(8),d.as,108) as Time
 --d.Semester
 from tbl_HRInterviewMaster a,tblcompanymaster b,tblcoursemaster c,tbl_HROfferLatter e
 ,tblbatchmaster f
 where a.Id=e.Candidate_Id and b.companyCode=c.acadmic_year --and d.isCancelled=0 
 and c.acadmic_year=e.AcademicYear
 and a.id={0} and e.AcademicYear={1}", Id,Convert.ToInt32(HttpContext.Current.Session["Year"])));

            if (dt != null)
                if (dt.Rows.Count > 0)
                {
//                    string strNo = operation.ExecuteScalar4Command(string.Format(@"insert into tblbonafieddetails(StudentCode,Name,Batch_Id,BatchCode,created_by,acadmic_year)
//values({0},'{1}',{2},'{3}','{4}',{5}) select @@identity", Convert.ToString(dt.Rows[0]["name"]),Id, Convert.ToString(dt.Rows[0]["BatchCode"]), HttpContext.Current.Session["UserID"]));

                    CreateHTMLPerfomanceletter2(dt, "Appointment_Letter_Visiting", 3);
                    strmsg = "Success";
                }
        }
        catch (Exception ex)
        {
            strmsg = "Error";
        }
        return strmsg;
    }

    public static string CreateHTMLPerfomanceletter2(System.Data.DataTable dt, string FileName, Int32 MinusColumn)
    {
        Int32 i = 0;
        OperationClass operation = new OperationClass();
        try
        {
            System.Data.DataTable tb = new System.Data.DataTable();
           // DataRow dr;
            System.Data.DataTable dt_f = new System.Data.DataTable();
            System.Data.DataTable dt_d = new System.Data.DataTable();
            System.Data.DataTable dtsubj = new System.Data.DataTable();
            //string dataLogo = "";
            //string schoolName = string.Format(@"select upper(companyname) companyname from tblcompanymaster where isselected=1");
           // string name = operation.ExecuteScalar4Command(schoolName);
           // string schoolAddress = string.Format(@"select address from tblcompanymaster where isselected=1");
           // string address = operation.ExecuteScalar4Command(schoolAddress);
            StringBuilder sb = new StringBuilder();
            System.Data.DataTable dtGetWorkingDay = new System.Data.DataTable();
            DateTime now = DateTime.Now.Date;
            string todaysdate = now.ToShortDateString();
            //DataView dvV = new DataView(dt);
            //DataTable dtfiler = dvV.ToTable(true, "Code", "Name", "Roll No");
            //DataTable dtfiler = dvV.ToTable(true, "Code", "Name", "Roll No", "BatchId");
           // int rt = 0;
            sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            sb.Append("<div>");
            sb.Append(" <head> <style type='text/css'> .style2{ width: 19%; } .style6 {  width: 7%; }  .style7 {       width: 71px;} .style8 {      width: 17%;       }     .style9    {        width: 13%;      } </style></head>");
            sb.Append("<table border='0' cellSpacing='0' cellPadding='2' style='font-family:Lucida Fax; width:100%;'>");
            //sb.Append("<tr><td>KRVIA/ A.Y." + Convert.ToString(dt.Rows[0]["Acadmic Year"]) + "/</td></tr>");
            //sb.Append("<tr><td style='width:350px; text-align:right; height:170px;'><img style='width:150px;height:170px;' src=\"" + MakeImageSrcData(HttpContext.Current.Server.MapPath(Convert.ToString(dt.Rows[0][8]))) + "\"/></td><td style='width:20px;'></td></tr>");
            sb.Append("</table>");
            sb.Append("<table border='0' cellSpacing='0' cellPadding='2' style='font-size:11.0pt; font-family:Calibri; width:100%;'>");

            //  sb.Append("<tr><td colspan='3' style='font-family:Lucida Fax; font-size:12pt;font-weight:bold;text-align:left;'>KRVIA/A.Y. " + Convert.ToString(dt.Rows[0]["acadmicyear"]) + "</td></tr>");
            sb.Append("<tr><td>&nbsp;</td></tr>");
            sb.Append("<tr><td colspan='3' style='font-family:Lucida Fax; font-size:12pt;font-weight:bold;text-align:left;'><b>IRIS INTERNATION SCHOOL/ACADMIC YEAR." + Convert.ToString(dt.Rows[0]["acadmicyear"]) + "</b></td></tr>");
            sb.Append("<tr><td>&nbsp;</td></tr>");
            sb.Append("<tr><td colspan='3' style='font-family:Lucida Fax; font-size:12pt;font-weight:bold;text-align:left;'>Mr. &emsp;" + Convert.ToString(dt.Rows[0]["C_Name"]) + "</td></tr>");
            sb.Append("<tr><td>&nbsp;</td></tr>");
            sb.Append("<tr><td colspan='3' style='font-family:Lucida Fax; font-size:12pt;font-weight:bold;text-align:left;'>Date:-" + Convert.ToString(dt.Rows[0]["DD_Month_YYYY"]) + "</td></tr>");
            sb.Append("<tr><td>&nbsp;</td></tr>");
            sb.Append("<tr><td colspan='3' style='font-family:Lucida Fax; font-size:12pt;font-weight:bold;text-align:left;'>Subject:-Appointemt Letter For Academic Year " + Convert.ToString(dt.Rows[0]["acadmicyear"]) + "</td></tr>");
            sb.Append("<tr><td>&nbsp;</td></tr>");
            sb.Append("</table>");
            sb.Append(" <table style='width: 536%;'>");
             sb.Append("<tr>");
                 sb.Append("<td>");
                 sb.Append("    &nbsp;");
                 sb.Append("Sir,</td>");
                sb.Append(" <td>  &nbsp; </td>");
                 sb.Append("<td> &nbsp;</td> </tr>");
                 sb.Append("<tr><td colspan='3'> We are pleased to confrom your participation in our academic activities as a visiting faculty for the academic year <b>" + Convert.ToString(dt.Rows[0]["acadmicyear"]) + "</b>(Term I) <b>w.e.f.&nbsp;" + Convert.ToString(dt.Rows[0]["Joining_Date"]) + "</b>.</td></tr>");
                 sb.Append("<tr><td colspan='3'>Your Professional fees will be <b>Rs.&nbsp;" + Convert.ToString(dt.Rows[0]["Package"]) + "</b>per hour (Inclusive of all allowances and taxes).</td></tr>");
             sb.Append("<tr><td colspan='3'> &nbsp;The duration of your lectures is mentioned below and your participation in the subject will be discussed with you by the DEAN, B.ARCH. periodically. </td></tr>");
             sb.Append("</table>");
             sb.Append("<tr><td>&nbsp;</td></tr>");
            //sb.Append("<tr><td colspan='3' style='font-family:Lucida Fax; font-size:12pt;font-weight:bold;text-align:left;'>Sir,</td></tr>");

            //sb.Append("<tr><td colspan='3' style='font-family:Lucida Fax; font-size:11pt;font-weight:bold;text-align:left;'> We are pleased to confrom your participation in our academic activities as a visiting faculty for the academic year " + Convert.ToString(dt.Rows[0]["acadmicyear"]) + " (TERM I) w.e.f." + Convert.ToString(dt.Rows[0]["Joining_Date"]) + ". Your Professional fees will be Rs. " + Convert.ToString(dt.Rows[0]["Package"]) + " per hour (Inclusive of all allowances and taxes).</td></tr>");

            //sb.Append("<tr><td colspan='3' style='font-family:Lucida Fax; font-size:11pt;font-weight:bold;text-align:center;'> The duration of your lectures is mentioned below and your participation in the subject will be discussed with you by the DEAN, B.ARCH. periodically. </td></tr>");
           
    //        <Td style='border:1px solid black;' class="style2">BACHELOR OF ARCHITECTURE</Td>
    //<Td style='border:1px solid black;' class="style2">1YEARBARCH</Td>
    //<Td style='border:1px solid black;' class="style7">01 | MATHS</Td>
    //<Td style='border:1px solid black;' class="style8">Wednesday</Td>
    //<Td style='border:1px solid black;' class="style9">03:00:00  To  04:00:00</Td>
    //<Td style='border:1px solid black;' class="style6">First Semester</Td>
          sb.Append("<table border='0' cellSpacing='0' cellPadding='2' style='font-size:11.0pt; font-family:Calibri; width:100%;'>");
            sb.Append("<tr style='border:1px solid black;'>");
            // Get DataTable Column's Header 
            //foreach (DataColumn column in dt.Columns)
            Int32 columncount = dt.Columns.Count;
            for (Int32 z = 0; z < columncount; z++)
            {
                if (z == 8 || z == 9 || z == 10 || z == 11 || z == 12 || z == 13)
                {
                    //Write in new column 
                    sb.Append("<Td style='border:1px solid black;'>");
                    //Get column headers  and make it as bold in excel columns 
                    sb.Append("<B>");
                    sb.Append(dt.Columns[z].ColumnName);
                    sb.Append("</B>");
                    sb.Append("</Td>");
                }
            }
            sb.Append("</TR>");
            // Get DataTable Column's Row 
            foreach (DataRow row in dt.Rows)
            {
                //Write in new row 
                sb.Append("<TR style='border:1px solid black;'>");
                for (int j = 0; j <= columncount - 1; j++)
                {
                    if (j == 8 || j == 9 || j == 10 || j == 11 || j == 12 || j == 13)
                    {
                        sb.Append("<Td style='border:1px solid black;'>");
                        //sb.Append(row[i].ToString());
                        //sb.Append("</Td>");

                        sb.Append(row[j].ToString() == "" ? "-" : row[j].ToString());
                        //sb.Append(row[j].ToString() == "" ? "-" : row[j].ToString());
                        sb.Append("</Td>");

                    }
                }
                sb.Append("</TR>");
            }
            sb.Append("<TR style='border:1px solid black;'>");

            

            sb.Append("</Td>");

           sb.Append("</table>");
           sb.Append("<tr><td>&nbsp;</td></tr>");
           sb.Append("<tr><td>&nbsp;</td></tr>");
            //sb.Append("<table border='0' cellSpacing='0' cellPadding='2' style='font-size:11.0pt; font-family:Calibri; width:100%;'>");
            sb.Append("<tr><td>&nbsp;</td></tr>");
            sb.Append("&nbsp;<br />");
            sb.Append("&nbsp;");
            //sb.Append("<table border='1' cellSpacing='0' cellPadding='2' style='font-family:Lucida Fax; width:100%;'>");

            sb.Append("<tr><td colspan='3' style='font-family:Lucida Fax; font-size:11pt;font-weight:bold;text-align:left;'>Your responsibilites include conducting classes, reviews and correction of sessional work/examination answer script within the stipulated time. It is the responsibility of every teacher working in the Institution affiliated to the University of Mumbai to set the University examination papers, examine/moderate University answer script and attend the juries on the days stipulated by the University as per the mandate.</td></tr>");
            sb.Append("<tr><td colspan='3' style='font-family:Lucida Fax; font-size:11pt;font-weight:bold;text-align:left;'>You may refer to the University of Mumbai syllabus for any clarification on  duration and content of the course.In addition, you will be paid separately, as applicable for the following with prior consent of DEAN, B. Arch. :</td></tr>");
            sb.Append("<tr><td style='text-align: left; font-family: Times New Roman; font-size: 15.0pt; font-weight:bold;'>(i) Preparation Time: <span style='font-weight:normal;'>only two studio sessions in one term would be allowed for preparation of studio program at the Institute. These periods should be at the beginning of the academic terms only.</span>  </td>  </tr>");
            sb.Append("<tr><td style='text-align: left; font-family: Times New Roman; font-size: 15.0pt; font-weight:bold;'> (ii) Final Juries: <span style='font-weight:normal;'>At the rate of Rs.3000/- per jury (Min. 6hrs), Rs.2000/-per jury (half day Min 4hrs.)</span>                               </td></tr>");
            sb.Append("<tr><td style='text-align: left; font-family: Times New Roman; font-size: 15.0pt; font-weight:bold;'>(iii) Study Trips: <span style='font-weight:normal;'>Respective faculty will be intimated separately before the commencement of study trips.</span>                              </td> </tr>");
            sb.Append("<tr> <td style='text-align: left; font-family: Times New Roman; font-size: 15.0pt; font-weight:bold;'>Correction of semester exam papers: <span style='font-weight:normal;'>Rs. 40/- per paper.</span>                               </td>   </tr>");

            sb.Append("<tr><td>&nbsp;</td></tr>");
            sb.Append("<tr><td>&nbsp;</td></tr>");
            sb.Append("<tr> <td style='text-align: left; font-family: Times New Roman; font-size: 15.0pt; font-weight: bold;'>&nbsp;</td></tr><tr> <td style='text-align: left; font-family: Times New Roman; font-size: 15.0pt; font-weight: bold;'><br /><br />TAXATION: </td></tr>");
            sb.Append("<tr> <td style='text-align: left; font-family: Times New Roman; font-size: 15.0pt; font-weight:bold;'>  (i) Tax liability, as applicable, will be borne by you.                         </td>   </tr>");
            sb.Append("<tr><td style='text-align: left; font-family: Times New Roman; font-size: 15.0pt; font-weight:bold;'>(ii) Profession Tax: <span style='font-weight:normal;'>The Profession Tax Act 1975  proposes to levy tax on the remuneration paid to the visiting faculty. The Visiting faculty already paying professional tax to the Govt. may submit their Professional Tax Enrolment Certificate number to the Accounts Dept. to avoid deduction of professional tax.</span>                               </td></tr>");
            sb.Append("<tr> <td style='text-align: left; font-family: Times New Roman; font-size: 15.0pt; font-weight:bold;'> <br /> RTGS Form: The Visiting Faculty members are requested to submit (in case not submitted previously) the RTGS form duly filled for the transfer of their professional fees to their respective bank accounts in the Accounts Departments.                              </td>   </tr>");
            sb.Append("<tr> <td style='text-align: left; font-family: Times New Roman; font-size: 15.0pt; font-weight:bold;'> <br /> You are requested to ensure that you are registered into the biometric system and you punch the time in and out.                             </td>  </tr>");
            sb.Append("<tr>  <td style='text-align: left; font-family: Times New Roman; font-size: 15.0pt; font-weight:bold;'> We look forward to your active participation in th program.                              </td>    </tr>");
            sb.Append("<tr>  <td style='text-align: left; font-family: Times New Roman; font-size: 15.0pt; font-weight:bold;'><br /> Sincerely,                           </td></tr>");
            sb.Append("<tr> <td style='text-align: left; font-family: Times New Roman; font-size: 15.0pt; font-weight:bold;'><br /><br />PRINCIPAL &nbsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp; DEAN &nbsp;&emsp;&emsp;&emsp;(__________________________)  </td></tr>");
            sb.Append(" <br /> &nbsp;&nbsp;&nbsp; </td></tr> ");
            sb.Append("<tr> <td style='text-align: left; font-family: Times New Roman; font-size: 15.0pt; font-weight:bold;'> DIRECTOR &emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&nbsp;&nbsp;IRIS INTERNATIONAL SCHOOL&emsp;&emsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Signature of the Visiting Faculty </td></tr>");
            //sb.Append("</table>");<br />ANEERUDHA PAUL &nbsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; DEAN &nbsp;&emsp;&emsp;&emsp;(__________________________)
  //<tr> <td style='text-align: left; font-family: Times New Roman; font-size: 15.0pt; font-weight:bold;'> DIRECTOR &emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp; (B.Arch) &emsp;&emsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; Signature of the Visiting Faculty  </td></tr><tr><td>&nbsp;</td></tr><tr><td>&nbsp;</td></tr><tr><td>&nbsp;</td></tr><tr><td>&nbsp;</td></tr><tr><td>&nbsp;</td></tr></div>
            sb.Append("<tr><td>&nbsp;</td></tr>");
            sb.Append("<tr><td>&nbsp;</td></tr>");
            sb.Append("<tr><td>&nbsp;</td></tr>");
            sb.Append("<tr><td>&nbsp;</td></tr>");
            sb.Append("<tr><td>&nbsp;</td></tr>");
            //sb.Append("</table>");
            sb.Append("</div>");
            if (!Directory.Exists(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"])))
                Directory.CreateDirectory(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]));

            //FileInfo ff = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]) + "/" + FileName + ".xls");
            FileInfo ff1 = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/") + FileName + ".html");
           // if (ff.Exists)
             //   ff.Delete();
            if (ff1.Exists)
                ff1.Delete();
            StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + FileName + ".html", false);
            StreamWriter sw1 = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]) + "/" + FileName + ".html", false);
            sw.WriteLine(sb);
            sw.Close();
            sw1.WriteLine(sb);
            sw1.Close();
            sb = null;
        }

        catch (Exception m)
        {

        }
        return FileName + ".html";
    }




    [WebMethod]
    public static string GetAppointmentLetter(string Name)
    {
        string strResult = string.Empty;
        System.Data.DataTable  dt = new System.Data.DataTable ();
        string qry = string.Empty;
        OperationClass operation = new OperationClass();

        qry = string.Format(@"select a.Id,a.Post,a.Name,isnull(convert(varchar,a.Interview_Date,103),'')Interview_Date
,a.Email  from tbl_HRInterviewMaster a , tbl_HRofferlatter b where ISNULL(b.AppointmentLetter_Issued, 0)!='1' and b.Candidate_Id=a.Id and Name like '{0}%'", Name);
        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);
        return strResult;
    }

    [WebMethod]
    public static string GetCandidateName()
    {
        string strResult = string.Empty;
        System.Data.DataTable  dt = new System.Data.DataTable ();
        string qry = string.Empty;
        OperationClass operation = new OperationClass();

        qry = string.Format(@"select a.Id,a.Post,a.Name,isnull(convert(varchar,a.Interview_Date,103),'')Interview_Date
,a.Email  from tbl_HRInterviewMaster a , tbl_HRofferlatter b where ISNULL(b.AppointmentLetter_Issued, 0)!='1' and b.Candidate_Id=a.Id and a.AppointmentMOde like 'VISITING FACULTY%';");
        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);
        return strResult;
    }

    [WebMethod]
    public static string UpdateAppointmentLetter()
    {
        string strResult = string.Empty;
        System.Data.DataTable  dt = new System.Data.DataTable ();
        string qry = string.Empty;
        OperationClass operation = new OperationClass();

        qry = string.Format(@"select a.Id,a.Post,a.Name,isnull(convert(varchar,a.Interview_Date,103),'')Interview_Date
,a.Email  from tbl_HRInterviewMaster a , tbl_HRofferlatter b where b.Candidate_Id=a.Id and a.AppointmentMOde like 'VISITING FACULTY%';");
        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);

        return strResult;
    }

    [WebMethod]
    public static string GetPostList()
    {
        string strResult = string.Empty;
        OperationClass operation = new OperationClass();
        System.Data.DataTable  dt = new System.Data.DataTable ();

       // string qry = string.Format(@"SELECT distinct Post FROM tbl_HRInterviewMaster where Post like 'VISITING%' ORDER BY Post;");
        string qry = string.Format(@"SELECT distinct Post FROM tbl_HRInterviewMaster where AppointmentMOde like 'VISITING%' ORDER BY Post;");
        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);

        return strResult;
    }


    [WebMethod]
    public static string DisplayByPostInfo(string Post)
    {
        string strResult = string.Empty;
        string PostCondition = string.Empty;
        OperationClass operation = new OperationClass();
        System.Data.DataTable  dt = new System.Data.DataTable ();
        if (Post == "YYY" || Post == "yyy")
        {
            PostCondition = string.Format("SELECT distinct Post,Name,ISNULL(CONVERT(varchar,Interview_Date,103),'')Interview_Date,Email FROM tbl_HRInterviewMaster");
        }
        else
        {
            PostCondition = string.Format("SELECT Post,Name,ISNULL(CONVERT(varchar,Interview_Date,103),'')Interview_Date,Email FROM tbl_HRInterviewMaster where Post like '{0}%'", Post);
        }

        //string qry = string.Format(@"SELECT distinct Post,Name,ISNULL(CONVERT(varchar,Interview_Date,103),'')Interview_Date,Email FROM tbl_HRInterviewMaster where {0} and Post like '{0}%'",
        //    Post, PostCondition);

        dt = operation.GetTable4Command(PostCondition);
        strResult = operation.ConvertDataTableTojSonString(dt);
        return strResult;
    }
}