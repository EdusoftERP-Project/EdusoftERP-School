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
using System.Globalization;

public partial class Master_BookMaster : System.Web.UI.Page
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
    public static string InsertupdateBookDetails(List<string> ilist)
    {
        string strResult = "0";
        OperationClass operationclass = new OperationClass();

        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            operationclass.AcadmicYear();
        try
        {
            DateTime date = new DateTime();
            // DateTime datecheque = new DateTime();

            if (ilist[5] != "null" && ilist[5] != "" && ilist[5] != "dd/MM/yyyy" && ilist[5] != null)
            {
                date = DateTime.ParseExact(ilist[5], "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                ilist[5] = date.ToString("MM/dd/yyyy");
            }
            else
            {
                ilist[5] = null;
            }


            if (ilist[19] != "null" && ilist[19] != "" && ilist[19] != "dd/MM/yyyy" && ilist[19] != null)
            {
                date = DateTime.ParseExact(ilist[19], "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                ilist[19] = date.ToString("MM/dd/yyyy");
            }
            else
            {
                ilist[19] = null;
            }
            string insertstatement = "";
            if (ilist[11] == "1")
            {
                //BookCode
                insertstatement = string.Format(@"if not exists(select * from tblbookmaster where lower(rtrim(ltrim(BookTitle)))=lower(rtrim(ltrim('{0}'))) 
                and lower(rtrim(ltrim(Author)))=lower(rtrim(ltrim('{1}'))) and lower(rtrim(ltrim(Publication)))=lower(rtrim(ltrim('{10}')))) 
                begin insert into tblbookmaster
                (BookTitle,Author,ISBN,Category_ID,Publish_Year,DateOfArrived,Total_Price,Rate,Quanity,Issued_Quantity,Created_on,Created_by,Publication,RackNumber,servicetax,vendorname,bank,branch,chequeno,chequedate)
                values('{0}','{1}','{2}',{3},'{4}','{5}',{6},{7},{8},0,GETDATE(),'{9}','{10}','{11}',{12},'{13}','{14}','{15}','{16}','{17}')
                declare @identity varchar(3) set  @identity= @@identity update tblbookmaster set BookCode='B'+@identity
                WHERE id=@identity select 'B'+@identity end else begin select BookCode from tblbookmaster 
                where lower(rtrim(ltrim(BookTitle)))=lower(rtrim(ltrim('{0}'))) and lower(rtrim(ltrim(Author)))=lower(rtrim(ltrim('{1}'))) 
                and lower(rtrim(ltrim(Publication)))=lower(rtrim(ltrim('{10}'))) end",
                                                                                     ilist[0].ToUpper(), ilist[1].ToUpper(), ilist[2].ToUpper(), ilist[3], ilist[4], ilist[5], ilist[6], ilist[7], ilist[8], HttpContext.Current.Session["UserID"], ilist[9], ilist[13],ilist[14].ToString()==""?"0":ilist[14].ToString(),ilist[15],ilist[16],ilist[17],ilist[18],ilist[19]);

                strResult = operationclass.ExecuteScalar4Command(insertstatement);

                operationclass.ExecuteScalar4Command(string.Format(@"if not exists(select * from tblstockmaster where lower(ltrim(rtrim(BookCode)))=lower(ltrim(rtrim('{0}')))) begin
insert into tblstockmaster(
BookCode,
Stock,
Borrowed,
Purchased,
Created_on,
Created_by
)
values(
'{0}',{1},0,0,getdate(),{2}
)
end
else
begin
update tblstockmaster
set
Stock=Stock+{1},
Modified_on=getdate(),
Modified_by={2}
where lower(ltrim(rtrim(BookCode)))=lower(ltrim(rtrim('{0}')))
end", strResult, ilist[8], HttpContext.Current.Session["UserID"]));
            }
            else
            {
                insertstatement = string.Format(@"if exists(select * from tblbookmaster where lower(rtrim(ltrim(BookTitle)))=lower(rtrim(ltrim('{0}')))  and lower(rtrim(ltrim(Author)))=lower(rtrim(ltrim('{1}')))  and lower(rtrim(ltrim(Publication)))=lower(rtrim(ltrim('{10}'))) and ID={11}) begin update tblbookmaster set
                BookTitle=upper('{0}'),Author=upper('{1}'),ISBN='{2}',Category_ID={3},Publish_Year={4},DateOfArrived='{5}',Total_Price={6},Rate={7},Quanity={8},Modifed_On=getdate(),Modified_By={9},Publication='{10}',RackNumber={12},servicetax={13},vendorname='{14}',bank='{15}',branch='{16}',Chequeno={17}  where ID={11}
                select -3 end else begin select -2 end ",
                ilist[0].ToUpper(), ilist[1].ToUpper(), ilist[2].ToUpper(), ilist[3], ilist[4], ilist[5], ilist[6], ilist[7], ilist[8], HttpContext.Current.Session["UserID"], ilist[9], ilist[10], ilist[13], ilist[14], ilist[15], ilist[16], ilist[17], Convert.ToInt32(ilist[18] == "null" ? "0" : ilist[18] == "" ? "0" : ilist[18]));

                strResult = operationclass.ExecuteScalar4Command(insertstatement);

                if (strResult == "-3")
                {
                    operationclass.ExecuteScalar4Command(string.Format(@"if not exists(select * from tblstockmaster where lower(ltrim(rtrim(BookCode)))=lower(ltrim(rtrim('{0}')))) begin
insert into tblstockmaster(
BookCode,
Stock,
Borrowed,
Purchased,
modified_on,
modified_by
)
values(
'{0}',{1},0,0,getdate(),{2}
)
end
else
begin
update tblstockmaster
set
Stock={1},
Modified_on=getdate(),
Modified_by={2}
where lower(ltrim(rtrim(BookCode)))=lower(ltrim(rtrim('{0}')))
end", ilist[12], ilist[8], HttpContext.Current.Session["UserID"]));
                }
            }

        }
        catch (Exception)
        {
            return "-1"; ;
        }
        return strResult;
    }

    [WebMethod]
    public static List<BusinessEntities> GetExistingBookDetails(string ID)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            string sql = "";

            if (ID == "0")
                sql = string.Format(@"select * from tblbookmaster");
            else
                sql = string.Format("select id,bookcode,isbn,author,booktitle,category_id,publish_year,publication,total_price,rate,quanity,racknumber,convert(varchar(12),DateOfArrived,103) DateOfArrived,servicetax,vendorname,bank,branch,chequeno,convert(varchar(12),chequedate,103) chequedate from tblbookmaster where ID={0}", ID);
            DataTable dt = opration.GetTable4Command(sql);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();

                    bussiness.ID = Convert.ToInt32(row["ID"]);
                    bussiness.BookName = Convert.ToString(row["BookTitle"]).ToUpper();
                    bussiness.Author = Convert.ToString(row["Author"]).ToUpper();
                    bussiness.PublishYear = Convert.ToString(row["Publish_Year"]).ToUpper();
                    bussiness.Publication = Convert.ToString(row["Publication"]).ToUpper();
                    bussiness.Date = Convert.ToString(row["dateofarrived"]);
                    bussiness.TotalFee = Convert.ToDecimal(row["Total_Price"]);
                    bussiness.TutionFee = Convert.ToDecimal(row["Rate"]);
                    bussiness.Quantity = Convert.ToString(row["Quanity"]).ToUpper();
                    bussiness.Category = Convert.ToString(row["Category_ID"]).ToUpper();
                    bussiness.ISBN = Convert.ToString(row["ISBN"]).ToUpper();
                    bussiness.BatchCode = Convert.ToString(row["BookCode"]).ToUpper();
                    bussiness.Remarks = Convert.ToString(row["RackNumber"]).ToUpper();
                    bussiness.ServiceTax = Convert.ToString(row["servicetax"]);
                    bussiness.vendor = Convert.ToString(row["vendorname"]);
                    bussiness.BankName = Convert.ToString(row["bank"]).ToUpper();
                    bussiness.BranchName = Convert.ToString(row["branch"]).ToUpper();
                    bussiness.cheque = Convert.ToString(row["chequeno"]);
                    bussiness.ChequeDate = Convert.ToString(row["chequedate"]);
                    
                    ilist.Add(bussiness);
                    HttpContext.Current.Session["dt"] = dt;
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
    public static List<BusinessEntities> GetExistingBookOnEnter(string BookCode)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            string sql = string.Format("select *,convert(varchar(12),DateOfArrived,103) date from tblbookmaster where lower(ltrim(rtrim(BookCode))) like lower(ltrim(rtrim('{0}%')))", BookCode);
            DataTable dt = opration.GetTable4Command(sql);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();

                    bussiness.ID = Convert.ToInt32(row["ID"]);
                    bussiness.BookName = Convert.ToString(row["BookTitle"]).ToUpper();
                    bussiness.Author = Convert.ToString(row["Author"]).ToUpper();
                    bussiness.PublishYear = Convert.ToString(row["Publish_Year"]).ToUpper();
                    bussiness.Publication = Convert.ToString(row["Publication"]).ToUpper();
                    bussiness.Date = Convert.ToString(row["date"]).ToUpper();
                    bussiness.TotalFee = Convert.ToDecimal(row["Total_Price"]);
                    bussiness.TutionFee = Convert.ToDecimal(row["Rate"]);
                    bussiness.Quantity = Convert.ToString(row["Quanity"]).ToUpper();
                    bussiness.Category = Convert.ToString(row["Category_ID"]).ToUpper();
                    bussiness.ISBN = Convert.ToString(row["ISBN"]).ToUpper();
                    bussiness.BatchCode = Convert.ToString(row["BookCode"]).ToUpper();
                    bussiness.Remarks = Convert.ToString(row["RackNumber"]).ToUpper();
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
    public static string DeleteBook(string BookCode,string ID)
    {
        string strresult = "0";
        try
        {
            OperationClass opration = new OperationClass();
            strresult = opration.ExecuteScalar4Command(
            string.Format(@"if not exists(select * from tblliabrarydetails where lower(ltrim(rtrim(BookCode)))=lower(ltrim(rtrim('{0}')))) 
                            begin 
                                delete from tblbookmaster where ID={0} 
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
    public static void viewfile(string bookCode)
    
    {

        OperationClass op = new OperationClass();
        DataTable dt1 = op.GetTable4Command(string.Format(@"select  distinct bookcode,ID,booktitle,vendorname,bank,branch,Total_price,chequeno,convert(varchar,chequedate,103)
from tblbookmaster where bookcode='{0}'",bookCode));
        //HttpContext.Current.Session["dt"]=dt1;
        op.createdestroyed(dt1, "BookMaster", "Book Master", 0);

    }
    [WebMethod]
    public static void viewfile2()
    {
    //    DataTable dt = new DataTable();
    //    OperationClass operationclass = new OperationClass();
    //    string Month = "";

    //    dt = operationclass.GetTable4Command();

    //    operationclass.createTextFileMonthfee(dt, "BookMaster", "Book Master");
    }

}
