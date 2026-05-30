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
using System.Globalization;

public partial class Master_UniformSetMaster : System.Web.UI.Page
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
    public static string InsertupdateuniformDetails(List<string> ilist)
    {
        string strResult = "";
        string strResult1 = "";
        OperationClass operationclass = new OperationClass();
        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            operationclass.AcadmicYear();

        DateTime date = new DateTime();


        string insertstatement = "";
        try
        {
            if (ilist[4] == "1")
            {
                date = DateTime.ParseExact(ilist[6], "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                ilist[6] = date.ToString("MM/dd/yyyy");

                insertstatement = string.Format(@"
            if not exists(select * from tbluniformmaster where rtrim(ltrim(UPPER(Uniform_type)))={0} and 
			rtrim(ltrim(UPPER(size)))='{1}' and convert(varchar(12),created_on,101)='{6}')
            begin
            insert into tbluniformmaster(Uniform_type,Size,Rate,quantity,Acadmic_year,Created_By,Created_on)
            values({0},'{1}',{2},{3},{4},{5},getdate())
            select 100
            end else begin select 50 end",
                ilist[5], ilist[1].ToUpper(), Convert.ToDecimal(ilist[2]), ilist[3],
                Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(HttpContext.Current.Session["UserID"]), ilist[6]);


                strResult = operationclass.ExecuteScalar4Command(insertstatement);

                if (strResult == "100")
                {
                    insertstatement = string.Format(@"insert into tblUniformstock(Uniform_type,size,Stock,Borrowed,Created_on,Created_by,Acadmic_year,remaining)
values({0},'{1}',{2},0,getdate(),{4},{5},{6})
select 100 ", ilist[5], ilist[1], ilist[3], 0, Convert.ToInt32(HttpContext.Current.Session["UserID"]), Convert.ToInt32(HttpContext.Current.Session["Year"]), ilist[3]);

                    strResult = operationclass.ExecuteScalar4Command(insertstatement);
                }
            }
            else
            {
                if (ilist[4] == "2")
                {
                    insertstatement = string.Format(@"
    if exists(select * from tbluniformmaster where rtrim(ltrim(UPPER(Uniform_type)))={0} and 
	rtrim(ltrim(UPPER(size)))='{1}' )
    begin
    update tbluniformmaster set
    quantity=isnull(quantity,0) + {3},
    rate={2},
    Acadmic_year={4},
    Modified_By={5},
    Modified_On=getdate()
    where rtrim(ltrim(UPPER(Uniform_type)))={0} and 
	rtrim(ltrim(UPPER(size)))='{1}' and acadmic_year={4}
    select 2
    end else begin select -2 end",
                       ilist[5], ilist[1].ToUpper(), Convert.ToDecimal(ilist[2]), ilist[6],
                       Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(HttpContext.Current.Session["UserID"]));

                    strResult = operationclass.ExecuteScalar4Command(insertstatement);

                    if (strResult == "2")
                    {
                        insertstatement = string.Format(@"
update tblUniformstock set

Stock= isnull(stock,0) + {2},
remaining=isnull(remaining,0) + {2},
Modified_On=getdate(),
Modified_By={3}
where rtrim(ltrim(UPPER(Uniform_type)))={0} and rtrim(ltrim(UPPER(size)))='{1}' and acadmic_year={4}
select 2 ", ilist[5], ilist[1].ToUpper(), ilist[6], Convert.ToInt32(HttpContext.Current.Session["UserID"]), Convert.ToInt32(HttpContext.Current.Session["Year"]));
                        strResult = operationclass.ExecuteScalar4Command(insertstatement);
                    }
                }
            }
        }
        catch (Exception ex)
        {
            return null;
        }
        return strResult;
    }

    [WebMethod]
    public static List<BusinessEntities> GetExistingDetails(string uniformtype, string size, Int32 ID)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            DataTable dt = opration.GetTable4Command(string.Format(@"select a.*,d.type from tbluniformfeeMasternew a,
tblUniformTypeMaster d where a.uniform_type=d.id and type='{0}'  and size='{1}' and uniform_type={3}  
and a.acadmic_year={2}",
            uniformtype, size, Convert.ToInt32(HttpContext.Current.Session["Year"]), ID));


            if (dt.Rows.Count > 0)
            {

                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities bussines = new BusinessEntities();
                    bussines.uniform = Convert.ToString(row["type"]).ToUpper();
                    bussines.size = Convert.ToString(row["size"]).ToUpper();
                    ilist.Add(bussines);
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
    public static List<string> getUniformType(string type, Int32 isupdate)
    {
        List<string> ilist = new List<string>();
        OperationClass opration = new OperationClass();
        string selectstatment = "";
        try
        {
            if (Convert.ToInt32(isupdate) == 1)
                selectstatment = string.Format(@"SELECT  distinct a.Type,b.size,a.ID FROM tblUniformTypeMaster a,
tbluniformfeeMasternew b where a.id=b.uniform_type and a.acadmic_year=1 and lower(Type) like '%{0}%' ", type, Convert.ToInt32(HttpContext.Current.Session["year"]));
            else
                selectstatment = string.Format(@"SELECT  distinct a.Type,b.size,a.ID FROM tblUniformTypeMaster a,
tbluniformfeeMasternew b where a.id=b.uniform_type and a.id  in (select distinct isnull(uniform_type,0) from 
tbluniformmaster where acadmic_year={1}) and lower(Type) like '%{0}%' ", type, Convert.ToInt32(HttpContext.Current.Session["year"]));

            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                    ilist.Add(Convert.ToString(rows["Type"]) + "|" +
                              Convert.ToString(rows["size"]) + "|" +
                              Convert.ToString(rows["ID"]));

            }

        }
        catch (Exception)
        {
        }
        return ilist;
    }

    [WebMethod]
    public static Int32 FunctionDelete(string uniformtype)
    {
        OperationClass opration = new OperationClass();
        try
        {
            string sql = string.Format("delete from tblUniformMaster where Uniform_type='{0}' and acadmic_year={1}", uniformtype, Convert.ToInt32(HttpContext.Current.Session["Year"]));
            return (opration.Insert4Command(sql));
        }
        catch (Exception)
        {
            return -1;
        }
    }


    [WebMethod]
    public static List<BusinessEntities> GetDetails(string uniformtype, string size)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            DataTable dt = opration.GetTable4Command(string.Format(@"select distinct a.Uniform_type,a.size,rate,quantity ,b.type,
isnull(c.remaining,0) as Remaining
from .tblUniformMaster  a, tblUniformTypeMaster b ,tblUniformstock c
where a.uniform_type=b.id and a.size=c.size  and c.uniform_type=a.uniform_type and a.Uniform_type={0} and a.size='{2}' ",
            uniformtype, Convert.ToInt32(HttpContext.Current.Session["Year"]), size));


            if (dt.Rows.Count > 0)
            {

                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities bussines = new BusinessEntities();
                    bussines.uniform = Convert.ToString(row["type"]).ToUpper();
                    bussines.size = Convert.ToString(row["size"]).ToUpper();
                    bussines.Rate = Convert.ToString(row["Rate"]);
                    bussines.NO = Convert.ToInt32(row["Remaining"]);
                    bussines.NewAmount = Convert.ToDecimal(row["quantity"]);
                    ilist.Add(bussines);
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
    public static List<string> getUniformTypefee(string type)
    {
        List<string> ilist = new List<string>();
        OperationClass opration = new OperationClass();
        try
        {
            string selectstatment = string.Format(@"SELECT  distinct a.Type,b.size,a.ID FROM tblUniformTypeMaster a,
            tblUniformMaster b where a.id=b.uniform_type and lower(Type) like '%{0}%' ", type);
            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                    ilist.Add(Convert.ToString(rows["Type"]) + "|" +
                              Convert.ToString(rows["size"]) + "|" +
                              Convert.ToString(rows["ID"]));

            }

        }
        catch (Exception)
        {
        }
        return ilist;
    }
}
