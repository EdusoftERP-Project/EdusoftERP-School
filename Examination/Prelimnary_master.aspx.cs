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

public partial class Master_Prelimnary_master : System.Web.UI.Page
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
            return;
        }
        if (!string.IsNullOrEmpty(myCookie.Values["UName"]))
        {
            string UName = myCookie["UName"].ToString();
            string AC = myCookie["AC"].ToString();

            string UI = myCookie["UI"].ToString();
            string Name = myCookie["Name"].ToString();
  
            string Year = myCookie["Year"].ToString();
            string Sname = myCookie["Sname"].ToString();
            string trust = myCookie["trust"].ToString();


            //Yes userId is found. Mission accomplished.
            HttpContext.Current.Session["UserName"] = UName;
            HttpContext.Current.Session["acadmicyear"] = AC;

            HttpContext.Current.Session["UserID"] = UI;
            HttpContext.Current.Session["Name"] = Name;

            HttpContext.Current.Session["Year"] = Year;
            HttpContext.Current.Session["Sname"] = Sname;
            HttpContext.Current.Session["trust"] = trust;
        }
    }

   

   
   
       [WebMethod]
    public static List<BusinessEntities> fnget_standard()
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();

        try
        {
            string abc = string.Format(@"select distinct tblcoursemaster.class_name,tblbatchmaster.seqence_no   from tblcoursemaster , tblbatchmaster where tblcoursemaster.acadmic_year={0}
and  tblcoursemaster.acadmic_year=tblbatchmaster.acadmic_year and  tblcoursemaster.class_name=tblbatchmaster.Batch_for
order by seqence_no", Convert.ToInt32(HttpContext.Current.Session["Year"]));
            DataTable dt = opration.GetTable4Command(abc);
            foreach (DataRow dr in dt.Rows)
            {
                BusinessEntities bussiness = new BusinessEntities();
              
                bussiness.Name = Convert.ToString(dr["class_name"]).ToUpper();
               


                ilist.Add(bussiness);




            }
        }
        catch (Exception rt)
        {

        }
        return ilist;
    }

       [WebMethod]
       public static List<BusinessEntities> fnget_standard_examheader()
        {
           List<BusinessEntities> ilist = new List<BusinessEntities>();
           OperationClass opration = new OperationClass();

           try
           {
               string abc = string.Format(@"
select distinct  b.Batch_for,b.seqence_no from tblcoursemaster  a , tblbatchmaster b  
where a.acadmic_year={0}
and a.acadmic_year=b.Acadmic_Year
and a.class_name=b.Batch_for
order by b.seqence_no", Convert.ToInt32(HttpContext.Current.Session["Year"]));
               DataTable dt = opration.GetTable4Command(abc);
               foreach (DataRow dr in dt.Rows)
               {
                   BusinessEntities bussiness = new BusinessEntities();

                   bussiness.Name = Convert.ToString(dr["Batch_for"]).ToUpper();



                   ilist.Add(bussiness);




               }
           }
           catch (Exception rt)
           {

           }
           return ilist;
       }
       [WebMethod]
       public static List<BusinessEntities> fngetSemster(string std, string from_year, string to_year)
       {
           List<BusinessEntities> ilist = new List<BusinessEntities>();
           OperationClass opration = new OperationClass();

           try
           {
               DataSet DS = new DataSet();
               Hashtable ht = new Hashtable();
               ht.Add("@class_name", std);
               ht.Add("@to_year", to_year);
               ht.Add("@from_year", from_year);

            bool is_procedure = true;
               
               DataTable dt  = opration.FetchDatatable("sp_get_sem_transfersubjectmaster", ht, is_procedure);

             
               foreach (DataRow dr in dt.Rows)
               {
                   BusinessEntities bussiness = new BusinessEntities();

                   bussiness.Name = Convert.ToString(dr["EXAM_NAME"]).ToUpper();
                   bussiness.ID = Convert.ToInt32(dr["sem"]);
                   bussiness.isbounced = Convert.ToInt32(dr["ispresent"]);

                   ilist.Add(bussiness);




               }
           }
           catch (Exception rt)
           {

           }
           return ilist;
       }
       [WebMethod]
       public static List<BusinessEntities> fngetSemster_evolutionhead(string std ,string from_year, string to_year)
       {
           List<BusinessEntities> ilist = new List<BusinessEntities>();
           OperationClass opration = new OperationClass();

           try
           {
               DataSet DS = new DataSet();
               Hashtable ht = new Hashtable();
               ht.Add("@class_name", std);
               ht.Add("@to_year", to_year);
               ht.Add("@from_year", from_year);

               bool is_procedure = true;

               DataTable dt = opration.FetchDatatable("sp_get_sem_transferevolutionhead", ht, is_procedure);


               foreach (DataRow dr in dt.Rows)
               {
                   BusinessEntities bussiness = new BusinessEntities();

                   bussiness.Name = Convert.ToString(dr["EXAM_NAME"]).ToUpper();
                   bussiness.ID = Convert.ToInt32(dr["sem"]);
                   bussiness.isbounced = Convert.ToInt32(dr["ispresent"]);

                   ilist.Add(bussiness);




               }
           }
           catch (Exception rt)
           {

           }
           return ilist;
       }
       [WebMethod]
      
       public static List<BusinessEntities> insert_subjectmaster(string std,int sem_from, int sem_to, string from_year, string to_year)
       {
           List<BusinessEntities> ilist = new List<BusinessEntities>();
           OperationClass opration = new OperationClass();

           try
           {
               DataSet DS = new DataSet();
               Hashtable ht = new Hashtable();
               ht.Add("@class_name", std);
               ht.Add("@from_sem", sem_from);
               ht.Add("@to_sem", sem_to);
               ht.Add("@to_year", to_year);
               ht.Add("@from_year", from_year);
               bool is_procedure = true;
               int count = opration.Insert("sp_transfersubjectmaster", ht, is_procedure);
                   BusinessEntities bussiness = new BusinessEntities();                 
                   bussiness.ID = Convert.ToInt32(count);               
                   ilist.Add(bussiness);




           }
           catch (Exception rt)
           {

           }
           return ilist;
       }
       [WebMethod]

       public static List<BusinessEntities> insert_evolutionhead(string std, int sem_from, int sem_to, string from_year, string to_year)
       {
           List<BusinessEntities> ilist = new List<BusinessEntities>();
           OperationClass opration = new OperationClass();

           try
           {
               DataSet DS = new DataSet();
               Hashtable ht = new Hashtable();
               ht.Add("@class_name", std);
               ht.Add("@from_sem", sem_from);
               ht.Add("@to_sem", sem_to);
               ht.Add("@to_year", to_year);
               ht.Add("@from_year", from_year);
               bool is_procedure = true;
               int count = opration.Insert("sp_transfer_evolutionhead_sem_to_sem", ht, is_procedure);
               BusinessEntities bussiness = new BusinessEntities();
               bussiness.ID = Convert.ToInt32(count);
               ilist.Add(bussiness);




           }
           catch (Exception rt)
           {

           }
           return ilist;
       }
       [WebMethod]
       public static List<BusinessEntities> fnget_sem_forselection()
       {
           List<BusinessEntities> ilist = new List<BusinessEntities>();
           OperationClass opration = new OperationClass();
           string strResult = string.Empty;

           try
           {
               string abc = string.Format(@"select EXAM_ID	,EXAM_NAME,IS_SELECT from TBL_EXAM_MASTER  ", Convert.ToInt32(HttpContext.Current.Session["Year"]));
               DataTable dt = opration.GetTable4Command(abc);
               int ColumnNo = dt.Columns.Count;
               BusinessEntities bussiness = new BusinessEntities();
               strResult += " <table id='suject_list_grade' class='table table-condensed table-bordered data-table' align='center' style='width:60%; font-family:Book Antiqua'>";
            
               strResult += ("<TR   align='center'>");
               strResult += ("<Td  align='center'>");
               strResult += ("<B>EXAM ");

               strResult += ("</B>");
               strResult += ("</Td>");
               strResult += ("<Td  style='width:10px;' align='center'>  SELECT FOR DISPLAY");

               strResult += ("</Td>");
               strResult += ("</TR>");


               string checks="";
              
               foreach (DataRow row in dt.Rows)
               {
                 strResult += ("<TR>");
                 strResult += ("<Td style='width:20px;'>  ");
                 strResult += (row["EXAM_NAME"]).ToString();
                 strResult += ("</Td>");
                 checks = row["IS_SELECT"].ToString() == "1" ? "checked" : " ";
                 strResult += ("<Td  style='width:10px;' align='center'>");
                 strResult += ("<input name='checkbox_semforselection' type='checkbox'  " + checks + "   value='" + (row["EXAM_ID"]).ToString() + "' >");
                 strResult += ("</Td>");
                 strResult += ("</TR>");

                  
                   
                  


               } 
               
               strResult += ("<TR>");
            
            strResult += ("<Td  style='width:10px;' align='center' colspan='3'>");
            strResult += ("<a href='#' onclick=fninsert_test_header() class='btn btn-info btn-xs'><b>SUBMIT</b>&emsp;<span class='glyphicon glyphicon-edit'></span></a> ");

            strResult += ("</Td>");
            strResult += ("</TR>");
               strResult += " </table>";



               bussiness.Name = strResult;
               ilist.Add(bussiness);
               return ilist;




           }
           catch (Exception rt)
           {

           }

           return ilist;
       }



    [WebMethod]
    public static string inserttestheader(string subject_code_grade)
    {

        OperationClass opration = new OperationClass();
        string maxgroupno = "0";
        string update = "";
        string strResult = "";

        if (!string.IsNullOrEmpty(subject_code_grade))
        {
            update = string.Format(@"update TBL_EXAM_MASTER set IS_SELECT=0 ");
            strResult = opration.ExecuteScalar4Command(update);
            update = string.Format(@"update TBL_EXAM_MASTER set IS_SELECT=1 where EXAM_ID in ({0}) ", subject_code_grade);
            strResult = opration.ExecuteScalar4Command(update);
        }
        else
        {
            update = string.Format(@"update TBL_EXAM_MASTER set IS_SELECT=0  ");
            strResult = opration.ExecuteScalar4Command(update);

        }


        return "100";
    }
}