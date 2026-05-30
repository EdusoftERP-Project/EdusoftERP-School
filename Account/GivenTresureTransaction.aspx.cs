using System;
using System.Collections;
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
using System.Collections.Generic;
using System.Web.Services;
using System;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.Web;
using System.Configuration;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.IO;
using System.Globalization;
using System.Text;
using System.Reflection;
using Microsoft.Office.Interop.Word;
using PdfToImage;

public partial class Account_GivenTresureTransaction : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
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
        }
    }

    //insert company details
    [WebMethod]
    public static string InsertupdateExpenditureDetails(List<string> ilist)
    {
        string strResult = "", attDate = "";

        OperationClass operationclass = new OperationClass();

        DateTime date = new DateTime();
        date = DateTime.ParseExact(ilist[1], "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
        attDate = date.ToString("MM/dd/yyyy");

        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            operationclass.AcadmicYear();
        try
        {
            string insertstatement = "";
            if (ilist[0] == "1")
            {
                insertstatement = string.Format(@"if exists(select * from tblExpenditureMaster) 
begin insert into tbltreasuretransaction 
(Date,Amount,Description,Created_On,Created_By, academic_year)
  values('{0}','{1}','{2}',getdate(),{3}, {4})
  select 100 end else begin select 150 end", attDate, ilist[2], ilist[3], HttpContext.Current.Session["UserID"], Convert.ToInt32(HttpContext.Current.Session["Year"]));
            }
            else
            {
                insertstatement = string.Format(@"if exists(select * from tbltreasuretransaction where ID={0}) 
    begin update tbltreasuretransaction  
    set Date = '{1}', Amount='{2}', Description='{3}',Modified_On= GETDATE(),
                                    Modified_By= {4}
                                    where ID={0} select 50 end else begin select 150 end ", ilist[4], attDate, ilist[2], ilist[3], HttpContext.Current.Session["UserID"]);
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
    public static string fnGetExistingReceiptDetails()
    {
        string strResult = string.Empty;
        string qry = string.Empty;
        System.Data.DataTable dt = new System.Data.DataTable();
        OperationClass operation = new OperationClass();

        qry = string.Format(@"SELECT MAX(ID)+1 as ID FROM tblpettycashtransaction;");
        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);
        return strResult;
    }

    [WebMethod]
    public static List<BusinessEntities> GetExistingExpenditureDetailsforAddtable()
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            string sql = string.Format("select ID, convert(varchar,Date,103) Date, Amount, Description from tbltreasuretransaction");
            System.Data.DataTable dt = opration.GetTable4Command(sql);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();
                    bussiness.CollgCode = Convert.ToString(row["ID"]);
                    bussiness.FatherName = Convert.ToString(row["Date"]);
                    bussiness.SurName = Convert.ToString(row["Amount"]);
                    bussiness.GRNumber = Convert.ToString(row["Description"]);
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
    public static string fnGetExistingReceiptAtferSubmit()
    {
        string strResult = string.Empty;
        string qry = string.Empty;
        System.Data.DataTable dt = new System.Data.DataTable();
        OperationClass operation = new OperationClass();

        qry = string.Format(@"SELECT MAX(ID) as ID FROM tblExpenditure_Entry;");
        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);
        return strResult;
    }

    [WebMethod]
    public static List<BusinessEntities> GetExistingExpenditureDetails(int ReceptNo)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            string sql = string.Format("select ID,convert(varchar,Date,103) Date,Amount,Description from tbltreasuretransaction where ID={0}", ReceptNo);
            System.Data.DataTable dt = opration.GetTable4Command(sql);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();
                    bussiness.CollgCode = Convert.ToString(row["ID"]);
                    bussiness.FatherName = Convert.ToString(row["Date"]);
                    bussiness.SurName = Convert.ToString(row["Amount"]);
                    bussiness.GRNumber = Convert.ToString(row["Description"]);
                    ilist.Add(bussiness);
                }
            }
        }
        catch (Exception ex)
        {
        }
        return ilist;
    }
}