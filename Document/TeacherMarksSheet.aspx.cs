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
using System.Text;
using System.IO;

public partial class Entry_PrimaryMarksEntry : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            OperationClass opration = new OperationClass();
            HttpContext.Current.Session["Subject"] = null;
            HttpContext.Current.Session["Year"] = null;
            HttpContext.Current.Session["UserID"] = null;
            HttpContext.Current.Session["Name"] = null;
            if (Request.QueryString["Section"] != null && Request.QueryString["StudentCode"] != null && Request.QueryString["Standard"] != null && Request.QueryString["Division"] != null &&
                Request.QueryString["Semester"] != null && Request.QueryString["Subject"] != null && Request.QueryString["Year"] != null && Request.QueryString["UserID"] != null)
            {
                Session["Section"] = Request.QueryString["Section"].ToString();
                Session["StudentCode"] = Request.QueryString["StudentCode"].ToString();
                Session["Standard"] = Request.QueryString["Standard"].ToString();
                Session["Division"] = Request.QueryString["Division"].ToString();
                Session["Semester"] = Request.QueryString["Semester"].ToString();
                Session["Subject"] = Request.QueryString["Subject"].ToString();               
                HttpContext.Current.Session["Subject"] = Request.QueryString["Subject"].ToString();
                HttpContext.Current.Session["Year"] = Request.QueryString["Year"].ToString();

                string Userid = string.Format(@"select distinct Staff_ID,name from tbl_hrstaffnew where staffuser='{0}' and acadmic_year={1}",
Request.QueryString["UserID"].ToString(), Request.QueryString["Year"].ToString());
                DataTable dt1 = opration.GetTable4Command(Userid);
                HttpContext.Current.Session["UserID"] = dt1.Rows[0]["Staff_ID"];
                HttpContext.Current.Session["Name"] = dt1.Rows[0]["name"];

                string selectstatment = string.Format(@"select distinct subjectCode from tblcoursemaster 
where class_name='{0}' and semester={1} and acadmic_year={2} and BatchCode='{3}' and Title like'%{4}%'",
Request.QueryString["Standard"].ToString(), Request.QueryString["Semester"].ToString(), Convert.ToInt32(HttpContext.Current.Session["Year"]), Request.QueryString["Section"].ToString(), Request.QueryString["Subject"].ToString());
                DataTable dt = opration.GetTable4Command(selectstatment);
                Session["subjectCodeid"] = dt.Rows[0]["subjectCode"];
            }
            else
            {
                HttpCookie myCookie = Request.Cookies["myCookie"];
                if (myCookie == null)
                {
                    Response.Redirect("~/frmlogin.aspx", false);
                    return;
                }
                if (!string.IsNullOrEmpty(myCookie.Values["UName"]))
                {
                    string UName = myCookie.Values["UName"].ToString();
                    string Ay = myCookie.Values["AC"].ToString();
                    string UI = myCookie.Values["UI"].ToString();
                    string Yr = myCookie.Values["Year"].ToString();
                    string tr = myCookie.Values["trust"].ToString();
                    string Ac = myCookie.Values["Access"].ToString();
                    string sn = myCookie.Values["Sname"].ToString();
                    string Name = myCookie.Values["Name"].ToString();
                    string GroupID = myCookie["GroupID"].ToString();
                    string GroupName = myCookie["GroupName"].ToString();


                    HttpContext.Current.Session["UserName"] = UName;
                    HttpContext.Current.Session["acadmicyear"] = Ay;
                    HttpContext.Current.Session["Year"] = Yr;
                    HttpContext.Current.Session["UserID"] = UI;
                    HttpContext.Current.Session["trust"] = tr;
                    HttpContext.Current.Session["Access"] = Ac;
                    HttpContext.Current.Session["Sname"] = sn;
                    HttpContext.Current.Session["Name"] = Name;
                }
            }
        }
    }
    [WebMethod]
    public static List<BusinessEntities> getdata(string ClassID, Int32 Semester, string SubjectCode, string Division, string studentcode, string Subject ,string Semestername)
    {
        string strResult = string.Empty;
        OperationClass operation = new OperationClass();
        System.Data.DataTable dt = new System.Data.DataTable();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        BusinessEntities bussinesss = new BusinessEntities();
        int test_count=0;

        try
        {
            string con = "";
            if (studentcode.ToUpper() != "YYY")
            {
                con = "and a.Applicant_type='" + studentcode + "'";
            }
            string s1 = "", s2 = "", s3 = "", s4 = "", s5 = "", finalquery = "";
            string qry = "";

            string sql1 = string.Format(@"select DISTINCT a.test_name[Name],a.id[ID],b.MaxMarks  from tbl_test_type a ,  tblcoursemaster b
where a.acadmic_year={4} and a.acadmic_year=b.acadmic_year
and b.class_name='{0}'
and b.Semester={1}
 and maxmarks!='naa' 
 and subjectCode= {2} 
 and a.id=b.exam
and a.class_id COLLATE DATABASE_DEFAULT =b.class_name ", ClassID, Semester, SubjectCode, Division, Convert.ToInt32(HttpContext.Current.Session["Year"]));
            DataTable dt_exam_id = operation.GetTable4Command(sql1);

            test_count = dt_exam_id.Rows.Count;

            s1 += string.Format(@"select * from (select Roll_Number,Applicant_type [student code],NAME ");
            s3 += string.Format(@")as final where [student code]!='new'{0} order by Roll_Number  ", "");

            s2 += string.Format(@"  from (select  b.Name+' ' + b.Father_Name +' '+b.Surname AS NAME, a.Applicant_type, a.Roll_Number
from tbladmissionfeemaster  a,tblstudentmaster b where a.acadmic_year={4}   and a.Applicant_type!='new' and b.Student_Code=a.Applicant_type and a.IsCancelled !=1
and Class_Name='{0}' and division='{3}' {5}

) as xx

 




", ClassID, Semester, SubjectCode, Division, Convert.ToInt32(HttpContext.Current.Session["Year"]), con);

            if (dt_exam_id.Columns.Count > 0)
            {
                foreach (DataRow dr in dt_exam_id.Rows)
                {
                    s1 += ",[" + dr["NAME"] + "].[" + dr["NAME"] + "]";
                    s2 += string.Format(@"  left join 
(

select StudentCode ,Marks {0} from tblstudentmarksdetails where acadmic_year={6} and class_id='{2}'  and subjectcode={4} and semester='{3}' and exam='{1}'
) {0} 
on xx.Applicant_type={0}.StudentCode ", "[" + dr["NAME"] + "]", dr["ID"], ClassID, Semester, SubjectCode, Division, Convert.ToInt32(HttpContext.Current.Session["Year"]));
                }
            }


            finalquery = s1 + "  " + s2 + " " + s3;
            dt = operation.GetTable4Command(finalquery);
            int ColumnNo = dt.Columns.Count;
            string data = Convert.ToString(dt_exam_id.Rows[0]["maxmarks"]);
            strResult += ("<TR >");
            strResult += ("<Td  style='width:20px;' align='center'>");
            strResult += ("<B>Standard-");
            strResult += (ClassID.ToUpper()); 
            strResult += ("</B>");
            strResult += ("</Td>");
            strResult += ("<Td  style='width:20px;' align='center'>");
            strResult += ("<B>Division-");
            strResult += (Division.ToUpper());
            strResult += ("</B>");
            strResult += ("</Td>");
            strResult += ("<Td  style='width:20px;' align='center' >");
            strResult += ("<B>");
            strResult += (Semestername.ToUpper());
            strResult += ("</B>");
            strResult += ("</Td>");
            strResult += ("<Td  style='width:20px;' align='center' colspan='" + test_count + "'>");
            strResult += ("<B>");
           
            strResult += ("</B>");
            strResult += ("</Td>");
            strResult += ("<TR/ >");
            strResult += ("<TR >");
            for (int i = 0; i < ColumnNo; i++)
            {


                if (i == 0 || i == 1)
                {
                    strResult += ("<Td  style='width:20px;' align='center'>");
                    strResult += ("<B>");
                    strResult += (dt.Columns[i].ColumnName.ToUpper());
                    strResult += ("</B>");
                    strResult += ("</Td>");

                }
                else if (i == 2)
                {
                    strResult += ("<Td  style='width:300px;'align='center'>");
                    strResult += ("<B>");
                    strResult += (dt.Columns[i].ColumnName.ToUpper());
                    strResult += ("</B>");
                    strResult += ("</Td>");
                }
                else
                {
                    strResult += ("<Td  style='width:20px;'align='center'>");
                    strResult += ("<B>");
                    strResult += (dt.Columns[i].ColumnName.ToUpper());
                    strResult += ("/");
                    strResult += Convert.ToString(dt_exam_id.Rows[i - 3]["maxmarks"]);
                    strResult += ("</B>");
                    strResult += ("</Td>");
                }
            }
            strResult += ("</TR>");
            foreach (DataRow row in dt.Rows)
            {




                strResult += ("<TR>");
                for (int i = 0; i < ColumnNo; i++)
                {
                    if (i > 2)
                    {
                        strResult += ("<Td style='width:20px;'>  ");
                       /// strResult += "<input readonly onkeydown=fn_insertmarks(event,this.id,this.value," + Convert.ToString(dt_exam_id.Rows[i - 3]["maxmarks"]) + "," + Convert.ToString(dt_exam_id.Rows[i - 3]["ID"]) + "," + row[1].ToString() + "," + row[0].ToString() + ") class='standard_seq' name='standard_seq' style='width:100%;' id='" + row["student code"].ToString() + "_" + Convert.ToString(dt_exam_id.Rows[i - 3]["ID"]) + "' value='' >";
                  


                        strResult += ("</Td>");

                    }
                    else
                    {
                        strResult += ("<Td>");
                        strResult += (row[i].ToString());
                        strResult += ("</Td>");
                    }


                }
                strResult += ("</TR>");


            }

            bussinesss.Name = strResult;
            HttpContext.Current.Session["dtPending"] = strResult;
            ilist.Add(bussinesss);
           

        }
        catch { }
        Entry_PrimaryMarksEntry me = new Entry_PrimaryMarksEntry();
        me.CreatePaidfeeCompinhtml("Emptymarksheet", Subject, 0, test_count, Subject);
        
        return ilist;
    }

    public void CreatePaidfeeCompinhtml(string FileName, string HearderName, Int32 MinusColumn, int test_count, string Subject)
    {
        try
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            sb.Append("<font style='font-size:11px; font-family:Calibri;'>");
            sb.Append("<BR><BR><BR>");
          
            sb.Append("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:11px;width:80%; font-family:Calibri; background:white;'> <TR>");
            sb.Append("<TD colspan='" + (test_count+3)+ "'>");
                OperationClass operation = new OperationClass();
                string Address = operation.ExecuteScalar4Command("select upper(Address) from tblcompanymaster where Isselected=1");
                string SchoolName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");
                sb.Append("<div align='center' style='width:100%; font-size:15px; font-weight:bold; font-family:algerian;'>" + SchoolName + "</div>");
                sb.Append("<div align='center' style='width:100%; font-size:9.5px; font-weight:bold; font-family:calibri;'>" + Address + "</div>");
                sb.Append("<div align='center' style='width:100%;font-size:10.5px; font-weight:bold; font-family:calibri;'>" + HearderName + " :- " + DateTime.Today.ToString("MM/dd/yyyy") + "</div>");
                sb.Append("</td></TR>");
                sb.Append(Convert.ToString(HttpContext.Current.Session["dtPending"]));
               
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
    [WebMethod]
    public static List<BusinessEntities> GetSubjectType(string Semester, string BatchCode, string strclass)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
            OperationClass opration = new OperationClass();
        try
        {
            string selectstatment = string.Format(@"select distinct subjectCode,Title from tblcoursemaster 
where class_name='{0}' and semester={1} and acadmic_year={2} and BatchCode='{3}' and maxmarks!='naa'", strclass.Trim(), Semester, Convert.ToInt32(HttpContext.Current.Session["Year"]), BatchCode.Trim());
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
