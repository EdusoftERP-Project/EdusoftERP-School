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


public partial class LIBRARY_BookMaster : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        //if (Session["UserName"] == null || Session["UserName"] == "")
        //{
        //    Response.Redirect("~/frmlogin.aspx", false);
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
    public static List<string> AccessAutoComple(string AccessionNo)
    {
        List<string> ilist = new List<string>();
        OperationClass operation = new OperationClass();
        string sql = string.Format(@"Select distinct BookCode from  tblbookmaster", AccessionNo);
        DataTable dt = operation.GetTable4Command(sql);

        foreach (DataRow row in dt.Rows)
        {
            ilist.Add(row["BookCode"].ToString());
        }

        return ilist;
    }

    [WebMethod]
    public static List<BusinessEntities> GetCategoryDetails()
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            string selectstatment = string.Format(@"select Category_Name,BookCategoryID from tblbookcategorymaster order by Category_Name");

            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();
                    bussiness.Category = Convert.ToString(rows["Category_Name"]);
                    bussiness.ID = Convert.ToInt32(rows["BookCategoryID"]);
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
    public static List<BusinessEntities> GetpublicationDetails()
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            string selectstatment = string.Format(@"select Publication_Name,BookPublicationID from tblpublicationmaster order by Publication_Name");

            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();
                    bussiness.Category = Convert.ToString(rows["Publication_Name"]);
                    bussiness.ID = Convert.ToInt32(rows["BookPublicationID"]);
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
    public static List<BusinessEntities> GetBooktypeDetails(string Category_ID, string Category_Name)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            //string selectstatment = string.Format(@"select categoryname,booktype,category_id from tblbooktypemaster order by categoryname asc");

            string selectstatment = string.Format(@"Select Category_id,Upper(BookType)BookType from tblbooktypemaster where categoryname like '%{0}%'", Category_Name.Trim().Replace("'","''"));

            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();
                    //bussiness.Address = Convert.ToString(rows["categoryname"]);
                    // bussiness.Address = Convert.ToString(rows["booktype"]);

                    bussiness.ID = Convert.ToInt32(rows["Category_id"]);
                    bussiness.Address = Convert.ToString(rows["BookType"]);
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
    public static List<BusinessEntities> GetDepartmentDetails()
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            string selectstatment = string.Format(@"select BookDepartmentID,Department_Name,Description from tbldepartmentmaster order by Department_Name asc");

            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();
                    bussiness.Category = Convert.ToString(rows["Department_Name"]);
                    bussiness.ID = Convert.ToInt32(rows["BookDepartmentID"]);
                    ilist.Add(bussiness);
                }
            }
        }
        catch (Exception ex)
        {
        }
        return ilist;
    }

    //Rack NO

    [WebMethod]
    public static List<BusinessEntities> GetrackDetails()
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            string selectstatment = string.Format(@"select BookRackID,Rack_Name from tblrackmaster order by Rack_Name");

            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();
                    bussiness.Category = Convert.ToString(rows["Rack_Name"]);
                    bussiness.ID = Convert.ToInt32(rows["BookRackID"]);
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

            //if (ilist[5] != "null" && ilist[5] != "" && ilist[5] != "dd/MM/yyyy" && ilist[5] != null)
            //{
            //    date = DateTime.ParseExact(ilist[5], "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
            //    ilist[5] = date.ToString("MM/dd/yyyy");
            //}
            //else
            //{
            //    ilist[5] = null;
            //}

            int LiMIT = Convert.ToInt32(ilist[19]);
            decimal price = Convert.ToDecimal(ilist[20])/LiMIT;


            for (int i = 1; i <= LiMIT; i++)
            {
              

                string insertstatement = "";
                if (ilist[25] == "1")
                {
                    //BookCode
                    insertstatement = string.Format(@"if not exists(select * from tblbookmaster where BookTitle='-10')
begin insert into tblbookmaster  (DateofEntry,BookTitle,Author,Book_category,Book_type,Publication,Edition,Publish_Year,
vol,pages,source,status,DateOfArrived,Department,Batchfor_Book,used_fee_book,Rate,Quanity,GST,Total_Price,bill_no,
Bill_date,RackNumber,ISBN,Created_on,Created_by,new_title)
 values('{0}','{1}','{2}',{3},'{4}','{5}','{6}','{7}','{8}','{9}','{10}','{11}','{12}','{13}','{14}','{15}','{16}','{17}','{24}','{18}','{19}','{20}',
'{21}','{22}',GETDATE(),'{23}','{25}') declare @identity varchar(10) set  @identity= @@identity 
 
 update tblbookmaster set 
 BookCode='LBM'+RIGHT('0000000'+@identity,7) WHERE id=@identity select 'LBM'+RIGHT('0000000'+@identity,7)
  end else begin select BookCode from tblbookmaster where lower(rtrim(ltrim(BookTitle)))=lower(rtrim(ltrim('{1}'))) 
  and lower(rtrim(ltrim(Author)))=lower(rtrim(ltrim('{2}'))) and lower(rtrim(ltrim(Publication)))=
  lower(rtrim(ltrim('{5}'))) end",
     ilist[1], ilist[3].ToUpper(), ilist[4].ToUpper(), ilist[5], ilist[6], ilist[7], ilist[8], ilist[9], ilist[10], ilist[11], ilist[12], ilist[13], ilist[14],
     ilist[15], ilist[16], ilist[28], ilist[18], 1, price, ilist[21], ilist[22], ilist[23], ilist[24], HttpContext.Current.Session["UserID"], ilist[26], ilist[27].ToUpper());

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
'{0}','{1}','0','{1}',getdate(),'{2}'
)
end
else
begin
update tblstockmaster
set
Stock=Stock+{1},
Purchased='{1}',
Modified_on=getdate(),
Modified_by={2}
where lower(ltrim(rtrim(BookCode)))=lower(ltrim(rtrim('{0}')))
end", strResult, ilist[19], HttpContext.Current.Session["UserID"]));
                }
                else
                {
                    insertstatement = string.Format(@"if  exists(select * from tblbookmaster where BookCode='{27}') begin update tblbookmaster set
DateofEntry='{0}',BookTitle='{1}',Author='{2}',Book_category='{3}',Book_type='{4}',Publication='{5}',Edition='{6}',Publish_Year='{7}',
vol='{8}',pages='{9}',source='{10}',status='{11}',DateOfArrived='{12}',Department='{13}',Batchfor_Book='{14}',used_fee_book='{15}',Rate='{16}'
,Quanity='{17}',GST='{24}',Total_Price='{18}',bill_no='{19}',Bill_date='{20}',RackNumber='{21}',ISBN='{22}',Modifed_On=getdate(),Modified_By={23},new_title='{26}' where ID={25}
  select -3 end else begin select -2 end",
ilist[1], ilist[3].ToUpper(), ilist[4].ToUpper(), ilist[5], ilist[6], ilist[7], ilist[8], ilist[9], ilist[10], ilist[11], ilist[12], ilist[13], ilist[14],
ilist[15], ilist[16], ilist[28], ilist[18], 1, ilist[20], ilist[21], ilist[22], ilist[23], ilist[24], HttpContext.Current.Session["UserID"], ilist[26], 
ilist[0], ilist[27].ToUpper(),ilist[2]);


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
'{0}','{1}','0','{1}',getdate(),'{2}'
)
end
else
begin
update tblstockmaster
set
Stock='{1}',
Purchased='{1}',
Modified_on=getdate(),
Modified_by='{2}'
where lower(ltrim(rtrim(BookCode)))=lower(ltrim(rtrim('{0}')))
end", ilist[2], ilist[19], HttpContext.Current.Session["UserID"]));

                }

            }
            }




       catch (Exception ex)
        {
            return "-1"; ;
        }
        if (strResult == null)
        {
            strResult = "-10";
        }
        return strResult;
    }

    [WebMethod]
    public static List<BusinessEntities> GetExistingBookDetails(string BookCode)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            

            string sql = string.Format(@"
SELECT ID, BookCode, isnull(ISBN,'') ISBN,Author, BookTitle, 
(select Book_category from tblbookmaster where BookCode = '{0}') AS 'BookCategory',
isnull(Publish_Year,'') Publish_Year, isnull(Publication,'')Publication, 
isnull(DateOfArrived,'') DateOfArrived, isnull(Total_Price,0) Total_Price, isnull(Rate,0) Rate, 
isnull(Quanity,0) Quanity, RackNumber, Created_on,Created_by,
Modified_By,Modifed_On,DateofEntry,Bill_date as Billdate,bill_no,Batchfor_Book,department,status,source,pages,vol,Edition,Book_type,GST,Used_fee_book,new_title
FROM tblbookmaster WHERE lower(ltrim(rtrim(BookCode)))=lower(ltrim(rtrim('{0}')))", BookCode);

            DataTable dt = opration.GetTable4Command(sql);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();

                    bussiness.ID = Convert.ToInt32(row["ID"]);
                    bussiness.ClassGroup = Convert.ToString(BookCode);
                    bussiness.BookName = Convert.ToString(row["BookTitle"]).ToUpper();
                    bussiness.Author = Convert.ToString(row["Author"]).ToUpper();
                    bussiness.PublishYear = Convert.ToString(row["Publish_Year"]).ToUpper();
                    bussiness.Publication = Convert.ToString(row["Publication"]).ToUpper();
                    bussiness.Date = Convert.ToString(row["DateOfArrived"]).ToUpper();
                    bussiness.TotalFee = Convert.ToDecimal(row["Total_Price"]);
                    bussiness.TutionFee = Convert.ToDecimal(row["Rate"]);
                    bussiness.Quantity = Convert.ToString(row["Quanity"]).ToUpper();
                    bussiness.Remark1 = Convert.ToString(row["RackNumber"]) == string.Empty ? "-" : Convert.ToString(row["RackNumber"]).ToUpper();
                    bussiness.Category = Convert.ToString(row["BookCategory"]).ToUpper();

                    bussiness.BankName = Convert.ToString(row["DateofEntry"]).ToUpper();
                    bussiness.BranchName = Convert.ToString(row["Billdate"]).ToUpper();
                    bussiness.DueDate = Convert.ToString(row["bill_no"]).ToUpper();
                    bussiness.ChequeDate = Convert.ToString(row["Batchfor_Book"]).ToUpper();
                    bussiness.CreatedDate = Convert.ToString(row["department"]).ToUpper();
                    bussiness.LocalAddress = Convert.ToString(row["status"]).ToUpper();
                    bussiness.NativeAddress = Convert.ToString(row["source"]).ToUpper();
                    bussiness.RailLocal = Convert.ToString(row["pages"]).ToUpper();
                    bussiness.RailNative = Convert.ToString(row["vol"]).ToUpper();
                    bussiness.Caste = Convert.ToString(row["Edition"]).ToUpper();
                    bussiness.SubCaste = Convert.ToString(row["Book_type"]).ToUpper();
                    bussiness.BirthDate = Convert.ToString(row["GST"]).ToUpper();
                    bussiness.BirthPlace = Convert.ToString(row["Used_fee_book"]).ToUpper();
                    bussiness.Gender = Convert.ToString(row["new_title"]).ToUpper();
                    

                    bussiness.ISBN = Convert.ToString(row["ISBN"]).ToUpper();
                    bussiness.BatchCode = Convert.ToString(row["BookCode"]).ToUpper();
                    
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
        catch (Exception ex)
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
                                delete from tblbookmaster where BookCode='{0}' 
                                select 100 
                            end 
                            else 
                            begin 
                                select 50 
                            end ", ID));
        }
        catch (Exception ex)
        {
            return "-1";
        }
        return strresult;
    }

    [WebMethod]
    public static List<BusinessEntities> getAllBooks(string Title, string Code, string Dept, string Pub)
    {
        string result = string.Empty;
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        string condition = "";
        try
        {
            OperationClass operation = new OperationClass();

            if (Title.ToUpper() != "YYY")
            {
                condition += " and a.BookTitle='"+Title+"' ";
            }
            if (Code.ToUpper() != "YYY")
            {
                condition += " and a.BookCode='" + Code + "' ";
            }
            if (Dept.ToUpper() != "YYY")
            {
                condition += " and a.Department='" + Dept+ "' ";
            }
            if (Pub.ToUpper() != "YYY")
            {
                condition += " and a.Publication='" + Pub + "' ";
            }

            string sql = string.Format(@"SELECT a.BookCode, a.RackNumber, a.BookTitle, ISNULL(a.Author, '-') as 'Author', ISNULL(b.Category_Name, '-') as 'Category_Name',
c.Publication_Name as 'Publication', ISNULL(a.Quanity, 0) as 'Quanity' FROM tblbookmaster a, tblbookcategorymaster b,tblpublicationmaster c 
WHERE a.Book_category = b.BookCategoryID and a.Publication=c.bookpublicationid {0} ORDER BY a.Book_category, A.Publication;",condition);

            DataTable dt = operation.GetTable4Command(sql);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities business = new BusinessEntities();

                    business.BatchCode = Convert.ToString(row["BookCode"]);
                    business.Remark1 = Convert.ToString(row["RackNumber"]) == string.Empty ? "-" : Convert.ToString(row["RackNumber"]);
                    business.BookName = Convert.ToString(row["BookTitle"]);
                    business.Author = Convert.ToString(row["Author"]);
                    business.Category = Convert.ToString(row["Category_Name"]) == "null" ? "-" : Convert.ToString(row["Category_Name"]) == "-" ? "-" : Convert.ToString(row["Category_Name"]);
                    business.Publication = Convert.ToString(row["Publication"]);
                    business.Quantity = Convert.ToString(row["Quanity"]);

                    ilist.Add(business);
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
    public static List<BusinessEntities> GetBookByAccession(string Accession)
    {
        string result = string.Empty;
        OperationClass operation = new OperationClass();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        try
        {
            string sql = string.Format(@"SELECT a.BookCode, a.RackNumber, a.BookTitle, ISNULL(a.Author, '-') as 'Author', ISNULL(b.Category_Name, '-') as 'Category_Name',
c.Publication_Name as 'Publication', ISNULL(a.Quanity, 0) as 'Quanity' FROM tblbookmaster a, tblbookcategorymaster b,tblpublicationmaster c 
WHERE  a.Book_category = b.BookCategoryID and a.Publication=c.bookpublicationid and a.BookCode LIKE '%{0}%'", Accession);
            DataTable dt = operation.GetTable4Command(sql);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities business = new BusinessEntities();

                    business.BatchCode = Convert.ToString(row["BookCode"]);
                    business.Remark1 = Convert.ToString(row["RackNumber"]) == string.Empty ? "-" : Convert.ToString(row["RackNumber"]);
                    business.BookName = Convert.ToString(row["BookTitle"]);
                    business.Author = Convert.ToString(row["Author"]);
                    business.Category = Convert.ToString(row["Category_Name"]) == "null" ? "-" : Convert.ToString(row["Category_Name"]) == "-" ? "-" : Convert.ToString(row["Category_Name"]);
                    business.Publication = Convert.ToString(row["Publication"]);
                    business.Quantity = Convert.ToString(row["Quanity"]);

                    ilist.Add(business);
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
    public static List<BusinessEntities> GetBookByName(string bkName)
    {
        string result = string.Empty;
        OperationClass operation = new OperationClass();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        try
        {
            string sql = string.Format(@"SELECT a.BookCode, a.RackNumber, a.BookTitle, ISNULL(a.Author, '-') as 'Author', ISNULL(b.Category_Name, '-') as 'Category_Name',
c.Publication_Name as 'Publication', ISNULL(a.Quanity, 0) as 'Quanity' FROM tblbookmaster a, tblbookcategorymaster b ,tblpublicationmaster c 
WHERE  a.Book_category = b.BookCategoryID and a.Publication=c.bookpublicationid and a.BookTitle LIKE '%{0}%'", bkName);
            DataTable dt = operation.GetTable4Command(sql);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities business = new BusinessEntities();

                    business.BatchCode = Convert.ToString(row["BookCode"]);
                    business.Remark1 = Convert.ToString(row["RackNumber"]) == string.Empty ? "-" : Convert.ToString(row["RackNumber"]);
                    business.BookName = Convert.ToString(row["BookTitle"]);
                    business.Author = Convert.ToString(row["Author"]);
                    business.Category = Convert.ToString(row["Category_Name"]) == "null" ? "-" : Convert.ToString(row["Category_Name"]) == "-" ? "-" : Convert.ToString(row["Category_Name"]);
                    business.Publication = Convert.ToString(row["Publication"]);
                    business.Quantity = Convert.ToString(row["Quanity"]);

                    ilist.Add(business);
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
    public static string GetBooksOnRack(string RackNo)
    {
        string strResult = "";
        OperationClass operation = new OperationClass();

        DataTable dt = operation.GetTable4Command(string.Format(@"Select (Select maximum_books from tblrackmaster where BookRackID='{0}')-count(*)AvailbleSpace
from tblbookmaster where RackNumber='{0}' ", RackNo));

        strResult = operation.ConvertDataTableTojSonString(dt);
        return strResult;
    }


}