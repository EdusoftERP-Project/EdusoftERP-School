<%@ WebHandler Language="C#" Class="ApplicantDetailsHandler" %>

using System;
using System.Web;
using System.IO;

public class ApplicantDetailsHandler : IHttpHandler, System.Web.SessionState.IRequiresSessionState {
    
//    public void ProcessRequest (HttpContext context) {
//        context.Response.ContentType = "text/plain";
//        string strResponse = "error";
//        try
//        {

//            string Dname = context.Server.MapPath("..\\Uploads\\"); //+ context.Session["UserName"].ToString().Trim();
//            if (!Directory.Exists(Dname))
//            {
//                Directory.CreateDirectory(Dname);
//            }
//            string strFileName = Path.GetFileName(context.Request.Files[0].FileName);//IMG_0004.jpg
//            string strExtension = Path.GetExtension(context.Request.Files[0].FileName).ToLower();
//            string strSaveLocation = Dname + "\\" + strFileName;
//            context.Request.Files[0].SaveAs(strSaveLocation);   

           
//            strResponse = "success";
//        }
//        catch
//        {

//        }

//        context.Response.ContentType = "text/plain";
//        context.Response.Write(strResponse);
//    }
 
//    public bool IsReusable {
//        get {
//            return false;
//        }
//    }

//}



    public void ProcessRequest(HttpContext context)
    {
        string Result = "Error";
        if (context.Request.Files.Count > 0)
        {
            HttpFileCollection httpfile = context.Request.Files;
            for (int i = 0; i < httpfile.Count; i++)
            {
                
                

               string stuid=(string) HttpContext.Current.Session["StudentID"];
               string stuname = (string)HttpContext.Current.Session["Studentname"];
               string contact = (string)HttpContext.Current.Session["Mobile"];


                string Dname = context.Server.MapPath("..\\Uploads\\"); //+ context.Session["UserName"].ToString().Trim();
                string strFileName = stuid + stuname + contact + System.DateTime.Now.ToString("ddMMyyhhmmss") + Path.GetFileName(context.Request.Files[i].FileName);
                string strExtension = Path.GetExtension(context.Request.Files[i].FileName).ToLower();
                string strSaveLocation = Dname + "\\" + strFileName;
             
                
                if (System.IO.File.Exists(strSaveLocation))
                {
                    Result = "Error";
                }
                else
                {
                    context.Request.Files[i].SaveAs(strSaveLocation);
                }


                Result = strFileName;
            }
        }

        context.Response.ContentType = "text/plain";
        context.Response.Write(Result);
    }



   
    public bool IsReusable
    {
        get
        {
            return false;
        }
    }

}