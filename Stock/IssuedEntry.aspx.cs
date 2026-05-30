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
public partial class Stock_IssuedEntry : System.Web.UI.Page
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
    public static string GetAvailavbleQuantity(string Id)
    {
        string str = string.Empty;
        string result = string.Empty;
        DataTable dt = new DataTable();
        OperationClass operation = new OperationClass();
        string str23 = string.Format(@"select sum (Quantity) as HiddenQuantity  from tblIssuedEntry where ProductName='{0}' ", Id, Convert.ToInt32(HttpContext.Current.Session["Year"]));
       DataTable d1t = operation.GetTable4Command(str23);
       string balan = d1t.Rows[0]["HiddenQuantity"].ToString();
       if (balan == "")
        {
            str = string.Format(@"select Quantity from tblPurchaseEntry where ProductName='{0}'  ", Id, Convert.ToInt32(HttpContext.Current.Session["Year"]));
        }
        // str = string.Format(@"select Quantity from tblPurchaseEntry where ProductName='{0}'", Id);
        else
        {
            str = string.Format("select Quantity-{2} as HiddenQuantity from tblPurchaseEntry where ProductName='{0}' ", Id, Convert.ToInt32(HttpContext.Current.Session["Year"]), balan);
           // str = string.Format("select Quantity from tblPurchaseEntry where ProductName='{0}' and academic_year={1} ", Id, Convert.ToInt32(HttpContext.Current.Session["Year"]));
        }
        dt = operation.GetTable4Command(str);
        result = operation.ConvertDataTableTojSonString(dt);
        return result;
    }

    [WebMethod]
    public static string InsertData(string ProductName, string Date, string IssuedTo, string Purpose, string Quantity, string Total, string Val)
    {
        string strResult = string.Empty;
        string qry = "";
        string qry1 = "";
        DateTime Date1 = DateTime.Now;
        OperationClass operation = new OperationClass();
        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            operation.AcadmicYear();

        if (Val == "1")
        {
            Date1 = DateTime.ParseExact(Date, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
            string str1 = Date1.ToString("MM/dd/yyyy");
            qry = string.Format(@"INSERT INTO tblIssuedEntry (ProductName, Date, IssuedTo,Purpose, Quantity,Created_On, Created_by,Academic_year,BalanceQuantity)
VALUES('{0}', '{1}','{2}', '{3}',{4}, GETDATE(), '{5}',{6},{7});
SELECT @@IDENTITY;",
                    ProductName,
                    str1,
                    IssuedTo,
                    Purpose,
                    Quantity,
                    Convert.ToInt32(HttpContext.Current.Session["UserId"]),
                    Convert.ToInt32(HttpContext.Current.Session["Year"]), Total
                    );
            qry1 = operation.ExecuteScalar4Command(string.Format(@"update tblPurchaseEntry set HiddenQuantity={1} where ProductName={0}", ProductName, Total));

        }

        strResult = operation.ExecuteScalar4Command(qry);
        return strResult;
    }


    [WebMethod]
    public static List<BusinessEntities> DisplayIssuedDetails()
    {
        string strResult = string.Empty;
        DataTable dt = new DataTable();
        string qry = string.Empty;
        OperationClass operation = new OperationClass();
        List<BusinessEntities> ilist = new List<BusinessEntities>();

        try
        {
            qry = string.Format(@"select c.IssuedID,c.ProductName,a.ProductType,isnull(convert(varchar,c.Date,103),'')Date,c.IssuedTo,b.Quantity as 'TotalQuantity',
c.Quantity as 'IssuedQuantity',c.BalanceQuantity as'Total'  from tblStockTypeMaster a,tblPurchaseEntry b,tblIssuedEntry c where a.Id=b.ProductName 
and b.ProductName=c.ProductName and a.Id=c.ProductName  order by c.ProductName");
        dt = operation.GetTable4Command(qry);
             decimal   c = 0,viku=0,ran=0;
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    if (i > 0)
                    {
                        if (Convert.ToString(dt.Rows[i]["ProductName"]) == Convert.ToString(dt.Rows[i - 1]["ProductName"]))
                        {
                            viku = c;
                            ran +=Convert.ToDecimal(dt.Rows[i - 1]["IssuedQuantity"]);
                        }
                        else
                        {
                            viku = 0;
                            ran = 0;
                            c = 0;
                        }
                    }
                     string a = "", b = "";
                      a=dt.Rows[i]["TotalQuantity"].ToString();
                      b = dt.Rows[i]["IssuedQuantity"].ToString();
                      if (a == "") { a="0";}
                      if (b == "") { b = "0"; }
                      c = (c + Convert.ToDecimal(a)) - Convert.ToDecimal(b);
                      c = c - viku - ran;
                      dt.Rows[i]["Total"] = c ;
                }
            
        if (dt.Rows.Count > 0)
        {
            HttpContext.Current.Session["dt"] = dt;
            int cnt = 0;
            foreach (DataRow row in dt.Rows)
            {
                cnt += 1;
                BusinessEntities bussiness = new BusinessEntities();
                bussiness.SrNo = cnt;
                bussiness.ReceiptNo = Convert.ToInt32(row["IssuedID"]);
                bussiness.Date = Convert.ToString(row["Date"]);
                bussiness.ProjectName = Convert.ToString(row["ProductType"]);
                bussiness.Name = Convert.ToString(row["IssuedTo"]);
                bussiness.BatchCode = Convert.ToString(row["TotalQuantity"]);
                bussiness.GRNumber = Convert.ToString(row["IssuedQuantity"]);
                bussiness.PaidFee = Convert.ToDecimal(row["Total"]);
                ilist.Add(bussiness);
            }
        }
    }
        //strResult = operation.ConvertDataTableTojSonString(dt);
        //return strResult;
        catch (Exception ex)
        {
            return null;
        }
        return ilist;
    }

    [WebMethod]
    public static string EditIssuedDetails3(string ID)
    {
        string strResult = string.Empty;
        DataTable dt = new DataTable();
        string qry = string.Empty;
        OperationClass operation = new OperationClass();

        string ranjeet1 = operation.ExecuteScalar4Command( string.Format(@"select ProductName  from tblIssuedEntry where  IssuedID={0}", ID));

        string ranjeet = operation.ExecuteScalar4Command(string.Format(@"select sum(Quantity) as Quantity  from tblIssuedEntry where ProductName={0}", ranjeet1));

        qry = string.Format(@"select IssuedID,a.ProductName,isnull(convert(varchar,a.Date,103),'')Date ,IssuedTo,Purpose,b.Quantity as 'TotalQuantity',a.Quantity as  'IssuedQuantity',b.HiddenQuantity,(b.Quantity-{1}+a.Quantity) as BalanceAmount  from tblIssuedEntry a,tblPurchaseEntry b where a.ProductName=b.ProductName and a.IssuedID={0}", ID, ranjeet);

        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);

        return strResult;
    }

    [WebMethod]
    public static string UpdateIssuedInfo(string ProductName, string Date, string IssuedTo, string Purpose, string Quantity, string Total, string Val, string Id)
    {
        string strResult = string.Empty;
        DataTable dt = new DataTable();
        string qry = "";
        string qry1 = "";
        DateTime Date1 = DateTime.Now;
        OperationClass operation = new OperationClass();
        if (Val == "2")
        {
            Date1 = DateTime.ParseExact(Date, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
            string str1 = Date1.ToString("MM/dd/yyyy");
            qry = string.Format(@"UPDATE tblIssuedEntry
	SET Date = '{0}', ProductName = '{1}', IssuedTo = '{2}', Purpose = '{3}', Quantity = '{4}',Modified_on = GETDATE(), Modified_by = '{5}',BalanceQuantity='{7}'
	WHERE IssuedID = {6};
	SELECT '200';", str1, ProductName, IssuedTo, Purpose, Quantity,
         Convert.ToInt32(HttpContext.Current.Session["UserID"]), Id, Total);
            qry1 = operation.ExecuteScalar4Command(string.Format(@"update tblPurchaseEntry set HiddenQuantity={1} where ProductName={0}", ProductName, Total));
            dt = operation.GetTable4Command(qry);
        }
        strResult = operation.ConvertDataTableTojSonString(dt);
        return strResult;
    }

}