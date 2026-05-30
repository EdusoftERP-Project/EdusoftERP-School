using System;
using System.Collections.Generic;
using System.Web;
using System.Data;
using System.Web.Services;
using System.Text;
using System.IO;
using iTextSharp.text;
using iTextSharp.text.html.simpleparser;

public partial class HR_MakeSalaryslip : System.Web.UI.Page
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
    public static string GetApplicationForm(string ID ,string month)
    {        
        string strREsult = "";     
        createStaticHTML(ID, "StaffMakeSalarySlip",month);
        return strREsult;
    }

    //start 
    [WebMethod]
    public static void Print()
    {
        try
        {
            OperationClass operation = new OperationClass();
            HR_MakeSalaryslip pr = new HR_MakeSalaryslip();
            DataTable Make = (DataTable)HttpContext.Current.Session["dt"];
            pr.Payble (Make, "StaffMakeSalarySlip", "Staff Make Salary Slip", 0);

        }
        catch (Exception m)
        {
            throw;
        }
    }
    public static void createStaticHTML( string ID, string FileName, string month)
    {
        OperationClass soni = new OperationClass();
        StringBuilder sb = new StringBuilder();
        string paydays = "";
        OperationClass operation = new OperationClass();
        decimal Total = 0, NewAmount = 0, GrandTotal = 0;
        try
        {
            DataTable dt1 = (DataTable)HttpContext.Current.Session["dt"];
            if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
                operation.AcadmicYear();
            DataTable dt = operation.GetTable4Command(string.Format(@"select distinct staffid,b.name,TotalDays,Present,Absent,Granted 'LeaveGranted',LeaveBalance,SalaryMonth,
designation,Department,Convert(varchar,Application_Date,103)Application_Date,upper(station)station,Staff_Type,Basic,TotalPayDay,Payble as NetPayble,--NetPayble,
HRA,Special,Medical,Travel,Phone,PT,'0' 'Advance',a.HD_LATE as 'Late/HD' from tbl_HRStaffSalaryReceipt as a
inner join tbl_hrstaffnew as b on staffid=Staff_ID and acadmic_year=AcadmicYear and isnull(b.iscancelled,0)!=1
left join tbl_HRStaffSalary as c on StaffSalaryId=Staff_ID and StaffSalaryId=staffid
and acadmic_year=AcadmicYear where AcadmicYear={0} and AcadmicYear=acadmic_year
 and staff_id={1} and SalaryMonth={2}", Convert.ToString(HttpContext.Current.Session["Year"]), ID,month));
            
            DataTable dttotal = operation.GetTable4Command(string.Format(@"select isnull(sum(Basic+HRA+Medical+Special+Phone+Travel),0) as 'Total' 
from tbl_HRStaffSalary where StaffSalaryId={0}",ID));

            DataTable dtorg = operation.GetTable4Command(string.Format(@"Select * from tblcompanymaster"));
            if (dt.Rows.Count < 65536)
            {
                string address = Convert.ToString(dtorg.Rows[0]["address"]);
                var str = address.Split(','); string a = "", b = "";
                for (int ie = 0; ie < str.Length; ie++)
                {
                    if (ie > 2)
                        b = b + " " + str[ie];
                    else if (ie < 3)
                        a = a + " " + str[ie];
                }

                sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
                sb.Append("<Html><head>");

                sb.Append("<style type=\"text/css\">");

                sb.Append(".tdleft { border: solid 1px; border-left: none;}");
                sb.Append(".tdtop { border: solid 1px; border-top: none;}");
                sb.Append(".tdtopleft{border: solid 1px; border-left: none;border-top: none;}");
                sb.Append(".tdall{border: solid 1px;}");
                sb.Append(".tdbottomleft{border: solid 1px; border-bottom: none; border-left: none;}");

                sb.Append("</style>");
                sb.Append("</head>");
                sb.Append("<body>");
                sb.Append("<div style='border:solid 1px black; width: 1000px;'>");

                sb.Append("<header valign='top'>");
                sb.Append("<Table border='0' cellspacing='0' cellpadding='0' style='font-size:10.5pt; font-family:Book Antiqua; width:100%;background:white;'>");
                sb.Append("<Tr><Td align='center' rowspan='1' style='margin:0px;'>");
                sb.Append("<img style='width:85px; margin:0px; height:80px;' src=\"" + operation.MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/Picture3.png")) + "\"/></td>");
                sb.Append("<Td align='left' style='padding-left: 20px;'>");

                sb.Append("<tr><Td align='center' style='word-wrap: break-word; margin-top:0px; color:#03789c;  padding-left: 20px;'>" + Convert.ToString(dtorg.Rows[0]["CompanyName"]) + "</Td></Tr>");

                sb.Append("<tr><Td align='center' style='word-wrap: break-word; margin-top:0px; color:#03789c;  padding-left: 20px;'>" + Convert.ToString(dtorg.Rows[0]["address"]) + "</Td></Tr>");

                sb.Append("<tr><Td  align='center' style='word-wrap: break-word; margin-top:0px; color:#03789c; padding-left: 20px;'>Tel: " + Convert.ToString(dtorg.Rows[0]["phonenumber"]) + "</Td></Tr>");
                sb.Append("</td></tr></Table>");

                sb.Append("</header>");
                //sb.Append("<center><img style='width:85px; margin:0px; height:80px;' src=\"" + operation.MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/Picture3.png")) + "\"/>");

                //sb.Append("<span  style='Aligin:center;text-align:center;'>" + Convert.ToString(dtorg.Rows[0]["CompanyName"]) + "</span> </center> ");

                //sb.Append("<span  style='Aligin:center;text-align:center;'>" + Convert.ToString(dtorg.Rows[0]["address"]) + "</span>");
                //sb.Append("<span   style='Aligin:center;text-align:center;'>Tel: " + Convert.ToString(dtorg.Rows[0]["phonenumber"]) + "</span>");

                string MonthCst = operation.GetRahul(Convert.ToString(dt.Rows[0]["SalaryMonth"]));
                sb.Append("<div style='border-top:solid 1px black;'>");
                sb.Append("<table> <tr><td style='font-size:20px; font-family:Book Antiqua;'><b>&nbsp;Payble Salary Details</b></td><td align='right' style='font-size:20px;font-family:Book Antiqua;padding-left: 500px;'><b>&nbsp;Month : "+ MonthCst + "</b></td></tr></table></div>");


                sb.Append("<table style='width:100%;font-size:14.0pt; font-family:Book Antiqua;' align='center'cellspacing='0' cellpadding='0'>");
                sb.Append("<tr><td colspan='12'style='border-top:solid 1px black'></td><tr>");
                //sb.Append("<tr><td  colspan='3' style='width: 50px;'>&nbsp;Total Days</td><td style='width: 50px;'>:&nbsp;" + Convert.ToString(dt.Rows[0]["TotalDays"]) + "</td> <td></td><td style='width: 100px;' align='left';>Present</td><td style='width: 50px;'>:&nbsp;" + Convert.ToString(dt.Rows[0]["Present"]) + "</td><td style='width: 100px;' align='left'; >Absent</td><td style='width: 50px;'>:&nbsp;" + Convert.ToString(dt.Rows[0]["Absent"]) + "</td><td  colspan='2' style='width: 50px;' align=''; > Leave Grant</td><td style='width: 50px;'>:&nbsp;" + Convert.ToString(dt.Rows[0]["LeaveGranted"]) + "</td><td style='width: 110px;' align='left'; > Balance :&nbsp;" + Convert.ToString(dt.Rows[0]["LeaveBalance"]) + "</td><td style='width: 100px;'></td><tr>");
                sb.Append("<tr><td style='width: 100px;'>&nbsp;Total Days</td><td style='width: 50px;'>:&nbsp;" + Convert.ToString(dt.Rows[0]["TotalDays"]) + "</td> <td style='width: 100px;' align='right'>Present</td><td style='width: 50px;'>:&nbsp;" + Convert.ToString(dt.Rows[0]["Present"]) + "</td><td style='width: 100px;' align='right'>Absent</td><td style='width: 50px;'>:&nbsp;" + Convert.ToString(dt.Rows[0]["Absent"]) + "</td><td style='width: 100px;' align='right'> Late/HD</td><td style='width: 50px;'>:&nbsp;" + Convert.ToString(dt.Rows[0]["Late/HD"]) + "</td><td style='width: 130px;'align='right' > Leave Grant</td><td style='width: 50px;'>:&nbsp;" + Convert.ToString(dt.Rows[0]["LeaveGranted"]) + "</td><td style='width: 185px;' align='right'> Balance :&nbsp;" + Convert.ToString(dt.Rows[0]["LeaveBalance"]) + "</td><td style='width: 50px;'></td><tr>");
                sb.Append("<tr><td colspan='12'style='border-top:solid 1px black'></td><tr>");
                sb.Append("</table>");
                sb.Append("<table   style='width:100%;font-size:14.0pt; font-family:Book Antiqua;' align='center' cellspacing='0' cellpadding='0'>");



                sb.Append("<tr> <td   colspan='2' style='width: 100px;border-right:solid 1px black'>&nbsp;Employee ID</td> <td></td> <td  style='border-right: 1px solid black;'> &nbsp;" + Convert.ToString(dt.Rows[0]["staffid"]) + "</td><td colspan='2' style='width: 100px;border-right:solid 1px black' >&nbsp;Designation</td><td  colspan='2' style='width: 100px;'>&nbsp;" + Convert.ToString(dt.Rows[0]["designation"]) + "</td></tr>");
                sb.Append("<tr> <td   colspan='2' style='width: 100px;border-right:solid 1px black'>&nbsp;Name</td><td></td> <td  style='width: -1px;border-right:solid 1px black'> &nbsp;" + Convert.ToString(dt.Rows[0]["name"]) + " </td><td colspan='2' style='width: 100px;border-right:solid 1px black' >&nbsp;Payable Days</td><td colspan='2' style='width: 100px;'>&nbsp;" + Convert.ToString(dt.Rows[0]["TotalPayDay"]) + " </td></tr>");
                sb.Append("<tr> <td   colspan='2' style='width: 100px;border-right:solid 1px black'>&nbsp;Department</td><td></td><td  style='width: -1px;border-right:solid 1px black'>&nbsp;" + Convert.ToString(dt.Rows[0]["Department"]) + " </td>  <td colspan='2' style='width: 100px;border-right:solid 1px black' >&nbsp;Date Of Joining</td><td colspan='2' style='width: 100px;'>&nbsp;" + Convert.ToString(dt.Rows[0]["Application_Date"]) + " </td></tr>");
                sb.Append("<tr> <td   colspan='2' style='width: 100px;border-right:solid 1px black'>&nbsp;Location</td><td></td><td  style='width: -1px;border-right:solid 1px black'> &nbsp;" + Convert.ToString(dt.Rows[0]["station"]) + " </td>  <td colspan='2' style='width: 100px;border-right:solid 1px black' >&nbsp;Designation</td><td colspan='2' style='width: 100px;'>&nbsp;" + Convert.ToString(dt.Rows[0]["Staff_Type"]) + "</td><td></td></tr>");
                sb.Append("</table>");
                sb.Append("<table   style='width:100%;font-size:14.0pt; font-family:Book Antiqua;' align='center' cellspacing='0' cellpadding='0'>");
                sb.Append("<tr><td colspan='9' style='border-top:solid 1px black'></td><tr>");
                sb.Append("<tr> <td colspan='3' style='width: 100px;border-right:solid 1px black'><b>&nbsp;Earning Head</b></td> <td colspan='1'style='border-right: 1px solid black;' ><b>&nbsp;Month's</b> </td> <td colspan='2' style='width: 100px;border-right:solid 1px black'><b>&nbsp;Deductions</b></td><td colspan='1' style='text-align:right;'><b>Month</b></td><tr>");
                sb.Append("<tr><td colspan='9' style='border-top:solid 1px black'></td><tr>");

                sb.Append("<tr> <td colspan='3' style='width: 100px;border-right:solid 1px black'>&nbsp;Basic</td><td align='right' style='border-right:solid 1px black'> " + Convert.ToString(dt.Rows[0]["Basic"]) + "</td> <td>&nbsp;Profession Tax</td><td style='width: 100px;border-right:solid 1px black'></td><td align='right'> " + Convert.ToString(dt.Rows[0]["PT"]) + "</td></tr>");
                sb.Append("<tr> <td colspan='3' style='width: 100px;border-right:solid 1px black'>&nbsp;House Rent Allowance</td> <td align='right' style='border-right:solid 1px black'>" + Convert.ToString(dt.Rows[0]["HRA"]) + "</td> <td>&nbsp;Absent</td><td style='width: 100px;border-right:solid 1px black'></td><td align='right'>" + Convert.ToString(dt.Rows[0]["Absent"]) + " </td> </tr>");
                sb.Append("<tr> <td colspan='3' style='width: 100px;border-right:solid 1px black'>&nbsp;Specical Allowance</td>  <td align='right' style='border-right:solid 1px black'>" + Convert.ToString(dt.Rows[0]["Special"]) + "</td> <td>&nbsp;Advance</td><td  style='width: 100px;border-right:solid 1px black' ></td><td align='right'> 0</td></tr>");

                sb.Append("<tr> <td colspan='3' style='width: 100px;border-right:solid 1px black'>&nbsp;Medial Allowance</td> <td align='right' style='border-right:solid 1px black'>" + Convert.ToString(dt.Rows[0]["Medical"]) + "</td>             <td></td><td style='width: 100px;border-right:solid 1px black'></td><td></td></tr>");
                sb.Append("<tr> <td colspan='3' style='width: 100px;border-right:solid 1px black'>&nbsp;Travelling Allowance</td> <td align='right' style='border-right:solid 1px black'> " + Convert.ToString(dt.Rows[0]["Travel"]) + "</td> <td></td><td style='width: 100px;border-right:solid 1px black'></td><td></td></tr>");
                sb.Append("<tr> <td colspan='3' style='width: 100px;border-right:solid 1px black'>&nbsp;Telephone</td><td align='right' style='border-right:solid 1px black'> " + Convert.ToString(dt.Rows[0]["Phone"]) + "</td>             <td></td><td style='width: 100px;border-right:solid 1px black'></td><td></td></tr>");
                sb.Append("<tr><td colspan='9' style='border-top:solid 1px black'></td><tr>");
                sb.Append("<Td style='width: 100px;border-right:solid 1px black' colspan='3'><b>&nbsp;Total</b></Td>");

                sb.Append("<Td align='right' style='border-right:solid 1px black'><b>" + Convert.ToString(dttotal.Rows[0]["Total"]) + "</b></td>");
                sb.Append("<Td style='width: 100px;border-right:solid 1px black' colspan='2'><b></b></Td>");

                //sb.Append("<Td align='right'><b>" + Total + "</b></td>");

                sb.Append("<tr><td colspan='9' style='border-top:solid 1px black'></td><tr>");

                sb.Append("<Td><b>&nbsp;Net Pay</b> </Td>");
                sb.Append("<Td align='right' colspan='3'><b>" + Convert.ToString(dt.Rows[0]["NetPayble"]) + "</b></td>");
                sb.Append("<tr><td colspan='9' style='border-top:solid 1px black'></td><tr>");
                sb.Append("</table>");
                sb.Append("<Table border='0' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; width:100%; background:white;'>");
                sb.Append("<tr><td height='20px'></td></tr>");
                sb.Append("<td>");
                //sb.Append("<tr style='color:red' ><td colspan='3' <font style='font-size:10.5pt;   font-family:Times New Roman; '>NOTE:" + Convert.ToString(dt.Rows[0]["Note"]) + "</font>");
                sb.Append("<font style='font-size:14.0pt; font-family:Times New Roman; color:red;'>&nbsp;Note:This  is Computer Generated Print hence does not required signature .</font>");
                sb.Append("</td></tr>");
                sb.Append("</table>");
                sb.Append("</div>");
                sb.Append("<body>");
                if (!Directory.Exists(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"])))
                    Directory.CreateDirectory(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]));

                FileInfo ff = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]) + "/" + FileName + ".html");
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
        }
        catch (Exception m)
        {

        }
    }
    public void Payble(DataTable dt, string FileName, string HearderName, Int32 MinusColumn)
    {
        OperationClass soni = new OperationClass();
        StringBuilder sb = new StringBuilder();
        string paydays = "";
        decimal Total = 0, NewAmount = 0, GrandTotal = 0;
        try
        {
            OperationClass operation = new OperationClass();
            DataTable dtorg = operation.GetTable4Command(string.Format(@"Select * from tblcompanymaster"));
            if (dt.Rows.Count < 65536)
            {

                string address = Convert.ToString(dt.Rows[0]["address"]);
                var str = address.Split(','); string a = "", b = "";
                for (int ie = 0; ie < str.Length; ie++)
                {
                    if (ie > 2)
                        b = b + " " + str[ie];
                    else if (ie < 3)
                        a = a + " " + str[ie];
                }

                sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
                sb.Append("<Html><head>");

                sb.Append("<style type=\"text/css\">");

                sb.Append(".tdleft { border: solid 1px; border-left: none;}");
                sb.Append(".tdtop { border: solid 1px; border-top: none;}");
                sb.Append(".tdtopleft{border: solid 1px; border-left: none;border-top: none;}");
                sb.Append(".tdall{border: solid 1px;}");
                sb.Append(".tdbottomleft{border: solid 1px; border-bottom: none; border-left: none;}");

                sb.Append("</style>");
                sb.Append("</head>");
                sb.Append("<body>");
                sb.Append("<div style='border:solid 1px black; width: 1000px;'>");

                sb.Append("<header valign='top'>");
                sb.Append("<Table border='0' cellspacing='0' cellpadding='0' style='font-size:10.5pt; font-family:Book Antiqua; width:100%;background:white;'>");
                sb.Append("<Tr><Td align='center' rowspan='1' style='margin:0px;'>");
                sb.Append("<img style='width:85px; margin:0px; height:80px;' src=\"" + operation.MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/Picture3.png")) + "\"/></td>");
                sb.Append("<Td align='left' style='padding-left: 20px;'>");

                sb.Append("<tr><Td align='center' style='word-wrap: break-word; margin-top:0px; color:#03789c;  padding-left: 20px;'>" + Convert.ToString(dtorg.Rows[0]["CompanyName"]) + "</Td></Tr>");

                sb.Append("<tr><Td align='center' style='word-wrap: break-word; margin-top:0px; color:#03789c;  padding-left: 20px;'>" + Convert.ToString(dtorg.Rows[0]["address"]) + "</Td></Tr>");

                sb.Append("<tr><Td  align='center' style='word-wrap: break-word; margin-top:0px; color:#03789c; padding-left: 20px;'>Tel: " + Convert.ToString(dtorg.Rows[0]["phonenumber"]) + "</Td></Tr>");
                sb.Append("</td></tr></Table>");

                sb.Append("</header>");
                //sb.Append("<center><img style='width:85px; margin:0px; height:80px;' src=\"" + operation.MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/Picture3.png")) + "\"/>");

                //sb.Append("<span  style='Aligin:center;text-align:center;'>" + Convert.ToString(dtorg.Rows[0]["CompanyName"]) + "</span> </center> ");

                //sb.Append("<span  style='Aligin:center;text-align:center;'>" + Convert.ToString(dtorg.Rows[0]["address"]) + "</span>");
                //sb.Append("<span   style='Aligin:center;text-align:center;'>Tel: " + Convert.ToString(dtorg.Rows[0]["phonenumber"]) + "</span>");


                sb.Append("<div style='border-top:solid 1px black;'>");
                sb.Append("<table> <tr><td style='font-size:20px; font-family:Book Antiqua;'><b>&nbsp;Payble Salary Details</b></td><td align='right' style='font-size:20px;font-family:Book Antiqua;padding-left: 500px;'><b>&nbsp;Month :</b></td></tr></table></div>");


                sb.Append("<table style='width:100%;font-size:14.0pt; font-family:Book Antiqua;' align='center'cellspacing='0' cellpadding='0'>");
                sb.Append("<tr><td colspan='15'style='border-top:solid 1px black'></td><tr>");
                sb.Append("<tr><td  colspan='3' style='width: 50px;'>&nbsp;Total Days</td><td style='width: 50px;'>:&nbsp;" + Convert.ToString(dt.Rows[0]["TotalDays1"]) + "</td> <td></td><td style='width: 100px;' align='left';>Present</td><td style='width: 50px;'>:&nbsp;" + Convert.ToString(dt.Rows[0]["PresentDays"]) + "</td><td style='width: 100px;' align='left'; >Absent</td><td style='width: 50px;'>:&nbsp;" + Convert.ToString(dt.Rows[0]["AbsentDays"]) + "</td><td  colspan='2' style='width: 50px;' align=''; > Leave Grant</td><td style='width: 50px;'>:&nbsp;" + Convert.ToString(dt.Rows[0]["Granted"]) + "</td><td style='width: 100px;' align='left'; > Balance</td><td style='width: 100px;'>:&nbsp;</td><tr>");
                sb.Append("<tr><td colspan='15'style='border-top:solid 1px black'></td><tr>");
                sb.Append("</table>");
                sb.Append("<table   style='width:100%;font-size:14.0pt; font-family:Book Antiqua;' align='center' cellspacing='0' cellpadding='0'>");



                sb.Append("<tr> <td   colspan='2' style='width: 100px;border-right:solid 1px black'>&nbsp;Employee ID</td> <td></td> <td  style='border-right: 1px solid black;'> &nbsp;" + Convert.ToString(dt.Rows[0]["staffcode"]) + "</td><td colspan='2' style='width: 100px;border-right:solid 1px black' >&nbsp;Designation</td><td  colspan='2' style='width: 100px;'>&nbsp;" + Convert.ToString(dt.Rows[0]["Department"]) + "</td></tr>");
                sb.Append("<tr> <td   colspan='2' style='width: 100px;border-right:solid 1px black'>&nbsp;Name</td><td></td> <td  style='width: -1px;border-right:solid 1px black'> &nbsp;" + Convert.ToString(dt.Rows[0]["Name"]) + " </td><td colspan='2' style='width: 100px;border-right:solid 1px black' >&nbsp;Payable Days</td><td colspan='2' style='width: 100px;'>&nbsp;" + Convert.ToString(dt.Rows[0]["TotalPayDay"]) + " </td></tr>");
                sb.Append("<tr> <td   colspan='2' style='width: 100px;border-right:solid 1px black'>&nbsp;Department</td><td></td><td  style='width: -1px;border-right:solid 1px black'>&nbsp;" + Convert.ToString(dt.Rows[0]["Department"]) + " </td>  <td colspan='2' style='width: 100px;border-right:solid 1px black' >&nbsp;Date Of Joining</td><td colspan='2' style='width: 100px;'>&nbsp;" + Convert.ToString(dt.Rows[0]["Interview_Date"]) + " </td></tr>");
                sb.Append("<tr> <td   colspan='2' style='width: 100px;border-right:solid 1px black'>&nbsp;Location</td><td></td><td  style='width: -1px;border-right:solid 1px black'> &nbsp;" + Convert.ToString(dt.Rows[0]["Address"]) + " </td>  <td colspan='2' style='width: 100px;border-right:solid 1px black' >&nbsp;Designation</td><td colspan='2' style='width: 100px;'>&nbsp;" + Convert.ToString(dt.Rows[0]["Post"]) + "</td><td></td></tr>");
                sb.Append("</table>");
                sb.Append("<table   style='width:100%;font-size:14.0pt; font-family:Book Antiqua;' align='center' cellspacing='0' cellpadding='0'>");
                sb.Append("<tr><td colspan='9' style='border-top:solid 1px black'></td><tr>");
                sb.Append("<tr> <td colspan='3' style='width: 100px;border-right:solid 1px black'><b>&nbsp;Earning Head</b></td> <td colspan='1'style='border-right: 1px solid black;' ><b>&nbsp;Month's</b> </td> <td colspan='2' style='width: 100px;border-right:solid 1px black'><b>&nbsp;Deductions</b></td><td colspan='1' style='text-align:right;'><b>Month</b></td><tr>");
                sb.Append("<tr><td colspan='9' style='border-top:solid 1px black'></td><tr>");

                sb.Append("<tr> <td colspan='3' style='width: 100px;border-right:solid 1px black'>&nbsp;Basic</td><td align='right' style='border-right:solid 1px black'> " + Convert.ToString(dt.Rows[0]["Basic"]) + "</td> <td>&nbsp;Profession Tax</td><td style='width: 100px;border-right:solid 1px black'></td><td align='right'> " + Convert.ToString(dt.Rows[0]["PT"]) + "</td></tr>");
                sb.Append("<tr> <td colspan='3' style='width: 100px;border-right:solid 1px black'>&nbsp;House Rent Allowance</td> <td align='right' style='border-right:solid 1px black'>" + Convert.ToString(dt.Rows[0]["HRA"]) + "</td> <td>&nbsp;Absent</td><td style='width: 100px;border-right:solid 1px black'></td><td align='right'>" + Convert.ToString(dt.Rows[0]["AbsentDays"]) + " </td> </tr>");
                sb.Append("<tr> <td colspan='3' style='width: 100px;border-right:solid 1px black'>&nbsp;Specical Allowance</td>  <td align='right' style='border-right:solid 1px black'>" + Convert.ToString(dt.Rows[0]["Special"]) + "</td> <td>&nbsp;Advance</td><td  style='width: 100px;border-right:solid 1px black' ></td><td align='right'> 0</td></tr>");

                sb.Append("<tr> <td colspan='3' style='width: 100px;border-right:solid 1px black'>&nbsp;Medial Allowance</td> <td align='right' style='border-right:solid 1px black'>" + Convert.ToString(dt.Rows[0]["Medical"]) + "</td>             <td></td><td style='width: 100px;border-right:solid 1px black'></td><td></td></tr>");
                sb.Append("<tr> <td colspan='3' style='width: 100px;border-right:solid 1px black'>&nbsp;Travelling Allowance</td> <td align='right' style='border-right:solid 1px black'> " + Convert.ToString(dt.Rows[0]["Travel"]) + "</td> <td></td><td style='width: 100px;border-right:solid 1px black'></td><td></td></tr>");
                sb.Append("<tr> <td colspan='3' style='width: 100px;border-right:solid 1px black'>&nbsp;Telephone</td><td align='right' style='border-right:solid 1px black'> " + Convert.ToString(dt.Rows[0]["Phone"]) + "</td>             <td></td><td style='width: 100px;border-right:solid 1px black'></td><td></td></tr>");
                sb.Append("<tr><td colspan='9' style='border-top:solid 1px black'></td><tr>");
                sb.Append("<Td style='width: 100px;border-right:solid 1px black' colspan='3'><b>&nbsp;Total</b></Td>");

                sb.Append("<Td align='right' style='border-right:solid 1px black'><b>" + Convert.ToString(dt.Rows[0]["Total"]) + "</b></td>");
                sb.Append("<Td style='width: 100px;border-right:solid 1px black' colspan='2'><b></b></Td>");

                sb.Append("<Td align='right'><b>" + Total + "</b></td>");

                sb.Append("<tr><td colspan='9' style='border-top:solid 1px black'></td><tr>");

                sb.Append("<Td><b>&nbsp;Net Pay</b> </Td>");
                sb.Append("<Td align='right'><b>" + Convert.ToString(dt.Rows[0]["NetPayble"]) + "() </b></td>");
                sb.Append("<tr><td colspan='9' style='border-top:solid 1px black'></td><tr>");
                sb.Append("</table>");
                sb.Append("<Table border='0' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; width:100%; background:white;'>");
                sb.Append("<tr><td height='20px'></td></tr>");
                sb.Append("<td>");
                //sb.Append("<tr style='color:red' ><td colspan='3' <font style='font-size:10.5pt;   font-family:Times New Roman; '>NOTE:" + Convert.ToString(dt.Rows[0]["Note"]) + "</font>");
                sb.Append("<font style='font-size:14.0pt; font-family:Times New Roman; color:red;'>&nbsp;Note:This  is Computer Generated Print hence does not required signature .</font>");
                sb.Append("</td></tr>");
                sb.Append("</table>");
                sb.Append("</div>");
                sb.Append("<body>");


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
        }
        catch (Exception m)
        {

        }
    }
    [WebMethod]
    public static List<BusinessEntities> GetAttendanceRecord(string month, string post, string Eid)
    {
        string strResult = string.Empty;
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        try
        {
            OperationClass moti = new OperationClass();
            string condition = "";
            string condition1 = "";
            string selectstatement = "";
            string TotalDays = "";
            System.Data.DataTable dt = new System.Data.DataTable();
            DataTable dtmain = new DataTable();           
            if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
                moti.AcadmicYear();



            //if (month.ToUpper() != "YYY" && month.ToUpper() != "SELECT")
            //{
            //    condition = "and SalaryMonth='" + month + "' ";
            //    string moti143 = condition;
            //}
            if (post.ToUpper() != "YYY" && post.ToUpper() != "SELECT")
            {
                condition += "and b.Department='" + post + "'";
            }
            if (Eid.ToUpper() != "YYY" && Eid.ToUpper() != "SELECT")
            {
                condition += "and staff_id='" + Eid + "'";
            }
            selectstatement = string.Format(@"select distinct staffcode  from tblstaffattendence a,tbl_HRInterviewMasternew b,tbl_HRStaffnew c 
where a.staffcode=b.id and c.Staff_ID=b.id and isnull(c.iscancelled,0)!=1 and staffcode  in
 ( Select distinct StaffID from 
tbl_HRStaffSalaryReceipt where AcadmicYear={1} and 
SalaryMonth='{2}') {0}
", condition, Convert.ToString(HttpContext.Current.Session["Year"]), month);

            DataTable dt1 = moti.GetTable4Command(selectstatement);

            if (dt1.Rows.Count > 0)
            {
                for (int z = 0; z < dt1.Rows.Count; z++)
                {
                    //condition1 = "and staffcode=" + dt1.Rows[z][0] + "";

                    selectstatement = string.Format(@"select distinct staffid,b.name,isnull(TotalDays,0)TotalDays,Present,Absent,isnull(Granted,0) 'Leave',HD_LATE as 'Late/HD',isnull(TotalPayDay,0)TotalPayDay from tbl_HRStaffSalaryReceipt as a
inner join tbl_hrstaffnew as b on staffid=Staff_ID and isnull(b.iscancelled,0)!=1 where AcadmicYear={0} and AcadmicYear=acadmic_year and staffid='{1}' and SalaryMonth={2}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dt1.Rows[z][0].ToString(), month);

                    dtmain = moti.GetTable4Command(selectstatement);
                    dt.Merge(dtmain);
                }
            }

            //HttpContext.Current.Session["dt"] = dt;
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    decimal debit = 0;
                    decimal Payble = 0;

                    BusinessEntities business = new BusinessEntities();
                    business.ID= Convert.ToInt32(row["staffid"]);
                    business.Name = Convert.ToString(row["name"]);
                    business.totalcardAmount = Convert.ToInt32(row["TotalDays"]);
                    business.Present = Convert.ToString(row["Present"]);
                    business.admissionstd = Convert.ToString(row["Absent"]);
                    business.NetFee = Convert.ToInt32(row["Leave"]);
                    business.lateFee = Convert.ToInt32(row["Late/HD"]);
                    business.PaidFee = Convert.ToInt32(row["TotalPayDay"]);
                    ilist.Add(business);
                }
            }
            HttpContext.Current.Session["dt"] = dt;
            CreateHTML_Payble(dt);


        }
        catch
        {
        }

        return ilist;
    }
    [WebMethod]
    public static List<BusinessEntities> GetAttendanceRecord1(string month, string post, string Eid)
    {
        string strResult = string.Empty;
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        try
        {
            OperationClass moti = new OperationClass();
            string condition = "";
            string condition1 = "";
            string selectstatement = "";
            string TotalDays = "";
            System.Data.DataTable dt = new System.Data.DataTable();
            DataTable dtmain = new DataTable();

           // string acadmicyear = HttpContext.Current.Session["acadmicyear"].ToString();
           // string[] year = acadmicyear.Split('-');
            //acadmicyear = year[1];
            if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
                moti.AcadmicYear();

            

            if (month.ToUpper() != "YYY" && month.ToUpper() != "SELECT")
            {
                condition += "and Datepart(MM,AttendenceDate)='" + month + "' ";
            }                     
            if (post.ToUpper() != "YYY" && post.ToUpper() != "SELECT")
            {
                condition += "and designation='" + post + "'";
            }
            if (Eid.ToUpper() != "YYY" && Eid.ToUpper() != "SELECT")
            {
                condition += "and staff_id='" + Eid + "'";
            }                        
                selectstatement = string.Format(@"select distinct staffcode  from tblstaffattendence a,tbl_HRInterviewMasternew b,tbl_HRStaffnew c 
where a.staffcode=b.id and c.Staff_ID=b.id and isnull(c.iscancelled,0)!=1 and staffcode  in
 ( Select distinct StaffID from 
tbl_HRStaffSalaryReceipt where AcadmicYear={1} and 
SalaryMonth='{2}') {0}", condition, Convert.ToString(HttpContext.Current.Session["Year"]), month);
                
                DataTable dt1 = moti.GetTable4Command(selectstatement);

                if (dt1.Rows.Count > 0)
                {
                    for (int z = 0; z < dt1.Rows.Count; z++)
                    {
                        condition1 = "and staffcode=" + dt1.Rows[z][0] + "";

                        selectstatement = string.Format(@"SELECT staffcode,Address, convert(varchar,Interview_Date,101) Interview_Date,Department,PT,
isnull(sum(Basic+HRA+Medical+Special+Phone+Travel),0) as 'Total',
(Select count(AttendenceDate) from tblstaffattendence a,tbl_HRInterviewMasternew b where a.staffcode=b.id {0} {1})as TotalDays, 
(select count(Present) from tblstaffattendence a,tbl_HRInterviewMasternew b where Present='P' and a.staffcode=b.id {0} {1} )as PresentDays, 
(select count(Present) from tblstaffattendence a,tbl_HRInterviewMasternew b where Present='A' and a.staffcode=b.id {0} {1} )as AbsentDays,
isnull(BalTotalGranted,0) as BalTotalGranted,e.TotalDays,e.NetPayble,e.Payble,e.TotalPayDay,r.HRA,r.Phone,r.Special,Travel,r.Basic,r.Medical,
b.Name,b.Post,e.Granted FROM tblstaffattendence a,tbl_HRInterviewMasternew b,--tbl_HRAppliedLeave c,
tbl_HRLeave d,tbl_HRStaffSalaryReceipt e ,tbl_HRStaffSalary r
where a.staffcode=b.id and b.ID=d.StaffID and b.Id=e.StaffID and r.StaffSalaryId=e.StaffID
{0} {1} group by b.Name,b.Post,staffcode,BalTotalGranted,Granted,TotalDays,NetPayble,Payble,TotalPayDay ,Address,Interview_Date,Department,PT,Phone,HRA,Special,Travel,Basic,Medical", condition, condition1, dt1.Rows[z][0].ToString());

                        dtmain = moti.GetTable4Command(selectstatement);
                        dt.Merge(dtmain);
                    }
                }

                //HttpContext.Current.Session["dt"] = dt;
                if (dt.Rows.Count > 0)
                {
                    foreach (DataRow row in dt.Rows)
                    {
                        decimal debit = 0;
                        decimal Payble = 0;

                        BusinessEntities business = new BusinessEntities();
                        business.Applicant = Convert.ToString(row["staffcode"]);
                        business.SGPA3 = Convert.ToString(row["TotalDays"]);
                        business.ContactNo = TotalDays;
                        business.MotherOccupation = Convert.ToString(row["PresentDays"]);
                        business.MotherName = Convert.ToString(row["AbsentDays"]);
                        business.Name = Convert.ToString(row["Name"]);
                        //business.FatherName = Convert.ToString(row["Post"]);
                        //business.StudentCode = Convert.ToString(row["BalTotalGranted"]);
                        business.AccountNo = Convert.ToString(row["Granted"]);
                        //business.Sector_Name = Convert.ToString(row["ProTax"]);
                        business.state = Convert.ToString(row["NetPayble"]);
                         //business.SGPA3 = Convert.ToString(row["TotalLeave"]);

                          debit = (Convert.ToDecimal(row["NetPayble"]) / Convert.ToDecimal(TotalDays)) * Convert.ToDecimal(row["TotalDays"]);
                          debit=  Math.Round(debit, 2, MidpointRounding.AwayFromZero);
                          business.GrandPaid = debit;

                          Payble = (Convert.ToDecimal(row["NetPayble"]) - debit);
                          Payble = Math.Round(Payble, 2, MidpointRounding.AwayFromZero);
                          business.GrandOther = Payble;

                        ilist.Add(business);
                    }
                }           
            HttpContext.Current.Session["dt"] = dt;
            CreateHTML_Payble(dt); 


            }
        catch
        {
        }

        return ilist; 
    }   
    [WebMethod]
    public static void CreatePayble(string Month, string post, string Eid, string Date)  
    {
        string strResult = string.Empty;
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        try
        {
            OperationClass operation = new OperationClass();
            string condition = "";
            string condition1 = "";
            string selectstatement = "";
            System.Data.DataTable dt = new System.Data.DataTable();
            DataTable dtmain = new DataTable();

            string acadmicyear = HttpContext.Current.Session["acadmicyear"].ToString();
            string[] year = acadmicyear.Split('-');
            acadmicyear = year[1];


            condition += "and Datepart(MM,AttendanceDate)='" + Month + "' ";

            if (post.ToUpper() != "YYY" && post.ToUpper() != "SELECT")
            {
                condition += "and Post='" + post + "'";
            }
            if (Eid.ToUpper() != "YYY" && Eid.ToUpper() != "SELECT")
            {
                condition += "and StaffAttendanceId='" + Eid + "'";
            }

                selectstatement = string.Format(@"SELECT distinct StaffAttendanceID from tbl_HRAttendance a,tbl_HRInterviewMaster b,tbl_HRStaff c 
where a.StaffAttendanceID=b.id and c.Staff_ID=b.id and c.IsActive='1' and StaffAttendanceID in ( Select distinct StaffID from 
tbl_HRStaffSalaryReceipt where AcadmicYear={1} and SalaryMonth='{2}') {0}", condition, HttpContext.Current.Session["year"], Month);
                DataTable dt1 = operation.GetTable4Command(selectstatement);

                if (dt1.Rows.Count > 0)
                {
                    for (int z = 0; z < dt1.Rows.Count; z++)
                    {
                        condition1 = "and StaffAttendanceID=" + dt1.Rows[z][0] + "";

                        selectstatement = string.Format(@"SELECT StaffAttendanceID,
(Select count(AttendanceDate) from tbl_HRAttendance a,tbl_HRInterviewMaster b where a.StaffAttendanceID=b.id {0} {1})as TotalDays, 
(select count(Present) from tbl_HRAttendance a,tbl_HRInterviewMaster b where Present='P' and a.StaffAttendanceID=b.id {0} {1} )as PresentDays, 
(select count(Present) from tbl_HRAttendance a,tbl_HRInterviewMaster b where Present='A' and a.StaffAttendanceID=b.id {0} {1} )as AbsentDays,
isnull(BalTotalGranted,0) as BalTotalGranted,Upper(Name)Name,Upper(Post)Post,Granted,Payble 
FROM tbl_HRAttendance a,tbl_HRInterviewMaster b,tbl_HRAppliedLeave c,tbl_HRLeave d,tbl_HRStaffSalaryReceipt e 
where a.StaffAttendanceID=b.id and b.ID=d.StaffID and b.ID=e.StaffID
{0} {1} group by Name,Post,StaffAttendanceID,BalTotalGranted,Granted,Payble", condition, condition1, dt1.Rows[z][0].ToString());


                        dtmain = operation.GetTable4Command(selectstatement);
                        dt.Merge(dtmain);
                    }
                }

                HttpContext.Current.Session["dt"] = dt;
                CreateHTML_Payble(dt); 
            }
        catch
        {
        }

    }


    public static void CreateHTML_Payble(DataTable dt)
    {
        StringBuilder sb = new StringBuilder();
        try
        {
            OperationClass operation=new OperationClass();
            DataTable dtorg = operation.GetTable4Command(string.Format(@"Select * from tblcompanymaster"));

            sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            sb.Append("<Html><head>");
            sb.Append("<style type=\"text/css\">");

            sb.Append(".tdleft { border: solid 1px; border-left: none;}");
            sb.Append(".tdtop { border: solid 1px; border-top: none;}");
            sb.Append(".tdtopleft{border: solid 1px; border-left: none;border-top: none;}");
            sb.Append(".tdall{border: solid 1px;}");
            sb.Append(".tdbottomleft{border: solid 1px; border-bottom: none; border-left: none;}");

            sb.Append("</style>");
            sb.Append("</head>");

            sb.Append("<span style='Aligin:center;text-align:center;'><h3>"+dtorg.Rows[0]["CompanyName"]+"</h3></span>");
                sb.Append("<span style='Aligin:center;text-align:center;'><h3>Payble Salary Details</h3></span>");
                sb.Append("<table style='width:100%;border-collapse:collapse;' border='1px'>");
                sb.Append("<tr>");
                sb.Append("<td align='center'><b>Sr No</b></td>");
                sb.Append("<td align='center'><b>Employee Name</b></td>");
                sb.Append("<td align='center'><b>Employee ID</b></td>");
                sb.Append("<td align='center'><b>Post</b></td>");
                sb.Append("<td align='center'><b>Total Days</b></td>");
                sb.Append("<td align='center'><b>Total Present</b></td>");
                sb.Append("<td align='center'><b>Total Absent</b></td>");
                sb.Append("<td align='center'><b>Total Granted</b></td>");
                sb.Append("<td align='center'><b>Total Payble</b></td>");
                sb.Append("</tr>");

                if (dt.Rows.Count > 0)
                {
                    for (int z = 0; z < dt.Rows.Count; z++)
                    {
                        sb.Append("<tr>");
                        sb.Append("<td>" + (z + 1) + "</td>");
                        sb.Append("<td>" + dt.Rows[z]["Name"] + "</td>");
                        sb.Append("<td>" + dt.Rows[z]["StaffAttendanceId"] + "</td>");
                        sb.Append("<td>" + dt.Rows[z]["Post"] + "</td>");
                        sb.Append("<td align='center'>" + dt.Rows[z]["TotalDays"] + "</td>");
                        sb.Append("<td align='center'>" + dt.Rows[z]["PresentDays"] + "</td>");
                        sb.Append("<td align='center'>" + dt.Rows[z]["AbsentDays"] + "</td>");
                        sb.Append("<td align='center'>" + dt.Rows[z]["Granted"] + "</td>");
                        sb.Append("<td align='center'>" + dt.Rows[z]["Payble"] + "</td>");
                        sb.Append("</tr>");
                    }
                }

                sb.Append("</table>");
            }
            catch (Exception acc)
            {
            }

            FileInfo ff1 = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/Admin/StaffPaybleReport.html"));
            if (ff1.Exists)
                ff1.Delete();


            using (StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/Admin/StaffPaybleReport.html"), false))
            {
                sw.Write(sb);
                sw.Close();
            }
        }
       




}