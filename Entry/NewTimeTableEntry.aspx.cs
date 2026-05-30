using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.Services;
using System.Data.SqlClient;
using System.Data;
using System.Globalization;
using System.Text;
using System.IO;

public partial class Entry_NewTimeTableEntry : System.Web.UI.Page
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

    // Added Denver
    public static List<int> GenerateRandomNumbersList(DataTable dt)
    {
        List<int> random = new List<int>();
        Random r = new Random();
        for (int g = 0; g <= 10; g++)
        {
            int x;
            x = r.Next(0, dt.Rows.Count);
            BusinessEntities busin = new BusinessEntities();
            random.Add(x);
        }
        return random;
    }
    // End Added Denver


    [WebMethod]
    public static List<BusinessEntities> GetNoOfschooldays(int days, string startday, string enddtime, string firstbreak, string secondbreak, string batch, string clas, string division, string breakschedule1, string breakschedule2, string lecture)
    {
        List<BusinessEntities> str = new List<BusinessEntities>();
        string sql;
        string strr;
        TimeSpan starttime, endtime, demo;
        string starttimes = "", endtimess = "", firstbreaktime = "", secondbreaktime = "", firstbreakschedule1 = "", sechondbreakschedule2 = "", lecturetime = "", x = "";
        DateTime time = new DateTime();
        string[] stime, etime;
        int breakid = 0;

        OperationClass operation = new OperationClass();
        DateTime times = new DateTime();

        #region commented part
        //starttime = System.TimeSpan.Parse(startday);
        //var culturesource = new CultureInfo("en-US", false);
        //var culturedest = new CultureInfo("de-DE", false);
        //string enddays = Convert.ToString(endday);
        //var dts = DateTime.Parse(enddays, culturesource);
        //string eds = Convert.ToString(dts.ToString("t", culturedest));
        //DateTime datetime = DateTime.Now;
        //string strmaxformat =datetime.ToString(endday);
        //string fromatdata = string.Format(endday, datetime);
        //DateTime datetime = DateTime.Now;
        //string timestring = datetime.ToString(endday,CultureInfo.CurrentCulture);
        //var dattime = System.DateTime.ParseExact(endday, "HH:mm:ss tt", System.Globalization.CultureInfo.InvariantCulture);
        //DateTime datetime = DateTime.Now;
        //string timestring = datetime.ToString(endday, CultureInfo.CurrentCulture);
        //DateTime sta;
        //bool res1 = DateTime.TryParse(startday, out sta);
        //    if(res1)
        //    {
        //         starttimes=sta.ToString("HH:mm:ss");

        //    }
        //    starttime = System.TimeSpan.Parse(starttimes);
        //DateTime dtss;
        //bool res = DateTime.TryParse(enddtime, out dtss);
        //if (res)
        //{
        //     endtimess = dtss.ToString("HH:mm:ss"); // 13:45:00
        //}
        //demo = System.TimeSpan.Parse(endtimess);
        //DateTime fbta;
        //bool res2 = DateTime.TryParse(firstbreak, out fbta);
        //if (res2)
        //{
        //     firstbreaktime = fbta.ToString("HH:mm:ss");
        //}

        //DateTime sbta;
        //bool res3 = DateTime.TryParse(secondbreak, out sbta);
        //if (res3)
        //{
        //     secondbreaktime = sbta.ToString("HH:mm:ss");
        //} 
        #endregion

        OperationClass op = new OperationClass();
        DataTable dt;
        string insertstatement = "";
        string details = "";
        List<int> random = new List<int>();
        try
        {

            details = string.Format("select TeacherCode,SubjectCode,Division,Class_name from tblTeacherSubjectEntry where batchcode='{1}' and Class_name='{2}' and Division='{3}'", Convert.ToInt32(HttpContext.Current.Session["Year"]), batch, clas, division);
            dt = op.GetTable4Command(details);
            for (int i = 1; i <= days; i++)
            {
                string stinsert = "";
                int l = 0;
                DateTime sta;
                bool res1 = DateTime.TryParse(startday, out sta);
                if (res1)
                {
                    starttimes = sta.ToString("HH:mm:ss");
                }
                starttime = System.TimeSpan.Parse(starttimes);
                DateTime dtss;
                bool res = DateTime.TryParse(enddtime, out dtss);
                if (res)
                {
                    endtimess = dtss.ToString("HH:mm:ss"); // 13:45:00
                }
                demo = System.TimeSpan.Parse(endtimess);
                DateTime fbta;
                bool res2 = DateTime.TryParse(firstbreak, out fbta);
                if (res2)
                {
                    firstbreaktime = fbta.ToString("HH:mm:ss");
                }
                DateTime sbta;
                bool res3 = DateTime.TryParse(secondbreak, out sbta);
                if (res3)
                {
                    secondbreaktime = sbta.ToString("HH:mm:ss");
                }
                DateTime ssta;
                bool res4 = DateTime.TryParse(breakschedule1, out ssta);
                if (res4)
                {
                    firstbreakschedule1 = ssta.ToString("HH:mm:ss");
                }
                DateTime sstta;
                bool res5 = DateTime.TryParse(breakschedule2, out sstta);
                if (res5)
                {
                    sechondbreakschedule2 = sstta.ToString("HH:mm:ss");
                }
                DateTime ssttaa;
                bool res6 = DateTime.TryParse(lecture, out ssttaa);
                if (res6)
                {
                    lecturetime = ssttaa.ToString("HH:mm:ss");
                }
                TimeSpan duration = DateTime.Parse(endtimess).Subtract(DateTime.Parse(startday));
                int timespa = duration.Hours;
                //    for()
                //    {
                //    string insert = operation.ExecuteScalar4Command("@if exists(select * from tbltimetabledetails where professor_Id={0}) begin insert into tbltimetabledetails(professor_Id,batchcode,classname,division,subject_code,day,StartTime,EndTime,created_on,created_by)values({0},'{1}','{2}','{3}',{4},{5},'{6}','{7}',getdate(),'{8}') select 100 end else  begin select -1 end ");
                //}  
                /*
                 * // Coded Vicky
                Random r = new Random();
                for (int g = 0; g <= 10; g++)
                {
                    int x;
                    //  do
                    x = r.Next(0, dt.Rows.Count);
                    // while (random.Contains(x));
                    BusinessEntities busin = new BusinessEntities();
                    //busin.NO=rdoubl;
                    random.Add(x);
                }
                */
                random = GenerateRandomNumbersList(dt);

                int randomIndex = 0;
                for (int j = 0; j < Convert.ToInt32(timespa * 2); j++)
                {

                    endtime = starttime + TimeSpan.Parse(lecturetime);
                    if (starttime == TimeSpan.Parse(firstbreaktime))
                    {
                        random = GenerateRandomNumbersList(dt);
                        if (dt.Rows.Count > 0)
                        {
                            foreach (DataRow dr in dt.Rows)
                            {
                                string strinsert = operation.ExecuteScalar4Command(string.Format(@"if not exists(select Professor_Id from
tbltimetabledetails where StartTime='{0}' and EndTime='{1}' and day={2} and acadmicyear={3} and batchcode='{4}')begin select
100 end else begin select -1 end", starttime, endtime, i, Convert.ToInt32(HttpContext.Current.Session["Year"]), batch));
                                if (strinsert == "100")
                                {
                                    endtime = starttime + TimeSpan.Parse(firstbreakschedule1);
                                    insertstatement = operation.ExecuteScalar4Command(string.Format(@"if not exists(select * from tbltimetabledetails where StartTime='{1}' and EndTime='{2}' and Classname='{5}' and Day={3}) 
                                begin insert into tbltimetabledetails(acadmicyear,StartTime,EndTime,Day,batchcode,Classname,Division, created_by) 
                        values({0},'{1}','{2}',{3},'{4}','{5}','{6}',{7}) select 100 end else begin select 150 end", Convert.ToInt32(HttpContext.Current.Session["Year"]),
                                starttime, endtime, i, batch, clas, division, Convert.ToInt32(HttpContext.Current.Session["UserId"])));
                                }
                                else
                                {
                                    break;
                                }
                            }
                        }
                        BusinessEntities buss = new BusinessEntities();
                        buss.StartTime = Convert.ToString(starttime);
                        buss.EndTime = Convert.ToString(endtime);
                        buss.Day = i;
                        str.Add(buss);
                        starttime = endtime;
                        if (endtime == demo)
                        {
                            break;
                        }
                        l++;
                        randomIndex += 1;
                    }
                    if (starttime == TimeSpan.Parse(secondbreaktime))
                    {
                        random = GenerateRandomNumbersList(dt);
                        if (dt.Rows.Count > 0)
                        {
                            foreach (DataRow dr in dt.Rows)
                            {
                                string strinsert = operation.ExecuteScalar4Command(string.Format(@"if not exists(select Professor_Id from
tbltimetabledetails where StartTime='{0}' and EndTime='{1}' and day={2} and acadmicyear={3} and batchcode='{4}')begin select
100 end else begin select -1 end", starttime, endtime, i, Convert.ToInt32(HttpContext.Current.Session["Year"]), batch));
                                if (strinsert == "100")
                                {
                                    endtime = starttime + TimeSpan.Parse(sechondbreakschedule2);
                                    insertstatement = operation.ExecuteScalar4Command(string.Format(@"if not exists(select * from tbltimetabledetails where StartTime='{1}' and EndTime='{2}' and Classname='{5}' and Day={3}) 
                                begin insert into tbltimetabledetails(acadmicyear,StartTime,EndTime,Day,batchcode,Classname,Division, created_by) 
                        values({0},'{1}','{2}',{3},'{4}','{5}','{6}',{7}) select 100 end else begin select 150 end", Convert.ToInt32(HttpContext.Current.Session["Year"]),
                                starttime, endtime, i, batch, clas, division, Convert.ToInt32(HttpContext.Current.Session["UserId"])));
                                }
                                else
                                {
                                    break;
                                }
                            }
                        }
                        BusinessEntities buss = new BusinessEntities();
                        buss.StartTime = Convert.ToString(starttime);
                        buss.EndTime = Convert.ToString(endtime);
                        buss.Day = i;
                        str.Add(buss);
                        starttime = endtime;
                        if (endtime == demo)
                        {
                            break;
                        }
                        l++;
                        randomIndex += 1;
                    }
                    if (dt.Rows.Count > 0)
                    {
                        random = GenerateRandomNumbersList(dt);
                        foreach (DataRow dr in dt.Rows)
                        {
                            string z = string.Format(@"if not exists(select Professor_Id from
tbltimetabledetails where StartTime='{0}' and EndTime='{1}' and day={2} and acadmicyear={3} and batchcode='{4}')begin select
100 end else begin select -1 end", starttime, endtime, i, Convert.ToInt32(HttpContext.Current.Session["Year"]), batch);
                            string strinsert = operation.ExecuteScalar4Command(z);
                            if (strinsert == "100")
                            {
                                endtime = starttime + TimeSpan.Parse(lecturetime);
                                insertstatement = operation.ExecuteScalar4Command(string.Format(@"if not exists(select * from tbltimetabledetails where Professor_Id={1} and
                        StartTime='{3}' and EndTime='{4}' and day={5}) begin insert into tbltimetabledetails(acadmicyear,Professor_Id,Subject_code,StartTime,EndTime,Day,batchcode,Classname,Division, created_by) 
                        values({0},'{1}','{2}','{3}','{4}',{5},'{6}','{7}','{8}',{9}) select 100 end else begin select 150 end", Convert.ToInt32(HttpContext.Current.Session["Year"]),
                               dt.Rows[(random[j])]["TeacherCode"], dt.Rows[(random[j])]["subjectcode"], starttime, endtime, i, batch, clas, division, Convert.ToInt32(HttpContext.Current.Session["UserId"])));

                            }
                            else
                            {
                                break;
                            }
                        }
                    }
                    BusinessEntities busss = new BusinessEntities();
                    busss.StartTime = Convert.ToString(starttime);
                    busss.EndTime = Convert.ToString(endtime);
                    busss.Day = i;
                    str.Add(busss);
                    starttime = starttime + TimeSpan.Parse(lecturetime);
                    if (endtime == demo)
                    {
                        break;
                    }
                    l++;

                    randomIndex += 1;
                }

            }
            //if (dt.Rows.Count > 0)
            //{
            //    strr = "Success";
            //}
            //else
            //{
            //    strr = "Error";
            //}
            //List<int> m = new List<int>();
            //for (int x = 0; x < str.Count; x++)
            //{

            //    m.Add(x);
            //}

            //str = Displaytimetable(batch, clas, division);
        }

        catch (Exception ed)
        {

        }

        return str;
    }

    [WebMethod]
    public static List<BusinessEntities> getdetails()
    {

        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass op = new OperationClass();
        try
        {
            string displaytime = string.Format(@"select distinct(batchcode) from tbltimetabledetails where acadmicyear={0}", Convert.ToInt32(HttpContext.Current.Session["Year"]));
            DataTable dt = op.GetTable4Command(displaytime);
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                BusinessEntities buss = new BusinessEntities();
                buss.BatchCode = Convert.ToString(dt.Rows[i]["batchcode"]);
                ilist.Add(buss);
            }

        }
        catch (Exception ex)
        {

        }
        return ilist;
    }

    [WebMethod]
    public static List<BusinessEntities> getstandart(string Batch)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();
        try
        {
            string diplayclass = string.Format(@"select distinct(classname) from tbltimetabledetails where batchcode='{0}' and acadmicyear={1}", Batch, Convert.ToInt32(HttpContext.Current.Session["Year"]));
            DataTable dt = operation.GetTable4Command(diplayclass);
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                BusinessEntities bus = new BusinessEntities();
                bus.Classname = Convert.ToString(dt.Rows[i]["classname"]).ToUpper();
                ilist.Add(bus);
            }
        }
        catch (Exception ex)
        {
        }
        return ilist;
    }

    [WebMethod]
    public static List<BusinessEntities> getdivision(string Batch, string Class)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();
        try
        {
            string diplayclass = string.Format(@"select distinct(division) from tbltimetabledetails where batchcode='{0}' and classname='{1}' and acadmicyear={2} ", Batch, Class, Convert.ToInt32(HttpContext.Current.Session["Year"]));
            DataTable dt = operation.GetTable4Command(diplayclass);
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                BusinessEntities bus = new BusinessEntities();
                bus.Division = Convert.ToString(dt.Rows[i]["division"]).ToUpper();
                ilist.Add(bus);
            }
        }
        catch (Exception ex)
        {
        }
        return ilist;
    }

    [WebMethod]
    public static List<BusinessEntities> getprofessor(string Batch, string Class, string Division)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();
        try
        {
            string diplayclass = string.Format(@"select distinct(b.Teacher_Name) as Teacher from tbltimetabledetails a,tblTeacherMaster b where a.batchcode='{0}' and a.classname='{1}' and a.division='{2}' and acadmicyear={3} and a.Professor_Id=b.Teacher_Code", Batch, Class, Division, Convert.ToInt32(HttpContext.Current.Session["Year"]));
            DataTable dt = operation.GetTable4Command(diplayclass);
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                BusinessEntities bus = new BusinessEntities();
                bus.Name = Convert.ToString(dt.Rows[i]["Teacher"]).ToUpper();
                ilist.Add(bus);
            }
        }
        catch (Exception ex)
        {
        }
        return ilist;
    }

    [WebMethod]
    public static List<BusinessEntities> getacadmicyears()
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();
        try
        {
            string acadmicyear = string.Format(@"select acadmicyear from tblcompanymaster");
            DataTable dt = operation.GetTable4Command(acadmicyear);
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                BusinessEntities bus = new BusinessEntities();
                bus.Name = Convert.ToString(dt.Rows[i]["acadmicyear"]);
                ilist.Add(bus);
            }
        }
        catch (Exception ex)
        {

        }
        return ilist;
    }

    [WebMethod]
    public static string fncreatefile(string batch, string clas, string division, string acadmi)
    {
        string strmsg = "";
        try
        {
            OperationClass operation = new OperationClass();
            string genrate = string.Format(@"select a.batchcode,a.classname,a.division,c.subject_name,b.Teacher_Name,a.Day,a.StartTime,a.EndTime from tbltimetabledetails a, tblTeacherMaster b,tblsubjectmaster c,tblcompanymaster d where a.Subject_Code=c.id and a.Professor_Id=b.Teacher_Code and d.CompanyCode=a.acadmicyear and
d.acadmicyear='{0}'", acadmi);
            DataTable dt = operation.GetTable4Command(genrate);
            GenerateHTML(dt, batch, clas, division, acadmi);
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

    public static void GenerateHTML(DataTable dt, string Batch, string Class, string Division, string acadmi)
    {
        OperationClass operation = new OperationClass();
        DataTable dtvalue = dt;
        string day = "";
        try
        {
            DataTable dtorg = operation.GetTable4Command(string.Format(@"select trust,orgname,address,telephoneno,Emailid from tblorgmaster"));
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
            sb.Append("<table border='1' cellspacing='0' cellpadding='0' align='center' width='100%' style='font-size:12px;'>");
            sb.Append("<tr>");
            string dd = operation.ExecuteScalar4Command(string.Format("select distinct Day from tbltimetabledetails where acadmicyear={0} and Day=1", Convert.ToInt32(HttpContext.Current.Session["Year"])));
            if (dd == "1")
            {
                DataTable d = operation.GetTable4Command(string.Format(@"select distinct(a.ID), a.batchcode, a.classname, a.division, upper(c.subject_name) as 'subject_name',upper(b.Teacher_Name) as 'Teacher_Name',CONVERT(varchar(15),CAST(StartTime AS Time),100) as 'StartTime',CONVERT(varchar(15),CAST(EndTime AS Time),100)as 'Endtime' 
from tbltimetabledetails a left join tblTeacherMaster b on a.Professor_Id = b.Teacher_Code left join tblsubjectmaster c on c.id = a.Subject_Code 
where a.batchcode = '" + Batch + "' and classname = '" + Class + "' and division = '" + Division + "' and Day = 1 and acadmicyear={0};", Convert.ToInt32(HttpContext.Current.Session["Year"])));
                string y = operation.ExecuteScalar4Command(string.Format("select count(Day) from tbltimetabledetails where Day=1 and acadmicyear={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
                sb.Append("<td colspan='" + y + 2 + "' style='text-align:center;'>");
                sb.Append("<header><hgroup>");
                sb.Append(@"<span class='capitalize' colspan='" + y + "'>" + dtorg.Rows[0]["trust"] + @"</span><br>
            <span class='h3 capitalize' colspan='" + y + 2 + "'>" + dtorg.Rows[0]["orgname"] + @"</span><br>
            <span class='capitalize' colspan='" + y + 2 + "'>" + dtorg.Rows[0]["address"] + @"</span>");
                sb.Append("</hgroup></header>");
                sb.Append("</td></tr>");
                sb.Append("<tr>");
                sb.Append("<td class='capitalize' colspan='3' align='center'>Batch:" + dtvalue.Rows[0]["batchcode"] + "</td>");
                string classstarttime = operation.ExecuteScalar4Command(string.Format("select top 1(CONVERT(varchar(15),CAST(StartTime AS Time),100))  as 'StartTime' from tbltimetabledetails where Day=1 and acadmicyear={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
                string classendtime = operation.ExecuteScalar4Command(string.Format("select top 1(CONVERT(varchar(15),CAST(EndTime AS Time),100))  as 'EndTime' from tbltimetabledetails where day=1 and acadmicyear={0} order by EndTime", Convert.ToInt32(HttpContext.Current.Session["Year"])));
                sb.Append("<td colspan='2' align='center'>Class:" + dtvalue.Rows[0]["classname"] + "</td><td colspan='2' align='center'> Division:" + dtvalue.Rows[0]["division"] + "</td>");
                long z = long.Parse(y);
                long f = z - 7;
                sb.Append("<td colspan='" + f + 2 + "' align='center'> Class Time:" + classstarttime + "--" + classendtime + "</td></tr>");
                sb.Append("<tr><td align='center' colspan='2'>Period</td>");
                for (int i = 1; i <= d.Rows.Count; i++)
                {
                    sb.Append("<td align='center'>" + i + "</td>");
                }
                sb.Append("</tr>");
                sb.Append("<tr><td align='center' colspan='2'>TIME</td>");
                for (int i = 0; i < d.Rows.Count; i++)
                {
                    sb.Append("<td align='center'>" + d.Rows[i]["StartTime"] + "-" + d.Rows[i]["EndTime"] + "</td>");
                }
                sb.Append("</tr>");
                sb.Append("<tr><td align='center' rowspan='2'>Monday</td><td align='center'>Subject</td>");
                for (int i = 0; i < d.Rows.Count; i++)
                {
                    sb.Append("<td align='center' width='10%'>" + d.Rows[i]["subject_name"].ToString().ToUpper() + "</td>");
                }
                sb.Append("<table1>");
                sb.Append("<tr><td align='center'>Professor Name</td>");
                DataTable dy = operation.GetTable4Command(string.Format(@"SELECT a.ID, a.batchcode, a.classname, a.division, a.Subject_Code, b.Teacher_Name, a.[Day]
from tbltimetabledetails a left join tblTeacherMaster b on a.Professor_Id = b.Teacher_Code left join tblsubjectmaster c on c.id = a.Subject_Code 
where a.batchcode = '" + Batch + "' and classname = '" + Class + "' and division = '" + Division + "' and Day = 1 and acadmicyear={0};", Convert.ToInt32(HttpContext.Current.Session["Year"])));
                for (int i = 0; i < dy.Rows.Count; i++)
                {
                    if (dy.Rows[i]["Teacher_Name"].ToString() == "" || dy.Rows[i]["Teacher_Name"].ToString() == null)
                    {
                        sb.Append("<td align='center' width='10%'>Break </td>");
                    }
                    else
                    {
                        sb.Append("<td align='center' width='10%'>" + dy.Rows[i]["Teacher_Name"].ToString().ToUpper() + "</td>");
                    }
                }
                sb.Append("</tr>");
                sb.Append("</table1>");
                sb.Append("</tr>");
            }
            string dd1 = operation.ExecuteScalar4Command(string.Format("select distinct Day from tbltimetabledetails where Day=2 and acadmicyear={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
            if (dd1 == "2")
            {
                DataTable d = operation.GetTable4Command(string.Format(@"select distinct(a.ID), a.batchcode, a.classname, a.division, upper(c.subject_name) as 'subject_name',upper(b.Teacher_Name) as 'Teacher_Name',CONVERT(varchar(15),CAST(StartTime AS Time),100) as 'StartTime',CONVERT(varchar(15),CAST(EndTime AS Time),100)as 'Endtime' 
from tbltimetabledetails a left join tblTeacherMaster b on a.Professor_Id = b.Teacher_Code left join tblsubjectmaster c on c.id = a.Subject_Code 
where a.batchcode = '" + Batch + "' and classname = '" + Class + "' and division = '" + Division + "' and Day = 2 and acadmicyear={0};", Convert.ToInt32(HttpContext.Current.Session["Year"])));
                sb.Append("<tr><td align='center' rowspan='2'>Tuesday</td><td align='center'>Subject</td>");
                for (int i = 0; i < d.Rows.Count; i++)
                {
                    sb.Append("<td align='center' width='10%'>" + d.Rows[i]["subject_name"].ToString().ToUpper() + "</td>");
                }
                sb.Append("<table1>");
                sb.Append("<tr><td align='center'>Professor Name</td>");
                DataTable dy = operation.GetTable4Command(string.Format(@"select  b.Teacher_Name
from tbltimetabledetails a left join tblTeacherMaster b on a.Professor_Id = b.Teacher_Code left join tblsubjectmaster c on c.id = a.Subject_Code 
where a.batchcode = '" + Batch + "' and classname = '" + Class + "' and division = '" + Division + "' and Day = 2 and acadmicyear={0};", Convert.ToInt32(HttpContext.Current.Session["Year"])));
                for (int i = 0; i < dy.Rows.Count; i++)
                {
                    if (dy.Rows[i]["Teacher_Name"].ToString() == "" || dy.Rows[i]["Teacher_Name"].ToString() == null)
                    {
                        sb.Append("<td align='center' width='10%'>Break </td>");
                    }
                    else
                    {
                        sb.Append("<td align='center' width='10%'>" + dy.Rows[i]["Teacher_Name"].ToString().ToUpper() + "</td>");
                    }
                }
                sb.Append("</tr>");
                sb.Append("</table1>");
                sb.Append("</tr>");
            }
            string dd2 = operation.ExecuteScalar4Command(string.Format("select distinct Day from tbltimetabledetails where Day=3 and acadmicyear={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
            if (dd2 == "3")
            {
                DataTable d = operation.GetTable4Command(string.Format(@"select distinct(a.ID), a.batchcode, a.classname, a.division, upper(c.subject_name) as 'subject_name',upper(b.Teacher_Name) as 'Teacher_Name',CONVERT(varchar(15),CAST(StartTime AS Time),100) as 'StartTime',CONVERT(varchar(15),CAST(EndTime AS Time),100)as 'Endtime' 
from tbltimetabledetails a left join tblTeacherMaster b on a.Professor_Id = b.Teacher_Code left join tblsubjectmaster c on c.id = a.Subject_Code 
where a.batchcode = '" + Batch + "' and classname = '" + Class + "' and division = '" + Division + "' and Day = 3 and acadmicyear={0};", Convert.ToInt32(HttpContext.Current.Session["Year"])));
                sb.Append("<tr><td align='center' rowspan='2'>Wednesday</td><td align='center'>Subject</td>");
                for (int i = 0; i < d.Rows.Count; i++)
                {
                    sb.Append("<td align='center' width='10%'>" + d.Rows[i]["subject_name"].ToString().ToUpper() + "</td>");
                }
                sb.Append("<table1>");
                sb.Append("<tr><td align='center'>Professor Name</td>");
                DataTable dy = operation.GetTable4Command(string.Format(@"select  b.Teacher_Name
from tbltimetabledetails a left join tblTeacherMaster b on a.Professor_Id = b.Teacher_Code left join tblsubjectmaster c on c.id = a.Subject_Code 
where a.batchcode = '" + Batch + "' and classname = '" + Class + "' and division = '" + Division + "' and Day = 3 and acadmicyear={0};", Convert.ToInt32(HttpContext.Current.Session["Year"])));
                for (int i = 0; i < dy.Rows.Count; i++)
                {
                    if (dy.Rows[i]["Teacher_Name"].ToString() == "" || dy.Rows[i]["Teacher_Name"].ToString() == null)
                    {
                        sb.Append("<td align='center' width='10%'>Break </td>");
                    }
                    else
                    {
                        sb.Append("<td align='center' width='10%'>" + dy.Rows[i]["Teacher_Name"].ToString().ToUpper() + "</td>");
                    }
                }
                sb.Append("</tr>");
                sb.Append("</table1>");
                sb.Append("</tr>");
            }
            string dd3 = operation.ExecuteScalar4Command(string.Format("select distinct Day from tbltimetabledetails where Day=4 and acadmicyear={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
            if (dd3 == "4")
            {
                DataTable d = operation.GetTable4Command(string.Format(@"select distinct(a.ID), a.batchcode, a.classname, a.division, upper(c.subject_name) as 'subject_name',upper(b.Teacher_Name) as 'Teacher_Name',CONVERT(varchar(15),CAST(StartTime AS Time),100) as 'StartTime',CONVERT(varchar(15),CAST(EndTime AS Time),100)as 'Endtime' 
from tbltimetabledetails a left join tblTeacherMaster b on a.Professor_Id = b.Teacher_Code left join tblsubjectmaster c on c.id = a.Subject_Code 
where a.batchcode = '" + Batch + "' and classname = '" + Class + "' and division = '" + Division + "' and Day = 4 and acadmicyear={0};", Convert.ToInt32(HttpContext.Current.Session["Year"])));
                sb.Append("<tr><td align='center' rowspan='2'>Thursday</td><td align='center'>Subject</td>");
                for (int i = 0; i < d.Rows.Count; i++)
                {
                    sb.Append("<td align='center' width='10%'>" + d.Rows[i]["subject_name"].ToString().ToUpper() + "</td>");
                }
                sb.Append("<table1>");
                sb.Append("<tr><td align='center'>Professor Name</td>");
                DataTable dy = operation.GetTable4Command(string.Format(@"select  b.Teacher_Name
from tbltimetabledetails a left join tblTeacherMaster b on a.Professor_Id = b.Teacher_Code left join tblsubjectmaster c on c.id = a.Subject_Code 
where a.batchcode = '" + Batch + "' and classname = '" + Class + "' and division = '" + Division + "' and Day = 4 and acadmicyear={0};", Convert.ToInt32(HttpContext.Current.Session["Year"])));
                for (int i = 0; i < dy.Rows.Count; i++)
                {
                    if (dy.Rows[i]["Teacher_Name"].ToString() == "" || dy.Rows[i]["Teacher_Name"].ToString() == null)
                    {
                        sb.Append("<td align='center' width='10%'>Break </td>");
                    }
                    else
                    {
                        sb.Append("<td align='center' width='10%'>" + dy.Rows[i]["Teacher_Name"].ToString().ToUpper() + "</td>");
                    }
                }
                sb.Append("</tr>");
                sb.Append("</table1>");
                sb.Append("</tr>");
            }
            string dd4 = operation.ExecuteScalar4Command(string.Format("select distinct Day from tbltimetabledetails where Day=5 and acadmicyear={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
            if (dd4 == "5")
            {
                DataTable d = operation.GetTable4Command(string.Format(@"select distinct(a.ID), a.batchcode, a.classname, a.division, upper(c.subject_name) as 'subject_name',upper(b.Teacher_Name) as 'Teacher_Name',CONVERT(varchar(15),CAST(StartTime AS Time),100) as 'StartTime',CONVERT(varchar(15),CAST(EndTime AS Time),100)as 'Endtime' 
from tbltimetabledetails a left join tblTeacherMaster b on a.Professor_Id = b.Teacher_Code left join tblsubjectmaster c on c.id = a.Subject_Code 
where a.batchcode = '" + Batch + "' and classname = '" + Class + "' and division = '" + Division + "' and Day = 5 and acadmicyear={0};", Convert.ToInt32(HttpContext.Current.Session["Year"])));
                sb.Append("<tr><td align='center' rowspan='2'>Friday</td><td align='center'>Subject</td>");
                for (int i = 0; i < d.Rows.Count; i++)
                {
                    sb.Append("<td align='center' width='10%'>" + d.Rows[i]["subject_name"].ToString().ToUpper() + "</td>");
                }
                sb.Append("<table1>");
                sb.Append("<tr><td align='center'>Professor Name</td>");
                DataTable dy = operation.GetTable4Command(string.Format(@"select  b.Teacher_Name
from tbltimetabledetails a left join tblTeacherMaster b on a.Professor_Id = b.Teacher_Code left join tblsubjectmaster c on c.id = a.Subject_Code 
where a.batchcode = '" + Batch + "' and classname = '" + Class + "' and division = '" + Division + "' and Day = 5 and acadmicyear={0};", Convert.ToInt32(HttpContext.Current.Session["Year"])));
                for (int i = 0; i < dy.Rows.Count; i++)
                {
                    if (dy.Rows[i]["Teacher_Name"].ToString() == "" || dy.Rows[i]["Teacher_Name"].ToString() == null)
                    {
                        sb.Append("<td align='center' width='10%'>Break </td>");
                    }
                    else
                    {
                        sb.Append("<td align='center' width='10%'>" + dy.Rows[i]["Teacher_Name"].ToString().ToUpper() + "</td>");
                    }
                }
                sb.Append("</tr>");
                sb.Append("</table1>");
                sb.Append("</tr>");
            }
            string dd5 = operation.ExecuteScalar4Command(string.Format("select distinct Day from tbltimetabledetails where Day=6 and acadmicyear={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
            if (dd5 == "6")
            {
                DataTable d = operation.GetTable4Command(string.Format(@"select distinct(a.ID), a.batchcode, a.classname, a.division, upper(c.subject_name) as 'subject_name',upper(b.Teacher_Name) as 'Teacher_Name',CONVERT(varchar(15),CAST(StartTime AS Time),100) as 'StartTime',CONVERT(varchar(15),CAST(EndTime AS Time),100)as 'Endtime' 
from tbltimetabledetails a left join tblTeacherMaster b on a.Professor_Id = b.Teacher_Code left join tblsubjectmaster c on c.id = a.Subject_Code 
where a.batchcode = '" + Batch + "' and classname = '" + Class + "' and division = '" + Division + "' and Day = 6 and acadmicyear={0};", Convert.ToInt32(HttpContext.Current.Session["Year"])));
                sb.Append("<tr><td align='center' rowspan='2'>Saturday</td><td align='center'>Subject</td>");
                for (int i = 0; i < d.Rows.Count; i++)
                {
                    sb.Append("<td align='center' width='10%'>" + d.Rows[i]["subject_name"].ToString().ToUpper() + "</td>");
                }
                sb.Append("<table1>");
                sb.Append("<tr><td align='center'>Professor Name</td>");
                DataTable dy = operation.GetTable4Command(string.Format(@"select  b.Teacher_Name
from tbltimetabledetails a left join tblTeacherMaster b on a.Professor_Id = b.Teacher_Code left join tblsubjectmaster c on c.id = a.Subject_Code 
where a.batchcode = '" + Batch + "' and classname = '" + Class + "' and division = '" + Division + "' and Day = 6 and acadmicyear={0};", Convert.ToInt32(HttpContext.Current.Session["Year"])));
                for (int i = 0; i < dy.Rows.Count; i++)
                {
                    if (dy.Rows[i]["Teacher_Name"].ToString() == "" || dy.Rows[i]["Teacher_Name"].ToString() == null)
                    {
                        sb.Append("<td align='center' width='10%'>Break </td>");
                    }
                    else
                    {
                        sb.Append("<td align='center' width='10%'>" + dy.Rows[i]["Teacher_Name"].ToString().ToUpper() + "</td>");
                    }
                }
                sb.Append("</tr>");
                sb.Append("</table1>");
                sb.Append("</tr>");
            }
            sb.Append("</tbody>");
            sb.Append("</table>");
            sb.Append("</body>");
            sb.Append("</html>");
            if (!Directory.Exists(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"])))
                Directory.CreateDirectory(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]));
            FileInfo ff = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]) + "/" + "Timetable.html");
            FileInfo ff1 = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/") + "Timetable.html");
            if (ff.Exists)
                ff.Delete();
            if (ff1.Exists)
                ff1.Delete();
            StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + "Timetable.html", false);
            StreamWriter sw1 = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]) + "/" + "Timetable.html", false);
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

    [WebMethod]
    public static string profcreatefile(string batch, string clas, string division, string acadmi, string professor)
    {
        string strmsg = "";
        try
        {
            OperationClass operation = new OperationClass();
            string generate = string.Format(@"select a.batchcode,a.classname,a.division,c.subject_name,b.Teacher_Name,a.Day,a.StartTime,a.EndTime from tbltimetabledetails a, tblTeacherMaster b,tblsubjectmaster c,tblcompanymaster d where a.Subject_Code=c.id and a.Professor_Id=b.Teacher_Code and d.CompanyCode=a.acadmicyear and
d.acadmicyear='{0}' and b.Teacher_Name='{1}'", acadmi, professor);
            DataTable dts = operation.GetTable4Command(generate);
            GenerateHTMLperson(dts, batch, clas, division, acadmi, professor);
            if (dts.Rows.Count > 0)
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
    [WebMethod]
    public static void GenerateHTMLperson(DataTable dts, string batch, string clas, string division, string acadmi, string professor)
    {
        OperationClass operation = new OperationClass();
        DataTable dtvalue = dts;
        string day = "";
        try
        {
            DataTable dtorg = operation.GetTable4Command(string.Format(@"select trust,orgname,address,telephoneno,Emailid from tblorgmaster"));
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
            sb.Append("<table border='1' cellspacing='0' cellpadding='0' align='center' width='100%' style='font-size:12px;'>");
            sb.Append("<tr>");
            string dd = operation.ExecuteScalar4Command(string.Format("select distinct Day from tbltimetabledetails where Day=1 and acadmicyear={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
            if (dd == "1")
            {
                DataTable d = operation.GetTable4Command(string.Format(@"select a.ID, a.batchcode, a.classname, a.division, upper(c.subject_name) as 'subject_name',upper(b.Teacher_Name) as 'Teacher_Name',CONVERT(varchar(15),CAST(StartTime AS Time),100) as 'StartTime',CONVERT(varchar(15),CAST(EndTime AS Time),100)as 'Endtime' 
from tbltimetabledetails a left join tblTeacherMaster b on a.Professor_Id = b.Teacher_Code left join tblsubjectmaster c on c.id = a.Subject_Code 
where a.batchcode = '" + batch + "' and classname = '" + clas + "' and division = '" + division + "' and Day = 1 and acadmicyear={0};", Convert.ToInt32(HttpContext.Current.Session["Year"])));
                string y = operation.ExecuteScalar4Command(string.Format("select count(Day) from tbltimetabledetails where Day=1 and acadmicyear={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
                sb.Append("<td colspan='" + y + 2 + "' style='text-align:center;'>");
                sb.Append("<header><hgroup>");
                sb.Append(@"<span class='capitalize' colspan='" + y + "'>" + dtorg.Rows[0]["trust"] + @"</span><br>
            <span class='h3 capitalize' colspan='" + y + 2 + "'>" + dtorg.Rows[0]["orgname"] + @"</span><br>
            <span class='capitalize' colspan='" + y + 2 + "'>" + dtorg.Rows[0]["address"] + @"</span>");
                sb.Append("</hgroup></header>");
                sb.Append("</td></tr>");
                sb.Append("<tr>");
                sb.Append("<td class='capitalize' colspan='3' align='center'>Batch:" + dtvalue.Rows[0]["batchcode"] + "</td>");
                string classstarttime = operation.ExecuteScalar4Command(string.Format("select top 1(CONVERT(varchar(15),CAST(StartTime AS Time),100))  as 'StartTime' from tbltimetabledetails where day=1 and acadmicyear={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
                string classendtime = operation.ExecuteScalar4Command(string.Format("select top 1(CONVERT(varchar(15),CAST(EndTime AS Time),100))  as 'EndTime' from tbltimetabledetails where day=1 and acadmicyear={0} order by EndTime", Convert.ToInt32(HttpContext.Current.Session["Year"])));
                sb.Append("<td colspan='2' align='center'>Class:" + dtvalue.Rows[0]["classname"] + "</td><td colspan='2' align='center'> Division:" + dtvalue.Rows[0]["division"] + "</td>");
                long z = long.Parse(y);
                long f = z - 7;
                sb.Append("<td colspan='" + f + 2 + "' align='center'> Class Time:" + classstarttime + "--" + classendtime + "</td></tr>");
                sb.Append("<tr><td align='center' colspan='2'>Period</td>");
                for (int i = 1; i <= d.Rows.Count; i++)
                {
                    sb.Append("<td align='center'>" + i + "</td>");
                }
                sb.Append("</tr>");
                sb.Append("<tr><td align='center' colspan='2'>TIME</td>");
                for (int i = 0; i < d.Rows.Count; i++)
                {
                    sb.Append("<td align='center'>" + d.Rows[i]["StartTime"] + "-" + d.Rows[i]["EndTime"] + "</td>");
                }
                sb.Append("</tr>");
                sb.Append("<tr><td align='center' rowspan='2'>Monday</td><td align='center'>Subject</td>");
                for (int i = 0; i < d.Rows.Count; i++)
                {
                    sb.Append("<td align='center' width='10%'>" + d.Rows[i]["subject_name"] + "</td>");
                }
                sb.Append("<table1>");
                sb.Append("<tr><td align='center'>Professor Name</td>");
                DataTable dy = operation.GetTable4Command(string.Format(@"select  b.Teacher_Name
from tbltimetabledetails a left join tblTeacherMaster b on a.Professor_Id = b.Teacher_Code left join tblsubjectmaster c on c.id = a.Subject_Code 
where a.batchcode = '" + batch + "' and classname = '" + clas + "' and division = '" + division + "' and Day = 1 and acadmicyear={0};", Convert.ToInt32(HttpContext.Current.Session["Year"])));

                for (int i = 0; i < dy.Rows.Count; i++)
                {
                    if (dy.Rows[i]["Teacher_Name"].ToString().ToLower() == professor.ToLower())
                    {
                        sb.Append("<td align='center' width='10%'>" + professor + "</td>");
                    }
                    else
                    {
                        if (dy.Rows[i]["Teacher_Name"].ToString() == "" || dy.Rows[i]["Teacher_Name"].ToString() == null)
                        {
                            sb.Append("<td align='center' width='10%'>Break </td>");
                        }
                        else
                        {
                            sb.Append("<td align='center' width='10%'></td>");

                        }
                    }
                }
                sb.Append("</tr>");
                sb.Append("</table1>");
                sb.Append("</tr>");
            }
            string dd1 = operation.ExecuteScalar4Command(string.Format("select distinct Day from tbltimetabledetails where Day=2 and acadmicyear={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
            if (dd1 == "2")
            {
                DataTable d = operation.GetTable4Command(string.Format(@"select a.ID, a.batchcode, a.classname, a.division,upper(c.subject_name) as 'subject_name',upper(b.Teacher_Name) as 'Teacher_Name', CONVERT(VARCHAR(8), a.StartTime, 108) + ' ' + RIGHT(CONVERT(VARCHAR(30), a.StartTime, 9), 2) AS 'starttime', CONVERT(VARCHAR(8), a.EndTime, 108) + ' ' + RIGHT(CONVERT(VARCHAR(30), a.EndTime, 9), 2) as 'EndTime'
            from tbltimetabledetails a left join tblTeacherMaster b on a.Professor_Id = b.Teacher_Code left join tblsubjectmaster c on c.id = a.Subject_Code 
            where a.batchcode = '" + batch + "' and classname = '" + clas + "' and division = '" + division + "' and Day = 2 and acadmicyear={0};", Convert.ToInt32(HttpContext.Current.Session["Year"])));
                sb.Append("<tr><td align='center' rowspan='2'>Tuesday</td><td align='center'>Subject</td>");
                for (int i = 0; i < d.Rows.Count; i++)
                {
                    sb.Append("<td align='center' width='10%'>" + d.Rows[i]["subject_name"] + "</td>");
                }
                sb.Append("<table1>");
                sb.Append("<tr><td align='center'>Professor Name</td>");
                DataTable dy = operation.GetTable4Command(string.Format(@"select  b.Teacher_Name
            from tbltimetabledetails a left join tblTeacherMaster b on a.Professor_Id = b.Teacher_Code left join tblsubjectmaster c on c.id = a.Subject_Code 
            where a.batchcode = '" + batch + "' and classname = '" + clas + "' and division = '" + division + "' and Day = 2 and acadmicyear={0};", Convert.ToInt32(HttpContext.Current.Session["Year"])));
                for (int i = 0; i < dy.Rows.Count; i++)
                {
                    if (dy.Rows[i]["Teacher_Name"].ToString().ToLower() == professor.ToLower())
                    {
                        sb.Append("<td align='center' width='10%'>" + professor + "</td>");
                    }
                    else
                    {
                        if (dy.Rows[i]["Teacher_Name"].ToString() == "" || dy.Rows[i]["Teacher_Name"].ToString() == null)
                        {
                            sb.Append("<td align='center' width='10%'>Break </td>");
                        }
                        else
                        {
                            sb.Append("<td align='center' width='10%'></td>");

                        }
                    }
                }
                sb.Append("</tr>");
                sb.Append("</table1>");
                sb.Append("</tr>");
            }
            string dd2 = operation.ExecuteScalar4Command(string.Format("select distinct Day from tbltimetabledetails where Day=3 and acadmicyear={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
            if (dd2 == "3")
            {
                DataTable d = operation.GetTable4Command(string.Format(@"select a.ID, a.batchcode, a.classname, a.division, upper(c.subject_name) as 'subject_name',upper(b.Teacher_Name) as 'Teacher_Name', CONVERT(VARCHAR(8), a.StartTime, 108) + ' ' + RIGHT(CONVERT(VARCHAR(30), a.StartTime, 9), 2) AS 'starttime', CONVERT(VARCHAR(8), a.EndTime, 108) + ' ' + RIGHT(CONVERT(VARCHAR(30), a.EndTime, 9), 2) as 'EndTime'
            from tbltimetabledetails a left join tblTeacherMaster b on a.Professor_Id = b.Teacher_Code left join tblsubjectmaster c on c.id = a.Subject_Code 
            where a.batchcode = '" + batch + "' and classname = '" + clas + "' and division = '" + division + "' and Day = 3 and acadmicyear={0};", Convert.ToInt32(HttpContext.Current.Session["Year"])));
                sb.Append("<tr><td align='center' rowspan='2'>Wednesday</td><td align='center'>Subject</td>");
                for (int i = 0; i < d.Rows.Count; i++)
                {
                    sb.Append("<td align='center' width='10%'>" + d.Rows[i]["subject_name"] + "</td>");
                }
                sb.Append("<table1>");
                sb.Append("<tr><td align='center'>Professor Name</td>");
                DataTable dy = operation.GetTable4Command(string.Format(@"select  b.Teacher_Name
            from tbltimetabledetails a left join tblTeacherMaster b on a.Professor_Id = b.Teacher_Code left join tblsubjectmaster c on c.id = a.Subject_Code 
            where a.batchcode = '" + batch + "' and classname = '" + clas + "' and division = '" + division + "' and Day = 3 and acadmicyear={0};", Convert.ToInt32(HttpContext.Current.Session["Year"])));
                for (int i = 0; i < dy.Rows.Count; i++)
                {
                    if (dy.Rows[i]["Teacher_Name"].ToString().ToLower() == professor.ToLower())
                    {
                        sb.Append("<td align='center' width='10%'>" + professor + "</td>");
                    }
                    else
                    {
                        if (dy.Rows[i]["Teacher_Name"].ToString() == "" || dy.Rows[i]["Teacher_Name"].ToString() == null)
                        {
                            sb.Append("<td align='center' width='10%'>Break </td>");
                        }
                        else
                        {
                            sb.Append("<td align='center' width='10%'></td>");

                        }
                    }
                }
                sb.Append("</tr>");
                sb.Append("</table1>");
                sb.Append("</tr>");
            }
            string dd3 = operation.ExecuteScalar4Command(string.Format("select distinct Day from tbltimetabledetails where Day=4 and acadmicyear={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
            if (dd3 == "4")
            {
                DataTable d = operation.GetTable4Command(string.Format(@"select a.ID, a.batchcode, a.classname, a.division, upper(c.subject_name) as 'subject_name',upper(b.Teacher_Name) as 'Teacher_Name', CONVERT(VARCHAR(8), a.StartTime, 108) + ' ' + RIGHT(CONVERT(VARCHAR(30), a.StartTime, 9), 2) AS 'starttime', CONVERT(VARCHAR(8), a.EndTime, 108) + ' ' + RIGHT(CONVERT(VARCHAR(30), a.EndTime, 9), 2) as 'EndTime'
            from tbltimetabledetails a left join tblTeacherMaster b on a.Professor_Id = b.Teacher_Code left join tblsubjectmaster c on c.id = a.Subject_Code 
            where a.batchcode = '" + batch + "' and classname = '" + clas + "' and division = '" + division + "' and Day = 4 and acadmicyear={0};", Convert.ToInt32(HttpContext.Current.Session["Year"])));
                sb.Append("<tr><td align='center' rowspan='2'>Thursday</td><td align='center'>Subject</td>");
                for (int i = 0; i < d.Rows.Count; i++)
                {
                    sb.Append("<td align='center' width='10%'>" + d.Rows[i]["subject_name"] + "</td>");
                }
                sb.Append("<table1>");
                sb.Append("<tr><td align='center'>Professor Name</td>");
                DataTable dy = operation.GetTable4Command(string.Format(@"select  b.Teacher_Name
            from tbltimetabledetails a left join tblTeacherMaster b on a.Professor_Id = b.Teacher_Code left join tblsubjectmaster c on c.id = a.Subject_Code 
            where a.batchcode = '" + batch + "' and classname = '" + clas + "' and division = '" + division + "' and Day = 4 and acadmicyear={0};", Convert.ToInt32(HttpContext.Current.Session["Year"])));
                for (int i = 0; i < dy.Rows.Count; i++)
                {
                    if (dy.Rows[i]["Teacher_Name"].ToString().ToLower() == professor.ToLower())
                    {
                        sb.Append("<td align='center' width='10%'>" + professor + "</td>");
                    }
                    else
                    {
                        if (dy.Rows[i]["Teacher_Name"].ToString() == "" || dy.Rows[i]["Teacher_Name"].ToString() == null)
                        {
                            sb.Append("<td align='center' width='10%'>Break </td>");
                        }
                        else
                        {
                            sb.Append("<td align='center' width='10%'></td>");

                        }
                    }
                }
                sb.Append("</tr>");
                sb.Append("</table1>");
                sb.Append("</tr>");
            }
            string dd4 = operation.ExecuteScalar4Command(string.Format("select distinct Day from tbltimetabledetails where Day=5 and acadmicyear={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
            if (dd4 == "5")
            {
                DataTable d = operation.GetTable4Command(string.Format(@"select a.ID, a.batchcode, a.classname, a.division, upper(c.subject_name) as 'subject_name',upper(b.Teacher_Name) as 'Teacher_Name', CONVERT(VARCHAR(8), a.StartTime, 108) + ' ' + RIGHT(CONVERT(VARCHAR(30), a.StartTime, 9), 2) AS 'starttime', CONVERT(VARCHAR(8), a.EndTime, 108) + ' ' + RIGHT(CONVERT(VARCHAR(30), a.EndTime, 9), 2) as 'EndTime'
            from tbltimetabledetails a left join tblTeacherMaster b on a.Professor_Id = b.Teacher_Code left join tblsubjectmaster c on c.id = a.Subject_Code 
            where a.batchcode = '" + batch + "' and classname = '" + clas + "' and division = '" + division + "' and Day = 5 and acadmicyear={0};", Convert.ToInt32(HttpContext.Current.Session["Year"])));
                sb.Append("<tr><td align='center' rowspan='2'>Friday</td><td align='center'>Subject</td>");
                for (int i = 0; i < d.Rows.Count; i++)
                {
                    sb.Append("<td align='center' width='10%'>" + d.Rows[i]["subject_name"] + "</td>");
                }
                sb.Append("<table1>");
                sb.Append("<tr><td align='center'>Professor Name</td>");
                DataTable dy = operation.GetTable4Command(string.Format(@"select  b.Teacher_Name
            from tbltimetabledetails a left join tblTeacherMaster b on a.Professor_Id = b.Teacher_Code left join tblsubjectmaster c on c.id = a.Subject_Code 
            where a.batchcode = '" + batch + "' and classname = '" + clas + "' and division = '" + division + "' and Day = 5 and acadmicyear={0};", Convert.ToInt32(HttpContext.Current.Session["Year"])));
                for (int i = 0; i < dy.Rows.Count; i++)
                {
                    if (dy.Rows[i]["Teacher_Name"].ToString().ToLower() == professor.ToLower())
                    {
                        sb.Append("<td align='center' width='10%'>" + professor + "</td>");
                    }
                    else
                    {
                        if (dy.Rows[i]["Teacher_Name"].ToString() == "" || dy.Rows[i]["Teacher_Name"].ToString() == null)
                        {
                            sb.Append("<td align='center' width='10%'>Break </td>");
                        }
                        else
                        {
                            sb.Append("<td align='center' width='10%'></td>");

                        }
                    }
                }
                sb.Append("</tr>");
                sb.Append("</table1>");
                sb.Append("</tr>");
            }
            string dd5 = operation.ExecuteScalar4Command(string.Format("select distinct Day from tbltimetabledetails where Day=6 and acadmicyear={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
            if (dd5 == "6")
            {
                DataTable d = operation.GetTable4Command(string.Format(@"select a.ID, a.batchcode, a.classname, a.division, upper(c.subject_name) as 'subject_name',upper(b.Teacher_Name) as 'Teacher_Name', CONVERT(VARCHAR(8), a.StartTime, 108) + ' ' + RIGHT(CONVERT(VARCHAR(30), a.StartTime, 9), 2) AS 'starttime', CONVERT(VARCHAR(8), a.EndTime, 108) + ' ' + RIGHT(CONVERT(VARCHAR(30), a.EndTime, 9), 2) as 'EndTime'
            from tbltimetabledetails a left join tblTeacherMaster b on a.Professor_Id = b.Teacher_Code left join tblsubjectmaster c on c.id = a.Subject_Code 
            where a.batchcode = '" + batch + "' and classname = '" + clas + "' and division = '" + division + "' and Day = 6 and acadmicyear={0};", Convert.ToInt32(HttpContext.Current.Session["Year"])));
                sb.Append("<tr><td align='center' rowspan='2'>Saturday</td><td align='center'>Subject</td>");
                for (int i = 0; i < d.Rows.Count; i++)
                {
                    sb.Append("<td align='center' width='10%'>" + d.Rows[i]["subject_name"] + "</td>");
                }
                sb.Append("<table1>");
                sb.Append("<tr><td align='center'>Professor Name</td>");
                DataTable dy = operation.GetTable4Command(string.Format(@"select  b.Teacher_Name
            from tbltimetabledetails a left join tblTeacherMaster b on a.Professor_Id = b.Teacher_Code left join tblsubjectmaster c on c.id = a.Subject_Code 
            where a.batchcode = '" + batch + "' and classname = '" + clas + "' and division = '" + division + "' and Day = 6 and acadmicyear={0};", Convert.ToInt32(HttpContext.Current.Session["Year"])));
                for (int i = 0; i < dy.Rows.Count; i++)
                {
                    if (dy.Rows[i]["Teacher_Name"].ToString().ToLower() == professor.ToLower())
                    {
                        sb.Append("<td align='center' width='10%'>" + professor + "</td>");
                    }
                    else
                    {
                        if (dy.Rows[i]["Teacher_Name"].ToString() == "" || dy.Rows[i]["Teacher_Name"].ToString() == null)
                        {
                            sb.Append("<td align='center' width='10%'>Break </td>");
                        }
                        else
                        {
                            sb.Append("<td align='center' width='10%'></td>");

                        }
                    }
                }
                sb.Append("</tr>");
                sb.Append("</table1>");
                sb.Append("</tr>");
            }
            sb.Append("</tbody>");
            sb.Append("</table>");
            sb.Append("</body>");
            sb.Append("</html>");
            if (!Directory.Exists(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"])))
                Directory.CreateDirectory(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]));
            FileInfo ff = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]) + "/" + "Timetable.html");
            FileInfo ff1 = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/") + "Timetable.html");
            if (ff.Exists)
                ff.Delete();
            if (ff1.Exists)
                ff1.Delete();
            StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + "Timetable.html", false);
            StreamWriter sw1 = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]) + "/" + "Timetable.html", false);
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

