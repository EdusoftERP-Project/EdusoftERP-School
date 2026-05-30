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
using System.IO;
using System.Text;

public partial class Stock_StockReport : System.Web.UI.Page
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
    public static List<BusinessEntities> GetavailableStocks(string Id)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass op = new OperationClass();
        try
        {
            string condition = "", orderClause = "";
            DataTable dta = new DataTable();
            DateTime datestart = new DateTime();
            DateTime dateend = new DateTime();


            if (Id != "0")
            {
                condition += " and C.ID=" + Id + "";
            }

            //string date = startdate + "-" + enddate;
            //HttpContext.Current.Session["date"] = date;

//            string sql = string.Format(@"select c.ID,c.ProductType,d.quantity,quantityleft=coalesce(((select sum(Quantity) from tblPurchaseEntry a where a.ProductName=c.ID)-
//                                        (select sum(cast(Quantity as int)) from tblIssuedEntry b where b.productName=c.ID)),0) from tblStockTypeMaster c,tblPurchaseEntry d where d.productname=c.id");
//            System.Data.DataTable dt = op.GetTable4Command(sql);
            DataTable dt = op.GetTable4Command(string.Format(@"select max(c.ID)ID,max(c.ProductType)ProductType,sum(d.quantity) 'total quantity'
, '' 'issued quantity','' 'rem quantity'
from tblStockTypeMaster c,tblPurchaseEntry d 
 where d.productname=c.id and c.id=d.ProductName {0}
 group by c.ProductType
 order by c.ProductType", condition));

            for(int i=0;i<dt.Rows.Count;i++)
            {
            string pp = op.ExecuteScalar4Command(string.Format(@" select sum(quantity) from tblIssuedEntry where ProductName={0}"
                ,dt.Rows[i]["ID"]));
            if (pp == "")
            {
                pp = "0";
            }

            dt.Rows[i]["issued quantity"] = pp;

            }


            for (int i = 0; i < dt.Rows.Count; i++)
            {
                string a = dt.Rows[i]["total quantity"].ToString();
                string b = dt.Rows[i]["issued quantity"].ToString();

                string c = Convert.ToString(Convert.ToInt32(a) - Convert.ToInt32(b));
                dt.Rows[i]["rem quantity"] = c;

            }


            foreach (DataRow rows in dt.Rows)
            {

                BusinessEntities bussiness = new BusinessEntities();
                bussiness.strClass = Convert.ToString(rows["ID"]).ToUpper();
                bussiness.StationTo = Convert.ToString(rows["ProductType"]);
                bussiness.Name = Convert.ToString(rows["total quantity"]);
                bussiness.UserCount = Convert.ToInt32(rows["rem quantity"]);
                bussiness.totalbounce = Convert.ToInt32(rows["issued quantity"]);

                //if (Convert.ToInt32(rows["quantityleft"]) == 0)
                //{
                //    bussiness.UserCount = Convert.ToInt32(rows["quantity"]);
                //}
                //else { bussiness.UserCount = Convert.ToInt32(rows["quantityleft"]); }

                if (Convert.ToInt32(rows["rem quantity"])!=0)
                {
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