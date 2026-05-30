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
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Net;
using System.IO;
using System.Text;
using System.Net.Mail;


public partial class SMS_Send_by_batch : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

        if (Session["UserName"] == null)
        {

            Response.Redirect("~/frmlogin.aspx", false);
            return;
        }

    }
//    SqlConnection con = null;
//    SqlDataReader dr = null;
//    SqlDataAdapter da = null;
//    SqlCommand cmd = null;
//    [WebMethod]
//    public static List<BusinessEntities> BindProduct()
//    {
//        List<BusinessEntities> CNameList = new List<BusinessEntities>();
//        OperationClass oc = new OperationClass();
//        try
//        {
//            //DataTable dt = oc.GetTab("Select * from tblbatchmaster where acadmic_year=16");
//            DataTable dt = oc.GetTable4Command(string.Format(@"Select * from tblbatchmaster where acadmic_year={0}",HttpContext.Current.Session["year"]));
//            if (dt.Rows.Count > 0)
//            {
//                foreach (DataRow rows in dt.Rows)
//                {
//                    BusinessEntities bes = new BusinessEntities();
//                    bes.BatchCode = Convert.ToString(rows["BatchCode"]);
//                    bes.BatchID = Convert.ToInt32(rows["Batch_id"]);
                    
//                    CNameList.Add(bes);
//                }
//            }
//        }
//        catch (Exception z)
//        {
//            return CNameList;
//        }
//        return CNameList;

//    }



//    protected void ddlEmail_SelectedIndexChanged(object sender, EventArgs e)
//    {
        
//        txtmessage.Text = "";
//        txtSubject.Text = "";
//        txtmail.Text = "";
//        if (ddlEmail.SelectedValue == "select")
//        {
//            txtmail.Text = "";
//        }
//        {
//            try
//            {
//                OperationClass opration = new OperationClass();
//                //Connection c = new Connection();
//                //con = c.GetConnection();
//                string query = string.Format(@"Select {0} from 
//tblstudentmaster  
//inner join tbladmissionfeemaster b
//on student_code=b.applicant_type 
//where b.batch_id={1} and b.applicant_type !='NEW'and isnull(b.IsCancelled,0)=0 and {0} !=''", ddlEmail.SelectedValue, ddBatchList.SelectedValue);
//                DataTable emailid = opration.GetTable4Command(query);
//                foreach (DataRow rows in emailid.Rows)
//                {
//                    if (txtmail.Text == "")
//                    {
//                        txtmail.Text = Convert.ToString(rows[ddlEmail.SelectedValue]);
//                    }
//                    else
//                    {
//                        txtmail.Text = txtmail.Text + "," + Convert.ToString(rows[ddlEmail.SelectedValue]);

//                    }
//                }
//            }
//            catch (Exception w)
//            {


//            }
//        }
//    }
    
    
//    protected void btnSubmit_Click(object sender, EventArgs e)
//    {

//        string to = txtmail.Text;
//        string subj = txtSubject.Text;
//        string body = txtmessage.Text;

//        string senderID = ConfigurationManager.AppSettings["FromEmailAddress"].ToString();//"signumitechnology123@gmail.com";// use sender’s email id here..

//        string senderPassword = ConfigurationManager.AppSettings["FromEmailPassword"].ToString(); //"signum123"; // sender password here…

//        var smtpHost = ConfigurationManager.AppSettings["SMTPHost"].ToString();
//        int smtpPort = Convert.ToInt32(ConfigurationManager.AppSettings["SMTPPort"]);

//        try
//        {
//            SmtpClient smtp = new SmtpClient
//            {
//                Host = smtpHost, // smtp server address here…
//                Port = smtpPort,
//                EnableSsl = true,
//                DeliveryMethod = SmtpDeliveryMethod.Network,
//                Credentials = new System.Net.NetworkCredential(senderID, senderPassword),
//                Timeout = 30000,

//            };
//            System.Net.Mail.MailMessage message = new System.Net.Mail.MailMessage(senderID, to, subj, body);//add ur receiver id
//            smtp.Send(message);
//            Label1.Text = "Mail send Sucessfully";
//            txtmessage.Text = "";
//            txtSubject.Text = "";
//        }
//        catch (Exception ex)
//        {
//            Label1.Text = "" + ex.ToString();
//        }
        
        
//    }


    // --------------- Acadmic Year ------------------
    [WebMethod]
    public static List<BusinessEntities> GetAcadmicYear()
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            string selectstatment = string.Format(@"select companycode,acadmicyear,Isselected from tblcompanymaster");
            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                {
                    BusinessEntities business = new BusinessEntities();
                    business.ID = Convert.ToInt32(rows["companycode"]);
                    business.Acadmicyear = Convert.ToString(rows["acadmicyear"]);
                    business.Isselected = Convert.ToBoolean(rows["Isselected"]);
                    ilist.Add(business);
                }

            }
        }
        catch (Exception)
        {
        }
        return ilist;
    }

    // ------------ For Section ---------------
    [WebMethod]
    public static List<BusinessEntities> GetBatchcodemaster()
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();
        try
        {
            //  string sql = string.Format("select distinct batchcode from tblbatchcodemaster where acadmic_year={0} order by batchcode asc", Convert.ToInt32(HttpContext.Current.Session["Year"]));

            string sql = string.Format("select distinct batchcode,BatchId from tblbatchcodemaster where acadmic_year={0} order by BatchId asc", Convert.ToInt32(HttpContext.Current.Session["Year"]));

            DataTable dtstandard = operation.GetTable4Command(sql);
            for (int i = 0; i < dtstandard.Rows.Count; i++)
            {
                BusinessEntities business = new BusinessEntities();

                business.BatchCode = Convert.ToString(dtstandard.Rows[i]["batchcode"]);
                ilist.Add(business);
            }
        }
        catch (Exception ex)
        {
        }
        return ilist;
    }

    // ------------------- Standard ------------------
    [WebMethod]
    public static List<BusinessEntities> GetStandard(string BatchCode)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();
        try
        {
            string sql = string.Format("select Batch_for from tblBatchmaster where upper(BatchCode) = '{0}' and acadmic_year={1}", BatchCode.Trim().ToUpper(), Convert.ToInt32(HttpContext.Current.Session["Year"]));
            DataTable dtstandard = operation.GetTable4Command(sql);
            for (int i = 0; i < dtstandard.Rows.Count; i++)
            {
                BusinessEntities business = new BusinessEntities();
                business.ClassFor = Convert.ToString(dtstandard.Rows[i]["Batch_for"]);
                ilist.Add(business);
            }
        }
        catch (Exception ex)
        {
        }
        return ilist;


    }

    // ------------------------- Division -----------------
    [WebMethod]
    public static List<BusinessEntities> GetDivision(string batchcode, string classname)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            string selectstatment = string.Format(@"select distinct batchcode,Class_Name,division,class_id from tblclassmaster where batchcode='{0}' and Class_Name='{1}' and acadmic_year={2}", batchcode, classname, Convert.ToInt32(HttpContext.Current.Session["Year"]));

            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                {
                    BusinessEntities business = new BusinessEntities();

                    business.strClass = Convert.ToString(rows["Class_Name"]).ToUpper();
                    business.Class = Convert.ToInt32(rows["class_id"]);
                    business.Division = Convert.ToString(rows["division"]).ToUpper();
                    business.BatchCode = Convert.ToString(rows["batchcode"]).ToUpper();
                    ilist.Add(business);
                }
            }
        }
        catch (Exception)
        {
        }
        return ilist;
    }


    // -------------- Get All Email -----------------
    [WebMethod]
    public static List<BusinessEntities> BindMail(string BatchCode, string ClassID, string Division)
    {
        List<BusinessEntities> CNameList = new List<BusinessEntities>();
        OperationClass oc = new OperationClass();
        BusinessEntities bes = new BusinessEntities();
        string all = "";
        try
        {
            DataTable dt = oc.GetTable4Command(string.Format(@"select b.Email_Address, b.Father_Email_Address, b.Mother_Email_Address
from tbladmissionfeemaster a, tblstudentmaster b
where a.Acadmic_Year={0} and a.Batch_Code='{1}' and a.Class_Name='{2}' and a.Division='{3}' 
and a.Form_Number=b.Form_Number ", HttpContext.Current.Session["Year"], BatchCode, ClassID, Division));
            if (dt.Rows.Count > 0)
            {
                //foreach (DataRow rows in dt.Rows)
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    if ((i) < dt.Rows.Count)
                    {

                        all += Convert.ToString(dt.Rows[i]["Email_Address"] + ",");
                    }
                    if (i == dt.Rows.Count)
                    {
                        all += Convert.ToString(dt.Rows[i]["Email_Address"]);
                    }


                }
                bes.EmailAddress += all;
                CNameList.Add(bes);
            }
        }
        catch (Exception z)
        {
            return CNameList;
        }
        return CNameList;

    }


    //---------------------Send Email ------------------
    [WebMethod]
    //public static string addTOSessionEmail(string data, string Message)
        public static string addTOSessionEmail(string data, string subject , string Body)
    {
        string returnStr = "a";
        try
        {
            string data1 = "";

            string[] array = data.Split(',');

            string email = "";
            string sub = "";
            string bodyy = "";

            //for (int i = 0; i <= array.Length; i++)
            for (int i = 0; i < array.Length; i++)
            {
                email = array[i];
                sub = subject;
                bodyy = Body;

                 sendmail(email , subject , Body);

            }
            if (data != "0")
            {
                returnStr = "100";
            }
            else
            {
                returnStr = "101";
            }
        }
        catch (Exception ex)
        { }
        return returnStr;
    }

    public static void sendmail(string data, string subject, string bodyy)
    {

        string to = data;// txtemail.Text;
        string subj = subject;
        string body = bodyy;

        string senderID = ConfigurationManager.AppSettings["FromEmailAddress"].ToString();//"signumitechnology123@gmail.com";// use sender’s email id here..

        string senderPassword = ConfigurationManager.AppSettings["FromEmailPassword"].ToString(); //"signum123"; // sender password here…

        var smtpHost = ConfigurationManager.AppSettings["SMTPHost"].ToString();
        int smtpPort = Convert.ToInt32(ConfigurationManager.AppSettings["SMTPPort"]);

        try
        {
            SmtpClient smtp = new SmtpClient
            {
                Host = smtpHost, // smtp server address here…
                Port = smtpPort,
                EnableSsl = true,
                DeliveryMethod = SmtpDeliveryMethod.Network,
                Credentials = new System.Net.NetworkCredential(senderID, senderPassword),
                Timeout = 30000,

            };
            System.Net.Mail.MailMessage message = new System.Net.Mail.MailMessage(senderID, to, subj, body);//add ur receiver id
            smtp.Send(message);
            //Label1.Text = "mail send Sucessfully";
            //txtmessage.Text = "";
            //txtemail.Text = "";
            //txtSubject.Text = "";
        }
        catch (Exception ex)
        {
          //  Label1.Text = "" + ex.ToString();
        }

        //txtmessage.Text = "";
        //txtemail.Text = "";
    }
}
