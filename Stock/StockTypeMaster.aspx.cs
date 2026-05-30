using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.Services;
using System.Data;

public partial class Stock_StockTypeMaster : System.Web.UI.Page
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
	public static string NewStock(string ProductType)
	{
		string strResult = string.Empty;
		string qry = string.Empty;
		OperationClass operation = new OperationClass();

		if (ProductType != string.Empty || ProductType != "")
		{
			qry = string.Format(@"IF NOT EXISTS(SELECT Id FROM tblStockTypeMaster WHERE ProductType = '{0}')
BEGIN
	INSERT INTO tblStockTypeMaster (ProductType,Acadmic_year, Created_On, Created_By,Status)
	VALUES ('{0}', {1}, GETDATE(), {2},1);
	SELECT @@IDENTITY;
END
ELSE
BEGIN
	SELECT '-1';
END", ProductType.ToUpper(), HttpContext.Current.Session["acadmicyear"], Convert.ToInt32(HttpContext.Current.Session["UserID"].ToString()));

			strResult = operation.ExecuteScalar4Command(qry).ToString();
		}
		return strResult;
	}

	[WebMethod]
	public static string GetProductTypes()
	{
		string strResult = string.Empty;
		string qry = string.Empty;
		DataTable dt = new DataTable();
		OperationClass operation = new OperationClass();

		qry = string.Format(@"SELECT Id, ProductType, [Status] FROM tblStockTypeMaster ORDER BY ProductType;");
		dt = operation.GetTable4Command(qry);
		strResult = operation.ConvertDataTableTojSonString(dt);

		return strResult;
	}


    [WebMethod]
    public static string EditRack(string RackName)
    {
        string strResult = string.Empty;
        DataTable dt = new DataTable();
        string qry = string.Empty;
        OperationClass operation = new OperationClass();

        qry = string.Format(@"SELECT Id, ProductType, [Status] FROM tblStockTypeMaster where Id='{0}' ", RackName);
        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);

        return strResult;
    }


	[WebMethod]
	public static string DeleteProductType(string ProductId)
	{
		string strResult = string.Empty;
		string qry = string.Empty;	
		OperationClass operation = new OperationClass();

		qry = string.Format(@"delete from tblStockTypeMaster  WHERE Id = {0}; 
SELECT '200';", ProductId, Convert.ToInt32(HttpContext.Current.Session["UserId"].ToString()));
		strResult = operation.ExecuteScalar4Command(qry);

		return strResult;
	}

	[WebMethod]
	public static string UpdateProductType(string ProductType, string ProductId)
	{
		string strResult = string.Empty;
		string qry = string.Empty;
		OperationClass operation = new OperationClass();

		qry = string.Format(@"IF EXISTS(SELECT Id FROM tblStockTypeMaster WHERE ProductType = '{1}')
BEGIN
	UPDATE tblStockTypeMaster
	SET ProductType = '{1}', Modified_On = GETDATE(), Modified_By = {2}
	WHERE Id = {0};
	SELECT '200'
END
ELSE
BEGIN
	SELECT '-1';
END;", ProductId, ProductType.ToUpper(), Convert.ToInt32(HttpContext.Current.Session["UserId"].ToString()));
		strResult = operation.ExecuteScalar4Command(qry).ToString();

		return strResult;
	}

}