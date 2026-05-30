<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="EnquiryRegistrFollowup.aspx.cs" Inherits="ENQUIRY_EnquiryRegistrFollowup" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

    <script type="text/javascript" language="javascript">
        $(document).ready(function () {
            debugger;
            $('#tbladdition').hide();
            $('#imageview').hide();
            $('#tableUpdation').show();
            fndestination();
            Occupation();
            Location();
            $("#txtdate")[0].value = fngetDate();
            $("#txtdate").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
            //$("#txtbirthdate").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' }); 

            // 1. Initialize datepicker WITHOUT the mask plugin
            $("#txtbirthdate").datepicker({
                dateFormat: "dd/mm/yy",
                changeMonth: true,
                changeYear: true,
                yearRange: "2000:" + new Date().getFullYear(),
                maxDate: 0,
                onSelect: function () {
                    handleBirthDate();
                }
            });
            $("#txtfollowDate").datepicker({
                dateFormat: "dd/mm/yy",
                changeMonth: true,
                changeYear: true,
                maxDate: null,
                onSelect: function (selectedDate) {
                    $("#txtfollowDate").datepicker("option", "minDate", selectedDate);
                }
            });

            // 2. Auto-format typed input — strips slashes, adds them back on the fly
            $("#txtbirthdate,#txtfollowDate").on("input", function () {
                var val = $(this).val().replace(/\D/g, ""); // strip all non-digits
                var formatted = "";

                if (val.length >= 1) formatted = val.substring(0, 2);
                if (val.length >= 3) formatted += "/" + val.substring(2, 4);
                if (val.length >= 5) formatted += "/" + val.substring(4, 8);

                $(this).val(formatted);
            });

            // 3. On blur, validate and correct any partial/invalid dates
            $("#txtbirthdate,#txtfollowDate").on("blur", function () {
                var val = $(this).val();
                if (val === "" || val === "dd/mm/yyyy") return;

                var parts = val.split("/");
                if (parts.length === 3 && parts[2].length === 4) {
                    try {
                        // Try parsing — this triggers datepicker's built-in validation
                        $.datepicker.parseDate("dd/mm/yy", val);
                        handleBirthDate();
                    } catch (e) {
                        $(this).val('');// Clear if invalid date
                        $('#txtage').val('');
                        alert("Please enter valid date of birth.");
                    }
                }
            });

            $("#txtstudentname").focus();

            $('#txtdestination').change(function () {
                debugger;
                getformnumber();
            });

            function handleBirthDate() {
                var dob = $('#txtbirthdate').val().trim();

                if (dob === '') {
                    $('#txtage').val('');
                    return;
                }

                var parts = dob.split('/');
                if (parts.length !== 3) {
                    $('#txtage').val('');
                    return;
                }

                var d = parseInt(parts[0], 10);
                var m = parseInt(parts[1], 10) - 1;
                var y = parseInt(parts[2], 10);

                if (isNaN(d) || isNaN(m) || isNaN(y)) {
                    $('#txtage').val('');
                    return;
                }

                var birthDate = new Date(y, m, d);

                if (
                    birthDate.getFullYear() !== y ||
                    birthDate.getMonth() !== m ||
                    birthDate.getDate() !== d
                ) {
                    $('#txtage').val('');
                    return;
                }

                var today = new Date();

                if (birthDate > today) {
                    $('#txtage').val('');
                    $('#txtbirthdate').val('');
                    alert('Date of birth cannot be a future date.');
                    return;
                }

                var age = today.getFullYear() - y;
                var monthDiff = today.getMonth() - m;

                if (monthDiff < 0 || (monthDiff === 0 && today.getDate() < d)) {
                    age--;
                }

                if (age < 0) {
                    age = 0;
                }

                $('#txtage').val(age);
                fnSelectClassbyDate(dob);
            }

            //$('#txtbirthdate,#txtfollowDate').change(function (e) {
            //    debugger;
            //    e.preventDefault();
            //    if ($('#txtbirthdate')[0].value == "") {
            //    }
            //    else {
            //        var myarray = $('#txtbirthdate')[0].value.split('/');
            //        var y = myarray[2];
            //        var m = myarray[1];
            //        var d = myarray[0];
            //        var now = new Date();
            //        var nowYear = now.getFullYear();
            //        var age = nowYear - y;
            //        $("#txtage")[0].value = age;
            //    }
            //});

            $("#txtbirthdate").blur(function () {
                var Date = $('#txtbirthdate').val();
                fnSelectClassbyDate(Date);
            });

            $('.doc-link').click(function () {
                $(this).addClass('doc-uploaded');
            });

            document.getElementById("txtAadharNo").addEventListener("input", function (e) {
                let value = this.value.replace(/\D/g, '');
                value = value.substring(0, 12);
                let formatted = value.replace(/(.{4})/g, '$1 ').trim();
                this.value = formatted;
            });

            loadAllDocumentPreviews();

            var previousValue = $('#txtdestination').val();
            var previousText = $('#txtdestination').find('option:selected').text();

            $('#txtdestination').on('focus', function () {
                debugger;
                previousValue = $(this).val();
                previousText = $(this).find('option:selected').text();
            });

            $('#txtdestination').on('change', function () {
                debugger;
                var currentValue = $(this).val();
                var currentText = $(this).find('option:selected').text();
                var ddl = $(this);

                if (previousValue !== currentValue) {

                    jConfirm(
                        'Are you sure you want to change the recommended standard?<br/>Old: '
                        + previousText + '<br/>New: ' + currentText,
                        'Get Standard',
                        function (r) {
                            if (r) {
                                previousText = currentText;
                            } else {
                                ddl.val(previousValue).trigger('change.select2');;
                                ddl.focus();
                            }
                        }
                    );
                }
            });
        });

        function setPreviewImage(imgId, placeholderId, imageUrl) {
            if (imageUrl && imageUrl.trim() !== "") {
                $('#' + imgId).attr('src', imageUrl).show();
                $('#' + placeholderId).hide();
            } else {
                $('#' + imgId).attr('src', '').hide();
                $('#' + placeholderId).show();
            }
        }

        function loadAllDocumentPreviews() {
            setPreviewImage('imgAadharPreview', 'phAadhar', $('#hdnAadharUrl').val());
            setPreviewImage('imgAddressPreview', 'phAddress', $('#hdnAddressProofUrl').val());
            setPreviewImage('imgBirthPreview', 'phBirth', $('#hdnBirthCertificateUrl').val());
            setPreviewImage('imgMarksheetPreview', 'phMarksheet', $('#hdnLastMarkSheetUrl').val());
            setPreviewImage('imgUndertaking', 'phUndertaking', $('#hdnUndertakingUrl').val());
        }

        function fnSelectClassbyDate(Date) {
            $.ajax({
                type: "POST",
                url: "EnquiryRegistrFollowup.aspx/getstandardbyDate",
                data: JSON.stringify({ Date: Date }),
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (response) {

                    console.log("Full Response:", response);
                    console.log("response.d:", response.d);

                    var ddl = $('#txtdestination');
                    ddl.empty();

                    if (response.d && response.d.length > 0) {

                        $.each(response.d, function (i, item) {
                            ddl.append(
                                $('<option></option>')
                                    .val(item.Classid)
                                    .text(item.ClassFor)
                            );
                        });

                        ddl.val(response.d[0].SelectedClassId);

                        console.log("Selected Value Set:", response.d[0].SelectedClassId);
                        console.log("Final dropdown html:", ddl.html());
                    }
                    else {
                        ddl.append($('<option></option>').val('').text('No Class Found'));
                    }
                },
                error: function (xhr, status, error) {
                    console.log("AJAX ERROR:", xhr.responseText);
                    console.log("Status:", status);
                    console.log("Error:", error);
                }
            });
        }

        function OnRadioClick(radio) {
            debugger;
            $('#HiddenCode')[0].value = "";
            if (radio.value == "2") {
                $('#rbtexisting').attr('checked', 'checked');
                $('#rbtnew').prop('checked', null);
                $('#tbladdition').hide();
                $('#imageview').hide();
                $('#tableUpdation').show();
                $('#btnsubmit')[0].value = "Submit";
                fnGetExistingdetails("0");
            }
            else {
                $('#btnsubmit')[0].value = "Submit";
                $('#rbtnew').attr('checked', 'checked');
                $('#rbtexisting').prop('checked', null);
                $('#tbladdition').show();
                $('#imageview').show();
                $('#tableUpdation').hide();
            }
        }

        function fngetStandardcode() {
            debugger;
            $.ajax({
                type: "post",
                url: "EnquiryRegistrFollowup.aspx/getstandard",
                data: "{}",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d != "") {
                        jAlert('Get Standard', 'information message', function (r) {
                            $('#ddlclass').focus();
                        });
                        return;
                    }
                },
                error: function (msg) {
                    jAlert('Error Description:' + msg.d, 'Error Message', function (r) { });
                    return;
                }
            });
        }

        function Occupation() {
            $.ajax({
                type: "POST",
                contentType: "application/json; charset=utf-8",
                data: "{}",
                url: "EnquiryRegistrFollowup.aspx/DisplayOccupation",
                success: function (msg) {
                    debugger;
                    var data = JSON.parse(msg.d);
                    $.each(data, function (index, obj) {
                        $("#txtOccupation").append("<option>" + obj.Service + "</option>");
                        //$("#ddlMotherOccupation").append("<option>" + obj.Service + "</option>");
                        //$("#ddlGuardianOccupation").append("<option>" + obj.Service + "</option>");
                    });
                },
                error: function (msg) {
                    jAlert("Error Occured Load", "Message", function (r) {
                    });
                }
            });
        }

        function Location() {
            $.ajax({
                type: "POST",
                contentType: "application/json; charset=utf-8",
                data: "{}",
                url: "EnquiryRegistrFollowup.aspx/GetLocation",
                success: function (msg) {
                    debugger;
                    var data = JSON.parse(msg.d);
                    $.each(data, function (index, obj) {
                        $("#ddlschoolLocated").append("<option>" + obj.Location_Name + "</option>");
                    });
                },
                error: function (msg) {
                    jAlert("Error Occured Load", "Message", function (r) {
                    });
                }
            });
        }

        function handleAdmissionStatus(type) {
            debugger;
            if (type === 'confirm') {
                if ($('#chkAdmisionConfirm').is(':checked')) {
                    $('#chkAdmisionReject').prop('checked', false);
                    $('#hdnAdmissionStatus').val("1");
                    //$('#RemarkTR').show();
                    $('#chkFeeExplan, #chkAgeCri, #chkDocument, #chkFollowup').prop('disabled', true);
                    $('#btnSendlink,#btnOAPlink').prop('disabled', false);
                    $('#btnSendWhatsapp,#btnOpenOA,#btnTakeAdmission').prop('disabled', false);
                    $('#txtcomment').focus();
                } else {
                    $('#hdnAdmissionStatus').val("0");
                    //$('#RemarkTR').hide();
                    $('#chkFeeExplan, #chkAgeCri, #chkDocument, #chkFollowup').prop('disabled', false);
                    $('#btnSendlink,#btnOAPlink').prop('disabled', true);
                    $('#btnSendWhatsapp,#btnOpenOA,#btnTakeAdmission').prop('disabled', true);
                }
            }

            if (type === 'reject') {
                if ($('#chkAdmisionReject').is(':checked')) {
                    $('#chkAdmisionConfirm').prop('checked', false);
                    $('#hdnAdmissionStatus').val("2");
                    //$('#RemarkTR').show();
                    $('#chkFeeExplan, #chkAgeCri, #chkDocument, #chkFollowup').prop('disabled', true);
                    $('#btnSendlink,#btnOAPlink').prop('disabled', true);
                    $('#btnSendWhatsapp,#btnOpenOA,#btnTakeAdmission').prop('disabled', true);
                    $('#txtcomment').focus();
                } else {
                    $('#hdnAdmissionStatus').val("0");
                    //$('#RemarkTR').hide();
                    $('#chkFeeExplan, #chkAgeCri, #chkDocument, #chkFollowup').prop('disabled', false);
                }
            }
        }

        function handlefeedback(type) {
            debugger;
            if (type === 'fee')
            {
                if ($('#chkFeeExplan').is(':checked'))   { $('#chkFeeExplan').val("1"); }
                else { $('#chkFeeExplan').val("0"); }
            }
            if (type === 'age')
            {
                if ($('#chkAgeCri').is(':checked')) { $('#chkAgeCri').val("1"); }
                else { $('#chkAgeCri').val("0"); }
            }
            if (type === 'doc')
            {
                if ($('#chkDocument').is(':checked')) { $('#chkDocument').val("1"); }
                else { $('#chkDocument').val("0"); }
            }
            if (type === 'follow')
            {
                if ($('#chkFollowup').is(':checked'))
                {
                    $('#txtfollowDate').prop('disabled', false)
                    $('#txtfollowDate2').prop('disabled', false)
                    $('#txtfollowDate3').prop('disabled', false)
                    $('#txtfollowDate4').prop('disabled', false)
                    $('#txtfollowDate5').prop('disabled', false)
                    $('#chkFollowup').val("1");
                }
                else
                {
                    $('#txtfollowDate').prop('disabled', true);
                    $('#txtfollowDate2').prop('disabled', true);
                    $('#txtfollowDate3').prop('disabled', true);
                    $('#txtfollowDate4').prop('disabled', true);
                    $('#txtfollowDate5').prop('disabled', true);
                    $('#chkFollowup').val("0");
                }
            }
        }

        function fnlist() {
            debugger
            let follouplist = [];

            const container = document.getElementById('followupContainer');

            Array.from(container.children).forEach((item) => {
                const dateInput = item.querySelector('.follow-date-input');
                const remarkInput = item.querySelector('.follow-remark-input');

                if (dateInput && remarkInput) {
                    follouplist.push({
                        followDate: dateInput.value,
                        comment: remarkInput.value
                    });
                }
            });

            return follouplist;
        }

        function fninsert() {
            debugger;
            let follouplist = fnlist();

            if ($("#txtdate").val() == "") {
                jAlert('Enter Date', 'Information Message', function () {
                    $("#txtdate").focus();
                });
                return;
            }

            if ($("#txtstudentname").val() == "") {
                jAlert('Enter Student Name', 'Information Message', function () {
                    $("#txtstudentname").focus();
                });
                return;
            }

            if ($("#txtFathername").val() == "") {
                jAlert('Enter Father Name', 'Information Message', function () {
                    $("#txtFathername").focus();
                });
                return;
            }

            if ($("#txtsurname").val() == "") {
                jAlert('Enter Surname', 'Information Message', function () {
                    $("#txtsurname").focus();
                });
                return;
            }

            if ($("#txtMothername").val() == "") {
                jAlert('Enter Mother Name', 'Information Message', function () {
                    $("#txtMothername").focus();
                });
                return;
            }

            if ($('#txtbirthdate').val() == "") {
                jAlert('Enter Date of Birth', 'Information Message', function () {
                    $('#txtbirthdate').focus();
                });
                return;
            }

            if ($('#txtdestination option:selected').val() == "" || $('#txtdestination option:selected').val() == "0" || $('#txtdestination option:selected').text() == "Select") {
                jAlert('Please select class.', 'Information Message', function () {
                    $('#txtdestination').focus();
                });
                return;
            }

            if ($('#txtage').val() == "") {
                jAlert('Enter Age', 'Information Message', function () {
                    $('#txtage').focus();
                });
                return;
            }

            if ($('#txtOccupation').val() == "") {
                jAlert('Enter Occupation', 'Information Message', function () {
                    $('#txtOccupation').focus();
                });
                return;
            }

            if ($('#txtstudentMobileNumber').val() == "") {
                jAlert('Enter Contact Number', 'Information Message', function () {
                    $('#txtstudentMobileNumber').focus();
                });
                return;
            }

            if ($('#txtHounseFlatNo').val() == "" && $('#txtaddress').val() == "" && $('#txtarea').val() == "" && $('#txtpincode').val() == "") {
                jAlert('Enter Your Address', 'Information Message', function () {
                    $('#txtstudentMobileNumber').focus();
                });
                return;
            }

            if ($('#txtEmail').val() == "") {
                jAlert('Enter Email ID', 'Information Message', function () {
                    $('#txtEmail').focus();
                });
                return;
            }

            if ($('#chkFeeExplan').is(':checked')) { $('#chkFeeExplan').val("1"); }
            else { $('#chkFeeExplan').val("0"); }

            if ($('#chkAgeCri').is(':checked')) { $('#chkAgeCri').val("1"); }
            else { $('#chkAgeCri').val("0"); }

            if ($('#chkDocument').is(':checked')) { $('#chkDocument').val("1"); }
            else { $('#chkDocument').val("0"); }

            if ($('#chkFollowup').is(':checked')) {$('#chkFollowup').val("1");}
            else { $('#chkFollowup').val("0"); }

            var gender = $('input[name=Chkcashcheque]:checked').val() || "1";

            var confirm = "0";
            if ($('input[name=confirm]:checked').val() == "on") {
                confirm = "1";
            }

            var ListDetails = [
                $('#txtdate').val(),                            //0
                $('#txtstudentname').val(),                     //1
                $('#txtFathername').val(),                      //2
                $('#txtsurname').val(),                         //3
                $('#txtMothername').val(),                      //4
                $('#txtbirthdate').val(),                       //5
                $('#txtdestination option:selected').text(),    //6
                gender,                                         //7
                $('#txtage').val(),                             //8
                $('#txtschool').val(),                          //9
                $('#txtOccupation').val(),                      //10
                $('#txtAadharNo').val(),                        //11
                $('#txtstudentMobileNumber').val(),             //12
                $('#txtaddress').val().toUpperCase(),           //13
                $('#txtAlternateNo').val(),                     //14
                $('#txtreference').val(),                       //15
                $('#txtcomment').val(),                         //16
                $('#txtformfee').val(),                         //17
                $('#txtformnumber').val(),                      //18
                $('#ddlEnqiryFrom').val(),                      //19
                confirm,                                        //20
                $('#txtenquiry').val(),                         //21
                $("#hdnAadharUrl").val(),                       //22
                $("#hdnAddressProofUrl").val(),                 //23
                $("#hdnBirthCertificateUrl").val(),             //24
                $("#hdnLastMarkSheetUrl").val(),                //25
                $('#hdnAdmissionStatus').val(),                 //26
                $('#txtEmail').val(),                           //27

                $('#chkFeeExplan').val(),                       //28
                $('#chkAgeCri').val(),                          //29
                $('#chkDocument').val(),                        //30
                $('#chkFollowup').val(),                        //31
                $('#txtfollowDate').val(),                      //32
                $('#hdnTeacherID').val(),                       //33

                $('#ddlschoolLocated option:selected').text(),//34
                $('#txtschoolstate').val(),                     //35
                $('#txtHounseFlatNo').val().toUpperCase(),      //36
                $('#txtaddress2').val().toUpperCase(),          //37
                $('#txtarea').val().toUpperCase(),              //38
                $('#txtpincode').val(),                 //39

                $('#hdnUndertakingUrl').val,            //40
                $('#txtdestination').val()              //41
                
            ];

            var jsonText = JSON.stringify({ ilist: ListDetails, follouplist:follouplist });

            $.ajax({
                type: "POST",
                url: "EnquiryRegistrFollowup.aspx/InsertEnquiryData",
                data: jsonText,
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    if (msg.d == "-2")
                    {
                        jAlert('Duplicate Record Found: A student with this name and contact number already exists.', 'Information Message');
                    }
                    else if (msg.d != null && msg.d.indexOf("error") != -1)
                    {
                        jAlert('An error occurred while saving: ' + msg.d, 'Error Message');
                    }
                    else if (msg.d == "" || msg.d == null)
                    {
                        jAlert('An unknown error occurred while saving the enquiry details.', 'Error Message');
                    }
                    else
                    {
                        //if ($('#hdnAdmissionStatus').val() == "1")
                        //{
                        //    openOnlineAdmissionForm();
                        //}
                        //else {
                            jAlert('Enquiry Follow-Up Inserted Successfully <br> ' +
                                'Enquiry ID is "' + msg.d + '"',
                                'Information Message', function () {
                                window.location.reload();
                            });
                        //}
                    }
                },
                error: function (msg) {
                    jAlert('Error Description: ' + msg.responseText, 'Error Message');
                }
            });
        }

        function getformnumber() {
            debugger;
            $.ajax({
                type: "post",
                url: "EnquiryRegistrFollowup.aspx/getformfee",
                data: "{batch:'" + $('#txtdestination option:selected').text() + "'}",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    if (msg.d.length > 0) {
                        $('#txtformfee')[0].value = msg.d[0].AccountId;
                    }
                },
                error: function () { }
            });
        }

        function fndestination() {
            $.ajax({
                type: "post",
                url: "EnquiryRegistrFollowup.aspx/getdestionation",
                data: "",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    $('#txtdestination').empty();
                    $('#txtdestination').append("<option value='0'>--Select--</option>");
                    $.each(JSON.parse(msg.d), function (index, obj) {
                        $('#txtdestination').append("<option value='" + obj.ID + "'>" + obj.Class_Name + "</option>");
                    });
                },
                error: function () { }
            });
        }

        function Update(Enqid) {
            debugger;
            $.ajax({
                type: "POST",
                url: "EnquiryRegistrFollowup.aspx/GetExistingExpencesDetailsUpdate",
                data: "{Enq_Id:'" + Enqid + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    if (msg.d != "" && msg.d != null) {

                        $('#tbladdition').show();
                        $('#imageview').show();
                        $('#autocompleteTable').hide();
                        $('#tableUpdation').hide();

                        let respon= JSON.stringify(msg.d.ilist);
                        respon = JSON.parse(respon);
                        AssignvalueTextBoxes(respon[0]);

                        debugger
                        let followupreturn = JSON.stringify(msg.d.folowup);
                        followupreturn = JSON.parse(followupreturn);

                        var container = document.getElementById("followupContainer");
                        container.innerHTML = "";


                        for (var i = 0; i < followupreturn.length; i++) {
                            var row = document.createElement("div");
                            row.className = "followup-row-item";
                            debugger
                            row.innerHTML +=
                                '<input value="' + followupreturn[i].FollowUPDate + '" id="txtfollowDate' + (i == 0 ? '' : i + 1) + '" class="form-control input-sm follow-date-input followup-date" ' +
                                'onfocus="DoFocus(this);" onblur="DoBlur(this);" placeholder="DD/MM/YYYY" />' +

                                '<input value="' + followupreturn[i].Stu_Comment + '"  id="txtcomment' + (i == 0 ? '' : i + 1) + '" class="form-control input-sm follow-remark-input" ' +
                                'placeholder="Remark" />' +

                                '<button type="button" class="followup-remove-btn" onclick="removeFollowupRow(this)">-</button>';

                            container.appendChild(row);
                        }

                    }
                    else {
                        jAlert('Record not found', 'Information Message', function (r) {
                            $('#txtstudentname').focus();
                        });
                    }
                   
                },
                error: function () {
                    jAlert('Loading Error', 'Error Message', function (r) { $('#txtstudentname').focus(); });
                }
            });
        }

        function AssignvalueTextBoxes(item)
        {
            debugger;
            $('#txtenquiry')[0].value = item.Enqid;
            $('#txtdate')[0].value = item.EnqDate;
            $('#ddlEnqiryFrom').val(item.EnquiryFor);
            $('#txtstudentname')[0].value = item.EnyStuName;
            $('#txtFathername')[0].value = item.ParentName;
            $('#txtsurname')[0].value = item.SurName;
            $('#txtMothername')[0].value = item.MotherName;

            if (item.StuGender == "1") {
                $('#rbtboy').prop('checked', 'checked');
            }
            else {
                $('#rbtgirl').prop('checked', 'checked');
            }
            $('#txtbirthdate')[0].value = item.StuDob;
            var Date = $('#txtbirthdate')[0].value;
            //fnSelectClassbyDate(Date);
            //$('#txtdestination').empty();
            //$('#txtdestination').append("<option value='" + item.ClassFor + "'>" + item.Stdand + "</option>");            
            $('#txtdestination').val(item.ClassFor);

            
            var stander = item.Stdand;
            GetTeacherName(stander);
            $('#txtschool')[0].value = item.StuSchool;

            if (item.StuSchool != "" && item.StuSchool != "SELECT" && item.StuSchool != "0") {
                $("#txtschool").empty();
                $("#txtschool").append("<option>" + item.StuSchool + "</option>");
                FntblSchoolName();
            }

            $('#txtage')[0].value = item.StuAge;
            //$('#txtOccupation')[0].value = item.StuOccupation;
            $('#txtOccupation').empty();
            Occupation();
            $("#txtOccupation").append('<option value="' + item.StuOccupation + '">' + item.StuOccupation + '</option>');
            $('#txtAadharNo')[0].value = item.StuAadharNo;
            $('#txtstudentMobileNumber')[0].value = item.ContactNo;
            $('#txtaddress')[0].value = item.StuAddress;
            $('#txtAlternateNo')[0].value = item.MotherMobile;
            $('#txtreference')[0].value = item.Reference;
            $('#txtcomment')[0].value = item.StuComment;
            $('#txtformnumber')[0].value = item.FormNumber;

            $('#hdnAadharUrl').val(item.Addharcard_Proof || "");
            $('#hdnAddressProofUrl').val(item.Stu_AddressProof || "");
            $('#hdnBirthCertificateUrl').val(item.Stu_BirthCertificate || "");
            $('#hdnLastMarkSheetUrl').val(item.Stu_LastScoolMarkSheet || "");
            $('#hdnUndertakingUrl').val(item.Unifomrsize || "");

            if ($('#hdnAadharUrl').val().trim() !== "") $("#lnkAadhar").css("color", "#08c417");
            if ($('#hdnAddressProofUrl').val().trim() !== "") $("#lnkAddressProof").css("color", "#08c417");
            if ($('#hdnBirthCertificateUrl').val().trim() !== "") $("#lnkBirthCertificate").css("color", "#08c417");
            if ($('#hdnLastMarkSheetUrl').val().trim() !== "") $("#lnkLastMarkSheet").css("color", "#08c417");
            if ($('#hdnUndertakingUrl').val().trim() !== "") $("#lnkUndertaking").css("color", "#08c417");

            $('.doc-link').removeClass('doc-uploaded');
            if (item.Addharcard_Proof) $('#lnkAadhar').addClass('doc-uploaded');
            if (item.Stu_AddressProof) $('#lnkAddressProof').addClass('doc-uploaded');
            if (item.Stu_BirthCertificate) $('#lnkBirthCertificate').addClass('doc-uploaded');
            if (item.Stu_LastScoolMarkSheet) $('#lnkLastMarkSheet').addClass('doc-uploaded');
            if (item.Unifomrsize) $('#lnkUndertaking').addClass('doc-uploaded');

            debugger;
            if (item.StuAddmissionConfirm == 1)
            {
                //$('#chkAdmisionReject').prop('checked', false);
                //$('#hdnAdmissionStatus').val("1");
                //$('#hdnAdmissionStatus').val("0");
                $('#chkAdmisionConfirm').prop('checked', true);
                $('#chkAdmisionReject').prop('checked', false);
                $('#chkFeeExplan, #chkAgeCri, #chkDocument, #chkFollowup').prop('disabled', true);
                $('#btnSendlink,#btnOAPlink').prop('disabled', false);
                $('#btnSendWhatsapp,#btnOpenOA,#btnTakeAdmission').prop('disabled', false);
                $('#hdnAdmissionStatus').val("1");
                //$('#RemarkTR').show();
            }
            else if (item.StuAddmissionConfirm == 2)
            {
                //$('#chkAdmisionConfirm').prop('checked', false);
                //$('#hdnAdmissionStatus').val("2");
                //$('#hdnAdmissionStatus').val("0");
                $('#chkAdmisionConfirm').prop('checked', false);
                $('#chkAdmisionReject').prop('checked', true);
                $('#chkFeeExplan, #chkAgeCri, #chkDocument, #chkFollowup').prop('disabled', true);
                $('#btnSendlink,#btnOAPlink').prop('disabled', true);
                $('#btnSendWhatsapp,#btnOpenOA,#btnTakeAdmission').prop('disabled', true);
                $('#hdnAdmissionStatus').val("2");
                //$('#RemarkTR').show();
            }
            else
            {
                //$('#chkAdmisionConfirm').prop('checked', false);
                //$('#hdnAdmissionStatus').val("0");
                //$('#hdnAdmissionStatus').val("0");
                $('#chkAdmisionConfirm').prop('checked', false);
                $('#chkAdmisionReject').prop('checked', false);
                $('#chkFeeExplan, #chkAgeCri, #chkDocument, #chkFollowup').prop('disabled', false);
                $('#btnSendlink,#btnOAPlink').prop('disabled', true);
                $('#btnSendWhatsapp,#btnOpenOA,#btnTakeAdmission').prop('disabled', true);
                $('#hdnAdmissionStatus').val("0");
            }

            $("#txtEmail")[0].value = item.Email;
            debugger;
            $('#ddlschoolLocated').empty();
            Location();
            $('#ddlschoolLocated').append("<option value='" + item.LocalAddress + "'>" + item.LocalAddress + "</option>");
            $('#txtschoolstate')[0].value = item.state;
            $('#txtHounseFlatNo')[0].value = item.HandicapId;
            $('#txtaddress2')[0].value = item.studPerAddress;
            $('#txtarea')[0].value = item.Answer;
            $('#txtpincode')[0].value = item.Pincode;

            if (item.Phone == 1) { $('#chkFeeExplan').prop('checked', true); } else $('#chkFeeExplan').prop('checked', false);
            if (item.PhoneData == 1) { $('#chkAgeCri').prop('checked', true); } else $('#chkAgeCri').prop('checked', false);
            if (item.FaxData == 1) { $('#chkDocument').prop('checked', true); } else $('#chkDocument').prop('checked', false);
            //if (item.Fax == 1) { $('#chkFollowup').prop('checked', true); } else $('#chkFollowup').prop('checked', false);

            $('#txtfollowDate')[0].value = item.Date == null ? '' : item.Date;
            $('#txtteachername')[0].value = item.SrNo == 0 ? '' : item.SrNo;

            loadAllDocumentPreviews();
        }

        function GetTeacherName(stander) {
            debugger;
            $.ajax({
                type: "POST",
                url: "EnquiryRegistrFollowup.aspx/GetTeacherName",
                data: JSON.stringify({ stander: stander }),
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    var data = JSON.parse(msg.d);

                    if (data.length > 0 && data[0].Teacher_Code != "0") {
                        $('#txtteachername').val(data[0].Teacher_Name);
                        $('#hdnTeacherID').val(data[0].Teacher_Code);
                        $('#txtteachername').prop("disabled", true);
                    } else {
                        $('#txtteachername').val('Teacher Not Assigned');
                        $('#txtteachername').prop("disabled", true);
                    }
                },
                error: function (xhr, status, error) {
                    alert("Error: " + error);
                }
            });
        }

        function fnGetExistingdetails(Enqid) {
            debugger;
            $.ajax({
                type: "POST",
                data: "{ID: '" + Enqid + "'}",
                url: "EnquiryRegistrFollowup.aspx/DisplayFeesRegistration",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    if (msg.d.length > 0) {
                        deleteRow('tableUpdation');
                        $('#tableUpdation').show();
                        addTableRow('#tableUpdation', msg);
                        $('#tableUpdation').show();
                    }
                    else {
                        jAlert('Record not found', 'Information Message', function (r) { });
                    }
                },
                error: function () {
                    jAlert('Loading Error', 'Error Message', function (r) { });
                }
            });
        }

        function deleteRow(tableID) {
            try {
                var table = document.getElementById(tableID);
                var rowCount = table.rows.length;
                for (var i = 1; i < rowCount; i++) {
                    table.deleteRow(i);
                    rowCount--;
                    i--;
                }
            }
            catch (e) {
                alert(e);
            }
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
                    if ((count % 2) === 0)
                        tds = "<tr class='odd'>";
                    else
                        tds = "<tr class='even'>";

                    tds += "<td>" + count + "</td>";
                    tds += "<td>" + msg.d[z].Enqid + "</td>";
                    tds += "<td>" + msg.d[z].EnqDate + "</td>";
                    tds += "<td>" + msg.d[z].EnyStuName.toUpperCase() + "</td>";
                    tds += "<td>" + msg.d[z].Access.toUpperCase() + "</td>";
                    tds += "<td>" + msg.d[z].Stdand.toUpperCase() + "</td>";
                    tds += "<td>" + msg.d[z].StuDob + "</td>";
                    tds += "<td>" + msg.d[z].StuSchool.toUpperCase() + "</td>";
                    tds += "<td>" + msg.d[z].StuAge + "</td>";
                    tds += "<td>" + msg.d[z].ParentName.toUpperCase() + "</td>";
                    tds += "<td>" + msg.d[z].ContactNo + "</td>";
                    tds += "<td>" + msg.d[z].StuAddress.toUpperCase() + "</td>";
                    //tds += "<td>" + msg.d[z].StuAadharNo + "</td>";
                    //tds += "<td>" + (msg.d[z].StuOccupation || "").toUpperCase() + "</td>";
                    tds += "<td>" + msg.d[z].StuComment.toUpperCase() + "</td>";
                    //tds += "<td>" + msg.d[z].Confirm + "</td>";
                    tds += "<td><span style='font-weight:bold; color:" + (msg.d[z].Confirm == "1" ? "green" : msg.d[z].Confirm == "2" ? "red" : "blue") + ";'>" + (msg.d[z].Confirm == "1" ? "Admission" : msg.d[z].Confirm == "2" ? "Rejected" : "Open") + "</span></td>";
                    tds += "<td><a href='#' onclick='Update(" + msg.d[z].Enqid + ")' class='btn btn-info btn-xs'><b>Edit</b></a></td>";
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

        function GetReceipt() {
            $.ajax({
                type: "post",
                url: "EnquiryRegistrFollowup.aspx/viewfile",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    window.open('../reports/ReportViewer.aspx?FileName=Enquiry.html', null,
                        'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
                },
                error: function () { }
            });
        }

        function fnImagesave(input, docType) {
            debugger;

            if (!input || input.files.length === 0) {
                jAlert("Please select file", "Warning Message");
                return false;
            }

            var selectedFile = input.files[0];
            var fileName = selectedFile.name;
            var extension = fileName.split('.').pop().toLowerCase();

            var allowedExt = ["png", "jpeg", "jpg"];
            if ($.inArray(extension, allowedExt) === -1) {
                jAlert("Only png, jpg, jpeg files are allowed", "Warning Message");
                return false;
            }

            var formData = new FormData();
            formData.append("file", selectedFile);
            formData.append("docType", docType);
            formData.append("action", "uploadDocument");

            $.ajax({
                url: "EnquiryRegistrFollowup.aspx",
                type: "POST",
                data: formData,
                contentType: false,
                processData: false,
                dataType: "json",
                success: function (res) {
                    debugger;

                    if (res.msg === "Success") {
                        var imageUrl = "";

                        if (res.url && res.url.indexOf("/d/") !== -1) {
                            var driveId = res.url.split("/d/")[1].split("/")[0];
                            imageUrl = "https://drive.google.com/thumbnail?id=" + driveId;
                        } else {
                            imageUrl = res.url;
                        }

                        if (docType === "Aadhar") {
                            $("#hdnAadharUrl").val(imageUrl);
                            $("#lnkAadhar").css("color", "#08c417");
                        }
                        else if (docType === "AddressProof") {
                            $("#hdnAddressProofUrl").val(imageUrl);
                            $("#lnkAddressProof").css("color", "#08c417");
                        }
                        else if (docType === "BirthCertificate") {
                            $("#hdnBirthCertificateUrl").val(imageUrl);
                            $("#lnkBirthCertificate").css("color", "#08c417");
                        }
                        else if (docType === "Marksheet") {
                            $("#hdnLastMarkSheetUrl").val(imageUrl);
                            $("#lnkLastMarkSheet").css("color", "#08c417");
                        }
                        else if (docType === "Undertaking") {
                            $("#hdnUndertakingUrl").val(imageUrl);
                            $("#lnkUndertaking").css("color", "#08c417");
                        }

                        loadAllDocumentPreviews();
                        console.log(docType + " => " + imageUrl);
                    } else {
                        alert(res.msg);
                    }
                },
                error: function () {
                    alert("Upload failed");
                }
            });
        }

        function sendAdmissionLinkOnEmail() {
            var emailId = $('#txtEmail').val().trim();

            if (emailId === "") {
                jAlert('Please enter Email ID', 'Information Message', function () {
                    $('#txtEmail').focus();
                });
                return;
            }

            $.ajax({
                type: "POST",
                url: "EnquiryRegistrFollowup.aspx/SendAdmissionLinkOnEmail",
                data: JSON.stringify({ emailId: emailId}),
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d == "1") {
                        jAlert('Admission link sent successfully on email.', 'Information Message');
                    } else {
                        jAlert('Unable to send email.', 'Error Message');
                    }
                },
                error: function (xhr) {
                    jAlert('Error while sending email: ' + xhr.responseText, 'Error Message');
                }
            });
        }

        function sendAdmissionLinkOnWhatsapp() {
            $.ajax({
                type: "POST",
                url: "EnquiryRegistrFollowup.aspx/getsee",
                data: JSON.stringify({ whatsappno: $('#txtstudentMobileNumber').val() }),
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d == "") {
                        location.reload();
                    }
                    else {
                        window.open(msg.d, "_blank");
                    }
                },
                error: function (xhr, status, error) {
                    console.log(error);
                }
            });
        }

        function openOnlineAdmissionForm() {
            var emailId = $('#txtEmail').val().trim();
            var mobileNo = $('#txtstudentMobileNumber').val().trim();

            if (!emailId) {
                jAlert("Please enter a valid email address.", "Error Message");
                return;
            }

            if (!mobileNo || mobileNo.length !== 10) {
                jAlert("Please enter a valid mobile number.", "Error Message");
                return;
            }

            $.ajax({
                type: "POST",
                url: "EnquiryRegistrFollowup.aspx/AutoRegisterAndGetResult",
                data: JSON.stringify({ email: emailId, mobile: mobileNo }),
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    var result = msg.d;

                    if (result.Status == "1") {
                        jAlert('Online Admission link is Open with Exiting Data.', 'Information Message');

                        var url = '../StudentDetails/Onlineadmission.aspx?UserID=' + encodeURIComponent(result.StudentID) +
                            '&Mobile=' + encodeURIComponent(result.Mobile) +
                            '&EmailID=' + encodeURIComponent(result.EmailID) +
                            '&ClassName=' + encodeURIComponent(result.ClassName) +
                            '&ClassID=' + encodeURIComponent(result.ClassID) +
                            '&Enq_id=' + encodeURIComponent(result.Enq_id);

                        window.open(url, '_blank');
                    }
                    else if (result.Status == "20") {
                        jAlert('Student already registered.', 'Information Message');
                    }
                    else if (result.Status == "SessionExpired") {
                        jAlert('Session expired. Please login again.', 'Error Message');
                    }
                    else {
                        jAlert('Unable to process request.', 'Error Message');
                    }
                },
                error: function () {
                    jAlert('Error while processing request.', 'Error Message');
                }
            });
        }

        function openImageModal(imageSrc) {
            if (!imageSrc || imageSrc.trim() === "") return;

            $('#modalPreviewImage').attr('src', imageSrc);
            $('#imageModalOverlay').fadeIn(200);
            $('body').css('overflow', 'hidden');
        }

        function closeImageModal(e) {
            if (
                e.target.id === "imageModalOverlay" ||
                e.target.id === "modalPreviewImage" ||
                e.target.className === "image-modal-close"
            ) {
                $('#imageModalOverlay').fadeOut(200, function () {
                    $('#modalPreviewImage').attr('src', '');
                });
                $('body').css('overflow', 'auto');
            }
        }

        function FntblSchoolName() {
            debugger;
            $.ajax({
                type: "POST",
                data: "{}",
                url: "enquiryregistration.aspx/GetDataSchoolName",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {

                    debugger;
                    $.each(JSON.parse(msg.d), function (index, obj) {
                        debugger;
                        $("#txtschool").append("<option value='" + obj.SchoolName + "'>" + obj.SchoolName + "</option>");
                    });
                },
                error: function (msg) {
                    jAlert('School Master cannot be added. Try again.', 'Error Message', function (r) {
                    });
                }
            });
        }



        function TakeAdmissionWithExistingData() {
            var enqId = $('#txtenquiry').val();
            if (enqId != "" && enqId != null) {
                // AdmissionEntry पेजवर Redirect करणे आणि सोबत ID पाठवणे
                window.location.href = "../Registration/AdmissionEntry.aspx?EnqID=" + enqId;
            } else {
                jAlert('Please select an enquiry first', 'Information Message');
            }
        }




    </script>

    <style type="text/css">
        .doc-link {
            color: red;
            cursor: pointer;
            text-decoration: underline;
            font-weight: bold;
        }

        .doc-uploaded {
            /*color: red !important;*/
        }

        .enquiry-wrapper {
            display: flex;
            align-items: flex-start;
            gap: 18px;
            width: 100%;
        }

        .enquiry-left {
            flex: 1;
            min-width: 0;
        }

        .document-preview-panel {
            width: 255px;
        }

        .doc-preview-item {
            margin-bottom: 16px;
        }

        .doc-preview-title {
            color: #5a9f61;
            font-weight: bold;
            font-size: 16px;
            margin-bottom: 6px;
            display: block;
        }

        .doc-preview-box {
            width: 100%;
            height: 145px;
            border: 1px solid #555;
            border-radius: 16px;
            overflow: hidden;
            background: #fff;
            display: flex;
            align-items: center;
            justify-content: center;
        }

        .doc-preview-box img {
            width: 100%;
            height: 100%;
            object-fit: cover;
            display: none;
        }

        .doc-preview-placeholder {
            color: #999;
            font-size: 12px;
        }

        @media (max-width: 1100px) {
            .enquiry-wrapper {
                flex-direction: column;
            }

            .document-preview-panel {
                width: 100%;
                display: grid;
                grid-template-columns: repeat(2, 1fr);
                gap: 15px;
            }

            .doc-preview-item {
                margin-bottom: 0;
            }
        }
    </style>
    
    <script>
    var followupCount = 1;
    //var maxFollowup = 5;

    function applyDatepicker(ctrl) {
        if ($(ctrl).hasClass("hasDatepicker")) {
            $(ctrl).datepicker("destroy");
        }

        $(ctrl).datepicker({
            dateFormat: "dd/mm/yy",
            changeMonth: true,
            changeYear: true,
            maxDate: null,
            onSelect: function (selectedDate) {
                $(this).datepicker("option", "minDate", selectedDate);
            }
        });
    }

    $(document).on("focus", ".followup-date", function () {
        applyDatepicker(this);
    });

    $(document).on("input", "#txtbirthdate, .followup-date", function () {
        var val = $(this).val().replace(/\D/g, "");
        var formatted = "";

        if (val.length >= 1) formatted = val.substring(0, 2);
        if (val.length >= 3) formatted += "/" + val.substring(2, 4);
        if (val.length >= 5) formatted += "/" + val.substring(4, 8);

        $(this).val(formatted);
    });

    $(document).on("blur", "#txtbirthdate, .followup-date", function () {
        var val = $(this).val();
        if (val === "" || val.toLowerCase() === "dd/mm/yyyy") return;

        var parts = val.split("/");
        if (parts.length === 3 && parts[2].length === 4) {
            try {
                $.datepicker.parseDate("dd/mm/yy", val);
            } catch (e) {
                $(this).val("");
            }
        }
    });

        function addFollowupRow() {
            const container1 = document.getElementById('followupContainer');

            const count = container1.children.length;

            if (count >= 5) {
                alert("Maximum 5 follow-up entries allowed.");
                return;
            }

        followupCount++;

        var container = document.getElementById("followupContainer");
        var row = document.createElement("div");
        row.className = "followup-row-item";

        row.innerHTML =
            '<input id="txtfollowDate' + followupCount + '" class="form-control input-sm follow-date-input followup-date" ' +
            'onfocus="DoFocus(this);" onblur="DoBlur(this);" placeholder="DD/MM/YYYY" />' +

            '<input id="txtcomment' + followupCount + '" class="form-control input-sm follow-remark-input" ' +
            'placeholder="Remark" />' +

            '<button type="button" class="followup-remove-btn" onclick="removeFollowupRow(this)">-</button>';

        container.appendChild(row);
        }

    function removeFollowupRow(btn) {
        var container = document.getElementById("followupContainer");

        if (container.getElementsByClassName("followup-row-item").length <= 1) {
            alert("At least 1 follow-up row is required.");
            return;
        }

        btn.parentNode.remove();
        followupCount--;
    }
    </script>

    <input type="hidden" id="HiddenCode" enableviewstate="true" />
    <input type="hidden" id="Hiddengender" enableviewstate="true" />
    <input type="hidden" id="hdnAadhar" />
    <input type="hidden" id="hdnAadharUrl" />
    <input type="hidden" id="hdnAddressProofUrl" />
    <input type="hidden" id="hdnBirthCertificateUrl" />
    <input type="hidden" id="hdnLastMarkSheetUrl" />
    <input type="hidden" id="hdnUndertakingUrl" />
    <input type="hidden" id="hdnAdmissionStatus" />
    <input type="hidden" id="hdnTeacherID" />


    <div id="breadcrumb">
    </div>

    <div class="header" style="padding-left:0px;color: FloralWhite; display:none">
        <center>
            <input type="radio" value="1" id="rbtnew" class="inputRadio" onclick="OnRadioClick(this);" name="rbtnew" />&nbsp;&nbsp;ADD&nbsp;&nbsp;
            <input type="radio" value="2" id="rbtexisting" checked="checked" class="inputRadio" onclick="OnRadioClick(this);" name="rbtnew" />&nbsp;&nbsp;UPDATE
        </center>
    </div>
    &nbsp;&nbsp;&nbsp;
    <div class="header" style="padding-left:0px;color: FloralWhite;">
        <center>
            Follow-Up
        </center>
    </div>

    <div class="enquiry-wrapper">
    <div class="enquiry-left">
        <div class="form-wrap">
            <table width="100%" id="tbladdition" class="table table-bordered admission-table">
                <tr>
                    <td class="label-cell">Date:</td>
                    <td class="field-cell">
                        <input id="txtdate" class="form-control input-sm field-input"
                               onfocus="DoFocus(this);" onblur="DoBlur(this);"
                               placeholder="DD/MM/YYYY" onclick="return txtdate_onclick()" disabled="disabled" />
                        <input id="txtenquiry" class="form-control input-sm field-input"
                               style="display:none;" disabled="disabled" />
                    </td>

                    <td class="label-cell">Enquiry Ref From: <span class="req">*</span></td>
                    <td class="field-cell">
                        <select id="ddlEnqiryFrom" class="form-control input-sm field-input">
                            <option value="1">Walk In</option>
                            <option value="2">Call</option>
                            <option value="3">Website</option>
                            <option value="4">WhatsApp</option>
                        </select>
                    </td>
                </tr>

                <tr>
                    <td class="label-cell">Student Name: <span class="req">*</span></td>
                    <td class="field-cell">
                        <input id="txtstudentname" class="form-control input-sm field-input" />
                    </td>

                    <td class="label-cell">Surname: <span class="req">*</span></td>
                    <td class="field-cell">
                        <input id="txtsurname" class="form-control input-sm field-input" />
                    </td>
                </tr>

                <tr>
                    <td class="label-cell">Father Name: <span class="req">*</span></td>
                    <td class="field-cell">
                        <input id="txtFathername" class="form-control input-sm field-input" />
                    </td>

                    <td class="label-cell">Mother Name: <span class="req">*</span></td>
                    <td class="field-cell">
                        <input id="txtMothername" class="form-control input-sm field-input" />
                    </td>
                </tr>

                <tr>
                    <td class="label-cell">Date of Birth: <span class="req">*</span></td>
                    <td class="field-cell">
                        <input id="txtbirthdate" class="form-control input-sm field-input"
                               onfocus="DoFocus(this);" onblur="DoBlur(this);" placeholder="DD/MM/YYYY" />
                    </td>

                    <td class="label-cell">Admission in Class: <span class="req">*</span></td>
                    <td class="field-cell">
                        <select id="txtdestination" class="form-control input-sm field-input">
                            <option>Select</option>
                        </select>
                    </td>
                </tr>

                <tr style="display:none">
                    <td class="label-cell">Form Fee</td>
                    <td class="field-cell">
                        <input id="txtformfee" class="form-control input-sm field-input" disabled="disabled" />
                    </td>

                    <td class="label-cell">Form Number</td>
                    <td class="field-cell">
                        <input id="txtformnumber" class="form-control input-sm field-input"
                               onfocus="DoFocus(this);" onblur="DoBlur(this);"
                               onkeydown="fnNumericvalidation(this);" />
                    </td>
                </tr>

                <tr>
                    <td class="label-cell">Gender: <span class="req">*</span></td>
                    <td class="field-cell">
                        <div class="radio-row">
                            <label><input type="radio" value="1" id="rbtboy" checked="checked" class="inputRadio" onclick="OnCashRadioClick(this);" name="Chkcashcheque" /> Boy</label>
                            <label><input type="radio" value="2" id="rbtgirl" class="inputRadio" onclick="OnCashRadioClick(this);" name="Chkcashcheque" /> Girl</label>
                        </div>
                    </td>

                    <td class="label-cell">Age:</td>
                    <td class="field-cell">
                        <input id="txtage" class="form-control input-sm field-input" disabled="disabled" />
                    </td>
                </tr>

                <tr>
                    <td class="label-cell">Previous School Name:</td>
                    <td class="field-cell">
                        <%--<input id="txtschool" class="form-control input-sm field-input mb8" placeholder="Previous School Name" />--%>
                        <select id="txtschool" style="width:95.5%;" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm">
                                                 <option value="0">SELECT</option>
                              </select>
                        <div class="inline-row">
                            <select id="ddlschoolLocated" class="form-control input-sm school-half">
                                <option>Select Location</option>
                            </select>

                            <input id="txtschoolstate" class="form-control input-sm school-half" placeholder="State" />
                        </div>
                    </td>

                    <td class="label-cell">Father Occupation: <span class="req">*</span></td>
                    <td class="field-cell">
                        <%--<input id="txtOccupation" class="form-control input-sm field-input" onfocus="DoFocus(this);" onblur="DoBlur(this);" maxlength="50" value="" />--%>
                        <select id="txtOccupation" class="form-control input-sm field-input"> 
                            <option>Select</option>
                        </select>
                    </td>
                </tr>

                <tr>
                    <td class="label-cell">Student Aadhar No.: </td>
                    <td class="field-cell">
                        <input id="txtAadharNo" class="form-control input-sm field-input" />
                    </td>

                    <td class="label-cell">Contact No: <span class="req">*</span></td>
                    <td class="field-cell">
                        <input id="txtstudentMobileNumber" class="form-control input-sm field-input"
                               onfocus="DoFocus(this);" onblur="DoBlur(this);"
                               maxlength="10" onkeydown="fnNumericvalidation(this);" value="" />
                    </td>
                </tr>

                <tr>
                    <td class="label-cell">Address: <span class="req">*</span></td>
                    <td class="field-cell">
                        <input id="txtHounseFlatNo" class="form-control input-sm field-input mb8" placeholder="House / Flat No." />

                        <input id="txtaddress" class="form-control input-sm field-input address-wide mb8" placeholder="Address Line 1" />

                        <input id="txtaddress2" class="form-control input-sm field-input address-wide mb8" placeholder="Address Line 2" />

                        <div class="address-inline">
                            <input id="txtarea" class="form-control input-sm area-input" placeholder="Area" />
                            <input id="txtpincode" class="form-control input-sm pincode-input" placeholder="Pin Code" />
                        </div>
                    </td>

                    <td class="label-cell">Alternate Number:</td>
                    <td class="field-cell">
                        <input id="txtAlternateNo" class="form-control input-sm field-input"
                               onfocus="DoFocus(this);" onblur="DoBlur(this);"
                               maxlength="10" onkeydown="fnNumericvalidation(this);" value="" />
                    </td>
                </tr>

                <tr>
                    <td class="label-cell">Reference:</td>
                    <td class="field-cell">
                        <input id="txtreference" class="form-control input-sm field-input"
                               onfocus="DoFocus(this);" onblur="DoBlur(this);"
                               onclick="return txtdate_onclick()" />
                    </td>

                    <td class="label-cell">Email ID: <span class="req">*</span></td>
                    <td class="field-cell">
                        <input id="txtEmail" type="email" class="form-control input-sm field-input"
                               style="text-transform: lowercase;" onfocus="DoFocus(this);" onblur="validateEmail(this);"
                               maxlength="100" value="" />
                    </td>
                </tr>

                <tr>
                    <td class="label-cell">Feedback: <span class="req">*</span></td>
                    <td colspan="1" class="feedback-cell">
                        <div class="feedback-grid"> 
                            <label><input type="checkbox" id="chkFeeExplan" onclick="handlefeedback('fee')" /> Fee Explained</label>
                            <label><input type="checkbox" id="chkAgeCri" onclick="handlefeedback('age')" /> Age Criteria Explained</label>
                            <label><input type="checkbox" id="chkDocument" onclick="handlefeedback('doc')" /> Document Explained</label>
                            <label style="display:none;"><input type="checkbox" id="chkFollowup" onclick="handlefeedback('follow')" checked />Follow-Up Date</label>
                
                            <input id="txtteachername" class="form-control input-sm teacher-input"
                                   onfocus="DoFocus(this);" onblur="DoBlur(this);"
                                   placeholder="Teacher Name" />
                
                
                        </div>
                    </td>
                    <td colspan="2">
                                   <div class="followup-wrapper">
                                        <div class="followup-header">
                                            <button type="button" class="followup-add-btn" onclick="addFollowupRow()">+</button>
                                            <span class="followup-title">Follow-Up</span>
                                        </div>
                                    
                                        <div id="followupContainer">
                                            <div class="followup-row-item">
                                                <input id="txtfollowDate" class="form-control input-sm follow-date-input followup-date"
                                                       onfocus="DoFocus(this);" onblur="DoBlur(this);" placeholder="DD/MM/YYYY" />
                                    
                                                <input id="txtcomment" class="form-control input-sm follow-remark-input"
                                                       placeholder="Remark" />
                                    
                                                <button type="button" class="followup-remove-btn" onclick="removeFollowupRow(this)">-</button>
                                            </div>
                                        </div>
                                    </div>
                    </td>
                </tr>

                <tr>
                    <td class="status-cell" colspan="2">
                        Admission Confirm:
                        <input type="checkbox" id="chkAdmisionConfirm" onclick="handleAdmissionStatus('confirm')" />
                    </td>
                    <td class="status-cell" colspan="2">
                        Admission Reject:
                        <input type="checkbox" id="chkAdmisionReject" onclick="handleAdmissionStatus('reject')" />
                    </td>
                </tr>

                <tr id="RemarkTR" style="display:none;">
                    <td class="label-cell">Remark: <span class="req">*</span></td>
                    <td colspan="3" class="field-cell-full">
                        <input id="txtremark" class="form-control input-sm full-input"
                               onfocus="DoFocus(this);" onblur="DoBlur(this);" value="" />
                    </td>
                </tr>

                <tr class="upload-row">
                    <td colspan="4">
                        <div class="upload-links">
                            <span class="upload-title">Upload Document's :-</span>

                            <a id="lnkAadhar" class="doc-link" onclick="document.getElementById('fileAadhar').click()">Aadhar Card</a>
                            <input type="file" id="fileAadhar" style="display:none" onchange="fnImagesave(this,'Aadhar')">

                            <a id="lnkAddressProof" class="doc-link" onclick="document.getElementById('fileAddress').click()">Address Proof</a>
                            <input type="file" id="fileAddress" style="display:none" onchange="fnImagesave(this,'AddressProof')">

                            <a id="lnkBirthCertificate" class="doc-link" onclick="document.getElementById('fileBirth').click()">LC/TC/Birth Certificate</a>
                            <input type="file" id="fileBirth" style="display:none" onchange="fnImagesave(this,'BirthCertificate')">

                            <a id="lnkLastMarkSheet" class="doc-link" onclick="document.getElementById('fileMarksheet').click()">Last School Mark Sheet</a>
                            <input type="file" id="fileMarksheet" style="display:none" onchange="fnImagesave(this,'Marksheet')">

                            <a id="lnkUndertaking" class="doc-link" onclick="document.getElementById('fileUndertaking').click()">Undertaking</a>
                            <input type="file" id="fileUndertaking" style="display:none" onchange="fnImagesave(this,'Undertaking')">
                        </div>
                    </td>
                </tr>

                <tr>
                    <td colspan="4" class="action-cell">
                        <input class="btn btn-primary" id="btnsubmit" value="Submit" type="button" onclick="fninsert();" />
                        <input class="btn btn-primary" id="btnclear" value="Clear" type="button" onclick="location.reload();" />
                        <input class="btn btn-primary" id="Button2" value="Receipt" type="button" onclick="GetReceipt();" style="display:none" />
                        <input class="btn btn-success" id="Button1" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />
                    </td>
                </tr>
                <tr>
                    <td colspan="4" class="action-cell">
                        <input class="btn btn-primary" id="btnSendlink" value="📧 Send Link on Email" type="button" onclick="sendAdmissionLinkOnEmail();" style="background-color: #3a8986; font-size: larger; width: 200px;"  disabled/>
                        <input class="fa fa-whatsapp btn btn-success" id="btnSendWhatsapp" value=" &#xf232; Send Link on Whatsapp" type="button" onclick="sendAdmissionLinkOnWhatsapp();" style="font-size: 18px; background-color: green !important;" disabled/>
                        <input class="btn btn-primary" id="btnOpenOA" value="📝 Open Online Admission Form" type="button" onclick="openOnlineAdmissionForm();" style="background-color: #337ab7; font-size: larger; width: 270px;" />
                        <input class="btn btn-primary" id="btnTakeAdmission" value="✍️ Take Admission" type="button" onclick="TakeAdmissionWithExistingData();" style="background-color:#003368;font-size: larger;width: 200px;" />
                    </td>
                </tr>

                <tr style="display:none">
                    <td colspan="4" class="note-row">
                        Note*: <span>Only Online Admission Form Link will be sent on Student Email after clicking on "Send Link on Email".</span>
                    </td>
                </tr>

                <tr style="display:none">
                    <td></td>
                    <td align="right">
                        <input type="checkbox" name="confirm" id="txtadmissionconfirm" value="on" style="zoom:1.5" />
                    </td>
                    <td>Admission Confirmation</td>
                </tr>
            </table>
        </div>
    </div>

    <div class="document-preview-panel" id="imageview">
        <div class="doc-preview-item">
            <span class="doc-preview-title">Aadhar Card</span>
            <div class="doc-preview-box">
                <img id="imgAadharPreview" alt="Aadhar Card Preview" onclick="openImageModal(this.src)" />
                <span id="phAadhar" class="doc-preview-placeholder">Pending</span>
            </div>
        </div>

        <div class="doc-preview-item">
            <span class="doc-preview-title">Address Proof</span>
            <div class="doc-preview-box">
                <img id="imgAddressPreview" alt="Address Proof Preview" onclick="openImageModal(this.src)" />
                <span id="phAddress" class="doc-preview-placeholder">Pending</span>
            </div>
        </div>

        <div class="doc-preview-item">
            <span class="doc-preview-title">LC/TC/Birth Certificate</span>
            <div class="doc-preview-box">
                <img id="imgBirthPreview" alt="Birth Certificate Preview" onclick="openImageModal(this.src)" />
                <span id="phBirth" class="doc-preview-placeholder">Pending</span>
            </div>
        </div>

        <div class="doc-preview-item">
            <span class="doc-preview-title">Last School Mark Sheet</span>
            <div class="doc-preview-box">
                <img id="imgMarksheetPreview" alt="Last School Mark Sheet Preview" onclick="openImageModal(this.src)" />
                <span id="phMarksheet" class="doc-preview-placeholder">Pending</span>
            </div>
        </div>

        <div class="doc-preview-item">
            <span class="doc-preview-title">Undertakin</span>
            <div class="doc-preview-box">
                <img id="imgUndertaking" alt="Undertakin" onclick="openImageModal(this.src)" />
                <span id="phUndertaking" class="doc-preview-placeholder">Pending</span>
            </div>
        </div>
    </div>
</div>

<div class="image-modal-overlay" id="imageModal">
    <span class="image-modal-close" onclick="closeImageModal()">&times;</span>
    <img class="image-modal-content" id="modalImage" />
</div>

<style>
.enquiry-wrapper{
    display:flex;
    gap:20px;
    align-items:flex-start;
    width:100%;
}

.enquiry-left{
    flex:1;
    min-width:0;
}

.form-wrap{
    width:100%;
    margin:0 auto;
    background:#fff;
    padding:18px;
    border:1px solid #ddd;
    border-radius:8px;
    box-shadow:0 2px 8px rgba(0,0,0,.08);
}

.admission-table{
    width:100%;
    table-layout:fixed;
    margin-bottom:0;
    background:#fff;
}

.admission-table td{
    vertical-align:middle !important;
    padding:10px !important;
    border-color:#d9d9d9 !important;
}

.label-cell{
    width:25%;
    text-align:right;
    font-weight:600;
    background:#f9f9f9;
    white-space:nowrap;
}

.field-cell{
    width:25%;
}

.field-cell-full{
    padding:10px !important;
}

.field-input{
    width:100% !important;
    max-width:220px;
}

.full-input{
    width:100% !important;
}

.address-wide{
    width:100% !important;
    max-width:100% !important;
}

.inline-row{
    display:flex;
    align-items:center;
    gap:8px;
    flex-wrap:nowrap;
}

.school-half{
    width:50% !important;
    max-width:none !important;
}

.address-inline{
    display:flex;
    gap:8px;
    align-items:center;
}

.area-input{
    flex:1;
    min-width:0;
}

.pincode-input{
    width:110px !important;
    max-width:110px !important;
}

.radio-row{
    display:flex;
    gap:18px;
    align-items:center;
    flex-wrap:wrap;
}

.radio-row label{
    margin:0;
    font-weight:normal;
}

.feedback-cell{
    padding:12px !important;
}

.feedback-grid{
    display:flex;
    flex-direction:column;
    gap:8px;
    align-items:flex-start;
}

.feedback-grid label{
    margin:0;
    font-weight:normal;
}

.followup-row{
    display:flex;
    align-items:center;
    gap:10px;
    flex-wrap:wrap;
}

.follow-date{
    width:130px !important;
}

.teacher-input{
    width:60% !important;
}

.remark-box{
    width:280px !important;
    resize:vertical;
}

.status-cell{
    text-align:center;
    font-weight:600;
    background:#fcfcfc;
}

.upload-row td{
    background:#fafafa;
    text-align:center;
}

.upload-links{
    display:flex;
    flex-wrap:wrap;
    justify-content:center;
    align-items:center;
    gap:12px;
}

.upload-title{
    font-weight:600;
    margin-right:8px;
}

.doc-link{
    color:#1b61d1;
    cursor:pointer;
    text-decoration:none;
    font-weight:600;
}

.doc-link:hover{
    text-decoration:underline;
}

.action-cell{
    text-align:center;
    background:#fafafa;
    padding-top:15px !important;
}

.action-cell .btn{
    margin:4px;
    min-width:120px;
}

.note-row{
    text-align:left;
    background:#fffdf2;
    color:#7a4f00;
    font-weight:600;
}

.note-row span{
    font-weight:normal;
    color:#8a5d10;
}

.req{
    color:red;
}

.mb8{
    margin-bottom:8px;
}

.document-preview-panel{
    width:280px;
    min-width:280px;
    background:#fff;
    border:1px solid #ddd;
    border-radius:8px;
    box-shadow:0 2px 8px rgba(0,0,0,.08);
    padding:15px;
}

.doc-preview-item{
    margin-bottom:15px;
}

.doc-preview-item:last-child{
    margin-bottom:0;
}

.doc-preview-title{
    display:block;
    font-weight:600;
    margin-bottom:6px;
    color:#333;
}

.doc-preview-box{
    height:140px;
    border:1px dashed #bbb;
    border-radius:6px;
    background:#fafafa;
    display:flex;
    align-items:center;
    justify-content:center;
    overflow:hidden;
    position:relative;
}

.doc-preview-box img{
    width:100%;
    height:100%;
    object-fit:cover;
    display:none;
    cursor:pointer;
}

.doc-preview-placeholder{
    color:#999;
    font-size:13px;
}

.image-modal-overlay{
    display:none;
    position:fixed;
    z-index:999999;
    left:0;
    top:0;
    width:100%;
    height:100%;
    background:rgba(0, 0, 0, 0.88);
    text-align:center;
}

.image-modal-content{
    position:absolute;
    top:50%;
    left:50%;
    transform:translate(-50%, -50%);
    max-width:95vw;
    max-height:95vh;
    width:auto;
    height:auto;
    border-radius:10px;
    box-shadow:0 0 20px rgba(255,255,255,0.20);
    object-fit:contain;
    cursor:pointer;
}

.image-modal-close{
    position:absolute;
    top:10px;
    right:20px;
    color:#fff;
    font-size:42px;
    font-weight:bold;
    cursor:pointer;
    line-height:1;
}

@media (max-width: 1200px){
    .enquiry-wrapper{
        flex-direction:column;
    }

    .document-preview-panel{
        width:100%;
        min-width:100%;
    }
}

.followup-wrapper{
    width:98%;
    max-width:100%;
    margin-top:6px;
    border:1px solid #d9d9d9;
    border-radius:6px;
    padding:10px;
    background:#fcfcfc;
}

.followup-header{
    display:flex;
    align-items:center;
    gap:10px;
    margin-bottom:10px;
}

.followup-add-btn{
    width:28px;
    height:28px;
    border:none;
    background:#337ab7;
    color:#fff;
    font-size:20px;
    line-height:28px;
    text-align:center;
    border-radius:4px;
    cursor:pointer;
    font-weight:bold;
    padding:0;
}

.followup-add-btn:hover{
    background:#286090;
}

.followup-title{
    font-weight:600;
    color:#333;
}

.followup-row-item{
    display:flex;
    align-items:center;
    gap:8px;
    margin-bottom:8px;
}

.followup-row-item:last-child{
    margin-bottom:0;
}

.follow-date-input{
    width:130px !important;
    max-width:130px !important;
}

.follow-remark-input{
    width:80% !important;
    max-width:90% !important;
}
.followup-remove-btn{
    width:28px;
    height:28px;
    border:none;
    background:#d9534f;
    color:#fff;
    font-size:18px;
    line-height:28px;
    text-align:center;
    border-radius:4px;
    cursor:pointer;
    font-weight:bold;
    padding:0;
}

.followup-remove-btn:hover{
    background:#c9302c;
}
</style>

<script>
    function openImageModal(src) {
        if (!src) return;
        document.getElementById("modalImage").src = src;
        document.getElementById("imageModal").style.display = "block";
    }

    function closeImageModal() {
        document.getElementById("imageModal").style.display = "none";
        document.getElementById("modalImage").src = "";
    }
</script>

    <table style="width: 90%;" class="table table-bordered" id="tableUpdation" align="center" border="0">
        <thead>
            <tr style="color:Blue">
                <td>Sr.No</td>
                <td>Enq ID</td>
                <td>Date</td>
                <td>Student Name</td>
                <td>Gender</td>
                <td>Class</td>
                <td>DOB</td>
                <td>Previous School</td>
                <td>Age</td>
                <td>Parent Name</td>
                <td>Contact</td>
                <td>Aria</td>
                <%--<td>Aadhar</td>--%>
                <%--<td>Occupation</td>--%>
                <td>Feedback</td>
                <td>Status</td>
                <td>Action</td>
            </tr>
        </thead>
        <tbody></tbody>
    </table>

    <div id="imageModalOverlay" class="image-modal-overlay" onclick="closeImageModal(event)">
    <span class="image-modal-close" onclick="closeImageModal(event)">&times;</span>
    <img id="modalPreviewImage" class="image-modal-content" alt="Large Preview" />
</div>

</asp:Content>