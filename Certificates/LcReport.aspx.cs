using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
using System.Security;
using System.Web.Services;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Text;
public partial class Document_LcReport : System.Web.UI.Page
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
    public static List<BusinessEntities> getlist(List<string> ilist)
    {
        OperationClass operation = new OperationClass();
        List<BusinessEntities> ilist1 = new List<BusinessEntities>();
        DataTable dt = new DataTable();
        try
        {
            #region old
            //            if (Convert.ToString(ilist[3].Trim()) == "1")
            //            {
            //                if ((Convert.ToString(ilist[0]) == "0" || Convert.ToString(ilist[0].Trim().ToUpper()) == "SELECT" || Convert.ToString(ilist[0].Trim().ToUpper()) == "YYY" || Convert.ToString(ilist[0].Trim().ToUpper()) == "1") && (Convert.ToString(ilist[1]) == "0" || Convert.ToString(ilist[1].Trim().ToUpper()) == "SELECT") && (Convert.ToString(ilist[2]) == "0" || Convert.ToString(ilist[2].Trim().ToUpper()) == "SELECT" || Convert.ToString(ilist[2].Trim().ToUpper()) == ""))
            //                {
            //                    dt = operation.GetTable4Command(string.Format(@"
            //select * from tblleavingcertificatedetails where Isissued=0 and acadmic_year={0} order by class_name", Convert.ToInt32(HttpContext.Current.Session["Year"])));
            //                }
            //                else if ((Convert.ToString(ilist[0]) != "0" || Convert.ToString(ilist[0].Trim().ToUpper()) != "SELECT") && (Convert.ToString(ilist[1]) == "0" || Convert.ToString(ilist[1].Trim().ToUpper()) == "SELECT") && (Convert.ToString(ilist[2]) == "0" || Convert.ToString(ilist[2].Trim().ToUpper()) == "SELECT" || Convert.ToString(ilist[2].Trim().ToUpper()) == ""))
            //                {
            //                    dt = operation.GetTable4Command(string.Format(@"
            //select * from tblleavingcertificatedetails where Isissued=0 and acadmic_year={0} and Batchcode='{1}' order by class_name", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToString(ilist[0].Trim().ToUpper())));
            //                }
            //                else if ((Convert.ToString(ilist[0]) != "0" || Convert.ToString(ilist[0].Trim().ToUpper()) != "SELECT") && (Convert.ToString(ilist[1]) != "0" || Convert.ToString(ilist[1].Trim().ToUpper()) != "SELECT") && (Convert.ToString(ilist[2]) == "0" || Convert.ToString(ilist[2].Trim().ToUpper()) == "SELECT" || Convert.ToString(ilist[2].Trim().ToUpper()) == ""))
            //                {
            //                    dt = operation.GetTable4Command(string.Format(@"
            //select * from tblleavingcertificatedetails where Isissued=0 and acadmic_year={0} and Batchcode='{1}' and class_name='{2}' order by class_name", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToString(ilist[0].Trim().ToUpper()), Convert.ToString(ilist[1].Trim().ToUpper()), Convert.ToString(ilist[2].Trim().ToUpper())));
            //                }
            //                else if ((Convert.ToString(ilist[0]) != "0" || Convert.ToString(ilist[0].Trim().ToUpper()) != "SELECT") && (Convert.ToString(ilist[1]) != "0" || Convert.ToString(ilist[1].Trim().ToUpper()) != "SELECT") && (Convert.ToString(ilist[2]) != "0" || Convert.ToString(ilist[2].Trim().ToUpper()) != "SELECT" || Convert.ToString(ilist[2].Trim().ToUpper()) == ""))
            //                {
            //                    dt = operation.GetTable4Command(string.Format(@"
            //select * from tblleavingcertificatedetails where Isissued=0 and acadmic_year={0} and Batchcode='{1}' and class_name='{2}' and Division='{3}' order by class_name", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToString(ilist[0].Trim().ToUpper()), Convert.ToString(ilist[1].Trim().ToUpper()), Convert.ToString(ilist[2].Trim().ToUpper())));
            //                }
            //            }
            //            else if (Convert.ToString(ilist[3].Trim()) == "2")
            //            {
            //                if ((Convert.ToString(ilist[0]) == "0" || Convert.ToString(ilist[0].Trim().ToUpper()) == "SELECT" || Convert.ToString(ilist[0].Trim().ToUpper()) == "YYY" || Convert.ToString(ilist[0].Trim().ToUpper()) == "1" || Convert.ToString(ilist[0].Trim().ToUpper()) == "-1") && (Convert.ToString(ilist[1]) == "0" || Convert.ToString(ilist[1].Trim().ToUpper()) == "SELECT") && (Convert.ToString(ilist[2]) == "0" || Convert.ToString(ilist[2].Trim().ToUpper()) == "SELECT" || Convert.ToString(ilist[2].Trim().ToUpper()) == ""))
            //                {
            //                    dt = operation.GetTable4Command(string.Format(@"
            //select * from tblleavingcertificatedetails where Isissued=1 and acadmic_year={0} order by class_name", Convert.ToInt32(HttpContext.Current.Session["Year"])));
            //                }
            //                else if ((Convert.ToString(ilist[0]) != "0" || Convert.ToString(ilist[0].Trim().ToUpper()) != "SELECT") && (Convert.ToString(ilist[1]) == "0" || Convert.ToString(ilist[1].Trim().ToUpper()) == "SELECT") && (Convert.ToString(ilist[2]) == "0" || Convert.ToString(ilist[2].Trim().ToUpper()) == "SELECT" || Convert.ToString(ilist[2].Trim().ToUpper()) == ""))
            //                {
            //                    dt = operation.GetTable4Command(string.Format(@"
            //select * from tblleavingcertificatedetails where Isissued=1 and acadmic_year={0} and Batchcode='{1}' order by class_name", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToString(ilist[0].Trim().ToUpper())));
            //                }
            //                else if ((Convert.ToString(ilist[0]) != "0" || Convert.ToString(ilist[0].Trim().ToUpper()) != "SELECT") && (Convert.ToString(ilist[1]) != "0" || Convert.ToString(ilist[1].Trim().ToUpper()) != "SELECT") && (Convert.ToString(ilist[2]) == "0" || Convert.ToString(ilist[2].Trim().ToUpper()) == "SELECT" || Convert.ToString(ilist[2].Trim().ToUpper()) == ""))
            //                {
            //                    dt = operation.GetTable4Command(string.Format(@"
            //select * from tblleavingcertificatedetails where Isissued=1 and acadmic_year={0} and Batchcode='{1}' and class_name='{2}' order by class_name", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToString(ilist[0].Trim().ToUpper()), Convert.ToString(ilist[1].Trim().ToUpper()), Convert.ToString(ilist[2].Trim().ToUpper())));
            //                }
            //                else if ((Convert.ToString(ilist[0]) != "0" || Convert.ToString(ilist[0].Trim().ToUpper()) != "SELECT") && (Convert.ToString(ilist[1]) != "0" || Convert.ToString(ilist[1].Trim().ToUpper()) != "SELECT") && (Convert.ToString(ilist[2]) != "0" || Convert.ToString(ilist[2].Trim().ToUpper()) != "SELECT" || Convert.ToString(ilist[2].Trim().ToUpper()) == ""))
            //                {
            //                    dt = operation.GetTable4Command(string.Format(@"
            //select * from tblleavingcertificatedetails where Isissued=1 and acadmic_year={0} and Batchcode='{1}' and class_name='{2}' and Division='{3}' order by class_name", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToString(ilist[0].Trim().ToUpper()), Convert.ToString(ilist[1].Trim().ToUpper()), Convert.ToString(ilist[2].Trim().ToUpper())));
            //                }
            //            }
            //            else
            //            {
            //                if ((Convert.ToString(ilist[0]) == "0" || Convert.ToString(ilist[0].Trim().ToUpper()) == "SELECT" || Convert.ToString(ilist[0].Trim().ToUpper()) == "YYY" || Convert.ToString(ilist[0].Trim().ToUpper()) == "1") && (Convert.ToString(ilist[1]) == "0" || Convert.ToString(ilist[1].Trim().ToUpper()) == "SELECT") && (Convert.ToString(ilist[2]) == "0" || Convert.ToString(ilist[2].Trim().ToUpper()) == "SELECT" || Convert.ToString(ilist[2].Trim().ToUpper()) == ""))
            //                {
            //                    dt = operation.GetTable4Command(string.Format(@"
            //select * from tblleavingcertificatedetails where acadmic_year={0} order by class_name", Convert.ToInt32(HttpContext.Current.Session["Year"])));
            //                }
            //                else if ((Convert.ToString(ilist[0]) != "0" || Convert.ToString(ilist[0].Trim().ToUpper()) != "SELECT") && (Convert.ToString(ilist[1]) == "0" || Convert.ToString(ilist[1].Trim().ToUpper()) == "SELECT") && (Convert.ToString(ilist[2]) == "0" || Convert.ToString(ilist[2].Trim().ToUpper()) == "SELECT" || Convert.ToString(ilist[2].Trim().ToUpper()) == ""))
            //                {
            //                    dt = operation.GetTable4Command(string.Format(@"
            //select * from tblleavingcertificatedetails where acadmic_year={0} and Batchcode='{1}' order by class_name", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToString(ilist[0].Trim().ToUpper())));
            //                }
            //                else if ((Convert.ToString(ilist[0]) != "0" || Convert.ToString(ilist[0].Trim().ToUpper()) != "SELECT") && (Convert.ToString(ilist[1]) != "0" || Convert.ToString(ilist[1].Trim().ToUpper()) != "SELECT") && (Convert.ToString(ilist[2]) == "0" || Convert.ToString(ilist[2].Trim().ToUpper()) == "SELECT" || Convert.ToString(ilist[2].Trim().ToUpper()) == ""))
            //                {
            //                    dt = operation.GetTable4Command(string.Format(@"
            //select * from tblleavingcertificatedetails where acadmic_year={0} and Batchcode='{1}' and class_name='{2}' order by class_name", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToString(ilist[0].Trim().ToUpper()), Convert.ToString(ilist[1].Trim().ToUpper()), Convert.ToString(ilist[2].Trim().ToUpper())));
            //                }
            //                else if ((Convert.ToString(ilist[0]) != "0" || Convert.ToString(ilist[0].Trim().ToUpper()) != "SELECT") && (Convert.ToString(ilist[1]) != "0" || Convert.ToString(ilist[1].Trim().ToUpper()) != "SELECT") && (Convert.ToString(ilist[2]) != "0" || Convert.ToString(ilist[2].Trim().ToUpper()) != "SELECT" || Convert.ToString(ilist[2].Trim().ToUpper()) == ""))
            //                {
            //                    dt = operation.GetTable4Command(string.Format(@"
            //select * from tblleavingcertificatedetails where acadmic_year={0} and Batchcode='{1}' and class_name='{2}' and Division='{3}' order by class_name", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToString(ilist[0].Trim().ToUpper()), Convert.ToString(ilist[1].Trim().ToUpper()), Convert.ToString(ilist[2].Trim().ToUpper())));
            //                }
            //            }
            #endregion
            #region Aru
            List<BusinessEntities> sectionBatchList = OperationClass.CheckSectionBatchmaster(Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(HttpContext.Current.Session["UserID"]));
            List<string> batchCodes = sectionBatchList.Select(x => x.BatchCode).Where(code1 => !string.IsNullOrWhiteSpace(code1)).ToList();
            string BatchCodeList = "'" + string.Join("','", batchCodes) + "'";
            dt = operation.GetTable4Command(string.Format(@" 
select distinct b.Applicant_type as studentCode,BatchCode,b.Gr_Number,a.created_on,(b.name+' '+b.father_name+' '+b.surname) as 'Name',b.class_name,b.Division,b.Roll_number,Reason from tblleavingcertificatedetails a
join tbladmissionfeemaster  b on a.Batchcode=b.Batch_Code and a.class_name=b.class_name and Convert(varchar,a.studentCode)=b.Applicant_type
and a.acadmic_year=b.Acadmic_Year  and isnull(IsLc,0)=1 and isnull(b.IsCancelled,0)=1
where Isissued=1 and a.acadmic_year={0} and Batchcode in ({1}) and b.class_name=iif('{2}' in ('select','0'),b.class_name,'{2}')
and b.Division=iif('{3}' in ('select','0'),b.Division,'{3}')
order by class_name", Convert.ToInt32(HttpContext.Current.Session["Year"]), BatchCodeList, ilist[1], ilist[2]));
            #endregion

            if (dt.Rows.Count > 0)
            {
                HttpContext.Current.Session["dtreport"] = dt;
                HttpContext.Current.Session["Batch"] = Convert.ToString(ilist[0].Trim().ToUpper());
                HttpContext.Current.Session["Radiovalue"] = Convert.ToString(ilist[3].Trim());
                foreach (DataRow dr in dt.Rows)
                {
                    BusinessEntities buss = new BusinessEntities();
                    buss.Code = Convert.ToString(dr["studentCode"]);
                    buss.BatchCode = Convert.ToString(dr["BatchCode"]);
                    buss.ClassFor = Convert.ToString(dr["Class_name"]);
                    buss.Division = Convert.ToString(dr["Division"]);
                    buss.Name = Convert.ToString(dr["Name"]);
                    buss.RollNumber = Convert.ToInt32(dr["Roll_Number"]);
                    buss.GRNumber = Convert.ToString(dr["Gr_Number"]);
                    buss.Date = Convert.ToString(dr["created_on"]);
                    buss.result = Convert.ToString(dr["Reason"]);
                    ilist1.Add(buss);
                }
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return ilist1;
    }
    [WebMethod]
    public static string viewstudentdetails()
    {
        string FileName = "LC REPORT";
        string file = "";

        int cols = 0;
        DataTable dtvalue = (DataTable)HttpContext.Current.Session["dtreport"];
        string radioval = Convert.ToString(HttpContext.Current.Session["Radiovalue"]);
        string Batch = Convert.ToString(HttpContext.Current.Session["Batch"]);
        string standard = "";
        if (Batch == "1")
        {
            standard = "All";
        }
        else
        {
            standard = Batch;
        }
        //if (radioval == "1")
        //{
        //    file = "LC REQUEST REPORT";
        //}
        //else
        //{
        //    file = "LC ISSUE REPORT";
        //}
        int year = Convert.ToInt32(HttpContext.Current.Session["acad"]);
        StringBuilder sb = new StringBuilder();
        OperationClass operation = new OperationClass();
        int i = 0;
        try
        {
            sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            sb.Append("<font style='font-size:10.0pt; font-family:Calibri;'>");
            sb.Append("<BR><BR><BR>");
            sb.Append("<center><Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; background:white; width:80%'> <TR style='border:1px solid black;'>");
            Int32 columncount = dtvalue.Columns.Count - 3;
            int b = 0, g = 0, total = 0, totalbg = 0;
            if (dtvalue.Rows.Count <= 65536)
            {
                sb.Append("<TD style='border:1px solid black;' colspan='" + columncount + 1 + "'>");

                DataTable dtCollege = operation.GetTable4Command(string.Format("select upper(CompanyName) CompanyName,Address,acadmicyear from tblcompanymaster where isselected=1", Convert.ToInt32(year)));

                sb.Append("<div align='center' style='colour:#ffffff; border:1px solid black;'><font size='5px'><b>" + dtCollege.Rows[0]["CompanyName"] + "</b></font></div>");

                sb.Append("<div align='center' style='width:100%; color:black; border:1px solid black;'><font size='2px'>" + dtCollege.Rows[0]["Address"] + "</font></div>");
                sb.Append("<div align='center' style='width:100%; color:black; border:1px solid black;'><font size='2px'>&emsp;&emsp;</font></div>");
                if (radioval == "1")
                {
                    sb.Append("<div align='center' style='width:100%; color:black; border:1px solid black;'><font size='3px'><b>LC REQUEST LIST</b></font></div>");
                }
                else if (radioval == "2")
                {
                    sb.Append("<div align='center' style='width:100%; color:black; border:1px solid black;'><font size='3px'><b>LC ISSUE LIST</b></font></div>");
                }
                else
                {
                    sb.Append("<div align='center' style='width:100%; color:black; border:1px solid black;'><font size='3px'><b>LC LIST</b></font></div>");
                }
                //sb.Append("<div align='center' style='width:100%; color:black; border:1px solid black;'><font size='3px'><b>Information of Total Students</b></font></div>");

                sb.Append("</td></TR>");
                sb.Append("<div><tr><td colspan='9'><span><table border='0' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; background:white; width:100%'><td align='left'><b>&emsp;Standard:&emsp;" + Convert.ToString(standard) + "</b></td><td align='right'><b>Academic Year:&emsp;" + dtCollege.Rows[0]["acadmicyear"] + "&emsp;</b></td></table></span></td></tr></div>");
                //sb.Append("<tr>");
                //for (Int32 z = 0; z <= columncount; z++)
                //{
                //    sb.Append("<Td style='border:1px solid black;'>");
                //    sb.Append("<B>");
                //    sb.Append(dtvalue.Columns[z].ColumnName);
                //    sb.Append("</B>");
                //    sb.Append("</Td>");
                //}
                sb.Append("<tr>");
                sb.Append("<Td style='width:15px;' align='center'><B>Sr No</B></Td>");
                sb.Append("<Td style='width:15px;' align='center'><B>Student Code</B></Td>");
                sb.Append("<Td style='width:15px;' align='center'><B>Date & Time</B></Td>");
                sb.Append("<Td style='width:18%;'><B>Student Name</B></Td>");
                sb.Append("<Td style='width:10px;' align='center'><B>Standard</B></Td>");
                sb.Append("<Td style='width:10px;' align='center'><B>Division</B></Td>");
                sb.Append("<Td style='width:10px;' align='center'><B>Roll No.</B></Td>");
                sb.Append("<Td style='width:10px;' align='center'><B>Reason</B></Td>");
                sb.Append("</TR>");
                if (dtvalue.Rows.Count > 0)
                {
                    foreach (DataRow dr in dtvalue.Rows)
                    {
                        i++;
                        sb.Append("<tr>");
                        sb.Append("<Td style='width:15px;' align='center'>" + i + "</Td>");
                        sb.Append("<Td style='width:15px;' align='center'>" + dr["studentCode"] + "</Td>");
                        sb.Append("<Td style='width:15px;' align='center'>" + dr["created_on"] + "</Td>");
                        sb.Append("<Td style='width:25%;'>" + dr["Name"] + "</Td>");
                        sb.Append("<Td style='width:10px;' align='center'>" + dr["Class_name"] + "</Td>");
                        sb.Append("<Td style='width:10px;' align='center'>" + dr["Division"] + "</Td>");
                        sb.Append("<Td style='width:10px;' align='center'>" + dr["Roll_number"] + "</Td>");
                        sb.Append("<Td style='width:10px;' align='center'>" + dr["Reason"] + "</Td>");
                        sb.Append("</TR>");
                    }
                }
                // Total = Totalpaid;
                sb.Append("<TR><td colspan='6' style='border:1px solid black; text-align:center;'>");
                sb.Append("<font style='font-size:10.0pt; font-family:Times New Roman; text-align='center'>Total Student</font> </td>");
                sb.Append("<td style='border:1px solid black; text-align:center;'>" + Convert.ToInt32(i) + "</font> </td></tr>");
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
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return FileName + ".html";

    }
}