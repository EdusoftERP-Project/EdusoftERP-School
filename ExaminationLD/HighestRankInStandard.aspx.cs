using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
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

public partial class Document_HighestRankInStandard : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {


        //create a cookie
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
            string GI = myCookie.Values["GroupID"].ToString();
            string Name = myCookie.Values["Name"].ToString();
            string GN = myCookie.Values["GroupName"].ToString();


            HttpContext.Current.Session["UserName"] = UName;
            HttpContext.Current.Session["acadmicyear"] = Ay;
            HttpContext.Current.Session["Year"] = Yr;
            HttpContext.Current.Session["UserID"] = UI;
            HttpContext.Current.Session["trust"] = tr;
            HttpContext.Current.Session["Access"] = Ac;
            HttpContext.Current.Session["Sname"] = sn;
            HttpContext.Current.Session["Name"] = Name;
            HttpContext.Current.Session["GroupID"] = GI;
            HttpContext.Current.Session["GroupName"] = GN;

        }


        if (Request.QueryString["Name"] == "Highest Rank In Standard")
        {
            ChequeRegisterNormalExcelFile("0");
        }

    }


    private void ChequeRegisterNormalExcelFile(string MinusColumn)
    {
        try
        {
            DataTable dt = (DataTable)HttpContext.Current.Session["sortedDTHRIS"];
           
            decimal total = 0;
            if (dt.Rows.Count > 0)
            {
                HttpContext context = HttpContext.Current;
                context.Response.Clear();
                context.Response.ClearContent();
                context.Response.ClearHeaders();
                context.Response.Buffer = true;
                context.Response.ContentType = "application/vnd.ms-excel";
                context.Response.Write("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
                context.Response.AddHeader("content-disposition", "attachment;filename=Report_" + DateTime.Now + ".xls");
                context.Response.ContentEncoding = Encoding.UTF8;
                context.Response.Charset = "";
                context.Response.Write("<font style='font-size:10.0pt; font-family:Calibri;'>");
                context.Response.Write("<BR><BR><BR>");
                OperationClass operation = new OperationClass();
                string SchoolName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");
                context.Response.Write("<div align='center'  style='color:blue;width:100%;font-weight:bold;  font-family:algerian;'><font size='14.0pt'>" + SchoolName.ToUpper() + "</font></div>");
                context.Response.Write("<div align='center'  style='color:red;width:100%;font-weight:bold'><font size='12.0pt'>" + Convert.ToString(Request.QueryString["Heading"]) + " - " + DateTime.Today.ToString("dd/MM/yyyy") + "</font></div>");
                context.Response.Write("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; background:white;'> <TR>");
                if (dt.Rows.Count <= 65536)
                {
                    int ColumnNo = dt.Columns.Count;
                    if (MinusColumn != "" && MinusColumn != null && MinusColumn.ToLower() != "null")
                        ColumnNo = ColumnNo - Convert.ToInt32(MinusColumn);

                    context.Response.Write("<td align='center' ><b>Sr No</b></td>");
                    context.Response.Write("<td align='center' ><b>Student Code</b></td>");
                    context.Response.Write("<td align='center' ><b>Standard</b></td>");
                    context.Response.Write("<td align='center' ><b>Division</b></td>");
                    context.Response.Write("<td align='center' ><b>Roll No</b></td>");
                    context.Response.Write("<td align='center' ><b>Student Name</b></td>");
                    context.Response.Write("<td align='center' ><b>Rank</b></td>");
                    context.Response.Write("<td align='center' ><b>Obtain Marks</b></td>");
                    context.Response.Write("<td align='center' ><b>Total Marks</b></td>");
                    context.Response.Write("<td align='center' ><b>Contact</b></td>");
                   
                   

                    context.Response.Write("</TR>");

                  int  countpp = 1;
                    foreach (DataRow row in dt.Rows)
                    {
                        context.Response.Write("<TR>");
                        context.Response.Write("<Td> " + countpp + "</Td>");

                        for (int i = 0; i < ColumnNo-1; i++)
                        {
                            context.Response.Write("<Td>");
                            context.Response.Write(row[i].ToString());
                            context.Response.Write("</Td>");
                            
                        }
                        context.Response.Write("</TR>");
                        countpp++;
                    }
                }


                context.Response.Write("</Table>");
                context.Response.Write("</font>");
                context.Response.Flush();
                context.Response.End();
            }
        }
        catch (Exception e)
        {

        }
    }




    [WebMethod]
    public static List<BusinessEntities> GetBatchcodemaster()
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();
        try
        {
            //  string sql = string.Format("select distinct batchcode from tblbatchcodemaster where acadmic_year={0} order by batchcode asc", Convert.ToInt32(HttpContext.Current.Session["Year"]));

            string sql = string.Format(@"select  batchcode,BatchId from tblbatchcodemaster where acadmic_year={0}
    order by        case when  batchcode ='PRE-PRIMARY ' then 1
 when  batchcode ='PRIMARY' then 2
  when  batchcode ='SECONDARY' then 3
   when  batchcode ='JR.COLLEGE' then 4
   end", Convert.ToInt32(HttpContext.Current.Session["Year"]));

            DataTable dtstandard = operation.GetTable4Command(sql);
            for (int i = 0; i < dtstandard.Rows.Count; i++)
            {
                BusinessEntities business = new BusinessEntities();

                business.BatchCode = Convert.ToString(dtstandard.Rows[i]["batchcode"]);
                ilist.Add(business);
            }
        }
        catch (Exception ex)
        {
        }
        return ilist;
    }

    [WebMethod]
    public static List<BusinessEntities> GetStandard(string BatchCode)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();
        try
        {
            string sql = "";

            if (BatchCode != "SECONDARY")
                sql = string.Format("select Batch_for from tblBatchmaster where upper(BatchCode) = '{0}' and acadmic_year={1}", BatchCode.Trim().ToUpper(), Convert.ToInt32(HttpContext.Current.Session["Year"]));
            else
                sql = string.Format(@"select Batch_for from tblBatchmaster where upper(BatchCode) = '{0}' and acadmic_year={1}
            ORDER BY case 
when  Batch_for ='V' then 1
 when  Batch_for ='VI' then 2
  when  Batch_for ='VII' then 3
   when  Batch_for ='VIII' then 4
    when  Batch_for ='IX' then 5
   when  Batch_for ='X' then 6
    end ", BatchCode.Trim().ToUpper(), Convert.ToInt32(HttpContext.Current.Session["Year"]));




            DataTable dtstandard = operation.GetTable4Command(sql);
            for (int i = 0; i < dtstandard.Rows.Count; i++)
            {
                BusinessEntities business = new BusinessEntities();
                business.ClassFor = Convert.ToString(dtstandard.Rows[i]["Batch_for"]);
                ilist.Add(business);
            }
        }
        catch (Exception ex)
        {
        }
        return ilist;


    }


    [WebMethod]
    public static List<BusinessEntities> GetDivision(string batchcode, string classname)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            string selectstatment = string.Format(@"select distinct batchcode,Class_Name,division,class_id from tblclassmaster where batchcode='{0}' and Class_Name='{1}' and acadmic_year={2}", batchcode, classname, Convert.ToInt32(HttpContext.Current.Session["Year"]));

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


    public static string MakeImageSrcData(string filename)
    {
        FileStream fs = new FileStream(filename, FileMode.Open, FileAccess.Read);
        byte[] filebytes = new byte[fs.Length];
        fs.Read(filebytes, 0, Convert.ToInt32(fs.Length));
        return "data:image/png;base64," +
          Convert.ToBase64String(filebytes, Base64FormattingOptions.None);
    }

    [WebMethod]
    public static List<BusinessEntities> GetResultDetailsPrimary(string BatchId, string standard, string division, string semester, string batchcode, string radio)
    {
        OperationClass opration = new OperationClass();
        //DataRow rowb = new DataRow();
        DataTable dtmain = new DataTable();
        DataTable Totalstudents = new DataTable();

       


        List<BusinessEntities> ilist = new List<BusinessEntities>();
        string sql = "", condition = "", condition1 = "";
        try
        {
            DataTable sortedDT = opration.GetTable4Command(string.Format(@"select max(applicant_type) studnetcode, max(a.Class_Name) 'class name',max(a.Division) 'division'
,max(a.Roll_Number) 'roll no',
max(name) +' '+ max(father_name) +' '+ max(surname) name ,max(Contact_no) contact
 ,sum(cast(marks as int )) marks  ,'' totalmarks,'' percentage
from tbladmissionfeemaster a, tblstudentMarksDetailsLD  b
where  a.applicant_type=b.studentcode and  a.applicant_type!='new'  and a.class_name=b.class_id  
 and a.acadmic_year={2} and a.acadmic_year=b.acadmic_year and subjectcode<10
  and a.class_name='{0}'  and a.division='{1}' -- and applicant_type=8 
group by applicant_type 
", standard, division, HttpContext.Current.Session["Year"]));

            string alldatamaxmarks = opration.ExecuteScalar4Command(string.Format(@"select sum(cast(maxmarks as int)) from tblcoursemasterLD 
where  acadmic_year={2}  and class_name='{0}' and maxmarks!='naa' and subjectcode<10
", standard, division, HttpContext.Current.Session["Year"]));


            for (int i = 0; i < sortedDT.Rows.Count; i++)
            {
                sortedDT.Rows[i]["totalmarks"] = alldatamaxmarks;
                string per = Convert.ToString((Convert.ToDecimal(sortedDT.Rows[i]["marks"]) / Convert.ToDecimal(alldatamaxmarks)) * 100);
                sortedDT.Rows[i]["percentage"] = per;
            }



            #region sort&clone
            DataView dv = sortedDT.DefaultView;
            dv.Sort = "marks desc";
             sortedDT = dv.ToTable();
          
            sortedDT.Columns.AddRange(new DataColumn[]
                {                                     
                    new DataColumn("rank"),
                });

            int x = 0;
            int lastMark = 0;
            int currentRank = 0;
            int atSameRank = 1;

            foreach (DataRow dr in sortedDT.Rows)
            {
                int currentMark = Convert.ToInt32(dr["marks"]);

                if (currentMark != lastMark)
                {

                    dr["rank"] = currentRank + 1;
                    lastMark = currentMark;
                    currentRank++;
                }
                else
                {
                    atSameRank++;
                    dr["rank"] = currentRank;

                }

            }


            #endregion sort&clone

            string abc = "";

            foreach (DataRow row in sortedDT.Rows)
                {

                    HttpContext.Current.Session["sortedDTHRIS"] = sortedDT;

                    BusinessEntities bussiness = new BusinessEntities();

                    bussiness.StudentCode = Convert.ToString(row["StudnetCode"]);
                    bussiness.ClassFor = Convert.ToString(row["class name"]);
                    bussiness.Division = Convert.ToString(row["Division"]);
                    bussiness.RollNumber = Convert.ToInt32(row["roll no"]);
                    bussiness.Name = Convert.ToString(row["name"]);
                    bussiness.Title = Convert.ToString(row["rank"]);

                    bussiness.FatherName = Convert.ToString(row["marks"]);
                    bussiness.MotherName = Convert.ToString(row["totalmarks"]);
                    bussiness.ContactNo1 = Convert.ToString(row["contact"]);
                    ilist.Add(bussiness);
                }
        }
        catch (Exception m)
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



    public static string CreateHTMLFile(DataTable dt, string semester, string batchid, string Address, string SchoolName, string standard, string division, string FileName, string batchcode)
    {
        Int32 i = 0;
        OperationClass operation = new OperationClass();
        try
        {

            if (!Directory.Exists(HttpContext.Current.Server.MapPath("../reportfiles/")))
                Directory.CreateDirectory(HttpContext.Current.Server.MapPath("../reportfiles/"));
            FileInfo ff = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/" + FileName + ".html"));
            if (ff.Exists)
                ff.Delete();


            int c = 0;
            string nextstd = string.Format(@"select distinct roman_keyword from  tblclassmaster
            where acadmic_year={0} and batchCode='{1}' and class_name=ltrim(rtrim('{2}'))", Convert.ToInt32(HttpContext.Current.Session["Year"]), batchid, standard);
            string clas_roman = operation.ExecuteScalar4Command(nextstd);
            string schoolName = string.Format(@"select companyname from tblcompanymaster where isselected=1");
            string name = operation.ExecuteScalar4Command(schoolName);
            string schoolAddress = string.Format(@"select address from tblcompanymaster where isselected=1");
            string address = operation.ExecuteScalar4Command(schoolAddress);

            string YEAR = string.Format(@"SELECT ACADMICYEAR FROM TBLCOMPANYMASTER WHERE ISSELECTED=1");

            string YEAR2 = operation.ExecuteScalar4Command(YEAR);
            StringBuilder sb = new StringBuilder();
            DataTable dtGetWorkingDay = new DataTable();
            string classsubjects = "";
            DataTable dtsubjects = new DataTable();
            if (semester == "6")
            {
                semester = "1,2,3,4";
            }


            if (batchid.ToString().ToUpper() == "PRIMARY")
            {


                classsubjects = string.Format(@"select  subjectcode,title, sum(cast (maxmarks as int)) maxmarks
                                                   FROM tblcoursemasterLD
                                                  where acadmic_year={0}  and class_name='{1}' and semester={2} 
                                                  and maxmarks!='na' group by subjectcode,title
                                                   order by subjectcode"
                   , Convert.ToInt32(HttpContext.Current.Session["year"]), standard, semester);
            }
            else
            {

                classsubjects = string.Format(@"select  subjectcode,title, sum(cast (maxmarks as int)) maxmarks
                                                   FROM tblcoursemasterLD
                                                  where acadmic_year={0}  and class_name='{1}' and semester in ({2} )
                                                  and maxmarks!='naa' group by subjectcode,title
                                                   order by subjectcode"
                   , Convert.ToInt32(HttpContext.Current.Session["year"]), standard, semester);
            }


            dtsubjects = operation.GetTable4Command(classsubjects);

            DataView dvV = new DataView(dt);
            DataTable dtfiler = dvV.ToTable(true, "name");

            DataView dvdetails = new DataView(dt, "", "", DataViewRowState.CurrentRows);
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
            sb.Append("<img style='width:120px;height:95px;' src=\"" + MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/Picture3.png")) + "\"/></td>");
            sb.Append("<td style='font-family:Lucida Fax; font-size:16pt; text-align:center;  font-weight: 600;'> <b>" + name + "<b></td>");

            sb.Append("<td rowspan='2' style='text-align:left; width:15%;' ></td>");
            sb.Append("</tr>");
            //sb.Append("<tr><td  style='font-family:Lucida Fax; font-size:14pt; text-align:center;'>(COMMITTED TO EXCELLENCE IN EDUCATION)</td></tr>");
            string nameeee = "";

            sb.Append("<tr><td style='font-family:Lucida Fax; font-size:11pt; text-align:center;'  >" + address + "</td></tr>");

            sb.Append("</table>");


            sb.Append("<div>");
            sb.Append("<table cellSpacing='0' cellPadding='3' style='font-size:11.0pt; font-family:Calibri; width:100%;'>");
            sb.Append("<tr>");
            sb.Append("<td style=' width:5%' class='rightborder'><b>STD : " + standard + "</b>");
            sb.Append("&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;<b>DIV : " + division + "</b>");

            if (semester == "1")
            {

                sb.Append("&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;<b><span style='font-size=13pt;'>EXAM REPORT: FIRST TERM</span></b>");

            }
            if (semester == "2")
            {
                if (standard.ToLower() != "x")
                    sb.Append("&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;<b>EXAM REPORT: SECOND TERM</b>");
                else
                {
                    sb.Append("&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;<b>EXAM REPORT: SECOND PRELIMINARY</b>");
                }



            }
            if (semester == "3")
            {

                sb.Append("&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;<b><span style='font-size=13pt;'>EXAM REPORT: FIRST UNIT TEST</span></b>");

            }
            if (semester == "4")
            {
                if (standard.ToLower() != "x")
                    sb.Append("&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;<b>EXAM REPORT: SECOND UNIT TEST</b>");
                else
                {
                    sb.Append("&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;<b>EXAM REPORT: FIRST PRELIMINARY</b>");
                }
            }



            sb.Append("&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;<b> ACADMIC YEAR: " + YEAR2 + "</b></td>");

            sb.Append("</tr>");

            sb.Append("</table>");
            sb.Append("</div><br/><br/>");





            #region
            sb.Append("<div style='margin-top:10px;' >");
            sb.Append("<table cellSpacing='0'cellPadding='2' style='font-size:11.0pt; font-family:Calibri; width:100%;'>");
            sb.Append("  <tr>");
            sb.Append("  <td rowspan='2' style='width:10%' >   &nbsp;<b>  ROLL NO                         </b>   </td>");
            sb.Append("  <td rowspan='2' style='width:25%' class='leftborder'>  <b>     STUDENT'S NAME      </b>  </td>");



            for (int z = 1; z <= dtsubjects.Rows.Count; z++)
            {

                sb.Append("  <td colspan='1' style='width:10%' class='leftborder'>  <b>  " + dtsubjects.Rows[c]["title"] + "   </b>  </td>");


                c++;
            }


            sb.Append("  <td colspan='1' style='width:10%' class='leftborder'>  <b>         TOTAL         </b>   </td>");
            sb.Append("  <td colspan='1' style='width:10%' class='leftborder'>  <b>         PERCENTAGE    </b>  </td>");
            sb.Append("  <td colspan='1' style='width:10%' class='leftborder'>  <b>         RANK          </b>  </td>");

            sb.Append("</tr>");

            sb.Append("<tr>");
            c = 0;
            for (int z = 1; z <= dtsubjects.Rows.Count; z++)
            {

                sb.Append("<td class='signborder' style='font-size:10.0pt'>   <b>   " + dtsubjects.Rows[c]["maxmarks"] + " </b>     </td>");
                c++;
            }


            sb.Append("<td class='signborder' style='font-size:10.0pt'>   <b>    &emsp;       </b>      </td>");
            sb.Append("<td class='leftborder' style='font-size:10.0pt'>     <b>  %      </b>     </td>");
            sb.Append("<td class='leftborder' style='font-size:10.0pt'>    <b>      </b>     </td>");

            sb.Append("</tr>");


            sb.Append("</tr>");
            sb.Append("<tr>");
            sb.Append("<td class='leftborder' style='font-size:10.0pt'>     <b>  &emsp;      </b>    </td>");
            sb.Append("<td class='leftborder' style='font-size:10.0pt'>    <b>    &emsp;     </b>     </td>");


            char letter = 'A';
            string word = "";
            int rowscount = dtsubjects.Rows.Count;

            for (int z = 1; z <= dtsubjects.Rows.Count; z++)
            {
                //char a = 'A';


                //letter += (char)2; //offset

                sb.Append("<td class='signborder' style='font-size:10.0pt'>   <b>  " + letter + " </b>     </td>");
                if (rowscount == z)
                {
                    word += letter;
                }
                else
                {
                    word += letter + "+";
                }
                letter++; //increment
            }


            sb.Append("<td class='signborder' style='font-size:10.0pt'>   <b>   (" + word + ")      </b>      </td>");


            sb.Append("<td class='leftborder' style='font-size:10.0pt'>     <b>     </b>     </td>");
            sb.Append("<td class='leftborder' style='font-size:10.0pt'>    <b>        </b>     </td>");

            sb.Append("</tr>");



            Int32 count = Convert.ToInt32(dtsubjects.Rows.Count);
            DataView dvsubject = new DataView(dtsubjects);
            DataView dvsubjectwise = new DataView();
            DataTable dtsubwisemew = new DataTable();


            dtsubwisemew = dvsubject.ToTable(true, "subjectcode", "title");
            int studentcount = Convert.ToInt32(HttpContext.Current.Session["studentcount"]);
            int p = 0; int k = dtsubwisemew.Rows.Count;
            int p1 = 0; int k1 = dtsubwisemew.Rows.Count;

            DataTable dtmain = new DataTable();
            int srno = 1;
            int srno1 = 1;

            dtmain.Columns.AddRange(new DataColumn[]
                {                                     
                    new DataColumn("sr"),new DataColumn("rn"),new DataColumn("maxmarks"),
                });


            int[] RankArray = new int[studentcount];
            ArrayList rank = new ArrayList();



            #region cal

            for (var w = 0; w < studentcount; w++)
            {
                decimal percentage = 0;
                decimal total = 0;
                int sumGetmarks = 0;
                DataRow row = dtmain.NewRow();
                for (i = 1; i < 7; i++)
                {
                    switch (i)
                    {
                        case 1:

                            if (w == 0)
                            {
                                // sb.Append("<td style='text-align:left; ' class='startborder'>&nbsp;&nbsp;" + Convert.ToString(dt.Rows[1-(w * count) ]["RN"]) + "</td>");
                            }
                            else
                            {
                                //sb.Append("<td style='text-align:left; ' class='startborder'>&nbsp;&nbsp;" + Convert.ToString(dt.Rows[ (w * count)+1 ]["RN"]) + "</td>");
                            }


                            break;

                        case 2:
                            if (w == 0)
                            {
                                //sb.Append("<td style='text-align:left; ' class='signborder'>&nbsp;&nbsp;" + Convert.ToString(dt.Rows[1-(w * count) ]["Name"]) + "</td>");
                            }
                            else
                            {
                                // sb.Append("<td style='text-align:left; ' class='signborder'>&nbsp;&nbsp;" + Convert.ToString(dt.Rows[ (w * count)+1]["Name"]) + "</td>");
                            }

                            break;
                        case 3:
                            for (int z = p; z < k; z++)
                            {

                                // sb.Append("<td style='text-align:left; ' class='signborder'>&nbsp;&nbsp;" + Convert.ToString(dt.Rows[z]["TotalStud1"]) + "</td>");

                                if (semester != "2")
                                    sumGetmarks += (Convert.ToInt32(dt.Rows[z]["TotalStud1"]) + Convert.ToInt32(Convert.ToString(dt.Rows[z]["TotalStud2"].ToString() == "" ? "0" : dt.Rows[z]["TotalStud2"].ToString() == null ? "0" : dt.Rows[z]["TotalStud2"].ToString())));
                                else
                                    sumGetmarks += (Convert.ToInt32(dt.Rows[z]["TotalStud2"]));


                            }
                            p += dtsubwisemew.Rows.Count;
                            k += dtsubwisemew.Rows.Count;



                            row[0] = srno;
                            if (w == 0)
                            {
                                row[1] = Convert.ToInt32(dt.Rows[1 - (w * count)]["RN"]);
                            }
                            else
                            {
                                row[1] = Convert.ToInt32(dt.Rows[(w * count) + 1]["RN"]);
                            }
                            row[2] = sumGetmarks;

                            dtmain.Rows.Add(row);







                            break;

                        case 4:
                            //sb.Append("<td style='text-align:left; ' class='signborder'>&nbsp;&nbsp;" + sumGetmarks + "</td>");

                            for (int s = 0; s < count; s++)
                            {
                                if (semester != "2")
                                    total += (Convert.ToInt32(dt.Rows[s]["TotalMax1"]) + Convert.ToInt32(dt.Rows[s]["TotalMax2"]));
                                else
                                {
                                    total += (Convert.ToInt32(dt.Rows[s]["TotalMax2"]));
                                }

                            }

                            percentage = System.Math.Round((sumGetmarks / total) * Convert.ToDecimal(100), 2);

                            break;

                        case 5:
                            // sb.Append("<td style='text-align:left; ' class='signborder'>"+percentage+"</td>");
                            break;
                    }

                }
                srno++;

            }

            // sb.Append("<tr>");








            #endregion endcal


            #region sort&clone
            DataView dv = dtmain.DefaultView;
            dv.Sort = "maxmarks desc";
            DataTable sortedDT = dv.ToTable();
            //  DataTable sortedDT1 = new DataTable();



            sortedDT.Columns.AddRange(new DataColumn[]
                {                                     
                    new DataColumn("rank"),
                });

            int x = 0;

            foreach (DataRow dr in sortedDT.Rows)
            {

                dr["rank"] = x + 1;
                x++;


            }

            DataTable dtCloned = sortedDT.Clone();
            dtCloned.Columns[1].DataType = typeof(Int32);
            foreach (DataRow row in sortedDT.Rows)
            {
                dtCloned.ImportRow(row);
            }



            DataView dv1 = dtCloned.DefaultView;
            dv1.Sort = "rn ASC";
            DataTable sortedDT2 = dv1.ToTable();


            #endregion sort&clone

            #region print
            for (var w1 = 0; w1 < studentcount; w1++)
            {
                decimal percentage1 = 0;
                decimal total1 = 0;
                int sumGetmarks1 = 0;
                sb.Append("<tr>");

                for (i = 1; i < 7; i++)
                {
                    switch (i)
                    {

                        case 1:

                            if (w1 == 0)
                            {
                                sb.Append("<td style='text-align:left; ' class='startborder'>&nbsp;&nbsp;" + Convert.ToString(dt.Rows[1 - (w1 * count)]["RN"]) + "</td>");
                            }
                            else
                            {
                                sb.Append("<td style='text-align:left; ' class='startborder'>&nbsp;&nbsp;" + Convert.ToString(dt.Rows[(w1 * count) + 1]["RN"]) + "</td>");
                            }


                            break;

                        case 2:
                            if (w1 == 0)
                            {
                                sb.Append("<td style='text-align:left; ' class='signborder'>&nbsp;&nbsp;" + Convert.ToString(dt.Rows[1 - (w1 * count)]["Name"]) + "</td>");
                            }
                            else
                            {
                                sb.Append("<td style='text-align:left; ' class='signborder'>&nbsp;&nbsp;" + Convert.ToString(dt.Rows[(w1 * count) + 1]["Name"]) + "</td>");
                            }

                            break;
                        case 3:
                            for (int z1 = p1; z1 < k1; z1++)
                            {
                                if (semester != "2")
                                    sb.Append("<td style='text-align:left; ' class='signborder'>&nbsp;&nbsp;" + Convert.ToString(Convert.ToInt32(dt.Rows[z1]["TotalStud1"]) + Convert.ToInt32(dt.Rows[z1]["TotalStud2"])) + "</td>");
                                else
                                    sb.Append("<td style='text-align:left; ' class='signborder'>&nbsp;&nbsp;" + Convert.ToString(Convert.ToInt32(dt.Rows[z1]["TotalStud2"])) + "</td>");


                                if (semester != "2")
                                    sumGetmarks1 += (Convert.ToInt32(dt.Rows[z1]["TotalStud1"]) + Convert.ToInt32(dt.Rows[z1]["TotalStud2"]));
                                else
                                {
                                    sumGetmarks1 += Convert.ToInt32(dt.Rows[z1]["TotalStud2"]);
                                }

                            }
                            p1 += dtsubwisemew.Rows.Count;
                            k1 += dtsubwisemew.Rows.Count;



                            //row[0] = srno;
                            //if (w1 == 0)
                            //{
                            //    row[1] = Convert.ToString(dt.Rows[1 - (w1 * count)]["RN"]);
                            //}
                            //else
                            //{
                            //    row[1] = Convert.ToString(dt.Rows[(w1 * count) + 1]["RN"]);
                            //}
                            //row[2] = sumGetmarks;

                            //  dtmain.Rows.Add(row);







                            break;

                        case 4:
                            sb.Append("<td style='text-align:left; ' class='signborder'>&nbsp;&nbsp;" + sumGetmarks1 + "</td>");

                            for (int s1 = 0; s1 < count; s1++)
                            {
                                if (semester != "2")
                                    total1 += (Convert.ToInt32(dt.Rows[s1]["TotalMax1"]) + Convert.ToInt32(dt.Rows[s1]["TotalMax2"]));
                                else
                                    total1 += (Convert.ToInt32(dt.Rows[s1]["TotalMax2"]));

                            }

                            percentage1 = System.Math.Round((sumGetmarks1 / total1) * Convert.ToDecimal(100), 2);

                            break;

                        case 5:
                            sb.Append("<td style='text-align:left; ' class='signborder'>" + percentage1 + "</td>");
                            break;

                        case 6:



                            //for (int l = 0; l <= sortedDT.Rows.Count-1; l++)
                            //{
                            sb.Append("<td style='text-align:left; ' class='signborder'>" + sortedDT2.Rows[w1][3] + "</td>");
                            //}
                            break;
                    }
                }
                srno1++;


            }









            #endregion print

            #region marks

            sb.Append("</table>");
            sb.Append("</div>");
            #endregion

            sb.Append("</div>");
            #endregion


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



    public static string CreateHTMLFileRank(DataTable dt, string semester, string batchid, string Address, string SchoolName, string standard, string division, string FileName, string batchcode)
    {
        Int32 i = 0;
        OperationClass operation = new OperationClass();
        try
        {

            if (!Directory.Exists(HttpContext.Current.Server.MapPath("../reportfiles/")))
                Directory.CreateDirectory(HttpContext.Current.Server.MapPath("../reportfiles/"));
            FileInfo ff = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/" + FileName + ".html"));
            if (ff.Exists)
                ff.Delete();


            int c = 0;
            string nextstd = string.Format(@"select distinct roman_keyword from  tblclassmaster
            where acadmic_year={0} and batchCode='{1}' and class_name=ltrim(rtrim('{2}'))", Convert.ToInt32(HttpContext.Current.Session["Year"]), batchid, standard);
            string clas_roman = operation.ExecuteScalar4Command(nextstd);
            string schoolName = string.Format(@"select companyname from tblcompanymaster where isselected=1");
            string name = operation.ExecuteScalar4Command(schoolName);
            string schoolAddress = string.Format(@"select address from tblcompanymaster where isselected=1");
            string address = operation.ExecuteScalar4Command(schoolAddress);
            StringBuilder sb = new StringBuilder();
            DataTable dtGetWorkingDay = new DataTable();
            string classsubjects = "";

            string YEAR = string.Format(@"SELECT ACADMICYEAR FROM TBLCOMPANYMASTER WHERE ISSELECTED=1");

            string YEAR2 = operation.ExecuteScalar4Command(YEAR);
            if (semester == "6")
            {
                semester = "1,2,3,4";
            }


            DataTable dtsubjects = new DataTable();

            if (batchid.ToString().ToUpper() == "PRIMARY")
            {
                classsubjects = string.Format(@"select  subjectcode,title, sum(cast (maxmarks as int)) maxmarks
                                                   FROM tblcoursemasterLD
                                                  where acadmic_year={0}  and class_name='{1}' and semester=in ({2}) 
                                                  and maxmarks!='na' group by subjectcode,title
                                                   order by subjectcode"
                   , Convert.ToInt32(HttpContext.Current.Session["year"]), standard, semester);
            }
            else
            {
                classsubjects = string.Format(@"select  subjectcode,title, sum(cast (maxmarks as int)) maxmarks
                                                   FROM tblcoursemasterLD
                                                  where acadmic_year={0}  and class_name='{1}' and semester in ({2}) 
                                                  and maxmarks!='naa' group by subjectcode,title
                                                   order by subjectcode"
                   , Convert.ToInt32(HttpContext.Current.Session["year"]), standard, semester);

            }
            dtsubjects = operation.GetTable4Command(classsubjects);

            DataView dvV = new DataView(dt);
            DataTable dtfiler = dvV.ToTable(true, "name");

            DataView dvdetails = new DataView(dt, "", "", DataViewRowState.CurrentRows);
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
            sb.Append("<img style='width:120px;height:95px;' src=\"" + MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/Picture3.png")) + "\"/></td>");
            sb.Append("<td style='font-family:Lucida Fax; font-size:16pt; text-align:center;  font-weight: 600;'> <b>DEMO SCHOOL<b></td>");

            sb.Append("<td rowspan='2' style='text-align:left; width:15%;' ></td>");
            sb.Append("</tr>");
            //sb.Append("<tr><td  style='font-family:Lucida Fax; font-size:14pt; text-align:center;'>(COMMITTED TO EXCELLENCE IN EDUCATION)</td></tr>");
            string nameeee = "";

            sb.Append("<tr><td style='font-family:Lucida Fax; font-size:11pt; text-align:center;'  >" + address + "</td></tr>");

            sb.Append("</table>");


            sb.Append("<div>");
            sb.Append("<table cellSpacing='0' cellPadding='3' style='font-size:11.0pt; font-family:Calibri; width:100%;'>");
            sb.Append("<tr>");
            sb.Append("<td style=' width:5%' class='rightborder'><b>STD : " + standard + "</b>");
            sb.Append("&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;<b>DIV : " + division + "</b>");

            if (semester == "1")
            {

                sb.Append("&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;<b><span style='font-size=13pt;'>EXAM REPORT: FIRST SEMESTER</span></b>");

            }
            if (semester == "2")
            {

                sb.Append("&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;<b>EXAM REPORT: SECOND SEMESTER</b>");

            }
            if (semester == "3")
            {

                sb.Append("&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;<b><span style='font-size=13pt;'>EXAM REPORT: FIRST UNIT TEST</span></b>");

            }
            if (semester == "4")
            {

                sb.Append("&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;<b>EXAM REPORT: SECOND UNIT TEST</b>");

            }



            sb.Append("&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;<b> ACADMIC YEAR: " + YEAR2 + "</b></td>");

            sb.Append("</tr>");

            sb.Append("</table>");
            sb.Append("</div>");





            #region
            //sb.Append("<div style='margin-top:10px;' >");
            //sb.Append("<table cellSpacing='0'cellPadding='2' style='font-size:11.0pt; font-family:Calibri; width:100%;'>");
            //sb.Append("  <tr>");
            //sb.Append("  <td rowspan='2' style='width:5%' >   <b>  ROLL<br/> NO                         </b>   </td>");
            //sb.Append("  <td rowspan='2' style='width:25%' class='leftborder'>  <b>     STUDENT'S NAME      </b>  </td>");



            //for (int z = 1; z <= dtsubjects.Rows.Count; z++)
            //{

            //    sb.Append("  <td colspan='1' style='width:10%' class='leftborder'>  <b>  " + dtsubjects.Rows[c]["title"] + "   </b>  </td>");


            //    c++;
            //}


            //sb.Append("  <td colspan='1' style='width:10%' class='leftborder'>  <b>         TOTAL         </b>   </td>");
            //sb.Append("  <td colspan='1' style='width:10%' class='leftborder'>  <b>         PERCENTAGE    </b>  </td>");
            //sb.Append("  <td colspan='1' style='width:10%' class='leftborder'>  <b>         RANK          </b>  </td>");

            //sb.Append("</tr>");

            //sb.Append("<tr>");
            //c = 0;
            //for (int z = 1; z <= dtsubjects.Rows.Count; z++)
            //{

            //    sb.Append("<td class='signborder' style='font-size:10.0pt'>   <b>   " + dtsubjects.Rows[c]["maxmarks"] + " </b>     </td>");
            //    c++;
            //}


            //sb.Append("<td class='signborder' style='font-size:10.0pt'>   <b>    &emsp;       </b>      </td>");
            //sb.Append("<td class='leftborder' style='font-size:10.0pt'>     <b>  %      </b>     </td>");
            //sb.Append("<td class='leftborder' style='font-size:10.0pt'>    <b>      </b>     </td>");

            //sb.Append("</tr>");


            //sb.Append("</tr>");
            //sb.Append("<tr>");
            //sb.Append("<td class='leftborder' style='font-size:10.0pt'>     <b>  &emsp;      </b>    </td>");
            //sb.Append("<td class='leftborder' style='font-size:10.0pt'>    <b>    &emsp;     </b>     </td>");


            //char letter = 'A';
            //string word = "";
            //int rowscount = dtsubjects.Rows.Count;

            //for (int z = 1; z <= dtsubjects.Rows.Count; z++)
            //{
            //    //char a = 'A';


            //    //letter += (char)2; //offset

            //    sb.Append("<td class='signborder' style='font-size:10.0pt'>   <b>  " + letter + " </b>     </td>");
            //    if (rowscount == z)
            //    {
            //        word += letter;
            //    }
            //    else
            //    {
            //        word += letter + "+";
            //    }
            //    letter++; //increment
            //}


            //sb.Append("<td class='signborder' style='font-size:10.0pt'>   <b>   (" + word + ")      </b>      </td>");


            //sb.Append("<td class='leftborder' style='font-size:10.0pt'>     <b>     </b>     </td>");
            //sb.Append("<td class='leftborder' style='font-size:10.0pt'>    <b>        </b>     </td>");

            //sb.Append("</tr>");



            Int32 count = Convert.ToInt32(dtsubjects.Rows.Count);
            DataView dvsubject = new DataView(dtsubjects);
            DataView dvsubjectwise = new DataView();
            DataTable dtsubwisemew = new DataTable();


            dtsubwisemew = dvsubject.ToTable(true, "subjectcode", "title");
            int studentcount = Convert.ToInt32(HttpContext.Current.Session["studentcount"]);
            int p = 0; int k = dtsubwisemew.Rows.Count;
            int p1 = 0; int k1 = dtsubwisemew.Rows.Count;
            int r = dtsubwisemew.Rows.Count + 2;



            DataTable dtmain = new DataTable();
            int srno = 1;
            int srno1 = 1;

            int[] mxx = new int[400];


            dtmain.Columns.AddRange(new DataColumn[]
                {                                     
                    new DataColumn("rn"),new DataColumn("name"),
                });


            for (int y = 1; y <= dtsubwisemew.Rows.Count; y++)
            {
                dtmain.Columns.AddRange(new DataColumn[]
                {                                     
                    new DataColumn("subject"+y+""),
                });

            }

            dtmain.Columns.AddRange(new DataColumn[]
                {                                     
                    new DataColumn("total"),new DataColumn("percantage"),
                });





            #region cal

            for (var w = 0; w < studentcount; w++)
            {

                decimal percentage = 0;
                decimal total = 0;
                int sumGetmarks = 0;
                DataRow row = dtmain.NewRow();
                for (i = 1; i < 7; i++)
                {
                    switch (i)
                    {
                        case 1:

                            if (w == 0)
                            {
                                // sb.Append("<td style='text-align:left; ' class='startborder'>&nbsp;&nbsp;" + Convert.ToString(dt.Rows[1-(w * count) ]["RN"]) + "</td>");
                                row[0] = Convert.ToString(dt.Rows[1 - (w * count)]["RN"]);
                            }
                            else
                            {
                                //sb.Append("<td style='text-align:left; ' class='startborder'>&nbsp;&nbsp;" + Convert.ToString(dt.Rows[ (w * count)+1 ]["RN"]) + "</td>");
                                row[0] = Convert.ToString(dt.Rows[(w * count) + 1]["RN"]);
                            }


                            break;

                        case 2:
                            if (w == 0)
                            {
                                //sb.Append("<td style='text-align:left; ' class='signborder'>&nbsp;&nbsp;" + Convert.ToString(dt.Rows[1-(w * count) ]["Name"]) + "</td>");
                                row[1] = Convert.ToString(dt.Rows[1 - (w * count)]["Name"]);
                            }
                            else
                            {
                                // sb.Append("<td style='text-align:left; ' class='signborder'>&nbsp;&nbsp;" + Convert.ToString(dt.Rows[ (w * count)+1]["Name"]) + "</td>");
                                row[1] = Convert.ToString(dt.Rows[(w * count) + 1]["Name"]);
                            }

                            break;
                        case 3:



                            for (int z = p, q = 2; z < k && q < dtsubwisemew.Rows.Count + 2; z++, q++)
                            {

                                // sb.Append("<td style='text-align:left; ' class='signborder'>&nbsp;&nbsp;" + Convert.ToString(dt.Rows[z]["TotalStud1"]) + "</td>");

                                sumGetmarks += (Convert.ToInt32(dt.Rows[z]["TotalStud2"]));
                                row[q] = Convert.ToString(dt.Rows[z]["TotalStud2"]);

                            }



                            p += dtsubwisemew.Rows.Count;
                            k += dtsubwisemew.Rows.Count;






                            break;

                        case 4:
                            //sb.Append("<td style='text-align:left; ' class='signborder'>&nbsp;&nbsp;" + sumGetmarks + "</td>");

                            row[r] = sumGetmarks;

                            for (int s = 0; s < count; s++)
                            {
                                total += Convert.ToInt32(dt.Rows[s]["TotalMax2"]);

                            }

                            percentage = System.Math.Round((sumGetmarks / total) * Convert.ToDecimal(100), 2);

                            break;

                        case 5:
                            int ss = r + 1;
                            row[ss] = percentage;
                            dtmain.Rows.Add(row);
                            // sb.Append("<td style='text-align:left; ' class='signborder'>"+percentage+"</td>");
                            break;
                    }

                }
                srno++;

            }

            // sb.Append("<tr>");








            #endregion endcal


            #region sort&clone
            DataView dv = dtmain.DefaultView;
            dv.Sort = "total desc";
            DataTable sortedDT = dv.ToTable();
            //  DataTable sortedDT1 = new DataTable();

            sortedDT.Columns.AddRange(new DataColumn[]
                {                                     
                    new DataColumn("rank"),
                });

            int x = 0;
            int lastMark = 0;
            int currentRank = 0;
            int atSameRank = 1;

            foreach (DataRow dr in sortedDT.Rows)
            {
                int currentMark = Convert.ToInt32(dr["total"]);

                if (currentMark != lastMark)
                {

                    dr["rank"] = currentRank + 1;
                    lastMark = currentMark;
                    currentRank++;
                }
                else
                {
                    atSameRank++;
                    dr["rank"] = currentRank;

                }

            }










            #endregion sort&clone

            #region print


            //for (int pp = 0; pp < sortedDT.Rows.Count;pp++ )
            //{
            foreach (DataRow dr in sortedDT.Rows)
            {
                //sb.Append("<tr>");
                //sb.Append("<td  class='signborder' style='font-size:10.0pt'>" + Convert.ToString(dr["rn"]) + " </td>");
                //sb.Append("<td class='signborder' style='font-size:10.0pt;text-align:left;'>" + Convert.ToString(dr["name"]) + " </td>");

                //for (int q = 1; q < dtsubwisemew.Rows.Count + 1; q++)
                //{



                //    sb.Append("<td class='signborder' style='font-size:10.0pt'>" + Convert.ToString(dr["subject" + q + ""]) + " </td>");

                //}



                //sb.Append("<td class='signborder' style='font-size:10.0pt'>" + Convert.ToString(dr["total"]) + " </td>");
                //sb.Append("<td  class='signborder' style='font-size:10.0pt'>" + Convert.ToString(dr["percantage"]) + " </td>");
                //sb.Append("<td class='signborder' style='font-size:10.0pt'>" + Convert.ToString(dr["rank"]) + " </td>");

                //sb.Append("</tr>");
            }
            //}




            #endregion print


            #region marks

            //sb.Append("</table>");
            //sb.Append("</div>");
            #endregion

            sb.Append("</div>");
            #endregion

            sb.Append("</div>");

            sb.Append("<br/>");
            sb.Append("<br/>");


            #region page break
            sb.Append("<p style='page-break-after: always;'></p>");

            #endregion


            #region Highest in subject

            string t = "";
            int n = 0;





            sb.Append("<div >");
            sb.Append("<table cellspacing='0' cellpadding='2' style='font-size:11.0pt; font-family:Calibri; width:100%;>");
            sb.Append("<tr><td style='font-size=10pt;' colspan='4' class='signborder' ><center><b>HIGHEST ACCORDIGING TO SUBJECT</b></center></td></tr>");




            sb.Append("<tr>");
            sb.Append("<td class='signborder'>Subject</td>");
            sb.Append("<td class='signborder'>Student's Name</td>");
            sb.Append("<td class='signborder'>Roll No</td>");
            sb.Append("<td class='signborder'>Marks</td>");
            sb.Append("</tr>");

            for (int z = 1; z <= dtsubjects.Rows.Count; z++)
            {
                sb.Append("<tr>");
                sb.Append("  <td colspan='1' style='width:10%' class='signborder'>    " + dtsubjects.Rows[n]["title"] + "    </td>");

                DataView dv1 = dtmain.DefaultView;
                dv1.Sort = "subject" + z + " desc";
                DataTable sortedDT1 = dv1.ToTable();

                t = "sortedDT1";

                sb.Append("<td class='signborder'>" + sortedDT1.Rows[0][1] + "</td>");

                sb.Append("<td class='signborder'>" + sortedDT1.Rows[0][0] + "</td>");

                sb.Append("<td class='signborder'>" + sortedDT1.Rows[0][z + 1] + "</td>");



                sb.Append("</tr>");

                string sqlTrunc1 = string.Format(@"drop table {0}", t);
                string sqlTrunc = operation.ExecuteScalar4Command(sqlTrunc1);


                n++;
            }



            sb.Append("</table>");
            sb.Append("</div>");

            #endregion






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