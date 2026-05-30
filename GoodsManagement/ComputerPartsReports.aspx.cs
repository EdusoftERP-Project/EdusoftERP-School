using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class GoodsManagement_ComputerPartsReports : System.Web.UI.Page
{
    SqlConnection con;
    string query;
    SqlDataAdapter sda = new SqlDataAdapter();
    SqlCommand cmd = new SqlCommand();
    DataTable dataTable = new DataTable();
    DataSet ds = new DataSet();
    OperationClass AruOC = new OperationClass();
  private decimal totalQuantity = 0;
  private decimal totalAmount = 0;
  protected void Page_Load(object sender, EventArgs e)
    {

    if (Session["UserName"] == null || Session["UserName"] == "")
    {
      Response.Redirect("~/frmlogin.aspx", false);
      return;
    }
    con = new SqlConnection(ConfigurationManager.ConnectionStrings["Sqlcon"].ConnectionString);
        if (!this.IsPostBack)
        {
            //bindrv();
            
        }


    }
    //private void bindrv()
    //{
    //    string[] AruName = { };
    //    object[] AruVal = { };
    //    dataTable = AruOC.Arvind_Returndt("allComputerParts", AruName, AruVal);
    //    GridView2.DataSource = dataTable;
    //    GridView2.DataBind();
    //}
 


    protected void Btn_GetData(object sender, EventArgs e)
    {
        try
        {
            string[] parameterNames = { "@BillNumber","@shopname","@Billdate" };
            object[] parameterValues = { Textserial.Text, textshopname.Text, textBillDate.Text };

            DataTable dataTable = AruOC.Arvind_Returndt("SearchComputerPartsBill", parameterNames, parameterValues);

            if (dataTable != null && dataTable.Rows.Count > 0)
            {
                GridView2.DataSource = dataTable;
                 GridView2.DataBind();
                 CreateHtml( dataTable);
            }
            else
            {
                GridView2.DataSource = null;
                GridView2.DataBind();
            }
        }
        catch (Exception ex)
        {
            throw;
        }
    }


    protected void OnPageIndexChanging1(object sender, GridViewPageEventArgs e)
    {
        GridView2.PageIndex = e.NewPageIndex;
        this.Btn_GetData(sender, e);
   
        //this.bindrv();

  }


  public string convertQuotes(string str)
  {
        return str.Replace("'", "''");
  }
    

    protected void gvrecords_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            string id = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "Parts_Name"));
            
        }
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
        
            Label lblQuantity = (Label)e.Row.FindControl("lblQuantity");
            Label lblTotalAmount = (Label)e.Row.FindControl("lblTotalAmount");
            
            if (lblQuantity != null && lblTotalAmount != null)
            {
                decimal quantity;
                decimal amount;

               
                if (decimal.TryParse(lblQuantity.Text, out quantity))
                {
                    totalQuantity += quantity;
                }
                
                if (decimal.TryParse(lblTotalAmount.Text, out amount))
                {
                    totalAmount += amount;
                }
            }
        }


        if (e.Row.RowType == DataControlRowType.Footer)
        {
            Label lblFooterTotalQuantity = (Label)e.Row.FindControl("lblFooterTotalQuantity");
            Label lblFooterTotalAmount = (Label)e.Row.FindControl("lblFooterTotalAmount");
            
            if (lblFooterTotalQuantity != null)
            {
                lblFooterTotalQuantity.Text = totalQuantity.ToString("0");
            }
            
            if (lblFooterTotalAmount != null)
            {
                lblFooterTotalAmount.Text = totalAmount.ToString("0.00");
            }
        }
             
    }
  protected void printPage(object sender, EventArgs e)
  {


  // Response.Redirect("DownloadFileHandler.ashx?FileName=COMPUTER_PARTS.html&User=" + HttpContext.Current.Session["UserName"] + "");    
    Response.Write("<script>window.open ('../reports/ReportViewer.aspx?FileName=COMPUTER_PARTS.html',null,'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');</script>");
    //Response.Redirect("../reports/ReportViewer.aspx?FileName=COMPUTER_PARTS.html', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes");
  }
  private DataTable GetData()
    {
      
        return new DataTable(); 
    }


  public string MakeImageSrcData(string filename)
  {
    FileStream fs = new FileStream(filename, FileMode.Open, FileAccess.Read);
    byte[] filebytes = new byte[fs.Length];
    fs.Read(filebytes, 0, Convert.ToInt32(fs.Length));
    return "data:image/png;base64," +
      Convert.ToBase64String(filebytes, Base64FormattingOptions.None);
  } 
  public  void CreateHtml(DataTable dt)
  {
    StringBuilder sb = new StringBuilder();
    OperationClass operation = new OperationClass();
    string FileName = "COMPUTER_PARTS";
    string schoolName = string.Format(@"select companyname from tblcompanymaster where isselected=1");
    string name = operation.ExecuteScalar4Command(schoolName);

    string yeara = string.Format(@"select acadmicyear from tblcompanymaster where isselected=1");
    string YEAR = operation.ExecuteScalar4Command(yeara);
    string todddate = DateTime.Now.ToString("dd/MM/yyyy");

    string schoolAddress = string.Format(@"select address from tblcompanymaster where isselected=1");
    string address = operation.ExecuteScalar4Command(schoolAddress);

    sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
    sb.Append("<head>");
    sb.Append("<style type='text/css'>  .outertabletoptd  { text-align: center; border: solid 1px; border-color:#000000; border-left:0; } ");
    sb.Append(" .signborder { border:solid 1px; text-align: center; border-bottom:0; border-right:0;}");
    sb.Append(".data-table{ margin: 0px auto;width: 90 %;margin - bottom: 10px;border: 1px solid #bfcfd8;}");
    sb.Append(".td {  border-top:solid 1px; border-right:solid 1px; text-align: center;}");
    sb.Append(" .rightborder  { border-right:solid 1px; text-align: center; }");
    sb.Append(" .bottomborder  { border-bottom:solid 1px; text-align: center; }");
    sb.Append(" .bottomtopborder  { border-bottom:solid 1px; border-top:solid 1px; text-align: center; }");
    sb.Append(" .righttopborder  { border-top:solid 1px; border-right:solid 1px; text-align: center; }");
    sb.Append(" .startborder  { border-top:solid 1px; border-right:0; text-align: center; border-left: }");
    sb.Append(" .topborder  { border-top:solid 1px; text-align: center; }");
    sb.Append(" .leftborder  { border-left:solid 1px; text-align: center; }");
    sb.Append(" .lefttopborder  { border-left:solid 1px; border-top:solid 1px; text-align: center; }");
    sb.Append(" .leftbottomborder  { border-left:solid 1px; border-bottom:solid 1px;  text-align: center; }");
    sb.Append(" .leftbottomtopborder  { border-left:solid 1px; border-bottom:solid 1px; border-top:solid 1px;  text-align: center; }");
    sb.Append(" .leftbottomrightborder  { border-left:solid 1px;border-right:solid 1px;border-top:solid 1px;  text-align: center; }");
    sb.Append(" .zerorightborder  { border:solid 1px; }");
    sb.Append("div { border-top:solid 1px; border-bottom:solid 1px;  }");
    sb.Append("</style>");
    sb.Append("</head>");
    sb.Append("<div style='font-size:8.0pt; font-family:Calibri; border: solid 1px;'>");
    sb.Append("<table cellSpacing='0' cellPadding='2' style='font-size:30.0pt; font-family:Lucida Fax; width:100%;'>");
    sb.Append("<tr>");
    sb.Append("<td rowspan='3' style='text-align:left; width:15%; display: table-header-group;' >");
    sb.Append("<img style='width:110px;height:85px;' src=\"" + MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/Picture3.png")) + "\"/></td>");
    sb.Append(@"<td style='font-family:Lucida Fax; font-size:14pt; text-align:center;'>
<span style='font-size:15.5pt;font-weight:bold;'>" + name + "<span style='list-style-type:none;display: list-item;font-family:Times New Roman;font-size:11pt;font-weight:bold;'>" + address + "</span></span></td>");
    sb.Append("<td rowspan='3' style='text-align:left; width:15%;' ></td>");
    sb.Append("</tr>");
    // sb.Append("<br/>");
    sb.Append("</table>");
    sb.Append("<center><font size='4px';family='calibri'><u>COMPUTER PARTS RECEIPT</u></font></center>");

    sb.Append("</table>");

    sb.Append("<div style='border-top:saddlebrown;border-left:solid 0px;border-bottom:solid 0px;'> ");


    sb.Append("<table  cellSpacing='0' cellPadding='2' style='font-size:11.0pt; font-family:Calibri; width:100%;'>");
    sb.Append("<tr class='lefttopborder' >");
    sb.Append("<td class='lefttopborder'>SR No</td>");
    sb.Append("<td class='lefttopborder'>Description of Goods</td>");
    sb.Append("<td class='lefttopborder'>Quantity</td>");
    sb.Append("<td class='lefttopborder'>RATE(After Disc, if Any)</td>");
    sb.Append("<td class='lefttopborder'>TOTAL AMOUNT</td>");
    sb.Append("</tr>");
    int quantity = 0, total = 0;
        foreach (DataRow row in dt.Rows)
        {
         sb.Append("<tr >");
         for (int i = 0; i < dt.Columns.Count; i++)
               {
                  if(i==2)
                {
          quantity += Convert.ToInt32(row[i]);
                }
        if (i == 4)
        {
          total += Convert.ToInt32(row[i]);
        }
        sb.Append("<td class='lefttopborder'>"+row[i]+"</td>");
                }
         sb.Append("</tr >");
        }
    sb.Append("<tr class='lefttopborder'>");
    sb.Append("<td class='lefttopborder'colspan= '2'>TOTAL:</td>");

    sb.Append("<td class='lefttopborder' style='text-align : center;'>" + quantity + "</td>");
    sb.Append("<td class='lefttopborder'></td>");
    sb.Append("<td class='lefttopborder' style='text-align : center;'>" + total + "</td>");
    sb.Append("</tr >");





    sb.Append("</table>");
    sb.Append("</div>");
    sb.Append("</div>");

    if (!Directory.Exists(HttpContext.Current.Server.MapPath("../reportfiles/" + HttpContext.Current.Session["UserName"] + "/")))
      Directory.CreateDirectory(HttpContext.Current.Server.MapPath("../reportfiles/" + HttpContext.Current.Session["UserName"] + "/"));

    FileInfo ff = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/" + HttpContext.Current.Session["UserName"] + "/" + FileName + ".html"));
    if (ff.Exists)
      ff.Delete();

    using (StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/" + Convert.ToString(HttpContext.Current.Session["UserName"]) + "/") + FileName + ".html", false))
    {
      sw.WriteLine(sb);
      sw.Close();
      sb = null;
    }

  }
}
    
    


