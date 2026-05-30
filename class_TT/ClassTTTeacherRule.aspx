<%@ Page Title="Teacher Availability Rule" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="ClassTTTeacherRule.aspx.cs" Inherits="class_TT_ClassTTTeacherRule" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <!-- Core Visual Imports -->
    <link href="https://fonts.googleapis.com/css2?family=Plus+Jakarta+Sans:wght@300;400;500;600;700;800&display=swap" rel="stylesheet" />
    <link href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.4.0/css/all.min.css" rel="stylesheet" />
    <link href="Style/ClassTTCommon.css?v=30" rel="stylesheet" type="text/css" />

    <div class="tt-wrapper">
        <!-- Central unified sub-nav to establish modularity consistency -->
        <div id="featureNavContainer"></div>

        <!-- Responsive Full Matrix Grid Container -->
        <div id="teacherAvailabilityContainer"></div>
    </div>

    <!-- Logic Lifecycle Pipeline -->
    <script src="Javascript/ClassTTBase.js?v=10" type="text/javascript"></script>
    <script src="Javascript/TeacherAvailabilityService.js?v=10" type="text/javascript"></script>
    
    <!-- Visual & Orchestrator Tier -->
    <script src="Javascript/FeatureNavComponent.js?v=10" type="text/javascript"></script>
    <script src="Javascript/TeacherAvailabilityGrid.js?v=10" type="text/javascript"></script>
</asp:Content>
