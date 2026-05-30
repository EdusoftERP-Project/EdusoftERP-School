using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.Services;
using System.Data;
using System.Globalization;
using System.Threading;
using System.Text;
using System.Reflection;
using Microsoft.Office.Interop.Word;
using PdfToImage;
using System.IO;
public partial class HR_SalarySlip : System.Web.UI.Page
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
    public static List<BusinessEntities> dropdownstaffname()
    {
        string insertname = "";
        string result = "";
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opretion = new OperationClass();

        try
        {
            if (HttpContext.Current.Session["UserID"].ToString() == "1")
            {
                insertname = string.Format(@"select DISTINCT(a.Teacher_Name),a.Teacher_Code from tblTeacherMaster a, tblPaySlip b where a.Teacher_Code=b.Teacher_Code");
            }
            else
            {
                insertname = string.Format(@"select a.Teacher_Name,b.Teacher_Code from tblTeacherMaster a,tblPaySlip b where b.Teacher_Code and a.Teacher_Code ");
            }
            //result = opretion.ExecuteScalar4Command();

            System.Data.DataTable dt = opretion.GetTable4Command(insertname);

            if (dt.Rows.Count > 0)
            {

                foreach (DataRow rows in dt.Rows)
                {


                    BusinessEntities business = new BusinessEntities();

                    business.ID = Convert.ToInt32(rows["Teacher_Code"]);
                    business.Monday = Convert.ToString(rows["Teacher_Name"]);

                    ilist.Add(business);

                }

            }


        }
        catch (Exception ex)
        {
        }
        return ilist;
    }
    [WebMethod]
    public static List<BusinessEntities> dropdownstaffyear()
    {
        string insertyear = "";
        string result = "";
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opretion = new OperationClass();

        try
        {
            if (HttpContext.Current.Session["UserID"].ToString() == "1")
            {
                insertyear = string.Format(@"select CompanyCode,acadmicyear from tblcompanymaster order by companycode desc");
            }

            System.Data.DataTable dt = opretion.GetTable4Command(insertyear);

            if (dt.Rows.Count > 0)
            {

                foreach (DataRow rows in dt.Rows)
                {
                    BusinessEntities business = new BusinessEntities();
                    business.ID = Convert.ToInt32(rows["CompanyCode"]);
                    business.Monday = Convert.ToString(rows["acadmicyear"]);

                    ilist.Add(business);

                }

            }
        }
        catch (Exception ex)
        {
        }
        return ilist;
    }
    //[WebMethod]
    //public static List<BusinessEntities> getdetails(string ProfessorName)
    //{
    //    string strmsg = "";
    //    List<BusinessEntities> ilist = new List<BusinessEntities>();
    //    OperationClass operation = new OperationClass();
    //    try
    //    {
    //        string selectstatement = string.Format(@"select a.Teacher_Name,a.Teacher_Code,b.Year,Month from tblTeacherMaster a,tblPaySlip b where b.teacher_code ='{0}' and a.Teacher_Code=b.Teacher_Code order by 1", ProfessorName);

    //        DataTable dt = operation.GetTable4Command(selectstatement);
    //        if (dt.Rows.Count > 0)
    //        {


    //            foreach (DataRow rows in dt.Rows)
    //            {


    //                BusinessEntities business = new BusinessEntities();
    //                business.ID = Convert.ToInt32(rows["Teacher_Code"]);
    //                business.Name = Convert.ToString(rows["Teacher_Name"]);
    //                business.Monday = Convert.ToString(rows["Month"]);
    //                business.Acadmicyear = Convert.ToString(rows["Year"]);
    //                ilist.Add(business);

    //            }
    //        }
    //        else
    //        {
    //            if (dt.Rows.Count == 0)
    //            {
    //                strmsg = "Error";
    //            }
    //        }


    //    }
    //    catch (Exception ex)
    //    {
    //    }
    //    return ilist;
    //}
    [WebMethod]
    public static List<BusinessEntities> Acadmicyeardetails(int Name, int AcadmicYear)
    {
        string insertyear = "";

        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opretion = new OperationClass();
        string condition = "";
        try
        {
            if (Name != 0)
            {
                condition = " and b.teacher_code=" + Name;
            }
            if (AcadmicYear != 0)
            {
                condition += " and acadmic_year=" + AcadmicYear;
            }
            string selectstatement = string.Format(@"select a.Teacher_Name,a.Teacher_Code,b.Year,Month from tblTeacherMaster a,tblPaySlip b  where
  a.Teacher_Code=b.Teacher_Code {0} order by 3", condition);
            System.Data.DataTable dt = opretion.GetTable4Command(selectstatement);

            if (dt.Rows.Count > 0)
            {

                foreach (DataRow rows in dt.Rows)
                {



                    BusinessEntities business = new BusinessEntities();
                    business.ID = Convert.ToInt32(rows["Teacher_Code"]);
                    business.Name = Convert.ToString(rows["Teacher_Name"]);
                    business.Monday = Convert.ToString(rows["Month"]);
                    business.Acadmicyear = Convert.ToString(rows["Year"]);
                    ilist.Add(business);

                }

            }

        }
        catch (Exception ex)
        {
        }
        return ilist;

    }

    [WebMethod]
    public static List<BusinessEntities> Namedetails(int Name, int AcadmicYear)
    {
        string insertyear = "";

        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opretion = new OperationClass();

        try
        {

            string selectstatement = string.Format(@"select a.Teacher_Name,a.Teacher_Code,b.Year,Month from tblTeacherMaster a,tblPaySlip b  where
a.Teacher_Code=b.Teacher_Code and b.teacher_code ='{0}' and  b.Acadmic_year={1} order by 3", Name, AcadmicYear);
            System.Data.DataTable dt = opretion.GetTable4Command(selectstatement);

            if (dt.Rows.Count > 0)
            {

                foreach (DataRow rows in dt.Rows)
                {



                    BusinessEntities business = new BusinessEntities();
                    business.ID = Convert.ToInt32(rows["Teacher_Code"]);
                    business.Name = Convert.ToString(rows["Teacher_Name"]);
                    business.Monday = Convert.ToString(rows["Month"]);
                    business.Acadmicyear = Convert.ToString(rows["Year"]);
                    ilist.Add(business);

                }

            }

        }
        catch (Exception ex)
        {
        }
        return ilist;

    }


    [WebMethod]
    public static string CreateFile(string name, string CurrMonth, int acadmin)
    {
        string strmsg = "";
        try
        {
            OperationClass operation = new OperationClass();
            string genrate = string.Format(@"select b.Teacher_Name,a.PaySlipDate,a.Teacher_Code,a.Pay_Band,a.Pay_Grade,a.Payband_increamentval,a.Payband_Percentval,
a.Dearness,a.Dearness_Percentval,a.Dearness_increamentval,a.Sub_Totalfirst,a.House_Rental,a.House_Percentval,a.House_increamentval,a.Travelling_Allowance, 
a.TotalDay,a.TotalPresentDay,a.TotalAllowance,a.Gross_Salary,a.Provident_Fund,a.Profession_Tax,a.Other_Deductions,a.Sub_Totalsecond,a.Nett,a.Month,a.Year,
c.Address,a.Other_Deductions_type from tblPaySlip a, tblTeacherMaster b,tblInterview c where b.Teacher_Name='{0}' and Month='{1}' and Year={2} and a.Teacher_Code=b.Teacher_Code", name, CurrMonth, acadmin);
            System.Data.DataTable dt = operation.GetTable4Command(genrate);
            GenerateHTML(dt);
            if (dt.Rows.Count > 0)
            {
                strmsg = "Success";
            }
            else
            {
                strmsg = "Error";
            }
        }
        catch (Exception ex)
        {

        }
        return strmsg;
    }

    public static void GenerateHTML(System.Data.DataTable dt)
    {
        OperationClass operation = new OperationClass();

        System.Data.DataTable dtvalue = dt;

        try
        {
            System.Data.DataTable dtorg = operation.GetTable4Command(string.Format(@"select trust,orgname,address,telephoneno,Emailid from tblorgmaster"));
            string path = HttpContext.Current.Server.MapPath("../Images/Picture3.png");
            string dataLogo = "";
            using (FileStream fs = new FileStream(path, FileMode.Open))
            {
                byte[] byt = new byte[fs.Length];
                fs.Read(byt, 0, (int)fs.Length);
                dataLogo = HexEncoding.ToString(byt);
            }
            StringBuilder sb = new StringBuilder();
            sb.Append("<html>");
            sb.Append("<head>");
            sb.Append(@"<style >
.tds{text-align:center;}
.capitalize{text-transform:capitalize;}
.h3{font-family:arial, 'san-sarif', calibri; font-size:19px; font-weight:bold;}
.nett{font -family:arial,'san-sarif',calibri; font-size:16px; font-weight:bold;}
.value{padding-right:40px; text-align:right;}</style>");
            sb.Append("</head>");
            sb.Append("<body>");
            sb.Append("<table border='1' cellpadding='0' cellspacing='0' width='100%'  style='font-size:14px;'>");
            sb.Append("<thead>");
            //            sb.Append("<tr><td colspan='1' style='text-align:center;' border='1'>");
            //            sb.Append("<header><hgroup>");
            //            sb.Append("<img style='width:160px;height:115px;' src=\"" + MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/Picture3.png")) + "\"/></td>");
            //            sb.Append(@"<td colspan='2' class='capitalize'><span class='capitalize'>" + dtorg.Rows[0]["trust"] + @"</span><br>
            //            <span class='h3 capitalize'>" + dtorg.Rows[0]["orgname"] + @"</span><br>
            //            <span class='capitalize'>" + dtorg.Rows[0]["address"] + @"</span>");           
            //            sb.Append("</hgroup></header>");
            //            sb.Append("</td></tr>");
            sb.Append("<tr><td colspan='3' align='center'>");
            sb.Append("<table border='0'><tr><td rowspan='5' align='left'>");
            sb.Append("<img style='width:160px;height:115px;' src=\"" + MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/Picture3.png")) + "\"/></td>");
            sb.Append("<tr><td align='center'>" + dtorg.Rows[0]["trust"] + "</td></tr>");
            sb.Append("<tr><td align='center' style='font-size:26px;font-weight:bold;'>" + dtorg.Rows[0]["orgname"] + "</td></tr>");
            sb.Append("<tr><td align='center'>" + dtorg.Rows[0]["address"] + "</td></tr>");
            sb.Append("<tr><td align='center'>EMAIL ID:-" + dtorg.Rows[0]["Emailid"] + ",&nbsp;CONTACT:-" + dtorg.Rows[0]["telephoneno"] + ".</td></tr>");
            sb.Append("</tr></table></td></tr>");
            sb.Append("</thead>");
            sb.Append("<tbody>");
            sb.Append("<tr><td class='capitalize'>employee name: " + dtvalue.Rows[0]["Teacher_Name"] + "</td>");
            string Joiningdate = operation.ExecuteScalar4Command(string.Format("select convert(varchar,InterviewDate,103) from tblOfferLetter where professor_name='" + Convert.ToString(dtvalue.Rows[0]["Teacher_Name"]).ToLower() + "'"));
            sb.Append("<td style='width:50%;'></td><td class='capitalize'>date of joining:" + Joiningdate + "</td></tr></tr>");
            sb.Append("<tr><td class='capitalize' colspan='3'>Address: " + dtvalue.Rows[0]["Address"] + "</td></tr>");
            sb.Append("<tr><td colspan='3' class='tds'>Pay Slip for the month of<b> " + dtvalue.Rows[0]["Month"] + "(" + dtvalue.Rows[0]["Year"] + ")</b></td></tr>");
            sb.Append("<tr><td class='capitalize' colspan='2' align='left'>pay band</td>");
            sb.Append("<td class='value'>" + Convert.ToDecimal(dtvalue.Rows[0]["Payband_increamentval"]) + "</td></tr>");
            sb.Append("<tr><td class='capitalize' colspan='2' align='left'>grade pay</td>");
            sb.Append("<td class='value'>" + Convert.ToDecimal(dtvalue.Rows[0]["Pay_Grade"]) + "</td></tr>");
            sb.Append("<tr><td class='capitalize' colspan='2' align='left'>dearness allowance</td>");
            sb.Append("<td class='value'>" + Convert.ToDecimal(dtvalue.Rows[0]["Dearness_increamentval"]) + "</td></tr>");
            sb.Append("<tr><td class='capitalize' colspan='2' align='left'>sub total</td>");
            sb.Append("<td class='value'>" + Convert.ToDecimal(dtvalue.Rows[0]["Sub_Totalfirst"]) + "</td></tr>");
            sb.Append("<tr><td class='capitalize' colspan='2' align='left'>house rental allowance</td>");
            sb.Append("<td class='value'>" + Convert.ToDecimal(dtvalue.Rows[0]["House_increamentval"]) + "</td></tr>");
            sb.Append("<tr><td class='capitalize' colspan='2' align='left'>travelling allowance</td>");
            sb.Append("<td class='value'>" + Convert.ToDecimal(dtvalue.Rows[0]["TotalAllowance"]) + "</td></tr>");
            sb.Append("<tr><td class='capitalize' colspan='2' align='left'>gross</td>");
            sb.Append("<td class='value'>" + Convert.ToDecimal(dtvalue.Rows[0]["Gross_Salary"]) + "</td></tr>");
            sb.Append("<tr><td class='capitalize h3' colspan='3'>less</td></tr>");
            sb.Append("<tr><td class='capitalize' colspan='2' align='left'>provident fund</td>");
            sb.Append("<td class='value'>" + Convert.ToDecimal(dtvalue.Rows[0]["Provident_Fund"]) + "</td></tr>");
            sb.Append("<tr><td class='capitalize' colspan='2' align='left'>profession tax</td>");
            sb.Append("<td class='value'>" + Convert.ToDecimal(dtvalue.Rows[0]["Profession_Tax"]) + "</td></tr>");
            sb.Append("<tr><td class='capitalize' colspan='2' align='left'>other deductions&emsp;(" + dtvalue.Rows[0]["Other_Deductions_type"] + ")</td>");
            sb.Append("<td class='value'>" + Convert.ToDecimal(dtvalue.Rows[0]["Other_Deductions"]) + "</td></tr>");
            sb.Append("<tr><td class='capitalize' colspan='2' align='left'>sub total</td>");
            sb.Append("<td class='value'>" + Convert.ToDecimal(dtvalue.Rows[0]["Sub_Totalsecond"]) + "</td></tr>");
            sb.Append("<tr><td class='capitalize' colspan='2' align='left'>nett</td>");
            sb.Append("<td class='value'>" + Convert.ToDecimal(dtvalue.Rows[0]["Nett"]) + "</td></tr>");
            sb.Append("</tbody>");
            sb.Append("</table>");
            sb.Append("Salary Slip is system generated so sign is not required.");
            sb.Append("</body>");
            sb.Append("</html>");
            if (!Directory.Exists(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"])))
                Directory.CreateDirectory(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]));

            FileInfo ff = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]) + "/" + "PaySlip.html");
            FileInfo ff1 = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/") + "PaySlip.html");
            if (ff.Exists)
                ff.Delete();
            if (ff1.Exists)
                ff1.Delete();

            //StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]) + "/" + FileName + ".xls", false);
            StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + "PaySlip.html", false);
            StreamWriter sw1 = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]) + "/" + "PaySlip.html", false);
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
    public static string MakeImageSrcData(string filename)
    {
        FileStream fs = new FileStream(filename, FileMode.Open, FileAccess.Read);
        byte[] filebytes = new byte[fs.Length];
        fs.Read(filebytes, 0, Convert.ToInt32(fs.Length));
        return "data:image/png;base64," +
          Convert.ToBase64String(filebytes, Base64FormattingOptions.None);
    }
}