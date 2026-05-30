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

public partial class Library_DepartmentMaster : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        //if (Session["UserName"] == null)
        //{
        //    Response.Redirect("~/frmlogin.aspx", false);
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
    }

    //Autotable RAckk Updation
    [WebMethod]
    public static string DisplayDepartmentInformation()
    {
        string strResult = string.Empty;
        DataTable dt = new DataTable();
        string qry = string.Empty;
        OperationClass operation = new OperationClass();

        qry = string.Format(@"select Department_Name,Description  from tbldepartmentmaster");
        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);
        return strResult;
    }

    [WebMethod]
    public static string EditDepartment(string DepartmentName)
    {
        string strResult = string.Empty;
        DataTable dt = new DataTable();
        string qry = string.Empty;
        OperationClass operation = new OperationClass();

        qry = string.Format(@"select BookDepartmentID,Department_Name,Description from tbldepartmentmaster where Department_Name='{0}'", DepartmentName);
        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);

        return strResult;
    }

    [WebMethod]
    public static List<string> GetDepartment(string Department)
    {
        List<string> ilist = new List<string>();
        OperationClass opration = new OperationClass();
        try
        {
            string selectstatment = string.Format(@"select Department_Name,Description,BookDepartmentID from tbldepartmentmaster where ltrim(lower(Department_Name)) like '{0}%' order by Department_Name", Department);

            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                {
                    ilist.Add(Convert.ToString(rows["Department_Name"]) + "  |  " +
                        Convert.ToString(rows["Description"]).ToUpper() + "  |  " +
                        Convert.ToString(rows["BookDepartmentID"]).ToUpper());
                }
            }
        }
        catch (Exception ex)
        {
        }
        return ilist;
    }

    [WebMethod]
    public static string InsertupdateDepartmentDetails(List<string> ilist)
    {
        string strResult = "";
        OperationClass operationclass = new OperationClass();

        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            operationclass.AcadmicYear();
        try
        {
            string insertstatement = "";
            if (ilist[3] == "1")
            {
                insertstatement = string.Format(@"if not exists(select * from tbldepartmentmaster where lower(rtrim(ltrim(Department_Name)))=lower(rtrim(ltrim('{0}')))) begin insert into tbldepartmentmaster
                (Department_Name,Description,Created_On,
                Created_By )
                values(
                '{0}','{1}',GETDATE(),
                '{2}'
                ) select 100 end else begin select 150 end ", ilist[0].ToUpper(), ilist[1].ToUpper(),
                       HttpContext.Current.Session["UserID"]);
            }
            else
            {
                insertstatement = string.Format(@"if not exists(select * from tbldepartmentmaster where Department_Name=('{0}') and 
BookDepartmentID!='{3}') begin update tbldepartmentmaster 
                set Department_Name=upper('{0}'),Description='{1}',Modified_on=getdate(),Modified_By={2}
                where BookDepartmentID='{3}' select 50 end", ilist[0], ilist[1], HttpContext.Current.Session["UserID"], ilist[2]);

            }

            strResult = operationclass.ExecuteScalar4Command(insertstatement);

        }
        catch (Exception ex)
        {
            return null;
        }
        return strResult;
    }

    [WebMethod]
    public static List<BusinessEntities> GetExistingDepartmentDetails(string DepartmentName)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            string sql = string.Format("select * from tbldepartmentmaster where lower(ltrim(rtrim(Department_Name)))=lower(ltrim(rtrim('{0}')))", DepartmentName);
            DataTable dt = opration.GetTable4Command(sql);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();

                    bussiness.ID = Convert.ToInt32(row["BookDepartmentID"]);
                    bussiness.BatchCode = Convert.ToString(row["Department_Name"]).ToUpper();
                    bussiness.BatchFor = Convert.ToString(row["Description"]).ToUpper();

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
    public static List<BusinessEntities> GetExistingDepartmentOnEnter(string DepartmentName)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            string sql = string.Format("select * from tbldepartmentmaster where lower(ltrim(rtrim(Department_Name))) like lower(ltrim(rtrim('{0}%')))", DepartmentName);
            DataTable dt = opration.GetTable4Command(sql);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();

                    bussiness.ID = Convert.ToInt32(row["BookDepartmentID"]);
                    bussiness.BatchCode = Convert.ToString(row["Department_Name"]).ToUpper();
                    bussiness.BatchFor = Convert.ToString(row["Description"]).ToUpper();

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
    public static string DeleteDepartment(string DepartmentID)
    {
        string strresult = "0";
        try
        {
            OperationClass opration = new OperationClass();
            strresult = opration.ExecuteScalar4Command(
            string.Format(@"if exists(select * from tbldepartmentmaster where Department_Name='{0}') 
                            begin 
                                delete from tbldepartmentmaster where Department_Name='{0}' 
                                select 100 
                            end 
                            else 
                            begin 
                                select 50 
                            end ", DepartmentID));
        }
        catch (Exception ex)
        {
            return "-1";
        }
        return strresult;
    }

}