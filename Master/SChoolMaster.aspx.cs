using System;
using System.Collections;
using System.Collections.Generic;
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

public partial class Master_SChoolMaster : System.Web.UI.Page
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
    public static string InsertupdateSchoolDetails(List<string> ilist)
    {
        string strResult = "";
        OperationClass operationclass = new OperationClass();
        ilist[0] = ilist[0].ToUpper().Replace("'", "''").Trim();
        ilist[2] = ilist[2].ToUpper().Replace("'", "''").Trim();

        try
        {
            string insertstatement = "";
            if (ilist[4] == "1")
            {
                insertstatement = string.Format(@"if not exists(select * from tblschoolmaster where rtrim(ltrim(LOWER(SchoolName)))='{0}' and rtrim(ltrim(LOWER(GovIndexNo)))='{1}')
begin
insert into tblschoolmaster(
SchoolName,
GovIndexNo,
Address,
created_on,
created_by,contact_no
)
values('{0}','{1}','{2}',GETDATE(),{3},{4}) select @@IDENTITY
end else begin select -2 end", ilist[0], ilist[1], ilist[2], Convert.ToInt32(HttpContext.Current.Session["UserID"]),
                            Convert.ToInt64(ilist[5] == "" ? "0" : ilist[5] == "null" ? "0" : ilist[5]));
            }
            else
            {
                insertstatement = string.Format(@"if not exists(select * from tblschoolmaster where rtrim(ltrim(LOWER(SchoolName)))='{0}' and 
rtrim(ltrim(LOWER(GovIndexNo)))='{1}' and schoolCode !={4})
begin
update tblschoolmaster
set SchoolName='{0}',
GovIndexNo='{1}',
Address='{2}',
modified_on=GETDATE(),
modified_by={3},contact_no={5}
where schoolCode={4} select {4}
end else begin select -2 end", ilist[0], ilist[1], ilist[2], Convert.ToInt32(HttpContext.Current.Session["UserID"])
                             , ilist[3], Convert.ToInt64(ilist[5] == "" ? "0" : ilist[5] == "null" ? "0" : ilist[5]));

            }
            strResult = operationclass.ExecuteScalar4Command(insertstatement);

        }
        catch (Exception)
        {
            return null;
        }
        return strResult;
    }

    [WebMethod]
    public static List<BusinessEntities> GetExistingDetails(string SchoolCode)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            string sql = string.Format("select * from tblschoolmaster where Schoolname={0}", SchoolCode);
            DataTable dt = opration.GetTable4Command(sql);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();

                    bussiness.ID = Convert.ToInt32(row["SchoolCode"]);
                    bussiness.School = Convert.ToString(row["schoolname"]);
                    bussiness.GovtNumber = Convert.ToString(row["GovIndexNo"]);
                    bussiness.Address = Convert.ToString(row["Address"]);
                    bussiness.PhoneData = Convert.ToInt64(Convert.ToString(row["contact_no"]) == "" ? "0" : row["contact_no"] == "null" ? "0" : row["contact_no"]);
                    ilist.Add(bussiness);
                }
            }
        }
        catch (Exception b)
        {
        }
        return ilist;
    }


    [WebMethod]
    public static List<BusinessEntities> GetExistingSchoolDetails(string SchoolCode)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            string sql = string.Format("select * from tblschoolmaster where Schoolname={0}", SchoolCode);
            DataTable dt = opration.GetTable4Command(sql);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();

                    bussiness.ID = Convert.ToInt32(row["SchoolCode"]);
                    bussiness.School = Convert.ToString(row["schoolname"]);
                    bussiness.GovtNumber = Convert.ToString(row["GovIndexNo"]);
                    bussiness.Address = Convert.ToString(row["Address"]);
                    bussiness.PhoneData = Convert.ToInt64(Convert.ToString(row["contact_no"]) == "" ? "0" : row["contact_no"] == "null" ? "0" : row["contact_no"]);
                    ilist.Add(bussiness);
                }
            }
        }
        catch (Exception b)
        {
        }
        return ilist;
    }




    [WebMethod]
    public static List<string> GetSchoolCode(string SchoolName)
    {
        List<string> ilist = new List<string>();
        OperationClass opration = new OperationClass();
        try
        {
            string selectstatment = string.Format(@"SELECT distinct schoolCode,SchoolName,GovIndexNo,address,contact_no FROM tblschoolmaster where lower(SchoolName) like '%{0}%' order by SchoolName", SchoolName);
            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                    ilist.Add(Convert.ToString(rows["GovIndexNo"]).ToUpper() + "  |  " +
                        Convert.ToString(rows["SchoolName"]).ToUpper() + "  |  " +
                        Convert.ToString(rows["schoolCode"]) + "  |  " +
                        Convert.ToString(rows["Address"]).ToUpper() + " | " +
                        Convert.ToInt64(rows["contact_no"]));

            }
        }
        catch (Exception m)
        {
        }
        return ilist;
    }

    [WebMethod]
    public static List<BusinessEntities> GetExistingDetails1( string ID)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        DataTable dt = new DataTable();
        try 
        {
            string sql ="";
            if (ID == "0")
            {
                sql = string.Format(@"SELECT distinct schoolCode,SchoolName,GovIndexNo,address,Contact_No FROM tblschoolmaster");
            }
            else 
            {
                sql = string.Format(@" select * from tblschoolmaster where schoolCode={0}", ID);
            }
            dt = opration.GetTable4Command(sql);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                {

                    BusinessEntities bussiness = new BusinessEntities();

                    bussiness.ID = Convert.ToInt32(rows["SchoolCode"]);
                    bussiness.School = Convert.ToString(rows["schoolname"]);
                    bussiness.GovtNumber = Convert.ToString(rows["GovIndexNo"]);
                    bussiness.Address = Convert.ToString(rows["Address"]);
                    bussiness.PhoneData = Convert.ToInt64(Convert.ToString(rows["contact_no"]) == "" ? "0" : rows["contact_no"] == "null" ? "0" : rows["contact_no"]);
                    ilist.Add(bussiness);


               }
            }
        
        
        
        }
        catch (Exception m)
        {
        }
        return ilist;
    }
    [WebMethod]
    public static string Deletemoti(int moti)
    {
        string strresult = "0";
        try
        {
            OperationClass opration = new OperationClass();

            strresult = opration.ExecuteScalar4Command(string.Format(@"if not exists(select School_Name from tblstudentmaster  where School_Name=(select SchoolName from tblschoolmaster where schoolCode='{0}'))begin 
            delete from tblschoolmaster where schoolCode='{0}' select '100'
  end else select '0'", moti));
           // strresult = opration.ExecuteScalar4Command(
            //string.Format("delete from tblschoolmaster where schoolCode={0} select 100", moti));
          
        }
        catch (Exception)
        {
            return "-1";
        }
        return strresult;
    }

}
