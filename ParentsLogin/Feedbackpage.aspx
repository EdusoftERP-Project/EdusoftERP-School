<%@ Page Title="" Language="C#" MasterPageFile="~/ParentsLogin/Student.master" AutoEventWireup="true"
    CodeFile="Feedbackpage.aspx.cs" Inherits="ParentsLogin_Feedbackpage" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">   

        <link href="../App_Themes/navmenu.css" rel="stylesheet" type="text/css" />
    <link href="../App_Themes/Theme1/datePickerCalender.css" rel="stylesheet" type="text/css" />
    <link rel="stylesheet" type="text/css" href="../App_Themes/jquery-ui-1.8.9.custom.css" />
    <link href="../App_Themes/jquery.alerts.css" rel="stylesheet" type="text/css" />
    <link rel="SHORTCUT ICON" href="../signumlogo.ico" />
    <link href="../App_Themes/StyleSheet.css" rel="stylesheet" type="text/css" />
    <link href="../css/jquery-ui-1.9.2.custom.min.css" rel="stylesheet" type="text/css">
    </link>
    <script src="../Javascript/json2.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-ui-1.8.9.custom.min.js"></script>
    <script src="../Javascript/dateInputmask.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery.ajax_upload.0.6.min.js"></script>
    <link href="../App_Themes/Theme1/datePickerCalender.css" rel="stylesheet" type="text/css" />
    <link href="../App_Themes/StyleSheet.css" rel="stylesheet" type="text/css"></link>
    <link href="../App_Themes/datepicker.css" rel="stylesheet" type="text/css" />
    <link href="../bower_components/bootstrap/dist/css/bootstrap.min.css" rel="stylesheet"
        type="text/css" />
        <link href="src/jAlert-v3.css" rel="stylesheet" />
    <style type="text/css">
        .header
        {
            color: #ffffff;
            font-size: 27px;
            padding: 10px;
            text-align: center;
        }
        
        .bigicon
        {
            font-size: 35px;
            color: #36A0FF;
            text-align: center;
        }
    </style>
    <script type="text/javascript" language="javascript">

        function insertdetails() {
            debugger;
            if ($('#fname').val() == "") {
                jAlert('Please Insert Name', 'Information Message', function (r) {
                    $('#fname').focus();
                });
                return;
            }
            var ListDetails = [
            $('#fname')[0].value,
            $('#email')[0].value,
            $('#phone')[0].value,
            $('#message')[0].value
            ];
            var jsonText = JSON.stringify({ ilist: ListDetails });

            $.ajax({
                type: "POST",
                data: jsonText,
                url: "Feedbackpage.aspx/insertDetails",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    if (msg != "") {
                        if (msg.d != "" && msg.d != null) {
                            if (msg.d == "100") {
                                alert('Your message has been sent successfully');
                            }
                        }
                    }
                    else {
                        alert('Your message not sent');
                    }
                },
                error: function (msg) {
                    alert('Error occured');
                }
            });
        }
        function fnNumericvalidation(control) {
            $(control).bind('keydown', function (e) {
                var key = e.which;
                if ((key >= 48 && key <= 57) && key != 192 && key != 187 && key != 189 ||
                (key >= 96 && key <= 105) || (key == 8) || (key == 9) ||
                (key == 12) || (key == 27) || (key == 37) || (key == 39) || (key == 46)) {
                    return true;
                }
                else {
                    return false;
                }
            });
        }
        //        function isEmail(email) {
        //            var regex = /^([a-zA-Z0-9_.+-])+\@(([a-zA-Z0-9-])+\.)+([a-zA-Z0-9]{2,4})+$/;
        //                        return regex.test(email);
        //                        jAlert('Please Enter Proper Email Id.', 'Information Message')
        //        }   
//        $('#fname').keydown(function (e) {
//            if (e.shiftKey || e.ctrlKey || e.altKey) {
//                e.preventDefault();
//            } else {
//                var key = e.keyCode;
//                if (!((key == 8) || (key == 32) || (key == 46) || (key >= 35 && key <= 40) || (key >= 65 && key <= 90))) {
//                    e.preventDefault();
//                }
//            }
        //        });
        function cleartextbox() {
            $('#fname')[0].value = "";
            $('#email')[0].value = "";
            $('#phone')[0].value = "";
            $('#message')[0].value = "";
        }
    </script>
    <div class="container">
        <div class="row">
            <div class="col-md-12">
                <div class="well well-sm">
                    <form class="form-horizontal" method="post">
                    <fieldset>
                        <legend class="text-center header"><b>Your Feedback Please!</b></legend>
                        <div class="form-group">
                            <span class="col-md-1 col-md-offset-2 text-center"><span class="glyphicon glyphicon-user btn-lg">
                            </span></span>
                            <div class="col-md-8">
                                <input id="fname" name="name" type="text" placeholder="Your Full Name" class="form-control input-sm"/   >
                            </div>
                        </div>
                        <div class="form-group">
                            <span class="col-md-1 col-md-offset-2 text-center"><span class="glyphicon glyphicon-envelope btn-lg">
                            </span></span>
                            <div class="col-md-8">
                                <input id="email" name="email" type="text" placeholder="Email Address" class="form-control input-sm"/>
                            </div>
                        </div>
                        <div class="form-group">
                            <span class="col-md-1 col-md-offset-2 text-center"><span class="glyphicon glyphicon-earphone btn-lg">
                            </span></span>
                            <div class="col-md-8">
                                <input id="phone" name="phone" type="text" placeholder="Phone" class="form-control input-sm"
                                    maxlength="10" onkeydown="fnNumericvalidation(this)"/>
                            </div>
                        </div>
                        <div class="form-group">
                            <span class="col-md-1 col-md-offset-2 text-center"><span class="glyphicon glyphicon-hand-right btn-lg">
                            </span></span>
                            <div class="col-md-8">
                                <textarea class="form-control input-sm" id="message" name="message" placeholder="Enter your massage for us here. We will get back to you within 2 business days."
                                    rows="7"></textarea>
                            </div>
                        </div>
                        <div class="form-group">
                            <div class="col-md-12 text-center">
                                <button type="button" class="btn btn-primary btn-lg" id="btnsubmit" onclick="insertdetails(this)">
                                    Submit</button>
                                <button type="button" class="btn btn-primary btn-lg" id="btnclear" onclick="cleartextbox(this)">
                                    Clear</button>
                            </div>
                        </div>
                    </fieldset>
                    </form>
                </div>
            </div>
        </div>
    </div>
</asp:Content>
