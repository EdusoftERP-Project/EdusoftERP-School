using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.Services;
using System.Web;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

public partial class Master_AllAccessManage : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {



        HttpCookie myCookie = Request.Cookies["myCookie"];

        if (myCookie == null)
        {
            // Response.Redirect("~/frmlogin.aspx", false);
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
            //   string Sname = myCookie["Sname"].ToString();
            //       string trust = myCookie["trust"].ToString();


            //Yes userId is found. Mission accomplished.
            HttpContext.Current.Session["UserName"] = UName;
            HttpContext.Current.Session["acadmicyear"] = AC;

            HttpContext.Current.Session["UserID"] = UI;
            HttpContext.Current.Session["Name"] = Name;
            HttpContext.Current.Session["GroupID"] = GroupID;
            HttpContext.Current.Session["GroupName"] = GroupName;
            HttpContext.Current.Session["Year"] = Year;
            //      HttpContext.Current.Session["Sname"] = Sname;
            //   HttpContext.Current.Session["trust"] = trust;
        }
        if (Session["UserName"] == null)
        {
            Response.Redirect("~/frmlogin.aspx", false);
            return;
        }



    }

   


    [WebMethod]
    public static object GetMenuAccessDetails11()
    {
        OperationClass operation = new OperationClass();
        try
        {
            string[] AruName = { "@UserID", "@UserName" };
            object[] AruVal = {
            Convert.ToInt32(HttpContext.Current.Session["UserID"]),
            Convert.ToString(HttpContext.Current.Session["UserName"]).ToLower()
        };

            DataTable dt = operation.Arvind_Returndt("GetAllAccessMenu1", AruName, AruVal);

            
            List<MenuItem1> allMenus = dt.AsEnumerable()
                .Select(row => new MenuItem1
                {
                    Menu_ID = row.Field<int>("Menu_ID"),
                    Menu_Name = row.Field<string>("Menu_Name"),
                    Url = row.Field<string>("Url"),
                    Parent_Menu_Id = row.Field<int>("parent_Menu_Id"),
                    Srno = row.Field<int>("Srno"),
                    TopBot = row.Field<int>("TopBot"),
                    Ischeck = Convert.ToBoolean(row.Field<int>("Menu_Status")),
                    Color = row.Field<string>("Color"),
                    status = row.Field<int>("status"),
                    Children = new List<MenuItem1>() 
            })
                .ToList();

            List<MenuItem1> menuTree = allMenus
                .Where(m => m.Parent_Menu_Id == 0)
                .ToList();

            foreach (var parent in menuTree)
            {
                BuildChildren(parent, allMenus);
            }

            return new { menuTree=menuTree };
        }
        catch (Exception ex)
        {
            return new { error = ex.Message };
        }
    }

    static void BuildChildren(MenuItem1 parent, List<MenuItem1> allMenus)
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
    public static object SaveMenue(List<MenuItem1> menuTree)
    {
        OperationClass operation = new OperationClass();
        try
        {
            DataTable dtToSave = FlattenMenuTree(menuTree);
            
            using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["SqlCon"].ConnectionString))
            using (SqlCommand cmd = new SqlCommand("dbo.UpdateMenuMaster", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                SqlParameter tvpParam = cmd.Parameters.AddWithValue("@MenuData", dtToSave);
                tvpParam.SqlDbType = SqlDbType.Structured;
                tvpParam.TypeName = "dbo.MenuTableType"; 

                conn.Open();
                cmd.ExecuteNonQuery();
                conn.Close();
            }
        }
        catch (Exception ex)
        {
            return new { error = ex.Message };
        }
        return new { error = 0 };
    }

    [WebMethod]
    public static object AddSingleMenu(MenuItem1 menu)
    {
        OperationClass operation = new OperationClass();
        try
        {
            string[] AruName = { "@Menu_Name", "@Url", "@Parent_Menu_Id", "@Srno", "@TopBot", "@Menu_Status", "@Color", "@status" };
            object[] AruVal = { menu.Menu_Name ?? "", menu.Url ?? "", menu.Parent_Menu_Id, menu.Srno, menu.TopBot, menu.Ischeck, menu.Color ?? "", 1  };
            DataTable dt =operation.Arvind_Returndt("sp_MenuMaster_Insert", AruName, AruVal);
            return new { error = 0};
        }
        catch (Exception ex)
        {
            return new { error = ex.Message + " (Table assumption: Menu_Master)" };
        }
    }

    public static DataTable FlattenMenuTree(List<MenuItem1> menuTree)
    {
        DataTable dt = new DataTable();

        dt.Columns.Add("Menu_ID", typeof(int));
        dt.Columns.Add("Menu_Name", typeof(string));
        dt.Columns.Add("Url", typeof(string));
        dt.Columns.Add("Color", typeof(string));          // 4th
        dt.Columns.Add("Parent_Menu_Id", typeof(int));   // 5th
        dt.Columns.Add("SrNo", typeof(int));
        dt.Columns.Add("TopBot", typeof(int));
        dt.Columns.Add("Menu_Status", typeof(int));
        dt.Columns.Add("status", typeof(int));

        
        foreach (var root in menuTree)
        {
            AddToTable(root, dt);
        }

        return dt;
    }


    private static void AddToTable(MenuItem1 item, DataTable dt)
    {
        dt.Rows.Add(
    item.Menu_ID,
    item.Menu_Name,
    item.Url,
    item.Color,
    item.Parent_Menu_Id,
    item.Srno,
    item.TopBot,
    item.Ischeck ? 1 : 0,
    item.status
    );

        if (item.Children != null && item.Children.Count > 0)
        {
            foreach (var child in item.Children)
            {
                AddToTable(child, dt); // recursion
            }
        }
    }

}




public class MenuItem1
{
    public MenuItem1()
    {
        Children = new List<MenuItem1>();
    }
    public int Menu_ID { get; set; }
    public string Menu_Name { get; set; }
    public string Url { get; set; }
    public int Parent_Menu_Id { get; set; }
    public int Srno { get; set; }
    public int TopBot { get; set; }
    public bool Ischeck { get; set; }/// [Menu_Status]
    public string Color { get; set; }
    public int status { get; set; }

    public List<MenuItem1> Children { get; set; }
}