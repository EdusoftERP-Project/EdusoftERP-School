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

public partial class Visitor_VisitorGruptMaster : System.Web.UI.Page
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
    public static string InsertupdateCasteDetails(List<string> ilist)
    {
        string strResult = "";
        OperationClass operationclass = new OperationClass();
        try
        {
            string insertstatement = "";
            if (ilist[2] == "1")
            {
                insertstatement = string.Format(@"if not exists(select * from tblVisitorGroup
where GroupName='{0}')
begin
insert into tblVisitorGroup(
GroupName,
created_on,
created_by
)
values('{0}',GETDATE(),{1}) select @@IDENTITY
end else begin select -2 end", ilist[0], Convert.ToInt32(HttpContext.Current.Session["UserID"]));
            }
            else
            {
                string Schoolname = operationclass.ExecuteScalar4Command(string.Format(@"select GroupName from tblVisitorGroup where VisitorCode={0}", ilist[1]));

                insertstatement = string.Format(@"if not exists(select * from tblVisitorGroup where GroupName='{0}'  and VisitorCode !={2})
begin
update tblVisitorGroup
set GroupName=upper('{0}'),

modified_on=GETDATE(),
modified_by={1}
where VisitorCode={2} 

select {2}
end else begin select -2 end", ilist[0], Convert.ToInt32(HttpContext.Current.Session["UserID"]), ilist[1]);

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
    public static List<BusinessEntities> GetExistingCasteDetails(string CasteCode)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            string sql = string.Format("select * from tblVisitorGroup where VisitorCode={0}", CasteCode);
            DataTable dt = opration.GetTable4Command(sql);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();

                    bussiness.ID = Convert.ToInt32(row["VisitorCode"]);
                    bussiness.School = Convert.ToString(row["GroupName"]);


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
    public static List<BusinessEntities> GetCasteDetails(string Caste)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            string sql = "";
            if (Caste != "" && Caste != "null")
                sql = string.Format("select * from tblVisitorGroup where GroupName like '{0}%'", Caste);
            else
                sql = string.Format("select * from tblVisitorGroup order by GroupName asc");
            DataTable dt = opration.GetTable4Command(sql);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();
                    bussiness.ID = Convert.ToInt32(row["VisitorCode"]);
                    bussiness.School = Convert.ToString(row["GroupName"]);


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
    public static List<string> GetCasteCode(string Caste)
    {
        List<string> ilist = new List<string>();
        OperationClass opration = new OperationClass();
        try
        {
            string selectstatment = string.Format(@"SELECT distinct VisitorCode,GroupName FROM tblVisitorGroup where lower(GroupName) like '{0}%' order by GroupName", Caste);
            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                    ilist.Add(Convert.ToString(rows["GroupName"]).ToUpper() + "  |  " +
                        Convert.ToString(rows["VisitorCode"]).ToUpper());


            }
        }
        catch (Exception ex)
        {
        }
        return ilist;
    }


    [WebMethod]
    public static string DeleteCaste(string school_ID)
    {
        string strresult = "0";
        try
        {
            OperationClass opration = new OperationClass();
            strresult = opration.ExecuteScalar4Command(
            string.Format(@"
                                delete from tblVisitorGroup where VisitorCode={0} 
                                select 100 
                           ", school_ID));
        }
        catch (Exception ex)
        {
            return "-1";
        }
        return strresult;
    }


}