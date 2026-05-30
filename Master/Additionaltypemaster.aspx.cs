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

public partial class Master_Additionaltypemaster : System.Web.UI.Page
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
            if (ilist[1] == "1")
            {
                insertstatement = string.Format(@"if not exists(select * from tbladditionaltypemaster where Acadmic_Year ={1} and lower(rtrim(ltrim(Additional_Type)))=lower(rtrim(ltrim('{0}')))) begin insert into tbladditionaltypemaster
                (Additional_Type,
                Created_On,Created_By,Acadmic_Year)
                values(
                upper('{0}'),GETDATE(),upper('{2}'),{1}
                ) select 100 end else begin select 333 end ", 
                  ilist[0],
                  Convert.ToInt32(HttpContext.Current.Session["Year"]), 
                  HttpContext.Current.Session["UserID"]);
            }
            else
            {
                insertstatement = string.Format(@"if not exists(select distinct b.Additional_Type_ID from tbladditionaltypemaster a,tbladditionalfeemaster b 
where a.ID={3} and b.Acadmic_Year={1} and a.ID=b.Additional_Type_ID) begin update 
tbladditionaltypemaster set
                Additional_Type=upper('{0}'),
                Modified_By= '{1}',Modified_on= GETDATE()
                where ID={3} and Acadmic_Year={1} select 50 end else begin select 150 end ",
                  ilist[0],
                  Convert.ToInt32(HttpContext.Current.Session["Year"]),
                  HttpContext.Current.Session["UserID"],ilist[2]);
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
            string sql = string.Format("select * from tbladditionaltypemaster where Acadmic_Year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"]));
            DataTable dt = opration.GetTable4Command(sql);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();

                    bussiness.ID = Convert.ToInt32(row["ID"]);

                    bussiness.Remarks = Convert.ToString(row["Additional_Type"]);
                  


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
            string sql = string.Format("select * from tbladditionaltypemaster where Acadmic_Year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"]));
            DataTable dt = opration.GetTable4Command(sql);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();

                    bussiness.ID = Convert.ToInt32(row["ID"]);

                    bussiness.Remarks = Convert.ToString(row["Additional_Type"]).ToUpper();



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
            #region
            //strresult = opration.ExecuteScalar4Command(
            //string.Format(@"if exists(select * from tbladditionaltypemaster where id={0}) 
            //                begin 
            //                    delete from tbladditionaltypemaster where  id={0}
            //                    select 100 
            //                end 
            //                else 
            //                begin 
            //                    select 50 
            //                end ", ID));
            #endregion
            #region //Arvind
            strresult = opration.ExecuteScalar4Command(
            string.Format(@"if not exists(	select * from tbladditionfee where
							Additional_Fee_Type in (select 
							Additional_Type  collate database_default from tbladditionaltypemaster where id={0}) and Acadmic_Year={1})
							begin
							 delete from tbladditionaltypemaster where  id={0}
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
            string sql = string.Format("select * from tbladditionaltypemaster  where id={0}", ID);
            DataTable dt = opration.GetTable4Command(sql);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();

                    bussiness.ID = Convert.ToInt32(row["ID"]);

                    bussiness.Remarks = Convert.ToString(row["Additional_Type"]);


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
