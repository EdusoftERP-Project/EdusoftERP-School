<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" 
AutoEventWireup="true" CodeFile="Experience.aspx.cs" Inherits="HR_Experience" %>


<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
<script src="../Content/Script/DefaultScript.js" type="text/javascript"></script>
   <script src="../Javascript/json2.js" type="text/javascript"></script>
   <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
   <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
   <script type="text/javascript" src="../Javascript/jquery-ui-1.8.9.custom.min.js"></script>
   <script src="../Javascript/dateInputmask.js" type="text/javascript"></script>
   <script src="../Javascript/json2.js" type="text/javascript"></script>
   <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
   <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
   <script type="text/javascript" src="../Javascript/jquery-ui-1.8.9.custom.min.js"></script>
   <script src="../Javascript/dateInputmask.js" type="text/javascript"></script>
   <script type="text/javascript" src="../Javascript/jquery.ajax_upload.0.6.min.js"></script>
   <link href="../Content/css/jquery-ui-1.8.9.custom.css" rel="stylesheet" type="text/css" />
 <%--  <link href="../Content/css/JAlertUI.css" rel="stylesheet" type="text/css" />--%>
   <link href="../Content/css/custom.css" rel="stylesheet" type="text/css" />
   <style type="text/css">
      .style1
      {
         width: 18%;
      }
      .style2
      {
         text-transform: uppercase;
         width: 10%;
      }
      .style3
      {
         position: relative;
         min-height: 1px;
         float: left;
         text-transform: uppercase;
         width: 18%;
         padding-left: 15px;
         padding-right: 15px;
         margin-left: 20px;
      }
      
      .ui-menu
      {
         list-style: none;
         padding: 2px;
         margin: 0;
         display: block;
         float: left;
      }
      .ui-menu .ui-menu
      {
         margin-top: -3px;
      }
      .ui-menu .ui-menu-item
      {
         margin: 0;
         padding: 0;
         zoom: 1;
         float: left;
         clear: left;
         width: 100%;
      }
      .ui-menu .ui-menu-item a
      {
         text-decoration: none;
         display: block;
         padding: .2em .4em;
         line-height: 1.5;
         zoom: 1;
      }
      .ui-menu .ui-menu-item a.ui-state-hover, .ui-menu .ui-menu-item a.ui-state-active
      {
         font-weight: normal;
         margin: -1px;
      }
      .downloadExperienceLetter
        {
            display: none;
        }
         .even{background-color:#E5E4E2}
   </style>
   <link href="../Content/css/custom.css" rel="stylesheet" type="text/css" />
   <script type="text/javascript">
       $(document).ready(function () {
           $("#btnGenerate").hide();
//           var elementName = $('.pageHead').val();
//           $('#pageHead').text(elementName).attr("href", "../MENUS/HRMenu.aspx");
//           $('#subHead').text('EXPERIENCE LETTER Master');

           $('#txtdate')[0].value = fngetDate();

           $("#txtdate").mask("99/99/9999", { placeholder: 'DD/MM/YYYY' });
           $("#txtEndDate").mask("99/99/9999", { placeholder: 'DD/MM/YYYY' });

           $("#btnGenerate").click(function () {
               debugger;
               var value = $("#txtid").val();
               window.open("GenerateExperienceLetter.aspx?id=" + value);
           });

           $('#txtName').bind('keyup', function (e) {
               fnPostdetails($('#txtName'));
           });

           function OnblurPostCode(ld) {
               $('#txtName').blur(function () {
                   if ($('#txtName')[0].value == "") {
                       jAlert('please enter value', 'warning message', function (r) {
                           $('#txtName').focus();
                       });
                       return;
                   }
                   else {
                       if ($('input[name=name="Chknewupdate"]:checked').val() == 1) {
                           fnPostdetails();
                       }
                   }
               });
           }

           $("#ddlPost").append("<option value='0'>--SELECT--</option>");
           $("#rbtAddition").attr("selected", true);
           $("#rbtUpdation").attr("selected", false);
           $("#ddlPost").focus();

           if ($("#rbtAddition").is(":checked")) {
               $("#btnUpdate").hide();
               $("#btnSubmit").show();
               $("#txtbankname").focus();
               $("#tableUpdate").hide();
               $("#tableAdd").show();
           }
           else {
               $("#btnUpdate").show();
               $("#btnSubmit").hide();

               $("#tableUpdate").show();
               $("#tableAdd").hide();
           }

           $("#rbtAddition").on("click", function () {

               if ($("#rbtAddition").is(":checked")) {
                   $("#btnUpdate").hide();
                   $("#btnSubmit").show();
                   $("#tableAdd").show();
               }

               else {
                   $("#btnUpdate").show();
                   $("#btnSubmit").hide();
                   $("#tableAdd").hide();
               }
           });

           $("#rbtUpdation").on("click", function () {
               if ($("#rbtUpdation").is(":checked")) {
                   $("#btnUpdate").show();
                   $("#btnSubmit").hide();
                   $("#tableAdd").show();
               }
               else {
                   $("#btnUpdate").hide();
                   $("#btnSubmit").show();
                   $("#tableAdd").show();
               }
           });


           $("#btnSubmit").click(function () {
               debugger;
               if ($("#txtdate").val() == "") {
                   jAlert('Please Enter Candidate Start_Date.', 'Error Message', function (r) {
                       $("#txtdate").focus();
                   });
                   return;
               }
               else if ($("#ddlPost").val() == "") {
                   jAlert('Please select Post', 'Error Message', function (r) {
                       $("#ddlPost").focus();
                   });
                   return;
               }
               else if ($("#txtName").val() == "") {
                   jAlert('Enter candidate Name.', 'Error Message', function (r) {
                       $("#txtName").focus();
                   });
                   return;
               }
               else if ($("#txtEndDate").val() == "") {
                   jAlert('Please Enter End_Date of Candidate.', 'Error Message', function (r) {
                       $("#txtEndDate").focus();
                   });
                   return;
               }
               else {
                   $.ajax({
                       type: "POST",
                       data: "{ExperienceId: '" + $("#txtid").val() + "',Start_Date: '" + $("#txtdate").val() + "', End_Date: '" + $("#txtEndDate").val() + "', val:'" + $('input[name=Chknewupdate]:checked').val() + "'}",
                       url: "Experience.aspx/NewExperienceEntry",
                       contentType: "application/json;charset=utf-8",
                       dataType: "json",
                       success: function (msg) {
                           debugger;
                           if (msg.d == "-1") {
                               jAlert('Experience Letter already generated', 'Error Message', function (r) {
                                   $('#ddlPost').focus();
                               });
                               return;
                           }
                           else {
                               jAlert('Experience Details Added', 'Information Message', function (r) {
                                   Clear();
                               });
                               return;
                           }
                       },
                       error: function (msg) {
                           console.log(msg);
                       }
                   });
               }
           });

           $("#btnUpdate").click(function () {
               debugger;
               if ($("#ddlPost").val() == "0") {
                   jAlert('Please select Post', 'Error Message', function (r) {
                       $("#ddlPost").focus();
                   });
                   return;
               }
               else if ($("#txtName").val() == "") {
                   jAlert('Enter candidate Name.', 'Error Message', function (r) {
                       $("#txtName").focus();
                   });
                   return;
               }

               else {
                   $.ajax({
                       type: "POST",
                       data: "{ExperienceId: '" + $("#txtid").val() + "',Start_Date: '" + $("#txtdate").val() + "', End_Date: '" + $("#txtEndDate").val() + "', val:'" + $('input[name=Chknewupdate]:checked').val() + "', Id: '" + $("#txtupdateid").val() + "'}",
                       url: "Experience.aspx/UpdateExperienceDetails",
                       contentType: "application/json;charset=utf-8",
                       dataType: "json",
                       success: function (msg) {

                           if (msg.d == "-1") {
                               jAlert('Experience details already exists', 'Error Message', function (r) {
                               });
                               return;
                           }
                           else {
                               jAlert('Experience Details updated', 'Information Message', function (r) {
                                   $('#btnGenerate').show();
                                   $('#btnUpdate').hide();
                               });
                               return;
                           }
                       },
                       error: function (msg) {
                           jAlert('Experience Details not updated', 'Error Message', function (r) {

                           });
                       }

                   });
               }
           });

       });

      function fnPostdetails(control) {
         debugger;
         $.ajax({
            type: "POST",
            url: "Experience.aspx/DisplayCandidateExperience",
            data: "{Name:'" + $(control)[0].value + "',Post:'" + $("#ddlPost option:selected").text() + "', State: '" + ($("#rbtAddition").is(":checked") == "1" ? "1" : $("#rbtUpdation").is(":checked") == "1" ? "2" : "0") + "'}",
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (msg) {

               $(control).autocomplete
                    ({
                       source: msg.d,
                       select: function (event, ui) {

                          var loc_array = ui.item.value.split('|');
                          debugger;
                          if ($("#rbtAddition").is(":checked")) {
                             $('#txtid')[0].value = LTrim(RTrim(loc_array[1]));
                             $('#txtName')[0].value = LTrim(RTrim(loc_array[0]));
                             $('#txtdate')[0].value = LTrim(RTrim(loc_array[2]));
                          }
                          else if ($("#rbtUpdation").is(":checked")) {
                             $('#txtid')[0].value = LTrim(RTrim(loc_array[2]));
                             $('#txtName')[0].value = LTrim(RTrim(loc_array[0]));
                             $('#txtdate')[0].value = LTrim(RTrim(loc_array[1]));
                          }
                          $('#txtid')[0].value = LTrim(RTrim(loc_array[2]));
                          $('#txtdate')[0].value = LTrim(RTrim(loc_array[1]));
                          $('#txtName')[0].value = LTrim(RTrim(loc_array[0]));
                          $('#txtEndDate')[0].value = LTrim(RTrim(loc_array[3]));
                          $('#txtupdateid')[0].value = LTrim(RTrim(loc_array[4]));
                          return false;
                       }
                    });
            },
            error: function (msg) {
               jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
               });
               return;
            }
         });
      }

      function Clear() {
         $("#ddlPost").val('');
         $("#txtName").val('');
         $("#txtdate").val('');
         $("#txtid").val('');
         $("#txtEndDate").val('');
      
      }

      function GetPostList() {
         $.ajax({
            type: "POST",
            data: "{}",
            url: "OfferLetter.aspx/GetPostList",
            contentType: "application/json;charset=utf-8",
            dataType: "json",
            success: function (msg) {

               $("#ddlPost").empty();
               $("#ddlPost").append("<option value='0'>--SELECT--</option>");
               $.each(JSON.parse(msg.d), function (index, obj) {
                  $("#ddlPost").append("<option value='" + obj.Id + "'>" + obj.Post + "</option>");
               });
            },
            error: function (msg) {
               jAlert('Post cannot be added. Try again.', 'Error Message', function (r) {
               });
            }
         });
      }
      GetPostList();
       
   </script>
   <input type="hidden" value="HR" class="pageHead" />
  <%-- <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
       HR >> Experience Certificate </span>--%>
    <table style="width: 70%;" class="data-table" id="table1" align="center"
        border="0">
        <tr>
            <td colspan="4" align="center">
                <input type="radio" value="1" id="rbtAddition" checked="checked" class="inputRadio"
                    name="Chknewupdate" />
                ADDITION &nbsp;&nbsp;&nbsp;
                <input type="radio" value="2" id="rbtUpdation" class="inputRadio" name="Chknewupdate" />UPDATION
            </td>
        </tr>
    </table>
    <table style="width: 70%;" class="data-table" id="tableAdd" align="center"
        border="0">
        <tr>
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
               Start Date
                <label style="color: Red; font-size: small; vertical-align: middle;">*</label>
            </td>
            <td>
                <input type="text" class="form-control input-sm" style="width: 90px;" id="txtdate"
                    placeholder="DD/MM/YYYY" />
            </td>
            <td colspan="2">
            </td>
        </tr>
        <tr>
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;
                width: 25%;">
                Post
                <label style="color: Red; font-size: small; vertical-align: middle;">*</label>
            </td>
            <td style="width: 200px;">
                <select id="ddlPost" class="form-control input-sm" style="width: 200px;">
                </select>
            </td>
                <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
                ID
            </td>
            <td>
                <input type="text" style="width: 50px;" class="form-control input-sm" id="txtid"
                    readonly="readonly" />
            </td>
            </tr>
            <tr>
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;
                width: 25%;">
                Employee_Name
                <label style="color: Red; font-size: small; vertical-align: middle;">*</label>
            </td>
            <td>
                <input id="txtName" onfocus="DoFocus(this);" class="form-control input-sm" style="width:300px;" />
            </td>
         <td colspan="2"></td>
            </tr>
            <tr>
             <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
                End Date
                 <label style="color: Red; font-size: small; vertical-align: middle;">*</label>
            </td>
            <td>
                <input type="text" class="form-control input-sm" style="width: 90px;" id="txtEndDate"
                    placeholder="DD/MM/YYYY"/>
            </td>
            <td colspan="2"></td>
        </tr>
        <tr>
         <td>
             <input type="text" style="width: 10px; display:none;" class="form-control input-sm" id="txtupdateid"
                    readonly="readonly"/>
            </td>
        </tr>
        <tr>
            <td colspan="4" style="text-align: center;">
                <input type="button" class="btn btn-primary" id="btnSubmit" value="SUBMIT"/>
                 <input type="button" class="btn btn-primary" id="btnUpdate" value="UPDATE"/>
                 <input type="button" class="btn btn-primary" id="btnGenerate" value="GENERATE" OnClick="btngenerate_Click"
                       />
                <input type="button" class="btn btn-primary" id="btnClear" value="CLEAR" onclick="Clear()" />
                <input type="button" class="btn btn-primary" id="btnExit" value="EXIT" onclick="window.location='../Home/HomeDashboard'" />
            </td>
        </tr>
    </table>
</asp:Content>

