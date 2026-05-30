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
using System.Text;
using System.IO;

public partial class HR_staffcancellation : System.Web.UI.Page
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
    public static string InserUpdateResignation(List<string> ilist)
    {
        string strResult = "", updateusermaster="";
        string insertSatement = "";
        OperationClass operation = new OperationClass();
        string Date = "";
    
        DateTime Date1 = DateTime.Now;
        try
        {
            Date1 = DateTime.ParseExact(ilist[3], "dd/MM/yyyy", CultureInfo.InvariantCulture);
            Date = Date1.ToString("MM/dd/yyyy");

            if (ilist[0] == "1")
            {

                insertSatement = string.Format(@"if exists(Select * from tbl_HRstaffnew where Staff_ID='{0}')begin update tbl_HRstaffnew set iscancelled={1},
CancelledDate='{2}',Cancelledremarks='{3}' where Staff_ID='{0}' and acadmic_year={4} select 10 end else begin select -10 end", ilist[1], ilist[4], Date, ilist[2].Replace("'", "''"), HttpContext.Current.Session["year"]);
                    strResult = operation.ExecuteScalar4Command(insertSatement);
               
            }
            if (ilist[0] == "2")
            {

                insertSatement = string.Format(@"if exists(Select * from tbl_HRstaffnew where Staff_ID='{0}')begin update tbl_HRstaffnew set iscancelled={1},
CancelledDate='{2}',Cancelledremarks='{3}' where Staff_ID='{0}' and acadmic_year={4}select 100 end else begin select -100 end", ilist[1], ilist[4], Date, ilist[2].Replace("'", "''"), HttpContext.Current.Session["year"]);
                    strResult = operation.ExecuteScalar4Command(insertSatement);
              
            }
            if (strResult != "")
            {
                if (ilist[4] == "0")
                {
                    string getuserid=operation.ExecuteScalar4Command(string.Format(@"select distinct userid from tblusermaster a,  tbl_HRstaffnew b where staffuser=username  and  staff_id={0} and b.acadmic_year={1}", ilist[1], HttpContext.Current.Session["year"]));
                  
                    updateusermaster = operation.ExecuteScalar4Command(string.Format(@"update tblusermaster set status=1 where userid={0}", getuserid));
                 
                }
                if (ilist[4] == "1")
                {
                    string getuserid = operation.ExecuteScalar4Command(string.Format(@"select distinct userid from tblusermaster a,  tbl_HRstaffnew b where staffuser=username  and  staff_id={0} and b.acadmic_year={1}", ilist[1], HttpContext.Current.Session["year"]));

                    updateusermaster = operation.ExecuteScalar4Command(string.Format(@"update tblusermaster set status=0 where userid={0}", getuserid));

                }
            }

        }
        catch (Exception acc)
        {
        }

        return strResult;
    }

    [WebMethod]
    public static string GetEditData(string ID)
    {
        string strResult = "";
        OperationClass operation = new OperationClass();
        string SelectStatement = string.Format(@"Select Convert(varchar,CancelledDate,103)CancelledDate,Name,Cancelledremarks,iscancelled from tbl_HRstaffnew where Staff_ID='{0}' and acadmic_year={1}", ID, HttpContext.Current.Session["year"]);
        DataTable dt = operation.GetTable4Command(SelectStatement);
        strResult = operation.ConvertDataTableTojSonString(dt);
        return strResult;
    }


    [WebMethod]
    public static List<string> GetStaffName(string Name, string IsChecked)
    {
        List<string> ilist = new List<string>();
        OperationClass op = new OperationClass();
        string FullName = string.Empty;
        string sql = string.Empty;
        DataTable dt;
        try
        {
            if (IsChecked == "1")
            {
                sql = string.Format(@"SELECT a.Name, a.Gender, a.MarritalStatus,a.Email,a.ContactNo,a.Address,a.Education,a.Id as 'Staff_Id',a.Experience,a.Post
FROM tbl_HRInterviewMasternew a,tbl_HRstaffnew b where a.Name like '%{0}%' and a.ID=b.Staff_ID  and cancelleddate is null and acadmic_year={1} ", Name, HttpContext.Current.Session["year"]);
            }
            if (IsChecked == "2")
            {
                sql = string.Format(@"SELECT a.Name, a.Gender, a.MarritalStatus,a.Email,a.ContactNo,a.Address,a.Education,a.Id as 'Staff_Id',a.Experience,a.Post
FROM tbl_HRInterviewMasternew a,tbl_HRstaffnew b where a.Name like '%{0}%' and a.ID=b.Staff_ID  and cancelleddate is not null and acadmic_year={1} ", Name, HttpContext.Current.Session["year"]);
            }
                dt = op.GetTable4Command(sql);

            foreach (DataRow row in dt.Rows)
            {



                #region Code NM

                //FullName =  row["Name"].ToString().ToUpper();
                //ilist.Add(FullName + " | " + row["Address"].ToString() + " | " + row["ContactNo"].ToString() + " | "
                //+ row["Email"].ToString() + " | " + row["Gender"].ToString() + " | " + row["MarritalStatus"].ToString() + " | " + row["Education"].ToString() + " | " + row["Staff_Id"].ToString() + " | " + row["Post"].ToString());


                FullName = row["Name"].ToString().ToUpper().Replace("'", "\\'");
                ilist.Add(FullName  + " | " + row["Staff_Id"].ToString() + " | " + row["Post"].ToString());


                #endregion Code NM



            }
        }


        catch (Exception ex)
        {

        }
        return ilist;
    }

    private void normalexcelfilestudentlist(string MinusColumn)
    {
        try
        {
            // DataTable dt = (DataTable)HttpContext.Current.Session["dt"];
            DataTable dt1 = (DataTable)HttpContext.Current.Session["dt"];
            Int32 columncount = dt1.Columns.Count;
            if (dt1.Rows.Count > 0)
            {
                HttpContext context = HttpContext.Current;
                context.Response.Clear();
                context.Response.ClearContent();
                context.Response.ClearHeaders();
                context.Response.Buffer = true;
                context.Response.ContentType = "application/vnd.ms-excel";
                context.Response.Write("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
                context.Response.AddHeader("content-disposition", "attachment;filename=Report_" + DateTime.Now + ".xls");
                context.Response.ContentEncoding = Encoding.UTF8;
                context.Response.Charset = "";
                context.Response.Write("<font style='font-size:10.0pt; font-family:Calibri;'>");
                context.Response.Write("<BR><BR><BR>");
                OperationClass operation = new OperationClass();
                string SchoolName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");
                context.Response.Write("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; background:white;'> <TR>");
                if (dt1.Rows.Count <= 65536)
                {
                    context.Response.Write("<TD colspan='" + dt1.Columns.Count + "'>");
                    // string SchoolName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");
                    context.Response.Write("<div align='center' style='width:1200px;'><font size='4px'><b>" + SchoolName + "</b></font></div>");
                    context.Response.Write("<div align='center' style='width:1200px;'><font size='3px'><b>Staff Left Report</b></font></div>");

                    context.Response.Write("</td></TR><TR>");
                    context.Response.Write("<Td align='center'><B>Sr No</B></Td>");
                    context.Response.Write("<Td align='center'><B>Student Code</B></Td>");
                    context.Response.Write("<Td align='center'><B>Standard/Div</B></Td>");
                    context.Response.Write("<Td align='center'><B>Roll No</B></Td>");
                    context.Response.Write("<Td align='center'><B>Student Name</B></Td>");


                    context.Response.Write("</TR>");

                    int count = 1;
                    context.Response.Write("<TR>");
                    for (int i = 0; i < dt1.Rows.Count; i++)
                    {


                        context.Response.Write("<td style=' width:10%;text-align:center;' class='righttopborder'>" + count + "</td>");
                        context.Response.Write("<td style=' width:10%;text-align:center;' class='righttopborder'>" + Convert.ToString(dt1.Rows[i]["StudentCode"]).ToUpper() + "</td>");
                        context.Response.Write("<td style=' width:10%;text-align:center;' class='righttopborder'>" + Convert.ToString(dt1.Rows[i]["Standard"]).ToUpper() + "/" + Convert.ToString(dt1.Rows[i]["Division"]).ToUpper() + "</td>");
                        context.Response.Write("<td style=' width:20%;text-align:center;' class='righttopborder'>" + Convert.ToString(dt1.Rows[i]["RollNo"]).ToUpper() + "</td>");
                        context.Response.Write("<td style=' width:10%;text-align:left;' class='righttopborder'>" + Convert.ToString(dt1.Rows[i]["Student Name"]).ToUpper() + "</td>");
                        context.Response.Write("</TR>");
                        count++;
                    }


                }
                context.Response.Write("</Table>");
                context.Response.Write("</font>");
                context.Response.Flush();
                context.Response.End();
            }
        }
        catch (Exception e)
        {

        }
    }

 
}