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
using System.IO;
using System.Text;

public partial class Master_HouseMaster : System.Web.UI.Page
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
    public static string InsertUpdate(List<string> ilist)
    {
        string strResult = "";
        OperationClass operationclass = new OperationClass();

        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            operationclass.AcadmicYear();
        try
        {
            string insertstatement = "";
            if (ilist[1] == "1")
            {
                //string houseid = operationclass.ExecuteScalar4Command(string.Format(@"select Isnull(Max(House_Id),0)+1 House_Id from tblHouseMaster where Academic_Year={0}",HttpContext.Current.Session["Year"]));
                insertstatement = string.Format(@"if not exists(select * from tblHouseMaster where lower(rtrim(ltrim(HouseName)))=lower(rtrim(ltrim('{1}'))) and Academic_Year={1}) begin insert into tblHouseMaster
                (HouseName,
                Created_On,Created_By,Academic_Year)
                values(
                '{0}',GETDATE(),upper('{2}'),{1}
                ) select 10 end else begin select 33 end ",
                  ilist[0],
                  Convert.ToInt32(HttpContext.Current.Session["Year"]),
                  HttpContext.Current.Session["UserID"]);
            }
            else
            {
                insertstatement = string.Format(@"if exists(select * from tblHouseMaster  
                      where House_Id={2} and Academic_Year={1}) begin update tblHouseMaster set
                HouseName=upper('{0}'),
                Modified_By= '{2}',Modified_on= GETDATE()
                where House_Id={2} --and Academic_Year={1} 
select 5 end else begin select 15 end
                ",
                  ilist[0],
                  Convert.ToInt32(HttpContext.Current.Session["Year"]), ilist[2]);
            }
            strResult = operationclass.ExecuteScalar4Command(insertstatement);

        }
        catch (Exception)
        {
            return null;
        }
        return strResult;
    }

    [WebMethod]
    public static List<BusinessEntities> Gethousedetails()
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            string sql = string.Format("select distinct House_Id as'ID' ,upper(HouseName)HouseName from tblHouseMaster --where Academic_Year={0} " +
                "order by id", Convert.ToInt32(HttpContext.Current.Session["Year"]));

            DataTable dt = opration.GetTable4Command(sql);
            HttpContext.Current.Session["dt1"] = dt;
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();

                    bussiness.ID = Convert.ToInt32(row["ID"]);

                    bussiness.Remarks = Convert.ToString(row["HouseName"]);
                    ilist.Add(bussiness);

                }
            }
        }
        catch (Exception)
        {
        }
        return ilist;
    }

    [WebMethod]

    public static void ViewFile()
    {
        if (HttpContext.Current.Session["UserName"] == null)
        {

            HttpContext.Current.Response.Redirect("~/frmlogin.aspx", false);

            return;
        }
        else
        {
            try
            {
                OperationClass operation = new OperationClass();
                Master_HouseMaster rp = new Master_HouseMaster();



                DataTable dt = (DataTable)HttpContext.Current.Session["dt1"];

                rp.createdisplay(dt, "OtherPendingfeeRegister", "Other Fee Pending Register", 0);



            }
            catch (Exception es)
            {

            }
        }
    }


    public void createdisplay(DataTable dt, string FileName, string HearderName, Int32 MinusColumn)
    {
        try
        {
            OperationClass operation = new OperationClass();
            string SchoolName = "";
            string address = "";
            int count = 1;
            StringBuilder sb = new StringBuilder();
            sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            sb.Append("<font style='font-size:11.0pt; font-family:Calibri;'>");
            sb.Append("<BR><BR><BR>");
            SchoolName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");
            address = operation.ExecuteScalar4Command("select Upper(Address)from tblcompanymaster where Isselected=1");
            int ColumnNo = dt.Columns.Count;
            int rowcount = dt.Rows.Count;
            int[] fees = new int[ColumnNo];
            int[] fees_row_wise = new int[rowcount];
            Int32 columncount = dt.Columns.Count - MinusColumn;

            sb.Append("<table><tr> <td style='font-family:Book Antiqua;'>  Printed By : " + Convert.ToString(HttpContext.Current.Session["Name"]) + "&nbsp; Printed On : " + DateTime.Today.ToString("dd-MM-yyyy") + "</td> <td style='width:50%;'> </td>  </tr> </table>");
            sb.Append("<table><tr>  <td rowspan=1> <img style='width:85px; margin:0px; height:80px;' src=\"" + operation.MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/Picture3.png")) + "\"/></td> <td rowspan=1 style='width:10%'>  </td>  <td style='font-weight:bold; font-family:Book Antiqua;' align='center'><span style='font-size:150%;'>" + SchoolName + "</span><br>" + address + "</td>  </tr> </table>");

            sb.Append("<table border='0px;'><tr> <td style='width:59.99%'> </td> <td style='font-weight:bold; font-family:Book Antiqua;' align='center'>House Master Report <br> Academic Year : " + Convert.ToString(HttpContext.Current.Session["acadmicyear"]) + "</td>   </tr> </table> ");
            //sb.Append("<table align='center' border='1px'   style='width:100%; border-color: #8CB9F2; border-style: solid; border-collapse: collapse;'> <tr> <td style='width:5%; font-weight:bold; font-family: Book Antiqua;'>  </ td > ");
            //  sb.Append("<table align='center' border='3px;' class='data-table' style='width:100%;'>");
            sb.Append("<table align='center' border='1px;'  class='data-table' style='width:75%;border-collapse: collapse;border-color: black;text-transform:capitalize;'> ");

            sb.Append(" <TR>");




            if (dt.Rows.Count <= 65536)
            {
                //sb.Append("<TD colspan='" + (dt.Columns.Count + 2) + "'>");
                //OperationClass operation = new OperationClass();
                //string SchoolName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");
                //sb.Append("<div align='center' style='width:1000px;'><font size='4px'>" + SchoolName + "</font></div>");
                //sb.Append("<div align='center' style='width:1000px;'><font size='3px'>" + HearderName + "-" + DateTime.Today.ToString("dd/MM/yyyy") + "</font></div>");
                //sb.Append(" </TD>");
                //sb.Append(" </TR>");




                //sb.Append(" <TR>");

                for (int i = 0; i < ColumnNo; i++)
                {
                    if (i == 0)
                    {
                        sb.Append("<Td  align='left'>");
                        sb.Append("<B>");
                        sb.Append("Sr No.");
                        sb.Append("</B>");
                        sb.Append("</Td>");
                    }

                    else
                    {
                        sb.Append("<Td  align='left'>");
                        sb.Append("<B>");
                        sb.Append("House Type Name");
                        sb.Append("</B>");
                        sb.Append("</Td>");
                    }
                }

                sb.Append("</TR>");
                int sr = 1;
                foreach (DataRow row in dt.Rows)
                {

                    sb.Append("<TR>");
                    
                    for (int i = 0; i < ColumnNo; i++)
                    {


                        if (i == 0)
                        {
                            sb.Append("<Td align='left'>");
                            sb.Append(sr);
                            sb.Append("</Td>");
                            sr++;
                        }

                        else
                        {
                            sb.Append("<Td align='left'>");
                            sb.Append(row[i].ToString());
                            sb.Append("</Td>");
                        }



                    }

                    sb.Append("</TR>");


                }
            }
            sb.Append("</Table>");

            //////////////////======================Vandana maam ===================////////////////


            //sb.Append("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:11.0pt; font-family:Calibri; background:white;'> <TR>");
            //if (dt.Rows.Count <= 65536)
            //{
            //    sb.Append("<TD colspan='" + (dt.Columns.Count + 2) + "'>");
            //    OperationClass operation = new OperationClass();
            //    string SchoolName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");
            //    sb.Append("<div align='center' style='width:1000px;'><font size='4px'>" + SchoolName + "</font></div>");
            //    sb.Append("<div align='center' style='width:1000px;'><font size='3px'>" + HearderName + "-" + DateTime.Today.ToString("dd/MM/yyyy") + "</font></div>");
            //    sb.Append(" </TD>");
            //    sb.Append(" </TR>");




            //    sb.Append(" <TR>");

            //    for (int i = 0; i < ColumnNo; i++)
            //    {
            //        sb.Append("<Td  align='center'>");
            //        sb.Append("<B>");
            //        sb.Append(dt.Columns[i].ColumnName.ToUpper());
            //        sb.Append("</B>");
            //        sb.Append("</Td>");
            //    }


            //    foreach (DataRow row in dt.Rows)
            //    {

            //        sb.Append("<TR>");
            //        for (int i = 0; i < ColumnNo; i++)
            //        {
            //            sb.Append("<Td align='left'>");
            //            sb.Append(row[i].ToString());
            //            sb.Append("</Td>");



            //        }

            //        sb.Append("</TR>");


            //    }
            //}




            //sb.Append("</Table>");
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






    [WebMethod]
    public static List<BusinessEntities> Gethousedetailsupdate(string ID)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            string sql = string.Format("select  distinct House_Id ,  HouseName from tblHouseMaster  where House_Id={0} -- and Academic_Year={1}", ID, Convert.ToInt32(HttpContext.Current.Session["Year"]));
            DataTable dt = opration.GetTable4Command(sql);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();

                    bussiness.ID = Convert.ToInt32(row["House_Id"]);

                    bussiness.Remarks = Convert.ToString(row["HouseName"]);


                    ilist.Add(bussiness);

                }
            }
        }
        catch (Exception)
        {
        }
        return ilist;
    }

}