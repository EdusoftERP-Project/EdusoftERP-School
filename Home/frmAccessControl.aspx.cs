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

public partial class Home_frmAccessControl : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e) 
    { 
        //if (Session["UserName"] == null) { Response.Redirect("../frmlogin.aspx", false); } 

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
    public static List<BusinessEntities> Getusers(Int32 GroupId)
    {
        OperationClass opration = new OperationClass();
        List<BusinessEntities> Ilist = new List<BusinessEntities>();
        try
        {
            DataTable dtuser = opration.GetTable4Command(@"select a.userId,UserName, b.firstname  from tblusermaster a,tbluserdetail b where 
                                                a.userid=b.userid and groupid=" + GroupId + " and status=1 and username not in ('superadmin') order by UserName");
            if (dtuser.Rows.Count > 0)
            {
                foreach (DataRow rows in dtuser.Rows)
                {
                    BusinessEntities userBE = new BusinessEntities();

                    userBE.UserName = Convert.ToString(rows["UserName"]);
                    userBE.UserId = Convert.ToInt64(rows["UserId"]);
                    userBE._Stdand = (string)rows["firstname"].ToString().ToUpper();
                    Ilist.Add(userBE);
                }
            }
        }
        catch (Exception)
        {
            return null;
        }
        return Ilist;
    }
  
    [WebMethod]
    public static List<BusinessEntities> GetAccess(string GroupId, string UserId)
    {
        OperationClass opration = new OperationClass();
        DataTable dtaccess = new DataTable();
        List<BusinessEntities> Ilist = new List<BusinessEntities>();
        try
        {
            dtaccess = opration.GetTable4Command("Select Access,'' WorkFlowSymbol from tblAccessControl where GroupId='" + GroupId + "'");
            if (dtaccess.Rows.Count > 0)
            {
                dtaccess = opration.GetTable4Command("Select Access,'' WorkFlowSymbol  from tblUserAccess where UserId='" + UserId + "'");

                foreach (DataRow rows in dtaccess.Rows)
                {
                    BusinessEntities business = new BusinessEntities();

                    business.Access = Convert.ToString(rows["Access"]);
                    business.WorkFlow = Convert.ToString(rows["WorkFlowSymbol"]);
                    Ilist.Add(business);
                }
            }
            else
            {
                dtaccess = opration.GetTable4Command("Select Access,'' WorkFlowSymbol  from tblUserAccess where UserId='" + UserId + "'");

                foreach (DataRow rows in dtaccess.Rows)
                {
                    BusinessEntities business = new BusinessEntities();

                    business.Access = Convert.ToString(rows["Access"]);
                    business.WorkFlow = Convert.ToString(rows["WorkFlowSymbol"]);
                    Ilist.Add(business);
                }
            }
        }
        catch (Exception)
        {
            return null;
        }
        return Ilist;
    }
    [WebMethod]
    public static Int32 InsertupdateAccessDetails(string Symbol, string GroupId,  string UserId)
    {
        Int32 intResult = 0;
        OperationClass operation = new OperationClass();
        try
        {
          //  string[] array = null;
            if (UserId == "0" && UserId == "")
            {
                //array = DocId.Split(',');
               // for (Int32 i = 0; i < array.Length; i++)
                    if (operation.ExecuteScalar4Command("select count(*) from tblAccessControl where GroupId = '" + GroupId + "'") != "0")
                        intResult = operation.Insert4Command("update tblAccessControl set Access = '" + Symbol + "'  where GroupId = '" + GroupId + "'");
                    else
                        intResult = operation.Insert4Command("Insert into tblAccessControl (Access,GroupId) Values('" + Symbol + "','" + GroupId + "')");
            }
            else
            { 
               // array = DocId.Split(',');
                //for (Int32 z = 0; z < array.Length; z++)
                if (operation.ExecuteScalar4Command("select count(*) from tblUserAccess where UserId = '" + UserId + "'") != "0")
                    intResult = operation.Insert4Command("update tblUserAccess set Access = '" + Symbol + "'  where UserId = '" + UserId + "'");
                else
                    intResult = operation.Insert4Command("Insert into tblUserAccess(userid,GroupId,access) Values('" + UserId + "','" + GroupId + "','" + Symbol + "')");
            }
        }
        catch (Exception)
        {
            return -1;
        }
        return intResult;
    }
}
