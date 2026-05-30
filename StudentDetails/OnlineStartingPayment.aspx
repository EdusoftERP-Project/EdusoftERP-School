<%@ Page Title="" Language="C#" MasterPageFile="~/StudentDetails/Details.master" AutoEventWireup="true" CodeFile="OnlineStartingPayment.aspx.cs" Inherits="StudentDetails_OnlineStartingPayment" %>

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

<script type="text/javascript">
    $(document).ready(function () {
        GetDetails();
    });

    function GetDetails() {
        $.ajax({
            type: "POST",
            url: "OnlineStartingPayment.aspx/StudentDetails",
            data: "{}",
            contentType: "application/json;charset=utf-8",
            dataType: "json",
            success: function (msg) {
                debugger;
                $("#txtsurname").val(JSON.parse(msg.d)[0].lastname);
                $("#txtname").val(JSON.parse(msg.d)[0].firstname);
                $("#txtfathername").val(JSON.parse(msg.d)[0].fathername);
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

 <div id="Parent" style='width: 100%; padding: 10px;'>
<div id='leftTab' style='width: 20%; float: left; padding: 20px;'>
            <table class="data-table" style="    margin-top: -9%;width: 100%; font-size: medium; font-weight: bold;
                height: 200px;" id="table2">
                <tr>
                    <td>
                        Applicant Details <span style="color: Red;">*</span> &nbsp; &#10004;
                    </td>
                </tr>
                <tr>
                    <td>
                        Parent's Details <span style="color: Red;">*</span> &nbsp; &#10004;
                    </td>
                </tr>
              
                <tr>
                    <td>
                       sibling Details <span style="color: Red;">*</span> &nbsp; &#10004;
                    </td>
                </tr>

                <tr>
                    <td  style="background-color: #80ff80;">
                        Payment Details <span style="color: Red;">*</span> 
                    </td>
                </tr>
            </table>
               <table class="data-table" style="width: 100%; font-size: 11pt; font-weight: bold;"
                id="table4">
                <tr>
                    <td style="color: red;" height="70">
                        HELP SECTION
                    </td>
                </tr>
                <tr>
                    <td style="color: Green;">
                        Fill in the applicants information. Fields Marked with asteric <span style="color: Red;">
                            *</span> are compulsory. Your Application will only be considered complete when
                        all the asteric marked fields are filled correctly.
                        <br />
                        <br />
                        <span style="color: Blue;">आवेदकों की जानकारी भरें।<span style="color: Red;">
                            *</span> लाल निसान के साथ चिह्नित फ़ील्ड
                            अनिवार्य हैं। आपके आवेदन को केवल तभी पूरा माना जाएगा जब सभी तारांकित चिह्नित फ़ील्ड
                            सही ढंग से भरे गए हों।</span>
                             <br />
                        <br />
                             <span style="color: Blue;">अर्जदारांची माहिती भरा. एस्टरिक <span style="color: Red;">
                            *</span> सह चिन्हांकित केलेली फील्ड अनिवार्य आहेत.
                              जेव्हा सर्व अ‍ॅस्ट्रिक चिन्हांकित फील्ड योग्य प्रकारे भरली जातात तेव्हाच आपला अर्ज पूर्ण मानला जाईल.</span>
                    </td>
                </tr>
            </table>
        </div>

    <table id="Add" align="center" style="background-color: #ffffe1; width:80%;" class="data-table" border="1px solid">
        <tr>
            <td class="col-sm-2" align="right" style="width: 15%; color:Blue;">
                Applicant
            </td>
            <td style="width: 138px; display:none;">
                <input id="txtapplicant" class="form-control input-sm" style="width: 200px; background-color: #FFFFCC;" disabled="disabled" />
            </td>
            <td style="width: 270px" align="center">
                <input id="txtsurname" class="form-control input-sm" style="width: 200px;" disabled="disabled" />
            </td>
            <td style="width: 270px" align="center">
                <input id="txtname" class="form-control input-sm" style="width: 200px;" disabled="disabled" />
            </td>
            <td align="center" style="width: 270px;">
                <input id="txtfathername" class="form-control input-sm" style="width: 200px;" disabled="disabled" />
            </td>
        </tr>
        <tr>
            <td></td>
            <td style="width: 270px; color:Red;" align="center" class="col-sm-2">
                SurName&nbsp;&nbsp;
            </td>
            <td style="width: 270px; color:Red;" align="center" class="col-sm-2">
                &nbsp;&nbsp; Student Name&nbsp;&nbsp;
            </td>
            <td style="width: 270px; color:Red;" align="center" class="col-sm-2">
                &nbsp;&nbsp; Father Name&nbsp;&nbsp;
            </td>
        </tr>
        <tr>
            <td style="width: 270px; display:none;" align="right" class="col-sm-2">
                Email&nbsp;&nbsp;
            </td>
            <td align="center" style="width: 270px; display:none;">
                <input id="txtMail" class="form-control input-sm" style="width: 200px; background-color: #FFFFCC; display:none;" disabled="disabled" />
            </td>
            <td style="width: 270px; color:Blue;" align="right" class="col-sm-2">
                Phone&nbsp;&nbsp;
            </td>
            <td align="center" style="width: 270px;">
                <input id="txtPhone" class="form-control input-sm" style="width: 200px;" disabled="disabled" />
            </td>
            <td style="width: 270px; color:Blue;" align="right" class="col-sm-2">
                Pin Code&nbsp;&nbsp;
            </td>
            <td align="center" style="width: 270px;">
                <input id="txtPinCode" class="form-control input-sm" style="width: 200px;" disabled="disabled" />
            </td>
        </tr>
        <tr>
            <td style="width: 270px; display:none;" align="right" class="col-sm-2">
                Address&nbsp;&nbsp;
            </td>
            <td align="center" style="width: 270px; display:none;">
                <textarea rows='3' cols='10' style="width: 200px; background-color: #FFFFCC;" class="form-control input-sm" id='txtAddr' ></textarea>
            </td>
            
        </tr>
        <tr>
            <td style="width: 270px; color:Blue;" align="right" class="col-sm-2">
                Amount&nbsp;&nbsp;
            </td>
            <td colspan='4' style="padding-left:50px;">
            <label style='font-size:x-large;color:Red' id='Amt' >100.00</label>
            </td>
        </tr>
        <tr>
            <td colspan='5' align="center">
                <asp:Button ID="submit" class="button" runat="server" Text="PAY NOW" onclick="submit_Click" />
            </td>
        </tr>
    </table>
     </div>
</asp:Content>

