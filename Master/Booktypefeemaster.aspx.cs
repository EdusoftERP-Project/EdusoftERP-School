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

public partial class Master_Bookfeemaster : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        //if (Session["UserName"] == null)
        //{
        //    Response.Redirect("~/LoginFrm.aspx", false);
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
    public static string InsertupdateBookTypeFeeDetails(List<string> ilist)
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
                insertstatement = string.Format(@"if not exists(select * from tblbooktypefeeMaster where 
lower(rtrim(ltrim(BookTypeID)))=lower(rtrim(ltrim('{2}')))and class_name='{1}' and Acadmic_year={4}) 
begin insert into tblbooktypefeeMaster(batchcode,class_name,BookTypeID,NewAmount,Acadmic_year,Created_On,Created_By )
values('{0}','{1}',{2},{3},{4},GETDATE(),upper('{5}')) select 100 end else begin select 140 end ",
ilist[0], ilist[1].Trim(), ilist[2], ilist[3], Convert.ToInt32(HttpContext.Current.Session["Year"]), HttpContext.Current.Session["UserID"]);

                strResult = operationclass.ExecuteScalar4Command(insertstatement);
            }
            else
            {

                insertstatement = string.Format(@"if not exists(select distinct isnull(b.BookTypeID,0) from tblbooktypefeeMaster a,tblfeemaster b,tbladmissionfeemaster c 
where a.Acadmic_Year=b.Acadmic_Year and  a.Acadmic_Year=c.Acadmic_Year and
a.BookTypeID={2} and a.Acadmic_Year={4} and b.BookTypeID=a.BookTypeID and a.BookTypeID=c.Book_type) 
begin
if not exists (select * from tblbooktypefeeMaster where Class_name='{1}' and Acadmic_Year={4} and 
BookTypeID='{2}' and ID!={7})
begin update tblbooktypefeeMaster set
batchcode='{0}',BookTypeID={6},newAmount={3},Acadmic_Year={4},class_name='{1}',
Modified_By= '{5}',modified_on= GETDATE()
where id={7} select 50 end else begin select 150 end end",
                ilist[0], ilist[1].Trim(), ilist[5], ilist[3],
                Convert.ToInt32(HttpContext.Current.Session["Year"]),
                HttpContext.Current.Session["UserID"], ilist[2],ilist[6]);

                strResult = operationclass.ExecuteScalar4Command(insertstatement);
            }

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

            string sql = string.Format("select distinct a.*,batch_for,batchcode,Roman_Keyword class from tblbookfeeMaster a,tblbatchmaster b,tblclassmaster c where a.class_name=c.class_name and a.batchcode=b.batchcode and lower(ltrim(rtrim(BatchCode)))=lower(ltrim(rtrim('{0}'))) and a.Acadmic_Year={1}", BatchCode, Convert.ToInt32(HttpContext.Current.Session["Year"]));
            DataTable dt = opration.GetTable4Command(sql);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();

                    bussiness.ID = Convert.ToInt32(row["ID"]);
                    //bussiness.BatchID = Convert.ToInt32(row["Batchcode"]);
                    bussiness.Remarks = Convert.ToString(row["book_type"]);
                    bussiness.strClass = Convert.ToString(row["class_name"]);
                    //bussiness.Division = Convert.ToString(row["class"]);
                    bussiness.PaidFee = Convert.ToDecimal(row["newAmount"]);
                    //bussiness.PaidFeeNEW = Convert.ToDecimal(row["renewAmount"]);
                    bussiness.BatchFor = Convert.ToString(row["Batch_for"]).ToUpper();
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
    public static List<BusinessEntities> GetExistingBookTypeFeeDetailsOnEnter(string BatchCode)
    {
        List<BusinessEntities> ilist1 = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            string sql = string.Format(@"select distinct  a.*,a.batchcode,Roman_Keyword, d.booktype 
from tblbooktypefeeMaster a,tblclassmaster c,tblbooktypemaster d where ltrim(rtrim(a.class_name))=ltrim(rtrim(c.class_name))  
and a.batchcode=c.batchcode  and  lower(ltrim(rtrim(a.batchcode)))=iif('{0}'='0',a.batchcode,'{0}')
and a.booktypeid=d.Category_id and a.Acadmic_year={1} and a.acadmic_year=d.acadmic_year
",
BatchCode, Convert.ToInt32(HttpContext.Current.Session["Year"]));

            DataTable dt = opration.GetTable4Command(sql);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();
                    bussiness.ID = Convert.ToInt32(row["ID"]);
                    bussiness.BookType = Convert.ToString(row["booktype"]);
                    bussiness.strClass = Convert.ToString(row["class_name"]);
                    bussiness.PaidFee = Convert.ToDecimal(row["newAmount"]);
                    bussiness.BatchCode = Convert.ToString(row["batchcode"]).ToUpper();
                    //bussiness.Year = Convert.ToInt32(row["Acadmic_Year"]);
                    ilist1.Add(bussiness);
                }
            }
        }
        catch (Exception ex)
        {

        }
        return ilist1;
    }

    [WebMethod]
    public static List<BusinessEntities> GetExistingotherpefeetyDetails(string ID, string batchcode)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        string sql = "";
        try
        {
            if (ID == "0")
                sql = string.Format(@"select distinct c.class_name,a.batchcode,a.booktypeid,a.id id,d.Category_Id booktypemasterid,d.booktype,newamount,renewamount
from tblbooktypefeeMaster a,tblclassmaster c,tblbooktypemaster d where a.class_name=c.class_name and c.batchcode='{1}'
and a.booktypeid=d.id and  a.batchcode=c.batchcode and 
a.Acadmic_Year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"]), batchcode);
            else
                sql = string.Format(@"select distinct c.class_name,a.batchcode,a.booktypeid,a.id id,d.Category_Id booktypemasterid,d.booktype,newamount,renewamount
from tblbooktypefeeMaster a,tblclassmaster c,tblbooktypemaster d where a.class_name=c.class_name --and c.batchcode='{2}'
and a.booktypeid=d.Category_Id and  a.batchcode=c.batchcode  and a.id={0}", ID, Convert.ToInt32(HttpContext.Current.Session["Year"]), batchcode);
            DataTable dt = opration.GetTable4Command(sql);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();
                    bussiness.ID = Convert.ToInt32(row["ID"]);
                    bussiness.num = Convert.ToInt32(row["booktypeid"]);
                    //bussiness.BatchID = Convert.ToInt32(row["Batch_ID"]);
                    bussiness.BookType = Convert.ToString(row["booktype"]);
                    bussiness.strClass = Convert.ToString(row["class_name"]);
                    bussiness.NEWAmount = Convert.ToDecimal(row["newAmount"]);
                   
                    bussiness.BatchCode = Convert.ToString(row["batchcode"]);
                    bussiness.ActivityID = Convert.ToString(row["booktypeid"]);
                    //bussiness.i = Convert.ToString(row["batchcode"]);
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
    public static List<BusinessEntities> GetBookType()
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            string selectstatment = string.Format(@"select Category_id,BookType from tblBookTypeMaster where acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"]));
            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                {
                    BusinessEntities business = new BusinessEntities();
                    business.BookType = Convert.ToString(rows["BookType"]).ToUpper();
                    business.ID = Convert.ToInt32(rows["Category_id"]);
                    ilist.Add(business);
                }
            }
        }
        catch (Exception)
        {
        }
        return ilist;
    }
    [WebMethod]
    public static string GetBookTypeARu()
    {
        string strResult = "", statement = "";
        OperationClass operation = new OperationClass();
        statement = string.Format(@"select Category_id as id,BookType from tblBookTypeMaster where acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"]));
        DataTable dt = operation.GetTable4Command(statement);
        strResult = operation.ConvertDataTableTojSonString(dt);
        return strResult;
    }
    [WebMethod]
    public static string Deletebatch(string ID, string Class_name)
    {
        string strresult = "0";
        try
        {
            OperationClass opration = new OperationClass();           
            #region //Arvind
            strresult = opration.ExecuteScalar4Command(
            string.Format(@"if not exists(	select * from tblbookfee as a left join tblbooktypefeeMaster 
as b on Book_type=Convert(nvarchar(max),BookTypeID) and a.Acadmic_Year=b.Acadmic_Year 
where Book_type=(select Convert(nvarchar(max),BookTypeID) from tblbooktypefeeMaster where id={0} and Class_name=ltrim(rtrim('{2}')))
and a.Acadmic_Year={1} and a.Class_name=ltrim(rtrim('{2}')))							
							begin
							 delete from tblbooktypefeeMaster where Class_name=ltrim(rtrim('{2}')) and id={0}
							 select 100 
							  end 
                            else 
                            begin 
                                select 50 
                            end ", ID, Convert.ToInt32(HttpContext.Current.Session["Year"]), Class_name));
            #endregion
        }
        catch (Exception ex)
        {
            return "-1";
        }
        return strresult;
    }


    [WebMethod]
    public static string InsertupdateDetailsNew(List<string> ilist)
    {
        string strResult = "";
        // string subjectcode = "";
        OperationClass operation = new OperationClass();

        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            operation.AcadmicYear();
        try
        {
            string insertstatement = "";
            if (ilist[4] == "1")
            {
                insertstatement = string.Format(@"if not exists(select * from tblbooktypefeeMaster where 
lower(rtrim(ltrim(BookTypeID)))=lower(rtrim(ltrim('{2}')))and class_name='{1}' and Acadmic_year={4}) 
begin insert into tblbooktypefeeMaster(batchcode,class_name,BookTypeID,NewAmount,Acadmic_year,Created_On,Created_By )
values('{0}','{1}',{2},{3},{4},GETDATE(),upper('{5}')) select 100 end else begin select 140 end ",
ilist[0], ilist[1].Trim(), ilist[2], ilist[3], Convert.ToInt32(HttpContext.Current.Session["Year"]), HttpContext.Current.Session["UserID"]);

                strResult = operation.ExecuteScalar4Command(insertstatement);
            }
            else
            {

                insertstatement = string.Format(@"if not exists(select distinct isnull(b.BookTypeID,0) from tblbooktypefeeMaster a,tblfeemaster b,tbladmissionfeemaster c 
where a.Acadmic_Year=b.Acadmic_Year and  a.Acadmic_Year=c.Acadmic_Year and
a.BookTypeID={2} and a.Acadmic_Year={4} and b.BookTypeID=a.BookTypeID and a.BookTypeID=c.Book_type) 
begin
if not exists (select * from tblbooktypefeeMaster where Class_name='{1}' and Acadmic_Year={4} and 
BookTypeID='{2}' and ID!={7})
begin update tblbooktypefeeMaster set
batchcode='{0}',BookTypeID={6},newAmount={3},Acadmic_Year={4},class_name='{1}',
Modified_By= '{5}',modified_on= GETDATE()
where id={7} select 50 end else begin select 150 end end",
                ilist[0], ilist[1].Trim(), ilist[5], ilist[3],
                Convert.ToInt32(HttpContext.Current.Session["Year"]),
                HttpContext.Current.Session["UserID"], ilist[2], ilist[6]);

                strResult = operation.ExecuteScalar4Command(insertstatement);
            }
        }
        catch (Exception m)
        {
            return null;
        }
        return strResult;
    }
}
