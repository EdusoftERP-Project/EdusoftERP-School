<%@ Page Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="StudentsMaster.aspx.cs" 
Inherits="Master_StudentsMaster" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <style type="text/css">

  input:required:invalid, input:focus:invalid {
    background-image: url('../Images/download1.png');
    background-position: right top;
    background-repeat: no-repeat;
  }
  input:required:valid {
    background-image: url('../Images/download2.png');
    background-position: right top;
    background-repeat: no-repeat;
  }

</style>
<script type="text/javascript">
    $(document).ready(function () {
        //FnStates
        FnStates();
        Fntblhandicap();
        FntblReligion();
        FntblCategory();
        Fntblbloodgroup();
        FntblSchoolName();
        FntblBoardName();
        window.onload = function () {
            document.getElementById("btnprint").disabled = true;

            document.getElementById('txtaadhar').addEventListener('input', function (e) {
                e.target.value = e.target.value.replace(/[^\dA-Z]/g, '').replace(/(.{4})/g, '$1 ').trim();
            });
        }
        $('#txtformno').focus();
        //filldrop();
        $('#chkbox').hide();

        $('#admissiondate').mask("99/99/9999", { placeholder: "DD/MM/YYYY" });
        $('#txtadmissiondate').prop('disabled', 'disabled');
        $('#txtformno').prop('disabled', null);
        $('#txtformno').bind('keyup', function (e) {
            if ($('#txtformno')[0].value != "") {
                if ($('#txtformno')[0].value.length >= 1) {
                    fngetFormNumber(1);
                }
            }
        });
        //        $('#txtselfmobile').blur(function () {
        //            if ($('#txtselfmobile')[0].value.length < "10") {
        //                jAlert('Please enter proper phone number', 'Information Message', function (r) {
        //                    $('#txtselfmobile').focus();
        //                });
        //                return;
        //            };
        //            if ($('#txtselfmobile')[0].value == "") {
        //                jAlert('Please enter phone number', 'Information Message', function (r) {
        //                    $('#txtselfmobile').focus();
        //                });
        //                return;
        //            }

        //        });
        //        $('#txtbirthdate').blur(function () {
        //            if ($('#txtbirthdate')[0].value == "") {
        //                jAlert('Please enter Birth Date', 'Information Message', function (r) {
        //                    $('#txtbirthdate').focus();
        //                    $('#txtbirthdate')[0].value = "";
        //                });
        //                return;
        //            }
        //            else {
        //                $('#ddlgender').focus();
        //            }
        //        });
        //        $('#txtcategory').blur(function () {
        //            if ($('#txtcategory')[0].value == "") {
        //                jAlert('Please enter Category', 'Information Message', function (r) {
        //                    $('#txtcategory').focus();
        //                    $('#txtcategory')[0].value = "";
        //                });
        //                return;
        //            }
        //            else if ($('#txtselfmobile')[0].value == "") {
        //                jAlert('Please enter phone number', 'Information Message', function (r) {
        //                    $('#txtselfmobile').focus();
        //                    $('#txtselfmobile')[0].value = "";
        //                });
        //                return;
        //            }

        //        });
        //        $('#ddlgender').blur(function () {
        //            if ($('#ddlgender option:selected').text().toLowerCase() == "select") {
        //                jAlert('Please select Gender', 'Information Message', function (r) {
        //                    $('#ddlgender').focus();
        //                });
        //                return;
        //            }
        //            else if ($('#txtbirthdate')[0].value == "") {
        //                jAlert('Please enter Birth Date', 'Information Message', function (r) {
        //                    $('#txtbirthdate').focus();
        //                    $('#txtbirthdate')[0].value = "";
        //                });
        //                return;
        //            }
        //            else if ($('#txtcategory')[0].value == "") {
        //                jAlert('Please enter Category', 'Information Message', function (r) {
        //                    $('#txtcategory').focus();
        //                    $('#txtcategory')[0].value = "";
        //                });
        //                return;
        //            }
        //            else {
        //                if ($('#txtselfmobile')[0].value == "") {
        //                    jAlert('Please enter phone number', 'Information Message', function (r) {
        //                        $('#txtselfmobile').focus();
        //                        $('#txtselfmobile')[0].value = "";
        //                    });
        //                    return;
        //                }
        //            }
        //        });
        $('#hiddenphoto')[0].value = "../Images/Student/NoPhoto.jpg";
        var Controlarr = new Array("#btnsubmit", "rbtexisting", "", "", "");
        fnAccessApply(Controlarr);
        $('#txtstudentCode').bind('keyup', function (e) {
            if ($('#txtstudentCode')[0].value != "") {
                if ($('#txtstudentCode')[0].value.length >= 1) {
                    fngetStudentCode($('#txtstudentCode'));
                }
            }
        });

        $("#btnInsertBank").click(function () {
            // Reset the textbox value
            $("#txtBankName").val('');
            $("#txtBankName").focus();
        });

        $("#btnAddBank").click(function () {
            if ($('#txtBankName')[0].value == "") {
                jAlert('Please enter school name', 'Information Message', function (r) {
                    $('#txtBankName').focus();
                });
                return;
            }
            //if ($('#txtindexnumber')[0].value == "") {
            //    jAlert('Please enter govt. index number', 'Information Message', function(r) {
            //        $('#txtindexnumber').focus();
            //    });
            //    return;
            //}

            var ListDetails = [
                $('#txtBankName')[0].value,
                '',
                '',
                '',
                1,
                '',
            ];
            $('#btnsubmit').prop('disabled', 'disabled');
            var jsonText = JSON.stringify({ ilist: ListDetails });

            //call ajax methode tom update
            $.ajax({
                type: "POST",
                data: jsonText,
                url: "../Master/SChoolMaster.aspx/InsertupdateSchoolDetails",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d != "") {
                        if (msg.d != "Error") {
                            if (msg.d != "null" && msg.d != null) {
                                if (msg.d == "-2") {
                                    jAlert('School details already exists.', 'Information Message', function (r) {
                                        $('#btnsubmit').prop('disabled', null);
                                        $('#txtcode').focus();
                                    });
                                }
                                else {
                                    switch ('1') {
                                        case "1":
                                            jAlert('School details Inserted..', 'Information Message', function (r) {
                                                FntblSchoolName();
                                                //                                                $('#txtcode')[0].value = msg.d;
                                            });
                                            break;

                                        default:
                                            jAlert('School details  not Updated.', 'Information Message', function (r) {
                                                $('#txtBankName').focus();
                                            });
                                            break;
                                    }
                                }
                            }
                            else {
                                jAlert('Error occured while inserting school Details', 'Error Message', function (r) {
                                    $('#txtBankName').focus();
                                });
                                return;
                            }
                        }
                        else {
                            jAlert('Error occured while inserting school Details', 'Error Message', function (r) {
                                $('#txtBankName').focus();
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
                }
            });
        });
        //$('#txtschoolname').bind('keyup', function (e) {
        //    if ($('#txtschoolname')[0].value != "") {
        //        if ($('#txtschoolname')[0].value.length >= 1) {
        //            fngetSchoolCode($('#txtschoolname'));
        //        }
        //    }
        //});

//        $('#txtbirthdate').change(function (e) {
        $('#txtbirthdate').bind('keyup', function (e) {
            debugger;
            e.preventDefault();
            if ($('#txtbirthdate')[0].value == "") {
            }
            else {
                var myarray = $('#txtbirthdate')[0].value.split('/');
                var y = myarray[2];
                var m = myarray[1];
                var d = myarray[0];
                var now = new Date();
                var nowYear = now.getFullYear();
                var age = nowYear - y;
                $("#txtage")[0].value = age;
                //                $('#txtage')[0].innerHTML = age;
            }
        });
        //$('#txtboard').bind('keyup', function (e) {
        //    if ($('#txtboard')[0].value != "") {
        //        if ($('#txtboard')[0].value.length >= 1) {
        //            fngetBoardCode($('#txtboard'));
        //        }
        //    }
        //});
        $("#txtbirthdate").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
        $("#txtleavedate").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
        $("#txtlcdate").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
        $("#txtadmissiondate").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
        $("#txtbirthdate").blur(function () {
            return validateDate($("#txtbirthdate")[0].value, $("#txtbirthdate"));
        });
        $("#txtleavedate").blur(function () {
            return validateDate($("#txtleavedate")[0].value, $("#txtleavedate"));
        });
        $("#txtlcdate").blur(function () {
            debugger;
            return validateDate($("#txtlcdate")[0].value, $("#txtlcdate"));
        });
        $("#txtmstdate").blur(function () {
            return validateDate($("#txtmstdate")[0].value, $("#txtmstdate"));
        });
        //            array = new Array("HINDI", "MARATHI", "BANGALI", "ODIYA", "KANNAD", "TULU", "MALLU", "PUNJABI", "GUJARATI", "URDU");
        //            autocomplete($('#txtmothertounge'), array);     
        //            array = new Array("MALE","FEMALE","TRANSGENDER");
        //            autocomplete($('#txtgeneder'), array);
        //array = new Array("HINDU", "MUSLIM");
        autocomplete($('#txtcaste'));
        //            array = new Array("MARATHA","BRAMIN","SONAR","KOLI");
        //            autocomplete($('#txtsubcaste'), array);
        //            $('#txtbirthdate')[0].value=fngetDate();
        $('#ddlgender').val("0");
        $('#txtselfmobile')[0].value = "";
        $('#txtpincode')[0].value = "0";
        array = new Array("GENERAL", "OPEN", "SC", "ST", "NT", "JNT", "OBC", "OTHERS");
        autocomplete($('#txtcategory'), array);
        $('#txtformno').bind('keydown', function (e) {
            var key = e.which;
            if (key == 13) {
                e.preventDefault();
                if ($('#txtformno')[0].value == "") {
                    jAlert('Please enter form no', 'Information Message', function (r) {
                        $('#txtformno').focus();
                    });
                    return;
                }
                else {
                    fnGetExistingDetails();
                }
            }
        });
        $('#txtstudentCode').bind('keydown', function (e) {
            var key = e.which;
            if (key == 13) {
                e.preventDefault();
                if ($('#txtstudentCode')[0].value == "") {
                    jAlert('Please enter student code', 'Information Message', function (r) {
                        $('#txtstudentCode').focus();
                    });
                    return;
                }
                else {
                    fnGetExistingStudentDetails();
                }
            }
        });
        $('#txtstudentname').bind('keyup', function (e) {
            if (LTrim($('#txtstudentname')[0].value) != "") {
                if ($('#txtstudentname')[0].value.length >= 1) {
                    fngetdata();
                }
            }
        });
        $('#txtstudentname').bind('keydown', function (e) {
            var key = e.which;
            if (key == 13) {
                e.preventDefault();
                if (LTrim($('#txtstudentname')[0].value) == "")
                    fngetdata();
            }
        });
    });
    debugger;
    var reload = '<%=Session["di_Formno"]%>';
    var jai = '<%=Session["di_stcode"]%>';
    if (reload != "") {
        debugger;
        function onLoadQuerystring(FormNo) {
            $('#txtformno')[0].value = FormNo;
            fnGetExistingDetails();
        }
    }       
    else if (jai == ""){        
            $('#txtformno').focus();            
        
        //jAlert("Put  Form No, then press enter key");       
       // $('#txtformno').focus();
        
    }    
    //function fngetSchoolCode(control) {
    //    debugger;
    //    $.ajax
    //        ({
    //            type: "POST",
    //            url: "StudentsMaster.aspx/GetSchoolCode",
    //            data: "{SchoolName:'" + $(control)[0].value + "'}",
    //            contentType: "application/json; charset=utf-8",
    //            dataType: "json",
    //            success: function (msg) {
    //                debugger;
    //                $(control).autocomplete
    //                ({
    //                    source: msg.d,
    //                    select: function (event, ui) {
    //                        var loc_array = $('#txtschoolname')[0].value.split('|');
    //                        $('#txtschoolname')[0].value = LTrim(RTrim(loc_array[1]));
    //                        return false;
    //                    }
    //                });
    //            },
    //            error: function (msg) {
    //                jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
    //                    control.focus();
    //                });
    //                return;
    //            }
    //        });
    //}
    //function fngetBoardCode(control) {
    //    debugger;
    //    $.ajax
    //        ({
    //            type: "POST",
    //            url: "../MasterPage/Default.aspx/GetBoardCode",
    //            data: "{BoardName:'" + $(control)[0].value + "'}",
    //            contentType: "application/json; charset=utf-8",
    //            dataType: "json",
    //            success: function (msg) {
    //                $(control).autocomplete
    //                ({
    //                    source: msg.d,
    //                    select: function (event, ui) {
    //                        var loc_array = ui.item.value.split('|');
    //                        $(control)[0].value = LTrim(RTrim(loc_array[1]));
    //                        $('#txtschoolname').focus();
    //                        return false;
    //                    }
    //                });
    //            },
    //            error: function (msg) {
    //                jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
    //                    control.focus();
    //                });
    //                return;
    //            }
    //        });
    //}
    function validateDate(FromDate, FieldName) {
        debugger;
        if (FromDate != "") {
            var filter = new RegExp("(0[123456789]|10|11|12|13|14|15|16|17|18|19|20|21|22|23|24|25|26|27|28|29|30|31)([/])(0[123456789]|10|11|12)([/])([1-2][0-9][0-9][0-9])");
            if (filter.test(FromDate)) {
                GetBirthdateinWords(FromDate)
            }
            else {
                jAlert('Please Enter valid date', 'Enter Valid Date', function (r) {
                    $(FieldName)[0].value = "";
                    $(FieldName).focus();
                });
            }
        }
    }
    function GetBirthdateinWords(BirthDate) {
        debugger;
        var Dates = BirthDate.split("/");
        var ddmmyyyy_date = Dates[1] + "/" + Dates[0] + "/" + Dates[2];
        $.ajax
            ({
                type: "POST",
                url: "StudentsMaster.aspx/GetDateinWords",
                data: "{Dates:'" + ddmmyyyy_date + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    $('#txtbirthinwords')[0].innerHTML = msg.d;
                },
                error: function (msg) {
                    jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
                    });
                    return;
                }
            });
    }
    function fngetFormNumber(isCondition) {
        debugger;
        $.ajax
            ({
                type: "POST",
                url: "../MasterPage/Default.aspx/GetFormNumber",
                data: "{isCondition:" + isCondition + ",FormNo:'" + $('#txtformno')[0].value + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    $('#txtformno').autocomplete({ source: msg.d });
                },
                error: function (msg) {
                    jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
                    });
                    return;
                }
            });
    }

    function fngetStudentCode(control) {
        debugger;
        $.ajax({
            type: "POST",
            url: "../MasterPage/Default.aspx/GetStudentCode_Newwithstudencode",
            data: "{isCondition:0,surname:'" + $(control)[0].value + "'}",
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (msg) {
                $(control).autocomplete
                    ({
                        source: msg.d,
                        select: function (event, ui) {
                            var loc_array = ui.item.value.split('|');
                            $(control)[0].value = LTrim(RTrim(loc_array[5]));
//                            $('#txtsurname')[0].value = LTrim(RTrim(loc_array[0]));
                            $('#txtname')[0].value = LTrim(RTrim(loc_array[1]));
                            $('#txtfathername')[0].value = LTrim(RTrim(loc_array[2]));
                            fnGetExistingStudentDetails();
                            return false;
                        }
                    });
            },
            error: function (msg) {
                jAlert('Error Description:', 'Error Message', function (r) {
                });
                return;
            }
        });
    }
    function OnRadioClick(ratio) {
        debugger;
        $('#table1 input:text,textarea').each(function (index) {
            var textbox = $(this)[0];
            textbox.value = "";
        });
        for (var i = 1; i < 9; i++) {
            $('#Checkbox' + i).prop('checked', null);
        }
        var Access = '<%= Session["Access"] %>';
        if (Access.toLowerCase() == "f" || Access.toLowerCase() == "m")
            $('#btnsubmit').prop('disabled', null);
        $('#btnprint').attr('disabled', 'disabled');
        $('#txtstudentname')[0].value = "";
        if (ratio.value == "2") {
            debugger;
            if ($('#txtstudentname')[0].value != "") {
                fngetdata();
            }
            else {
                $('#autocompleteTable').hide();
                $('#table2').show();
                $('#table1').hide();
            }
            $('#txtstudentname').focus();
            $('#rbtexisting').attr('checked', 'checked');
            $('#rbtnew').prop('checked', null);
            $('#txtstudentCode').attr('disabled', 'disabled');
           
        }
        else {
            $('#txtstudentCode')[0].value = '000';
            $('#txtstudentCode').attr('readonly', 'readonly');
            $('#rbtnew').attr('checked', 'checked');
            $('#rbtexisting').prop('checked', null);
            $('#btnsubmit')[0].value = "Submit";
            fngetFormNumber(1);
            $('#autocompleteTable').hide();
            $('#table1').show();
            $('#table2').hide();
            $('#txtformno').focus();
        }        
        $('#txtbirthdate')[0].value = "";
        $('#ddlgender').val("0");
        $('#txtselfmobile')[0].value = "";
        $('#txtpincode')[0].value = "";

    }
    function fnGetExistingDetails() {
        debugger;
        $.ajax
            ({
                type: "POST",
                url: "StudentsMaster.aspx/GetExistingFormDetails",
                data: "{FormNumber:'" + $('#txtformno')[0].value + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d.length > 0) {
                        AssignvalueTextBoxes(msg.d[0]);
                    }
                    else if (msg.d.length <= 0) {
                        jAlert('form number already exists or does not exists', 'Information Message', function (r) {
                            $("#btnprint").attr("disabled", false); 
                            $('#txtformno').focus();
                            OnRadioClick([0]);
                        });
                    }
                    else {
                        jAlert('Form Number does not exists', 'Information Message', function (r) { $('#txtformno').focus(); });
                        $("#btnprint").attr("disabled", false); 
                    }
                },
                error: function () {
                    jAlert('Loading Error', 'Error Message', function (r) { $('#txtformno').focus(); });
                    $("#btnprint").attr("disabled", false); 
                }
            });
    }
    function AssignvalueTextBoxes(item) {
        debugger;
        $('#hiddenReceiptNo')[0].value = item.ReceiptNo;
        $('#txtadmissiondate')[0].value = item.CreatedDate;
        //$('#admissiondate').attr('disabled', 'disabled');
        $('#txtname')[0].value = item.Name;
        $('#admissiondate')[0].value = item.size;
        //if (item.size == "NULL") {
        //    $('#admissiondate').hide();
        //    $('#d').hide();
        //}
        //else {
        //    $('#admissiondate').show();
        //    $('#d').show();
        //}
        $('#txtstudentCode').attr('disabled', 'disabled');
        $('#txtsurname')[0].value = item.SurName;
        $('#txtfathername')[0].value = item.FatherName;
        $('#txtformno').prop('disabled', 'disabled');
        $('#hiddenRollNumber')[0].value = item.RollNumber;
        $('#txtbirthdate')[0].value = "";
        $('#txtselfmobile')[0].value = item.ContactNo;
        $('#txtemailaddress')[0].value = item.EmailAddress;
        $('#ddlgender').val("0");
      // $('#txtselfmobile')[0].value ="";
        $('#txtpincode')[0].value = "0";
        $('#txtbirthdate').focus();
        $('#txtschoolname')[0].value = item.School;


        if (item.DDO != "") {
            $('#txtbirthdate')[0].value = item.DDO;
        }
     //   $('#txtreligion')[0].value = item.Religion; //ddl
        if (item.Religion != "") {
            $("#txtreligion").empty();
            $("#txtreligion").append("<option value=" + item.Religion + ">" + item.Religion + "</option>");
        }


        //  $('#ddlgender')[0].value = item.Gender; //ddl
        if (item.Gender != "") {
            $("#ddlgender").empty();
            if (item.Gender == "BOY")
                $("#ddlgender").append("<option value='MALE'>MALE</option>");
            else if (item.Gender == "GIRL")
                $("#ddlgender").append("<option value='FEMALE'>FEMALE</option>");
        }
        $('#txtcaste')[0].value = item.Caste;
        // $('#txtcategory')[0].value = item.Category; //dd
        if (item.Category != "") {
            debugger;
            $("#txtcategory").empty();
            $("#txtcategory").append("<option value=" + item.Category + ">" + item.Category + "</option>");
        }

        $('#admissiondate')[0].value = item.ChequeDate;
        $('#txtlocaladdress')[0].value = item.studPerAddress;
        $('#txtnativeaddress')[0].value = item.StuSchool;

        $('#txtaadhar')[0].value = item.AadharNo;
        //$('#txtemailaddress')[0].value = item.Email;
        $('#txtmothertounge')[0].value = item.MotherTongue;
        $('#txtmothername')[0].value = item.MotherName;
        $('#txtmotherqualification')[0].value = item.Mother_Qualification;
        $('#txtmotheroccupation')[0].value = item.MotherOccupation;
        $('#txtmotherofficeaddress')[0].value = item.Mother_Office_Address;

        $('#txtfatherqualification')[0].value = item.Father_Qualification;
        $('#txtfatheroccupation')[0].value = item.FatherOccupation;
        $('#txtfatherofficeaddress')[0].value = item.Father_Office_Address;
        $('#txtfatheremail')[0].value = item.Father_Email_Address;
        $('#txtmotheremail')[0].value = item.Mother_Email_Address;
        //  $('#txtbloodgroup')[0].value = item.BloodGroup; //dd
        if (item.BloodGroup != "") {
            $("#txtbloodgroup").empty();
            $("#txtbloodgroup").append("<option value=" + item.BloodGroup + ">" + item.BloodGroup + "</option>");
        }

        $('#txtmothermobile')[0].value = item.SelfMobile;
        if (item.FatherMobile != "") {
            $('#txtselfmobile')[0].value = item.FatherMobile;
        }
        $('#txtfathermobile')[0].value = item.MotherMobile;
        $('#txtfirstsiblingstd')[0].value = item.BranchName;
        $('#txtfirstsiblingname')[0].value = item.BankName;
        $('#txtsecondsiblingstd')[0].value = item.Blood_Gr;
        $('#txtsecondsiblingname')[0].value = item.BatchCodeNEW;
        


    }
    function fninsertStudent() {
        debugger;
        if ($('#txtformno')[0].value == "") {
            jAlert('Please enter form number', 'Information Message', function (r) {
                $('#txtformno').focus();
            });
            return;
        }

        if ($('#txtname')[0].value == "") {
            jAlert('Please enter name of student', 'Information Message', function (r) {
                $('#txtname').focus();
            });
            return;
        }
        if ($('#txtboard option:selected').text() == "" || $('#txtboard option:selected').text() == "Select") {
            jAlert('Please select board name for student', 'Information Message', function (r) {
                $('#txtboard').focus();
            });
            return;
        }
        if ($('#txtbirthdate')[0].value == "") {
            jAlert('Please enter birth date of student', 'Information Message', function (r) {
                $('#txtbirthdate').focus();
            });
            return;
        }
//        if ($('#txtmothername')[0].value == "") {
//            jAlert('Please enter mother name', 'Information Message', function (r) {
//                $('#txtmothername').focus();
//            });
//            return;
//        }
        if ($('#txtselfmobile')[0].value == "") {
            jAlert('Please enter mobile number.', 'Information Message', function (r) {
                $('#txtselfmobile').focus();
            });
            return;
        }

        if ($('#txtfathermobile')[0].value != "" && $('#txtfathermobile')[0].value != 0 && $('#txtfathermobile')[0].value.length < 10) {
            jAlert('Please enter Valid mobile number.', 'Information Message', function (r) {
                $('#txtfathermobile').focus();
            });
            return;
        }

        if ($('#txtmothermobile')[0].value != "" && $('#txtmothermobile')[0].value != 0 && $('#txtmothermobile')[0].value.length < 10) {
            jAlert('Please enter Valid  mobile number.', 'Information Message', function (r) {
                $('#txtmothermobile').focus();
            });
            return;
        }
        if ($('#txtselfmobile')[0].value.length < 10) {
            jAlert('Please enter Valid mobile number.', 'Information Message', function (r) {
                $('#txtselfmobile').focus();
            });
            return;
        }


        if ($('#ddlgender option:selected').text().toUpperCase() == "SELECT" || $('#ddlgender option:selected').text().toUpperCase() == "") {
            jAlert('Please select gender of student.', 'Information Message', function (r) {
                $('#ddlgender').focus();
            });
            return;
        }      
        if ($('#admissiondate')[0].value == "" || $('#admissiondate')[0].value == 0 || $('#admissiondate')[0].value== null) {
            jAlert('Please enter admission date.', 'Information Message', function (r) {
                $('#admissiondate').focus();
            });
            return;
        }
        
//        if ($('#txtcaste')[0].value == "") {
//            jAlert('Please enter caste of student', 'Information Message', function (r) {
//                $('#txtcaste').focus();
//            });
//            return;
//        }
//        if ($('#txtsubcaste')[0].value == "") {
//            jAlert('Please enter subcaste of student', 'Information Message', function (r) {
//                $('#txtsubcaste').focus();
//            });
//            return;
//        }
//        if ($('#txtmothertounge')[0].value == "") {
//            jAlert('Please enter mothertonuge of student', 'Information Message', function (r) {
//                $('#txtmothertounge').focus();
//            });
//            return;
//        }
//        if ($('#txtschoolname')[0].value == "") {
//            jAlert('Please enter school name of student', 'Information Message', function (r) {
//                $('#txtschoolname').focus();
//            });
//            return;
//        }
//        if ($('#txtbirthpalace')[0].value == "") {
//            jAlert('Please enter birth place of student', 'Information Message', function (r) {
//                $('#txtbirthpalace').focus();
//            });
//            return;
//        }
        var ActiivtyID = "";
        for (var i = 1; i < 9; i++) {
            var checkbox = $('#Checkbox' + i)[0];
            if (checkbox.checked == true) {
                if (ActiivtyID == "") {
                    ActiivtyID = (i);
                }
                else {
                    ActiivtyID = ActiivtyID + "," + (i);
                }
            }
        }

        var ListDetails = [$('#hiddenBatchID')[0].value,
                                $('#hiddenReceiptNo')[0].value,
                                $('#txtformno')[0].value,
                                $('#txtsurname')[0].value, //3
                               $('#txtname')[0].value,
                               $('#txtfathername')[0].value,
                               $('#txtlocaladdress')[0].value,
                               $('#txtnativeaddress')[0].value, //7
                               $('#txtcaste')[0].value,
                               $('#txtsubcaste')[0].value,
                               $('#txtcategory')[0].value,
                               $('#txtbirthdate')[0].value, //11
                               $('#txtbirthpalace')[0].value,
                               $('#ddlgender option:selected').text(),
                               $('#txtselfmobile')[0].value == "null" ? "" : $('#txtselfmobile')[0].value,
                               $('#txtfathermobile')[0].value == "null" ? "" : $('#txtfathermobile')[0].value, //15
                               $('#txtmothermobile')[0].value == "null" ? "" : $('#txtmothermobile')[0].value,
                               $('#txtgrno')[0].value,

                               $('#txtmothername')[0].value,
                               $('#txtmothertounge')[0].value, //19
                               $('#txtschoolname')[0].value,
                               $('#txtpassyear')[0].value == "null" ? "" : $('#txtpassyear')[0].value, //21
                               $('#txtseatnumber')[0].value == "null" ? "" : $('#txtseatnumber')[0].value,
                               $('#txtpercentage')[0].value == "null" ? "" : $('#txtpercentage')[0].value,
                               $('#txtlcnumber')[0].value == "null" ? "" : $('#txtlcnumber')[0].value,
                               $('#txtlcdate')[0].value, //25
                               $('#txtleavedate')[0].value,
                               $('#txtreasonlv')[0].value,
                               $('#txtremarks')[0].value, //28
                               $('input[name=radiobutton]:checked').val(),
                               $('#txtstudentCode')[0].value,
                               $('#hiddenRollNumber')[0].value,
                               $('#txtaadhar')[0].value, //32
                               $('#txtfatheroccupation')[0].value,
                               $('#txtmotheroccupation')[0].value,
                               $('#txtheight')[0].value, //35
                               $('#txtweight')[0].value,
                               $('#txtemailaddress')[0].value,

                               $('#txtfatherqualification')[0].value, //38
                               $('#txtmotherqualification')[0].value,
                               $('#txtfatherofficeaddress')[0].value,
                               $('#txtmotherofficeaddress')[0].value, //41
                               $('#txtfatheremail')[0].value,
                               $('#txtmotheremail')[0].value,
                               $('#txtreligion')[0].value, //44
                               $('#txtpincode')[0].value,
                               $('#txtcity')[0].value,
                               $('#txtfirstsiblingname')[0].value,
                               $('#txtfirstsiblingstd')[0].value,
                               $('#txtfirstsiblingrelation')[0].value, //49
                               $('#txtsecondsiblingname')[0].value,
                               $('#txtsecondsiblingstd')[0].value,
                               $('#txtsecondsiblingrelation')[0].value,
                             //  $('#txtboard')[0].value, //53
                              $('#txtboard option:selected').text(),
                               $('#txtmedium')[0].value,
                               $('#txtstdpassed')[0].value,
                               ActiivtyID, //56
                               $('#txtbloodgroup')[0].value,
                               $('#txtnationality')[0].value,
                               $('#hiddenphoto')[0].value,//59
                               $('#HiddenMobile')[0].value,
                               //$('#ddlhandicap option:selected').val()
                               $('#ddlhandicap option:selected').text(),//61
                               $('#txtUid')[0].value,
                               $('#txtage')[0].value,  //63
                               $('#admissiondate')[0].value,
                               $('input[name=chkbox1]:checked').val(),

                               $('#txttaluka')[0].value, //66
                               $('#txtdistrict')[0].value, //67
                               $('#ddlstates option:selected').text(), //68
            $('#txtapaarid')[0].value,//69
            $('#txtpanno')[0].value//70
                               ];
        if ($('input[name=radiobutton]:checked').val() == 1) {
            $('#btnsubmit').prop('disabled', 'disabled');
        }
        var jsonText = JSON.stringify({ ilist: ListDetails });
        $.ajax({
            type: "POST",
            data: jsonText,
            url: "StudentsMaster.aspx/InsertupdateAdmissionForm",
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (msg) {
                debugger;
                if (msg.d != "") {
                    if (msg.d != "Error") {
                        if (msg.d != "null" && msg.d != null) {
                            if (msg.d == "-2") {
                                jAlert('Student details already exists.', 'Information Message', function (r) {
                                    $('#btnsubmit').prop('disabled', null);
                                    $('#txtformno').focus();
                                });
                            }
                            else {
                                switch ($('input[name=radiobutton]:checked').val()) {
                                    case "1":
                                        jAlert('Student details inserted.. Student Code:' + msg.d, 'Information Message', function (r) {
                                            $('#txtstudentCode')[0].value = msg.d;
                                            $("#btnprint").attr("disabled", false); 
                                            getlogincode();
                                        });                                        
                                        break;
                                    case "2":
                                        jAlert('Student details updated.', 'Information Message', function (r) {
                                            $("#btnprint").attr("disabled", false);
                                            $("#btnsubmit").attr("disabled", true);                                            
                                            // $('#txtformno').focus();
                                        });
                                        break;
                                    default:
                                        jAlert('Student details  not updated.', 'Information Message', function (r) {
                                            $("#btnsubmit").attr("disabled", true);
                                            //$('#txtformno').focus();
                                        });
                                        break;
                                }
                            }
                        }
                        else {
                            jAlert('Error occured while inserting student details', 'Error Message', function (r) {
                                $('#txtsurname').focus();
                            });
                            return;
                        }
                    }
                    else {
                        jAlert('Error occured while inserting student details', 'Error Message', function (r) {
                            $('#txtsurname').focus();
                        });
                        return;
                    }
                }
                else {
                    jAlert('Operation not executed, contact to administrator..', 'Error Message', function (r) {
                    });
                    return;
                }
            },
            error: function (msg) {
                jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
                });
                return;
            }
        });
    }

    function getlogincode() {
    debugger;
    $.ajax({
        type: "POST",
        url: "StudentsMaster.aspx/Getstudentlogindetails",
        data: "{StudentCode:'" + $('#txtstudentCode')[0].value + "'}",
        contentType: "application/json;charset=utf-8",
        dataType: "json",
        success: function (msg) {
            debugger;
            if (msg.d != "") {
                if (msg.d != "Error") {
                    if (msg.d != "null" && msg.d != null) {
                        debugger;
                        jAlert('Online Student Login Password:' + msg.d, 'Information Message', function (r) {
                            $('#btnsubmit').prop('disabled', null);
                            $('#txtformno').focus();
                            fnsendMessageforStudentAboutFeePaid();
                        });                        
                    }
                }
            }
        },
        error: function () {
            jAlert('Loading Error', 'Error Message', function () { });
        }
    });
    }
    function fnsendMessageforStudentAboutFeePaid() {
        debugger;
        $.ajax({
            type: "POST",
            url: "StudentsMaster.aspx/newaddTOSessionMobile",
            data: "{AdmissionFormNo:'" + $('#txtformno')[0].value + "',StudentCode: '" + $('#txtstudentCode')[0].value + "' }",
         // data: "{MobileNumber:'" + $('#txtContactNo')[0].value + "',PaidAmount: '" + $('#txtamounttopay')[0].value + "' }",
            contentType: "application/json;charset=utf-8",
            dataType: "json",
            success: function (msg) {
                debugger;
                if (msg.d[0] == "101") {
                    jAlert('PLEASE SELECT VALID PHONE..!', 'Error  Message', function (r) {
                    });
                }
                if (msg.d[0] == "100") {
                    jAlert('Your Admission Message has been sent.', 'Information Message', function (r) {
                    });
                }
            },
            error: function (msg) {
                jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
                });
                return;
            }
        });
    }







    function fnGetExistingStudentDetails() {
        debugger;
        $.ajax({
            type: "POST",
            url: "StudentsMaster.aspx/GetExistingStudentDetails",
            data: "{StudentCode:'" + $('#txtstudentCode')[0].value + "'}",
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (msg) {
                debugger;
                if (msg.d.length > 0) {
                    $('#btnsubmit')[0].value = "Update";
                    AssignvalueTextBoxesStudent(msg.d[0]);
                } else {
                    jAlert('Record not found', 'Information Message', function (r) { $('#txtstudentCode').focus(); });
                }
            },
            error: function () {
                jAlert('Loading Error', 'Error Message', function (r) { }); return;
            }
        });
    }
    debugger;

    function AssignvalueTextBoxesStudent(item) {
        debugger;
        var ss = 0;
        $('#rbtexisting').attr('checked', 'checked');
        $('#txtadmissiondate')[0].value = item.CreatedDate; //0
        $('#txtname')[0].value = item.Name;
        $('#txtsurname')[0].value = item.SurName; //2
        $('#txtfathername')[0].value = item.FatherName;
        $('#txtformno')[0].value = item.FormNumber; //4
        $('#txtlocaladdress')[0].value = item.LocalAddress;
        $('#txtnativeaddress')[0].value = item.NativeAddress; //6
        $('#txtcaste')[0].value = item.Caste;
        $('#txtsubcaste')[0].value = item.SubCaste; //8

        //$('#txtcategory')[0].value = item.Category; old
        
        if (item.Category != "" && item.Category != "SELECT") {
            $("#txtcategory").empty();
            $("#txtcategory").append("<option value=" + item.Category + ">" + item.Name1 + "</option>");
            FntblCategory();
        }       
        
        $('#HiddenMobile')[0].value = item.Source;
        $('#hiddenReceiptNo')[0].value = item.ReceiptNo;
        $('#txtbirthdate')[0].value = item.BirthDate; //10
        $('#txtbirthpalace')[0].value = item.BirthPlace;
        //               $('#ddlgender').children('option').remove();
        //               $("#ddlgender").append('<option value="' + item.Gender + '">' + item.Gender + '</option>');
        // $('#txtboard option:selected').text(item.Marks1);

       // $("#txtboard").append("<option>" + item.Marks1 + "</option>");

        if (item.Restrict == "0") {
            $('#chkbox').attr('checked', 'checked');
            $('#chkbox1').attr('checked', null);
            $('#chkbox1').hide(); //value=0
            $('#chkbox').show();
          
        } else {
            $('#chkbox1').attr('checked', 'checked');
            $('#chkbox').attr('checked', null);
            $('#chkbox').hide();
            $('#chkbox1').show(); //value=1
        }
       // $('#txtboard').children('option').remove();
        $("#txtboard").append("<option>" + item.Board + "</option>");

        if (item.Restrict == "0") {

            $('#chkbox').attr('checked', 'checked');
            $('#chkbox').prop('checked', true);
        } else {
            $('#chkbox1').attr('checked', 'checked');
            $('#chkbox1').prop('checked', true);
        }
  
        //$('#ddlgender option:selected').text(item.Gender);        
        //if (item.Gender != "") {
            //$("#ddlgender").empty();
            //$("#ddlgender").append("<option value='" + item.Gender + "'>" + item.Gender +"</option>");
        //}
        if(item.Gender != "") {
            //$("#ddlgender").empty();
            //$("#ddlgender").append("<option value='" + item.Gender + "'>" + item.Gender +"</option>");
            var genderNameFromDB = item.Gender;

            $("#ddlgender option").each(function () {
                if ($(this).text().toUpperCase() === genderNameFromDB.toUpperCase()) {
                    $(this).prop("selected", true);
                }
            })
        }
        $('#txtselfmobile')[0].value = item.SelfMobile;
        $('#txtfathermobile')[0].value = item.FatherMobile; //14
        $('#txtmothermobile')[0].value = item.MotherMobile;
        $('#txtmothername')[0].value = item.MotherName; //16
        $('#txtmothertounge')[0].value = item.MotherTongue;
        $('#txtnationality')[0].value = item.strClass1;
        /*$('#txtschoolname')[0].value = item.School; //18*/              
        if (item.School != "" && item.School != "SELECT" && item.School != "0") {
            $("#txtschoolname").empty();
            $("#txtschoolname").append("<option>" + item.School + "</option>");
            FntblSchoolName();
        }
        $('#txtpassyear')[0].value = item.PassYear;
        $('#txtseatnumber')[0].value = item.SeatNumber; //20
        $('#txtpercentage')[0].value = item.Marks;
        $('#txtlcnumber')[0].value = item.LCNumber; //22
        $('#txtlcdate')[0].value = item.LCDate;
        $('#txtleavedate')[0].value = item.LeaveDate; //24
        $('#txtreasonlv')[0].value = item.LeaveReason;
        $('#txtremarks')[0].value = item.Remarks;     //26          
        $('#txtaadhar')[0].value = item.Remark1;
        $('#txtfatheroccupation')[0].value = item.FatherOccupation; //28
        $('#txtmotheroccupation')[0].value = item.MotherOccupation;
        $('#txtheight')[0].value = item.Height; //30
        $('#txtweight')[0].value = item.Weight;
        $('#txtemailaddress')[0].value = item.EmailAddress;  //32
        $('#txtfatherqualification')[0].value = item.Father_Qualification;
        $('#txtmotherqualification')[0].value = item.Mother_Qualification; //34
        $('#txtfatherofficeaddress')[0].value = item.Father_Office_Address;
        $('#txtmotherofficeaddress')[0].value = item.Mother_Office_Address; //36
        $('#txtfatheremail')[0].value = item.Father_Email_Address;
        $('#txtmotheremail')[0].value = item.Mother_Email_Address; //38
        //$('#txtreligion')[0].value = item.Religion;        
        if (item.Religion != "") {
            $("#txtreligion").empty();
            $("#txtreligion").append("<option value=" + item.Religion + ">" + item.Religion + "</option>");
            FntblReligion();
        }

        $('#txtpincode')[0].value = item.Pincode;
        $('#txtcity')[0].value = item.City;
        $('#txtfirstsiblingname')[0].value = item.First_Sibling_Name;
        $('#txtfirstsiblingstd')[0].value = item.First_Sibling_Std;
        $('#txtfirstsiblingrelation')[0].value = item.First_Sibling_Relation;
        $('#txtsecondsiblingname')[0].value = item.Second_Sibling_Name;
        $('#txtsecondsiblingstd')[0].value = item.Second_Sibling_Std;
        $('#txtsecondsiblingrelation')[0].value = item.Second_Sibling_Relation;
        $('#txtboard')[0].value = item.Board;
        $('#txtbloodgroup')[0].value = item.BloodGroup;
        $('#txtmedium')[0].value = item.Medium;
        $('#txtstdpassed')[0].value = item.StdPassed;
        $('#admissiondate')[0].value = item.Date;
        $('#txtstudentCode').attr('disabled', 'disabled');
        $('#txtformno').attr('disabled', 'disabled');
        $('#txtUid')[0].value = item.Uid;
        $('#txtgrno')[0].value = item.GRNumber;
       
      
        
        ss = item.ID;
        $('#txtage')[0].value = item.StuAge;
        GetBirthdateinWords(item.BirthDate);
        if (item.ActivityID != "") {
            var activity = item.ActivityID.split(',');
            for (var i = 0; i < activity.length; i++) {
                var checkbox = $('#Checkbox' + i)[0];
                for (var j = 1; j <= 8; j++) {
                    var checkbox = $('#Checkbox' + j)[0];
                    if (activity[i] == j)
                        checkbox.checked = true;
                }
            }
        }
        $('#txtsurname').focus();
        $('#txttaluka')[0].value = item.state;
        $('#txtdistrict')[0].value = item.Station; //10
      //  $('#ddlstates')[0].value = item.StationTo;
        debugger;
        if (item.StationTo != "" && item.StationTo != "SELECT") {
            $("#ddlstates").empty();
            $("#ddlstates").append("<option value=" + item.StationTo + ">" + item.StationTo + "</option>");
            FnStates();
        }
        debugger;       
        if (item.HandicapId != "" && item.HandicapId != "SELECT") {
            $("#ddlhandicap").empty();
            $("#ddlhandicap").append("<option value=" + item.HandicapId + ">" + item.HandicapId + "</option>");
            //Fntblhandicap();
        }
        

        
        $('#txtcaste')[0].value = item.Caste;
        $('#txtapaarid')[0].value = item.apaarID;
        $('#txtpanno')[0].value = item.pen;
       
    }

    function fngetdata() {
        debugger;
        deleteRow('autocompleteTable');
        $.ajax({
            type: "POST",
            url: "StudentsMaster.aspx/Getstudent",
            data: "{Name:'" + $('#txtstudentname')[0].value + "'}",
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (msg) {
                debugger;
                if (msg != "null" && msg != null) {
                    if (msg.d != "null" && msg.d != null) {
                        if (msg.d.length > 0) {
                            $('#btnsubmit')[0].value = "Update";
                            $('#autocompleteTable').show();
                            $('#table1').hide();
                            $('#table2').show();
                            addTableRow('#autocompleteTable', msg);
                            $('#txtname').focus();
                        }
                        else {
                            jAlert('Record not found.', 'Information Message', function (r) {
                                $('#autocompleteTable').hide();
                            });
                        }
                    }
                }
            },
            error: function (msg) {
                alert(msg.d);
                $('#autocompleteTable').hide();
            }
        });
    }
    function addTableRow(jQtable, msg) {
        debugger;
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
                    switch (i) {
                        case 0:
                            tds += "<td style='width:5%;'align='center'>";
                            tds += count;
                            tds += "</td>";
                            break;
                        case 1:
                            tds += "<td style='width:5%;'align='center' >";
                            tds += msg.d[z].ID;
                            tds += "</td>";
                            break;
                        case 2:
                            tds += "<td style='width:10%;'align='left' >";
                            tds += msg.d[z].Name;
                            tds += "</td>";
                            break;
                        case 3:
                            tds += "<td style='width:10%;'align='left' >";
                            tds += msg.d[z].FatherName;
                            tds += "</td>";
                            break;
                        case 4:
                            tds += "<td style='width:10%;'align='left' >";
                            tds += msg.d[z].SurName;
                            tds += "</td>";
                            break;
                        case 5:
                            tds += "<td style='width:10%;'align='left' >";
                            tds += msg.d[z].FormNumber;
                            tds += "</td>";
                            break;
                        case 6:
                            tds += "<td style='width:5%;'align='left' >";
                            tds += msg.d[z].BatchCode;
                            tds += "</td>";
                            break;
                        case 7:
                            tds += "<td style='width:5%;' align='center'>";
                            var Access = '<%= Session["Access"] %>';
                            if (Access.toLowerCase() == "f" || Access.toLowerCase() == "m")
                                tds += "<a href='#' onclick='UpdateRecord(" + msg.d[z].ID + ")' class='btn btn-info btn-xs'><b>Edit</b>&emsp;<span class='glyphicon glyphicon-edit'></span></a>"
                            tds += "</td>";
                            break;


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
    function UpdateRecord(ID) {
        deleteRow('autocompleteTable');
        $('#autocompleteTable').hide();
        $('#table1').show(); $('#table2').hide();
        $('#txtstudentCode')[0].value = ID;
        fnGetExistingStudentDetails();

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




  

    //function filldrop() {
    //    debugger;
    //    $.ajax({
    //        type: "POST",
    //        data: "{}",
    //        dataType: "json",
    //        contentType: "application/json; charset=utf-8",
    //        url: "StudentsMaster.aspx/bindfilldown",
    //        success: function (msg) {
    //            if (msg.d.length > 0) {
                 
    //                $('#ddlhandicap').remove().append('<option selected:"selected" value="0">Select</option>');
    //                $.each(msg.d, function (idex, item) {
    //                    $('#ddlhandicap').append($("<option></option").val(item.ID).html(item.Name));
    //                });                    
    //            }
    //        },
    //        error: function () {
    //        }


    //    });
    //}



    function chekboxxlick(chtr) {
        debugger;
        var value = chtr;
        if ($(chtr)[0].value == "30") {

            $('#chkbox1').attr('checked', 'checked');
            // $('#chkbox')[0].value == "0";
            $('#chkbox').hide();
            $('#chkbox1').show();
          //  $('input[name=chkbox1]:checked').val() == "0";
        }
        else {
            $('#chkbox').attr('checked', 'checked');
            //$('#chkbox')[0].value == "1";
            $('#chkbox1').hide();
            $('#chkbox').show();
           // $('input[name=chkbox1]:checked').val() == "1";
          }
        
        }


    function Text1_onclick() {

    }

    function View() {
        debugger;
        $.ajax({
            type: "POST",
            data: "{}",
            url: "StudentsMaster.aspx/AdmissionForm",
            contentType: "application/json;charset=utf-8",
            dataType: "json",
            success: function (msg) {
                debugger;
                window.open('../Reports/ReportViewer.aspx?FileName=Admissionform.html', null, 'status:no;dialogWidth:1024px;dialogHeight:620px;dialogHide:true;help:no;scroll:yes');
            },
            Error: function (msg) {

            }

        });
    }

    function FnStates() {
        debugger;
        $.ajax({
            type: "POST",
            data: "{}",
            url: "StudentsMaster.aspx/GetStates",
            contentType: "application/json;charset=utf-8",
            dataType: "json",
            success: function (msg) {

                debugger;
                //$("#ddlstates").empty();
               // $("#ddlstates").append("<option value='0'>SELECT</option>");
                $.each(JSON.parse(msg.d), function (index, obj) {
                    debugger;
                    $("#ddlstates").append("<option value='" + obj.Id + "'>" + obj.States + "</option>");
                });
            },
            error: function (msg) {
                jAlert('States Master cannot be added. Try again.', 'Error Message', function (r) {
                });
            }
        });
    }
    
    function Fntblhandicap() {
        debugger;
        $.ajax({
            type: "POST",
            data: "{}",
            url: "StudentsMaster.aspx/bindfilldown1",
            contentType: "application/json;charset=utf-8",
            dataType: "json",
            success: function (msg) {

                debugger;
                //$("#ddlhandicap").empty();
                // $("#ddlhandicap").append("<option value='0'>SELECT</option>");
                $.each(JSON.parse(msg.d), function (index, obj) {
                    debugger;
                    $("#ddlhandicap").append("<option value='" + obj.HandicapId + "'>" + obj.HandicapType + "</option>");
                });
            },
            error: function (msg) {
                jAlert('Handicap Master cannot be added. Try again.', 'Error Message', function (r) {
                });
            }
        });
    }

    function FntblReligion() {
        debugger;
        $.ajax({
            type: "POST",
            data: "{}",
            url: "StudentsMaster.aspx/GetDataReligion",
            contentType: "application/json;charset=utf-8",
            dataType: "json",
            success: function (msg) {

                debugger;
                //$("#ddlhandicap").empty();
                // $("#ddlhandicap").append("<option value='0'>SELECT</option>");
                $.each(JSON.parse(msg.d), function (index, obj) {
                    debugger;
                    $("#txtreligion").append("<option value='" + obj.ReligionName + "'>" + obj.ReligionName + "</option>");
                });
            },
            error: function (msg) {
                jAlert('Religion Master cannot be added. Try again.', 'Error Message', function (r) {
                });
            }
        });
    }
    function FntblCategory() {
        debugger;
        $.ajax({
            type: "POST",
            data: "{}",
            url: "StudentsMaster.aspx/GetDataCategory",
            contentType: "application/json;charset=utf-8",
            dataType: "json",
            success: function (msg) {

                debugger;
                //$("#ddlhandicap").empty();
                // $("#ddlhandicap").append("<option value='0'>SELECT</option>");                
                $.each(JSON.parse(msg.d), function (index, obj) {
                    debugger;
                    $("#txtcategory").append("<option value='" + obj.id + "'>" + obj.categoryName + "</option>");
                });
            },
            error: function (msg) {
                jAlert('Category Master cannot be added. Try again.', 'Error Message', function (r) {
                });
            }
        });
    }
    function Fntblbloodgroup() {
        debugger;
        $.ajax({
            type: "POST",
            data: "{}",
            url: "StudentsMaster.aspx/GetDatabloodgroup",
            contentType: "application/json;charset=utf-8",
            dataType: "json",
            success: function (msg) {

                debugger;
                //$("#ddlhandicap").empty();
                // $("#ddlhandicap").append("<option value='0'>SELECT</option>");
                $.each(JSON.parse(msg.d), function (index, obj) {
                    debugger;
                    $("#txtbloodgroup").append("<option value='" + obj.BloodgroupName + "'>" + obj.BloodgroupName + "</option>");
                });
            },
            error: function (msg) {
                jAlert('Bloodgroup Master cannot be added. Try again.', 'Error Message', function (r) {
                });
            }
        });
    }
    function FntblSchoolName() {
        debugger;
        $.ajax({
            type: "POST",
            data: "{}",
            url: "StudentsMaster.aspx/GetDataSchoolName",
            contentType: "application/json;charset=utf-8",
            dataType: "json",
            success: function (msg) {

                debugger;                
                $.each(JSON.parse(msg.d), function (index, obj) {
                    debugger;
                    $("#txtschoolname").append("<option value='" + obj.SchoolName + "'>" + obj.SchoolName + "</option>");
                });
            },
            error: function (msg) {
                jAlert('School Master cannot be added. Try again.', 'Error Message', function (r) {
                });
            }
        });
    }
    function FntblBoardName() {
        debugger;
        $.ajax({
            type: "POST",
            data: "{}",
            url: "StudentsMaster.aspx/GetDataBoardName",
            contentType: "application/json;charset=utf-8",
            dataType: "json",
            success: function (msg) {

                debugger;
                $.each(JSON.parse(msg.d), function (index, obj) {
                    debugger;
                    $("#txtboard").append("<option value='" + obj.id + "'>" + obj.BoardName + "</option>");                    

                });
            },
            error: function (msg) {
                jAlert('Board Master cannot be added. Try again.', 'Error Message', function (r) {
                });
            }
        });
    }
    
</script>
 <input type="hidden" id="HiddenMobile" enableviewstate="true" />
<input type="hidden" id="hiddenphoto" enableviewstate="true"/>
<input type="hidden" id="hiddenBatchID" enableviewstate="true" />
    <input type="hidden" id="hiddenRollNumber" enableviewstate="true" />
    <input type="hidden" id="hiddenReceiptNo" enableviewstate="true" />
  <%--  <span style="color: maroon; font-family: Book Antiqua; font-size:medium;" id="SpanTitle">
       Entries  >> Update Student Master </span>--%>
    <div class="header" style=" color:FloralWhite;padding-left:0px;">
    <center>
        <input type="radio" value="1" id="rbtnew" checked="checked" class="inputRadio" onclick="OnRadioClick(this);"
            name="radiobutton" />&nbsp;&nbsp;CREATE&nbsp;&nbsp;<input type="radio" value="2" id="rbtexisting"
                class="inputRadio" onclick="OnRadioClick(this);" name="radiobutton" />&nbsp;&nbsp;UPDATE
                </center>
    </div>
    <div class="form">
        <table id="table1" style="width: 100%;" class="data-table">
            <tbody>
                <tr>
                    <td class="col-sm-2" align="right" style="width: 16%"> Admission Form No<span style="color:red">*</span>
                    </td>
                    <td style="width: 215px">
                        <input id="txtformno" onfocus="DoFocus(this);" style="width:150px;" onblur="DoBlur(this);" placeholder="000" class="form-control input-sm"
                        value="" />
                    </td>

                     <td colspan="4" style="background: #d1ecf7; text-align: center;">
                            <strong>Enter<span style="color:Green; font-size:medium;"><strong>  Admission form Number</strong></span> <strong>for create<span style="color:red; font-size:medium;"><strong> Student Information </strong></span>and<span style="color:Blue; font-size:medium;"><strong> Generate Student Code </strong></span> <br />
                      If want to Edit the<span style="color:Red; font-size:medium;"><strong> Student Information </strong></span>then <span style="color:Blue; font-size:medium;"><strong> Select Updation </strong></span>and put<span style="color:Green; font-size:medium;"><strong> Student Name  </strong></span></strong>
                    </td>



                   <%-- <td colspan="4" style="background: #d1ecf7; text-align: center;">
                            <strong> Enter admission form number to get details.</strong>
                    </td>--%>
                </tr>
                <tr>
                    <td class="col-sm-2" align="right" style="width: 16%">
                        Student Code
                    </td>
                    
                    <td style="width: 215px">
                        <input id="txtstudentCode" onfocus="DoFocus(this);" style="width:150px;" onblur="DoBlur(this);" class="form-control input-sm"
                        readonly="readonly" placeholder="000"/>
                    </td>
                    <%--<td colspan='4'>
                    <table>
                    <tr>--%>
                    <td class="col-sm-2" align="right" style="width: 215px">
                       Date&nbsp;
                    </td>
                    <td style="width: 215px">
                        <input id="txtadmissiondate" onfocus="DoFocus(this);" style="width:150px;" onblur="DoBlur(this);" class="form-control input-sm" value="" />
                    </td>
                    <td class="col-sm-2" align="right" style="width: 215px">
                        Handicap Type
                    </td>
                    <td style="width: 215px">
                        <select class="form-control input-sm" style="width: 150px;" id="ddlhandicap">
                           <option value="0">SELECT</option>
                        </select>
                    </td>
                         
                    <%--</tr>
                    </table>
                      
                    </td>     --%>      
                </tr>
                <tr>
                   
                    <td class="col-sm-2" align="right" style="width: 215px">
                        Student's Name<span style="color:red">*</span>
                         
                    </td>
                    <td style="width: 215px">
                        <input id="txtname" style="width:150px;" onfocus="DoFocus(this);" onblur="DoBlur(this);" onKeyPress="return ValidateAlpha(event);" class="form-control input-sm" />
                    </td>

                     <td class="col-sm-2" align="right" style="width: 16%">
                        Surname
                    </td>
                    <td style="width: 215px">
                        <input id="txtsurname" style="width:150px;" onfocus="DoFocus(this);" onblur="DoBlur(this);" onKeyPress="return ValidateAlpha(event);" class="form-control input-sm" />
                    </td>
                    <td class="col-sm-2" align="right" style="width: 215px">
                        Father's Name
                    </td>
                    <td style="width: 215px">
                        <input id="txtfathername" style="width:150px;" onfocus="DoFocus(this);" onblur="DoBlur(this);" onKeyPress="return ValidateAlpha(event);" class="form-control input-sm" />
                    </td>
                </tr>
                <tr>
                    <td class="col-sm-2" align="right" style="width: 16%">
                        Birth Date<span style="color:red">*</span>
                      
                    </td>
                    <td style="width: 215px">
                        <input id="txtbirthdate" onfocus="DoFocus(this);" style="width:150px;" onblur="DoBlur(this);" class="form-control input-sm"
                            value=""/>
                    </td>
                    <td align="right" class="col-sm-2">
                        (In Words)&nbsp;&nbsp;
                    </td>
                        <td colspan="3" id="txtbirthinwords" class="Label">
                   
                   
                </tr>
                <tr>
                    <td class="col-sm-2" align="right" style="width: 16%">
                        Birth Place
                      
                    </td>
                    <td style="width: 215px">
                        <input id="txtbirthpalace" onfocus="DoFocus(this);" style="width:150px;" onblur="DoBlur(this);" onKeyPress="return ValidateAlpha(event);" class="form-control input-sm"/>
                    </td>
                    <td class="col-sm-2" align="right" style="width: 215px">
                        Birth Taluka
                <%--        Religion--%>
                    </td>
                    <td style="width: 215px">
                        <input id="txttaluka" onfocus="DoFocus(this);" style="width:150px;" onblur="DoBlur(this);" onKeyPress="return ValidateAlpha(event);" class="form-control input-sm"/>
                  <%--   <select id="txtreligion" style="width: 150px;">                    
                  
                    </select>--%>
                    </td>

                    <td class="col-sm-2" align="right" style="width: 215px">
             <%--           Gender
                         <font color="red" style="font-size:larger">*</font>--%>
                            Birth District
                    </td>
                    <td style="width: 215px">
                 
                     <input id="txtdistrict" onfocus="DoFocus(this);" style="width:150px;" onblur="DoBlur(this);" onKeyPress="return ValidateAlpha(event);" class="form-control input-sm"/>
                 <%--       <select id="ddlgender" style="width:150px;" class="form-control input-sm">  
                    <option value="0">SELECT</option>
                        <option value="1">MALE</option>
                        <option value="2">FEMALE</option>
                        <option value="3">TRANSGENDER</option>
                    </select>--%>
                    
                    </td>
                  
                </tr>




                   <tr>
                    <td class="col-sm-2" align="right" style="width: 16%">
                           Birth State&nbsp;&nbsp;
 <%--                    Birth Taluka--%>
                      
                    </td>
                    <td style="width: 215px">
                               <select id="ddlstates" style="width:150px;" class="form-control input-sm">
                        <option value="0">SELECT</option>
                    </select>
                        <%--<input id="txttaluka" onfocus="DoFocus(this);" style="width:150px;" onblur="DoBlur(this);" onKeyPress="return ValidateAlpha(event);" class="form-control input-sm"/>--%>
                    </td>
                    <td class="col-sm-2" align="right" style="width: 215px">
                          Gender
                         <font color="red" style="font-size:larger">*</font>
<%--                      Birth District--%>
                    </td>
                    
                     <td style="width: 215px">
                                        <select id="ddlgender" style="width:150px;" class="form-control input-sm">  
                    <option value="0">SELECT</option>
                        <option value="1">MALE</option>
                        <option value="2">FEMALE</option>
                        <%--<option value="3">TRANSGENDER</option>--%>
                    </select>
                       <%-- <input id="txtdistrict" onfocus="DoFocus(this);" style="width:150px;" onblur="DoBlur(this);" onKeyPress="return ValidateAlpha(event);" class="form-control input-sm"/>--%>
                    </td>
                    

                  <td class="col-sm-2" align="right" style="width: 215px">
                 <%--   Birth State&nbsp;&nbsp;--%>
                </td>
                <td>
          <%--          <select id="ddlstates" style="width:150px;" class="form-control input-sm">
                        <option value="0">SELECT</option>
                    </select>--%>
                </td>
                    
                  
                  
                </tr>





                <tr>
                          <td class="col-sm-2" align="right" style="width: 215px">
                        Religion
                    </td>
                    <td style="width: 215px">
                       
                     <select id="txtreligion" style="width: 150px;">                    
                  
                    </select>
                    </td>
                   
            <%--        <td class="col-sm-2" align="right" style="width: 215px">
                        Sub-Caste
                         <font color="red" style="font-size:larger"></font>
                    </td>
                    <td style="width: 215px">
                        <input id="txtsubcaste" onfocus="DoFocus(this);" style="width:150px;"  onblur="DoBlur(this);" class="form-control input-sm" onKeyPress="return ValidateAlpha(event);"/>
                    </td>--%>
                    <td class="col-sm-2" align="right" style="width: 215px">
                      Caste Category
                         
                    </td>
                    <td style="width: 215px">
                       
                               <select id="txtcategory" style="width:150px;" class="form-control input-sm">  
                
                       <%-- <option value="1">OPEN</option>
                        <option value="2">OBC</option>
                        <option value="3">NT</option>
                         <option value="4">ST</option>
                        <option value="5">SC</option>
                        <option value="6">NT</option>--%>
                    </select>
                    

                    </td>
                     <td class="col-sm-2" align="right" style="width: 16%">
                        Caste
                         <font color="red" style="font-size:larger"></font>
                    </td>
                    <td style="width: 215px">
                        <input id="txtcaste" onfocus="DoFocus(this);" style="width:150px;"  onblur="DoBlur(this);" class="form-control input-sm text-uppercase"  onKeyPress="return ValidateAlpha(event);"/>
                    </td>
                </tr>
                <tr>
                            <td class="col-sm-2" align="right" style="width: 215px">
                        Sub-Caste
                         <font color="red" style="font-size:larger"></font>
                    </td>
                    <td style="width: 215px">
                        <input id="txtsubcaste" onfocus="DoFocus(this);" style="width:150px;"  onblur="DoBlur(this);" class="form-control input-sm" onKeyPress="return ValidateAlpha(event);"/>
                    </td>
                    <td class="col-sm-2" align="right" id="d" style="width: 16%">
                      Admission Date &nbsp;<span style="color:red;">*</span>
                    </td>
                    <td style="width: 215px">
                        <input id="admissiondate" onfocus="DoFocus(this);" style="width:150px;" onblur="DoBlur(this);" class="form-control input-sm"  placeholder= "DD/MM/YYYY" />
                    </td>
                     <td class="col-sm-2" align="right" style="width: 215px">
                     Age
                     </td>
                     <td>
                        <input id="txtage" onfocus="DoFocus(this);" disabled="disabled" style="width:150px;" onblur="DoBlur(this);" class="form-control input-sm"
                           />
                    </td>
                    </tr>
            
                <tr>
                    <td class="col-sm-2" align="right" style="width: 16%">Current Address
                    </td>
                    <td colspan="5">
                        <input type="text" id="txtnativeaddress" onfocus="DoFocus(this);" onblur="DoBlur(this);"
                        class="form-control input-sm" style="width: 95.5%; height: 22px;" />
                    </td>
                </tr>

                    <tr>
                    <td class="col-sm-2" align="right" style="width: 16%">Native Address
                    </td>
                    <td colspan="5">
                        <input type="text" id="txtlocaladdress" onfocus="DoFocus(this);" onblur="DoBlur(this);"
                        class="form-control input-sm" style="width: 95.5%; height: 22px;" />
                    </td>
                </tr>
                <tr>
                    <td class="col-sm-2" align="right" style="width: 16%; display:none;">
                        City
                    </td>
                    <td style="width: 215px; display:none;">
                        <input id="txtcity" onfocus="DoFocus(this);" style="width:150px;" onblur="DoBlur(this);"  class="form-control input-sm" onKeyPress="return ValidateAlpha(event);" />
                    </td>
                    <td class="col-sm-2" align="right" style="width: 215px; display:none;">
                        Pincode
                    </td>
                    <td style="width: 215px; display:none;">
                        <input id="txtpincode" onfocus="DoFocus(this);" style="width:150px;" onblur="DoBlur(this);" maxlength="6" class="form-control input-sm" onkeydown="fnNumericvalidation(this);" maxlength="6" value="0"/>
                    </td>
                    <td class="col-sm-2" align="right" style="width: 215px">
                       Student Saral No
                    </td>
                    <td style="width: 215px"  >
                        <input id="txtUid" style="width:150px;" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm" maxlength="20" />
                    </td>  
                    <td class="col-sm-2" align="right" style="width: 215px">
                       GR No
                    </td>
                    <td style="width: 215px"  >
                        <input id="txtgrno" style="width:150px;" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm" maxlength="6" onkeydown="fnNumericvalidation(this);"/>
                    </td>  
                    <td class="col-sm-2" align="right" style="width: 215px">
                        Aadhar Card No
                    </td>
                    <td style="width: 215px">
                        <input id="txtaadhar" onfocus="DoFocus(this);" style="width:150px;" onblur="DoBlur(this);" class="form-control input-sm" value=""; maxlength="14" />
                    </td>
                </tr>

                <tr>
                    <td class="col-sm-2" align="right" style="width: 215px">
                       Appar ID
                    </td>
                    <td style="width: 215px">
                        <input id="txtapaarid" style="width:150px;" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm" maxlength="13" onkeydown="fnNumericvalidation(this);">
                    </td>  
                    <td class="col-sm-2" align="right" style="width: 215px">
                       PEN No.
                    </td>
                    <td style="width: 215px">
                        <input id="txtpanno" style="width:150px;" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm" maxlength="12" onkeydown="fnNumericvalidation(this);">
                    </td>  

                </tr>

                <tr>
                    <td class="col-sm-2" align="right" style="width: 16%">
                        Height
                    </td>
                    <td style="width: 215px">
                        <input id="txtheight" onfocus="DoFocus(this);" style="width:150px;" onblur="DoBlur(this);" class="form-control input-sm" />
                    </td>
                    <td class="col-sm-2" align="right" style="width: 215px">
                        Weight
                    </td>
                    <td style="width: 215px">
                        <input id="txtweight" onfocus="DoFocus(this);" style="width:150px;" onblur="DoBlur(this);" class="form-control input-sm" />
                    </td>
                    <td class="col-sm-2" align="right" style="width: 215px">
                        Email
                    </td>
                    <td style="width: 215px">
                        <input id="txtemailaddress" onfocus="DoFocus(this);" style="width:250px; text-transform: lowercase;" onblur="DoBlur(this);" placeholder="Enter valid email" class="form-control input-sm" />
                    </td>
                </tr>
                
                <tr>
                    <td class="col-sm-2" align="right" style="width: 16%">
                        Mother's Name
                         <font color="red" style="font-size:larger">*</font>
                    </td>
                    <td style="width: 215px">
                        <input id="txtmothername" onfocus="DoFocus(this);" style="width:150px;" onblur="DoBlur(this);" class="form-control input-sm text-uppercase"  onKeyPress="return ValidateAlpha(event);"/>
                    </td>
                    <td class="col-sm-2" align="right" style="width: 215px">
                        Mother Tongue
                       
                    </td>
                    <td style="width: 215px">
                         <input id="txtmothertounge" onfocus="DoFocus(this);" style="width:150px;" onblur="DoBlur(this);" class="form-control input-sm" onKeyPress="return ValidateAlpha(event);"/>
                    </td>
                    <td class="col-sm-2" align="right" style="width: 215px">
                        Nationality
                    </td>
                    <td style="width: 215px">
                        <input id="txtnationality" onfocus="DoFocus(this);" style="width:150px;"  onblur="DoBlur(this);" class="form-control input-sm" value="INDIAN"  onKeyPress="return ValidateAlpha(event);"/>
                    </td>
                </tr>
                <tr>
                    <td class="col-sm-2" align="right" style="width: 16%">
                        Mother's Qualification
                    </td>
                    <td style="width: 215px">
                        <input id="txtmotherqualification" style= " width:150px;" onfocus="DoFocus(this);" onblur="DoBlur(this);"
                        class="form-control input-sm" />
                    </td>
                    <td class="col-sm-2" align="right" style="width: 215px">
                        Mother's Occupation
                    </td>
                    <td style="width: 215px">
                         <input id="txtmotheroccupation" style="width:150px;" onfocus="DoFocus(this);"  onblur="DoBlur(this);" class="form-control input-sm" />
                    </td>
                    <td class="col-sm-2" align="right" style="width: 215px">
                        Mother's office Address
                    </td>
                    <td style="width: 215px">
                         <input id="txtmotherofficeaddress" style="width:150px;" onfocus="DoFocus(this);"  onblur="DoBlur(this);"
                        class="form-control input-sm" />
                    </td>
                </tr>
                <tr>
                    <td class="col-sm-2" align="right" style="width: 16%">
                        Father's Qualification
                    </td>
                    <td style="width: 215px">
                        <input id="txtfatherqualification" style="width:150px;" onfocus="DoFocus(this);" onblur="DoBlur(this);"
                        class="form-control input-sm" />
                    </td>
                    <td class="col-sm-2" align="right" style="width: 215px">
                       Father's Occupation
                    </td>
                    <td style="width: 215px">
                         <input id="txtfatheroccupation" style="width:150px;" onfocus="DoFocus(this);" onKeyPress="return ValidateAlpha(event);" onblur="DoBlur(this);" class="form-control input-sm" />
                    </td>
                    <td class="col-sm-2" align="right" style="width: 215px">
                        Father's office Address
                    </td>
                    <td style="width: 215px">
                         <input id="txtfatherofficeaddress" style="width:150px;" onfocus="DoFocus(this);" onblur="DoBlur(this);"
                        class="form-control input-sm" />
                    </td>
                </tr>
                <tr>
                    <td class="col-sm-2" align="right" style="width: 16%">
                       Mother's E-mail ID
                    </td>
                    <td style="width: 215px";>
                        <input id="txtmotheremail" style="width:250px; text-transform: lowercase;" placeholder="Enter valid email"  onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm" />
                    </td>
                    <td class="col-sm-2" align="right" style="width: 215px">
                       Father's E-mail ID
                    </td>
                    <td style="width: 215px">
                         <input id="txtfatheremail" style="width:250px; text-transform: lowercase;" placeholder="Enter valid email" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm" />
                    </td>
                    <td class="col-sm-2" align="right" style="width: 215px">
                        Blood Group
                    </td>
                    <td style="width: 150px">
                       <select id="txtbloodgroup" style="width: 150px;">
                   <option value="SELECT">SELECT</option>
                     
                       <%-- <option value="A+">A+</option>
                         <option value="A-">A-</option>
                          <option value="B+">B+</option>
                          <option value="B-">B-</option>
                          <option value="O+">O+</option>
                          <option value="O-">O-</option>
                             <option value="AB+">AB+</option>
                        <option value="AB-">AB-</option>--%>
                    </select>
                    </td>
                </tr>
                <tr>
                    <td class="col-sm-2" align="right" style="width: 16%">
                       Mother's Mobile <%--<span style="color:red">*</span>--%>
                    </td>
                    <td style="width: 215px">
                        <input id="txtfathermobile" style="width:150px;" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm"
                        maxlength="10" onkeydown="fnNumericvalidation(this);" value="" />
                    </td>
                    <td class="col-sm-2" align="right" style="width: 215px">
                       Student's Mobile <%--<span style="color:red">*</span>--%>
                    </td>
                    <td style="width: 215px">
                         <input id="txtmothermobile" style="width:150px;" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm"
                        maxlength="10" onkeydown="fnNumericvalidation(this);" value="" />
                    </td>
                    <td class="col-sm-2" align="right" style="width: 215px">
                        Father's Cell No
                         <font color="red" style="font-size:larger">*</font>
                    </td>
                    <td style="width: 215px">
                        <input id="txtselfmobile" style="width:150px;" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm"
                        maxlength="10" onkeydown="fnNumericvalidation(this);" value="0" required/>
                    </td>
                </tr>
                <tr>
                    <td colspan="6" style="width: 100%; height: 1px; font-size: 15px; border: solid 1px;
                        background: #d1ecf7" align="center" class="Label"> Previous School Details
                    </td>
                </tr>
                <tr>
                    <td class="col-sm-2" align="right" style="width: 16%">
                        School Name
                       <%--  <font color="red" style="font-size:larger">*</font>--%>
                    </td>
                    <td colspan="3">
                  
                <div style="display: flex; gap: 5px; align-items: center;">
    <select id="txtschoolname" style="width:95.5%;" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm">
        <option value="0">SELECT</option>
    </select>
    <button type="button" class="btn btn-success" data-toggle="modal" id="btnInsertBank" data-target="#myModal">+</button>
</div>

                    </td>
                    <td class="col-sm-2" align="right" style="width: 215px">
                        Standard Passed:
                    </td>
                    <td style="width: 215px">
                        <input id="txtstdpassed" style="width:150px;" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm" />
                    </td>
                </tr>
                <tr>
                    <td class="col-sm-2" align="right" style="width: 16%">
                        Pass Year
                    </td>
                    <td style="width: 215px">
                        <input id="txtpassyear" style="width:150px;" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm"
                        onkeydown="fnNumericvalidation(this);" value="" />
                    </td>
                    <td class="col-sm-2" align="right" style="width: 215px">
                        Seat Number
                    </td>
                    <td style="width: 215px">
                         <input id="txtseatnumber" style="width:150px;" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm"
                        value="" />
                    </td>
                    <td class="col-sm-2" align="right" style="width: 215px">
                        % Marks
                    </td>
                    <td style="width: 215px">
                         <input id="txtpercentage" style="width:150px;" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm"
                        maxlength="2" value="" />
                    </td>
                </tr>
                <tr>
                    <td class="col-sm-2" align="right" style="width: 16%">
                         LC Number
                    </td>
                    <td style="width: 215px">
                        <input id="txtlcnumber" style="width:150px;" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm"
                        value="" />
                    </td>
                    <td class="col-sm-2" align="right" style="width: 215px">
                        LC Date
                    </td>
                    <td style="width: 215px">
                        <input id="txtlcdate" style="width:150px;" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm" />
                    </td>
                    <td class="col-sm-2" align="right" style="width: 215px">
                         Leave Date
                    </td>
                    <td style="width: 215px">
                        <input id="txtleavedate" style="width:150px;" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm" />
                    </td>
                </tr>
                <tr>
                    <td class="col-sm-2" align="right" style="width: 16%">
                        Remarks
                    </td>
                    <td style="width: 215px">
                        <input type="text" id="txtremarks" style="width:150px;" onfocus="DoFocus(this);" onblur="DoBlur(this);"
                        class="form-control input-sm" onKeyPress="return ValidateAlpha(event);"/>
                    </td>
                    <td class="col-sm-2" align="right" style="width: 215px">
                        Board
                         <font color="red" style="font-size:larger">*</font>
                    </td>
                    <td style="width: 215px">
                      <%--  <input id="txtboard" onfocus="DoFocus(this);" style="width:150px;" onblur="DoBlur(this);" onKeyPress="return ValidateAlpha(event);" class="form-control input-sm" />--%>
  <select id="txtboard" style="width: 150px;" >
                      <%--  <select id="txtboard" style="width: 150px;" onchange="chekboxxlick(this);">--%>
<%--<option value="30" selected>Maharashtra State Board of Secondary and Higher Secondary Education</option>           
<option value="1">Andhra Pradesh Board of Secondary Education</option>
 <option value="2">Andhra Pradesh Board of Intermediate Education</option>
 <option value="3">Andhra Pradesh Open School Society</option>
 <option value="4">Board of Secondary Education, Assam</option>
 <option value="5">Assam Higher Secondary Education Council</option>
 <option value="6">Assam State Open School</option>
 <option value="7">Bihar Board of Open Schooling & Examination</option>
 <option value="8">Bihar Sanskrit Shiksha Board</option>
 <option value="9">Bihar School Examination Board</option>
 <option value="10">Central Board of Secondary Education</option>
 <option value="11">Central Board of Education, Ajmer, Delhi</option>
 <option value="12">Chhattisgarh Board of Secondary Education</option>
 <option value="13">Council for the Indian School Certificate Examinations</option>
 <option value="14">Council Of Secondary Education Mohali</option>
 <option value="15">Grameen Mukt Vidhyalayi Shiksha Sansthan (GMVSS)</option>
 <option value="16">Goa Board of Secondary & Higher Secondary Education</option>
 <option value="17">Gujarat Secondary Education Board</option>
 <option value="18">Gujarat State Open School</option>
 <option value="19">Haryana Board of School Education</option>
 <option value="20">Himachal Pradesh Board of School Education</option>
 <option value="21">Himachal Pradesh State Open School</option>
 <option value="22">Jammu and Kashmir State Board of School Education</option>
 <option value="23">Jammu and Kashmir State Open School</option>
 <option value="24">Jharkhand Academic Council</option>
 <option value="25">Karnataka Secondary Education Examination Board</option>
 <option value="26">Kerala Higher Secondary Examination Board</option>
 <option value="27">Kerala State Open School</option>
 <option value="28">Board of Secondary Education, Madhya Pradesh</option>
 <option value="29">Madhya Pradesh State Open School</option>
 
 <option value="31">Meghalaya Board of School Education</option>
 <option value="32">Mizoram Board of School Education</option>
 <option value="33">Nagaland Board of School Education</option>
 <option value="34">National Institute of Open Schooling</option>
 <option value="35">Odisha Board of Secondary Education</option>
 <option value="36">Odisha Council of Higher Secondary Education</option>
 <option value="37">Punjab School Education Board</option>
 <option value="38">Board of Secondary Education, Rajasthan</option>
 <option value="39">Rajasthan State Open School</option>
 <option value="40">Tamil Nadu Board of Secondary Education</option>
 <option value="41">Telangana Board of Intermediate Education</option>
 <option value="42">Telangana Board of Secondary Education</option>
 <option value="43">Tripura Board of Secondary Education</option>
 <option value="44">Board of High School and Intermediate Education Uttar Pradesh</option>
 <option value="45">Uttarakhand Board of School Education</option>
 <option value="46">West Bengal Board of Madrasah Education</option>
 <option value="47">West Bengal Board of Primary Education</option>
 <option value="48">West Bengal Board of Secondary Education</option>
 <option value="49">West Bengal Council of Higher Secondary Education</option>
 <option value="50">West Bengal Council of Rabindra Open Schooling</option>
 <option value="51">Urdu Education Board</option>
 <option value="52">other</option>--%>

 </select>
 <input type="radio" name="chkbox1" value="0" id="chkbox" style="width: 45px;" />
  <input type="radio" name="chkbox1" value="1" id="chkbox1" style="width: 45px;" />
                    </td>
                    <td class="col-sm-2" align="right" style="width: 215px">
                        Medium
                    </td>
                    <td style="width: 215px">
                        <input id="txtmedium" onfocus="DoFocus(this);" style="width:150px;" onKeyPress="return ValidateAlpha(event);" onblur="DoBlur(this);" class="form-control input-sm" />
                    </td>
                </tr>
                <tr>
                    <td class="col-sm-2" align="right" style="width: 16%"> Reason Leave
                    </td>
                    <td colspan="5">
                        <input type="text" id="txtreasonlv" onKeyPress="return ValidateAlpha(event);" onfocus="DoFocus(this);" onblur="DoBlur(this);"
                        class="form-control input-sm" style="width: 91%; height: 20px;" />
                    </td>
                </tr>
                <tr>
                    <td colspan="6" style="width: 100%; height: 1px; font-size: 15px; border: solid 1px;
                        background: #d1ecf7" align="center" class="Label"> Siblings Details
                    </td>
                </tr>
                <tr>
                    <td class="col-sm-2" align="right" style="width: 16%">
                         1.&nbsp; Name
                    </td>
                    <td style="width: 215px">
                       <input id="txtfirstsiblingname" style="width:150px;" onKeyPress="return ValidateAlpha(event);" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm" value="" />
                    </td>
                    <td class="col-sm-2" align="right" style="width: 215px">
                        Standard
                    </td>
                    <td style="width: 215px">
                        <input id="txtfirstsiblingstd" style="width:150px;" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm" value="" />
                    </td>
                    <td class="col-sm-2" align="right" style="width: 215px">
                         Relation
                    </td>
                    <td style="width: 215px">
                        <input id="txtfirstsiblingrelation" style="width:150px;" onKeyPress="return ValidateAlpha(event);" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm" value="" />
                    </td>
                </tr>
                <tr>
                    <td class="col-sm-2" align="right" style="width: 16%">
                         2.&nbsp; Name
                    </td>
                    <td style="width: 215px">
                       <input id="txtsecondsiblingname" style="width:150px;" onKeyPress="return ValidateAlpha(event);" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm" value="" />
                    </td>
                    <td class="col-sm-2" align="right" style="width: 215px">
                       Standard
                    </td>
                    <td style="width: 215px">
                        <input id="txtsecondsiblingstd" style="width:150px;" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm" value="" />
                    </td>
                    <td class="col-sm-2" align="right" style="width: 215px">
                         Relation
                    </td>
                    <td style="width: 215px">
                        <input id="txtsecondsiblingrelation" style="width:150px;" onKeyPress="return ValidateAlpha(event);" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm" value="" />
                    </td>
                </tr>
                <tr>
                    <td colspan="6" style="width: 100%; height: 1px; font-size: 15px; border: solid 1px;
                        background: #d1ecf7" align="center" class="Label">Areas in which as a guardian, you could contribute to enrich school life in terms
                    of times/skill etc. 
                    </td>
                </tr>
                <tr>
                    <td align="center" colspan="6" class="Label">
                        Singing
                        <input type="checkbox" id="Checkbox1" value="1" />
                        Dance
                        <input type="checkbox" id="Checkbox2" value="2" />
                        Media
                        <input type="checkbox" id="Checkbox3" value="3" />
                        Debets
                        <input type="checkbox" id="Checkbox4" value="4" />
                        Sports
                        <input type="checkbox" id="Checkbox5" value="5" />
                        Drawing
                        <input type="checkbox" id="Checkbox6" value="6" />
                        Poetry
                        <input type="checkbox" id="Checkbox7" value="7" />
                        Other
                        <input type="checkbox" id="Checkbox8" value="8" />
                    </td>
                </tr>
                <tr>
                    <td colspan="6" align="center">
                        <input class="button" id="btnsubmit" value="Submit" type="button" onclick="fninsertStudent();" />
                        <input class="button" id="btnprint" value="Print Admission Form"  type="button"style="background-color:orange" onclick="View();" />
                    <input class="button btn-danger" id="btnclear" value="Refresh" type="button" onclick="OnRadioClick(rbtnew);" />
                    <input class="button" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />
                    </td>
                </tr>
            </tbody>
        </table>
        <table class="data-table" style="width: 100%; display: none;" id="table2">
            <tr>
                <td class="Label" align="right" style="font:bold;">
                    Student Name/Code&nbsp;
                </td>
                <td>
                    <input id="txtstudentname" onfocus="DoFocus(this);" style="width:150px;" onblur="DoBlur(this);" class="form-control input-sm" />
                </td>
            </tr>
        </table>
        <table id="autocompleteTable" class="data-table" style="width: 90%; display: none;" align="center">
            <tr style="color:blue; background-color:#add1eb;">
                <td style="width: 2%;" align="center">
                   <b> Sr No</b>
                </td>
                <td style="width: 7%;" align="center">
                    <b>Student Code</b>
                </td>
                <td style="width: 7%;" align="left">
                   <b> Student Name</b>
                </td>
                <td style="width: 7%;" align="left">
                   <b> Father Name</b>
                </td>
                <td style="width: 7%;" align="left">
                   <b> SurName</b>
                </td>
                <td style="width: 5%;" align="left">
                   <b> Form No</b>
                </td>
                <td style="width: 10%;" align="left">
                   <b> Standard/Div</b>
                </td>
                <td style="width: 5%;" align="center">
               <b> Update</b>
                </td>
            </tr>
        </table>
    </div>

        <div class="modal fade" id="myModal" role="dialog">
        <div class="modal-dialog modal-sm">
            <!-- Modal content-->
            <div class="modal-content" style="width: 130%;">
                <div class="modal-header">
                    <button type="button" class="close" data-dismiss="modal">
                        &times;</button>
                    <h4 class="modal-title">
                        Add School </h4>
                </div>
                <div class="modal-body">
                    <p>
                        School Name</p>
                    <input type="text" class="form-control input-md" id="txtBankName" />
                    <div id="lblBankError" class="text-danger" style="font-weight: bold; text-transform: uppercase;">
                    </div>
                </div>
                <div class="modal-footer">
                    <button type="button" id="btnAddBank" class="btn btn-success" data-dismiss="modal">
                        Add School</button>
                </div>
            </div>
        </div>
    </div>
</asp:Content>

