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

public partial class Library_BookTypeMaster : System.Web.UI.Page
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
        //if (Session["Sname"] == null)
        //{
        //    Response.Redirect("~/Master/OrganisationMaster.aspx", false);
        //    return;
        //}
    }
    //  ======  Select Category name to dropdownList -------
    [WebMethod]
    public static string categoryname()
    {
        string strresult = string.Empty;
        DataTable dt=new DataTable();
        string qry=string.Empty;
        OperationClass operation = new OperationClass();

        qry = string.Format(@"select distinct BookCategoryID,UPPER(Category_Name)as'Categoryname' from tblbookcategorymaster ");
        dt = operation.GetTable4Command(qry);
        strresult = operation.ConvertDataTableTojSonString(dt);
        
        return strresult;
    }

    //=========== insert Update Book Type master========
    [WebMethod]
    public static string insertbookmaster(List<string> ilist)
    {
        string strResult = "";
        OperationClass operation = new OperationClass();

        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            operation.AcadmicYear();
        try
        {
            string insertstatement = "";
            if (ilist[3] == "1")
            {
                insertstatement = string.Format(@"if not exists (select * from tblbooktypemaster where lower(rtrim(ltrim(categoryname)))=lower(rtrim(ltrim('{0}')))and booktype='{0}') begin insert into tblbooktypemaster
                (categoryname, booktype, bookdescription, Created_on, Created_by) values ( '{0}','{1}','{2}',GETDATE(),{3}) End select 150 ", ilist[0], ilist[1], ilist[2], ilist[3], HttpContext.Current.Session["UserID"], ilist[3]);
            }
            else
            {
//                insertstatement = string.Format(@"
//if exists (select * from tblbooktypemaster where categoryname='{0}' and category_id={5})
//begin
//Update tblbooktypemaster
//SET categoryname='{0}', booktype='{1}', bookdescription='{2}', Modified_on= GETDATE(),
// Modified_by={3} where category_id={5} end select -150
//", ilist[0], ilist[1], ilist[2], Convert.ToInt32(HttpContext.Current.Session["UserID"]), ilist[3],ilist[4]);
                insertstatement = string.Format(@"
if exists (select * from tblbooktypemaster where category_id={5})
begin
Update tblbooktypemaster
SET categoryname='{0}', booktype='{1}', bookdescription='{2}', Modified_on= GETDATE(),
 Modified_by={3} where category_id={5} end select -150
", ilist[0], ilist[1], ilist[2], Convert.ToInt32(HttpContext.Current.Session["UserID"]), ilist[3], ilist[4]);
            }
            // strResult = operationclass.ExecuteScalar4Command(insertstatement);
            strResult = operation.ExecuteScalar4Command(insertstatement);
        }
        catch (Exception ex)
        {
            return null;
        }

        return strResult;
    }

    //=========================================================================================================

    [WebMethod]
    public static string ShowDataonTable()
    {
        string strResult = string.Empty;
        DataTable dt = new DataTable();
        string qry = string.Empty;
        OperationClass operation = new OperationClass();

        qry = string.Format(@"select category_id, upper(categoryname) categoryname,upper(booktype)booktype,upper(bookdescription) bookdescription from tblbooktypemaster");
        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);
        return strResult;
    }

    //==Edit
    [WebMethod]
    public static string EditBookmaster(string category_id)
    {
        string strResult = string.Empty;
        DataTable dt = new DataTable();
        string qry = string.Empty;
        OperationClass operation = new OperationClass();
        //                           categoryname  ,booktype ,bookdescription   from tblbooktypemaster
        qry = string.Format(@"select  categoryname  ,booktype ,bookdescription   from tblbooktypemaster where category_id='{0}';", category_id);
        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);

        return strResult;
    }

    //====== UPDATE INfo

    [WebMethod]
    //public static string UpdateBookinfo(string Name, string Date, string Address, string ContactNo, string Email, string purpose, string val, string Id)
    public static string UpdateBookinfo(string categoryname, string BookType, string Description ,string val)
    {
        string strResult = string.Empty;
        DataTable dt = new DataTable();
        string qry = "";
      //  DateTime Date1 = DateTime.Now;
        OperationClass operation = new OperationClass();
        if (val == "2")
        {

          //  Date1 = DateTime.ParseExact(Date, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
           // string str1 = Date1.ToString("MM/dd/yyyy");
//            qry = string.Format(@"UPDATE tblVenderMaster
//	SET Date = '{0}', Vender_Name = '{1}', Address = '{2}', Contact = '{3}', Email = '{4}', Purpose = '{5}',Modified_on = GETDATE(), Modified_by = '{6}'
//	WHERE ID = {7};
//	SELECT '200';", categoryname, BookType, Description,
//         Convert.ToInt32(HttpContext.Current.Session["UserID"]));

            qry = string.Format(@"update tblBookTypeMaster set BookType=upper('{3}'),categoryname=upper('{0}'),bookdescription=upper('{4}'),Modified_On=getdate(),
Modified_By={2} where categoryname='{0}' and BookType='{3}' and 
Acadmic_Year={1}  select 50 end else begin select 150 end ",
   categoryname, Convert.ToInt32(HttpContext.Current.Session["Year"]), HttpContext.Current.Session["UserID"], BookType, Description);
            dt = operation.GetTable4Command(qry);
        }

        strResult = operation.ConvertDataTableTojSonString(dt);
        return strResult;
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
lower(rtrim(ltrim(BookType)))=lower(rtrim(ltrim('{0}'))) and Acadmic_Year={1})
begin insert into tblBookTypeMaster(BookType,Acadmic_Year,Created_By,Created_On) values('{0}',{1},{2},GETDATE()) 
select 100 end else begin select 333 end ", ilist[0].ToUpper(), Convert.ToInt32(HttpContext.Current.Session["Year"]), HttpContext.Current.Session["UserID"]);
            }
            else
            {
                insertstatement = string.Format(@"if not exists(select distinct BookTypeID from tblbooktypefeeMaster a,tblBookTypeMaster b where a.Acadmic_Year=b.Acadmic_Year and
b.ID=1 and b.Acadmic_Year={1} and b.ID=a.BookTypeID) 
begin update tblBookTypeMaster set BookType=upper('{0}'),Acadmic_Year={1},Modified_By= '{2}',modified_on= GETDATE()
where ID={3} select 50 end else begin select 150 end ",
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
                    bussiness.Address = Convert.ToString(row["BookType"]);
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
                    bussiness.Address = Convert.ToString(row["BookType"]);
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
            strresult = opration.ExecuteScalar4Command(
            string.Format(@"if exists(select * from tblBookTypeMaster where category_id={0}) 
                            begin 
                                delete from tblBookTypeMaster where category_id={0}
                                select 100 
                            end 
                            else 
                            begin 
                                select 50 
                            end ", ID));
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
                    bussiness.Address = Convert.ToString(row["BookType"]);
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
                sql = string.Format(@"select ID,BookType from tblBookTypeMaster ",
              ID, Convert.ToInt32(HttpContext.Current.Session["Year"]));
            else
                sql = string.Format(@"select ID,BookType from tblBookTypeMaster where id={0}",
                   ID, Convert.ToInt32(HttpContext.Current.Session["Year"]));

            DataTable dt = opration.GetTable4Command(sql);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();
                    bussiness.Address = Convert.ToString(row["BookType"]);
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
}