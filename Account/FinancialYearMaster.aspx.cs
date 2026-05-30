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

public partial class Account_FinancialYearMaster : System.Web.UI.Page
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
    public static string InsertupdateCompanyDetails(List<string> ilist)
    {
        string strResult = ""; string ID = "";
        string sqlDuplicate_chk_div = "";

        OperationClass operationclass = new OperationClass();
        try
        {
           
            string insertstatement = "";
            if (ilist[3] == "1")
            {
                if (ilist[2] != "")//Acadmic duplicate checks
                {
                    sqlDuplicate_chk_div = string.Format(@"if exists(select * from tblcompanymaster 
where acadmicyear='{0}' and rtrim(ltrim(LOWER(CompanyName)))='{1}') 
begin select -2 end else begin select 0 end", ilist[2], ilist[0]);

                    strResult = operationclass.ExecuteScalar4Command(sqlDuplicate_chk_div);

                }

                if (strResult != "-2")
                {
                    ID = operationclass.ExecuteScalar4Command(string.Format(@"select max(ID)+1 from tblcompanymaster"));

                    insertstatement = string.Format(@"if not exists(select * from tblcompanymaster 
where rtrim(ltrim(LOWER(acadmicyear)))='{2}')
begin
insert into tblcompanymaster(CompanyName,Address,acadmicyear,phonenumber,faxnumber,emailaddress,servicetax,rate,
studentlink,receiptnumber,created_on,created_by,isselected,colgcode,ID,Note,udiseno,indexno)
values('{0}','{1}','{2}',{3},{4},'{5}','{6}','{7}','{8}',{9},getdate(),{10},{11},'{12}',{13},'{14}','{15}','{16}')
select @@IDENTITY
end else begin select -2 end", ilist[0], ilist[1], ilist[2],
    Convert.ToInt32(ilist[3] == "" ? "0" : ilist[3] == "null" ? "0" : ilist[3]),
    Convert.ToInt32(ilist[4] == "" ? "0" : ilist[4] == "null" ? "0" : ilist[4]),
    ilist[5], ilist[6], ilist[7], ilist[8], Convert.ToInt32(ilist[9] == "" ? "0" : ilist[9] == "null" ? "0" : ilist[9]),
    Convert.ToInt32(HttpContext.Current.Session["UserID"]), ilist[12] == null ? "0" : ilist[12], ilist[13],
    Convert.ToInt32(ID == "" ? "1" : ID == "null" ? "1" : ID), ilist[14], ilist[15], ilist[16]);

                    strResult = operationclass.ExecuteScalar4Command(insertstatement);

                }

            }
            else
            {
                insertstatement = string.Format(@"if exists(select * from tblcompanymaster 
where CompanyCode={11})
begin
update tblcompanymaster
set CompanyName='{0}',Address='{1}',acadmicyear='{2}',phonenumber={3},faxnumber={4},emailaddress='{5}',servicetax='{6}',
rate='{7}',studentlink='{8}',receiptnumber={9},modified_on=GETDATE(),modified_by={10},isselected={12},colgcode='{13}',Note='{14}',udiseno='{15}',indexno='{16}'
from tblUserMaster
where CompanyCode={11} and UserId={10} select {11}
end else begin select -2 end", ilist[0], ilist[1], ilist[2],
Convert.ToInt64(ilist[3] == "" ? "0" : ilist[3] == "null" ? "0" : ilist[3]),
Convert.ToInt64(ilist[4] == "" ? "0" : ilist[4] == "null" ? "0" : ilist[4]),
ilist[5], ilist[6], ilist[7], ilist[8], Convert.ToInt32(ilist[9] == "" ? "0" : ilist[9] == "null" ? "0" : ilist[9]),
Convert.ToInt32(HttpContext.Current.Session["UserID"]), ilist[10], ilist[12] == null ? "0" : ilist[12], ilist[13], ilist[14], ilist[15], ilist[16]);

                strResult = operationclass.ExecuteScalar4Command(insertstatement);

            }

            if (strResult != "-2" && strResult != "null" && strResult != null)
            {
                Int32 IsSelected = Convert.ToInt32(ilist[12] == null ? "0" : ilist[12]);
                //update only one company to selected
                if (IsSelected == 1)
                {
                    operationclass.ExecuteScalar4Command(string.Format(@"update tblcompanymaster set isselected=0 
update tblcompanymaster set isselected={0} from tblUserMaster
where CompanyCode={1} and UserId={2}", IsSelected, strResult, HttpContext.Current.Session["UserID"]));
                    strResult = "-4";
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
    public static List<BusinessEntities> GetExistingCompanyDetails()
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            string sql = string.Format(@"SELECT * FROM tblcompanymaster order BY acadmicyear desc");
            DataTable dt = opration.GetTable4Command(sql);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();
                    bussiness.ID = Convert.ToInt32(row["CompanyCode"]);
                    bussiness.Acadmicyear = Convert.ToString(row["acadmicyear"]);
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
    public static string GetData(Int32 id, Int32 iscondition)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        string sql = "";
        string no = "";
        try
        {
            if (iscondition == 2)
            {
                int userid = Convert.ToInt32(HttpContext.Current.Session["UserID"]);
                if (userid == 1)
                {
                    sql = string.Format(@"delete from tblcompanymaster where companycode={0}", id);
                    no = opration.ExecuteScalar4Command(sql);
                }
                else
                {
                    no = "100";
                }
            }
            else
            {
                sql = string.Format(@"");
            }
        }
        catch (Exception ex)
        {
        }
        return no;
    }

    [WebMethod]
    public static List<BusinessEntities> GetExistingData(Int32 id)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            string sql = string.Format("select * from tblcompanymaster where companycode={0}", id);
            DataTable dt = opration.GetTable4Command(sql);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();
                    bussiness.ID = Convert.ToInt32(row["CompanyCode"]);
                    bussiness.Acadmicyear = Convert.ToString(row["acadmicyear"]);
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
    public static List<string> getcompanyname(string companyname)
    {
        List<string> ilist = new List<string>();
        OperationClass operation = new OperationClass();

        string sql = "";
        try
        {
            sql = string.Format(@"select companyname,address,acadmicyear,colgcode,phonenumber,faxnumber,receiptnumber,companycode from tblcompanymaster where companyname like'%{0}%'", companyname);
            //       sql = string.Format(@"select * from tblorgmaster where companyname like'%{0}%'", companyname);
            DataTable dt = operation.GetTable4Command(sql);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    ilist.Add(

                        Convert.ToString(dr["acadmicyear"]) + " | " +
                        Convert.ToInt32(dr["companycode"]));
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