using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Web.Services;

public partial class Library_AuthorMaster : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        //if (Session["UserName"] == null || Session["UserName"] == "")
        //{
        //    Response.Redirect("~/frmlogin.aspx", false);
        //    return;
     //   }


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
    public static string Insertupdate(string Author, string ID, string Radioval)
    {
        string strResult = "",statement="";
        OperationClass operation = new OperationClass();

        if (Radioval == "1")
        {
            statement = string.Format(@"if not exists (Select * from tbl_LibraryAuthorMaster where Author='{0}')begin insert into tbl_LibraryAuthorMaster
(Author,CreatedOn,CreatedBy) values ('{0}',getDate(),'{1}') select 100 end else begin select -100 end", Author, HttpContext.Current.Session["UserID"]);
        }
        else
        {
            statement = string.Format(@"if exists (Select * from tbl_LibraryAuthorMaster where ID='{2}')begin update tbl_LibraryAuthorMaster set 
Author='{0}',ModifiedON=getDate(),ModifiedBy='{1}' where ID='{2}' select 200 end else begin select -200 end", Author, HttpContext.Current.Session["UserID"], ID);
        }
        strResult = operation.ExecuteScalar4Command(statement);
        return strResult;
    }


    [WebMethod]
    public static string GetAuthorList()
    {
        string strResult = "", statement = "";
        OperationClass operation = new OperationClass();
        statement = string.Format(@"Select distinct ID,Upper(Author)Author from tbl_LibraryAuthorMaster");
        DataTable dt = operation.GetTable4Command(statement);
        strResult = operation.ConvertDataTableTojSonString(dt);
        return strResult;
    }

    [WebMethod]
    public static string DeleteAuthor(string AuthorID)
    {
        string strresult = "0";
        try
        {
            OperationClass opration = new OperationClass();
            strresult = opration.ExecuteScalar4Command(
            string.Format(@"if exists(select * from tbl_LibraryAuthorMaster where id={0}) 
                            begin 
                                delete from tbl_LibraryAuthorMaster where id={0} 
                                select 100 
                            end 
                            else 
                            begin 
                                select 50 
                            end ", AuthorID));
        }
        catch (Exception ex)
        {
            return "-1";
        }
        return strresult;
    }
}