<%@ Page Title="" Language="C#" MasterPageFile="~/Students_Login/StudentMaster.master" AutoEventWireup="true" CodeFile="StudentHome.aspx.cs" Inherits="Students_Login_StudentHome" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
 </asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
 <link href="../bower_components/bootstrap/dist/css/bootstrap.min.css" rel="stylesheet"
        type="text/css" />
    <script src="../bower_components/jquery/jquery.min.js" type="text/javascript"></script>
    <script src="../bower_components/bootstrap/dist/js/bootstrap.min.js" type="text/javascript"></script>
    <script src="../bower_components/bootstrap/dist/js/bootstrap.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
    <script src="../Javascript/jquery-ui-1.8.9.custom.min.js" type="text/javascript"></script>
    <link href="../App_Themes/StyleSheet.css" rel="stylesheet" type="text/css" />
    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
    <script src="../Javascript/jquery-ui-1.8.9.custom.min.js" type="text/javascript"></script>
    <title></title>
    <style type="text/css">
        .btn.outline
        {
            background: none;
            padding: 12px 22px;
        }
        
        .btn-primary.outline
        {
            border: 2px solid #0099cc;
            color: #0099cc;
        }
        .btn-primary.outline:hover, .btn-primary.outline:focus, .btn-primary.outline:active, .btn-primary.outline.active, .open > .dropdown-toggle.btn-primary
        {
            color: #33a6cc;
            border-color: #33a6cc;
        }
        .btn-primary.outline:active, .btn-primary.outline.active
        {
            border-color: #007299;
            color: #007299;
            box-shadow: none;
        }
        .height
        {
            height: 100px;
            width: 200px;
        }
        .container
        {
            height: 10em;
            position: relative;
        }
        .container.p
        {
            position: absolute;
            top: 50%;
            left: 50%;
            margin-right: -50%;
            transform: translate(-50%, -50%);
            bottom: 111px;
            margin-left: 0;
            margin-top: 0;
            margin-bottom: 0;
        }
        .col
        {
            background-color: #E74C3C;
            font-family: "Times New Roman" , Times, serif;
            font-size: 14px;
            font-weight: bold;
            font-variant: normal;
            color: #ffffff;
        }
        .orange-circle-button
        {
            box-shadow: 2px 4px 0 2px rgba(0,0,0,0.1);
            margin: auto;
            border-radius: 20px;
            height: 8em;
            width: 12em;
            position: relative;
        }
        .orange-circle-button:hover
        {
            color: Navy;
            text-decoration: none;
            border-color: #ff7536;
        }
        #btnsubmit
        {
            background-color:#E74C3C;
        }
    </style>
    <script type="text/javascript" language="javascript">
        function studentdetails() {
            window.location.replace('Student_Details.aspx');
        }
        function getFeeDetails() {
            window.location.replace('PaidFees.aspx');
        }
        function pendingfeesdetails() {
            window.location.replace('Pendingfeedetails.aspx');
        }
        function feedback() {
            window.location.replace('FeedbackStudents.aspx');
        }
        function contact() {
            window.location.replace('ContactSchool.aspx');
        }     
    </script>
    
    <div align="center" class="container p">
        <button type="button" id="details" class="btn col orange-circle-button height" onclick="studentdetails(this)">
            Student Details</button>&emsp;&emsp;
        <button type="button" id="feedetails" class="btn col orange-circle-button height"
            onclick="getFeeDetails(this)">
            Fee Details</button>&emsp;&emsp;
        <br/><br/>
        <button type="button" id="Attendance" class="btn col orange-circle-button height"
            onclick="feedback(this)">
            Feedback for College</button>&emsp;&emsp;
        <button type="button" id="result" class="btn col orange-circle-button height" onclick="contact(this)">
            Contact</button>&emsp;&emsp;
        <br />
        <br />
   </div>
</asp:Content>

