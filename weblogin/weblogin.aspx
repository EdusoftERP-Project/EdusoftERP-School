<%@ Page Language="C#" AutoEventWireup="true" CodeFile="weblogin.aspx.cs" Inherits="weblogin_weblogin" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Login Form</title>
    <meta charset="UTF-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <meta http-equiv="X-UA-Compatible" content="ie=edge" />
      <link rel="stylesheet" href="style.css" />
</head>
<body style="background-color: rgb(59 96 134 / 47%);">
    <form id="form1" runat="server" class="form">
          <input type="hidden" id="hiddenStudentID" value="<%= Session["StudentID"]%>" />
        <input type="hidden" id="hiddenMobile" value="<%= Session["Mobile"]%>" />
        <input type="hidden" id="hiddenEmailID" value="<%= Session["EmailID"]%>" />
        <input type="hidden" id="hiddenclass_name" value="<%= Session["class_name"]%>" />
        <input type="hidden" id="hiddenclass_ID" value="<%= Session["class_ID"]%>" />
        
            <section class="container">
                
       <header><h2  style="color: #2213ca;">Login Form</h2></header>
   
   <br>

        <div class="input-box">
          <label>User Name</label>
          <input id="txtUserName" type="text" placeholder="Enter Username" autocomplete="off" required />
        </div>
             
         

       
             <div class="input-box">
          <label>Enter Password</label>

                 	<input id="txtPassword" type="password" placeholder="Password" maxlength="10"   required />
        </div>
                  <button type="button" class="login100-form-btn"  id="Button3" onclick="return fnRequiredLogin();">Login</button>       
<%--                <input type='button' style="height: 55px;width: 100%;color: #fff;font-size: 1rem;font-weight: 400;margin-top: 30px;border: none;cursor: pointer;   transition: all 0.2s ease;   background: rgb(130, 106, 251);" value='Submit' id="Save" onclick='Wife();'/>  --%>
                
                <span class="label-input100">Or Register For New User <span class="txt1"><a href="../weblogin/Registration.aspx" style=" color:Blue;" class="txt2">Register
						</a></span> </span>
                <div style=" padding-top: 15px; font-size: 10pt;">   Acadmic Year: <span id="spanacadmicYear"> </span> </div>
               <div>Powered By: <span style=" font-weight:bold;color:blue;">E</span><span style="font-weight:bold;color:blue;"><a href="https://edusofterp.in/" target="_blank" style="font-weight:bold;color:blue;"/>dusoft</span><span style="font-weight:bold;color:orange;">ERP</span>   </div>

    </section>
      <div align="center" id="wait" style="display: none;">    
           <div id="ChaleKy" style="width: 100vw;height: 100vh;position: fixed;top: 0px;left: 0px;z-index: 1000;display: flex;justify-content: center;align-items: center;background-color: rgba(0, 0, 0, 0.5);">
        <img src="../img/loader.gif" style="width: 80px; height: 80px;"></div>
    </div>
    </form>
</body>  
    <script type="text/javascript" src="../Javascript/json2.js"></script>
    <script src="../Javascript/jquery-1.7.1.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-ui-1.8.9.custom.min.js"></script>
    <script type="text/javascript" src="../Javascript/dateInputmask.js"></script>
    <script src="../Javascript/jquery-1.10.2.min.js" type="text/javascript"></script>
    <script src="../Javascript/bootstrap.min.js" type="text/javascript"></script>    
    
    <script src="../js/jquery.js" type="text/javascript"></script>    
    <script src="../js/jquery-ui.min.js" type="text/javascript"></script>

    
<script src="../bower_components/jquery/jquery.min.js" type="text/javascript"></script>
<script src="../bower_components/bootstrap/dist/js/bootstrap.min.js" type="text/javascript"></script>

    <link href="https://ajax.googleapis.com/ajax/libs/jqueryui/1.12.1/themes/ui-lightness/jquery-ui.css" rel='stylesheet'> 
       <script src= "https://ajax.googleapis.com/ajax/libs/jquery/3.1.1/jquery.min.js" >     </script>       
    <script src= "https://ajax.googleapis.com/ajax/libs/jqueryui/1.12.1/jquery-ui.min.js" >     </script> 
    <script src="../Javascript/json2.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-ui-1.8.9.custom.min.js"></script>    
    <script type="text/javascript" src="../Javascript/jquery.alerts.js"></script>

     <script src="https://cdn.jsdelivr.net/npm/sweetalert2@11"></script>
    <script src="https://cdnjs.cloudflare.com/ajax/libs/sweetalert/2.1.2/sweetalert.min.js"> </script>
       <script language="javascript" type="text/javascript">
           $(function () {
               //$('input').bind('keypress', function (event) {
               //    var regex = new RegExp("^([1-zA-Z0-1@.\s]{1,255})$");
               //    var key = String.fromCharCode(!event.charCode ? event.which : event.charCode);
               //    if (!regex.test(key)) {
               //        event.preventDefault();
               //        return false;
               //    }
               //});
           });
           window.history.forward();
           function noBack() { window.history.forward(); }


           $(document).ready(function () {
               BindAcadmicyear();
               (function ($) {
                   $.support.placeholder = ('placeholder' in document.createElement('input'));
               })(jQuery);


               //fix for IE7 and IE8
               $(function () {
                   if (!$.support.placeholder) {
                       $("[placeholder]").focus(function () {
                           if ($(this).val() == $(this).attr("placeholder")) $(this).val("");
                       }).blur(function () {
                           if ($(this).val() == "") $(this).val($(this).attr("placeholder"));
                       }).blur();

                       $("[placeholder]").parents("form").submit(function () {
                           $(this).find('[placeholder]').each(function () {
                               if ($(this).val() == $(this).attr("placeholder")) {
                                   $(this).val("");
                               }
                           });
                       });
                   }
               });
               $('#wait').hide();
               $("#txtUserName")[0].value = "";
               $("#txtUserName").keypress(function (e) {
                   if (e.which == 13) {
                       if ($("#txtUserName")[0].value != "") {
                           $("#txtPassword").focus();
                       }
                   }
               });
               $("#txtPassword").keypress(function (e) {
                   debugger;
                   if (e.which == 13) {
                       if ($("#txtPassword")[0].value != "") {
                           if ($('#txtPassword')[0].value == "admin") {
                               $('#btnSignIn').focus();
                               fnRequiredLogin();
                           }
                           else {
                               $('#btnSignIn').focus();
                               //RequiredLogin();
                               Login();
                           }
                       }
                   }
               });
               $("#txtUserName").focus();
           });
           function fnRequiredLogin() {
               var Isvalid = true;
               if (LTrim(RTrim($('#txtUserName')[0].value)) == '') {              
                   Swal.fire({
                       icon: 'warning',
                       title: 'Information Message',
                       text: 'Please enter user name',
                       showCancelButton: false,
                       confirmButtonText: 'OK'
                   }).then(() => {
                       $("#txtUserName")[0].value = "";
                       $('#txtUserName').focus();
                   });
                   Isvalid = false;
                   return
               }
               else if (LTrim(RTrim($('#txtPassword')[0].value)) == '') {
                   //jAlert('Please enter password', 'Information Message', function (r) {
                   //    $("#txtPassword")[0].value = "";
                   //    $('#txtPassword').focus();
                   //    Isvalid = false;
                   //});
                   Swal.fire({
                       icon: 'warning',
                       title: 'Information Message',
                       text: 'Please enter Password',
                       showCancelButton: false,
                       confirmButtonText: 'OK'
                   }).then(() => {
                       $("#txtpass")[0].value = "";
                       $('#txtpass').focus();
                   });
                   Isvalid = false;
                   return
               }
               if (Isvalid) {
                   Login();
               }
           }
           function LTrim(value) {
               var re = /\s*((\S+\s*)*)/;
               return value.replace(re, "$1");
           }

           function RTrim(value) {
               var re = /((\s*\S+)*)\s*/;
               return value.replace(re, "$1");
           }


           function BindAcadmicyear() {
               debugger;
               $.ajax
                   ({
                       type: "POST",

                       url: "weblogin.aspx/BindAcadmicyear",
                       data: "{}",
                       contentType: "application/json; charset=utf-8",
                       dataType: "json",
                       success: function (msg) {
                           debugger;

                           document.getElementById("spanacadmicYear").innerHTML = msg.d;

                       },
                       error: function () {
                           jAlert('Error occured.', 'Information Message', function (r) {

                           });
                           return
                       }
                   });
           }


           function Login() {
               debugger;
               $('#wait').show();
               $.ajax
                   ({
                       type: "POST",
                       //url: "login.aspx/SignIn",
                       //data: "{UserName:'" + $('#txtUserName')[0].value + "',Password:'" + $('#txtPassword')[0].value + "'}",
                       url: "weblogin.aspx/CheckLogIN",
                       data: "{UserName:'" + $('#txtUserName')[0].value + "',Password:'" + $('#txtPassword')[0].value + "',DropVal:'" + $('#ddlUser option:selected').val() + "'}",
                       contentType: "application/json; charset=utf-8",
                       dataType: "json",
                       success: function (msg) {
                           debugger; $('#wait').hide();
                           switch (msg.d) {
                               case 300:
                                   jAlert('No access given to user, please contact to administrator.', 'Information Message', function (r) {
                                       $('#txtUserName').focus();
                                   });
                                   return
                                   break;
                               case 100:
                                   //window.location = "homeuser.aspx";
                                   //window.location.replace('SecurtyAlert.aspx')
                                   window.location.replace('StudentDetails/ApplicantDetails.aspx')
                                   break;
                               case 50:
                                   window.location = "Changepassword/ChangePassword.aspx?username=" + $('#txtUserName')[0].value;
                                   break;
                               case 1:
                                   //window.location.replace('SecurtyAlert.aspx')
                                   //window.location.replace('../StudentDetails/Onlineadmission.aspx?UserID=' + <%= Session["StudentID"]%>' +'&Mobile=' + <%= Session["Mobile"]%> +'&EmailID=' + <%= Session["EmailID"]%> +'&ClassName=' + <%= Session["class_name"]%> +'ClassID=' + <%= Session["class_ID"]%> +'')
                               window.location.replace('../StudentDetails/Onlineadmission.aspx?UserID=' + encodeURIComponent('<%= Session["StudentID"] %>') +
                                       '&Mobile=' + encodeURIComponent('<%= Session["Mobile"] %>') +
                                   '&EmailID=' + encodeURIComponent('<%= Session["EmailID"] %>') + 
                         '&ClassName=' + encodeURIComponent('<%= Session["class_name"] %>') + 
                                   '&ClassID=' + encodeURIComponent('<%= Session["class_ID"] %>'));
                                   //window.location.replace('../StudentDetails/Onlineadmission.aspx?UserID=' + $("#hiddenStudentID").val() +
                                   //    '&Mobile=' + $("#hiddenMobile").val() +
                                   //    '&EmailID=' + $("#hiddenEmailID").val() +
                                   //    '&ClassName=' + $("#hiddenclass_name").val() +
                                   //    '&ClassID=' + $("#hiddenclass_ID").val());
                                   break;
                               case 2:
                                   window.location.replace('StudentDetails/FatherDetails.aspx')
                                   break;
                               case 3:
                                   window.location.replace('StudentDetails/MotherDetails.aspx')
                                   break;
                               case 4:
                                   //window.location.replace('StudentDetails/BrotherAndSisterDetails.aspx')
                                   window.location.replace('../ProcessComplete.aspx')
                                   break;
                               case 5:
                                   window.location.replace('StudentDetails/BrotherAndSisterDetails.aspx')
                                   break;
                               case 6:
                                   window.location.replace('../ProcessComplete.aspx')
                                   break;
                               case -1:                                  
                                   Swal.fire({
                                       icon: 'info',
                                       title: 'Information Message',
                                       text: 'Wrong User Name Enter',
                                       showCancelButton: false,
                                       confirmButtonText: 'OK'
                                   }).then(() => {
                                       $("#txtUserName")[0].value = "";
                                       $('#txtUserName').focus();
                                   });
                                   return
                                   break;
                               case -2:                                
                                   Swal.fire({
                                       icon: 'info',
                                       title: 'Information Message',
                                       text: 'Wrong Password Enter',
                                       showCancelButton: false,
                                       confirmButtonText: 'OK'
                                   }).then(() => {
                                       $("#txtPassword")[0].value = "";
                                       $('#txtPassword').focus();
                                   });
                                   return
                                   break;
                               case -10:
                                   //jAlert('Sorry Link is Expired Please Contact to Administrator', 'Information Message', function (r) {
                                   //    location.reload();
                                   //    Clear();
                                   //});
                                   Swal.fire({
                                       icon: 'info',
                                       title: 'Information Message',
                                       text: 'Sorry,This link has been expired for admission form',
                                       showCancelButton: false,
                                       confirmButtonText: 'OK'
                                   }).then(() => {
                                       location.reload();
                                   });                                                            
                                   return
                                   break;
                               case -3:
                                   Swal.fire({
                                       icon: 'warning',
                                       title: 'Information Message',
                                       text: 'Something went wrong. Please try again.',
                                       showCancelButton: false,
                                       confirmButtonText: 'OK'
                                   }).then(() => {
                                       location.reload();
                                   });
                                   return
                                   break;

                           }
                       },
                       error: function () {
                           Swal.fire({
                               icon: 'warning',
                               title: 'Information Message',
                               text: 'Something went wrong. Please try again.',
                               showCancelButton: false,
                               confirmButtonText: 'OK'
                           }).then(() => {
                               $('#txtUserName').focus();
                           });                          
                           return
                       }
                   });
           }

           function RequiredLogin11() {
               window.location = "aboutsignum/Aboutedusofterp.aspx";
               // <a href="aboutsignum/Aboutedusofterp.aspx">aboutsignum/Aboutedusofterp.aspx</a>
           }
           function RequiredLogin2() {
               window.location = "aboutsignum/Featureedusoft.aspx";
               //<a href="aboutsignum/Featureedusoft.aspx">aboutsignum/Featureedusoft.aspx</a>
           }
           function RequiredLogin3() {
               window.location = "aboutsignum/Help.aspx";
           }
           function RequiredLogin() {
               debugger;

               var Isvalid = true;
               if (LTrim(RTrim($('#txtUserName')[0].value)) == '') {
                   jAlert('Please enter user name', 'Information Message', function (r) {
                       $("#txtUserName")[0].value = "";
                       $('#txtUserName').focus();
                       Isvalid = false;
                   });
                   return
               }
               else if (LTrim(RTrim($('#txtPassword')[0].value)) == '') {
                   jAlert('Please enter password', 'Information Message', function (r) {
                       $("#txtPassword")[0].value = "";
                       $('#txtPassword').focus();
                       Isvalid = false;
                   });
                   return
               }
               if (Isvalid) {
                   studentLogin();
               }
           }
           function LTrim(value) {
               var re = /\s*((\S+\s*)*)/;
               return value.replace(re, "$1");
           }

           function RTrim(value) {
               var re = /((\s*\S+)*)\s*/;
               return value.replace(re, "$1");
           }
           function studentLogin() {
               $.ajax
                   ({
                       type: "POST",
                       url: "weblogin.aspx/studentSignIn",
                       data: "{UserName:'" + $('#txtUserName')[0].value + "',Password:'" + $('#txtPassword')[0].value + "'}",
                       contentType: "application/json; charset=utf-8",
                       dataType: "json",
                       success: function (msg) {
                           debugger;
                           switch (msg.d) {
                               case 400:
                                   window.location = "ParentsLogin/Parentslogin.aspx";
                                   break;
                               case -1:
                                   jAlert('Invalid user name enter', 'Information Message', function (r) {
                                       $("#txtUserName")[0].value = "";
                                       $('#txtUserName').focus();
                                   });
                                   return
                                   break;
                               case -2:
                                   jAlert('Invalid password enter', 'Information Message', function (r) {
                                       $("#txtPassword")[0].value = "";
                                       $('#txtPassword').focus();
                                   });
                                   return
                                   break;
                               case -3:
                                   jAlert('Error occured, plz try again.', 'Information Message', function (r) {
                                       $('#txtUserName').focus();
                                   });
                                   return
                                   break;
                           }
                       },
                       error: function () {
                           jAlert('Error occured.', 'Information Message', function (r) {
                               $('#txtUserName').focus();
                           });
                           return
                       }
                   });
           }


           function fnOnclickchangepassword() {
               if ($('#txtUserName')[0].value != "")
                   window.location = "Changepassword/ChangePassword.aspx?username=" + $('#txtUserName')[0].value;
               else
                   jAlert('Please enter user name.', 'Information Message', function (r) {
                       $('#txtUserName').focus();
                   });
               {
                   return
               }
           }
           function fnOnclickforgetpassword() {
               if ($('#txtUserName')[0].value != "") {
                   window.location = "Home/ForgetPassword_new.aspx?username=" + $('#txtUserName')[0].value;
                   jAlert('Mail Successfully Sent.', 'Information Message', function (r) {
                       $('#txtUserName').focus();
                   });
                   return
               }
               else {
                   jAlert('Please enter user name.', 'Information Message', function (r) {
                       $('#txtUserName').focus();
                   });
                   return
               }
           }
       </script>
</html>
