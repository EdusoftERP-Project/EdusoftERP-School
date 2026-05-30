<%@ Page Language="C#" AutoEventWireup="true" CodeFile="ForgotPassword.aspx.cs" Inherits="ForgotPassword" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
   <title>Register</title>

     <script src="js/jquery.inputmask.js" type="text/javascript"></script>
    <script src="js/dateInputmask.js" type="text/javascript"></script>
    <link href="../App_Themes/navmenu.css" rel="stylesheet" type="text/css" />
    <link href="App_Themes/Theme1/datePickerCalender.css" rel="stylesheet" type="text/css" />
    <link rel="stylesheet" type="text/css" href="App_Themes/jquery-ui-1.8.9.custom.css" />
    <link href="App_Themes/jquery.alerts.css" rel="stylesheet" type="text/css" />
    <link rel="SHORTCUT ICON" href="../signumlogo.ico" />
    <link href="App_Themes/StyleSheet.css" rel="stylesheet" type="text/css" />
    <link href="css/jquery-ui-1.9.2.custom.min.css" rel="stylesheet" type="text/css"></link>
    <script type="text/javascript" src="Javascript/json2.js"></script>
    <script src="Javascript/jquery-1.7.1.js" type="text/javascript"></script>
    <script type="text/javascript" src="Javascript/jquery-1.7.1.min.js"></script>
    <script src="Javascript/jquery.alerts.js" type="text/javascript"></script>
    <script type="text/javascript" src="Javascript/jquery-ui-1.8.9.custom.min.js"></script>
    <script type="text/javascript" src="Javascript/dateInputmask.js"></script>
    <script src="Javascript/jquery-1.10.2.min.js" type="text/javascript"></script>
    <script src="Javascript/bootstrap.min.js" type="text/javascript"></script>
    <link href="Javascript/bootstrap.min.css" rel="stylesheet" type="text/css" />
    
    <script src="js/jquery.js" type="text/javascript"></script>
    <link href="css/jquery-ui.min.css" rel="stylesheet" type="text/css" />
    <script src="js/jquery-ui.min.js" type="text/javascript"></script>

	<meta charset="UTF-8">
	<meta name="viewport" content="width=device-width, initial-scale=1"/>
<!--===============================================================================================-->	
	<link rel="icon" type="image/png" href="images/icons/favicon.ico"/>
<!--===============================================================================================-->
	<link rel="stylesheet" type="text/css" href="vendor/bootstrap/css/bootstrap.min.css"/>
<!--===============================================================================================-->
	<link rel="stylesheet" type="text/css" href="fonts/font-awesome-4.7.0/css/font-awesome.min.css"/>
<!--===============================================================================================-->
	<link rel="stylesheet" type="text/css" href="fonts/iconic/css/material-design-iconic-font.min.css"/>
<!--===============================================================================================-->
	<link rel="stylesheet" type="text/css" href="vendor/animate/animate.css"/>
<!--===============================================================================================-->	
	<link rel="stylesheet" type="text/css" href="vendor/css-hamburgers/hamburgers.min.css"/>
<!--===============================================================================================-->
	<link rel="stylesheet" type="text/css" href="vendor/animsition/css/animsition.min.css"/>
<!--===============================================================================================-->
	<link rel="stylesheet" type="text/css" href="vendor/select2/select2.min.css"/>
<!--===============================================================================================-->	
	<link rel="stylesheet" type="text/css" href="vendor/daterangepicker/daterangepicker.css"/>
<!--===============================================================================================-->
	<link rel="stylesheet" type="text/css" href="css/util.css"/>
	<link rel="stylesheet" type="text/css" href="css/main.css"/>
<!--===============================================================================================-->

 <style>
     .modal {
  display: none; /* Hidden by default */
  position: fixed; /* Stay in place */
  z-index: 1; /* Sit on top */
  padding-top: 200px; /* Location of the box */
  left: 0;
  top: 0;
  width: 100%; /* Full width */
  height: 100%; /* Full height */
  overflow: auto; /* Enable scroll if needed */
  background-color: rgb(0,0,0); /* Fallback color */
  background-color: rgba(0,0,0,0.4); /* Black w/ opacity */
}

/* Modal Content */
.modal-content {
  background-color: #fefefe;
  margin: auto;
  padding: 20px;
  border: 1px solid #888;
  width: 37%;
  height:135px;
}

/* The Close Button */

 </style>

</head>

<%--===============================================================================================JavaScript========================================================================--%>

 <script type="text/javascript">

     function fnSendMessage() {
         $.ajax
            ({
                type: "POST",
                url: "ForgotPassword.aspx/SendSMS",
                data: "{Mobile:'" + $('#txtmobile')[0].value + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    if (msg.d == "100") {
                        jAlert("Password has been sent on your Registered Mobile No.", "Success Message", function (r) {
                            window.location.replace("login.aspx");
                        });
                    }
                    else {
                        jAlert("Please Enter Registered Mobile No.", "Error Message", function (r) {
                            window.location.reload();
                        });
                    }
                },
                error: function (msg) {
                    jAlert("Error Occured Load", "Error Message", function (r) {
                        window.location.reload();
                    });
                }
            });
     }

 </script>

<%--===============================================================================================HTML========================================================================--%>

<body>
    <form id="form1" runat="server">
   <div>
    <div class="limiter">
		<div class="container-login100" style="background-image: url('images/bg-01.jpg');">
			<div class="wrap-login100 p-l-55 p-r-55 p-t-65 p-b-54">
			
					<span class="login100-form-title p-b-49">
						Forgot Passowrd
					</span>

                    	<div class="wrap-input100 validate-input m-b-23" data-validate = "Username is reauired">
						<span class="label-input100">Please Enter Your Registered Mobile Number</span>
						<input class="input100" id="txtmobile" type="text" placeholder="Mobile No." maxlength="10"  required />
						<span class="focus-input100" data-symbol="&#xf3cd;"></span>
					</div>

					<%--<div class="wrap-input100 validate-input" data-validate="Password is required">
						<span class="label-input100">Password</span>
						<input class="input100" id="txtPassword" type="password" placeholder="PASSWORD" style="width: 340px; text-align: center;" class="form-control input-lg" required />
						<span class="focus-input100" data-symbol="&#xf190;"></span>
					</div>--%>
					
					<div class="text-right p-t-8 p-b-31" style=" display:none;">
						<a href="#">
							Forgot password?
						</a>
					</div>
					
					<div class="container-login100-form-btn">
						<div class="wrap-login100-form-btn">
							<div class="login100-form-bgbtn"></div>
						<%--	<button class="login100-form-btn">
								Login
							</button>--%>
                             <button type="button" class="login100-form-btn"  id="Button3" onclick="fnSendMessage();">Send Message</button>
						</div>
					</div>

					<div class="flex-col-c p-t-155">
						<span class="txt1 p-b-17">
							Already Registered? 
						</span>

						<a href="login.aspx" class="txt2">
							Login
						</a>
					</div>
				
			</div>



		</div>
	</div>

    <div id="myModal" class="modal">

  <!-- Modal content -->
  <div class="modal-content">
    <%--<span class="close">&times;</span>--%>
    <p>Login Details Are send to Your Registerd Mobile Number,please Check the Message and Proceed for Login.</p>
    <br />
    <div style="align-self:center;">
    <button type="button" class="close btn btn-danger">OK</button>
    </div>
  </div>
  

</div>


  <div id="myModal1" class="modal">

  <!-- Modal content -->
  <div class="modal-content">
    <%--<span class="close">&times;</span>--%>
    <p>Your  Mobile Number is already Registered,please Check your Number and Try again.</p>
    <br />
    <div style="align-self:center;">
    <button type="button" class="close1 btn btn-danger">OK</button>
    </div>
  </div>
  

</div>
	

	<div id="dropDownSelect1"></div>
    </div>
    </form>
</body>
<!--===============================================================================================-->
	<script src="vendor/jquery/jquery-3.2.1.min.js" type="text/javascript"></script>
<!--===============================================================================================-->
	<script src="vendor/animsition/js/animsition.min.js" type="text/javascript"></script>
<!--===============================================================================================-->
	<script src="vendor/bootstrap/js/popper.js" type="text/javascript"></script>
	<script src="vendor/bootstrap/js/bootstrap.min.js" type="text/javascript"></script>
<!--===============================================================================================-->
	<script src="vendor/select2/select2.min.js" type="text/javascript"></script>
<!--===============================================================================================-->
	<script src="vendor/daterangepicker/moment.min.js" type="text/javascript"></script>
	<script src="vendor/daterangepicker/daterangepicker.js" type="text/javascript"></script>
<!--===============================================================================================-->
	<script src="vendor/countdowntime/countdowntime.js" type="text/javascript"></script>
<!--===============================================================================================-->
	<script src="js/main.js" type="text/javascript"></script>
</html>
