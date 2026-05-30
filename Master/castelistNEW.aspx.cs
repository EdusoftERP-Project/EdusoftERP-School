using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.Services;
using System.Security;
using System.Text;
using System.Xml.Linq;
using System.IO;
using System.Data;
using System.Data.SqlClient;

public partial class Master_castelistNEW : System.Web.UI.Page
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
        //if (Session["Sname"] == null)
        //{
        //    Response.Redirect("~/Master/OrganisationMaster.aspx", false);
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
    public static List<BusinessEntities> getstudentdetails(List<string> ilist)
    {
        List<BusinessEntities> ilist1 = new List<BusinessEntities>();
        DataTable dtmain = new DataTable();
        DataTable result = new DataTable();
        DataTable resultnew = new DataTable();
        OperationClass operation = new OperationClass();
        int year = 0;
        if (Convert.ToInt32(ilist[3].Trim()) == 0)
        {
            year = Convert.ToInt32(HttpContext.Current.Session["Year"]);
        }
        else
        {
            year = Convert.ToInt32(ilist[3].Trim());
        }
        try
        {
            if ((Convert.ToString(ilist[0]) == "0" || Convert.ToString(ilist[0].Trim().ToUpper()) == "SELECT" || Convert.ToString(ilist[0].Trim().ToUpper()) == "YYY" || Convert.ToString(ilist[0].Trim().ToUpper()) == "1") && (Convert.ToString(ilist[1]) == "0" || Convert.ToString(ilist[1].Trim().ToUpper()) == "SELECT") && (Convert.ToString(ilist[2]) == "0" || Convert.ToString(ilist[2].Trim().ToUpper()) == "SELECT"))
            {
                result = operation.GetTable4Command(string.Format(@"
select a.Batch_Code,a.Class_name,a.Division,b.category,Dense_Rank() over(order by a.Batch_Code,a.Class_name,a.division) as Div,Dense_Rank() over(order by a.Batch_Code,a.Class_name) as Row 
from tblclassmaster c left join tbladmissionfeemaster a on a.acadmic_year=c.acadmic_year and a.Batch_Code=c.BatchCode 
and a.Class_Name=c.Class_name and a.Division=c.Division and applicant_type!='NEW' and a.IsCancelled!=1 left join tblstudentmaster b 
on a.Applicant_type=convert(varchar,b.Student_Code)  
where a.Acadmic_year={0}order by  CASE c.Batchcode 
 WHEN 'JR.COLLEGE' THEN 4
         WHEN 'SECONDARY' THEN 3
         WHEN 'PRIMARY' THEN 2
         WHEN 'PRE-PRIMARY' THEN 1 
    ELSE 0
END asc,c.Batchcode  asc", year));
            }
            else if ((Convert.ToString(ilist[0]) != "0" || Convert.ToString(ilist[0].Trim().ToUpper()) != "SELECT") && (Convert.ToString(ilist[1]) == "0" || Convert.ToString(ilist[1].Trim().ToUpper()) == "SELECT") && (Convert.ToString(ilist[2]) == "0" || Convert.ToString(ilist[2].Trim().ToUpper()) == "SELECT"))
            {
                result = operation.GetTable4Command(string.Format(@"
select a.Batch_Code,a.Class_name,a.Division,b.category,Dense_Rank() over(order by a.Batch_Code,a.Class_name,a.division) as Div,Dense_Rank() over(order by a.Batch_Code,a.Class_name) as Row 
from tblclassmaster c left join tbladmissionfeemaster a on a.acadmic_year=c.acadmic_year and a.Batch_Code=c.BatchCode 
and a.Class_Name=c.Class_name and a.Division=c.Division and applicant_type!='NEW' and a.IsCancelled!=1 left join tblstudentmaster b 
on a.Applicant_type=convert(varchar,b.Student_Code)  
where a.Acadmic_year={0} and a.Batch_Code='{1}' order by c.Batchcode,Roman_Keyword,a.Class_name,a.Division", year, Convert.ToString(ilist[0].Trim())));
            }
            else if ((Convert.ToString(ilist[0]) != "0" || Convert.ToString(ilist[0].Trim().ToUpper()) != "SELECT") && (Convert.ToString(ilist[1]) != "0" || Convert.ToString(ilist[1].Trim().ToUpper()) != "SELECT") && (Convert.ToString(ilist[2]) == "0" || Convert.ToString(ilist[2].Trim().ToUpper()) == "SELECT"))
            {
                result = operation.GetTable4Command(string.Format(@"
select a.Batch_Code,a.Class_name,a.Division,b.category,Dense_Rank() over(order by a.Batch_Code,a.Class_name,a.division) as Div,Dense_Rank() over(order by a.Batch_Code,a.Class_name) as Row 
from tblclassmaster c left join tbladmissionfeemaster a on a.acadmic_year=c.acadmic_year and a.Batch_Code=c.BatchCode 
and a.Class_Name=c.Class_name and a.Division=c.Division and applicant_type!='NEW' and a.IsCancelled!=1 left join tblstudentmaster b 
on a.Applicant_type=convert(varchar,b.Student_Code)  
where a.Acadmic_year={0} and a.Batch_Code='{1}' and a.Class_name='{2}' order by c.Batchcode,Roman_Keyword,a.Class_name,a.Division", year, Convert.ToString(ilist[0].Trim()), Convert.ToString(ilist[1].Trim())));
            }
            else if ((Convert.ToString(ilist[0]) != "0" || Convert.ToString(ilist[0].Trim().ToUpper()) != "SELECT") && (Convert.ToString(ilist[1]) != "0" || Convert.ToString(ilist[1].Trim().ToUpper()) != "SELECT") && (Convert.ToString(ilist[2]) != "0" || Convert.ToString(ilist[2].Trim().ToUpper()) != "SELECT"))
            {
                result = operation.GetTable4Command(string.Format(@"
select a.Batch_Code,a.Class_name,a.Division,b.category,Dense_Rank() over(order by a.Batch_Code,a.Class_name,a.division) as Div,Dense_Rank() over(order by a.Batch_Code,a.Class_name) as Row 
from tblclassmaster c left join tbladmissionfeemaster a on a.acadmic_year=c.acadmic_year and a.Batch_Code=c.BatchCode 
and a.Class_Name=c.Class_name and a.Division=c.Division and applicant_type!='NEW' and a.IsCancelled!=1 left join tblstudentmaster b 
on a.Applicant_type=convert(varchar,b.Student_Code)  
where a.Acadmic_year={0} and a.Batch_Code='{1}' and a.Class_name='{2}' and a.Division='{3}' order by c.Batchcode,Roman_Keyword,a.Class_name,a.Division", year, Convert.ToString(ilist[0].Trim()), Convert.ToString(ilist[1].Trim()), Convert.ToString(ilist[2].Trim())));
            }
            if (result.Rows.Count > 0)
            {
                dtmain.Columns.AddRange(new DataColumn[] { 
                new DataColumn ("Batch"),new DataColumn("Class"),new DataColumn("Division"),new DataColumn("OPEN"),//3
                new DataColumn("OBC"),new DataColumn("NT"),new DataColumn("ST"),new DataColumn("SC"),new DataColumn("Total"),new DataColumn("TotalStudent"),new DataColumn("Row"),new DataColumn("Div")//6
                });
                //DataRow row = dtmain.NewRow();
                int i = result.Rows.Count;
                int OP = 0, OB = 0,NT=0,ST=0,SC=0, z = 0;
                int y = 0;
                for (z = 0; z < result.Rows.Count; z++)
                {
                    DataRow row = dtmain.NewRow();
                    row[3] = 0; row[4] = 0; row[5] = 0; row[6] = 0; row[7] = 0; row[8] = 0; row[9] = 0; row[10] = 0;
                    if (i != z + 1)
                    {
                        if (Convert.ToInt32(result.Rows[z]["Div"]) == Convert.ToInt32(result.Rows[z + 1]["Div"]))
                        {
                            if (Convert.ToString(result.Rows[z]["category"]).ToUpper() == "OPEN" || Convert.ToString(result.Rows[z]["category"]) == "" || Convert.ToString(result.Rows[z]["category"]) == "1" || Convert.ToString(result.Rows[z]["category"]) == "0" || Convert.ToString(result.Rows[z]["category"]) == "GENERAL")
                            {
                                OP += 1;
                            }
                            else
                            {
                                OP += 1;
                                OB += 1;
                                NT += 1;
                                ST += 1;
                                SC += 1;
                            }
                             if (Convert.ToString(result.Rows[z]["category"]).ToUpper() == "2" || Convert.ToString(result.Rows[z]["category"]).ToUpper() == "OBC")
                            {
                                OB += 1;
                            }
                             else
                             {
                                 OP += 1;
                                 OB += 1;
                                 NT += 1;
                                 ST += 1;
                                 SC += 1;
                             }
                             if (Convert.ToString(result.Rows[z]["category"]).ToUpper() == "3" || Convert.ToString(result.Rows[z]["category"]).ToUpper() == "NT")
                            {
                                NT += 1;
                            }
                             else
                             {
                                 OP += 1;
                                 OB += 1;
                                 NT += 1;
                                 ST += 1;
                                 SC += 1;
                             }
                             if (Convert.ToString(result.Rows[z]["category"]).ToUpper() == "4" || Convert.ToString(result.Rows[z]["category"]).ToUpper() == "ST")
                            {
                                ST += 1;
                            }
                             else
                             {
                                 OP += 1;
                                 OB += 1;
                                 NT += 1;
                                 ST += 1;
                                 SC += 1;
                             }
                             if (Convert.ToString(result.Rows[z]["category"]).ToUpper() == "5" || Convert.ToString(result.Rows[z]["category"]).ToUpper() == "SC")
                             {
                                 SC += 1;
                             }
                             else
                             {
                                 OP += 1;
                                 OB += 1;
                                 NT += 1;
                                 ST += 1;
                                 SC += 1;
                             }
                        }
                        else
                        {
                            if (Convert.ToString(result.Rows[z]["category"]).ToUpper() == "OPEN" || Convert.ToString(result.Rows[z]["category"]) == "" || Convert.ToString(result.Rows[z]["category"]) == "1" || Convert.ToString(result.Rows[z]["category"]) == "0" || Convert.ToString(result.Rows[z]["category"]) == "GENERAL")
                            {
                                OP += 1;
                            }
                            else
                            {
                                OP += 1;
                                OB += 1;
                                NT += 1;
                                ST += 1;
                                SC += 1;
                            }
                            if (Convert.ToString(result.Rows[z]["category"]).ToUpper() == "2" || Convert.ToString(result.Rows[z]["category"]).ToUpper() == "OBC")
                            {
                                OB += 1;
                            }
                             else
                            {
                                OP += 1;
                                OB += 1;
                                NT += 1;
                                ST += 1;
                                SC += 1;
                            }
                            if (Convert.ToString(result.Rows[z]["category"]).ToUpper() == "3" || Convert.ToString(result.Rows[z]["category"]).ToUpper() == "NT")
                            {
                                NT += 1;
                            }
                            else
                            {
                                OP += 1;
                                OB += 1;
                                NT += 1;
                                ST += 1;
                                SC += 1;
                            }
                            if (Convert.ToString(result.Rows[z]["category"]).ToUpper() == "4" || Convert.ToString(result.Rows[z]["category"]).ToUpper() == "ST")
                            {
                                ST += 1;
                            }
                            else
                            {
                                OP += 1;
                                OB += 1;
                                NT += 1;
                                ST += 1;
                                SC += 1;
                            }
                            if (Convert.ToString(result.Rows[z]["category"]).ToUpper() == "5" || Convert.ToString(result.Rows[z]["category"]).ToUpper() == "SC")
                            {
                                SC += 1;
                            }
                            else
                            {
                                OP += 1;
                                OB += 1;
                                NT += 1;
                                ST += 1;
                                SC += 1;
                            }

                            row[0] = Convert.ToString(result.Rows[z]["Batch_Code"]);
                            row[1] = Convert.ToString(result.Rows[z]["Class_name"]);
                            row[2] = Convert.ToString(result.Rows[z]["Division"]);
                            row[3] = Convert.ToInt32(OP);
                            row[4] = Convert.ToInt32(OB);
                            row[5] = Convert.ToInt32(NT);
                            row[6] = Convert.ToInt32(ST);
                            row[7] = Convert.ToInt32(SC);
                            row[8] = Convert.ToInt32(SC + ST + NT+OB+OP);
                            row[9] = Convert.ToInt32(result.Rows[z]["Row"]);
                            row[10] = Convert.ToInt32(result.Rows[z]["Div"]);
                            dtmain.Rows.Add(row);
                            if (Convert.ToInt32(result.Rows[z]["Div"]) != Convert.ToInt32(result.Rows[z + 1]["Div"]))
                            {
                                
                                OP = 0;
                                OB = 0;
                                NT = 0;
                                ST = 0;
                                SC = 0;
                            }
                        }

                    }
                    else
                    {
                        if (Convert.ToInt32(result.Rows[z]["Div"]) == Convert.ToInt32(result.Rows[z]["Div"]))
                        {
                            if (Convert.ToString(result.Rows[z]["category"]).ToUpper() == "OPEN" || Convert.ToString(result.Rows[z]["category"]) == "" || Convert.ToString(result.Rows[z]["category"]) == "1" || Convert.ToString(result.Rows[z]["category"]) == "0" || Convert.ToString(result.Rows[z]["category"]) == "GENERAL")
                            {
                                OP += 1;
                            }
                            else
                            {
                                OP += 1;
                                OB += 1;
                                NT += 1;
                                ST += 1;
                                SC += 1;
                            }
                             if (Convert.ToString(result.Rows[z]["category"]).ToUpper() == "2" || Convert.ToString(result.Rows[z]["category"]).ToUpper() == "OBC")
                            {
                                OB += 1;
                            }
                            else
                            {
                                OP += 1;
                                OB += 1;
                                NT += 1;
                                ST += 1;
                                SC += 1;
                            }
                             if (Convert.ToString(result.Rows[z]["category"]).ToUpper() == "3" || Convert.ToString(result.Rows[z]["category"]).ToUpper() == "NT")
                            {
                                NT += 1;
                            }
                           else
                            {
                                OP += 1;
                                OB += 1;
                                NT += 1;
                                ST += 1;
                                SC += 1;
                            }
                             if (Convert.ToString(result.Rows[z]["category"]).ToUpper() == "4" || Convert.ToString(result.Rows[z]["category"]).ToUpper() == "ST")
                            {
                                ST += 1;
                            }
                             else
                            {
                                OP += 1;
                                OB += 1;
                                NT += 1;
                                ST += 1;
                                SC += 1;
                            }
                             if (Convert.ToString(result.Rows[z]["category"]).ToUpper() == "5" || Convert.ToString(result.Rows[z]["category"]).ToUpper() == "SC")
                            {
                                SC += 1;
                            }
                             else
                             {
                                 OP += 1;
                                 OB += 1;
                                 NT += 1;
                                 ST += 1;
                                 SC += 1;
                             }
                        }
                        row[0] = Convert.ToString(result.Rows[z]["Batch_Code"]);
                        row[1] = Convert.ToString(result.Rows[z]["Class_name"]);
                        row[2] = Convert.ToString(result.Rows[z]["Division"]);
                        row[3] = Convert.ToInt32(OP);
                        row[4] = Convert.ToInt32(OB);
                        row[5] = Convert.ToInt32(NT);
                        row[6] = Convert.ToInt32(ST);
                        row[7] = Convert.ToInt32(SC);
                        row[8] = Convert.ToInt32(SC + ST + NT + OB + OP);
                        row[9] = Convert.ToInt32(result.Rows[z]["Row"]);
                        row[10] = Convert.ToInt32(result.Rows[z]["Div"]);
                        dtmain.Rows.Add(row);
                    }
                }
            }
            HttpContext.Current.Session["Batch"] = Convert.ToString(ilist[0].Trim().ToUpper());
            DataView dvfilter = new DataView(dtmain);
            DataTable dtf = dvfilter.ToTable(true, "Batch", "Class", "Division", "OPEN","OBC","NT","ST","SC","Total");

            HttpContext.Current.Session["dtcaste"] = dtf;



            HttpContext.Current.Session["acad"] = Convert.ToString(ilist[3].Trim());
            foreach (DataRow ds in dtmain.Rows)
            {
                BusinessEntities buss = new BusinessEntities();
                buss.BatchCode = Convert.ToString(ds["Batch"]);
                buss.Classname = Convert.ToString(ds["Class"]);
                buss.Division = Convert.ToString(ds["Division"]);
                buss.ChildCount = Convert.ToInt32(ds["OPEN"]);
                buss.UserCount = Convert.ToInt32(ds["OBC"]);
                buss.Phone = Convert.ToInt32(ds["NT"]);
                buss.Fax = Convert.ToInt32(ds["ST"]);
                buss.SrNo = Convert.ToInt32(ds["SC"]);
                buss.Total1 = Convert.ToInt32(ds["Total"]);
                buss.Total2 = Convert.ToInt32(ds["TotalStudent"]);
              //  buss.RollNumber = Convert.ToInt32(ds["Row"]);
                ilist1.Add(buss);
            }
        }
        catch (Exception ex)
        {

        }
        return ilist1;
    }

    [WebMethod]
    public static string viewstudentdetails()
    {
        string FileName = "TotalStudent"; int cols = 0;
        DataTable dtvalue = (DataTable)HttpContext.Current.Session["dtcaste"];
        string Batch = Convert.ToString(HttpContext.Current.Session["Batch"]);
        int year = 0;
        int count = 1, open = 0, obc = 0, nt = 0, st = 0, sc = 0,Total = 0, FinalTotal = 0;
        if (Convert.ToInt32(HttpContext.Current.Session["acad"]) == 0)
        {
            year = Convert.ToInt32(HttpContext.Current.Session["Year"]);
        }
        else
        {
            year = Convert.ToInt32(HttpContext.Current.Session["Year"]);
        }
        string standard = "";
        StringBuilder sb = new StringBuilder();
        OperationClass operation = new OperationClass();
        try
        {
            if (Batch == "1")
            {
                standard = "All";
            }
            else
            {
                standard = Batch;
            }
            sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            sb.Append("<font style='font-size:10.0pt; font-family:Calibri;'>");
            sb.Append("<BR><BR><BR>");
            sb.Append("<center><Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; background:white; width:80%'> <TR style='border:1px solid black;'>");
            Int32 columncount = dtvalue.Columns.Count;
           // int b = 0, g = 0, total = 0, totalbg = 0;
            if (dtvalue.Rows.Count <= 65536)
            {
                sb.Append("<TD style='border:1px solid black;' colspan='" + columncount + 1 + "'>");

                DataTable dtCollege = operation.GetTable4Command(string.Format("select upper(CompanyName) CompanyName,Address,acadmicyear from tblcompanymaster where companycode={0}", Convert.ToInt32(year)));

                sb.Append("<div align='center' style='color:blue;border:1px solid black;'><font size='5px'><b>" + dtCollege.Rows[0]["CompanyName"] + "</b></font></div>");

                sb.Append("<div align='center' style='width:100%; color:red; border:1px solid black;'><font size='2px'>" + dtCollege.Rows[0]["Address"] + "</font></div>");
                sb.Append("<div align='center' style='width:100%; color:black; border:1px solid black;'><font size='2px'>&emsp;&emsp;</font></div>");
                sb.Append("<div align='center' style='width:100%; color:black; border:1px solid black;'><font size='3px'><b>Caste Wise Report</b></font></div>");

                sb.Append("</td></TR>");
                sb.Append("<div><tr><td colspan='9'><span><table border='0' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; background:white; width:100%'><td align='left'><b>&emsp;Standard:&emsp;" + Convert.ToString(standard) + "</b></td><td align='right'><b>Academic Year:&emsp;" + dtCollege.Rows[0]["acadmicyear"] + "&emsp;</b></td></table></span></td></tr></div>");
                sb.Append("<tr>");
                for (Int32 z = 0; z < columncount ; z++)
                {
                    sb.Append("<Td style='border:1px solid black;text-align:center'>");
                    sb.Append("<B>");
                    sb.Append(dtvalue.Columns[z].ColumnName);
                    sb.Append("</B>");
                    sb.Append("</Td>");
                }
                sb.Append("<tr>");
                //int count = 1 , open = 0 , obc = 0, nt = 0, st = 0, sc = 0 ,FinalTotal = 0;
                //foreach (DataRow row in dtvalue.Rows)
                //{
                    //sb.Append("<TR>");
                    //sb.Append("<Td align='center'><b>" + row["Batch"] + "</b>");
                    //sb.Append("<Td align='center'><b>" + row["Class"] + "</b>");
                    //sb.Append("<Td align='center'><b>" + row["Division"] + "</b>");
                    //sb.Append("<Td align='center'><b>" + row["OPEN"] + "</b>");
                    //sb.Append("<Td align='center'><b>" + row["OBC"] + "</b>");
                    //sb.Append("<Td align='center'><b>" + row["NT"] + "</b>");
                    //sb.Append("<Td align='center'><b>" + row["ST"] + "</b>");
                    //sb.Append("<Td align='center'><b>" + row["SC"] + "</b>");
                    //sb.Append("<Td align='center'><b>" + row["Total"] + "</b>");
                    //sb.Append("</TR>");
                foreach (DataRow row in dtvalue.Rows)
                {
                    sb.Append("<TR>");
                    //sb.Append("<td>" + count + "</td>");
                    for (int i = 0; i <= columncount - 1; i++)
                    {
                        if (i <= 2)
                        {
                            sb.Append("<Td style='width: 10%;' align='center'><b>" + row[i] + "</b>");   
                        }
                        if(i==3)
                        {
                            open += Convert.ToInt16(Convert.ToString(row[3]) == "" ? "0" : row[3]);
                            sb.Append("<Td style='width: 10%;' align='center'><b>" + row[3] + "</b>");
                            FinalTotal += open;
                        }
                        if (i == 4)
                        {
                            obc += Convert.ToInt16(Convert.ToString(row[4]) == "" ? "0" : row[4]);
                            sb.Append("<Td style='width: 10%;' align='center'><b>" + row[4] + "</b>");
                            FinalTotal += obc;
                        }
                        if (i == 5)
                        {
                            nt += Convert.ToInt16(Convert.ToString(row[5]) == "" ? "0" : row[5]);
                            sb.Append("<Td style='width: 10%;' align='center'><b>" + row[5] + "</b>");
                            FinalTotal += nt;
                        }
                        if (i == 6)
                        {
                            st += Convert.ToInt16(Convert.ToString(row[6]) == "" ? "0" : row[6]);
                            sb.Append("<Td style='width: 10%;' align='center'><b>" + row[6] + "</b>");
                            FinalTotal += st;
                        }
                        if (i == 7)
                        {
                            sc += Convert.ToInt16(Convert.ToString(row[7]) == "" ? "0" : row[7]);
                            sb.Append("<Td style='width: 10%;' align='center'><b>" + row[7] + "</b>");
                            FinalTotal += sc;
                        }
                        if (i == 8)
                        {
                           // Total += Convert.ToInt16(Convert.ToString(row[8]) == "" ? "0" : row[7]);
                            sb.Append("<Td style='width: 10%;' align='center'><b>" + row[8] + "</b>");
                            //FinalTotal += sc;
                        }

                    }
                }
               

                
                //sb.Append("</TR>");
            }

            // Total = Totalpaid;
            sb.Append("<TR><td colspan='3' style='border:1px solid black; text-align:center;'>");
            sb.Append("<font style='font-size:14.0pt; font-family:Times New Roman; text-align='center'>Total Student" + "</font> </td>");
            //-=-=sb.Append("<td style='width:21.6%;'>" + open + "</td><td style='width:21.3%;'>" + Convert.ToInt32(obc) + "</td><td style='width:11.5%;'>" + Convert.ToInt32(nt) + "</td><td>" + Convert.ToInt32(st) + "</td><td>" + Convert.ToInt32(sc) + "</td><td>" + Convert.ToInt32(open + obc + nt + st + sc) + "</td></tr>");
            sb.Append("<td style='width:10%;font-size:14.0pt; font-family:Book Antiqua;text-align: center;'>" + open + "</td><td style='width:10%;font-size:14.0pt; font-family:Book Antiqua; text-align:center'>" + Convert.ToInt32(obc) + "</td><td style='width:10%;font-size:14.0pt; font-family:Book Antiqua;text-align: center;'>" + Convert.ToInt32(nt) + "</td><td style='width:10%;font-size:14.0pt; font-family:Book Antiqua; text-align:center'>" + Convert.ToInt32(st) + "</td><td style='width:10%;font-size:14.0pt; font-family:Book Antiqua; text-align:center'>" + Convert.ToInt32(sc) + "</td><td style='width:10%;font-size:14.0pt; font-family:Book Antiqua; text-align:center'>" + Convert.ToInt32(open + obc + nt + st + sc) + "</td></tr>");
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


    #region OLD_PRINT
    //[WebMethod]
    //public static string viewstudentdetails()
    //{
    //    string FileName = "TotalStudent"; int cols = 0;
    //    DataTable dtvalue = (DataTable)HttpContext.Current.Session["dt"];
    //    string Batch = Convert.ToString(HttpContext.Current.Session["Batch"]);
    //    int year = 0;
    //    if (Convert.ToInt32(HttpContext.Current.Session["acad"]) == 0)
    //    {
    //        year = Convert.ToInt32(HttpContext.Current.Session["Year"]);
    //    }
    //    else
    //    {
    //        year = Convert.ToInt32(HttpContext.Current.Session["Year"]);
    //    }
    //    string standard = "";
    //    StringBuilder sb = new StringBuilder();
    //    OperationClass operation = new OperationClass();
    //    try
    //    {
    //        if (Batch == "1")
    //        {
    //            standard = "All";
    //        }
    //        else
    //        {
    //            standard = Batch;
    //        }
    //        sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
    //        sb.Append("<font style='font-size:10.0pt; font-family:Calibri;'>");
    //        sb.Append("<BR><BR><BR>");
    //        sb.Append("<center><Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; background:white; width:80%'> <TR style='border:1px solid black;'>");
    //        Int32 columncount = dtvalue.Columns.Count - 3;
    //        int b = 0, g = 0, total = 0, totalbg = 0;
    //        if (dtvalue.Rows.Count <= 65536)
    //        {
    //            sb.Append("<TD style='border:1px solid black;' colspan='" + columncount + 1 + "'>");

    //            DataTable dtCollege = operation.GetTable4Command(string.Format("select upper(CompanyName) CompanyName,Address,acadmicyear from tblcompanymaster where companycode={0}", Convert.ToInt32(year)));

    //            sb.Append("<div align='center' style='color:blue;border:1px solid black;'><font size='5px'><b>" + dtCollege.Rows[0]["CompanyName"] + "</b></font></div>");

    //            sb.Append("<div align='center' style='width:100%; color:red; border:1px solid black;'><font size='2px'>" + dtCollege.Rows[0]["Address"] + "</font></div>");
    //            sb.Append("<div align='center' style='width:100%; color:black; border:1px solid black;'><font size='2px'>&emsp;&emsp;</font></div>");
    //            sb.Append("<div align='center' style='width:100%; color:black; border:1px solid black;'><font size='3px'><b>Information of Total Students</b></font></div>");

    //            sb.Append("</td></TR>");
    //            sb.Append("<div><tr><td colspan='9'><span><table border='0' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; background:white; width:100%'><td align='left'><b>&emsp;Standard:&emsp;" + Convert.ToString(standard) + "</b></td><td align='right'><b>Academic Year:&emsp;" + dtCollege.Rows[0]["acadmicyear"] + "&emsp;</b></td></table></span></td></tr></div>");
    //            //sb.Append("<tr>");
    //            //for (Int32 z = 0; z <= columncount; z++)
    //            //{
    //            //    sb.Append("<Td style='border:1px solid black;'>");
    //            //    sb.Append("<B>");
    //            //    sb.Append(dtvalue.Columns[z].ColumnName);
    //            //    sb.Append("</B>");
    //            //    sb.Append("</Td>");
    //            //}
    //            sb.Append("<tr>");
    //            sb.Append("<Td style='width:15px;'><B>Batch</B></Td>");
    //            sb.Append("<Td style='width:15px;'><B>Class</B></Td>");
    //            sb.Append("<Td style='width:18%;'><B>Division</B></Td>");
    //            sb.Append("<Td style='width:10px;'><B>NoofBoys</B></Td>");
    //            sb.Append("<Td style='width:10px;'><B>NoofGirls</B></Td>");
    //            sb.Append("<Td style='width:12px;'><B>Total</B></Td>");
    //            sb.Append("<Td style='width:8px;'><B>TotalStudent</B></Td>");
    //            sb.Append("</TR>");

    //            for (int z = 0; z < dtvalue.Rows.Count; z++)
    //            {
    //                b += Convert.ToInt32(dtvalue.Rows[z]["NoofBoys"].ToString());
    //                g += Convert.ToInt32(dtvalue.Rows[z]["NoofGirls"].ToString());
    //                //totalbg += Convert.ToInt32(b + g);
    //                int i = 0;
    //                if (z != dtvalue.Rows.Count - 1)
    //                {
    //                    if (Convert.ToString(dtvalue.Rows[z]["Row"]) == Convert.ToString(dtvalue.Rows[z + 1]["Row"]))
    //                    {
    //                        for (i = 0; i < columncount; i++)
    //                        {
    //                            if (i == 0)
    //                            {
    //                                if (Convert.ToInt32(dtvalue.Rows[z]["Row"]) == Convert.ToInt32(dtvalue.Rows[z + 1]["Row"]))
    //                                {
    //                                    cols++;
    //                                    int invalue = cols;

    //                                    total += Convert.ToInt32(Convert.ToInt32(dtvalue.Rows[z]["NoofBoys"].ToString()) + Convert.ToInt32(dtvalue.Rows[z]["NoofGirls"].ToString()));
    //                                    if (Convert.ToInt32(invalue + 1) != Convert.ToInt32(dtvalue.Rows.Count))
    //                                    {
    //                                        if (Convert.ToInt32(dtvalue.Rows[invalue]["Row"]) == Convert.ToInt32(dtvalue.Rows[invalue + 1]["Row"]))
    //                                        {
    //                                            cols++;
    //                                            int intvalue2 = cols;
    //                                            //b += Convert.ToInt32(dtvalue.Rows[z]["NoofBoys"].ToString());
    //                                            //g += Convert.ToInt32(dtvalue.Rows[z]["NoofGirls"].ToString());
    //                                            //totalbg += Convert.ToInt32(b + g);
    //                                            //total += Convert.ToInt32(Convert.ToInt32(dtvalue.Rows[invalue]["NoofBoys"].ToString()) + Convert.ToInt32(dtvalue.Rows[invalue]["NoofGirls"].ToString()));
    //                                            if (Convert.ToInt32(intvalue2 + 1) != Convert.ToInt32(dtvalue.Rows.Count))
    //                                            {
    //                                                if (Convert.ToInt32(dtvalue.Rows[intvalue2]["Row"]) == Convert.ToInt32(dtvalue.Rows[intvalue2 + 1]["Row"]))
    //                                                {
    //                                                    cols++;
    //                                                    int intvalue3 = cols;
    //                                                    //b += Convert.ToInt32(dtvalue.Rows[z]["NoofBoys"].ToString());
    //                                                    //g += Convert.ToInt32(dtvalue.Rows[z]["NoofGirls"].ToString());
    //                                                    //totalbg += Convert.ToInt32(b + g);
    //                                                    //total += Convert.ToInt32(Convert.ToInt32(dtvalue.Rows[intvalue2]["NoofBoys"].ToString()) + Convert.ToInt32(dtvalue.Rows[intvalue2]["NoofGirls"].ToString()));
    //                                                    if (Convert.ToInt32(intvalue3 + 1) != Convert.ToInt32(dtvalue.Rows.Count))
    //                                                    {
    //                                                        if (Convert.ToInt32(dtvalue.Rows[intvalue3]["Row"]) == Convert.ToInt32(dtvalue.Rows[intvalue3 + 1]["Row"]))
    //                                                        {
    //                                                            cols++;
    //                                                            int intvalue4 = cols;
    //                                                            //b += Convert.ToInt32(dtvalue.Rows[z]["NoofBoys"].ToString());
    //                                                            //g += Convert.ToInt32(dtvalue.Rows[z]["NoofGirls"].ToString());
    //                                                            //totalbg += Convert.ToInt32(b + g);
    //                                                            //total += Convert.ToInt32(Convert.ToInt32(dtvalue.Rows[intvalue3]["NoofBoys"].ToString()) + Convert.ToInt32(dtvalue.Rows[intvalue3]["NoofGirls"].ToString()));
    //                                                            if (Convert.ToInt32(intvalue4 + 1) != Convert.ToInt32(dtvalue.Rows.Count))
    //                                                            {
    //                                                                if (Convert.ToInt32(dtvalue.Rows[intvalue4]["Row"]) == Convert.ToInt32(dtvalue.Rows[intvalue4 + 1]["Row"]))
    //                                                                {
    //                                                                    cols++;
    //                                                                    int intvalue5 = cols;
    //                                                                    //b += Convert.ToInt32(dtvalue.Rows[z]["NoofBoys"].ToString());
    //                                                                    //g += Convert.ToInt32(dtvalue.Rows[z]["NoofGirls"].ToString());
    //                                                                    //totalbg += Convert.ToInt32(b + g);
    //                                                                    //total += Convert.ToInt32(Convert.ToInt32(dtvalue.Rows[intvalue4]["NoofBoys"].ToString()) + Convert.ToInt32(dtvalue.Rows[intvalue4]["NoofGirls"].ToString()));
    //                                                                    if (Convert.ToInt32(intvalue5 + 1) != Convert.ToInt32(dtvalue.Rows.Count))
    //                                                                    {
    //                                                                        if (Convert.ToInt32(dtvalue.Rows[intvalue5]["Row"]) == Convert.ToInt32(dtvalue.Rows[intvalue5 + 1]["Row"]))
    //                                                                        {
    //                                                                            //cols++;
    //                                                                            total += Convert.ToInt32(Convert.ToInt32(dtvalue.Rows[intvalue5]["NoofBoys"].ToString()) + Convert.ToInt32(dtvalue.Rows[intvalue5]["NoofGirls"].ToString()));
    //                                                                            sb.Append("<TR style='border:1px solid black;'>");
    //                                                                            sb.Append("<Td style='width:15px;' rowspan='" + 1 + "'>");
    //                                                                            sb.Append(dtvalue.Rows[z]["Batch"].ToString());
    //                                                                            sb.Append("</Td>");
    //                                                                            sb.Append("<Td style='width:15px;' rowspan='" + 1 + "'>");
    //                                                                            sb.Append(dtvalue.Rows[z]["Class"].ToString());
    //                                                                            sb.Append("</Td>");

    //                                                                            sb.Append("<Td style='width:18%;'>" + dtvalue.Rows[z]["Division"].ToString() + "</Td>");
    //                                                                            sb.Append("<Td style='width:21.6%;'>" + dtvalue.Rows[z]["NoofBoys"].ToString() + "</Td>");
    //                                                                            sb.Append("<Td style='width:21.3%;'>" + dtvalue.Rows[z]["NoofGirls"].ToString() + "</Td>");
    //                                                                            sb.Append("<Td style='width:11.5%;'>" + dtvalue.Rows[z]["Total"].ToString() + "</Td>");
    //                                                                            sb.Append("<Td rowspan='" + cols + "'>" + total + "</Td></Tr>");

    //                                                                            total = 0;
    //                                                                        }
    //                                                                        else
    //                                                                        {
    //                                                                            //cols++;
    //                                                                            total += Convert.ToInt32(Convert.ToInt32(dtvalue.Rows[intvalue4]["NoofBoys"].ToString()) + Convert.ToInt32(dtvalue.Rows[intvalue4]["NoofGirls"].ToString()));
    //                                                                            if (Convert.ToString(z - 1) == "-1")
    //                                                                            {
    //                                                                                sb.Append("<TR style='border:1px solid black;'>");
    //                                                                                sb.Append("<Td style='width:15px;' rowspan='" + 1 + "'>");
    //                                                                                sb.Append(dtvalue.Rows[z]["Batch"].ToString());
    //                                                                                sb.Append("</Td>");
    //                                                                                sb.Append("<Td style='width:15px;' rowspan='" + 1 + "'>");
    //                                                                                sb.Append(dtvalue.Rows[z]["Class"].ToString());
    //                                                                                sb.Append("</Td>");


    //                                                                                sb.Append("<Td style='width:18%;'>" + dtvalue.Rows[z]["Division"].ToString() + "</Td>");
    //                                                                                sb.Append("<Td style='width:21.6%;'>" + dtvalue.Rows[z]["NoofBoys"].ToString() + "</Td>");
    //                                                                                sb.Append("<Td style='width:21.3%;'>" + dtvalue.Rows[z]["NoofGirls"].ToString() + "</Td>");
    //                                                                                sb.Append("<Td style='width:11.5%;'>" + dtvalue.Rows[z]["Total"].ToString() + "</Td>");
    //                                                                                sb.Append("<Td rowspan='" + cols + "'>" + total + "</Td></Tr>");

    //                                                                                cols = 0;
    //                                                                            }
    //                                                                            else
    //                                                                            {
    //                                                                                if (Convert.ToString(dtvalue.Rows[z]["Row"]) != Convert.ToString(dtvalue.Rows[z - 1]["Row"]))
    //                                                                                {
    //                                                                                    sb.Append("<TR style='border:1px solid black;'>");
    //                                                                                    sb.Append("<Td style='width:15px;' rowspan='" + 1 + "'>");
    //                                                                                    sb.Append(dtvalue.Rows[z]["Batch"].ToString());
    //                                                                                    sb.Append("</Td>");
    //                                                                                    sb.Append("<Td style='width:15px;' rowspan='" + 1 + "'>");
    //                                                                                    sb.Append(dtvalue.Rows[z]["Class"].ToString());
    //                                                                                    sb.Append("</Td>");


    //                                                                                }
    //                                                                                sb.Append("<Td style='width:18%;'>" + dtvalue.Rows[z]["Division"].ToString() + "</Td>");
    //                                                                                sb.Append("<Td style='width:21.6%;'>" + dtvalue.Rows[z]["NoofBoys"].ToString() + "</Td>");
    //                                                                                sb.Append("<Td style='width:21.3%;'>" + dtvalue.Rows[z]["NoofGirls"].ToString() + "</Td>");
    //                                                                                sb.Append("<Td style='width:11.5%;'>" + dtvalue.Rows[z]["Total"].ToString() + "</Td>");
    //                                                                                sb.Append("<Td rowspan='" + cols + "'>" + total + "</Td></Tr>");

    //                                                                                cols = 0;
    //                                                                            }
    //                                                                        }
    //                                                                    }
    //                                                                    else
    //                                                                    {
    //                                                                        //cols++;
    //                                                                        total += Convert.ToInt32(Convert.ToInt32(dtvalue.Rows[intvalue4]["NoofBoys"].ToString()) + Convert.ToInt32(dtvalue.Rows[intvalue4]["NoofGirls"].ToString()));
    //                                                                        if (Convert.ToString(z - 1) == "-1")
    //                                                                        {
    //                                                                            sb.Append("<TR style='border:1px solid black;'>");
    //                                                                            sb.Append("<Td style='width:15px;' rowspan='" + 1 + "'>");
    //                                                                            sb.Append(dtvalue.Rows[z]["Batch"].ToString());
    //                                                                            sb.Append("</Td>");
    //                                                                            sb.Append("<Td style='width:15px;' rowspan='" + 1 + "'>");
    //                                                                            sb.Append(dtvalue.Rows[z]["Class"].ToString());
    //                                                                            sb.Append("</Td>");


    //                                                                            sb.Append("<Td style='width:18%;'>" + dtvalue.Rows[z]["Division"].ToString() + "</Td>");
    //                                                                            sb.Append("<Td style='width:21.6%;'>" + dtvalue.Rows[z]["NoofBoys"].ToString() + "</Td>");
    //                                                                            sb.Append("<Td style='width:21.3%;'>" + dtvalue.Rows[z]["NoofGirls"].ToString() + "</Td>");
    //                                                                            sb.Append("<Td style='width:11.5%;'>" + dtvalue.Rows[z]["Total"].ToString() + "</Td>");
    //                                                                            sb.Append("<Td rowspan='" + cols + "'>" + total + "</Td></Tr>");

    //                                                                            cols = 0;
    //                                                                        }
    //                                                                        else
    //                                                                        {
    //                                                                            if (Convert.ToString(dtvalue.Rows[z]["Row"]) != Convert.ToString(dtvalue.Rows[z - 1]["Row"]))
    //                                                                            {
    //                                                                                sb.Append("<TR style='border:1px solid black;'>");
    //                                                                                sb.Append("<Td style='width:15px;' rowspan='" + 1 + "'>");
    //                                                                                sb.Append(dtvalue.Rows[z]["Batch"].ToString());
    //                                                                                sb.Append("</Td>");
    //                                                                                sb.Append("<Td style='width:15px;' rowspan='" + 1 + "'>");
    //                                                                                sb.Append(dtvalue.Rows[z]["Class"].ToString());
    //                                                                                sb.Append("</Td>");


    //                                                                            }
    //                                                                            sb.Append("<Td style='width:18%;'>" + dtvalue.Rows[z]["Division"].ToString() + "</Td>");
    //                                                                            sb.Append("<Td style='width:21.6%;'>" + dtvalue.Rows[z]["NoofBoys"].ToString() + "</Td>");
    //                                                                            sb.Append("<Td style='width:21.3%;'>" + dtvalue.Rows[z]["NoofGirls"].ToString() + "</Td>");
    //                                                                            sb.Append("<Td style='width:11.5%;'>" + dtvalue.Rows[z]["Total"].ToString() + "</Td>");
    //                                                                            sb.Append("<Td rowspan='" + cols + "'>" + total + "</Td></Tr>");

    //                                                                            cols = 0;
    //                                                                        }
    //                                                                    }
    //                                                                }
    //                                                                else
    //                                                                {
    //                                                                    //cols++;
    //                                                                    // total += Convert.ToInt32(Convert.ToInt32(dtvalue.Rows[intvalue4]["NoofBoys"].ToString()) + Convert.ToInt32(dtvalue.Rows[intvalue4]["NoofGirls"].ToString()));
    //                                                                    if (Convert.ToString(z - 1) == "-1")
    //                                                                    {
    //                                                                        sb.Append("<TR style='border:1px solid black;'>");
    //                                                                        sb.Append("<Td style='width:15px;' rowspan='" + 1 + "'>");
    //                                                                        sb.Append(dtvalue.Rows[z]["Batch"].ToString());
    //                                                                        sb.Append("</Td>");
    //                                                                        sb.Append("<Td style='width:15px;' rowspan='" + 1 + "'>");
    //                                                                        sb.Append(dtvalue.Rows[z]["Class"].ToString());
    //                                                                        sb.Append("</Td>");


    //                                                                        sb.Append("<Td style='width:18%;'>" + dtvalue.Rows[z]["Division"].ToString() + "</Td>");
    //                                                                        sb.Append("<Td style='width:21.6%;'>" + dtvalue.Rows[z]["NoofBoys"].ToString() + "</Td>");
    //                                                                        sb.Append("<Td style='width:21.3%;'>" + dtvalue.Rows[z]["NoofGirls"].ToString() + "</Td>");
    //                                                                        sb.Append("<Td style='width:11.5%;'>" + dtvalue.Rows[z]["Total"].ToString() + "</Td>");
    //                                                                        //sb.Append("<Td rowspan='" + cols + "'>" + total + "</Td></Tr>");

    //                                                                        cols = 0;
    //                                                                    }
    //                                                                    else
    //                                                                    {
    //                                                                        if (Convert.ToString(dtvalue.Rows[z]["Row"]) != Convert.ToString(dtvalue.Rows[z - 1]["Row"]))
    //                                                                        {
    //                                                                            sb.Append("<TR style='border:1px solid black;'>");
    //                                                                            sb.Append("<Td style='width:15px;' rowspan='" + 1 + "'>");
    //                                                                            sb.Append(dtvalue.Rows[z]["Batch"].ToString());
    //                                                                            sb.Append("</Td>");
    //                                                                            sb.Append("<Td style='width:15px;' rowspan='" + 1 + "'>");
    //                                                                            sb.Append(dtvalue.Rows[z]["Class"].ToString());
    //                                                                            sb.Append("</Td>");
    //                                                                            sb.Append("<Td style='width:18%;'>" + dtvalue.Rows[z]["Division"].ToString() + "</Td>");
    //                                                                            sb.Append("<Td style='width:21.6%;'>" + dtvalue.Rows[z]["NoofBoys"].ToString() + "</Td>");
    //                                                                            sb.Append("<Td style='width:21.3%;'>" + dtvalue.Rows[z]["NoofGirls"].ToString() + "</Td>");
    //                                                                            sb.Append("<Td style='width:11.5%;'>" + dtvalue.Rows[z]["Total"].ToString() + "</Td>");
    //                                                                            sb.Append("</tr>");

    //                                                                        }
    //                                                                        sb.Append("</tr>");
    //                                                                        sb.Append("<tr>");
    //                                                                        sb.Append("<td></td>");
    //                                                                        sb.Append("<td></td>");

    //                                                                        sb.Append("<Td style='width:18%;'>" + dtvalue.Rows[z]["Division"].ToString() + "</Td>");
    //                                                                        sb.Append("<Td style='width:21.6%;'>" + dtvalue.Rows[z]["NoofBoys"].ToString() + "</Td>");
    //                                                                        sb.Append("<Td style='width:21.3%;'>" + dtvalue.Rows[z]["NoofGirls"].ToString() + "</Td>");
    //                                                                        sb.Append("<Td style='width:11.5%;'>" + dtvalue.Rows[z]["Total"].ToString() + "</Td>");
    //                                                                        sb.Append("</tr>");
    //                                                                        // sb.Append("<Td rowspan='" + cols + "'>" + total + "</Td></Tr>");

    //                                                                        cols = 0;
    //                                                                    }
    //                                                                }
    //                                                            }
    //                                                            else
    //                                                            {
    //                                                                //cols++;
    //                                                                total += Convert.ToInt32(Convert.ToInt32(dtvalue.Rows[intvalue4]["NoofBoys"].ToString()) + Convert.ToInt32(dtvalue.Rows[intvalue4]["NoofGirls"].ToString()));
    //                                                                if (Convert.ToString(z - 1) == "-1")
    //                                                                {
    //                                                                    sb.Append("<TR style='border:1px solid black;'>");
    //                                                                    sb.Append("<Td style='width:15px;' rowspan='" + 1 + "'>");
    //                                                                    sb.Append(dtvalue.Rows[z]["Batch"].ToString());
    //                                                                    sb.Append("</Td>");
    //                                                                    sb.Append("<Td style='width:15px;' rowspan='" + 1 + "'>");
    //                                                                    sb.Append(dtvalue.Rows[z]["Class"].ToString());
    //                                                                    sb.Append("</Td>");


    //                                                                    sb.Append("<Td style='width:18%;'>" + dtvalue.Rows[z]["Division"].ToString() + "</Td>");
    //                                                                    sb.Append("<Td style='width:21.6%;'>" + dtvalue.Rows[z]["NoofBoys"].ToString() + "</Td>");
    //                                                                    sb.Append("<Td style='width:21.3%;'>" + dtvalue.Rows[z]["NoofGirls"].ToString() + "</Td>");
    //                                                                    sb.Append("<Td style='width:11.5%;'>" + dtvalue.Rows[z]["Total"].ToString() + "</Td>");
    //                                                                    sb.Append("<Td rowspan='" + cols + "'>" + total + "</Td></Tr>");

    //                                                                    cols = 0;
    //                                                                }
    //                                                                else
    //                                                                {
    //                                                                    if (Convert.ToString(dtvalue.Rows[z]["Row"]) != Convert.ToString(dtvalue.Rows[z - 1]["Row"]))
    //                                                                    {
    //                                                                        sb.Append("<TR style='border:1px solid black;'>");
    //                                                                        sb.Append("<Td style='width:15px;' rowspan='" + 1 + "'>");
    //                                                                        sb.Append(dtvalue.Rows[z]["Batch"].ToString());
    //                                                                        sb.Append("</Td>");
    //                                                                        sb.Append("<Td style='width:15px;' rowspan='" + 1 + "'>");
    //                                                                        sb.Append(dtvalue.Rows[z]["Class"].ToString());
    //                                                                        sb.Append("</Td>");


    //                                                                    }
    //                                                                    sb.Append("<Td style='width:18%;'>" + dtvalue.Rows[z]["Division"].ToString() + "</Td>");
    //                                                                    sb.Append("<Td style='width:21.6%;'>" + dtvalue.Rows[z]["NoofBoys"].ToString() + "</Td>");
    //                                                                    sb.Append("<Td style='width:21.3%;'>" + dtvalue.Rows[z]["NoofGirls"].ToString() + "</Td>");
    //                                                                    sb.Append("<Td style='width:11.5%;'>" + dtvalue.Rows[z]["Total"].ToString() + "</Td>");
    //                                                                    sb.Append("<Td rowspan='" + cols + "'>" + total + "</Td></Tr>");

    //                                                                    cols = 0;
    //                                                                }
    //                                                            }
    //                                                        }
    //                                                        else
    //                                                        {
    //                                                            //cols++;
    //                                                            //total += Convert.ToInt32(Convert.ToInt32(dtvalue.Rows[intvalue3]["NoofBoys"].ToString()) + Convert.ToInt32(dtvalue.Rows[intvalue3]["NoofGirls"].ToString()));
    //                                                            if (Convert.ToString(z - 1) == "-1")
    //                                                            {
    //                                                                sb.Append("<TR style='border:1px solid black;'>");
    //                                                                sb.Append("<Td style='width:15px;' rowspan='" + 1 + "'>");
    //                                                                sb.Append(dtvalue.Rows[z]["Batch"].ToString());
    //                                                                sb.Append("</Td>");
    //                                                                sb.Append("<Td style='width:15px;' rowspan='" + 1 + "'>");
    //                                                                sb.Append(dtvalue.Rows[z]["Class"].ToString());
    //                                                                sb.Append("</Td>");


    //                                                                sb.Append("<Td style='width:18%;'>" + dtvalue.Rows[z]["Division"].ToString() + "</Td>");
    //                                                                sb.Append("<Td style='width:21.6%;'>" + dtvalue.Rows[z]["NoofBoys"].ToString() + "</Td>");
    //                                                                sb.Append("<Td style='width:21.3%;'>" + dtvalue.Rows[z]["NoofGirls"].ToString() + "</Td>");
    //                                                                sb.Append("<Td style='width:11.5%;'>" + dtvalue.Rows[z]["Total"].ToString() + "</Td>");
    //                                                                sb.Append("<Td></Td></Tr>");

    //                                                                cols = 0;
    //                                                            }
    //                                                            else
    //                                                            {
    //                                                                if (Convert.ToString(dtvalue.Rows[z]["Row"]) != Convert.ToString(dtvalue.Rows[z - 1]["Row"]))
    //                                                                {
    //                                                                    sb.Append("<TR style='border:1px solid black;'>");
    //                                                                    sb.Append("<Td style='width:15px;' rowspan='" + 1 + "'>");
    //                                                                    sb.Append(dtvalue.Rows[z]["Batch"].ToString());
    //                                                                    sb.Append("</Td>");
    //                                                                    sb.Append("<Td style='width:15px;' rowspan='" + 1 + "'>");
    //                                                                    sb.Append(dtvalue.Rows[z]["Class"].ToString());
    //                                                                    sb.Append("</Td>");
    //                                                                    sb.Append("<Td style='width:18%;'>" + dtvalue.Rows[z]["Division"].ToString() + "</Td>");
    //                                                                    sb.Append("<Td style='width:21.6%;'>" + dtvalue.Rows[z]["NoofBoys"].ToString() + "</Td>");
    //                                                                    sb.Append("<Td style='width:21.3%;'>" + dtvalue.Rows[z]["NoofGirls"].ToString() + "</Td>");
    //                                                                    sb.Append("<Td style='width:11.5%;'>" + dtvalue.Rows[z]["Total"].ToString() + "</Td>");
    //                                                                    sb.Append("</tr>");


    //                                                                }
    //                                                                sb.Append("</tr>");
    //                                                                sb.Append("<tr>");
    //                                                                sb.Append("<td></td>");
    //                                                                sb.Append("<td></td>");
    //                                                                sb.Append("<Td style='width:18%;'>" + dtvalue.Rows[z]["Division"].ToString() + "</Td>");
    //                                                                sb.Append("<Td style='width:21.6%;'>" + dtvalue.Rows[z]["NoofBoys"].ToString() + "</Td>");
    //                                                                sb.Append("<Td style='width:21.3%;'>" + dtvalue.Rows[z]["NoofGirls"].ToString() + "</Td>");
    //                                                                sb.Append("<Td style='width:11.5%;'>" + dtvalue.Rows[z]["Total"].ToString() + "</Td>");
    //                                                                sb.Append("<Td></Td></Tr>");

    //                                                                cols = 0;
    //                                                            }
    //                                                        }
    //                                                    }
    //                                                    else
    //                                                    {
    //                                                        //cols++;
    //                                                        //    total += Convert.ToInt32(Convert.ToInt32(dtvalue.Rows[intvalue3]["NoofBoys"].ToString()) + Convert.ToInt32(dtvalue.Rows[intvalue3]["NoofGirls"].ToString()));
    //                                                        if (Convert.ToString(z - 1) == "-1")
    //                                                        {
    //                                                            sb.Append("<TR style='border:1px solid black;'>");
    //                                                            sb.Append("<Td style='width:15px;' rowspan='" + 1 + "'>");
    //                                                            sb.Append(dtvalue.Rows[z]["Batch"].ToString());
    //                                                            sb.Append("</Td>");
    //                                                            sb.Append("<Td style='width:15px;' rowspan='" + 1 + "'>");
    //                                                            sb.Append(dtvalue.Rows[z]["Class"].ToString());
    //                                                            sb.Append("</Td>");


    //                                                            sb.Append("<Td style='width:18%;'>" + dtvalue.Rows[z]["Division"].ToString() + "</Td>");
    //                                                            sb.Append("<Td style='width:21.6%;'>" + dtvalue.Rows[z]["NoofBoys"].ToString() + "</Td>");
    //                                                            sb.Append("<Td style='width:21.3%;'>" + dtvalue.Rows[z]["NoofGirls"].ToString() + "</Td>");
    //                                                            sb.Append("<Td style='width:11.5%;'>" + dtvalue.Rows[z]["Total"].ToString() + "</Td>");
    //                                                            sb.Append("<Td></Td></Tr>");

    //                                                            cols = 0;
    //                                                        }
    //                                                        else
    //                                                        {
    //                                                            if (Convert.ToString(dtvalue.Rows[z]["Row"]) != Convert.ToString(dtvalue.Rows[z - 1]["Row"]))
    //                                                            {
    //                                                                sb.Append("<TR style='border:1px solid black;'>");
    //                                                                sb.Append("<Td style='width:15px;' rowspan='" + 1 + "'>");
    //                                                                sb.Append(dtvalue.Rows[z]["Batch"].ToString());
    //                                                                sb.Append("</Td>");
    //                                                                sb.Append("<Td style='width:15px;' rowspan='" + 1 + "'>");
    //                                                                sb.Append(dtvalue.Rows[z]["Class"].ToString());
    //                                                                sb.Append("</Td>");

    //                                                                sb.Append("<Td style='width:18%;'>" + dtvalue.Rows[z]["Division"].ToString() + "</Td>");
    //                                                                sb.Append("<Td style='width:21.6%;'>" + dtvalue.Rows[z]["NoofBoys"].ToString() + "</Td>");
    //                                                                sb.Append("<Td style='width:21.3%;'>" + dtvalue.Rows[z]["NoofGirls"].ToString() + "</Td>");
    //                                                                sb.Append("<Td style='width:11.5%;'>" + dtvalue.Rows[z]["Total"].ToString() + "</Td>");
    //                                                                sb.Append("</tr>");
    //                                                            }
    //                                                            sb.Append("</tr>");
    //                                                            sb.Append("<tr>");
    //                                                            sb.Append("<td></td>");
    //                                                            sb.Append("<td></td>");
    //                                                            sb.Append("<Td style='width:18%;'>" + dtvalue.Rows[z]["Division"].ToString() + "</Td>");
    //                                                            sb.Append("<Td style='width:21.6%;'>" + dtvalue.Rows[z]["NoofBoys"].ToString() + "</Td>");
    //                                                            sb.Append("<Td style='width:21.3%;'>" + dtvalue.Rows[z]["NoofGirls"].ToString() + "</Td>");
    //                                                            sb.Append("<Td style='width:11.5%;'>" + dtvalue.Rows[z]["Total"].ToString() + "</Td>");
    //                                                            sb.Append("<Td></Td></Tr>");

    //                                                            cols = 0;
    //                                                        }
    //                                                    }
    //                                                }
    //                                                else
    //                                                {
    //                                                    //cols++;
    //                                                    //total += Convert.ToInt32(Convert.ToInt32(dtvalue.Rows[intvalue2]["NoofBoys"].ToString()) + Convert.ToInt32(dtvalue.Rows[intvalue2]["NoofGirls"].ToString()));
    //                                                    if (Convert.ToString(z - 1) == "-1")
    //                                                    {
    //                                                        sb.Append("<TR style='border:1px solid black;'>");
    //                                                        sb.Append("<Td style='width:15px;' rowspan='" + 1 + "'>");
    //                                                        sb.Append(dtvalue.Rows[z]["Batch"].ToString());
    //                                                        sb.Append("</Td>");
    //                                                        sb.Append("<Td style='width:15px;' rowspan='" + 1 + "'>");
    //                                                        sb.Append(dtvalue.Rows[z]["Class"].ToString());
    //                                                        sb.Append("</Td>");


    //                                                        sb.Append("<Td style='width:18%;'>" + dtvalue.Rows[z]["Division"].ToString() + "</Td>");
    //                                                        sb.Append("<Td style='width:21.6%;'>" + dtvalue.Rows[z]["NoofBoys"].ToString() + "</Td>");
    //                                                        sb.Append("<Td style='width:21.3%;'>" + dtvalue.Rows[z]["NoofGirls"].ToString() + "</Td>");
    //                                                        sb.Append("<Td style='width:11.5%;'>" + dtvalue.Rows[z]["Total"].ToString() + "</Td>");
    //                                                        sb.Append("<Td rowspan='" + cols + "'>" + total + "</Td></Tr>");

    //                                                        cols = 0;
    //                                                    }
    //                                                    else
    //                                                    {

    //                                                        if (Convert.ToString(dtvalue.Rows[z]["Row"]) != Convert.ToString(dtvalue.Rows[z - 1]["Row"]))
    //                                                        {
    //                                                            sb.Append("<TR style='border:1px solid black;'>");
    //                                                            sb.Append("<Td style='width:15px;' rowspan='" + 1 + "'>");
    //                                                            sb.Append(dtvalue.Rows[z]["Batch"].ToString());
    //                                                            sb.Append("</Td>");
    //                                                            sb.Append("<Td style='width:15px;' rowspan='" + 1 + "'>");
    //                                                            sb.Append(dtvalue.Rows[z]["Class"].ToString());
    //                                                            sb.Append("</Td>");


    //                                                        }
    //                                                        sb.Append("<Td style='width:18%;'>" + dtvalue.Rows[z]["Division"].ToString() + "</Td>");
    //                                                        sb.Append("<Td style='width:21.6%;'>" + dtvalue.Rows[z]["NoofBoys"].ToString() + "</Td>");
    //                                                        sb.Append("<Td style='width:21.3%;'>" + dtvalue.Rows[z]["NoofGirls"].ToString() + "</Td>");
    //                                                        sb.Append("<Td style='width:11.5%;'>" + dtvalue.Rows[z]["Total"].ToString() + "</Td>");
    //                                                        sb.Append("<Td rowspan='" + cols + "'>" + total + "</Td></Tr>");

    //                                                        cols = 0;
    //                                                    }
    //                                                }
    //                                            }
    //                                            else
    //                                            {
    //                                                //cols++;
    //                                                total += Convert.ToInt32(Convert.ToInt32(dtvalue.Rows[intvalue2]["NoofBoys"].ToString()) + Convert.ToInt32(dtvalue.Rows[intvalue2]["NoofGirls"].ToString()));
    //                                                if (Convert.ToString(dtvalue.Rows[z]["Row"]) != Convert.ToString(dtvalue.Rows[z - 1]["Row"]))
    //                                                {
    //                                                    sb.Append("<TR style='border:1px solid black;'>");
    //                                                    sb.Append("<Td style='width:15px;' rowspan='" + 1 + "'>");
    //                                                    sb.Append(dtvalue.Rows[z]["Batch"].ToString());
    //                                                    sb.Append("</Td>");
    //                                                    sb.Append("<Td style='width:15px;' rowspan='" + 1 + "'>");
    //                                                    sb.Append(dtvalue.Rows[z]["Class"].ToString());
    //                                                    sb.Append("</Td>");


    //                                                }
    //                                                sb.Append("<Td style='width:18%;'>" + dtvalue.Rows[z]["Division"].ToString() + "</Td>");
    //                                                sb.Append("<Td style='width:21.6%;'>" + dtvalue.Rows[z]["NoofBoys"].ToString() + "</Td>");
    //                                                sb.Append("<Td style='width:21.3%;'>" + dtvalue.Rows[z]["NoofGirls"].ToString() + "</Td>");
    //                                                sb.Append("<Td style='width:11.5%;'>" + dtvalue.Rows[z]["Total"].ToString() + "</Td>");
    //                                                sb.Append("<Td rowspan='" + cols + "'>" + total + "</Td></Tr>");

    //                                                cols = 0;
    //                                            }
    //                                        }
    //                                        else
    //                                        {
    //                                            //cols++;
    //                                            //total += Convert.ToInt32(Convert.ToInt32(dtvalue.Rows[invalue]["NoofBoys"].ToString()) + Convert.ToInt32(dtvalue.Rows[invalue]["NoofGirls"].ToString()));
    //                                            if (Convert.ToString(z - 1) == "-1")
    //                                            {
    //                                                sb.Append("<TR style='border:1px solid black;'>");
    //                                                sb.Append("<Td style='width:15px;' rowspan='" + 1 + "'>");
    //                                                sb.Append(dtvalue.Rows[z]["Batch"].ToString());
    //                                                sb.Append("</Td>");
    //                                                sb.Append("<Td style='width:15px;' rowspan='" + 1 + "'>");
    //                                                sb.Append(dtvalue.Rows[z]["Class"].ToString());
    //                                                sb.Append("</Td>");


    //                                                sb.Append("<Td style='width:18%;'>" + dtvalue.Rows[z]["Division"].ToString() + "</Td>");
    //                                                sb.Append("<Td style='width:21.6%;'>" + dtvalue.Rows[z]["NoofBoys"].ToString() + "</Td>");
    //                                                sb.Append("<Td style='width:21.3%;'>" + dtvalue.Rows[z]["NoofGirls"].ToString() + "</Td>");
    //                                                sb.Append("<Td style='width:11.5%;'>" + dtvalue.Rows[z]["Total"].ToString() + "</Td>");
    //                                                sb.Append("<Td rowspan='" + cols + "'>" + total + "</Td></Tr>");

    //                                                cols = 0;
    //                                            }
    //                                            else
    //                                            {
    //                                                if (Convert.ToString(dtvalue.Rows[z]["Row"]) != Convert.ToString(dtvalue.Rows[z - 1]["Row"]))
    //                                                {
    //                                                    sb.Append("<TR style='border:1px solid black;'>");
    //                                                    sb.Append("<Td style='width:15px;' rowspan='" + 1 + "'>");
    //                                                    sb.Append(dtvalue.Rows[z]["Batch"].ToString());
    //                                                    sb.Append("</Td>");
    //                                                    sb.Append("<Td style='width:15px;' rowspan='" + 1 + "'>");
    //                                                    sb.Append(dtvalue.Rows[z]["Class"].ToString());
    //                                                    sb.Append("</Td>");


    //                                                }
    //                                                sb.Append("<Td style='width:18%;'>" + dtvalue.Rows[z]["Division"].ToString() + "</Td>");
    //                                                sb.Append("<Td style='width:21.6%;'>" + dtvalue.Rows[z]["NoofBoys"].ToString() + "</Td>");
    //                                                sb.Append("<Td style='width:21.3%;'>" + dtvalue.Rows[z]["NoofGirls"].ToString() + "</Td>");
    //                                                sb.Append("<Td style='width:11.5%;'>" + dtvalue.Rows[z]["Total"].ToString() + "</Td>");
    //                                                sb.Append("<Td rowspan='" + cols + "'>" + total + "</Td></Tr>");

    //                                                cols = 0;
    //                                            }
    //                                        }
    //                                    }
    //                                    else
    //                                    {
    //                                        //cols++;
    //                                        //total += Convert.ToInt32(Convert.ToInt32(dtvalue.Rows[invalue]["NoofBoys"].ToString()) + Convert.ToInt32(dtvalue.Rows[invalue]["NoofGirls"].ToString()));
    //                                        if (Convert.ToString(z - 1) == "-1")
    //                                        {
    //                                            sb.Append("<TR style='border:1px solid black;'>");
    //                                            sb.Append("<Td style='width:15px;' rowspan='" + 1 + "'>");
    //                                            sb.Append(dtvalue.Rows[z]["Batch"].ToString());
    //                                            sb.Append("</Td>");
    //                                            sb.Append("<Td style='width:15px;' rowspan='" + 1 + "'>");
    //                                            sb.Append(dtvalue.Rows[z]["Class"].ToString());
    //                                            sb.Append("</Td>");


    //                                            sb.Append("<Td style='width:18%;'>" + dtvalue.Rows[z]["Division"].ToString() + "</Td>");
    //                                            sb.Append("<Td style='width:21.6%;'>" + dtvalue.Rows[z]["NoofBoys"].ToString() + "</Td>");
    //                                            sb.Append("<Td style='width:21.3%;'>" + dtvalue.Rows[z]["NoofGirls"].ToString() + "</Td>");
    //                                            sb.Append("<Td style='width:11.5%;'>" + dtvalue.Rows[z]["Total"].ToString() + "</Td>");
    //                                            sb.Append("<Td rowspan='" + cols + "'>" + total + "</Td></Tr>");

    //                                            cols = 0;
    //                                        }
    //                                        else
    //                                        {
    //                                            if (Convert.ToString(dtvalue.Rows[z]["Row"]) != Convert.ToString(dtvalue.Rows[z - 1]["Row"]))
    //                                            {
    //                                                sb.Append("<TR style='border:1px solid black;'>");
    //                                                sb.Append("<Td style='width:15px;' rowspan='" + 1 + "'>");
    //                                                sb.Append(dtvalue.Rows[z]["Batch"].ToString());
    //                                                sb.Append("</Td>");
    //                                                sb.Append("<Td style='width:15px;' rowspan='" + 1 + "'>");
    //                                                sb.Append(dtvalue.Rows[z]["Class"].ToString());
    //                                                sb.Append("</Td>");


    //                                            }
    //                                            sb.Append("<Td style='width:18%;'>" + dtvalue.Rows[z]["Division"].ToString() + "</Td>");
    //                                            sb.Append("<Td style='width:21.6%;'>" + dtvalue.Rows[z]["NoofBoys"].ToString() + "</Td>");
    //                                            sb.Append("<Td style='width:21.3%;'>" + dtvalue.Rows[z]["NoofGirls"].ToString() + "</Td>");
    //                                            sb.Append("<Td style='width:11.5%;'>" + dtvalue.Rows[z]["Total"].ToString() + "</Td>");
    //                                            sb.Append("<Td rowspan='" + cols + "'>" + total + "</Td></Tr>");

    //                                            cols = 0;
    //                                        }
    //                                    }
    //                                }
    //                                else
    //                                {
    //                                    //cols++;
    //                                    if (Convert.ToString(dtvalue.Rows[z]["Row"]) != Convert.ToString(dtvalue.Rows[z - 1]["Row"]))
    //                                    {
    //                                        sb.Append("<TR style='border:1px solid black;'>");
    //                                        sb.Append("<Td style='width:15px;' rowspan='" + 1 + "'>");
    //                                        sb.Append(dtvalue.Rows[z]["Batch"].ToString());
    //                                        sb.Append("</Td>");
    //                                        sb.Append("<Td style='width:15px;' rowspan='" + 1 + "'>");
    //                                        sb.Append(dtvalue.Rows[z]["Class"].ToString());
    //                                        sb.Append("</Td>");


    //                                    }
    //                                    sb.Append("<Td style='width:18%;'>" + dtvalue.Rows[z]["Division"].ToString() + "</Td>");
    //                                    sb.Append("<Td style='width:21.6%;'>" + dtvalue.Rows[z]["NoofBoys"].ToString() + "</Td>");
    //                                    sb.Append("<Td style='width:21.3%;'>" + dtvalue.Rows[z]["NoofGirls"].ToString() + "</Td>");
    //                                    sb.Append("<Td rowspan='" + cols + "'>" + total + "</Td></Tr>");

    //                                    sb.Append("<Td rowspan='" + 1 + "'>" + total + "</Td></Tr>");
    //                                    total = 0;
    //                                    cols = 0;
    //                                }
    //                            }
    //                        }
    //                    }
    //                    else
    //                    {

    //                        if (Convert.ToString(dtvalue.Rows[z]["Row"]) == Convert.ToString(dtvalue.Rows[z + 1]["Row"]))
    //                        {
    //                            sb.Append("<Tr><Td style='width:18%;'>" + dtvalue.Rows[z]["Division"].ToString() + "</Td>");
    //                            sb.Append("<Td style='width:21.6%;'>" + dtvalue.Rows[z]["NoofBoys"].ToString() + "</Td>");
    //                            sb.Append("<Td style='width:21.3%;'>" + dtvalue.Rows[z]["NoofGirls"].ToString() + "</Td>");
    //                            sb.Append("<Td style='width:11.5%;'>" + dtvalue.Rows[z]["Total"].ToString() + "</Td>");
    //                            sb.Append("<Td rowspan='" + 1 + "'>" + total + "</Td></Tr>");
    //                            total = 0;
    //                        }
    //                        else
    //                        {
    //                            if (Convert.ToString(z - 1) == "-1")
    //                            {
    //                                total += Convert.ToInt32(Convert.ToInt32(dtvalue.Rows[z]["NoofBoys"].ToString()) + Convert.ToInt32(dtvalue.Rows[z]["NoofGirls"].ToString()));
    //                                sb.Append("<TR style='border:1px solid black;'>");
    //                                sb.Append("<Td style='width:15px;' rowspan='" + 1 + "'>");
    //                                sb.Append(dtvalue.Rows[z]["Batch"].ToString());
    //                                sb.Append("</Td>");
    //                                sb.Append("<Td style='width:15px;' rowspan='" + 1 + "'>");
    //                                sb.Append(dtvalue.Rows[z]["Class"].ToString());
    //                                sb.Append("</Td>");


    //                                sb.Append("<Td style='width:18%;'>" + dtvalue.Rows[z]["Division"].ToString() + "</Td>");
    //                                sb.Append("<Td style='width:21.6%;'>" + dtvalue.Rows[z]["NoofBoys"].ToString() + "</Td>");
    //                                sb.Append("<Td style='width:21.3%;'>" + dtvalue.Rows[z]["NoofGirls"].ToString() + "</Td>");
    //                                sb.Append("<Td style='width:11.5%;'>" + dtvalue.Rows[z]["Total"].ToString() + "</Td>");

    //                                sb.Append("<Td rowspan='" + 1 + "'>" + total + "</Td></Tr>");
    //                                total = 0;
    //                            }
    //                            else
    //                            {
    //                                if (Convert.ToString(dtvalue.Rows[z]["Row"]) == Convert.ToString(dtvalue.Rows[z - 1]["Row"]))
    //                                {
    //                                    total += Convert.ToInt32(Convert.ToInt32(dtvalue.Rows[z]["NoofBoys"].ToString()) + Convert.ToInt32(dtvalue.Rows[z]["NoofGirls"].ToString()));
    //                                    sb.Append("<tr>");
    //                                    sb.Append("<td></td>");
    //                                    sb.Append("<td></td>");
    //                                    sb.Append("<Td style='width:18%;'>" + dtvalue.Rows[z]["Division"].ToString() + "</Td>");
    //                                    sb.Append("<Td style='width:21.6%;'>" + dtvalue.Rows[z]["NoofBoys"].ToString() + "</Td>");
    //                                    sb.Append("<Td style='width:21.3%;'>" + dtvalue.Rows[z]["NoofGirls"].ToString() + "</Td>");
    //                                    sb.Append("<Td style='width:11.5%;'>" + dtvalue.Rows[z]["Total"].ToString() + "</Td>");

    //                                    if (Convert.ToString(dtvalue.Rows[z]["Row"]) != Convert.ToString(dtvalue.Rows[z + 1]["Row"]))
    //                                    {
    //                                        sb.Append("<Td rowspan='" + 1 + "'>" + total + "</Td></Tr>");
    //                                        total = 0;
    //                                    }
    //                                }
    //                                else
    //                                {
    //                                    cols++;
    //                                    //sb.Append("</table></Td></Tr>");
    //                                    total += Convert.ToInt32(Convert.ToInt32(dtvalue.Rows[z]["NoofBoys"].ToString()) + Convert.ToInt32(dtvalue.Rows[z]["NoofGirls"].ToString()));
    //                                    sb.Append("<TR style='border:1px solid black;'>");
    //                                    sb.Append("<Td style='width:15px;' rowspan='" + 1 + "'>");
    //                                    sb.Append(dtvalue.Rows[z]["Batch"].ToString());
    //                                    sb.Append("</Td>");
    //                                    sb.Append("<Td style='width:15px;' rowspan='" + 1 + "'>");
    //                                    sb.Append(dtvalue.Rows[z]["Class"].ToString());
    //                                    sb.Append("</Td>");

    //                                    sb.Append("<Td style='width:18%;'>" + dtvalue.Rows[z]["Division"].ToString() + "</Td>");
    //                                    sb.Append("<Td style='width:21.6%;'>" + dtvalue.Rows[z]["NoofBoys"].ToString() + "</Td>");
    //                                    sb.Append("<Td style='width:21.3%;'>" + dtvalue.Rows[z]["NoofGirls"].ToString() + "</Td>");
    //                                    sb.Append("<Td style='width:11.5%;'>" + dtvalue.Rows[z]["Total"].ToString() + "</Td>");
    //                                    sb.Append("<Td rowspan='" + cols + "'>" + total + "</Td></Tr>");

    //                                    cols = 0;
    //                                    sb.Append("<Tr><Td style='width:18%;'>" + dtvalue.Rows[z]["Division"].ToString() + "</Td>");
    //                                    sb.Append("<Td style='width:21.6%;'>" + dtvalue.Rows[z]["NoofBoys"].ToString() + "</Td>");
    //                                    sb.Append("<Td style='width:21.3%;'>" + dtvalue.Rows[z]["NoofGirls"].ToString() + "</Td>");
    //                                    sb.Append("<Td style='width:11.5%;'>" + dtvalue.Rows[z]["Total"].ToString() + "</Td>");
    //                                    sb.Append("<Td>" + dtvalue.Rows[z]["TotalStudent"].ToString() + "</Td></Tr>");
    //                                    sb.Append("<Td rowspan='" + 1 + "'>" + total + "</Td></Tr>");
    //                                    total = 0;
    //                                    //if (Convert.ToString(dtvalue.Rows[z]["Row"]) != Convert.ToString(dtvalue.Rows[z + 1]["Row"]))
    //                                    //{
    //                                    //    sb.Append("</table></Td></Tr>");
    //                                    //}
    //                                }
    //                            }
    //                        }
    //                    }
    //                    //sb.Append("</Td></Tr>");
    //                    //sb.Append("<table><tr>");

    //                    //sb.Append("</tr></table>");
    //                    //sb.Append("<Td style='border:1px solid black;'>" + dtvalue.Rows[z][""].ToString() + "</Td>");
    //                    //if (i == 6)
    //                    //{
    //                    //    //Totalpaid += Convert.ToDecimal(row[i] == DBNull.Value ? "0" : row[i]);
    //                    //}
    //                }
    //                else
    //                {
    //                    cols++;
    //                    //sb.Append("</table></Td></Tr>");
    //                    total += Convert.ToInt32(Convert.ToInt32(dtvalue.Rows[z]["NoofBoys"].ToString()) + Convert.ToInt32(dtvalue.Rows[z]["NoofGirls"].ToString()));
    //                    if (Convert.ToString(z - 1) == "-1")
    //                    {
    //                        sb.Append("<TR style='border:1px solid black;'>");
    //                        sb.Append("<Td style='width:15px;' rowspan='" + 1 + "'>");
    //                        sb.Append(dtvalue.Rows[z]["Batch"].ToString());
    //                        sb.Append("</Td>");
    //                        sb.Append("<Td style='width:15px;' rowspan='" + 1 + "'>");
    //                        sb.Append(dtvalue.Rows[z]["Class"].ToString());
    //                        sb.Append("</Td>");


    //                        sb.Append("<Td style='width:18%;'>" + dtvalue.Rows[z]["Division"].ToString() + "</Td>");
    //                        sb.Append("<Td style='width:21.6%;'>" + dtvalue.Rows[z]["NoofBoys"].ToString() + "</Td>");
    //                        sb.Append("<Td style='width:21.3%;'>" + dtvalue.Rows[z]["NoofGirls"].ToString() + "</Td>");
    //                        sb.Append("<Td style='width:11.5%;'>" + dtvalue.Rows[z]["Total"].ToString() + "</Td>");

    //                        sb.Append("<Td rowspan='" + 1 + "'>" + total + "</Td></Tr>");
    //                        total = 0;
    //                    }
    //                    else
    //                    {
    //                        if (Convert.ToString(dtvalue.Rows[z]["Row"]) != Convert.ToString(dtvalue.Rows[z - 1]["Row"]))
    //                        {
    //                            sb.Append("<TR style='border:1px solid black;'>");
    //                            sb.Append("<Td style='width:15px;' rowspan='" + 1 + "'>");
    //                            sb.Append(dtvalue.Rows[z]["Batch"].ToString());
    //                            sb.Append("</Td>");
    //                            sb.Append("<Td style='width:15px;' rowspan='" + 1 + "'>");
    //                            sb.Append(dtvalue.Rows[z]["Class"].ToString());
    //                            sb.Append("</Td>");


    //                        }
    //                        sb.Append("</tr>");
    //                        sb.Append("<tr>");
    //                        sb.Append("<td></td>");
    //                        sb.Append("<td></td>");
    //                        sb.Append("<Td style='width:18%;'>" + dtvalue.Rows[z]["Division"].ToString() + "</Td>");
    //                        sb.Append("<Td style='width:21.6%;'>" + dtvalue.Rows[z]["NoofBoys"].ToString() + "</Td>");
    //                        sb.Append("<Td style='width:21.3%;'>" + dtvalue.Rows[z]["NoofGirls"].ToString() + "</Td>");
    //                        sb.Append("<Td style='width:11.5%;'>" + dtvalue.Rows[z]["Total"].ToString() + "</Td>");

    //                        sb.Append("<Td rowspan='" + 1 + "'>" + total + "</Td></Tr>");
    //                        total = 0;
    //                    }
    //                }
    //            }
    //            //sb.Append("</TR>");
    //        }

    //        // Total = Totalpaid;
    //        sb.Append("<TR><td colspan='3' style='border:1px solid black; text-align:center;'>");
    //        sb.Append("<font style='font-size:10.0pt; font-family:Times New Roman; text-align='center'>Total Student" + "</font> </td>");
    //        sb.Append("<td style='width:21.6%;'>" + Convert.ToInt32(b) + "</td><td style='width:21.3%;'>" + Convert.ToInt32(g) + "</td><td style='width:11.5%;'>" + Convert.ToInt32(b + g) + "</td><td>" + Convert.ToInt32(b + g) + "</td></tr>");
    //        //sb.Append("<td colspan='3'>" + Convert.ToString(dt.Rows[0]["Total1"]).ToUpper() + "</td>");

    //        sb.Append("</Table></center>");
    //        sb.Append("</font>");
    //        if (!Directory.Exists(HttpContext.Current.Server.MapPath("../reportfiles/" + HttpContext.Current.Session["UserName"] + "/")))
    //            Directory.CreateDirectory(HttpContext.Current.Server.MapPath("../reportfiles/" + HttpContext.Current.Session["UserName"] + "/"));

    //        FileInfo ff = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/" + HttpContext.Current.Session["UserName"] + "/" + FileName + ".html"));
    //        if (ff.Exists)
    //            ff.Delete();
    //        StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + FileName + ".html", false);
    //        StreamWriter sw1 = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]) + "/" + FileName + ".html", false);
    //        sw.WriteLine(sb);
    //        sw.Close();

    //        sw1.WriteLine(sb);
    //        sw1.Close();
    //        sb = null;
    //    }
    //    catch (Exception ex)
    //    {
    //        throw ex;
    //    }
    //    return FileName + ".html";

    //}

    #endregion OLD_PRINT

    [WebMethod]
    public static List<BusinessEntities> getyear()
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();
        try
        {
            DataTable dt = operation.GetTable4Command(string.Format(@"select * from tblcompanymaster"));
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    BusinessEntities buss = new BusinessEntities();
                    buss.Year = Convert.ToInt32(dr["CompanyCode"]);
                    buss.Acadmicyear = Convert.ToString(dr["acadmicyear"]);
                    ilist.Add(buss);
                }
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return ilist;
    }
}