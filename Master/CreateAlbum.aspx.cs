using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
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
using System.Globalization;
using System.Windows.Forms;

public partial class Master_CreateAlbum : System.Web.UI.Page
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
    public static string DeleteMssg(string ID)
    {
        OperationClass operation = new OperationClass();
        string strResult = "";
        string query = string.Format(@"if exists(Select * from tblalbumnamemaster where id='{0}')
begin delete from tblalbumnamemaster where id='{0}'
 Select 100
end else begin select -100 end
 ", ID);
        strResult = operation.ExecuteScalar4Command(query);
        return strResult;
    }


    [WebMethod]
    public static string holydetail1(List<string> ilist)
    {
        string result = "";
        string conn = "";
        string conn11 = "";
        DateTime date = new DateTime();
        OperationClass Operation1 = new OperationClass();
        try
        {
            ilist[2] = ilist[2].Replace("'", "''");

            if (ilist[0] != "null" && ilist[0] != "" && ilist[0] != "dd/MM/yyyy" && ilist[0] != null)
            {
                //  date = DateTime.ParseExact(ilist[0], "dd/MM/yyyy hh:mm:ss", CultureInfo.InvariantCulture);
                // date = DateTime.ParseExact(ilist[0], "dd/MM/yyyy HH:MI:SS", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                //  conn11 = date.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
                // conn11 = date.ToString("dd/MM/yyyy");

                date = DateTime.ParseExact(ilist[0], "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                conn11 = date.ToString("MM/dd/yyyy");

            }
            else
            {
                ilist[0] = null;
            }
            if (ilist[3] == "1")
            {
                result = string.Format(@"if not exists(select subject from tblalbumnamemaster where date='{0}' and subject='{2}')
                  begin insert into tblalbumnamemaster(date,today,subject,active,Acadmic_Year,created_on,created_by)values('{0}' ,'{1}','{2}',{3},{4},getdate(),{5})
                    select @@identity end else select 0", conn11, ilist[1], ilist[2], ilist[4], Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(HttpContext.Current.Session["Userid"]));

            }
            else
            {
                // result = string.Format(@"update tblalbumnamemaster set date='{0}',subject='{2}',todayday='{1}' where id={4} select -100", ilist[0], ilist[1], ilist[2], ilist[4],ilist[5]);

                result = string.Format(@"if exists(select * from tblalbumnamemaster where id={4}) begin update tblalbumnamemaster set date='{0}',subject='{2}',today='{1}' , active = {3},modified_by={5},modified_on=getdate() where id={4}  select -100 end else select -250", conn11, ilist[1], ilist[2], ilist[4], ilist[5], Convert.ToInt32(HttpContext.Current.Session["Userid"]));
            }
            conn = Operation1.ExecuteScalar4Command(result);
        }
        catch (Exception)
        {
        }
        return conn;
    }



    [WebMethod]
    public static List<BusinessEntities> existholydetail(string ID)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();
        try
        {
            string sql = "";
            if (ID == "0")
            {
                sql = string.Format(@"select  id,convert(varchar,date,103)as 'date',today,subject,active  from tblalbumnamemaster order by Created_On desc");

            }
            else
            {
                sql = string.Format(@"select id,convert(varchar,date,103)as 'date',today,subject,active from tblalbumnamemaster where id={0} ", ID);

            }
            DataTable dt = operation.GetTable4Command(sql);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();
                    bussiness.Class = Convert.ToInt32(row["id"]);
                    bussiness.BatchFor = Convert.ToString(row["date"]);
                    bussiness.ClassFor = Convert.ToString(row["today"]);
                    bussiness.ClassGroup = Convert.ToString(row["subject"]);
                    bussiness.Name = Convert.ToString(row["active"]);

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
}



