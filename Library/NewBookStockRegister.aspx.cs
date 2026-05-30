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
using System.IO;
using System.Text;


public partial class Library_BookStatus : System.Web.UI.Page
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
    public static List<string> TitleAutoComple(string BookTitle)
    {
        List<string> ilist = new List<string>();
        OperationClass operation = new OperationClass();
        string sql = string.Format(@"Select distinct BookTitle from  tblbookmaster where BookTitle like '%{0}%' ", BookTitle);
        DataTable dt = operation.GetTable4Command(sql);

        foreach (DataRow row in dt.Rows)
        {
            ilist.Add(row["BookTitle"].ToString());
        }

        return ilist;
    }


    [WebMethod]
    public static List<BusinessEntities> GetAuthorDetails(string BookTitle)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            string selectstatment = string.Format(@"select distinct Author from tblbookmaster where BookTitle='{0}' ",BookTitle);

            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();
                    bussiness.Category = Convert.ToString(rows["Author"]);
                    //bussiness.ID = Convert.ToInt32(rows["BookTitle"]);
                    ilist.Add(bussiness);
                }
            }
        }
        catch (Exception ex)
        {
        }
        return ilist;
    }

    //Commented NK
    #region OLD Code

    //[WebMethod]
    //public static List<BusinessEntities> OnInsetMethod(string BookTitle, string AuthorName)
    //{
    //    string selectStatement = "";
    //    List<BusinessEntities> ilist = new List<BusinessEntities>();
    //    OperationClass operation = new OperationClass();

    //    string condition = "";
    //    if (BookTitle.ToUpper() != "YYY")
    //    {
    //        condition += " where BookTitle='" + BookTitle + "'";
    //    }
       
       
    //    if (AuthorName.ToUpper() != "YYY")
    //    {

    //        if (condition == "")
    //        {
    //            condition += "where Author='" + AuthorName + "'";
    //        }
    //        else
    //        {
    //            condition += "and Author='" + AuthorName + "'";
    //        }
    //    }

    //    selectStatement = string.Format(@"Select BookTitle,Author,count(Quanity)as 'quantity' from  tblbookmaster {0}  group by  Author ,BookTitle ", condition);

    //    DataTable dt = operation.GetTable4Command(selectStatement);

    //    if (dt.Rows.Count > 0)
    //    {
    //        foreach (DataRow row in dt.Rows)
    //        {
    //            BusinessEntities bussiness = new BusinessEntities();

             
    //            bussiness.BookName = Convert.ToString(row["BookTitle"]).ToUpper();
    //            bussiness.Title = Convert.ToString(row["Author"]);
    //            bussiness.Status = Convert.ToString(row["quantity"]);
               
    //            ilist.Add(bussiness);
    //        }
    //    }
    //    createhtml(dt, "BookStock", " Book Stock ", 0);
    //   return ilist;
    //}

#endregion OLD Code



    //Code NK
    #region New Code
    [WebMethod]
    public static List<BusinessEntities> OnInsetMethod(string BookTitle, string AuthorName)
    {
        string selectStatement = "";
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();

        string condition = "";
        
        if (BookTitle.ToUpper() != "YYY")
        {
            condition += " where BookTitle='" + BookTitle + "'";
        }


        if (AuthorName.ToUpper() != "YYY")
        {

            if (condition == "")
            {
                condition += "where Author='" + AuthorName + "'";
            }
            else
            {
                condition += "and Author='" + AuthorName + "'";
            }
        }
       
        

        selectStatement = string.Format(@"Select BookTitle,Author,count(Quanity)as 'quantity',RackNumber from  tblbookmaster {0}  group by  Author ,BookTitle,RackNumber ", condition);

        DataTable dt = operation.GetTable4Command(selectStatement);

        DataTable dtmain = new DataTable();
        dtmain.Columns.AddRange(new DataColumn[] { new DataColumn("BOOK TITLE"), new DataColumn("AUTHOR"), new DataColumn("QUANTITY"),
                                                   new DataColumn("AVAILABEL"),new DataColumn("RackNumber"),new DataColumn("BORROWED"),new DataColumn("GOOD"),
                                                   new DataColumn("DAMAGED"),new DataColumn("LOST")});

        if (dt.Rows.Count > 0)
        {
            foreach (DataRow row in dt.Rows)
            {
                DataRow mainrr = dtmain.NewRow();
                mainrr[0] = row["BookTitle"];
                mainrr[1] = row["Author"];
                mainrr[2] = row["quantity"];

                string issued = operation.ExecuteScalar4Command(string.Format(@"Select count(*) from tbl_Libraryentry where active=1 and AccessionNO in 
(Select Distinct BookCode from tblBookMaster where BookTitle='{0}' and Author='{1}')", row["BookTitle"], row["Author"]));

                string goodbooks = operation.ExecuteScalar4Command(string.Format(@"Select count(Quanity)as 'Good' from  tblbookmaster where
BookTitle='{0}' and Author='{1}' and Status='GOOD' ", row["BookTitle"], row["Author"]));

                string damagedbooks = operation.ExecuteScalar4Command(string.Format(@"Select count(Quanity)as 'Good' from  tblbookmaster where
BookTitle='{0}' and Author='{1}' and Status='DAMAGED' ", row["BookTitle"], row["Author"]));


                string lostbooks = operation.ExecuteScalar4Command(string.Format(@"Select count(Quanity)as 'Good' from  tblbookmaster where
BookTitle='{0}' and Author='{1}' and Status='LOST' ", row["BookTitle"], row["Author"]));



                int available = Convert.ToInt32(row["quantity"]) - Convert.ToInt32(issued) - Convert.ToInt32(damagedbooks) - Convert.ToInt32(lostbooks);

                mainrr[3] = available;
                mainrr[4] = row["RackNumber"];
                mainrr[5] = issued;

                mainrr[6] = goodbooks;
                mainrr[7] = damagedbooks;
                mainrr[8] = lostbooks;

                dtmain.Rows.Add(mainrr);
            }
        }


        if (dtmain.Rows.Count > 0)
        {
            foreach (DataRow row in dtmain.Rows)
            {
                BusinessEntities bussiness = new BusinessEntities();
                bussiness.BookName = Convert.ToString(row["BOOK TITLE"]).ToUpper();
                bussiness.Title = Convert.ToString(row["AUTHOR"]);
                bussiness.Status = Convert.ToString(row["QUANTITY"]);
                bussiness.subject1 = Convert.ToString(row["AVAILABEL"]);
                bussiness.SS = Convert.ToString(row["RackNumber"]);
                bussiness.subject2 = Convert.ToString(row["BORROWED"]);
                bussiness.subject3 = Convert.ToString(row["GOOD"]);
                bussiness.subject4 = Convert.ToString(row["DAMAGED"]);
                bussiness.subject5 = Convert.ToString(row["LOST"]);
                ilist.Add(bussiness);
            }
        }

        createhtml(dtmain, "BookStock", " Book Stock ", 0);
        return ilist;
    }
    #endregion New Code


    public static string MakeImageSrcData(string filename)
    {
        FileStream fs = new FileStream(filename, FileMode.Open, FileAccess.Read);
        byte[] filebytes = new byte[fs.Length];
        fs.Read(filebytes, 0, Convert.ToInt32(fs.Length));
        return "data:image/png;base64," +
          Convert.ToBase64String(filebytes, Base64FormattingOptions.None);
    }

    public static void createhtml(System.Data.DataTable dt, string FileName, string HearderName, Int32 MinusColumn)
    {
        try
        {
            string date = (string)HttpContext.Current.Session["date"];
            StringBuilder sb = new StringBuilder();


            sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            sb.Append("<font style='font-size:10.0pt; font-family:Calibri;'>");
            sb.Append("<BR><BR><BR>");

            sb.Append("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; background:white;'> <TR style='border:1px solid black;'>");

            Int32 columncount = dt.Columns.Count - MinusColumn;
            if (dt.Rows.Count <= 65536)
            {
                sb.Append("<TD style='border:1px solid black;' colspan='" + (columncount+1) + "'>");
                sb.Append("<header valign='top'>");
                sb.Append("<Table border='0' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; width:100%; background:white;'>");
                sb.Append("<Tr><Td align='right' style='margin-top:0px; width:200px;' rowspan='3' colspan='3'>");
                sb.Append("<img style='width:95px;margin-top:0px;height:90px; padding-right: 70px;' src=\"" + MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/Picture3.png")) + "\"/></td>");
                OperationClass operation = new OperationClass();

                DataTable qry = operation.GetTable4Command(string.Format(@"SELECT CompanyName,Address,phonenumber FROM tblcompanymaster WHERE CompanyCode = {0};", Convert.ToString(HttpContext.Current.Session["Year"].ToString())));

                sb.Append("<Td align='left'>");
                sb.Append("<div style='text-align: center; font-family:Times New Roman;font-weight:bold; color:blue; font-size: 15px;'><h3>" + qry.Rows[0]["CompanyName"] + "</h3></div>");
                sb.Append("<div style='text-align: center; font-family:Times New Roman;font-weight:bold; line-height: 0.0; padding-right: 60px;'><h3>" + qry.Rows[0]["Address"] + "</h3></div>");
                sb.Append("<div style='text-align: center; font-family:Times New Roman;font-weight:bold;'><h3>TEL NO.:" + qry.Rows[0]["phonenumber"] + "</h3></div>");
                
                sb.Append("</table>");
                sb.Append("</header>");

                Hashtable htEmpInformaiton = (Hashtable)HttpContext.Current.Session["BatchFor"];
                if (HttpContext.Current.Session["BatchFor"] != null)
                {

                    sb.Append("<tr style='border:1px solid black'><td colspan='26'style='border-right:0px;'>"); sb.Append("<div align='left' style='width:4  0%;'><font size='3px'><b>" + htEmpInformaiton["BatchFor"].ToString() + "</b><b> Div:" + htEmpInformaiton["div"].ToString() + "</b> &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<b>" + htEmpInformaiton["MONTH"].ToString() + "</b></font></div>");

                }
                sb.Append("<tr><td style='text-align:center; font-size:11.5pt; font-family:Book Antiqua;font-weight:Bold;' colspan=" + (columncount + 1) + ">" + HearderName + "</td></tr>");
                sb.Append("<tr style='border:1px solid black;'>");
                sb.Append("<td style='border:1px solid black;text-align:center;font-weight:bold;'>Sr No</td>");
                for (Int32 z = 0; z < columncount; z++)
                {

                    sb.Append("<Td style='border:1px solid black;text-align:center;'>");

                    sb.Append("<B>");
                    sb.Append(dt.Columns[z].ColumnName);
                    sb.Append("</B>");
                    sb.Append("</Td>");
                }
                sb.Append("</TR>");
                int sr = 1;
                foreach (DataRow row in dt.Rows)
                {

                    sb.Append("<TR style='border:1px solid black;'>");
                    sb.Append("<Td style='border:1px solid black;'>"+sr+"</td>");
                    sr++;
                    for (int i = 0; i <= columncount - 1; i++)
                    {
                        sb.Append("<Td style='border:1px solid black;'>");
                        sb.Append(row[i].ToString());
                        sb.Append("</Td>");
                    }
                    sb.Append("</TR>");
                }
            }
            sb.Append("</Table>");
            sb.Append("</font>");


            if (!Directory.Exists(HttpContext.Current.Server.MapPath("../reportfiles//")))
                Directory.CreateDirectory(HttpContext.Current.Server.MapPath("../reportfiles//"));

            FileInfo ff1 = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles//") + "/" + FileName + ".html");
            if (ff1.Exists)
                ff1.Delete();
            StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles//") + FileName + ".html", false);
            sw.WriteLine(sb);
            sw.Close();
            sb = null;


        }
        catch (Exception ex)
        {
            throw ex;
        }
    }


}
