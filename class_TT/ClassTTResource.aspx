<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="ClassTTResource.aspx.cs" Inherits="class_TT_ClassTTResource" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <!-- Visual Alignment & Style Imports identical to core features for consistency -->
    <link href="https://fonts.googleapis.com/css2?family=Plus+Jakarta+Sans:wght@300;400;500;600;700;800&display=swap" rel="stylesheet" />
    <link href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.4.0/css/all.min.css" rel="stylesheet" />
    <link href="Style/ClassTTCommon.css?v=30" rel="stylesheet" type="text/css" />

    <div class="tt-wrapper">
        <!-- Sub-navigation bar container -->
        <div id="featureNavContainer"></div>

        <!-- Main Grid Card for displaying resources list -->
        <div id="resourceListContainer"></div>
    </div>

    <!-- Logic Infrastructure Lifecycle Scripts -->
    <script src="Javascript/ClassTTBase.js?v=10" type="text/javascript"></script>
    <script src="Javascript/ResourceMasterService.js?v=10" type="text/javascript"></script>
    
    <!-- Display and Interactivity Layers -->
    <script src="Javascript/FeatureNavComponent.js?v=10" type="text/javascript"></script>
    <script src="Javascript/ResourceListCard.js?v=10" type="text/javascript"></script>
    <script src="Javascript/ResourceMasterModal.js?v=10" type="text/javascript"></script>
    <script src="Javascript/SubjectResourceMappingModal.js?v=10" type="text/javascript"></script>
    <script src="Javascript/TeacherConstraintModal.js?v=10" type="text/javascript"></script>
    
    <!-- Page Runtime Orchestrator -->
    <script src="Javascript/ClassTTResource.js?v=10" type="text/javascript"></script>
</asp:Content>

