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
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Web.Configuration;

public partial class Entry_HolyDayList : System.Web.UI.Page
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
            string Access = myCookie["Access"].ToString();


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
            HttpContext.Current.Session["Access"] = Access;
        }
    }

    [WebMethod]
    public static string DeleteMssg(string ID)
    {
        OperationClass operation = new OperationClass();
        string strResult = "";
        #region
        //        string query = string.Format(@"if exists(Select * from tblholidaylist where id='{0}')
//begin delete from tblholidaylist where id='{0}'
// Select 100
//end else begin select -100 end
// ", ID);
        //        strResult = operation.ExecuteScalar4Command(query);
        #endregion
        using (SqlConnection heartconnected = new SqlConnection(WebConfigurationManager.ConnectionStrings["SqlCon"].ToString()))
        {
            heartconnected.Open();
            SqlCommand moti = new SqlCommand("Arvind_GetHolidayForMobileFeature", heartconnected);
            moti.CommandType = CommandType.StoredProcedure;
            moti.Parameters.AddWithValue("@Acadmic_Year", Convert.ToInt32(HttpContext.Current.Session["Year"]));
            moti.Parameters.AddWithValue("@Id", ID);
            moti.Parameters.AddWithValue("@DeleteMssg", "delete");
            int chale_key = moti.ExecuteNonQuery();
            if (chale_key != 0)
            {
                strResult = "100";
            }
            else
            {
                strResult = "-100";
            }

        }
        return strResult;
    }


    [WebMethod]
    public static string holydetail1(List<string> ilist)
    {
        string result = "";
        string conn = "";
        string conn11 = "";
        DateTime date = new DateTime();
        OperationClass Operation1 = new OperationClass();
        try
        {
            if (ilist[0] != "null" && ilist[0] != "" && ilist[0] != "dd/MM/yyyy" && ilist[0] != null)
            {              
                date = DateTime.ParseExact(ilist[0], "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                conn11 = date.ToString("MM/dd/yyyy");
              
            }
            else
            {
                ilist[0] = null;
            }
            #region
            //            if (ilist[3] == "1")
//            {
//                result = string.Format(@"if not exists(select subject from tblholidaylist where date='{0}' and subject='{2}')
//                  begin insert into tblholidaylist(date,today,subject,active,Acadmic_Year,created_on,created_by)values('{0}' ,'{1}','{2}',{3},{4},getdate(),{5})
//                    select @@identity end else select 0", conn11, ilist[1], ilist[2], ilist[4], Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(HttpContext.Current.Session["Userid"]));
//            }
//           else
//           {           
//               result = string.Format(@"if exists(select * from tblholidaylist where id={4}) begin update tblholidaylist set date='{0}',subject='{2}',today='{1}' , active = {3},modified_by={5},modified_on=getdate() where id={4}  select -100 end else select -250", conn11, ilist[1], ilist[2], ilist[4], ilist[5], Convert.ToInt32(HttpContext.Current.Session["Userid"]));
//           }
            //             conn = Operation1.ExecuteScalar4Command(result);
            #endregion
            using (SqlConnection heartconnected = new SqlConnection(WebConfigurationManager.ConnectionStrings["SqlCon"].ToString()))
            {
                heartconnected.Open();
                SqlCommand moti = new SqlCommand("Arvind_InsertHolidayForMobileFeature", heartconnected);
                moti.CommandType = CommandType.StoredProcedure;
                moti.Parameters.AddWithValue("@date", conn11.Trim());
                moti.Parameters.AddWithValue("@today", ilist[1].Trim());
                moti.Parameters.AddWithValue("@subject", ilist[2].Trim().ToString());
                moti.Parameters.AddWithValue("@active", ilist[4].Trim().ToString());
                moti.Parameters.AddWithValue("@userid", Convert.ToInt32(HttpContext.Current.Session["UserID"]));
                moti.Parameters.AddWithValue("@Acadmic_Year", Convert.ToInt32(HttpContext.Current.Session["Year"]));
                moti.Parameters.AddWithValue("@id", ilist[5].Trim());
                moti.Parameters.AddWithValue("@HolidayFor", ilist[6].Trim().ToString());
                int chale_key = moti.ExecuteNonQuery();
                if (ilist[3] == "1")
                {
                    conn = "143";
                }
                else
                {
                    conn = "766";
                }
                heartconnected.Close();
            }
       }
        catch (Exception)
        { 
        }
        return conn;
    }
    


    [WebMethod]
    public static List<BusinessEntities> existholydetail(string ID)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>(); 
        OperationClass operation = new OperationClass();
        try
        {
            string sql = "";
            #region
            //            if (ID == "0")
//            {
//                sql = string.Format(@"select  id,convert(varchar,date,103)as 'date',today,subject,active  from tblholidaylist 
//where acadmic_year={0} order by Created_On desc", Convert.ToInt32(HttpContext.Current.Session["Year"]));

//            }
//            else
//            {
//                sql = string.Format(@"select id,convert(varchar,date,103)as 'date',today,subject,active from tblholidaylist
//where id={0} and  acadmic_year={1} ", ID, Convert.ToInt32(HttpContext.Current.Session["Year"]));

//            }
            //            DataTable dt = operation.GetTable4Command(sql); 
            #endregion
            DataTable dt = new DataTable();
            using (SqlConnection moti = new SqlConnection(WebConfigurationManager.ConnectionStrings["SqlCon"].ToString()))
            {
                moti.Open();
                SqlCommand di_ = new SqlCommand("Arvind_GetHolidayForMobileFeature", moti);
                di_.CommandType = CommandType.StoredProcedure;
                di_.Parameters.AddWithValue("@Acadmic_Year", Convert.ToInt32(HttpContext.Current.Session["Year"]));
                if (ID!="0")
                {
                    di_.Parameters.AddWithValue("@Id", ID);
                }
                else
                {
                    di_.Parameters.AddWithValue("@Id", "0");
                }
                di_.Parameters.AddWithValue("@DeleteMssg", "Moti");
                SqlDataAdapter da = new SqlDataAdapter(di_);
                da.Fill(dt);
                moti.Close();
                if (dt.Rows.Count > 0)
                {
                    foreach (DataRow row in dt.Rows)
                    {
                        BusinessEntities bussiness = new BusinessEntities();
                        bussiness.Class = Convert.ToInt32(row["id"]);
                        bussiness.BatchFor = Convert.ToString(row["date"]);
                        bussiness.ClassFor = Convert.ToString(row["today"]);
                        bussiness.ClassGroup = Convert.ToString(row["subject"]);
                        bussiness.Name = Convert.ToString(row["active"]);
                        bussiness.cheque = Convert.ToString(row["HolidayFor"] == "" ? "0" : row["HolidayFor"]==null ? "0" : row["HolidayFor"]);
                        ilist.Add(bussiness);
                    }
                }
            }
        }
        catch (Exception ex)
        {
            return null;
        }
        return ilist;
    }
}
            
        
    


