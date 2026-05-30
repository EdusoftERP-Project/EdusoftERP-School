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
using System.Text.RegularExpressions;
using System.Net;
using System.Net.Mail;

public partial class HR_StaffUserIDPassword : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        //if (Session["UserName"] == null)
        //{
        //    Response.Redirect("~/frmlogin.aspx", false);
        //    return;
        //}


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
    public static IList<BusinessEntities> getStaffData(string ID, string Post, string Department)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();
        string condition = "";
        if (ID != "")
        {
            condition += "and a.ID='" + ID + "'";
        }
        if (Post.ToUpper() != "YYY")
        {
            condition += "and a.Post='" + Post + "'";
        }
        if (Department.ToUpper() != "YYY")
        {
            condition += "and a.Department='" + Department + "'";
        }

        string selectStatement = string.Format(@"Select distinct a.ID,a.Name,a.Post,b.StaffUser,b.StaffPassword,a.ContactNo,isnull(a.email,'contact.edusofterp@gmail.com')email 
from tbl_HRInterviewMasternew a,tbl_HRStaffnew b
where a.ID=b.Staff_ID and isnull(b.iscancelled,0)!=1  {0}  and acadmic_year={1}", condition, Convert.ToInt32(HttpContext.Current.Session["Year"]));

        DataTable dt = operation.GetTable4Command(selectStatement);
        HttpContext.Current.Session["Staffpassword"] = dt;

        if (dt.Rows.Count > 0)
        {
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                BusinessEntities business = new BusinessEntities();
                business.Applicant = Convert.ToString(dt.Rows[i]["ID"]);
                business.Name = Convert.ToString(dt.Rows[i]["Name"]);
                business.GroupName = Convert.ToString(dt.Rows[i]["Post"]);
                business.UserName = Convert.ToString(dt.Rows[i]["StaffUser"]);
                business.Password = Convert.ToString(dt.Rows[i]["StaffPassword"]);
                business.ContactNo = Convert.ToString(dt.Rows[i]["ContactNo"]);
                business.Email = Convert.ToString(Convert.ToString(dt.Rows[i]["email"] ==DBNull.Value ? "contact.edusofterp@gmail.com" : dt.Rows[i]["email"]));
                ilist.Add(business);
            }
        }

        return ilist;
    }

    [WebMethod]
    public static string GetDepartment()
    {
        string strResult = string.Empty;
        OperationClass operation = new OperationClass();
        System.Data.DataTable dt = new System.Data.DataTable();

        string qry = string.Format(@"SELECT DISTINCT Department FROM tbl_departmentmaster;");
        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);

        return strResult;
    }   
    [WebMethod]
    public static Int32 SendMail(string StaffEmailID)
    {
        DataTable sanketkanagal = (DataTable)HttpContext.Current.Session["Staffpassword"];
        int returnStr = -1;

        OperationClass Aru = new OperationClass();
        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            Aru.AcadmicYear();       
        try
        {
            String[] email = StaffEmailID.Split(',');

            foreach (string mailID in email)
            {
                foreach (DataRow rahul in sanketkanagal.Rows)
                {
                    if (mailID.Trim() == Convert.ToString(rahul["email"].ToString().Trim()))
                    {                       
                        string[] AruName = { "@ID", "@Userid", "@Password" };
                        object[] AruValue = { "1" , Convert.ToString(rahul["StaffUser"]), Convert.ToString(rahul["StaffPassword"]) };
                        DataTable dt = Aru.Arvind_Returndt("Arvind_SendedEmailContain", AruName, AruValue);

                        string senderID = Convert.ToString(dt.Rows[0]["SenderID"]);                    
                        string senderPassword = Convert.ToString(dt.Rows[0]["NetworkCredPassword"]);
                        int smtpPort = Convert.ToInt32(dt.Rows[0]["smtpPort"]);
                        var smtpHost = Convert.ToString(dt.Rows[0]["smtpHost"]);
                        string to = Convert.ToString(mailID).Trim();
                        string subj = Convert.ToString(dt.Rows[0]["Subject"]);
                        string body = Convert.ToString(dt.Rows[0]["BobyMsg"]);
                        SmtpClient smtp = new SmtpClient
                        {
                            Host = smtpHost,
                            Port = smtpPort,
                            EnableSsl = true,
                            DeliveryMethod = SmtpDeliveryMethod.Network,
                            UseDefaultCredentials = false,
                            Credentials = new System.Net.NetworkCredential(senderID, senderPassword),
                            Timeout = 30000,

                        };
                        System.Net.Mail.MailMessage message = new System.Net.Mail.MailMessage(senderID, to, subj, body);                    
                        MailAddress bcc = new MailAddress(Convert.ToString(dt.Rows[0]["Bcc"]).Trim());
                        message.Bcc.Add(bcc);
                        smtp.Send(message);
                        returnStr = 143;
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }

        return returnStr;
    }
    [WebMethod]
    public static string addTOSessionMobile(string data)
    {
        string returnStr = "a";
        try
        {

            string data1 = data.Replace(" ", ",");
            // data1 = data1.Replace(",,", ",");
            //string[] array=data.Split();
            if (data1.Trim() == "")
            {
                returnStr = "100";
            }
            else
                HttpContext.Current.Session["phonedata"] = data1;
        }
        catch (Exception ex)
        { }
        return returnStr;
    }
}