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
using System.Data;
using System.Collections.Generic;
using System;
public partial class Document_SubjectwiseHSCResult : System.Web.UI.Page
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
    public static List<BusinessEntities> GetHSCDetails(string Standard, string Division, string BatchCode)
    {
        OperationClass operation = new OperationClass(); DataTable dtaclo = new DataTable();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        try
        {
            string Statement = "", Condition1 = "", Condition = "";
            //   if (Division != "Select" && BatchCode != "0")
            //{  
            //    if (BatchCode.ToLower() != "yyy")
            //    {
            //        Condition = " and a.Division = '" + Division + "'";
            //    }
            //}

            if (Standard.ToLower() != "select" && Standard != "0")
            {
                Condition += " and class_name='" + Standard + "'";
                Condition1 += " and f.class_name='" + Standard + "'";
            }
            if (Division.ToLower() != "select" && Division != "0")
            {
                Condition += " and Division='" + Division + "'";
                Condition1 += " and f.Division='" + Division + "'";
            }
            if (Division != "Select" && Division != "0")
            {
                if (Division == "YYY")
                {
                    Statement = string.Format(@"Select Acadmic_year,student_code,roll_no,class_name,division,student_name,English,Hindi,Marathi,
Maths,ITC,Science,SocialScience1,SocialScience2,SocialServices,outof,Total from tblhscmarksentry where acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["year"]),Condition);

                }
                else
                {
                    Statement = string.Format(@"Select Acadmic_year,student_code,roll_no,class_name,division,student_name,English,Hindi,Marathi,
Maths,ITC,Science,SocialScience1,SocialScience2,SocialServices,outof,Total from tblhscmarksentry where  acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["year"]),Condition);
                }
            }


            DataTable dt = operation.GetTable4Command(Statement);
            HttpContext.Current.Session["print"] = dt;
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {

                    BusinessEntities business = new BusinessEntities();


                    business.StudentCode = Convert.ToString(row["student_code"]);
                    business.RollNumber = Convert.ToInt32(row["roll_no"]);
                    business.Name = Convert.ToString(row["student_name"]);

                    business.subject1 = Convert.ToString(row["English"]);
                    business.subject2 = Convert.ToString(row["Hindi"]);
                    business.subject3 = Convert.ToString(row["Marathi"]);
                    business.subject4 = Convert.ToString(row["Maths"]);
                    business.subject5 = Convert.ToString(row["ITC"]);
                    business.subject6 = Convert.ToString(row["Science"]);
                    business.subject7 = Convert.ToString(row["SocialScience1"]);
                    business.subject8 = Convert.ToString(row["SocialScience2"]);
                    business.subject9 = Convert.ToString(row["SocialServices"]);
                    business.subject10 = Convert.ToString(row["Total"]);

                    ilist.Add(business);
                }



            }
        }
        catch (Exception es)
        {

        }
        return ilist;
    }

    [WebMethod]
    public static string CreateMarksListinHtml()
    {
        string strmsg = "Error";
        try
        {
            OperationClass operation = new OperationClass();

            DataTable dt1 = (DataTable)HttpContext.Current.Session["print"];
            CreateHTMLFileStudent(dt1, "StudentsList1", "Student Marks list(Subject Wise)");
        }
        catch (Exception ex)
        {
            return null;
        }
        return strmsg;
    }



    public static string CreateHTMLFileStudent(DataTable dt1, string FileName, string HeaderName)
    {

        try
        {
            StringBuilder sb = new StringBuilder();
            // string date1 = (string)HttpContext.Current.Session["date"];
            sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            sb.Append("<font style='font-size:11.0pt; font-family:Calibri;'>");
            sb.Append("<BR><BR><BR>");
            Int32 columncount = dt1.Columns.Count;
            sb.Append("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:11.0pt; font-family:Calibri; background:white;'> <TR>");
            if (dt1.Rows.Count <= 65536)
            {
                sb.Append("<TD colspan='" + dt1.Columns.Count + "'>");
                OperationClass operation = new OperationClass();
                string SchoolName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");
                sb.Append("<div align='center' style='width:1200px;'><font size='4px'>" + SchoolName + "</font></div>");
                sb.Append("<div align='center' style='width:1200px;'><font size='3px'>" + HeaderName + "</font></div>");
                sb.Append("<div align='center' style='width:1200px;'><font size='3px'>For Standard:" +dt1.Rows[0]["class_name"]+ "</font></div>");

             
                sb.Append("</td></TR><TR>");
             
                for (Int32 z = 0; z < columncount; z++)
                {
                   
                       
                    sb.Append("<Td align='center'>");
                    sb.Append("<B>");
                    sb.Append(dt1.Columns[z].ColumnName);
                    sb.Append("</B>");
                    sb.Append("</Td>");
                }
                sb.Append("</TR>");
                // Get DataTable Column's Row 
                foreach (DataRow row in dt1.Rows)
                {
                    //Write in new row 
                    sb.Append("<TR style='border:1px solid black;'>");
                    for (int i = 0; i <= columncount - 1; i++)
                    {
                        sb.Append("<Td style='border:1px solid black;'>");
                        sb.Append(row[i].ToString());
                        sb.Append("</Td>");
                    }
                    sb.Append("</TR>");
                }
            }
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
        return FileName + ".html";
    }


    [WebMethod]
    public static List<BusinessEntities> getstandard(string section)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            string selectstatment = string.Format(@"select distinct Class_Name from tblclassmaster where batchcode='{0}' and acadmic_year={1} and class_name like '12%'", section, Convert.ToInt32(HttpContext.Current.Session["Year"]));

            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                {
                    BusinessEntities business = new BusinessEntities();

                    business.strClass = Convert.ToString(rows["Class_Name"]).ToUpper();
                    //business.Class = Convert.ToInt32(rows["class_id"]);
                    //business.Division = Convert.ToString(rows["division"]).ToUpper();
                    //business.BatchCode = Convert.ToString(rows["batchcode"]).ToUpper();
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
    public static List<BusinessEntities> GetDivision(string standard)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            string selectstatment = string.Format(@"select distinct batchcode,Class_Name,division,class_id from tblclassmaster where Class_Name='{0}' and acadmic_year={1}", standard, Convert.ToInt32(HttpContext.Current.Session["Year"]));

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
}