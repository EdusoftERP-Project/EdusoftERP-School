using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Web.Services;
using System.ServiceModel;
using System.Data;

public partial class ParentsLogin_PhotoAndDocument : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["StudentCode"] == null)
        {
            Response.Redirect("~/frmlogin.aspx", false);
        }
        if (Session["Acadmicyear"] == null)
        {
            Response.Redirect("~frmlogin.aspx", false);
        }

    }

    [WebMethod]
    public static List<BusinessEntities> getPhoto()
    {

        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();
        DataTable dt = new DataTable();
        
        try
        {
            string Receipt = Convert.ToString(HttpContext.Current.Session["Receipt_No"]);
            string AcadmicCode = Convert.ToString(HttpContext.Current.Session["Year"]);


            string getresult = string.Format(@"select  Receipt_No,imagepath,BirthCertificate,LeavingCertificate,AdmissionForm,AddressProofPhoto,AadharCardPhoto,imagepathF,imagepathM 
                                            from tbladmissionfeemaster a, tblstudentmaster b where Receipt_No={0} and a.Acadmic_Year={1} and a.Applicant_type=b.Student_Code", Receipt, AcadmicCode);
                                  dt = operation.GetTable4Command(getresult);
                                  if (dt.Rows.Count > 0)
                                  {
                                      foreach(DataRow row in dt.Rows)
                                      {
                                      BusinessEntities business = new BusinessEntities();
                                      business.Imagepath = Convert.ToString(row["imagepath"]);
                                      business.ColAddress = Convert.ToString(row["AdmissionForm"]); 
                                      business.ImagepathF = Convert.ToString(row["imagepathF"]);
                                      business.ImagepathM = Convert.ToString(row["imagepathM"]);
                                      business.LeaveDate = Convert.ToString(row["LeavingCertificate"]);
                                      //business.EmailAddress = Convert.ToString(row["LeavingCertificate"]);
                                      business.BirthDate = Convert.ToString(row["BirthCertificate"]);
                                      business.Address = Convert.ToString(row["AddressProofPhoto"]);
                                      business.AgencyName = Convert.ToString(row["AadharCardPhoto"]);
                                      ilist.Add(business);
                                      }
                                  }

        }
        catch (Exception)
        {
        }
        return ilist;
    }
}