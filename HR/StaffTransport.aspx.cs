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

public partial class Master_StaffTransport : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        //if (Session["UserName"] == null)
        //{
        //    Response.Redirect("~/frmlogin.aspx", false);
        //    return;
        //}
        //if (Session["Acadmicyear"] == null)
        //{
        //    Response.Redirect("~/Master/CompanyMaster.aspx", false);
        //    return;
        //}
        //if (Session["Sname"] == null)
        //{
        //    Response.Redirect("~/Master/OrganisationMaster.aspx", false);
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

    }


    [WebMethod]
    public static string InsertupdateBusDetails(List<string> ilist)
    {
        string strResult = "";

        OperationClass operationclass = new OperationClass();
        try
        {
            string insertstatement = "";

            if (ilist[3] == "1")
            {
                insertstatement = string.Format(@"if not exists(select * from tblstaffTransport 
where rtrim(ltrim(LOWER(Source)))='{0}' and rtrim(ltrim(LOWER(Destination)))='{1}')  
begin insert into tblstaffTransport
(Source,Destination,Amount,Created_on,Created_by,Bus_No,Distance,Acadmic_year) values
('{0}','{1}',{2}, getdate(),{5},{4},{3},'{6}')
select 100 end else begin select 150 end",
                            ilist[0].ToUpper(), ilist[1].ToUpper(), ilist[2],ilist[5],ilist[6],
                             Convert.ToInt32(HttpContext.Current.Session["UserID"]), Convert.ToInt32(HttpContext.Current.Session["year"]));
            }
            else
            {
                insertstatement = string.Format(@"if exists(select * from tblstaffTransport where ID={8} and Acadmic_year={7})
begin update tblstaffTransport set Destination='{1}',Amount={2},Distance={3},Bus_No='{6}',Modified_By={5},Modified_On=GETDATE() where ID={8} 
select 50 end else begin select 10 end",
                                  ilist[0].ToUpper(), ilist[1].ToUpper(),
                                  ilist[2],ilist[5],ilist[6],
                                  Convert.ToInt32(HttpContext.Current.Session["UserID"]), ilist[6], Convert.ToInt32(HttpContext.Current.Session["year"]),ilist[3]);

                operationclass.ExecuteScalar4Command(string.Format(@"update tblstaffTransport set Source='{0}'", ilist[0].ToUpper()));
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
                sql = string.Format(@"select id,source,destination,amount,Distance,Bus_No from tblstaffTransport");
            else
                sql = string.Format(@"select id,source,destination,amount,Distance,Bus_No from tblstaffTransport where acadmic_year={0} and id={1} ", Convert.ToInt32(HttpContext.Current.Session["year"]), code);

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
                    bussiness.Caste = Convert.ToString(row["Distance"]);
                    bussiness.City = Convert.ToString(row["Bus_No"]);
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
            string.Format("delete from tblstaffTransport where ID={0} select 100", code));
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
            sql = string.Format(@"select distinct source from tblstaffTransport");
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