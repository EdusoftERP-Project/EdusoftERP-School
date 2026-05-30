using System;
using System.Configuration;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Collections;




public partial class Groupanduser_CreateGroup : System.Web.UI.Page
{
 

    #region [Page_Load]
    protected void Page_Load(object sender, EventArgs e)
    {
        try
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

            if (!IsPostBack)
            {
                HiddenGroupID.Value = Convert.ToString(Request.QueryString["GroupID"]);
                if (HiddenGroupID.Value != "")
                {
                    if (ClientScript.IsStartupScriptRegistered("Ispostback") == false)
                        ClientScript.RegisterStartupScript(GetType(), "Ispostback", "javascript:Getgroupdetails('" + HiddenGroupID.Value + "');", true);
                }
               
            }
        }
        catch (Exception)
        {
            //Response.Redirect("../FrmLogin.aspx", false);
        }
    }
    #endregion

    [WebMethod]
    public static Int32 InsertUpdateGroups(string GroupName, string GroupDesc, Int32 intStatus, string HiddenGroupID)
    {
        int intResult = 0;
        OperationClass opration = new OperationClass();
        try
        {
            string insertupdate =
                        string.Format(@"if exists(Select GroupID from tblWorkGroupMaster where GroupId = {3} or  rtrim(ltrim((lower(GroupName))))= rtrim(ltrim((lower('{0}')))) )
begin
update tblWorkGroupMaster set GroupName='{0}',[Description]='{1}' , status={2} where GroupId in(Select GroupID from tblWorkGroupMaster where GroupId = {3} or  rtrim(ltrim((lower(GroupName))))= rtrim(ltrim((lower('{0}')))) )

update tblusermaster set status={2} where userid in(select userid from tbluserdetail where GroupId in(Select GroupID from tblWorkGroupMaster where GroupId = {3} or  rtrim(ltrim((lower(GroupName))))= rtrim(ltrim((lower('{0}')))) ))
select 50
end
else
begin
insert into tblWorkGroupMaster(GroupName,[Description],status)values('{0}','{1}',{2})
select 100
end", GroupName, GroupDesc, intStatus, HiddenGroupID == "" ? 0 : Convert.ToInt32(HiddenGroupID));


            intResult = Convert.ToInt32(opration.ExecuteScalar4Command(insertupdate));

        }
        catch (Exception)
        {
            return -1;
        }
        return intResult;
    }
    [WebMethod]
    public static List<BusinessEntities> GetGroups(Int32 GroupID)
    {
        List<BusinessEntities> IList = new List<BusinessEntities>();
        try
        {
            OperationClass opration = new OperationClass();
            DataTable dtGroups = opration.GetTable4Command(string.Format(@"seLECT diSTINCT GroupID,GroupName,Description,status
		frOM tblWorkGroupMaster WHERE GroupID = {0}
		orDER by GroupName", GroupID));
            if (dtGroups.Rows.Count > 0)
            {
                foreach (DataRow row in dtGroups.Rows)
                {
                    BusinessEntities groupBE = new BusinessEntities();
                    groupBE.GroupName = Convert.ToString(row["GroupName"]);
                    groupBE.GroupId = Convert.ToInt64(row["GroupId"]);
                    groupBE.GroupDescription = (string)row["Description"];
                    groupBE.Status = (string)row["status"];
                    IList.Add(groupBE);
                }
            }
        }
        catch (Exception ed)
        {
            return IList;
        }

        return IList;
    }
}
