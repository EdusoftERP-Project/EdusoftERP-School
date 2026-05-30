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
using System.Text;
using System.IO;


public partial class HR_Relieving : System.Web.UI.Page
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
    public static string NewReleivingEntry(string ID, string Name, string Date) 
    {
        string strResult = string.Empty;
        string qry = "";
        OperationClass operation = new OperationClass();

        qry = string.Format(@"IF NOT EXISTS (SELECT * FROM tbl_HRReleiving WHERE StaffID = '{0}') BEGIN INSERT INTO tbl_HRReleiving 
(StaffID,RelivingDate, CreatedOn, CreatedBy) VALUES ({0},'{2}',GETDATE(), '{1}') Select 100 END ELSE BEGIN SELECT 100 END",
ID, Convert.ToInt32(HttpContext.Current.Session["UserID"].ToString()),Date);

        strResult = operation.ExecuteScalar4Command(qry);

        if (strResult == "100")
        {
            CreateHtmlExp(ID, Name);
        }

        return strResult;
    }


    public static void CreateHtmlExp(string ID, string Name)
    {
        OperationClass operation = new OperationClass();
        StringBuilder sb = new StringBuilder();
        try
        {
//            DataTable dt = operation.GetTable4Command(string.Format(@"Select a.Name,a.Post,Convert(varchar(10),c.Joining_Date,103) Joining_Date,d.Last_Date,
//d.Resignation_Date,e.RelivingDate from tbl_HRInterviewMasternew a,tbl_HRExperience b, tbl_HROfferLatter c,tbl_HRresignation d,tbl_HRReleiving e
//where a.ID=b.ExperienceId and a.ID=e.StaffID and a.ID=d.StaffID and a.ID=c.Candidate_Id and a.ID='{0}'", ID));

            DataTable dt = operation.GetTable4Command(string.Format(@"select distinct (a.name), Convert(varchar(10),a.Interview_Date,103) Joining_Date,
Convert(varchar(10),c.Lastdate,103) Last_Date,Convert(varchar(10),c.Date,103) Resignation_Date ,
d.RelivingDate from tbl_HRInterviewMasternew a  ,tblresignationletter c,tbl_HRReleiving d
where  a.Id=d.StaffID and a.Name=c.Name and  a.ID='{0}'", ID));

            DataTable orgdt = operation.GetTable4Command(string.Format(@"Select * from tblCompanyMaster where CompanyCode={0}", HttpContext.Current.Session["year"]));

            DateTime joingdate = DateTime.ParseExact(dt.Rows[0]["Joining_Date"].ToString(), "dd/MM/yyyy", CultureInfo.InvariantCulture);
            string formattedjoining = joingdate.ToString("MMM,yyyy");

            DateTime ladtdate = DateTime.ParseExact(dt.Rows[0]["Last_Date"].ToString(), "dd/MM/yyyy", CultureInfo.InvariantCulture);
            string formattedlast = ladtdate.ToString("MMM,yyyy");

            DateTime releavedate = DateTime.ParseExact(dt.Rows[0]["RelivingDate"].ToString(), "dd/MM/yyyy", CultureInfo.InvariantCulture);
            string formattedreleave = releavedate.ToString("dd MMM,yyyy"); 

            sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            sb.Append("<Html><head>");
            sb.Append("<style type=\"text/css\">");
            sb.Append(".tdleft { border: solid 1px; border-left: none;}");
            sb.Append(".tdtop { border: solid 1px; border-top: none;}");
            sb.Append(".tdtopleft{border: solid 1px; border-left: none;border-top: none;}");
            sb.Append(".tdall{border: solid 1px;}");
            sb.Append(".tdbottomleft{border: solid 1px; border-bottom: none; border-left: none;}");

            sb.Append("</style>");
            sb.Append("</head>");

            sb.Append("<div style='font-size: 15.0px; font-family:Calibri; border: 1px; border-style: solid;' >");
            sb.Append("<div align='center' style='margin-bottom: 5px; margin-top: 5px; margin-right:10px;margin-left:10px;'>");
            sb.Append("<table border='0' cellSpacing='0' cellPadding='0' style='font-size:14.0pt;font-family:Book Antiqua;width:100%;'>");

            //sb.Append("<tr>");
            //sb.Append("<td style='align:center;text-align:center;width:25%'></td>");
            //sb.Append("<td style='align:center;text-align:center;width:50%'>" + orgdt.Rows[0]["trustname"] + "</td>");
            //sb.Append("<td style='align:center;text-align:center;width:25%'></td>");
            //sb.Append("</tr>");
            sb.Append("<tr>");
            sb.Append("<td style='align:center;text-align:center;width:20%'></td>");
            sb.Append("<td style='align:center;text-align:center;width:50%'>" + orgdt.Rows[0]["CompanyName"] + "</td>");
            sb.Append("<td style='align:center;text-align:center;width:25%'></td>");
            sb.Append("</tr>");
            sb.Append("<tr>");
            sb.Append("<td style='align:center;text-align:center;width:20%'></td>");
            sb.Append("<td style='align:center;text-align:center;width:50%'>" + orgdt.Rows[0]["Address"] + "<br/></td>");
            sb.Append("<td style='align:center;text-align:center;width:25%'></td>");
            sb.Append("</tr>");
            sb.Append("</table>");

            sb.Append("<table border='0' cellSpacing='0' cellPadding='0' style='font-size:14.0pt;font-family:Book Antiqua;width:100%;'>");
            sb.Append("<tr>");
            sb.Append("<td>Dear "+Name+",</td>");
            sb.Append("</tr>");
            sb.Append("<tr>");
            sb.Append("<td><br/></td>");
            sb.Append("</tr>");

            sb.Append("<tr>");
            sb.Append("<td><p>This is to acknowledge the receipt of your resignation letter dated " + dt.Rows[0]["Resignation_Date"] + " .</p></td><br/><br/>");
            sb.Append("</tr>");
            sb.Append("<tr>");
            sb.Append("<td><br/></td>");
            sb.Append("</tr>");

            sb.Append("<tr>");
            sb.Append("<td><p>While accepting the same, we thank you very much for the close association you had with us during the tenture from <b>" + formattedjoining + "</b> to <b>" + formattedlast + "</b>. </p></td><br/><br/>");
            sb.Append("</tr>");
            sb.Append("<tr>");
            sb.Append("<td><br/></td>");
            sb.Append("</tr>");

            sb.Append("<tr>");
            sb.Append("<td><p>You have been relieved from your services with the effect from the closing working hour of <b>" + formattedreleave + "</b> .</p></td><br/><br/>");
            sb.Append("</tr>");
            sb.Append("<tr>");
            sb.Append("<td><br/></td>");
            sb.Append("</tr>");

            sb.Append("<tr>");
            sb.Append("<td><p>We wish you all the best in his future endeavours.<br/></p></td>");
            sb.Append("</tr>");
            sb.Append("<tr>");
            sb.Append("<td><br/><br/><br/><br/></td>");
            sb.Append("</tr>");


            sb.Append("<tr>");
            sb.Append("<br/><td>Regards</td>");
            sb.Append("</tr>");
            sb.Append("<tr>");
            sb.Append("<td><br/><br/></td>");
            sb.Append("</tr>");
            sb.Append("<tr>");
            sb.Append("<td>______________________</td>");
            sb.Append("</tr>");
            sb.Append("<tr>");
            sb.Append("<td><br/></td>");
            sb.Append("</tr>");

            sb.Append("</table>");


            FileInfo ff1 = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/RelivingLetter.html"));
            if (ff1.Exists)
                ff1.Delete();


            using (StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/RelivingLetter.html"), false))
            {
                sw.Write(sb);
                sw.Close();
            }
        }
        catch (Exception acc)
        {
        }
       
    }


    [WebMethod]
    public static IList<BusinessEntities> GetReleavingData(string StartDate, string EndDate) 
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();

        DateTime date1 = DateTime.ParseExact(StartDate, "dd/MM/yyyy", CultureInfo.InvariantCulture);
        string datestart = date1.ToString("MM/dd/yyyy");

        DateTime date2 = DateTime.ParseExact(EndDate, "dd/MM/yyyy", CultureInfo.InvariantCulture);
        string dateend = date2.ToString("MM/dd/yyyy");

        string SelectStatement = string.Format(@"Select b.Name,b.Post,a.Reason,a.ApprovedBy,c.RelivingDate  
from tblresignationletter a,tbl_HRInterviewMasternew b,tbl_HRReleiving c
where a.Teacher_Code=b.ID and DATEDIFF(d,Convert(varchar(10),a.Created_On,101),'{0}')<=0 and DATEDIFF(d,Convert(varchar(10),a.Created_On,101),'{1}')>=0  and c.StaffID=b.ID
order by Date desc", datestart, dateend);

        DataTable dt = operation.GetTable4Command(SelectStatement);

        if (dt.Rows.Count > 0)
        {
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                BusinessEntities business = new BusinessEntities();
                business.Date = dt.Rows[i]["RelivingDate"].ToString();
                business.Name = dt.Rows[i]["Name"].ToString();
                business.GroupName = dt.Rows[i]["Post"].ToString();
                business.Address = dt.Rows[i]["Reason"].ToString();
                business.ColAddress = dt.Rows[i]["ApprovedBy"].ToString();
                ilist.Add(business);
            }
        }

        createHTMLReleavingReport(dt);

        return ilist;
    }

    public static void createHTMLReleavingReport(DataTable dt) 
    {
        OperationClass operation = new OperationClass();
        StringBuilder sb = new StringBuilder();
        try
        {
            DataTable orgdt = operation.GetTable4Command(string.Format(@"Select * from tblCompanyMaster where CompanyCode={0}", HttpContext.Current.Session["year"]));

            sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            sb.Append("<Html><head>");
            sb.Append("<style type=\"text/css\">");
            sb.Append(".tdleft { border: solid 1px; border-left: none;}");
            sb.Append(".tdtop { border: solid 1px; border-top: none;}");
            sb.Append(".tdtopleft{border: solid 1px; border-left: none;border-top: none;}");
            sb.Append(".tdall{border: solid 1px;}");
            sb.Append(".tdbottomleft{border: solid 1px; border-bottom: none; border-left: none;}");

            sb.Append("</style>");
            sb.Append("</head>");

            sb.Append("<div style='font-size: 15.0px; font-family:Calibri; border: 1px; border-style: solid;' >");
            sb.Append("<div align='center' style='margin-bottom: 5px; margin-top: 5px; margin-right:10px;margin-left:10px;'>");
            sb.Append("<table border='0' cellSpacing='0' cellPadding='0' style='font-size:14.0pt;font-family:Book Antiqua;width:100%;'>");

            //sb.Append("<tr>");
            //sb.Append("<td style='align:center;text-align:center;width:25%'></td>");
            //sb.Append("<td style='align:center;text-align:center;width:50%'>" + orgdt.Rows[0]["trustname"] + "</td>");
            //sb.Append("<td style='align:center;text-align:center;width:25%'></td>");
            //sb.Append("</tr>");
            sb.Append("<tr>");
            sb.Append("<td style='align:center;text-align:center;width:20%'></td>");
            sb.Append("<td style='align:center;text-align:center;width:50%'>" + orgdt.Rows[0]["CompanyName"] + "</td>");
            sb.Append("<td style='align:center;text-align:center;width:25%'></td>");
            sb.Append("</tr>");
            sb.Append("<tr>");
            sb.Append("<td style='align:center;text-align:center;width:20%'></td>");
            sb.Append("<td style='align:center;text-align:center;width:50%'>" + orgdt.Rows[0]["Address"] + "<br/></td>");
            sb.Append("<td style='align:center;text-align:center;width:25%'></td>");
            sb.Append("</tr>");
            sb.Append("<tr>");
            sb.Append("<td style='align:center;text-align:center;width:50%' colspan='3'><br/>RELIEVING REPORT</td>");
            sb.Append("</tr>");
            sb.Append("</table>");

            sb.Append("<table border='1' cellSpacing='0' cellPadding='0' style='font-size:14.0pt;font-family:Book Antiqua;width:100%;'>");
            sb.Append("<tr></br>");
            sb.Append("<td style='font-weight:bold;'>Sr No</td>");
            sb.Append("<td style='font-weight:bold;'>Relieving Date</td>");
            sb.Append("<td style='font-weight:bold;'>Staff Name</td>");
            sb.Append("<td style='font-weight:bold;'>Designation</td>");
            sb.Append("<td style='font-weight:bold;'>Reason</td>");
            sb.Append("<td style='font-weight:bold;'>Approved By</td>");
            sb.Append("</tr>");

            int srno = 1;
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                sb.Append("<tr>");
                sb.Append("<td>" + srno + "</td>");
                sb.Append("<td>" + dt.Rows[i]["RelivingDate"] + "</td>");
                sb.Append("<td>" + dt.Rows[i]["Name"] + "</td>");
                sb.Append("<td>" + dt.Rows[i]["Post"] + "</td>");
                sb.Append("<td>" + dt.Rows[i]["Reason"].ToString().ToUpper() + "</td>");
                sb.Append("<td>" + dt.Rows[i]["Approvedby"].ToString().ToUpper() + "</td>");
                sb.Append("<tr>");
            }

            sb.Append("</table>");

            FileInfo ff1 = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/StaffResignationReport.html"));
            if (ff1.Exists)
                ff1.Delete();


            using (StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/StaffResignationReport.html"), false))
            {
                sw.Write(sb);
                sw.Close();
            }

        }
        catch (Exception acc)
        { }
      

    }

    [WebMethod]
    public static List<string> GetStaffName(string Name)
    {
        List<string> ilist = new List<string>();
        OperationClass op = new OperationClass();
        string FullName = string.Empty;
        string sql = string.Empty;
        DataTable dt;
        try
        {
            sql = string.Format(@"SELECT a.Name, a.Gender, a.MarritalStatus,a.Email,a.ContactNo,a.Address,a.Education,a.Id as 'Staff_Id',a.Experience,a.Post
FROM tbl_HRInterviewMasternew a,tbl_HRstaffnew b where a.Name like '{0}%'  and  isnull(iscancelled,0)!=1 and a.ID=b.Staff_ID  ", Name);
            dt = op.GetTable4Command(sql);

            foreach (DataRow row in dt.Rows)
            {

                if (row["Gender"].ToString() == "1")
                {
                    // Male 
                    FullName = "MR. " + row["Name"].ToString().ToUpper();
                    ilist.Add(FullName + " | " + row["Address"].ToString() + " | " + row["ContactNo"].ToString() + " | "
                    + row["Email"].ToString() + " | " + row["Gender"].ToString() + " | " + row["MarritalStatus"].ToString() + " | " + row["Education"].ToString() + " | " + row["Staff_Id"].ToString() + " | " + row["Post"].ToString());
                }
                else
                {
                    // Female
                    if (row["MarritalStatus"].ToString() == "1")
                    {
                        // Married
                        FullName = "MRS. " + row["Name"].ToString().ToUpper();
                        ilist.Add(FullName + " | " + row["Address"].ToString() + " | " + row["ContactNo"].ToString() + " | "
                           + row["Email"].ToString() + " | " + row["Gender"].ToString() + " | " + row["MarritalStatus"].ToString() + " | " + row["Education"].ToString() + " | " + row["Staff_Id"].ToString() + " | " + row["Post"].ToString());
                    }
                    else
                    {
                        // Unmarried
                        FullName = "MISS. " + row["Name"].ToString().ToUpper();
                        ilist.Add(FullName + " | " + row["Address"].ToString() + " | " + row["ContactNo"].ToString() + " | "
                     + row["Email"].ToString() + " | " + row["Gender"].ToString() + " | " + row["MarritalStatus"].ToString() + " | " + row["Education"].ToString() + " | " + row["Staff_Id"].ToString() + " | " + row["Post"].ToString());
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