using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;
using System.Globalization;
public partial class Stock_PurchaseEntry : System.Web.UI.Page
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

    [WebMethod]
    public static string GetProductName1()
    {
        string strResult = string.Empty;
        DataTable dt = new DataTable();
        string qry = string.Empty;
        OperationClass operation = new OperationClass();

        qry = string.Format(@"select distinct Id,UPPER(ProductType)as'ProductName' from tblStockTypeMaster");
        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);
        return strResult;
    }

    [WebMethod]
    public static string GetVendorName1()
    {
        string strResult = string.Empty;
        DataTable dt = new DataTable();
        string qry = string.Empty;
        OperationClass operation = new OperationClass();

        qry = string.Format(@"select distinct ID,UPPER(Vender_Name)as'Vender_Name' from tblVenderMaster");
        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);
        return strResult;
    }

    [WebMethod]
    public static string InsertData(string ProductName, string Date, string Rate, string VendorName, string Quantity, string Total, string Gst, string Val, string Invoice)
    {
        string strResult = string.Empty;
        string qry = ""; string g = "";
        DateTime Date1 = DateTime.Now;
        OperationClass operation = new OperationClass();
        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            operation.AcadmicYear();

        //decimal trate = Convert.ToDecimal(Convert.ToDecimal(Rate)*Convert.ToDecimal(Quantity));
        //decimal gst1 = Convert.ToDecimal(Convert.ToDecimal(trate) * 18/ 100);

        //string g = String.Format("{0:0.00}", gst1); 

        if (Val == "1")
        {
            Date1 = DateTime.ParseExact(Date, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
            string str1 = Date1.ToString("MM/dd/yyyy");

            qry = string.Format(@"INSERT INTO tblPurchaseEntry (ProductName, Date, VendorID,Rate, Quantity,Total,gst ,Created_On, Created_by,Academic_year,invoiceno)
VALUES('{0}', '{1}',{2}, {3},{4},{5}, '{6}', GETDATE(),{7},{8},'{9}');
SELECT @@IDENTITY;",
                    ProductName,
                    str1,
                    VendorName,
                    Rate,
                    Quantity,
                    Total,
                    Gst,
                    Convert.ToInt32(HttpContext.Current.Session["UserId"]),
                    Convert.ToInt32(HttpContext.Current.Session["Year"]),
                    Invoice
                    );
        }

        strResult = operation.ExecuteScalar4Command(qry);
        return strResult;
    }

    [WebMethod]
    public static string DisplayPurchaseDetails()
    {
        string strResult = string.Empty;
        DataTable dt = new DataTable();
        string qry = string.Empty;
        OperationClass operation = new OperationClass();

        qry = string.Format(@"select distinct c.PurchaseID,a.ProductType,b.Vender_Name, upper(isnull(invoiceno,'-')) invoiceno,c.Rate ,c.Quantity,round(total,0)as Total ,convert (varchar,c.date,103) as Date,round(gst,0) as gst from tblStockTypeMaster a,tblVenderMaster b,tblPurchaseEntry c where a.Id=c.ProductName and b.ID=c.VendorID");
        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);
        return strResult;
    }

    [WebMethod]
    public static string EditPurchaseDetails3(string ID)
    {
        string strResult = string.Empty;
        DataTable dt = new DataTable();
        string qry = string.Empty;
        OperationClass operation = new OperationClass();

        qry = string.Format(@"select PurchaseID, ProductName ,isnull(convert(varchar,Date,103),'')Date , VendorID,Rate,Quantity,Total,gst,invoiceno from tblPurchaseEntry where PurchaseID= {0}", ID);
        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);

        return strResult;
    }

    [WebMethod]
    public static string UpdatePurchaseInfo(string ProductName, string Date, string Rate, string VendorName, string Quantity, string Total, string Gst, string Val, string Id, string Invoice)
    {
        string strResult = string.Empty;
        DataTable dt = new DataTable();
        string qry = "";
        DateTime Date1 = DateTime.Now;
        OperationClass operation = new OperationClass();
        //decimal gst1 = Convert.ToDecimal(Convert.ToDecimal(Total) / 18 * 100);

        decimal gst1 = Convert.ToDecimal(Gst);//Convert.ToDecimal((Convert.ToDecimal(Total)) / (Convert.ToDecimal(Gst)) * 100);

        string g = String.Format("{0:0.00}", gst1); 
        if (Val == "2")
        {

            Date1 = DateTime.ParseExact(Date, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
            string str1 = Date1.ToString("MM/dd/yyyy");
            qry = string.Format(@"UPDATE tblPurchaseEntry
	SET Date = '{0}', ProductName = '{1}', VendorID = '{2}', Rate = '{3}', Quantity = '{4}', Total = {5} ,gst = '{6}' ,Modified_on = GETDATE(), Modified_by = '{7}',invoiceno='{9}'
	WHERE PurchaseID = {8};
	SELECT '200';", str1, ProductName, VendorName, Rate, Quantity, Total,g,
         Convert.ToInt32(HttpContext.Current.Session["UserID"]), Id,Invoice);
            dt = operation.GetTable4Command(qry);
        }

        strResult = operation.ConvertDataTableTojSonString(dt);
        return strResult;
    }

    [WebMethod]
    public static string DeletePurchaseDetails(string Purchaseid)
    {
        string strResult = string.Empty;
        string qry = string.Empty;
        OperationClass operation = new OperationClass();

        qry = string.Format(@"delete from tblPurchaseEntry  WHERE PurchaseID = {0} and academic_year={2}; 
SELECT '200';", Purchaseid, Convert.ToInt32(HttpContext.Current.Session["UserId"].ToString()), Convert.ToInt32(HttpContext.Current.Session["Year"]));
        strResult = operation.ExecuteScalar4Command(qry);

        return strResult;
    }
}