<%@ Page Title="" Language="C#" MasterPageFile="~/weblogin/OAP.master" AutoEventWireup="true" CodeFile="OnlineStartingPayment.aspx.cs" Inherits="weblogin_OnlineStartingPayment" %>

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
       .abc {
  margin: auto;
  width: 60%;
  border: 3px solid green;
  padding: 10px;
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
    <script src="../Javascript/json2.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
     <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-ui-1.8.9.custom.min.js"></script>
    <script src="../Javascript/dateInputmask.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery.ajax_upload.0.6.min.js"></script>
    <script src="../Javascript/json2.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-ui-1.8.9.custom.min.js"></script>
    <script src="../Javascript/dateInputmask.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery.ajax_upload.0.6.min.js"></script>
    <link href="../App_Themes/Theme1/datePickerCalender.css" rel="stylesheet" type="text/css" />
    <link href="../App_Themes/StyleSheet.css" rel="stylesheet" type="text/css"></link>
      <link rel="stylesheet" type="text/css" href="../css/jquery.alerts.css" />


 <script src="https://pgtest.atomtech.in/staticdata/ots/js/atomcheckout.js" type="text/javascript"></script>
 <%--<script src="https://psa.atomtech.in/staticdata/ots/js/atomcheckout.js" type="text/javascript"></script>--%>

<script type="text/javascript">
    $(document).ready(function () {
        var hiddenmail = $("#hiddenEmail")[0].value;
        var hiddenMob = $("#hiddensMobile")[0].value;
        var hiddenTokid = $("#hiddensTokid")[0].value;
        // GetDetails(hiddenmail, hiddenMob);
    });
    debugger;
    function GetDetails(hiddenmail, hiddenMob) {
        $.ajax({
            type: "POST",
            url: "OnlineStartingPayment.aspx/StudentDetails",
            data: "{}",
            data: "{Emailid:'" + $("#hiddenEmail")[0].value + "',mobile:'" + $("#hiddensMobile")[0].value + "'}",
            contentType: "application/json;charset=utf-8",
            dataType: "json",
            success: function (msg) {
                debugger;
                $("#txtName").val(JSON.parse(msg.d)[0].Name);
                $("#txtdob").val(JSON.parse(msg.d)[0].DOB);
                $("#txtPhone").val(JSON.parse(msg.d)[0].ContactNo);
                $("#txtMail1").val(JSON.parse(msg.d)[0].EmailId);
                //var Amount = $("#hiddenAmount")[0].value;
                // $("#Amt").html(Amount);
            },
            error: function (msg) {
                //jAlert("Error Occured.Please try Again", "Error Message", function () {
                //    window.location.reload();
                //});
            }
        });
    }
    function rahulOpen() {
        debugger;
        var rb = $("#hiddensTokid")[0].value;
        var mob = $("#hiddensMobile")[0].value;
        var email = $("#hiddenEmail")[0].value;
        const options =
        {
            "atomTokenId": rb,
            "merchId": "554656",
            "custEmail": email,//"sagar.gopale@atomtech.in",
            "custMobile": mob,//"8976286911",
            //"returnUrl": "http://localhost:50903/Response.aspx"
            "returnUrl": "http://localhost:10827/weblogin/Response.aspx"

           // "returnUrl": "https://stanthony.edusofterp.co.in/BackToSchool/Response.aspx"
        }
        let atom = new AtomPaynetz(options, 'uat');
    }
</script>
    <br />
        <br />
      <input type="hidden" id="hiddenEmail" value="<%= Session["EmailID"]%>" />
    <input type="hidden" id="hiddensMobile" value="<%= Session["Mobile"]%>" />
    <input type="hidden" id="hiddensTokid" value="<%= Session["Tok_id"]%>" />
 <div id="Parent" style='margin: auto;width: 80%;border: 3px solid green;'>
<div id='leftTab' style='width: 22%; display:none; float: left;'>
    <br />
            <table class="data-table" style="font-size: medium; font-weight: bold;" id="table2">
                <tr>
                    <td>
                        Basic Information <span style="color: Red;">*</span> &nbsp; &#10004;
                    </td>
                </tr>
                <tr>
                    <td>
                        Education Qualification <span style="color: Red;">*</span> &nbsp; &#10004;
                    </td>
                </tr>
              
                <tr>
                    <td>
                       Occupation <span style="color: Red;">*</span> &nbsp; &#10004;
                    </td>
                </tr>
                <tr>
                    <td>
                       HOW CAN YOU MAKE AN IMPACT <span style="color: Red;">*</span> &nbsp; &#10004;
                    </td>
                </tr>
                
                <tr>
                    <td  style="background-color: #80ff80;">
                        Payment Details <span style="color: Red;">*</span> 
                    </td>
                </tr>
            </table>              
        </div>
     <center>
         <br />
    <table id="Add" style="background-color: #ffffe1; width:50%;" class="data-table" border="1px solid">
        <tr>
            <td class="col-sm-2" align="right" style="width: 15%; color:Blue;">  Name           
            </td> 
              <td align="center" style="width: 270px;">
                  <input id="txtName" class="form-control input-sm" style="width: 200px;" disabled="disabled" />                
            </td>
            <td style="width: 270px; color:Blue;" align="right" class="col-sm-2">
                Date of Birth
            </td>
            <td align="center" style="width: 270px;">
                 <input id="txtdob" class="form-control input-sm" style="width: 200px;" disabled="disabled" />               
            </td>           
        </tr>       
        <tr>            
            <td style="width: 270px; color:Blue;" align="right" class="col-sm-2">
                Phone
            </td>
            <td align="center" style="width: 270px;">
                <input id="txtPhone" class="form-control input-sm" style="width: 200px;" disabled="disabled" />
            </td>
            <td style="width: 270px;color:Blue; " align="right" class="col-sm-2">
                Email
            </td>
            <td align="center" style="width: 270px;">
                 <input id="txtMail1" class="form-control input-sm" style="width: 200px;" disabled="disabled" />               
            </td>  
        </tr>       
        <tr>
            <td style="width: 270px; color:Blue;" align="right" class="col-sm-2">
                Amount
            </td>
            <td colspan='4' style="padding-left:50px;">
            <label style='font-size:x-large;color:Red' id='Amt' >200.00</label>
            </td>
        </tr>                           
        <tr>
            <td colspan='5' align="center">                
                <asp:Button ID="btmpay" Text="PAY NOW" runat="server" OnClientClick="rahulOpen(); return false"  style="border:none;font-size:20px; height:36px;width:119px;background-color:#07EBF5;border-radius:20px;" />
     
            </td>
        </tr>
    </table>
         <br />
         </center>
     </div>
</asp:Content>

