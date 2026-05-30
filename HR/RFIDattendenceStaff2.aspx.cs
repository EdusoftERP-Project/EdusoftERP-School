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
using System.Net;
using System.Diagnostics;
using System.Xml;
using System.Text.RegularExpressions;

public partial class HR_RFIDattendenceStaff2 : System.Web.UI.Page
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
    public static string GetStudentDetails(string date)
  {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        string strResult = "";
        string phone = "";                                                    

        //string inc = "";
        string message = "";
        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            opration.AcadmicYear();
        try
        {
            DateTime dateAttendence = DateTime.ParseExact(date, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);

            date = DateTime.Now.ToString("dd/MM/yyyy");
            var str = date;

            var charsToRemove = new string[] { "/20", "/" };
            foreach (var c in charsToRemove)
            {
                str = str.Replace(c, string.Empty);
            }

            str = "Data" + str;

            string insertrfid = "";

            insertrfid = string.Format(@"BULK INSERT temprfid FROM 'C:\iodata\{0}.txt' WITH (FIELDTERMINATOR = ',', ROWTERMINATOR ='\n')", str);

            strResult = opration.ExecuteScalar4Command(insertrfid);

            string iodata = "";
            string datee = Convert.ToString(date);
            //datee = datee.Replace("/2017", "/17");
            //iodata = string.Format(@"select * from temprfid where date='{0}'", datee);


            string dateenew = datee.Substring(0, 6);
            dateenew += datee.Substring(8, 2);

           


            iodata = string.Format(@"select * from temprfid where date='{0}'", dateenew);
           
            DataTable iodatatable = opration.GetTable4Command(iodata);

           

            if (iodatatable.Rows.Count > 0)
            {
                foreach (DataRow row in iodatatable.Rows)
                {
                   string getstudent = "";
                    string monthnumber = "";
                    string month = "";

                    //DateTime time = Convert.ToDateTime(Convert.ToString(row["time"]));
                    //TimeSpan BatchOneMinStart = TimeSpan.Parse("06:55");
                    //TimeSpan BatchOneMaxStart = TimeSpan.Parse("07:15");
                    //TimeSpan BatchOneMinEnd = TimeSpan.Parse("12:00");
                    //TimeSpan BatchOneMaxEnd = TimeSpan.Parse("15:00");

                    //TimeSpan BatchTwoMinStart = TimeSpan.Parse("12:30");
                    //TimeSpan BatchTwoMaxStart = TimeSpan.Parse("12:45");
                    //TimeSpan BatchTwoMinEnd = TimeSpan.Parse("06:10");
                    TimeSpan BatchTwoMaxEnd = TimeSpan.Parse("12:00");

                    //TimeSpan now = DateTime.Now.TimeOfDay;                  
                    TimeSpan punchtime = TimeSpan.Parse(Convert.ToString(row["time"]));


                    DataTable student = new DataTable();

//                    getstudent = string.Format(@"select Student_Code,a.Roll_Number,Batch_Code,Class_name,Division,convert(varchar,Self_Moblie_Number) 'contact' 
//from tbladmissionfeemaster a,tblstudentmaster b 
//where a.Applicant_type!='NEW' and a.Applicant_type=CONVERT(varchar,Student_Code) and a.Acadmic_Year=7 and Ref_No = '{0}'",
//Convert.ToString(row["rfid"]), HttpContext.Current.Session["year"]);

                    //inc = string.Format(@"select intime,candidate_id,rfid_no from tblstaffattendencedetailsIn where  rfid_no={1}");

//                    getstudent = string.Format(@"select candidate_id,a.name 'StaffName',a.post 'POST',b.Rfid_No 'Rfid_no' from tbl_HRInterviewMaster a,tbl_HROfferLatter b 
//where a.id=b.candidate_id and Rfid_No='{0}'",Convert.ToString(row["rfid"]));


//                    getstudent = string.Format(@"select a.name 'StaffName',a.post 'POST',c.Rfid_No 'Rfid_no' from tbl_HRInterviewMaster a,tblstaffRFIDentry c
//where a.name=c.member_name and c.Rfid_No='{0}'", Convert.ToString(row["rfid"]));

                    getstudent = string.Format(@"select b.candidate_id,a.name 'StaffName',a.post 'POST',c.Rfid_No 'Rfid_no' from tbl_HRInterviewMaster a,
 tbl_HROfferLatter b,tblstaffRFIDentry c
where a.name=c.member_name and b.c_name=c.member_name  and c.Rfid_No='{0}' ", Convert.ToString(row["rfid"]));


                    

              

                    student = opration.GetTable4Command(getstudent);



                    if (student.Rows.Count > 0)
                    {
                        foreach (DataRow rr in student.Rows)
                        {
                          String datetoday = Convert.ToString(date);
                          string name = Convert.ToString(rr["StaffName"]);



                            char delimiter = '/';
                            String[] substrings = datetoday.Split(delimiter);
                            monthnumber = Convert.ToString(substrings[1]);

                            if (monthnumber == "01")
                                month = "January";
                            else if (monthnumber == "02")
                                month = "February";
                            else if (monthnumber == "03")
                                month = "March";
                            else if (monthnumber == "04")
                                month = "April";
                            else if (monthnumber == "05")
                                month = "May";
                            else if (monthnumber == "06")
                                month = "June";
                            else if (monthnumber == "07")
                                month = "July";
                            else if (monthnumber == "08")
                                month = "August";
                            else if (monthnumber == "09")
                                month = "September";
                            else if (monthnumber == "10")
                                month = "October";
                            else if (monthnumber == "11")
                                month = "November";
                            else if (monthnumber == "12")
                                month = "December";

                            string selectstatement = "";

                            selectstatement = string.Format(@"if not exists
(select * from tblstaffattendencedetailsIn where candidate_id={0} and Acadmic_year=7 and convert(varchar,AttendenceDate,103)=convert(varchar,getdate(),103))
begin insert into tblstaffattendencedetailsIn (
candidate_id,Emp_Name,Acadmic_year,Present,attendenceDate,Day_status,AttendenceMonth,Created_on,Created_by,Rfid_no,InTime)values
({0},'{1}',{2},'P',getdate(),1,'{3}',getdate(),'{4}','{5}','{6}')select manger_no from tblorgmaster
end else begin select -2 end", Convert.ToString(rr["candidate_id"]), Convert.ToString(rr["StaffName"]),
Convert.ToInt32(HttpContext.Current.Session["Year"]), month, Convert.ToInt32(HttpContext.Current.Session["UserID"]), Convert.ToString(rr["Rfid_no"]),
punchtime);



                            //                            selectstatement = string.Format(@"if not exists
                            //(select * from tblstudentattendencedetails where StudentCode={1} and Acadmic_year=7 and convert(varchar,AttendenceDate,103)=convert(varchar,getdate(),103))
                            //begin insert into tblstudentattendencedetails (
                            //Batch_Code,StudentCode,Roll_Number,Acadmic_year,Present,AttendenceMonth,Created_on,Created_by,class_name,division,attendence_type,Day_status,attendenceDate,InTime)
                            //values('{0}',{1},{2},{3},'P','{5}',getdate(),{6},'{7}','{8}',{9},1,getdate(),'{12}')
                            //select convert(varchar,Self_Moblie_Number) 'contact' from tblstudentmaster where Student_Code={1}
                            //end else begin select -2 end", Convert.ToString(rr["Batch_Code"]), Convert.ToString(rr["Student_Code"]), Convert.ToString(rr["Roll_Number"]),
                            //Convert.ToInt32(HttpContext.Current.Session["Year"]), 'P', month, Convert.ToInt32(HttpContext.Current.Session["UserID"]),
                            //Convert.ToString(rr["Class_name"]), Convert.ToString(rr["Division"]), '1', Convert.ToString(date), date, punchtime);


                            strResult = opration.ExecuteScalar4Command(selectstatement);


                            if (strResult == "-2")
                            {
                                if (punchtime > BatchTwoMaxEnd)
                                {
                                    selectstatement = string.Format(@"if not exists
(select * from tblstaffattendencedetailsOUT where candidate_id={0} and Acadmic_year=7 and convert(varchar,AttendenceDate,103)=convert(varchar,getdate(),103))
begin insert into tblstaffattendencedetailsOUT (
candidate_id,Emp_Name,Acadmic_year,Present,attendenceDate,Day_status,AttendenceMonth,Created_on,Created_by,Rfid_no,OutTime)values
({0},'{1}',{2},'P',getdate(),1,'{3}',getdate(),'{4}','{5}','{6}')select manger_no from tblorgmaster
end else begin select -2 end", Convert.ToString(rr["candidate_id"]), Convert.ToString(rr["StaffName"]),
Convert.ToInt32(HttpContext.Current.Session["Year"]), month, Convert.ToInt32(HttpContext.Current.Session["UserID"]), Convert.ToString(rr["Rfid_no"]),
punchtime);


                                    //                                    selectstatement = string.Format(@"if not exists
                                    //(select * from tblstudentattendencedetailsOUT where StudentCode={1} and Acadmic_year=7 and convert(varchar,AttendenceDate,103)=convert(varchar,getdate(),103))
                                    //begin insert into tblstudentattendencedetailsOUT (
                                    //Batch_Code,StudentCode,Roll_Number,Acadmic_year,Present,AttendenceMonth,Created_on,Created_by,class_name,division,attendence_type,Day_status,attendenceDate,OutTime)
                                    //values('{0}',{1},{2},{3},'P','{5}',getdate(),{6},'{7}','{8}',{9},1,getdate(),'{12}') 
                                    //select convert(varchar,Self_Moblie_Number) 'contact' from tblstudentmaster where Student_Code={1} 
                                    //end else begin select -2 end", Convert.ToString(rr["Batch_Code"]), Convert.ToString(rr["Student_Code"]), Convert.ToString(rr["Roll_Number"]),
                                    //     Convert.ToInt32(HttpContext.Current.Session["Year"]), 'P', month, Convert.ToInt32(HttpContext.Current.Session["UserID"]),
                                    //     Convert.ToString(rr["Class_name"]), Convert.ToString(rr["Division"]), '1', Convert.ToString(date), date, punchtime);

                                    strResult = opration.ExecuteScalar4Command(selectstatement);
                                    if (strResult == "-2")
                                    {
                                    }

                                    else
                                    {
                                        phone = strResult;
                                        message = " Your Employee " + name + " checked out from School at" + Convert.ToString(row["time"]) + ".";

                                        string SMSUSER = ConfigurationManager.AppSettings["SMSUSER"].ToString();//"signumitechnology123@gmail.com";// use sender’s email id here..

                                        string SMSPWD = ConfigurationManager.AppSettings["SMSPWD"].ToString(); //"signum123"; // sender password here…

                                        string username = ConfigurationManager.AppSettings["SMSID"].ToString();

                                        string msg1 = message;

                                        msg1 = Regex.Replace(msg1, @"\r\n", @"%0A");
                                        string msg2 = phone;

                                        //Commented NK
                                        //msg2 = Regex.Replace(msg2, @"\r\n", @"%0A");
                                        //msg2 = Regex.Replace(msg2, @" ", @"");

                                        //Code NK
                                        msg2 = Regex.Replace(phone, @"\r\n", @"%0A");
                                        msg2 = Regex.Replace(phone, @" ", @"");

                                        // string url = string.Format(@"http://login.signumitechnology.com/mobicomm//submitsms.jsp?user=" + SMSUSER + "&key=da699b2799XX&mobile=" + msg2 + "&message=" + msg1 + "&senderid=" + SMSUSER + "&accusage=1");
                                        string url = string.Format(@"http://mobicomm.dove-sms.com/mobicomm//submitsms.jsp?user=Mishra&key=ed989ac038XX&mobile={1}&message={0}&senderid=IRISNL&accusage=1", msg1, msg2.Trim());
                                        string msg;

                                        if ((!(string.IsNullOrEmpty(msg2) & string.IsNullOrEmpty(msg1))))
                                        {
                                            MakeRequest(url, out msg);
                                            if (msg == "")
                                            {
                                                msg = "Message Send Sucessfully!!";
                                            }
                                        }


                                    }
                                
                                }
                                
                            }
                               
                         
                            else
                            {
                                phone = strResult;
                                message = " Your Employee " + name + " checked in into School at " + Convert.ToString(row["time"]) + " .";

                                string SMSUSER = ConfigurationManager.AppSettings["SMSUSER"].ToString();//"signumitechnology123@gmail.com";// use sender’s email id here..

                                string SMSPWD = ConfigurationManager.AppSettings["SMSPWD"].ToString(); //"signum123"; // sender password here…

                                string username = ConfigurationManager.AppSettings["SMSID"].ToString();

                                string msg1 = message;

                                msg1 = Regex.Replace(msg1, @"\r\n", @"%0A");
                                string msg2 = phone;

                                //Commented NK
                                //msg2 = Regex.Replace(msg2, @"\r\n", @"%0A");
                                //msg2 = Regex.Replace(msg2, @" ", @"");

                                //Code NK
                                msg2 = Regex.Replace(phone, @"\r\n", @"%0A");
                                msg2 = Regex.Replace(phone, @" ", @"");




                                //string url = string.Format(@"http://login.signumitechnology.com/mobicomm//submitsms.jsp?user=" + SMSUSER + "&key=da699b2799XX&mobile=" + msg2 + "&message=" + msg1 + "&senderid=" + SMSUSER + "&accusage=1");
                                string url = string.Format(@"http://mobicomm.dove-sms.com/mobicomm//submitsms.jsp?user=Mishra&key=ed989ac038XX&mobile={1}&message={0}&senderid=IRISNL&accusage=1", msg1, msg2.Trim());

                                string msg;

                                if ((!(string.IsNullOrEmpty(msg2) & string.IsNullOrEmpty(msg1))))
                                {
                                    MakeRequest(url, out msg);
                                    if (msg == "")
                                    {
                                        msg = "Message Send Sucessfully!!";
                                    }
                                } 
                            
                            }


                        }
                    }
                }
            }

        }
        catch (Exception m)
        {

        }
        finally
        {
            opration.ExecuteScalar4Command("truncate table temprfid");
        }

        return phone;
  }

    [WebMethod]
    public static string addTOSessionMobile(string data)
    {
        string returnStr = "a";
        try
        {

            string data1 = data.Replace(",", ",");
            // data1 = data1.Replace(",,", ",");
            //string[] array=data.Split();
            if (data1.Trim() == "")
            {
                returnStr = "100";
            }
            else
                HttpContext.Current.Session["phonedata"] = data1;
            HttpContext.Current.Session["MessageRFID"] = "Dear parent, your child has been checked in into School.";
        }
        catch (Exception ex)
        { }
        return returnStr;
    }

    public static void MakeRequest(string url, out string msg)
    {
        Stopwatch timer = new Stopwatch();
        msg = "";
        System.IO.StreamReader respBody = default(System.IO.StreamReader);
        System.Net.HttpWebRequest fr = default(System.Net.HttpWebRequest);
        string str = "";

        //Xml xml = new Xml();

        fr = (System.Net.HttpWebRequest)System.Net.HttpWebRequest.Create(url);


        try
        {
            if ((fr.GetResponse().ContentLength > 0))
            {
                respBody = new System.IO.StreamReader(fr.GetResponse().GetResponseStream());
                while (!respBody.EndOfStream)
                {
                    str = respBody.ReadToEnd();

                }

                XmlDocument xdoc = new XmlDocument();
                xdoc.LoadXml(str);

                XmlNode MyNode = xdoc.SelectSingleNode("smslist/error/error-description");
                msg = MyNode.InnerXml;
                respBody.Close();
            }
            else
            {
                msg = "Error Please Enter Valid Phone number and Message";
            }


        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);

        }
    }
}