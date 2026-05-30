using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;
using System.Globalization;
using System.Windows.Forms;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Threading;
using System.Web;
using System.Web.Services;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;
using System.Text;
using System.IO;
using System.Data;
using System.Data.SqlClient;

public partial class ParentsLogin_Coursevideo : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
    
        if (Session["StudentCode"] == null)
        {
            Response.Redirect("~/frmlogin.aspx", false);
            return;
        }
        if (Session["Acadmicyear"] == null)
        {
            Response.Redirect("~/frmlogin.aspx", false);
            return;
        }
        HttpContext.Current.Session["StudentCode"] = Session["StudentCode"];
    }


    [WebMethod]
    public static List<BusinessEntities> existholydetail(string ID)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();
        try
        {
            string BatchID = operation.ExecuteScalar4Command(string.Format(@" select distinct b.Batch_Code from tblstudentmaster a,tbladmissionfeemaster b
  where  convert(varchar,a.student_Code)=applicant_type and b.Acadmic_year={0} and Applicant_type='{1}'", HttpContext.Current.Session["Year"], HttpContext.Current.Session["StudentCode"]));
            string ClassID = operation.ExecuteScalar4Command(string.Format(@" select distinct b.Class_Name from tblstudentmaster a,tbladmissionfeemaster b
  where  convert(varchar,a.student_Code)=applicant_type and b.Acadmic_year={0} and Applicant_type='{1}'", HttpContext.Current.Session["Year"], HttpContext.Current.Session["StudentCode"]));

            string sql = "";
            if (ID == "0")
            {
                sql = string.Format(@"select  * from dbo.tblFiles where batch='{0}' and classname='{1}'", BatchID, ClassID);

            }
            else
            {
                sql = string.Format(@"select  * from dbo.tblFiles where batch='{0}' and classname='{1}'", BatchID, ClassID);

            }
            DataTable dt = operation.GetTable4Command(sql);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();
                    bussiness.Stream = Convert.ToString(row["id"]);
                    bussiness.BatchFor = Convert.ToString(row["Name"]);
                    bussiness.ClassFor = Convert.ToString(row["ContentType"]);
                    bussiness.ClassGroup = Convert.ToString(row["data"]);
                    bussiness.Unifomrsize = Convert.ToString(row["batch"]);
                    bussiness.size = Convert.ToString(row["classname"]);
                    bussiness.Name = Convert.ToString(row["book_name"]);

                    ilist.Add(bussiness);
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
    public static List<BusinessEntities> existholydetail11111111(string ID)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();
     
            ParentsLogin_Coursevideo sdsds = new ParentsLogin_Coursevideo();

            sdsds.NormalExcelFileCurrencyDetails(ID);
       
        return ilist;
    }


    private void NormalExcelFileCurrencyDetails(string ID)
    {
       
            HttpContext context = HttpContext.Current;
            int id = int.Parse(ID);
            byte[] bytes;
            string fileName, contentType;
            string constr = ConfigurationManager.ConnectionStrings["SqlCon"].ConnectionString;
            using (SqlConnection con = new SqlConnection(constr))
            {
                using (SqlCommand cmd = new SqlCommand())
                {
                    cmd.CommandText = "select Name, Data, ContentType from tblFiles where Id=@Id";
                    cmd.Parameters.AddWithValue("@Id", id);
                    cmd.Connection = con;
                    con.Open();
                    using (SqlDataReader sdr = cmd.ExecuteReader())
                    {
                        sdr.Read();
                        bytes = (byte[])sdr["Data"];
                        contentType = sdr["ContentType"].ToString();
                        fileName = sdr["Name"].ToString();
                    }
                    con.Close();
                }
            }
            //ShowDocument(fileName, bytes);
          //context.Response.Clear();
          //context.Response.Buffer = true;
          //context.Response.Charset = "";
          //context.Response.Cache.SetCacheability(HttpCacheability.NoCache);
          //context.Response.ContentType = contentType;
          //context.Response.AppendHeader("Content-Disposition", "attachment; filename=" + fileName);
          //context.Response.BinaryWrite(bytes);
          //context.Response.Flush();
          //context.Response.End();


            context.Response.AddHeader("Cache-Control", "no-cache, must-revalidate, post-check=0, pre-check=0");
            context.Response.AddHeader("Pragma", "no-cache");
            context.Response.AddHeader("Content-Description", "File Download");
            context.Response.AddHeader("Content-Type", "application/force-download");
            context.Response.AddHeader("Content-Transfer-Encoding", "binary\n");
            context.Response.ContentType = contentType;
            context.Response.AddHeader("Content-Disposition", "attachment;filename=" + fileName);
            context.Response.BinaryWrite(bytes);
            context.Response.End();


     
       
    }
 
   
    //private void ShowDocument(string fileName, byte[] fileContent)
    //{
    //    HttpContext context = HttpContext.Current;
    //    Response.Clear();
    //    Response.ContentType = "application/oc-stream";
    //    //Response.ContentType = "application/msword";
    //    //you also can write this, if the client install pdf plug-in then the pdf file will be displayed online
    //    //Response.ContentType = "application/pdf";


    //    Response.AddHeader("Content-Disposition", "attachement;filename=" + HttpUtility.UrlEncode(fileName));
    //    //   
    //    Response.AddHeader("Content-Length", fileSize.ToString());
    //    //Response.OutputStream.Write(buffer, 0, (int)buffer.Length);

    //    Response.BinaryWrite(buffer);
    //    Response.Flush();
    //    Response.Close();



    //}
}