using System;
using System.Data;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;


public partial class Groupanduser_DisplayGroup : System.Web.UI.Page
{
    #region [Page_Load]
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
        if (!Page.IsPostBack)
        {
            if (ClientScript.IsStartupScriptRegistered("Ispostback") == false)
                ClientScript.RegisterStartupScript(GetType(), "Ispostback", "javascript:GetGroupDetails();", true);
        }
    }

    #endregion

    [WebMethod]
    public static List<BusinessEntities> GetgroupDetails()
    {
        List<BusinessEntities> ilits = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            //SPShowGroup
            object[] objParams = { "GroupName", "asc" };
            DataTable dtgroups = opration.GetTable4Command("select GroupId,GroupName,[Description],status from tblWorkGroupMaster where status = 1");
            if (dtgroups.Rows.Count > 0)
            {
                foreach (DataRow rows in dtgroups.Rows)
                {
                    BusinessEntities groupBE = new BusinessEntities();
                    groupBE.GroupId = (Int64)rows["GroupId"];
                    groupBE.GroupName = (string)rows["GroupName"].ToString().ToUpper();
                    groupBE.GroupDescription = (string)rows["Description"].ToString().ToUpper();

                    groupBE.ColGroupName = "GROUP NAME";
                    groupBE.ColGrouDescription = "Description";
                    groupBE.Name = "Edit";
                    groupBE.Name1 = "Delete";
                    groupBE.NativeAddress = "Show";
                    groupBE.Saturday = "DISPLAY";
          

                    groupBE.Colnum = dtgroups.Columns.Count;
                    groupBE.Rownum = dtgroups.Rows.Count;
                    ilits.Add(groupBE);
                }
            }
        }
        catch (Exception)
        {
            return ilits;
        }
        return ilits;
    }
    [WebMethod]
    public static List<BusinessEntities> Deletegroup(string strGroupId)
    {
        OperationClass operationClass = new OperationClass();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        string intResult = "0";
        try
        {
            BusinessEntities userBE = new BusinessEntities();
            intResult = operationClass.ExecuteScalar4Command(string.Format(@"update tblWorkGroupMaster set status = 0 where groupid={0}
                                                                             update tblusermaster set status = 0 where  userid in (select userid from tblUserRoleDetail where roleid={0})    
                                                                             select 100", Convert.ToInt32(strGroupId)));

            userBE.UserCount = Convert.ToInt32(intResult);
            ilist.Add(userBE);
        }
        catch (Exception)
        {
            return ilist;
        }
        return ilist;
    }
}
