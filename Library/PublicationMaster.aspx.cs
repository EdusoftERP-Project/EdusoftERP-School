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

public partial class Library_PublicationMaster : System.Web.UI.Page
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
    public static string EditVendor3(string BookPublicationID)
    {
        string strResult = string.Empty;
        DataTable dt = new DataTable();
        string qry = string.Empty;
        OperationClass operation = new OperationClass();

        qry = string.Format(@"select BookPublicationID,Publication_Name,Description from tblpublicationmaster where BookPublicationID='{0}';", BookPublicationID);
        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);

        return strResult;
    }

    [WebMethod]
    public static string DisplayVendorInformation()
    {
        string strResult = string.Empty;
        DataTable dt = new DataTable();
        string qry = string.Empty;
        OperationClass operation = new OperationClass();

        qry = string.Format(@"select BookPublicationID,Publication_Name,Description  from tblpublicationmaster");
        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);
        return strResult;
    }


    [WebMethod]
    public static string InsertupdatePublicationDetails(List<string> ilist)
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
                insertstatement = string.Format(@"if not exists(select * from tblpublicationmaster where lower(rtrim(ltrim(Publication_Name)))=lower(rtrim(ltrim('{0}')))) begin insert into tblpublicationmaster
                (Publication_Name,Description,Created_On,
                Created_By )
                values(
                '{0}','{1}',GETDATE(),
                '{2}'
                ) select 100 end else begin select 150 end ", ilist[0].ToUpper(), ilist[1].ToUpper(),
                       HttpContext.Current.Session["UserID"]);
            }
            else
            {
                insertstatement = string.Format(@"if not exists(select * from tblpublicationmaster where Publication_Name=('{0}') and BookPublicationID!='{2}') begin update tblpublicationmaster  
                set Publication_Name=upper('{0}'),Description=upper('{1}'),Modified_on=getdate(),Modified_By={3}
                where BookPublicationID='{2}' select 50 end", ilist[0], ilist[1],ilist[2],HttpContext.Current.Session["UserID"]);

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
    public static List<BusinessEntities> GetExistingPublicationDetails(string PublicationName)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            string sql = string.Format("select * from tblpublicationmaster where lower(ltrim(rtrim(Category_Name)))=lower(ltrim(rtrim('{0}')))", PublicationName);
            DataTable dt = opration.GetTable4Command(sql);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();

                    bussiness.ID = Convert.ToInt32(row["BookPublicationID"]);
                    bussiness.BatchCode = Convert.ToString(row["Publication_Name"]).ToUpper();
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
    public static List<BusinessEntities> GetExistingPublicationOnEnter(string PublicationName)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            string sql = string.Format("select * from tblpublicationmaster where lower(ltrim(rtrim(Publication_Name))) like lower(ltrim(rtrim('{0}%')))", PublicationName);
            DataTable dt = opration.GetTable4Command(sql);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();

                    bussiness.ID = Convert.ToInt32(row["BookPublicationID"]);
                    bussiness.BatchCode = Convert.ToString(row["Publication_Name"]).ToUpper();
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
    public static string DeletePublication(string PublicationID)
    {
        string strresult = "0";
        try
        {
            OperationClass opration = new OperationClass();
            strresult = opration.ExecuteScalar4Command(
            string.Format(@"if exists(select * from tblpublicationmaster where BookPublicationID={0}) 
                            begin 
                                delete from tblpublicationmaster where BookPublicationID={0} 
                                select 100 
                            end 
                            else 
                            begin 
                                select 50 
                            end ", PublicationID));
        }
        catch (Exception ex)
        {
            return "-1";
        }
        return strresult;
    }
}