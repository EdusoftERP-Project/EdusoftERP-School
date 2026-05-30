using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Raise_Ticket_TicketManagementReport : System.Web.UI.Page
{           
    DataTable dataTable=new DataTable();
    OperationClass AruOC = new OperationClass();
    protected void Page_Load(object sender, EventArgs e)
    {
        Session["Date"] = DateTime.Now.ToString("dd/MM/yyyy");
        TextStartDate.Text = DateTime.Now.ToString("dd/MM/yyyy");
        TextTillDate.Text = DateTime.Now.ToString("dd/MM/yyyy");
        
    }

    protected void OnPageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        GridView1.PageIndex = e.NewPageIndex;
        this.BindGetData();
    }
    void BindGetData()
    {
        DateTime date = new DateTime();
        if (TextStartDate.Text != "null" && TextStartDate.Text != "" && TextStartDate.Text != "dd/MM/yyyy" && TextStartDate.Text != null)
        {
            date = DateTime.ParseExact(TextStartDate.Text, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
            TextStartDate.Text = date.ToString("MM/dd/yyyy");
        }
        else
        {
            TextStartDate.Text = null;
        }
        if (TextTillDate.Text != "null" && TextTillDate.Text != "" && TextTillDate.Text != "dd/MM/yyyy" && TextTillDate.Text != null)
        {
            date = DateTime.ParseExact(TextTillDate.Text, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
            TextTillDate.Text = date.ToString("MM/dd/yyyy");
        }
        else
        {
            TextTillDate.Text = null;
        }
        string[] AruName = { "@Start_Date", "@Till_Date" };
        object[] AruVal = { TextStartDate.Text, TextTillDate.Text };
        dataTable = AruOC.Arvind_Returndt("Arvind_GetTicketManagementReportsData", AruName, AruVal);
        GridView1.DataSource = dataTable;
        GridView1.DataBind();
    }
    protected void Btn_GetData(object sender, EventArgs e)
    {
        DateTime date = new DateTime();
        if (TextStartDate.Text != "null" && TextStartDate.Text != "" && TextStartDate.Text != "dd/MM/yyyy" && TextStartDate.Text != null)
        {
            date = DateTime.ParseExact(TextStartDate.Text, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
            TextStartDate.Text = date.ToString("MM/dd/yyyy");
        }
        else
        {
            TextStartDate.Text = null;
        }
        if (TextTillDate.Text != "null" && TextTillDate.Text != "" && TextTillDate.Text != "dd/MM/yyyy" && TextTillDate.Text != null)
        {
            date = DateTime.ParseExact(TextTillDate.Text, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
            TextTillDate.Text = date.ToString("MM/dd/yyyy");
        }
        else
        {
            TextTillDate.Text = null;
        }
        string[] AruName = { "@Start_Date", "@Till_Date" };
        object[] AruVal = { TextStartDate.Text , TextTillDate.Text };
        dataTable = AruOC.Arvind_Returndt("Arvind_GetTicketManagementReportsData", AruName, AruVal);
        GridView1.DataSource = dataTable;
        GridView1.DataBind();
        TextStartDate.Text = "";
        TextTillDate.Text = "";
    }   
}