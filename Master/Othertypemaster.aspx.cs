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

public partial class Master_Othertypemaster : System.Web.UI.Page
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
    //insert batchdetails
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
             
            string other_type_id="";

            other_type_id = string.Format(@"select isnull(MAX (other_type_id),0) from tblothertypemaster where  acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"]));
            other_type_id = operationclass.ExecuteScalar4Command(other_type_id);
            other_type_id = Convert.ToString((Convert.ToInt32(other_type_id)+1));
            if (ilist[1] == "1")
            {
                insertstatement = string.Format(@"if not exists(select * from tblothertypemaster where lower(rtrim(ltrim(Other_Type)))=lower(rtrim(ltrim('{0}')))) begin insert into tblothertypemaster
                (Other_Type,
                Created_On,Created_By,Acadmic_year,other_type_id)
                values(
                upper('{0}'),GETDATE(),upper('{2}'),{1},{3}
                ) select 100 end else begin select 333 end ",
                  ilist[0],
                  Convert.ToInt32(HttpContext.Current.Session["Year"]),
                  HttpContext.Current.Session["UserID"], other_type_id);
            }
            else
            {
                insertstatement = string.Format(@"if not exists(select distinct b.Other_Type_ID from tblothertypemaster a,tblotherfeemaster b 
where a.Acadmic_Year=b.Acadmic_Year and
a.ID={3} and b.Acadmic_Year={1} and a.ID=b.Other_Type_ID) begin update tblothertypemaster set
                Other_Type=upper('{0}'),
                Modified_By= '{2}',Modified_on= GETDATE()
                where ID={3} and acadmic_year={1} select 50 end else begin select 150 end ",
                  ilist[0],
                  Convert.ToInt32(HttpContext.Current.Session["Year"]),
                  HttpContext.Current.Session["UserID"], ilist[2]);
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
    public static List<BusinessEntities> GetExistingotherDetails()
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            string sql = string.Format("select * from tblothertypemaster where acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"]));
            DataTable dt = opration.GetTable4Command(sql);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();

                    bussiness.ID = Convert.ToInt32(row["ID"]);

                    bussiness.Remarks = Convert.ToString(row["Other_Type"]);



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
    public static List<BusinessEntities> GetExistingOtherDetailsOnEnter()
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            string sql = string.Format("select * from tblothertypemaster where acadmic_year={0} ", Convert.ToInt32(HttpContext.Current.Session["Year"]));
            DataTable dt = opration.GetTable4Command(sql);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();

                    bussiness.ID = Convert.ToInt32(row["ID"]);

                    bussiness.Remarks = Convert.ToString(row["Other_Type"]).ToUpper();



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
            //string.Format(@"if exists(select * from tblothertypemaster where id={0}) 
            //                begin 
            //                    delete from tblothertypemaster where  id={0}
            //                    select 100 
            //                end 
            //                else 
            //                begin 
            //                    select 50 
            //                end ", ID));
            #endregion //
            #region //Arvind
            strresult = opration.ExecuteScalar4Command(
            string.Format(@"if not exists(	select * from tblotherfee as a left join tblothertypemaster 
as b on Other_Fee_Type=Convert(nvarchar(max),other_type_id) and a.Acadmic_Year=b.Acadmic_Year 
where Other_Fee_Type=(select other_type_id from tblothertypemaster where id={0}) and a.Acadmic_Year={1})							
							begin
							 delete from tblothertypemaster where  id={0}
							 select 100 
							  end 
                            else 
                            begin 
                                select 50 
                            end  ", ID, Convert.ToInt32(HttpContext.Current.Session["Year"])));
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
            string sql = string.Format("select * from tblothertypemaster  where id={0} and acadmic_year={1}", ID, Convert.ToInt32(HttpContext.Current.Session["Year"]));
            DataTable dt = opration.GetTable4Command(sql);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();

                    bussiness.ID = Convert.ToInt32(row["ID"]);

                    bussiness.Remarks = Convert.ToString(row["Other_Type"]);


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
