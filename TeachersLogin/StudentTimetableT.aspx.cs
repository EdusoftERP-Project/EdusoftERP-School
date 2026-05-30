using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;
using System.Globalization;


public partial class TeachersLogin_StudentTimetable : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

    }


    [WebMethod]
    public static void GetPersonal()
    {
        string acadmicyear = Convert.ToString(HttpContext.Current.Session["acadmicyear"]);
        string studentcode = Convert.ToString(HttpContext.Current.Session["StudentCode"]);
        OperationClass oc = new OperationClass();
        try
        {
            string select = string.Format(@"select a.applicant_type, a.name + ' ' + a.father_name + ' ' + a.surname as 'name',b.batchcode
from tbladmissionfeemaster a,tblbatchmaster_new b where a.acadmic_year in 
(select top 1 acadmic_year from tbladmissionfeemaster where applicant_type='{0}') 
and a.acadmic_year=b.acadmic_year and a.applicant_type='{0}' and a.batch_id=b.batch_id", studentcode);
            DataTable dtpersonal = oc.GetTable4Command(select);

            string batchcode = Convert.ToString(dtpersonal.Rows[0]["batchcode"]);
            HttpContext.Current.Session["batchcode"] = batchcode;

        }
        catch (Exception ex)
        {

        }


    }
}