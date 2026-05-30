using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.Services;
using System.Data;

public partial class Library_LibraryRetrivalDetails : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        string AccessionNo = "";
        if (Request.QueryString["AccessionNo"] != null)
        {
            AccessionNo = Request.QueryString["AccessionNo"].ToString();
        }

        Session["AccessionNo"] = AccessionNo;
       // GetDetails(AccessionNo);
    }

    [WebMethod]
    public static string GetDetails(string AccessionNo)
    {
        string strResult = "",Condition="";
        OperationClass operation = new OperationClass();
        
        string selectstatement = string.Format(@"select a.BookCode,c.Rack_Name,e.booktype,b.Category_Name,a.BookTitle,a.status,a.Author,
d.Publication_Name,a.Edition,a.new_title,a.source,a.pages,a.bill_no,a.Bill_date,a.Rate,f.Department_Name
from tblbookmaster a,tblbookcategorymaster b,tblrackmaster c,tblbooktypemaster e,tbldepartmentmaster f,tblpublicationmaster d 
where a.Book_category=b.BookCategoryID and a.RackNumber=c.BookRackID and a.Book_type=e.category_id and a.department=f.BookDepartmentID
and a.Publication=d.BookPublicationID and a.BookCode='{0}' ", AccessionNo);

        DataTable dt = operation.GetTable4Command(selectstatement);
        strResult = operation.ConvertDataTableTojSonString(dt);

        return strResult;
    }

    [WebMethod]
    public static List<BusinessEntities> CheckAvailability(string AccessionNo)
    {
        string strResult = "", Name="";
        OperationClass operation = new OperationClass();
        List<BusinessEntities> ilist = new List<BusinessEntities>();

        string selectStatement = string.Format(@"if exists(Select * from tbl_LibraryEntry where AccessionNo='{0}')begin 
Select active,Upper(Borrowtype)Borrowtype,Convert(varchar(10),IssueDate,103)IssueDate,Convert(varchar(10),DueDate,103)ReturnDate,
case when Borrowtype='Student' then 1 else  2 end Type,case when Borrowtype='Student' then StudentCode else  StaffID end ID
from tbl_LibraryEntry where AccessionNo='{0}'
and id=(Select max(ID) from tbl_LibraryEntry where AccessionNo='{0}') end", AccessionNo);

        DataTable dt = operation.GetTable4Command(selectStatement);

        if (dt.Rows.Count > 0)
        {
            if (dt.Rows[0]["Type"].ToString() == "1")
            {
                Name = operation.ExecuteScalar4Command(string.Format(@"Select Name+' '+SurName from tblstudentmaster where Student_Code='{0}'",
                    dt.Rows[0]["ID"]));
            }
            else
            {
                Name = operation.ExecuteScalar4Command(string.Format(@"Select Name from tbl_HRInterviewMasternew where ID='{0}'",
                    dt.Rows[0]["ID"]));
            }
            foreach (DataRow rr in dt.Rows)
            {
                BusinessEntities bs = new BusinessEntities();
                bs.Status="ISSUED";
                bs.Subject = Convert.ToString(rr["Borrowtype"]);
                bs.Name = Name;
                bs.Date = Convert.ToString(rr["IssueDate"]);
                bs.Datenew = Convert.ToString(rr["ReturnDate"]);
                ilist.Add(bs);
            }
        }

        return ilist;
    }

}