using System;
using System.Collections;
using System.Configuration;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;
using System.Data.SqlClient;

public partial class Templates_AccessControlaspx : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        HttpCookie myCookie = Request.Cookies["myCookie"];

        if (myCookie == null)
        {
            Response.Redirect("~/frmlogin.aspx", false);
        }
       

    }

    
    [WebMethod]
    public static List<BusinessEntities> GetuserName(string strGroupId)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();
        try
        {
            DataTable dtuserdetails = operation.GetTable4Command(string.Format(@"  select distinct a.userid,a.username, b.firstname  from tblusermaster a,tblUserDetail b, tbl_HRStaffnew c 
  where b.groupid='{0}' and a.status = 1 and a.userid=b.userid and a.username=staffuser and  isnull(iscancelled,0)!=1", strGroupId));
           
            {
                foreach (DataRow rows in dtuserdetails.Rows)
                {
                    BusinessEntities userBE = new BusinessEntities();
                    userBE.UserId = (Int64)rows["UserId"];
                    userBE.UserName = (string)rows["username"].ToString().ToUpper();
                    userBE._Stdand = (string)rows["firstname"].ToString().ToUpper();
                    ilist.Add(userBE);
                }
            }
        }
        catch (Exception)
        {
            return ilist;
        }
        return ilist;
    }

    [WebMethod]
    public static object GetMenuAccessDetails11(string GroupID, string UserID)
    {
        OperationClass operation = new OperationClass();
        try
        {
            string[] AruName = { "@UserID", "@GroupID" };
            object[] AruVal = { UserID, GroupID};

            DataTable dt = operation.Arvind_Returndt("GetMenuAccessforUser", AruName, AruVal);
            if(dt==null)
            {
                dt = operation.GetTable4Command(string.Format(@"SELECT    
        a.Menu_ID,  
        a.Menu_Name,  
        a.Parent_Menu_Id,  
        IIF(ISNULL(b.Menu_ID,0)=0,0,1) AS Menu_Status  
    FROM Menu_Master a  
    LEFT JOIN Access_Details b  
        ON a.Menu_ID = b.Menu_ID  
        AND b.UserID = '{0}'  
        AND b.GroupID = '{1}'
    WHERE ISNULL(a.Menu_Status,0) = 1  
    GROUP BY   
        a.Menu_ID,  
        a.Menu_Name,  
        a.Parent_Menu_Id,  
        IIF(ISNULL(b.Menu_ID,0)=0,0,1),  
        a.SrNo  
    ORDER BY a.SrNo;", UserID, GroupID));
            }

            List<MenuItem2> allMenus = dt.AsEnumerable()
                .Select(row => new MenuItem2
                {
                    Menu_ID = row.Field<int>("Menu_ID"),
                    Menu_Name = row.Field<string>("Menu_Name"),
                    Parent_Menu_Id = row.Field<int>("parent_Menu_Id"),
                    Ischeck = Convert.ToBoolean(row.Field<int>("Menu_Status")),
                    Children = new List<MenuItem2>()
                })
                .ToList();

            List<MenuItem2> menuTree = allMenus
                .Where(m => m.Parent_Menu_Id == 0)
                .ToList();

            foreach (var parent in menuTree)
            {
                BuildChildren(parent, allMenus);
            }

            return new { menuTree = menuTree };
        }
        catch (Exception ex)
        {
            return new { error = ex.Message };
        }
    }

    static void BuildChildren(MenuItem2 parent, List<MenuItem2> allMenus)
    {
        var children = allMenus
            .Where(m => m.Parent_Menu_Id == parent.Menu_ID)
            .ToList();

        foreach (var child in children)
        {
            parent.Children.Add(child);
            BuildChildren(child, allMenus);
        }
    }

    [WebMethod]
    public static List<BusinessEntities> GetGroups()
    {
        List<BusinessEntities> IList = new List<BusinessEntities>();
        try
        {
            OperationClass operation = new OperationClass();
            DataTable dtGroups = operation.GetTable4Command(@"select distinct GroupID,GroupName,Description 
	from tblWorkGroupMaster  where status= 1
	order by GroupName");
            if (dtGroups.Rows.Count > 0)
            {
                foreach (DataRow row in dtGroups.Rows)
                {
                    BusinessEntities groupBE = new BusinessEntities();
                    groupBE.GroupName = Convert.ToString(row["GroupName"]).ToUpper();
                    groupBE.GroupId = Convert.ToInt64(row["GroupId"]);
                    IList.Add(groupBE);
                }
            }
        }
        catch (Exception ed)
        {
            return null;
        }

        return IList;
    }


    [WebMethod]
    public static object InsertDetails(List<MenuItem2> menuTree, Int32 GroupID, Int32 UserID)
    {
        string Result = "0";

        DataTable dt = FlattenMenuTree(menuTree);
        if (dt.Rows.Count == 0)
        {
            return new { Status = false, Message = "Please check the checkbox." };
        }

        if (GroupID == 0)
        {
            return new { Status = false, Message = "Please select Group." };
        }
        OperationClass operation = new OperationClass();
        try
        {
            if (UserID != 0 )
            {
                operation.Insert4Command(string.Format(@"delete from Access_Details where UserID={0}", UserID));

              
                if (dt.Rows.Count > 0)
                {
                    foreach (DataRow row in dt.Rows)
                    {
                        string ParentID = operation.ExecuteScalar4Command(string.Format(@"select distinct Parent_Menu_ID from menu_master where menu_id={0}", row["Menu_ID"]));
                        if (ParentID != "")
                            Result = operation.ExecuteScalar4Command(string.Format(@"if not exists(select * from Access_Details where menu_id ={0} and UserID={2}) begin  insert into Access_Details (Menu_ID,Parent_Menu_ID,UserID,GroupID,Created_Date,Created_By) values({0},{1},{2},{3},getdate(),{4}) select 100 end else begin select 50 end ", row["Menu_ID"], row["Parent_Menu_Id"], UserID, GroupID, Convert.ToInt32(HttpContext.Current.Session["UserID"])));
                    }
                }
            }
            else
            {
                DataTable moti = operation.GetTable4Command(string.Format(@"  select distinct a.userid,a.username, b.firstname  from tblusermaster a,tblUserDetail b, tbl_HRStaffnew c 
  where b.groupid='{0}' and a.status = 1 and a.userid=b.userid and a.username=staffuser and  isnull(iscancelled,0)!=1", GroupID));
                foreach (DataRow rows in moti.Rows)
                {
                    UserID = Convert.ToInt32(rows["userid"]);
                    operation.Insert4Command(string.Format(@"delete from Access_Details where UserID={0}", UserID));

                    if (dt.Rows.Count > 0)
                    {
                        foreach (DataRow row in dt.Rows)
                        {
                            string ParentID = operation.ExecuteScalar4Command(string.Format(@"select distinct Parent_Menu_ID from menu_master where menu_id={0}", row["Menu_ID"]));
                            if (ParentID != "")
                                Result = operation.ExecuteScalar4Command(string.Format(@"if not exists(select * from Access_Details where menu_id ={0} and UserID={2})
begin  insert into Access_Details (Menu_ID,Parent_Menu_ID,UserID,GroupID,Created_Date,Created_By) values({0},{1},{2},{3},getdate(),{4}) select 100 end else begin 
select 50 end ", row["Menu_ID"], row["Parent_Menu_Id"], UserID, GroupID, Convert.ToInt32(HttpContext.Current.Session["UserID"])));
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
            return new { Status = true, Message =  ex.Message};
        }
        return new { Status = true, Message = "Menu saved successfully." };
    }

    public static DataTable FlattenMenuTree(List<MenuItem2> menuTree)
    {
        DataTable dt = new DataTable();

        dt.Columns.Add("Menu_ID", typeof(int));
        dt.Columns.Add("Menu_Name", typeof(string));     
        dt.Columns.Add("Parent_Menu_Id", typeof(int));
        foreach (var root in menuTree)
        {
            AddToTable(root, dt);
        }
        return dt;
    }

    private static void AddToTable(MenuItem2 item, DataTable dt)
    {
        if(item.Ischeck)
        dt.Rows.Add( item.Menu_ID, item.Menu_Name, item.Parent_Menu_Id);

        if (item.Children != null && item.Children.Count > 0)
        {
            foreach (var child in item.Children)
            {
                AddToTable(child, dt);
            }
        }
    }

    [WebMethod]
    public static List<BusinessEntities> GetMenuAssign(Int32 UserID)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();
        try
        {
            DataTable dtmenudetails = operation.GetTable4Command(string.Format("SELECT b.Menu_ID FROM   menu_master a,Access_Details b WHERE a.menu_id = b.menu_id and userid={0} order by a.Menu_ID", UserID));
            if (dtmenudetails.Rows.Count > 0)
            {
                
                    BusinessEntities bussiness = new BusinessEntities();
                    bussiness.MenuID ="1";
                    ilist.Add(bussiness);
              
            }

        }
        catch (Exception)
        {

        }
        return ilist;
    }
}



public class MenuItem2
{
    public MenuItem2()
    {
        Children = new List<MenuItem2>();
    }
    public int Menu_ID { get; set; }
    public string Menu_Name { get; set; }
    public int Parent_Menu_Id { get; set; }
    public bool Ischeck { get; set; }/// [Menu_Status]
    public List<MenuItem2> Children { get; set; }
}
