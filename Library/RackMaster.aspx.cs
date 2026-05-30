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

public partial class Library_RackMaster : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["UserName"] == null)
        {
            Response.Redirect("~/frmlogin.aspx", false);
            return;
        }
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

   //Autotable RAckk Updation
    [WebMethod]
    public static string DisplayRackInformation()
    {
        string strResult = string.Empty;
        DataTable dt = new DataTable();
        string qry = string.Empty;
        OperationClass operation = new OperationClass();

        qry = string.Format(@"select Rack_Name,Maximum_Books,BookRackID  from tblrackmaster");
        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);
        return strResult;
    }

    [WebMethod]
    public static string EditRack(string RackName)
    {
        string strResult = string.Empty;
        DataTable dt = new DataTable();
        string qry = string.Empty;
        OperationClass operation = new OperationClass();

        //qry = string.Format(@"select Rack_Name,Maximum_Books,BookRackID from tblrackmaster where BookRackID='{0}' ", RackName);
        qry = string.Format(@"select Rack_Name,Maximum_Books,BookRackID from tblrackmaster where Rack_Name='{0}' ", RackName);
        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);

        return strResult;
    }

    [WebMethod]
    public static List<string> GetRack(string Rack) 
    {
        List<string> ilist = new List<string>();
        OperationClass opration = new OperationClass();
        try
        {
            string selectstatment = string.Format(@"select Rack_Name,Maximum_Books,BookRackID from dbo.tblrackmaster where ltrim(lower(Rack_Name)) like '{0}%'  or BookRackID like'{0}%' order by Rack_Name", Rack);

            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                {
                    ilist.Add(Convert.ToString(rows["Rack_Name"]) + "  |  " +
                        Convert.ToString(rows["Maximum_Books"]).ToUpper() + "  |  " +
                        Convert.ToString(rows["BookRackID"]).ToUpper());
                }
            }
        }
        catch (Exception ex)
        {
        }
        return ilist;
    }


    [WebMethod]
    
    public static string InsertupdateRackDetails(List<string> ilist)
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
                insertstatement = string.Format(@"if not exists(select * from tblrackmaster where lower(rtrim(ltrim(Rack_Name)))=lower(rtrim(ltrim('{0}')))) begin insert into tblrackmaster
                (Rack_Name,Maximum_Books,Created_On,
                Created_By )
                values(
                '{0}','{1}',GETDATE(),
                '{2}'
                ) select 100 end else begin select 150 end ", ilist[0].ToUpper(), ilist[1].ToUpper(),
                       HttpContext.Current.Session["UserID"]);
            }
            else
            {
                insertstatement = string.Format(@"if not exists(select * from tblrackmaster where Rack_Name =('{0}') and 
BookRackID!='{3}') begin update tblrackmaster 
                set Rack_Name=upper('{0}'),Maximum_Books='{1}',Modified_on=getdate(),Modified_By={2}
                where BookRackID='{3}' select 50 end", ilist[0], ilist[1], HttpContext.Current.Session["UserID"], ilist[2]);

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
    public static List<BusinessEntities> GetExistingRackDetails(string RackName)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            string sql = string.Format("select * from tblrackmaster where lower(ltrim(rtrim(Rack_Name)))=lower(ltrim(rtrim('{0}')))", RackName);
            DataTable dt = opration.GetTable4Command(sql);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();

                    bussiness.ID = Convert.ToInt32(row["BookRacktID"]);
                    bussiness.BatchCode = Convert.ToString(row["Rack_Name"]).ToUpper();
                    bussiness.ChildCount = Convert.ToInt32(row["MaximumBooks"]);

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
    public static List<BusinessEntities> GetExistingRackOnEnter(string RackName)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            string sql = string.Format("select * from tblrackmaster where lower(ltrim(rtrim(Rack_Name))) like lower(ltrim(rtrim('{0}%')))", RackName);
            DataTable dt = opration.GetTable4Command(sql);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();

                    bussiness.ID = Convert.ToInt32(row["BookRacktID"]);
                    bussiness.BatchCode = Convert.ToString(row["Rack_Name"]).ToUpper();
                    bussiness.ChildCount = Convert.ToInt32(row["MaximumBooks"]);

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
    public static string DeleteRack(string RackID)
    {
        string strresult = "0";
        try
        {
            OperationClass opration = new OperationClass();
            strresult = opration.ExecuteScalar4Command(
            string.Format(@"if exists(select * from tblrackmaster where BookRackID={0}) 
                            begin 
                                delete from tblrackmaster where BookRackID={0} 
                                select 100 
                            end 
                            else 
                            begin 
                                select 50 
                            end ", RackID));
        }
        catch (Exception ex)
        {
            return "-1";
        }
        return strresult;
    }
}