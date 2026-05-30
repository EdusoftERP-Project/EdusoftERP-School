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

public partial class Master_subject_master : System.Web.UI.Page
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
    public static string InsertSubject(List<string> ilist)
    {
        string strResult = "";
        OperationClass op = new OperationClass();
        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            op.AcadmicYear();
        try
        {
            string insertstatement = "";

            if (ilist[1].Trim() == "1")
            {
                insertstatement = string.Format(@"if not exists(select * from tblsubjectmaster where Acadmic_Year={1} and 
lower(rtrim(ltrim(subject_name)))=lower(rtrim(ltrim('{0}')))) begin insert into tblsubjectmaster
(subject_name,Acadmic_Year,Created_On,Created_by) values('{0}',{1},getdate(),{2})select 105 end else begin select 100 end", ilist[0].ToUpper(), Convert.ToInt32(HttpContext.Current.Session["Year"]), HttpContext.Current.Session["UserID"]);


            }
            else
                {
                    insertstatement = string.Format(@"if exists(select * from tblsubjectmaster where id='{0}' and Acadmic_Year={2})begin 
update tblsubjectmaster set subject_name='{1}',Modified_On=getdate(),Modifed_By={3} where id={0} and Acadmic_Year={2} select 450 end else begin select 550 end", ilist[2], ilist[0].ToUpper(), Convert.ToInt32(HttpContext.Current.Session["Year"]), HttpContext.Current.Session["UserID"]);
            }
            strResult = op.ExecuteScalar4Command(insertstatement);
        }
        catch (Exception ex)
        {
            return null;
        }
        return strResult;
    }

    [WebMethod]
    public static List<BusinessEntities> GetExistingDetails(string Id)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass op = new OperationClass();
        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            op.AcadmicYear();
        try
        {


            string result = "";

            result = string.Format(@"select distinct id,subject_name from tblsubjectmaster where Acadmic_Year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"]));

           //if(Id!="")
           // {
           //     result = string.Format(@"select distinct id,subject_name from tblsubjectmaster where id={0}", Id);

           // }
            DataTable dt = op.GetTable4Command(result);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    BusinessEntities bs = new BusinessEntities();
                    bs.ID = Convert.ToInt32(dr["id"]);
                    bs.Name = Convert.ToString(dr["subject_name"]).ToUpper();
                    ilist.Add(bs);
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
    public static List<BusinessEntities> UpdateExistingDetails(string Id)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass op = new OperationClass();
        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            op.AcadmicYear();
        try
        {
            string result = "";

            if (Id != "")
            {
                result = string.Format(@"select distinct id,subject_name from tblsubjectmaster where id={0} and Acadmic_Year={1}", Id,Convert.ToString(HttpContext.Current.Session["Year"]));

            }
            DataTable dt = op.GetTable4Command(result);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    BusinessEntities bs = new BusinessEntities();
                    bs.ID = Convert.ToInt32(dr["id"]);
                    bs.Name = Convert.ToString(dr["subject_name"]).ToUpper();
                    ilist.Add(bs);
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
    public static string Deletesubjectmastermoti(string ID)
    {
        string strresult = "0";
        try
        {
            OperationClass opration = new OperationClass();
            strresult = opration.ExecuteScalar4Command(string.Format(@"delete from tblsubjectmaster where  Id={0} and Acadmic_Year={1}", ID,Convert.ToString(HttpContext.Current.Session["Year"])));
        }
        catch (Exception)
        {
            return "-1";
        }
        return strresult;
    }
}
