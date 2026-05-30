using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;
using System.Globalization;

public partial class Library_Periodical_record_register_entry : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["UserName"] == null || Session["UserName"] == "")
        {
            Response.Redirect("~/frmlogin.aspx", false);
            return;
        }

    }


    [WebMethod]
    public static string DeleteBookmaster(string category_id)
    {
        string strResult = string.Empty;
        DataTable dt = new DataTable();
        string qry = string.Empty;
        OperationClass operation = new OperationClass();
        //                           categoryname  ,booktype ,bookdescription   from tblbooktypemaster
        qry = string.Format(@"delete tblperiodicalrecordregisterentry where SrNo={0}", category_id);
        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);

        return strResult;
    }

    [WebMethod]
    public static string EditBookmaster(string category_id)
    {
        string strResult = string.Empty;
        DataTable dt = new DataTable();
        string qry = string.Empty;
        OperationClass operation = new OperationClass();
        //                           categoryname  ,booktype ,bookdescription   from tblbooktypemaster
        qry = string.Format(@"select SrNo,Book_category,Priodicaly,book_title,subscription,[from],[to],publication,sources,order_No,faundation,date1,subscription1,Bill_No,amount,paid_on,magzin_type,news_letter,date2,number,date_of_receipt,librariant_initiated,remarks,racknumber,CD_facility,CD_No,journal_type from tblperiodicalrecordregisterentry where SrNo={0}", category_id);
        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);

        return strResult;
    }

    [WebMethod]
    public static string ShowDataonTable()
    {
        string strResult = string.Empty;
        DataTable dt = new DataTable();
        string qry = string.Empty;
        OperationClass operation = new OperationClass();

        qry = string.Format(@"select SrNo,Priodicaly,book_title ,Faundation   from tblperiodicalrecordregisterentry");
        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);
        return strResult;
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
    public static List<BusinessEntities> GetBooktypeDetails()
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            string selectstatment = string.Format(@"select BookCode,BookTitle from tblbookmaster order by BookTitle");

            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();
                    bussiness.Category = Convert.ToString(rows["BookTitle"]);
                    bussiness.ID = Convert.ToInt32(rows["BookCode"]);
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
    public static List<BusinessEntities> GetBookswithcategory(string BookName, string category)
    {
        OperationClass opration = new OperationClass();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
  
        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            opration.AcadmicYear();
        try
        {
            string selectstatment = string.Format(@"select BookCode,BookTitle,Author,Publication,Total_price,Rate,Quanity,
ISBN,Publish_Year,ID,Author
from tblbookmaster
where Book_category ={0}
order by BookCode",
BookName, category);

            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();
                    bussiness.Title = Convert.ToString(rows["BookCode"]).ToUpper();
                    bussiness.Author = Convert.ToString(rows["BookTitle"]).ToUpper();
                    bussiness.PublishYear = Convert.ToString(rows["Author"]).ToUpper();
                    bussiness.Remark1 = Convert.ToString(rows["Publication"]);
                    bussiness.Remark2 = Convert.ToString(rows["Rate"]);
                    bussiness.GivenDate = Convert.ToString(rows["Quanity"]);
                    ilist.Add(bussiness);
                    //ilist.Add(
                    //    Convert.ToString(rows["BookCode"]) + "  |  " +
                    //    Convert.ToString(rows["BookTitle"]).ToUpper() + "  |  " +
                    //    Convert.ToString(rows["Author"]).ToUpper() + "  |  " +
                    //    Convert.ToString(rows["Publication"]).ToUpper() + "  |  " +
                    //    Convert.ToString(rows["Rate"]).ToUpper() + "  |  " +
                    //    Convert.ToString(rows["Quanity"]).ToUpper() + "  |  " +
                    //    Convert.ToString(rows["ID"]).ToUpper());
                }
            }
        }
        catch (Exception ex)
        {
        }
        return ilist;
    }


    [WebMethod]
    public static string InsertupdateBook(List<string> ilist)
    {
        string strResult = "Error";
        OperationClass operationclass = new OperationClass();
        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            operationclass.AcadmicYear();

        try
        {
            DateTime datecheque = new DateTime();

            //if (ilist[1] != "null" && ilist[1] != "" && ilist[1] != "dd/mm/yyyy")
            //{
            //    datecheque = DateTime.ParseExact(ilist[1], "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
            //    ilist[1] = datecheque.ToString("MM/dd/yyyy");
            //}
            //else
            //{
            //    ilist[1] = null;
            //}
            //if (ilist[19] != "null" && ilist[19] != "" && ilist[19] != "dd/mm/yyyy")
            //{
            //    datecheque = DateTime.ParseExact(ilist[19], "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
            //    ilist[19] = datecheque.ToString("MM/dd/yyyy");
            //}
            //else
            //{
            //    ilist[19] = null;
            //}
            //get roll number
            // Int32 Ispending = ilist[14] == "0" ? 0 : 1;

            string insertstatement = "";
            if (ilist[27] == "1")
            {

                insertstatement = string.Format(@"if not exists(select * from  tblperiodicalrecordregisterentry where Bill_No={12})
begin
insert into tblperiodicalrecordregisterentry
  (Book_category,Priodicaly,book_title,subscription,[from],[to],publication,sources,order_No,faundation,date1,subscription1,Bill_No,amount,paid_on,magzin_type,news_letter,date2,number,date_of_receipt,librariant_initiated,remarks,racknumber,CD_facility,CD_No,journal_type,created_on,created_by,Acadmic_year)
values({0},'{1}','{2}','{3}','{4}','{5}',{6},'{7}',{8},'{9}','{10}','{11}','{12}','{13}','{14}','{15}','{16}','{17}','{18}','{19}','{20}','{21}',{22},'{23}','{24}',{25},getdate(),{27},{26})
select @@identity
end
else
begin
select -2
end
", ilist[0], ilist[1], ilist[2], ilist[3], ilist[4], ilist[5], ilist[6], ilist[7], ilist[8], ilist[9], ilist[10], ilist[11], ilist[12], ilist[13], ilist[14], ilist[15],
    ilist[16], ilist[18], ilist[19], ilist[20], ilist[21], ilist[22], ilist[23], ilist[24], ilist[25], ilist[26],
    Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(HttpContext.Current.Session["UserID"]));
            }
            else
            {
                insertstatement = string.Format(@"update tblperiodicalrecordregisterentry set Book_category={0},Priodicaly='{1}',book_title='{2}',subscription='{3}',[from]='{4}',[to]='{5}',publication='{6}',sources='{7}',order_No='{8}',faundation='{9}',date1='{10}',subscription1='{11}',Bill_No='{12}',amount='{13}',paid_on='{14}',magzin_type='{15}',news_letter='{16}',date2='{17}',number='{18}',date_of_receipt='{19}',librariant_initiated='{20}',
remarks='{21}',racknumber='{22}',CD_facility='{23}',CD_No='{24}',journal_type='{25}',modified_on=GETDATE(),modified_by={27},Acadmic_year={26} where Bill_No={12}
select -10", ilist[0], ilist[1], ilist[2], ilist[3], ilist[4], ilist[5], ilist[6], ilist[7], ilist[8], ilist[9], ilist[10], ilist[11], ilist[12], ilist[13], ilist[14], ilist[15],
    ilist[16], ilist[18], ilist[19], ilist[20], ilist[21], ilist[22], ilist[23], ilist[24], ilist[25], ilist[26],
    Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(HttpContext.Current.Session["UserID"]));

                    operationclass.ExecuteScalar4Command(insertstatement);
            }
            strResult = operationclass.ExecuteScalar4Command(insertstatement);

        }
        catch (Exception ex)
        {
            return null;
        }
        return strResult;
    }
}