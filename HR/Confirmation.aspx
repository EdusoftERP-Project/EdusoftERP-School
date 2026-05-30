<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" 
AutoEventWireup="true" CodeFile="Confirmation.aspx.cs" Inherits="HR_Confirmation" %>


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
<%--    <link href="../Content/css/JAlertUI.css" rel="stylesheet" type="text/css" />--%>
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
         .even{background-color:#E5E4E2}
    </style>
    <link href="../Content/css/custom.css" rel="stylesheet" type="text/css" />
    <script type="text/javascript">
        $(document).ready(function () {
//            var elementName = $('.pageHead').val();
//            $('#pageHead').text(elementName).attr("href", "../MENUS/HRMenu.aspx");
//            $('#subHead').text('CONFIRMATION LETTER');
            $('#txtdate')[0].value = fngetDate();
            $("#txtdate").mask("99/99/9999", { placeholder: 'DD/MM/YYYY' });
            $("#txtJoiningDate").mask("99/99/9999", { placeholder: 'DD/MM/YYYY' });
            $("#txtdate").click(function () {
                return validateDate($("#txtdate")[0].value, "#txtdate");
            });
            $("#txtdate").blur(function () {

                if ($("#txtdate")[0].value != "")
                    return validateDate($("#txtdate")[0].value, "#txtdate");
                else
                    $("#txtdate").focus();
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
                    $("#hiddendemo").hide();
                    $("#tableUpdate").hide();
                    $("#tableAdd").show();
                }

                else {
                    $("#btnUpdate").show();
                    $("#btnSubmit").hide();
                    $("#txtbankname").focus();
                    $("#tableUpdate").show();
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
                    $("#txtbankname").focus();
                    $("#tableAdd").show();
                }
            });

            $("#btnSubmit").click(function () {
                debugger;
                if ($("#ddlPost").val() == "") {
                    jAlert('Please select post', 'Error Message', function (r) {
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
                        data: "{ConfirmationId: '" + $("#txtid").val() + "',Confirmation_Date: '" + $("#txtdate").val() + "', New_Total: '" + $("#txtNewTotal").val() + "', Increment: '" + $("#txtIncrement").val() + "' ,  Leave_Approved: '" + $("#txtLeave").val() + "',val:'" + $('input[name=Chknewupdate]:checked').val() + "'}",
                        url: "Confirmation.aspx/NewConfirmationLetterEntry",
                        contentType: "application/json;charset=utf-8",
                        dataType: "json",
                        success: function (msg) {
                            debugger;
                            if (msg.d == "-1") {
                                jAlert('Confirmation Letter already Generated', 'Error Message', function (r) {

                                });
                                return;
                            }
                            else {
                                jAlert('Confirmation Letter Added', 'Information Message', function (r) {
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
                        url: "Confirmation.aspx/UpdateConfirmationLetter",
                        data: "{ConfirmationId: '" + $("#txtid").val() + "', Confirmation_Date: '" + $("#txtdate").val() + "',New_Total: '" + $("#txtNewTotal").val() + "', Increment: '" + $("#txtIncrement").val() + "' , Leave_Approved: '" + $("#txtLeave").val() + "' , val:'" + $('input[name=Chknewupdate]:checked').val() + "', Id: '" + $("#txtupdateid").val() + "'}",
                        contentType: "application/json;charset=utf-8",
                        dataType: "json",
                        success: function (msg) {
                            debugger;
                            if (msg.d == "-1") {
                                jAlert('Confirmation Letter details already exists', 'Error Message', function (r) {
                                });
                                return;
                            }
                            else {
                                jAlert('Confirmation Letter Details updated', 'Information Message', function (r) {
                                    Clear();
                                });
                                return;
                            }
                        },
                        error: function (msg) {
                            jAlert('Confirmation Letter Details not updated', 'Error Message', function (r) {

                            });
                        }

                    });
                }
            });
        });

        function OnBlurCalculation(amt) {
            debugger;
            if ($('#txtOthers')[0].value == "" || $('#txtOthers')[0].value == "0" || $('#txtOthers')[0].value == "0.00") {
                // $('#txtQuantity').value= "0.00";
                $('#txtNewTotal')[0].value = "0.00";
            }
            else {
                debugger;
                $('#txtNewTotal')[0].value = parseFloat($('#txtBasic')[0].value) + parseFloat($('#txtHRA')[0].value) + parseFloat($('#txtConveyance')[0].value) + parseFloat($('#txtBook')[0].value) + parseFloat($('#txtCCA')[0].value) + parseFloat($('#txtChildEducation')[0].value) + parseFloat($('#txtMedical')[0].value) + parseFloat($('#txtTelephone')[0].value) + parseFloat($('#txtBus')[0].value) + parseFloat($('#txtOthers')[0].value);
                $('#txtNewTotal').show();
            }
        }

        function fnPostdetails(control) {
            debugger;
            $.ajax({
                type: "POST",
                url: "Confirmation.aspx/ConfirmationletterDetails",
                data: "{Name:'" + $(control)[0].value + "',Post:'" + $("#ddlPost option:selected").text() + "', State: '" + ($("#rbtAddition").is(":checked") == "1" ? "1" : $("#rbtUpdation").is(":checked") == "1" ? "2" : "0") + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    $(control).autocomplete
                    ({
                        source: msg.d,
                        select: function (event, ui) {
                            var loc_array = ui.item.value.split('|');
                            debugger;
                            $('#txtid')[0].value = LTrim(RTrim(loc_array[14]));
                            $('#txtName')[0].value = LTrim(RTrim(loc_array[0]));
                            $('#txtJoiningDate')[0].value = LTrim(RTrim(loc_array[1]));
                            $('#txtApproved')[0].value = LTrim(RTrim(loc_array[2]));
                            $('#txtTotal')[0].value = LTrim(RTrim(loc_array[3]));
                            $('#txtBasic')[0].value = LTrim(RTrim(loc_array[4]));
                            $('#txtHRA')[0].value = LTrim(RTrim(loc_array[5]));
                            $('#txtConveyance')[0].value = LTrim(RTrim(loc_array[6]));
                            $('#txtBook')[0].value = LTrim(RTrim(loc_array[7]));
                            $('#txtCCA')[0].value = LTrim(RTrim(loc_array[8]));
                            $('#txtChildEducation')[0].value = LTrim(RTrim(loc_array[9]));
                            $('#txtMedical')[0].value = LTrim(RTrim(loc_array[10]));
                            $('#txtTelephone')[0].value = LTrim(RTrim(loc_array[11]));
                            $('#txtBus')[0].value = LTrim(RTrim(loc_array[12]));
                            $('#txtOthers')[0].value = LTrim(RTrim(loc_array[13]));
                             $('#txtNewTotal')[0].value = LTrim(RTrim(loc_array[15]));
                            $('#txtIncrement')[0].value = LTrim(RTrim(loc_array[16]));
                            $('#txtLeave')[0].value = LTrim(RTrim(loc_array[17]));
                            $('#txtupdateid')[0].value = LTrim(RTrim(loc_array[18]));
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
            $("#txtid").val('');
            $("#txtJoiningDate").val('');
            $("#txtApproved").val('');
            $("#txtBasic").val('');
            $("#txtHRA").val('');
            $("#txtConveyance").val('');
            $("#txtBook").val('');
            $("#txtChildEducation").val('');
            $("#txtMedical").val('');
            $("#txtTelephone").val('');
            $("#txtBus").val('');
            $("#txtOthers").val('');
            $("#txtCCA").val('');
            $("#txtTotal").val('');
            $("#txtNewTotal").val('');
            $("#txtIncrement").val('');
            $("#txtLeave").val('');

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
    <%--  <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
       HR >> Confirmation Letter </span>--%>
   <table style="width: 70%;" class="data-table" id="table1" align="center"
      border="0">
      <tr>
            <td colspan="4" align="center" >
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
                Date
                <label style="color: Red; font-size: small; vertical-align: middle;"></label>
            </td>
            <td>
                <input type="text" class="form-control input-sm" style="width: 170px;" id="txtdate"
                    placeholder="DD/MM/YYYY" />
            </td>
            <td colspan="2">
            </td>
    </tr>
      <tr>
         <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;
            width: 25%;">
            Post
            <label style="color: Red; font-size: small; vertical-align: middle;">
               *</label>
         </td>
         <td style="width: 200px;">
            <select id="ddlPost" class="form-control input-sm" style="width: 200px;">
            </select>
         </td>
         <td colspan="2">
         </td>
         </tr>
         <tr>
         <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 20px;">
            Name
            <label style="color: Red; font-size: small; vertical-align: middle;">
               *</label>
         </td>
         <td>
            <input type="text" class="form-control input-sm" style="width: 300px;" id="txtName" />
         </td>
           <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
           Emp_Id
         </td>
         <td>
            <input type="text" style="width: 100px;" class="form-control input-sm" id="txtid"
               readonly="readonly" />
         </td>
      </tr>
      <tr>
      <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
                Joining Date
                 <label style="color: Red; font-size: small; vertical-align: middle;"></label>
            </td>
        <td>
          <input type="text" class="form-control input-sm" style="width: 50px;" id="txtJoiningDate"
                    placeholder="DD/MM/YYYY" />
        </td>
         <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
                Approved By
                 <label style="color: Red; font-size: small; vertical-align: middle;"></label>
            </td>
            <td>
             <input type="text" style="width: 225px; text-transform: uppercase;" class="form-control input-sm"
                    id="txtApproved" />
            </td>
      </tr>
      <tr>
      <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
            Gross
            <label style="color: Red; font-size: small; vertical-align: middle;">
            </label>
         </td>
         <td>
            <input type="text" class="form-control input-sm" style="width: 250px;" id="txtTotal" readonly="readonly" />
         </td>
      </tr>
      <tr>
         <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
            Basic
            <label style="color: Red; font-size: small; vertical-align: middle;">
            </label>
         </td>
         <td>
            <input type="text" class="form-control input-sm" style="width: 250px;" id="txtBasic" />
         </td>
         <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
            HRA
           
         </td>
         <td>
            <input type="text" class="form-control input-sm" style="width: 250px;" id="txtHRA" />
         </td>
      </tr>
      <tr>
         <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
            Conveyance 
         </td>
         <td>
            <input type="text" class="form-control input-sm" style="width: 250px;" id="txtConveyance" />
         </td>
         <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
            Books
         </td>
         <td>
            <input type="text" class="form-control input-sm" style="width: 250px;" id="txtBook" />
         </td>
      </tr>
      <tr>
         <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
            CCA
         </td>
         <td>
            <input type="text" class="form-control input-sm" style="width: 250px;" id="txtCCA" />
         </td>
         <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
            Child Education
         </td>
         <td>
            <input type="text" class="form-control input-sm" style="width: 250px;" id="txtChildEducation" />
         </td>
      </tr>
      <tr>
         <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
            Medical
         </td>
         <td>
            <input type="text" class="form-control input-sm" style="width: 250px;" id="txtMedical" />
         </td>
         <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
            Telephone
         </td>
         <td>
            <input type="text" class="form-control input-sm" style="width: 250px;" id="txtTelephone" />
         </td>
      </tr>
      <tr>
         <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
            Bus
         </td>
         <td>
            <input type="text" class="form-control input-sm" style="width: 250px;" id="txtBus" />
         </td>
         <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
            Others
         </td>
         <td>
            <input type="text" class="form-control input-sm" style="width: 250px;" id="txtOthers"
             onblur="OnBlurCalculation(this);"/>
         </td>
      </tr>
      <tr>
       <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
            New Gross
            <label style="color: Red; font-size: small; vertical-align: middle;">*
            </label>
         </td>
          <td>
            <input type="text" class="form-control input-sm" style="width: 250px;" id="txtNewTotal" />
         </td>
          <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
            Increment
            <label style="color: Red; font-size: small; vertical-align: middle;">*
            </label>
         </td>
          <td>
            <input type="text" class="form-control input-sm" style="width: 250px;" id="txtIncrement" />
         </td>
      </tr>
      <tr>
       <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
            Leave Approved
            <label style="color: Red; font-size: small; vertical-align: middle;">*
            </label>
         </td>
          <td>
            <input type="text" class="form-control input-sm" style="width: 250px;" id="txtLeave" />
         </td>
         <td colspan="2">
         </td>
      </tr>
      <tr>
            <td>
                <input type="text" style="width: 10px; display:none;" class="form-control input-sm" id="txtupdateid"
                    readonly="readonly"/>
            </td>
      </tr>
      <tr>
         <td colspan="4" style="text-align: center;">
            <input type="button" class="btn btn-primary" id="btnSubmit" value="SUBMIT" />
            <input type="button" class="btn btn-primary" id="btnUpdate" value="UPDATE" />
            <input type="button" class="btn btn-primary" id="btnClear" value="CLEAR" onclick="Clear()" />
            <input type="button" class="btn btn-primary" id="btnExit" value="EXIT" onclick="window.location='../Home/HomeDashboard'" />
         </td>
      </tr>
   </table>
</asp:Content>

