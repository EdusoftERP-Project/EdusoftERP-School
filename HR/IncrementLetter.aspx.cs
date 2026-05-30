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

public partial class HR_IncrementLetter : System.Web.UI.Page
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

        //if (Session["UserName"] == null)
        //{
        //    Response.Redirect("~/frmlogin.aspx", false);
        //    return;
        //}
    }
    [WebMethod]
    public static List<string> IncrementletterDetails(string Name, string Post, string State)
    {
        List<string> ilist = new List<string>();
        OperationClass op = new OperationClass();
        string FullName = string.Empty;
        string sql = string.Empty;
        DataTable dt;
        try
        {
            if (State == "1")
            {
                sql = string.Format(@"select a.Name,a.Gender,a.MarritalStatus, a.Id as ConfirmationId,
Convert(varchar, b.Joining_Date,103)Joining_Date,
--c.Approved_By,
''Approved_By,
d.TotalLess,d.Basic,d.HRA,d.Conveyance,d.Books,d.CCA,d.ChildEducation,d.Mediacal,d.Phone,d.Bus,d.AddOther, 
e.New_Total,e.Increment,e.Leave_Approved
from tbl_HRInterviewMasternew a,
tbl_HROfferLatter b,
tbl_HRStaffnew c,
tbl_HRStaffSalary d,
tbl_HRConfirmationLetter e
where a.Name like '{0}%' and a.post like '{1}' And a.Id=b.Candidate_Id And b.Candidate_Id=c.Staff_ID and c.Id=d.StaffSalaryId AND d.StaffSalaryId = e.ConfirmationId   ", Name, Post);
                dt = op.GetTable4Command(sql);

                foreach (DataRow row in dt.Rows)
                {
                    if (row["Gender"].ToString() == "1")
                    {
                        FullName =/* "MR. " +*/ row["Name"].ToString().ToUpper();
                        ilist.Add(FullName + " | " + row["Joining_Date"].ToString() + " | " + row["Approved_By"].ToString() + " | " + row["Total"].ToString()
                   + " | " + row["Basic"].ToString() + " | " + row["HR"].ToString() + " | " + row["Conveyance"].ToString()
                  + " | " + row["Books"].ToString() + " | " + row["CCA"].ToString() + " | " + row["ChildEducation"].ToString()
                  + " | " + row["Mediacal"].ToString() + " | " + row["Telephone"].ToString() + " | " + row["Bus"].ToString()
                  + " | " + row["Others"].ToString() + " | " + row["New_Total"].ToString()
   + " | " + row["Increment"].ToString() + " | " + row["Leave_Approved"].ToString() + " | " + row["ConfirmationId"].ToString());
                    }
                    else
                    {
                        if (row["MarritalStatus"].ToString() == "1")
                        {
                            // Married
                            FullName = /*"MRS. " +*/ row["Name"].ToString().ToUpper();
                            ilist.Add(FullName + " | " + row["Joining_Date"].ToString() + " | " + row["Approved_By"].ToString() + " | " + row["Total"].ToString()
                  + " | " + row["Basic"].ToString() + " | " + row["HR"].ToString() + " | " + row["Conveyance"].ToString()
                 + " | " + row["Books"].ToString() + " | " + row["CCA"].ToString() + " | " + row["ChildEducation"].ToString()
                 + " | " + row["Mediacal"].ToString() + " | " + row["Telephone"].ToString() + " | " + row["Bus"].ToString()
                 + " | " + row["Others"].ToString()  + " | " + row["New_Total"].ToString()
  + " | " + row["Increment"].ToString() + " | " + row["Leave_Approved"].ToString() + " | " + row["ConfirmationId"].ToString());
                        }
                        else
                        {
                            // Unmarried
                            FullName = /*"MISS. " +*/ row["Name"].ToString().ToUpper();
                            ilist.Add(FullName + " | " + row["Joining_Date"].ToString() + " | " + row["Approved_By"].ToString() + " | " + row["Total"].ToString()
                   + " | " + row["Basic"].ToString() + " | " + row["HR"].ToString() + " | " + row["Conveyance"].ToString()
                  + " | " + row["Books"].ToString() + " | " + row["CCA"].ToString() + " | " + row["ChildEducation"].ToString()
                  + " | " + row["Mediacal"].ToString() + " | " + row["Telephone"].ToString() + " | " + row["Bus"].ToString()
                  + " | " + row["Others"].ToString()  + " | " + row["New_Total"].ToString()
   + " | " + row["Increment"].ToString() + " | " + row["Leave_Approved"].ToString() + " | " + row["ConfirmationId"].ToString());
                        }
                    }

                }
            }
            else
            {
                sql = string.Format(@"select a.Name,a.Gender,a.MarritalStatus,a.Id as 'ConfirmationId',
Convert(varchar, b.Joining_Date,103)Joining_Date,
c.Approved_By,
d.Total,d.Basic,d.HR,d.Conveyance,d.Books,d.CCA,d.ChildEducation,d.Mediacal,d.Telephone,d.Bus,d.Others, 
e.New_Total,e.Increment,e.Leave_Approved
from tbl_HRInterviewMasternew a,
tbl_HROfferLatter b,
tbl_HRStaffnew c,tbl_HRStaffSalary d,
tbl_HRConfirmationLetter e
where a.Name like '{0}%' and a.post = '{1}' And a.Id=b.Candidate_Id And b.Candidate_Id=c.Staff_ID and c.Id=d.StaffSalaryId AND d.StaffSalaryId = e.ConfirmationId  ", Name, Post, State);
                dt = op.GetTable4Command(sql);

                foreach (DataRow row in dt.Rows)
                {

                    if (row["Gender"].ToString() == "1")
                    {
                        // Male 
                        FullName = /*"MR. " +*/ row["Name"].ToString().ToUpper();
                        ilist.Add(FullName + " | " + row["Joining_Date"].ToString() + " | " + row["Approved_By"].ToString() + " | " + row["Total"].ToString()
                   + " | " + row["Basic"].ToString() + " | " + row["HR"].ToString() + " | " + row["Conveyance"].ToString()
                  + " | " + row["Books"].ToString() + " | " + row["CCA"].ToString() + " | " + row["ChildEducation"].ToString()
                  + " | " + row["Mediacal"].ToString() + " | " + row["Telephone"].ToString() + " | " + row["Bus"].ToString()
                  + " | " + row["Others"].ToString() + " | " + row["New_Total"].ToString()
   + " | " + row["Increment"].ToString() + " | " + row["Leave_Approved"].ToString() + " | " + row["ConfirmationId"].ToString());
                    }
                    else
                    {
                        // Female
                        if (row["MarritalStatus"].ToString() == "1")
                        {
                            // Married
                            FullName =/* "MRS. " +*/ row["Name"].ToString().ToUpper();
                            ilist.Add(FullName + " | " + row["Joining_Date"].ToString() + " | " + row["Approved_By"].ToString() + " | " + row["Total"].ToString()
                   + " | " + row["Basic"].ToString() + " | " + row["HR"].ToString() + " | " + row["Conveyance"].ToString()
                  + " | " + row["Books"].ToString() + " | " + row["CCA"].ToString() + " | " + row["ChildEducation"].ToString()
                  + " | " + row["Mediacal"].ToString() + " | " + row["Telephone"].ToString() + " | " + row["Bus"].ToString()
                  + " | " + row["Others"].ToString() + " | " + row["New_Total"].ToString()
   + " | " + row["Increment"].ToString() + " | " + row["Leave_Approved"].ToString() + " | " + row["ConfirmationId"].ToString());
                        }
                        else
                        {
                            // Unmarried
                            FullName = /*"MISS. " +*/ row["Name"].ToString().ToUpper();
                            ilist.Add(FullName + " | " + row["Joining_Date"].ToString() + " | " + row["Approved_By"].ToString() + " | " + row["Total"].ToString()
                   + " | " + row["Basic"].ToString() + " | " + row["HR"].ToString() + " | " + row["Conveyance"].ToString()
                  + " | " + row["Books"].ToString() + " | " + row["CCA"].ToString() + " | " + row["ChildEducation"].ToString()
                  + " | " + row["Mediacal"].ToString() + " | " + row["Telephone"].ToString() + " | " + row["Bus"].ToString()
                  + " | " + row["Others"].ToString() + " | " + row["New_Total"].ToString()
   + " | " + row["Increment"].ToString() + " | " + row["Leave_Approved"].ToString() + " | " + row["ConfirmationId"].ToString());
                        }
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