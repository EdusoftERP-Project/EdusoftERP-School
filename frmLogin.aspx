<%@ page language="C#" AutoEventWireup="true" CodeFile="frmLogin.cs" Inherits="frmLogin"  %>



<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" style="display: flex; justify-content: center;">
<head id="Head1" runat="server">
    <link rel="stylesheet" href="css/bootstrap.min.css" />
    <script type="text/javascript" src="Javascript/jquery-1.7.1.min.js"></script>
    <script type="text/javascript" src="Javascript/jquery.alerts.js"></script>
    <link rel="stylesheet" type="text/css" href="App_Themes/jquery.alerts.css" />
    <link href="bower_components/style.css" rel="stylesheet" type="text/css" />
     <link rel="stylesheet" href="css/font-awesome.min.css">
    <script src="Javascript/jquery-ui-1.8.9.custom.min.js" type="text/javascript"></script>

    <link rel="stylesheet" href="https://cdn.jsdelivr.net/npm/bootstrap-icons@1.11.3/font/bootstrap-icons.min.css">

     <link rel='stylesheet' href='https://use.fontawesome.com/releases/v5.2.0/css/all.css'>
<link rel='stylesheet' href='https://use.fontawesome.com/releases/v5.2.0/css/fontawesome.css'>


    <style>


        @media screen and (min-device-width:1001px) {


            #emergency{


                position: relative;

                top: 30px;
                right: 5px;
            }

            #images{
                position: relative;
                top: 59px;



            }

            #Button3{
                position: relative;
                bottom: 89px;


            }

        }














        html {
  height: 100%;
}
body {
  margin:0;
  padding:0;
  font-family: sans-serif;
  background: linear-gradient(#141e30, #243b55);
}

.login-box {
  position: relative;
 top: 45%;
 left: 64%;
  width: 500px;
  padding: 75px;
  transform: translate(-50%, -50%);
  background: #785bf8;
  box-sizing: border-box;
  box-shadow: 0 15px 25px rgba(0,0,0,.6);
  border-radius: 10px;

  z-index: 1;

}

.login-box1 {
  position: relative;
 
  left: 28%;

  width: 500px;
  padding: 75px;
  transform: translate(-50%, -50%);
  background: #785bf8;
  box-sizing: border-box;
  box-shadow: 0 15px 25px rgba(0,0,0,.6);
  border-radius: 10px;



  bottom: 45%;
   








}























.login-box h2 {
  margin: 0 0 30px;
  padding: 0;
  color: #fff;
  text-align: center;
}

.login-box .user-box {
  position: relative;
}

.login-box .user-box input {
  width: 100%;
  padding: 10px 0;
  font-size: 16px;
  color: #fff;
  margin-bottom: 30px;
  border: none;
  border-bottom: 1px solid #fff;
  outline: none;
  background: transparent;
}
.login-box .user-box label {
  position: absolute;
  top:0;
  left: 0;
  padding: 10px 0;
  font-size: 16px;
  color: #fff;
  pointer-events: none;
  transition: .5s;
}

.login-box .user-box input:focus ~ label,
.login-box .user-box input:valid ~ label {
  top: -20px;
  left: 0;
  color: #03e9f4;
  font-size: 12px;
}

#Button3
{
  background-color: #808080;
  color: black;
  border-radius:5px;
  font-weight: bold;
  border: 2px solid #fffff; 
}

.login-box form button {
  position: relative;
  display: inline-block;
  padding: 10px 20px;
  color: #03e9f4;
  font-size: 16px;
  text-decoration: none;
  text-transform: uppercase;
  overflow: hidden;
  transition: .5s;
  margin-top: 40px;
  letter-spacing: 4px
}

.login-box button:hover {
  background: #03e9f4;
  color: #fff;
  border-radius: 5px;
  box-shadow: 0 0 5px #03e9f4,
              0 0 25px #03e9f4,
              0 0 50px #03e9f4,
              0 0 100px #03e9f4;
}

.login-box button span {
  position: absolute;
  display: block;
}

.login-box a span:nth-child(1) {
  top: 0;
  left: -100%;
  width: 100%;
  height: 2px;
  background: linear-gradient(90deg, transparent, #03e9f4);
  animation: btn-anim1 1s linear infinite;
}

@keyframes btn-anim1 {
  0% {
    left: -100%;
  }
  50%,100% {
    left: 100%;
  }
}

.login-box a span:nth-child(2) {
  top: -100%;
  right: 0;
  width: 2px;
  height: 100%;
  background: linear-gradient(180deg, transparent, #03e9f4);
  animation: btn-anim2 1s linear infinite;
  animation-delay: .25s
}


a{

    color: #000000 !important;

}

@keyframes btn-anim2 {
  0% {
    top: -100%;
  }
  50%,100% {
    top: 100%;
  }
}

.login-box a span:nth-child(3) {
  bottom: 0;
  right: -100%;
  width: 100%;
  height: 2px;
  background: linear-gradient(270deg, transparent, #03e9f4);
  animation: btn-anim3 1s linear infinite;
  animation-delay: .5s
}

@keyframes btn-anim3 {
  0% {
    right: -100%;
  }
  50%,100% {
    right: 100%;
  }
}

.login-box a span:nth-child(4) {
  bottom: -100%;
  left: 0;
  width: 2px;
  height: 100%;
  background: linear-gradient(360deg, transparent, #03e9f4);
  animation: btn-anim4 1s linear infinite;
  animation-delay: .75s
}

@keyframes btn-anim4 {
  0% {
    bottom: -100%;
  }
  50%,100% {
    bottom: 100%;
  }
}
    
body  {
  background-image: url("Images/bookbirdsb.gif");
 
}
</style>
    <script language="javascript" type="text/javascript">



        $(document).ready(function () {
            debugger;

            const params = new URLSearchParams(window.location.search);
            if (params.get("HostingVerify") === "1") {
                jAlert('Hosting Expired, Please Renew.', 'Information Message', function (r) { });                
                params.delete("HostingVerify");
                const newUrl = window.location.pathname +
                    (params.toString() ? "?" + params.toString() : "");
                window.history.replaceState({}, document.title, newUrl);
                return
            }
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
            $('#ppolicy').click(function () {
                $('.first').toggleClass('half').delay(600).fadeIn(100);
                $('.new-content').toggleClass('half');
            });
            $('#Pterm').click(function () {
                $('.first').toggleClass('half').delay(600).fadeIn(100);
                $('.new-content').toggleClass('half');
            });
            $('#RCpolicy').click(function () {
                $('.first').toggleClass('half').delay(600).fadeIn(100);
                $('.new-content').toggleClass('half');
            });
            $('#Contactus').click(function () {
                $('.first').toggleClass('half').delay(600).fadeIn(100);
                $('.new-content').toggleClass('half');
            });
            $('#aboutus').click(function () {
                debugger;

                let url = "../Home/loginpage/AboutUs.aspx";
                let height = 448;
                let width = 600;
                var left = (screen.width - width) / 1;
                var top = (screen.height - 474) / 2;
                var newWindow = window.open(url, "center window", 'resizable = yes, width=' + width + ', height=' + height + ', top=' + top + ', left=' + left);
            });
            $('#ppolicy').click(function () {


                let url = "../Home/loginpage/PPolicy.aspx";
                let height = 448;
                let width = 600;
                var left = (screen.width - width) / 1;
                var top = (screen.height - 474) / 2;
                var newWindow = window.open(url, "center window", 'resizable = yes, width=' + width + ', height=' + height + ', top=' + top + ', left=' + left);
            });
            $('#Pterm').click(function () {


                let url = "../Home/loginpage/TermCondition.aspx";
                let height = 448;
                let width = 600;
                var left = (screen.width - width) / 1;
                var top = (screen.height - 474) / 2;
                var newWindow = window.open(url, "center window", 'resizable = yes, width=' + width + ', height=' + height + ', top=' + top + ', left=' + left);
            });
            $('#RCpolicy').click(function () {


                let url = "../Home/loginpage/Refund.aspx";
                let height = 448;
                let width = 600;
                var left = (screen.width - width) / 1;
                var top = (screen.height - 474) / 2;
                var newWindow = window.open(url, "center window", 'resizable = yes, width=' + width + ', height=' + height + ', top=' + top + ', left=' + left);
            });
            $('#Contactus').click(function () {


                let url = "../Home/loginpage/ContactUs.aspx";
                let height = 448;
                let width = 600;
                var left = (screen.width - width) / 1;
                var top = (screen.height - 474) / 2;
                var newWindow = window.open(url, "center window", 'resizable = yes, width=' + width + ', height=' + height + ', top=' + top + ', left=' + left);
            });

            $('#Payment_Flow').click(function () {


                let url = "../Home/loginpage/PaymentFlow.aspx";
                let height = 448;
                let width = 600;
                var left = (screen.width - width) / 1;
                var top = (screen.height - 474) / 2;
                var newWindow = window.open(url, "center window", 'resizable = yes, width=' + width + ', height=' + height + ', top=' + top + ', left=' + left);

            });

            sessionStorage.setItem("menuaccess", null);
        });

        function fnRequiredLogin() {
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


        function Login() {
            debugger;
            $.ajax
                ({
                    type: "POST",
                    //url: "frmlogin.aspx/SignIn",
                    //data: "{UserName:'" + $('#txtUserName')[0].value + "',Password:'" + $('#txtPassword')[0].value + "'}",
                    url: "frmlogin.aspx/CheckLogIN",
                    data: "{UserName:'" + $('#txtUserName')[0].value + "',Password:'" + $('#txtPassword')[0].value + "',DropVal:'" + $('#ddlUser option:selected').val() + "'}",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        debugger;
                        switch (msg.d) {

                            case 200:
                                jAlert('No menu assign to user, please contact to administrator.', 'Information Message', function (r) {
                                    $('#txtUserName').focus();
                                    window.location = "../Studentgetlink.aspx";
                                    window.close();
                                });
                                return
                                break;
                            case 300:
                                jAlert('No access given to user, please contact to administrator.', 'Information Message', function (r) {
                                    $('#txtUserName').focus();
                                });
                                return
                                break;
                            case 301:
                                jAlert('You have left the organization. Login access is denied. Please contact the administrator.', 'Information Message', function () {
                                    $('#txtUserName').focus();
                                });
                                return; break;
                            case 100:
                               window.location = "Home/HomPg.aspx";
                                /*window.location = "Home/HomeDashboard";*/
                                break;



                            case 50:
                                window.location = "Changepassword/ChangePassword.aspx?username=" + $('#txtUserName')[0].value;
                                break;
                            case 400:
                                //window.location = "Students_Login/StudentHome.aspx";
                                window.location = "ParentsLogin/Parentslogin.aspx";
                                break;
                            case 800:
                                window.location = "ParentsLogin/Parentslogin.aspx";
                                break;
                            case 600:
                                window.location = "TeachersLogin/TeacherHome.aspx";
                                break;
                            case 500:
                                window.location = "NonTeacherLogin/NonTeacherHome.aspx";
                                break;

                            case 9600:
                                jAlert('Hosting Expired, Please Renew.', 'Information Message', function (r) { });
                                return
                                break;
                            case 9601:
                                jAlert('One day to Expire Hosting, Please Renew.', 'Information Message', function (r) { window.location = "Home/HomPg.aspx"; });
                                //  return
                                break;
                            case 9602:
                                jAlert('Two days to Expire Hosting, Please Renew.', 'Information Message', function (r) { window.location = "Home/HomPg.aspx"; });
                                //  return
                                break;
                            case 9603:
                                jAlert('Three days to Expire Hosting, Please Renew.', 'Information Message', function (r) { window.location = "Home/HomPg.aspx"; });
                                // return
                                break;
                            case 9604:
                                jAlert('Five days to Expire Hosting, Please Renew.', 'Information Message', function (r) { window.location = "Home/HomPg.aspx"; });
                                // return
                                break;
                            case 9605:
                                jAlert('Ten days to Expire Hosting, Please Renew.', 'Information Message', function (r) { window.location = "Home/HomPg.aspx"; });
                                //  return
                                break;


                            case -1:
                                jAlert('Invalid user name enter', 'Information Message', function (r) {
                                    $("#txtUserName")[0].value = "";
                                    $('#txtUserName').focus();
                                });
                                return
                                break;
                            case -2:
                                jAlert('Wrong password enter', 'Information Message', function (r) {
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
                    url: "frmlogin.aspx/studentSignIn",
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
                                jAlert('Wrong password enter', 'Information Message', function (r) {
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

    <style>
         @media (min-width:1079.200px) and (max-width: 1226.360px){


              #btnToggle{
                  left: 190px !important;
              }


              .login-box{

                 


                  width: 380px !important;
  
    height: 400px !important;

                  top: 30% !important;
              }

              .login-box1{
                  left: 30% !important;

                  width: 430px !important;
    height: 480px !important;

                  bottom: 50% !important;
              }



         }


        @media (min-width:1349px) and (max-width: 1498.890px) {

             .login-box{

                  top: 36% !important;
              }

              .login-box1{

                  bottom: 54% !important;
              }

        }



          @media (min-width:1226.360px) and (max-width: 1349px) {
              #con1{

                  padding-right: 0px !important;
    padding-left: 0px !important;
    left: 28px !important;
              }

              #vcon{

                  top: 74% !important;
              }


              #btnToggle{
                  left: 190px !important;
              }


              .login-box{

                  left: 65% !important;


                  width: 380px !important;
  
    height: 400px !important;

                  top: 30% !important;
              }

              .login-box1{
                  left: 32% !important;

                  width: 430px !important;
    height: 480px !important;

                  bottom: 50% !important;
              }

 
}









         @media  (max-width: 1199px) {
 #vcon{
     left:0px !important;

     right: 36% !important;
 }



      
        @media (min-width:2023.500px) and (max-width: 2698px) {
  #links { 
      position:relative;
    bottom: 20px;
  }
}



        @media (min-width: 992px) and (max-width: 1199px) {
  .login-box1 {
    left: 31% !important; /* Adjust width as needed */
  }

  .login-box{

      left: 72% !important;
  }
}


         

  @media  (max-width: 1000px) {

      #mylinks{

          left:16% !important;

      }


      #vcon{
          top: 100% !important;
          width: 300px !important;
      }


  .login-box1 {
    left: 34% !important;
    bottom: 80px !important;/* Adjust width as needed */
  }
  .login-box{

      left: 34% !important;
      bottom: 17px;
      top: 2vh;
      height: 406px !important;

  }

  #Button3{

      bottom: 53px !important;
  }


   #con1 {
                position: absolute !important;
                left: 25% !important;
                top: 30vh !important;
            }


 







}

 





 
    @media  (min-width:     1241.820px) {



  #con1{

 bottom: 5% !important;
 top:0px !important;

  }

}


    @media  (min-width:    1366px) {



  #con1{

   top:0% !important;


  }

}



    @media  (min-width:   1517.780px) {



  #con1{

   top:5% !important;


  }

}



   


    
    @media  (min-width:    1821.330px) {



  #con1{

   top:10% !important;


  }

}







   

    
    @media  (min-width:   2049px) {



  #con1{

   top:20% !important;


  }

}
 
 

    @media  (min-width:2732px) {



  #con1{

      position: absolute;
  
    top: 25% !important;


  }




}











   @media  (min-width:  4098px) {



  #con1{

      position: absolute;
  
    top: 30% !important;


  }



}











           
   
     

        

    </style>


</head>















 <%--new login page--%>
    <body style="background-color:white ;background-attachment: fixed; background-position: center center; background-size:100%" onload="noBack();" 
	onpageshow="if (event.persisted) noBack();" onunload="">
    <div class="container" id="con1" style="position: relative;left: 5%;top: 10%;height: 500px;">
        
        <br />
        <br />
        <br />
    <div class="login-box" style="background-color: white; width: 400px;padding-top: 0px; height:450px">   
        <div style="padding-bottom: 25px; padding-top:20px;">
        <center><img src="Images/Picture3.png" alt="Logo" height="100" id="images" width="100" style="border-radius: 20px;"/></center></div>
  
  
        
   
            <br />
      
        <div>
        
        
        <form id="emergency">





            
        <style> 

           .input-container {
  display: -ms-flexbox; /* IE10 */
  display: flex;
  width: 100%;
  margin-bottom: 15px;
}

.icon {
  padding: 10px;
 
  color: white;
  min-width: 50px;
  text-align: center;
}

.input-field {
  width: 100%;
  padding: 10px;
  outline: none;
}







/* Set a style for the submit button */
            .btn {
                background-color: dodgerblue;
                color: white;
                padding: 15px 20px;
                border: none;
                cursor: pointer;
                width: 100%;
                opacity: 0.9;
            }

            .btn:hover {
                opacity: 1;
            }


           .login-box #btnToggle:hover {
            background: transparent !important;
           box-shadow: none;
        }





        </style>

    <div class="input-container">






        &nbsp;  &nbsp;  &nbsp; 

        <span class="ic" style="width: 38px;border-radius:5px 0 0 5px;border-right: none;position: relative;left: 2px;box-shadow: 0 0 5px rgb(41 128 185 / 50%);border: transparent;">  <img src="img/imglog/profile.png" style="padding-right: 20px;padding-left: 10px;padding-bottom: 7px;width:10px;height:40px" class="icon " alt="Remove this image" />
  </span>
        
          
      <input id="txtUserName" type="text"  class="input-field" autocomplete="off" placeholder=" Input Your User ID" name="" required="" style="font-family: Book Antiqua; border-radius: 0px 5px 5px 0px;border-left: none;;box-shadow: 0 0 5px rgb(41 128 185 / 50%);border: transparent;"/>
      
    </div>




    <div class="input-container">
          &nbsp;  &nbsp;  &nbsp;  
       <span class="" style=";box-shadow: 0 0 5px rgb(41 128 185 / 50%);border: transparent;border-radius:5px 0 0 5px;border-right: none;position: relative;left: 2px;width: 38px;">   <img src="img/imglog/padlock.png" style="width:10px;height:40px;padding-left: 8px;padding-right: 18px;" class="icon " alt="Remove this image" /> </span>
        
      <input id="txtPassword" type="password"  autocomplete="off" placeholder=" Input Your Password" class="input-field" name="" required="" style="font-family: Book Antiqua; border-radius: 0px 5px 5px 0px;border-left: none;;box-shadow: 0 0 5px rgb(41 128 185 / 50%);border: transparent;"/>
     
    </div>
 <button type="button" id="btnToggle" class="toggle" style="position: relative;bottom: 93px;left: 200px;background: transparent;border: none;"><i id="eyeIcon" style="color: #5a8e6b;" class="fa fa-eye-slash"></i></button>
       <div style=" padding-right:14px; display:none;">
                <select id="ddlUser" style="width:141px; height:38px; border-radius: 6px;" >
                    <option value="1" selected>SCHOOL TEAM</option>
                    <option value="3">PARENT</option>
                    <option value="2">TEACHER</option>
                </select>
      </div>
     
<center><button type="button"  style="font-family: Book Antiqua; background-color: #194fd9;border: none;  margin-top: 15px; height: 42px; color:white;" id="Button3"onclick="return fnRequiredLogin();"><i class="bi bi-door-open"></i>Log in </button></center>
      <span></span>
      <span></span>
      <span></span>
      <span></span>
      
  </form>
    
    
         
        </div>
        </div>




        <script>

            let passwordInput = document.getElementById('txtPassword'),
                toggle = document.getElementById('btnToggle'),
                icon = document.getElementById('eyeIcon');
            function togglePassword() {
                if (passwordInput.type === 'password') {

                    passwordInput.type = 'text';


                    icon.classList.remove('fa-eye-slash');
                    icon.classList.add('fa-eye');
                } else {
                    // Switch to password type and hide the password
                    passwordInput.type = 'password';


                    icon.classList.remove('fa-eye'); // 
                    icon.classList.add('fa-eye-slash'); // 
                }
            }

            function checkInput() {
                //if (passwordInput.value === '') {
                //toggle.style.display = 'none';
                //toggle.innerHTML = 'show';
                //  passwordInput.type = 'password';
                //} else {
                //  toggle.style.display = 'block';
                //}
            }

            toggle.addEventListener('click', togglePassword, false);
            passwordInput.addEventListener('keyup', checkInput, false);


        </script>







       <%--      -------------------------------------------------    container 2 starts --------------------------------------------------------%>








        <div class="login-box1" style="background-image: url('img/imglog/bg1.jpeg');width: 450px;height: 530px;background-size: 470px;">   






        <div style="padding-bottom: 25px; padding-top:20px;position: relative;top: 110px;right: 12px;">
        <center>    <span style="padding-left:50px; color:#ffff; font-weight:bold; font-family:Cambria; font-size:25px;"><b>WELCOME!</b></span>  </center>
            
            <center style="width: 350px;position: relative;right: 20px;top: 10px;">    <span style="padding-left:39px; color:#ffff; font-weight:bold; font-family:Book Antiqua;font-size: 16px; "><b>EdusoftERP High School & Junior College <br />SSC Affiliated</b></span>  </center>
        </div>
  
  
          
            <br /><br />



            <div id="vcon" style="padding-left: 0px;position: relative;top: 80%;left: 20%; width:600px">

                <div class="row" style="position: relative;top: 20px;display:flex">

                    

<%--                     <div  style="padding-right: 0px; padding-left: 0px;font-family: Book Antiqua;">  <a id='Pterm' href="#"  style="color:#ffffff;font-size: 13px;font-weight: bold;"> <img src="img/imglog/terms.png" style="width:10px;height:35px;filter: invert(1) brightness(2);padding-right: 10px;padding-left: 22px;padding-bottom: 12px;padding-top: 12px;" class="icon " alt="Remove this image" />Terms & Condition</a> </div>
                    
                      <div  style="padding-right: 0px; padding-left: 0px;width: 130px;font-family: Book Antiqua;"> <a id='aboutus' href="#" style="color:#ffffff;font-size: 13px;font-weight: bold;">  <img src="img/imglog/info.png" style="width:10px;height:35px;filter: invert(1) brightness(2);padding-right: 10px;padding-left: 22px;padding-bottom: 12px;padding-top: 12px;" class="icon " alt="Remove this image" />About Us</a> </div>
                     <div style="padding-right: 0px; padding-left: 0px;width: 160px;font-family: Book Antiqua;"><a id='ppolicy' href="#"  style="color:#ffffff;font-size: 13px;position: relative;right: 1px;font-weight: bold;"> <img src="img/imglog/privacy.png" style="width:10px;height:35px;filter: invert(1) brightness(2);padding-right: 10px;padding-left: 22px;padding-bottom: 12px;padding-top: 12px;" class="icon " alt="Remove this image" /> Privacy Policy</a>  </div>
                    <div  style="padding-right: 0px; padding-left: 0px;width: 130px;font-family: Book Antiqua;"> <a id='Contactus' href="#" style="color:#ffffff;font-size: 13px;position: relative;left: 28px;font-weight: bold;"> <img src="img/imglog/contact-mail.png" style="width:10px;height:35px;filter: invert(1) brightness(2);padding-right: 10px;padding-left: 22px;padding-bottom: 12px;padding-top: 12px;" class="icon " alt="Remove this image" />Contact Us</a> </div>
                      <div  style="padding-right: 0px; padding-left: 0px;width: 140px;font-family: Book Antiqua;"><a id='RCpolicy' href="#"  style="color:#ffffff;font-size: 13px;position: relative;font-weight: bold;"> <img src="img/imglog/cashback.png" style="width:10px;height:35px;filter: invert(1) brightness(2);padding-right: 10px;padding-left: 22px;padding-bottom: 12px;padding-top: 12px;" class="icon " alt="Remove this image" />R & C Policy</a>  </div>
                        <div  style="padding-right: 0px; padding-left: 0px;width: 150px;font-family: Book Antiqua;"> <a id='Payment_Flow' href="#" style="color:#ffffff;font-size: 13px;position: relative;left: 50px;font-weight: bold;"><img src="img/imglog/operation.png" style="width:10px;height:35px;filter: invert(1) brightness(2);padding-right: 10px;padding-left: 22px;padding-bottom: 12px;padding-top: 12px;" class="icon " alt="Remove this image" />Payment Flow</a> </div>

                    --%>
                    
                   <div style="display: flex; flex-wrap: wrap; justify-content: space-between; font-family: Book Antiqua;">

                        <a id="aboutus" href="#" style="color:#ffffff; font-size: 14px; font-weight: bold; margin: 5px;">About Us</a>
    <a id="Pterm" href="#" style="color:#ffffff; font-size: 14px; font-weight: bold; margin: 5px;">Terms & Condition</a>
   
    <a id="ppolicy" href="#" style="color:#ffffff; font-size: 14px; font-weight: bold; margin: 5px;">Privacy Policy</a>
                        <a id="RCpolicy" href="#" style="color:#ffffff; font-size: 14px; font-weight: bold; margin: 5px;">R & C Policy</a>
                       <a id="Payment_Flow" href="#" style="color:#ffffff; font-size: 14px; font-weight: bold; margin: 5px;">Payment Flow</a>
    <a id="Contactus" href="#" style="color:#ffffff; font-size: 14px; font-weight: bold; margin: 5px;">Contact Us</a>
   
    
</div>

 
<div id="mylinks" style="position: absolute;top: 100%;left: 32%;" class="row">
    <div>  <span id="links" style="padding-left:50px; color:#ffff; font-weight:bold; font-family:Book Antiqua; font-size:15px;"><a href="https://www.edusofterp.in/"  target="_blank" style="color: #00000099 !important; text-decoration: none;position: relative;top: 0px;right: 5px;">Powered By: EdusoftERP</a></span>
        </div>

</div>


                      
       

<!-- Add this CSS -->
<style>
    @media (max-width: 600px) {
        div {
            flex-direction: column;
            align-items: center;
        }
    }
</style>


                </div>
  
             


            </div>







      
        <div>
        
       
      
    
           <%-- <center>                     
            <span class="btn btn-primary btn-block border-0 py-3" style="color: #fff;background-color: #337ab742;border-color: #2e6da4;font-weight:bold; font-family:Book Antiqua; font-size:15px;"> Best viewed in Google Chrome</span>
        </center>--%>




          

        </div>
        </div>





















        </div>



        
    <div>

    
    </div>    
</body>    
<script src='http://cdnjs.cloudflare.com/ajax/libs/jquery/2.1.3/jquery.min.js' type="text/javascript"></script>
</html>

