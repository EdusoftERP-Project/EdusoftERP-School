using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Web.Services;
using System.Globalization;

public partial class Reports_PurchaseRegister : System.Web.UI.Page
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
    public static List<BusinessEntities> showdetails(string startdate, string enddate)
    {
       
         OperationClass operation = new OperationClass();
        List<BusinessEntities> ilist = new List<BusinessEntities>();

        string condition="", orderClause="";
        DateTime datestart = new DateTime();
        DateTime dateend = new DateTime();
        DataTable damin = new DataTable();
        if (startdate != "" && enddate == "")
        {

            datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
            startdate = datestart.ToString("MM/dd/yyyy");
            condition = condition + "DATEDIFF(d,convert(varchar,created_on,101),'" + startdate + "')=0";
            orderClause = " order by aconvert(varchar,created_on,103) asc";
        }
        if (startdate != "" && enddate != "")
        {
            datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
            startdate = datestart.ToString("MM/dd/yyyy");
            dateend = DateTime.ParseExact(enddate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
            enddate = dateend.ToString("MM/dd/yyyy");
            condition = condition + "   DATEDIFF(d,convert(varchar,b.created_on,101),'" + startdate + "')<=0 and DATEDIFF(d,convert(varchar,b.created_on,101),'" + enddate + "')>=0";
            orderClause = " order by aconvert(varchar,b.created_on,103) asc";
        }


        int   ii = 0;
        string purchase="";
        purchase = string.Format(@"select b.bookTitle BookName,isnull((b.Category_id),0)Category_id,Category_name,b.Author,b.Racknumber,convert(varchar(12),b.DateOfArrived,103)dateofarrived,b.total_price,b.Quanity from tblbookmaster b,tblbookcategorymaster c where  {1} and b.category_id=c.bookcategoryID", Convert.ToInt32(HttpContext.Current.Session["Year"]), condition);
        DataTable dtt = operation.GetTable4Command(purchase);

        //if (dtt.Rows.Count > 0)
        //{
        //    damin.Columns.AddRange(new DataColumn[]
        //    {
        //        new DataColumn("Sr no"),  //0
        //        new DataColumn("BookName"),  //1
        //        new DataColumn("Category"),  //2
        //        new DataColumn("author"),     //3
        //        new DataColumn("Date"),       //4
        //        new DataColumn("RackNumber"),  //5
        //        new DataColumn("Total")      //6
        //    });
           


        //     DataView dvfilter = new DataView(dtt);
        //            DataTable dttr = new DataTable();
        //            DataTable dt = dvfilter.ToTable(true, "BookName", "author");
        //            foreach (DataRow rows in dt.Rows)
        //            {
        //                ii++;
        //                DataView dvstudentwise = new DataView();

        //                dvstudentwise = new DataView(dtt, " [BookName]='" + Convert.ToString(rows["Roll No"]) + "' and Name='" + Convert.ToString(rows["Name"]) + "' and STD='" + Convert.ToString(rows["STD"]) + "' ", "Booktitle", DataViewRowState.OriginalRows);

        //                DataRow row = damin.NewRow();


        //                foreach (DataRow rr in dvstudentwise.ToTable().Rows)
        //                {
        //                    row[0] = Convert.ToString(ii);
        //                    row[1] = rr["BookName"];
        //                    row[2] = rr["Category"];
        //                    row[3] = rr["Date"];
        //                    row[4] = rr["author"];
        //                    row[5] = rr["RackNumber"];
        //                    row[6] = rr["Totale"];
                           
        //                }
        //                damin.Rows.Add(row);
        //            }
        //        }
                if (dtt.Rows.Count > 0)
                {
                    foreach (DataRow row in dtt.Rows)
                    {
                        BusinessEntities bussiness = new BusinessEntities();


                        bussiness.Title = Convert.ToString(row["BookName"]);
                        bussiness.Author = Convert.ToString(row["Author"]);
                        bussiness.Date = Convert.ToString(row["dateofarrived"]);
                        bussiness.GRNumber = Convert.ToString(row["Racknumber"]);
                        bussiness.Category = Convert.ToString(row["category_name"]);
                        bussiness.GrandTotal = Convert.ToDecimal(row["total_price"]);
                        bussiness.April = Convert.ToInt32(row["Quanity"]);
                     
                       
            
                        ilist.Add(bussiness);
                    }
                  HttpContext.Current.Session["dt"] = dtt;
                }
           
 
       


        return ilist;
    }


    [WebMethod]
    public static void viewfile()
    {
        try
        {
            OperationClass operation = new OperationClass();
            DataTable dtadmission = (DataTable)HttpContext.Current.Session["dt"];
           operation.createpurchasehtml(dtadmission, "PurchaseRegister", "Book Purchase", 0);

        }
        catch (Exception)
        {

            throw;
        }

    }
}