using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Web.Services;
using System.Globalization;
public partial class HR_DisplayInterviewList : System.Web.UI.Page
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
    public static List<BusinessEntities>getdetails()
    {
       
            List<BusinessEntities> ilist = new List<BusinessEntities>();
            OperationClass operation = new OperationClass();
            try
            {


                string getdata = string.Format("select past,COUNT(past) InterviewID  from tblinterview where acadmic_year={0}  group by Past order by past", HttpContext.Current.Session["year"]);
            //string getdata = string.Format(@"select interviewid,past from tblinterview where acadmic_year={0} order by past",HttpContext.Current.Session["year"]);
            DataTable dt = operation.GetTable4Command(getdata);
            if (dt.Rows.Count > 0)
            {
           
                foreach(DataRow row in dt.Rows)
                {
                    BusinessEntities business = new BusinessEntities();
                   
                    business.ID = Convert.ToInt32(row["interviewid"]);
                    business.LeaveReason = Convert.ToString(row["past"]);
                    ilist.Add(business);
                }
           
                
            }
            }
            catch (Exception e)
            {
            }
        return ilist;
    }

    [WebMethod]
    public static List<BusinessEntities>showlist(string startdate, string enddate, string post, string selected)
    {
    
    
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();
        try
        {
            DateTime dt = new DateTime();
            DateTime dtt = new DateTime();
            string condition = "", orderClause;
            if (startdate != "" && enddate != "")
            {
                  dt = DateTime.ParseExact(startdate,"dd/MM/yyyy",DateTimeFormatInfo.CurrentInfo,DateTimeStyles.None);
                  startdate = dt.ToString("MM/dd/yyyy");

                  dtt = DateTime.ParseExact(enddate, "dd/MM/yyyy", DateTimeFormatInfo.CurrentInfo, DateTimeStyles.None);
                  enddate = dtt.ToString("MM/dd/yyyy");
                  condition = condition + "   DATEDIFF(d,convert(varchar,created_on,101),'" + startdate + "')<=0 and DATEDIFF(d,convert(varchar,created_on,101),'" + enddate + "')>=0";
                  orderClause = " order by aconvert(varchar,b.created_on,103) asc";

                  if (post != "Select")
                  {
                      if (post != "YYY")
                      {
                          condition = condition + "and past='" + post + "'";
                      }
                    
                      
                  }
                  if (selected != "Select")
                  {
                      condition = condition + "and selected='"+ selected +"'";
                  }
               



                  string search = string.Format(@" select InterviewID, convert(varchar,todaydate,103)'Interview Date',Contact,Email, Name,past as Post,Selected from tblInterview  where  {1}", Convert.ToInt32(HttpContext.Current.Session["year"]), condition);
                  DataTable result = operation.GetTable4Command(search);
                  if (result.Rows.Count > 0)
                  {
                      foreach (DataRow rows in result.Rows)
                      {
                        BusinessEntities business = new BusinessEntities();
                        business.ID = Convert.ToInt32(rows["InterviewID"]);
                        business.Date = Convert.ToString(rows["Interview Date"]);
                        business.Email = Convert.ToString(rows["Email"]);
                        business.Name = Convert.ToString(rows["Name"]);
                        business.page = Convert.ToString(rows["post"]);
                        business.SeatNumber = Convert.ToString(rows["selected"]);
                        business.ContactNo = Convert.ToString(rows["Contact"]);
                        ilist.Add(business);
                      }
                      HttpContext.Current.Session["list"] = result;
                  }
            }
        }
        catch (Exception e)
        {

        }
        return ilist;
    }



    [WebMethod]
    public static void View()
        {
        OperationClass op = new OperationClass();
        DataTable datamission=(DataTable)HttpContext.Current.Session["list"];
        op.interview(datamission,"DisplayInterviewList","Interview List",0);
    }



}