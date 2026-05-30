<%@ Page Title="Class Time Table Master" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="ClassTTMaster.aspx.cs" Inherits="class_TT_ClassTTMaster" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <!-- Load Google Fonts, FontAwesome, and External Shared Stylesheet -->
    <link href="https://fonts.googleapis.com/css2?family=Plus+Jakarta+Sans:wght@300;400;500;600;700;800&display=swap" rel="stylesheet" />
    <link href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.4.0/css/all.min.css" rel="stylesheet" />
    <link href="Style/ClassTTCommon.css?v=29" rel="stylesheet" type="text/css" />


    <div class="tt-wrapper">
 

        <!-- Component Container for Sub-Navigation -->
        <div id="featureNavContainer"></div>

        <!-- Component Container for Right Data Grid Card (Now 100% Full Width!) -->
        <div id="subjectListContainer"></div>
    </div>
    <script src="Javascript/ClassTTBase.js?v=34" type="text/javascript"></script>
    <script src="Javascript/SubjectMasterNewService.js?v=34" type="text/javascript"></script>
    <script src="Javascript/FeatureNavComponent.js?v=34" type="text/javascript"></script>
    <script src="Javascript/SubjectListCard.js?v=34" type="text/javascript"></script>
    <script src="Javascript/SubjectMasterModal.js?v=34" type="text/javascript"></script>
    <script src="Javascript/SubjectTeacherCountModal.js?v=34" type="text/javascript"></script>
    <script src="Javascript/SubjectAssignTeacherModal.js?v=34" type="text/javascript"></script>
    <script src="Javascript/DivisionSubjectAssignmentModal.js?v=34" type="text/javascript"></script>
    <script src="Javascript/DivisionTeacherAssignmentModal.js?v=34" type="text/javascript"></script>
    <script src="Javascript/PeriodConfigModal.js?v=34" type="text/javascript"></script>
    <script src="Javascript/SubjectPeriodModal.js?v=34" type="text/javascript"></script>
    <script src="Javascript/SubjectTypeModal.js?v=34" type="text/javascript"></script>
    <script src="Javascript/ClassTTMaster.js?v=34" type="text/javascript"></script>

</asp:Content>
