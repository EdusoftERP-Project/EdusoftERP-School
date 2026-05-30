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
using Microsoft.Office.Interop.Word;

public partial class SMS_Group_master : System.Web.UI.Page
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
    public static string InsertupdateGroupDetails(List<string> ilist)
    {
        string strResult = "a";
        string insertstatement = "";
        OperationClass operationclass = new OperationClass();
        try
        {
            if (ilist[3] == "1")
            {


                insertstatement = string.Format(@"if not exists(select * from tblGroupNameMaster where rtrim(ltrim(LOWER(GroupName)))=rtrim(ltrim(LOWER('{0}'))))
begin
insert into tblGroupNameMaster(GroupName,GroupDescription,Created_on,Created_by)
values(upper('{0}'),upper('{1}'),getDate(),{2}) select @@IDENTITY
end else begin select -2 end", ilist[1], ilist[2], Convert.ToInt32(HttpContext.Current.Session["UserID"]));

            }
            else
            {
                insertstatement = string.Format(@"if exists(select * from tblGroupNameMaster where rtrim(ltrim(LOWER(GroupId)))=rtrim(ltrim(LOWER('{0}'))))
begin
update tblGroupNameMaster
set GroupName=upper('{1}'),GroupDescription=upper('{2}'),Modified_By={3},Modifed_On=getDate() where GroupId={0} select 2
end else begin select -2 end", ilist[0], ilist[1], ilist[2], Convert.ToInt32(HttpContext.Current.Session["UserID"]));
            }
            strResult = operationclass.ExecuteScalar4Command(insertstatement);
        }
        catch (Exception ex)
        { }
        return strResult;
    }

    [WebMethod]
    public static List<string> GetGroupName(string groupname)
    {
        List<string> ilist = new List<string>();
        List<string> ilist1 = new List<string>();
        ilist1.Add("data");
        ArrayList lst = new ArrayList();
        lst.Add("aa");
        List<List<string>> ilist2 = new List<List<string>>();

        OperationClass opration = new OperationClass();
        try
        {
            string selectstatment = string.Format(@"SELECT GroupName,GroupId,GroupDescription FROM tblGroupNameMaster where lower(GroupName) like '{0}%' order by GroupName", groupname);
            System.Data.DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                {
                    // string selectstatment1 = string.Format(@"SELECT GroupName,GroupId,GroupDescription FROM tblGroupNameMaster where lower(GroupName) like '{0}%' order by GroupName", groupname);
                    ilist.Add(Convert.ToString(rows["GroupName"]).ToUpper() + "  |  " + Convert.ToString(rows["GroupId"]).ToUpper() + "  |  " + Convert.ToString(rows["GroupDescription"]).ToUpper());
                }

            }
        }
        catch (Exception ex)
        {
        }
        return ilist;
    }
    [WebMethod]
    public static List<BusinessEntities> GetExistingGroupDetails(int GroupId)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            string sql = string.Format("select * from tblGroupNameMaster where GroupId={0}", GroupId);
            System.Data.DataTable dt = opration.GetTable4Command(sql);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();

                    bussiness.GroupId1 = Convert.ToInt32(row["GroupId"]);
                    bussiness.GroupName1 = Convert.ToString(row["GroupName"]);
                    bussiness.GroupDescription1 = Convert.ToString(row["GroupDescription"]);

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

    // ---------- for search ----------
    #region Search
    //public static List<BusinessEntities> GetGroupDetails(string groupname)
    //{
    //    List<BusinessEntities> ilist = new List<BusinessEntities>();
    //    OperationClass opration = new OperationClass();
    //    try
    //    {
    //        string sql = "";
    //        if (groupname != "" && groupname != "null")
    //            sql = string.Format("select * from tblGroupNameMaster where GroupName like '{0}%'", groupname);
    //        else
    //            sql = string.Format("select * from tblGroupNameMaster order by GroupName asc");
    //        System.Data.DataTable dt = opration.GetTable4Command(sql);
    //        if (dt.Rows.Count > 0)
    //        {
    //            foreach (DataRow row in dt.Rows)
    //            {
    //                BusinessEntities bussiness = new BusinessEntities();


    //                bussiness.GroupId1 = Convert.ToInt32(row["GroupId"]);
    //                bussiness.GroupName1 = Convert.ToString(row["GroupName"]);
    //                bussiness.GroupDescription1 = Convert.ToString(row["GroupDescription"]);

    //                ilist.Add(bussiness);
    //            }
    //        }
    //    }
    //    catch (Exception ex)
    //    {
    //    }
    //    return ilist;
    //}

    #endregion Search

    public static List<BusinessEntities> GetGroupDetails()
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            string sql = "";

            sql = string.Format("select GroupId, GroupName, GroupDescription from tblGroupNameMaster ");
          
                //sql = string.Format("select * from tblGroupNameMaster order by GroupName asc");
            System.Data.DataTable dt = opration.GetTable4Command(sql);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();


                    bussiness.GroupId1 = Convert.ToInt32(row["GroupId"]);
                    bussiness.GroupName1 = Convert.ToString(row["GroupName"]);
                    bussiness.GroupDescription1 = Convert.ToString(row["GroupDescription"]);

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
    public static string DeleteGroup(string GroupId)
    {
        string strresult = "0";
        try
        {
            OperationClass opration = new OperationClass();
            strresult = opration.ExecuteScalar4Command(
            string.Format(@"
                                delete from tblGroupNameMaster where GroupId={0} 
                                select 100 
                           ", GroupId));
        }
        catch (Exception ex)
        {
            return "-1";
        }
        return strresult;
    }
}
