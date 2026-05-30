using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;
using System.Web.Services;
using System.Data;
using System.Text;
using System.IO;

public partial class HR_StaffReportList : System.Web.UI.Page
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
    public static List<BusinessEntities> GetStaffDetailsDeatils( string post)
    {
        string condition = "";
        OperationClass opration = new OperationClass();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        string selectstatment = "";
        try
        {
            
                if (post != "YYY")
                {
                    selectstatment = string.Format(@"select Staff_ID,b.Name,BIO_ID,Post,Appointmentmode  from tbl_HRStaff a,tbl_HRInterviewMaster b where
a.Staff_ID=b.Id and b.Appointmentmode='{0}' order by Staff_ID", post);
                }
                else
                    selectstatment = string.Format(@"select Staff_ID,b.Name,BIO_ID,Post,Appointmentmode  from tbl_HRStaff a,tbl_HRInterviewMaster b where
a.Staff_ID=b.Id order by Staff_ID");

                DataTable dt = opration.GetTable4Command(selectstatment);
                if (dt.Rows.Count > 0)
                {
                    foreach (DataRow rows in dt.Rows)
                    {
                        BusinessEntities business = new BusinessEntities();
                        business.StudentCode = Convert.ToString(rows["Staff_ID"]);
                        business.Name = Convert.ToString(rows["Name"]).ToUpper();
                        business.Subject = Convert.ToString(rows["BIO_ID"]);
                        business.FatherName = Convert.ToString(rows["Post"]);
                        business.SurName = Convert.ToString(rows["Appointmentmode"]);
                        // business.GRNumber = Convert.ToString(rows["BIO_ID"]);

                        ilist.Add(business);
                        HttpContext.Current.Session["Staff_Report"] = dt;
                    }
                }

            }
           
        catch (Exception acc)
        {
        }
        return ilist;
    }


    protected void Button1_Click(object sender, EventArgs e)
    {
        Button1.Enabled = false;
        ExportToWord(sender, e);
    }


    protected void ExportToWord(object sender, EventArgs e)
    {
        Response.Cache.SetCacheability(HttpCacheability.NoCache);
        HttpContext.Current.Request.Cookies.Clear();
        DataTable data1 = (DataTable)HttpContext.Current.Session["Staff_Report"];
        if (data1.Rows.Count > 0)
        {
            HttpContext context = HttpContext.Current;
            context.Response.Clear();
            context.Response.ClearContent();
            context.Response.ClearHeaders();
            context.Response.Buffer = true;
            context.Response.ContentType = "application/vnd.ms-excel";
            context.Response.Write("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            context.Response.AddHeader("content-disposition", "attachment;filename=Report_" + DateTime.Now + ".xls");
           //ss//context.Response.ContentEncoding = Encoding.UTF8;
            context.Response.Charset = "";

            context.Response.Write("<font style='font-size:10.0pt; font-family:Calibri;'>");
            context.Response.Write("<BR><BR><BR>");

            OperationClass operation = new OperationClass();
            string CollegeName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");
            //context.Response.Write("<div align='center'  style='width:100%;'><font size='7'>" + CollegeName + "</font></div>");
            //context.Response.Write("<div style='width:100%;'><span style='align:right;'><font size='5'>Batch Code:" + dt.Rows[0]["batchcode"] + "</font></span>&emsp;&emsp;&emsp;&emsp;<span><font size='5'>Class:" + dt.Rows[0]["class"] + "</font></span>&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;<span style='align:left;'><font size='5'>Division:" + dt.Rows[0]["divison"] + "</font></span></div>");


            context.Response.Write("<Td align='center'>");
            context.Response.Write("<span style='font-size:12pt; font-family:algerian; align='center'>USM'S KAMLA RAHEJA VIDYANIDHI INSTITUTE FOR ARCHITECTURE AND ENVIRONMENTAL STUDIES</span><br/>");
            // context.Response.Write("<span style='font-size:16pt; font-family:Cooper Black; align='center'>NIGHT DEGREE COLLEGE</span>");

            context.Response.Write("<tr><td align='center'><span style='font-size:11.0pt; font-family:Calibri; div align='center'><br/>VIDYANIDHI BHAWAN II, VIDYANIDHI MARG,J.V.P.D. SCHEME,MUMBAI-4000 49,MAHARASHTRA, INDIA.");
            context.Response.Write("<tr><td align='center'><span style='font-size:11.0pt; font-family:Calibri; div align='center'><br/>STAFF REPORT");

            //  context.Response.Write("&nbsp;&nbsp;&nbsp;TEL NO.: 23088333</span></Td>");

          
            context.Response.Write("</Td></Tr></TABLE>");
            context.Response.Write("</header>");



            //if (HttpContext.Current.Session["BatchFor"] != null)
            //{
            //    context.Response.Write("<tr style='border:0'><td colspan='26'style='border-right:0px;'>"); context.Response.Write("<div align='left' style='width:4  0%;'><font size='3px'><b>" + htEmpInformaiton["BatchFor"].ToString() + "</b><b> Div:" + htEmpInformaiton["div"].ToString() + "</b> &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<b>" + htEmpInformaiton["MONTH"].ToString() + "</b></font></div>");
            //}

            context.Response.Write("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; background:white;'> <TR>");

            int coulumncount = 0;
            if (data1.Rows.Count <= 65536)
            {

                DataTable dtmain = new DataTable();
               
                dtmain.Columns.Add("Staff_ID", typeof(string));
                dtmain.Columns.Add("Name", typeof(string));
                dtmain.Columns.Add("Post", typeof(string));
                dtmain.Columns.Add("Appointmentmode", typeof(string));
                dtmain.Columns.Add("BIO_ID", typeof(string));
                dtmain.Columns.Add("Date", typeof(string));
                dtmain.Columns.Add("SIGNATURE", typeof(string));





                for (int i = 0; i < data1.Rows.Count; i++)
                {
                    dtmain.Rows.Add(Convert.ToString(data1.Rows[i]["Staff_ID"]),

                       Convert.ToString(data1.Rows[i]["Name"]),
                       Convert.ToString(data1.Rows[i]["Post"]),
                       Convert.ToString(data1.Rows[i]["Appointmentmode"]),
                       //Convert.ToString(data1.Rows[i]["BIO_ID"]),
                       //Convert.ToString(data1.Rows[i]["Name"]),
                       Convert.ToString(data1.Rows[i]["BIO_ID"]));


                }


                if (Convert.ToString(Request.QueryString["column"]) != "")
                    coulumncount = dtmain.Columns.Count - Convert.ToInt32(Request.QueryString["column"]);
                else
                    coulumncount = dtmain.Columns.Count;
                for (int z = 0; z < coulumncount; z++)
                {

                    context.Response.Write("<Td>");

                    context.Response.Write("<B>");
                    context.Response.Write(dtmain.Columns[z].ColumnName);
                    context.Response.Write("</B>");
                    context.Response.Write("</Td>");
                }
                context.Response.Write("</TR>");

                foreach (DataRow row in dtmain.Rows)
                {

                    context.Response.Write("<TR>");
                    for (int i = 0; i <= coulumncount - 1; i++)
                    {
                        context.Response.Write("<Td>");
                        context.Response.Write(row[i].ToString());
                        context.Response.Write("</Td>");
                    }
                    context.Response.Write("</TR>");
                }
            }
            context.Response.Write("</Table>");
            context.Response.Write("</font>");
            context.Response.Flush();
            context.Response.End();
        }
    }


    [WebMethod]
    public  string viewfile()
    {

        try
        {
            OperationClass op = new OperationClass();
            DataTable data1 = (DataTable)HttpContext.Current.Session["Staff_Report"];
            createStafflist(data1, "StaffReport", "StaffReport", 0);

        }
        catch (Exception ex)
        {
            throw;
        }
        return "success";
    }


    public void createStafflist(System.Data.DataTable dt, string FileName, string HearderName, Int32 MinusColumn)
    {
        try
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            sb.Append("<font style='font-size:11.0pt; font-family:Calibri;'>");
            sb.Append("<BR><BR><BR>");
            decimal Tuitionfee = 0, Computerfee = 0, Termii = 0, Examfee = 0;
            Int32 columncount = dt.Columns.Count - MinusColumn;
            sb.Append("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:11.0pt; font-family:Calibri; background:white;'> <TR>");
            if (dt.Rows.Count <= 65536)
            {
                sb.Append("<TD colspan='" + dt.Columns.Count + "'>");
                OperationClass operation = new OperationClass();
                string SchoolName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");
                sb.Append("<div align='center' style='width:1000px;'><font size='4px'>" + SchoolName + "</font></div>");
                sb.Append("<div align='center' style='width:1000px;'><font size='3px'>" + HearderName + "</font></div>");

                sb.Append("</td></TR><TR>");
                for (Int32 z = 0; z < columncount; z++)
                {
                    sb.Append("<Td align='center'>");
                    sb.Append("<B>");
                    sb.Append(dt.Columns[z].ColumnName);
                    sb.Append("</B>");
                    sb.Append("</Td>");
                }
                sb.Append("</TR>");
                //Get System.Data.DataTable Column's Row 
                foreach (DataRow row in dt.Rows)
                {
                    sb.Append("<TR>");
                    for (int i = 0; i <= columncount - 1; i++)
                    {
                        if (i == 0 || i == 2 || i == 3)
                            sb.Append("<Td align='center'>");
                        else if (i == 1 || i == 4 || i == 6 || i == 9)
                            sb.Append("<Td align='center'>");
                        else
                            sb.Append("<Td align='center'>");

                        sb.Append(row[i].ToString() == "" ? "-" : row[i].ToString());
                        sb.Append("</Td>");



                    }
                    sb.Append("</TR>");
                }
            }

            sb.Append("<TR>");
            sb.Append("</TR>");
            sb.Append("</Table>");
            sb.Append("</font>");

            if (!Directory.Exists(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"])))
                Directory.CreateDirectory(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]));

            FileInfo ff = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]) + "/" + FileName + ".xls");
            FileInfo ff1 = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/") + FileName + ".html");
            if (ff.Exists)
                ff.Delete();
            if (ff1.Exists)
                ff1.Delete();

            StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + FileName + ".html", false);
            StreamWriter sw1 = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]) + "/" + FileName + ".html", false);
            sw.WriteLine(sb);
            sw.Close();

            sw1.WriteLine(sb);
            sw1.Close();
            sb = null;
        }
        catch (Exception ex)
        {

        }
    }

    //[WebMethod]
    //public static string GetPostList()
    //{
    //    string strResult = string.Empty;
    //    OperationClass operation = new OperationClass();
    //    System.Data.DataTable dt = new System.Data.DataTable();

    //    string qry = string.Format(@"SELECT distinct  Appointmentmode FROM tbl_HRInterviewMaster ORDER BY Appointmentmode;");
    //    dt = operation.GetTable4Command(qry);
    //    strResult = operation.ConvertDataTableTojSonString(dt);

    //    return strResult;
    //}

}