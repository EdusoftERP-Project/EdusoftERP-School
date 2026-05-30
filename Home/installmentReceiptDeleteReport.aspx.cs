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
using System.Text;
using System.IO;


public partial class Reports_installmentReceiptDeleteReport : System.Web.UI.Page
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
    public static List<BusinessEntities> DisplayData()
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        string strreturn = "";
        string sql = string.Format(@"
select convert(varchar,Created_On,103) 'Date' ,(select UserName from tblUserMaster  where UserId=a.Created_By)as 'User Name',
(select distinct surname +'  '+name+'  '+father_name as 'Name' from tbladmissionfeemaster 
 where applicant_type=cast(a.Applicant_No as varchar) )as 'Student Name',  Receipt_No as 'Receipt No'
 ,case when Fee_Type=5 then 'UNIFORM'  when Fee_Type=3 then 'COMPUTER' when Fee_Type=6 then 'BOOK' when Fee_Type=7 then 'MISCELLANEOUS' when Fee_Type=8 then 'Transfer' 
when Fee_Type=9 then 'FEE'  when Fee_Type=10 then 'DANCE' when Fee_Type=11 then 'BUS' when Fee_Type=14 then 'OTHER' when Fee_Type=16 then 'LIBRARY FINE' when Fee_Type=88 then 'BATCH TRANSFER FEE'
END	 'Fee Type',Class_ID+'- '+Division as 'Standard/Div',Reason
 from  tblinstallmentfeedelete a
 ");
      
        
        DataTable dt = opration.GetTable4Command(sql);



        if (dt.Rows.Count > 0)
        {
            HttpContext.Current.Session["moti"] = dt;
            foreach (DataRow row in dt.Rows)
            {
                BusinessEntities business = new BusinessEntities();
                business.CreatedDate = Convert.ToString(row["Date"]);
                business.ColUserName = Convert.ToString(row["User Name"]);
                business.Name = Convert.ToString(row["Student Name"]);
                business.Applicant = Convert.ToString(row["Receipt No"]);
                business.FeeType = Convert.ToString(row["Fee Type"]);
                business.Classname = Convert.ToString(row["Standard/Div"]);
                business.FatherName = Convert.ToString(row["Reason"]);
                
       ilist.Add(business);
            }
        }
        return ilist;
    }

    [WebMethod]

    public static string CreateStudentListinHtml()
    {
        string strmsg = "Error";
        try
        {
            OperationClass operation = new OperationClass();
            DataTable dt1 = (DataTable)HttpContext.Current.Session["moti"];
            if(dt1!=null)
            {
                CreateHTMLFileStudent(dt1, "StudentsList1", "Deleted Receipt  list");
            }           
        }
        catch (Exception ex)
        {
            return null;
        }
        return strmsg;
    }

    public static string CreateHTMLFileStudent(DataTable dt1, string FileName, string HeaderName)
    {

        try
        {
            StringBuilder sb = new StringBuilder();
            // string date1 = (string)HttpContext.Current.Session["date"];
            sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            sb.Append("<font style='font-size:11.0pt; font-family:Calibri;'>");
            sb.Append("<BR><BR><BR>");
            Int32 columncount = dt1.Columns.Count;
            sb.Append("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:11.0pt; font-family:Calibri; background:white;'> <TR>");
            if (dt1.Rows.Count <= 65536)
            {
                sb.Append("<TD colspan='" + dt1.Columns.Count + "'>");
                OperationClass operation = new OperationClass();
                string SchoolName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");
                sb.Append("<div align='center' style='width:1200px;'><font size='4px'>" + SchoolName + "</font></div>");
                sb.Append("<div align='center' style='width:1200px;'><font size='3px'>" + HeaderName + "</font></div>");

                sb.Append("</td></TR><TR>");
                sb.Append("<Td align='center'><B>Sr. No.</B></Td>");
                for (Int32 z = 0; z < columncount; z++)
                {
                    sb.Append("<Td align='center'>");
                    sb.Append("<B>");
                    sb.Append(dt1.Columns[z].ColumnName);
                    sb.Append("</B>");
                    sb.Append("</Td>");
                }
                sb.Append("</TR>");
                // Get DataTable Column's Row 
                int count = 1;
                foreach (DataRow row in dt1.Rows)
                {
                    //Write in new row 
                    sb.Append("<TR style='border:1px solid black;'>");
                    sb.Append("<Td align='center'>" + count + "</td>");
                    for (int i = 0; i <= columncount - 1; i++)
                    {
                        sb.Append("<Td style='border:1px solid black;'>");
                        sb.Append(row[i].ToString());
                        sb.Append("</Td>");
                    }
                    count++;
                    sb.Append("</TR>");
                }
            }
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

            //StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]) + "/" + FileName + ".xls", false);
            StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + FileName + ".html", false);
            StreamWriter sw1 = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]) + "/" + FileName + ".html", false);
            sw.WriteLine(sb);
            sw.Close();

            sw1.WriteLine(sb);
            sw1.Close();
            sb = null;
        }
        catch (Exception m)
        {

        }
        return FileName + ".html";
    }
}