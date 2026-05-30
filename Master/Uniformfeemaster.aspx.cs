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

public partial class Master_Uniformfeemaster : System.Web.UI.Page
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
            if (ilist[3] == "1")
            {
                insertstatement = string.Format(@"if not exists(select * from tblUniformFeeMasterNew where
                Uniform_type='{0}' and size=upper('{1}') and Acadmic_Year={3}) 
                begin insert into tblUniformFeeMasterNew
                (Uniform_type,size,NewAmount,Acadmic_Year,Created_On,Created_By)
                values('{0}','{1}',{2},{3},GETDATE(),{4}) 
                select 100 end else begin select 333 end ",
              ilist[0], ilist[1].ToUpper(), ilist[2], 
                Convert.ToInt32(HttpContext.Current.Session["Year"]),HttpContext.Current.Session["UserID"]);
            }
            else
            {
                insertstatement = string.Format(@"if not exists(select * from tblfeemaster a,tblUniformFeeMasterNew b,tbladmissionfeemaster c 
where  a.Acadmic_Year={3} and b.Uniform_type={0} and a.Uniform_type=b.Uniform_type and b.Uniform_type=c.uniform_type) 
               begin update tblUniformFeeMasterNew set 
               Size='{1}', newAmount={2},Acadmic_Year={3},Uniform_type='{0}',Modified_By= '{4}',modified_on= GETDATE()
               where ID={5} select 50 end else begin select 150 end ",
               ilist[0], ilist[1], ilist[2],Convert.ToInt32(HttpContext.Current.Session["Year"]),
               HttpContext.Current.Session["UserID"],ilist[4]);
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
    public static List<BusinessEntities> GetExistingDetails(string ID)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            string sql = "";
            if (ID == "0")
                sql = string.Format(@"select distinct a.*,d.type from tbluniformfeeMasternew a,tblUniformTypeMaster d 
                where convert(varchar,a.uniform_type)=convert(varchar,d.id) and a.Acadmic_Year={1} order by a.id",
                ID, Convert.ToInt32(HttpContext.Current.Session["Year"]));
            else
                sql = string.Format(@"select distinct a.*,d.type from tbluniformfeeMasternew a,tblUniformTypeMaster d 
                where convert(varchar,a.uniform_type)=convert(varchar,d.id) and a.Acadmic_Year={1} and  a.ID={0} ",
                ID, Convert.ToInt32(HttpContext.Current.Session["Year"]));

            DataTable dt = opration.GetTable4Command(sql);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();

                    bussiness.ID = Convert.ToInt32(row["ID"]);
                    bussiness.Name = Convert.ToString(row["Type"]).ToUpper();
                    bussiness.num = Convert.ToInt32(row["uniform_type"]);
                    bussiness.Size = Convert.ToString(row["size"]).ToUpper();
                    bussiness.NewAmount = Convert.ToDecimal(row["newAmount"]);
                    //bussiness.RenewAmount = Convert.ToDecimal(row["renewAmount"]);
                    bussiness.uniform = Convert.ToString(row["type"]).ToUpper();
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
    public static List<BusinessEntities> GetExistingOtherDetailsOnEnter(string UniformTypeID)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
//            string sql = string.Format(@"select a.*,batchcode,batch_for,Roman_Keyword class,d.type from tbluniformfeeMaster a,tblbatchmaster b,
//tblclassmaster c, tblUniformTypeMaster d
//where a.batch_id=b.batch_id and a.class_id=c.class_id and lower(ltrim(rtrim(BatchCode))) like lower(ltrim(rtrim('{0}%'))) 
//and a.uniform_type=convert(varchar,d.id) and a.Acadmic_Year={1}", BatchCode, Convert.ToInt32(HttpContext.Current.Session["Year"]));

            string sql = string.Format(@"select a.*,d.type from tbluniformfeeMasternew a,tblUniformTypeMaster d
where a.uniform_type=convert(varchar,d.id) and a.Acadmic_Year={0} and a.uniform_type={1}", 
         Convert.ToInt32(HttpContext.Current.Session["Year"]),UniformTypeID);
            DataTable dt = opration.GetTable4Command(sql);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();
                    bussiness.ID = Convert.ToInt32(row["ID"]);
                    //bussiness.BatchID = Convert.ToInt32(row["Batch_ID"]);
                    bussiness.Remarks = Convert.ToString(row["uniform_type"]);
                    //bussiness.strClass = Convert.ToString(row["class_id"]);
                    //bussiness.Division = Convert.ToString(row["class"]);
                    bussiness.PaidFee = Convert.ToDecimal(row["newAmount"]);
                    bussiness.PaidFeeNEW = Convert.ToDecimal(row["renewAmount"]);
                    //bussiness.BatchFor = Convert.ToString(row["Batch_for"]).ToUpper();
                    //bussiness.BatchCode = Convert.ToString(row["batchcode"]);
                    bussiness.size = Convert.ToString(row["size"]);
                    bussiness.Year = Convert.ToInt32(row["Acadmic_Year"]);
                    bussiness.UniformType = Convert.ToString(row["type"]);
                    bussiness.type = Convert.ToInt32(row["uniform_type"]);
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
    public static List<BusinessEntities> GetExistingotherpefeetyDetails(string ID)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            string sql = string.Format(@"select a.*, d.type  
from tbluniformfeeMasternew a,tblUniformTypeMaster d  
where a.Acadmic_Year={1} and a.id={0} and a.uniform_type=convert(varchar,d.id)",
      ID, Convert.ToInt32(HttpContext.Current.Session["Year"]));
            DataTable dt = opration.GetTable4Command(sql);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();
                    bussiness.ID = Convert.ToInt32(row["ID"]);
                    // bussiness.BatchID = Convert.ToInt32(row["Batch_ID"]);
                    bussiness.Remarks = Convert.ToString(row["uniform_type"]);
                    // bussiness.strClass = Convert.ToString(row["class_id"]);
                    // bussiness.Division = Convert.ToString(row["class"]);
                    bussiness.PaidFee = Convert.ToDecimal(row["newAmount"]);
                    bussiness.PaidFeeNEW = Convert.ToDecimal(row["renewAmount"]);
                    //bussiness.BatchFor = Convert.ToString(row["Batch_for"]).ToUpper();
                    //bussiness.BatchCode = Convert.ToString(row["batchcode"]);
                    bussiness.size = Convert.ToString(row["size"]);
                    bussiness.Year = Convert.ToInt32(row["Acadmic_Year"]);
                    bussiness.UniformType = Convert.ToString(row["type"]);
                    bussiness.type = Convert.ToInt32(row["uniform_type"]);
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
    public static string Deletebatch(string ID)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        string val = "0";
        string sql = "";
        try
        {
            if (ID == "0")
                val = "0";
            else
                sql = string.Format("delete from tblUniformFeeMasterNew where ID={0} and acadmic_year={1} select {0}", ID, Convert.ToInt32(HttpContext.Current.Session["year"]));
            val = opration.ExecuteScalar4Command(sql);
        }
        catch (Exception)
        {
        }
        return val;
    }




    [WebMethod]
    public static List<string> GetUniformType(string type)
    {
        List<string> ilist = new List<string>();
        OperationClass opration = new OperationClass();
        try
        {
            string selectstatment = string.Format(@"SELECT  distinct Type,ID FROM tblUniformTypeMaster 
            where lower(Type) like '%{0}%' ", type);
            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                    ilist.Add(Convert.ToString(rows["Type"]) + "|" + Convert.ToString(rows["ID"]));

            }

        }
        catch (Exception ex)
        {
        }
        return ilist;
    }


    [WebMethod]
    public static List<BusinessEntities> GetUniformkType()
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            string selectstatment = string.Format(@"SELECT  distinct Type,ID FROM tblUniformTypeMaster where acadmic_year={0} order by id", Convert.ToInt32(HttpContext.Current.Session["Year"]));
            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                {
                    BusinessEntities business = new BusinessEntities();
                    business.BookType = Convert.ToString(rows["Type"]).ToUpper();
                    business.ID = Convert.ToInt32(rows["ID"]);
                    ilist.Add(business);
                }
            }
        }
        catch (Exception)
        {
        }
        return ilist;
    }


}
