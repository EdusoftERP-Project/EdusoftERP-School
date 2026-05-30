<%@ Page Language="C#" AutoEventWireup="true" CodeFile="splashscreen.aspx.cs" Inherits="splashscreen" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
 <link rel="stylesheet" href="css/bootstrap.min.css" />
    <script type="text/javascript" src="Javascript/jquery-1.7.1.min.js"></script>
    <script type="text/javascript" src="Javascript/jquery.alerts.js"></script>
    <link rel="stylesheet" type="text/css" href="App_Themes/jquery.alerts.css" />
    <link href="bower_components/style.css" rel="stylesheet" type="text/css" />
     <link rel="stylesheet" href="css/font-awesome.min.css">
    <script src="Javascript/jquery-ui-1.8.9.custom.min.js" type="text/javascript"></script>
 <%--<meta name="viewport" content="width=device-width, initial-scale=1.0">--%>


<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>  
    <style>
* {
  box-sizing: border-box;
}


.row {
    margin-right: 0px;
    margin-left: 0px;
   
}
.row .column .sankya
{
     margin-bottom:0px;
    margin-top:0px;
    }

    
body {
  margin: 0;
  font-family: Arial;
}

.header {
  text-align: center;
  padding: 32px;
}

/* Create two equal columns that floats next to each other */
.column {
  float: left;
  width: 50%;
  padding: 10px;
}

.column img {
  margin-top: 12px;
      margin-left: 90px;
}

}

/* Clear floats after the columns */
.row:after {
  content: "";
  display: table;
  clear: both;
}
</style>
<script type="text/javascript">


    $(document).ready(function () {
        //window.location = "frmLogin.aspx";
        $('#splash').fadeIn(10000).delay(10000).fadeOut(10000);
//        $("#splash").fadeIn();
//        $("#splash").fadeIn("slow");

  //    $("#div1").fadeIn(3000);

        setTimeout(function () {
            window.location = "ERPLogin";
        }, 2000);

    });


</script>

</head>
<body>
    <%--<form id="form1" runat="server"> 

    <div style="padding-bottom: 15px; padding-top:15px; margin-left:90px;">
                    <img src="Images/Picture3.png" alt="Logo" height="120" width="120" style=" background-repeat:no-repeat; " />
                </div>
                 <div style="padding-bottom: 15px; padding-top:15px; margin-left:90px;">
                    <img src="Images/sit1.png" alt="Logo" style="padding-top:30%; background-repeat:no-repeat; " />
                </div>
    <%--<div id="splash" style="background-image: url(Images/Splash.png);  background-color: #eae4e4;   background-repeat:no-repeat; 
        width:98.8%; height:625px; border: 1px solid black; margin-top:-151px; margin-left:5px;">--%>
  <%--<div style="  padding-top: 21%;margin-left: 37%;">
   
      <img src="Images/splash.jpg" />
   </div>  --%>
    <%--</div>--%>
    <%--</form>--%>

   

<!-- Photo Grid -->
<div class="row"> 
  <div class="column">
  <img src="Images/Picture3.png" style="width:17%"/>

  
  </div>

<div class="row"> 
  <div class="column">
  <div class="sankya">
  <img src="Images/lodinggifimg.gif" style="width:60%; margin-top: 35%; margin-bottom:15%; margin-left:-20%;" />
  </div>
  </div>
  
</div>
<div class="row"> 
  <div class="column">
 
  <img src="Images/Poweredbylogo.png" style="width:30%"/>

  </div>
  
</div>
</div>
</body>
</html>
