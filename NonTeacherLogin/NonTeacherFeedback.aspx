<%@ Page Title="" Language="C#" MasterPageFile="~/NonTeacherLogin/NonTeacherMaster.master" AutoEventWireup="true" CodeFile="NonTeacherFeedback.aspx.cs" Inherits="NonTeacherLogin_NonTeacherFeedback" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content><asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
    <script src="../Javascript/jquery-ui-1.8.9.custom.min.js" type="text/javascript"></script>
    <link href="../App_Themes/StyleSheet.css" rel="stylesheet" type="text/css" />
    <link href="../css/bootstrap.min.css" rel="stylesheet" type="text/css" />

    <script src="../Content/Script/DefaultScript.js" type="text/javascript"></script>
    <script src="../Javascript/json2.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-ui-1.8.9.custom.min.js"></script>
    <script src="../Javascript/dateInputmask.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery.ajax_upload.0.6.min.js"></script>
    <link href="../Content/css/jquery-ui-1.8.9.custom.css" rel="stylesheet" type="text/css" />
    <link href="../Content/css/JAlertUI.css" rel="stylesheet" type="text/css" />
    <link href="../Content/css/custom.css" rel="stylesheet" type="text/css" />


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
        function clear() {
            debugger;
            $('#name')[0].value = "";
            $('#mail')[0].value = "";
            $('#phone')[0].value = "";
            $('#message')[0].value = "";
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


        function insertdetails() {
            debugger;
            if ($('#name')[0].value == "" || $('#name')[0].value == null) {
                jAlert('Please Insert Name', 'Information Message', function (r) {
                    $('#fname').focus();
                });
            }
            var ListDetails = [
            $('#name')[0].value,
            $('#mail')[0].value,
            $('#phone')[0].value,
            $('#message')[0].value
            ];
            var jsonText = JSON.stringify({ ilist: ListDetails });

            $.ajax({
                type: "POST",
                data: jsonText,
                url: "FeedbackTeachers.aspx/insertDetails",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    if (msg != "") {
                        if (msg.d != "" && msg.d != null) {
                            if (msg.d == "100") {
                                jAlert('Your message has been send.', 'Information Message', function (r) {

                                });
                                return;
                            }
                        }
                    }
                    else {
                        jAlert('Your message has not been send.', 'Information Message', function (r) {

                        });
                        return;
                    }
                },
                error: function (msg) {
                    jAlert('Error Description', 'Error Message', function (r) {

                    });
                    return;

                }
            });
        }



        
         
         </script>

   <body>
   <div style= "width: 95%;">
                    <form class="form-horizontal" method="post">
                        <h3 style="height: 20px; text-align:center; padding-bottom: 15px;padding-top: 25px;color:Black;"><b>Your Feedback Please!</b></h3>
                        <div class="form-group">
                            <span class="col-md-1 col-md-offset-2 text-center"><span class="glyphicon glyphicon-user btn-lg" style='color:Black;'>
                            </span></span>
                            <div class="col-md-8">
                                <input id="name" name="name" type="text" placeholder="Your Full Name" class="form-control input-sm"/   >
                            </div>
                        </div>
                        <div class="form-group">
                            <span class="col-md-1 col-md-offset-2 text-center"><span class="glyphicon glyphicon-envelope btn-lg" style='color:Black;'>
                            </span></span>
                            <div class="col-md-8">
                                <input id="mail" name="email" type="text" placeholder="Email Address" class="form-control input-sm" text-transform: "lowercase;"/>
                            </div>
                        </div>
                        <div class="form-group">
                            <span class="col-md-1 col-md-offset-2 text-center"><span class="glyphicon glyphicon-earphone btn-lg" style='color:Black;'>
                            </span></span>
                            <div class="col-md-8">
                                <input id="phone" name="phone" type="text" placeholder="Phone" class="form-control input-sm"
                                    maxlength="10" onkeydown="fnNumericvalidation(this)"/>
                            </div>
                        </div>
                        <div class="form-group">
                            <span class="col-md-1 col-md-offset-2 text-center"><span class="glyphicon glyphicon-hand-right btn-lg" style='color:Black;'>
                            </span></span>
                            <div class="col-md-8">
                                <textarea class="form-control input-sm" id="message" name="message" placeholder="Enter your feedback message."
                                    rows="7"></textarea>
                            </div>
                        </div>

                       <div class="form-group">
                            <div class="col-md-12 text-center">
                                <button type="button" class="btn btn-primary btn-lg" id="btnsubmit" onclick="insertdetails(this)">
                                    Submit</button>
                                <button type="button" class="btn btn-primary btn-lg" id="btnclear" onclick="window.location.reload();">
                                    Clear</button>
                              
                            </div>
                        </div>
        
   </body>
</asp:Content>

