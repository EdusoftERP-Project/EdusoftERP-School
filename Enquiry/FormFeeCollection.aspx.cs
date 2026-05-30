using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web;
using System.Text;
using System.Globalization;
using System.Web.Services;
using System.Data;
using System.IO;

public partial class Enquiry_FormFeeCollection : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["UserName"] == null)
        {
            Response.Redirect("~/frmlogin.aspx", false);
            return;
        }
    }
    [WebMethod]
    public static List<BusinessEntities> getformfee(string startdate, string EndDate, string Id, string username)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();
        string condition = "", orderClause = "";
        string statement = "";
        DateTime datestart;
        DateTime dateend;
        string usernamecondition = "";
        try
        {
            if (Convert.ToString(username) != "YYY")
            {
                usernamecondition = "and Created_By=" + Id + "";
            }
            if (startdate != "" && EndDate == "")
            {

                datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                startdate = datestart.ToString("MM/dd/yyyy");
                condition = condition + "   DATEDIFF(d,convert(varchar,created_on,101),'" + startdate + "')=0";
                orderClause = " order by aconvert(varchar,created_on,103) asc";
            }
            if (startdate != "" && EndDate != "")
            {
                datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                startdate = datestart.ToString("MM/dd/yyyy");
                dateend = DateTime.ParseExact(EndDate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                EndDate = dateend.ToString("MM/dd/yyyy");
                condition = condition + "   DATEDIFF(d,convert(varchar,created_on,101),'" + startdate + "')<=0 and DATEDIFF(d,convert(varchar,created_on,101),'" + EndDate + "')>=0";
                orderClause = " order by aconvert(varchar,created_on,103) asc";
            }

            statement = string.Format(@"select enq_id 'Receipt No',upper(stu_Name) 'Student Name',convert(varchar,date,103)Date,stu_standard Standard,parent_name 'parent Name',stu_address Address,form_fee 'Amount' ,form_number 'Form Number' from dbo.EnquiryRegistration
             where {0} {1} order by form_number", condition, usernamecondition);
            DataTable dtt = operation.GetTable4Command(statement);
            if (dtt.Rows.Count > 0)
            {
                foreach (DataRow row in dtt.Rows)
                {
                    int balance = 0;
                    BusinessEntities business = new BusinessEntities();
                    business.ReceiptNo = Convert.ToInt32(row["Receipt No"]);
                    business.ReceiptDate = Convert.ToString(row["Date"]);
                    business.Name = Convert.ToString(row["Student Name"]);
                    business.Station = Convert.ToString(row["Standard"]);
                    business.Total1 = Convert.ToInt32(row["Amount"]);
                    business.FormNumber = Convert.ToString(row["Form Number"]);
                    ilist.Add(business);
                }
            }
            HttpContext.Current.Session["FormFeecollectionReport"] = dtt;
            HttpContext.Current.Session["FormFeestartdate"] = startdate;
            HttpContext.Current.Session["FormFeeenddate"] = EndDate;
            HttpContext.Current.Session["FormFeeUserName"] = username;
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return ilist;
    }
    [WebMethod]
    public static List<string> GetUsersName(string UserId)
    {
        List<string> ilist = new List<string>();
        OperationClass operation = new OperationClass();
        try
        {
            DataTable dt = operation.GetTable4Command(string.Format(@"select UserId,UserName from tblusermaster where username like ('{0}%') or UserId like ('{0}%') order by UserId", UserId));
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    //BusinessEntities buss = new BusinessEntities();
                    //buss.ID = Convert.ToInt32(dr["UserId"]);
                    //buss.Name = Convert.ToString(dr["UserName"]);
                    ilist.Add(Convert.ToInt32(dr["UserId"]) + "|" + Convert.ToString(dr["UserName"]));
                }
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return ilist;
    }

    [WebMethod]
    public static string DisplayFormfeecollection()
    {
        DataTable dt = (DataTable)HttpContext.Current.Session["FormFeecollectionReport"];
        string result = "";
        string Startdate = Convert.ToString(HttpContext.Current.Session["FormFeestartdate"]);
        string Enddate = Convert.ToString(HttpContext.Current.Session["FormFeeenddate"]);
        string username = Convert.ToString(HttpContext.Current.Session["FormFeeUserName"]);
        string FileName = "FormFeeCollection";
        string Listvalue = "";
        int totalamount = 0;
        int count = 0;
        string getuser = "";
        if (username == "YYY")
        {
            getuser = "ALL";
        }
        else
        {
            getuser = username;
        }
        OperationClass operation = new OperationClass();
        try
        {
            if (!Directory.Exists(HttpContext.Current.Server.MapPath("../reportfiles/")))
                Directory.CreateDirectory(HttpContext.Current.Server.MapPath("../reportfiles/"));
            FileInfo ff = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/" + FileName + ".html"));
            if (ff.Exists)
                ff.Delete();
            string schoolName = string.Format(@"select companyname from tblcompanymaster where isselected=1");
            string name = operation.ExecuteScalar4Command(schoolName);
            string schoolAddress = string.Format(@"select address from tblcompanymaster where isselected=1");
            string AcadmicYear = operation.ExecuteScalar4Command(string.Format(@"select acadmicyear from tblcompanymaster where Companycode={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
            string address = operation.ExecuteScalar4Command(schoolAddress);
            StringBuilder sb = new StringBuilder();
            sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            sb.Append("<head>");
            sb.Append("<style type='text/css'>  .outertabletoptd  { text-align: center; border: solid 1px; border-color:#000000; border-left:0; } ");
            sb.Append(" .signborder { border:solid 1px; text-align: center; border-bottom:0; border-right:0;}");
            sb.Append(" .rightborder  { border-right:solid 1px; text-align: center; }");
            sb.Append(" .bottomborder  { border-bottom:solid 1px; text-align: center; }");
            sb.Append(" .bottomtopborder  { border-bottom:solid 1px; border-top:solid 1px; text-align: center; }");
            sb.Append(" .righttopborder  { border-top:solid 1px; border-right:solid 1px; text-align: center; }");
            sb.Append(" .startborder  { border-top:solid 1px; border-right:0; text-align: center; border-left: }");
            sb.Append(" .topborder  { border-top:solid 1px; text-align: center; }");
            sb.Append(" .leftborder  { border-left:solid 1px; text-align: center; }");
            sb.Append(" .lefttopborder  { border-left:solid 1px; border-top:solid 1px; text-align: center; }");
            sb.Append(" .leftbottomborder  { border-left:solid 1px; border-bottom:solid 1px;  text-align: center; }");
            sb.Append(" .leftbottomtopborder  { border-left:solid 1px; border-bottom:solid 1px; border-top:solid 1px;  text-align: center; }");
            sb.Append(" .leftbottomrightborder  { border-left:solid 1px;border-right:solid 1px;border-top:solid 1px;  text-align: center; }");
            sb.Append(" .zerorightborder  { border:solid 1px; }");
            sb.Append("div { border-top:solid 1px; border-bottom:solid 1px;  }");
            sb.Append("</style>");
            sb.Append("</head>");
            sb.Append("<div style='font-size:8.0pt; font-family:Calibri; border: solid 1px;'>");
            sb.Append("<table cellSpacing='0' cellPadding='2' style='font-size:30.0pt; font-family:Lucida Fax; width:100%;'>");
            sb.Append("<tr>");
            sb.Append("<td style='font-family:Lucida Fax; font-size:14pt; text-align:center;' rowspan='1'>" + (name).ToUpper() + "</td></tr>");
            sb.Append("<tr><td style='font-family:Lucida Fax; font-size:8pt; text-align:center;' rowspan='1'>" + address + "</td></tr>");
            sb.Append("<br/>");
            sb.Append("</table>");
            sb.Append("<center><font size='4px';family='calibri'> &emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;Form Fee Collection From&nbsp;" + Startdate + "&nbsp;To&nbsp;" + Enddate + " &emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;UserName:&nbsp;" + getuser.ToUpper() + "</font></center>");
            sb.Append("<div>");
            sb.Append("<table cellSpacing='0' cellPadding='2' style='font-size:11.0pt; font-family:Calibri; width:100%;' border='1'>");
            sb.Append("<tr>");
            sb.Append("<td style=' width:4%' align='center'><b>Sr No.</b></td>");
            sb.Append("<td style=' width:15%' align='center'><b>Form Number</b></td>");
            sb.Append("<td style=' width:15%' align='center'><b>Date</b></td>");
            sb.Append("<td style=' width:15%' align='left'><b>Name</b></td>");
            sb.Append("<td style=' width:15%' align='center'><b>Standard</b></td>");
            sb.Append("<td style=' width:15%' align='center'><b>Amount</b></td>");
            sb.Append("</tr>");
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    count++;
                    sb.Append("<tr>");
                    sb.Append("<td style=' width:15%' align='center'><b>" + count + "</b></td>");
                    sb.Append("<td style=' width:15%' align='center'><b>" + dr["Form Number"] + "</b></td>");
                    sb.Append("<td style=' width:15%' align='center'><b>" + dr["Date"] + "</b></td>");
                    sb.Append("<td style=' width:15%' align='left'><b>" + dr["Student Name"] + "</b></td>");
                    sb.Append("<td style=' width:15%' align='center'><b>" + dr["Standard"] + "</b></td>");
                    sb.Append("<td style=' width:15%' align='center'><b>" + dr["Amount"] + ".00</b></td>");
                    totalamount += Convert.ToInt32(dr["Amount"]);
                    sb.Append("</tr>");
                }
            }
            sb.Append("<tr>");
            sb.Append("<td style=' width:15%' colspan='5' align='center'><b>Total</b></td>");
            sb.Append("<td style=' width:15%' align='center'><b>" + totalamount + ".00</b></td>");
            sb.Append("</tr>");
            sb.Append("</table>");
            using (StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + FileName + ".html", false))
            {
                sw.WriteLine(sb);
                sw.Close();
                sb = null;
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return FileName + ".html";
    }

    //    public static List<string> GetUsers(string startdate, string enddate)
    //    {
    //        List<string> ilist = new List<string>();
    //        OperationClass operation = new OperationClass();
    //        try
    //        {
    //            string condition = "", orderClause = "";
    //            string userType = string.Empty;
    //            string selectstatement = string.Empty;
    //            DateTime datestart = new DateTime();
    //            DateTime dateend = new DateTime();

    //            string qry = string.Format(@"declare @GroupId int = 5;
    //                                       declare @AdminGroup int = 1;
    //                                      declare @Result int = -1;
    //                              select @GroupId = (select b.GroupId
    //from tblusermaster a, tblUserDetail b
    //where a.UserId = b.UserId and a.UserId = {0});
    //--select @GroupId;
    //if(@GroupId = @AdminGroup)
    //begin
    //	select @Result = 1;
    //end	-- end if
    //else
    //begin
    //	select @Result = 0;
    //end		-- end else
    //select @Result;
    //", Convert.ToInt32(HttpContext.Current.Session["UserId"].ToString()));
    //            userType = operation.ExecuteScalar4Command(qry).ToString();

    //            if (startdate != "" && enddate == "")
    //            {

    //                datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
    //                startdate = datestart.ToString("MM/dd/yyyy");

    //                condition = condition + " and  DATEDIFF(d,convert(varchar,a.created_on,101),'" + startdate + "')=0";

    //                orderClause = " order by a.created_on asc";
    //            }
    //            if (startdate != "" && enddate != "")
    //            {

    //                datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
    //                startdate = datestart.ToString("MM/dd/yyyy");


    //                dateend = DateTime.ParseExact(enddate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
    //                enddate = dateend.ToString("MM/dd/yyyy");

    //                condition = condition + " and  DATEDIFF(d,convert(varchar,a.created_on,101),'" + startdate + "')<=0 and DATEDIFF(d,convert(varchar,a.created_on,101),'" + enddate + "')>=0";

    //                orderClause = " order by a.created_on asc";
    //            }

    //            if (userType == "1")
    //            {
    //                selectstatement = string.Format(@"select distinct a.created_by,a.modified_by
    //from tbladmissionfeemaster a,tblbatchmaster b, tblcompanymaster c 
    //where a.batch_id=b.batch_id and a.Acadmic_Year = c.CompanyCode and fee_paid != '0.00' {0}
    //union all
    //select a.created_by,a.modified_by
    //from tblbatchmaster c,tblcompanymaster d,tblfeemaster a left outer join tblstudentmaster b on a.applicant_no = convert(varchar(12),b.Student_Code)
    //where a.batch_id = c.batch_id and a.Acadmic_Year=d.CompanyCode {0}", condition, orderClause);
    //            }
    //            else if (userType == "0")
    //            {
    //                selectstatement = string.Format(@"select distinct a.created_by,a.modified_by
    //from tbladmissionfeemaster a,tblbatchmaster b, tblcompanymaster c 
    //where a.batch_id=b.batch_id and a.Acadmic_Year = c.CompanyCode and fee_paid != '0.00' {0} and a.Created_By = {2}
    //union all
    //select a.created_by,a.modified_by
    //from tblbatchmaster c,tblcompanymaster d,tblfeemaster a left outer join tblstudentmaster b on a.applicant_no = convert(varchar(12),b.Student_Code)
    //where a.batch_id = c.batch_id and a.Acadmic_Year=d.CompanyCode {0} and a.Created_By = {2};", condition, orderClause, Convert.ToInt32(HttpContext.Current.Session["UserId"].ToString()));
    //            }

    //            /*
    //            string selectstatement = string.Format(@"select distinct a.created_by,a.modified_by
    //from tbladmissionfeemaster a,tblbatchmaster b, tblcompanymaster c 
    //where a.batch_id=b.batch_id and a.Acadmic_Year = c.CompanyCode and fee_paid != '0.00' {0}
    //union all
    //select a.created_by,a.modified_by
    //from tblbatchmaster c,tblcompanymaster d,tblfeemaster a left outer join tblstudentmaster b on a.applicant_no = convert(varchar(12),b.Student_Code)
    //where a.batch_id = c.batch_id and a.Acadmic_Year=d.CompanyCode {0}", condition, orderClause);
    //            */

    //            /*
    //            string selectstatement = string.Format(@"select a.created_by,a.modified_by
    //from tbladmissionfeemaster a,tblbatchmaster b, tblcompanymaster c 
    //where a.batch_id=b.batch_id and a.Acadmic_Year = c.CompanyCode and fee_paid != '0.00' {0}", condition, orderClause);
    //             */
    //            DataTable dtadmission = operation.GetTable4Command(selectstatement);
    //            DataTable finaldata = new DataTable();
    //            finaldata.Columns.Add("userid");
    //            finaldata.Columns.Add("username");

    //            DataView view = new DataView(dtadmission);
    //            DataTable distinctValues = view.ToTable(true, "created_by");
    //            for (int i = 0; i < distinctValues.Rows.Count; i++)
    //            {
    //                if (Convert.ToString(distinctValues.Rows[i][0]) != "")
    //                {
    //                    string sql1 = string.Format("select UserName from tblUserMaster where UserId={0}", distinctValues.Rows[i][0]);
    //                    DataTable usernametable = operation.GetTable4Command(sql1);
    //                    if (usernametable.Rows.Count > 0 && Convert.ToString(distinctValues.Rows[i][0]) != "0")
    //                    {

    //                        DataRow dr = finaldata.NewRow();
    //                        dr["userid"] = distinctValues.Rows[i][0];
    //                        dr["username"] = usernametable.Rows[0][0];
    //                        finaldata.Rows.Add(dr);
    //                    }
    //                }
    //            }

    //            DataView view1 = new DataView(dtadmission);
    //            DataTable distinctValues1 = view.ToTable(true, "modified_by");
    //            for (int i = 0; i < distinctValues1.Rows.Count; i++)
    //            {
    //                if (Convert.ToString(distinctValues1.Rows[i][0]) != "")
    //                {
    //                    string sql1 = string.Format("select UserName from tblUserMaster where UserId={0}", distinctValues1.Rows[i][0]);
    //                    DataTable usernametable = operation.GetTable4Command(sql1);
    //                    if (usernametable.Rows.Count > 0 && Convert.ToString(distinctValues1.Rows[i][0]) != "0")
    //                    {

    //                        DataRow dr = finaldata.NewRow();
    //                        dr["userid"] = distinctValues1.Rows[i][0];
    //                        dr["username"] = usernametable.Rows[0][0];
    //                        finaldata.Rows.Add(dr);

    //                    }
    //                }
    //            }

    //            DataView view2 = new DataView(finaldata);
    //            DataTable distinctValues2 = view2.ToTable(true, "userid", "username");
    //            for (int i = 0; i < distinctValues2.Rows.Count; i++)
    //            {
    //                // Comment: Denver
    //                //ilist.Add(Convert.ToString(distinctValues2.Rows[i]["userid"]).Trim() + "|" + Convert.ToString(distinctValues2.Rows[i]["username"]).Trim().ToUpper());
    //                ilist.Add(Convert.ToString(distinctValues2.Rows[i]["userid"]).Trim() + "|" + Convert.ToString(distinctValues2.Rows[i]["username"]).Trim().ToUpper());

    //            }
    //            //DataTable temp1 = dtadmission.Select(true, "created_by");

    //        }
    //        catch (Exception ex)
    //        {

    //        }
    //        return ilist;

    //    }

}