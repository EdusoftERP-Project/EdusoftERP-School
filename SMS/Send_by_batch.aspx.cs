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
using System.Net;
using System.IO;
using System.Text;
using System.Diagnostics;
using System.Text.RegularExpressions;
using System.Data;
using System.Data.SqlClient;
using System.Web.Services;
using System.Linq;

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
     // -------------- Get All Contact -----------------
    [WebMethod]
    public static List<BusinessEntities> BindContact(string BatchCode, string ClassID, string Division)
    {
        List<BusinessEntities> CNameList = new List<BusinessEntities>();
        OperationClass oc = new OperationClass();
        BusinessEntities bes = new BusinessEntities();
        string all = "";
        try
        {
            DataTable dt = oc.GetTable4Command(string.Format(@"select b.Self_Moblie_Number, b.Father_Mobile_number, b.Mother_Mobile_Number 
from tbladmissionfeemaster a, tblstudentmaster b
where a.Acadmic_Year={0} and a.Batch_Code='{1}' and a.Class_Name='{2}' and a.Division='{3}' 
and a.Form_Number=b.Form_Number ", HttpContext.Current.Session["Year"], BatchCode, ClassID, Division));
            if (dt.Rows.Count > 0)
            {
                //foreach (DataRow rows in dt.Rows)
                for (int i = 0; i < dt.Rows.Count; i++ )
                {
                    if ((i) < dt.Rows.Count)
                    {

                        all += Convert.ToString(dt.Rows[i]["Self_Moblie_Number"] + ",");
                    }
                    if (i == dt.Rows.Count)
                    {
                        all += Convert.ToString(dt.Rows[i]["Self_Moblie_Number"]);
                    }

                    //bes.SelfMobile += all;
                    //bes.ClassFor = Convert.ToString(rows["Father_Mobile_number"]);
                    //bes.ClassFor = Convert.ToString(rows["Mother_Mobile_Number"]);
                    //bes.ContactNo = Convert.ToString(rows["Contact_no"]);

                    //bes.BatchCode = Convert.ToString(rows["BatchCode"]);
                    //bes.BatchID = Convert.ToInt32(rows["Batch_id"]);


                }
                bes.SelfMobile += all;
                CNameList.Add(bes);
            }
        }
        catch (Exception z)
        {
            return CNameList;
        }
        return CNameList;

    }


    // ----------- Send Message ----------------
    //[WebMethod]
    //public static List<BusinessEntities> Sendmesage(string Contact, string Message)
    //{ 
    
    //}
    //protected void btnSubmit_Click(object sender, EventArgs e)
    //{
    //    try
    //    {
    //        string SMSUSER = ConfigurationManager.AppSettings["SMSUSER"].ToString();//"signumitechnology123@gmail.com";// use sender’s email id here..

    //        string SMSPWD = ConfigurationManager.AppSettings["SMSPWD"].ToString(); //"signum123"; // sender password here…

    //        string username = ConfigurationManager.AppSettings["SMSID"].ToString();

    //        string msg1 = txtmessage.Text.Trim();
    //        //Regex.Replace(msg1,@"\r\n",@"%0A");
    //        msg1 = Regex.Replace(msg1, @"\r\n", @"%0A");
    //        //msg1=msg1.Replace(@"\r\n",@"%0A");
    //        //msg1 = msg1.Replace(@"\n", @"%0A");
    //        //string url = string.Format(@"http://mainadmin.dove-sms.com/sendsms.jsp?&user=" + SMSUSER + "&password=" + SMSPWD + "&senderid=" + username + "&mobiles=" + txtContactNo.Text.Trim() + "&sms=" + msg1);
    //        //string url = string.Format(@"http://mainadmin.dove-sms.com/sendsms.jsp?user=" + SMSUSER + "&password=" + SMSPWD + "&mobiles={0}&sms={1}&senderid=" + username + "", txtContactNo.Text, msg1);
    //        // string url = string.Format(@"http://businesslead.bulksmss.com/api/sendmsg.php?user=" + senderID + "&pass=" + senderPassword + "&sender=Signum&phone={0}&text={1} SMS&priority=ndnd&stype=normal", txtContactNo.Text, txtmessage.Text);


    //        //Code NK
    //        string url = string.Format(@"http://mobicomm.dove-sms.com/mobicomm//submitsms.jsp?user=Mishra&key=ed989ac038XX&mobile={1}&message={0}&senderid=IRISNL&accusage=1", msg1, txtContactNo.Text.Trim());


    //        WebRequest req = null;
    //        WebResponse res = null;
    //        req = WebRequest.Create(url);
    //        try
    //        {
    //            res = req.GetResponse();
    //            StreamReader reader = new StreamReader(res.GetResponseStream());
    //            Label1.Text = "Message Send Sucessfully ";
    //            res.Close();

    //        }
    //        catch (Exception eq)
    //        {
    //            Label1.Text = "Error While Sending Message " + eq;
    //        }

    //    }
    //    catch (Exception ex)
    //    {
    //        Console.WriteLine("StartSending0", ex.Message);
    //    }
    //}

    [WebMethod]
    public static string addTOSessionMobile(string data, string Message)
    {
        string returnStr = "a";
        try
        {
            string data1 = "";

            string[] array = data.Split(',');

            string phone = "";
            string msg = "";

            //for (int i = 0; i <= array.Length; i++)
            for (int i = 0; i < array.Length; i++)
            { 
                phone = array[i];
                msg = Message;
                send(phone , msg);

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

    public static void send(string phone , string message)
    {
        try
        {
            string SMSUSER = ConfigurationManager.AppSettings["SMSUSER"].ToString();//"signumitechnology123@gmail.com";// use sender’s email id here..

            string SMSPWD = ConfigurationManager.AppSettings["SMSPWD"].ToString(); //"signum123"; // sender password here…

            string username = ConfigurationManager.AppSettings["SMSID"].ToString();

           // string msg1 = txtmessage.Text.Trim();
            //Regex.Replace(msg1,@"\r\n",@"%0A");
    // ------msg1 = Regex.Replace(msg1, @"\r\n", @"%0A");
            message = Regex.Replace(message, @"\r\n", @"%0A");
            //msg1=msg1.Replace(@"\r\n",@"%0A");
            //msg1 = msg1.Replace(@"\n", @"%0A");
            //string url = string.Format(@"http://mainadmin.dove-sms.com/sendsms.jsp?&user=" + SMSUSER + "&password=" + SMSPWD + "&senderid=" + username + "&mobiles=" + txtContactNo.Text.Trim() + "&sms=" + msg1);
            //string url = string.Format(@"http://mainadmin.dove-sms.com/sendsms.jsp?user=" + SMSUSER + "&password=" + SMSPWD + "&mobiles={0}&sms={1}&senderid=" + username + "", txtContactNo.Text, msg1);
            // string url = string.Format(@"http://businesslead.bulksmss.com/api/sendmsg.php?user=" + senderID + "&pass=" + senderPassword + "&sender=Signum&phone={0}&text={1} SMS&priority=ndnd&stype=normal", txtContactNo.Text, txtmessage.Text);


            //Code NK
            //string url = string.Format(@"http://mobicomm.dove-sms.com/mobicomm//submitsms.jsp?user=Mishra&key=ed989ac038XX&mobile={1}&message={0}&senderid=IRISNL&accusage=1", msg1, txtContactNo.Text.Trim());
            string url = string.Format(@"http://mobicomm.dove-sms.com/mobicomm//submitsms.jsp?user=Mishra&key=ed989ac038XX&mobile={1}&message={0}&senderid=IRISNL&accusage=1", message, phone);


            WebRequest req = null;
            WebResponse res = null;
            req = WebRequest.Create(url);
            try
            {
                res = req.GetResponse();
                StreamReader reader = new StreamReader(res.GetResponseStream());
               // Label1.Text = "Message Send Sucessfully ";
                res.Close();

            }
            catch (Exception eq)
            {
               // Label1.Text = "Error While Sending Message " + eq;
            }

        }
        catch (Exception ex)
        {
            Console.WriteLine("StartSending0", ex.Message);
        }
    }
}
