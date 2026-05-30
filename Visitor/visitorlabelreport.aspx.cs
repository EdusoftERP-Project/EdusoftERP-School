using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Globalization;
using System.Web.Services;
using System.Data;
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

public partial class Visitor_visitorlabelreport : System.Web.UI.Page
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
    public static List<BusinessEntities> GetExistingDetails(string group, string desiganation)
    {
        string condition = "";
        string condition1 = "";
        string insert = "";
        string order = "";
        DateTime datefrom = new DateTime();
        DateTime dateto = new DateTime();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        DataTable dt = new DataTable();
        OperationClass op = new OperationClass();
        try
        {

            if (group.ToUpper() != "YYY")
            {
                condition += "Group1='" + group.Trim() + "'";
            }

            if (desiganation.ToUpper() != "YYY")
            {
                condition1 += "Identifier='" + desiganation.Trim() + "'";
            }


            {
                //if group=yyy and desiganation=yyy
                if (condition == "" && condition1 == "")
                {
                    insert = string.Format(@"select  Visitor_ID, isnull(CONVERT(varchar,Date1,103),'')Date1,Name,
ContactNo,FromWhere,Regarding,CardNo,imagepath,Visitor_In_Time,Visitor_Out_Time,Identifier,birthdate,Group1,Email1,Email2,
companyname,PanNo,Adhar,register,Country,State,upper(City)  +' - '+upper(Zip) as'city', Zip, Address,TeachingExp,ProfessionalExp,JoinDate,
case when BloodGrp='0' then 'NULL' when BloodGrp='1' then 'A+' 
when BloodGrp='2' then 'A-' 
when BloodGrp='3' then 'B+' 
when BloodGrp='4' then 'B-' 
when BloodGrp='5' then 'AB+' 
when BloodGrp='6' then 'AB-' 
when BloodGrp='7' then 'O+' 
when BloodGrp='8' then 'O-' 

else BloodGrp end 'BloodGrp' from tblVisitorEntry ", Convert.ToInt32(HttpContext.Current.Session["Year"]));
                }
                //if group != yyy and desiganation != yyy
                else if (condition != "" && condition1 != "")
                {
                    insert = string.Format(@"select  Visitor_ID, isnull(CONVERT(varchar,Date1,103),'')Date1,Name,
ContactNo,FromWhere,Regarding,CardNo,imagepath,Visitor_In_Time,Visitor_Out_Time,Identifier,birthdate,Group1,Email1,Email2,
companyname,PanNo,Adhar,register,Country,State,upper(City)  +' - '+upper(Zip) as'City', Zip,Address,TeachingExp,ProfessionalExp,JoinDate,
case when BloodGrp='0' then 'NULL' when BloodGrp='1' then 'A+' 
when BloodGrp='2' then 'A-' 
when BloodGrp='3' then 'B+' 
when BloodGrp='4' then 'B-' 
when BloodGrp='5' then 'AB+' 
when BloodGrp='6' then 'AB-' 
when BloodGrp='7' then 'O+' 
when BloodGrp='8' then 'O-' 

else BloodGrp end 'BloodGrp' from tblVisitorEntry where {1} and {2}", Convert.ToInt32(HttpContext.Current.Session["Year"]), condition, condition1);
                }
                //if group != yyy and desiganation == yyy
                else if (condition != "" && condition1 == "")
                {
                    insert = string.Format(@"select  Visitor_ID, isnull(CONVERT(varchar,Date1,103),'')Date1,Name,
ContactNo,FromWhere,Regarding,CardNo,imagepath,Visitor_In_Time,Visitor_Out_Time,Identifier,birthdate,Group1,Email1,Email2,
companyname,PanNo,Adhar,register,Country,State,upper(City)  +' - '+upper(Zip) as'City', Zip, Address,TeachingExp,ProfessionalExp,JoinDate,
case when BloodGrp='0' then 'NULL' when BloodGrp='1' then 'A+' 
when BloodGrp='2' then 'A-' 
when BloodGrp='3' then 'B+' 
when BloodGrp='4' then 'B-' 
when BloodGrp='5' then 'AB+' 
when BloodGrp='6' then 'AB-' 
when BloodGrp='7' then 'O+' 
when BloodGrp='8' then 'O-' 

else BloodGrp end 'BloodGrp' from tblVisitorEntry where {1} ", Convert.ToInt32(HttpContext.Current.Session["Year"]), condition);
                }
                //if group == yyy and desiganation != yyy
                else if (condition == "" && condition1 != "")
                {
                    insert = string.Format(@"select  Visitor_ID, isnull(CONVERT(varchar,Date1,103),'')Date1,Name,
ContactNo,FromWhere,Regarding,CardNo,imagepath,Visitor_In_Time,Visitor_Out_Time,Identifier,birthdate,Group1,Email1,Email2,
companyname,PanNo,Adhar,register,Country,State,upper(City)  +' - '+upper(Zip) as'City', Zip, Address,TeachingExp,ProfessionalExp,JoinDate,
case when BloodGrp='0' then 'NULL' when BloodGrp='1' then 'A+'                                                
when BloodGrp='2' then 'A-' 
when BloodGrp='3' then 'B+' 
when BloodGrp='4' then 'B-' 
when BloodGrp='5' then 'AB+' 
when BloodGrp='6' then 'AB-' 
when BloodGrp='7' then 'O+' 
when BloodGrp='8' then 'O-' 

else BloodGrp end 'BloodGrp' from tblVisitorEntry where {1} ", Convert.ToInt32(HttpContext.Current.Session["Year"]), condition1);
                }
                dt = op.GetTable4Command(insert);
                if (dt.Rows.Count > 0)
                {
                    foreach (DataRow dr in dt.Rows)
                    {
                        BusinessEntities bs = new BusinessEntities();
                        bs.ID = Convert.ToInt32(dr["Visitor_ID"]);
                        bs.Name = Convert.ToString(dr["Name"]);
                        bs.Address = Convert.ToString(dr["Address"]);
                        bs.Caste = Convert.ToString(dr["City"]);
                        bs.Status = Convert.ToString(dr["State"]);
                        bs.FatherMobile = Convert.ToString(dr["Zip"]);
                        ilist.Add(bs);
                    }
                    HttpContext.Current.Session["visitorreport"] = dt;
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
    public static string viewfile()
    {
        try
        {
            OperationClass op = new OperationClass();
            DataTable data1 = (DataTable)HttpContext.Current.Session["visitorreport"];
            Visitor_visitorlabelreport vr = new Visitor_visitorlabelreport();
            createvisitorreport(data1, "visitorreport", "Visitor Report", 0);

        }
        catch (Exception ex)
        {
            throw;
        }
        return "success";
    }

    [WebMethod]

      public static string createvisitorreport(System.Data.DataTable dt, string FileName, string HearderName, Int32 MinusColumn)
    {
        Int32 i = 0;
        OperationClass operation = new OperationClass();
        try
        {
            StringBuilder sb = new StringBuilder();
            string dataLogo = "", Relation = "";
            string semesters = "";
            //string path = HttpContext.Current.Server.MapPath("../Images/Picture3.png");
            //using (FileStream fs = new FileStream(path, FileMode.Open))
            //{
            //    byte[] byt = new byte[fs.Length];
            //    fs.Read(byt, 0, (int)fs.Length);
            //    dataLogo = HexEncoding.ToString(byt);
            //}
            if (!Directory.Exists(HttpContext.Current.Server.MapPath("../reportfiles/Admin/")))
                Directory.CreateDirectory(HttpContext.Current.Server.MapPath("../reportfiles/Admin/"));
            FileInfo ff = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/Admin/" + FileName + ".html"));
            if (ff.Exists)
                ff.Delete();
            DataTable dtmain = operation.GetTable4Command(string.Format(@"select distinct CompanyCode,CompanyName,Address,acadmicyear from tblcompanymaster  
	            where CompanyCode={0}", Convert.ToInt32(HttpContext.Current.Session["year"])));
            DataView dvV = new DataView(dt);
          //  DataTable dtfiler = dvV.ToTable(true, "Code", "Name", "date");
            DataTable dtfiler = dvV.ToTable(true, "Zip", "Name", "companyname", "Address", "City", "State");
            string school = Convert.ToString(dtmain.Rows[0]["CompanyName"]);
            //string date = System.DateTime.Today.ToString("dd/MM/yyyy");
            //string address = Convert.ToString(dtmain.Rows[0]["Address"]);
            //var str = address.Split(','); string a = "", b = "";
            //for (int ie = 0; ie < str.Length; ie++)
            //{
            //    if (ie > 2)
            //        b = b + " " + str[ie];
            //    else if (ie < 3)
            //        a = a + " " + str[ie];
            //}
            string address = "";
            int rt = 5, rx = 0, rp = 0, vs = 10;
            for (int xy = 0; xy < dtfiler.Rows.Count; xy++)
            {
                //     DataView dvdetails = new DataView(dt, "Zip=" + Convert.ToString(dtfiler.Rows[xy][0])+"", "", DataViewRowState.CurrentRows);
                //DataTable dtnew = dvdetails.ToTable();
                if (xy == rp)
                {
                    sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
                    sb.Append("<head>");
                    sb.Append("<style type='text/css'>");
                    sb.Append(".divs {background-color: white;margin:0px auto;width:100%; border: 1px solid navy; }");
                    sb.Append(".tdclass {text-align:left;font-family:verdana;font-size:11px;font-weight:bold; }");
                    sb.Append("</style>");
                    sb.Append("</head>");
                    sb.Append("<div class='divs' style='font-size:8.0pt; font-family:Calibri; border: solid 1px;'>");
                    sb.Append("<Table border='0' cellspacing='3' cellpadding='0' style='font-size:10.5pt; font-family:calibri; width:100%; background:white; margin:0px auto;'>");
                    rp = rp + 10;
                }
                if (xy == rx)
                {
                    sb.Append("<tr style='width:20%;'>");
                    rx = rx + 2;
                }
                sb.Append("<td style='width:20%; padding:0.3em; padding-top:10px;'>");
                string Addrss = Convert.ToString(dtmain.Rows[0]["Address"]);
                string sub = "", sub1 = "", sub2 = "";
                string a1 = "0";

                sb.AppendFormat(@"<table  style='width:350px;height:150px; border: 1px dotted black;padding:1px;' border='0' >
                            <tr>
    					<td class='Style1' style='padding-left:12px'>  {0}</td>	
    				</tr>

                        <tr>
    					<td class='Style1' style='padding-left:12px'>  {1}</td>	
    				</tr>
                        <tr>
    					<td class='Style1' style='padding-left:12px'>  {2}</td>		
    				</tr>
                        <tr>
                        <td class='Style1' style='padding-left:12px'> {3}</td>
    					
    				</tr>
 <tr>
                        <td class='Style1' style='padding-left:12px'> {4}</td>
    					
    				</tr>
                        
    			</table>
    ",
 Convert.ToString(dtfiler.Rows[xy]["Name"]),
 Convert.ToString(dtfiler.Rows[xy]["companyname"]),
 Convert.ToString(dtfiler.Rows[xy]["Address"]),
 Convert.ToString(dtfiler.Rows[xy]["City"]),
 Convert.ToString(dtfiler.Rows[xy]["State"]));
 

                sb.Append("</td>");

                if (xy == rt)
                {
                    sb.Append("</tr><tr > <td style='height:5px;'></td></tr>");
                    rt = rt + 4;
                }
                if ((rp - 1) == xy)
                {
                    sb.Append("</Table>");
                    sb.Append("</div>");

                    if (Convert.ToInt32(dtfiler.Rows.Count) > vs)
                    {
                        sb.Append("<p style='page-break-after:always'></p>");
                        vs += 10;
                    }
                }
            }

            using (StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/Admin/") + FileName + ".html", false))
            {
                sw.WriteLine(sb);
                sw.Close();
                sb = null;
            }
        }
        catch (Exception e)
        {

        }
        return FileName + ".html";
    }
    //copiedcode

//    [WebMethod]
//    public static string createvisitorreport(System.Data.DataTable dt, string FileName, string HearderName, Int32 MinusColumn)
//    {
//        Int32 i = 0;
//        OperationClass operation = new OperationClass();

//        try
//        {
//            StringBuilder sb = new StringBuilder();
//            if (!Directory.Exists(HttpContext.Current.Server.MapPath("../reportfiles/Admin/")))
//                Directory.CreateDirectory(HttpContext.Current.Server.MapPath("../reportfiles/Admin/"));
//            FileInfo ff = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/Admin/" + FileName + ".html"));
//            if (ff.Exists)
//                ff.Delete();
//            DataTable dtmain = operation.GetTable4Command(string.Format(@"select distinct CompanyCode,CompanyName,Address,acadmicyear from tblcompanymaster  
//    	            where CompanyCode={0}", Convert.ToInt32(HttpContext.Current.Session["year"])));
//            DataView dvV = new System.Data.DataView(dt);
//            //DataTable dtfiler = dvV.ToTable(true, "Zip", "Name", "Address");
//            DataTable dtfiler = dvV.ToTable(true, "Zip", "Name", "Address","State","City");
//            string ADDRESS = "";
//            int rt = 4, rx = 0, rp = 0, vs = 10;
          
//            for (int xy = 0; xy < dtfiler.Rows.Count; xy++)
//            {

//                DataView dvdetails = new DataView(dt, "Zip=" + Convert.ToString(dtfiler.Rows[xy][0]), "", DataViewRowState.CurrentRows);
//                DataTable dtnew = dvdetails.ToTable();
//                if (xy == rp)
//                {
//                    sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
//                    sb.Append("<head>");
//                    sb.Append("<style type='text/css'>");
//                    sb.Append(".divs {background-color: white;margin:0px auto;width:100%; border: 1px solid navy; }");
//                    sb.Append(".tdclass {text-align:left;font-family:verdana;font-size:11px;font-weight:bold; }");
//                    sb.Append("</style>");
//                    sb.Append("</head>");
//                    sb.Append("<div class='divs' style='font-size:8.0pt; font-family:Calibri; border: solid 1px;'>");
//                    sb.Append("<Table border='0' cellspacing='3' cellpadding='0' style='font-size:10.5pt; font-family:calibri; width:100%; background:white; margin:0px auto;'>");
//                    rp = rp + 10;
//                }
//                if (xy == rx)
//                {
//                    sb.Append("<tr>");
//                    rx = rx + 5;
//                }
//               // sb.Append("<table>");
//               // sb.Append("<tr>");
//                sb.Append("<td style='padding-top:15px; padding-left: 0.3em; padding-right: 0.3em; padding-bottom: 0.3em;' class='style4'>");
//                string address = Convert.ToString(dtmain.Rows[0]["Address"]);
//                //string name = Convert.ToString(dtfiler.Rows[0]["Name"]);
//                //string addr = Convert.ToString(dtfiler.Rows[0]["Address"]);
//                //string zip = Convert.ToString(dtfiler.Rows[0]["Zip"]);
//                string sub = "", sub1 = "", sub2 = "";
//                string a1 = "0";

//                sb.AppendFormat(@"<table  style='width:350px;height:150px; border: 1px dotted black;padding:1px;' border='0' >
//    				
//                            <tr>
//    					<td class='Style1' style='padding-left:12px'>NAME : &nbsp; {0}</td>	
//    				</tr>
//                        <tr>
//    					<td class='Style1' style='padding-left:12px'>Address : &nbsp {1};</td>	
//    				</tr>
//                        <tr>
//    					<td class='Style1' style='padding-left:12px'>State : &nbsp; {2}</td>	
//    				</tr>
//                        <tr>
//    					<td class='Style1' style='padding-left:12px'>City : &nbsp; {3}</td>	
//    				</tr>
//                        <tr>
//    					<td class='Style1' style='padding-left:12px'>Zip : &nbsp; {4}</td>	
//    				</tr>
//    			</table>
//    ",
// Convert.ToString(dtfiler.Rows[xy]["Name"]),
// Convert.ToString(dtfiler.Rows[xy]["Address"]),
// Convert.ToString(dtfiler.Rows[xy]["State"]),
// Convert.ToString(dtfiler.Rows[xy]["City"]),
// Convert.ToString(dtfiler.Rows[xy]["Zip"]));

//                sb.Append("</td>");

//                if (xy == rt)
//                {
//                    sb.Append("</tr>");
//                    rt = rt + 5;
//                }
//                if ((rp - 1) == xy)
//                {
//                    sb.Append("</Table>");
//                    sb.Append("</div>");

//                    if (Convert.ToInt32(dtfiler.Rows.Count) > vs)
//                    {
//                        sb.Append("<p style='page-break-after:always'></p>");
//                        vs += 10;
//                    }
//                }
//            }

//            using (StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/Admin/") + FileName + ".html", false))
//            {
//                sw.WriteLine(sb);
//                sw.Close();
//                sb = null;
//            }
//        }
//        catch (Exception e)
//        {

//        }
//        return FileName + ".html";
//    }


    #region
//    //copiedcode
//    [WebMethod]
//    public static string createvisitorreport(System.Data.DataTable dt, string FileName, string HearderName, Int32 MinusColumn)
//    {
//        Int32 i = 0;
//        OperationClass operation = new OperationClass();

//        try
//        {
//            StringBuilder sb = new StringBuilder();
//            //string dataLogo = "", Relation = "";
//            //string semesters = "";
//            //string path = HttpContext.Current.Server.MapPath("../Images/Picture3.png");
//            //using (FileStream fs = new FileStream(path, FileMode.Open))
//            //{
//            //    byte[] byt = new byte[fs.Length];
//            //    fs.Read(byt, 0, (int)fs.Length);
//            //    dataLogo = HexEncoding.ToString(byt);
//            //}
//            if (!Directory.Exists(HttpContext.Current.Server.MapPath("../reportfiles/")))
//                Directory.CreateDirectory(HttpContext.Current.Server.MapPath("../reportfiles/"));
//            FileInfo ff = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/" + FileName + ".html"));
//            if (ff.Exists)
//                ff.Delete();
//            DataTable dtmain = operation.GetTable4Command(string.Format(@"select distinct CompanyCode,CompanyName,Address,acadmicyear from tblcompanymaster  
//	            where CompanyCode={0}", Convert.ToInt32(HttpContext.Current.Session["year"])));
//            DataView dvV = new System.Data.DataView(dt);
//            DataTable dtfiler = dvV.ToTable(true, "Zip", "Name", "Address","State","City");
//            //string school = Convert.ToString(dtmain.Rows[0]["CompanyName"]);
//            //string date = System.DateTime.Today.ToString("dd/MM/yyyy");
//            //string address = Convert.ToString(dtmain.Rows[0]["Address"]);
//            //var str = address.Split(','); string a = "", b = "";
//            //for (int ie = 0; ie < str.Length; ie++)
//            //{
//            //    if (ie > 2)
//            //        b = b + " " + str[ie];
//            //    else if (ie < 3)
//            //        a = a + " " + str[ie];
//            //}
//            string ADDRESS = "";
//            int rt = 4, rx = 0, rp = 0, vs = 10;
//            for (int xy = 0; xy < dtfiler.Rows.Count; xy++)
//            {
//                //DataView dvdetails = new DataView(dt, "Address" + Convert.ToString(dtfiler.Rows[xy][0]), "", DataViewRowState.CurrentRows);
//                //DataTable dtnew = dvdetails.ToTable();
//                if (xy == rp)
//                {
//                    sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
//                    sb.Append("<head>");
//                    sb.Append("<style type='text/css'>");
//                    sb.Append(".divs {background-color: white;width:100%; border: 1px solid navy; }");
//                    sb.Append(".tdclass {text-align:left;font-family:verdana;font-size:11px;font-weight:bold; }");
//                    sb.Append(".style1{text-align: left;font- family: verdana;font-size: 11px;font-weight: bold;height: 16px;}");
//                    sb.Append(".style4{width: 80px;}");
//                    sb.Append(".style5{width: 268435424px;}");
//                    sb.Append(".style6{text-align: left;font- family: verdana;font-size: 11px;font-weight: bold;height: 0px;width: 268435424px;}");
//                    sb.Append("</style>");
//                    sb.Append("</head>");
//                    sb.Append("<div style='vertical-align: middle; display:inline-block; margin: 0 auto;'>");
//                    //sb.Append("<div class='' style='border: solid 1px;'>");
//                    sb.Append("<Table border='0' cellspacing='1' cellpadding='0' style='padding-left:0px; background:white;'>");
//                    rp = rp + 1;
//                }
//                if (xy == rx)
//                {
//                    sb.Append("<tr>");
//                    rx = rx + 2;
//                }
//                /*
//                 * Comment: Denver
//                sb.Append("<td style='width:20%;'>");
//                 */
//                sb.Append("<td style='padding-top:15px; padding-left: 0.3em; padding-right: 0.3em; padding-bottom: 0.3em;' class='style4'>");
//                string address = Convert.ToString(dtmain.Rows[0]["Address"]);
//                string sub = "", sub1 = "", sub2 = "";
//                string a1 = "0";

//                if (address.Length >= 22)
//                {
//                    if (address.Length < 23)
//                    {
//                        sub = address.Substring(0, 22);
//                    }
//                    else if (address.Length > 22 && address.Length < 45)
//                    {
//                        sub = address.Substring(0, 22);
//                        sub1 = address.Substring(23);
//                    }
//                    else if (address.Length > 22 && address.Length < 75)
//                    {
//                        sub = address.Substring(0, 22);
//                        sub1 = address.Substring(23, 22);
//                        sub2 = address.Substring(45);
//                    }
//                }
//                else
//                {
//                    sub = address;
//                }

//                string[] Addr = address.Split(new Char[] { ' ' });
//                string Addr1 = "", Addr2 = "";
//                for (int v = 22; v < address.Length; v++)
//                {
//                    //Addr2=
//                }

//                if (1 == 1)
//                {
//                }
//                string subAddr = sub != "" && sub1 == "" && sub2 == "" ? sub : sub != "" && sub1 != "" && sub2 == "" ? sub + "<br/>" + sub1 :
// sub != "" && sub1 != "" && sub2 != "" ? sub + "<br/>" + sub1 + "<br/>" + sub2 : sub;

//                var a = "";

//                a = operation.MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/collegenamenios.png"));



//                sb.AppendFormat(@"<table  style='width:350px;height:150px; border: 1px dotted black;padding:1px;' border='0' >
//				
//                        <tr>
//					<td class='Style1' style='padding-left:12px'>NAME : &nbsp;{0}</td>	
//				</tr>
//
//                    <tr>
//					<td class='Style1' style='padding-left:12px'>Address : &nbsp;{1}</td>	
//				</tr>
//
//                    <tr>
//					<td class='Style1' style='padding-left:12px'>State : &nbsp;{2}</td>	
//				</tr>
//
//                    <tr>
//					<td class='Style1' style='padding-left:12px'>City : &nbsp;{3}</td>	
//				</tr>
//
//                    <tr>
//					<td class='Style1' style='padding-left:12px'>Zip : &nbsp;{4}</td>	
//				</tr>
//			</table>
//",
//                    //operation.MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/gks_logo10.png")),
//                    //operation.MakeImageSrcData(HttpContext.Current.Server.MapPath(Convert.ToString(dtnew.Rows[0]["imagepath"]))),
// Convert.ToString(dtfiler.Rows[0]["Name"]),
// Convert.ToString(dtfiler.Rows[0]["Address"]),
// Convert.ToString(dtfiler.Rows[0]["State"]),
// Convert.ToString(dtfiler.Rows[0]["City"]),
// Convert.ToString(dtfiler.Rows[0]["Zip"]));

//                sb.Append("</td>");

//                if (xy == rt)
//                {
//                    sb.Append("</tr>");
//                    rt = rt + 1;
//                }
//                if ((rp - 1) == xy)
//                {
//                    sb.Append("</Table>");
//                    sb.Append("</div>");

//                    if (Convert.ToInt32(dtfiler.Rows.Count) > vs)
//                    {
//                        sb.Append("<p style='page-break-after:always'></p>");
//                        vs += 10;
//                    }
//                }
//            }

//            using (StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + FileName + ".html", false))
//            {
//                sw.WriteLine(sb);
//                sw.Close();
//                sb = null;
//            }
//        }
//        catch (Exception e)
//        {

//        }
//        return FileName + ".html";
//    }

    #endregion


    [WebMethod]
    public static string GetExistingGroupDetails()
    {
        string strResult = string.Empty;
        DataTable dt = new DataTable();
        string qry = string.Empty;
        OperationClass operation = new OperationClass();

        qry = string.Format(@"select distinct VisitorCode,UPPER(GroupName)as'GroupName' from tblVisitorGroup");
        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);
        return strResult;
    }

    [WebMethod]
    public static string GetExistingDesiganationDetails()
    {
        string strResult = string.Empty;
        DataTable dt = new DataTable();
        string qry = string.Empty;
        OperationClass operation = new OperationClass();

        qry = string.Format(@"select distinct DCode,UPPER(Desiganation)as'Desiganation' from tblVisitorDesiganation");
        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);
        return strResult;
    }

    //[WebMethod]  // cmd
    //protected void Button1_Click(object sender, EventArgs e)
    //{
    //    Button1.Enabled = false;
    //    ExportToWord(sender, e);
    //}

    //[WebMethod]
    //protected void ExportToWord(object sender, EventArgs e)
    //{
    //    Response.Cache.SetCacheability(HttpCacheability.NoCache);
    //    HttpContext.Current.Request.Cookies.Clear();
    //    DataTable data1 = (DataTable)HttpContext.Current.Session["visitorreport"];
    //    if (data1.Rows.Count > 0)
    //    {
    //        HttpContext context = HttpContext.Current;
    //        context.Response.Clear();
    //        context.Response.ClearContent();
    //        context.Response.ClearHeaders();
    //        context.Response.Buffer = true;
    //        context.Response.ContentType = "application/vnd.ms-excel";
    //        context.Response.Write("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
    //        context.Response.AddHeader("content-disposition", "attachment;filename=Report_" + DateTime.Now + ".xls");
    //        context.Response.ContentEncoding = Encoding.UTF8;
    //        context.Response.Charset = "";

    //        context.Response.Write("<font style='font-size:10.0pt; font-family:Calibri;'>");
    //        context.Response.Write("<BR><BR><BR>");

    //        OperationClass operation = new OperationClass();
    //        string CollegeName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");
    //        //context.Response.Write("<div align='center'  style='width:100%;'><font size='7'>" + CollegeName + "</font></div>");
    //        //context.Response.Write("<div style='width:100%;'><span style='align:right;'><font size='5'>Batch Code:" + dt.Rows[0]["batchcode"] + "</font></span>&emsp;&emsp;&emsp;&emsp;<span><font size='5'>Class:" + dt.Rows[0]["class"] + "</font></span>&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;<span style='align:left;'><font size='5'>Division:" + dt.Rows[0]["divison"] + "</font></span></div>");


    //        context.Response.Write("<Td align='center'>");
    //        context.Response.Write("<span style='font-size:12pt; font-family:algerian; align='center'>USM'S KAMLA RAHEJA VIDYANIDHI INSTITUTE FOR ARCHITECTURE AND ENVIRONMENTAL STUDIES</span><br/>");
    //        // context.Response.Write("<span style='font-size:16pt; font-family:Cooper Black; align='center'>NIGHT DEGREE COLLEGE</span>");

    //        context.Response.Write("<tr><td align='center'><span style='font-size:11.0pt; font-family:Calibri; div align='center'><br/>VIDYANIDHI BHAWAN II, VIDYANIDHI MARG,J.V.P.D. SCHEME,MUMBAI-4000 49,MAHARASHTRA, INDIA.");
    //        //  context.Response.Write("&nbsp;&nbsp;&nbsp;TEL NO.: 23088333</span></Td>");
    //        context.Response.Write("</Td></Tr></TABLE>");
    //        context.Response.Write("</header>");



    //        //if (HttpContext.Current.Session["BatchFor"] != null)
    //        //{
    //        //    context.Response.Write("<tr style='border:0'><td colspan='26'style='border-right:0px;'>"); context.Response.Write("<div align='left' style='width:4  0%;'><font size='3px'><b>" + htEmpInformaiton["BatchFor"].ToString() + "</b><b> Div:" + htEmpInformaiton["div"].ToString() + "</b> &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<b>" + htEmpInformaiton["MONTH"].ToString() + "</b></font></div>");
    //        //}

    //        context.Response.Write("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; background:white;'> <TR>");

    //        int coulumncount = 0;
    //        if (data1.Rows.Count <= 65536)
    //        {

    //            DataTable dtmain = new DataTable();

    //            dtmain.Columns.Add("Identifier", typeof(string));
    //            dtmain.Columns.Add(" Name", typeof(string));
    //            dtmain.Columns.Add("Company", typeof(string));
    //            dtmain.Columns.Add("Pan No", typeof(string));
    //            dtmain.Columns.Add("Adhar No", typeof(string));
    //            dtmain.Columns.Add("Register No", typeof(string));
    //            dtmain.Columns.Add("Country", typeof(string));
    //            dtmain.Columns.Add("state", typeof(string));
    //            dtmain.Columns.Add("City", typeof(string));
    //            dtmain.Columns.Add("Zip", typeof(string));
    //            dtmain.Columns.Add("Address", typeof(string));
    //            dtmain.Columns.Add("Email1", typeof(string));
    //            dtmain.Columns.Add("Email2", typeof(string));
    //            dtmain.Columns.Add("Phone1", typeof(string));
    //            dtmain.Columns.Add("Phone2", typeof(string));
    //            dtmain.Columns.Add("Mobile1", typeof(string));
    //            dtmain.Columns.Add("Mobile2", typeof(string));

    //            dtmain.Columns.Add("BirthDate", typeof(string));
    //            dtmain.Columns.Add("JoinDate", typeof(string));
    //            dtmain.Columns.Add("Group", typeof(string));
    //            dtmain.Columns.Add("BloodGrp", typeof(string));
    //            dtmain.Columns.Add("TeachingExp", typeof(string));
    //            dtmain.Columns.Add("ProfessionalExp", typeof(string));
    //            dtmain.Columns.Add("Remark", typeof(string));


    //            for (int i = 0; i < data1.Rows.Count; i++)
    //            {
    //                dtmain.Rows.Add(Convert.ToString(data1.Rows[i]["Identifier"]),
    //                Convert.ToString(data1.Rows[i]["Name"]),
    //                Convert.ToString(data1.Rows[i]["companyname"]),
    //                Convert.ToString(data1.Rows[i]["PanNo"]),
    //                Convert.ToString(data1.Rows[i]["Adhar"]),
    //                Convert.ToString(data1.Rows[i]["register"]),
    //                Convert.ToString(data1.Rows[i]["Country"]),
    //                Convert.ToString(data1.Rows[i]["State"]),
    //                Convert.ToString(data1.Rows[i]["City"]),
    //                Convert.ToString(data1.Rows[i]["Zip"]),
    //                Convert.ToString(data1.Rows[i]["Address"]),
    //                Convert.ToString(data1.Rows[i]["Email1"]),
    //                Convert.ToString(data1.Rows[i]["Email2"]),
    //                Convert.ToString(data1.Rows[i]["ContactNo"]),
    //                Convert.ToString(data1.Rows[i]["FromWhere"]),
    //                Convert.ToString(data1.Rows[i]["Visitor_In_Time"]),
    //                Convert.ToString(data1.Rows[i]["Visitor_Out_Time"]),
    //                Convert.ToString(data1.Rows[i]["birthdate"]),
    //                Convert.ToString(data1.Rows[i]["JoinDate"]),
    //                Convert.ToString(data1.Rows[i]["Group1"]),
    //                Convert.ToString(data1.Rows[i]["BloodGrp"]),
    //                Convert.ToString(data1.Rows[i]["TeachingExp"]),
    //                Convert.ToString(data1.Rows[i]["ProfessionalExp"]),
    //                 Convert.ToString(data1.Rows[i]["Regarding"]));
    //            }

    //            if (Convert.ToString(Request.QueryString["column"]) != "")
    //                coulumncount = dtmain.Columns.Count - Convert.ToInt32(Request.QueryString["column"]);
    //            else
    //                coulumncount = dtmain.Columns.Count;
    //            for (int z = 0; z < coulumncount; z++)
    //            {

    //                context.Response.Write("<Td>");

    //                context.Response.Write("<B>");
    //                context.Response.Write(dtmain.Columns[z].ColumnName);
    //                context.Response.Write("</B>");
    //                context.Response.Write("</Td>");
    //            }
    //            context.Response.Write("</TR>");

    //            foreach (DataRow row in dtmain.Rows)
    //            {
    //                context.Response.Write("<TR>");
    //                for (int i = 0; i <= coulumncount - 1; i++)
    //                {
    //                    context.Response.Write("<Td>");
    //                    context.Response.Write(row[i].ToString());
    //                    context.Response.Write("</Td>");
    //                }
    //                context.Response.Write("</TR>");
    //            }
    //        }
    //        context.Response.Write("</Table>");
    //        context.Response.Write("</font>");
    //        context.Response.Flush();
    //        context.Response.End();
    //    }
    //}

    //[WebMethod]
    //public static string CreateMarksheet()
    //{
    //    string strmsg = "Error";
    //    try
    //    {
    //        DataTable data1 = (DataTable)HttpContext.Current.Session["visitorreport"];
    //        CreateWordFile(data1);
    //        strmsg = "Success";
    //    }
    //    catch (Exception ex)
    //    {
    //        strmsg = "Error";
    //    }
    //    return strmsg;
    //}

    //[WebMethod]
    //public static void CreateWordFile(DataTable data1)
    //{
    //    OperationClass operation = new OperationClass();
    //    try
    //    {


    //        StringBuilder strmomreport = new StringBuilder();
    //        strmomreport.Append(@"{\rtf1");
    //        strmomreport.Append(@"{\fonttbl{\fswiss verdana;}}{\colortbl;\red0\green0\blue0;\red0\green0\blue255;");
    //        strmomreport.Append(@"\red0\green255\blue255;\red0\green255\blue0;");
    //        strmomreport.Append(@"\red255\green0\blue255;\red255\green0\blue0;");
    //        strmomreport.Append(@"\red255\green255\blue0;\red255\green255\blue255;}");
    //        strmomreport.Append(@"{\info{\title Sample RTF Document}{\author Microsoft Developer Support}}");
    //        //strmomreport.Append(@"{\pict\wmetafile8\picw170\pich30\picscalex50\picscaley25\picwgoal1979\pichgoal2399 " + data + " }");
    //        strmomreport.Append(@"{\footer\pard\qr\brdrt\brdrs\brdrw10\brsp100");
    //        strmomreport.Append(@"\fs18 Student List - Page ");
    //        strmomreport.Append(@"{\field{\*\fldinst PAGE}{\fldrslt 1}} ");
    //        strmomreport.Append(@"{\field{\*\fldinst}} \par}");
    //        //strmomreport.Append(@"\fs20\ul \b NAVNEET DEGREE COLLEGE OF ARTS,SCIENCE & COMMERCE \b0 \ul0\cf0");


    //        //strmomreport.Append(@"\fs20\ul \b 'left'>\b0 \ul0\cf0");
    //        strmomreport.Append(@"\par\fs20\ul \b NAVNEET EDUCATION SOCIETY's \b0 \ul0\cf0\qc");
    //        strmomreport.Append(@"\par\fs20\ul \b NIGHT DEGREE COLLEGE \b0 \ul0\cf0\qc");
    //        //sb.Append("<Tr><Td align='center'>" + Convert.ToString(dt.Rows[0]["Address"]) + "</Td></Tr>");
    //        strmomreport.Append(@"\par\fs20\ul \bGILDERLANE MUN. SCHOOL BLDG., BELASIS BRIDGE, OPP. RLY. STN.,<br/>MUMBAI CENTRAL, MUMBAI - 400008. \b0 \ul0\cf0\qc");
    //        //strmomreport.Append((@"\fs20\ul \b TEL NO.: 23088333 \b0 \ul0\cf0");
    //        //strmomreport.Append("</Td></Tr></TABLE>");
    //        //strmomreport.Append("</header>");

    //        strmomreport.Append(@"\par\fs15\cf0\ql");
    //        strmomreport.Append("");
    //        string SendDate = String.Format(" {0:MMMM d, yyyy}", DateTime.Now);
    //        strmomreport.Append(@"\par" + SendDate + @" \cf0\ql");
    //        strmomreport.Append(@"\par\fs20\cf0\ql");
    //        strmomreport.Append("");
    //        strmomreport.Append(@"\par\fs20\ul \b VISITOR LIST \b0 \ul0\cf0\qc");
    //        // strmomreport.Append("");
    //        // strmomreport.Append(@"\par\par\fs20 Batch Code: " + Convert.ToString(dtadmission.Rows[0]["BatchCode"]) + @"\b0 \cf0\ql\tab\tab Class:" + Convert.ToString(dtadmission.Rows[0]["Class"]) + @"\tab\tab Division: " + Convert.ToString(dtadmission.Rows[0]["Divison"]).ToUpper());
    //        strmomreport.Append("");
    //        //strmomreport.Append("");
    //        //strmomreport.Append(@"\par\fs26 Batch Code :\cf0");
    //        //strmomreport.Append("	");
    //        //strmomreport.Append(@"\par");
    //        //strmomreport.Append(@"\par");
    //        // strmomreport.Append(@"\par\fs26\ If has been decided to hold the following meetings of the Management Committe of the Board as per the date, time and venue herein mentioned below: \cf0");
    //        //strmomreport.Append("	");
    //        strmomreport.Append(@"\par");
    //        strmomreport.Append(@"\par");


    //        strmomreport.Append(@"{");

    //        strmomreport.Append(@"\trowd\intbl\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
    //        strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth1500\clshdrawnil\trowd\trautofit1\cellx1\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
    //        strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth1500\clshdrawnil\trowd\cellx2\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
    //        strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth5000\clshdrawnil\trowd\trautofit1\cellx3\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
    //        strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth1500\clshdrawnil\trowd\trautofit1\cellx4\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
    //        strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth2500\clshdrawnil\trowd\trautofit1\cellx5\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
    //        //string[] Array = ExamID.Split(',');
    //        //if (Array.Length > 0)
    //        //    for (int o = 0; o < Array.Length; o++)
    //        //    {
    //        //        strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth1000\clshdrawnil\trowd\trautofit1\cellx" + (3 + o) + @"\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
    //        //    }
    //        strmomreport.Append(@"}");
    //        strmomreport.Append(@"{");
    //        strmomreport.Append(@"\fs20 \b \insrsid12612071 \hich\af1\dbch\af31505\loch\f1  Identifier\b0\cell\qc");
    //        strmomreport.Append(@"\fs20 \b \insrsid12612071 \hich\af1\dbch\af31505\loch\f1  RN \b0\cell\qc");
    //        strmomreport.Append(@"\fs20 \b \insrsid12612071 \hich\af1\dbch\af31505\loch\f1  Name  \b0\cell\qc");
    //        strmomreport.Append(@"\fs20 \b \insrsid12612071 \hich\af1\dbch\af31505\loch\f1  PRN_No  \b0\cell\qc");
    //        strmomreport.Append(@"\fs20 \b \insrsid12612071 \hich\af1\dbch\af31505\loch\f1  Contact No.  \b0\cell\qc");

    //        //if (Array.Length > 0)
    //        //    for (int o = 0; o < Array.Length; o++)
    //        //    {
    //        //        string ExamName = operation.ExecuteScalar4Command(string.Format(@"select Exam from tblexammaster where exam_id={0}", Array[o]));
    //        //        strmomreport.Append(@"\fs26 \b \insrsid12612071 \hich\af1\dbch\af31505\loch\f1 " + ExamName.Substring(0, 8).Trim() + @" \b0\cell\qc");
    //        //    }
    //        strmomreport.Append(@"}");

    //        for (int k = 0; k < data1.Rows.Count; k++)
    //        {
    //            strmomreport.Append(@"{");
    //            strmomreport.Append(@"\trowd\intbl\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
    //            strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth700\clshdrawnil\cellx1\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
    //            strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth700\clshdrawnil\cellx2\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
    //            strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth4500\clshdrawnil\cellx3\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
    //            strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth1200\clshdrawnil\cellx4\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
    //            strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth1400\clshdrawnil\cellx5\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
    //            //Array = ExamID.Split(',');
    //            //if (Array.Length > 0)
    //            //    for (int o = 0; o < Array.Length; o++)
    //            //    {
    //            //        strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth500\clshdrawnil\cellx" + (3 + o) + @"\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
    //            //    }
    //            strmomreport.Append(@"\row }");

    //            strmomreport.Append(@"{");
    //            strmomreport.Append(@"\trowd\intbl\clvertalt\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
    //            strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth700\clshdrawnil\trowd\trautofit1\cellx1\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
    //            strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth700\clshdrawnil\trowd\cellx2\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
    //            strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth4500\clshdrawnil\trowd\trautofit1\cellx3\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
    //            strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth1200\clshdrawnil\trowd\trautofit1\cellx4\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
    //            strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth1400\clshdrawnil\trowd\trautofit1\cellx5\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
    //            //if (Array.Length > 0)
    //            //    for (int o = 0; o < Array.Length; o++)
    //            //    {
    //            //        strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth1000\clshdrawnil\trowd\trautofit1\cellx" + (3 + o) + @"\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
    //            //    }
    //            strmomreport.Append(@"{");
    //            for (int i = 0; i <= 4; i++)
    //                if (i == 0)
    //                    strmomreport.Append(@"\fs20 \insrsid12612071 \hich\af1\dbch\af31505\loch\f1    " + (k + 1) + @" \cell\qc");
    //                else if (i == 1)
    //                    strmomreport.Append(@"\fs20  " + data1.Rows[k]["roll_number"].ToString() + @"\cf0\ql \cell\qc");
    //                else if (i == 2)
    //                    strmomreport.Append(@"\fs20  " + data1.Rows[k]["Name"].ToString() + @"\cf0\ql \cell\qc");
    //                else if (i == 3)
    //                    strmomreport.Append(@"\fs20  " + data1.Rows[k]["PRN_No"].ToString() + @"\cf0\ql \cell\qc");
    //                else if (i == 4)
    //                    strmomreport.Append(@"\fs20  " + data1.Rows[k]["contact"].ToString() + @"\cf0\ql \cell\qc");

    //            strmomreport.Append(@"}");
    //            strmomreport.Append(@"}");
    //        }
    //        strmomreport.Append(@"{");
    //        strmomreport.Append(@"\trowd\intbl\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
    //        strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth700\clshdrawnil\cellx1\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
    //        strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth700\clshdrawnil\cellx2\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
    //        strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth4500\clshdrawnil\cellx3\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
    //        strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth1200\clshdrawnil\cellx4\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
    //        strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth1400\clshdrawnil\cellx5\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");

    //        //if (Array.Length > 0)
    //        //     for (int o = 0; o < Array.Length; o++)
    //        //     {
    //        //         strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth1000\clshdrawnil\cellx" + (3 + o) + @"\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
    //        //     }
    //        strmomreport.Append(@"\row }");
    //        strmomreport.Append(@"}");


    //        strmomreport.Append("}");



    //        using (StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/VisitorList.doc"), false))
    //        {
    //            sw.Write(strmomreport);
    //            sw.Close();
    //            strmomreport = null;
    //        }

    //    }
    //    catch (Exception ex)
    //    {

    //    }
    //}
}