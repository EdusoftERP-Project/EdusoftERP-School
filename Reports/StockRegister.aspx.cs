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
public partial class StockRegister : System.Web.UI.Page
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
    public static List<BusinessEntities> GetStockdetails(int classID)
    {
        OperationClass operation = new OperationClass();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        int Workbook = 0, Notebook = 0;
        int Available_Notebook = 0, Available_Workbook = 0;
        DataTable dtmain = new DataTable();
        DataTable dt, dtNotebook, dtNotebook1;
        try
        {
            DataTable dtBooks = operation.GetTable4Command(string.Format(@"
                        select book_type,sum(no_of_set) quantity from tblfeemaster 
                        where fee_type=6 and class_id='{0}' and acadmic_year={1} group by book_type", classID, Convert.ToInt32(HttpContext.Current.Session["Year"])));

            foreach (DataRow r1 in dtBooks.Rows)
            {
                if (Convert.ToString(r1["book_type"]) == "WORKBOOK")
                {
                    Workbook = Workbook + Convert.ToInt16(r1["quantity"]);
                }
                else if (Convert.ToString(r1["book_type"]) == "NOTEBOOK")
                {
                    Notebook = Notebook + Convert.ToInt16(r1["quantity"]);
                }
                else if (Convert.ToString(r1["book_type"]) == "FULL SET")
                {
                    Workbook = Workbook + Convert.ToInt16(r1["quantity"]);
                    Notebook = Notebook + Convert.ToInt16(r1["quantity"]);
                }
            }

            dt = operation.GetTable4Command(string.Format(@"
                        select a.workbook_ID as ID,a.subject,a.workbook_name as book_name, sum(b.ordered_quantity) total_quantity
from tblWorkbookMaster a inner join tblBookOrderMaster b on a.workbook_ID=b.work_notebook_id where a.class_id='{0}' and b.type=1 and a.acadmic_year={1} 
group by a.workbook_ID,a.subject,a.workbook_name order by workbook_id", classID, Convert.ToInt32(HttpContext.Current.Session["Year"])));

            dtmain.Columns.AddRange(new DataColumn[]
                {
                                    
                    new DataColumn("Subject"),  
                    new DataColumn("book name"),
                    new DataColumn("Workbook_Ordered_quantity"),
                    new DataColumn("Available_Workbook"),
        
                    new DataColumn("notebook name"),  
                    new DataColumn("Notebook_Ordered_quantity"),
                    new DataColumn("Available_Notebook")
                    
                });
            if (dt.Rows.Count > 0)
            {
                dtNotebook = null;
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    DataRow rows = dtmain.NewRow();

                    rows[0] = dt.Rows[i]["Subject"];
                    rows[1] = dt.Rows[i]["book_name"];
                    rows[2] = dt.Rows[i]["total_quantity"];

                    Available_Workbook = Convert.ToInt16(dt.Rows[i]["total_quantity"]) - Workbook;
                    rows[3] = Available_Workbook;

                    if (i == 0)
                    {
                        dtNotebook = operation.GetTable4Command(string.Format(@"
                        select a.notebook_id as ID,a.subject,a.notebook_name as book_name,sum(b.ordered_quantity) total_quantity 
from tblnotebookMaster a inner join tblBookOrderMaster b on a.notebook_id=b.work_notebook_ID where a.class_id='{0}' and b.type=2 and a.acadmic_year={1}   and ltrim(rtrim(lower(a.subject)))='{2}' 
group by a.notebook_id,a.subject,a.notebook_name order by notebook_id", classID, Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToString(dt.Rows[i]["subject"]).ToLower().Trim()));

                        if (dtNotebook != null)
                        {
                            if (dtNotebook.Rows.Count > 0)
                            {
                                rows[4] = dtNotebook.Rows[0]["book_name"];
                                rows[5] = dtNotebook.Rows[0]["total_quantity"];
                                Available_Notebook = Convert.ToInt16(dtNotebook.Rows[0]["total_quantity"]) - Notebook;
                                rows[6] = Available_Notebook;
                            }
                            else
                            {
                                rows[4] = "-";
                                rows[5] = "-";
                                rows[6] = "-";
                            }
                        }
                        else
                        {
                            rows[4] = "-";
                            rows[5] = "-";
                            rows[6] = "-";
                        }
                    }
                    else
                    {
                        if (Convert.ToString(dt.Rows[i - 1]["subject"]) != Convert.ToString(dt.Rows[i]["subject"]))
                        {

                            dtNotebook = operation.GetTable4Command(string.Format(@"
                        select a.notebook_id as ID,a.subject,a.notebook_name as book_name,sum(b.ordered_quantity) total_quantity 
from tblnotebookMaster a inner join tblBookOrderMaster b on a.notebook_id=b.work_notebook_ID where a.class_id='{0}' and b.type=2 and a.acadmic_year={1}   and ltrim(rtrim(lower(a.subject)))='{2}' 
group by a.notebook_id,a.subject,a.notebook_name order by notebook_id", classID, Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToString(dt.Rows[i]["subject"]).ToLower().Trim()));



                            if (dtNotebook != null)
                            {
                                if (dtNotebook.Rows.Count > 0)
                                {
                                    rows[4] = dtNotebook.Rows[0]["book_name"];
                                    rows[5] = dtNotebook.Rows[0]["total_quantity"];
                                    Available_Notebook = Convert.ToInt16(dtNotebook.Rows[0]["total_quantity"]) - Notebook;
                                    rows[6] = Available_Notebook;
                                }
                                else
                                {
                                    rows[4] = "-";
                                    rows[5] = "-";
                                    rows[6] = "-";
                                }
                            }
                            else
                            {
                                rows[4] = "-";
                                rows[5] = "-";
                                rows[6] = "-";
                            }
                        }
                        else
                        {
                            rows[4] = "-";
                            rows[5] = "-";
                            rows[6] = "-";
                        }

                    }
                    dtmain.Rows.Add(rows);
                }
            }

            dtNotebook1 = operation.GetTable4Command(string.Format(@"
                        select a.notebook_id as ID,a.subject,a.notebook_name as book_name,sum(b.ordered_quantity) total_quantity 
from tblnotebookMaster a inner join tblBookOrderMaster b on a.notebook_id=b.work_notebook_ID where a.class_id='{0}' and b.type=2 and a.acadmic_year={1} 
and ltrim(rtrim(lower(subject))) not in (select ltrim(rtrim(lower(subject))) from tblworkbookmaster where class_id='{0}')
group by a.notebook_id,a.subject,a.notebook_name order by notebook_id", classID, Convert.ToInt32(HttpContext.Current.Session["Year"])));


            if (dtNotebook1 != null)
            {
                if (dtNotebook1.Rows.Count > 0)
                {
                    foreach (DataRow rt in dtNotebook1.Rows)
                    {
                        DataRow rr = dtmain.NewRow();

                        rr[0] = rt["Subject"];
                        rr[1] = "-";
                        rr[2] = "-";
                        rr[3] = "-";
                        rr[4] = rt["book_name"];
                        rr[5] = rt["total_quantity"];
                        Available_Notebook = Convert.ToInt16(rt["total_quantity"]) - Notebook;
                        rr[6] = Available_Notebook;

                        dtmain.Rows.Add(rr);
                    }
                }
            }
            HttpContext.Current.Session["dtmain"] = dtmain;
            foreach (DataRow r1 in dtmain.Rows)
            {
                BusinessEntities bussines = new BusinessEntities();
                bussines.ID = classID;

                bussines.Subject = Convert.ToString(r1["subject"]).ToUpper();
                bussines.Name = Convert.ToString(r1["book name"]).ToUpper();
                bussines.Total_Workbook = Convert.ToString(r1["Workbook_Ordered_quantity"]);
                bussines.WorkBook_quantity = Convert.ToString(r1["Available_workbook"]);
                //bussines.Rate = Convert.ToString(r1["rate"]);

                bussines.NoteBookName = Convert.ToString(r1["notebook name"]).ToUpper();
                bussines.NoteBook_quantity = Convert.ToString(r1["Available_Notebook"]);
                bussines.Total_notebook = Convert.ToString(r1["Notebook_Ordered_quantity"]);



                ilist.Add(bussines);
            }
        }


        catch (Exception)
        {
        }
        return ilist;
    }

    [WebMethod]
    public static void DownloadFile(int strclass)
    {
        DataTable dt = (DataTable)HttpContext.Current.Session["dtmain"];
        CreateWordFile(dt, strclass);
    }

    public static void CreateWordFile(DataTable dt, int ClassID)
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
            string class_name = operation.ExecuteScalar4Command("select upper(Roman_Keyword) from tblclassmaster where class_id='" + ClassID + "'");

            strmomreport.Append(@"\fs28  \b " + SchoolName.ToUpper() + @"\b0\cf0\qj");

            strmomreport.Append(@"\par\fs18  " + Address.ToUpper() + @"\b0 \cf0\qc");
            strmomreport.Append(@"\par");
            strmomreport.Append(@"\par\fs20\b ENGLISH MEDIUM  \tab\tab " + class_name + @" \tab\tab\tab\tab QTY:________\b0\cf0\ql");
            strmomreport.Append(@"\par");
            strmomreport.Append(@"\par");
            //strmomreport.Append(@"{");
            //strmomreport.Append(@"\trowd\intbl\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");

            Int32 i = 0;
            Int32 width = 0;

            strmomreport.Append(@"{");//stard header column

            for (i = 1; i < 9; i++)
            {
                switch (i)
                {
                    case 1:
                        strmomreport.Append(@"\fs18 \b \insrsid12612071 \hich\af1\dbch\af31505\loch\f1  SN  \b0\cell \qc");
                        break;
                    case 2:
                        strmomreport.Append(@"\fs18 \b \insrsid12612071 \hich\af1\dbch\af31505\loch\f1  Subject \b0\cell \qc");
                        break;
                    case 3:
                        strmomreport.Append(@"\fs18 \b \insrsid12612071 \hich\af1\dbch\af31505\loch\f1  Workbook Name \b0\cell \qc");
                        break;
                    case 4:
                        strmomreport.Append(@"\fs18 \b \insrsid12612071 \hich\af1\dbch\af31505\loch\f1  Total Quantity \b0\cell \qc");
                        break;
                    case 5:
                        strmomreport.Append(@"\fs18 \b \insrsid12612071 \hich\af1\dbch\af31505\loch\f1 Available Quantity \b0\cell \qc");
                        break;

                    case 6:
                        strmomreport.Append(@"\fs18 \b \insrsid12612071 \hich\af1\dbch\af31505\loch\f1 Notebook \b0\cell \qc");
                        break;
                    case 7:
                        strmomreport.Append(@"\fs18 \b \insrsid12612071 \hich\af1\dbch\af31505\loch\f1  Total Quantity \b0\cell \qc");
                        break;
                    case 8:
                        strmomreport.Append(@"\fs18 \b \insrsid12612071 \hich\af1\dbch\af31505\loch\f1 Available Quantity \b0\cell \qc");
                        break;

                }
            }
            strmomreport.Append(@"}");

            strmomreport.Append(@"{");
            strmomreport.Append(@"\trowd\intbl\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
            for (i = 1; i < 9; i++)
            {
                switch (i)
                {
                    case 1:
                        width = 500;
                        break;
                    case 2:
                        width = 1500;
                        break;
                    case 3:
                        width = 2000;
                        break;
                    case 6:
                        width = 2000;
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
                for (i = 1; i < 9; i++)
                {
                    switch (i)
                    {
                        case 1:
                            width = 500;
                            break;
                        case 2:
                            width = 1500;
                            break;
                        case 3:
                            width = 2000;
                            break;
                        case 6:
                            width = 2000;
                            break;
                        default:
                            width = 1000;
                            break;
                    }
                    strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth" + width + @"\clshdrawnil\trowd\cellx" + i + @"\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
                }
                strmomreport.Append(@"{");
                for (i = 1; i < 9; i++)
                {
                    int count = z + 1;
                    switch (i)
                    {
                        case 1:
                            strmomreport.Append(@"\fs18   " + count + @"\cell\ql");
                            break;
                        case 2:
                            if (count != 1)
                            {
                                if (Convert.ToString(dt.Rows[z - 1]["subject"]) == Convert.ToString(dt.Rows[z]["subject"]))
                                {
                                    strmomreport.Append(@"\fs18  " + "-" + @"\cell\ql");
                                }
                                else
                                {
                                    strmomreport.Append(@"\fs18 " + Convert.ToString(dt.Rows[z]["subject"]) + @"\cell\ql");
                                }
                            }

                            else
                            {
                                strmomreport.Append(@"\fs18 " + Convert.ToString(dt.Rows[z]["subject"]) + @"\cell\ql");
                            }
                            break;
                        case 3:
                            strmomreport.Append(@"\fs18 " + Convert.ToString(dt.Rows[z]["book name"]) + @"\cell\qc");
                            break;
                        case 4:
                            strmomreport.Append(@"\fs18 " + Convert.ToString(dt.Rows[z]["workbook_Ordered_quantity"]) + @"\cell\qc");
                            break;
                        case 5:
                            strmomreport.Append(@"\fs18 " + Convert.ToString(dt.Rows[z]["Available_Workbook"]) + @"\cell\qc");
                            break;
                        case 6:
                            strmomreport.Append(@"\fs18 " + Convert.ToString(dt.Rows[z]["notebook name"]) + @"\cell\qc");
                            break;
                        case 7:
                            strmomreport.Append(@"\fs18 " + Convert.ToString(dt.Rows[z]["Notebook_Ordered_quantity"]) + @"\cell\qc");
                            break;
                        case 8:
                            strmomreport.Append(@"\fs18 " + Convert.ToString(dt.Rows[z]["Available_Notebook"]) + @"\cell\qc");
                            break;
                    }
                }

                strmomreport.Append(@"}");
                strmomreport.Append(@"}");

                strmomreport.Append(@"{");
                strmomreport.Append(@"\trowd\intbl\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
                for (i = 1; i < 9; i++)
                {
                    switch (i)
                    {
                        case 1:
                            width = 500;
                            break;
                        case 2:
                            width = 1500;
                            break;
                        case 3:
                            width = 2000;
                            break;
                        case 6:
                            width = 2000;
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
            using (StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/BookOrderDetails.doc"), false))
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


}