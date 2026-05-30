using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.Services;
using System.Data;
using System.Globalization;

public partial class PaymentRegister : System.Web.UI.Page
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

    public static List<BusinessEntities> paymentdisplay(string startdate, string enddate)
    {

        OperationClass operation = new OperationClass();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        try
        {

            string condition = "", orderClause = "";
            DateTime datestart = new DateTime();
            DateTime dateend = new DateTime();
            DataTable damin = new DataTable();
            if (startdate != "" && enddate == "")
            {

                datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                startdate = datestart.ToString("MM/dd/yyyy");
                condition = condition + "   DATEDIFF(d,convert(varchar,created_on,101),'" + startdate + "')=0";
                orderClause = " order by aconvert(varchar,created_on,103) asc";
            }
            if (startdate != "" && enddate != "")
            {
                datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                startdate = datestart.ToString("MM/dd/yyyy");
                dateend = DateTime.ParseExact(enddate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                enddate = dateend.ToString("MM/dd/yyyy");
                condition = condition + "   DATEDIFF(d,convert(varchar,created_on,101),'" + startdate + "')<=0 and DATEDIFF(d,convert(varchar,created_on,101),'" + enddate + "')>=0";
                orderClause = " order by aconvert(varchar,created_on,103) asc";
            }


            int ii = 0;
            string purchase = "";
            purchase = string.Format(@"select vendorname Vendor ,total_price Amount,convert(varchar(12),DateOfArrived,103)FinalDate  from tblbookmaster where {0}", condition);
            DataTable dtt = operation.GetTable4Command(purchase);


            if (dtt.Rows.Count > 0)
            {
                foreach (DataRow row in dtt.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();


                    bussiness.Title = Convert.ToString(row["Vendor"]);

                    bussiness.Date = Convert.ToString(row["FinalDate"]);

                    bussiness.GrandTotal = Convert.ToDecimal(row["Amount"]);



                    ilist.Add(bussiness);
                }
                HttpContext.Current.Session["dt"] = dtt;
            }

        }
        catch(Exception e)
        {
            return null;
        }



        return ilist;

    }
   [WebMethod]
    public static void fileview()
    {
        OperationClass op = new OperationClass();
        DataTable datamission = (DataTable)HttpContext.Current.Session["dt"];
        op.createpurchasehtml(datamission,"PaymentRegister","Payment Register",0);

    }




}