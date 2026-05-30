using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;
using System.Globalization;
using System.Text;
using System.IO;

public partial class Entry_ShowResult : System.Web.UI.Page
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
    public static List<BusinessEntities> fetchdetails(int Id)
    {
        string details = "", result = "";
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();
        HttpContext.Current.Session["ID"] = Id;
        try
        {
            details = string.Format(@"select  Id,Section,Standard,Division,SubjectName from tbl_TeacherAssigment where Id={0}", Id);
            DataTable dt = operation.GetTable4Command(details);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                {
                    BusinessEntities buss = new BusinessEntities();
                    buss.ID = Convert.ToInt32(rows["Id"]);
                    buss.Time = Convert.ToString(rows["Section"]);
                    buss.Subject = Convert.ToString(rows["Standard"]);
                    buss.School = Convert.ToString(rows["Division"]);
                    buss.GRNumber = Convert.ToString(rows["SubjectName"]);


                    ilist.Add(buss);
                }
            }
        }
        catch (Exception ex)
        {
        }
        return ilist;
    }


    [WebMethod]
    public static List<BusinessEntities> getexistin()
    {
        string details = "";
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();
        try
        {
            if (Convert.ToString(HttpContext.Current.Session["UserID"]) == "1")
            {
                details = string.Format(@"select distinct batchcode,convert(varchar,isshowdate,101)isshowdate,class_name,case when semester=1 then 'SEMESTER-I' when semester=2 then 'SEMESTER-II' when  semester=3 then 'UNIT-TEST-I'
 when semester=4 then 'UNIT-TEST-II' end semester,case when isshow=1 then 'SHOW' when isshow=0 then 'HIDE'  when isshow is null then 'HIDE' end 'isshow'  from tblcoursemaster
where   acadmic_year='{0}'", HttpContext.Current.Session["Year"]);
                DataTable dt = operation.GetTable4Command(details);
                if (dt.Rows.Count > 0)
                {
                    foreach (DataRow rows in dt.Rows)
                    {
                        BusinessEntities buss = new BusinessEntities();
                       // buss.ID = Convert.ToInt32(rows["id"]);
                        buss.Date = Convert.ToString(rows["isshowdate"]);
                        buss.Time = Convert.ToString(rows["batchcode"]);
                        buss.Subject = Convert.ToString(rows["class_name"]);
                        buss.GRNumber = Convert.ToString(rows["semester"]);
                        buss.Name1 = Convert.ToString(rows["isshow"]);
                       
                        ilist.Add(buss);
                    }
                }
            }
        }
        catch (Exception ex)
        {
        }
        return ilist;
    }


    [WebMethod]
    public static List<BusinessEntities> InsertUpdate(string Section, string Standard, string Semester, string SHOW,string date)
    {
        string insert = "";
        
        OperationClass operation = new OperationClass();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        DataTable dt = new DataTable();
        DataTable dtadmission = new DataTable();
        OperationClass op = new OperationClass();
        
        
        try
        {
            string conn11 = "";
            DateTime date1 = new DateTime();
            date1 = DateTime.ParseExact(date, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
            conn11 = date1.ToString("MM/dd/yyyy");


            if (SHOW == "1")
            {
                dtadmission = operation.GetTable4Command(insert = string.Format(@"update tblcoursemaster set isshow='1',isshowdate='{4}' where BatchCode='{0}'
and class_name='{1}' and semester='{2}' and acadmic_year='{3}' ", Section, Standard, Semester, HttpContext.Current.Session["Year"], conn11));


            }
            else
            {

                dtadmission = operation.GetTable4Command(insert = string.Format(@"update tblcoursemaster set isshow='0',isshowdate='{4}' where BatchCode='{0}'
             and class_name='{1}' and semester='{2}' and acadmic_year='{3}' ", Section, Standard, Semester, HttpContext.Current.Session["Year"], conn11));
            }

            //if (dtadmission.Rows.Count > 0)
            //{
            //    HttpContext.Current.Session["dt"] = dtadmission;
               
            //}
        }
        catch (Exception ex)
        {
            return null;
        }
        return ilist;
    }
}