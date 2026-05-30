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
public partial class DiscountStudRegister : System.Web.UI.Page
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
    public static List<BusinessEntities> GetDiscountedDetails(string BatchCode, string ClassID, string Division, Int32 Discount_type)
     {
        OperationClass operation = new OperationClass();
        List<BusinessEntities> ilist = new List<BusinessEntities>();

        try
        {
            Decimal balance=0;
            string condition = "", codition1="",strResult = "";
            string sql = ""; 

            if (BatchCode != "" && BatchCode != "0" && BatchCode.ToUpper() != "YYY")
                condition += " and a.batch_code in (select distinct batchcode from tblbatchmaster where lower(batchCode)=lower('" + BatchCode + "'))";

            if (ClassID != "" && ClassID != "0")
            {
                condition += " and a.class_name='" + ClassID + "'";
                codition1 += " and a.class_id='" + ClassID + "'";
            }

            if (Division.Trim() != "" && Division != "0" && Division.ToLower() != "null" && Division != null && (Division.ToLower()).Trim() != "select")
                condition += " and lower(a.division)='" + Division.Trim().ToLower() + "'";
           
            if (Convert.ToInt32(Discount_type) == 1)
            {
                sql = string.Format(@"select distinct applicant_type 'Code',Receipt_No 'Receipt No',acadmicyear 'Year',
isnull(Roll_Number,0) [Roll No],upper(Applicant_type) as ID,Surname +' '+Name+' '+ Father_Name as 'Name',upper(a.Batch_Code) BatchCode,
upper(GR_Number) GR,convert(varchar,a.Admission_Date,103) Date,Roman_Keyword+'/'+a.Division 'STD',a.batch_code,isnull(Isdiscount,0)
Isdiscount
from tbladmissionfeemaster a,tblbatchmaster b,tblclassmaster c,tblcompanymaster d 
where a.acadmic_year=d.CompanyCode and a.class_name=c.class_name and a.batch_code = b.batchcode and
a.acadmic_year={0} and  a.Discount_type=1 order by [Roll No] asc",
     Convert.ToInt32(HttpContext.Current.Session["Year"]), condition);
            }
            else
            {
                //where a.acadmic_year=d.CompanyCode and a.class_id=c.class_name and a.batch_code = b.batchcode  and Discount !=0 and
                //a.acadmic_year={0} and isnull(iscancelled,0)=0 {2}  order by [Roll No] asc
                sql = string.Format(@"select distinct applicant_type 'Code',Receipt_No 'Receipt No',acadmicyear 'Year',
isnull(Roll_Number,0) [Roll No],upper(Applicant_type) as ID,Surname +' '+Name+' '+ Father_Name as 'Name',upper(a.Batch_Code) BatchCode,
upper(GR_Number) GR,convert(varchar,a.Admission_Date,103) Date,c.class_name+'/'+a.Division 'STD',a.batch_code,isnull(Discount_fee,0) Amount,'ADMISSION' 'Fee Type' 
from tbladmissionfeemaster a,tblbatchmaster b,tblclassmaster c,tblcompanymaster d 
where a.acadmic_year=d.CompanyCode and a.class_name=c.class_name and a.batch_code = b.batchcode  and Discount_fee !=0 and Applicant_type !='new' and
a.acadmic_year={0} and isnull(iscancelled,0)=0 {1}  
 union 
 select distinct Applicant_No 'Code',Receipt_No 'Receipt No',acadmicyear 'Year',
isnull(a.Roll_Number,0) [Roll No],upper(Applicant_No) as ID,Surname +' '+Name+' '+ Father_Name as 'Name',upper(a.Batch_Code) BatchCode,
upper(a.GR_Number) GR,convert(varchar,a.Created_On,103) Date,c.class_name+'/'+a.Division 'STD',a.batch_code,isnull(Discount,0)  Amount, 
case  when Fee_Type=9 then 'FEE'
      end 'Fee Type'
from tblfeemaster a,tblbatchmaster b,tblclassmaster c,tblcompanymaster d , tblstudentmaster e
where a.Acadmic_Year=d.CompanyCode and a.Applicant_No=e.Student_Code and a.Batch_Code=c.BatchCode and Discount !=0 and
a.acadmic_year={0} and isnull(iscancelled,0)=0  and a.Class_ID=b.Batch_for and b.Batch_for=c.Class_Name    {2}  order by [Roll No] asc"


     , Convert.ToInt32(HttpContext.Current.Session["Year"]), condition, codition1);
            }
            DataTable dtadmission = operation.GetTable4Command(sql);
            
            if (dtadmission.Rows.Count > 0)
            {
                if (Convert.ToInt32(Discount_type) == 1)
                    HttpContext.Current.Session["dt"] = dtadmission.DefaultView.ToTable(true, "Code", "Date", "Receipt No", "Name", "STD", "Roll No");
                else
                    HttpContext.Current.Session["dt"] = dtadmission.DefaultView.ToTable(true, "Code","Date", "Receipt No", "Name", "STD", "Roll No", "Fee Type","Amount");
                //ssave datatable for download
                foreach (DataRow row in dtadmission.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();
                    if(Discount_type==2)
                    bussiness.uniform = Convert.ToString(row["Fee Type"]);
                    bussiness.StudentCode = Convert.ToString(row["Code"]);
                    bussiness.ReceiptNo = Convert.ToInt32(row["Receipt No"]);
                    bussiness.RollNumber = Convert.ToInt32(row["Roll No"]);
                    bussiness.StudentCode = Convert.ToString(row["ID"]).ToUpper();
                    bussiness.Name = Convert.ToString(row["Name"]).ToUpper();
                    bussiness.BatchCode = Convert.ToString(row["BatchCode"]).ToUpper();
                    bussiness.GRNumber = Convert.ToString(row["GR"]);
                    bussiness.Date = Convert.ToString(row["date"]);
                    bussiness.strClass = Convert.ToString(row["STD"]).ToUpper();
                   // bussiness.DiscountFee = Convert.ToUInt32(row["DiscountFee"]);

                    //if (Convert.ToInt32(Discount_type) == 2)
                    //{
                     // bussiness.num = Convert.ToInt32(row["TrustDiscount"]);
                    //}
                    //bussiness.Division = Convert.ToString(row["Division"]);
                      //if (Discount_type == 1)
                      //{
                      //    bussiness.NO = Convert.ToInt32(row["Discount Amount"]);
                      //}

                    //if (Discount_type == 1)
                    //{
                    //    balance += Convert.ToInt32(row["Discount Amount"]);
                    //    bussiness.BalanceFee = balance;
                    //}
                    if (Discount_type == 2)
                    {
                        bussiness.DiscountFee = Convert.ToDecimal(row["Amount"]);
                    }

                    if (Discount_type == 2)
                    {
                        balance += Convert.ToDecimal(row["Amount"]);
                        bussiness.BalanceFee = balance;
                    }
                    ilist.Add(bussiness);
                }
            }
        }
        catch (Exception)
        {
            throw;
        }

        return ilist;
    }


    [WebMethod]
    public static void DownloadFile(string BatchCode, string ClassID, string Division, Int32 Discount_type)
    {
        DataTable dt = (DataTable)HttpContext.Current.Session["dt"];
        CreateWordFile(dt, BatchCode, ClassID, Discount_type);
    }

    public static void CreateWordFile(DataTable dt, string BatchCode, string ClassID, Int32 Discount_type)
    {
        OperationClass operation = new OperationClass();
        try
        {
            decimal bookrate = 0, noterate = 0, rate;
            DataTable dtmarks = new DataTable();
            string dataLogo = "";
            string path = HttpContext.Current.Server.MapPath("../Images/Picture3.png");
            using (FileStream fs = new FileStream(path, FileMode.Open))
            {
                byte[] byt = new byte[fs.Length];
                fs.Read(byt, 0, (int)fs.Length);
                dataLogo = HexEncoding.ToString(byt);
            }
            StringBuilder strmomreport = new StringBuilder();
            strmomreport.Append(@"{\rtf1");
            strmomreport.Append(@"{\fonttbl{\fswiss Verdana ;}}{\colortbl;\red0\green0\blue0;\red0\green0\blue255;");
            strmomreport.Append(@"\red0\green255\blue255;\red0\green255\blue0;");
            strmomreport.Append(@"\red255\green0\blue255;\red255\green0\blue0;");
            strmomreport.Append(@"\red255\green255\blue0;\red255\green255\blue255;}");
            strmomreport.Append(@"{\info{\title Sample RTF Document}{\author Microsoft Developer Support}}");

            string SchoolName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");
            //strmomreport.Append(@"\par\fs26 \b");
            strmomreport.Append(@"{\pict\wmetafile8\picw170\pich60\picscalex60\picscaley40\picwgoal1979\pichgoal2399\brdrs " + dataLogo + @" }\tab\tab");

            string Address = operation.ExecuteScalar4Command("select upper(address) from tblcompanymaster where Isselected=1");
            string class_name = operation.ExecuteScalar4Command("select upper(Roman_Keyword) from tblclassmaster where class_name='" + ClassID + "'");

            strmomreport.Append(@"\fs28  \b " + SchoolName.ToUpper() + @"\b0\cf0\qj");

            strmomreport.Append(@"\par\fs22  " + Address.ToUpper() + @"\b0 \cf0\qc");
            strmomreport.Append(@"\par \fs20 \b _________________________________________________________________\cf0\ql");
            if (Discount_type == 1)
            {
                strmomreport.Append(@"\par\fs22\b List of RTI Discounted Student \b0\cf0\qc");
            }
            else
            {
                strmomreport.Append(@"\par\fs22\b List of Trust Discounted Student \b0\cf0\qc");
            }
            strmomreport.Append(@"\par");
            strmomreport.Append(@"\par\fs20 Section: " + BatchCode + @"  \tab\tab\tab    STD: " + class_name + @" \cf0\ql");
            strmomreport.Append(@"\par");
            strmomreport.Append(@"\par");

            Int32 i = 0;
            Int32 width = 0;

            strmomreport.Append(@"{");//stard header column
            if (Convert.ToInt32(Discount_type) == 1)
            {
                for (i = 1; i < 6; i++)
                {
                    switch (i)
                    {
                        case 1:
                            strmomreport.Append(@"\fs18 \b \insrsid12612071 \hich\af1\dbch\af31505\loch\f1  SN  \b0\cell \qc");
                            break;
                        case 2:
                            strmomreport.Append(@"\fs18 \b \insrsid12612071 \hich\af1\dbch\af31505\loch\f1 Name \b0\cell \qc");
                            break;
                        case 3:
                            strmomreport.Append(@"\fs18 \b \insrsid12612071 \hich\af1\dbch\af31505\loch\f1  Roll No \b0\cell \qc");
                            break;
                        case 4:
                            strmomreport.Append(@"\fs18 \b \insrsid12612071 \hich\af1\dbch\af31505\loch\f1  Std \b0\cell \qc");
                            break;
                        case 5:
                            strmomreport.Append(@"\fs18 \b \insrsid12612071 \hich\af1\dbch\af31505\loch\f1  Discount Month \b0\cell \qc");
                            break;
                    }
                }
            }
            if (Convert.ToInt32(Discount_type) == 2)
            {
                for (i = 1; i < 6; i++)
                {
                    switch (i)
                    {
                        case 1:
                            strmomreport.Append(@"\fs18 \b \insrsid12612071 \hich\af1\dbch\af31505\loch\f1  SN  \b0\cell \qc");
                            break;
                        case 2:
                            strmomreport.Append(@"\fs18 \b \insrsid12612071 \hich\af1\dbch\af31505\loch\f1 Name \b0\cell \qc");
                            break;
                        case 3:
                            strmomreport.Append(@"\fs18 \b \insrsid12612071 \hich\af1\dbch\af31505\loch\f1  Roll No \b0\cell \qc");
                            break;
                        case 4:
                            strmomreport.Append(@"\fs18 \b \insrsid12612071 \hich\af1\dbch\af31505\loch\f1  Std \b0\cell \qc");
                            break;
                        case 5:
                            strmomreport.Append(@"\fs18 \b \insrsid12612071 \hich\af1\dbch\af31505\loch\f1  Discount Amount \b0\cell \qc");
                            break;
                    }
                }
            }
            strmomreport.Append(@"}");

            strmomreport.Append(@"{");
            strmomreport.Append(@"\trowd\intbl\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
            for (i = 1; i < 6; i++)
            {
                switch (i)
                {
                    case 1:
                        width = 500;
                        break;
                    case 4:
                        width = 1500;
                        break;
                    case 5:
                        width = 3000;
                        break;
                    case 7:
                        width = 1700;
                        break;
                    default:
                        width = 1000;
                        break;

                }
                strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth" + width + @"\clshdrawnil\cellx" + i + @"\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
            }
            strmomreport.Append(@"\row }");

            ///creating rows with value

            for (var z = 0; z < dt.Rows.Count; z++)
            {
                strmomreport.Append(@"{");
                strmomreport.Append(@"\trowd\intbl\clvertalt\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
                for (i = 1; i < 6; i++)
                {
                    switch (i)
                    {
                        case 1:
                            width = 500;
                            break;
                        case 4:
                            width = 1500;
                            break;
                        case 5:
                            width = 3000;
                            break;
                        case 7:
                            width = 1700;
                            break;
                        default:
                            width = 1000;
                            break;
                    }
                    strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth" + width + @"\clshdrawnil\trowd\cellx" + i + @"\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
                }
                strmomreport.Append(@"{");
                if (Convert.ToInt32(Discount_type) == 1)
                {
                    for (i = 1; i < 6; i++)
                    {
                        int count = z + 1;
                        switch (i)
                        {
                            case 1:
                                strmomreport.Append(@"\fs18   " + count + @"\cell\qc");
                                break;
                            case 2:
                                strmomreport.Append(@"\fs18 " + Convert.ToString(dt.Rows[z]["Name"]) + @"\cell\qc");
                                break;
                            case 3:
                                strmomreport.Append(@"\fs18 " + Convert.ToString(dt.Rows[z]["Roll No"]) + @"\cell\qc");
                                break;
                            case 4:
                                strmomreport.Append(@"\fs18 " + Convert.ToString(dt.Rows[z]["STD"]) + @" \cell\qc");
                                break;
                            case 5:
                                strmomreport.Append(@"\fs18 " + Convert.ToString(dt.Rows[z]["Discount Month/Amount"]) + @"\cell\qc");
                                break;
                        }
                    }
                }
                if (Convert.ToInt32(Discount_type) == 2)
                {
                    for (i = 1; i < 6; i++)
                    {
                        int count = z + 1;
                        switch (i)
                        {
                            case 1:
                                strmomreport.Append(@"\fs18   " + count + @"\cell\qc");
                                break;
                            case 2:
                                strmomreport.Append(@"\fs18 " + Convert.ToString(dt.Rows[z]["Name"]) + @"\cell\qc");
                                break;
                            case 3:
                                strmomreport.Append(@"\fs18 " + Convert.ToString(dt.Rows[z]["Roll No"]) + @"\cell\qc");
                                break;
                            case 4:
                                strmomreport.Append(@"\fs18 " + Convert.ToString(dt.Rows[z]["STD"]) + @" \cell\qc");
                                break;
                            case 5:
                                strmomreport.Append(@"\fs18 " + Convert.ToString(dt.Rows[z]["Discount Month/Amount"]) + @"\cell\qc");
                                break;

                        }
                    }
                }

                strmomreport.Append(@"}");
                strmomreport.Append(@"}");

                strmomreport.Append(@"{");
                strmomreport.Append(@"\trowd\intbl\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
                for (i = 1; i < 6; i++)
                {
                    switch (i)
                    {
                        case 1:
                            width = 500;
                            break;
                        case 4:
                            width = 1500;
                            break;
                        case 5:
                            width = 3000;
                            break;
                        case 7:
                            width = 1700;
                            break;
                        default:
                            width = 1000;
                            break;

                    }
                    strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth" + width + @"\clshdrawnil\cellx" + i + @"\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
                }
                strmomreport.Append(@"\row }");
            }
            rate = noterate + bookrate;
            strmomreport.Append(@"\par");
            strmomreport.Append(@"\par");
            strmomreport.Append(@"\par");
            strmomreport.Append(@"\par\fs18\b Signature \b0\cf0\qr");


            strmomreport.Append("}");
            using (StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/DiscountStudentList.doc"), false))
            {
                sw.Write(strmomreport);
                sw.Close();
                strmomreport = null;
            }

        }
        catch (Exception)
        {

        }
    }

    [WebMethod]
  public static void ViewFile(Int32 Discount_type)
    {
        try
        {
            OperationClass operation = new OperationClass();
            DataTable dtadmission = (DataTable)HttpContext.Current.Session["dt"];
            if(Discount_type==1)
                operation.createhtmlDiscount(dtadmission, "ConcessionStudentRegister", "Concession Student Register", Discount_type);
            else
                operation.createhtmlDiscounttrust(dtadmission, "ConcessionStudentRegister", "Concession Student Register", Discount_type);

        }
        catch (Exception ex)
        {

            throw;
        }
    }

    [WebMethod]
    public static string getdownloadfile(string Batch, string ClassID, string Division)
    {
        try
        {
            OperationClass operation = new OperationClass();
            DataTable dtadmission = (DataTable)HttpContext.Current.Session["dt"];
            operation.createhtmlDiscount(dtadmission, "DiscountStudentRegister", "Discounted Student Register",0);

        }
        catch (Exception)
        {

            return null;
        }
        return "success";
    }
}