<%@ Page Language="C#" AutoEventWireup="true" CodeFile="SecurtyAlert.aspx.cs" Inherits="SecurtyAlert" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head>
	<title>SECURITY ALERT </title>
	<meta charset="UTF-8">
	<meta name="viewport" content="width=device-width, initial-scale=1"/>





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

     
<link href="bower_components/bootstrap/dist/css/bootstrap.min.css" rel="stylesheet" type="text/css" />
<script src="bower_components/jquery/jquery.min.js" type="text/javascript"></script>
<script src="bower_components/bootstrap/dist/js/bootstrap.min.js" type="text/javascript"></script>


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


  <script language="javascript" type="text/javascript">
      $(function () {
          $('input').bind('keypress', function (event) {
              var regex = new RegExp("^([1-zA-Z0-1@.\s]{1,255})$");
              var key = String.fromCharCode(!event.charCode ? event.which : event.charCode);
              if (!regex.test(key)) {
                  event.preventDefault();
                  return false;
              }
          });
      });


      function fnclick() {
          debugger;

          if ($("#ddlClass")[0].value == "SELECT") {
              jAlert("Please Select Class", "Error Message", function (r) {
                  $("#ddlClass").focus();
              });
              return false;
          }
          else {
              window.location = 'StudentDetails/ApplicantDetails.aspx?class=' + $('#ddlClass  option:selected').text();
          }
      }
		




  </script>


      <style >  
<%--  .header img {
  float: left;
  width: 100px;
  height: 100px;
  background-color:#b9babb00;
}

.header h1 {
  position: relative;
  top: 18px;
  left: 10px;
   background-color:#b9babb00;--%>

   .floated
    {
   float:left;
   margin-right:5px;
   text-align: center;
}

.btn{
font-size: 1.75rem;

}

</style>



</head>
<body>
    <form id="form1" runat="server">
    <div>
    <div class="limiter">
<%--		<div class="container-login100" style="background-image: url('images/bg-01.jpg');">--%>

            <div class="container-login100" style="background-color:white;font-family: book antiqua">

			<div style="padding-top: 20px;padding: 20px;width: 57%;border-style: solid; border-color: #1ac6ff;" class="wrap-login100 p-l-55 p-r-55 p-t-65 p-b-54">

            <div style=" padding-right:14px; background-color:#1ac6ff; text-align:center;padding: 13px;font-size: 15px;">
                <span style=" font-size:15pt; color:white; padding-right: 45px; font-weight:bold;">Select Your Standard  </span> <select id="ddlClass"  style="width:204px; height:30px;  " >
                    <option value="SELECT" selected>SELECT</option>
                    <option value="11">11</option>
                    <option value="12">12</option>
                  <%--  <option value="13">13</option>
                    <option value="14">14</option>
                    <option value="15">15</option>--%>

                </select>
           </div>
            <br />


     <span style="padding-bottom: 9px;color: red;    font-size: 29px;" class="login100-form-title p-b-49">
	<span style="border-style: solid ;border-radius: 10px; border-color: red;"> SECURITY ALERT</span>
	</span>

            <div  class="flex-col-c" style="font-size: 13pt; font-weight:bold;">
           <span> This Online Admission Registration Process is developed and owned by <span style="font-weight:bold;color:blue;">E</span><span style="font-weight:bold;color:blue;">dusoft</span><span style="font-weight:bold;color:orange;">ERP</span>, Mumbai, India. <span style="font-weight:bold;color:blue;">E</span><span style="font-weight:bold;color:blue;">dusoft</span><span style="font-weight:bold;color:orange;">ERP</span>   reserves its right of sole discretion to modify, update and/or terminate access/use of this Online Admission Process at any point of time without notice.</span>
            </div>
            <br />
               
            <div class="flex-col-c " style="font-size: 13pt;font-weight:bold;">
            By accessing this Portal, it shall be implied that the user has read and agreed with the same, and any violation thereof shall be deemed to be willful act/omission on the part of such User.
            </div>
           <br />
           <div class="flex-col-c " style="font-size: 13pt;font-weight:bold;">
            This Portal permits access only to its Registered Users having valid login credentials, and any attempt of access through invalid/stolen/borrowed credentials is explicitly prohibited.
            </div>
                 <br />         
           <div class="flex-col-c" style="font-size: 13pt;font-weight:bold;">
            Usage upon access is restricted to the Software Menu appearing on the screen, and any attempt to enlarge such access, to hack into or to illicitly use the Software shall be actionable under Cyber Laws and other relevant Laws of India.
            </div>
             <br />
           <div class="flex-col-c " style="font-size: 13pt;font-weight:bold;">
            <span>By using this Application, the user shall be implied to have acknowledged and granted permission for all of its activities in the portal to be monitored for the above purposes by <span style="font-weight:bold;color:blue;">E</span><span style="font-weight:bold;color:blue;">dusoft</span><span style="font-weight:bold;color:orange;">ERP.</span></span>
            </div>
               <br />   

<div>
    <div class="col-xs-12 text-center ">
      <button type="button" id="Button1" value="Start" class="btn btn-success black-background #8cd98c btn-lg" onclick="fnclick();">Proceed</button> &nbsp;&nbsp;&nbsp;&nbsp;
      <button type="button" id="Button2" value="Stop" style="width: 100px;"  class="btn btn-danger btn-lg"  onclick="window.location='login.aspx'">Exit</button>
   
</div>




	</div>
	

	<div id="dropDownSelect1"></div>
    </div>
    </form>
</body>


<!--===============================================================================================-->
	<script src="vendor/jquery/jquery-3.2.1.min.js"></script>
<!--===============================================================================================-->
	<script src="vendor/animsition/js/animsition.min.js"></script>
<!--===============================================================================================-->
	<script src="vendor/bootstrap/js/popper.js"></script>
	<script src="vendor/bootstrap/js/bootstrap.min.js"></script>
<!--===============================================================================================-->
	<script src="vendor/select2/select2.min.js"></script>
<!--===============================================================================================-->
	<script src="vendor/daterangepicker/moment.min.js"></script>
	<script src="vendor/daterangepicker/daterangepicker.js"></script>
<!--===============================================================================================-->
	<script src="vendor/countdowntime/countdowntime.js"></script>
<!--===============================================================================================-->
	<script src="js/main.js"></script>
</html>
