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

public partial class Master_StudentsRemarksForResult : System.Web.UI.Page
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
            string Ay = myCookie.Values["AC"].ToString();
            string UI = myCookie.Values["UI"].ToString();
            string Yr = myCookie.Values["Year"].ToString();
            string tr = myCookie.Values["trust"].ToString();
            string Ac = myCookie.Values["Access"].ToString();
            string sn = myCookie.Values["Sname"].ToString();
            string Name = myCookie.Values["Name"].ToString();
            string GroupID = myCookie["GroupID"].ToString();
            string GroupName = myCookie["GroupName"].ToString();



            HttpContext.Current.Session["UserName"] = UName;
            HttpContext.Current.Session["acadmicyear"] = Ay;
            HttpContext.Current.Session["Year"] = Yr;
            HttpContext.Current.Session["UserID"] = UI;
            HttpContext.Current.Session["trust"] = tr;
            HttpContext.Current.Session["Access"] = Ac;
            HttpContext.Current.Session["Sname"] = sn;
            HttpContext.Current.Session["Name"] = Name;

        }
    }


    [WebMethod]
    public static string InsertupdateRemark(List<string> ilist)
    {
        string strResult = "";
        OperationClass operationclass = new OperationClass();

        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            operationclass.AcadmicYear();
        try
        {
            string insertstatement = "";
            if (ilist[1] == "1")
            {
                insertstatement = string.Format(@"
if not exists(select * from tblStudentsRemarksForResult where lower(rtrim(ltrim(Remark)))=lower(rtrim(ltrim('{0}'))) and Acadmic_Year={1}) begin insert into tblStudentsRemarksForResult
                (Remark,Remark_Type,
                Created_On,Created_By,Acadmic_Year)
                values(
                upper('{0}'),'{3}',GETDATE(),upper('{2}'),{1}
                ) select 10 end else begin select 33 end ",
                  ilist[0],
                  Convert.ToInt32(HttpContext.Current.Session["Year"]),
                  HttpContext.Current.Session["UserID"],ilist[3]);
            }
            else
            {
                insertstatement = string.Format(@"if exists(select * from tblStudentsRemarksForResult  
                      where remarkid={2} and Acadmic_year={1}) begin update tblStudentsRemarksForResult set
                remark=upper('{0}'),
                Modified_By= '{2}',Modified_on= GETDATE()
                where remarkid={2} and acadmic_year={1} select 5 end else begin select 15 end
                ",
                  ilist[0],
                  Convert.ToInt32(HttpContext.Current.Session["Year"]), ilist[2]);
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
    public static List<BusinessEntities> GetExistingOtherDetailsOnEnter(string id)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {

            string sql = string.Format("select distinct remarkid as'ID' ,remark from tblStudentsRemarksForResult where acadmic_year={0} and remark_type='{1}'", Convert.ToInt32(HttpContext.Current.Session["Year"]),id);

            DataTable dt = opration.GetTable4Command(sql);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();

                    bussiness.ID = Convert.ToInt32(row["ID"]);

                    bussiness.Remarks = Convert.ToString(row["remark"]);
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
    public static List<BusinessEntities> GetExistingotherpefeetyDetails(string ID)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            string sql = string.Format("select  distinct remarkid as'ID' ,remark from tblStudentsRemarksForResult  where remarkid={0} and acadmic_year={1}", ID, Convert.ToInt32(HttpContext.Current.Session["Year"]));
            DataTable dt = opration.GetTable4Command(sql);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();

                    bussiness.ID = Convert.ToInt32(row["ID"]);

                    bussiness.Remarks = Convert.ToString(row["remark"]);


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