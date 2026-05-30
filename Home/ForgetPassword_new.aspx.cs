using System;
using System.Data;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Net;
using System.IO;
using System.Text;
using System.Net.Mail;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Configuration;
using System.Web.UI.WebControls;
using System.Windows.Forms;

public partial class Groupanduser_ForgetPassword : System.Web.UI.Page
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

        OperationClass oprt = new OperationClass();
        string userid = "";
        string emaild = "";
        string username = Convert.ToString(Request.QueryString["username"]);
        Session["UserName"] = Convert.ToString(Request.QueryString["username"]);
        if (Session["UserName"] == null)
        {
            Response.Redirect("~/frmlogin.aspx", false);
            return;
        }
        if (!Page.IsPostBack)
        {
            FillCapctha();
            if (ClientScript.IsStartupScriptRegistered("Ispostback") == false)
                ClientScript.RegisterStartupScript(GetType(), "Ispostback", "javascript:BindUserName();", true);
            string sqlid = string.Format(@"select b.userid,b.emailid from tbluserdetail b,tblusermaster a where username='{0}'
and a.userid=b.userid", username);
            SqlDataReader sdr = oprt.ExecuteReader4Command(sqlid);
            while (sdr.Read())
            {
                userid = sdr[0].ToString();
                emaild = sdr[1].ToString();
            }
            SendPassword(userid, emaild);
            Response.Redirect("~/frmLogin.aspx");
        }
    }

    [WebMethod]
    public static List<BusinessEntities> Getusers()
    {
        OperationClass opration = new OperationClass();
        List<BusinessEntities> Ilist = new List<BusinessEntities>();
        try
        {
            DataTable dtuser = opration.GetTable4Command("select UserId,UserName from tblusermaster where status=1 order by UserName");
            if (dtuser.Rows.Count > 0)
            {
                foreach (DataRow rows in dtuser.Rows)
                {
                    BusinessEntities userBE = new BusinessEntities();
                    userBE.UserName = Convert.ToString(rows["UserName"]);
                    userBE.UserId = Convert.ToInt64(rows["UserId"]);
                    Ilist.Add(userBE);
                }
            }
        }
        catch (Exception)
        {
            return null;
        }
        return Ilist;
    }

    [WebMethod]
    public static string SendPassword(string UserID, string Email)
    {
        string result = "";
        OperationClass op = new OperationClass();
        try
        {
            string newpassword = (HttpContext.Current.Session["captcha"]).ToString();
            int intStatus; string Password = "", SaltValue = "";
            Encryption encryption = new Encryption();
            SaltValue = encryption.CreateSalt(5);
            Password = encryption.CreatePasswordHash(newpassword, SaltValue);
            string sql = string.Format(@"update tblusermaster set password='{0}' , saltvalue='{1}' where userid='{2}'",
                Password, SaltValue, UserID);
            string vaval = op.ExecuteScalar4Command(sql);


            string to = Email;
            string subj = "Forget Password";
            string body = newpassword;
            string senderID = ConfigurationManager.AppSettings["FromEmailAddress"].ToString();//"signumitechnology123@gmail.com";// use sender’s email id here..
            string senderPassword = ConfigurationManager.AppSettings["FromEmailPassword"].ToString(); //"signum123"; // sender password here…
            var smtpHost = ConfigurationManager.AppSettings["SMTPHost"].ToString();
            int smtpPort = Convert.ToInt32(ConfigurationManager.AppSettings["SMTPPort"]);
            SmtpClient smtp = new SmtpClient
            {
                Host = smtpHost,
                Port = smtpPort,
                EnableSsl = true,
                DeliveryMethod = SmtpDeliveryMethod.Network,
                Credentials = new System.Net.NetworkCredential(senderID, senderPassword),
                Timeout = 30000,
            };
            System.Net.Mail.MailMessage message = new System.Net.Mail.MailMessage(senderID, to, subj, body);//add ur receiver id
            smtp.Send(message);
            result = "Mail Send Successfully";
        }
        catch (Exception ex)
        {
            return result;
        }
        return result;
    }

    [WebMethod]
    public static void FillCaptcha()
    {
        try
        {
            FillCaptcha();
        }
        catch (Exception ex)
        {
        }
    }
    void FillCapctha()
    {
        try
        {
            Random random = new Random();
            string combination = "0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz";
            StringBuilder captcha = new StringBuilder();
            for (int i = 0; i < 6; i++)
                captcha.Append(combination[random.Next(combination.Length)]);
            Session["captcha"] = captcha.ToString();
            Label1.Text = "";
            Label1.Text = captcha.ToString();
            //imgCaptcha.ImageUrl = "~/GenerateCaptcha.aspx?" + DateTime.Now.Ticks.ToString();
        }
        catch
        {

            throw;
        }
    }

    [WebMethod]
    public static string GEtUserEmail(string UserID)
    {
        Encryption objEncryption = new Encryption();
        OperationClass opration = new OperationClass();
        string intResult = "";
        try
        {
            intResult = opration.ExecuteScalar4Command(string.Format(@"select EmailId from tblUserDetail
                                                        where userid= {0}", UserID));

        }
        catch (Exception)
        {
            return intResult;
        }
        return intResult;
    }

}
