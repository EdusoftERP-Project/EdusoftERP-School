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
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;
using System.Web.Services;
using System.IO;
using System.Text;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.Data.SqlClient;
using System.Globalization;
public partial class Master_TeacherTimetable : System.Web.UI.Page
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
    public static List<string> getemployeename(string name)
   {   OperationClass op = new OperationClass();
        List<string> ilist = new List<string>();
        DataTable dt = new DataTable();
        string sql = "";
        try
        {
            sql = string.Format(@"select Teacher_Code,Teacher_Name from tblTeacherMaster", Convert.ToInt32(HttpContext.Current.Session["Year"]));
            dt = op.GetTable4Command(sql);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    ilist.Add(Convert.ToInt32(dr["Teacher_Code"]) + "|" + Convert.ToString(dr["Teacher_Name"]).ToUpper());
                }
            }
        }
        catch (Exception ex)
        {
            return null;
        }


        return ilist;
    }

    [WebMethod]
    public static List<BusinessEntities> getdetails(string name, string id)
    {
        
        OperationClass op = new OperationClass();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        DataTable dt = new DataTable();
        string str = "";
        string condition = "";
        if (name.ToUpper() != "" && name != "YYY" && name != "yyy")
        {
            condition += "and rtrim(ltrim(a.Name)) like '%" + name + "%'";
        }
        if (id != "" && id !="YYY" && id!="yyy")
        {
            condition += "and a.Id=" + id + "";
        }
        try
        {
            str = string.Format(@"

select distinct a.Teacher_Code,a.Teacher_Name ,d.batchcode,day,
case when c.day=1 then 'Monday' when c.day=2 then 'Tuesday' 
when c.day=3 then 'Wednesday' when c.day=4 then 'Thursday'when c.day=5 then 'Friday' when c.day=6 
then 'Saturday' end day,
b.BatchCode,b.acadamic_year,b.SubjectCode,b.Class_Name,b.Division,
convert(varchar,StartTime,108) StartTime, convert(varchar,EndTime,108) EndTime
from tblTeacherMaster a ,tblteachersubjectentry b, tbltimetabledetails c,tblbatchmaster d
where TeacherCode={1}
and a.Acadamic_Year=b.Acadamic_Year and a.Acadamic_Year=c.Acadmic_Year and a.Acadamic_Year=d.Acadmic_Year
and b.BatchCode=c.batchcode and c.batchcode=d.BatchCode
and c.batchcode=b.BatchCode
and b.Class_Name=c.classname and a.teacher_code=c.professor_id
and b.Division=c.division and  Teacher_Name='{0}'
and a.Teacher_Code=b.Teacherid
order by StartTime", name,id);
  
            dt = op.GetTable4Command(str);
           
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    BusinessEntities business = new BusinessEntities();
                    business.ID = Convert.ToInt32(dr["Teacher_Code"]);
                    business.Name = Convert.ToString(dr["Teacher_Name"]).ToUpper();
                    business.BatchCode = Convert.ToString(dr["batchcode"]).ToUpper();
                    business.ClassFor = Convert.ToString(dr["Class_Name"]).ToUpper();
                      business.Division = Convert.ToString(dr["Division"]).ToUpper();
                      business.DayStatus = Convert.ToString(dr["day1"]).ToUpper();


                   // business.Month = Convert.ToInt32(dr["Day"] == "NULL" ? "" : Convert.ToInt32(dr["Day"]) == "" ? "0" : Convert.ToInt32(dr["Day"]));

                    business.StartTime = Convert.ToString(dr["StartTime"]);
                    business.EndTime = Convert.ToString(dr["EndTime"]);
                    //business.Semester = Convert.ToString(dr["semester"]);

                    ilist.Add(business);
                }
            }

        }
        catch (Exception ex)
        {
            return null;
        }
        return ilist;
    }

}