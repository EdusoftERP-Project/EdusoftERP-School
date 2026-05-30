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

public partial class Reports_TotalStudent : System.Web.UI.Page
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


        if (Request.QueryString["Name"] == "Total Student")
            normalexcelfileSummaryReport("Total Student", "Total Student");
    
    }


    private void normalexcelfileSummaryReport(string FileName, string HearderName)
    {
        try
        {
           // DataTable dt = new System.Data.DataTable();
            // DataTable dt = (DataTable)HttpContext.Current.Session["dt"];
             DataTable dt = (DataTable)HttpContext.Current.Session["dt"];

            decimal Total = 0, Paid = 0, Discount = 0, Balance = 0, latefee = 0;
            decimal b = 0, g = 0, t = 0, ts = 0;
            if (dt.Rows.Count > 0)
            {
                HttpContext context = HttpContext.Current;
                context.Response.Clear();
                context.Response.ClearContent();
                context.Response.ClearHeaders();
                context.Response.Buffer = true;
                context.Response.ContentType = "application/vnd.ms-excel";
                context.Response.Write("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
                context.Response.AddHeader("content-disposition", "attachment;filename=GenderWiseTotalStudentReport_" + DateTime.Now + ".xls");
                context.Response.ContentEncoding = Encoding.UTF8;
                context.Response.Charset = "";
                context.Response.Write("<font style='font-size:10.0pt; font-family:Calibri;'>");
                context.Response.Write("<BR><BR><BR>");
                OperationClass operation = new OperationClass();
                string SchoolName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");
                context.Response.Write("<div align='left'  style='width:100%;font-weight:bold;  font-family:algerian;'><font size='14.0pt'>" + SchoolName.ToUpper() + "</font></div>");

                context.Response.Write("<div align='left'  style='width:100%;font-weight:bold'><font size='12.0pt'>GENDER WISE TOTAL STUDENTS REPORT -" + DateTime.Today.ToString("dd/MM/yyyy") + "</font></div>");
                context.Response.Write("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; background:white;'> <TR>");
                if (dt.Rows.Count <= 65536)
                {
                    int ColumnNo = dt.Columns.Count;                  
                    context.Response.Write("<td><b>Sr.No</b></td>");
                    context.Response.Write("<td><b>Section</b></td>");
                    context.Response.Write("<td><b>Standard</b></td>");
                    context.Response.Write("<td><b>Division</b></td>");

                    context.Response.Write("<td><b> Boys</b></td>");
                    context.Response.Write("<td><b>Girls</b></td>");                   
                    context.Response.Write("<td><b>Total Students</b></td>");
         

                    context.Response.Write("</TR>");

                    int count = 1;                 
                  
                    for (int j = 0; j < dt.Rows.Count; j++)
                    {
                        context.Response.Write("<TR>");
                        context.Response.Write("<Td> " + count + "</td>");

                        context.Response.Write("<td style='text-align:left;width:5%;' class='righttopborder'>" + dt.Rows[j]["Batch"].ToString() + "</td>");
                        context.Response.Write("<td style='text-align:center;width:10%;' class='righttopborder'>" + dt.Rows[j]["Class"].ToString() + "</td>");
                        context.Response.Write("<td style='text-align:center;width:5%;' class='righttopborder'>" + dt.Rows[j]["Division"].ToString() + "</td>");
                        context.Response.Write("<td style='text-align:left;width:20%;' class='righttopborder'>" + dt.Rows[j]["NoofBoys"].ToString() + "</td>");
                        context.Response.Write("<td style='text-align:right;width:10%;' class='righttopborder'>" + dt.Rows[j]["NoofGirls"].ToString() + "</td>");                      
                        context.Response.Write("<td style='text-align:right;width:10%;' class='righttopborder'>" + dt.Rows[j]["TotalStudent"].ToString() + "</td>");

                        b += Convert.ToDecimal(dt.Rows[j]["NoofBoys"].ToString());
                        g += Convert.ToDecimal(dt.Rows[j]["NoofGirls"].ToString());
                       // t += Convert.ToDecimal(dt.Rows[j]["Total"].ToString());
                        ts += Convert.ToDecimal(dt.Rows[j]["TotalStudent"].ToString());

                        context.Response.Write("</TR>");
                        count++;
                    }
                }

                context.Response.Write("<TR>");
                context.Response.Write("<Td align='right' colspan='4'><b>Total</b></Td>");

                context.Response.Write("<Td><b>" + b + "</b></Td>");
                context.Response.Write("<Td><b>" + g + "</b></Td>");
                //context.Response.Write("<Td><b>" + t + "</b></Td>");
                context.Response.Write("<Td><b>" + ts + "</b></Td>");

                context.Response.Write("</TR>");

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

            #region comm
            //            if ((Convert.ToString(ilist[0]) == "0" || Convert.ToString(ilist[0].Trim().ToUpper()) == "SELECT" || Convert.ToString(ilist[0].Trim().ToUpper()) == "YYY" || Convert.ToString(ilist[0].Trim().ToUpper()) == "1") && (Convert.ToString(ilist[1]) == "0" || Convert.ToString(ilist[1].Trim().ToUpper()) == "SELECT") && (Convert.ToString(ilist[2]) == "0" || Convert.ToString(ilist[2].Trim().ToUpper()) == "SELECT"))
            //            {
            //                result = operation.GetTable4Command(string.Format(@"
            //select d.batch_id,a.Batch_Code,a.Class_name,a.Division,b.Gender,Dense_Rank() over(order by a.Batch_Code,a.Class_name,a.division) as Div,Dense_Rank() over(order by a.Batch_Code,a.Class_name) as Row 
            //from tblclassmaster c left join tbladmissionfeemaster a on a.acadmic_year=c.acadmic_year and a.Batch_Code=c.BatchCode 
            //and a.Class_Name=c.Class_name and a.Division=c.Division left join tblstudentmaster b 
            //on a.Applicant_type=convert(varchar,b.Student_Code) left join tblbatchmaster d
            //on c.Acadmic_year=d.Acadmic_Year and c.Class_Name=d.Batch_for
            //where a.Acadmic_year={0} order by d.batch_id,c.Batchcode,Roman_Keyword,a.Class_name,a.Division", year));
            //            }
            //            else if ((Convert.ToString(ilist[0]) != "0" || Convert.ToString(ilist[0].Trim().ToUpper()) != "SELECT") && (Convert.ToString(ilist[1]) == "0" || Convert.ToString(ilist[1].Trim().ToUpper()) == "SELECT") && (Convert.ToString(ilist[2]) == "0" || Convert.ToString(ilist[2].Trim().ToUpper()) == "SELECT"))
            //            {
            //                result = operation.GetTable4Command(string.Format(@"
            //select d.batch_id,a.Batch_Code,a.Class_name,a.Division,b.Gender,Dense_Rank() over(order by a.Batch_Code,a.Class_name,a.division) as Div,Dense_Rank() over(order by a.Batch_Code,a.Class_name) as Row 
            //from tblclassmaster c left join tbladmissionfeemaster a on a.acadmic_year=c.acadmic_year and a.Batch_Code=c.BatchCode 
            //and a.Class_Name=c.Class_name and a.Division=c.Division left join tblstudentmaster b 
            //on a.Applicant_type=convert(varchar,b.Student_Code) left join tblbatchmaster d
            //on c.Acadmic_year=d.Acadmic_Year and c.Class_Name=d.Batch_for  
            //where a.Acadmic_year={0} and a.Batch_Code='{1}' order by d.batch_id,c.Batchcode,Roman_Keyword,a.Class_name,a.Division", year, Convert.ToString(ilist[0].Trim())));
            //            }
            //            else if ((Convert.ToString(ilist[0]) != "0" || Convert.ToString(ilist[0].Trim().ToUpper()) != "SELECT") && (Convert.ToString(ilist[1]) != "0" || Convert.ToString(ilist[1].Trim().ToUpper()) != "SELECT") && (Convert.ToString(ilist[2]) == "0" || Convert.ToString(ilist[2].Trim().ToUpper()) == "SELECT"))
            //            {
            //                result = operation.GetTable4Command(string.Format(@"
            //select d.batch_id,a.Batch_Code,a.Class_name,a.Division,b.Gender,Dense_Rank() over(order by a.Batch_Code,a.Class_name,a.division) as Div,Dense_Rank() over(order by a.Batch_Code,a.Class_name) as Row 
            //from tblclassmaster c left join tbladmissionfeemaster a on a.acadmic_year=c.acadmic_year and a.Batch_Code=c.BatchCode 
            //and a.Class_Name=c.Class_name and a.Division=c.Division left join tblstudentmaster b 
            //on a.Applicant_type=convert(varchar,b.Student_Code) left join tblbatchmaster d
            //on c.Acadmic_year=d.Acadmic_Year and c.Class_Name=d.Batch_for  
            //where a.Acadmic_year={0} and a.Batch_Code='{1}' and a.Class_name='{2}' order by d.batch_id,c.Batchcode,Roman_Keyword,a.Class_name,a.Division", year, Convert.ToString(ilist[0].Trim()), Convert.ToString(ilist[1].Trim())));
            //            }
            //            else if ((Convert.ToString(ilist[0]) != "0" || Convert.ToString(ilist[0].Trim().ToUpper()) != "SELECT") && (Convert.ToString(ilist[1]) != "0" || Convert.ToString(ilist[1].Trim().ToUpper()) != "SELECT") && (Convert.ToString(ilist[2]) != "0" || Convert.ToString(ilist[2].Trim().ToUpper()) != "SELECT"))
            //            {
            //                result = operation.GetTable4Command(string.Format(@"
            //select d.batch_id,a.Batch_Code,a.Class_name,a.Division,b.Gender,Dense_Rank() over(order by a.Batch_Code,a.Class_name,a.division) as Div,Dense_Rank() over(order by a.Batch_Code,a.Class_name) as Row 
            //from tblclassmaster c left join tbladmissionfeemaster a on a.acadmic_year=c.acadmic_year and a.Batch_Code=c.BatchCode 
            //and a.Class_Name=c.Class_name and a.Division=c.Division left join tblstudentmaster b 
            //on a.Applicant_type=convert(varchar,b.Student_Code) left join tblbatchmaster d
            //on c.Acadmic_year=d.Acadmic_Year and c.Class_Name=d.Batch_for  
            //where a.Acadmic_year={0} and a.Batch_Code='{1}' and a.Class_name='{2}' and a.Division='{3}' order by d.batch_id,c.Batchcode,Roman_Keyword,a.Class_name,a.Division", year, Convert.ToString(ilist[0].Trim()), Convert.ToString(ilist[1].Trim()), Convert.ToString(ilist[2].Trim())));
            //            }

            #endregion comm



            List<BusinessEntities> sectionBatchList = OperationClass.CheckSectionBatchmaster(Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(HttpContext.Current.Session["UserID"]));
            List<string> batchCodes = sectionBatchList.Select(x => x.BatchCode).Where(code1 => !string.IsNullOrWhiteSpace(code1)).ToList();
            string BatchCodeList = "'" + string.Join("','", batchCodes) + "'";

            if ((Convert.ToString(ilist[0]) == "0" || Convert.ToString(ilist[0].Trim().ToUpper()) == "SELECT" || Convert.ToString(ilist[0].Trim().ToUpper()) == "YYY" || Convert.ToString(ilist[0].Trim().ToUpper()) == "1" || Convert.ToString(ilist[0].Trim().ToUpper()) == "-1") && (Convert.ToString(ilist[1]) == "0" || Convert.ToString(ilist[1].Trim().ToUpper()) == "SELECT" ) && (Convert.ToString(ilist[2]) == "0" || Convert.ToString(ilist[2].Trim().ToUpper()) == "SELECT"))
            {
                result = operation.GetTable4Command(string.Format(@"
select d.batch_id,a.Batch_Code,a.Class_name,a.Division,b.Gender,Dense_Rank() over(order by a.Batch_Code,a.Class_name,a.division) as Div,Dense_Rank() over(order by a.Batch_Code,a.Class_name) as Row 
from tblclassmaster c left join tbladmissionfeemaster a on a.acadmic_year=c.acadmic_year and a.Batch_Code=c.BatchCode 
and a.Class_Name=c.Class_name and a.Division=c.Division left join tblstudentmaster b 
on a.Applicant_type=convert(varchar,b.Student_Code) left join tblbatchmaster d
on c.Acadmic_year=d.Acadmic_Year and c.Class_Name=d.Batch_for
where a.Acadmic_year={0} and a.Applicant_type!='NEW' and isnull(a.IsCancelled,0) !=1
and a.Batch_Code in ({1})
order by case when  c.Batchcode='PRE-PRIMARY' then '1'
when  c.Batchcode='PRIMARY' then '2'
when  c.Batchcode='SECONDARY' then '3'
when  c.Batchcode='JR.COLLEGE' then '4' end asc,seqence_no", year, BatchCodeList));
            }
            else if ((Convert.ToString(ilist[0]) != "0" || Convert.ToString(ilist[0].Trim().ToUpper()) != "SELECT" || Convert.ToString(ilist[0].Trim().ToUpper()) != "-1") && (Convert.ToString(ilist[1]) == "0" || Convert.ToString(ilist[1].Trim().ToUpper()) == "SELECT") && (Convert.ToString(ilist[2]) == "0" || Convert.ToString(ilist[2].Trim().ToUpper()) == "SELECT"))
            {
                result = operation.GetTable4Command(string.Format(@"
select d.batch_id,a.Batch_Code,a.Class_name,a.Division,b.Gender,Dense_Rank() over(order by a.Batch_Code,a.Class_name,a.division) as Div,Dense_Rank() over(order by a.Batch_Code,a.Class_name) as Row 
from tblclassmaster c left join tbladmissionfeemaster a on a.acadmic_year=c.acadmic_year and a.Batch_Code=c.BatchCode 
and a.Class_Name=c.Class_name and a.Division=c.Division left join tblstudentmaster b 
on a.Applicant_type=convert(varchar,b.Student_Code) left join tblbatchmaster d
on c.Acadmic_year=d.Acadmic_Year and c.Class_Name=d.Batch_for  
where a.Acadmic_year={0} and a.Applicant_type!='NEW' and isnull(a.IsCancelled,0) !=1 --and a.Batch_Code='{1}' 
and a.Batch_Code in ({2})
order by case when  c.Batchcode='PRE-PRIMARY' then '1'
when  c.Batchcode='PRIMARY' then '2'
when  c.Batchcode='SECONDARY' then '3'
when  c.Batchcode='JR.COLLEGE' then '4' end asc,seqence_no", year, Convert.ToString(ilist[0].Trim()), BatchCodeList));
            }
            else if ((Convert.ToString(ilist[0]) != "0" || Convert.ToString(ilist[0].Trim().ToUpper()) != "SELECT" || Convert.ToString(ilist[0]) != "-1") && (Convert.ToString(ilist[1]) != "0" || Convert.ToString(ilist[1].Trim().ToUpper()) != "SELECT") && (Convert.ToString(ilist[2]) == "0" || Convert.ToString(ilist[2].Trim().ToUpper()) == "SELECT"))
            {
                result = operation.GetTable4Command(string.Format(@"
select d.batch_id,a.Batch_Code,a.Class_name,a.Division,b.Gender,Dense_Rank() over(order by a.Batch_Code,a.Class_name,a.division) as Div,Dense_Rank() over(order by a.Batch_Code,a.Class_name) as Row 
from tblclassmaster c left join tbladmissionfeemaster a on a.acadmic_year=c.acadmic_year and a.Batch_Code=c.BatchCode 
and a.Class_Name=c.Class_name and a.Division=c.Division left join tblstudentmaster b 
on a.Applicant_type=convert(varchar,b.Student_Code) left join tblbatchmaster d
on c.Acadmic_year=d.Acadmic_Year and c.Class_Name=d.Batch_for  
where a.Acadmic_year={0} and a.Applicant_type!='NEW' and isnull(a.IsCancelled,0) !=1 --and a.Batch_Code='{1}'
and a.Batch_Code in ({3}) and a.Class_name='{2}' order by case when  c.Batchcode='PRE-PRIMARY' then '1'
when  c.Batchcode='PRIMARY' then '2'
when  c.Batchcode='SECONDARY' then '3'
when  c.Batchcode='JR.COLLEGE' then '4' end asc,seqence_no", year,
Convert.ToString(ilist[0].Trim()), Convert.ToString(ilist[1].Trim()), BatchCodeList));
            }
            else if ((Convert.ToString(ilist[0]) != "0" || Convert.ToString(ilist[0].Trim().ToUpper()) != "SELECT" || Convert.ToString(ilist[0]) != "-1") && (Convert.ToString(ilist[1]) != "0" || Convert.ToString(ilist[1].Trim().ToUpper()) != "SELECT") && (Convert.ToString(ilist[2]) != "0" || Convert.ToString(ilist[2].Trim().ToUpper()) != "SELECT"))
            {
                result = operation.GetTable4Command(string.Format(@"
select d.batch_id,a.Batch_Code,a.Class_name,a.Division,b.Gender,Dense_Rank() over(order by a.Batch_Code,a.Class_name,a.division) as Div,Dense_Rank() over(order by a.Batch_Code,a.Class_name) as Row 
from tblclassmaster c left join tbladmissionfeemaster a on a.acadmic_year=c.acadmic_year and a.Batch_Code=c.BatchCode 
and a.Class_Name=c.Class_name and a.Division=c.Division left join tblstudentmaster b 
on a.Applicant_type=convert(varchar,b.Student_Code) left join tblbatchmaster d
on c.Acadmic_year=d.Acadmic_Year and c.Class_Name=d.Batch_for  
where a.Acadmic_year={0} and a.Applicant_type!='NEW' and isnull(a.IsCancelled,0) !=1--and a.Batch_Code='{1}'
and a.Batch_Code in ({4}) and a.Class_name='{2}' and a.Division='{3}' order by case when  c.Batchcode='PRE-PRIMARY' then '1'
when  c.Batchcode='PRIMARY' then '2'
when  c.Batchcode='SECONDARY' then '3'
when  c.Batchcode='JR.COLLEGE' then '4' end asc,seqence_no", year,
Convert.ToString(ilist[0].Trim()), Convert.ToString(ilist[1].Trim()), Convert.ToString(ilist[2].Trim()), BatchCodeList));
            }


            if (result.Rows.Count > 0)
            {
                dtmain.Columns.AddRange(new DataColumn[] { 
                new DataColumn ("Batch"),new DataColumn("Class"),new DataColumn("Division"),new DataColumn("NoofBoys"),//3
                new DataColumn("NoofGirls"),new DataColumn("Total"),new DataColumn("TotalStudent"),new DataColumn("Row"),new DataColumn("Div")//6
                });
                //DataRow row = dtmain.NewRow();
                int i = result.Rows.Count;
                int M = 0, F = 0, z = 0;
                int y = 0;
                for (z = 0; z < result.Rows.Count; z++)
                {
                    DataRow row = dtmain.NewRow();
                    row[3] = 0; row[4] = 0; row[5] = 0; row[6] = 0; row[7] = 0; row[8] = 0;
                    if (i != z + 1)
                    {
                        if (Convert.ToInt32(result.Rows[z]["Div"]) == Convert.ToInt32(result.Rows[z + 1]["Div"]))
                        {
                            if (Convert.ToString(result.Rows[z]["Gender"]).ToUpper() == "MALE")
                            {
                                M += 1;
                            }
                            else
                            {
                                F += 1;
                            }
                        }
                        else
                        {
                            if (Convert.ToString(result.Rows[z]["Gender"]).ToUpper() == "MALE")
                            {
                                M += 1;
                            }
                            else
                            {
                                F += 1;
                            }

                            row[0] = Convert.ToString(result.Rows[z]["Batch_Code"]);
                            row[1] = Convert.ToString(result.Rows[z]["Class_name"]);
                            row[2] = Convert.ToString(result.Rows[z]["Division"]);
                            row[3] = Convert.ToInt32(M);
                            row[4] = Convert.ToInt32(F);
                            row[5] = Convert.ToInt32(M + F);
                            row[6] = Convert.ToInt32(M + F);
                            row[7] = Convert.ToInt32(result.Rows[z]["Row"]);
                            row[8] = Convert.ToInt32(result.Rows[z]["Div"]);
                            dtmain.Rows.Add(row);
                            if (Convert.ToInt32(result.Rows[z]["Div"]) != Convert.ToInt32(result.Rows[z + 1]["Div"]))
                            {
                                M = 0;
                                F = 0;
                            }
                        }

                    }
                    else
                    {
                        if (Convert.ToString(result.Rows[z]["Gender"]).ToUpper() == "MALE")
                        {
                            M += 1;
                        }
                        else
                        {
                            F += 1;
                        }
                        row[0] = Convert.ToString(result.Rows[z]["Batch_Code"]);
                        row[1] = Convert.ToString(result.Rows[z]["Class_name"]);
                        row[2] = Convert.ToString(result.Rows[z]["Division"]);
                        row[3] = Convert.ToInt32(M);
                        row[4] = Convert.ToInt32(F);
                        row[5] = Convert.ToInt32(M + F);
                        row[6] = Convert.ToInt32(M + F);
                        row[7] = Convert.ToInt32(result.Rows[z]["Row"]);
                        row[8] = Convert.ToInt32(result.Rows[z]["Div"]);
                        dtmain.Rows.Add(row);
                    }
                }
                HttpContext.Current.Session["Batch"] = Convert.ToString(ilist[0].Trim().ToUpper());



                DataView dvV = new DataView(dtmain);
                DataTable dtfiler = dvV.ToTable(true, "Batch", "Class", "Division", "NoofBoys", "NoofGirls", "TotalStudent");

                HttpContext.Current.Session["dt"] = dtfiler;

                HttpContext.Current.Session["acad"] = Convert.ToString(ilist[3].Trim());
            }
            
            foreach (DataRow ds in dtmain.Rows)
            {
                BusinessEntities buss = new BusinessEntities();
                buss.BatchCode = Convert.ToString(ds["Batch"]);
                buss.Classname = Convert.ToString(ds["Class"]);
                buss.Division = Convert.ToString(ds["Division"]);
                buss.ChildCount = Convert.ToInt32(ds["NoofBoys"]);
                buss.UserCount = Convert.ToInt32(ds["NoofGirls"]);
                buss.Total1 = Convert.ToInt32(ds["Total"]);
                buss.Total2 = Convert.ToInt32(ds["TotalStudent"]);
                buss.RollNumber = Convert.ToInt32(ds["Row"]);
                ilist1.Add(buss);
            }
        }
        catch (Exception ex)
        {

        }
        return ilist1;
    }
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

    //            sb.Append("<div align='center' style='colour:#ffffff; border:1px solid black;'><font size='5px'><b>" + dtCollege.Rows[0]["CompanyName"] + "</b></font></div>");

    //            sb.Append("<div align='center' style='width:100%; color:black; border:1px solid black;'><font size='2px'>" + dtCollege.Rows[0]["Address"] + "</font></div>");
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
    //                                                                           sb.Append("<Td rowspan='" + cols + "'>" + total + "</Td></Tr>");
                                                                              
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
    //                                                                  sb.Append("<Td rowspan='" + cols + "'>" + total + "</Td></Tr>");
                                                                            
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
    //                                                                        sb.Append("<Td rowspan='" + cols + "'>" + total + "</Td></Tr>");
                                                                            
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
    //                                                                  sb.Append("<Td rowspan='" + cols + "'>" + total + "</Td></Tr>");
                                                                             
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
    //                                                                   // total += Convert.ToInt32(Convert.ToInt32(dtvalue.Rows[intvalue4]["NoofBoys"].ToString()) + Convert.ToInt32(dtvalue.Rows[intvalue4]["NoofGirls"].ToString()));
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
    //                                                                      // sb.Append("<Td rowspan='" + cols + "'>" + total + "</Td></Tr>");
                                                                            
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
    //                                                          sb.Append("<Td></Td></Tr>");
                                                  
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
    //                                                               sb.Append("<Td></Td></Tr>");
                                                     
    //                                                                cols = 0;
    //                                                            }
    //                                                        }
    //                                                    }
    //                                                    else
    //                                                    {
    //                                                        //cols++;
    //                                                    //    total += Convert.ToInt32(Convert.ToInt32(dtvalue.Rows[intvalue3]["NoofBoys"].ToString()) + Convert.ToInt32(dtvalue.Rows[intvalue3]["NoofGirls"].ToString()));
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
    //                                                           sb.Append("<Td></Td></Tr>");
                                                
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
    //                                       sb.Append("<Td rowspan='" + cols + "'>" + total + "</Td></Tr>");
                                             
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
    //                                  sb.Append("<Td rowspan='" + cols + "'>" + total + "</Td></Tr>");
                                       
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


    [WebMethod]
    public static string viewstudentdetails()
    {
        DataTable dt1 = (DataTable)HttpContext.Current.Session["dt"];
        string FileName = "TotalStudent"; string HeaderName = "GENDER WISE TOTAL STUDENTS REPORT";
        int a = 0, b = 0, c = 0, d = 0;
        try
        {
           
            StringBuilder sb = new StringBuilder();
            // string date1 = (string)HttpContext.Current.Session["date"];
            sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            sb.Append("<font style='font-size:11.0pt; font-family:Calibri;'>");
            sb.Append("<BR><BR><BR>");
            Int32 columncount = dt1.Columns.Count ;
            sb.Append("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:11.0pt; font-family:Calibri; background:white;'> <TR>");
            if (dt1.Rows.Count <= 65536)
            {
                sb.Append("<TD colspan='7'>");
                OperationClass operation = new OperationClass();
                string SchoolName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");
                sb.Append("<div align='center' style='width:1200px;'><font size='4px'><b>" + SchoolName + "</b></font></div>");
                sb.Append("<div align='center' style='width:1200px;'><font size='3px'><b>" + HeaderName + "</b></font></div>");

                sb.Append("</td></TR><TR>");
                sb.Append("<td style=' width:3%' class='rightborder' align='center'><b>Sr. No</b></td>");
                sb.Append("<td style=' width:9%' class='rightborder' align='center'><b>Section</b></td>");
                sb.Append("<td style=' width:9%' class='rightborder' align='center'><b>Standard</b></td>");
                sb.Append("<td style=' width:5%' class='rightborder'  align='center'><b>Division</b></td>");
                sb.Append("<td style=' width:5%' class='rightborder' align='center'><b>Boys</b></td>");
                sb.Append("<td style=' width:5%'  class='rightborder' align='center'><b>Girls</b></td>");              
                sb.Append("<td style=' width:7%' class='rightborder'  align='center'><b>Total Students</b></td>");

                //for (Int32 z = 0; z < columncount; z++)
                //{
                //    sb.Append("<Td align='center'>");
                //    sb.Append("<B>");
                //    sb.Append(dt1.Columns[z].ColumnName);
                //    sb.Append("</B>");
                //    sb.Append("</Td>");
                //}
                sb.Append("</TR>");
                // Get DataTable Column's Row 
                int count = 1;
                foreach (DataRow row in dt1.Rows)
                {
                    //Write in new row 
                    sb.Append("<TR style='border:1px solid black;'>");
                    sb.Append("<Td align='center' style='border:1px solid black;' >" + count + "</Td>");
                    for (int i = 0; i <= columncount - 1; i++)
                    {                       
                        sb.Append("<Td align='center' style='border:1px solid black;'>");                        
                        sb.Append(row[i].ToString());
                        sb.Append("</Td>");

                        if (i == 3)
                        {
                            a += Convert.ToInt32(row[i]);
                        }
                        else if (i == 4)
                        {
                            b += Convert.ToInt32(row[i]);
                        }
                        else if (i == 5)
                        {
                            c += Convert.ToInt32(row[i]);
                        }
                        //else if (i == 6)
                        //{ 
                        //    d += Convert.ToInt32(row[i]);
                        //}

                    }
                    sb.Append("</TR>");
                    count++;
                }
            }
            sb.Append("<tr><td colspan='4' align='right'><b>Total</b></td><td align='center'><b>" + a + "</b></td>  <td align='center'><b>" + b + "</b></td> <td align='center'><b>" + c + "</b></td> </TR>");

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