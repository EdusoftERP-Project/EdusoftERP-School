<%@ Page Language="C#" AutoEventWireup="true" CodeFile="ProcessComplete.aspx.cs" Inherits="ProcessComplete" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title>Process Completed</title>
	<meta charset="UTF-8">
        <script src="../js/jquery.inputmask.js" type="text/javascript"></script>
    <script src="../js/dateInputmask.js" type="text/javascript"></script>
    <link href="../App_Themes/navmenu.css" rel="stylesheet" type="text/css" />
    <link href="../App_Themes/Theme1/datePickerCalender.css" rel="stylesheet" type="text/css" />
    <link rel="stylesheet" type="text/css" href="../App_Themes/jquery-ui-1.8.9.custom.css" />
    <link href="../App_Themes/jquery.alerts.css" rel="stylesheet" type="text/css" />
    <link rel="SHORTCUT ICON" href="../signumlogo.ico" />
    <link href="../App_Themes/StyleSheet.css" rel="stylesheet" type="text/css" />
    <link href="../css/jquery-ui-1.9.2.custom.min.css" rel="stylesheet" type="text/css"></link>
    <script type="text/javascript" src="../Javascript/json2.js"></script>
    <script src="../Javascript/jquery-1.7.1.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-ui-1.8.9.custom.min.js"></script>
    <script type="text/javascript" src="../Javascript/dateInputmask.js"></script>
    <script src="../Javascript/jquery-1.10.2.min.js" type="text/javascript"></script>
    <script src="../Javascript/bootstrap.min.js" type="text/javascript"></script>
    <link href="../Javascript/bootstrap.min.css" rel="stylesheet" type="text/css" />
    
    <script src="../js/jquery.js" type="text/javascript"></script>
    <link href="../css/jquery-ui.min.css" rel="stylesheet" type="text/css" />
    <script src="../js/jquery-ui.min.js" type="text/javascript"></script>

     
<link href="../bower_components/bootstrap/dist/css/bootstrap.min.css" rel="stylesheet" type="text/css" />
<script src="../bower_components/jquery/jquery.min.js" type="text/javascript"></script>
<script src="../bower_components/bootstrap/dist/js/bootstrap.min.js" type="text/javascript"></script>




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

.wrap-login100
{
	width:700px;
	}

/* The Close Button */
.login100-form-bgbtn1 {
  position: absolute;
  z-index: -1;
  width: 300%;
  height: 100%;
  background: #a64bf4;
  background: -webkit-linear-gradient(right, #00ff68, #00ff68, #00dbde, #fc00ff);
  background: -o-linear-gradient(right, #00dbde, #fc00ff, #00dbde, #fc00ff);
  background: -moz-linear-gradient(right, #00dbde, #fc00ff, #00dbde, #fc00ff);
  background: linear-gradient(right, #00dbde, #fc00ff, #00dbde, #fc00ff);
  top: 0;
  left: -100%;

  -webkit-transition: all 0.4s;
  -o-transition: all 0.4s;
  -moz-transition: all 0.4s;
  transition: all 0.4s;
}
 </style>
</head>


<%--===================================================================JavaScript==========================================================================--%>

<script type="text/javascript">

    function downloadForm() {
        debugger;
        $.ajax({
            type: "POST",
            contentType: "application/json; charset=utf-8",
            data: "{}",
            url: "ProcessComplete.aspx/GetApplicationForm",
            success: function (msg) {
                getExcelFile(0);
            },
            error: function (msg) {
                jAlert("Something is wrong, Contact Administartor", "Alert!", function (r) {
                    window.location = "../weblogin/weblogin.aspx";
                });
            }
        });
    }


    debugger;
    function getExcelFile(FileId) {
        var frmWindow = getIFrameWindow();
        var fileName = frmWindow.document.getElementById("fileId");
        fileName.value = 0; //encodeURI(FileId);
        var frm = frmWindow.document.getElementById("frmFile");
        frm.submit();
    }
    debugger;
    function getExcelFile(FileId, DocName) {
        var frmWindow = getIFrameWindow();
        var fileName = frmWindow.document.getElementById("fileId");
        var docName = frmWindow.document.getElementById("docName");
        debugger; fileName.value = encodeURI(FileId);
        docName.value = encodeURI(DocName);

        var frm = frmWindow.document.getElementById("frmFile");
        frm.submit();
    }
    function getIFrameWindow() {
        var ifr = document.getElementById("fileFrame");
        if (!ifr) {
            createFrame();
        }
        var wnd = window.frames["fileFrame"];
        return wnd;
    }
    function createFrame() {
        var frame = document.createElement("iframe");
        frame.name = "fileFrame";
        frame.id = "fileFrame";

        document.body.appendChild(frame);
        generateIFrameContent();
        frame.style.width = "0px";
        frame.style.height = "0px";
        frame.style.border = "0px";
    }
    debugger;
    function generateIFrameContent() {
        var frameWindow = window.frames["fileFrame"];
        var content = "<form id='frmFile' method='post' enctype='application/data' action='DownloadFileHandler.ashx?FileName=Application.html'><input type='text' id='fileId' name='fileId' /><input type='text' id='docName' name='docName' /></form>";
        frameWindow.document.open();
        frameWindow.document.write(content);
        frameWindow.document.close();
    }

</script>

<%--===================================================================HTML==========================================================================--%>

<body>
    <form id="form1" runat="server">
   <div>
    <div class="limiter">
		<div class="container-login100" style="background-image: url('images/bg-01.jpg');">
			<div class="wrap-login100 p-l-55 p-r-55 p-t-65 p-b-54">
					<span class="login100-form-title p-b-49">
						Your Form has been Submitted Successfully. <%--We will send you sms/email regarding further Process.--%>
					</span>
              <%--  <div class="container-login100-form-btn">
                    <div class="wrap-login100-form-btn">
                       <%-- <div class="login100-form-bgbtn1">          
                        </div>
                        <button type="button" class="login100-form-btn">
                        Status</button>
                    
        <div id="stepProgressBar" >
	<div class="step">
		<div class="bullet">1</div>
        <p class="step-text">Online Admission Form Submited</p>
	</div>
	<div class="step">
		<div class="bullet">2</div>
        <p class="step-text">Payment</p>
	</div>
	<div class="step">
		<div class="bullet">3</div>
        <p class="step-text">Is Verified</p>
	</div>
	<div class="step">
        <div class="bullet ">4</div>
         <p class="step-text">Is rejected</p>
	</div>
    	<div class="step">
		<div class="bullet ">5</div>
        <p class="step-text"></p>
	</div>    	
</div>

                    </div>
                </div>
                 <br/>--%>
                <div class="container-login100-form-btn">
                    <div class="wrap-login100-form-btn">
                        <div class="login100-form-bgbtn">          
                        </div>
                        <button type="button" class="login100-form-btn" id="Button3" onclick="downloadForm();">
                         Download Application Form</button>
                    </div>
                </div>
           

           <br/>
            <div class="container-login100-form-btn">
                    <div class="wrap-login100-form-btn">
                        <div class="login100-form-bgbtn">          
                        </div>
                        <button type="button" class="login100-form-btn" id="Button2" onclick="window.location.replace('../weblogin/weblogin.aspx');">
                            Log Out</button>
                    </div>
                </div>
            </div>
              


		</div>
	</div>

    <div id="myModal" class="modal">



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
    <script>

        $(document).ready(function () {

            debugger;
            var previousBtn = document.getElementById('previousBtn');
            var nextBtn = document.getElementById('nextBtn');
            var finishBtn = document.getElementById('finishBtn');
            var content = document.getElementById('content');
            var bullets = document.querySelectorAll('.bullet');

            var MAX_STEPS = 6;
            let currentStep = 1;


            $('#nextBtn').on('click', function () {
                debugger;
                bullets[currentStep - 1].classList.add('completed');
                currentStep += 1;
                previousBtn.disabled = false;
                if (currentStep === MAX_STEPS) {
                    nextBtn.disabled = true;
                    finishBtn.disabled = false;
                }
                //content.innerText  =  ' Step Number ${currentStep}';
            });


            $('#previousBtn').on('click', () => {
                debugger;
                bullets[currentStep - 2].classList.remove('completed');
                currentStep -= 1;
                nextBtn.disabled = false;
                finishBtn.disabled = true;
                if (currentStep === 1) {
                    previousBtn.disabled = true;
                }
                //content.innerText  =  `Step Number ${currentStep}`;
            });

            $('#finishBtn').on('click', () => {
                debugger;
                location.reload();
            });

        });



    </script>
</html>
