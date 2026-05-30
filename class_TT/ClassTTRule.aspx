<%@ Page Title="Class Time Table Rules" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="ClassTTRule.aspx.cs" Inherits="class_TT_ClassTTRule" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <!-- Direct load dependencies identical to master interface for visual parity -->
    <link href="https://fonts.googleapis.com/css2?family=Plus+Jakarta+Sans:wght@300;400;500;600;700;800&display=swap" rel="stylesheet" />
    <link href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.4.0/css/all.min.css" rel="stylesheet" />
    <link href="Style/ClassTTCommon.css?v=30" rel="stylesheet" type="text/css" />

    <div class="tt-wrapper">
        <!-- Component Container for Sub-Navigation -->
        <div id="featureNavContainer"></div>

        <!-- Main Card Grid -->
        <div id="subjectListContainer"></div>
    </div>

    <!-- Core Infrastructure Scripts -->
    <script src="Javascript/ClassTTBase.js?v=50" type="text/javascript"></script>
    <script src="Javascript/SubjectMasterNewService.js?v=50" type="text/javascript"></script>
    
    <!-- Specialized Nav and Data Components -->
    <script src="Javascript/FeatureNavComponent.js?v=50" type="text/javascript"></script>
    <script src="Javascript/SubjectListCard.js?v=50" type="text/javascript"></script>

    <!-- Isolated Sub-Modals consumed in this lifecycle -->
    <script src="Javascript/PeriodConfigModal.js?v=50" type="text/javascript"></script>
    <script src="Javascript/SubjectPeriodModal.js?v=50" type="text/javascript"></script>
    <script src="Javascript/SubjectWeeklyLimitModal.js?v=50" type="text/javascript"></script>
    <script src="Javascript/SubjectDaywiseRuleModal.js?v=50" type="text/javascript"></script>
    <script src="Javascript/SubjectContinuousRuleModal.js?v=50" type="text/javascript"></script>
    <script src="Javascript/RecessConfigModal.js?v=50" type="text/javascript"></script>

    <!-- Isolated Specific Page Controller -->
    <script src="Javascript/ClassTTRule.js?v=50" type="text/javascript"></script>

</asp:Content>
