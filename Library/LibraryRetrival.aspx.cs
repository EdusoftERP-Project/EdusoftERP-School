using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.Services;
using System.Data;

public partial class Library_LibraryRetrival : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["UserName"] == null)
        {
            Response.Redirect("~/frmlogin.aspx", false);
            return;
        }
    }
    [WebMethod]
    public static List<string> BookDetails(string AccessionNo)
    {
        List<string> ilist = new List<string>();
    OperationClass operation = new OperationClass();
    string selectStatement = string.Format(@"select BookCode from tblbookmaster", AccessionNo);
    DataTable dt = operation.GetTable4Command(selectStatement);
    foreach (DataRow row in dt.Rows)
    {
        ilist.Add(row["BookCode"].ToString());
    }
    return ilist;
    }


    [WebMethod]
    public static List<string> RackNo(string RackNo)
    {
        List<string> ilist = new List<string>();
        OperationClass operation = new OperationClass();
        string selectStatement = string.Format(@"select distinct Rack_Name from tblrackmaster", RackNo);
        DataTable dt = operation.GetTable4Command(selectStatement);
        foreach (DataRow row in dt.Rows)
        {
            ilist.Add(row["Rack_Name"].ToString());
        }
        return ilist;
    }

    [WebMethod]
    public static string GetStatus()
    {

        string strResult = "";
        OperationClass operation = new OperationClass();

        string selectStatement = string.Format(@"select distinct status from tblbookmaster");
        DataTable dt = operation.GetTable4Command(selectStatement);
        strResult = operation.ConvertDataTableTojSonString(dt);
       
        return strResult;
    }

    
    [WebMethod]
    public static string GetCategory()
    {
        OperationClass operation = new OperationClass();
        string strResult = "";

        string selectStatement = string.Format(@"select distinct Category_Name from tblbookcategorymaster");
        DataTable dt = operation.GetTable4Command(selectStatement);
        strResult = operation.ConvertDataTableTojSonString(dt);
        return strResult;
    }

    [WebMethod]
    public static List<string> GetTitle(string Title)
    {
        List<string> ilist = new List<string>();
        OperationClass operation = new OperationClass();
        string selectStatement = string.Format(@"select distinct BookTitle from tblbookmaster", Title);
        DataTable dt = operation.GetTable4Command(selectStatement);
        foreach (DataRow row in dt.Rows)
        {
            ilist.Add(row["BookTitle"].ToString());
        }
        return ilist;
    }
    [WebMethod]
    public static List<string> GetStudent(string Title)
    {
        List<string> ilist = new List<string>();
        OperationClass operation = new OperationClass();
        string selectStatement = string.Format(@"select distinct Student_Code from tblstudentmaster", Title);
        DataTable dt = operation.GetTable4Command(selectStatement);
        foreach (DataRow row in dt.Rows)
        {
            ilist.Add(row["Student_Code"].ToString());
        }
        return ilist;
    }
    [WebMethod]
    public static List<string> GetStaff(string Title)
    {
        List<string> ilist = new List<string>();
        OperationClass operation = new OperationClass();
        string selectStatement = string.Format(@"select distinct name,id from tbl_hrinterviewmasternew", Title);
        DataTable dt = operation.GetTable4Command(selectStatement);
        foreach (DataRow row in dt.Rows)
        {
            ilist.Add(row["name"].ToString() +"|" + row["id"].ToString());
        }
        return ilist;
    }

    [WebMethod]
    public static List<BusinessEntities> Getsearchdetails(string AccessionNo, string RackNo, string Category, string Status, string title,string StudentCode, string Staff)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();
        DataTable dtstatus;
        try {
            string Sql = "", Condition = "", selectStatement="";
            if (AccessionNo != "")
            {
                Condition = Condition + "and BookCode ='" + AccessionNo + "'";
            }
            if(RackNo !="")
            {
                Condition = Condition + "and Rack_Name ='" + RackNo + "'";
            }
            if(Category !="")
            {
                Condition = Condition + "and Category_Name ='"+Category+"'";
            }
            if (title != "")
            {
                Condition = Condition + "and BookTitle='" + title + "'";
            }
            
            if (Status != "")
            {
                Condition = Condition + "and status ='"+Status+"'";
            }

            Sql = string.Format(@"select a.BookCode,c.Rack_Name,e.booktype,b.Category_Name,a.BookTitle,a.status,a.Author
from tblbookmaster a,tblbookcategorymaster b,tblrackmaster c,tblbooktypemaster e 
where a.Book_category=b.BookCategoryID and a.RackNumber=c.BookRackID and a.Book_type=e.category_id {0}", Condition);

            DataTable dt = operation.GetTable4Command(Sql);
            if(Staff != "" || StudentCode != "")
            {
                if (Staff != "")
                {
                    Sql = string.Format(@"select a.BookCode,c.Rack_Name,e.booktype,b.Category_Name,a.BookTitle,a.status,a.Author
from tblbookmaster a,tblbookcategorymaster b,tblrackmaster c,tblbooktypemaster e 
where a.Book_category=b.BookCategoryID and a.RackNumber=c.BookRackID and a.Book_type=e.category_id 
and BookCode in (Select AccessionNo  from tbl_LibraryEntry where StaffId={0})", Staff);
                }
                if (StudentCode != "")
                {
                    Sql = string.Format(@"select a.BookCode,c.Rack_Name,e.booktype,b.Category_Name,a.BookTitle,a.status,a.Author
from tblbookmaster a,tblbookcategorymaster b,tblrackmaster c,tblbooktypemaster e 
where a.Book_category=b.BookCategoryID and a.RackNumber=c.BookRackID and a.Book_type=e.category_id
and BookCode in (Select AccessionNo  from tbl_LibraryEntry where studentcode={0})", StudentCode);
                }
                dt = operation.GetTable4Command(Sql);
            }
            if (dt.Rows.Count > 0)
            {
                HttpContext.Current.Session["dt"] = dt;
                foreach (DataRow rows in dt.Rows)
                {
                    BusinessEntities business = new BusinessEntities();

                    selectStatement = string.Format(@"if exists(Select * from tbl_LibraryEntry where AccessionNo='{0}')begin 
Select active,Upper(Borrowtype)Borrowtype,Convert(varchar(10),IssueDate,103)IssueDate,Convert(varchar(10),DueDate,103)ReturnDate,
case when Borrowtype='Student' then 1 else  2 end Type,case when Borrowtype='Student' then StudentCode else  StaffID end ID
from tbl_LibraryEntry where AccessionNo='{0}' and active=1
and id=(Select max(ID) from tbl_LibraryEntry where AccessionNo='{0}') end", Convert.ToString(rows["BookCode"]));

                    dtstatus = operation.GetTable4Command(selectStatement);

                    if (dtstatus.Rows.Count > 0)
                        business.StudentCode = "ISSUED";
                    else
                        business.StudentCode = "AVAILABLE";

                    business.Board = Convert.ToString(rows["BookCode"]);
                    business.Address = Convert.ToString(rows["Rack_Name"]);
                    business.BankName = Convert.ToString(rows["booktype"]);
                    business.Applicant = Convert.ToString(rows["Category_Name"]);
                    business.Name = Convert.ToString(rows["BookTitle"]).Trim().ToUpper();
                    business.Status = Convert.ToString(rows["status"]);
                    business.Author = Convert.ToString(rows["Author"]);
                    string CheckType = operation.ExecuteScalar4Command(string.Format(@"if exists(Select distinct isnull(Borrowtype ,'Not Assinged') from tbl_LibraryEntry where AccessionNo='{0}')
begin
Select distinct isnull(Borrowtype ,'Not Assinged') from tbl_LibraryEntry where AccessionNo='{0}'
end
else
begin
Select 'Not Assigned'
end", Convert.ToString(rows["BookCode"])));
                    //business.issue = Convert.ToString(rows["active"]);
                    business.AccountType = Convert.ToString(CheckType);

                    ilist.Add(business);
                }
            }
        }

        catch(Exception ex)
        {
        
        }
        return ilist;
    }
}