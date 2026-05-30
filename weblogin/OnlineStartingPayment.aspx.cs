using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.Services;
using System.Data;
using System.Text;
using System.Security.Cryptography;
using System.Configuration;
using System.Collections;
using System.Web.Script.Serialization;
using System.Net;
using System.IO;
using System.Data.SqlClient;

public partial class weblogin_OnlineStartingPayment : System.Web.UI.Page
{
    public string action = string.Empty;
    public string hash = string.Empty;
    SqlConnection con;
    string query;
    SqlDataAdapter sda = new SqlDataAdapter();
    SqlCommand cmd = new SqlCommand();
    protected void Page_Load(object sender, EventArgs e)
    {
        con = new SqlConnection(ConfigurationManager.ConnectionStrings["SqlCon"].ConnectionString);
        if (!this.IsPostBack)
        {
            if (Convert.ToString(Request.QueryString["EmailID"]) != null && Convert.ToString(Request.QueryString["Mobile"]) != null && Convert.ToString(Request.QueryString["UserID"]) != null)
            {                
                if (ClientScript.IsStartupScriptRegistered("Ispostback") == false)
                    HttpContext.Current.Session["EmailID"] = Convert.ToString(Request.QueryString["EmailID"]);
                    HttpContext.Current.Session["Mobile"] = Convert.ToString(Request.QueryString["mobile"]);
                    HttpContext.Current.Session["UserID"] = Convert.ToString(Request.QueryString["UserID"]);
                //ClientScript.RegisterStartupScript(GetType(), "Ispostback", "javascript:GetDetails('" + Convert.ToString(Request.QueryString["Email"]) + "','" + Convert.ToString(Request.QueryString["mobile"]) + "');", true);
                Resquest(Convert.ToString(Request.QueryString["mobile"]), Convert.ToString(Request.QueryString["EmailID"]), Convert.ToString(Request.QueryString["UserID"]));
            }
       }
    }   
    public void Resquest(string mobile, string Emailid,string UserID)
    {
        try
        {

            //Using Backed Query Security will improve as the changes on front end wont affect values.
            string Tok_id = "";
            string tdate = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            string OrderID = "";
            //HttpCookie myheart = HttpContext.Current.Request.Cookies["moti"];
            //myheart.Expires = DateTime.Now.AddDays(1);
            //Response.Cookies.Add(myheart);
            #region        
            //            string OrderID = "";
            //            string Name = myheart["Name"].Substring(0, 2);
            //            string SecondAndTransaction = moti1.ExecuteScalar4Command(string.Format(@"Select CONVERT(varchar,DATEPART(S,GETDATE()))++'T'++Cast(Count(*) as varchar) from 
            //tbl_PaymentGatewayDetails"));


            //            //OrderID = Name + PinCode + SecondAndTransaction + "AY" + "1";
            //            OrderID = Name  + SecondAndTransaction + "BTS" + "1";

            //            string valid = CheckValid(OrderID);

            //            if (valid != "0")
            //            {
            //                Random r = new Random();
            //                int m = r.Next(10, 99);
            //                OrderID += m.ToString();
            //                valid = CheckValid(OrderID);
            //            }

            //            if (valid != "0")
            //            {
            //                Random r = new Random();
            //                int m = r.Next(10, 99);
            //                OrderID += m.ToString();
            //            }
            #endregion
            // ht.Add("@Email", Emailid);
            //ht.Add("@Phone", mobile);
            OperationClass op = new OperationClass();
            //DataTable faltu = moti1.SPFetchDatatable("Arvind_PaymentGatewayStatusInsertUpdateForOAP", ht, is_procedure);
            string Sendemailpayreq = Emailid;
            string Sendcontactpayreq = mobile;
            string SecondAndTransaction = op.ExecuteScalar4Command(string.Format(@"Select CONVERT(varchar,DATEPART(S,GETDATE()))++'T'++Cast(Count(*) as varchar) from 
            tbl_PaymentGatewayDetails"));
            string Name = Emailid.Substring(0, 2);
            OrderID = Name + mobile + SecondAndTransaction + "OAP" + "1";            
            #region
            string insert = op.ExecuteScalar4Command(string.Format(@"insert into tbl_PaymentGatewayDetails (OrderID,AcadmicYear,Phone,PaidON,Amount,StudentCode)
            values ('{0}', 1, '{1}',getDate(),'200.00','{2}') SELECT 100 ", OrderID, mobile, Emailid));
            #endregion
            Payrequest.RootObject rt = new Payrequest.RootObject();
            Payrequest.MsgBdy mb = new Payrequest.MsgBdy();
            Payrequest.HeadDetails hd = new Payrequest.HeadDetails();
            // Payrequest.HeadDetails hd = new Payrequest.HeadDetails();
            Payrequest.MerchDetails md = new Payrequest.MerchDetails();
            Payrequest.PayDetails pd = new Payrequest.PayDetails();
            Payrequest.CustDetails cd = new Payrequest.CustDetails();
            Payrequest.Extras ex = new Payrequest.Extras();

            Payrequest.Payrequest pr = new Payrequest.Payrequest();


            hd.version = "OTSv1.1";
            hd.api = "AUTH";
            hd.platform = "FLASH";


            //md.merchId = "554656";//live
            md.merchId = "317159";//test//"8952";
            md.userId = "554656";
            //md.password = "02cd2b84";//live
            md.password = "Test@123";//test
            md.merchTxnDate = tdate;//"2023-12-11 00:00:00";
            md.merchTxnId = OrderID;//"test000123";
            //md.merchTxnId = Convert.ToString(faltu.Rows[0]["OrderID"]);//"test000123";


            pd.amount = "200";// "200";
            //pd.product = "EXTONIANS";
            pd.product = "NSE";
            pd.custAccNo = Sendcontactpayreq;//"213232323";
           // pd.custAccNo = "213232323";
            pd.txnCurrency = "INR";

            cd.custEmail = Convert.ToString(Emailid);//"contact.edusofterp@gmail.com";//"sagar.gopale@atomtech.in";
            cd.custMobile = Convert.ToString(mobile);//"8976286911";

            ex.udf1 = Convert.ToString(Emailid);//"contact.edusofterp@gmail.com";
            ex.udf2 = "";//"contact.edusofterp@gmail.com";
            ex.udf3 = "";//"9833229570";
            ex.udf4 = Convert.ToString(UserID);
            ex.udf5 = "";


            pr.headDetails = hd;
            pr.merchDetails = md;
            pr.payDetails = pd;
            pr.custDetails = cd;
            pr.extras = ex;

            rt.payInstrument = pr;
            var json = new JavaScriptSerializer().Serialize(rt);

            string passphrase = "BAE2F1F693AD447FB7F6114542BD6423";
            string salt = "BAE2F1F693AD447FB7F6114542BD6423";

            //string passphrase = "A4476C2062FFA58980DC8F79EB6A799E";//test
            //string salt = "A4476C2062FFA58980DC8F79EB6A799E";//test
            byte[] iv = { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15 };
            int iterations = 65536;
            int keysize = 256;
            string hashAlgorithm = "SHA1";
            string Encryptval = Encrypt(json, passphrase, salt, iv, iterations);


            string testurleq = "https://caller.atomtech.in/ots/aipay/auth?merchId=317159&encData=" + Encryptval;//Test url
            //string testurleq = "https://payment1.atomtech.in/ots/aipay/auth?merchId=554656&encData=" + Encryptval;//Live url

            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(testurleq);
            ServicePointManager.Expect100Continue = true;
            ServicePointManager.SecurityProtocol = (SecurityProtocolType)3072;

            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12 | SecurityProtocolType.Ssl3;


            ServicePointManager.ServerCertificateValidationCallback = delegate { return true; };

            request.Proxy.Credentials = CredentialCache.DefaultCredentials;
            Encoding encoding = new UTF8Encoding();
            byte[] data = encoding.GetBytes(json);
            request.ProtocolVersion = HttpVersion.Version11;
            request.Method = "POST";
            request.ContentType = "application/json";
            request.ContentLength = data.Length;
            //request.Timeout = 600000;
            Stream stream = request.GetRequestStream();
            stream.Write(data, 0, data.Length);
            //Console.WriteLine(stream);
            // Console.WriteLine(json);
            stream.Close();
            HttpWebResponse response = (HttpWebResponse)request.GetResponse();
            string jsonresponse = response.ToString();

            StreamReader reader = new StreamReader(response.GetResponseStream());
            ////  string jsonresponse = post;
            string temp = null;
            string status = "";
            while ((temp = reader.ReadLine()) != null)
            {
                jsonresponse += temp;
            }
            //InitiateOrderResEq.RootObject objectres = new InitiateOrderResEq.RootObject();
            JavaScriptSerializer serializer = new JavaScriptSerializer();
            var result = jsonresponse.Replace("System.Net.HttpWebResponse", "");
            //// var result = "{\"initiateDigiOrderResponse\":{ \"msgHdr\":{ \"rslt\":\"OK\"},\"msgBdy\":{ \"sts\":\"ACPT\",\"txnId\":\"DIG2019039816365405440004\"}}}";
            //  var  objectres = new System.Web.Script.Serialization.JavaScriptSerializer().Deserialize<Payverify.Payverify>(result);

            var uri = new Uri("http://atom.in?" + result);


            var query = HttpUtility.ParseQueryString(uri.Query);

            //string encData = query.Get("encData");//Live
            string  encData="5500FEA2F09DA7EF128CFE7D2D01F2533B8D8211ACDCEEE850A7943CF46D4A18FF153971B83983A1EBF8B48F36315222E33FED142A05BE8FD890492ED759983B173801C801A79B390C17E01354CA0752087CF1E71316E5F442FADA985C46B06DB8462928DB18BC8E7714EC6128340CB8690A185F590E47658C293FA2E73ADC77899D6E7B119E17005E625CF2258A6A74363EAA59A43FF785505A77D163DA232B1D2250C4A1A1C755E10D5991A2DB5B3C";//Test
            //string passphrase1 = "D0F3F09B701285F06FEF43BAEF2CC341";//Live
            //string salt1 = "D0F3F09B701285F06FEF43BAEF2CC341";//Live
            string passphrase1 = "75AEF0FA1B94B3C10D4F5B268F757F11";//Test
            string salt1 = "75AEF0FA1B94B3C10D4F5B268F757F11";//Test
            string Decryptval = decrypt(encData, passphrase1, salt1, iv, iterations);
            //{ "atomTokenId":15000000085830,"responseDetails":{ "txnStatusCode":"OTS0000","txnMessage":"SUCCESS","txnDescription":"ATOM TOKEN ID HAS BEEN GENERATED SUCCESSFULLY"} }
            Payverify.Payverify objectres = new Payverify.Payverify();
            objectres = new System.Web.Script.Serialization.JavaScriptSerializer().Deserialize<Payverify.Payverify>(Decryptval);
            string txnMessage = objectres.responseDetails.txnMessage;

            Tok_id = objectres.atomTokenId;
            if (Tok_id == "")
            {
                //GetToken(stuid);
            }
            //lbldata.Text = Decryptval;
            //Label2.Text = Convert.ToString(Tok_id);
            #region
            //txtmer.Text = "554656";//live
            //                       //txtmer.Text = "317159";//test//"8952";
            //txttok.Text = Tok_id;
            //txtmob.Text = Convert.ToString(faltu.Rows[0]["ContactNo"]); // "9833229570";
            //txtmail.Text = Convert.ToString(faltu.Rows[0]["ContactNo"]);//"contact.edusofterp@gmail.com";
            #endregion
            HttpContext.Current.Session["Tok_id"] = Convert.ToString(Tok_id);


        }

        catch (Exception ex)
        {
            //Page.Response.Redirect(Page.Request.Url.ToString(), false);
            //Context.ApplicationInstance.CompleteRequest();
            Response.Redirect(Request.Url.AbsoluteUri);
            Response.Write("<span style='color:red'>" + ex.Message + "</span>");

        }
    }

    [WebMethod]
    public static string StudentDetails( string Emailid, string mobile)
    {
        string strReult = "";
        OperationClass operation = new OperationClass();
       
        string query = string.Format(@"select  top(1) Upper(Fname +' ' + LName) as 'Name',Convert(varchar,DOB,103)DOB,ContactNo,EmailId 
from  tbl_RegistrationformBackToSchool where ContactNo='{0}'
--or EmailId='{1}'", mobile, Emailid );

        DataTable moti = operation.GetTable4Command(query);
        HttpContext.Current.Session["Name"] = null;
        HttpContext.Current.Session["DOB"] = null;
        HttpContext.Current.Session["ContactNo"] = null;
        HttpContext.Current.Session["EmailId"] = null;
        HttpContext.Current.Session["Name"] = Convert.ToString(moti.Rows[0]["Name"]);
        HttpContext.Current.Session["DOB"] = Convert.ToString(moti.Rows[0]["DOB"]);
        HttpContext.Current.Session["ContactNo"] = Convert.ToString(moti.Rows[0]["ContactNo"]);
        HttpContext.Current.Session["EmailId"] = Convert.ToString(moti.Rows[0]["EmailId"]);
        #region
        ////create a cookie
        //HttpCookie myheart = new HttpCookie("moti");

        ////Add key-values in the cookie       
        //myheart.Values.Add("Name", HttpContext.Current.Session["Name"].ToString());

        //myheart.Values.Add("DOB", HttpContext.Current.Session["DOB"].ToString());
        //myheart.Values.Add("ContactNo", HttpContext.Current.Session["ContactNo"].ToString());
        //myheart.Values.Add("EmailId", HttpContext.Current.Session["EmailId"].ToString());

        ////set cookie expiry date-time. Made it to last for next 12 hours.
        //// myCookie.Expires = DateTime.MaxValue;

        //myheart.Expires.AddDays(1);

        ////Most important, write the cookie to client.
        //HttpContext.Current.Response.Cookies.Add(myheart);
        #endregion
        strReult = operation.ConvertDataTableTojSonString(moti);

        return strReult;
    }

    public String Encrypt(String plainText, String passphrase, String salt, Byte[] iv, int iterations)
    {
        var plainBytes = Encoding.UTF8.GetBytes(plainText);
        string data = ByteArrayToHexString(Encrypt(plainBytes, GetSymmetricAlgorithm(passphrase, salt, iv, iterations))).ToUpper();


        return data;
    }
    public String decrypt(String plainText, String passphrase, String salt, Byte[] iv, int iterations)
    {
        byte[] str = HexStringToByte(plainText);

        string data1 = Encoding.UTF8.GetString(decrypt(str, GetSymmetricAlgorithm(passphrase, salt, iv, iterations)));
        return data1;
    }
    public byte[] Encrypt(byte[] plainBytes, SymmetricAlgorithm sa)
    {
        return sa.CreateEncryptor().TransformFinalBlock(plainBytes, 0, plainBytes.Length);

    }
    public byte[] decrypt(byte[] plainBytes, SymmetricAlgorithm sa)
    {
        return sa.CreateDecryptor().TransformFinalBlock(plainBytes, 0, plainBytes.Length);
    }
    public SymmetricAlgorithm GetSymmetricAlgorithm(String passphrase, String salt, Byte[] iv, int iterations)
    {
        var saltBytes = new byte[16];
        var ivBytes = new byte[16];
        Rfc2898DeriveBytes rfcdb = new System.Security.Cryptography.Rfc2898DeriveBytes(passphrase, Encoding.UTF8.GetBytes(salt), iterations, HashAlgorithmName.SHA512);
        saltBytes = rfcdb.GetBytes(32);
        var tempBytes = iv;
        Array.Copy(tempBytes, ivBytes, Math.Min(ivBytes.Length, tempBytes.Length));
        var rij = new RijndaelManaged(); //SymmetricAlgorithm.Create();
        rij.Mode = CipherMode.CBC;
        rij.Padding = PaddingMode.PKCS7;
        rij.FeedbackSize = 128;
        rij.KeySize = 128;

        rij.BlockSize = 128;
        rij.Key = saltBytes;
        rij.IV = ivBytes;
        return rij;
    }
    protected static byte[] HexStringToByte(string hexString)
    {
        try
        {
            int bytesCount = (hexString.Length) / 2;
            byte[] bytes = new byte[bytesCount];
            for (int x = 0; x < bytesCount; ++x)
            {
                bytes[x] = Convert.ToByte(hexString.Substring(x * 2, 2), 16);
            }
            return bytes;
        }
        catch
        {
            throw;
        }
    }
    public static string ByteArrayToHexString(byte[] ba)
    {
        StringBuilder hex = new StringBuilder(ba.Length * 2);
        foreach (byte b in ba)
            hex.AppendFormat("{0:x2}", b);
        return hex.ToString();
    }    
}