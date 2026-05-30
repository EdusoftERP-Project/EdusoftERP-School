using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Web.Services;
using System.Text;
using System.IO;


public partial class Document_BoardTopperDocument : System.Web.UI.Page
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
            //if (Standard.ToLower() != "select" && Standard != "0")
            //{
            //    Condition += " and class='" + Standard + "'";
            //    Condition1 += " and f.class_name='" + Standard + "'";
            //}

//            select distinct a.student_code,a.outof,a.Total,a.Division,a.student_Name,
//b.res_address, isnull(b.Self_Moblie_Number,0) 'Self_Mobile',isnull(b.Mother_Mobile_Number,0) 'Mother_Mobile',isnull(b.Father_Mobile_number,0) 'Father_Mobile',
//cnt=round((convert(float,a.Total)/convert(float,a.outof))*100,2 )
//from tblsscmarksentry a,tblstudentmaster b,tbladmissionfeemaster c
//where a.Acadmic_year=6 and a.student_code=b.Student_Code and CONVERT(varchar,a.student_code)=Applicant_type  and a.Acadmic_year=c.Acadmic_Year and 
//((convert(float,a.Total)/convert(float,a.outof))*100)>60 order by a.total desc


            Statement = string.Format(@"select  distinct top 10 a.student_code,a.outof,a.Total,a.Division,a.student_name,
b.res_address, isnull(b.Self_Moblie_Number,0) 'Self_Mobile',isnull(b.Mother_Mobile_Number,0) 'Mother_Mobile',isnull(b.Father_Mobile_number,0) 'Father_Mobile',
percentage=round((convert(float,a.Total)/convert(float,a.outof))*100,2)
from tblsscmarksentry a,tblstudentmaster b,tbladmissionfeemaster c
where a.Acadmic_year={0} and a.student_code=b.Student_Code and CONVERT(varchar,a.student_code)=Applicant_type {1} and a.Acadmic_year=c.Acadmic_Year and 
((convert(float,a.Total)/convert(float,a.outof))*100) > 60 order by a.total desc", Convert.ToInt32(HttpContext.Current.Session["year"]),Condition);


//            Statement = string.Format(@"select distinct Applicant_no,TotalMarks,StudentTotalMrks,c.Division,UPPER(LTRIM(rtrim(b.SurName))+' '+LTRIM(rtrim(b.Name))+' '+LTRIM(rtrim(b.Father_Name))) Name,
//res_address, isnull(Self_Moblie_Number,0) 'Self_Mobile',isnull(Mother_Mobile_Number,0) 'Mother_Mobile',isnull(Father_Mobile_number,0) 'Father_Mobile',
//cnt=(convert(float,StudentTotalMrks)/convert(float,TotalMarks))*100 
//from tblssctopper a,tblstudentmaster b,tbladmissionfeemaster c
//where a.Acadmic_year={0} and a.Applicant_no=b.Student_Code and CONVERT(varchar,Applicant_no)=Applicant_type {1} and a.Acadmic_year=c.Acadmic_Year and class=class_name and
//((convert(float,StudentTotalMrks)/convert(float,TotalMarks))*100) > 90", Convert.ToInt32(HttpContext.Current.Session["year"]), Condition);
            DataTable dta = operation.GetTable4Command(Statement);
            //HttpContext.Current.Session["dt"] = dta.DefaultView.ToTable(true, "Applicant_no", "Name", "Division", "TotalMarks", "StudentTotalMrks", "cnt", "res_address", "Self_Mobile", "Mother_Mobile", "Father_Mobile");
            if (dta.Rows.Count > 0)
            {
                dtadmin.Columns.AddRange(new DataColumn[]
                {
                    new DataColumn("SR No."),new DataColumn("Name"),new DataColumn("Division"),//2
                    new DataColumn("TotalMarks"),new DataColumn("StudentTotalMrks"),//4
                    new DataColumn("cnt"),new DataColumn("res_address"),//6
                    new DataColumn("Father_Mobile"),new DataColumn("Applicant_no"),//8
                   new DataColumn("Self_Mobile"),new DataColumn("Mother_Mobile"),//10
                });

                DataView dvfilter = new DataView(dta);
                int counts = 1;
                DataTable dt = dvfilter.ToTable(true, "student_code", "Division", "student_name");
                foreach (DataRow rows in dt.Rows)
                {
                    dvstudentwise = new DataView(dta, " student_code='" + Convert.ToString(rows["student_code"]) + "' ", "Division", DataViewRowState.OriginalRows);

                    DataTable dtmks = operation.GetTable4Command(string.Format(@"select distinct Student_Code from tblSSSCStudentEntry 
                                where (Remark='f' or Remark='A') and Student_Code={0} and acadmic_year={1}",
                                                         Convert.ToString(rows["student_code"]), Convert.ToInt32(HttpContext.Current.Session["year"])));
                    DataRow row1 = dtadmin.NewRow();
                    if (dtmks.Rows.Count == 0)
                    {
                        foreach (DataRow rr in dvstudentwise.ToTable().Rows)
                        {
                            row1[0] = counts++; row1[1] = rr["student_Name"];
                            row1[2] = rr["Division"]; row1[3] = rr["outof"]; row1[4] = rr["Total"];
                            row1[5] = rr["percentage"]; row1[6] = rr["res_address"]; row1[7] = rr["Father_Mobile"];
                            row1[8] = rr["student_code"]; row1[9] = rr["Self_Mobile"]; row1[10] = rr["Mother_Mobile"];
                        }
                        dtadmin.Rows.Add(row1);
                    }
                    HttpContext.Current.Session["dt"] = dtadmin;
                }

                foreach (DataRow row in dtadmin.Rows)
                {
                    BusinessEntities business = new BusinessEntities();

                    business.StudentCode = Convert.ToString(row["Applicant_no"]);
                    business.Division = Convert.ToString(row["Division"]);
                    business.Name = Convert.ToString(row["Name"]);
                    business.Total1 = Convert.ToInt32(row["TotalMarks"]);
                    business.Total2 = Convert.ToInt32(row["StudentTotalMrks"]);
                    business.LateFee = decimal.Round(Convert.ToDecimal(row["cnt"]), 2, MidpointRounding.AwayFromZero);
                    business.Address = Convert.ToString(row["res_address"]);
                    string sph = "", fph = "", mph = "", call = "";
                    if (row["Self_Mobile"] != null || row["Self_Mobile"] != "0")
                        if (Convert.ToString(row["Self_Mobile"]).Length > 9)
                            sph = Convert.ToString(row["Self_Mobile"]);
                    if (row["Father_Mobile"] != null || row["Father_Mobile"] != "0")
                        if (Convert.ToString(row["Father_Mobile"]).Length > 9)
                            fph = Convert.ToString(row["Father_Mobile"]);
                    if (row["Mother_Mobile"] != null || row["Mother_Mobile"] != "0")
                        if (Convert.ToString(row["Mother_Mobile"]).Length > 9)
                            mph = Convert.ToString(row["Mother_Mobile"]);
                    if (sph != "")
                        call = (sph).Trim();
                    else if (sph == "" && fph != "")
                        call = fph.Trim();
                    else if (fph == "" && mph != "" && sph == "")
                        call = mph.Trim();

                    business.FatherMobile = call;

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
    public static string CreateCategorywiseinHtml()
    {
        string strmsg = "Error";
        try
        {
            OperationClass operation = new OperationClass();
            DataTable dta = (DataTable)HttpContext.Current.Session["dt"];
           ListofTopper(dta, "ListofTopper");
        }
        catch (Exception es)
        {

        }
        return strmsg;
    }

    public static void ListofTopper(DataTable dt, string FileName)
    {
        try
        {
            Int32 i = 0;
            OperationClass operation = new OperationClass();
            string dataLogo = "";
            string path = HttpContext.Current.Server.MapPath("../Images/Picture3.png");

            using (FileStream fs = new FileStream(path, FileMode.Open))
            {
                byte[] byt = new byte[fs.Length];
                fs.Read(byt, 0, (int)fs.Length);
                dataLogo = HexEncoding.ToString(byt);
            }
            if (!Directory.Exists(HttpContext.Current.Server.MapPath("../reportfiles/")))
                Directory.CreateDirectory(HttpContext.Current.Server.MapPath("../reportfiles/"));
            FileInfo ff = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/" + FileName + ".html"));
            if (ff.Exists)
                ff.Delete();


            string schoolName = string.Format(@"select companyname from tblcompanymaster where isselected=1");
            string name = operation.ExecuteScalar4Command(schoolName);
            string schoolAddress = string.Format(@"select address from tblcompanymaster where isselected=1");
            string address = operation.ExecuteScalar4Command(schoolAddress);
            string Acadmic = operation.ExecuteScalar4Command(string.Format(@"select acadmicyear from tblcompanymaster where isselected=1"));
            StringBuilder sb = new StringBuilder();
            DataTable dtGetWorkingDay = new DataTable();

            DataView dvV = new DataView(dt);
            DataTable dtfiler = dvV.ToTable(true, "Applicant_no", "Name");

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
            sb.Append("<td rowspan='3' style='text-align:left; width:15%; display: table-header-group;' >");
            // sb.Append("<img style='width:160px;height:115px;' src=\"" + MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/Picture3.jpg")) + "\"/></td>");
            sb.Append(@"<td style='font-family:Lucida Fax; font-size:14pt; text-align:center;'>
<span style='font-size:15.5pt;font-weight:bold;'>" + name + "<span style='list-style-type:none;display: list-item;font-family:Times New Roman;font-size:11pt;font-weight:bold;'>" + address + "</span></span></td>");
            //sb.Append("<td style='font-family:Lucida Fax; font-size:14pt; text-align:center;'>" + name + "</td>");
            //sb.Append("<td rowspan='3' style='text-align:left; width:15%;' ></td>");
            sb.Append("</tr>");
            //sb.Append("<tr><td style='font-family:Lucida Fax; font-size:10pt; text-align:center;'  >" + address + "</td></tr>");

            //sb.Append("<tr><td style='font-family:Lucida Fax; font-size:12pt; text-align:center;' >&nbsp;</td></tr>");
            sb.Append("<br/>");
            sb.Append("</table>");
            sb.Append("<center><font size='5px';family='calibri'>SSC RESULT (" + Convert.ToString(Acadmic) + ")</font></center>");
            sb.Append("<center><font size='5px';family='calibri'>LIST OF TOPPERS ABOVE 90%</font></center>");
            sb.Append("<div>");
            sb.Append("<table cellSpacing='0' cellPadding='2' style='font-size:11.0pt; font-family:Calibri; width:100%;'>");
            sb.Append("<tr>");
            sb.Append("<td style=' width:6%;font-weight:bold;' class='righttopborder'>Sr No.</td>");
            sb.Append("<td style=' width:25%;font-weight:bold;' class='righttopborder'>Student' s Name</b></td>");
            sb.Append("<td style=' width:6%;font-weight:bold;' class='righttopborder'>DIV</td>");
            sb.Append("<td style=' width:6%;font-weight:bold;' class='righttopborder'>Marks Out of " + Convert.ToInt32(dt.Rows[0]["TotalMarks"]) + "</td>");
            sb.Append("<td style=' width:6%;font-weight:bold;' class='righttopborder'>Percent <br /> %</td>");
            sb.Append("<td style=' width:30%;font-weight:bold;' class='righttopborder'>Address</td>");
            sb.Append("<td style=' width:21%;font-weight:bold;' class='righttopborder'>Contact NO</td>");
            sb.Append("</tr>");

            Int32 os = 10;
            int iw = 1, v = 0;
            for (v = 0; v < dt.Rows.Count; v++)
            {
                DataView dvdetails = new DataView(dt, "Applicant_no=" + Convert.ToString(dtfiler.Rows[v][0]), "", DataViewRowState.CurrentRows);
                DataTable dtnew = dvdetails.ToTable();
                if (v >= os)
                {
                    if (v == os)
                    {
                        sb.Append("<div style='font-size:8.0pt; font-family:Calibri; border: solid 1px;'>");
                        sb.Append("<table cellSpacing='0' cellPadding='2' style='font-size:30.0pt; font-family:Lucida Fax; width:100%;'>");
                        sb.Append("<tr>");
                        sb.Append("<td rowspan='3' style='text-align:left; width:15%; display: table-header-group;' >");
                        // sb.Append("<img style='width:160px;height:115px;' src=\"" + MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/Picture3.png")) + "\"/></td>");
                        sb.Append("<td style='font-family:Lucida Fax; font-size:14pt; text-align:center;'>" + name + "</td>");
                        sb.Append("<td rowspan='3' style='text-align:left; width:15%;' ></td>");
                        sb.Append("</tr>");
                        sb.Append("<tr><td style='font-family:Lucida Fax; font-size:10pt; text-align:center;'  >" + address + "</td></tr>");
                        sb.Append("<tr><td style='font-family:Lucida Fax; font-size:12pt; text-align:center;' >&nbsp;</td></tr>");
                        sb.Append("<br/>");
                        sb.Append("</table>");
                        sb.Append("<center><font size='5px';family='calibri'>SSC RESULT (" + Convert.ToString(Acadmic) + ")</font></center>");
                        sb.Append("<center><font size='5px';family='calibri'>LIST OF TOPPERS ABOVE 90%</font></center>");
                        sb.Append("<div>");
                        sb.Append("<table cellSpacing='0' cellPadding='2' style='font-size:11.0pt; font-family:Calibri; width:100%;'>");
                        os = os + 10;
                        sb.Append("<tr>");
                        sb.Append("<td style=' width:6%;font-weight:bold;' class='righttopborder'>Sr No.</td>");
                        sb.Append("<td style=' width:25%;font-weight:bold;' class='righttopborder'>Student' s Name</b></td>");
                        sb.Append("<td style=' width:6%;font-weight:bold;' class='righttopborder'>DIV</td>");
                        sb.Append("<td style=' width:6%;font-weight:bold;' class='righttopborder'>Marks Out of " + Convert.ToInt32(dt.Rows[v]["TotalMarks"]) + "</td>");
                        sb.Append("<td style=' width:6%;font-weight:bold;' class='righttopborder'>Percent <br /> %</td>");
                        sb.Append("<td style=' width:30%;font-weight:bold;' class='righttopborder'>Address</td>");
                        sb.Append("<td style=' width:21%;font-weight:bold;' class='righttopborder'>Contact No</td>");
                        sb.Append("</tr>");
                    }
                    if ((v + 1) == dtfiler.Rows.Count)
                    {
                        sb.Append("<tr>");
                        sb.Append("<td style=' width:6%;font-weight:bold;' class='righttopborder'>" + iw++ + "</td>");
                        sb.Append("<td style=' width:25%;font-weight:bold;text-align:left;' class='righttopborder'>" + Convert.ToString(dt.Rows[v]["Name"]) + "</td>");
                        sb.Append("<td style=' width:6%;font-weight:bold;' class='righttopborder'>" + Convert.ToString(dt.Rows[v]["Division"]) + "</td>");
                        sb.Append("<td style=' width:6%;font-weight:bold;' class='righttopborder'>" + Convert.ToInt32(dt.Rows[v]["StudentTotalMrks"]) + "</td>");
                        sb.Append("<td style=' width:6%;font-weight:bold;' class='righttopborder'>" + decimal.Round(Convert.ToDecimal(dt.Rows[v]["cnt"]), 2, MidpointRounding.AwayFromZero) + "</td>");
                        sb.Append("<td style='  width:30%;font-weight:bold;text-transform: uppercase;text-align:left;font-size:11px;' class='righttopborder'>" + Convert.ToString(dt.Rows[v]["res_address"]) + "</td>");
                        if (Convert.ToInt64(dt.Rows[v]["Mother_Mobile"]) > 0 && Convert.ToString(dt.Rows[v]["Mother_Mobile"]) != "")
                            sb.Append("<td style=' width:21%;font-weight:bold;text-align:left;font-size:12px;' class='righttopborder'>" + Convert.ToString(dt.Rows[v]["Self_Mobile"]) + "/" + Convert.ToString(dt.Rows[v]["Mother_Mobile"]) + "</td>");
                        else if (Convert.ToInt64(dt.Rows[v]["Father_Mobile"]) > 0 && Convert.ToString(dt.Rows[v]["Father_Mobile"]) != "")
                            sb.Append("<td style=' width:21%;font-weight:bold;text-align:left;font-size:12px;' class='righttopborder'>" + Convert.ToString(dt.Rows[v]["Self_Mobile"]) + "/" + Convert.ToString(dt.Rows[v]["Father_Mobile"]) + "</td>");
                        else
                            sb.Append("<td style=' width:21%;font-weight:bold;text-align:left;font-size:12px;' class='righttopborder'>" + Convert.ToString(dt.Rows[v]["Self_Mobile"]) + "</td>");
                        sb.Append("</tr>");
                    }
                }
                else
                {
                    sb.Append("<tr>");
                    sb.Append("<td style=' width:6%;font-weight:bold;' class='righttopborder'>" + iw++ + "</td>");
                    sb.Append("<td style=' width:25%;font-weight:bold;text-align:left;' class='righttopborder'>" + Convert.ToString(dt.Rows[v]["Name"]) + "</td>");
                    sb.Append("<td style=' width:6%;font-weight:bold;' class='righttopborder'>" + Convert.ToString(dt.Rows[v]["Division"]) + "</td>");
                    sb.Append("<td style=' width:6%;font-weight:bold;' class='righttopborder'>" + Convert.ToInt32(dt.Rows[v]["StudentTotalMrks"]) + "</td>");
                    sb.Append("<td style=' width:6%;font-weight:bold;' class='righttopborder'>" + decimal.Round(Convert.ToDecimal(dt.Rows[v]["cnt"]), 2, MidpointRounding.AwayFromZero) + "</td>");
                    sb.Append("<td style=' width:30%;font-weight:bold;text-transform: uppercase;text-align:left;font-size:11px;' class='righttopborder'>" + Convert.ToString(dt.Rows[v]["res_address"]) + "</td>");
                    if (Convert.ToInt64(dt.Rows[v]["Mother_Mobile"]) > 0 && Convert.ToString(dt.Rows[v]["Mother_Mobile"]) != "")
                        sb.Append("<td style=' width:21%;font-weight:bold;text-align:left;font-size:12px;' class='righttopborder'>" + Convert.ToString(dt.Rows[v]["Self_Mobile"]) + "/" + Convert.ToInt64(dt.Rows[v]["Mother_Mobile"]) + "</td>");
                    else if (Convert.ToInt64(dt.Rows[v]["Father_Mobile"]) > 0 && Convert.ToString(dt.Rows[v]["Father_Mobile"]) != "")
                        sb.Append("<td style=' width:21%;font-weight:bold;text-align:left;font-size:12px;' class='righttopborder'>" + Convert.ToString(dt.Rows[v]["Self_Mobile"]) + "/" + Convert.ToInt64(dt.Rows[v]["Father_Mobile"]) + "</td>");
                    else
                        sb.Append("<td style=' width:21%;font-weight:bold;text-align:left;font-size:12px;' class='righttopborder'>" + Convert.ToString(dt.Rows[v]["Self_Mobile"]) + "</td>");
                    sb.Append("</tr>");
                    if (os - (v + 1) == 0)
                    {
                        sb.Append("</table>");
                        sb.Append("</div>");
                        sb.Append("</div>");
                        sb.Append("<p style='page-break-after:always'></p>");
                    }
                }
            }

            if (os - (v + 1) != 0)
            {
                sb.Append("</table>");
                sb.Append("</div>");
                sb.Append("</div>");
            }
            using (StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + FileName + ".html", false))
            {
                sw.WriteLine(sb);
                sw.Close();
                sb = null;
            }
        }
        catch (Exception es)
        {

        }

    }

}