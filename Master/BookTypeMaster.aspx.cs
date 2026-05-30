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

public partial class Master_othermaster : System.Web.UI.Page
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
    public static string InsertupdateOtherFeeDetails(List<string> ilist)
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
                insertstatement = string.Format(@"if not exists(select * from tblBookTypeMaster where 
lower(rtrim(ltrim(BookType)))=lower(rtrim(ltrim('{0}'))))
begin insert into tblBookTypeMaster(BookType,Created_By,Created_On, acadmic_year) values('{0}',{2},GETDATE(),{1}) 
select 100 end else begin select 333 end ", ilist[0].ToUpper(), Convert.ToInt32(HttpContext.Current.Session["Year"]), HttpContext.Current.Session["UserID"]);
            }
            else
            {
                insertstatement = string.Format(@"if not exists(select distinct BookTypeID from tblbooktypefeeMaster a,tblBookTypeMaster b where b.Category_id={3}
and b.Category_id=a.BookTypeID) 
begin update tblBookTypeMaster set BookType=upper('{0}'),Modified_By= '{2}',modified_on= GETDATE(), acadmic_year={1}
where category_id={3} select 50 end else begin select 150 end ",
   ilist[0].ToUpper(), Convert.ToInt32(HttpContext.Current.Session["Year"]), HttpContext.Current.Session["UserID"], ilist[2]);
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
    public static List<BusinessEntities> GetExistingotherDetails(string ID)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            string sql = string.Format(@"select ID,BookType from tblBookTypeMaster 
where ID={0} and Acadmic_Year={1}", ID, Convert.ToInt32(HttpContext.Current.Session["Year"]));
            DataTable dt = opration.GetTable4Command(sql);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();
                    bussiness.ID = Convert.ToInt32(row["ID"]);
                    bussiness.UniformType = Convert.ToString(row["BookType"]);                 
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
    public static List<BusinessEntities> GetExistingOtherDetailsOnEnter(string Type)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            string sql = string.Format(@"select ID,BookType from tblBookTypeMaster where 
lower(ltrim(rtrim(BookType))) like lower(ltrim(rtrim('%{0}%'))) and Acadmic_Year={1}", Type,
 Convert.ToInt32(HttpContext.Current.Session["Year"]));
            DataTable dt = opration.GetTable4Command(sql);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();
                    bussiness.UniformType = Convert.ToString(row["BookType"]);
                    bussiness.ID = Convert.ToInt32(row["ID"]);         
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
    public static string Deletebatch(string ID)
    {
        string strresult = "0";
        try
        {
            OperationClass opration = new OperationClass();
            #region //old
            //strresult = opration.ExecuteScalar4Command(
            //string.Format(@"if exists(select * from tblBookTypeMaster where id={0}) 
            //                begin 
            //                    delete from tblBookTypeMaster where id={0}
            //                    select 100 
            //                end 
            //                else 
            //                begin 
            //                    select 50 
            //                end ", ID));
            #endregion
            #region //Arvind
            strresult = opration.ExecuteScalar4Command(
            string.Format(@"if not exists(select * from tblbookfee as a left join tblBookTypeMaster 
as b on Book_type=Convert(nvarchar(max),category_id) and a.Acadmic_Year=b.Acadmic_Year 
where category_id={0}
and a.Acadmic_Year={1}) 
                            begin 
                                delete from tblBookTypeMaster where category_id={0}
                                select 100 
                            end 
                            else 
                            begin 
                                select 50 
                            end ", ID, Convert.ToInt32(HttpContext.Current.Session["Year"])));
            #endregion
        }
        catch (Exception)
        {
            return "-1";
        }
        return strresult;
    }


    [WebMethod]
    public static List<BusinessEntities> GetExistingotherpefeetyDetails(string ID)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            string sql = string.Format(@"select ID,BookType from tblBookTypeMaster where Acadmic_Year={1} and id={0}", 
                ID, Convert.ToInt32(HttpContext.Current.Session["Year"]));
            DataTable dt = opration.GetTable4Command(sql);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();
                    bussiness.UniformType = Convert.ToString(row["BookType"]);
                    bussiness.ID = Convert.ToInt32(row["ID"]);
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
    public static List<BusinessEntities> GetExistingBatchDetails(string ID)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        string sql = "";
        try
        {
            if (ID == "0")
//                sql = string.Format(@"select category_id,BookType from tblBookTypeMaster order by case  
//WHEN BookType= 'AAAAA' THEN 1
//WHEN BookType= 'BOOKS' THEN 2
//WHEN BookType= 'NOTE BOOKS' THEN 3
//END " ,
//              ID, Convert.ToInt32(HttpContext.Current.Session["Year"]));

                sql = string.Format(@"select category_id,BookType from tblBookTypeMaster where acadmic_year={1} ",
              ID, Convert.ToInt32(HttpContext.Current.Session["Year"]));

            else
                sql = string.Format(@"select category_id,BookType from tblBookTypeMaster where category_id={0} and acadmic_year={1}",
                   ID, Convert.ToInt32(HttpContext.Current.Session["Year"]));

            DataTable dt = opration.GetTable4Command(sql);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();
                    bussiness.UniformType = Convert.ToString(row["BookType"]);
                    bussiness.ID = Convert.ToInt32(row["category_id"]);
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
