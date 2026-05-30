using System;
using System.Collections;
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
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.IO;

public partial class Reports_TimeTableReport : System.Web.UI.Page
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
    public static List<BusinessEntities> GetExistingTimeTableDetails(List<string> ilist1)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {

            string sql = string.Format(@"select ID,Subject_Title,Professor_Id,isnull(Professor_Name,' ')as Professor_Name,StartTime,
EndTime,Day from tbltimetabledetails where classname='{0}' and division='{1}' and acadmic_year={2} order by StartTime,Day",
                        Convert.ToString(ilist1[10]), ilist1[11], Convert.ToInt32(HttpContext.Current.Session["year"]));

            DataTable dt = opration.GetTable4Command(sql);

            DataView view = new DataView();

            string sql2 = string.Format(@"select *,roman_keyword+'/'+a.division 'Std' from tbltimetable_Replacement a,tblTeacherMaster b ,tblclassmaster c
where classname='{0}' and a.division='{3}' and a.acadmic_year={4} and a.division=c.division and a.acadmic_year=c.acadmic_year and 
classname=class_name and Professor_Id=b.teacher_code and (Lec_Date between '{1}' and '{2}')", 
                                    Convert.ToString(ilist1[10]), ilist1[1], ilist1[2],ilist1[11],Convert.ToInt32(HttpContext.Current.Session["year"]));


//            string sql2 = string.Format(@"select *from tblTeacherMaster b ,tblclassmaster c
//where class_name='{0}' and division='{3}' and acadmic_year={4}  and acadmic_year=c.acadmic_year",
// Convert.ToString(ilist1[10]), ilist1[1], ilist1[2], ilist1[11], Convert.ToInt32(HttpContext.Current.Session["year"]));


            DataTable dt2 = opration.GetTable4Command(sql2);

            DataTable table2 = new DataTable();
            table2.Columns.Add("StartTime", typeof(string));
            table2.Columns.Add("EndTime", typeof(string));
            table2.Columns.Add("Monday", typeof(string));
            table2.Columns.Add("Tuesday", typeof(string));
            table2.Columns.Add("Wednesday", typeof(string));
            table2.Columns.Add("Thursday", typeof(string));
            table2.Columns.Add("Friday", typeof(string));
            table2.Columns.Add("Saturday", typeof(string));
            DataRow row1 = table2.NewRow();
            if (dt.Rows.Count > 0)
            {
                int len = 6, len1 = 0;
                foreach (DataRow row in dt.Rows)
                {
                    if (len == 6)
                    {
                        DataRow[] rowsFiltered = dt2.Select("EntryId=" + Convert.ToInt32(row["ID"]));
                        if (rowsFiltered.Length > 0)
                        {
                            row1["Monday"] = Convert.ToString(rowsFiltered[0].ItemArray[4]) + "|" + Convert.ToInt32(rowsFiltered[0].ItemArray[1]) + "|" + Convert.ToString(rowsFiltered[0].ItemArray[14]);
                        }
                        else
                            row1["Monday"] = Convert.ToString(row["Subject_Title"]) + "|" + Convert.ToInt32(row["ID"]) + "|" + Convert.ToString(row["Professor_Name"]);

                        DateTime time = DateTime.Parse(Convert.ToString(row["StartTime"]));
                        DateTime time1 = DateTime.Parse(Convert.ToString(row["EndTime"]));
                        row1["StartTime"] = Convert.ToString(time.ToString("H:mm:ss"));
                        row1["EndTime"] = Convert.ToString(time1.ToString("H:mm:ss"));
                        len1++;
                        len--;
                    }
                    else if (len == 5)
                    {
                        DataRow[] rowsFiltered = dt2.Select("EntryId=" + Convert.ToInt32(row["ID"]));
                        if (rowsFiltered.Length > 0)
                        {
                            row1["Tuesday"] = Convert.ToString(rowsFiltered[0].ItemArray[4]) + "|" + Convert.ToInt32(rowsFiltered[0].ItemArray[1]) + "|" + Convert.ToString(rowsFiltered[0].ItemArray[14]);
                        }
                        else
                            row1["Tuesday"] = Convert.ToString(row["Subject_Title"]) + "|" + Convert.ToInt32(row["ID"]) + "|" + Convert.ToString(row["Professor_Name"]);
                        len--;
                        len1++;
                    }
                    else if (len == 4)
                    {
                        DataRow[] rowsFiltered = dt2.Select("EntryId=" + Convert.ToInt32(row["ID"]));
                        if (rowsFiltered.Length > 0)
                        {
                            row1["Wednesday"] = Convert.ToString(rowsFiltered[0].ItemArray[4]) + "|" + Convert.ToInt32(rowsFiltered[0].ItemArray[1]) + "|" + Convert.ToString(rowsFiltered[0].ItemArray[14]);
                        }
                        else
                            row1["Wednesday"] = Convert.ToString(row["Subject_Title"]) + "|" + Convert.ToInt32(row["ID"]) + "|" + Convert.ToString(row["Professor_Name"]);
                        len--;
                        len1++;
                    }
                    else if (len == 3)
                    {
                        DataRow[] rowsFiltered = dt2.Select("EntryId=" + Convert.ToInt32(row["ID"]));
                        if (rowsFiltered.Length > 0)
                        {
                            row1["Thursday"] = Convert.ToString(rowsFiltered[0].ItemArray[4]) + "|" + Convert.ToInt32(rowsFiltered[0].ItemArray[1]) + "|" + Convert.ToString(rowsFiltered[0].ItemArray[14]);
                        }
                        else
                            row1["Thursday"] = Convert.ToString(row["Subject_Title"]) + "|" + Convert.ToInt32(row["ID"]) + "|" + Convert.ToString(row["Professor_Name"]);
                        len--;
                        len1++;
                    }
                    else if (len == 2)
                    {
                        DataRow[] rowsFiltered = dt2.Select("EntryId=" + Convert.ToInt32(row["ID"]));
                        if (rowsFiltered.Length > 0)
                        {
                            row1["Friday"] = Convert.ToString(rowsFiltered[0].ItemArray[4]) + "|" + Convert.ToInt32(rowsFiltered[0].ItemArray[1]) + "|" + Convert.ToString(rowsFiltered[0].ItemArray[14]);
                        }
                        else
                            row1["Friday"] = Convert.ToString(row["Subject_Title"]) + "|" + Convert.ToInt32(row["ID"]) + "|" + Convert.ToString(row["Professor_Name"]);
                        len--;
                        len1++;
                    }
                    else if (len == 1)
                    {
                        DataRow[] rowsFiltered = dt2.Select("EntryId=" + Convert.ToInt32(row["ID"]));
                        if (rowsFiltered.Length > 0)
                        {
                            row1["Saturday"] = Convert.ToString(rowsFiltered[0].ItemArray[4]) + "|" + Convert.ToInt32(rowsFiltered[0].ItemArray[1]) + "|" + Convert.ToString(rowsFiltered[0].ItemArray[14]);
                        }
                        else
                            row1["Saturday"] = Convert.ToString(row["Subject_Title"]) + "|" + Convert.ToInt32(row["ID"]) + "|" + Convert.ToString(row["Professor_Name"]);
                        len = 6;
                        len1++;
                    }
                    if (len == 6)
                    {
                        table2.Rows.Add(row1);
                        row1 = table2.NewRow();
                    }
                    else if (len1 == dt.Rows.Count)
                    {
                        table2.Rows.Add(row1);
                    }
                }
            }
            DataSet ds = new DataSet();
            ds = new TimeTableDataSet();
            DataRow dr1 = ds.Tables["Details"].NewRow();
            string std = opration.ExecuteScalar4Command(string.Format(@"select distinct roman_keyword from tblclassmaster where acadmic_year={0} and 
                                        class_name='{1}'", Convert.ToInt32(HttpContext.Current.Session["year"]), ilist1[10]));

            dr1["batch_code"] = std + "/" + ilist1[11];
            //dr1["Standard"] = Convert.ToString(ilist1[10]) + "/" + Convert.ToString(ilist1[11]);
            ds.Tables["Details"].Rows.Add(dr1);
            int cunt = 0;

            if (table2.Rows.Count > 0)
            {
                foreach (DataRow row in table2.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();
                    bussiness.StartTime = Convert.ToString(row["StartTime"]);
                    bussiness.EndTime = Convert.ToString(row["EndTime"]);
                    bussiness.Monday = Convert.ToString(row["Monday"]);
                    bussiness.Tuesday = Convert.ToString(row["Tuesday"]);
                    bussiness.Wednesday = Convert.ToString(row["Wednesday"]);
                    bussiness.Thursday = Convert.ToString(row["Thursday"]);
                    bussiness.Friday = Convert.ToString(row["Friday"]);
                    bussiness.Saturday = Convert.ToString(row["Saturday"]);
                    try
                    {
                        DataRow dr = ds.Tables["TimeTable"].NewRow();
                        dr["Sr.No"] = cunt + 1;

                        dr["StartTime"] = Convert.ToString(row["StartTime"]);
                        dr["EndTime"] = Convert.ToString(row["EndTime"]);
                        dr["MondayDate"] = ilist1[4];
                        dr["TuesdayDate"] = ilist1[5];
                        dr["WednesdayDate"] = ilist1[6];
                        dr["ThursdayDate"] = ilist1[7];
                        dr["FridayDate"] = ilist1[8];
                        dr["SaturdayDate"] = ilist1[9];
                        string[] monday = Convert.ToString(row["Monday"]).Split('|');
                        if (monday[0] != "")
                        {
                            dr["Monday"] = monday[0];
                            dr["MondayProf"] = "Prof." + monday[2];

                        }
                        string[] tuesday = Convert.ToString(row["Tuesday"]).Split('|');
                        if (tuesday[0] != "")
                        {
                            dr["Tuesday"] = tuesday[0];
                            dr["TuesdayProf"] = "Prof." + tuesday[2];

                        }
                        string[] wednesday = Convert.ToString(row["Wednesday"]).Split('|');
                        if (wednesday[0] != "")
                        {
                            dr["Wednesday"] = wednesday[0];
                            dr["WednesdayProf"] = "Prof." + wednesday[2];

                        }
                        string[] thursday = Convert.ToString(row["Thursday"]).Split('|');
                        if (thursday[0] != "")
                        {
                            dr["Thursday"] = thursday[0];
                            dr["ThursdayProf"] = "Prof." + thursday[2];

                        }
                        string[] friday = Convert.ToString(row["Friday"]).Split('|');
                        if (friday[0] != "")
                        {
                            dr["Friday"] = friday[0];
                            dr["FridayProf"] = "Prof." + friday[2];

                        }
                        string[] saturday = Convert.ToString(row["Saturday"]).Split('|');
                        if (saturday[0] != "")
                        {
                            dr["Saturday"] = saturday[0];
                            dr["SaturdayProf"] = "Prof." + saturday[2];

                        }
                        ds.Tables["TimeTable"].Rows.Add(dr);
                        cunt++;
                    }
                    catch (Exception ex)
                    { 
                    
                    }

                    ilist.Add(bussiness);
                }
            }

            HttpContext.Current.Session["TimeTable"] = ds;

        }
        catch (Exception ex)
        {

        }
        return ilist;
    }


    [WebMethod]
    public static string GetPrintData(string batchcode, string division)
    {
        OperationClass operation = new OperationClass();
        string strREsult = "";
        string semester = "";


        string BatchFor = operation.ExecuteScalar4Command(string.Format(@"Select batchcode from tblbatchmaster where batch_for='{0}'", batchcode));

//        string sql = string.Format(@"Select ID,Subject_Title,Professor_Id,isnull(Professor_Name,' ')as Professor_Name,Upper(DateNAme(dw,(Day-1)))DayName,
//CONVERT(varchar(10),CAST(StartTime AS TIME),100)StartTime,CONVERT(varchar(10),CAST(EndTime AS TIME),100)EndTime,Day,isnull(Upper(RoomNO),'-  -')RoomNO 
//from tbltimetabledetails  where Batch_ID='{0}' and semister='{1}' order by ID,StartTime,Day", batchcode, semester);


        string sql = string.Format(@"Select ID,Subject_Title,Professor_Id,isnull(Professor_Name,' ')as Professor_Name,Upper(DateNAme(dw,(Day-1)))DayName,
CONVERT(varchar(10),CAST(StartTime AS TIME),100)StartTime,CONVERT(varchar(10),CAST(EndTime AS TIME),100)EndTime,Day
from tbltimetabledetails  where classname='{0}' and  acadmic_year={1}  order by ID,StartTime,Day", batchcode, Convert.ToInt32(HttpContext.Current.Session["year"]));
     
        
        
        
        DataTable dt = operation.GetTable4Command(sql);

        createHTMl(dt, semester, BatchFor, batchcode, division, "TimeTable");


        return strREsult;
    }


    public static void createHTMl(DataTable dt, string Semester, string BatchFor, string batchid, string division, string FileName)
    {
        OperationClass operation = new OperationClass();
        StringBuilder sb = new StringBuilder();
        try
        {
            string SemName = "";//GetSemName(Semester);
            DataTable orgdt = operation.GetTable4Command(string.Format(@"Select * from tblCompanyMaster where CompanyCode={0}", HttpContext.Current.Session["year"]));

//            string timeqry = string.Format(@"Select ID,Subject_Title,Professor_Id,isnull(Professor_Name,' ')as Professor_Name,StartTime 'InTime',EndTime 'OutTime',
//CONVERT(varchar(10),CAST(StartTime AS TIME),100)StartTime,CONVERT(varchar(10),CAST(EndTime AS TIME),100)EndTime,Day,isnull(Upper(RoomNO),'-  -')RoomNO 
//from tbltimetabledetails  where Batch_ID='{0}' and semister='{1}' and Day=1 order by ID,Day,StartTime", batchid, Semester);


            string timeqry = string.Format(@"Select ID,Subject_Title,Professor_Id,isnull(Professor_Name,' ')as Professor_Name,StartTime 'InTime',EndTime 'OutTime',
CONVERT(varchar(10),CAST(StartTime AS TIME),100)StartTime,CONVERT(varchar(10),CAST(EndTime AS TIME),100)EndTime,Day
from tbltimetabledetails  where classname='{0}' and acadmic_year={2}  and Day=1 order by ID,Day,StartTime", batchid, Semester, HttpContext.Current.Session["year"]);

            DataTable timedt = operation.GetTable4Command(timeqry);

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

            sb.Append("<div style='font-size: 15.0px; font-family:Book Antiqua; border: 0px; border-style: solid;' >");
            sb.Append("<div align='center' style='margin-bottom: 5px; margin-top: 5px; margin-right:10px;margin-left:10px;'>");
            sb.Append("<div align='center' style='width:100%;'>");

            //sb.Append("<table border='1' cellSpacing='0' cellPadding='0' style='font-size:14.0pt;font-family:Calibri;width:100%;background-image:url(" + MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/OEC COLLEGE LOGO.jpg")) + ")'>");
            sb.Append("<table border='0' cellSpacing='0' cellPadding='0' style='font-size:14.0pt; font-family:Book Antiqua; width:100%; background:white;'>");
            sb.Append("<tr>");
            sb.Append("<td colspan='4' style='align:center;text-align:center;'>" + orgdt.Rows[0]["CompanyName"] + "</td>");
            sb.Append("</tr>");
            sb.Append("<tr>");
            sb.Append("<td colspan='4' style='align:center;text-align:center;'>" + BatchFor + " - " + batchid + " - " + division + "</td>");
            sb.Append("</tr>");
            sb.Append("</table>");

            sb.Append("<br/>");

            sb.Append("<table border='1' cellSpacing='0' cellPadding='0' style='font-size:14.0pt; font-family:Book Antiqua; width:100%; background:white;'>");
              
            //sb.Append("<tr>");  
            //  sb.Append("<td>Sr.No.</td>"); 
            //    sb.Append("<td>1</td>");
            //    sb.Append("<td>2</td>");
            //    sb.Append("<td>3</td>");
            //    sb.Append("<td>4</td>");
            //    sb.Append("<td>5</td>");
            //    sb.Append("<td>6</td>"); 
            // sb.Append("</TR>");
             sb.Append("<tr>");
             sb.Append("<td>Sr.No.</td>"); 
            sb.Append("<td style='font-weight:bold;'>TIME</td>");
           
            for (int i = 0; i < timedt.Rows.Count; i++)
            {
                sb.Append("<td style='font-weight:bold;text-align:center;'>" + timedt.Rows[i]["StartTime"] + "-" + timedt.Rows[i]["EndTime"] + "</td>");
            }
            sb.Append("</tr>");

            Int32 count = 1;
            string DayName = "", statement = "";
            DataTable boxdt = new DataTable();
            for (int i = 0; i < 6; i++)
            {
                statement = "";
                DayName = operation.ExecuteScalar4Command(string.Format(@"SELECT Upper(DATENAME(DW,CAST(" + i + " AS INT))) "));
                sb.Append("<tr>");
                sb.Append("<td style='font-weight:bold; padding-left:20px'>" + count++ + "</td>");
                sb.Append("<td style='font-weight:bold;'>" + DayName + "</td>");
                for (int z = 0; z < timedt.Rows.Count; z++)
                {

                    string startdate = Convert.ToString(timedt.Rows[z]["InTime"]);

                    startdate = startdate.Replace("a.m.", "");
                    startdate = startdate.Replace("p.m.", "");

                    string enddate = Convert.ToString(timedt.Rows[z]["OutTime"]);

                    enddate = enddate.Replace("a.m.", "");
                    enddate = enddate.Replace("p.m.", "");

//                    statement = string.Format(@"Select Subject_Title,isnull(Professor_Name,' ')as Professor_Name
//from tbltimetabledetails  
//where StartTime='{0}' and EndTime='{1}' and Batch_ID='{2}'  and Day='{4}' ",
//timedt.Rows[z]["InTime"], timedt.Rows[z]["OutTime"], batchid, Semester, (i + 1)
//);


                    statement = string.Format(@"Select Subject_Title,isnull(Professor_Name,' ')as Professor_Name
from tbltimetabledetails  
where StartTime='{0}' and EndTime='{1}' and classname='{2}'  and Day='{4}' and acadmic_year={5}",
startdate, enddate, batchid, Semester, (i + 1), HttpContext.Current.Session["year"]
);

                    boxdt = operation.GetTable4Command(statement);

                    if (boxdt.Rows[0]["Subject_Title"].ToString() == "")
                    {
                        sb.Append("<td style='font-weight:bold; padding-left:30px; font-size:24px '>━</td>");
                    }
                    else
                    {
                        //sb.Append("<td>" + boxdt.Rows[0]["Subject_Title"] + "<br/> (" + boxdt.Rows[0]["Professor_Name"] + ") <br/> " + boxdt.Rows[0]["RoomNO"] + " </td>");
                        sb.Append("<td ><span style='font-weight:bold;'>" + boxdt.Rows[0]["Subject_Title"] + "</span><br/><span style='font-size:13px;'> (" + boxdt.Rows[0]["Professor_Name"] + ")</span></td>");
                    }
                }
                sb.Append("</tr>");
            }


            sb.Append("</table>");

            //FileInfo ff1 = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/TimeTable.html"));
            //if (ff1.Exists)
            //    ff1.Delete();

            if (!Directory.Exists(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"])))
                Directory.CreateDirectory(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]));
            FileInfo ff = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]) + "/" + FileName + ".xls");
            FileInfo ff1 = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/") + FileName + ".html");
            if (ff.Exists)
                ff.Delete();          

            StreamWriter sw1 = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + FileName + ".html", false);
            sw1.WriteLine(sb);
            sw1.Close();
            sb = null;

            //using (StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/TimeTable.html"), false))
            //{
            //    sw.Write(sb);
            //    sw.Close();
            //}
        }
        catch (Exception acc)
        {
        }
    }
}

