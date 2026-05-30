<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="EnquiryRegistration.aspx.cs" Inherits="ENQUIRY_EnquiryRegistration" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <script type="text/javascript" language="javascript">
        $(document).ready(function () {
            debugger;
            $('#tableUpdation').hide();
            //fndestination();
            Occupation();
            Location();
            FntblSchoolName();
            $("#txtdate")[0].value = fngetDate();
            $("#txtdate").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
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

            // 2. Auto-format typed input — strips slashes, adds them back on the fly
            $("#txtbirthdate").on("input", function () {
                var val = $(this).val().replace(/\D/g, ""); // strip all non-digits
                var formatted = "";

                if (val.length >= 1) formatted = val.substring(0, 2);
                if (val.length >= 3) formatted += "/" + val.substring(2, 4);
                if (val.length >= 5) formatted += "/" + val.substring(4, 8);

                $(this).val(formatted);
            });

            // 3. On blur, validate and correct any partial/invalid dates
            $("#txtbirthdate").on("blur", function () {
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

            $('#txtbirthdate').on('change blur', function () {
                var obj = $(this);
                setTimeout(function () {
                    handleBirthDate();
                }, 100);
            });


            //function fnSelectClassbyDate(Date) {
            //    $.ajax({
            //        type: "POST",
            //        url: "EnquiryRegistration.aspx/getstandardbyDate",
            //        data: JSON.stringify({ Date: Date }),
            //        contentType: "application/json; charset=utf-8",
            //        dataType: "json",
            //        success: function (response) {

            //            console.log("Full Response:", response);
            //            console.log("response.d:", response.d);

            //            var ddl = $('#txtdestination');
            //            ddl.empty();

            //            if (response.d && response.d.length > 0) {

            //                $.each(response.d, function (i, item) {
            //                    ddl.append(
            //                        $('<option></option>')
            //                            .val(item.Classid)
            //                            .text(item.ClassFor)
            //                    );
            //                });

            //                ddl.val(response.d[0].SelectedClassId);

            //                console.log("Selected Value Set:", response.d[0].SelectedClassId);
            //                console.log("Final dropdown html:", ddl.html());
            //            }
            //            else {
            //                ddl.append($('<option></option>').val('').text('No Class Found'));
            //            }
            //        },
            //        error: function (xhr, status, error) {
            //            console.log("AJAX ERROR:", xhr.responseText);
            //            console.log("Status:", status);
            //            console.log("Error:", error);
            //        }
            //    });
            //}

            function fnSelectClassbyDate(Date) {
                $.ajax({
                    type: "POST",
                    url: "EnquiryRegistration.aspx/getstandardbyDate",
                    data: JSON.stringify({ Date: Date }),
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (response) {
                        var ddl = $('#txtdestination');
                        ddl.empty();

                        if (response.d && response.d.length > 0) {

                            var selectedClassId = response.d[0].SelectedClassId;
                            var selectedClass = response.d[0].SelectedClass;

                            if (selectedClassId == "") {
                                ddl.append(
                                    $('<option></option>')
                                        .val('')
                                        .text('Class Not Assign')
                                );
                            }

                            $.each(response.d, function (i, item) {
                                ddl.append(
                                    $('<option></option>')
                                        .val(item.Classid)
                                        .text(item.ClassFor)
                                );
                            });

                            if (selectedClassId != "") {
                                ddl.val(selectedClassId);
                            } else {
                                ddl.val('');
                            }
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
           
            $('.doc-link').click(function () {
                $(this).addClass('doc-uploaded');
            });

            document.getElementById("txtAadharNo").addEventListener("input", function (e) {
                let value = this.value.replace(/\D/g, ''); // sirf numbers allow

                // max 12 digits (Aadhar limit)
                value = value.substring(0, 12);

                // har 4 digit ke baad space
                let formatted = value.replace(/(.{4})/g, '$1 ').trim();

                this.value = formatted;
            });
        });

        function OnRadioClick(radio) {
            debugger;
            $('#HiddenCode')[0].value = "";
            if (radio.value == "2") {
                $('#rbtexisting').attr('checked', 'checked');
                $('#rbtnew').prop('checked', null);
                $('#tbladdition').hide();
                $('#tableUpdation').show();
                $('#btnsubmit')[0].value = "Update";
                fnGetExistingdetails("0");
            }
            else {
                $('#btnsubmit')[0].value = "Submit";
                $('#rbtnew').attr('checked', 'checked');
                $('#rbtexisting').prop('checked', null);
                $('#tbladdition').show();
                $('#tableUpdation').hide();
            }
        }

        function fngetStandardcode() {
            debugger;
            $.ajax({
                type: "post",
                url: "EnquiryRegistration.aspx/getstandard",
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
                url: "EnquiryRegistration.aspx/DisplayOccupation",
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
                url: "EnquiryRegistration.aspx/GetLocation",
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

        function fninsert() {
            debugger;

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

            if ($('#txtHounseFlatNo').val() == "" && $('#txtaddress').val() == "" && $('#txtarea').val() == "" && $('#txtpincode').val() == "" ) {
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

            var gender = $('input[name=Chkcashcheque]:checked').val() || "1";

            var confirm = "0";
            if ($('input[name=confirm]:checked').val() == "on") {
                confirm = "1";
            }

            var ListDetails = [
                $('#txtdate').val(),                     // 0
                $('#txtstudentname').val(),              // 1
                $('#txtFathername').val(),               // 2
                $('#txtsurname').val(),                  // 3
                $('#txtMothername').val(),               // 4
                $('#txtbirthdate').val(),                // 5
                $('#txtdestination option:selected').text(), // 6
                gender,                                  // 7
                $('#txtage').val(),                      // 8
                //$('#txtschool').val(),                   
                $('#txtschool option:selected').text(),  // 9
                $('#txtOccupation').val(),               // 10
                $('#txtAadharNo').val(),                 //11
                $('#txtstudentMobileNumber').val(),      // 12
                $('#txtaddress').val().toUpperCase(),                  // 13
                $('#txtAlternateNo').val(),              // 14
                $('#txtreference').val(),                // 15
                $('#txtcomment').val(),                  // 16
                $('#txtformfee').val(),                  // 17
                $('#txtformnumber').val(),               // 18
                $('#ddlEnqiryFrom').val(),               // 19
                confirm,                                 // 20
                $('#txtenquiry').val(),                  // 21
                $("#hdnAadharUrl").val(),                // 22
                $("#hdnAddressProofUrl").val(),          // 23
                $("#hdnBirthCertificateUrl").val(),      // 24
                $("#hdnLastMarkSheetUrl").val(),         // 25
                $("#txtEmail").val(),                    // 26

                $('#ddlschoolLocated option:selected').text(),//27
                $('#txtschoolstate').val(),             //28
                $('#txtHounseFlatNo').val().toUpperCase(),//29
                $('#txtaddress2').val().toUpperCase(),    //30
                $('#txtarea').val().toUpperCase(),        //31
                $('#txtpincode').val(),                 //32
                $('#hdnUndertakingUrl').val(),          //33
                $('#txtdestination').val()              //34
            ];

            var jsonText = JSON.stringify({ ilist: ListDetails });

            $.ajax({
                type: "POST",
                url: "EnquiryRegistration.aspx/InsertEnquiryData",
                data: jsonText,
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    if (msg.d == "-2") {
                        jAlert('Duplicate Record Found: A student with this name and contact number already exists.', 'Information Message');
                    } else if (msg.d != null && msg.d.indexOf("error") != -1) {
                        jAlert('An error occurred while saving: ' + msg.d, 'Error Message');
                    } else if (msg.d == "" || msg.d == null) {
                        jAlert('An unknown error occurred while saving the enquiry details.', 'Error Message');
                    } else {
                        jAlert(
                            'Enquiry Details Inserted Successfully <br>' +
                            'Enquiry ID is "' + msg.d + '"',
                            'Information Message',
                            function () {
                                window.location.reload();
                            }
                        );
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
                url: "EnquiryRegistration.aspx/getformfee",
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

        //function fndestination() {
        //    $.ajax({
        //        type: "post",
        //        url: "EnquiryRegistration.aspx/getdestionation",
        //        data: "",
        //        contentType: "application/json; charset=utf-8",
        //        dataType: "json",
        //        success: function (msg) {
        //            $('#txtdestination').empty();
        //            $('#txtdestination').append("<option value='0'>--Select--</option>");
        //            $.each(JSON.parse(msg.d), function (index, obj) {
        //                $('#txtdestination').append("<option value='" + obj.ID + "'>" + obj.Class_Name + "</option>");
        //            });
        //        },
        //        error: function () { }
        //    });
        //}

        function Update(Enqid) {
            debugger;
            $.ajax({
                type: "POST",
                url: "EnquiryRegistration.aspx/GetExistingExpencesDetailsUpdate",
                data: "{Enq_Id:'" + Enqid + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    if (msg.d != "" && msg.d != null) {
                        if (msg.d.length > 0) {
                            $('#tbladdition').show();
                            $('#autocompleteTable').hide();
                            $('#tableUpdation').hide();
                            AssignvalueTextBoxes(msg.d[0]);
                        }
                    }
                    else
                        jAlert('Record not found', 'Information Message', function (r) {
                            $('#txtstudentname').focus();
                        });
                },
                error: function () {
                    jAlert('Loading Error', 'Error Message', function (r) { $('#txtstudentname').focus(); });
                }
            });
        }

        function AssignvalueTextBoxes(item) {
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
            $('#txtdestination').empty();
            $('#txtdestination').append("<option value='" + item.ClassFor + "'>" + item.Stdand + "</option>");
            $('#txtbirthdate')[0].value = item.StuDob;
            $('#txtschool')[0].value = item.StuSchool;
            $('#txtage')[0].value = item.StuAge;
            //$('#txtOccupation')[0].value = item.StuOccupation;
            $('#txtOccupation').empty();
            $("#txtOccupation").append('<option value="' + item.StuOccupation + '">' + item.StuOccupation + '</option>');
            $('#txtAadharNo')[0].value = item.StuAadharNo;
            $('#txtstudentMobileNumber')[0].value = item.ContactNo;
            $('#txtaddress')[0].value = item.StuAddress;
            $('#txtAlternateNo')[0].value = item.MotherMobile;
            $('#txtreference')[0].value = item.Reference;
            $('#txtcomment')[0].value = item.StuComment;
            $('#txtformnumber')[0].value = item.FormNumber;

            // Store existing Document filenames
            $('#hdnAadharUrl').val(item.Addharcard_Proof || "");
            $('#hdnAddressProofUrl').val(item.Stu_AddressProof || "");
            $('#hdnBirthCertificateUrl').val(item.Stu_BirthCertificate || "");
            $('#hdnLastMarkSheetUrl').val(item.Stu_LastScoolMarkSheet || "");
            $('#hdnUndertakingUrl').val(item.Unifomrsize || "");

            // Reset visual indicators
            $('.doc-link').removeClass('doc-uploaded');
            if (item.Addharcard_Proof) $('#lnkAadhar').addClass('doc-uploaded');
            if (item.Stu_AddressProof) $('#lnkAddressProof').addClass('doc-uploaded');
            if (item.Stu_BirthCertificate) $('#lnkBirthCertificate').addClass('doc-uploaded');
            if (item.Stu_LastScoolMarkSheet) $('#lnkLastMarkSheet').addClass('doc-uploaded');
            if (item.Unifomrsize) $('#lnkUndertaking').addClass('doc-uploaded');

            $("#txtEmail")[0].value = item.Email;
            $('#ddlschoolLocated').empty();
            $('#ddlschoolLocated').append("<option value='" + item.Location_Name + "'>" + item.Location_Name + "</option>");
            $('#txtschoolstate')[0].value = item.state;
            $('#txtHounseFlatNo')[0].value = item.HandicapId;
            $('#txtaddress2')[0].value = item.Stu_Address2;
            $('#txtarea')[0].value = item.Answer;
            $('#txtpincode')[0].value = item.Pincode;
        }

        function fnGetExistingdetails(Enqid) {
            debugger;
            $.ajax({
                type: "POST",
                data: "{ID: '" + Enqid + "'}",
                url: "EnquiryRegistration.aspx/DisplayFeesRegistration",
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

                    // Add all your table columns here exactly as original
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
                    tds += "<td>" + msg.d[z].Answer.toUpperCase() + "</td>";
                    tds += "<td>" + msg.d[z].StuAadharNo + "</td>";
                    tds += "<td>" + (msg.d[z].StuOccupation || "").toUpperCase() + "</td>";
                    tds += "<td>" + msg.d[z].StuComment.toUpperCase() + "</td>";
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
                url: "EnquiryRegistration.aspx/viewfile",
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
                url: "enquiryregistration.aspx",
                type: "POST",
                data: formData,
                contentType: false,
                processData: false,
                dataType: "json",

                success: function (res) {
                    debugger;

                    if (res.msg === "Success") {
                        var driveId = res.url.split("/d/")[1].split("/")[0];
                        var imageUrl = "https://drive.google.com/thumbnail?id=" + driveId;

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
    </style>

    <input type="hidden" id="HiddenCode" enableviewstate="true" />
    <input type="hidden" id="Hiddengender" enableviewstate="true"/>   
    <input type="hidden" id="hdnAadhar" />
<input type="hidden" id="hdnAadharUrl" />
<input type="hidden" id="hdnAddressProofUrl" />
<input type="hidden" id="hdnBirthCertificateUrl" />
<input type="hidden" id="hdnLastMarkSheetUrl" />
<input type="hidden" id="hdnUndertakingUrl" />


    <div id="breadcrumb">
        <!-- Your original breadcrumb design -->
    </div>

    <div class="header" style=" padding-left:0px;color: FloralWhite; display:none">
        <center>
            <input type="radio" value="1" id="rbtnew" checked="checked" class="inputRadio" onclick="OnRadioClick(this);" name="rbtnew" />&nbsp;&nbsp;ADD&nbsp;&nbsp;
            <input type="radio" value="2" id="rbtexisting" class="inputRadio" onclick="OnRadioClick(this);" name="rbtnew" />&nbsp;&nbsp;UPDATE
        </center>
    </div>&nbsp;&nbsp;&nbsp;

    <div class="header" style=" padding-left:0px;color: FloralWhite;">
        <center>
            New Enquiry Registar
        </center>
    </div>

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

            <td class="label-cell">Father Name: <span class="req">*</span></td>
            <td class="field-cell">
                <input id="txtFathername" class="form-control input-sm field-input" />
            </td>
        </tr>

        <tr>
            <td class="label-cell">Surname: <span class="req">*</span></td>
            <td class="field-cell">
                <input id="txtsurname" class="form-control input-sm field-input" />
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

        <tr>
            <td class="label-cell">Gender: <span class="req">*</span></td>
            <td class="field-cell">
                <div class="radio-row">
                    <label><input type="radio" value="1" id="rbtboy" checked="checked" onclick="OnCashRadioClick(this);" name="Chkcashcheque" /> Boy</label>
                    <label><input type="radio" value="2" id="rbtgirl" onclick="OnCashRadioClick(this);" name="Chkcashcheque" /> Girl</label>
                </div>
            </td>

            <td class="label-cell">Age:</td>
            <td class="field-cell">
                <input id="txtage" class="form-control input-sm field-input" disabled="disabled" />
            </td>
        </tr>

        <tr>
            <td class="label-cell">Previous School Name:  <br /><br />  <span>Located :</span> </td>
            <td class="field-cell">
                    <%--<input id="txtschool" class="form-control input-sm field-input" />--%>
                 <select id="txtschool" style="width:95.5%;" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm">
                                                 <option value="0">SELECT</option>
                              </select>
                <div class="inline-row">
                   
                    <select id="ddlschoolLocated" class="form-control input-sm field-input">
                        <option>Select</option>
                    </select>

                    <input id="txtschoolstate" class="form-control input-sm field-input mt8" placeholder="State"/>
                </div>
                
            </td>

            <td class="label-cell">Father Occupation: <span class="req">*</span></td>
            <td class="field-cell">
                <%--<input id="txtOccupation" class="form-control input-sm field-input" onfocus="DoFocus(this);" onblur="DoBlur(this);" maxlength="50" />--%>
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
                       maxlength="10" onkeydown="fnNumericvalidation(this);" />
            </td>
        </tr>

        <tr>
    <td class="label-cell">
        Address <span class="req">*</span>
    </td>
    <td class="field-cell">
        <input id="txtHounseFlatNo" class="form-control input-sm field-input mb8" placeholder="House / Flat No." />

        <input id="txtaddress" class="form-control input-sm field-input mb8" placeholder="Address Line 1" />

        <input id="txtaddress2" class="form-control input-sm field-input mb8" placeholder="Address Line 2" />

        <div class="address-inline">
            <input id="txtarea" class="form-control input-sm" placeholder="Area" />
            <input id="txtpincode" class="form-control input-sm" placeholder="Pin Code" maxlength="6"/>
        </div>

        
    </td>

    <td class="label-cell">Alternate Number:</td>
    <td class="field-cell">
        <input id="txtAlternateNo" class="form-control input-sm field-input"
               maxlength="10" onkeydown="fnNumericvalidation(this);" />
    </td>
</tr>

        <tr>
            <td class="label-cell">Reference:</td>
            <td class="field-cell">
                <input id="txtreference" class="form-control input-sm field-input" />
            </td>

            <td class="label-cell">Email ID: <span class="req">*</span></td>
            <td class="field-cell">
                <input id="txtEmail" type="email" class="form-control input-sm field-input"
                       style="text-transform: lowercase;" maxlength="100" />
            </td>
        </tr>
        
        <tr style="text-align:center;">
    <td colspan="4">
        Upload Document's:-

        <a id="lnkAadhar" class="doc-link"
           onclick="document.getElementById('fileAadhar').click()">Aadhar Card</a>
        <input type="file" id="fileAadhar" style="display:none"
               onchange="fnImagesave(this,'Aadhar')"> &ensp;

        <a id="lnkAddressProof" class="doc-link"
           onclick="document.getElementById('fileAddress').click()">Address Proof</a>
        <input type="file" id="fileAddress" style="display:none"
               onchange="fnImagesave(this,'AddressProof')"> &ensp;

        <a id="lnkBirthCertificate" class="doc-link"
           onclick="document.getElementById('fileBirth').click()">LC/TC/Birth Certificate</a>
        <input type="file" id="fileBirth" style="display:none"
               onchange="fnImagesave(this,'BirthCertificate')"> &ensp;

        <a id="lnkLastMarkSheet" class="doc-link"
           onclick="document.getElementById('fileMarksheet').click()">Last School Mark Sheet</a>
        <input type="file" id="fileMarksheet" style="display:none"
               onchange="fnImagesave(this,'Marksheet')"> &ensp;

        <a id="lnkUndertaking" class="doc-link"
           onclick="document.getElementById('fileUndertaking').click()">Undertaking</a>
        <input type="file" id="fileUndertaking" style="display:none"
               onchange="fnImagesave(this,'Undertaking')"> &ensp;
    </td>
</tr>

        <tr style="text-align:center;">
            <td colspan="4" class="action-cell">
                <input class="btn btn-primary" id="btnsubmit" value="Submit" type="button" onclick="fninsert();" />
                <input class="btn btn-primary" id="btnclear" value="Clear" type="button" onclick="location.reload();" />
                <input class="btn btn-primary" id="Button2" value="Receipt" type="button" onclick="GetReceipt();" style="display:none" />
                <input class="btn btn-success" id="Button1" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />
            </td>
        </tr>
    </table>
</div>

<style>
    .form-wrap{
    width:95%;
    margin:20px auto;
    background:#fff;
    padding:20px;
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

.field-input{
    width:100% !important;
    max-width:220px;
}

.inline-row{
    display:flex;
    align-items:center;
    gap:8px;
    flex-wrap:nowrap;
}

.inline-row .field-input{
    width:calc(50% - 4px) !important;
    max-width:none;
}

.inline-text{
    white-space:nowrap;
    font-weight:600;
}

.textarea-input{
    resize:vertical;
    max-width:220px;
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

.mt8{
    margin-top:8px;
}

.req{
    color:red;
}

.action-cell{
    padding-top:15px;
    background:#fafafa;
}

.action-cell .btn{
    margin:3px 4px;
    min-width:95px;
}

.mb8{
    margin-bottom:4px;
}

.address-inline,.State{
    display:flex;
    gap:8px;
    align-items:center;
}

.address-inline input{
    width:50% !important;
}

#txtpincode{
    max-width:110px;
}

#txtarea{
    flex:1;
}

#txtaddress,#txtaddress2{
    width:100% !important;
    max-width:100% !important
}

</style>

    <table style="width: 100%;" class="table table-bordered" id="tableUpdation" align="center" border="0">
        <thead>
            <tr style="color:Blue">
                <td>Sr.No</td>
                <td>Enq ID</td>
                <td>Date</td>
                <td>Student Name</td>
                <td>Gender</td>
                <td>Class</td>
                <td>DOB</td>
                <td>School</td>
                <td>Age</td>
                <td>Parent Name</td>
                <td>Contact</td>
                <td>Address</td>
                <td>Aadhar</td>
                <td>Occupation</td>
                <td>Comment</td>
                <td>Action</td>
            </tr>
        </thead>
        <tbody></tbody>
    </table>
</asp:Content>