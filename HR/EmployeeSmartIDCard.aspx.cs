using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.Services;
using System.Data;
using System.Text;
using System.IO;
 

public partial class HR_EmployeeSmartIDCard : System.Web.UI.Page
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
    public static List<BusinessEntities> GetIDDetails(string Post, string ID)
    {
        OperationClass operation = new OperationClass(); 
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        string condition="", str = "";
        if (Post != "YYY")
        {
            condition += "and rtrim(ltrim(a.Post)) like '" + Post + "'";
        }
        if (ID != "" && ID.ToUpper() != "YYY")
        {
            condition += "and a.Id=" + ID + "";
        }
        try
        {

            str = string.Format(@"Select a.Id,a.Name,replace(b.imagepath,'null','')imagepath,convert(varchar,b.DOB,103)DOB,a.Post,a.ContactNo,b.BloodGroup,Address,
convert(varchar,c.Joining_Date,103)Joining_Date
from tbl_HRInterviewMasternew a,tbl_HRstaffnew b, tbl_HROfferLatter c where a.Id=b.Staff_ID and c.Candidate_Id=b.Staff_Id {0}", condition);

            DataTable dt = operation.GetTable4Command(str);
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    BusinessEntities business = new BusinessEntities();
                    business.Applicant = dt.Rows[i]["Id"].ToString();
                    business.Name = dt.Rows[i]["Name"].ToString();
                    business.Email = dt.Rows[i]["Post"].ToString();
                    business.DueDate = dt.Rows[i]["Joining_Date"].ToString();
                    business.Division = dt.Rows[i]["BloodGroup"].ToString();
                    if (Convert.ToString(dt.Rows[i]["imagepath"]) == "" || Convert.ToString(dt.Rows[i]["imagepath"]) == "../Images/Student/NoPhoto.jpg" || Convert.ToString(dt.Rows[i]["imagepath"]) == "../Images/Student/boy_100x100.jpg")
                    {
                        business.Alternateno = 0;
                    }
                    else
                    {
                        business.Alternateno = 1;
                    }
                    ilist.Add(business);
                }
            }
            createHTMLIDCard(dt);
        }
        catch (Exception acc)
        { 
        }
        
        return ilist;
        
    }



    public static void createHTMLIDCard(DataTable dt) 
    {
        OperationClass operation = new OperationClass();
        try
        {

            StringBuilder sb = new StringBuilder();
            string date = System.DateTime.Today.ToString("dd/MM/yyyy");
            DataTable dtmain = operation.GetTable4Command(string.Format(@"select distinct companycode,companyname,address,acadmicyear from tblcompanymaster where companycode={0}", Convert.ToInt32(HttpContext.Current.Session["year"])));
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
                sb.Append("<head>");
                sb.Append("<style type='text/css'>");
                sb.Append(".divs {background-color: white;width:100%; border: 1px solid navy; }");
                sb.Append(".tdclass {text-align:left;font-family:verdana;font-size:11px;font-weight:bold; }");
                sb.Append("</style>");
                sb.Append("</head>");
                sb.Append("<div style='vertical-align: middle; display:inline-block; margin: 0 auto;'>");


//                sb.Append("<table border='0' cellSpacing='0' cellPadding='0' style='margin-top:10px;font-family:Book Antiqua;width:100%;background-image:url(" + MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/idcardbackground1.jpg")) + ");background-repeat: no-repeat;background-position:center;'>");
//                sb.AppendFormat(@"
//<tr><td colspan='2'><img style='width:100%;height:43px;' src='{0}'></td></tr>
//<tr><td colspan='2' align='center' style='width:25%;font-size:7.0pt;'>STAFF ID</td></tr>
//<tr><td colspan='2' align='center'><img style='width:35%;height:70px;border:1px solid;' src='{1}'></td></tr>
//<tr><td colspan='2' style='text-align:center;font-weight:bold;font-size:10.0pt;'>{2}</td></tr>
//<tr><td colspan='2' style='text-align:center;font-weight:bold;font-size:10.0pt;'>{3}</td></tr>
//<tr><td style='width:25%;font-size:7.0pt;margin-left:10px;'>Contact No:</td><td style='width:75%;font-size:7.0pt;padding-left:10px;'>{4}</td></tr>
//<tr><td style='width:25%;font-size:7.0pt;'>Blood Grp:</td><td style='width:75%;font-size:7.0pt;padding-left:10px'>{5}</td></tr>
//<tr><td style='width:25%;font-size:7.0pt;'>DOB:</td><td style='width:75%;font-size:7.0pt;padding-left:10px'>{6}</td></tr>
//<tr><td style='width:25%;font-size:7.0pt;'>Address:</td><td style='width:75%;font-size:7.0pt;padding-left:10px'>{7}</td></tr>
//<tr><td style='width:25%;font-size:7.0pt;'>Joing Date:</td><td style='width:75%;font-size:7.0pt;padding-left:10px'>{8}</td></tr>
//<tr><td style='width:25%;font-size:7.0pt;'>Issue Date:</td><td style='width:75%;font-size:7.0pt;padding-left:10px'>{9}</td></tr>
//    </table>", operation.MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/Orisaa-LOGO.gif")),
//                           MakeImageSrcData(HttpContext.Current.Server.MapPath(Convert.ToString(dt.Rows[i]["imagepath"]))),
//                           Convert.ToString(dt.Rows[i]["Name"]),
//                           Convert.ToString(dt.Rows[i]["Post"]),
//                           Convert.ToString(dt.Rows[i]["ContactNo"]),
//                           Convert.ToString(dt.Rows[i]["BloodGroup"]),  //5
//                           Convert.ToString(dt.Rows[i]["DOB"]),
//                           Convert.ToString(dt.Rows[i]["Address"]),
//                           Convert.ToString(dt.Rows[i]["Joining_Date"]),
//                           date
//               );



                sb.Append("<table border='0' cellSpacing='0' cellPadding='0' style='margin-top:10px;font-family:Book Antiqua;width:100%;background-image:url(" + MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/idcardbackground1.jpg")) + ");background-repeat: no-repeat;background-position:center;'>");
                sb.AppendFormat(@"
<tr><td style='width:30%;'><img style='width:80%;height:43px;' src='{10}'></td><td style='width:70%;'><img style='width:100%;height:43px;' src='{0}'></td></tr>
<tr><td colspan='2' align='center' style='width:25%;font-size:7.0pt;'>STAFF ID</td></tr>
<tr><td colspan='2' align='center'><img style='width:35%;height:70px;border:1px solid;' src='{1}'></td></tr>
<tr><td colspan='2' style='text-align:center;font-weight:bold;font-size:10.0pt;'>{2}</td></tr>
<tr><td colspan='2' style='text-align:center;font-weight:bold;font-size:10.0pt;'>{3}</td></tr>
<tr><td style='width:25%;font-size:7.0pt;margin-left:10px;'>Contact No:</td><td style='width:75%;font-size:7.0pt;padding-left:10px;'>{4}</td></tr>
<tr><td style='width:25%;font-size:7.0pt;'>Blood Grp:</td><td style='width:75%;font-size:7.0pt;padding-left:10px'>{5}</td></tr>
<tr><td style='width:25%;font-size:7.0pt;'>DOB:</td><td style='width:75%;font-size:7.0pt;padding-left:10px'>{6}</td></tr>
<tr><td style='width:25%;font-size:7.0pt;'>Address:</td><td style='width:75%;font-size:7.0pt;padding-left:10px'>{7}</td></tr>
<tr><td style='width:25%;font-size:7.0pt;'>Joing Date:</td><td style='width:75%;font-size:7.0pt;padding-left:10px'>{8}</td></tr>
<tr><td style='width:25%;font-size:7.0pt;'>Issue Date:</td><td style='width:75%;font-size:7.0pt;padding-left:10px'>{9}</td></tr>
    </table>", operation.MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/321.jpg")),
                           MakeImageSrcData(HttpContext.Current.Server.MapPath(Convert.ToString(dt.Rows[i]["imagepath"]))),
                           Convert.ToString(dt.Rows[i]["Name"]),
                           Convert.ToString(dt.Rows[i]["Post"]),
                           Convert.ToString(dt.Rows[i]["ContactNo"]),
                           Convert.ToString(dt.Rows[i]["BloodGroup"]),  //5
                           Convert.ToString(dt.Rows[i]["DOB"]),
                           Convert.ToString(dt.Rows[i]["Address"]),
                           Convert.ToString(dt.Rows[i]["Joining_Date"]),
                           date,
                           MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/OEC COLLEGE LOGO.jpg"))
               );


              
                sb.Append("</div>");
                if (dt.Rows.Count - 1 > i) 
                    sb.Append("<p style='page-break-after:always'>  </p>");
                
            }
            FileInfo ff1 = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/Admin/EmployeeIDCard.html"));
            if (ff1.Exists)
                ff1.Delete();


            using (StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/Admin/EmployeeIDCard.html"), false))
            {
                sw.Write(sb);
                sw.Close();
            }
                    
        }
        catch (Exception acc) 
        { 
        }


    }


    public static string MakeImageSrcData(string filename) 
    {
        if (Path.GetExtension(filename) != "")
        {
            FileStream fs = new FileStream(filename, FileMode.Open, FileAccess.Read);
            byte[] filebytes = new byte[fs.Length];
            fs.Read(filebytes, 0, Convert.ToInt32(fs.Length));//Path.GetExtension(filename).Split('.')[1] 
            return "data:image/jpg;base64," +
              Convert.ToBase64String(filebytes, Base64FormattingOptions.None);
        }
        else
        {
            return "";
        }
    }


}