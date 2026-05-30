<%@ Page Language="C#" AutoEventWireup="true" CodeFile="OAPNotices.aspx.cs" Inherits="OAPNotices" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head>
	<title>OAPNotices</title>
	<meta charset="UTF-8">
	<meta name="viewport" content="width=device-width, initial-scale=1"/>
    <link href="../App_Themes/jquery.alerts.css" rel="stylesheet" type="text/css" />
    <script type="text/javascript" src="../Javascript/dateInputmask.js"></script>
    <script src="../Javascript/jquery-1.10.2.min.js" type="text/javascript"></script>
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
          //$('input').bind('keypress', function (event) {
          //    var regex = new RegExp("^([1-zA-Z0-1@.\s]{1,255})$");
          //    var key = String.fromCharCode(!event.charCode ? event.which : event.charCode);
          //    if (!regex.test(key)) {
          //        event.preventDefault();
          //        return false;
          //    }
          //});         
      });


      function fnclick() {
          debugger;
          //jConfirm('You are ready to register ? ', 'Information Message', function (r) {
          //    if (r) {
          window.location = "../weblogin/weblogin.aspx";
             // }             
         // });                     
      }
		
      //function GetOccupation() {
      //    $.ajax({
      //        type: "POST",
      //        contentType: "application/json; charset=utf-8",
      //        data: "{}",
      //        url: "ExTONIANS.aspx/addTOSession",
      //        success: function (msg) {
                 
      //        },
      //        error: function (msg) {
      //            jAlert("Error Occured Load", "Message", function (r) {
      //            });
      //        }
      //    });
      //}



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
    <div class="limiter">
            <div class="container-login100" style="background-color:white;font-family: book antiqua">
			<div style="padding-top: 20px;padding: 20px;width: 100%;border-style: solid; border-color: #1ac6ff;" class="wrap-login100 p-l-55 p-r-55 p-t-65 p-b-54">        
                <div>
                    <center>
                         <img src="images/Picture3.png" alt="Demo logo" style=" width: 100px; height: 100px;" />
                    </center>
                
                 </div>
                <div id="h1" class="secodary-header" style="text-transform: capitalize; font-family: Book Antiqua;
                    text-align: center; font-size: 2.7vw; line-height: 1; font-style: normal; font-weight: bold;">
                    <%= Session["Sname"]%>
                    <%--   The Public School --%>
                </div>
            <br />


     <span style="padding-bottom: 0px;color: #e3d310;  text-shadow: 2px 2px 2px #0a0a0a;  font-size: 27px;" class="login100-form-title p-b-49">ONLINE</span>
	<br />
                 <span style="padding-bottom: 0px;color: #e3d310;  text-shadow: 2px 2px 2px #0a0a0a;  font-size: 24px;" class="login100-form-title p-b-49">REGISTRATION PROCESS</span>
	<br />
                               <span style="padding-bottom: 0px;color: #e3d310;  text-shadow: 2px 2px 2px #0a0a0a;  font-size: 21px;" class="login100-form-title p-b-49">NOW OPEN FOR ADMISSION</span>
	<br />
           

            <div  class="flex-col-c" style="font-size: 13pt; font-weight:bold;">
           <span> 
            NOTICE
           </span>
                           <span> 
            DATE FOR ONLINE REGISTRATION/APPLICATION FOR 2023-2024
                               <br />
                                <span style="font-family:Book Antiqua;font-weight:bold;"> <p>PRE-PRIMARY</p></span>
                 <span style="font-family:Book Antiqua;font-weight:bold;"> <p>IN SR.KG & JR.KG <span >Start from 01/01/2023 10:AM to 01/02/2023 1:00PM</span></p> </span>
               
                                           <span style="font-family:Book Antiqua;font-weight:bold;"> <p>PRIMARY</p></span>
                 <span style="font-family:Book Antiqua;font-weight:bold;"> <p>IN I TO IV <span >Start from 01/01/2023 10:AM to 01/02/2023 1:00PM</span></p> </span>
                
                                              <span style="font-family:Book Antiqua;font-weight:bold;"> <p>SECONDARY</p></span>
                 <span style="font-family:Book Antiqua;font-weight:bold;"> <p>IN V TO X <span >Start from 01/01/2023 10:AM to 01/02/2023 1:00PM</span></p> </span>
              

           </span>
              
                

             
            </div>   
                <br />
<div>
    <div class="col-xs-12 text-center ">
      <button type="button" id="Button1" value="Start" class="btn btn-success black-background #8cd98c btn-lg" onclick="fnclick();">Proceed</button>     
   
</div>
    

	</div>	
        </div>
                 </div>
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
