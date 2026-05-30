<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="CompanyIncomeMaster.aspx.cs" Inherits="CompanyIncomeMaster" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

 <script src="../Content/Script/DefaultScript.js" type="text/javascript"></script>
    <script src="../Javascript/json2.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-ui-1.8.9.custom.min.js"></script>
    <script src="../Javascript/dateInputmask.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery.ajax_upload.0.6.min.js"></script>
    <link href="../Content/css/jquery-ui-1.8.9.custom.css" rel="stylesheet" type="text/css" />

   <%-- <link href="../Content/css/JAlertUI.css" rel="stylesheet" type="text/css" />--%>
    <link href="../Content/css/custom.css" rel="stylesheet" type="text/css" />
    <%--   <link href="//ajax.googleapis.com/ajax/libs/jqueryui/1.11.1/themes/ui-darkness/jquery-ui.min.css" rel="stylesheet">--%>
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
          .data-table
        {
            font-family:Book Antiqua;
        }
   
      .table table-condensed
        {
            font-family:Book Antiqua;
        }

.table table-bordered
{
            font-family:Book Antiqua;
        }
    </style>
    <link href="../Content/css/custom.css" rel="stylesheet" type="text/css" />

    <script type="text/javascript" language="javascript">
        $(document).ready(function () {
            $('#wait').hide();
            //  $("#txtrate").mask("99.99", { placeholder: '__.__' });

            debugger;
            FunGetPerson();
           

            $("#txtexpirydate").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
            $('#txtexpirydate')[0].value = fngetDate();
            //$("#txtexpirydate").datepicker({
            //    dateFormat: 'dd/mm/yyyy'
            //});


            $('#ddltds').bind('change', function () {
                debugger;
                if ($('#ddltds option:selected').text() == "NO") {
                    $("#txtrate").attr('disabled', 'disabled');
                    //                    $("#txtpancard").attr('disabled', 'disabled');

                }
                else {
                    $("#txtrate").attr('disabled', false);
                    //                    $("#txtpancard").attr('disabled', false);


                }
            });


            //<input type="hidden" value="Masters" class="pageHead" /> 

            $('#txtname').focus();
            $('#txtcompanyexpensecode').bind('keydown', function (e) {
                if ($('input[name=radiobutton]:checked').val() == "2") {
                    if ($('#txtcompanyexpensecode')[0].value != "") {

                        fnGetExistingCompanyExpenseDetails();

                    }
                }
            });

        });

        function FunGetPerson() {
            debugger;
            $.ajax({
                type: "post",
                url: "CompanyIncomeMaster.aspx/getpersons",
                data: "",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                   // $('#txtjobofcompany').empty();
                    $('#txtjobofcompany').append("<option value='0'>--Select--</option>");
                    $.each(JSON.parse(msg.d), function (index, obj) {
                        $('#txtjobofcompany').append("<option value='" + obj.Id + "'>" + obj.Class_Name + "</option>");
                    });

                },
                Error: function () {
                }
            });

        }

        function fninsertcompanyexpensedetails() {
            debugger;
            var chk = 0;
            if ($('#chkisselected')[0].checked == true) {
                chk = 1;
            }
            else {
                chk = 0;
            }

            if ($('#txtname')[0].value == "") {
                jAlert('Please enter companys name', 'Warning Message', function (r) {
                    $('#txtname').focus();
                });
                return;
            }
            if ($('#txtaddress')[0].value == "") {
                jAlert('Please enter companys address ', 'Warning Message', function (r) {
                    $('#txtaddress').focus();
                });
                return;
            }
            if ($('#txtphoneno')[0].value == "") {
                jAlert('Please enter  companys phone number ', 'Warning Message', function (r) {
                    $('#txtphoneno').focus();
                });
                return;
            }
            else {

                funPhonevalidation($('#txtphoneno')[0]);
            }

            if ($('#txtemailid')[0].value == "") {
                jAlert('Please enter companys emailid', 'Warning Message', function (r) {
                    $('#txtemailid').focus();
                });
                return;
            }
            else {

            }


            


            if ($('#txtexpirydate')[0].value == "") {
                jAlert('Please enter expiry date', 'Warning Message', function (r) {
                    $('#txtexpirydate').focus();
                });
                return;
            }
            var chk1 = 0;
            if ($('#chkisselectede')[0].checked == true) {
                chk1 = 1;
            }
            else {
                chk1 = 0;
            }

      


            var ListDetails = [
            //$('#txtcompanyexpensecode')[0].value,
               $('#txtname')[0].value,    //0
               $('#txtaddress')[0].value,
               $('#txtphoneno')[0].value,
               $('#txtfaxno')[0].value,   //3
               $('#txtemailid')[0].value,
             //  $('#txtservicetaxregistrationno')[0].value,  //5
             //   $('#txtjobofcompany option:selected').val(), 
              1,
              // $('#txtjobofcompany')[0].value,
               $('#txtproprietername')[0].value,  //7
               $('#txtproprieteraddress')[0].value,
               $('#txtproprietermobileno')[0].value,   //9
               $('#txtproprieteremailid')[0].value, //10
               chk, //$('input[name=chkisselected]:checked').val(),  //11
               $('input[name=radiobutton]:checked').val(),//12
               $('#hiddenCompanyExpenseCode')[0].value,   //13
             //$('#txtrate')[0].value,
               $('#txtpancard')[0].value, //15
               $('#ddltds option:selected').text(),
               $('#txtexpirydate')[0].value,
               $('#txturl')[0].value,
               $('#txtid')[0].value,
                $('#txtpass')[0].value,
                chk1
               ];


            var jsonText = JSON.stringify({ ilist: ListDetails });

            //call ajax methode tom update
            $.ajax({
                type: "POST",
                data: jsonText,
                url: "CompanyIncomeMaster.aspx/InsertupdateCompanyExpenseDetails",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d != "") {
                        if (msg.d != "Error") {
                            switch (msg.d) {
                                case "150":
                                    jAlert('Company details already exists.', 'Information Message', function (r) {
                                        $('#btnsubmit').prop('disabled', null);
                                        $('#txtname').focus();
                                    });
                                    break;
                                case "100":
                                    jAlert('Company details inserted.', 'Information Message', function (r) {
                                        location.reload(true);
                                    });
                                    break;
                                case "50":
                                    jAlert('Company details updated.', 'Information Message', function (r) {
                                        location.reload(true);
                                    });
                                    break;
                                default:
                                    jAlert('Company details not updated.', 'Information Message', function (r) {
                                    });
                                    break;
                            }
                        }
                        else {
                            jAlert('Error occured while inserting Company details', 'Error Message', function (r) {
                                //ClearForm();
                            });
                            return;
                        }
                    }
                    else {
                        jAlert('Operation not executed, contact to administrator..', 'Error Message', function (r) {
                            //ClearForm();
                        });
                        return;
                    }
                },
                error: function (msg) {
                    jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
                        //ClearForm();
                    });
                    return;
                    //return;
                }
            });
           // $('#btnsubmit').prop('disabled', 'disabled');
        }


        function deleteRow(tableID) {
            try {
                var table = document.getElementById(tableID);
                var rowCount = table.rows.length;

                for (var i = 1; i < rowCount; i++) {
                    var row = table.rows[i];

                    table.deleteRow(i);
                    rowCount--;
                    i--;
                }
            }
            catch (e) {
                alert(e);
            }
        }


        function fnGetExistingCompanyExpenseDetails() {
            $('#wait').show();
            $('#autocompleteTable').show();
            deleteRow('autocompleteTable');
            $.ajax({
                type: "POST",
                url: "CompanyIncomeMaster.aspx/GetExistingCompanyDetailsForaddtable",

                data: "",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d.length > 0) {
                        $('#table1').hide();
                        $('#autocompleteTable').show();
                        addTableRow('#autocompleteTable', msg);
                        $('#wait').hide();
                    }
                    else
                        jAlert('Record not found', 'Information Message', function (r) { $('#txtname').focus(); });
                    $('#wait').hide();
                },
                error: function () {
                    jAlert('Loading Error', 'Error Message', function (r) { });
                    $('#wait').hide();
                }
            });
        }
        function fngetCompanyName(control) {
            $.ajax({
                type: "POST",
                url: "../MasterPage/Default.aspx/GetCompany_NamewithDetails",
                data: "{}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    $(control).autocomplete({ source: msg.d,
                        select: function (event, ui) {
                            var loc_array = ui.item.value.split('|');
                            $(control)[0].value = LTrim(RTrim(loc_array[1]));
                            $("#txtcompanyexpensecode")[0].value = LTrim(RTrim(loc_array[0]));
                            return false;
                        }
                    });
                },
                error: function (msg) {
                    jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
                        control.focus();
                    });
                    return;
                }
            });
        }

        function Update(CompanyExpense_Code) {
            $.ajax({
                type: "POST",
                url: "CompanyIncomeMaster.aspx/GetExistingCompanyDetails",
                data: "{CompanyExpense_Code:'" + CompanyExpense_Code + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d.length > 0) {
                        debugger;
                        $('#table1').show();
                        $('#autocompleteTable').hide();
                        AssignvalueTextBoxes(msg.d[0]);
                    }
                    else
                        jAlert('Record not found', 'Information Message', function (r) {
                            $('#txtname').focus();
                        });
                },
                error: function () {
                    jAlert('Loading Error', 'Error Message', function (r) { $('#txtname').focus(); });
                }
            });
        }
        function AssignvalueTextBoxes(item) {
            debugger;
            $('#hiddenCompanyExpenseCode')[0].value = item.ID;
            $('#txtcompanyexpensecode')[0].value = item.ID;
            $('#txtname')[0].value = item.CompanyExpense_Name;
            $('#txtaddress')[0].value = item.Address;
            $('#txtphoneno')[0].value = item.FatherMobile;
            $('#txtfaxno')[0].value = item.DD;
            $('#txtemailid')[0].value = item.Email;
            $('#txtjobofcompany').empty();
            $('#txtjobofcompany').append("<option  value='" + item.FeeTypeint + "'>" + item.Remarks + "</option>");
            $('#txtproprietername')[0].value = item.Name;
            $('#txtproprieteraddress')[0].value = item.CompanyAddress;
            $('#txtproprietermobileno')[0].value = item.ContactNo;
            $('#txtproprieteremailid')[0].value = item.FatherMail;
            $('#txturl')[0].value = item.uniform;
            $('#txtid')[0].value = item.MenuID;
            $('#txtpass')[0].value = item.Password;
            $('#chkisselectede')[0].value = item.OW;
            $('#chkisselected')[0].value = item.ISBN;
            FunGetPerson();
            if (item.ISBN == 1) {
                $('#chkisselected')[0].checked = true;
            }
            else {
                $('#chkisselected')[0].checked = false;
            }
            FunGetPerson();
            if (item.OW == 1) {
                $('#chkisselectede')[0].checked = true;
            }
            else {
                $('#chkisselectede')[0].checked = false;
            }
            // $('#chkisselected')[0].checked = item.Isselected;
            $('#txtname').focus();
            //$('#txtcolgcode')[0].value = item.CollgCode;
            $("#ddltds").append("<option Selected='Selected'>" + item.Access + "</option>");
           // $('#txtrate')[0].value = item.Rate;
            $('#txtpancard')[0].value = item.FormNumber;
            $('#txtexpirydate')[0].value = item.Date;
        }

        function fnValidateCompanyPhoneNumOnAdditionOnUpdation(value) {
            if ($('input[name=radiobutton]:checked').val() == "2") {
                //fnValidatePhoneNumOnUpdation(value);
            }
            else {
                if ($('input[name=radiobutton]:checked').val() == "1") {
                    //  fnValidatePhoneNumOnAddition(value);
                }
            }
        }
        function fnValidatePhoneNumOnAddition(value) {
            var companyphoneNum = $('#txtphoneno')[0].value;
//            if ($('#txtphoneno')[0].value.length != 11) {
//                jAlert('PhoneNo should be 11 digit', 'Error Message', function (r) { });
//            }
            $.ajax
                ({
                    type: "POST",
                    url: "CompanyIncomeMaster.aspx/ValidateCompanyPhoneNumOnAddition",
                    data: "{CompanyExpense_PhoneNo:'" + companyphoneNum + "',radiobtnval:" + $('input[name=radiobutton]:checked').val() + "}",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        if (msg.d != null || msg.d != "null") {
                            if (msg.d == 0) {
                                // if ($('input[name=radiobutton]:checked').val() == "1") {
                                jAlert('PhoneNumber Already Exists', 'Error Message', function (r) { });
                                $('#btnsubmit').prop('disabled', 'disabled');
                                //}
                            }
                            else {
                                $('#btnsubmit').prop('disabled', null);
                            }
                        }
                    },
                    error: function (msg) {
                        jAlert('Error Description:' + msg.d, 'Error Message', function (r) { });
                        return;
                    }
                });
        }
        function fnValidatePhoneNumOnUpdation(value) {
            var companyphoneNum = $('#txtphoneno')[0].value;
            if ($('#txtphoneno')[0].value.length != 10) {
                jAlert('PhoneNo. should be 10 digit', 'Error Message', function (r) { });
            }
            else {
                var CompanyExpense_Code = 0;
                if ($('input[name=radiobutton]:checked').val() == "2") {
                    var CompanyExpense_Code = $('#hiddenCompanyExpenseCode')[0].value;
                }
                $.ajax
                ({
                    type: "POST",
                    url: "CompanyIncomeMaster.aspx/ValidateCompanyPhoneNumOnUpdation",
                    data: "{CompanyExpense_PhoneNo:'" + companyphoneNum + "',CompanyExpense_Code:" + $('#hiddenCompanyExpenseCode')[0].value + ",radiobtnval:" + $('input[name=radiobutton]:checked').val() + "}",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        if (msg.d != null || msg.d != "null") {
                            if (msg.d == 0) {
                                // if ($('input[name=radiobutton]:checked').val() == "1") {
                                jAlert('PhoneNumber Already Exists', 'Error Message', function (r) { });
                                $('#btnsubmit').prop('disabled', 'disabled');
                                //}
                            }
                            else {
                                $('#btnsubmit').prop('disabled', null);
                            }
                        }
                    },
                    error: function (msg) {
                        jAlert('Error Description:' + msg.d, 'Error Message', function (r) { });
                        return;
                    }
                });
            }
        }
        function fnValidateCompanyEmailIdOnAdditionOnUpdation(control) {
            if ($('input[name=radiobutton]:checked').val() == "2") {
                // fnValidateCompanyEmailIDOnUpdation(control);
            }
            else {
                if ($('input[name=radiobutton]:checked').val() == "1") {
                    //   fnValidateCompanyEmailIDOnAddition(control);
                }
            }
        }
        function fnValidateCompanyEmailIDOnAddition(control) {
            if (EmailId != '') {
                var result = OnBlurEmailValidation(control);

                if (result == true) {
                    var EmailId = $('#txtemailid')[0].value;
                    $.ajax
                    ({
                        type: "POST",
                        url: "CompanyIncomeMaster.aspx/ValidateCompanyEmailIdOnAddition",
                        data: "{CompanyExpense_EmailID:'" + EmailId + "',radiobtnval:" + $('input[name=radiobutton]:checked').val() + "}",
                        contentType: "application/json; charset=utf-8",
                        dataType: "json",
                        success: function (msg) {
                            if (msg.d != null || msg.d != "null") {
                                if (msg.d == -2) {
                                    jAlert('Company EmailID Already Exists', 'Error Message', function (r) {
                                        //jAlert('Emailid Already Exists', 'Error Message', function(r){});
                                        $('#btnsubmit').attr('disabled', 'disabled');
                                    });
                                    return;
                                }
                                else {
                                    $('#btnsubmit').prop('disabled', null);
                                }
                            }
                        },
                        error: function (msg) {
                            jAlert('Error Description  :' + msg.d, 'Error Message', function (r) {
                            });
                            return;
                        }
                    });
                }
                else {
                    jAlert('Please Enter Valid Companys Email', 'Error Message', function (r) { });
                    $('#btnsubmit').prop('disabled', 'disabled');
                }
            }
            else {
                $('#btnsubmit').attr('disabled', 'disabled');
            }
        }


        function PromptAlert(strCompID, compCode) {
            debugger;
            jConfirm('Are you sure to delete Company - ' + strCompID + ' ?', 'Prompt for deletion', function (r) {
                if (r) {
                    fndeletebatch(strCompID);
                }
            });
        }
        function fndeletebatch(strCompID) {
            debugger;
            $.ajax(
               {
                   type: "POST",
                   url: "CompanyIncomeMaster.aspx/Deletebatch",
                   data: "{CompCode:'" + strCompID + "'}",
                   contentType: "application/json; charset=utf-8",
                   dataType: "json",
                   success: function (msg) {
                       switch (msg.d) {
                           case "100":
                               jAlert('Company deleted successfully', 'Record deleted', function (r) {
                                   window.location.reload();
                               });
                               break;
                           case "50":
                               jAlert('Master not deleted, Master have Entries.', 'Record not deleted', function (r) { $('#txtbatchcode').focus() });
                               break;
                           case "0":
                           case "-1":
                               jAlert('Company not deleted.', 'Record not deleted', function (r) { });
                               break;
                       }
                   },
                   error: function () {
                       jAlert('Error occured while deleting record.' + msg, 'Error occured', function (r) { });
                   }
               });
        }


        function fnValidateCompanyEmailIDOnUpdation(value) {

            if (EmailId != '') {
                //var result=OnBlurEmailValidation($('#txtprofessoremailid')[0]);
                var result = OnBlurEmailValidation(value);
                var CompanyExpense_Code = 0;
                if (result == true) {
                    if ($('input[name=radiobutton]:checked').val() == "2") {
                        var CompanyExpense_Code = $('#hiddenCompanyExpenseCode')[0].value;
                    }
                    var EmailId = $('#txtphoneno')[0].value;
                    $.ajax
                    ({
                        type: "POST",
                        url: "CompanyIncomeMaster.aspx/ValidateCompanyEmailId",
                        data: "{CompanyExpense_EmailID:'" + EmailId + "',CompanyExpense_Code:" + CompanyExpense_Code + ",radiobtnval:" + $('input[name=radiobutton]:checked').val() + "}",
                        contentType: "application/json; charset=utf-8",
                        dataType: "json",
                        success: function (msg) {
                            if (msg.d != null || msg.d != "null") {
                                if (msg.d == -2) {
                                    jAlert('Company EmailID Already Exists', 'Error Message', function (r) {
                                        //jAlert('Emailid Already Exists', 'Error Message', function(r){});
                                        $('#btnsubmit').attr('disabled', 'disabled');
                                    });
                                    return;
                                }
                                else {
                                    $('#btnsubmit').prop('disabled', null);
                                }
                            }
                        },
                        error: function (msg) {
                            jAlert('Error Description  :' + msg.d, 'Error Message', function (r) {
                            });
                            return;
                        }
                    });
                }
                else {
                    jAlert('Please Enter Valid Companys Email', 'Error Message', function (r) { });
                    $('#btnsubmit').prop('disabled', 'disabled');
                }
            }
            else {
                $('#btnsubmit').attr('disabled', 'disabled');
            }
        }


        function fnValidateProprieterMobileNumOnAdditionOnUpdation(value) {
            if ($('input[name=radiobutton]:checked').val() == "2") {
                fnValidateProprieterMobileNumOnUpdation(value);
            }
            else {
                if ($('input[name=radiobutton]:checked').val() == "1") {
                    fnValidateProprieterMobileNumOnAddition(value);
                }
            }
        }
        function fnValidateProprieterMobileNumOnAddition(value) {
            var proprieterMobileNum = $('#txtproprietermobileno')[0].value;
            if ($('#txtproprietermobileno')[0].value.length != 10) {
                jAlert('Mobile Number. should be 10 digit', 'Error Message', function (r) { });
            }
            $.ajax
                ({
                    type: "POST",
                    url: "CompanyIncomeMaster.aspx/ValidateProprieterMobileNumOnAddition",
                    data: "{Proprieter_MobileNo:'" + proprieterMobileNum + "',radiobtnval:" + $('input[name=radiobutton]:checked').val() + "}",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        if (msg.d != null || msg.d != "null") {
                            if (msg.d == 0) {
                                // if ($('input[name=radiobutton]:checked').val() == "1") {
                                jAlert('Mobile Number Already Exists', 'Error Message', function (r) { });
                                $('#btnsubmit').prop('disabled', 'disabled');
                                //}
                            }
                            else {
                                $('#btnsubmit').prop('disabled', null);
                            }
                        }
                    },
                    error: function (msg) {
                        jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
                        });
                        return;
                    }
                });
        }

        // pan card validation
        function fnValidateProprieterPANNumOnAdditionOnUpdation(value) {
            if ($('input[name=radiobutton]:checked').val() == "2") {
                fnValidateProprieterPANNumOnAdditionOnUpdation(value);
            }
            else {
                if ($('input[name=radiobutton]:checked').val() == "1") {
                    fnValidateProprieterPANNumOnAddition(value);
                }
            }
        }
        function fnValidateProprieterPANNumOnAddition(value) {
            var proprieterPanNum = $('#txtpancard')[0].value;
            if ($('#txtpancard')[0].value.length != 10) {
                jAlert('PAN CARD Number. should be 10 digit', 'Error Message', function (r) { });
            }

            $.ajax
                ({
                    type: "POST",
                    url: "CompanyIncomeMaster.aspx/ValidateProprieterPAnNumOnAddition",
                    data: "{Proprieter_PanNo:'" + proprieterpancard + "',radiobtnval:" + $('input[name=radiobutton]:checked').val() + "}",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        if (msg.d != null || msg.d != "null") {
                            if (msg.d == 0) {
                                // if ($('input[name=radiobutton]:checked').val() == "1") {
                                jAlert('Pan Number Already Exists', 'Error Message', function (r) { });
                                $('#btnsubmit').prop('disabled', 'disabled');
                                //}
                            }
                            else {
                                $('#btnsubmit').prop('disabled', null);
                            }
                        }
                    },
                    error: function (msg) {
                        jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
                        });
                        return;
                    }
                });
        }

        function fnValidateProprieterMobileNumOnUpdation(value) {
            var proprieterMobileNum = $('#txtproprietermobileno')[0].value;
            if ($('#txtproprietermobileno')[0].value.length != 10) {
                jAlert('Mobile Number. should be 10 digit', 'Error Message', function (r) { });
            }
            else {
                var CompanyExpense_Code = 0;
                if ($('input[name=radiobutton]:checked').val() == "2") {
                    var CompanyExpense_Code = $('#hiddenCompanyExpenseCode')[0].value;
                }
                $.ajax
                ({
                    type: "POST",
                    url: "CompanyIncomeMaster.aspx/fnValidateProprieterMobileNumOnUpdation",
                    data: "{Proprieter_MobileNo:'" + proprieterMobileNum + "',CompanyExpense_Code:" + $('#hiddenCompanyExpenseCode')[0].value + ",radiobtnval:" + $('input[name=radiobutton]:checked').val() + "}",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        if (msg.d != null || msg.d != "null") {
                            if (msg.d == 0) {
                                // if ($('input[name=radiobutton]:checked').val() == "1") {
                                jAlert('Mobile Number Already Exists', 'Error Message', function (r) { });
                                $('#btnsubmit').prop('disabled', 'disabled');
                                //}
                            }
                            else {
                                $('#btnsubmit').prop('disabled', null);
                            }
                        }
                    },
                    error: function (msg) {
                        jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
                        });
                        return;
                    }
                });
            }
        }
        function fnValidateProprieterEmailIdOnAdditionOnUpdation(control) {
            if ($('input[name=radiobutton]:checked').val() == "2") {
                fnValidateProprieterEmailIDOnUpdation(control);
            }
            else {
                if ($('input[name=radiobutton]:checked').val() == "1") {
                    fnValidateProprieterEmailIDOnAddition(control);
                }
            }
        }
        function fnValidateProprieterEmailIDOnAddition(value) {

            if (EmailId != '') {
                //var result=OnBlurEmailValidation($('#txtprofessoremailid')[0]);
                var result = OnBlurEmailValidation(value);
                if (result == true) {
                    var EmailId = $('#txtproprieteremailid')[0].value;
                    $.ajax
                    ({
                        type: "POST",
                        url: "CompanyIncomeMaster.aspx/ValidateProprieterEmailIdOnAddition",
                        data: "{Proprieter_EmailID:'" + EmailId + "',radiobtnval:" + $('input[name=radiobutton]:checked').val() + "}",
                        contentType: "application/json; charset=utf-8",
                        dataType: "json",
                        success: function (msg) {
                            if (msg.d != null || msg.d != "null") {
                                if (msg.d == -2) {
                                    jAlert('Proprieter Emailid Already Exists', 'Error Message', function (r) {
                                        //jAlert('Emailid Already Exists', 'Error Message', function(r){});
                                        $('#btnsubmit').attr('disabled', 'disabled');
                                    });
                                    return;
                                }
                                else {
                                    $('#btnsubmit').prop('disabled', null);
                                }
                            }
                        },
                        error: function (msg) {
                            jAlert('Error Description  :' + msg.d, 'Error Message', function (r) {
                            });
                            return;
                        }
                    });
                }
                else if (result == false) {
                    jAlert('Please Enter Valid Proprieter Email', 'Error Message', function (r) { });
                    $('#btnsubmit').prop('disabled', 'disabled');
                }
            }
            else {
                $('#btnsubmit').attr('disabled', 'disabled');
            }
        }
        function fnValidateProprieterEmailIDOnUpdation(value) {
            if (EmailId != '') {
                //var result=OnBlurEmailValidation($('#txtprofessoremailid')[0]);
                var result = OnBlurEmailValidation(value);
                var CompanyExpense_Code = 0;
                if (result == true) {
                    if ($('input[name=radiobutton]:checked').val() == "2") {
                        var CompanyExpense_Code = $('#hiddenCompanyExpenseCode')[0].value;
                    }
                    var EmailId = $('#txtproprieteremailid')[0].value;
                    $.ajax
                    ({
                        type: "POST",
                        url: "CompanyIncomeMaster.aspx/ValidateProprieterEmailIdOnUpdation",
                        data: "{Proprieter_EmailID:'" + EmailId + "',CompanyExpense_Code:" + CompanyExpense_Code + ",radiobtnval:" + $('input[name=radiobutton]:checked').val() + "}",
                        contentType: "application/json; charset=utf-8",
                        dataType: "json",
                        success: function (msg) {
                            if (msg.d != null || msg.d != "null") {
                                if (msg.d == -2) {
                                    jAlert('Proprieter Emailid Already Exists', 'Error Message', function (r) {
                                        //jAlert('Emailid Already Exists', 'Error Message', function(r){});
                                        $('#btnsubmit').attr('disabled', 'disabled');
                                    });
                                    return;
                                }
                                else {
                                    $('#btnsubmit').prop('disabled', null);
                                }
                            }
                        },
                        error: function (msg) {
                            jAlert('Error Description  :' + msg.d, 'Error Message', function (r) {
                            });
                            return;
                        }
                    });
                }
                else if (result == false) {
                    jAlert('Please Enter Valid Proprieter Email', 'Error Message', function (r) { });
                    $('#btnsubmit').prop('disabled', 'disabled');
                }
            }
            else {
                $('#btnsubmit').attr('disabled', 'disabled');
            }
        }
        function addTableRow(jQtable, msg) {
            var table = document.getElementById(jQtable.replace('#', ''));
            jQtable = $(jQtable);

            for (var z = 0; z < msg.d.length; z++) {
                var count = table.rows.length;
                jQtable.each(function () {
                    var $table = $(this);
                    var n = $('tr:last td', this).length + 1;
                    var tds;
                    if (((count) % 2) === 0)
                        tds = "<tr class='odd'>";
                    else
                        tds = "<tr class='even'>";

                    for (var i = 0; i < n; i++) {
                        debugger;
                        switch (i) {
                            case 0:
                                if (msg.d[z].Isselected == true)
                                    tds += "<td style='width:5%;font-weight:bold; color:Navy' align='center'>";
                                else
                                    tds += "<td style='width:5%;' align='center'>";
                                tds += count;
                                tds += "</td>";
                                break;
                            //                            case 1: 
                            //                                if (msg.d[z].Isselected == true) 
                            //                                    tds += "<td style='width:5%;font-weight:bold; color:Navy' align='center'>"; 
                            //                                else 
                            //                                    tds += "<td style='width:5%;' align='center'>"; 
                            //                                tds += msg.d[z].ID; 
                            //                                tds += "</td>"; 
                            //                                break; 
                            case 1:
                                if (msg.d[z].Isselected == true)
                                    tds += "<td style='width:30%;font-weight:bold; color:Navy' align='left'>";
                                else
                                    tds += "<td style='width:30%;' align='left' >";
                                tds += msg.d[z].CompanyExpense_Name;
                                tds += "</td>";
                                break;
                            case 2:
                                if (msg.d[z].Isselected == true)
                                    tds += "<td style='width:45%;font-weight:bold; color:Navy' align='left'>";
                                else
                                    tds += "<td style='width:45%; 'align='left' >";
                                tds += msg.d[z].Address;
                                tds += "</td>";
                                break;
                            case 3:
                                if (msg.d[z].Isselected == true)
                                    tds += "<td style='width:15%;font-weight:bold; color:Navy ;text-transform: lowercase;' align='left'>";
                                else
                                tds += "<td style='width:15%;text-transform: lowercase; ' align='left' >";
                                tds += msg.d[z].Email;
                                tds += "</td>";
                                break;
                            case 4:
                                if (msg.d[z].Isselected == true)
                                    tds += "<td style='width:15%;font-weight:bold; color:Navy' align='center'>";
                                else
                                    tds += "<td style='width:10%;' align='center' >";
                                tds += msg.d[z].FatherMobile;
                                tds += "</td>";
                                break;

                                case 5:
                                if (msg.d[z].ISBN == "1")
                                    tds += "<td style='width:30%;font-weight:bold; color:red' align='left'>InActive";
                                else
                                    tds += "<td style='width:30%;color:green;' align='left' >IsActive";
                          
                                tds += "</td>";
                                break;

                                case 6:
                                if (msg.d[z].ORAL == "1")
                                    tds += "<td style='width:30%;display: none;font-weight:bold; color:blue' align='left'>Own";
                                else
                                    tds += "<td style='width:30%;color:green;display: none;' align='left' >";
                          
                                tds += "</td>";
                                break;
                            case 7:
                                tds += "<td style='width:15%; 'align='center' >";
                                var Access = '<%= Session["Access"] %>';
                                tds += "<a href='#' onclick='Update(" + msg.d[z].ID + ")' class='btn btn-info btn-xs'><b>Edit</b>&emsp;<span class='glyphicon glyphicon-edit'></span></a>"
                                tds += "</td>";

                               
                            


                        }
                    }
                    tds += '</tr>';

                    if ($('tbody', this).length > 0) {
                        $('tbody', this).append(tds);
                    }
                    else {
                        $(this).append(tds);
                    }
                });
            }
        }


        function OnRadioClick(ratio) {
        debugger;

            $('#hiddenCompanyExpenseCode')[0].value = "";
            $('#table1 input:text').each(function (index) {
                var textbox = $(this)[0];
                textbox.value = "";


            });
            $('#table1 input:text').each(function (index) {
                var textbox = $(this)[0];
                textbox.value = "";


            });
            $('#table1').show();
            $('#autocompleteTable').hide();
            $('#btnsubmit').prop('disabled', null);

            if (ratio.value == "2") {
                $('#wait').show();
                $('#rbtexisting').attr('checked', 'checked');
                $('#rbtnew').prop('checked', null);

                $('#btnsubmit')[0].value = "UPDATE";
                //                $('#hiddenCompanyExpenseCode').prop('readonly', null);
                //                $('#hiddenCompanyExpenseCode').focus();
                fnGetExistingCompanyExpenseDetails("0");
            }
            else {
                $('#btnsubmit')[0].value = "SUBMIT";
                $('#rbtnew').attr('checked', 'checked');
                $('#rbtexisting').prop('checked', null);
                $('#txtname').focus();
            }
            //$('#txtCompanyExpenseCode')[0].value="";
            $('#hiddenCompanyExpenseCode')[0].value = "";
            $('#txtname')[0].value = "";
            $('#txtaddress')[0].value = "";
            $('#txtphoneno')[0].value = "";
            $('#txtfaxno')[0].value = "";
            $('#txtemailid')[0].value = "";
           // $('#txtservicetaxregistrationno')[0].value = "";
            $('#txtjobofcompany')[0].value = "";
            $('#txtproprietername')[0].value = "";
            $('#txtproprieteraddress')[0].value = "";
            $('#txtproprietermobileno')[0].value = "";
            $('#txtproprieteremailid')[0].value = "";
            $('#chkisselected')[0].value = "";
            $('#txtcompanyexpensecode')[0].value = "";
            $('#txtexpirydate').val('');
            $('#txtname').focus();



        }
        function funEmailvalidation(obj) {
            var v = OnBlurEmailValidation(obj);
            if (v == false) {
                jAlert('Please Enter Valid Email Address', 'Error Message', function (r) {
                    // test($("#" + obj.id)[0].value="";
                    $("#" + obj.id).focus();
                });
                return;
            }

        }
        function funPhonevalidation(obj) {
            if ($("#" + obj.id)[0].value.length == 10)
            { }
            else {
                jAlert('PhoneNo. should be 10 digit', 'Error Message', function (r) {
                    $("#" + obj.id).focus();
                });
            }
        }
        function funMobilevalidation(obj) {
            if ($("#" + obj.id)[0].value.length == 10)
            { }
            else {
                jAlert('PhoneNo. should be 10 digit', 'Error Message', function (r) {
                    $("#" + obj.id).focus();
                });
            }
        }

        function funPanvalidation(obj) {

            if ($('#ddltds option:selected').text() == "YES") {
                if ($("#" + obj.id)[0].value.length == 10)
                { }
                else {
                    jAlert('Kindly Enter Proper PAN NO.', 'Error Message', function (r) {
                        $("#" + obj.id).focus();
                    });
                }
            }
        }



//        function FnGetSection() {
//            debugger;
//            $.ajax({
//                type: "POST",
//                data: "{}",
//                url: "CompanyIncomeMaster.aspx/Getsection",
//                contentType: "application/json;charset=utf-8",
//                dataType: "json",
//                success: function (msg) {
//                    debugger;
//                    $("#txtjobofcompany").empty();
//                    $("#txtjobofcompany").append("<option value='0'>--SELECT--</option>");
//                    $.each(JSON.parse(msg.d), function (index, obj) {
//                        debugger;
//                        $("#txtjobofcompany").append("<option value='" + obj.id + "'>" + obj.PettyCashType + "</option>");
//                    });
//                },
//                error: function (msg) {
//                    jAlert('Section cannot be added. Try again.', 'Error Message', function (r) {
//                    });
//                }
//            });
//        }

//        FnGetSection();
       

        
    </script>
    <%--==============================================================================html===================================================--%>
    <input         ="hidden" id="hiddenCompanyExpenseCode" enableviewstate="true" style="Display:none;" />   
    <input type="hidden" value="Account" class="pageHead" /> 
    <br />
     <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
        Account >> Client Master </span>
    <div>


      <table class="data-table" style=" display:none;">
            <tr>
                <td align="center" class="pageheader" colspan="3" valign="middle">
                 <input type="radio" value="3" id="Radio1"   class="inputRadio1" name="radiobutton1"
                 onclick="window.location='../Account/CompanyExpenseMaster.aspx'" />&nbsp;&nbsp;<span style=" font-family:Book Antiqua; text-transform:capitalize;">Bills Payment Entry</span>&nbsp&nbsp<input type="radio"
                   value="4" id="Radio2"  checked="checked" class="inputRadio1" name="radiobutton2"  onclick="window.location='../Account/CompanyIncomeMaster.aspx'" />&nbsp;&nbsp;<span style=" font-family:Book Antiqua; text-transform:capitalize;">Sales Payment Entry</span>
                </td>
            </tr>
        </table>

        <table class="data-table">
            <tr>
                <td style="color: black;" align="center" class="pageheader" colspan="5" valign="middle">
                    <input type="radio" value="1" id="rbtnew" checked="checked" class="inputRadio" name="radiobutton"
                        onclick="OnRadioClick(this);" />&nbsp;&nbsp;<span style=" font-family:Book Antiqua; text-transform:capitalize;">Create</span>&nbsp&nbsp
                    <input type="radio" value="2" id="rbtexisting" class="inputRadio" name="radiobutton" onclick="OnRadioClick(this);" />&nbsp;&nbsp;<span style=" font-family:Book Antiqua; text-transform:capitalize;">View</span>
                </td>
            </tr>
        </table>
        <table class="data-table" id="table1">
            <tr>
                <td colspan="2" class="pagedivheader" align="center" style="text-transform:capitalize;" >
                    Company Details
                </td>
            </tr>
            <tr style=" display:none;" >
                <td style="width:25%;padding-left: 5%; text-transform:capitalize;">
                    Company ID&nbsp;&nbsp;
                </td>
                <td >
                    <input id="txtcompanyexpensecode" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm"
                         style="width: 20%; text-transform: none;" value="00" readonly="readonly" />
                </td>
            </tr>
            <tr>
                <td style="width:25%;padding-left: 5%; text-transform:capitalize;">
                    Company Name&nbsp;&nbsp;
                </td>
                <td>
                    <input id="txtname" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm"
                        style="width:30%; float:left; text-transform: capitalize;" />
                    <label id="lblstar" style="font-weight: 500; float:left; margin-left:10px; margin-right:10px; font-size:20px;color:Red;">
                        *</label>
                </td>
            </tr>
            <tr>
                <td style="width:25%;padding-left: 5%; text-transform:capitalize;">
                    Address &nbsp;&nbsp;
                </td>
                <td>
                    <input id="txtaddress" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm"
                        style="width:70%; float:left; text-transform: capitalize;" />
                    <label id="Label1" style="font-weight:500; float:left; margin-left:10px; margin-right:10px; font-size:20px; color: Red">
                        *</label>
                </td>
            </tr>
            <tr>
                <td style="width:25%;padding-left: 5%; text-transform:capitalize;">
                    Mobile No.1 &nbsp;&nbsp;
                </td>
                <td>
                    <input id="txtphoneno" onfocus="DoFocus(this);" onblur="funPhonevalidation(this)" class="form-control input-sm"
                         maxlength="10" onkeydown="fnNumericvalidation(this);" style="width: 50%;float:left;" />
                    <%--fnValidateCompanyPhoneNumOnAdditionOnUpdation(this);--%>
                    <label id="Label6" style="font-weight:500; float:left; margin-left:10px; margin-right:10px; font-size:20px; color: Red">
                        *</label>
                </td>
            </tr>
            <tr>
                <td style="width:25%;padding-left: 5%; text-transform:capitalize;">
                    Mobile No.2&nbsp;&nbsp;
                </td>
                <td>
                    <input id="txtfaxno" onfocus="DoFocus(this);" onblur="DoBlur(this);" onkeydown="fnNumericvalidation(this);" maxlength="10"  class="form-control input-sm"
                        style="width: 50%; float:left;" />
                </td>
            </tr>
            <tr>
                <td style="width:25%;padding-left: 5%;">
                    Email ID&nbsp;&nbsp;
                </td>
                <td>
                    <input id="txtemailid" onfocus="DoFocus(this);" class="form-control input-sm"
                         style="width: 70%; float:left; text-transform: lowercase;" />
                    <%--fnValidateCompanyEmailIdOnAdditionOnUpdation(this)--%>
                    <label id="Label9" style="font-weight:500; float:left; margin-left:10px; margin-right:10px; font-size:20px; color: Red">
                        *</label>
                </td>
            </tr>
         <tr style=" display:none;">
                <td style="width:25%;padding-left: 5%;">
                    School URL&nbsp;&nbsp;
                </td>
                <td>
                    <input id="txturl" onfocus="DoFocus(this);" class="form-control input-sm"
                         style="width: 50%; float:left; text-transform: lowercase;" />
                    
                </td>
            </tr>
          <tr style=" display:none;">
                <td style="width:25%;padding-left: 5%; text-transform:capitalize;">
                    User ID : &nbsp;&nbsp;
                </td>
                <td>
                    <input id="txtid" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm"
                        style="width: 30%; float:left; text-transform: lowercase;" />
                    
                </td>
            </tr>


          <tr style=" display:none;">
            <td style="width:25%;padding-left: 5%;">
                Password :
            </td>
            <td>
               
               <input id="txtpass" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm"
                        style="width: 30%; float:left; text-transform: lowercase;" />
                    

                
            </td>
        </tr>
            <tr style="display:none;" >
                <td style="width:25%;padding-left: 5%; text-transform:capitalize;">
                    Own Project &nbsp;&nbsp;
                </td>
                <td align="left" onload="init()" >
                    <input type="checkbox" id="chkisselectede" name="OwnProject"  value="0"/>
                </td>
            </tr>


            <tr>
                <td colspan="2" class="pagedivheader" align="center" style=" text-transform:capitalize;">
                    Proprietor Details/Owner Details
                </td>
            </tr>
            <%--</table>
<table class="data-table" id="table2">--%>
            <tr>
                <td style="width:25%;padding-left: 5%; text-transform:capitalize;">
                    Proprietor Name &nbsp;&nbsp;
                </td>
                <td class="Label" align="left">
                    <input id="txtproprietername" onfocus="DoFocus(this);" onblur="DoBlur(this);" onkeydown="fncharactervalidation(this);" class="form-control input-sm"
                        style="width: 70%; float:left; text-transform: capitalize;" />
                    <label id="Label4" style="font-weight:500; float:left; margin-left:10px; margin-right:10px; font-size:20px; color: Red">
                        </label>
                </td>
            </tr>
            <tr>
                <td style="width:25%;padding-left: 5%; text-transform:capitalize;">
                    Address &nbsp;&nbsp;
                </td>
                <td >
                    <input id="txtproprieteraddress" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm"
                         style="width: 94%; float:left; text-transform: capitalize;" />
<%--                    <label id="Label5" style="font-weight:500; float:left; margin-left:10px; margin-right:10px; font-size:20px; color: Red">
                        *</label>--%>
                </td>
            </tr>
            <tr>
                <td style="width:25%;padding-left: 5%; text-transform:capitalize;">
                    MobileNo &nbsp;&nbsp;
                </td>
                <td>
                    <input id="txtproprietermobileno" onfocus="DoFocus(this);" onblur="funMobilevalidation(this);" class="form-control input-sm"
                         maxlength="10"  onkeydown="fnNumericvalidation(this);"  style="width: 50%; float:left;" />
                    <label id="Label7" style="font-weight:500; float:left; margin-left:10px; margin-right:10px; font-size:20px; color: Red">
                        </label>
                </td>
            </tr>
            <tr>
                <td style="width:25%;padding-left: 5%; text-transform:capitalize;">
                    Email ID &nbsp;&nbsp;
                </td>
                <td>
                    <input id="txtproprieteremailid" onfocus="DoFocus(this);" 
                         class="form-control input-sm" style="width: 70%; float:left; text-transform: lowercase;" />
                         <%--fnValidateProprieterEmailIdOnAdditionOnUpdation(this)--%>
                    <label id="Label8" style="font-weight:500; float:left; margin-left:10px; margin-right:10px; font-size:20px; color: Red">
                        </label>
                </td>
            </tr>

                                          <tr>
                <td style="width:25%;padding-left: 5%; text-transform:capitalize;">
                    Pan Card &nbsp;&nbsp;
                </td>
                <td>
                    <input id="txtpancard" onfocus="DoFocus(this);" onblur="funPanvalidation(this);" class="form-control input-sm"
                         maxlength="10" style="width: 50%; float:left;" />
                    <label id="Label10" style="font-weight:500; float:left; margin-left:10px; margin-right:10px; font-size:20px; color: Red">
                        </label>
                </td>
            </tr>


            <tr >
                <td style="width:25%;padding-left: 5%; text-transform:capitalize;">
                   Contract Date &nbsp;&nbsp;
                </td>
                <td align="left">
                      <input type="text" class="form-control input-sm nalinee dateInput" style="width: 50px;" id="txtexpirydate"
                    placeholder="DD/MM/YYYY" />
                </td>
            </tr>


            <tr >
                <td style="width:25%;padding-left: 5%; text-transform:capitalize;">
                    Is Cancel Company &nbsp;&nbsp;
                </td>
                <td align="left">
                    <input type="checkbox" id="chkisselected" name="cancelcompany" value="0" />
                </td>
            </tr>

             





        <%--</table>
        <table class="data-table">--%>



         <tr>
<%--                <td colspan="2" class="pagedivheader" align="center" style=" text-transform:capitalize;">
                   Tax  Details
                </td>--%>
<%--                        <tr>
            <td class="col-sm-2"  style="width:35%;padding-left: 5%; text-transform:capitalize;">
            Tds
            </td>
            <td colspan="4">
             <select class="form-control input-sm" id="ddltds" style="width:180px;">
                    <option value="0" selected>SELECT</option>
                       <option value="1">YES</option>
                        <option value="2">NO</option>
                </select>
            </td>
        </tr>--%>
<%--         <tr>
                <td class="col-sm-2" style="width:35%;padding-left: 5%; text-transform:capitalize;">
                    Rate&nbsp;&nbsp;
                </td>
                <td colspan="4">
                    <input id="txtrate" style="width:300px; text-transform:capitalize;" class="form-control input-sm" value="00.00" />
                </td>
            </tr> --%>

            </tr>


            <tr>
                <td align="center" colspan="4">
                    <input class="btn btn-github" id="btnsubmit" value="Submit" type="button" onclick="fninsertcompanyexpensedetails();" />
                    <input class="btn btn-github" id="btnclear" value="Clear" type="button" onclick="OnRadioClick(rbtnew);" />
                    <input class="btn btn-github" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomPg.aspx'"/>
                </td>
            </tr>
        </table>
        <table id="autocompleteTable" class="data-table" style="width: 100%; display: none;">
       <tr style="width: 100%;color:Blue;BACKGROUND: #27bfbf;">
                <td style="width: 5%; text-transform:capitalize;" align="center">
                    SR NO
                </td>
                <%--<td style="width: 5%; text-transform:capitalize;" " align="center">
                    Code
                </td>--%>
                <td style="width: 15%; text-transform:capitalize;"" align="center">
                    COMPANY NAME 
                </td>
                <td style="width: 15%; text-transform:capitalize;"" align="center">
                   ADDRESS
                </td>
                <td style="width: 12%; text-transform:capitalize;"" align="center">
                   EMAIL ID
                </td>
                 <td style="width: 10%; text-transform:capitalize; display:none;"" align="center">
                   TDS RATE(%)
                </td>
                 <td style="width: 6%; text-transform:capitalize;"" align="center">
                CONTACT NO
                </td>
              
                <td style="width: 8%; text-transform:capitalize;"" align="center">
                   STATUS
                </td>
           <td style="width: 8%;display:none;text-transform:capitalize;"" align="center">
                  OWN PROJECT
                </td>
                 <td style="width: 8%; text-transform:capitalize;"" align="center">
                    UPDATE
                </td>
            </tr>
        </table>
    </div>
<%--     <div align="center" id="wait" style="display: none;">
        <div  style="text-align: center;width: 2px; vertical-align: middle;height: 5px; font-family: Book Antiqua; color: #000000;
            position: absolute; top: 45%; left: 38%;right: 40%; margin-left: -88px; font-size: small;
            background-color: #3C8DBC" id="dvProgress" runat="server">
            <img src="../img/loading_wait.gif"  width="420" height="300" alt="Processing" style=" margin-top: -175px;" />

        </div>
    </div>--%>




</asp:Content>

