<%@ Page Title="" Language="C#" MasterPageFile="~/ParentsLogin/Student.master" AutoEventWireup="true" CodeFile="PaymentConfirmation.aspx.cs" Inherits="ParentsLogin_PaymentConfirmation" %>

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

<%--===========================================================JavaScript=================================================================--%>

<script type="text/javascript">

    $(document).ready(function () {
        GetDetails();
    });

    function GetDetails() {
        $.ajax({
            type: "POST",
            url: "PaymentConfirmation.aspx/StudentDetails",
            data: "{}",
            contentType: "application/json;charset=utf-8",
            dataType: "json",
            success: function (msg) {
                $("#txtapplicant").val(JSON.parse(msg.d)[0].Student_Code);
                $("#txtsurname").val(JSON.parse(msg.d)[0].Surname);
                $("#txtname").val(JSON.parse(msg.d)[0].Name);
                $("#txtfathername").val(JSON.parse(msg.d)[0].Father_Name);
                $("#txtMail").val(JSON.parse(msg.d)[0].Email);
                $("#txtPhone").val(JSON.parse(msg.d)[0].Phone);
                $("#txtAddr").val(JSON.parse(msg.d)[0].Res_Address);
                $("#txtPinCode").val(JSON.parse(msg.d)[0].ZipCode);
                var Amount = $("#hiddenAmount")[0].value;
                $("#Amt").html(Amount);
            },
            error: function (msg) {
                jAlert("Error Occured.Please try Again", "Error Message", function () {
                    window.location.reload();
                });
            }
        });
    }


    

</script>

<%--===========================================================HTML=================================================================--%>

<form runat="server">

<input type="hidden" id="hiddenAmount" value="<%= Session["Amount"]%>"/>

    <table id="Add" align="center" style="background-color: #ffffe1;" class="data-table" border="1px solid">
        <tr>
            <td class="col-sm-2" align="right" style="width: 15%">
                Applicant
            </td>
            <td style="width: 138px">
                <input id="txtapplicant" class="form-control input-sm" style="width: 200px; background-color: #FFFFCC;" disabled="disabled" />
            </td>
            <td style="width: 270px" align="center">
                <input id="txtsurname" class="form-control input-sm" style="width: 200px; background-color: #FFFFCC;" disabled="disabled" />
            </td>
            <td style="width: 270px" align="center">
                <input id="txtname" class="form-control input-sm" style="width: 200px; background-color: #FFFFCC;" disabled="disabled" />
            </td>
            <td align="center" style="width: 270px;">
                <input id="txtfathername" class="form-control input-sm" style="width: 200px; background-color: #FFFFCC;" disabled="disabled" />
            </td>
        </tr>
        <tr>
            <td colspan='2'>
            </td>
            <td style="width: 270px" align="center" class="col-sm-2">
                SurName&nbsp;&nbsp;
            </td>
            <td style="width: 270px" align="center" class="col-sm-2">
                &nbsp;&nbsp; Student Name&nbsp;&nbsp;
            </td>
            <td style="width: 270px" align="center" class="col-sm-2">
                &nbsp;&nbsp; Father Name&nbsp;&nbsp;
            </td>
        </tr>
        <tr>
            <td style="width: 270px" align="right" class="col-sm-2">
                Email&nbsp;&nbsp;
            </td>
            <td align="center" style="width: 270px;">
                <input id="txtMail" class="form-control input-sm" style="width: 200px; background-color: #FFFFCC;" disabled="disabled" />
            </td>
            <td style="width: 270px" align="center" class="col-sm-2">
                Phone&nbsp;&nbsp;
            </td>
            <td align="center" style="width: 270px;">
                <input id="txtPhone" class="form-control input-sm" style="width: 200px; background-color: #FFFFCC;" disabled="disabled" />
            </td>
        </tr>
        <tr>
            <td style="width: 270px" align="right" class="col-sm-2">
                Address&nbsp;&nbsp;
            </td>
            <td align="center" style="width: 270px;">
                <textarea rows='3' cols='10' style="width: 200px; background-color: #FFFFCC;" class="form-control input-sm" id='txtAddr' ></textarea>
            </td>
            <td style="width: 270px" align="center" class="col-sm-2">
                Pin Code&nbsp;&nbsp;
            </td>
            <td align="center" style="width: 270px;">
                <input id="txtPinCode" class="form-control input-sm" style="width: 200px; background-color: #FFFFCC;" disabled="disabled" />
            </td>
        </tr>
        <tr>
            <td style="width: 270px" align="right" class="col-sm-2">
                Amount&nbsp;&nbsp;
            </td>
            <td colspan='4'>
            <label style='font-size:x-large;color:Red' id='Amt' >0</label>
            </td>
        </tr>
        <tr>
            <td colspan='5' align="center">
                <%--<input class="button" id="btnsubmit" value="PAY NOW" type="button" onclick="fninsertFeesDetails();"  />--%>
                <asp:Button ID="submit" class="button" runat="server" Text="PAY NOW" onclick="submit_Click" />
            </td>
        </tr>
    </table>

</form>

</asp:Content>

