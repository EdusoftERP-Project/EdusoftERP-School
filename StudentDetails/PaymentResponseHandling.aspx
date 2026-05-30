<%@ Page Title="" Language="C#" MasterPageFile="~/StudentDetails/Details.master" AutoEventWireup="true" CodeFile="PaymentResponseHandling.aspx.cs" Inherits="StudentDetails_PaymentResponseHandling" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

<link href="../App_Themes/datepicker.css" rel="stylesheet" type="text/css" />
    <script src="../Javascript/json2.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
     <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-ui-1.8.9.custom.min.js"></script>
    <script src="../Javascript/dateInputmask.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery.ajax_upload.0.6.min.js"></script>
    <link href="../App_Themes/Theme1/datePickerCalender.css" rel="stylesheet" type="text/css" />
    <link href="../App_Themes/StyleSheet.css" rel="stylesheet" type="text/css"></link>
    <link rel="stylesheet" type="text/css" href="../css/jquery.alerts.css" />
    <style>
        a
        {
            color: #E8FAFA;
        }
        a:hover
        {
            color: #ABD5DA;
            text-decoration: none;
        }
        #g24
        {
            color: Navy;
        }
         .fancybox-custom .fancybox-skin
        {
            -box-shadow: 0 0 50px #222;
        }
    </style>
  <style>
        .ui-datepicker
        {
            font-size: 10pt !important;
            border-radius: 0px;
        }
        .ui-corner-all
        {
            border-radius: 0px;
            padding: 0px;
            margin: 0px;
        }
       
    </style>
     <script src="../Javascript/json2.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-ui-1.8.9.custom.min.js"></script>
    <script src="../fancyapps/lib/jquery.mousewheel-3.0.6.pack.js" type="text/javascript"></script>
    <link rel="stylesheet" type="text/css" href="../fancyapps/source/jquery.fancybox.css?v=2.1.5"
        media="screen" />
    <script src="../fancyapps/source/jquery.fancybox_singlesms.js" type="text/javascript"></script>
        <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-ui-1.8.9.custom.min.js"></script>
    <script src="../fancyapps/lib/jquery.mousewheel-3.0.6.pack.js" type="text/javascript"></script>
    <link rel="stylesheet" type="text/css" href="../fancyapps/source/jquery.fancybox.css?v=2.1.5"
        media="screen" />
    <script src="../fancyapps/source/jquery.fancybox_singlesms.js" type="text/javascript"></script>
     <script src="../fancyapps/source/jquery.fancybox_singlesms.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-ui-1.8.9.custom.min.js"></script>
    <script src="../Javascript/dateInputmask.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery.ajax_upload.0.6.min.js"></script>
    <link href="../App_Themes/Theme1/datePickerCalender.css" rel="stylesheet" type="text/css" />
<link href="../App_Themes/datepicker.css" rel="stylesheet" type="text/css" />
    <script src="../Javascript/json2.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
     <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-ui-1.8.9.custom.min.js"></script>
    <script src="../Javascript/dateInputmask.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery.ajax_upload.0.6.min.js"></script>
    <link href="../App_Themes/Theme1/datePickerCalender.css" rel="stylesheet" type="text/css" />
    <link href="../App_Themes/StyleSheet.css" rel="stylesheet" type="text/css"></link>
    <link rel="stylesheet" type="text/css" href="../css/jquery.alerts.css" />
    
        <link href="../App_Themes/datepicker.css" rel="stylesheet" type="text/css" />
    <script src="../Javascript/json2.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-ui-1.8.9.custom.min.js"></script>
    <script src="../Javascript/dateInputmask.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery.ajax_upload.0.6.min.js"></script>
    <link href="../App_Themes/Theme1/datePickerCalender.css" rel="stylesheet" type="text/css" />
    <link href="../App_Themes/StyleSheet.css" rel="stylesheet" type="text/css"></link>
      <link rel="stylesheet" type="text/css" href="../css/jquery.alerts.css" />
             <script type="text/javascript" language="javascript">
                 $(document).ready(function () {
                     debugger;
                     //  var string_url = "https://biz.aggrepaypayments.com/archana?StudentCode=" + $('#txtapplicant')[0].value + "&FeePaid=" + $('#txtpaidfee')[0].value + "&Receipt_No=" + $('#Hiddenreceipt')[0].value;


                     getoption();


                 });

                 function getoption() {
                     debugger;
                     var Transationid = '<%= Session["idddd"]%>';
                     var pageno1 = '<%= Session["pageno1"]%>';

                     if (Transationid == '0') {
                         if (pageno1 == '3') {
                             window.setTimeout(function () {
                                 location.href = "../StudentDetails/OnlineStartingPayment.aspx";
                             }, 5000);
                         } else if (pageno1 == '9') {
                             window.setTimeout(function () {
                                 location.href = "../StudentDetails/OnlineStartingPayment.aspx";
                             }, 5000);
                         } else if (pageno1 == '10') {
                             window.setTimeout(function () {
                                 location.href = "../StudentDetails/OnlineStartingPayment.aspx";
                             }, 5000);
                         }
                         else if (pageno1 == '11') {
                             window.setTimeout(function () {
                                 location.href = "../StudentDetails/OnlineStartingPayment.aspx";
                             }, 5000);
                         }

                     }
                     else {
                         window.setTimeout(function () {
                             debugger;

                             location.href = "../StudentDetails/OnlineStartingPayment.aspx";
                         }, 3000);

                     }
                 }
                 
                  
     </script>    
  
<%--===========================================================JavaScript=================================================================--%>

<%--===========================================================HTML=================================================================--%>

<div style='background:pink;width:70%;top:40%;left:50%;margin:10%;margin-left:15%;' align="center">
<input type="hidden" id="hidd" value="<%= Session["Transationid"]%>"/>
<input type="hidden" id="hidden3" value="<%= Session["idddd"]%>"/>
<input type="hidden" id="hidden4" value="<%= Session["date"]%>"/>
<input type="hidden" id="hidden1" value="<%= Session["sucessss"]%>"/>
<input type="hidden" id="hidden2" value="<%= Session["phonemsg"]%>"/>
<center>
<br/>
<table style="width: 100%;"><tr><td colspan="2">
<asp:Label ID="Label1" style='font-size:xx-large;padding:30%;' runat="server" Text="Waiting For Message"></asp:Label></td><td></td></tr>
<tr><td colspan="2" style="    /* margin-left: 143px; */">

<asp:Label ID="Label2" style='font-size:x-large;' runat="server" Text=""></asp:Label></td>
<td></td></tr>
<tr><td colspan="2" style=""></td><td></td></tr>
<%--<tr><td colspan="2"></td><td></td></tr>
<tr><td colspan="2"></td><td></td></tr>
<tr><td colspan="2"></td><td></td></tr>--%>
<tr><td colspan="2">
<asp:Label ID="Label3" style='font-size:x-large;margin-left: 75px;color: red;' runat="server" Text=""></asp:Label></td><td></td>
</tr>
</table>
<br/>
</center>
</div>

</asp:Content>

