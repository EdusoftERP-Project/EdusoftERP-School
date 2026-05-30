using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Web.Services;

public partial class Library_AuthorMaster : System.Web.UI.Page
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
    public static string Insertupdate(string Name, string Enquiry_Id, string Radioval, string Mobile, string Enquiryfor)
    {
        string strResult = "",statement="";
        OperationClass operation = new OperationClass();

        if (Radioval == "1")
        {
            statement = string.Format(@"if not exists (Select * from tbl_AdmissionEnquiry where Name='{0}')begin insert into tbl_AdmissionEnquiry
(Name,ContactNo,Enquiry_For,CreatedOn,CreatedBy) values ('{0}','{1}','{2}',getDate(),'{3}') select 100 end else begin select -100 end", Name,Mobile,Enquiryfor, HttpContext.Current.Session["UserID"]);
        }
        else
        {
            statement = string.Format(@"if exists (Select * from tbl_AdmissionEnquiry where ID='{2}')begin update tbl_AdmissionEnquiry set 
Author='{0}',ModifiedON=getDate(),ModifiedBy='{1}' where ID='{2}' select 200 end else begin select -200 end", Name, HttpContext.Current.Session["UserID"], Enquiry_Id);
        }
        strResult = operation.ExecuteScalar4Command(statement);
        return strResult;
    }


    [WebMethod]
    public static string GetEnquiryList()
    {
        string strResult = "", statement = "";
        OperationClass operation = new OperationClass();
        statement = string.Format(@"Select distinct Enquiry_Id,Date1,Upper(Name)Name,Enquiry_For from tbl_AdmissionEnquiry");
        DataTable dt = operation.GetTable4Command(statement);
        strResult = operation.ConvertDataTableTojSonString(dt);
        return strResult;
    }


}