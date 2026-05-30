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

public partial class Library_BookCategoryMaster : System.Web.UI.Page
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

    [WebMethod]
    public static string DisplayCategoryInformation()
    {
        string strResult = string.Empty;
        DataTable dt = new DataTable();
        string qry = string.Empty;
        OperationClass operation = new OperationClass();

        qry = string.Format(@"select BookCategoryID,Category_Name,Description  from tblbookcategorymaster");
        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);
        return strResult;
    }



    [WebMethod]
    public static string EditCategory(string BookCategoryID)
    {
        string strResult = string.Empty;
        DataTable dt = new DataTable();
        string qry = string.Empty;
        OperationClass operation = new OperationClass();

        qry = string.Format(@"select BookCategoryID,Category_Name,Description from tblbookcategorymaster where BookCategoryID='{0}';", BookCategoryID);
        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);

        return strResult;
    }

    [WebMethod]
    public static string InsertupdateCategoryDetails(List<string> ilist)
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
                insertstatement = string.Format(@"if not exists(select * from tblbookcategorymaster where lower(rtrim(ltrim(Category_Name)))=lower(rtrim(ltrim('{0}')))) begin insert into tblbookcategorymaster
                (Category_Name,Description,Created_On,
                Created_By )
                values(
                '{0}','{1}',GETDATE(),
                '{2}'
                ) select 100 end else begin select 150 end ", ilist[0].ToUpper(), ilist[1].ToUpper(),
                       HttpContext.Current.Session["UserID"]);
            }
            else
            {
                insertstatement = string.Format(@"if not exists(select * from tblbookcategorymaster where lower(rtrim(ltrim(Category_Name)))=lower(rtrim(ltrim('{0}'))) and 
BookCategoryID!={3}) begin update tblbookcategorymaster 
                set Category_Name=upper('{0}'),Description=upper('{1}'),Modified_on=getdate(),Modified_By={2}
                where BookCategoryID={3} select 50 end", ilist[0], ilist[1], HttpContext.Current.Session["UserID"], ilist[2]);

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
    public static List<BusinessEntities> GetExistingCategoryDetails(string CategoryName)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            string sql = string.Format("select * from tblbookcategorymaster where lower(ltrim(rtrim(Category_Name)))=lower(ltrim(rtrim('{0}')))", CategoryName);
            DataTable dt = opration.GetTable4Command(sql);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();

                    bussiness.ID = Convert.ToInt32(row["BookCategoryID"]);
                    bussiness.BatchCode = Convert.ToString(row["Category_Name"]).ToUpper();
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
    public static List<BusinessEntities> GetExistingCategoryOnEnter(string CategoryName)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            string sql = string.Format("select * from tblbookcategorymaster where lower(ltrim(rtrim(Category_Name))) like lower(ltrim(rtrim('{0}%')))", CategoryName);
            DataTable dt = opration.GetTable4Command(sql);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();

                    bussiness.ID = Convert.ToInt32(row["BookCategoryID"]);
                    bussiness.BatchCode = Convert.ToString(row["Category_Name"]).ToUpper();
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
    public static string DeleteCategory(string CategoryID)
    {
        string strresult = "0";
        try
        {
            OperationClass opration = new OperationClass();
            strresult = opration.ExecuteScalar4Command(
            string.Format(@"if exists(select * from tblbookcategorymaster where BookCategoryID={0}) 
                            begin 
                                delete from tblbookcategorymaster where BookCategoryID={0} 
                                select 100 
                            end 
                            else 
                            begin 
                                select 50 
                            end ", CategoryID));
        }
        catch (Exception ex)
        {
            return "-1";
        }
        return strresult;
    }

}
