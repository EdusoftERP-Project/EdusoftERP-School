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
using System.Text;
using System.IO;

public partial class Home_Principa_Approval : System.Web.UI.Page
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
    public static List<BusinessEntities> DisplayData1(string radio)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();
        try
        {
            string sql = "";
            if (radio == "1")
            {
                sql = string.Format(@"select ID, CONVERT(varchar,Date, 103) Date,class_id,division,teachar_name, Subject, topic,Chapter_Name,CONVERT(varchar,SUBMISSION_DATE, 103) SUBMISSION_DATE,Link,FileName,approval from tblhomeworkentry where Acadmic_Year={0} and   Approval is null or  Approval=0  ", Convert.ToInt32(HttpContext.Current.Session["Year"]));
            }
            else
            {
                sql = string.Format(@"select ID, CONVERT(varchar,Date, 103) Date,class_id,division,teachar_name, Subject, topic,Chapter_Name,
CONVERT(varchar,SUBMISSION_DATE, 103) SUBMISSION_DATE,Link,FileName,approval from tblhomeworkentry where Acadmic_Year={0} and  Approval IN (1,2)", Convert.ToInt32(HttpContext.Current.Session["Year"]));
            }
            DataTable dt = operation.GetTable4Command(sql);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();
                    bussiness.Class = Convert.ToInt32(row["ID"]);
                    bussiness.BatchFor = Convert.ToString(row["Date"]);
                    // bussiness.Access = Convert.ToString(row["Day"]);
                    bussiness.Access = Convert.ToString(row["class_id"]);
                    bussiness.ClassGroup = Convert.ToString(row["division"]);
                    bussiness.Name = Convert.ToString(row["teachar_name"]);
                    bussiness.FatherMail = Convert.ToString(row["subject"]);
                    bussiness.SelfMail = Convert.ToString(row["topic"]);
                    bussiness.admissionstd = Convert.ToString(row["Chapter_Name"]);
                    bussiness.Subject = Convert.ToString(row["SUBMISSION_DATE"]);
                   // bussiness.Level = Convert.ToString(row["Link"]);
                    //bussiness.FilledDate = Convert.ToString(row["FileName"]);
                   // bussiness.UID = Convert.ToInt16(row["approval"]) == null ? "" : Convert.ToString(row["Divison"]).ToUpper();
                    bussiness.Division = Convert.ToString(row["approval"]).ToUpper() == "NULL" ? "" : Convert.ToString(row["approval"]).ToUpper();
                    ilist.Add(bussiness);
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
    public static List<BusinessEntities> existholydetail1(string ID)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();
        try
        {
            string sql = "";


            sql = string.Format(@"select ID, CONVERT(varchar,Date, 103) Date ,day,batch_code,class_id,division,teachar_name, Subject, topic,Chapter_Name,homeworkdesciption,CONVERT(varchar,SUBMISSION_DATE, 103) SUBMISSION_DATE,Link,FileName  from tblhomeworkentry where  ID='{0}'", ID);

            DataTable dt = operation.GetTable4Command(sql);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();
                    bussiness.Class = Convert.ToInt32(row["ID"]);
                    bussiness.Division = Convert.ToString(row["day"]);
                    bussiness.DriverName = Convert.ToString(row["batch_code"]);
                    bussiness.BatchFor = Convert.ToString(row["Date"]);
                    bussiness.Access = Convert.ToString(row["class_id"]);
                    bussiness.ClassGroup = Convert.ToString(row["division"]);
                    bussiness.Name = Convert.ToString(row["homeworkdesciption"]);
                    bussiness.MotherMail = Convert.ToString(row["teachar_name"]);
                    bussiness.FatherMail = Convert.ToString(row["Subject"]);
                    bussiness.SelfMail = Convert.ToString(row["topic"]);
                    bussiness.Caste = Convert.ToString(row["Chapter_Name"]);
                    bussiness.Subject = Convert.ToString(row["SUBMISSION_DATE"]);
                   // bussiness.Level = Convert.ToString(row["Link"]);
                    bussiness.FilledDate = Convert.ToString(row["FileName"]);
                    ilist.Add(bussiness);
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
    public static string InsertNotes(string batch)
    {
        string strResult = "", insertStatement = "";
        OperationClass operation = new OperationClass();
        try
        {


            insertStatement = string.Format(@"if exists(select * from tblhomeworkentry where ID={0}) begin update tblhomeworkentry  
                                             set Approval=1 where ID={0} select 50 end else begin select -100 end ", batch);



            strResult = operation.ExecuteScalar4Command(insertStatement);
            if (strResult == null)
            {
                strResult = "-100";
            }

            return strResult;
        }

        catch (Exception)
        {
        }
        return strResult;
    }

    [WebMethod]
    public static string InsertNotes1(string batch)
    {
        string strResult = "", insertStatement = "";
        OperationClass operation = new OperationClass();
        try
        {


            insertStatement = string.Format(@"if exists(select * from tblhomeworkentry where ID={0}) begin update tblhomeworkentry  
                                             set Approval=2 where ID={0} select 50 end else begin select -100 end ", batch);



            strResult = operation.ExecuteScalar4Command(insertStatement);
            if (strResult == null)
            {
                strResult = "-100";
            }

            return strResult;
        }

        catch (Exception)
        {
        }
        return strResult;
    }

    [WebMethod]
    public static string DeleteMssg(string ID)
    {
        OperationClass operation = new OperationClass();
        string strResult = "";
        string query = string.Format(@"if exists(Select * from tbl_TeacherAssigment where Id='{0}')
begin delete from tbl_TeacherAssigment where Id='{0}'
 Select 100
end else begin select -100 end
 ", ID);
        strResult = operation.ExecuteScalar4Command(query);
        return strResult;
    }

}