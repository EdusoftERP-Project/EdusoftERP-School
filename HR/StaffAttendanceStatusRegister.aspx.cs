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
using System.Data.SqlClient;
using System.Text;
using System.IO;

public partial class HR_StaffAttendanceStatusRegister : System.Web.UI.Page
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
    public static List<string> GetName(string Name)
    {
        List<string> ilist = new List<string>();
        OperationClass opration = new OperationClass();
        try
        {
            //string selectstatment = string.Format(@"SELECT distinct batch_id,UPPER(BatchCode) BatchCode,UPPER(Batch_For) Batch_For,UPPER(divison) divison,acadmic_year  FROM tblbatchmaster_new where acadmic_year={0} and batchCode like '{1}%' ", Convert.ToInt32(HttpContext.Current.Session["Year"]), BatchCode.Trim());
            string selectstatment = string.Format(@"select distinct b.Name from tbl_HRStaff a, tbl_HRInterviewMaster b where a.Staff_ID=b.Id and isnull(a.BIO_Id,0)!=0 and b.Name like '{0}%'", Name.Trim());
            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                    //ilist.Add(Convert.ToString(rows["BatchCode"]) + " | " + Convert.ToString(rows["Batch_For"]) + " | " + Convert.ToString(rows["batch_id"]) + " | " + Convert.ToString(rows["divison"]).ToUpper() + " | " + Convert.ToString(rows["acadmic_year"]).ToUpper());
                    ilist.Add(Convert.ToString(rows["Name"]));
            }

        }
        catch (Exception ex)
        {
        }
        return ilist;
    }


    [WebMethod]
    public static List<BusinessEntities> GetAttendanceDetails(Int32 month, string post, string year, string name)
    {
        SqlDataAdapter da = null;
        DataTable dta = new DataTable();
        //SqlConnection sqlConn = new SqlConnection("Data Source=(local);Initial Catalog=eSSLSmartOffice;Integrated Security=True;MultipleActiveResultSets=True;");
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();
        try
        {
            string condition = "";
            if (post.ToLower() != "yyy")
            {
                condition += "and b.Appointmentmode='" + post.Trim() + "'";
            }
            if (name.ToLower() != "yyy")
            {
                condition += "and b.Name='" + name.Trim() + "'";
            }

            DataTable dt = new DataTable();
            string qry = string.Format(@"select distinct a.BIO_ID,b.Name,Kamla_MachineId from tbl_HRStaff a, tbl_HRInterviewMaster b where a.Staff_ID=b.Id and isnull(a.BIO_Id,0)!=0 {0} order by Kamla_MachineId", condition);
            dt = operation.GetTable4Command(qry);

            int op = 1;
            if (dt.Rows.Count > 0)
            {
                dta.Columns.AddRange(new DataColumn[]
                                {
                                new DataColumn("Sr no"),        new DataColumn("Staff_Id"),     new DataColumn("Name") ,    // 2        
                                new DataColumn("01"),          new DataColumn("02"),          new DataColumn("03"),  //5
                                new DataColumn("04"),         new DataColumn("05"),         new DataColumn("06"),      //  8
                                new DataColumn("07"),        new DataColumn("08"),        new DataColumn("09"),     //11
                                new DataColumn("10"),          new DataColumn("11"),       new DataColumn("12"),    //14
                                new DataColumn("13"),     new DataColumn("14"),     new DataColumn("15"),  //17
                                new DataColumn("16") ,     new DataColumn("17"),    new DataColumn("18"),//20
                                new DataColumn("19"),      new DataColumn("20"),       new DataColumn("21"),//23
                                new DataColumn("22"),   new DataColumn("23"), new DataColumn("24"),//26
                                new DataColumn("25"),  new DataColumn("26"),   new DataColumn("27"), //29
                                new DataColumn("28"), new DataColumn("29"),  new DataColumn("30"), //32
                                new DataColumn("31") ,  new DataColumn("Total")  //34
                                });
                DataTable data1 = new DataTable();
                //data1 = Data.Clone();

                foreach (DataRow row in dt.Rows)
                {
                    DataTable dtb = new DataTable();
                    string selectstatement = string.Format(@"select AttendanceLogId,convert(varchar,AttendanceDate,103) 'AttendanceDate',EmployeeID,
CONVERT(VARCHAR(5),InTime,108)  +' - '+ CONVERT(VARCHAR(5),OutTime,108) InOut,Duration from AttendanceLogs where datepart(MM, AttendanceDate)={0} and datepart(YY, AttendanceDate)={2}
 and EmployeeId={1} order by EmployeeID,AttendanceDate", month, Convert.ToInt32(row["BIO_ID"]), year);

                    string strcon = ConfigurationManager.ConnectionStrings["SqlConbio"].ConnectionString;
                    SqlConnection SqlCon = new SqlConnection(strcon);
                    SqlCon.Open();
                    SqlCommand cmd = new SqlCommand(selectstatement, SqlCon);
                    cmd.ExecuteNonQuery();
                    da = new SqlDataAdapter(cmd);
                    da.Fill(dtb);

                    if (dtb.Rows.Count > 0)
                    {
                        DataRow rrow = dta.NewRow();
                        rrow[0] = op++; rrow[1] = row["BIO_ID"]; rrow[2] = row["Name"];
                        rrow[3] = ""; rrow[4] = ""; rrow[5] = ""; rrow[6] = ""; rrow[7] = ""; rrow[8] = ""; rrow[9] = ""; rrow[10] = "";
                        rrow[11] = ""; rrow[12] = ""; rrow[13] = ""; rrow[14] = ""; rrow[15] = ""; rrow[16] = ""; rrow[17] = ""; rrow[18] = "";
                        rrow[19] = ""; rrow[20] = ""; rrow[21] = ""; rrow[22] = ""; rrow[23] = ""; rrow[24] = ""; rrow[25] = ""; rrow[26] = "";
                        rrow[27] = ""; rrow[28] = ""; rrow[29] = ""; rrow[30] = ""; rrow[31] = ""; rrow[32] = ""; rrow[33] = "";
                        rrow[34] = "";

                        int rrowcount = 3;
                        int rrcount = 0;
                        Int32 total = 0;
                        foreach (DataRow rr in dtb.Rows)
                        {
                            rrow[rrowcount] = Convert.ToString(Convert.ToString(dtb.Rows[rrcount]["InOut"]) == "00:00 - 00:00" ? "" : dtb.Rows[rrcount]["InOut"]);
                            total += Convert.ToInt32(dtb.Rows[rrcount]["Duration"]);
                            rrowcount++;
                            rrcount++;
                        }
                        TimeSpan span = TimeSpan.FromMinutes(total);
                        //rrow[34] = Convert.ToString(span);
                        rrow[34] = string.Format("{0:00}:{1:00}", (int)span.TotalHours, span.Minutes);
                        //int Hour = total / 60;
                        //int Minute = total % 60;
                        //string adbas = Convert.ToString(Convert.ToInt32(Hour)+":"+ Convert.ToInt32(Minute) );
                        //rrow[34] = Convert.ToString(adbas);
                        dta.Rows.Add(rrow);
                    }
                }

                foreach (DataRow rrr in dta.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();
                    bussiness.SeatNumber = Convert.ToString(rrr["Sr no"]);
                    bussiness.Code = Convert.ToString(rrr["Name"]);
                    bussiness.SurName = Convert.ToString(rrr["01"]);
                    bussiness.FatherName = Convert.ToString(rrr["02"]);
                    bussiness.FormNumber = Convert.ToString(rrr["03"]);
                    bussiness.subject1 = Convert.ToString(rrr["04"]);
                    bussiness.subject2 = Convert.ToString(rrr["05"]);
                    bussiness.subject3 = Convert.ToString(rrr["06"]);
                    bussiness.subject4 = Convert.ToString(rrr["07"]);
                    bussiness.subject5 = Convert.ToString(rrr["08"]);
                    bussiness.Saturday = Convert.ToString(rrr["09"]);
                    bussiness.subject6 = Convert.ToString(rrr["10"]);
                    bussiness.subject7 = Convert.ToString(rrr["11"]);
                    bussiness.subject8 = Convert.ToString(rrr["12"]);
                    bussiness.subject9 = Convert.ToString(rrr["13"]);
                    bussiness.subject10 = Convert.ToString(rrr["14"]);
                    bussiness.Caste = Convert.ToString(rrr["15"]);
                    bussiness.SubCaste = Convert.ToString(rrr["16"]);
                    bussiness.Category = Convert.ToString(rrr["17"]);
                    bussiness.BirthDate = Convert.ToString(rrr["18"]);
                    bussiness.BirthPlace = Convert.ToString(rrr["19"]);
                    bussiness.Board = Convert.ToString(rrr["20"]);
                    bussiness.BookName = Convert.ToString(rrr["21"]);
                    bussiness.BranchName = Convert.ToString(rrr["22"]);
                    bussiness.Classname = Convert.ToString(rrr["23"]);
                    bussiness.ColAddress = Convert.ToString(rrr["24"]);
                    bussiness.ColContactNo = Convert.ToString(rrr["25"]);
                    bussiness.ColEmail = Convert.ToString(rrr["26"]);
                    bussiness.ColFirstName = Convert.ToString(rrr["27"]);
                    bussiness.ColGrouDescription = Convert.ToString(rrr["28"]);
                    bussiness.ColGroupName = Convert.ToString(rrr["29"]);
                    bussiness.ColLastName = Convert.ToString(rrr["30"]);
                    bussiness.CollgCode = Convert.ToString(rrr["31"]);
                    bussiness.DayStatus = Convert.ToString(rrr["Total"]);

                    ilist.Add(bussiness);
                }
            }
            HttpContext.Current.Session["dtbio"] = dta;
            CreateReport_HTML(dta, month, post, year);
        }
        catch (Exception ex)
        {

        }
        return ilist;
    }


    [WebMethod]
    public static List<BusinessEntities> GetAttendanceDetails1(Int32 month, string post, string year, string name)
    {
        string condition = "";
        if (post.ToLower() != "yyy")
        {
            condition += "and b.Appointmentmode='" + post.Trim() + "'";
        }
        if (name.ToLower() != "yyy")
        {
            condition += "and b.Name='" + name.Trim() + "'";
        }

        SqlDataAdapter da = null;
        DataTable dta = new DataTable();
        //SqlConnection sqlConn = new SqlConnection("Data Source=(local);Initial Catalog=eSSLSmartOffice;Integrated Security=True;MultipleActiveResultSets=True;");
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();
        try
        {

            DataTable dt = new DataTable();
            string qry = string.Format(@"select distinct a.BIO_ID,b.Name,Kamla_MachineId from tbl_HRStaff a, tbl_HRInterviewMaster b where a.Staff_ID=b.Id and isnull(a.BIO_Id,0)!=0 {0} order by Kamla_MachineId", condition);
            dt = operation.GetTable4Command(qry);

            int op = 1;
            if (dt.Rows.Count > 0)
            {
                dta.Columns.AddRange(new DataColumn[]
                                {
                                new DataColumn("Sr no"),        new DataColumn("Staff_Id"),     new DataColumn("Name") ,    // 2        
                                new DataColumn("one"),          new DataColumn("two"),          new DataColumn("three"),  //5
                                new DataColumn("four"),         new DataColumn("five"),         new DataColumn("six"),      //  8
                                new DataColumn("seven"),        new DataColumn("eight"),        new DataColumn("nine"),     //11
                                new DataColumn("ten"),          new DataColumn("eleven"),       new DataColumn("twelve"),    //14
                                new DataColumn("thirteen"),     new DataColumn("fourteen"),     new DataColumn("fifteen"),  //17
                                new DataColumn("sixteen") ,     new DataColumn("seventeen"),    new DataColumn("eighteen"),//20
                                new DataColumn("nineteen"),      new DataColumn("twenty"),       new DataColumn("twenty one"),//23
                                new DataColumn("twenty two"),   new DataColumn("twenty three"), new DataColumn("twenty four"),//26
                                new DataColumn("twenty five"),  new DataColumn("twenty six"),   new DataColumn("twenty seven"), //29
                                new DataColumn("twenty eight"), new DataColumn("twenty nine"),  new DataColumn("thirty"), //32
                  new DataColumn("total")  //34
                                });
                DataTable data1 = new DataTable();
                //data1 = Data.Clone();

                foreach (DataRow row in dt.Rows)
                {
                    DataTable dtb = new DataTable();
                    string selectstatement = string.Format(@"select AttendanceLogId,convert(varchar,AttendanceDate,103) 'AttendanceDate',EmployeeID,
CONVERT(VARCHAR(5),InTime,108)  +' - '+ CONVERT(VARCHAR(5),OutTime,108) InOut,Duration from AttendanceLogs where datepart(MM, AttendanceDate)={0} and datepart(YY, AttendanceDate)={2}
 and EmployeeId={1} order by EmployeeID,AttendanceDate", month, Convert.ToInt32(row["BIO_ID"]), year);

                    string strcon = ConfigurationManager.ConnectionStrings["SqlConbio"].ConnectionString;
                    SqlConnection SqlCon = new SqlConnection(strcon);
                    SqlCon.Open();
                    SqlCommand cmd = new SqlCommand(selectstatement, SqlCon);
                    cmd.ExecuteNonQuery();
                    da = new SqlDataAdapter(cmd);
                    da.Fill(dtb);

                    if (dtb.Rows.Count > 0)
                    {
                        DataRow rrow = dta.NewRow();
                        rrow[0] = op++; rrow[1] = row["BIO_ID"]; rrow[2] = row["Name"];
                        rrow[3] = ""; rrow[4] = ""; rrow[5] = ""; rrow[6] = ""; rrow[7] = ""; rrow[8] = ""; rrow[9] = ""; rrow[10] = "";
                        rrow[11] = ""; rrow[12] = ""; rrow[13] = ""; rrow[14] = ""; rrow[15] = ""; rrow[16] = ""; rrow[17] = ""; rrow[18] = "";
                        rrow[19] = ""; rrow[20] = ""; rrow[21] = ""; rrow[22] = ""; rrow[23] = ""; rrow[24] = ""; rrow[25] = ""; rrow[26] = "";
                        rrow[27] = ""; rrow[28] = ""; rrow[29] = ""; rrow[30] = ""; rrow[31] = ""; rrow[32] = ""; rrow[33] = "";

                        int rrowcount = 3;
                        int rrcount = 0;
                        Int32 total = 0;
                        foreach (DataRow rr in dtb.Rows)
                        {

                            rrow[rrowcount] = Convert.ToString(Convert.ToString(dtb.Rows[rrcount]["InOut"]) == "00:00 - 00:00" ? "" : dtb.Rows[rrcount]["InOut"]);
                            total += Convert.ToInt32(dtb.Rows[rrcount]["Duration"]);
                            rrowcount++;
                            rrcount++;
                        }
                        TimeSpan span = TimeSpan.FromMinutes(total);
                        //rrow[33] = Convert.ToString(span);
                        rrow[33] = string.Format("{0:00}:{1:00}", (int)span.TotalHours, span.Minutes);
                        //int Hour = total / 60;
                        //int Minute = total % 60;
                        //string adbas = Convert.ToString(Convert.ToInt32(Hour) + ":" + Convert.ToInt32(Minute));
                        //rrow[33] = Convert.ToString(adbas);
                        dta.Rows.Add(rrow);
                    }
                }

                foreach (DataRow rrr in dta.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();
                    bussiness.SeatNumber = Convert.ToString(rrr["Sr no"]);
                    bussiness.Code = Convert.ToString(rrr["Name"]);
                    bussiness.SurName = Convert.ToString(rrr["one"]);
                    bussiness.FatherName = Convert.ToString(rrr["two"]);
                    bussiness.FormNumber = Convert.ToString(rrr["three"]);
                    bussiness.subject1 = Convert.ToString(rrr["four"]);
                    
                    ilist.Add(bussiness);
                }
            }
            HttpContext.Current.Session["dtbio"] = dta;
            CreateReport_HTML(dta, month, post, year);
        }
        catch (Exception ex)
        {

        }
        return ilist;
    }


    [WebMethod]
    public static List<BusinessEntities> GetAttendanceDetails2(Int32 month, string post, string year, string name)
    {
        SqlDataAdapter da = null;
        DataTable dta = new DataTable();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();
        try
        {

            string condition = "";
            if (post.ToLower() != "yyy")
            {
                condition += "and b.Appointmentmode='" + post.Trim() + "'";
            }
            if (name.ToLower() != "yyy")
            {
                condition += "and b.Name='" + name.Trim() + "'";
            }

            DataTable dt = new DataTable();
            string qry = string.Format(@"select distinct a.BIO_ID,b.Name,Kamla_MachineId from tbl_HRStaff a, tbl_HRInterviewMaster b where a.Staff_ID=b.Id and isnull(a.BIO_Id,0)!=0 {0} order by Kamla_MachineId", condition);
            dt = operation.GetTable4Command(qry);

            int op = 1;
            if (dt.Rows.Count > 0)
            {
                dta.Columns.AddRange(new DataColumn[]
                                {
                                new DataColumn("Sr no"),        new DataColumn("Staff_Id"),     new DataColumn("Name") ,    // 2        
                                new DataColumn("one"),          new DataColumn("two"),          new DataColumn("three") //5
                                });
                DataTable data1 = new DataTable();
                //data1 = Data.Clone();

                foreach (DataRow row in dt.Rows)
                {
                    DataTable dtb = new DataTable();
                    string selectstatement = string.Format(@"select AttendanceLogId,convert(varchar,AttendanceDate,103) 'AttendanceDate',EmployeeID,
CONVERT(VARCHAR(5),InTime,108)  +' - '+ CONVERT(VARCHAR(5),OutTime,108) InOut,Duration from AttendanceLogs where datepart(MM, AttendanceDate)={0} and datepart(YY, AttendanceDate)={2}
 and EmployeeId={1} order by EmployeeID,AttendanceDate", month, Convert.ToInt32(row["BIO_ID"]), year);

                    string strcon = ConfigurationManager.ConnectionStrings["SqlConbio"].ConnectionString;
                    SqlConnection SqlCon = new SqlConnection(strcon);
                    SqlCon.Open();
                    SqlCommand cmd = new SqlCommand(selectstatement, SqlCon);
                    cmd.ExecuteNonQuery();
                    da = new SqlDataAdapter(cmd);
                    da.Fill(dtb);

                    if (dtb.Rows.Count > 0)
                    {
                        DataRow rrow = dta.NewRow();
                        rrow[0] = op++; rrow[1] = row["BIO_ID"]; rrow[2] = row["Name"];
                        rrow[3] = ""; rrow[4] = ""; rrow[5] = ""; 

                        int rrowcount = 3;
                        int rrcount = 0;
                        Int32 total = 0;
                        foreach (DataRow rr in dtb.Rows)
                        {

                            rrow[rrowcount] = Convert.ToString(Convert.ToString(dtb.Rows[rrcount]["InOut"]) == "00:00 - 00:00" ? "" : dtb.Rows[rrcount]["InOut"]);
                            total += Convert.ToInt32(dtb.Rows[rrcount]["Duration"]);
                            rrowcount++;
                            rrcount++;
                        }
                        TimeSpan span = TimeSpan.FromMinutes(total);
                        //rrow[31] = Convert.ToString(span);
                        rrow[31] = string.Format("{0:00}:{1:00}", (int)span.TotalHours, span.Minutes);
                        
                        dta.Rows.Add(rrow);
                    }
                }

                foreach (DataRow rrr in dta.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();
                    bussiness.SeatNumber = Convert.ToString(rrr["Sr no"]);
                    bussiness.Code = Convert.ToString(rrr["Name"]);
                    bussiness.SurName = Convert.ToString(rrr["one"]);
                    bussiness.FatherName = Convert.ToString(rrr["two"]);
                    bussiness.FormNumber = Convert.ToString(rrr["three"]);
                    bussiness.subject1 = Convert.ToString(rrr["four"]);
                    
                    ilist.Add(bussiness);
                }
            }
            HttpContext.Current.Session["dtbio"] = dta;
            CreateReport_HTML(dta, month, post, year);
        }
        catch (Exception ex)
        {

        }
        return ilist;
    }

    public static void CreateReport_HTML(DataTable dta, int month, string post, string year)
    {
        StringBuilder sb = new StringBuilder();
        OperationClass operation = new OperationClass();
        try
        {
           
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

            sb.Append("<div style='font-size: 15.0px; font-family:Calibri; border: 0px; border-style: solid;' >");
            sb.Append("<div align='center' style='margin-bottom: 5px; margin-top: 5px; margin-right:10px;margin-left:10px;'>");
            sb.Append("<div align='center' style='width:100%;'><Table border='0' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; width:100%; background:white;'>");

            sb.Append("<tr><td colspan=3 align='center' style='font-size:10.0pt; font-family:Cooper Black;font=weight:bold;'>UPANAGAR SHIKSHAN MANDAL'S</td></tr>");
            sb.Append("<Tr><Td rowspan='4'>");
            sb.Append("<img style='width:80px;height:80px;' src=\"" + MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/logo.gif")) + "\"/></td>");
            sb.Append("<Td align='center' colspan='2'><font style='font-size:18.0pt; font-family:Cooper Black;'>KAMLA RAHEJA VIDYANIDHI INSTITUTE FOR ARCHITECTURE AND ENVIRONMENTAL STUDIES</font></td>");
            sb.Append("</tr>");
            
            sb.Append("</table>");

            sb.Append("<table border='1' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; width:100%; background:white;'>");
            sb.Append("<tr>");
            sb.Append("<td align='center'>SR.NO</td>");
            sb.Append("<td align='center'>Staff ID</td>");
            sb.Append("<td align='center'>Name</td>");
            if (dta.Rows.Count > 0)
            {
                int columnlimit = dta.Columns.Count - 4;
                for (int z = 1; z <= columnlimit; z++)
                {
                    if (z >= 1 && z <= 9)
                        sb.Append("<td align='center'> 0" + z + "</td>");
                    else
                        sb.Append("<td align='center'>" + z + "</td>");
                }
                sb.Append("<td align='center'>Total</td>");
                sb.Append("</tr>");

                int count = 0;

                for (int z = 0; z < dta.Rows.Count; z++)
                {
                    int columnlimitdata = dta.Columns.Count - 2;
                    count++;
                    sb.Append("<tr>");
                    sb.Append("<td>" + count + "</td>");
                    for (int y = 1; y <= columnlimitdata; y++)
                    {
                        sb.Append("<td>" + dta.Rows[z][y] + "</td>");
                    }
                    sb.Append("<td>" + dta.Rows[z]["Total"] + "</td>");
                    sb.Append("</tr>");
                }
            }
            sb.Append("</table>");

            FileInfo ff1 = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/Admin/AttendanceReport.html"));
            if (ff1.Exists)
                ff1.Delete();

            using (StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/Admin/AttendanceReport.html"), false))
            {
                sw.Write(sb);
                sw.Close();
            }
        }
        catch
        {
        }
    }


    public static string MakeImageSrcData(string filename)
    {

        if (File.Exists(filename))
        {
            FileStream fs = new FileStream(filename, FileMode.Open, FileAccess.Read);
            byte[] filebytes = new byte[fs.Length];
            fs.Read(filebytes, 0, Convert.ToInt32(fs.Length));
            return "data:image/png;base64," +
              Convert.ToBase64String(filebytes, Base64FormattingOptions.None);
        }
        else
        {
            return null;
        }
    }
}