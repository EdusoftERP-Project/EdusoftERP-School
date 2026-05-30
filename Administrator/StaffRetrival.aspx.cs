using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.Services;
using System.Data;

public partial class HR_StaffRetrival : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["UserName"] == null)
        {
            Response.Redirect("~/frmlogin.aspx", false);
            return;
        }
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


    //    [WebMethod]
    //    public static List<BusinessEntities> GetStaffDeatils(string ID)
    //    {
    //        List<BusinessEntities> ilist = new List<BusinessEntities>();
    //        OperationClass operation = new OperationClass();
    //        string query = string.Format(@"Select Name,a.ID,Post,Convert(varchar(10),b.Joining_Date,103)Joining_Date,case when IsActive=0 then 'InActive' when IsActive=1 then 'Active' end Status 
    //from tbl_HRinterviewMaster a,tbl_HROfferLatter b,tbl_HrStaff c where a.ID=b.Candidate_ID and a.ID=c.Staff_ID and a.ID={0}",ID);
    //        DataTable dt = operation.GetTable4Command(query);
    //        if (dt.Rows.Count > 0)
    //        {
    //            for (int i = 0; i < dt.Rows.Count; i++)
    //            {
    //                BusinessEntities business = new BusinessEntities();
    //                business.Name = dt.Rows[i]["Name"].ToString();
    //                business.StudentCode = dt.Rows[i]["ID"].ToString();
    //                business.Subject = dt.Rows[i]["Post"].ToString();
    //                business.Date = dt.Rows[i]["Joining_Date"].ToString();
    //                business.Status = dt.Rows[i]["Status"].ToString();
    //                ilist.Add(business);
    //            }
    //        }
    //        return ilist;
    //    }



    [WebMethod]
    public static string GetStaffDeatils(string ID, string NAME)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();
        string strResult = "";
        //        string query = string.Format(@"Select a.Name,a.ID,Post,Convert(varchar(10),b.Joining_Date,103)Joining_Date,case when IsActive=0 then 'InActive' when IsActive=1 then 'Active' end Status 
        //from tbl_HRinterviewMaster a,tbl_HROfferLatter b,tbl_HrStaff c where a.ID=b.Candidate_ID and a.ID=c.Staff_ID and a.ID={0}", ID);
        string query = string.Format(@"Select a.Name,a.ID,a.Post,case when isnull(iscancelled,0)=0 then 'Active' when isnull(iscancelled,0)=1 then 'InActive' end Status 
from tbl_HRinterviewMasternew a,tbl_HrStaffnew c  where  a.ID=c.Staff_ID and a.ID={0}
and acadmic_year={1}", ID, Convert.ToInt32(HttpContext.Current.Session["Year"]));
        DataTable dt = operation.GetTable4Command(query);
        strResult = operation.ConvertDataTableTojSonString(dt);
        return strResult;
    }

    [WebMethod]
    public static List<string> GetStaffName(string Name)
    {
        List<string> ilist = new List<string>();
        OperationClass op = new OperationClass();
        string FullName = string.Empty;
        string sql = string.Empty;
        DataTable dt;
        try
        {
            sql = string.Format(@"SELECT a.Name, a.Gender, a.MarritalStatus,a.Email,a.ContactNo,a.Address,a.Education,a.Id as 'Staff_Id',a.Experience,a.Post
FROM tbl_HRInterviewMasternew a,tbl_HRSTaffnew b where a.Name like '%{0}%' and a.ID=b.Staff_ID  and acadmic_year={1} ", Name,Convert.ToString(HttpContext.Current.Session["Year"]));
            dt = op.GetTable4Command(sql);

            foreach (DataRow row in dt.Rows)
            {

                if (row["Gender"].ToString() == "1")
                {
                    // Male 
                    FullName = "MR. " + row["Name"].ToString().ToUpper();
                    ilist.Add(FullName + " | " + row["Address"].ToString() + " | " + row["ContactNo"].ToString() + " | "
                    + row["Email"].ToString() + " | " + row["Gender"].ToString() + " | " + row["MarritalStatus"].ToString() + " | " + row["Education"].ToString() + " | " + row["Staff_Id"].ToString() + " | " + row["Post"].ToString());
                }
                else
                {
                    // Female
                    if (row["MarritalStatus"].ToString() == "1")
                    {
                        // Married
                        FullName = "MRS. " + row["Name"].ToString().ToUpper();
                        ilist.Add(FullName + " | " + row["Address"].ToString() + " | " + row["ContactNo"].ToString() + " | "
                           + row["Email"].ToString() + " | " + row["Gender"].ToString() + " | " + row["MarritalStatus"].ToString() + " | " + row["Education"].ToString() + " | " + row["Staff_Id"].ToString() + " | " + row["Post"].ToString());
                    }
                    else
                    {
                        // Unmarried
                        FullName = "MISS. " + row["Name"].ToString().ToUpper();
                        ilist.Add(FullName + " | " + row["Address"].ToString() + " | " + row["ContactNo"].ToString() + " | "
                     + row["Email"].ToString() + " | " + row["Gender"].ToString() + " | " + row["MarritalStatus"].ToString() + " | " + row["Education"].ToString() + " | " + row["Staff_Id"].ToString() + " | " + row["Post"].ToString());
                    }
                }

            }
        }


        catch (Exception ex)
        {

        }
        return ilist;
    }
}