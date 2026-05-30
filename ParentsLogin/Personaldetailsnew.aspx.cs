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
using System.Text;
using System.IO;
using System.Globalization;
using iTextSharp.text;
using iTextSharp.text.pdf;
using iTextSharp.text.html;
using iTextSharp.text.html.simpleparser;
public partial class ParentsLogin_Personaldetailsnew : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        //if (Session["StudentCode"] == null)
        //{
        //    Response.Redirect("~/frmlogin.aspx", false);
        //    return;
        //}
        //if (Session["Acadmicyear"] == null)
        //{
        //    Response.Redirect("~/frmlogin.aspx", false);
        //    return;
        //}
        HttpCookie motiCookie = Request.Cookies["myCookie"];
        if (motiCookie == null)
        {
            Response.Redirect("~/frmlogin.aspx", false);
        }
        else
        {
            string motiName = motiCookie["Studentname"].ToString();
            string AC = motiCookie["AC"].ToString();

            string moticode = motiCookie["StudentCode"].ToString();
            string moticlass = motiCookie["class"].ToString();
            string motibatch = motiCookie["batch"].ToString();
            string Year = motiCookie["Year"].ToString();
            string Sname = motiCookie["Sname"].ToString();
            string trust = motiCookie["trust"].ToString();

            //Yes userId is found. Mission accomplished.
            HttpContext.Current.Session["Studentname"] = motiName;
            HttpContext.Current.Session["acadmicyear"] = AC;

            HttpContext.Current.Session["StudentCode"] = moticode;
            HttpContext.Current.Session["class"] = moticlass;
            HttpContext.Current.Session["batch"] = motibatch;
            HttpContext.Current.Session["Year"] = Year;
            HttpContext.Current.Session["Sname"] = Sname;
            HttpContext.Current.Session["trust"] = trust;
        }
    }
    protected void Button1_Click(object sender, EventArgs e)
    {
        DataTable dtIncome = new DataTable();
        DataTable dtExpence = new DataTable();

        dtIncome = (DataTable)HttpContext.Current.Session["FeeDetails1"];
        dtExpence = (DataTable)HttpContext.Current.Session["AdditionalFeeDetails1"];

        Double dtIncomevalue = 0;
        Double dtExpencevalue = 0;
        OperationClass operation = new OperationClass();
        for (int i = 0; i < dtIncome.Rows.Count; i++)
        {
            dtIncomevalue = dtIncomevalue + Convert.ToDouble(dtIncome.Rows[i]["ReceivedAmount"]);
        }
        for (int i = 0; i < dtExpence.Rows.Count; i++)
        {
            dtExpencevalue = dtExpencevalue + Convert.ToDouble(dtExpence.Rows[i]["ReceivedAmount"]);
        }
        DataRow dr = dtIncome.NewRow();
        dr["SrNo"] = "";
        dr["TotalAmount"] = "Total Fees";
        dr["ReceivedAmount"] = dtIncomevalue;
        dr["Date"] = "";
        dr["ReceiptNo"] = "";
        dr["Type"] = "";
        dr["Month"] = "";
        dr["Balance"] = "";
        dtIncome.Rows.Add(dr);


        DataRow dr1 = dtExpence.NewRow();
        dr1["SrNo"] = "Total Fees";
        dr1["ReceivedAmount"] = dtExpencevalue;
        dr1["Date"] = "";
        dr1["ReceiptNo"] = "";
        dr1["Type"] = "";
        dtExpence.Rows.Add(dr1);
        //HttpContext.Current.Session["dtIncomess"] = dtIncome;
        //HttpContext.Current.Session["dtExpencess"] = dtExpence;
        //double val1 =dtIncomevalue;
        //HttpContext.Current.Session["dtIncomevalue"] = val1;
        //double val11 = dtExpencevalue;
        //HttpContext.Current.Session["dtExpencevalue"] = val11;
        try
        {
            GridView GridView1 = new GridView();
            GridView1.AllowPaging = false;
            GridView1.DataSource = dtIncome;
            GridView1.CellPadding = 5;
            GridView1.DataBind();

            GridView GridView2 = new GridView();
            GridView2.AllowPaging = false;
            GridView2.DataSource = dtExpence;
            GridView2.CellPadding = 5;
            GridView2.DataBind();
            Response.ContentType = "application/pdf ";
            Response.AddHeader("content-disposition",
                "attachment;filename=AllFeeDetails.pdf");
            Response.Cache.SetCacheability(HttpCacheability.NoCache);
            StringWriter sw = new StringWriter();

            DataTable dt = operation.GetTable4Command("select upper(OrgName) OrgName,Address,Trust from tblorgmaster");


            sw.WriteLine("<Table border='0' cellSpacing='0' cellPadding='0' style='font-size:medium; font-family:Calibri; width:100%; background:white;'>");
            sw.WriteLine("<tr>");
            sw.WriteLine("<Td style='text-align:center;'><span style='font-size:14px; font-weight:bold; font-family:algerian;'>" + dt.Rows[0]["Trust"] + "</span><br/><span style='font-size:18px; font-family:arial;'>" + dt.Rows[0]["OrgName"] + "</span></td>");
            sw.WriteLine("<Tr><Td align='center' >" + dt.Rows[0]["Address"] + "</Td></Tr>");
            sw.WriteLine("</Td></Tr></TABLE>");
            sw.WriteLine("<br/><br/>");
            sw.WriteLine("<table style='font-size:medium; font-weight:500; font-style:times new roman;' ><tr><td colspan='2' style='height:20px;'></td></tr>");
            sw.WriteLine("<tr><td>");
            sw.WriteLine("NAME : " + HttpContext.Current.Session["StudentName"]);
            sw.WriteLine("</td><td>");
            sw.WriteLine("STUDENT CODE : " + HttpContext.Current.Session["StudentCode"]);
            sw.WriteLine("</td></tr>");
            sw.WriteLine("<tr><td>");
            sw.WriteLine("STD : " + HttpContext.Current.Session["Standard"]);
            sw.WriteLine("</td><td>");
            sw.WriteLine("ROLLNO : " + HttpContext.Current.Session["RollNo"]);
            sw.WriteLine("</td></tr>");
            sw.WriteLine("<tr><td>ACADMIC YEAR : " + HttpContext.Current.Session["Acadmicyear"]);
            sw.WriteLine("</td><td>Date:" + System.DateTime.Today.ToShortDateString());
            sw.WriteLine("</td></tr>");
            sw.WriteLine("</Table>");
            sw.WriteLine("<table border='0'><tr><td colspan='2'><b>FEE DETAILS : </b></td></tr>");

            sw.WriteLine("<tr><td colspan='2'>");

            HtmlTextWriter hw = new HtmlTextWriter(sw);
            GridView1.RenderControl(hw);
            sw.WriteLine("</td></tr>");
            sw.WriteLine("<tr><td colspan='2'><blockquote>    </blockquote></td></tr>");
            if (dtExpence.Rows.Count < 0)
            {
                sw.WriteLine("<tr><td colspan='2'><b>ADDITIONAL FEE DETAILS : </b></td></tr>");

                //sw.WriteLine("<b></b>");
                sw.WriteLine("<tr><td colspan='2'>");
                GridView2.RenderControl(hw);
                sw.WriteLine("</td></tr>");
            }
            else if (dtExpence.Rows.Count > 1)
            {
                sw.WriteLine("<tr><td colspan='2'><b>ADDITIONAL FEE DETAILS : </b></td></tr>");

                //sw.WriteLine("<b></b>");
                sw.WriteLine("<tr><td colspan='2'>");
                GridView2.RenderControl(hw);
                sw.WriteLine("</td></tr>");
            }
            sw.WriteLine("</table>");
            sw.WriteLine("<br/><br/>");
            sw.WriteLine("<table ><tr><td><b></b></td><td></td><td><b></b></td><td><b></b></td></tr>");
            sw.WriteLine("<tr><td colspan='4'>");
            sw.WriteLine("* FEE TYPES");
            sw.WriteLine("</td></tr>");
            sw.WriteLine("<tr>");
            sw.WriteLine("<td>AF : Admission Fee </td>");
            sw.WriteLine("<td>ITF : IT Lab Fees </td>");
            sw.WriteLine("<td>TRF : Term Fees </td>");
            sw.WriteLine("<td>OF : Other Fees </td>");
            sw.WriteLine("<tr>");
            sw.WriteLine("<tr>");
            sw.WriteLine("<td>UF : Uniform Fees </td>");
            sw.WriteLine("<td>BKF : Book Fees </td>");
            sw.WriteLine("<td>ADF : Additional Fees </td>");
            sw.WriteLine("<td>TF : Transfer Fees </td>");
            sw.WriteLine("<tr>");
            sw.WriteLine("<tr>");
            sw.WriteLine("<td>TUF : Tution Fees </td>");
            sw.WriteLine("<td>DF : Dance Fees </td>");
            sw.WriteLine("<td>BF : Bus Fees </td>");
            sw.WriteLine("<td>IF : Installment Fees </td>");
            sw.WriteLine("<tr>");
            sw.WriteLine("<tr>");
            sw.WriteLine("<td>Cheque Bounce Fees : 500 </td>");
            sw.WriteLine("<td>EF : Exam Fees</td>");
            sw.WriteLine("<td></td>");
            sw.WriteLine("<td></td>");
            sw.WriteLine("<tr>");

            sw.WriteLine("</Table>");
            StringReader sr = new StringReader(sw.ToString());
            Document pdfDoc = new Document(PageSize.A4, 10f, 10f, 10f, 0f);
            HTMLWorker htmlparser = new HTMLWorker(pdfDoc);
            PdfWriter.GetInstance(pdfDoc, Response.OutputStream);
            pdfDoc.Open();
            htmlparser.Parse(sr);
            pdfDoc.Close();
            Response.Write(pdfDoc);

            Response.End();
        }
        catch (Exception ex)
        {

        }
    }
    [WebMethod]
    public static List<BusinessEntities> PersonalDetails()
    {

        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass oc = new OperationClass();
        try
        {
            string Receipt = Convert.ToString(HttpContext.Current.Session["Receipt_No"]);
            string AcadmicCode = Convert.ToString(HttpContext.Current.Session["Year"]);
            string studentCode = Convert.ToString(HttpContext.Current.Session["StudentCode"]);
            string select = @"  select distinct applicant_type 'Student Code', isnull(b.Roll_Number,0) RN,a.logincode,a.Uid,a.Religion, isnull(a.gr_Number,'') 'GR',
b.Form_Number 'Form Number', upper(b.Name) as 'Name',upper(b.SurName) as 'SurName',
upper(isnull(Res_Address,' ')) 'Res Address', upper(isnull(Per_Address,' ')) 'Per Address',ISNULL(Blood_Group,'') Blood_Group,ISNULL(Email_Address,'') Email_Address,b.AdmissionForm,b.LeavingCertificate,b.BirthCertificate,b.imagepath,a.imagepathF,a.imagepathM,b.AddressProofPhoto,b.AadharCardPhoto,
upper(isnull(Caste,'')) Caste,upper(isnull(Sub_Caste,'')) 'Sub Caste',
 convert(varchar,Birth_date,103) 'Birth Date',convert(varchar,Admission_Date,106) Admission_Date,Applicant_type,
 b.division,upper(isnull(Birth_Place,' ')) 'Birth Place',
  upper(Gender) Gender,isnull(Father_Mobile_number,0) 'Father Mobile',
  isnull(Self_Moblie_Number,0) 'Self Mobile',isnull(Mother_Mobile_Number,0) 'Mother Mobile',
  upper(isnull(a.Father_Name,'')) 'Father Name',upper(isnull(a.Mother_Name,'')) 'Mother Name', 
  Mother_Tounge 'Mother Tongue',isnull(AadharCard,0) AadharCard,isnull(Height,'') Height,
  isnull(Weight,'') Weight, b.Receipt_No 'Receipt No' ,c.acadmicyear 'Acadmic Year' ,Roman_Keyword 'Std',a.Uid,a.HandicapId
  from tblstudentmaster a,tbladmissionfeemaster b ,tblcompanymaster c,tblclassmaster d
  where Convert(varchar,student_code)=applicant_type 
  and b.acadmic_year=c.companyCode 
  and d.acadmic_year=b.acadmic_year and  b.batch_code=d.BatchCode and b.class_name=d.class_name and applicant_type!='new' and b.applicant_type=" + studentCode + "";
            

            DataTable dtpersonal = oc.GetTable4Command(select);
            DataSet ds = new DataSet();
            ds = new PersonalDetails();
            if (dtpersonal.Rows.Count > 0)
            {
                HttpContext.Current.Session["dt"] = dtpersonal;
                foreach (DataRow rows in dtpersonal.Rows)
                {
                    BusinessEntities business = new BusinessEntities();
                    business.LeaveReason = Convert.ToString(rows["logincode"]);
                    business.Uid = Convert.ToString(rows["Uid"]) == "NULL" ? "-" : Convert.ToString(rows["Uid"]) == "null" ? "-" : Convert.ToString(rows["Uid"]) == "0" ? "-" : Convert.ToString(rows["Uid"]) == "" ? "-" : Convert.ToString(rows["Uid"]) == "0" ? "-" : Convert.ToString(rows["Uid"]);
                    business.HandicapId = Convert.ToString(rows["Religion"]) == "NULL" ? "-" : Convert.ToString(rows["Religion"]) == "null" ? "-" : Convert.ToString(rows["Religion"]) == " " ? "-" : Convert.ToString(rows["Religion"]);
                    business.ReceiptNo = Convert.ToInt32(rows["Receipt No"]);
                    business.RollNumber = Convert.ToInt32(rows["RN"]);
                    business.GRNumber = Convert.ToString(rows["GR"]);
                    business.StudentCode = Convert.ToString(rows["Student Code"]);
                    business.Name = Convert.ToString(rows["Name"]);
                    business.FormNumber = Convert.ToString(rows["Form Number"]);
                    business.LocalAddress = Convert.ToString(rows["Res Address"]) == "null" ? "-" : Convert.ToString(rows["Res Address"]) == "NULL" ? "-" : Convert.ToString(rows["Res Address"]) == " " ? "-" : Convert.ToString(rows["Res Address"]);
                    business.Address = Convert.ToString(rows["Per Address"]) == "null" ? "-" : Convert.ToString(rows["Per Address"]) == "NULL" ? "-" : Convert.ToString(rows["Per Address"]) == " " ? "-" : Convert.ToString(rows["Per Address"]);
                    business.Caste = Convert.ToString(rows["Caste"]) == "null" ? "-" : Convert.ToString(rows["Caste"]) == "NULL" ? "-" : Convert.ToString(rows["Caste"]) == " " ? "-" : Convert.ToString(rows["Caste"]).ToUpper();
                    business.SubCaste = Convert.ToString(rows["Sub Caste"]) == "null" ? "-" : Convert.ToString(rows["Sub Caste"]) == "NULL" ? "-" : Convert.ToString(rows["Sub Caste"]) == " " ? "-" : Convert.ToString(rows["Sub Caste"]).ToUpper();
                    business.BirthDate = Convert.ToString(rows["Birth Date"]) == "null" ? "-" : Convert.ToString(rows["Birth Date"]) == "NULL" ? "-" : Convert.ToString(rows["Birth Date"]) == " " ? "-" : Convert.ToString(rows["Birth Date"]);
                    business.BirthPlace = Convert.ToString(rows["Birth Place"]) == "NULL" ? "-" : Convert.ToString(rows["Birth Place"]) == "null" ? "-" : Convert.ToString(rows["Birth Place"]) == "0" ? "-" : Convert.ToString(rows["Birth Place"]) == " " ? "-" : Convert.ToString(rows["Birth Place"]).ToUpper();
                    business.Gender = Convert.ToString(rows["Gender"]);
                    business.FatherName = Convert.ToString(rows["Father Name"]).ToLower() == "null" ? "-" : Convert.ToString(rows["Father Name"]).ToLower() == "NULL" ? "-" : Convert.ToString(rows["Father Name"]).ToLower() == "0" ? "-" : Convert.ToString(rows["Father Name"]).ToLower() == " " ? "-" : Convert.ToString(rows["Father Name"]).ToUpper();
                    business.MotherName = Convert.ToString(rows["Mother Name"]).ToLower() == "null" ? "-" : Convert.ToString(rows["Mother Name"]).ToLower() == "NULL" ? "-" : Convert.ToString(rows["Mother Name"]).ToLower() == "0" ? "-" : Convert.ToString(rows["Mother Name"]).ToLower() == " " ? "-" : Convert.ToString(rows["Mother Name"]).ToUpper();
                    business.MotherTongue = Convert.ToString(rows["Mother Tongue"]) == "null" ? "-" : Convert.ToString(rows["Mother Tongue"]) == "NULL" ? "-" : Convert.ToString(rows["Mother Tongue"]) == "0" ? "-" : Convert.ToString(rows["Mother Tongue"]) == " " ? "-" : Convert.ToString(rows["Mother Tongue"]).ToUpper();
                    //business.FatherMobile = Convert.ToString(rows["Father Mobile"]).ToLower() == "null" ? "-" : Convert.ToString(rows["Father Mobile"]) == "0" ? "-" : Convert.ToString(rows["Father Mobile"]);
                    business.FatherMobile = Convert.ToString(rows["Self Mobile"]).ToLower() == "null" ? "-" : Convert.ToString(rows["Self Mobile"]) == "0" ? "-" : Convert.ToString(rows["Self Mobile"]);
                    business.MotherMobile = Convert.ToString(rows["Mother Mobile"]).ToLower() == "null" ? "-" : Convert.ToString(rows["Mother Mobile"]) == "0" ? "-" : Convert.ToString(rows["Mother Mobile"]);
                    business.SelfMobile = Convert.ToString(rows["Self Mobile"]) == "NULL" ? "-" : Convert.ToString(rows["Self Mobile"]) == "0" ? "-" : Convert.ToString(rows["Self Mobile"]);
                    business.Height = Convert.ToString(rows["Height"]) == "NULL" ? "-" : Convert.ToString(rows["Height"]) == "null" ? "-" : Convert.ToString(rows["Height"]) == "0" ? "-" : Convert.ToString(rows["Height"]) == " " ? "-" : Convert.ToString(rows["Height"]);
                    business.Weight = Convert.ToString(rows["Weight"]) == "NULL" ? "-" : Convert.ToString(rows["Weight"]) == "null" ? "-" : Convert.ToString(rows["Weight"]) == "0" ? "-" : Convert.ToString(rows["Weight"]) == " " ? "-" : Convert.ToString(rows["Weight"]) == "0" ? "-" : Convert.ToString(rows["Weight"]);
                    business.Remark1 = Convert.ToString(rows["AadharCard"]) == "NULL" ? "-" : Convert.ToString(rows["AadharCard"]) == "null" ? "-" : Convert.ToString(rows["AadharCard"]) == "0" ? "-" : Convert.ToString(rows["AadharCard"]) == "" ? "-" : Convert.ToString(rows["AadharCard"]); ;
                    business.strClass = Convert.ToString(rows["division"]) == "" ? Convert.ToString(rows["std"]) : Convert.ToString(rows["std"]).ToUpper() + "/" + Convert.ToString(rows["division"]).ToUpper();
                    business.Acadmicyear = Convert.ToString(rows["Acadmic Year"]);
                    business.SurName = Convert.ToString(rows["SurName"]);
                    business.Imagepath = Convert.ToString(rows["Imagepath"]==DBNull.Value ? "../Images/Student/NoPhoto.jpg" : rows["Imagepath"]);

                    business.Email = Convert.ToString(rows["Email_Address"]) == "NULL" ? "-" : Convert.ToString(rows["Email_Address"]) == "null" ? "-" : Convert.ToString(rows["Email_Address"]) == "0" ? "-" : Convert.ToString(rows["Email_Address"]) == "" ? "-" : Convert.ToString(rows["Email_Address"]) == "0" ? "-" : Convert.ToString(rows["Email_Address"]);
                    business.BloodGroup = Convert.ToString(rows["Blood_Group"]) == "NULL" ? "-" : Convert.ToString(rows["Blood_Group"]) == "null" ? "-" : Convert.ToString(rows["Blood_Group"]) == "0" ? "-" : Convert.ToString(rows["Blood_Group"]) == " " ? "-" : Convert.ToString(rows["Blood_Group"]) == "0" ? "-" : Convert.ToString(rows["Blood_Group"].ToString().ToUpper() == "SELECT" ? "-" : Convert.ToString(rows["Blood_Group"]));
                    business.StudentCode = Convert.ToString(rows["Applicant_type"]) == "NULL" ? "-" : Convert.ToString(rows["Applicant_type"]) == "null" ? "-" : Convert.ToString(rows["Applicant_type"]) == "0" ? "-" : Convert.ToString(rows["Applicant_type"]) == " " ? "-" : Convert.ToString(rows["Applicant_type"]) == "0" ? "-" : Convert.ToString(rows["Applicant_type"]);
                    business.Date = Convert.ToString(rows["Admission_Date"]) == "NULL" ? "-" : Convert.ToString(rows["Admission_Date"]) == "null" ? "-" : Convert.ToString(rows["Admission_Date"]) == "0" ? "-" : Convert.ToString(rows["Admission_Date"]) == " " ? "-" : Convert.ToString(rows["Admission_Date"]) == "0" ? "-" : Convert.ToString(rows["Admission_Date"]);

                    ilist.Add(business);
                    DataRow dr1 = ds.Tables["PersonalDetails"].NewRow();
                    dr1["Standard"] = Convert.ToString(rows["division"]) == "" ? Convert.ToString(rows["std"]) : Convert.ToString(rows["std"]).ToUpper() + "/" + Convert.ToString(rows["division"]).ToUpper(); ;
                    dr1["RollNumber"] = Convert.ToInt32(rows["RN"]);
                    dr1["GrNo"] = Convert.ToString(rows["GR"]);
                    dr1["FormNo"] = Convert.ToString(rows["Form Number"]);
                    dr1["StudentName"] = Convert.ToString(rows["Name"]);
                    dr1["SelfMobileNo"] = Convert.ToString(rows["Self Mobile"]) == "NULL" ? " " : Convert.ToString(rows["Self Mobile"]) == "0" ? " " : Convert.ToString(rows["Self Mobile"]);
                    dr1["FatherName"] = Convert.ToString(rows["Father Name"]).ToLower() == "null" ? "" : Convert.ToString(rows["Father Name"]);
                    dr1["FatherMobileNo"] = Convert.ToString(rows["Father Mobile"]).ToLower() == "null" ? " " : Convert.ToString(rows["Father Mobile"]) == "0" ? " " : Convert.ToString(rows["Father Mobile"]);
                    dr1["MotherName"] = Convert.ToString(rows["Mother Name"]).ToLower() == "null" ? "" : Convert.ToString(rows["Mother Name"]).ToUpper();
                    dr1["MotherMobileNo"] = Convert.ToString(rows["Mother Mobile"]).ToLower() == "null" ? " " : Convert.ToString(rows["Mother Mobile"]) == "0" ? " " : Convert.ToString(rows["Mother Mobile"]);
                    dr1["ResidentialAddress"] = Convert.ToString(rows["Res Address"]);
                    dr1["PermanantAddress"] = Convert.ToString(rows["Per Address"]);
                    dr1["Gender"] = Convert.ToString(rows["Gender"]);
                    dr1["DateOfBirth"] = Convert.ToString(rows["Birth Date"]);
                    dr1["BirthPlace"] = Convert.ToString(rows["Birth Place"]) == "NULL" ? " " : Convert.ToString(rows["Birth Place"]);
                    dr1["AcadmicYear"] = Convert.ToString(rows["Acadmic Year"]);
                    dr1["Caste"] = Convert.ToString(rows["Caste"]);
                    dr1["Sub-Caste"] = Convert.ToString(rows["Sub Caste"]) == "null" ? " " : Convert.ToString(rows["Sub Caste"]); ;
                    dr1["Height"] = Convert.ToString(rows["Height"]) == "NULL" ? " " : Convert.ToString(rows["Height"]) == "0" ? " " : Convert.ToString(rows["Height"]);
                    dr1["Weight"] = Convert.ToString(rows["Weight"]) == "NULL" ? " " : Convert.ToString(rows["Weight"]) == "0" ? " " : Convert.ToString(rows["Weight"]);
                    dr1["MotherTongue"] = Convert.ToString(rows["Mother Tongue"]);
                    dr1["AadharNo"] = Convert.ToString(rows["AadharCard"]) == "NULL" ? " " : Convert.ToString(rows["AadharCard"]);

                    dr1["EmailID"] = Convert.ToString(rows["Email_Address"]) == "NULL" ? " " : Convert.ToString(rows["Email_Address"]);
                    dr1["Blood"] = Convert.ToString(rows["Blood_Group"]) == "NULL" ? " " : Convert.ToString(rows["Blood_Group"]);

                    dr1["AdmDate"] = Convert.ToString(rows["Admission_Date"]) == "NULL" ? " " : Convert.ToString(rows["Admission_Date"]);
                    dr1["Applicant"] = Convert.ToString(rows["Applicant_type"]) == "NULL" ? " " : Convert.ToString(rows["Applicant_type"]);
                    ds.Tables["PersonalDetails"].Rows.Add(dr1);

                }
            }
            HttpContext.Current.Session["PersonalDetails1"] = ds;
            DataTable dtrs = ds.Tables[0];
            HttpContext.Current.Session["PersonalStudentDetails"] = dtrs;
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return ilist;
    }
    [WebMethod]
    public static List<BusinessEntities> FamilyDetails()
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass oc = new OperationClass();
        try
        {
            string Receipt = Convert.ToString(HttpContext.Current.Session["Receipt_No"]);
            string AcadmicCode = Convert.ToString(HttpContext.Current.Session["Year"]);
            string select = @"SELECT upper(a.Father_Name) 'Father Name',isnull(Father_Occupation,'') Father_Occupation,
            isnull(Mother_Occupation,'') Mother_Occupation FROM tblstudentmaster a,tbladmissionfeemaster b where  convert(varchar,a.Student_Code)=b.Applicant_type  
            and b.Acadmic_Year=" + Convert.ToInt32(HttpContext.Current.Session["Year"]) + " and Receipt_No=" + Receipt + "";
            DataTable dtfamily = oc.GetTable4Command(select);
            if (dtfamily.Rows.Count > 0)
            {
                HttpContext.Current.Session["dt"] = dtfamily;
                foreach (DataRow rows in dtfamily.Rows)
                {
                    BusinessEntities business = new BusinessEntities();
                    business.FatherName = Convert.ToString(rows["Father Name"]).ToLower() == "null" ? "" : Convert.ToString(rows["Father Name"]);
                    business.FatherOccupation = Convert.ToString(rows["Father_Occupation"]);
                    business.MotherOccupation = Convert.ToString(rows["Mother_Occupation"]);
                    ilist.Add(business);
                }
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return ilist;
    }
    [WebMethod]
    public static string CreateStudentdeatilsinHtml()
    {
        string strmsg = "Error";
        try
        {
            OperationClass operation = new OperationClass();

            DataTable dtdetails = (DataTable)HttpContext.Current.Session["PersonalStudentDetails"];

            operation.CreateHTMLFileRetrievalStudentDetails(dtdetails, "StudentPersonalDetails");
        }
        catch (Exception es)
        {
            throw es;
        }
        return strmsg;
    }
}
