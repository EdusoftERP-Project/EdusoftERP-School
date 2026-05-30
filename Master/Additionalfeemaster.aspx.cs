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

public partial class Master_Additionalfeemaster : System.Web.UI.Page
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
            if (ilist[4] == "1")
            {
                insertstatement = string.Format(@"if not exists(select * from tbladditionalfeemaster where Additional_Type_ID={2} and Acadmic_Year={4} and Batchcode='{0}' and Class_name='{1}') begin insert into tbladditionalfeemaster 
                (Batchcode,Class_name,Additional_Type_ID,Fee_Amount,Acadmic_Year,
                Created_On,Created_By )
                values('{0}','{1}','{2}',{3},{4},GETDATE(),upper('{5}')
                ) select 100 end else begin select 333 end ",
                  ilist[0], ilist[1], ilist[2].ToUpper(), ilist[3],
                  Convert.ToInt32(HttpContext.Current.Session["Year"]),
                  HttpContext.Current.Session["UserID"]);
            }
            else
            {
                insertstatement = string.Format(@"if exists(select * from tbladditionalfeemaster where ID={6}  and Acadmic_Year={4}) 
begin 
if not exists (select * from tbladditionalfeemaster where Class_name='{1}' and Acadmic_Year={4} and 
Additional_Type_ID='{2}' and ID!={6})
begin 
update tbladditionalfeemaster set
                Batchcode='{0}',Additional_Type_ID=upper('{2}'),Fee_Amount={3},Acadmic_Year={4},class_name='{1}',
                Modified_By= '{5}',modified_on= GETDATE()
                where ID={6} select 50 end else begin select 150 end end",
                  ilist[0], ilist[1], ilist[2].ToUpper(), ilist[3],
                  Convert.ToInt32(HttpContext.Current.Session["Year"]),
                  HttpContext.Current.Session["UserID"], ilist[5]);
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
    public static List<BusinessEntities> GetExistingotherDetails(string BatchCode)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            string sql = string.Format(@"select distinct a.ID, a.*,b.BatchCode,Roman_Keyword class,Additional_Type,d.id from 
tbladditionalfeemaster a,tblbatchmaster b,tblclassmaster c,tbladditionaltypemaster d where a.Additional_Type_ID=d.id 
and a.batchcode=b.batchcode and b.Acadmic_Year=c.Acadmic_year and a.Class_name=c.Class_name and lower(ltrim(rtrim(a.Batchcode)))=lower(ltrim(rtrim('{0}'))) 
and a.Acadmic_Year={1}", BatchCode, Convert.ToInt32(HttpContext.Current.Session["Year"]));
            DataTable dt = opration.GetTable4Command(sql);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();

                    bussiness.ID = Convert.ToInt32(row["ID"]);
                    //bussiness.BatchID = Convert.ToInt32(row["Batchcode"]);
                    bussiness.Remarks = Convert.ToString(row["Additional_Type"]);
                    bussiness.NO = Convert.ToInt32(row["ID"]);
                    bussiness.strClass = Convert.ToString(row["Class_name"]);
                    bussiness.Division = Convert.ToString(row["class"]);
                    bussiness.PaidFee = decimal.Round(Convert.ToDecimal(row["Fee_Amount"]), 2, MidpointRounding.AwayFromZero);

                    //bussiness.BatchFor = Convert.ToString(row["Batch_for"]).ToUpper();
                    bussiness.BatchCode = Convert.ToString(row["batchcode"]);

                    bussiness.Year = Convert.ToInt32(row["Acadmic_Year"]);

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
    public static List<BusinessEntities> GetExistingOtherDetailsOnEnter(string BatchCode)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            string sql = string.Format("select distinct a.*,Roman_Keyword,Additional_Type,d.id from tbladditionalfeemaster a,tblbatchmaster b,tblclassmaster c,tbladditionaltypemaster d where a.Additional_Type_ID=d.id and a.batchcode=b.batchcode and a.Class_name=c.Class_name and lower(ltrim(rtrim(a.BatchCode))) like lower(ltrim(rtrim('{0}%'))) and a.Acadmic_Year={1}", BatchCode, Convert.ToInt32(HttpContext.Current.Session["Year"]));
            DataTable dt = opration.GetTable4Command(sql);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();
                    bussiness.ID = Convert.ToInt32(row["ID"]);
                    //bussiness.BatchID = Convert.ToInt32(row["Batch_ID"]);
                    bussiness.Remarks = Convert.ToString(row["Additional_Type"]);
                    bussiness.NO = Convert.ToInt32(row["ID"]);
                    bussiness.strClass = Convert.ToString(row["Class_name"]);
                    //bussiness.Division = Convert.ToString(row["class"]);
                    bussiness.PaidFee = Convert.ToDecimal(row["Fee_Amount"]);

                    //bussiness.BatchFor = Convert.ToString(row["Batch_for"]).ToUpper();
                    bussiness.BatchCode = Convert.ToString(row["batchcode"]);

                    bussiness.Year = Convert.ToInt32(row["Acadmic_Year"]);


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
    public static string Deletebatch(string ID, string Class_name)
    {
        string strresult = "0";
        try
        {
            OperationClass opration = new OperationClass();
            strresult = opration.ExecuteScalar4Command(
            string.Format(@"if exists(select * from tbladditionalfeemaster where Class_name='{0}' and id={1}) 
                            begin 
                                delete from tbladditionalfeemaster where Class_name='{0}' and id={1}
                                select 100 
                            end 
                            else 
                            begin 
                                select 50 
                            end ", Class_name, ID));
        }
        catch (Exception ex)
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
            string sql = string.Format("select distinct a.*,a.batchcode,Roman_Keyword class,Additional_Type,Additional_Type_ID from tbladditionalfeemaster a,tblbatchmaster b,tblclassmaster c,tbladditionaltypemaster d where a.Additional_Type_ID=d.id and  a.Batchcode=b.Batchcode  and a.Class_name=c.Class_name and a.Acadmic_Year={1} and a.id={0}", ID, Convert.ToInt32(HttpContext.Current.Session["Year"]));
            DataTable dt = opration.GetTable4Command(sql);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();
                    bussiness.ID = Convert.ToInt32(row["ID"]);
                    //bussiness.BatchID = Convert.ToInt32(row["Batch_ID"]);
                    bussiness.Remarks = Convert.ToString(row["Additional_Type"]);
                    bussiness.strClass = Convert.ToString(row["Class_name"]);
                    //bussiness.Division = Convert.ToString(row["class"]);
                    bussiness.PaidFee = Convert.ToDecimal(row["fee_Amount"]);
                    bussiness.NO = Convert.ToInt32(row["Additional_Type_ID"]);
                    //bussiness.BatchFor = Convert.ToString(row["Batch_for"]).ToUpper();
                    bussiness.BatchCode = Convert.ToString(row["batchcode"]);
                    bussiness.Year = Convert.ToInt32(row["Acadmic_Year"]);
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
    public static List<BusinessEntities> GetAdditionalType()
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            string sql = string.Format("select * from tbladditionaltypemaster");
            DataTable dt = opration.GetTable4Command(sql);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();
                    bussiness.Class = Convert.ToInt32(row["ID"]);
                    bussiness.strClass = Convert.ToString(row["Additional_Type"]);
                    ilist.Add(bussiness);
                }
            }
        }
        catch (Exception)
        {
            return null;
        }
        return ilist;
    }

    [WebMethod]
    public static List<string> GetBatchCodeOnKeyEnter(string BatchCode)
    {
        List<string> ilist = new List<string>();
        OperationClass opration = new OperationClass();
        try
        {
            string selectstatment = string.Format(@"select id,batchCode from tbladditionalfeemaster where ltrim(rtrim(batchcode)) like '{1}%' and acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"]), BatchCode.Trim());
            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                    ilist.Add(Convert.ToString(rows["id"]) + "|" + Convert.ToString(rows["batchCode"]));

            }

        }
        catch (Exception ec)
        {
            return null;
        }
        return ilist;
    }

}
