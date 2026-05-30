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
using System.Collections.Generic;
using System.Web.Services;


public partial class Master_BusMaster : System.Web.UI.Page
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
    public static string InsertupdateBusDetails(List<string> ilist)
    {
        string strResult = "";
        var watch = ilist[9] +" " +ilist[10];
        var drop = ilist[11] + " " + ilist[12];

        OperationClass operationclass = new OperationClass();
        try
        {
            string insertstatement = "";

            if (ilist[3] == "1")
            {
                insertstatement = string.Format(@"if not exists(select * from tblbusmaster 
where rtrim(ltrim(LOWER(Source)))='{0}' and rtrim(ltrim(LOWER(Destination)))='{1}')  
begin insert into tblbusmaster
(Source,Destination,Amount,Created_on,Created_by,Acadmic_year,bus_no,Driver_name,contact_no,route_no,Time,droptime) values
('{0}','{1}',{2}, getdate(),{3},{4},'{5}','{6}','{7}','{8}','{9}','{10}')
select 100 end else begin select 150 end",
                            ilist[0].ToUpper(), ilist[1].ToUpper(), ilist[2],
                             Convert.ToInt32(HttpContext.Current.Session["UserID"]), Convert.ToInt32(HttpContext.Current.Session["year"]), ilist[5].ToUpper(), ilist[6].ToUpper(), ilist[7], ilist[8], watch, drop);
            }
            else
            {
//                insertstatement = string.Format(@"if exists(select * from tblbusmaster where ID={4} and Acadmic_year={0})
//begin update tblbusmaster set Destination='{1}',Amount={2},Modified_By={3},Modified_On=GETDATE(),bus_no='{5}',Driver_name='{6}',contact_no='{7}',route_no='{8}',Time='{9}', droptime='{10}' where ID={4} 
//select 50 end else begin select 10 end",
//                                  ilist[0].ToUpper(), ilist[1].ToUpper(), 
//                                  ilist[2],
//                                  Convert.ToInt32(HttpContext.Current.Session["UserID"]), Convert.ToInt32(HttpContext.Current.Session["year"]), ilist[5], ilist[6], ilist[7], ilist[8],watch,drop);
                insertstatement = string.Format(@"if exists(select * from tblbusmaster where ID={4} and Acadmic_year={5})
begin update tblbusmaster set Destination='{0}',Amount={1},Modified_By={2},Modified_On=GETDATE(),bus_no='{3}',Driver_name='{6}',contact_no='{7}',route_no='{8}',Time='{9}', droptime='{10}' where ID={4} 
select 50 end else begin select 10 end",
                                 ilist[1].ToUpper(), ilist[2].ToUpper(),

                                 Convert.ToInt32(HttpContext.Current.Session["UserID"]), ilist[5].ToUpper(), ilist[4], Convert.ToInt32(HttpContext.Current.Session["year"]),
                                 ilist[6].ToUpper(), ilist[7], ilist[8], watch, drop);


                operationclass.ExecuteScalar4Command(string.Format(@"update tblbusmaster set Source='{0}'", ilist[0].ToUpper()));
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
    public static List<BusinessEntities> GetExistingBusDetails(string code)
     {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();

        try
        {
            string sql = "";
            if (code == "0")
                sql = string.Format(@"select id,source,destination,amount,bus_no,Driver_name,contact_no,route_no,Time, droptime , SUBSTRING(Time, 6,10) AM,  SUBSTRING(droptime, 6,10) PM from tblbusmaster  where Acadmic_year={0}", HttpContext.Current.Session["Year"]);
            else
                sql = string.Format(@"select id,source,destination,amount,bus_no,Driver_name,contact_no,route_no,SUBSTRING(Time, 1, 5)Time, SUBSTRING(droptime, 1, 5)droptime, SUBSTRING(Time, 6,10) AM,  SUBSTRING(droptime, 6,10) PM  from tblbusmaster where acadmic_year={0} and id={1} ", Convert.ToInt32(HttpContext.Current.Session["year"]), code);

             DataTable dt = opration.GetTable4Command(sql);
            
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();

                    bussiness.ID = Convert.ToInt32(row["ID"]);
                    bussiness.Source = Convert.ToString(row["Source"]).ToUpper();
                    bussiness.Destination = Convert.ToString(row["Destination"]).ToUpper();
                    bussiness.Amount = Convert.ToDecimal(row["Amount"]);
                    bussiness.Code = Convert.ToString(row["bus_no"]);
                    bussiness.uniform = Convert.ToString(row["Driver_name"]);
                    bussiness.Size = Convert.ToString(row["contact_no"]);
                    bussiness.BHR = Convert.ToString(row["route_no"]);
                    bussiness.StudentCode1 = Convert.ToString(row["Time"]);
                    bussiness.Name1 = Convert.ToString(row["droptime"]); // Drop time
                    bussiness.AM = Convert.ToString(row["AM"]);
                    bussiness.PM = Convert.ToString(row["PM"]);

                    ilist.Add(bussiness);

                }
            }
        }
        catch (Exception)
        {
        }
        return ilist;
    }

    [WebMethod]
    public static string DeleteBusDetail(string code)
    {
        string strresult = "0";
        try
        {
            OperationClass opration = new OperationClass();
            strresult = opration.ExecuteScalar4Command(
            string.Format("delete from tblbusmaster where ID={0} select 100", code));
        }
        catch (Exception)
        {
            return "-1";
        }
        return strresult;
    }

    [WebMethod]
    public static List<BusinessEntities> GetExistingSourceDetails()
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();

        try
        {
            string sql = "";
            sql = string.Format(@"select distinct source from tblbusmaster");
            DataTable dt = opration.GetTable4Command(sql);

            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();

                    bussiness.Source = Convert.ToString(row["Source"]).ToUpper();
                    ilist.Add(bussiness);

                }
            }
        }
        catch (Exception)
        {
        }
        return ilist;
    }
}