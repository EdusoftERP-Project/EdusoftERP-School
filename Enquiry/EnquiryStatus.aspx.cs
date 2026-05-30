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
public partial class ENQUIRY_EnquiryStatus : System.Web.UI.Page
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
            string Access = myCookie["Access"].ToString();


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
            HttpContext.Current.Session["Access"] = Access;
        }

    }

    [WebMethod]
    public static List<BusinessEntities> DisplayStudentStatus(string AdmissionConfirm)
    {

        string condition = "";
        string insert = "";
        string order = "";
        DateTime datefrom = new DateTime();
        DateTime dateto = new DateTime();
        DataTable dt = new DataTable();
        OperationClass operation = new OperationClass();
        List<BusinessEntities> ilist = new List<BusinessEntities>();

        try
        {
            if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
                operation.AcadmicYear();

            string qry;
            //if (AdmissionConfirm == "1")
            //{

            //    qry = string.Format(@"select Enq_Id, isnull(CONVERT(varchar,Date,103),'')Date,upper(Stu_Name) Stu_Name,gender,upper(Stu_Standard)Stu_Standard ,Convert(varchar,Stu_DOB,103)as Stu_DOB,Stu_School,Stu_Age,upper(Father_Name) Parent_Name ,Stu_ContactNo,Stu_Address,upper(Stu_Comment) Stu_Comment ,AdmissionConfirm,upper(reference) reference from EnquiryRegistration where  AdmissionConfirm=1 and acadmic_year={0} {1} ", Convert.ToInt32(HttpContext.Current.Session["Year"]), condition);

            //}

            //else
            //{
            //    qry = string.Format(@"select Enq_Id, isnull(CONVERT(varchar,Date,103),'')Date,upper(Stu_Name) Stu_Name,gender,upper(Stu_Standard)Stu_Standard ,Convert(varchar,Stu_DOB,103)as Stu_DOB,Stu_School,Stu_Age,upper(Father_Name) Parent_Name ,Stu_ContactNo,Stu_Address,upper(Stu_Comment) Stu_Comment ,AdmissionConfirm,upper(reference) reference from EnquiryRegistration where AdmissionConfirm=0 and acadmic_year={0} {1} ", Convert.ToInt32(HttpContext.Current.Session["Year"]), condition);
            //}

            qry = string.Format(@"select Enq_Id, isnull(CONVERT(varchar,Date,103),'')Date,upper(Stu_Name) Stu_Name,gender,upper(Stu_Standard)Stu_Standard ,Convert(varchar,Stu_DOB,103)as Stu_DOB,Stu_School,Stu_Age,upper(Father_Name) Parent_Name ,Stu_ContactNo,Stu_Address,upper(Stu_Comment) Stu_Comment ,CASE WHEN AdmissionConfirm = '1' THEN 'Admission' WHEN AdmissionConfirm = '2' THEN 'Rejected' ELSE 'Open' END AS AdmissionConfirm,upper(reference) reference from EnquiryRegistration where AdmissionConfirm={1} and acadmic_year={0} ", Convert.ToInt32(HttpContext.Current.Session["Year"]), AdmissionConfirm);

            dt = operation.GetTable4Command(qry);           
            HttpContext.Current.Session["dt1"] = dt;

            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities business = new BusinessEntities();
                    business.Enqid = Convert.ToInt32(row["Enq_Id"]);
                    business.EnqDate = Convert.ToString(row["Date"]);
                    business.EnyStuName = Convert.ToString(row["Stu_Name"]).ToUpper();
                    if (Convert.ToString(row["gender"]) == "1")
                    {
                        business.Access = "Male";
                    }
                    else
                    {
                        business.Access = "Female";
                    }
                    business.Stdand = Convert.ToString(row["Stu_Standard"]);
                    business.StuDob = Convert.ToString(row["Stu_DOB"]);
                    business.StuSchool = Convert.ToString(row["Stu_School"]).ToUpper();
                    business.StuAge = Convert.ToInt32(row["Stu_Age"]);
                    business.ParentName = Convert.ToString(row["Parent_Name"]).ToUpper();
                    business.ContactNo = Convert.ToString(row["Stu_ContactNo"]);
                    business.StuAddress = Convert.ToString(row["Stu_Address"]).ToUpper();
                    business.StuComment = Convert.ToString(row["Stu_Comment"]).ToUpper();
                    business.Reference = Convert.ToString(row["reference"]).ToUpper();

                    business.Confirm = Convert.ToString(row["AdmissionConfirm"]);
                    //if (Convert.ToString(row["AdmissionConfirm"]) == "1")
                    //{
                    //    business.Confirm = "Yes";

                    //}
                    //else
                    //{
                    //    business.Confirm = "No";
                    //}

                    ilist.Add(business);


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
    public static string ViewFile(string AdmissionConfirm)
    {
        try
        {
            OperationClass operation = new OperationClass();
            DataTable dtadmission = (DataTable)HttpContext.Current.Session["dt1"];
            createhtmlStudentStatus(dtadmission, "EnquiryStudentList", "Enquiry Student List", 0, AdmissionConfirm);

        }
        catch (Exception ex)
        {

            throw;
        }
        return "success";
    }

    public static string createhtmlStudentStatus(DataTable dt, string FileName, string HearderName, Int32 MinusColumn, string AdmissionConfirm)
    {
        try
        {
            StringBuilder sb = new StringBuilder();
            decimal Total = 0, Totalpaid = 0;
            sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            sb.Append("<font style='font-size:10.0pt; font-family:Calibri;'>");
            sb.Append("<BR><BR><BR>");
            sb.Append("<center><Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; background:white; width:80%'> <TR style='border:1px solid black;'>");
            Int32 columncount = dt.Columns.Count - MinusColumn;
            if (dt.Rows.Count <= 65536)
            {
                sb.Append("<TD style='border:1px solid black;' colspan='" + columncount + 1 + "'>");
                OperationClass operation = new OperationClass();
                string CollegeName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");

                sb.Append("<div align='center' style='colour:#ffffff; border:1px solid black;'><font size='5px'>" + CollegeName + "</font></div>");

                sb.Append("<div align='center' style='width:100%; color:black; border:1px solid black;'><font size='5px'>" + HearderName + "</font></div>");



                sb.Append("</td></TR>");

                if (AdmissionConfirm == "1")
                {
                    sb.Append("<tr style='border:1px solid black;'>");
                    sb.Append("<Td style='border:1px solid black; text-align:left; font-weight:bold;'>Sr.No</Td>");
                    sb.Append("<Td style='border:1px solid black; text-align:left; font-weight:bold;'>Date</Td>");
                    sb.Append("<Td style='border:1px solid black; text-align:left; font-weight:bold;'>Enquiry No</Td>");
                    sb.Append("<Td style='border:1px solid black; text-align:left; font-weight:bold;'>Name</Td>");
                    sb.Append("<Td style='border:1px solid black; text-align:left; font-weight:bold;'>Class/Standard</Td>");
                    sb.Append("<Td style='border:1px solid black; text-align:left; font-weight:bold;'>Date of Birth</Td>");
                    sb.Append("<Td style='border:1px solid black; text-align:left; font-weight:bold;'>	Parents Name</Td>");
                    sb.Append("<Td style='border:1px solid black; text-align:left; font-weight:bold;'>	Reference</Td>");
                    sb.Append("<Td style='border:1px solid black; text-align:left; font-weight:bold;'>Contact No</Td>");
                }
                else
                {
                    sb.Append("<tr style='border:1px solid black;'>");
                    sb.Append("<Td style='border:1px solid black; text-align:left; font-weight:bold;'>Sr.No</Td>");
                    sb.Append("<Td style='border:1px solid black; text-align:left; font-weight:bold;'>Date</Td>");
                    sb.Append("<Td style='border:1px solid black; text-align:left; font-weight:bold;'>Enquiry No</Td>");
                    sb.Append("<Td style='border:1px solid black; text-align:left; font-weight:bold;'>Name</Td>");
                    sb.Append("<Td style='border:1px solid black; text-align:left; font-weight:bold;'>Class/Standard</Td>");
                    sb.Append("<Td style='border:1px solid black; text-align:left; font-weight:bold;'>	Parents Name</Td>");
                    sb.Append("<Td style='border:1px solid black; text-align:left; font-weight:bold;'>Contact No</Td>");
                    sb.Append("<Td style='border:1px solid black; text-align:left; font-weight:bold;'>Status</Td>");
                    sb.Append("<Td style='border:1px solid black; text-align:left; font-weight:bold;'>	Reference</Td>");
                    sb.Append("<Td style='border:1px solid black; text-align:left; font-weight:bold;'>Comment</Td>");
                }
                //for (Int32 z = 0; z < columncount; z++)
                //{
                //    sb.Append("<Td style='border:1px solid black;'>");
                //    sb.Append("<B>");
                //    sb.Append(dt.Columns[z].ColumnName);
                //    sb.Append("</B>");
                //    sb.Append("</Td>");
                //}
                sb.Append("</TR>");
                int count = 1;
                if (AdmissionConfirm == "1")
                {
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        sb.Append("<TR style='border:1px solid black;'>");
                        sb.Append("<Td style='border:1px solid black; text-align:left;'>" + count + "</Td>");
                        sb.Append("<Td style='border:1px solid black; text-align:left;'>" + dt.Rows[i]["Date"] + "</Td>");
                        sb.Append("<Td style='border:1px solid black; text-align:left;'>" + dt.Rows[i]["Enq_Id"] + "</Td>");
                        sb.Append("<Td style='border:1px solid black; text-align:left;'>" + dt.Rows[i]["Stu_Name"] + "</Td>");
                        sb.Append("<Td style='border:1px solid black; text-align:left;'>" + dt.Rows[i]["Stu_Standard"] + "</Td>");
                        sb.Append("<Td style='border:1px solid black; text-align:left;'>" + dt.Rows[i]["Stu_DOB"] + "</Td>");
                        sb.Append("<Td style='border:1px solid black; text-align:left;'>" + dt.Rows[i]["Parent_Name"] + "</Td>");
                        sb.Append("<Td style='border:1px solid black; text-align:left;'>" + dt.Rows[i]["reference"] + "</Td>");
                        sb.Append("<Td style='border:1px solid black; text-align:left;'>" + dt.Rows[i]["Stu_ContactNo"] + "</Td>");
                        sb.Append("</TR>");
                        count++;
                    }
                }
                else
                {
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        sb.Append("<TR style='border:1px solid black;'>");
                        sb.Append("<Td style='border:1px solid black; text-align:left;'>" + count + "</Td>");
                        sb.Append("<Td style='border:1px solid black; text-align:left;'>" + dt.Rows[i]["Date"] + "</Td>");
                        sb.Append("<Td style='border:1px solid black; text-align:left;'>" + dt.Rows[i]["Enq_Id"] + "</Td>");
                        sb.Append("<Td style='border:1px solid black; text-align:left;'>" + dt.Rows[i]["Stu_Name"] + "</Td>");
                        sb.Append("<Td style='border:1px solid black; text-align:left;'>" + dt.Rows[i]["Stu_Standard"] + "</Td>");
                        sb.Append("<Td style='border:1px solid black; text-align:left;'>" + dt.Rows[i]["Parent_Name"] + "</Td>");
                        sb.Append("<Td style='border:1px solid black; text-align:left;'>" + dt.Rows[i]["Stu_ContactNo"] + "</Td>");
                        if (dt.Rows[i]["AdmissionConfirm"] == "1")
                        {
                            sb.Append("<Td style='border:1px solid black; text-align:left;'>YES</Td>");
                        }
                        else
                        {
                            sb.Append("<Td style='border:1px solid black; text-align:left;'>NO</Td>");
                        }                        
                        sb.Append("<Td style='border:1px solid black; text-align:left;'>" + dt.Rows[i]["reference"] + "</Td>");
                        sb.Append("<Td style='border:1px solid black; text-align:left;'>" + dt.Rows[i]["Stu_Comment"] + "</Td>");
                        sb.Append("</TR>");
                        count++;
                    }
                }
                    //foreach (DataRow row in dt.Rows)
                    //{
                    //    count++;
                    //    sb.Append("<TR style='border:1px solid black;'>");
                    //    sb.Append("<Td style='border:1px solid black; text-align:center;'>" + count + "</Td>");
                    //    for (int i = 0; i <= columncount - 1; i++)
                    //    {
                    //        sb.Append("<Td style='border:1px solid black;'>");
                    //        sb.Append(row[i].ToString());
                    //        sb.Append("</Td>");
                    //        if (i == 13)
                    //        {
                    //            Totalpaid += Convert.ToDecimal(row[i] == DBNull.Value ? "0" : row[i]);
                    //        }
                    //    }
                    //    sb.Append("</TR>");
                    //}
            }
            // Total = Totalpaid;
            // sb.Append("<TR><td colspan='6' style='border:1px solid black; text-align:center;'>");
            // sb.Append("<font style='font-size:10.0pt; font-family:Times New Roman; text-align='center'>Total Amount" + "</font> </td>");
            // sb.Append("<td>" + decimal.Round(Total, 2) + "</td><td></td></tr>");
            //sb.Append("<td colspan='3'>" + Convert.ToString(dt.Rows[0]["Total1"]).ToUpper() + "</td>");

            sb.Append("</Table></center>");
            sb.Append("</font>");
            if (!Directory.Exists(HttpContext.Current.Server.MapPath("../reportfiles/" + HttpContext.Current.Session["UserName"] + "/")))
                Directory.CreateDirectory(HttpContext.Current.Server.MapPath("../reportfiles/" + HttpContext.Current.Session["UserName"] + "/"));

            FileInfo ff = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/" + HttpContext.Current.Session["UserName"] + "/" + FileName + ".html"));
            if (ff.Exists)
                ff.Delete();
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
            throw ex;
        }
        return FileName + ".html";
    }

}


