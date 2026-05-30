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

public partial class Master_CyclicTestMaster : System.Web.UI.Page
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
    public static List<BusinessEntities> GetBatchcodemaster()
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();
        try
        {
            //  string sql = string.Format("select distinct batchcode from tblbatchcodemaster where acadmic_year={0} order by batchcode asc", Convert.ToInt32(HttpContext.Current.Session["Year"]));

            string sql = string.Format("select distinct batchcode,BatchId from tblbatchcodemaster where acadmic_year={0} order by BatchId asc", Convert.ToInt32(HttpContext.Current.Session["Year"]));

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
            string sql = string.Format("select Batch_for from tblBatchmaster where upper(BatchCode) = '{0}' and acadmic_year={1}", BatchCode.Trim().ToUpper(), Convert.ToInt32(HttpContext.Current.Session["Year"]));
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

    [WebMethod]
    public static List<BusinessEntities> GetSubject(string batchcode, string classname)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        string selectstatment = "";
        try
        {
            if (batchcode.ToString().ToUpper() == "PRIMARY")
            {
                selectstatment = string.Format(@" select distinct title,subjectcode from tblcoursemaster
                                                  where batchcode='{0}' and Class_Name='{1}' and acadmic_year=7 order by subjectcode", 
                batchcode, classname, Convert.ToInt32(HttpContext.Current.Session["Year"]));
            }
            else if (batchcode.ToString().ToUpper() == "JR.COLLEGE")
            {
                selectstatment = string.Format(@" select distinct title,subjectcode from tblJRcoursemaster
                                                  where section='{0}' and batchcode='{1}' and acadmic_year=7 order by subjectcode", 
                  batchcode, classname, Convert.ToInt32(HttpContext.Current.Session["Year"]));
            }
            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                {
                    BusinessEntities business = new BusinessEntities();
                    business.Subject = Convert.ToString(rows["title"]).ToUpper();
                    business.Name = Convert.ToString(rows["subjectcode"]).ToUpper();
                    ilist.Add(business);
                }
            }
        }
        catch (Exception)
        {
        }
        return ilist;
    }

    //[WebMethod]
    //public static List<BusinessEntities> Getduration(string starttime, string endtime)
    //{
    //    List<BusinessEntities> ilist = new List<BusinessEntities>();
    //    OperationClass opration = new OperationClass();
    //    string selectstatment = "";
    //    try
    //    {
    //        string tspan = "";
    //        TimeSpan ts1 = TimeSpan.Parse(starttime);
    //        TimeSpan ts2 = TimeSpan.Parse(endtime);

    //        tspan = (ts2 - ts1).ToString();


    //        if (tspan.ToString()!="")
    //        {
    //                 BusinessEntities business = new BusinessEntities();
    //                business.Title = Convert.ToString(tspan);
    //              ilist.Add(business);
               
    //        }
    //    }
    //    catch (Exception)
    //    {
    //    }
    //    return ilist;
    //}


    [WebMethod]
    public static string Getduration(string starttime, string endtime, string startformat, string endformat)
    {
        string strResult = "";
        OperationClass operation = new OperationClass();


        string tspan = "";
        TimeSpan ts1 = TimeSpan.Parse(starttime);
        TimeSpan ts2 = TimeSpan.Parse(endtime);

        if (startformat.ToString().ToUpper() == "AM" && endformat.ToString().ToUpper() == "PM")
        {
         // ts2=TimeSpan.FromHours(12) ;

          TimeSpan addnewtime = TimeSpan.Parse("12:00");
          ts2 = ts2 + addnewtime;
         
        }
  

        tspan = (ts2 - ts1).ToString();

        
        strResult = tspan;

        return strResult;
    }


    [WebMethod]
    public static string InsertUpdateChapterDetails(List<string> ilist)
    {
         OperationClass operationclass = new OperationClass();
         string insertstatement = "", strResult = "";
         DateTime examdate = DateTime.Now;
         examdate = DateTime.ParseExact(ilist[3], "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);


         string examdatenew = examdate.ToString("MM/dd/yyyy");

        try
        {
            insertstatement = string.Format(@" insert into tblCyclicTestmaster(BatchCode,class_name,Division,starttime,startformat,endtime,endformat,Duration,subject_code,
                                               subject_name,ExamType,MinMarks,MaxMarks,CHAPTER_NAME,acadmic_year,created_on,created_by,modified_by,modified_on,examdate)
                                               values('{0}','{1}','{2}','{3}','{4}','{5}','{6}','{7}','{8}','{9}','{10}','{11}','{12}','{13}','{14}',getdate(),'{15}',null,null,'{16}')

 select 100 ", ilist[0], ilist[1], ilist[2], ilist[4], ilist[5], ilist[6], ilist[7], ilist[8], ilist[14], ilist[10], ilist[9], ilist[12], ilist[11], ilist[15],
             Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(HttpContext.Current.Session["UserID"]), examdatenew);

            strResult = operationclass.ExecuteScalar4Command(insertstatement);
         
                    
                   
        }
        catch (Exception)
        {
            return null;
        }
        return strResult;
    }
   




}