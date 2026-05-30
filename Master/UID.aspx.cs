using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.Services;
using System.Data;


public partial class Master_UID : System.Web.UI.Page
{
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
    }

    [WebMethod]
    public static string getstudent(List<string> ilist)
    {
        string result = "";
        string conn = "";
        //  string strupdate;

        OperationClass operation = new OperationClass();
        try
        {
            if (ilist[2] == "1")
            {
                result = string.Format(@"if not exists(select UID_no from tbluidnumber where batch='{0}') begin  insert into tbluidnumber (batch,UID_NO,Created_on,Created_by)values('{0}','{1}',GETDATE(),'{3}')
select 3 end else select 0 ", ilist[0], ilist[1], Convert.ToInt32(HttpContext.Current.Session["Year"]),Convert.ToInt32(HttpContext.Current.Session["UserID"]));
            }
        
            else
            {
                result = string.Format(@"update tblUidNumber set UID_NO='{1}',Modified_on=GETDATE(),Modified_by='{3}' where Batch='{0}' select -100", ilist[0], ilist[1], Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(HttpContext.Current.Session["UserID"]));

              // result = string.Format(@"updat tblUidNumber set  UID_NO='{0}' where Batch='{1}', ilist[1], ilist[0]);
                
            }
             conn = operation.ExecuteScalar4Command(result);   
        }
        catch (Exception)
        {
        }
        return conn;

    }

 [WebMethod]
    public static List<BusinessEntities> GetExistingBatchDetails( string id )
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();

        try
        {
            string sql = "";
            if (id == "0")
            {
                sql = string.Format(@"select * from tbluidnumber");
            }
            else
            {
                sql = string.Format(@"select * from tbluidnumber where UID={0} ", id);
               

            }
            
             
            
            DataTable dt = operation.GetTable4Command(sql);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();
                    bussiness.BatchID = Convert.ToInt32(row["UID"]);
                    bussiness.BatchCode = Convert.ToString(row["Batch"]);
                    bussiness.Handicap_Des = Convert.ToString(row["Uid_No"]);
                    ilist.Add(bussiness);
                }

            }
        }
        catch (Exception ex)
        {
            return null;
        }
        return ilist;
    }
 [WebMethod]
 public static string Deleteuidmoti(string ID)
 {
     string strresult = "0";
     try
     {
         OperationClass opration = new OperationClass();
         strresult = opration.ExecuteScalar4Command(string.Format(@"delete from tbluidnumber where  UID={0}", ID));
     }
     catch (Exception)
     {
         return "-1";
     }
     return strresult;
 }
}

   


     
