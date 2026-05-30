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
using System.IO;
using System.Net;
using System.Net.NetworkInformation;
using System.Text;


public partial class frmLogin : System.Web.UI.Page
{
    Encryption encryption = new Encryption();
    OperationClass opration = new OperationClass();
   
    protected void Page_Load(object sender, EventArgs e)
    {
       // Session.Timeout = 60;
        HttpContext.Current.Session.Timeout = 60;


        Session.Clear();
        Session.Abandon();
        Response.Cache.SetCacheability(HttpCacheability.NoCache);
        Response.Cache.SetExpires(DateTime.Now.AddSeconds(1));
        Response.Cache.SetNoStore();
        Response.AppendHeader("Cache-Control", "no-cache, no-store, must-revalidate"); // HTTP 1.1.
        Response.AppendHeader("Pragma", "no-cache"); // HTTP 1.0.
        Response.AppendHeader("Expires", "0"); // Proxies.
        HttpCookie myCookie = new HttpCookie("myCookie");
        myCookie.Expires = DateTime.Now.AddHours(-1);
        HttpContext.Current.Response.Cookies.Add(myCookie);

        if (!Page.IsPostBack)
        {
            Jadu();
        }
    }
    public string Jadu()
    {

        //bool result = false;
        string result = "0";
        try
        {
            Ping p = new Ping();

            // Create a kaho of 32 bytes of data to be transmitted.
            string kaho = "aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa";
            byte[] chale_kay = Encoding.ASCII.GetBytes(kaho);

            // Wait 10 seconds for a reply.
            int timeout = 10000;

            // Set Hai_chalte for transmission:
            // The data can go through 64 gateways or routers
            // before it is destroyed, and the data packet
            // cannot be fragmented.
            PingOptions Hai_chalte = new PingOptions(64, true);

            // Send the request.
            PingReply reply = p.Send("www.google.com", timeout, chale_kay, Hai_chalte);

            if (reply.Status == IPStatus.Success)
            {
                //Console.WriteLine("Address: {0}", reply.Address.ToString());
                //Console.WriteLine("RoundTrip time: {0}", reply.RoundtripTime);
                //Console.WriteLine("Time to live: {0}", reply.Options.Ttl);
                //Console.WriteLine("Don't fragment: {0}", reply.Options.DontFragment);
                //Console.WriteLine("Buffer size: {0}", reply.Buffer.Length);
                result = "1";//True condtion
            }
            else
            {
                Console.WriteLine(reply.Status);
                result = "0";//false               
            }

        }
        catch
        {
            result = "0";
        }
        HttpContext.Current.Session["AA"] = result;
        return result;
    }
    protected bool Login(string userName)
    {
        System.Collections.Generic.List<string> d = (System.Collections.Generic.List<string>)Application["UsersLoggedIn"];
        if (d != null)
        {
            lock (d)
            {
                if (d.Contains(userName))
                {
                    return false;
                }
                d.Add(userName);
            }
        }
        Session["UserLoggedIn"] = userName;
        return true;
    }   
    [WebMethod]
    public static Int32 CheckLogIN(string UserName, string Password, string DropVal)
      {
        Int32 Returnvalue = 0, Returnvalue1 = 99999;
        OperationClass op=new OperationClass();        
        string isStudent = op.ExecuteScalar4Command(string.Format(@"select applicant_type from tbladmissionfeemaster where applicant_type='{0}'", UserName));

        if (isStudent == "" && DropVal!="9")
        {
        DropVal = "1";
        }
        else if (DropVal == "9")
        {
            DropVal = "9";
        }
        else
        {
            DropVal = "3";
        }


        if (DropVal == "1")
        {
           //frmLogin fm = new frmLogin();
          // fm.GetVisitorIPAddress();           
           
            Returnvalue = SignIn(UserName, Password, 1);    
           
            
        }
        else if (DropVal == "2")
        {
           
            Returnvalue = TeacherSignIN(UserName, Password);
        }
        else if (DropVal == "3")
        {
            
            Returnvalue = studentSignIn(UserName, Password);
        }
        else if (DropVal == "4")
        {
           
            //Returnvalue = parentSignIN(UserName, Password);
        }
        else if (DropVal == "5")
        {
            Returnvalue = nonTeacherSignIN(UserName, Password);
        }

        else if (DropVal == "9")
        {
          
            Returnvalue = SignIn(UserName, Password,0);
        }


        return Returnvalue; ;
    }

    [WebMethod]
    protected string GetIPAddress()
    {
        System.Web.HttpContext context = System.Web.HttpContext.Current;
        string ipAddress = context.Request.ServerVariables["HTTP_X_FORWARDED_FOR"];

        if (!string.IsNullOrEmpty(ipAddress))
        {
            string[] addresses = ipAddress.Split(',');
            if (addresses.Length != 0)
            {
                return addresses[0];
            }
        }

        return context.Request.ServerVariables["REMOTE_ADDR"];
    }

    [WebMethod]
    public static Int32 SignIn(string UserName, string Password,int login)
    {

        Encryption encryption = new Encryption();
        OperationClass opration = new OperationClass();
        Int32 Returnvalue = 0;
        try
        {
            if(login==1)
            {
            
            string MysaltValue, MyEncryptPassword, NewEncryptPassword = "";
            DataTable dtsaltvalue = opration.GetTable4Command(string.Format(@"SELECT Username,[Password],Saltvalue  FROM   tblUserMaster WHERE  Username = '{0}' AND   status =1", UserName));
            //DataTable dtstudentlogin= opration.GetTable4Command(string.Format(@"select Student_Code,logincode from tblstudentmaster where Student_Code={0} and logincode='{1}'",UserName,Password));
            if (dtsaltvalue.Rows.Count > 0)
            {
                MysaltValue = dtsaltvalue.Rows[0]["Saltvalue"].ToString();
                MyEncryptPassword = dtsaltvalue.Rows[0]["Password"].ToString();
                NewEncryptPassword = encryption.CreatePasswordHash(Password, MysaltValue);

                if (MyEncryptPassword == NewEncryptPassword)
                {
                    DataTable dtuserdetails = opration.GetTable4Command(
                    string.Format(@"IF EXISTS ( SELECT Username,[Password],Saltvalue FROM tblUserMaster
	                              WHERE  Username = '{0}' AND [Password] = '{1}' AND Status = 1 )
                    begin
                        SELECT tbluserdetail.UserID,tbluserdetail.FirstName+' '+tbluserdetail.lastname as [Name],
                        tbluserdetail.GroupID, tblWorkGroupMaster.GroupName,tblUserMaster.loginstatus,tblUserMaster.userName
                        FROM   tbluserdetail INNER JOIN tblWorkGroupMaster	ON tbluserdetail.GroupId = tblWorkGroupMaster.GroupId 
			            inner join     tblUserMaster  on tbluserdetail.userid = tblUserMaster.userid
                        WHERE tbluserdetail.userid = ( SELECT distinct Userid FROM   tblusermaster WHERE  Username = '{0}' )
                    end", UserName, NewEncryptPassword));

                    if (dtuserdetails.Rows.Count > 0)
                    {
                        int intLoginStatus = Convert.ToInt32(dtuserdetails.Rows[0]["LoginStatus"]);
                        if (intLoginStatus == 0)
                        {
                            HttpContext.Current.Session["UserName"] = Convert.ToString(dtuserdetails.Rows[0]["UserName"]);
                            Returnvalue = 50;
                        }
                        else
                        {
                                //old
                                //HttpContext.Current.Session["UserName"] = Convert.ToString(dtuserdetails.Rows[0]["Name"]).Substring(0, 1).ToUpper() + Convert.ToString(dtuserdetails.Rows[0]["UserName"]).Substring(1, Convert.ToString(dtuserdetails.Rows[0]["UserName"]).Length - 1).ToLower();
                                //add new
                                string name = "";
                                string[] remove = Convert.ToString(dtuserdetails.Rows[0]["Name"]).ToLower().Split('.', ' ');
                                foreach (string space in remove)
                                { if (space.Contains("mrs") || space.Contains("mr") || space.Contains("miss")) { } else { if (string.IsNullOrEmpty(space)) { } else { if (string.IsNullOrEmpty(name)) { name += space + " "; name.Trim(); } } } }
                                HttpContext.Current.Session["UserName"] = name.ToUpper().Trim();
                                //add close
                                HttpContext.Current.Session["New_UserName_forDisplay"] = Convert.ToString(dtuserdetails.Rows[0]["Name"]).Substring(0, 1).ToUpper() + Convert.ToString(dtuserdetails.Rows[0]["UserName"]).Substring(1, Convert.ToString(dtuserdetails.Rows[0]["UserName"]).Length - 1).ToLower();
                                                                              
                                
                         

                                if (Convert.ToString(HttpContext.Current.Session["UserName"]).ToUpper() == "SUPERADMIN")
                            {
                                //HttpContext.Current.Session["UserID"] ="1";
                                //HttpContext.Current.Session["UserName"]="Admin";
                                HttpContext.Current.Session["UserID"] = dtuserdetails.Rows[0]["UserID"].ToString();
                             
                            }
                            else { 
                                HttpContext.Current.Session["UserID"] = dtuserdetails.Rows[0]["UserID"].ToString();
                            
                            }

                            HttpContext.Current.Session["Name"] = dtuserdetails.Rows[0]["Name"].ToString();
                            HttpContext.Current.Session["GroupID"] = dtuserdetails.Rows[0]["GroupId"].ToString();
                            HttpContext.Current.Session["GroupName"] = dtuserdetails.Rows[0]["GroupName"].ToString();
                            DataTable dt = opration.GetTable4Command(string.Format(@"select acadmicyear,companycode,(select distinct trust from  tblorgmaster) trust, (select distinct orgname from  tblorgmaster) Sname,(select distinct version from  tblorgmaster) version from tblusermaster  where  userid={0}", dtuserdetails.Rows[0]["UserID"].ToString()));

                            //string myIP = "";
                            //IPHostEntry Host = default(IPHostEntry);
                            //string hostName = null;
                            //hostName = System.Environment.MachineName;
                            //Host = Dns.GetHostEntry(hostName);
                            //foreach (IPAddress IP in Host.AddressList)
                            //{
                            //    if (IP.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork)
                            //    {
                            //        myIP = Convert.ToString(IP);
                            //    }
                            //}


                            //for IPAddress 

                            bool GetLan = false;
                            string hostName = "";
                            string myIP = System.Web.HttpContext.Current.Request.ServerVariables["HTTP_X_FORWARDED_FOR"];
                            if (String.IsNullOrEmpty(myIP))
                                myIP = System.Web.HttpContext.Current.Request.ServerVariables["REMOTE_ADDR"];
                            if (string.IsNullOrEmpty(myIP))
                                myIP = System.Web.HttpContext.Current.Request.UserHostAddress;

                            if (string.IsNullOrEmpty(myIP) || myIP.Trim() == "::1")
                            {
                                GetLan = true;
                                myIP = string.Empty;
                            }
                            if (GetLan)
                            {
                                if (string.IsNullOrEmpty(myIP))
                                {
                                    //This is for Local(LAN) Connected ID Address
                                    hostName = System.Net.Dns.GetHostName();
                                    //Get Ip Host Entry
                                    IPHostEntry ipHostEntries = System.Net.Dns.GetHostEntry(hostName);
                                    //Get Ip Address From The Ip Host Entry Address List
                                    IPAddress[] arrIpAddress = ipHostEntries.AddressList;
                                    try
                                    {
                                        myIP = arrIpAddress[arrIpAddress.Length - 1].ToString();
                                    }
                                    catch
                                    {
                                        try
                                        {
                                            myIP = arrIpAddress[0].ToString();
                                        }
                                        catch
                                        {
                                            try
                                            {
                                                arrIpAddress = System.Net.Dns.GetHostAddresses(hostName);
                                                myIP = arrIpAddress[0].ToString();
                                            }
                                            catch
                                            {
                                                myIP = "127.0.0.1";
                                            }
                                        }
                                    }

                                }

                            }
                                //END for IPAddress 

                                #region old
                                //opration.ExecuteScalar4Command(string.Format(@" insert into tblLoginDetails(UserName,IPaddress,LoginTime,Createdon ,createdBy,
                                //Hostname,userId,GroupName,groupid) values('{0}','{1}',Getdate(),Getdate(),{2},'{3}',{4},'{5}','{6}')", (dtuserdetails.Rows[0]["UserName"]).ToString(), myIP, HttpContext.Current.Session["UserID"]
                                //       , hostName, HttpContext.Current.Session["UserID"], HttpContext.Current.Session["GroupName"], HttpContext.Current.Session["GroupID"]));

                                #endregion
                                #region New 
                                string[] AruName = { "@GroupName", "@UserName", "@url", "@UserId", "@HostName", "@IPaddress" };
                                object[] AruValue = { HttpContext.Current.Session["GroupName"], (dtuserdetails.Rows[0]["UserName"]).ToString(), null, HttpContext.Current.Session["UserID"], hostName, myIP };
                                opration.GetTable("Arvind_CheckAllaccessDetails", AruName, AruValue);
                                #endregion

                                HttpContext.Current.Session["acadmicyear"] = null;
                            HttpContext.Current.Session["Year"] = null;
                            string Result = "";
                            string Menucount = "", Access = "";
                            if (Convert.ToInt32(HttpContext.Current.Session["UserID"]) != 1 && Convert.ToString(HttpContext.Current.Session["UserName"]).ToUpper() != "SUPERADMIN")
                            {
                                Menucount = opration.ExecuteScalar4Command(string.Format("SELECT isnull(count(*),0)  FROM   Access_Details  WHERE  UserId={0}", Convert.ToInt32(HttpContext.Current.Session["UserID"])));
                                if (Menucount == "0")
                                {
                                    Result = opration.ExecuteScalar4Command(string.Format(@"if not exists(select * from Access_Details where UserID={0}) begin  update Access_Details set UserID='{0}' where GroupID={1} and UserID='0' select 100 end else begin select 50 end ", Convert.ToInt32(HttpContext.Current.Session["UserID"]), Convert.ToInt32(HttpContext.Current.Session["GroupID"])));
                                    Menucount = opration.ExecuteScalar4Command(string.Format("SELECT isnull(count(*),0)  FROM   Access_Details  WHERE  UserId={0}", Convert.ToInt32(HttpContext.Current.Session["UserID"])));
                                    //Menucount = opration.ExecuteScalar4Command(string.Format("SELECT isnull(count(*),0)  FROM   Access_Details  WHERE  GroupID={0}", Convert.ToInt32(HttpContext.Current.Session["GroupID"])));
                                }
                            }

                            //else if (Convert.ToString(HttpContext.Current.Session["UserName"]).ToUpper() == "SUPERADMIN")
                            //{
                            //    Menucount = "1";
                            //}
                            //else
                            //{
                            //    Menucount = "1";
                            //}

                            //if (Menucount == "0")
                            //{
                            //    Returnvalue = 200;
                            //}
                           
                           

                            if (Menucount == "0")
                            {
                                Returnvalue = 200;
                            }
                            else
                            {
                                Menucount = "1";
                            }
                            //To change
                            if (Convert.ToInt32(HttpContext.Current.Session["UserID"]) != 1 && Convert.ToString(HttpContext.Current.Session["UserName"]).ToUpper() != "SUPERADMIN")
                            {
                                Access = opration.ExecuteScalar4Command(string.Format("SELECT upper(access)  FROM   tblUserAccess  WHERE  UserId={0}", Convert.ToInt32(HttpContext.Current.Session["UserID"])));
                                //if (Access == "")
                                //{
                                //    Access = opration.ExecuteScalar4Command(string.Format("SELECT upper(access)  FROM   tblUserAccess  WHERE  GroupID={0}", Convert.ToInt32(HttpContext.Current.Session["GroupID"])));
                                //}
                            }
                            else if (Convert.ToString(HttpContext.Current.Session["UserName"]).ToUpper() == "SUPERADMIN")
                            {
                                Access = "F";
                            }
                            else
                            {
                                Access = "F";
                            }

                            if (Access == "N" || Access == "")
                                Returnvalue = 300;
                            //To  change end




                            HttpContext.Current.Session["Access"] = Access;

                            if (dt.Rows.Count > 0)
                            {
                                HttpContext.Current.Session["acadmicyear"] = Convert.ToString(dt.Rows[0]["acadmicyear"]);
                                HttpContext.Current.Session["Year"] = Convert.ToString(dt.Rows[0]["companycode"]);
                                HttpContext.Current.Session["Sname"] = Convert.ToString(dt.Rows[0]["Sname"]);
                                HttpContext.Current.Session["trust"] = Convert.ToString(dt.Rows[0]["trust"]);
                                HttpContext.Current.Session["version"] = Convert.ToString(dt.Rows[0]["version"]);

                                //create a cookie
                                HttpCookie myCookie = new HttpCookie("myCookie");

                                //Add key-values in the cookie
                                myCookie.Values.Add("UName", HttpContext.Current.Session["UserName"].ToString());
                                myCookie.Values.Add("AC", HttpContext.Current.Session["acadmicyear"].ToString());

                                myCookie.Values.Add("UI", HttpContext.Current.Session["UserID"].ToString());
                                myCookie.Values.Add("Name", HttpContext.Current.Session["Name"].ToString());
                                myCookie.Values.Add("GroupID", HttpContext.Current.Session["GroupID"].ToString());
                                myCookie.Values.Add("GroupName", HttpContext.Current.Session["GroupName"].ToString());

                                myCookie.Values.Add("Year", HttpContext.Current.Session["Year"].ToString());
                                myCookie.Values.Add("Sname", HttpContext.Current.Session["Sname"].ToString());
                                myCookie.Values.Add("trust", HttpContext.Current.Session["trust"].ToString());
                                myCookie.Values.Add("Access", HttpContext.Current.Session["Access"].ToString());

                                myCookie.Values.Add("New_UserName_forDisplay", HttpContext.Current.Session["New_UserName_forDisplay"].ToString());
                                myCookie.Values.Add("version", HttpContext.Current.Session["version"].ToString());

                                //set cookie expiry date-time. Made it to last for next 12 hours.
                               // myCookie.Expires = DateTime.MaxValue;

                                myCookie.Expires.AddDays(1);

                                //Most important, write the cookie to client.
                                HttpContext.Current.Response.Cookies.Add(myCookie);



                            }
                            Returnvalue = 100;


                            #region hostingExpiryDate
                            if (UserName.ToString().ToLower() != "superadmin")
                            {
                                string hostingExpiryDate = opration.ExecuteScalar4Command(string.Format("select hostingExpiryDate from tblorgmaster"));

                                DateTime todaysdate = DateTime.Now.Date;
                                DateTime dt2 = Convert.ToDateTime(hostingExpiryDate.Trim()).Date;

                                TimeSpan TimeSpanp = dt2 - todaysdate;
                                int noofdays = (int)(TimeSpanp.TotalDays);



                                if (todaysdate < dt2 && noofdays > 10)
                                {
                                    Returnvalue = 100;
                                }
                                else if (todaysdate <= dt2 && noofdays == 10)
                                {
                                    Returnvalue = 9605;
                                }
                                else if (todaysdate <= dt2 && noofdays == 5)
                                {
                                    Returnvalue = 9604;
                                }
                                else if (todaysdate <= dt2 && noofdays == 3)
                                {
                                    Returnvalue = 9603;
                                }
                                else if (todaysdate <= dt2 && noofdays == 2)
                                {
                                    Returnvalue = 9602;
                                }
                                else if (todaysdate <= dt2 && noofdays == 1)
                                {
                                    Returnvalue = 9601;
                                }
                                else if (todaysdate <= dt2 && noofdays <= 0)
                                {
                                    Returnvalue = 9600;
                                }
                                else if (noofdays < 0)
                                {
                                    Returnvalue = 9600;
                                }
                            }
                            #endregion hostingExpiryDate
                            #region RfidExpiryDate
                            if (UserName.ToString().ToLower() != "superadmin")
                            {
                                //string RfidExpiryDate = opration.ExecuteScalar4Command(string.Format("select Financial_end from tblcompanymaster where rfidno=1"));

                                //DateTime moti = DateTime.Now.Date;
                                //DateTime moti1 = Convert.ToDateTime(RfidExpiryDate.Trim()).Date;

                                //TimeSpan timemoti = moti1 - moti;
                                //int noofdaysmoti = (int)(timemoti.TotalDays);

                                //if (moti <= moti1 && noofdaysmoti == 1)
                                //{
                                //    Returnvalue = 96011;
                                //}
                                //else if (moti <= moti1 && noofdaysmoti <= 0)
                                //{
                                //    Returnvalue = 96001;
                                //}
                                //else if (noofdaysmoti < 0)
                                //{
                                //    Returnvalue = 96002;
                                //}
                            }
                                #endregion RfidExpiryDate

                                if (Convert.ToInt32(HttpContext.Current.Session["UserID"]) != 1 && Convert.ToString(HttpContext.Current.Session["UserName"]).ToUpper() != "SUPERADMIN")
                                {
                                    string LoginStatus = opration.ExecuteScalar4Command(string.Format("select count(*)  from tblusermaster a,tblUserDetail b, tbl_HRStaffnew c where a.status = 1 and a.userid = b.userid and a.username = staffuser and  isnull(iscancelled, 0) = 1 and a.userid={0}", Convert.ToInt32(HttpContext.Current.Session["UserID"])));
                                    if(Convert.ToInt32(LoginStatus) >0)
                                    {
                                        Returnvalue = 301;
                                    }
                                }
                            }                        
                    }
                    else
                    {
                       
                    }
                }
                else
                {
                    Returnvalue = -2;
                }
            }
            else
            {
                Returnvalue = -1;
            }
        }
       else
       {


           string Createdon = opration.ExecuteScalar4Command(string.Format(@"select top 1 convert(varchar,Createdon,21) from tblLoginDetails where username='{0}' 
 order by Createdon desc ", HttpContext.Current.Session["UserName"]));




 string srno = opration.ExecuteScalar4Command(string.Format(@" select top 1 (srno) from tblLoginDetails where username='{0}' and Createdon='{1}' 
 order by Createdon desc 
  ", HttpContext.Current.Session["UserName"], Createdon));


 string stime = opration.ExecuteScalar4Command(string.Format(@" select convert(varchar,logintime,21)   from tblLoginDetails where srno='{0}'
  ", srno));




 opration.ExecuteScalar4Command(string.Format(@" update  tblLoginDetails  set logouttime=getdate()
 where username='{0}' and Createdon='{1}' and srno={2}", HttpContext.Current.Session["UserName"], Createdon, srno));


 string Etime = opration.ExecuteScalar4Command(string.Format(@" select  convert(varchar,logouttime,21)   from tblLoginDetails where srno='{0}'
  ", srno));


 string diff = opration.ExecuteScalar4Command(string.Format(@" SELECT DATEDIFF(MINUTE, '{0}' , '{1}') AS MinuteDiff
  ", stime, Etime));


 opration.ExecuteScalar4Command(string.Format(@" update  tblLoginDetails  set MinuteDiff='{3}'
 where username='{0}' and Createdon='{1}' and srno={2}", HttpContext.Current.Session["UserName"], Createdon, srno, diff));


  Returnvalue=5;


 

            }
        }
        catch (Exception)
        {
            Returnvalue = -3;
        }
        return Returnvalue;
    }


    [WebMethod]
    public static Int32 studentSignIn(string UserName, string Password)
    {
       
        OperationClass moti_con = new OperationClass();
        Int32 Returnvalue = 0;
        try
        {
            string studentlogin = moti_con.ExecuteScalar4Command(string.Format(@"select logincode from tblstudentmaster where Student_Code={0}", UserName));
            string acadmicyy = moti_con.ExecuteScalar4Command(string.Format(@"select Max(Acadmic_Year) from tbladmissionfeemaster where applicant_type='{0}'  and isnull(IsCancelled,0)!=1 ", UserName));
            if (acadmicyy != "")
            {
                HttpContext.Current.Session["Year"] = acadmicyy;

                if (studentlogin == Password)
                {
                    string name = moti_con.ExecuteScalar4Command(string.Format(@" select (a.Name + ' ' + a.SurName) as Name from tblstudentmaster a,tbladmissionfeemaster b
   where convert(varchar,a.student_Code)=applicant_type and  Student_Code={0} and b.Acadmic_Year={1}", UserName, HttpContext.Current.Session["Year"]));
                    string Receipt = moti_con.ExecuteScalar4Command(string.Format(@"select Receipt_No from tbladmissionfeemaster where Applicant_type='{0}' and Acadmic_Year={1}",
     UserName, HttpContext.Current.Session["Year"]));


                    string class1 = moti_con.ExecuteScalar4Command(string.Format(@" select Class_Name  from tblstudentmaster a,tbladmissionfeemaster b
   where convert(varchar,a.student_Code)=applicant_type and  Student_Code={0} and b.Acadmic_Year={1}", UserName, HttpContext.Current.Session["Year"]));

                    string batch1 = moti_con.ExecuteScalar4Command(string.Format(@" select Batch_Code  from tblstudentmaster a,tbladmissionfeemaster b
   where convert(varchar,a.student_Code)=applicant_type and  Student_Code={0} and b.Acadmic_Year={1}", UserName, HttpContext.Current.Session["Year"]));

                    HttpContext.Current.Session["Receipt_No"] = Convert.ToString(Receipt);
                    DataTable dt = moti_con.GetTable4Command(string.Format(@"select acadmicyear,companycode,(select distinct trust from  tblorgmaster) trust, 
(select distinct orgname from  tblorgmaster) Sname from tblcompanymaster  where companycode={0}", acadmicyy));

                    //Track IPAddress moti_Anydevice start

                    bool GetLan = false;
                    string hostName = "";
                    string myIP = System.Web.HttpContext.Current.Request.ServerVariables["HTTP_X_FORWARDED_FOR"];
                    if (String.IsNullOrEmpty(myIP))
                        myIP = System.Web.HttpContext.Current.Request.ServerVariables["REMOTE_ADDR"];
                    if (string.IsNullOrEmpty(myIP))
                        myIP = System.Web.HttpContext.Current.Request.UserHostAddress;

                    if (string.IsNullOrEmpty(myIP) || myIP.Trim() == "::1")
                    {
                        GetLan = true;
                        myIP = string.Empty;
                    }
                    if (GetLan)
                    {
                        if (string.IsNullOrEmpty(myIP))
                        {
                            //This is for Local(LAN) Connected ID Address
                            hostName = Dns.GetHostName();
                            //Get Ip Host Entry
                            IPHostEntry ipHostEntries = Dns.GetHostEntry(hostName);
                            //Get Ip Address From The Ip Host Entry Address List
                            IPAddress[] arrIpAddress = ipHostEntries.AddressList;
                            try
                            {
                                myIP = arrIpAddress[arrIpAddress.Length - 1].ToString();
                            }
                            catch
                            {
                                try
                                {
                                    myIP = arrIpAddress[0].ToString();
                                }
                                catch
                                {
                                    try
                                    {
                                        arrIpAddress = Dns.GetHostAddresses(hostName);
                                        myIP = arrIpAddress[0].ToString();
                                    }
                                    catch
                                    {
                                        myIP = "127.0.0.1";
                                    }
                                }
                            }
                        }
                    }
                    moti_con.ExecuteScalar4Command(string.Format(@" insert into tblLoginDetails(UserName,IPaddress,LoginTime,Createdon ,createdBy,
                            Hostname,userId,GroupName) values('{0}','{1}',Getdate(),Getdate(),{2},'{3}',{4},'{5}')", Convert.ToString(name), myIP, UserName
                           , hostName, UserName, Convert.ToString(name)));
                    //Track IPAddress moti_Anydevice end
                    if (dt.Rows.Count > 0)
                    {
                        HttpContext.Current.Session["Studentname"] = Convert.ToString(name);
                        HttpContext.Current.Session["StudentCode"] = UserName;

                        HttpContext.Current.Session["class"] = Convert.ToString(class1);
                        HttpContext.Current.Session["batch"] = Convert.ToString(batch1);

                        HttpContext.Current.Session["acadmicyear"] = Convert.ToString(dt.Rows[0]["acadmicyear"]);
                        HttpContext.Current.Session["Year"] = Convert.ToString(dt.Rows[0]["companycode"]);
                        HttpContext.Current.Session["Sname"] = Convert.ToString(dt.Rows[0]["Sname"]);
                        HttpContext.Current.Session["trust"] = Convert.ToString(dt.Rows[0]["trust"]);

                        //------------moti start--
                        HttpCookie mymoti = new HttpCookie("myCookie");

                        //Add key-values in the cookie
                        mymoti.Values.Add("Studentname", HttpContext.Current.Session["Studentname"].ToString());
                        mymoti.Values.Add("AC", HttpContext.Current.Session["acadmicyear"].ToString());
                        mymoti.Values.Add("StudentCode", HttpContext.Current.Session["StudentCode"].ToString());
                        mymoti.Values.Add("class", HttpContext.Current.Session["class"].ToString());
                        mymoti.Values.Add("batch", HttpContext.Current.Session["batch"].ToString());
                        mymoti.Values.Add("Year", HttpContext.Current.Session["Year"].ToString());
                        mymoti.Values.Add("Sname", HttpContext.Current.Session["Sname"].ToString());
                        mymoti.Values.Add("trust", HttpContext.Current.Session["trust"].ToString());
                        //mymoti.Expires.AddDays(1);
                        mymoti.Expires.AddMinutes(1);

                        //Most important, write the cookie to client.
                        HttpContext.Current.Response.Cookies.Add(mymoti);
                        //------------moti end--
                        Returnvalue = 400;
                    }
                }
            }           
            else
            {
                if (studentlogin == "" && studentlogin == null)
                {
                    Returnvalue = -1;
                }
                else
                {
                    if (studentlogin != Password)
                    {
                        Returnvalue = -2;
                    }
                    else if (acadmicyy == "" || acadmicyy==null)
                    {
                        Returnvalue = 143;
                    }
                    else
                    {
                        Returnvalue = -3;
                    }
                }
            }
        }
        catch (Exception)
        {
            Returnvalue = -3;
        }
        return Returnvalue;
    }



    [WebMethod]
    public static Int32 TeacherSignIN(string UserName, string Password)
    {

        OperationClass op = new OperationClass();
        Int32 Returnvalue = 0;
        try
        {
            // string studentlogin = op.ExecuteScalar4Command(string.Format(@"select StaffPassword from tbl_HRStaffnew where StaffUSer='{0}'", UserName));
            string studentlogin = op.ExecuteScalar4Command(string.Format(@"select StaffPassword from tbl_HRStaffnew a,tbl_HRInterviewMasternew b where a.Staff_ID=b.Id and b.StaffType='TEACHING' and StaffUSer='{0}'", UserName));

            if (studentlogin == Password)
            {
                string name = op.ExecuteScalar4Command(string.Format(@"Select name from tbl_HRInterviewMasternew where ID=(Select Staff_ID from tbl_HRStaffnew where StaffUSer='{0}' and StaffPassword='{1}')", UserName, Password));
                //  string Receipt = op.ExecuteScalar4Command(string.Format(@"select Receipt_No from tbladmissionfeemaster where Applicant_type='{0}' and Acadmic_Year=(select max(Acadmic_Year) from tblstudentmaster where Student_Code={0})", UserName));
                //  HttpContext.Current.Session["Receipt_No"] = Convert.ToString(Receipt);
                string staffid = op.ExecuteScalar4Command(string.Format(@"Select ID from tbl_HRInterviewMasternew where ID=(Select Staff_ID from tbl_HRStaffnew where StaffUSer='{0}' and StaffPassword='{1}')", UserName, Password));
                DataTable dt = op.GetTable4Command(string.Format(@"select acadmicyear,companycode,(select distinct trust from  tblorgmaster) trust, (select distinct orgname from  tblorgmaster) Sname from tblcompanymaster  where isselected=1"));
                if (dt.Rows.Count > 0)
                {
                    HttpContext.Current.Session["StaffName"] = Convert.ToString(name);
                    HttpContext.Current.Session["StaffID"] = staffid;
                    HttpContext.Current.Session["acadmicyear"] = Convert.ToString(dt.Rows[0]["acadmicyear"]);
                    HttpContext.Current.Session["Year"] = Convert.ToString(dt.Rows[0]["companycode"]);
                    HttpContext.Current.Session["Sname"] = Convert.ToString(dt.Rows[0]["Sname"]);
                    HttpContext.Current.Session["trust"] = Convert.ToString(dt.Rows[0]["trust"]);
                    Returnvalue = 600;
                }
            }
            else
            {
                if (studentlogin == "" && studentlogin == null)
                {
                    Returnvalue = -1;
                }
                else
                {
                    if (studentlogin != Password)
                    {
                        Returnvalue = -2;
                    }
                    else
                    {
                        Returnvalue = -3;
                    }
                }
            }
        }
        catch (Exception)
        {
            Returnvalue = -3;
        }
        return Returnvalue;
    }


    [WebMethod]
    public static Int32 nonTeacherSignIN(string UserName, string Password)
    {

        OperationClass op = new OperationClass();
        Int32 Returnvalue = 0;
        try
        {
            //  string studentlogin = op.ExecuteScalar4Command(string.Format(@"select StaffPassword from tbl_HRStaffnew where StaffUSer='{0}'", UserName));
            string studentlogin = op.ExecuteScalar4Command(string.Format(@"select StaffPassword from tbl_HRStaffnew a,tbl_HRInterviewMasternew b where a.Staff_ID=b.Id  and StaffUSer='{0}'", UserName));


            if (studentlogin == Password)
            {
                string name = op.ExecuteScalar4Command(string.Format(@"Select name from tbl_HRInterviewMasternew where ID=(Select Staff_ID from tbl_HRStaffnew where StaffUSer='{0}' and StaffPassword='{1}')", UserName, Password));
                //  string Receipt = op.ExecuteScalar4Command(string.Format(@"select Receipt_No from tbladmissionfeemaster where Applicant_type='{0}' and Acadmic_Year=(select max(Acadmic_Year) from tblstudentmaster where Student_Code={0})", UserName));
                //  HttpContext.Current.Session["Receipt_No"] = Convert.ToString(Receipt);
                string staffid = op.ExecuteScalar4Command(string.Format(@"Select ID from tbl_HRInterviewMasternew where ID=(Select Staff_ID from tbl_HRStaffnew where StaffUSer='{0}' and StaffPassword='{1}')", UserName, Password));
                DataTable dt = op.GetTable4Command(string.Format(@"select acadmicyear,companycode,(select distinct trust from  tblorgmaster) trust, (select distinct orgname from  tblorgmaster) Sname from tblcompanymaster  where isselected=1"));
                if (dt.Rows.Count > 0)
                {
                    HttpContext.Current.Session["StaffName"] = Convert.ToString(name);
                    HttpContext.Current.Session["StaffID"] = staffid;
                    HttpContext.Current.Session["acadmicyear"] = Convert.ToString(dt.Rows[0]["acadmicyear"]);
                    HttpContext.Current.Session["Year"] = Convert.ToString(dt.Rows[0]["companycode"]);
                    HttpContext.Current.Session["Sname"] = Convert.ToString(dt.Rows[0]["Sname"]);
                    HttpContext.Current.Session["trust"] = Convert.ToString(dt.Rows[0]["trust"]);
                    Returnvalue = 500;
                }
            }
            else
            {
                if (studentlogin == "" && studentlogin == null)
                {
                    Returnvalue = -1;
                }
                else
                {
                    if (studentlogin != Password)
                    {
                        Returnvalue = -2;
                    }
                    else
                    {
                        Returnvalue = -3;
                    }
                }
            }
        }
        catch (Exception)
        {
            Returnvalue = -3;
        }
        return Returnvalue;
    }

}
