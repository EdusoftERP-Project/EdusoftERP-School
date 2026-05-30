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
using System.Collections.Generic;
using System.Web.Services;
using System.Text.RegularExpressions;

public partial class SMS_Send_by_Group : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

    }

    //    protected void ddlGroup_SelectedIndexChanged(object sender, EventArgs e)
    //    {
    //        txtmessage.Text = "";
    //        txtContactNo.Text = "";
    //        try
    //        {
    //            OperationClass opration = new OperationClass();
    //            //Connection c = new Connection();
    //            //con = c.GetConnection();
    //            string query = string.Format(@"select GroupMemberPhoneNo from tblGroupMemberMaster
    //where GroupId={0}",ddlGroup.SelectedValue);
    //            DataTable PHNO = opration.GetTable4Command(query);
    //            foreach (DataRow rows in PHNO.Rows)
    //            {
    //                if (txtContactNo.Text == "")
    //                {
    //                    txtContactNo.Text = Convert.ToString(rows["GroupMemberPhoneNo"]);
    //                }
    //                else
    //                {
    //                    txtContactNo.Text = txtContactNo.Text + "," + Convert.ToString(rows["GroupMemberPhoneNo"]);

    //                }
    //            }
    //        }
    //        catch (Exception w)
    //        {


    //        }
    //    }
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        try
        {
            string SMSUSER = ConfigurationManager.AppSettings["SMSUSER"].ToString();//"signumitechnology123@gmail.com";// use sender’s email id here..

            string SMSPWD = ConfigurationManager.AppSettings["SMSPWD"].ToString(); //"signum123"; // sender password here…

            string username = ConfigurationManager.AppSettings["SMSID"].ToString();

            string msg1 = txtmessage.Text.Trim();
            //Regex.Replace(msg1,@"\r\n",@"%0A");
            msg1 = Regex.Replace(msg1, @"\r\n", @"%0A");
            //msg1=msg1.Replace(@"\r\n",@"%0A");
            //msg1 = msg1.Replace(@"\n", @"%0A");
            //string url = string.Format(@"http://mainadmin.dove-sms.com/sendsms.jsp?&user=" + SMSUSER + "&password=" + SMSPWD + "&senderid=" + username + "&mobiles=" + txtContactNo.Text.Trim() + "&sms=" + msg1);
            //string url = string.Format(@"http://mainadmin.dove-sms.com/sendsms.jsp?user=" + SMSUSER + "&password=" + SMSPWD + "&mobiles={0}&sms={1}&senderid=" + username + "", txtContactNo.Text, msg1);
            // string url = string.Format(@"http://businesslead.bulksmss.com/api/sendmsg.php?user=" + senderID + "&pass=" + senderPassword + "&sender=Signum&phone={0}&text={1} SMS&priority=ndnd&stype=normal", txtContactNo.Text, txtmessage.Text);


            //Code NK
            string url = string.Format(@"http://mobicomm.dove-sms.com/mobicomm//submitsms.jsp?user=Mishra&key=ed989ac038XX&mobile={1}&message={0}&senderid=IRISNL&accusage=1", msg1, txtContactNo.Text.Trim());


            WebRequest req = null;
            WebResponse res = null;
            req = WebRequest.Create(url);
            try
            {
                res = req.GetResponse();
                StreamReader reader = new StreamReader(res.GetResponseStream());
                Label1.Text = "Message Send Sucessfully ";
                res.Close();

            }
            catch (Exception eq)
            {
                Label1.Text = "Error While Sending Message " + eq;
            }

        }
        catch (Exception ex)
        {
            Console.WriteLine("StartSending0", ex.Message);
        }
    }

    protected void btnClear_Click(object sender, EventArgs e)
    {
        txtmessage.Text = "";
        txtContactNo.Text = "";
    }

    //[WebMethod]
    //public static List<string> getGroups1(string groupname, int id)
    //{
    //    List<string> ilist = new List<string>();
    //    OperationClass opration = new OperationClass();
    //    try
    //    {
    //        if (id == 0 || id == null)
    //        {
    //            string selectstatment = string.Format(@"SELECT GroupName,GroupId,GroupDescription FROM tblGroupNameMaster where lower(GroupName) like '{0}%' order by GroupName", groupname.ToLower());

    //            DataTable dt = opration.GetTable4Command(selectstatment);
    //            if (dt.Rows.Count > 0)
    //            {
    //                foreach (DataRow rows in dt.Rows)
    //                    ilist.Add(Convert.ToString(rows["GroupName"]).ToUpper() + "  |  " + Convert.ToString(rows["GroupId"]).ToUpper() + "  |  " + Convert.ToString(rows["GroupDescription"]).ToUpper());

    //            }
    //        }
    //        else if (id > 0)
    //        {
    //            string selectstatment = string.Format(@"SELECT GroupName,GroupId,GroupDescription FROM tblGroupNameMaster where GroupId = {0} ", id);
    //            DataTable dt = opration.GetTable4Command(selectstatment);
    //            if (dt.Rows.Count > 0)
    //            {
    //                foreach (DataRow rows in dt.Rows)
    //                    ilist.Add(Convert.ToString(rows["GroupName"]).ToUpper() + "  |  " + Convert.ToString(rows["GroupId"]).ToUpper() + "  |  " + Convert.ToString(rows["GroupDescription"]).ToUpper());
    //            }
    //        }
    //    }
    //    catch (Exception ex)
    //    { }



    //    return ilist;

    //}


    [WebMethod]
    public static List<BusinessEntities> getGroups(string groupname, int id)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            if (id == 0 || id == null)
            {
                string selectstatment = string.Format(@"SELECT GroupName,GroupId,GroupDescription FROM tblGroupNameMaster where lower(GroupName) like '{0}%' order by GroupName", groupname.ToLower());

                DataTable dt = opration.GetTable4Command(selectstatment);
                if (dt.Rows.Count > 0)
                {
                    foreach (DataRow row in dt.Rows)
                    {
                        BusinessEntities bussiness = new BusinessEntities();

                        bussiness.GroupId1 = Convert.ToInt32(row["GroupId"]);
                        bussiness.GroupName1 = Convert.ToString(row["GroupName"]);
                        bussiness.GroupDescription1 = Convert.ToString(row["GroupDescription"]);

                        ilist.Add(bussiness);
                    }
                }
            }
            else if (id > 0)
            {
                string selectstatment = string.Format(@"SELECT GroupName,GroupId,GroupDescription FROM tblGroupNameMaster where GroupId = {0} ", id);
                DataTable dt = opration.GetTable4Command(selectstatment);
                if (dt.Rows.Count > 0)
                {
                    foreach (DataRow row in dt.Rows)
                    {
                        BusinessEntities bussiness = new BusinessEntities();

                        bussiness.GroupId1 = Convert.ToInt32(row["GroupId"]);
                        bussiness.GroupName1 = Convert.ToString(row["GroupName"]);
                        bussiness.GroupDescription1 = Convert.ToString(row["GroupDescription"]);

                        ilist.Add(bussiness);
                    }
                }
            }
        }
        catch (Exception ex)
        {
        }
        return ilist;
    }
    [WebMethod]
    public static List<string> GetPhoneNumbers(int id)
    {
        List<string> ilist = new List<string>();
        OperationClass opration = new OperationClass();
        if (id > 0)
        {
            string selectstatment = string.Format(@"select * from tblGroupMemberMaster where GroupId={0}", id);

            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                {
                    if (rows["PhoneNo_Self"] == "" || rows["PhoneNo_Self"] == null || rows["PhoneNo_Self"] == System.DBNull.Value)
                    { }
                    else
                        ilist.Add(Convert.ToString(rows["PhoneNo_Self"]) + ",");
                }

            }
        }

        return ilist;

    }

}
