using System;
using System.Collections;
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
using System.Collections.Generic;

public partial class SMS_Group_Member_Master : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["UserName"] == null)
        {

            Response.Redirect("~/frmlogin.aspx", false);
            return;
        }
    }

    [WebMethod]
    public static string InsertupdateMemberDetails(List<string> ilist)
    {

        string strResult = "10", strResultUpdate = "";
        OperationClass operationclass = new OperationClass();
        string insertstatement = "";
        try
        {
            string a = ilist[4];
            string b = ilist[5];
            if (a == "2")
            {
                //                operationclass.ExecuteScalar4Command("delete from tblGroupMemberMaster where GroupMemberId=" + ilist[5]);
                //                insertstatement = string.Format(@"if exists(select * from tblGroupNameMaster where rtrim(ltrim(LOWER(GroupId)))='{1}' )
                //begin
                //insert into tblGroupMemberMaster(
                //GroupMemberName,
                //GroupId,
                //GroupMemberPhoneNo)
                //values('{2}',{1},{3})
                //select @@IDENTITY
                //end else begin select -2 end", ilist[0], ilist[1], ilist[2], ilist[3]);

                insertstatement = string.Format(@"if not exists(select * from tblGroupMemberMaster where rtrim(ltrim(LOWER(GroupMemberEmail)))='{3}' and GroupId={1} )
begin 
update tblGroupMemberMaster set GroupMemberName=upper('{2}'),
GroupId={1},
GroupMemberEmail='{3}',Modifed_On=getDate(),Modified_By={5} where GroupMemberId={4} 
select 10
end else begin select -2 end ", ilist[0], ilist[1], ilist[2], ilist[3], ilist[5], Convert.ToInt32(HttpContext.Current.Session["UserID"]));
                strResultUpdate = operationclass.ExecuteScalar4Command(insertstatement);
                if (strResultUpdate == "10")
                {
                    strResult = "2";
                }


            }
            else
            {
                //                insertstatement = string.Format(@"if not exists(select * from tblGroupMemberMaster where rtrim(ltrim(LOWER(GroupMemberEmail)))='{3}'  )
                //begin
                //insert into tblGroupMemberMaster(
                //GroupMemberName,
                //GroupId,
                //GroupMemberEmail,Created_on,Created_by)
                //values('{2}',{1},'{3}',getDate(),{4})
                //select @@IDENTITY
                //end else begin select -2 end", ilist[0], ilist[1], ilist[2], ilist[3], Convert.ToInt32(HttpContext.Current.Session["UserID"]));


                insertstatement = string.Format(@"insert into tblGroupMemberMaster(
GroupMemberName,
GroupId,
GroupMemberEmail,Created_on,Created_by)
values('{2}',{1},'{3}',getDate(),{4})
select @@IDENTITY", ilist[0], ilist[1], ilist[2], ilist[3], Convert.ToInt32(HttpContext.Current.Session["UserID"]));

                strResult = operationclass.ExecuteScalar4Command(insertstatement);
            }

        }
        catch (Exception ex)
        {
            return null;
        }
        return strResult;
    }

    #region forsearch
    //[WebMethod]
    //public static List<BusinessEntities> GetExistingGroupDetails(string groupname)
    //{
    //    List<BusinessEntities> ilist = new List<BusinessEntities>();
    //    OperationClass opration = new OperationClass();
    //    try
    //    {
    //        string GroupId = opration.ExecuteScalar4Command(string.Format(@"select GroupId from tblGroupNameMaster where GroupName='{0}'", groupname));
    //        // string sql = string.Format("select * from tblGroupNameMaster where GroupId={0}", GroupId);
    //        string sql = string.Format("select * from tblGroupMemberMaster where GroupId={0}", GroupId);
    //        DataTable dt = opration.GetTable4Command(sql);
    //        if (dt.Rows.Count > 0)
    //        {
    //            foreach (DataRow row in dt.Rows)
    //            {
    //                BusinessEntities bussiness = new BusinessEntities();


    //                bussiness.GroupMemberId = Convert.ToInt32(row["GroupMemberId"]);
    //                bussiness.GroupMemberName = Convert.ToString(row["GroupMemberName"]);
    //                bussiness.GroupMemberEmail = Convert.ToString(row["GroupMemberEmail"]);

    //                ilist.Add(bussiness);
    //            }
    //        }
    //    }
    //    catch (Exception ex)
    //    {
    //    }
    //    return ilist;
    //}

    #endregion forsearch

    [WebMethod]
    public static List<BusinessEntities> GetExistingGroupDetails()
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            string GroupId = opration.ExecuteScalar4Command(string.Format(@"select GroupId from tblGroupNameMaster"));
            // string sql = string.Format("select * from tblGroupNameMaster where GroupId={0}", GroupId);
            string sql = string.Format("select GroupMemberId, GroupMemberName, GroupMemberEmail from tblGroupMemberMaster where GroupId={0}", GroupId);
            DataTable dt = opration.GetTable4Command(sql);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();


                    bussiness.GroupMemberId = Convert.ToInt32(row["GroupMemberId"]);
                    bussiness.GroupMemberName = Convert.ToString(row["GroupMemberName"]);
                    bussiness.GroupMemberEmail = Convert.ToString(row["GroupMemberEmail"]);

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
    public static string DeleteMemberGroup(int groupmemberid1)
    {
        string strresult = "0";
        try
        {
            OperationClass opration = new OperationClass();
            strresult = opration.ExecuteScalar4Command(
            string.Format(@"
                                delete from tblGroupMemberMaster where GroupMemberId={0} 
                                select 100 
                           ", groupmemberid1));
        }

        catch (Exception ex)
        {
            return "-1";
        }
        return strresult;
    }
}
