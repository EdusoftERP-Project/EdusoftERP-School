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
public partial class Document_PassandPromoted : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        //if (Session["UserName"] == null)
        //{
        //    Response.Redirect("~/frmlogin.aspx", false);
        //    return;
        //}
        //if (Session["Acadmicyear"] == null)
        //{
        //    Response.Redirect("~/Master/CompanyMaster.aspx", false);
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
    public static string getoflastsemester(string batch, string std, string division)
    {
        OperationClass op = new OperationClass();
        DataTable dt = new DataTable();
        string str = "";
        string condition = "";
        if (batch.ToUpper() != "SELECT" && batch != "0")
        {
            if (batch.ToUpper() != "YYY")
            {
                condition = "and Batch_Code='" + batch + "'";
            }
        }
        if (std != "" && std != "0" && std.ToLower() != "select")
        {
            condition += " and class_id=ltrim(rtrim('" + std + "'))";
        }
        if (division != "" && division != "0" && division != "null" && division.ToLower() != "select")
        {
            condition += " and lower(division)='" + division + "'";
        }
        try
        {
            str = op.ExecuteScalar4Command(string.Format(@"select semester from tblstudentMarksDetails
where Acadmic_year={0} and semester=2 {1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), condition));
        }
        catch (Exception ex)
        {
            return null;
        }
        return str;
    }

    [WebMethod]
    public static List<BusinessEntities> getdetials(string batch, string std, string division)
    {
        OperationClass op = new OperationClass();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        DataTable dt = new DataTable();
        DataTable dtmain = new DataTable();
        Document_PassandPromoted ps = new Document_PassandPromoted();
       // DataRow row = dtmain.NewRow();
        string str = "";
        decimal min = 0;
        decimal max = 0;
        string minmax = "";
        string condition = "";
        string minmarks = "";
        string maxmarks = "";
        if (batch.ToUpper() != "SELECT" && batch != "0")
        {
            if (batch.ToUpper() != "YYY")
            {
                condition = "and a.Batch_Code='" + batch + "'";
            }
        }
        if (std != "" && std != "0" && std.ToLower() != "select")
        {
            condition += " and a.class_name=ltrim(rtrim('" + std + "'))";
        }
        if (division != "" && division != "0" && division != "null" && division.ToLower() != "select")
        {
            condition += " and lower(a.division)='" + division + "'";
        }
        try
        {
            str = string.Format(@"select a.roll_number,  a.GR_Number,(a.Name+' '+a.Father_Name+' '+a.Surname)Name,convert(varchar,birth_date,103)AS 'Birth Date'  ,applicant_type 'Student Code',a.Class_name,a.division,batch_code,Roman_Keyword
from tbladmissionfeemaster a,tblstudentmaster d ,tblclassmaster c 
where a.Batch_Code=c.BatchCode and a.class_name=c.class_name  and isnull(iscancelled,0)=0  and a.acadmic_year=c.acadmic_year and
a.division=c.division  and a.Applicant_type=CONVERT(varchar,student_code) and a.acadmic_year={0}
{1} order by  roll_number", Convert.ToInt32(HttpContext.Current.Session["Year"]), condition);
            dt = op.GetTable4Command(str);
            if (dt.Rows.Count > 0)
            {

                dtmain.Columns.AddRange(new DataColumn[]{
                
                new DataColumn("GR Number"),
                new DataColumn("Name"),
                new DataColumn("Birth Date"),
                new DataColumn("Student Code"),
                new DataColumn ("Standard"),
                new DataColumn("Division"),
                new DataColumn("Batch"),
                new DataColumn("Grade"),
                new DataColumn("Roll Number"),
                });
               
                    foreach (DataRow dr in dt.Rows)
                    {
                        DataRow row = dtmain.NewRow();

                        row[0] = dr["Gr_Number"];
                        row[1] = dr["Name"];
                        row[2] = dr["Birth Date"];
                        row[3] = dr["Student Code"];
                        row[4] = dr["Roman_Keyword"];
                        row[5] = dr["division"];
                        row[6] = dr["batch_code"];



                        minmarks = op.ExecuteScalar4Command(string.Format(@"select isnull(sum( convert(int,replace(Marks ,'NAA',' '))),0)
from tblstudentMarksDetails where class_id=ltrim(rtrim('{0}'))  and division='{1}'  and StudentCode={2} and acadmic_year={3} and semester=2", dr["Class_name"], dr["division"], dr["Student Code"], Convert.ToInt32(HttpContext.Current.Session["Year"])));

                        maxmarks = op.ExecuteScalar4Command(string.Format(@" select sum(isnull(convert(int,replace(MaxMarks,'NAA','')),0)) from tblcoursemaster 
                                                 where class_name=ltrim(rtrim('{0}')) and acadmic_year={1} and semester=2", dr["Class_name"], Convert.ToInt32(HttpContext.Current.Session["Year"])));
                        min = Convert.ToDecimal(minmarks);
                        max = Convert.ToDecimal(maxmarks);
                        minmax = Getgradeandpoints(min, max, 0);
                        row[7] = minmax;
                        row[8] = dr["roll_number"];


                        if (Convert.ToString(row[7]) != "E1" && Convert.ToString(row[7]) != "E2")
                            dtmain.Rows.Add(row);
                    }
                
            }
            HttpContext.Current.Session["pass"] = dtmain.DefaultView.ToTable(true, "Roll Number", "GR Number", "Name", "Birth Date", "Standard", "Division");
           // DataTable dt1 = (DataTable)HttpContext.Current.Session["pass"];

            foreach (DataRow rr in dtmain.Rows)
            {
                BusinessEntities bs = new BusinessEntities();
                bs.RollNumber = Convert.ToInt32(rr["Roll Number"]);
                bs.GRNumber = Convert.ToString(rr["GR Number"]);
                bs.Name = Convert.ToString(rr["Name"]);
                bs.BirthDate = Convert.ToString(rr["Birth Date"]);
                ilist.Add(bs);
            }

           
        }
        catch (Exception ex)
        {
            return null;
        }
        return ilist;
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
    public static string View()
    {

        try
        {
            Document_PassandPromoted ps = new Document_PassandPromoted();
            DataTable dt1 = (DataTable)HttpContext.Current.Session["pass"];
            ps.CreatePassedList(dt1, "PassedAndPromotedList", "Passed And Promoted List", 0);

        }
        catch (Exception ex)
        {
            throw;
        }
        return "success";
    }

    public void  CreatePassedList(DataTable dt, string FileName, string HearderName, Int32 MinusColumn)
    {
        try
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            sb.Append("<font style='font-size:11.0pt; font-family:Calibri;'>");
            sb.Append("<BR><BR><BR>");
            int count = 1;
            Int32 columncount = dt.Columns.Count - MinusColumn;
            sb.Append("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:11.0pt; font-family:Calibri; background:white;'> <TR>");
            if (dt.Rows.Count <= 65536)
            {
                sb.Append("<TD colspan='" + (dt.Columns.Count-1) + "'>");
                OperationClass operation = new OperationClass();
                string SchoolName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");
                string acadmic = operation.ExecuteScalar4Command("select  acadmicyear from tblcompanymaster where Isselected=1");
                sb.Append("<div align='center' style='width:1000px;'><font size='4px'>" + SchoolName + "</font></div>");
                sb.Append("<div align='center' style='width:1000px;'><font size='3px'>PASSED AND PROMOTED LIST " + acadmic + "</font></div>");
                string std = "";

                if (Convert.ToString(dt.Rows[0]["Standard"]).ToUpper() == "NR")
                {
                    std = "JR";
                }
                else if (Convert.ToString(dt.Rows[0]["Standard"]).ToUpper() == "JR")
                {
                    std = "SR";
                }
                else if (Convert.ToString(dt.Rows[0]["Standard"]).ToUpper() == "SR")
                {
                    std = "I";
                }
                else if (Convert.ToString(dt.Rows[0]["Standard"]).ToUpper() == "I")
                {
                    std = "II";
                }
                else if (Convert.ToString(dt.Rows[0]["Standard"]).ToUpper() == "II")
                {
                    std = "III";
                }
                else if (Convert.ToString(dt.Rows[0]["Standard"]).ToUpper() == "III")
                {
                    std = "IV";
                }
                else if (Convert.ToString(dt.Rows[0]["Standard"]).ToUpper() == "IV")
                {
                    std = "V";
                }
                else if (Convert.ToString(dt.Rows[0]["Standard"]).ToUpper() == "V")
                {
                    std = "VI";
                }
                else if (Convert.ToString(dt.Rows[0]["Standard"]).ToUpper() == "VI")
                {
                    std = "VII";
                }
                else if (Convert.ToString(dt.Rows[0]["Standard"]).ToUpper() == "VII")
                {
                    std = "VIII";
                }
                else if (Convert.ToString(dt.Rows[0]["Standard"]).ToUpper() == "VIII")
                {
                    std = "IX";
                }
                else if (Convert.ToString(dt.Rows[0]["Standard"]).ToUpper() == "IX")
                {
                    std = "X";
                }
              
                sb.Append("<div align='center' style='width:1000px;'><font size='3px'>STD:-&nbsp" + Convert.ToString(dt.Rows[0]["Standard"]) + "&nbsp;DIV.&nbsp;" + Convert.ToString(dt.Rows[0]["Division"]) + "&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;STD:-&nbsp" + std + "&nbsp;DIV.&nbsp;" + Convert.ToString(dt.Rows[0]["Division"]) + "</font></div>");

            
                sb.Append("</td></TR>");
                //sb.Append("<tr>");
                //sb.Append("<TD align='left'>STD:-&nbsp" + Convert.ToString(dt.Rows[0]["Standard"]) + "&nbsp;DIV.&nbsp;" + Convert.ToString(dt.Rows[0]["Division"]) + "</TD>");
                //sb.Append("<TD align='right'>STD:-&nbsp" + std + "&nbsp;DIV.&nbsp;" + Convert.ToString(dt.Rows[0]["Division"]) + "</TD>");
                //sb.Append("</tr>");
                sb.Append("<TR>");
                sb.Append("<td align='center'>Sr. No.</td>");
                for (Int32 z = 0; z < columncount-2; z++)
                {

                    sb.Append("<Td align='center'>");
                    sb.Append("<B>");
                    sb.Append(dt.Columns[z].ColumnName);
                    sb.Append("</B>");
                    sb.Append("</Td>");
                }
                sb.Append("</TR>");
                //Get DataTable Column's Row 
                foreach (DataRow row in dt.Rows)
                {
                    sb.Append("<TR>");
                    sb.Append("<td align='center'>" + count + "</td>");
                    for (int i = 0; i <= columncount - 3; i++)
                    {
                
                        sb.Append("<td align='left'>");
                        sb.Append(row[i]);
                        sb.Append("</td>");
                  
                    }
                    count++;
                    sb.Append("</TR>");
                }
            }

            sb.Append("<TR>");
            sb.Append("</TR>");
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
        catch (Exception ex)
        {

        }
  
    }
    }
