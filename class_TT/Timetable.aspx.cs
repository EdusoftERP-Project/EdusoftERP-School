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

public partial class Master_Timetable : System.Web.UI.Page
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
        //if (Session["Sname"] == null)
        //{
        //    Response.Redirect("~/Master/OrganisationMaster.aspx", false);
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

        if (Request.QueryString["Aru"] != null)
        {
            //string data = Convert.ToString(Session["Reload"]);
            string data = Convert.ToString(Request.QueryString["Aru"]).Trim();
            Session["Reload"] = "NOReload";
            jaanu_my.Value = "NOReload";
            Page.ClientScript.RegisterStartupScript(this.GetType(), "myScript", "AnotherFunction('" + data.Trim() + "');", true);
        }
        else
        {
            if (jaanu_my.Value == "" || jaanu_my.Value == null || jaanu_my.Value == Convert.ToString(Session["Reload"]))
            {
                Session["Reload"] = "Hold";
                jaanu_my.Value = "Hold";
            }
            else
            {
                try
                {
                    if (jaanu_my.Value != "Hold")
                    {
                        string data = Convert.ToString(Session["Reload"]);
                        Session["Reload"] = "NOReload";
                        jaanu_my.Value = "NOReload";
                        Page.ClientScript.RegisterStartupScript(this.GetType(), "myScript", "AnotherFunction('" + data + "');", true);
                    }
                }
                catch (Exception ex)
                { }
            }
        }
    }

    [WebMethod]
    public static string fngetBatchDetails(string batchid, string division, string classid)
    {
        string strResult = "";
        OperationClass opration = new OperationClass();
        string insertstatement;
        try
        {
//            insertstatement = String.Format(@"select distinct class_name,division from tblbatchmaster a,tblclassmaster b
//            where a.batchcode='{0}' and division='{1}' and class_name='{3}' and a.acadmic_year={2} and a.acadmic_year=b.acadmic_year",
//                                          batchid, division, Convert.ToInt32(HttpContext.Current.Session["year"]), classid);

            insertstatement = String.Format(@"select distinct class_name,division from tblbatchmaster a,tblclassmaster b
            where division='{1}' and class_name='{3}' and a.acadmic_year={2} and a.acadmic_year=b.acadmic_year",
                              batchid, division, Convert.ToInt32(HttpContext.Current.Session["year"]), classid);

            strResult = opration.ExecuteScalar4Command(insertstatement);
        }
        catch (Exception ex)
        { }
        return strResult;
    }

    [WebMethod]
    public static List<BusinessEntities> GetExistingTimeTableDetails(string batchid, string ClassID, string Division)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            string sql;
            //if (semester.Trim() == "")
            //{
            sql = string.Format(@"select ID,Subject_Title,Professor_Id,isnull(Professor_Name,' ')as Professor_Name,
StartTime,EndTime,Day from tbltimetabledetails  a,tblclassmaster b
where classname=class_name and a.acadmic_year=b.acadmic_year and a.division=b.division and 
a.acadmic_year={0} and classname='{1}' and a.division='{2}' order by StartTime,Day", Convert.ToInt32(HttpContext.Current.Session["year"]), ClassID, Division, batchid);
            //            }
            //            else
            //                sql = string.Format(@"select ID,Subject_Title,Professor_Id,isnull(Professor_Name,' ')as Professor_Name,StartTime,EndTime,Day 
            //from tbltimetabledetails  a,tblclassmaster b
            //where classname=class_name and a.acadmic_year=b.acadmic_year and a.division=b.division and 
            //a.acadmic_year={0} and classname='{1}' and a.division='{2}' order by StartTime,Day", Convert.ToInt32(HttpContext.Current.Session["year"]), ClassID, Division);

            DataTable dt = opration.GetTable4Command(sql);

            DataView view = new DataView();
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
                        row1["Monday"] = Convert.ToString(row["Subject_Title"]) + "|" + Convert.ToInt32(row["ID"]) + "|" + Convert.ToString(row["Professor_Name"]);

                        DateTime time = DateTime.Parse(Convert.ToString(row["StartTime"]));
                        DateTime time1 = DateTime.Parse(Convert.ToString(row["EndTime"]));
                        row1["StartTime"] = Convert.ToString(time.ToString("hh:mm:ss tt")).ToUpper();
                        row1["EndTime"] = Convert.ToString(time1.ToString("hh:mm:ss tt")).ToUpper();
                        len1++;
                        len--;
                    }
                    else if (len == 5)
                    {
                        row1["Tuesday"] = Convert.ToString(row["Subject_Title"]) + "|" + Convert.ToInt32(row["ID"]) + "|" + Convert.ToString(row["Professor_Name"]);
                        len--;
                        len1++;
                    }
                    else if (len == 4)
                    {
                        row1["Wednesday"] = Convert.ToString(row["Subject_Title"]) + "|" + Convert.ToInt32(row["ID"]) + "|" + Convert.ToString(row["Professor_Name"]);
                        len--;
                        len1++;
                    }
                    else if (len == 3)
                    {
                        row1["Thursday"] = Convert.ToString(row["Subject_Title"]) + "|" + Convert.ToInt32(row["ID"]) + "|" + Convert.ToString(row["Professor_Name"]);
                        len--;
                        len1++;
                    }
                    else if (len == 2)
                    {
                        row1["Friday"] = Convert.ToString(row["Subject_Title"]) + "|" + Convert.ToInt32(row["ID"]) + "|" + Convert.ToString(row["Professor_Name"]);
                        len--;
                        len1++;
                    }
                    else if (len == 1)
                    {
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

                    ilist.Add(bussiness);
                }
            }

        }
        catch (Exception ex)
        {

        }
        return ilist;
    }

    [WebMethod]
    public static string addNewBlankRows(string batchid, string ClassID, string Division)
    {
        String insertstatement = "";
        OperationClass opration = new OperationClass();
        TimeSpan srttime1, newendtime;
        string strResult = "a";
        try
        {
            string sql;

            sql = string.Format(@"select distinct StartTime,EndTime from tbltimetabledetails where classname='{0}' and division='{1}'  and acadmic_year={2} and batchcode='{3}'", ClassID, Division, Convert.ToInt32(HttpContext.Current.Session["year"]), batchid);

            DataTable dt = opration.GetTable4Command(sql);
            if (dt.Rows.Count > 0)
            {
                int cnt = dt.Rows.Count - 1;
                DateTime time = DateTime.Parse(Convert.ToString(dt.Rows[cnt]["EndTime"]));
                srttime1 = System.TimeSpan.Parse("" + time.ToString("H:mm:ss"));
                newendtime = srttime1 + TimeSpan.Parse("00:30:00");

            }
            else
            {
                srttime1 = TimeSpan.Parse("07:00:00");
                newendtime = TimeSpan.Parse("07:30:00");
            }

            for (int i = 1; i < 7; i++)
            {
                insertstatement = String.Format(@"begin insert into tbltimetabledetails(Batchcode,classname,division,Day,StartTime,EndTime,
Acadmic_Year,Created_on,Created_by) values('{0}','{1}','{2}',{3},'{4}','{5}',{6},getdate(),{7}) end  select 100",
                batchid, ClassID, Division, i, srttime1, newendtime, Convert.ToInt32(HttpContext.Current.Session["Year"]),
                 Convert.ToInt32(HttpContext.Current.Session["UserID"]));

                strResult = opration.ExecuteScalar4Command(insertstatement);
            }
        }
        catch (Exception ex)
        {
        }
        return strResult;
    }

    [WebMethod]
    public static string deleteRows(List<string> ilist)
    {

        OperationClass opration = new OperationClass();
        string strResult = "";

        DateTime time3 = DateTime.Parse(ilist[1]);
        DateTime time4 = DateTime.Parse(ilist[2]);


        ilist[1] = time3.ToString("HH:mm:ss");
        ilist[2] = time4.ToString("HH:mm:ss");

        try
        {
            if (ilist[3] == "")
            {
                string sql2 = string.Format(@"select id from tbltimetabledetails where classname='{0}' and StartTime='{1}' and EndTime='{2}' and Acadmic_Year={3} and division='{4}'", Convert.ToString(ilist[4]), System.TimeSpan.Parse(ilist[1]), System.TimeSpan.Parse(ilist[2]), Convert.ToInt32(HttpContext.Current.Session["Year"]), ilist[5]);
                DataTable dt = opration.GetTable4Command(sql2);
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    string sql3 = string.Format(@"delete from tbltimetable_Replacement where entryid={0}", Convert.ToInt32(dt.Rows[i]["id"]));
                    strResult = Convert.ToString(opration.Insert4Command(sql3));
                }


                string sql = string.Format(@"delete from tbltimetabledetails where classname='{0}' and StartTime='{1}' and EndTime='{2}' and Acadmic_Year={3} and division='{4}'", Convert.ToString(ilist[4]), System.TimeSpan.Parse(ilist[1]), System.TimeSpan.Parse(ilist[2]), Convert.ToInt32(HttpContext.Current.Session["Year"]), ilist[5]);
                strResult = Convert.ToString(opration.Insert4Command(sql));


                string sql1 = string.Format(@"select count(*) from tbltimetabledetails where classname='{0}'  and Acadmic_Year={3} and division='{4}'", Convert.ToString(ilist[4]), System.TimeSpan.Parse(ilist[1]), System.TimeSpan.Parse(ilist[2]), Convert.ToInt32(HttpContext.Current.Session["Year"]), ilist[3], ilist[5]);
                strResult = opration.ExecuteScalar4Command(sql1);
            }
            else
            {
                string sql2 = string.Format(@"select id from tbltimetabledetails where classname='{0}' and semister={4} and StartTime='{1}' and EndTime='{2}' and Acadmic_Year={3} and division='{5}'", Convert.ToString(ilist[4]), System.TimeSpan.Parse(ilist[1]), System.TimeSpan.Parse(ilist[2]), Convert.ToInt32(HttpContext.Current.Session["Year"]), ilist[3], ilist[5]);
                DataTable dt = opration.GetTable4Command(sql2);
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    string sql3 = string.Format(@"delete from tbltimetable_Replacement where entryid={0}", Convert.ToInt32(dt.Rows[i]["id"]));
                    strResult = Convert.ToString(opration.Insert4Command(sql3));
                }


                string sql = string.Format(@"delete from tbltimetabledetails where classname='{0}' and semister={4} and StartTime='{1}' and EndTime='{2}' and Acadmic_Year={3} and division='{5}'", Convert.ToString(ilist[4]), System.TimeSpan.Parse(ilist[1]), System.TimeSpan.Parse(ilist[2]), Convert.ToInt32(HttpContext.Current.Session["Year"]), ilist[3], ilist[5]);
                strResult = Convert.ToString(opration.Insert4Command(sql));


                string sql1 = string.Format(@"select count(*) from tbltimetabledetails where classname='{0}' and semister={4} and Acadmic_Year={3} and division='{5}'", Convert.ToString(ilist[4]), System.TimeSpan.Parse(ilist[1]), System.TimeSpan.Parse(ilist[2]), Convert.ToInt32(HttpContext.Current.Session["Year"]), ilist[3], ilist[5]);
                strResult = opration.ExecuteScalar4Command(sql1);
            }
        }
        catch (Exception ex)
        {
            return null;
        }
        return strResult;
    }
}
