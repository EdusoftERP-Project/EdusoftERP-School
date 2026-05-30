using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Web.Services;
using System.IO;
using System.Text;

public partial class HR_staffRFIDentry : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        HttpCookie myCookie = Request.Cookies["myCookie"];
        if (myCookie == null)
        {
            Response.Redirect("~/frmlogin.aspx", false);
            return;
        }
        if (!string.IsNullOrEmpty(myCookie.Values["UName"]))
        {
            string UName = myCookie.Values["UName"].ToString();
            string AC = myCookie.Values["AC"].ToString();
            string UI = myCookie.Values["UI"].ToString();
            HttpContext.Current.Session["UserName"] = UName;
            HttpContext.Current.Session["acadmicyear"] = AC;
            HttpContext.Current.Session["UserID"] = UI;

        }
        if (Session["UserName"] == null)
        {
            Response.Redirect("~/frmlogin.aspx", false);
            return;
        }

    }
    [WebMethod]
    public static List<BusinessEntities> fngetgropdetails(string group, string radio)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();
        try
        {
            //coding by moti
            string selectstatment = "", StrResult = "";
            if (group == "YYY")
            {
                if (radio == "1")
                {
                    selectstatment = string.Format(@"SELECT distinct b.department 'group',designation,b.name 'name' ,staff_id 'staffid' ,rfidno 'rfid_no' 
   FROM tbl_HRInterviewMasternew a,tbl_HRstaffnew b
   where  a.Id=b.Staff_ID and rfid_no is null
   and  isnull(iscancelled,0)!=1 and a.Id not in(select id from tbl_HRresignation) and acadmic_year={0}
   and STAFF_ID not in(select staff_id from tblstaffRFIDentry  where (rfid_no is not null))
   order by  staff_id", Convert.ToInt32(HttpContext.Current.Session["Year"]));
                }
                else
                {

                    selectstatment = string.Format(@"   SELECT distinct b.department 'group',designation,b.name 'name' ,b.staff_id 'staffid' ,rfidno 'rfid_no' 
   FROM tbl_HRInterviewMasternew a,tbl_HRstaffnew b left join tblstaffRFIDentry c on b.STAFF_ID= c.staff_id and b.acadmic_year=c.acadmic_year
   where  a.Id=b.Staff_ID and  isnull(iscancelled,0)!=1 and a.Id not in(select id from tbl_HRresignation) and b.acadmic_year={0}
and  b.STAFF_ID in (select staff_id from tblstaffRFIDentry  where rfid_no is not null ) order by  b.staff_id", Convert.ToInt32(HttpContext.Current.Session["Year"]));
                }
            }
            else
            {
                if (radio == "1")
                {
                    selectstatment = string.Format(@"
SELECT distinct b.department 'group',designation,b.name 'name' ,b.staff_id 'staffid' ,rfidno 'rfid_no' 
   FROM tbl_HRInterviewMasternew a,tbl_HRstaffnew b left join tblstaffRFIDentry c on b.STAFF_ID= c.staff_id and b.acadmic_year=c.acadmic_year
   where  a.Id=b.Staff_ID and  isnull(iscancelled,0)!=1 and a.Id not in(select id from tbl_HRresignation) and b.acadmic_year={1} and
b.department='{0}'
and  b.STAFF_ID not in (select staff_id from tblstaffRFIDentry  where rfid_no is not null ) order by  b.staff_id




--select distinct a.department 'group',designation, a.name 'name' ,a.staff_id 'staffid',b.rfid_no rfid_no from tbl_hrstaffnew a, tblstaffRFIDentry b
 --where a.department='{0}' and   a.STAFF_ID= b.staff_id  and   isnull(iscancelled,0)!=1 and  a.acadmic_year={1}
 --and  a.STAFF_ID not in(select staff_id from tblstaffRFIDentry  where staff_id is not null) order by  a.staff_id
", group, Convert.ToInt32(HttpContext.Current.Session["Year"]));
                }
                else
                {

                    selectstatment = string.Format(@"
SELECT distinct b.department 'group',designation,b.name 'name' ,b.staff_id 'staffid' ,rfidno 'rfid_no' 
   FROM tbl_HRInterviewMasternew a,tbl_HRstaffnew b left join tblstaffRFIDentry c on b.STAFF_ID= c.staff_id and b.acadmic_year=c.acadmic_year
   where  a.Id=b.Staff_ID and  isnull(iscancelled,0)!=1 and a.Id not in(select id from tbl_HRresignation) and b.acadmic_year={1} and
b.department='{0}'
and  b.STAFF_ID in (select staff_id from tblstaffRFIDentry  where rfid_no is not null ) order by  b.staff_id



--select distinct a.department 'group',designation, a.name 'name' ,a.staff_id 'staffid',b.rfid_no rfid_no from tbl_hrstaffnew a, tblstaffRFIDentry b
 --where a.department='{0}' and   a.STAFF_ID= b.staff_id  and   isnull(iscancelled,0)!=1 and
 --a.STAFF_ID  in(select staff_id from tblstaffRFIDentry where rfid_no is not null) and a.acadmic_year={1} order by  a.staff_id
", group, Convert.ToInt32(HttpContext.Current.Session["Year"]));
                }

            }

            DataTable dtdetails = operation.GetTable4Command(selectstatment);

            if (dtdetails.Rows.Count > 0)
            {
                foreach (DataRow row in dtdetails.Rows)
                {

                    BusinessEntities business = new BusinessEntities();

                    business.Name = Convert.ToString(row["group"]);
                    business.StudentCode = Convert.ToString(row["name"]);
                    business.Author = Convert.ToString(row["staffid"]);
                    business.Destination = Convert.ToString(row["designation"]);

                    business.BankName = Convert.ToString(row["rfid_no"]).ToUpper() == "NULL" ? "" : Convert.ToString(row["rfid_no"]).ToUpper();

                    business.Remark1 = "";

                    ilist.Add(business);
                }
            }
        }
        catch (Exception es)
        {

        }
        return ilist;
    }

    [WebMethod]
    public static List<BusinessEntities> fngetgropdetailsold(string group, string radio)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();
        try
        {
            //coding by moti
            string selectstatment = "", StrResult = "";
            if (group == "YYY")
            {
                if (radio == "1")
                {
                    selectstatment = string.Format(@"select distinct department 'group',designation,name 'name' ,staff_id 'staffid' ,rfidno 'rfid_no'
from tbl_hrstaffnew where   rfidno is  null  and  isnull(iscancelled,0)!=1 and acadmic_year={0}
and STAFF_ID not in(select staff_id from tblstaffRFIDentry  where rfid_no is not null ) order by  staff_id", Convert.ToInt32(HttpContext.Current.Session["Year"]));
                }
                else
                {

                    selectstatment = string.Format(@"select distinct a.department 'group',designation,a.name 'name' ,a.staff_id 'staffid' ,b.rfid_no 'rfid_no'
from tbl_hrstaffnew a,tblstaffRFIDentry b where  a.STAFF_ID= b.staff_id  and  isnull(iscancelled,0)!=1 and a.acadmic_year={0}  
and  a.STAFF_ID in (select staff_id from tblstaffRFIDentry  where rfid_no is not null ) order by  a.staff_id", Convert.ToInt32(HttpContext.Current.Session["Year"]));
                }
            }
            else
            {
                if (radio == "1")
                {
                    selectstatment = string.Format(@"select distinct a.department 'group',designation, a.name 'name' ,a.staff_id 'staffid',b.rfid_no rfid_no from tbl_hrstaffnew a, tblstaffRFIDentry b
 where a.department='{0}' and   a.STAFF_ID= b.staff_id  and   isnull(iscancelled,0)!=1 and  a.acadmic_year={1}
 and  a.STAFF_ID not in(select staff_id from tblstaffRFIDentry  where staff_id is not null) order by  a.staff_id", group, Convert.ToInt32(HttpContext.Current.Session["Year"]));
                }
                else
                {

                    selectstatment = string.Format(@"select distinct a.department 'group',designation, a.name 'name' ,a.staff_id 'staffid',b.rfid_no rfid_no from tbl_hrstaffnew a, tblstaffRFIDentry b
 where a.department='{0}' and   a.STAFF_ID= b.staff_id  and   isnull(iscancelled,0)!=1 and
 a.STAFF_ID  in(select staff_id from tblstaffRFIDentry where rfid_no is not null) and a.acadmic_year={1} order by  a.staff_id", group, Convert.ToInt32(HttpContext.Current.Session["Year"]));
                }

            }

            DataTable dtdetails = operation.GetTable4Command(selectstatment);

            if (dtdetails.Rows.Count > 0)
            {
                foreach (DataRow row in dtdetails.Rows)
                {

                    BusinessEntities business = new BusinessEntities();

                    business.Name = Convert.ToString(row["group"]);
                    business.StudentCode = Convert.ToString(row["name"]);
                    business.Author = Convert.ToString(row["staffid"]);
                    business.Destination = Convert.ToString(row["designation"]);

                    business.BankName = Convert.ToString(row["rfid_no"]).ToUpper() == "NULL" ? "" : Convert.ToString(row["rfid_no"]).ToUpper();

                    business.Remark1 = "";

                    ilist.Add(business);
                }
            }
        }
        catch (Exception es)
        {

        }
        return ilist;
    }


    [WebMethod]
    public static string InsertupdatestaffDetails(List<string> ilist)
    {
        string strResult = "", insertstatement = "";

        OperationClass operationclass = new OperationClass();
        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            operationclass.AcadmicYear();

        try
        {
            if (Convert.ToInt32(ilist[5]) == 1)
            {
                insertstatement = string.Format(@"if not exists (select distinct rfid_no from tblstaffRFIDentry where rfid_no='{4}')begin 
insert into tblstaffRFIDentry(group_name,member_name,rfid_no,Acadmic_year,Created_on,Created_by,staff_id) values
                             ('{2}','{1}','{4}',{6},Getdate(),{7},{3}) select 1 end else begin select 2 end",
                                            ilist[0], ilist[1], ilist[2], ilist[3], ilist[4], ilist[5],
                            Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(HttpContext.Current.Session["UserID"]));
                strResult = operationclass.ExecuteScalar4Command(insertstatement);
                if (strResult == "1")
                {
                    operationclass.ExecuteScalar4Command(string.Format(@"update tbl_hrstaffnew set  rfidno =ltrim(rtrim('{0}')) where staff_id={1}", ilist[4], ilist[3]));
                    operationclass.ExecuteScalar4Command(string.Format(@"update tbl_hrstaffnew set  rfid_no =ltrim(rtrim('{0}')) where staff_id={1}", ilist[4], ilist[3]));
                    operationclass.ExecuteScalar4Command(string.Format(@"update tblregistration set  rfid_no =ltrim(rtrim('{0}')),userid='{1}' where staff_id={1}", ilist[4], ilist[3]));
                }


            }
            else if (Convert.ToInt32(ilist[5]) == 2)
            {
                insertstatement = string.Format(@"if  exists(select distinct staff_id from tblstaffRFIDentry where staff_id='{3}') begin update tblstaffRFIDentry set
group_name='{0}',member_name='{1}',rfid_no='{2}',Acadmic_year={4},Created_on=Getdate(),Created_by={5}
where staff_id='{3}'
select 3 end else begin select 50 end", ilist[2], ilist[1], ilist[4], ilist[3],
                            Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(HttpContext.Current.Session["UserID"]));
                strResult = operationclass.ExecuteScalar4Command(insertstatement);
                if (strResult == "3")
                {
                    operationclass.ExecuteScalar4Command(string.Format(@"update tbl_hrstaffnew set  rfidno =ltrim(rtrim('{0}')) where staff_id={1}", ilist[4], ilist[3]));
                    operationclass.ExecuteScalar4Command(string.Format(@"update tbl_hrstaffnew set  rfid_no =ltrim(rtrim('{0}')) where staff_id={1}", ilist[4], ilist[3]));
                    operationclass.ExecuteScalar4Command(string.Format(@"update tblregistration set  rfid_no =ltrim(rtrim('{0}')),userid='{1}'  where staff_id={1}", ilist[4], ilist[3]));
                }

            }
            strResult = operationclass.ExecuteScalar4Command(insertstatement);
        }
        catch (Exception es)
        {

        }
        return strResult;
    }

    [WebMethod]
    public static string fngetgrop()
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        string strre = "";
        try
        {
            string selectstatment = string.Format(@"select distinct  Department,Departmentcode from tbl_departmentmaster");

            DataTable dt = opration.GetTable4Command(selectstatment);
            strre = opration.ConvertDataTableTojSonString(dt);

        }
        catch (Exception)
        {
        }
        return strre;
    }
}