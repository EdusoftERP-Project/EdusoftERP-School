using System;
using System.Collections;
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
using System.Text;
using System.Globalization;
public partial class Key_Downloadfile : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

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



        Response.Cache.SetCacheability(HttpCacheability.NoCache);
        HttpContext.Current.Request.Cookies.Clear();

        DataTable dt = (DataTable)HttpContext.Current.Session["dt"];
        if (dt.Rows.Count > 0)
        {
            HttpContext context = HttpContext.Current;
            context.Response.Clear();
            context.Response.ClearContent();
            context.Response.ClearHeaders();
            context.Response.Buffer = true;
            context.Response.ContentType = "application/vnd.ms-excel";
            context.Response.Write("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            context.Response.AddHeader("content-disposition", "attachment;filename=Report_" + DateTime.Now + ".xls");
            context.Response.ContentEncoding = Encoding.UTF8;
            context.Response.Charset = "";
            // EnableViewState = false;
            //Set Fonts 
            context.Response.Write("<font style='font-size:10.0pt; font-family:Calibri;'>");
            context.Response.Write("<BR><BR><BR>");
            //Sets the table border, cell spacing, border color, font of the text, background, 
            //foreground, font height 
            OperationClass operation = new OperationClass();
            string CollegeName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");
            context.Response.Write("<div align='center'  style='width:100%;'><font size='7'>" + CollegeName + "</font></div>");
            //context.Response.Write("<div align='center'  style='width:100%;'><font size='5'>" + Convert.ToString(Request.QueryString["Heading"]) + "</font></div>");
            context.Response.Write("<div align='center'  style='width:100%;'><font size='5'>" + Convert.ToString(Request.QueryString["Heading"]) + " : " + Convert.ToString(Request.QueryString["StartDate"]) + " - " + Convert.ToString(Request.QueryString["EndDate"]) + " </font></div>");

            string RadioVal = (Convert.ToString(Request.QueryString["RadioVal"]));

            Hashtable htEmpInformaiton = (Hashtable)HttpContext.Current.Session["BatchFor"];
            if (HttpContext.Current.Session["BatchFor"] != null)
            {

                context.Response.Write("<tr style='border:0'><td colspan='26'style='border-right:0px;'>"); context.Response.Write("<div align='left' style='width:4  0%;'><font size='3px'><b>" + htEmpInformaiton["BatchFor"].ToString() + "</b><b> Div:" + htEmpInformaiton["div"].ToString() + "</b> &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<b>" + htEmpInformaiton["MONTH"].ToString() + "</b></font></div>");
                //  context.Response.Write("</td><td align='right'style='border-left:0px; border-right:0px;'><div align='left' style='width:70%;'><font size='3px'><b>" + htEmpInformaiton["MONTH"].ToString() +" </b></font></div></td></tr>");

            }
          
            context.Response.Write("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; background:white;'> <TR>");
            // Check not to increase number of records more than 65k according to excel,03 
            int coulumncount = 0;
            if (dt.Rows.Count <= 65536)
            {

                #region OLD Code
                //if (Convert.ToString(Request.QueryString["column"]) != "")
                //    coulumncount =dt.Columns.Count- Convert.ToInt32(Request.QueryString["column"]);
                //else
                //    coulumncount = dt.Columns.Count;
                //for(int z=0;z<coulumncount;z++)
                //{
                //    //Write in new column 
                //    context.Response.Write("<Td>");
                //    //Get column headers  and make it as bold in excel columns 
                //    context.Response.Write("<B>");
                //    context.Response.Write(dt.Columns[z].ColumnName);
                //    context.Response.Write("</B>");
                //    context.Response.Write("</Td>");
                //}
                //context.Response.Write("</TR>");
                //// Get DataTable Column's Row 
                //foreach (DataRow row in dt.Rows)
                //{
                //    //Write in new row 
                //    context.Response.Write("<TR>");
                //    for (int i = 0; i <= coulumncount - 1; i++)
                //    {
                //        context.Response.Write("<Td>");
                //        context.Response.Write(row[i].ToString());
                //        context.Response.Write("</Td>");
                //    }
                //    context.Response.Write("</TR>");
                //}

                #endregion OLD Code


                
                #region Code NK

                if (RadioVal == "1")
                {
                    #region Radio1

                    decimal TotalDetail = 0;
                    decimal sanketTotalDetail = 0;

                    if (Convert.ToString(Request.QueryString["column"]) != "")
                        coulumncount = dt.Columns.Count - Convert.ToInt32(Request.QueryString["column"]);
                    else
                        coulumncount = dt.Columns.Count;
                    
                    //for (int z = 0; z < coulumncount; z++)
                    //{
                        
                    //    context.Response.Write("<Td>");
                    //    context.Response.Write("<B>");
                    //    context.Response.Write(dt.Columns[z].ColumnName);
                    //    context.Response.Write("</B>");
                    //    context.Response.Write("</Td>");
                    //}
                    //context.Response.Write("</TR>");
                    //// Get DataTable Column's Row 
                    //foreach (DataRow row in dt.Rows)
                    //{
                    //    //Write in new row 
                    //    context.Response.Write("<TR>");
                    //    for (int i = 0; i <= coulumncount - 1; i++)
                    //    {
                    //        context.Response.Write("<Td>");
                    //        context.Response.Write(row[i].ToString());
                    //        context.Response.Write("</Td>");
                    //        if(i==5)
                    //        {
                    //            TotalDetail += Convert.ToDecimal(row[i]);
                    //        }
                    //    }
                    //    context.Response.Write("</TR>");
                    //}



                    context.Response.Write("<TR style='font-weight:bold;text-align:center;'>");
                    context.Response.Write("<Td>Sr No</td>");
                    context.Response.Write("<Td>Bill No</td>");
                    context.Response.Write("<Td>Company Name</td>");
                    context.Response.Write("<Td>Bill Invoice No</td>");
                    context.Response.Write("<Td>Date</td>");
                    context.Response.Write("<Td>Particular</td>");
                    context.Response.Write("<Td>Bill Amount</td>");
                    context.Response.Write("<Td>Paid Amount</td>");
                    context.Response.Write("<Td>Mode Of Payment</td>");
                    context.Response.Write("<Td>Status</td>");
                    context.Response.Write("<Td>Cheque No</td>");
                    context.Response.Write("<Td>Voucher No</td>");
                    context.Response.Write("<Td>Bank Name</td>");
                    context.Response.Write("<Td>Expenditure Type</td>");
                    context.Response.Write("<Td>Account NO</td>");
                    context.Response.Write("</TR>");
                    
                    DateTime dt1 = new DateTime();
                    DateTime date;
                    string dateTimeString = "", date1="";
                    for (int y = 0; y < dt.Rows.Count; y++)
                    {
                        context.Response.Write("<TR>");
                        context.Response.Write("<Td>"+(y+1)+"</td>");
                        context.Response.Write("<Td>" + dt.Rows[y]["Bill_Id"] + "</td>");
                        context.Response.Write("<Td>" + dt.Rows[y]["CompanyExpense_Name"] + "</td>");
                        context.Response.Write("<Td>" + dt.Rows[y]["Bill Invoice No"] + "</td>");

                        #region Date

                        if (Convert.ToInt32(dt.Rows[y]["Is_Cheque_Cash"]) == 3)
                        {
                            dt1 = Convert.ToDateTime(dt.Rows[y]["Cheque_Date"]);
                        }
                        else if (Convert.ToInt32(dt.Rows[y]["Is_Cheque_Cash"]) == 4)
                        {
                            dt1 = Convert.ToDateTime(dt.Rows[y]["Cash_Date"]);
                        }
                        else if (Convert.ToInt32(dt.Rows[y]["Is_Cheque_Cash"]) == 5)
                        {
                            dt1 = Convert.ToDateTime(dt.Rows[y]["Ecs_Date"]);
                        }
                        else
                        {
                            if (Convert.ToInt32(dt.Rows[y]["Is_BillPaid_UnPaid"]) == 0)
                            {
                                dt1 = Convert.ToDateTime(dt.Rows[y]["Created_On"]);
                            }
                            else
                            {
                            }
                        }

                        dateTimeString = dt1.ToString("MM/dd/yyyy");
                        if (dateTimeString != "null" && dateTimeString != "" && dateTimeString != "MM/dd/yyyy" && dateTimeString != null)
                        {
                            date = DateTime.ParseExact(dateTimeString, "MM/dd/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                            date1 = Convert.ToString(date.ToString("dd/MM/yyyy"));
                        }
                        context.Response.Write("<td style='width:2%;text-align:center;' class='righttopborder'>" + date1 + "</td>");
                        #endregion

                        context.Response.Write("<Td>" + dt.Rows[y]["Particulars"] + "</td>");
                        context.Response.Write("<Td>" + dt.Rows[y]["AmountToPay"] + "</td>");
                        TotalDetail += Convert.ToDecimal(dt.Rows[y]["AmountToPay"]);

                      /////  context.Response.Write("<Td>" + dt.Rows[y]["Amount"] + "</td>");
                        sanketTotalDetail += Convert.ToDecimal(dt.Rows[y]["Amount"]);

                        if (Convert.ToInt32(dt.Rows[y]["Is_cheque_cash"]) == 3)
                        {
                            context.Response.Write("<Td>Cheque</td>");
                        }
                        else if (Convert.ToInt32(dt.Rows[y]["Is_cheque_cash"]) == 4)
                        {
                            context.Response.Write("<Td>Cash</td>");
                        }
                        else
                        {
                            context.Response.Write("<Td>ECS</td>");
                        }

                        if (Convert.ToInt32(dt.Rows[y]["Is_BillPaid_UnPaid"]) == 0){
                            context.Response.Write("<Td>UnPaid</td>");
                        }
                        else {
                            context.Response.Write("<Td>Paid</td>");
                        }

                        

                        if (Convert.ToString(dt.Rows[y]["chequeno"]) != "0")
                        {
                            context.Response.Write("<Td>" + dt.Rows[y]["chequeno"] + "</td>");
                            context.Response.Write("<Td></td>");
                            context.Response.Write("<Td>" + dt.Rows[y]["bankname"] + "</td>");
                            context.Response.Write("<Td>" + dt.Rows[y]["Expenditure_Name"] + "</td>");
                            context.Response.Write("<Td>" + dt.Rows[y]["AccountNo"] + "</td>");
                        }
                        else {
                            context.Response.Write("<Td></td>");
                            context.Response.Write("<Td>" + dt.Rows[y]["Voucher_NO"] + "</td>");
                            context.Response.Write("<Td></td>");
                            context.Response.Write("<Td>" + dt.Rows[y]["Expenditure_Name"] + "</td>");
                            context.Response.Write("<Td></td>");
                        }
                        context.Response.Write("</TR>");
                    }

                    context.Response.Write("<TR style='font-weight:bold;'>");
                    context.Response.Write("<Td colspan='6' style='text-align:right;'>TOTAL</td>");
                    context.Response.Write("<Td style='text-align:left;'>" + TotalDetail + "</td>");
                    context.Response.Write("<Td colspan='5' style='text-align:left;'>" + sanketTotalDetail + "</td>");
                    context.Response.Write("</TR>");
                    #endregion Radion1
                }
                else if (RadioVal == "2")
                {
                    #region radio2

                    //For Repeating Column Header on Page Break

                    context.Response.Write("<TR style='font-weight:bold;text-align:center;'>");
                    context.Response.Write("<Td>Sr No</td>");
                    context.Response.Write("<Td>Expenditure Name</td>");
                    context.Response.Write("<Td>Cash</td>");
                    context.Response.Write("<Td>Cheque</td>");
                    context.Response.Write("<Td>Ecs</td>");
                    context.Response.Write("<Td>Balance</td>");
                    context.Response.Write("<Td>Amount</td>");
                    context.Response.Write("</TR>");

                    int y, m = 36;
                    int os = 35;
                    string remark = "";
                    int count = 1;


                    DateTime dt1 = new DateTime();
                    DateTime date;
                    string date1 = "";
                    string dateTimeString = "";
                    decimal CashAmt = 0, chequeAmt = 0, EcsAmt = 0;
                    decimal TotalAmt = 0;
                    for (y = 0; y < dt.Rows.Count; y++)
                    {
                        if (y >= os)
                        {
                            if (y == os)
                            {
                                //For Repeating Header on Page Break

                                //context.Response.Write("<div style='font-size:8.0pt; font-family:Calibri; border: solid 1px;'>");

                                //context.Response.Write("<table cellSpacing='0' cellPadding='2' style='font-size:30.0pt; font-family:Lucida Fax; width:100%;'>");
                                //context.Response.Write("<tr>");
                                //context.Response.Write("<td rowspan='3' style='text-align:left; width:15%;'>");
                                //context.Response.Write("<img style='width:90px;height:95px;' src=\"" + operation.MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/logo.gif")) + "\"/></td>");
                                //context.Response.Write("<td style='font-family:Lucida Fax; font-size:14pt; text-align:center;'>SHRI GPM DEGREE COLLEGE OF SCIENCE & COMMERCE</td>");
                                //context.Response.Write("</tr>");
                                //context.Response.Write("<tr><td style='font-family:Lucida Fax; font-size:10pt; text-align:center;'  >RAJARSHI SHAHU MAHARAJ ROAD,BMC SCHOOL BLDG.,TELLI GALLI,ANDHERI(E),MUMBAI- 400069.</td></tr>");
                                //context.Response.Write("</table>");

                                //context.Response.Write("<center><font size='5px';family='calibri'>2015-2016:LIST OF FAULTY / PENDING PRN STUDENTS</font></center>");

                                //context.Response.Write("<div>");

                                //context.Response.Write("<table border='1' cellSpacing='0' cellPadding='2' style='font-size:9.0pt; font-family:Calibri; width:100%;'>");

                                os = os + 35;
                                //context.Response.Write("<tr>");
                                //context.Response.Write("<td style='width:5%;' class='rightborder'><b>Sr No.</b></td>");
                                //context.Response.Write("<td style='width:45%;' class='rightborder' ><b>Expenditure Name</b></td>");
                                //context.Response.Write("<td style='width:10%;' class='rightborder'><b>Cash</b></td>");
                                //context.Response.Write("<td style='width:10%;' class='rightborder' ><b>Cheque</b></td>");
                                //context.Response.Write("<td style='width:10%;' class='rightborder'><b>Ecs</b></td>");
                                //context.Response.Write("<td style='width:10%;' class='rightborder'><b>Balance</b></td>");
                                //context.Response.Write("<td style='width:10%;' class='rightborder'><b>Amount</b></td>");
                                //context.Response.Write("</tr>");

                                context.Response.Write("<tr>");
                                context.Response.Write("<td style='width:5%;text-align:center;' class='righttopborder'>" + count + "</td>");
                                context.Response.Write("<td style='width:45%;text-align:left;' class='righttopborder'>" + Convert.ToString(dt.Rows[y]["Expenditure_Name"]) + "</td>");
                                context.Response.Write("<td style='width:10%;text-align:right;' class='righttopborder'>" + Convert.ToString(dt.Rows[y]["Cash_Amount"]) + "</td>");
                                context.Response.Write("<td style='width:10%;text-align:right;' class='righttopborder'>" + Convert.ToString(dt.Rows[y]["Cheque_Amount"]) + "</td>");
                                context.Response.Write("<td style='width:10%;text-align:right;' class='righttopborder'>" + Convert.ToString(dt.Rows[y]["Ecs_Amount"]) + "</td>");
                                context.Response.Write("<td style='width:10%;text-align:right;' class='righttopborder'>" + Convert.ToString(dt.Rows[y]["balance_amount"]) + "</td>");
                                context.Response.Write("<td style='width:10%;text-align:right;' class='righttopborder'>" + Convert.ToString(dt.Rows[y]["AmountToPay"]) + "</td>");
                                context.Response.Write("</tr>");

                                CashAmt += Convert.ToDecimal(dt.Rows[y]["Cash_Amount"] == DBNull.Value ? 0 : dt.Rows[y]["Cash_Amount"]);
                                chequeAmt += Convert.ToDecimal(dt.Rows[y]["Cheque_Amount"] == DBNull.Value ? 0 : dt.Rows[y]["Cheque_Amount"]);
                                EcsAmt += Convert.ToDecimal(dt.Rows[y]["Ecs_Amount"] == DBNull.Value ? 0 : dt.Rows[y]["Ecs_Amount"]);
                                //TotalAmt += Convert.ToDecimal(dt.Rows[y]["AmountToPay"] == DBNull.Value ? 0 : dt.Rows[y]["AmountToPay"]);

                                count++;
                            }
                            if ((y + 1) == dt.Rows.Count)
                            {
                                context.Response.Write("<tr>");
                                context.Response.Write("<td style='width:5%;text-align:center;' class='righttopborder'>" + count + "</td>");
                                context.Response.Write("<td style='width:45%;text-align:left;' class='righttopborder'>" + Convert.ToString(dt.Rows[y]["Expenditure_Name"]) + "</td>");
                                context.Response.Write("<td style='width:10%;text-align:right;' class='righttopborder'>" + Convert.ToString(dt.Rows[y]["Cash_Amount"]) + "</td>");
                                context.Response.Write("<td style='width:10%;text-align:right;' class='righttopborder'>" + Convert.ToString(dt.Rows[y]["Cheque_Amount"]) + "</td>");
                                context.Response.Write("<td style='width:10%;text-align:right;' class='righttopborder'>" + Convert.ToString(dt.Rows[y]["Ecs_Amount"]) + "</td>");
                                context.Response.Write("<td style='width:10%;text-align:right;' class='righttopborder'>" + Convert.ToString(dt.Rows[y]["balance_amount"]) + "</td>");
                                context.Response.Write("<td style='width:10%;text-align:right;' class='righttopborder'>" + Convert.ToString(dt.Rows[y]["AmountToPay"]) + "</td>");
                                context.Response.Write("</tr>");

                                CashAmt += Convert.ToDecimal(dt.Rows[y]["Cash_Amount"] == DBNull.Value ? 0 : dt.Rows[y]["Cash_Amount"]);
                                chequeAmt += Convert.ToDecimal(dt.Rows[y]["Cheque_Amount"] == DBNull.Value ? 0 : dt.Rows[y]["Cheque_Amount"]);
                                EcsAmt += Convert.ToDecimal(dt.Rows[y]["Ecs_Amount"] == DBNull.Value ? 0 : dt.Rows[y]["Ecs_Amount"]);
                                //TotalAmt += Convert.ToDecimal(dt.Rows[y]["AmountToPay"] == DBNull.Value ? 0 : dt.Rows[y]["AmountToPay"]);
                                count++;

                            }
                        }
                        else
                        {
                            context.Response.Write("<tr>");
                            context.Response.Write("<td style='width:5%;text-align:center;' class='righttopborder'>" + count + "</td>");
                            context.Response.Write("<td style='width:45%;text-align:left;' class='righttopborder'>" + Convert.ToString(dt.Rows[y]["Expenditure_Name"]) + "</td>");
                            context.Response.Write("<td style='width:10%;text-align:right;' class='righttopborder'>" + Convert.ToString(dt.Rows[y]["Cash_Amount"]) + "</td>");
                            context.Response.Write("<td style='width:10%;text-align:right;' class='righttopborder'>" + Convert.ToString(dt.Rows[y]["Cheque_Amount"]) + "</td>");
                            context.Response.Write("<td style='width:10%;text-align:right;' class='righttopborder'>" + Convert.ToString(dt.Rows[y]["Ecs_Amount"]) + "</td>");
                            context.Response.Write("<td style='width:10%;text-align:right;' class='righttopborder'>" + Convert.ToString(dt.Rows[y]["balance_amount"]) + "</td>");
                            context.Response.Write("<td style='width:10%;text-align:right;' class='righttopborder'>" + Convert.ToString(dt.Rows[y]["AmountToPay"]) + "</td>");

                            CashAmt += Convert.ToDecimal(dt.Rows[y]["Cash_Amount"] == DBNull.Value ? 0 : dt.Rows[y]["Cash_Amount"]);
                            chequeAmt += Convert.ToDecimal(dt.Rows[y]["Cheque_Amount"] == DBNull.Value ? 0 : dt.Rows[y]["Cheque_Amount"]);
                            EcsAmt += Convert.ToDecimal(dt.Rows[y]["Ecs_Amount"] == DBNull.Value ? 0 : dt.Rows[y]["Ecs_Amount"]);
                            //TotalAmt += Convert.ToDecimal(dt.Rows[y]["AmountToPay"] == DBNull.Value ? 0 : dt.Rows[y]["AmountToPay"]);

                            context.Response.Write("</tr>");
                            count++;
                            if (os - (y + 1) == 0)
                            {
                                //context.Response.Write("</table>");
                                //context.Response.Write("</div>");
                                //context.Response.Write("</div>");
                                //if (dt.Rows.Count > m)
                                //    context.Response.Write("<p style='page-break-after:always'></p>");

                            }
                        }
                    }
                    TotalAmt += CashAmt + chequeAmt + EcsAmt;
                    context.Response.Write("<tr style='font-weight:bold;'><td style='width:10%;text-align:right;' class='righttopborder' colspan='2'>TOTAL</td><td class='righttopborder' align='right'>" + CashAmt + "</td><td class='righttopborder' align='right'>" + chequeAmt + "</td><td class='righttopborder' align='right'>" + EcsAmt + "</td><td class='righttopborder' align='right'></td><td class='righttopborder' align='right'>" + TotalAmt + "</td></tr>");

                    if (os - (y + 1) != 0)
                    {
                        context.Response.Write("</table>");
                        context.Response.Write("</div>");
                        context.Response.Write("</div>");
                    }
                    //// Get DataTable Column's Row 
                    //foreach (DataRow row in dt.Rows)
                    //{
                    //    //Write in new row 
                    //    context.Response.Write("<TR>");
                    //    for (int i = 0; i <= coulumncount - 1; i++)
                    //    {
                    //        context.Response.Write("<Td>");
                    //        context.Response.Write(row[i].ToString());
                    //        context.Response.Write("</Td>");
                    //    }
                    //    context.Response.Write("</TR>");
                    //}

                    #endregion radio2
                }
                else if (RadioVal == "3")
                {
                    #region Radio3

                    decimal TotalBill = 0, TotalPaid = 0;

                    context.Response.Write("<TR style='font-weight:bold;text-align:center;'>");
                    context.Response.Write("<Td>Sr No</td>");
                    context.Response.Write("<Td>Company Name</td>");
                    context.Response.Write("<Td>Company Code</td>");
                    context.Response.Write("<Td>Address</td>");
                    context.Response.Write("<Td>Bill Serial No</td>");
                    context.Response.Write("<Td>Total Bill</td>");
                    context.Response.Write("<Td>Total Amount Paid <br/> To The Company</td>");
                    context.Response.Write("</TR>");

                    for (int y = 0; y < dt.Rows.Count; y++)
                    {
                        context.Response.Write("<TR>");
                        context.Response.Write("<Td>"+(y+1)+"</td>");
                        context.Response.Write("<Td>" + dt.Rows[y]["CompanyExpense_Name"] + "</td>");
                        context.Response.Write("<Td>" + dt.Rows[y]["CompanyExpense_code"] + "</td>");
                        context.Response.Write("<Td>" + dt.Rows[y]["CompanyExpense_Address"] + "</td>");
                        context.Response.Write("<Td>" + dt.Rows[y]["BillNo"] + "</td>");
                        context.Response.Write("<Td>" + dt.Rows[y]["Total Bills"] + "</td>");
                        TotalBill += Convert.ToDecimal(dt.Rows[y]["Total Bills"]);

                        context.Response.Write("<Td>" + dt.Rows[y]["PaidAmount"] + "</td>");
                        TotalPaid += Convert.ToDecimal(dt.Rows[y]["PaidAmount"]);
                        
                        context.Response.Write("</TR>");
                    }

                    context.Response.Write("<TR style='font-weight:bold;'>");
                    context.Response.Write("<Td colspan='6' style='text-align:right;'>Total:</td>");
                    //context.Response.Write("<Td>" + TotalBill + "</td>");
                    context.Response.Write("<Td>" + TotalPaid + "</td>");
                    context.Response.Write("</TR>");

                    #endregion Radio3
                }

                #endregion Code NK

            }
            context.Response.Write("</Table>");
            context.Response.Write("</font>");
            //context.Response.TransmitFile(Server.MapPath(".")+"\\Report_"+DateTime.Now+".xls");
            context.Response.Flush();
            context.Response.End();
        }


    }

}
