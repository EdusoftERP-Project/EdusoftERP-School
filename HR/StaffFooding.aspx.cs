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

public partial class HR_StaffFooding : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

    }




    [WebMethod]
    public static string InsertupdateBusDetails(List<string> ilist)
    {
        string strResult = "";

        OperationClass operationclass = new OperationClass();
        try
        {
            string insertstatement = "";

            if (ilist[3] == "1")
            {
                insertstatement = string.Format(@"  
 insert into tblstafffooding
(breakfast,lunch,dinner) values
({0},{1},{2})
select 100",
                            ilist[0], ilist[1], ilist[2],
                             Convert.ToInt32(HttpContext.Current.Session["UserID"]), Convert.ToInt32(HttpContext.Current.Session["year"]));
            }
            else
            {
                insertstatement = string.Format(@"if exists(select * from tblstafffooding where ID={4})
begin update tblstafffooding set breakfast={1},lunch={2},dinner={3}  where ID={4} 
select 50 end else begin select 10 end",
                                  ilist[0], ilist[1],
                                  ilist[2],
                                  Convert.ToInt32(HttpContext.Current.Session["UserID"]), ilist[4], Convert.ToInt32(HttpContext.Current.Session["year"]));

                //operationclass.ExecuteScalar4Command(string.Format(@"update tblstafffooding set Source='{0}'", ilist[0].ToUpper()));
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
    public static List<BusinessEntities> GetExistingBusDetails(string code)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();

        try
        {
            string sql = "";
            if (code == "0")
                sql = string.Format(@"select id, breakfast,lunch,dinner from tblstafffooding");
            else
                sql = string.Format(@"select id,breakfast,lunch,dinner from tblstafffooding where  id={1} ", Convert.ToInt32(HttpContext.Current.Session["year"]), code);

            DataTable dt = opration.GetTable4Command(sql);

            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();

                    bussiness.ID = Convert.ToInt32(row["id"]);
                    bussiness.Source = Convert.ToString(row["breakfast"]).ToUpper();
                    bussiness.Destination = Convert.ToString(row["lunch"]).ToUpper();
                    bussiness.Amount = Convert.ToDecimal(row["dinner"]);
                    ilist.Add(bussiness);

                }
            }
        }
        catch (Exception)
        {
        }
        return ilist;
    }
}