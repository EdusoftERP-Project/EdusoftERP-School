//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Web;
//using System.Web.UI;
//using System.Web.UI.WebControls;
//using System.Configuration;
//using System.Security;
//using System.Web.Services;
//using System.Data;
//using System.Data.SqlClient;
//using System.IO;
//using System.Text;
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
using System.Globalization;
using System.IO;
using System.Text;

public partial class Document_BonafiedReport : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        
        if (Session["UserName"] == null)
        {
            Response.Redirect("~/frmlogin.aspx", false);
            return;
        }
        if (Session["Acadmicyear"] == null)
        {
            Response.Redirect("~/Master/CompanyMaster.aspx", false);
            return;
        }
        if (Session["Sname"] == null)
        {
            Response.Redirect("~/Master/OrganisationMaster.aspx", false);
            return;
        }
    }
    [WebMethod]
    public static List<BusinessEntities> getlist(List<string> ilist)
    {
        OperationClass operation = new OperationClass();
        List<BusinessEntities> ilist1 = new List<BusinessEntities>();
        DataTable dt = new DataTable();
        string condtion = "",condtion1="";
        DateTime datestart = new DateTime();
        DateTime dateend = new DateTime();
       
        if (ilist[4] != "" && ilist[5] != "")
        {

            datestart = DateTime.ParseExact(ilist[4], "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
            ilist[4] = datestart.ToString("MM/dd/yyyy");
            condtion += condtion + " and  DATEDIFF(d,convert(date,C.created_on,101),'" + ilist[4] + "')<=0";
            dateend = DateTime.ParseExact(ilist[5], "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
            ilist[5] = dateend.ToString("MM/dd/yyyy");
            condtion += " and  DATEDIFF(d,convert(date,C.created_on,101),'" + ilist[5] + "')>=0";
           // orderClause = " order by aconvert(varchar,a.Admission_Date,103) asc";
        }
        if (ilist[0] != "" && ilist[0] != "YYY" && ilist[0] != "0" && ilist[0] != "-1")
        {

            
            condtion += " AND b.Batch_Code='" + ilist[0] + "'";
             
            // orderClause = " order by aconvert(varchar,a.Admission_Date,103) asc";
        }
        if (ilist[1] != "" && ilist[1] != "YYY" && ilist[1] != "0")
        {

            
            condtion += " AND b.Class_name='" + ilist[1] + "'";
           
            // orderClause = " order by aconvert(varchar,a.Admission_Date,103) asc";
        }
          if (ilist[2] != "" && ilist[2] != "YYY" && ilist[2].ToLower() != "select")
        {

            
            condtion += " AND  b.Division='" + ilist[2] + "'";
            
            // orderClause = " order by aconvert(varchar,a.Admission_Date,103) asc";
        }
        try
        {
            List<BusinessEntities> sectionBatchList = OperationClass.CheckSectionBatchmaster(Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(HttpContext.Current.Session["UserID"]));
            List<string> batchCodes = sectionBatchList.Select(x => x.BatchCode).Where(code1 => !string.IsNullOrWhiteSpace(code1)).ToList();
            string BatchCodeList = "'" + string.Join("','", batchCodes) + "'";
            dt = operation.GetTable4Command(string.Format(@" select  CONVERT (varchar(10),c.created_on,103)[date],c.bonafied_type_name,a.name+' '+a.father_name+' '+a.surname as[NAME], c.studentCode,b.Batch_Code,b.Class_name,b.Division,b.Roll_Number,d.acadmicyear,c.bonafied_Reason
 ,bonNo from tblstudentmaster a, tbladmissionfeemaster b, tblbonafieddetails c,tblcompanymaster d
   where 
    a.Student_Code=c.studentCode
   and c.studentCode=b.applicant_type
    and b.acadmic_year=c.acadmic_year and d.CompanyCode=c.acadmic_year
    and b.applicant_type!='new'
    and c.acadmic_year={0} 
    and b.batch_code in ({1})
and b.batch_code=iif('{2}' in('0','select','yyy','1'),b.batch_code,'{2}')
	and b.Class_name=iif('{3}' in('0','select','yyy','1'),b.Class_name,'{3}')
	and b.Division=iif('{4}' in('0','select','yyy','1'),b.Division,'{4}')
order by bonNo
", Convert.ToInt32(HttpContext.Current.Session["Year"]),BatchCodeList, ilist[0], ilist[1], ilist[2]));


            HttpContext.Current.Session["dtreport"] = dt;
            HttpContext.Current.Session["Batch"] = Convert.ToString(ilist[0].Trim().ToUpper());
            HttpContext.Current.Session["Radiovalue"] = Convert.ToString(ilist[3].Trim());
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    BusinessEntities buss = new BusinessEntities();
                    buss.Name = Convert.ToString(dr["Name"]);
                    buss.Code = Convert.ToString(dr["studentCode"]);
                    buss.BatchCode = Convert.ToString(dr["Batch_Code"]);
                    buss.ClassFor = Convert.ToString(dr["Class_name"]) + "/" + Convert.ToString(dr["Division"]);
                   
                   
                    buss.RollNumber = Convert.ToInt32(dr["Roll_Number"]);
                    buss.GRNumber = Convert.ToString(dr["bonNo"]);
                    buss.Date = Convert.ToString(dr["date"]);
                    buss.Division = Convert.ToString(dr["bonafied_type_name"]);
                    buss.School = Convert.ToString(dr["bonafied_Reason"]);
                    buss.subject1 = Convert.ToString(dr["acadmicyear"]);
                    ilist1.Add(buss);
                }
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return ilist1;
    }
    [WebMethod]
    public static string viewstudentdetails()
    {
        string FileName = "BONAFIED REPORT";
        string file = "";

        int cols = 0;
        DataTable dtvalue = (DataTable)HttpContext.Current.Session["dtreport"];
        string radioval = Convert.ToString(HttpContext.Current.Session["Radiovalue"]);
        string Batch = Convert.ToString(HttpContext.Current.Session["Batch"]);
        string standard = "";
        if (Batch == "1")
        {
            standard = "All";
        }
        else
        {
            standard = Batch;
        }
        //if (radioval == "1")
        //{
        //    file = "LC REQUEST REPORT";
        //}
        //else
        //{
        //    file = "LC ISSUE REPORT";
        //}
        int year = Convert.ToInt32(HttpContext.Current.Session["acad"]);
        StringBuilder sb = new StringBuilder();
        OperationClass operation = new OperationClass();
        int i = 0;
        try
        {
            sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            sb.Append("<font style='font-size:10.0pt; font-family:Calibri;'>");
            sb.Append("<BR><BR><BR>");
            sb.Append("<center><Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; background:white; width:80%'> <TR style='border:1px solid black;'>");
            Int32 columncount = dtvalue.Columns.Count - 3;
            int b = 0, g = 0, total = 0, totalbg = 0;
            if (dtvalue.Rows.Count <= 65536)
            {
                sb.Append("<TD style='border:1px solid black;' colspan='" + columncount + 1 + "'>");

                DataTable dtCollege = operation.GetTable4Command(string.Format("select upper(CompanyName) CompanyName,Address,acadmicyear from tblcompanymaster where isselected=1", Convert.ToInt32(year)));

                sb.Append("<div align='center' style='colour:#ffffff; border:1px solid black;'><font size='5px'><b>" + dtCollege.Rows[0]["CompanyName"] + "</b></font></div>");

                sb.Append("<div align='center' style='width:100%; color:black; border:1px solid black;'><font size='2px'>" + dtCollege.Rows[0]["Address"] + "</font></div>");
                sb.Append("<div align='center' style='width:100%; color:black; border:1px solid black;'><font size='2px'>&emsp;&emsp;</font></div>");
                if (radioval == "1")
                {
                    sb.Append("<div align='center' style='width:100%; color:black; border:1px solid black;'><font size='3px'><b>BONAFIED REQUEST LIST</b></font></div>");
                }
                else if (radioval == "2")
                {
                    sb.Append("<div align='center' style='width:100%; color:black; border:1px solid black;'><font size='3px'><b>BONAFIED ISSUE LIST</b></font></div>");
                }
                else
                {
                    sb.Append("<div align='center' style='width:100%; color:black; border:1px solid black;'><font size='3px'><b>BONAFIED LIST</b></font></div>");
                }
                //sb.Append("<div align='center' style='width:100%; color:black; border:1px solid black;'><font size='3px'><b>Information of Total Students</b></font></div>");

                sb.Append("</td></TR>");
                sb.Append("<div><tr><td colspan='8'><span><table border='0' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; background:white; width:100%'><td align='left'><b>&emsp;Standard:&emsp;" + Convert.ToString(standard) + "</b></td><td align='right'><b>Academic Year:&emsp;" + dtCollege.Rows[0]["acadmicyear"] + "&emsp;</b></td></table></span></td></tr></div>");
                //sb.Append("<tr>");
                //for (Int32 z = 0; z <= columncount; z++)
                //{
                //    sb.Append("<Td style='border:1px solid black;'>");
                //    sb.Append("<B>");
                //    sb.Append(dtvalue.Columns[z].ColumnName);
                //    sb.Append("</B>");
                //    sb.Append("</Td>");
                //}
                sb.Append("<tr>");
                sb.Append("<Td style='width:15px;' align='center'><B>Sr No</B></Td>");
                sb.Append("<Td style='width:15px;' align='center'><B>Student Code</B></Td>");
                sb.Append("<Td style='width:15px;' align='center'><B>Date</B></Td>");
                sb.Append("<Td style='width:18%;'><B>Name</B></Td>");
                sb.Append("<Td style='width:10px;' align='center'><B>Standard</B></Td>");
                sb.Append("<Td style='width:10px;' align='center'><B>Division</B></Td>");
                sb.Append("<Td style='width:10px;' align='center'><B>RollNo</B></Td>");
                sb.Append("</TR>");
                if (dtvalue.Rows.Count > 0)
                {
                    foreach (DataRow dr in dtvalue.Rows)
                    {
                        i++;
                        sb.Append("<tr>");
                        sb.Append("<Td style='width:15px;' align='center'>" + i + "</Td>");
                        sb.Append("<Td style='width:15px;' align='center'>" + dr["studentCode"] + "</Td>");
                        sb.Append("<Td style='width:15px;' align='center'>" + dr["date"] + "</Td>");
                        sb.Append("<Td style='width:25%;'>" + dr["Name"] + "</Td>");
                        sb.Append("<Td style='width:10px;' align='center'>" + dr["Class_name"] + "</Td>");
                       sb.Append("<Td style='width:10px;' align='center'>" + dr["Division"] + "</Td>");
                        sb.Append("<Td style='width:10px;' align='center'>" + dr["Roll_number"] + "</Td>");
                        sb.Append("</TR>");
                    }
                }
                // Total = Totalpaid;
                sb.Append("<TR><td colspan='6' style='border:1px solid black; text-align:center;'>");
                sb.Append("<font style='font-size:10.0pt; font-family:Times New Roman; text-align='center'>Total Student</font> </td>");
                sb.Append("<td style='border:1px solid black; text-align:center;'>" + Convert.ToInt32(i) + "</font> </td></tr>");
                sb.Append("</Table></center>");
                sb.Append("</font>");
                if (!Directory.Exists(HttpContext.Current.Server.MapPath("../reportfiles/" + HttpContext.Current.Session["UserName"] + "/")))
                    Directory.CreateDirectory(HttpContext.Current.Server.MapPath("../reportfiles/" + HttpContext.Current.Session["UserName"] + "/"));

                FileInfo ff = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/" + HttpContext.Current.Session["UserName"] + "/" + FileName + ".html"));
                if (ff.Exists)
                    ff.Delete();
                StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + FileName + ".html", false);
                StreamWriter sw1 = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]) + "/" + FileName + ".html", false);
                sw.WriteLine(sb);
                sw.Close();

                sw1.WriteLine(sb);
                sw1.Close();
                sb = null;
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return FileName + ".html";

    }
    [WebMethod]
    public static void createhtml(string dtsb, string FileName, string HearderName)
    {
        try
        {
            OperationClass operation = new OperationClass();
            StringBuilder sb = new StringBuilder();
            sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            sb.Append("<font style='font-size:11.0pt; font-family:Calibri;'>");
            sb.Append("<BR><BR><BR>");
            sb.Append("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:11.0pt; font-family:Calibri; background:white; margin:0px auto;'> <TR>");
            string SchoolName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");
            string Address = operation.ExecuteScalar4Command("select upper(Address) from tblcompanymaster where Isselected=1");
            sb.Append("<div align='center' style='width:100%; font-size:21px; font-weight:bold; font-family:book-antiqua;'>" + SchoolName + "</div>");
            sb.Append("<div align='center' style='width:100%; font-size:15px; font-weight:bold; font-family:book-antiqua;'>" + Address + "</div>");
            sb.Append("<div align='center' style='width:100%;font-weight:bold; font-family:book-antiqua; color:red'><font size='3px'>" + HearderName + " : " + DateTime.Now.ToString("dd/MM/yyyy") + "</font></div>");
            sb.Append("<tr>");
            sb.Append(dtsb);
            sb.Append("</tr>");
            sb.Append("</Table>");
            sb.Append("</font>");

            if (!Directory.Exists(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"])))
                Directory.CreateDirectory(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]));

            FileInfo ff = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]) + "/" + FileName + ".xls");
            FileInfo ff1 = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/") + FileName + ".html");
            if (ff.Exists)
                ff.Delete();
            if (ff1.Exists)
                ff1.Delete();

            //StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]) + "/" + FileName + ".xls", false);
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
    }
}