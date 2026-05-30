<%@ Page Language="C#" AutoEventWireup="true" CodeFile="OnlineEnquiry.aspx.cs" Inherits="Enquiry_OnlineEnquiry" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Online Enquiry Form</title>
    <meta charset="UTF-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <meta http-equiv="X-UA-Compatible" content="ie=edge" />
    <link rel="stylesheet" href="style.css" />

    <link rel="stylesheet" href="https://code.jquery.com/ui/1.13.2/themes/base/jquery-ui.css" />

    <script src="https://code.jquery.com/jquery-3.7.1.min.js"></script>
    <script src="https://code.jquery.com/ui/1.13.2/jquery-ui.min.js"></script>
    <script src="https://cdnjs.cloudflare.com/ajax/libs/jquery.mask/1.14.16/jquery.mask.min.js"></script>
    <link rel="stylesheet" href="https://code.jquery.com/ui/1.13.2/themes/base/jquery-ui.css" />
</head>
<body>
    <script type="text/javascript">
        $(document).ready(function ()
        {
            Occupation();
            Location();
            FntblSchoolName();

            $('#txtstudentname').focus();

            var today = new Date();
            var dd = String(today.getDate()).padStart(2, '0');
            var mm = String(today.getMonth() + 1).padStart(2, '0');
            var yyyy = today.getFullYear();
            $('#txtdate').val(dd + '/' + mm + '/' + yyyy);

            $('#txtdate').datepicker({
                dateFormat: 'dd/mm/yy',
                changeMonth: true,
                changeYear: true
            });

            $('#txtbirthdate').datepicker({
                dateFormat: 'dd/mm/yy',
                changeMonth: true,
                changeYear: true,
                yearRange: '2000:2035',
                onSelect: function (dateText) {
                    handleBirthDate();
                }
            });

            $('#txtbirthdate').mask('00/00/0000');
            $('#txtdate').mask('00/00/0000');

            $('#txtbirthdate').on('keyup blur change', function () {
                handleBirthDate();
            });

            $('#txtstudentMobileNumber, #txtAlternateNo').on('input', function () {
                this.value = this.value.replace(/\D/g, '').substring(0, 10);
            });

            $('#txtpincode').on('input', function () {
                this.value = this.value.replace(/\D/g, '').substring(0, 6);
            });

            $('#txtAadharNo').on('input', function () {
                var value = $(this).val().replace(/\D/g, '').substring(0, 12);
                var formatted = value.replace(/(\d{4})(?=\d)/g, '$1 ').trim();
                $(this).val(formatted);
            });

            $('.doc-link').on('click', function () {
                $(this).addClass('doc-uploaded');
            });
        });

        function handleBirthDate() {
            var dob = $('#txtbirthdate').val().trim();

            if (dob === '' || dob.length !== 10) {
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
            var age = today.getFullYear() - y;
            var monthDiff = today.getMonth() - m;

            if (monthDiff < 0 || (monthDiff === 0 && today.getDate() < d)) {
                age--;
            }

            $('#txtage').val(age);

            fnSelectClassbyDate(dob);
        }

        function fnSelectClassbyDate(dateValue) {
            $.ajax({
                type: 'POST',
                url: 'OnlineEnquiry.aspx/getstandardbyDate',
                data: JSON.stringify({ Date: dateValue }),
                contentType: 'application/json; charset=utf-8',
                dataType: 'json',
                success: function (response) {
                    var ddl = $('#txtdestination');
                    ddl.empty();

                    if (response.d && response.d.length > 0) {
                        $.each(response.d, function (i, item) {
                            ddl.append($('<option></option>').val(item.Classid).text(item.ClassFor));
                        });

                        if (response.d[0].SelectedClassId !== '') {
                            ddl.val(response.d[0].SelectedClassId);
                        }
                    } else {
                        ddl.append($('<option></option>').val('').text('No Class Found'));
                    }
                },
                error: function (xhr) {
                    console.log('Standard fetch error:', xhr.responseText);
                }
            });
        }

        function Occupation() {
            $.ajax({
                type: 'POST',
                url: 'OnlineEnquiry.aspx/DisplayOccupation',
                data: '{}',
                contentType: 'application/json; charset=utf-8',
                dataType: 'json',
                success: function (msg) {
                    $('#txtOccupation').empty().append('<option value="">Select</option>');
                    var data = JSON.parse(msg.d);
                    $.each(data, function (index, obj) {
                        $('#txtOccupation').append('<option value="' + obj.Service + '">' + obj.Service + '</option>');
                    });
                },
                error: function (xhr) {
                    console.log('Occupation error:', xhr.responseText);
                }
            });
        }

        function Location() {
            $.ajax({
                type: 'POST',
                url: 'OnlineEnquiry.aspx/GetLocation',
                data: '{}',
                contentType: 'application/json; charset=utf-8',
                dataType: 'json',
                success: function (msg) {
                    $('#ddlschoolLocated').empty().append('<option value="">SELECT LOCATION</option>');
                    var data = JSON.parse(msg.d);
                    $.each(data, function (index, obj) {
                        $('#ddlschoolLocated').append('<option value="' + obj.Location_Name + '">' + obj.Location_Name + '</option>');
                    });
                },
                error: function (xhr) {
                    console.log('Location error:', xhr.responseText);
                }
            });
        }

        function FntblSchoolName() {
            $.ajax({
                type: 'POST',
                url: 'OnlineEnquiry.aspx/GetDataSchoolName',
                data: '{}',
                contentType: 'application/json; charset=utf-8',
                dataType: 'json',
                success: function (msg) {
                    $('#txtschool').empty().append('<option value="0">SELECT SCHOOL NAME</option>');
                    var data = JSON.parse(msg.d);
                    $.each(data, function (index, obj) {
                        $('#txtschool').append("<option value='" + obj.SchoolName + "'>" + obj.SchoolName + "</option>");
                    });
                },
                error: function (xhr) {
                    console.log('School error:', xhr.responseText);
                }
            });
        }

        function fninsert() {
            if ($('#txtdate').val().trim() === '') { alert('Enter Date'); $('#txtdate').focus(); return; }
            if ($('#txtstudentname').val().trim() === '') { alert('Enter Student Name'); $('#txtstudentname').focus(); return; }
            if ($('#txtFathername').val().trim() === '') { alert('Enter Father Name'); $('#txtFathername').focus(); return; }
            if ($('#txtsurname').val().trim() === '') { alert('Enter Surname'); $('#txtsurname').focus(); return; }
            if ($('#txtMothername').val().trim() === '') { alert('Enter Mother Name'); $('#txtMothername').focus(); return; }
            if ($('#txtbirthdate').val().trim() === '') { alert('Enter Date of Birth'); $('#txtbirthdate').focus(); return; }
            if ($('#txtdestination').val() === '' || $('#txtdestination option:selected').text() === 'Select') { alert('Please select class'); $('#txtdestination').focus(); return; }
            if ($('#txtage').val().trim() === '') { alert('Age not calculated'); $('#txtbirthdate').focus(); return; }
            if ($('#txtOccupation').val() === '') { alert('Select Occupation'); $('#txtOccupation').focus(); return; }
            if ($('#txtstudentMobileNumber').val().trim().length !== 10) { alert('Enter valid Contact Number'); $('#txtstudentMobileNumber').focus(); return; }
            if ($('#txtEmail').val().trim() === '') { alert('Enter Email ID'); $('#txtEmail').focus(); return; }

            var gender = $('input[name=Chkcashcheque]:checked').val() || '1';
            var confirmValue = $('input[name=confirm]:checked').length > 0 ? '1' : '0';

            var listDetails = [
                $('#txtdate').val(),
                $('#txtstudentname').val(),
                $('#txtFathername').val(),
                $('#txtsurname').val(),
                $('#txtMothername').val(),
                $('#txtbirthdate').val(),
                $('#txtdestination option:selected').text(),
                gender,
                $('#txtage').val(),
                $('#txtschool option:selected').text(),
                $('#txtOccupation').val(),
                $('#txtAadharNo').val(),
                $('#txtstudentMobileNumber').val(),
                $('#txtaddress').val().toUpperCase(),
                $('#txtAlternateNo').val(),
                $('#txtreference').val(),
                $('#txtcomment').val(),
                $('#txtformfee').val(),
                $('#txtformnumber').val(),
                $('#ddlEnqiryFrom').val(),
                confirmValue,
                $('#txtenquiry').val() || '0',
                $('#hdnAadharUrl').val(),
                $('#hdnAddressProofUrl').val(),
                $('#hdnBirthCertificateUrl').val(),
                $('#hdnLastMarkSheetUrl').val(),
                $('#txtEmail').val(),
                $('#ddlschoolLocated option:selected').text(),
                $('#txtschoolstate').val(),
                $('#txtHounseFlatNo').val().toUpperCase(),
                $('#txtaddress2').val().toUpperCase(),
                $('#txtarea').val().toUpperCase(),
                $('#txtpincode').val(),
                $('#hdnUndertakingUrl').val(),
                $('#txtdestination').val()
            ];

            $.ajax({
                type: 'POST',
                url: 'OnlineEnquiry.aspx/InsertEnquiryData',
                data: JSON.stringify({ ilist: listDetails }),
                contentType: 'application/json; charset=utf-8',
                dataType: 'json',
                success: function (msg) {
                    if (msg.d == '-2') {
                        alert('Duplicate Record Found');
                    } else if (msg.d && msg.d.indexOf('error') !== -1) {
                        alert(msg.d);
                    } else if (msg.d) {
                        alert('Enquiry saved successfully. Enquiry ID: ' + msg.d);
                        location.reload();
                    } else {
                        alert('Unknown error while saving');
                    }
                },
                error: function (xhr) {
                    alert('Insert error: ' + xhr.responseText);
                }
            });
        }

        function fnImagesave(input, docType) {
            if (!input || !input.files || input.files.length === 0) {
                alert('Please select file');
                return false;
            }

            var file = input.files[0];
            var ext = file.name.split('.').pop().toLowerCase();
            var allowed = ['png', 'jpg', 'jpeg'];

            if ($.inArray(ext, allowed) === -1) {
                alert('Only png, jpg, jpeg files are allowed');
                input.value = '';
                return false;
            }

            var formData = new FormData();
            formData.append('file', file);
            formData.append('docType', docType);
            formData.append('action', 'uploadDocument');

            $.ajax({
                url: 'OnlineEnquiry.aspx',
                type: 'POST',
                data: formData,
                contentType: false,
                processData: false,
                dataType: 'json',
                beforeSend: function () {
                    showUploadLoader();
                },
                xhr: function () {
                    var xhr = new window.XMLHttpRequest();
                    xhr.upload.addEventListener("progress", function (evt) {
                        if (evt.lengthComputable) {
                            var percentComplete = Math.round((evt.loaded / evt.total) * 100);
                            updateUploadLoader(percentComplete);
                        }
                    }, false);
                    return xhr;
                },
                success: function (res) {
                    updateUploadLoader(100);

                    if (res.msg === 'Success') {
                        var driveId = '';
                        if (res.url && res.url.indexOf('/d/') > -1) {
                            driveId = res.url.split('/d/')[1].split('/')[0];
                        }

                        var imageUrl = driveId !== '' ? 'https://drive.google.com/thumbnail?id=' + driveId : res.url;

                        if (docType === 'Aadhar') {
                            $('#hdnAadharUrl').val(imageUrl);
                            $('#lnkAadhar').css('color', '#08c417');
                        } else if (docType === 'AddressProof') {
                            $('#hdnAddressProofUrl').val(imageUrl);
                            $('#lnkAddressProof').css('color', '#08c417');
                        } else if (docType === 'BirthCertificate') {
                            $('#hdnBirthCertificateUrl').val(imageUrl);
                            $('#lnkBirthCertificate').css('color', '#08c417');
                        } else if (docType === 'Marksheet') {
                            $('#hdnLastMarkSheetUrl').val(imageUrl);
                            $('#lnkLastMarkSheet').css('color', '#08c417');
                        } else if (docType === 'Undertaking') {
                            $('#hdnUndertakingUrl').val(imageUrl);
                            $('#lnkUndertaking').css('color', '#08c417');
                        }
                    } else {
                        alert(res.msg || 'Upload failed');
                    }
                },
                error: function (xhr) {
                    alert('Upload failed: ' + xhr.responseText);
                },
                complete: function () {
                    hideUploadLoader();
                }
            });
        }

        function showUploadLoader() {
            $('#uploadPercent').text('0%');
            $('#uploadProgressBar').css('width', '0%');
            $('#uploadLoader').css('display', 'flex');
        }

        function updateUploadLoader(percent) {
            $('#uploadPercent').text(percent + '%');
            $('#uploadProgressBar').css('width', percent + '%');
        }

        function hideUploadLoader() {
            $('#uploadLoader').css('display', 'none');
            $('#uploadPercent').text('0%');
            $('#uploadProgressBar').css('width', '0%');
        }
    </script>

    <style type="text/css">
    * {
        box-sizing: border-box;
    }

    body {
        margin: 0;
        padding: 0;
        font-family: Arial, sans-serif;
        background: #f4f6f9;
    }

    .header {
        background: #1f4e79;
        color: #fff;
        font-size: 24px;
        font-weight: 600;
        padding: 14px 10px;
        text-align: center;
    }

    .form-wrap {
        width: 95%;
        max-width: 1200px;
        margin: 20px auto;
        background: #fff;
        padding: 16px;
        border: 1px solid #ddd;
        border-radius: 10px;
        box-shadow: 0 2px 8px rgba(0,0,0,.08);
    }

    .admission-table {
        width: 100%;
        table-layout: fixed;
        border-collapse: collapse;
        background: #fff;
    }

    .admission-table td {
        vertical-align: top !important;
        padding: 10px !important;
        border: 1px solid #d9d9d9 !important;
    }

    .label-cell {
        width: 25%;
        text-align: right;
        font-weight: 600;
        background: #f9f9f9;
        white-space: normal;
    }

    .field-cell {
        width: 25%;
    }

    .field-input,
    .form-control,
    select,
    textarea,
    input[type="text"],
    input[type="email"],
    input[type="file"] {
        width: 100% !important;
        max-width: 100% !important;
        min-height: 40px;
    }

    textarea {
        resize: vertical;
    }

    .inline-row,
    .address-inline,
    .State,
    .radio-row {
        display: flex;
        gap: 8px;
        align-items: center;
        flex-wrap: wrap;
    }

    .inline-row .field-input,
    .address-inline input {
        flex: 1 1 48%;
        width: 100% !important;
        max-width: 100% !important;
    }

    .radio-row label {
        margin: 0;
        font-weight: normal;
        display: inline-flex;
        align-items: center;
        gap: 6px;
    }

    .req {
        color: red;
    }

    .mb8 {
        margin-bottom: 8px;
    }

    .mt8 {
        margin-top: 8px;
    }

    #txtaddress,
    #txtaddress2,
    #txtarea,
    #txtpincode {
        width: 100% !important;
        max-width: 100% !important;
    }

    .doc-link {
        color: red;
        cursor: pointer;
        text-decoration: underline;
        font-weight: bold;
        display: inline-block;
        margin: 6px 10px 6px 0;
        word-break: break-word;
    }

    .action-cell {
        padding-top: 15px;
        background: #fafafa;
        text-align: center;
    }

    .action-cell .btn {
        margin: 6px 4px;
        min-width: 110px;
        min-height: 42px;
        padding: 10px 16px;
        border: none;
        border-radius: 6px;
        cursor: pointer;
    }

    .btn-primary {
        background: #007bff;
        color: #fff;
    }

    .btn-success {
        background: #28a745;
        color: #fff;
    }

    @media (max-width: 991px) {
        .label-cell,
        .field-cell {
            width: 50%;
        }
    }

    @media (max-width: 768px) {
        .form-wrap {
            width: 96%;
            padding: 12px;
            margin: 12px auto;
        }

        .admission-table,
        .admission-table tbody,
        .admission-table tr,
        .admission-table td {
            display: block;
            width: 100% !important;
        }

        .admission-table tr {
            margin-bottom: 14px;
            border: 1px solid #ddd;
            border-radius: 8px;
            overflow: hidden;
            background: #fff;
        }

        .admission-table td {
            border: none !important;
            border-bottom: 1px solid #eee !important;
            text-align: left !important;
            padding: 10px 12px !important;
        }

        .admission-table tr td:last-child {
            border-bottom: none !important;
        }

        .label-cell {
            background: #f3f6fa;
            font-size: 14px;
            font-weight: 700;
            padding-bottom: 6px !important;
        }

        .field-cell {
            padding-top: 6px !important;
        }

        .inline-row,
        .address-inline,
        .radio-row {
            flex-direction: column;
            align-items: stretch;
        }

        .inline-row .field-input,
        .address-inline input,
        #txtpincode,
        #txtarea {
            flex: 1 1 100%;
            width: 100% !important;
        }

        .action-cell .btn {
            width: 100%;
            margin: 6px 0;
        }

        .doc-link {
            display: block;
            margin: 8px 0;
        }

        .header {
            font-size: 20px;
            padding: 12px 8px;
        }
    }

    @media (max-width: 480px) {
        body {
            font-size: 14px;
        }

        .header {
            font-size: 18px;
        }

        .form-wrap {
            padding: 10px;
        }

        .label-cell {
            font-size: 13px;
        }

        .field-input,
        .form-control,
        select,
        textarea,
        input {
            font-size: 14px;
        }
    }

    #uploadLoader{
    position:fixed;
    top:0;
    left:0;
    width:100%;
    height:100%;
    background:rgba(0,0,0,0.45);
    z-index:99999;
    display:none;
    align-items:center;
    justify-content:center;
}

.upload-loader-box{
    width:90%;
    max-width:360px;
    background:#fff;
    border-radius:12px;
    padding:20px;
    text-align:center;
    box-shadow:0 4px 20px rgba(0,0,0,0.25);
}

.loader-spinner{
    width:50px;
    height:50px;
    margin:0 auto 15px;
    border:5px solid #e5e5e5;
    border-top:5px solid #007bff;
    border-radius:50%;
    animation:spin 1s linear infinite;
}

.loader-text{
    font-size:16px;
    font-weight:600;
    margin-bottom:12px;
    color:#333;
}

.progress-bar-wrap{
    width:100%;
    height:18px;
    background:#e9ecef;
    border-radius:20px;
    overflow:hidden;
}

.progress-bar-fill{
    width:0%;
    height:100%;
    background:linear-gradient(90deg,#28a745,#00c851);
    transition:width 0.2s ease;
}

@keyframes spin{
    0%{transform:rotate(0deg);}
    100%{transform:rotate(360deg);}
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

    <div class="header" style=" text-align: center;font-size: xx-large;color: #fff;">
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
                <select id="txtschool" class="form-control input-sm field-input">
                    <option value="0">SELECT SCHOOL NAME</option>
                </select>
                <div class="inline-row">
                   
                    <select id="ddlschoolLocated" class="form-control input-sm field-input">
                        <option>SELECT LOCATION</option>
                    </select>

                    <input id="txtschoolstate" class="form-control input-sm field-input mt8" placeholder="State"/>
                </div>
                
            </td>

            <td class="label-cell">Father Occupation: <span class="req">*</span></td>
            <td class="field-cell">
                <select id="txtOccupation" class="form-control input-sm field-input">
                        <option>SELECT OCCUPATION</option>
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
                <input class="btn btn-success" id="Button1" value="Exit" type="button" onclick="window.location='../Enquiry/OnlineEnquiry.aspx'" />
            </td>
        </tr>
        </table>
    </div>

    <div id="uploadLoader" style="display:none;">
    <div class="upload-loader-box">
        <div class="loader-spinner"></div>
        <div class="loader-text">Uploading... <span id="uploadPercent">0%</span></div>
        <div class="progress-bar-wrap">
            <div id="uploadProgressBar" class="progress-bar-fill"></div>
        </div>
    </div>
</div>
</body>  
</html>