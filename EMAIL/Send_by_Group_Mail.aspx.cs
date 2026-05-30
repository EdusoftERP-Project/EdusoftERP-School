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
using System.Net.Mail;
using System.Web.Services;
using System.Collections.Generic;


public partial class SMS_Send_by_Group : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

    }

    //    protected void ddlGroup_SelectedIndexChanged(object sender, EventArgs e)
    //    {
    //        txtmessage.Text = "";
    //        txtSubject.Text = "";
    //        txtemail.Text = "";
    //        if (ddlGroup.SelectedValue == "select")
    //        {
    //            txtemail.Text = "";
    //        }
    //        {
    //            try
    //            {
    //                OperationClass opration = new OperationClass();
    //                //Connection c = new Connection();
    //                //con = c.GetConnection();
    //                string query = string.Format(@"select GroupMemberEmail from tblGroupMemberMaster
    //where GroupId={0}", ddlGroup.SelectedValue);
    //                DataTable email = opration.GetTable4Command(query);
    //                foreach (DataRow rows in email.Rows)
    //                {
    //                    if (txtemail.Text == "")
    //                    {
    //                        txtemail.Text = Convert.ToString(rows["GroupMemberEmail"]);
    //                    }
    //                    else
    //                    {
    //                        txtemail.Text = txtemail.Text + "," + Convert.ToString(rows["GroupMemberEmail"]);

    //                    }
    //                }
    //            }
    //            catch (Exception w)
    //            {


    //            }
    //        }
    //    }
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        string to = Request.Form[txtemail.UniqueID];// txtemail.Text;
        string subj = txtSubject.Text;
        string body = txtmessage.Text;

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
            Label1.Text = "mail send Sucessfully";
            txtmessage.Text = "";
            txtemail.Text = "";
            txtSubject.Text = "";
        }
        catch (Exception ex)
        {
            Label1.Text = "" + ex.ToString();
        }

        txtmessage.Text = "";
        txtemail.Text = "";
    }


    //protected void ddlGroup_DataBound(object sender, EventArgs e)
    //{
    //    ddlGroup.Items.Insert(0, new ListItem("--SELECT--", "0"));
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
    public static List<string> GetEmailId(int id)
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
                    if (rows["GroupMemberEmail"] == "" || rows["GroupMemberEmail"] == null || rows["GroupMemberEmail"] == System.DBNull.Value)
                    { }
                    else
                        ilist.Add(Convert.ToString(rows["GroupMemberEmail"]) + ",");
                }

            }
        }

        return ilist;

    }
}
