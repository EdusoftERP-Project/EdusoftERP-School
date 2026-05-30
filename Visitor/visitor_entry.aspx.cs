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
using System.IO;
using System.Text;
using System.Web.Services;
using System.Globalization;
using System.Threading;
using System;

public partial class Entry_visitor_entry : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        //if (Session["UserName"] == null)
        //{
        //    Response.Redirect("~/frmlogin.aspx", false);
        //    return;
        //}
        //if (Session["Acadmicyear"] == null)
        //{
        //    Response.Redirect("~/Master/CompanyMaster.aspx", false);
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
    public static string insertdetails(List<string> ilist)
    {
        string insertstatment = "";
        //string data = "";
        string result = "";
        OperationClass op = new OperationClass();
        try
        {
            if (ilist[1] != "null" && ilist[1] != "" && ilist[1] != "DD/MM/YYYY")
            {
                DateTime date = DateTime.ParseExact(ilist[1], "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                ilist[1] = date.ToString("MM/dd/yyyy");


            }
            else
            {

                ilist[1] = null;
            }
            if (ilist[0] == "1")
            {

                insertstatment = string.Format(@"insert into tblVisitorEntry
(Date1,Name,ContactNo,FromWhere,ToWhomMeet,Regarding,CardNo,Remarks,Visitor_In_Time,Visitor_Out_Time,Created_On,Created_by,
Academic_year,imagepath) 
values('{0}','{1}',{2},'{3}','{4}','{5}','{6}','{7}','{8}','{9}',GETDATE(),{11},{12},'{13}')
select @@identity", ilist[1], ilist[2], ilist[3], ilist[4], ilist[5], ilist[6], ilist[7], ilist[8], ilist[9], ilist[10], ilist[11], HttpContext.Current.Session["UserID"], HttpContext.Current.Session["Year"], ilist[12]);
                result = op.ExecuteScalar4Command(insertstatment);
                string ssdql = string.Format(@"select  isnull(CONVERT(varchar,Date1,103),'')Date1,Name,ContactNo,FromWhere,ToWhomMeet,Regarding,CardNo,Remarks,Visitor_In_Time,Visitor_Out_Time,Created_On,Created_by,(isnull(CONVERT(varchar,Date1,103),'')+' '+Visitor_In_Time)as date ,
Academic_year,imagepath,Visitor_ID from tblVisitorEntry where Visitor_ID='{0}' and Name='{1}' and Academic_year={2}", result, ilist[2], HttpContext.Current.Session["Year"]);
                DataTable dt = op.GetTable4Command(ssdql);
                HttpContext.Current.Session["visitor"] = dt;
            }
            else if (ilist[0] == "2")
            {
                insertstatment = string.Format(@"update tblVisitorEntry 
set Name='{0}',ContactNo={1},FromWhere='{2}',ToWhomMeet='{3}',Regarding='{4}',CardNo='{5}',Remarks='{6}',Visitor_In_Time='{7}',Visitor_Out_Time='{8}',
Academic_year={9},imagepath='{10}',ModifiedOn=GETDATE(),ModifiedBy={11},Date1='{12}' where Visitor_ID={13}; select 100;",
ilist[2], ilist[3], ilist[4], ilist[5], ilist[6], ilist[7], ilist[8], ilist[9], ilist[10],
HttpContext.Current.Session["Year"], ilist[12], HttpContext.Current.Session["UserID"].ToString(), ilist[1], ilist[11]);
                result = op.ExecuteScalar4Command(insertstatment);
                string sdql = string.Format(@"select  isnull(CONVERT(varchar,Date1,103),'')Date1,Name,ContactNo,FromWhere,ToWhomMeet,Regarding,CardNo,Remarks,Visitor_In_Time,Visitor_Out_Time,Created_On,Created_by,(isnull(CONVERT(varchar,Date1,103),'')+' '+Visitor_In_Time)as date ,
Academic_year,imagepath,Visitor_ID from tblVisitorEntry where Visitor_ID={0} and Name='{1}' and Academic_year={2}", ilist[11], ilist[2], HttpContext.Current.Session["Year"]);
                DataTable dtt = op.GetTable4Command(sdql);
                HttpContext.Current.Session["visitor"] = dtt;
            }
        }

        catch (Exception ex)
        {
            insertstatment = "error";
        }

        return result;

    }

    [WebMethod]
    public static List<BusinessEntities> GetExistingDetails(string code)
    {
        string insert = "";
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        DataTable dt = new DataTable();
        OperationClass op = new OperationClass();
        try
        {
            if (code == "0")
                insert = string.Format(@"select  Visitor_ID, isnull(CONVERT(varchar,Date1,103),'')Date1,upper(Name) Name, ContactNo, upper(FromWhere) FromWhere, upper(Regarding) Regarding, upper(ToWhomMeet) ToWhomMeet,CardNo,imagepath,upper(Remarks) Remarks, upper(Visitor_In_Time) Visitor_In_Time, upper(Visitor_Out_Time) Visitor_Out_Time  from tblVisitorEntry");
            else
                insert = string.Format(@"select Visitor_ID, isnull(CONVERT(varchar,Date1,103),'')Date1,Name,ContactNo,FromWhere,Regarding,ToWhomMeet,CardNo,imagepath,Remarks,Visitor_In_Time,Visitor_Out_Time from tblVisitorEntry where Visitor_ID={0} ", code);

            dt = op.GetTable4Command(insert);
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    BusinessEntities bs = new BusinessEntities();
                    bs.ID = Convert.ToInt32(dr["Visitor_ID"]);
                    bs.Date = Convert.ToString(dr["Date1"]);
                    bs.Name = Convert.ToString(dr["Name"]);
                    bs.ContactNo = Convert.ToString(dr["ContactNo"]);
                    bs.LocalAddress = Convert.ToString(dr["FromWhere"]);
                    bs.Publication = Convert.ToString(dr["Regarding"]);
                    bs.BranchName = Convert.ToString(dr["ToWhomMeet"]);
                    bs.ColAddress = Convert.ToString(dr["CardNo"]);
                    bs.Remarks = Convert.ToString(dr["Remarks"]);
                    bs.StartTime = Convert.ToString(dr["Visitor_In_Time"]);
                    bs.EndTime = Convert.ToString(dr["Visitor_Out_Time"]);
                    bs.Imagepath = Convert.ToString(dr["imagepath"]);
                    ilist.Add(bs);

                }

            }


        }
        catch (Exception ex)
        {
            return null;
        }
        return ilist;
    }

    [WebMethod]
    public static string DeleteVisitor(string id)
    {
        OperationClass op = new OperationClass();
        try
        {
            string deleteQuery = string.Format("delete from tblVisitorEntry where Visitor_ID={0}", id);
            op.ExecuteScalar4Command(deleteQuery);
            return "1";
        }
        catch (Exception ex)
        {
            return "ERROR";
        }
    }

    [WebMethod]
    public static string viewfile()
    {
        try
        {
            OperationClass operation = new OperationClass();

            DataTable dtadmission = (DataTable)HttpContext.Current.Session["visitor"];
            Entry_visitor_entry vrr = new Entry_visitor_entry();

            vrr.createvisitorreceipthtml(dtadmission, "visitor_entry", "visitor receipt", 0);


        }
        catch (Exception ex)
        {

            throw;
        }
        return "success";
    }
    public string MakeImageSrcData(string filename)
    {
        FileStream fs = new FileStream(filename, FileMode.Open, FileAccess.Read);
        byte[] filebytes = new byte[fs.Length];
        fs.Read(filebytes, 0, Convert.ToInt32(fs.Length));
        return "data:image/png;base64," +
          Convert.ToBase64String(filebytes, Base64FormattingOptions.None);
    }

    public void createvisitorreceipthtml(System.Data.DataTable dt, string FileName, string HeaderName, Int32 MinusColumn)
    {
        try
        {
            // sb.Append("<img style='width:160px;height:115px;' src=\"" + MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/Picture3.png")) + "\"/></td>");
            StringBuilder sb = new StringBuilder();
            sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            sb.Append("<BR>");
            string path = HttpContext.Current.Server.MapPath("../Images/Picture3.png");
            OperationClass operation = new OperationClass();
            string CollegeName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");
            string address = operation.ExecuteScalar4Command("select upper(address) from tblcompanymaster where Isselected=1");
            //sb.Append("<Table align='center' style='font-size:10.0pt; font-family:Calibri;background:white; width:350px; border-collapse: collapse; border: 1px solid black;'>");
            sb.Append("<Table align='center' style='font-size:10.0pt; font-family:book antiqua;background:white; height: 600px; width: 425px; border-collapse: collapse; border: 1px solid black;'>");

            //sb.Append("<tr><td rowspan='2'><img style='width:80px;height:80px;align:center' src=\"" + MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/gpm_logo10.png")) + "\"/></td><td colspan='3'>" + CollegeName + "</td></tr><tr><td style='width:300px' colspan='3'>" + address + "</td></tr>");
            //sb.Append("<tr><td rowspan='2' style='width: 115px;height: 115px;'><img style='width: 115px; height: 115px;' src=\"" + MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/Picture3.png")) + "\"/></td><td colspan='3' style='text-align: center; font-size: 21px; height: 43px;' >" + CollegeName + "</td></tr><tr><td style='text-align: center; font-size: 16px; height: 43px;' colspan='3'>" + address + "</td></tr>");
            sb.Append("<tr><td rowspan='2' style='width: 115px;height: 115px;'><img style='width: 115px; height: 115px;' src=\"" + Convert.ToString(operation.MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/Picture3.png"))) + "\"/></td><td colspan='3' style='text-align: center; font-size: 20px; height: 43px;' >" + CollegeName + "</td></tr><tr><td style='text-align: center; font-size: 13px; height: 43px;' colspan='3'>" + address + "</td></tr>");
            sb.Append("<tr><td align='center' colspan='4' style='font-size: 20px;'><u><b>Visitor Pass</b></u></td></tr>");
            sb.Append("<tr><td style='width:8px; height: 6%;'><b>&nbsp;Date</b></td><td><b>:</b>&nbsp;" + dt.Rows[0]["Date1"] + "</td><td align='right' style='width:100px'><b>Card No</b></td><td colspan='1' align='left' style='width:55px'><b>:</b>&nbsp;" + dt.Rows[0]["CardNo"].ToString().ToUpper() + "</td></tr>");

            //sb.Append("<tr><td style='width:8px'>Name:</td><td>" + dt.Rows[0]["Name"].ToString().ToUpper() + "</td><td rowspan='3' align='center' colspan='2'><img style='width:100px;height:100px;'src=\"" + MakeImageSrcData(HttpContext.Current.Server.MapPath(Convert.ToString(dt.Rows[0]["imagepath"]))) + "\"/></td></tr>");
            sb.Append("<tr><td style='width:8px; height: 5%;'><b>&nbsp;Visitor ID</b></td><td colspan='3'><b>:</b>&nbsp;" + dt.Rows[0]["Visitor_ID"].ToString().ToUpper() + "</td></tr>");
            sb.Append("<tr><td style='width:8px; height: 5%;'><b>&nbsp;Name</b></td><td colspan='3'><b>:</b>&nbsp;" + dt.Rows[0]["Name"].ToString().ToUpper() + "</td></tr>");
            //if (System.IO.File.Exists(HttpContext.Current.Server.MapPath(Convert.ToString(dt.Rows[0]["imagepath"]))))
            // {
            //   sb.Append("<tr><td style='width:8px;  height: 4%;'>Contact No.:</td><td>" + dt.Rows[0]["ContactNo"] + "</td><td rowspan='3' align='center' colspan='2'><img style='width: 150px; height: 27%; margin-top: 4px; margin-right: 16px; padding-right: 21px;'src=\"" + MakeImageSrcData(HttpContext.Current.Server.MapPath(Convert.ToString(dt.Rows[0]["imagepath"]))) + "\"/></td></tr>");

            // }
            //else
            // {
            //   sb.Append("<tr><td style='width:8px;  height: 4%;'>Contact No.:</td><td>" + dt.Rows[0]["ContactNo"] + "</td><td rowspan='3' align='center' colspan='2'><img style='width: 150px; height: 27%; margin-top: 4px; margin-right: 16px; padding-right: 21px;'src=\"" + Convert.ToString(operation.MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/NoPhoto.jpg"))) + "\"/></td></tr>");
            // }
            //sb.Append("<tr><td style='width:8px;  height: 4%;'>Contact No.:</td><td>" + dt.Rows[0]["ContactNo"] + "</td><td rowspan='3' align='center' colspan='2'><img style='width: 150px; height: 27%; margin-top: 4px; margin-right: 16px; padding-right: 21px;'src=\"" + MakeImageSrcData(HttpContext.Current.Server.MapPath(Convert.ToString(dt.Rows[0]["imagepath"]))) + "\"/></td></tr>");
            sb.Append("<tr><td style='width:8px; height: 4%;'><b>&nbsp;Contact No.</b></td><td><b>:</b>&nbsp;" + dt.Rows[0]["ContactNo"].ToString().ToUpper() + "</td></tr>");
            sb.Append("<tr><td style='width:8px; height: 5%;'><b>&nbsp;From</b></td><td><b>:</b>&nbsp;" + dt.Rows[0]["FromWhere"].ToString().ToUpper() + "</td></tr>");
            sb.Append("<tr><td style='width:8px; height: 5%;'><b>&nbsp;To Meet:</b></td><td><b>:</b>&nbsp;" + dt.Rows[0]["ToWhomMeet"].ToString().ToUpper() + "</td></tr>");
            sb.Append("<tr><td style='width:8px; height: 5%;'><b>&nbsp;Regarding</b></td><td><b>:</b>&nbsp;" + dt.Rows[0]["Regarding"].ToString().ToUpper() + "</td></tr>");
            //sb.Append("<tr><td style='width:8px; height: 8%;'><b>Regarding:</b></td><td>" + dt.Rows[0]["Regarding"].ToString().ToUpper() + "</td> <td colspan='2' style='width:8px; height: 8%;'>Card No:&emsp;" + dt.Rows[0]["CardNo"].ToString().ToUpper() + "</td></tr>");
            DataTable dtuser = new DataTable();
            string str1 = Convert.ToString(HttpContext.Current.Session["UserID"]);

            string sdql = string.Format(@"select UserName from tblUserMaster where UserId={0}", str1);
            DataTable dtt = operation.GetTable4Command(sdql);

            string userna = dtt.Rows[0]["UserName"].ToString();

            // string address111 = operation.ExecuteScalar4Command("select UserName from tblUserMaster where UserId={0}",str1);
            //sb.Append("<tr><td style='width:8px'>User:</td><td>" + userna.ToUpper() + "</td><td align='right' style='width:60px'>Date With Time: </td><td align='left' colspan='1'>" + dt.Rows[0]["date"] + "</td></tr>");
            sb.Append("<tr><td style='width:8px'><b>&nbsp;Generated By</b></td><td><b>:</b>&nbsp;" + userna.ToUpper() + "</td><td align='left' colspan='2'><b>At </b><b>:</b>&nbsp;" + dt.Rows[0]["date"] + "</td></tr>");
            sb.Append("<tr><td height='20px'></td></tr>");
            sb.Append("<td colspan='12'>");
            sb.Append("<font style='font-size:10.1pt; font-family:book antiqua; color:red;'><b>&nbsp;Note: This pass is generated from computer, no signature required.<b></font>");
            sb.Append("</td></tr>");
            sb.Append("</table>");

            //if (!Directory.Exists(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"])))
            //    Directory.CreateDirectory(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]));

            //FileInfo ff = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]) + "/" + FileName + ".html");

            //if (ff.Exists)
            //    ff.Delete();
            //StreamWriter sw= new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]) + "/" + FileName + ".html", false);
            //sw.WriteLine(sb);
            //sw.Close();
            //sb = null;

            if (!Directory.Exists(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"])))
                Directory.CreateDirectory(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]));

            FileInfo ff = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]) + "/" + FileName + ".xls");
            FileInfo ff1 = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/") + FileName + ".html");
            if (ff.Exists)
                ff.Delete();
            if (ff1.Exists)
                ff1.Delete();

            //StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]) + "/" + FileName + ".xls", false);
            StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + FileName + ".html", false);
            StreamWriter sw1 = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]) + "/" + FileName + ".html", false);
            sw.WriteLine(sb);
            sw.Close();

            sw1.WriteLine(sb);
            sw1.Close();
            sb = null;
        }
        catch (Exception d)
        {

        }
    }

}